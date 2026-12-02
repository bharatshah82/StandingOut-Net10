using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StandingOut.Data;
using StandingOutStore.Business.Services.Interfaces;
using Models = StandingOut.Data.Models;
using StandingOut.Data.DTO;
using StandingOut.Shared;
using Microsoft.Extensions.Configuration;
using StandingOut.Data.Enums;
using Microsoft.EntityFrameworkCore;
using StandingOut.Data.Models;
using sossi = StandingOut.Shared.SOSharedServices.Interfaces;


namespace StandingOutStore.Business.Services
{
    public class FinishedLesson: IFinishedLesson
    {
        private readonly ILogger<FinishedLesson> _logger;
        private readonly IUnitOfWork _UnitOfWork;
        private DbEntities _Context;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly IClassSessionSubscriptionFeatureService _ClassSessionSubscriptionFeatureService;
        private readonly IClassSessionService _ClassSessionService;
        private readonly IVendorEarningService _VendorEarningService;
        private readonly ISettingService _SettingService;
        private readonly sossi.IPayAsYouGoService _payAsYouGoService;
        private bool _Disposed;

        public FinishedLesson(ILogger<FinishedLesson> logger, IUnitOfWork unitOfWork, ISessionAttendeeService sessionAttendeeService, IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService, IClassSessionService classSessionService, IVendorEarningService vendorEarningService, ISettingService settingService, sossi.IPayAsYouGoService payAsYouGoService)
        {
            _logger = logger;
            _UnitOfWork = unitOfWork;
            _Context = _UnitOfWork.GetContext();
            _SessionAttendeeService = sessionAttendeeService;
            _ClassSessionSubscriptionFeatureService = classSessionSubscriptionFeatureService;
            _ClassSessionService = classSessionService;
            _VendorEarningService = vendorEarningService;
            _SettingService = settingService;
            _payAsYouGoService = payAsYouGoService;
        }
        public async Task<bool> LessonFinished(string ServiceName)
        {
            try
            {
                List<Models.Course> courses = _Context.Courses.Where(x =>x.Started==true && x.Completed == false && !x.IsDemoCourse).Include("ClassSessions.Owner")
                    .Include("Company").Include("Tutor").AsNoTracking().ToList();
                if(courses.Count==0)
                {
                    _logger.LogInformation($"{ServiceName}:- No Lesson Pending for Finished");
                    return true;
                }
                foreach (var co in courses)
                {
                    co.ClassSessions = co.ClassSessions.Where(x => x.Started == true && !x.Refunded && !x.Ended && !x.Complete && !x.Cancel && x.EndDate.ToUniversalTime() < DateTime.Now.ToUniversalTime()).ToList();
                    foreach (var session in co.ClassSessions)
                    {
                        #region If Lession not finished by tutor or not auto finished
                        var activeAttendees = _Context.SessionAttendees.Where(x => x.ClassSessionId == session.ClassSessionId && !x.Refunded && !x.Removed && !x.IsDeleted).AsNoTracking().ToList();
                        if (!activeAttendees.All(x => x.VendorEarningId.HasValue))
                        {
                            VendorType vendorType = VendorType.Tutor;
                            if (co.CompanyId.HasValue)
                                vendorType = VendorType.Company;
                            var subscriptionFeatureSet = await _ClassSessionSubscriptionFeatureService.GetSubscriptionFeatureSetByClassSessionId(session.ClassSessionId);
                            var classSessionFeatures = subscriptionFeatureSet.ToClassSessionFeatures();
                            List<CommissionPerStudentTier> commissionPerStudentTiers = classSessionFeatures.Admin_CommissionPerStudent_StudentAttendancePerMonthTiers;
                            await UpdateStandingOutCut(session, Guid.Parse(co.TutorId.ToString()), activeAttendees, commissionPerStudentTiers);
                            if (await CreateVendorEarnings(session, vendorType, activeAttendees))
                            {
                                var settings = await _SettingService.Get();
                                 await _VendorEarningService.TransferPendingVendorEarnings(settings, session.ClassSessionId);
                                #region Finished Lesson
                                session.Complete = true;
                                session.Ended = true;
                                session.EndedAtDate = session.EndDate;
                                session.SessionAttendees = activeAttendees;
                                await _payAsYouGoService.UpdateSessionForBilling(session);

                                _Context.Update(session);
                                _Context.SaveChanges();
                                _logger.LogInformation($"{ServiceName}:-Lesson Finished("+ session.ClassSessionId+")");
                                #endregion
                                #region Finished Course
                                bool completed = co.ClassSessions.Any(x => x.Ended == false);
                                if (completed == false && co.Completed == false)
                                {

                                    co.Started = false;
                                    co.Completed = true;
                                    co.Cancelled = false;
                                    co.Published = false;
                                    _Context.Update(co);
                                    _Context.SaveChanges();
                                    _logger.LogInformation($"{ServiceName}:-Course Finished("+ co.CourseId+")");
                                }
                                #endregion
                            }
                        }

                        #endregion
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, ex.Message);
            }

            return true;
        }
        public async Task UpdateStandingOutCut(Models.ClassSession classSession, Guid tutorId, List<Models.SessionAttendee> sessionAttendees, List<CommissionPerStudentTier> commissionPerStudentTiers)
        {
            var tutor = await _UnitOfWork.Repository<Models.Tutor>().GetSingle(x => x.TutorId == tutorId, includeProperties: "Users.StripeCountry");
            var stripeCountry = tutor.Users.FirstOrDefault().StripeCountry;
            var attendeeCountInLast30Days = await GetAttendeesCountInLast30Days(tutorId, classSession.ClassSessionId);
            foreach (var attendee in sessionAttendees)
            {
                attendeeCountInLast30Days = attendeeCountInLast30Days + 1;
                decimal commissionPerStudent = await GetCommissionPerStudent(tutor,attendeeCountInLast30Days, commissionPerStudentTiers);
                #region Old Code
                //var vendorEarning = (attendee.AmountCharged - commissionPerStudent);
                //attendee.StandingOutActualCut = commissionPerStudent;
                //attendee.VendorAmount = vendorEarning > 0 ? vendorEarning : 0;
                #endregion
                decimal standingOutActualCut = attendee.AmountCharged * commissionPerStudent * stripeCountry.ConversionRate; 
                var vendorEarning = (attendee.AmountCharged - standingOutActualCut);
                attendee.StandingOutActualCut = standingOutActualCut;
                attendee.VendorAmount = vendorEarning > 0 ? vendorEarning : 0;
                //_Context.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;
                _Context.Update(attendee);
                _Context.SaveChanges();
                _logger.LogInformation($"Update StandingOutCut for:{classSession.ClassSessionId}");
            }
        }
        public async Task<int> GetAttendeesCountInLast30Days(Guid tutorId, Guid classSessionIdToExclude)
        {
            var attendeesInLast30Days = _Context.SessionAttendees.Where(o => o.ClassSession.Ended && o.ClassSession.EndDate >= DateTime.Now.AddDays(-30) &&
                        o.ClassSession.Course.TutorId == tutorId && o.ClassSessionId != classSessionIdToExclude && // Exclude the specified sessionId//o.Attended &&
                        !o.Removed && !o.IsDeleted && !o.Refunded).Include("ClassSession.Course").AsNoTracking();
            return attendeesInLast30Days.ToList().Count;
        }
        public async Task<decimal> GetCommissionPerStudent(Models.Tutor tutor, int attendeeCountInLast30Days, List<CommissionPerStudentTier> commissionPerStudentTiers)
        {
            var commissionTierApplicable = commissionPerStudentTiers
                   .FirstOrDefault(x => x.RuleCriteria.ToLowerInvariant() == "studentattendancerange" &&
                    attendeeCountInLast30Days >= x.RuleMin &&
                    attendeeCountInLast30Days <= x.RuleMax);
            #region New Commission code 
            if (commissionTierApplicable != null)
            {
                return tutor.Commission;
            }
            return 0;
            #endregion
            //var commissionPerStudent = commissionTierApplicable.Setting;
            //return commissionPerStudent;
        }
        public async Task<bool> CreateVendorEarnings(Models.ClassSession classSession, VendorType vendorType, List<Models.SessionAttendee> attendees)
        {
            //code added by wizcraft for demo lession

            if (attendees.Any(x => x.OrderId == null))
            {
                return true;
            }

            // Attendees could be from diff orders for same lesson, so group by order
            var attendeesByOrder = attendees.GroupBy(x => x.OrderId.Value);
            foreach (var order in attendeesByOrder)
            {
                var orderId = order.Key;
                var attendeesForThisOrder = order.ToList();
                if (!attendeesForThisOrder.Any()) continue;

                // Create earning record even if 0 value..
                var orderAttendeesAmount = attendeesForThisOrder.Sum(x => x.VendorAmount ?? 0);

                var earningRecord = new VendorEarning
                {
                    OrderId = orderId,
                    ClassSessionId = classSession.ClassSessionId,
                    EarningAmount = orderAttendeesAmount,
                };
                if (vendorType == VendorType.Tutor) earningRecord.TutorId = classSession.OwnerVendorId;
                else earningRecord.CompanyId = classSession.OwnerVendorId;
                _Context.Add(earningRecord);
                _Context.SaveChanges();
                //var inserted = await _UnitOfWork.Repository<VendorEarning>().Insert(earningRecord);
                foreach (var attendee in attendeesForThisOrder)
                {
                    attendee.VendorEarningId = earningRecord.VendorEarningId;
                    //await _UnitOfWork.Repository<Models.SessionAttendee>().Update(attendee);
                    _Context.Update(attendee);
                    _Context.SaveChanges();
                    //TransferVendorEarning()

                }
            };
            _logger.LogInformation($"Create Vendor Earnings for lesson:{classSession.ClassSessionId}");
            return true;
        }
        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
                _Context = null;
            }
        }
    }
}
