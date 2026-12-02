using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using StandingOut.Data;
using StandingOut.Data.DTO;
using StandingOut.Shared.SOSharedServices.Interfaces;
using Models = StandingOut.Data.Models;

namespace StandingOut.Shared.SOSharedServices.Services
{
    public class PayAsYouGoService: IPayAsYouGoService
    {
        private readonly ILogger<PayAsYouGoService> _logger;
        private readonly IUnitOfWork _UnitOfWork;
        private DbEntities _Context;
        private bool _Disposed;

        public PayAsYouGoService(ILogger<PayAsYouGoService> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _UnitOfWork = unitOfWork;
            _Context = _UnitOfWork.GetContext();
        }

        public async Task<Models.ClassSession> UpdateSessionForBilling(Models.ClassSession currentSession)
        {
            if (currentSession?.Course == null || currentSession.PricePerPerson < 1)
                return currentSession;

            var now = DateTimeOffset.UtcNow;

            // Previous calendar month
            var currentMonthStart = new DateTimeOffset(now.Year, now.Month, 1, 0, 0, 0, TimeSpan.Zero);

            var previousMonthStart = currentMonthStart.AddMonths(-1);

            var previousSessions = await _UnitOfWork.Repository<Models.ClassSession>().Get(
                x =>
                    x.Complete && !x.Cancel && !x.Refunded &&
                    x.StartedAtDate.HasValue && x.EndedAtDate.HasValue &&
                    x.TotalBillableMinutes > 0 &&
                    x.EndedAtDate.Value >= previousMonthStart && x.EndedAtDate.Value < currentMonthStart &&
                    (currentSession.Course.CompanyId.HasValue ? x.Course.CompanyId == currentSession.Course.CompanyId.Value : x.Course.TutorId == currentSession.Course.TutorId.Value),
                includeProperties: "Course,SessionAttendees"
            );

            var totalPreviousMonthBillableMinutes = previousSessions.Sum(x => x.TotalBillableMinutes);
            DateTime? CreatedDate = currentSession.Course.CompanyId.HasValue ? currentSession.Course.Company?.CreatedDate : currentSession.Course.Tutor?.CreatedDate;
            decimal rate = GetPerMinuteCharge(totalPreviousMonthBillableMinutes, CreatedDate);

            if (currentSession.StartedAtDate.HasValue && currentSession.EndedAtDate.HasValue && !currentSession.Course.IsDemoCourse && !currentSession.Cancel && !currentSession.Refunded && currentSession.PricePerPerson > 0M)
            {
                currentSession.TotalMinute = Convert.ToInt32((currentSession.EndedAtDate.Value - currentSession.StartedAtDate.Value).TotalMinutes);
                currentSession.AttendeesCount = currentSession.SessionAttendees.Count(x => x.Attended);
                currentSession.TotalBillableMinutes = currentSession.TotalMinute * currentSession.AttendeesCount;
                currentSession.TierRate = rate;
                currentSession.TotalBillableAmount = currentSession.TotalBillableMinutes * rate;
            }

            return currentSession;
        }
        private decimal GetPerMinuteCharge(int totalBillableMinutes, DateTime? createdDate)
        {
            // First 3 months: fixed introductory rate
            if (createdDate.HasValue && DateTime.UtcNow <= createdDate.Value.AddMonths(3))
            {
                return 0.0500m;
            }

            // After 3 months: existing pricing
            if (totalBillableMinutes <= 600)
                return 0.0750m;

            if (totalBillableMinutes <= 1200)
                return 0.0667m;

            if (totalBillableMinutes <= 2400)
                return 0.0584m;

            return 0.0500m;
        }
        public async Task<List<TutorBillingGroupDto>> CalculateLast7DaysBillingAsync(double hr)
        {
            try
            {

                var cutoffDate = DateTimeOffset.UtcNow.AddHours(-hr);
                var sessions = await _UnitOfWork.Repository<Models.ClassSession>().Get(
                    x =>
                        x.Complete &&
                        !x.Cancel &&
                        !x.Refunded &&
                        !x.IsPaid &&
                        x.EndedAtDate.HasValue &&
                        x.TotalBillableAmount > 0 &&
                        x.EndedAtDate.Value <= cutoffDate,
                    includeProperties: "Course.Company.AdminUser.StripeCountry,Course.Tutor.Users.StripeCountry,SessionAttendees"
                );

                if (!sessions.Any())
                    return new List<TutorBillingGroupDto>();

                var billingSessions = new List<PayAsYouGoDTO>();
                
                foreach (var session in sessions)
                {
                    if (session.Course != null)
                    {
                        // Company
                        if (session.Course.CompanyId.HasValue)
                        {
                            billingSessions.Add(new PayAsYouGoDTO
                            {
                                ClassSessionId = session.ClassSessionId,
                                CompanyId = session.Course.CompanyId,
                                TutorId = null,
                                StripeCustomerId = session.Course?.Company.AdminUser?.StripeCustomerId,
                                CurrencyCode = session.Course?.Company.AdminUser?.StripeCountry?.CurrencyCode,
                                TotalBillableAmount = session.TotalBillableAmount,
                            });
                        }

                        // Tutor
                        if (!session.Course.CompanyId.HasValue && session.Course.TutorId.HasValue)
                        {
                            billingSessions.Add(new PayAsYouGoDTO
                            {
                                ClassSessionId = session.ClassSessionId,
                                CompanyId = null,
                                TutorId = session.Course.TutorId,
                                StripeCustomerId = session.Course?.Tutor.Users.FirstOrDefault()?.StripeCustomerId,
                                CurrencyCode = session.Course?.Tutor.Users.FirstOrDefault()?.StripeCountry?.CurrencyCode,
                                TotalBillableAmount = session.TotalBillableAmount,
                            });
                        }
                    }
                }
                var result = new List<TutorBillingGroupDto>();

                // COMPANY BILLING
                var companyGroups = billingSessions.Where(x => x.CompanyId.HasValue).GroupBy(x => x.CompanyId.Value);
                foreach (var group in companyGroups)
                {
                    result.Add(
                        new TutorBillingGroupDto
                        {
                            CompanyId = group.Key,
                            TutorId = null,
                            StripeCustomerId = group.Select(x => x.StripeCustomerId).FirstOrDefault(),
                            CurrencyCode = group.Select(x => x.CurrencyCode).FirstOrDefault(),
                            Sessions = group.ToList(),
                            TotalCharges = group.Sum(x => x.TotalBillableAmount)
                        });
                }

                // TUTOR BILLING

                var tutorGroups = billingSessions.Where(x => !x.CompanyId.HasValue && x.TutorId.HasValue).GroupBy(x => x.TutorId.Value);
                foreach (var group in tutorGroups)
                {
                    result.Add(
                        new TutorBillingGroupDto
                        {
                            CompanyId = null,
                            TutorId = group.Key,
                            StripeCustomerId = group.Select(x => x.StripeCustomerId).FirstOrDefault(),
                            CurrencyCode = group.Select(x => x.CurrencyCode).FirstOrDefault(),
                            Sessions = group.ToList(),
                            TotalCharges = group.Sum(x => x.TotalBillableAmount)
                        });
                }


                return result;
            }
            catch (Exception)
            {

                return new List<TutorBillingGroupDto>();
            }
        }
        public async Task MarkSessionsAsPaidAsync(List<Guid> classSessionIds)
        {
            if (classSessionIds == null || !classSessionIds.Any())
            {
                return;
            }

            var sessionIds = classSessionIds.Distinct().ToList();

            var sessions = await _UnitOfWork.Repository<Models.ClassSession>().Get(x => sessionIds.Contains(x.ClassSessionId) && !x.IsPaid);
            foreach (var session in sessions)
            {
                session.IsPaid = true;
                session.PaymentCollectionDate = DateTimeOffset.UtcNow;
            }

            await _UnitOfWork.Repository<Models.ClassSession>().Update(sessions);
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
