using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StandingOut.Shared.Helpers.Twilio;
using StandingOut.Business.Services.Interfaces;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Shared.Mapping;
using Microsoft.AspNetCore.Authentication;
using StandingOut.Data;
using Microsoft.Extensions.Options;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using SSBSI = StandingOutStore.Business.Services.Interfaces;
using StandingOut.Data.Enums;
using System.Collections.Generic;
using StandingOut.Data.Models;
using StandingOut.Shared;
using SOSSI = StandingOut.Shared.SOSharedServices.Interfaces;

namespace StandingOut.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ITwilioHelper _TwilioHelper;
        private readonly ISettingService _SettingService;
        private readonly IClassSessionService _ClassSessionService;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly IHubService _HubService;
        private readonly UserManager<Models.User> _UserManager;
        private readonly AppSettings _AppSettings;
        private readonly IJWTService _JwtService;
        private readonly IHttpClientFactory _HttpClientFactory;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly IUserService _UserService;
        private readonly SSBSI.IClassSessionSubscriptionFeatureService _ClassSessionSubscriptionFeatureService;
        private readonly SSBSI.ICompanySubscriptionFeatureService companySubscriptionFeatureService;
        private readonly SSBSI.ITutorSubscriptionFeatureService tutorSubscriptionFeatureService;
        private readonly SSBSI.IClassSessionService classSessionServiceStore;
        private readonly SSBSI.ISessionAttendeeService sessionAttendeeServiceStore;
        private readonly SSBSI.IVendorEarningService vendorEarningService;
        private readonly SSBSI.IDemoCourseSubscriptionFeature _DemoCourseSubscriptionFeature;
        private SubscriptionFeatureSet featureSet = null;
        private readonly DTO.IApplicationLogger _ApplicationLogger;
        private readonly ISessionDocumentService _SessionDocumentService;
        private readonly SOSSI.IPayAsYouGoService _payAsYouGoService;

        public SessionsController(ITwilioHelper twilioHelper, ISettingService settingService, IClassSessionService classSessionService
            , ISessionAttendeeService sessionAttendeeService, IHubService hubService, UserManager<Models.User> userManager,
            IOptions<AppSettings> appSettings, IJWTService jWTService, /*DiscoveryCache discoveryCache,*/ IHttpClientFactory httpClientFactory,
            IHttpContextAccessor httpContext, IUserService userService, SSBSI.IClassSessionSubscriptionFeatureService classSessionSubscriptionFeatureService,
            SSBSI.ICompanySubscriptionFeatureService companySubscriptionFeatureService, SSBSI.ITutorSubscriptionFeatureService tutorSubscriptionFeatureService,
            SSBSI.IClassSessionService classSessionServiceStore, SSBSI.ISessionAttendeeService sessionAttendeeServiceStore, ISessionDocumentService sessionDocumentService,
            SSBSI.IVendorEarningService vendorEarningService, SSBSI.IDemoCourseSubscriptionFeature demoCourseSubscriptionFeature, DTO.IApplicationLogger applicationLogger, SOSSI.IPayAsYouGoService payAsYouGoService)
        {
            _TwilioHelper = twilioHelper;
            _SettingService = settingService;
            _ClassSessionService = classSessionService;
            _SessionAttendeeService = sessionAttendeeService;
            _HubService = hubService;
            _UserManager = userManager;
            _AppSettings = appSettings.Value;
            _JwtService = jWTService;
            _HttpClientFactory = httpClientFactory;
            _HttpContext = httpContext;
            _UserService = userService;
            _ClassSessionSubscriptionFeatureService = classSessionSubscriptionFeatureService;
            this.companySubscriptionFeatureService = companySubscriptionFeatureService;
            this.tutorSubscriptionFeatureService = tutorSubscriptionFeatureService;
            this.classSessionServiceStore = classSessionServiceStore;
            this.sessionAttendeeServiceStore = sessionAttendeeServiceStore;
            this.vendorEarningService = vendorEarningService;
            _DemoCourseSubscriptionFeature = demoCourseSubscriptionFeature;
            _ApplicationLogger = applicationLogger;
            _SessionDocumentService = sessionDocumentService;
            _payAsYouGoService = payAsYouGoService;
        }

        public async Task<IActionResult> Main(Guid id, string userid, bool devMode = false)
        {
            #region When ClassSessionId or UserId is null or empty
            if (id == Guid.Empty || string.IsNullOrEmpty(userid))
            {
                await _ApplicationLogger.LogApplicationErrorInDB("ClassSessionId:" + id.ToString() + " , UserId:" + userid, HttpContext);
                return Redirect(_AppSettings.StoreSiteUrl);
            }
            #endregion

            async Task<IActionResult> ForceLogin()
            {
                await HttpContext.SignOutAsync("Cookies");
                return Challenge();
            }


            #region Validating Token
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            if (!_JwtService.TryValidateToken(accessToken, out var expiresUtc) || (int)(expiresUtc - DateTime.UtcNow).TotalMinutes <= 70)
            {
                return await ForceLogin();
            }
            ViewBag.AccessToken = accessToken;
            bool isDemo = System.Text.RegularExpressions.Regex.IsMatch(HttpContext.Request.Path, (@"\bcdemo\b"));
            ViewBag.isDemo = isDemo;
            #endregion


            // This setting is just to prevent webcams running (so no charges)
            ViewBag.DevMode = devMode && (_AppSettings.MainSiteUrl.Contains("test") || _AppSettings.MainSiteUrl.Contains("localhost"));

            #region Check identity user
            
            var user = await _UserManager.GetUserAsync(User);
            if (user == null)
                return await ForceLogin();
            if (userid != user.Id)
                return await ForceLogin();
            #endregion

            var session = await _ClassSessionService.GetById(id);
            if (session == null)
                return Redirect(_AppSettings.StoreSiteUrl);

            await LoadClassSessionFeatureSet(session.ClassSessionId);
            var activeAttendees = GetActiveAttendees(session.SessionAttendees);

            // If the user is not part of this session then forbid them entry
            if (session.OwnerId != user.Id && !activeAttendees.Any(x => x.UserId == user.Id))
                return Redirect(_AppSettings.StoreSiteUrl + "/Account/PermissionDenied");

            if (session.RequiresGoogleAccount == true && User.Claims.Any(o => o.Type == "idp" && o.Value.Contains("local")))
            {// they are logged in with a local account but session requires google
                var existingLogins = await _UserService.GetUserLoginInfo(user.Id);
                string urlPart = isDemo ? "/cdemo/" : "/c/";
                if (!existingLogins.Any(o => o.LoginProvider == "Google"))
                {
                    return Redirect(_AppSettings.StoreSiteUrl + "/Account/Login?straightToGoogle=true&&returnUrl=" + _AppSettings.ClassRoomSiteUrl + urlPart + id + "/" + userid);
                }
            }

            // Student should respect minutes before entry setting
            if (!IsRespectingMinutesBeforeEntry(user, session))
            {
                return Redirect(_AppSettings.StoreSiteUrl + "/Account/TooEarlyToClass");
            }

            DTO.Hub hub = null;
            if (!session.HubId.HasValue)
            {
                // Assign a hub to this session
                hub = await _HubService.GetHubToUse();
                session.HubId = hub.HubId;
                await _ClassSessionService.Update(session);
            }
            if (!session.Ended && session.DueEndDate.HasValue && session.DueEndDate.Value.AddMinutes(5) < DateTime.Now)
            {
                session.Ended = true;
                //session.EndedAtDate = DateTime.Now;
                session.EndedAtDate = session.EndDate;
                session=await _payAsYouGoService.UpdateSessionForBilling(session);
                await _ClassSessionService.Update(session);
                #region Run this code when tutor close window without end or before auto finished
                if (User.IsInRole("Tutor"))
                {
                    if (session.Ended && session.DueEndDate.HasValue && !session.Course.IsDemoCourse)
                    {
                        bool status = await _ClassSessionService.UpdateCourseStatus(Guid.Parse(session.CourseId.ToString()));
                        var settings = await _SettingService.Get();
                        if (await SessionComplete_UpdateEarnings(session, activeAttendees.ToList()))
                        {
                            await vendorEarningService.TransferPendingVendorEarnings(settings, id);
                        }
                    }
                }
                #endregion
            }
            if (!session.Ended && session.DueEndDate.HasValue)
            {
                await _ClassSessionService.DeleteEventHistory(id, Guid.Parse(userid));
            }

            var sessionAttendee = await _SessionAttendeeService.GetByClassSessionAtendeeId(id, user.Id);
            if (session.Complete == false && session.Course.IsDemoCourse == false && User.IsInRole("Tutor"))
            {
                ViewBag.AllowLiveView = true;
            }
            else
            {
                ViewBag.AllowLiveView = false;
            }
           
            if (user.IsVleUser)
            {
                ViewBag.vleRedirect = _AppSettings.VleUrl+ "/events";
            }
            else
            {
                ViewBag.vleRedirect = null;
            }


            ViewBag.ClassSessionId = session.ClassSessionId;
            ViewBag.UserId = user.Id;
            ViewBag.TutorId = session.OwnerId;
            ViewBag.HubUrl = _HubService.GetDomain(hub == null ? session.Hub.SubDomain : hub.SubDomain);
            ViewBag.StoreSiteUrl = _AppSettings.StoreSiteUrl;

            if (sessionAttendee != null)
            {
                if (!sessionAttendee.Attended)
                {
                    sessionAttendee.Attended = true;
                    sessionAttendee = await _SessionAttendeeService.Update(sessionAttendee);
                }
                ViewBag.SessionAttendeeId = sessionAttendee.SessionAttendeeId;
                ViewBag.GroupId = sessionAttendee.SessionGroupId;
                ViewBag.studentFolderId = sessionAttendee.SessionAttendeeDirectoryId;
                ViewBag.currentUserType = "Student";
                ViewBag.IsLiveViewModeOn = sessionAttendee.IsLiveViewModeOn;

            }
            else
            {
                ViewBag.SessionAttendeeId = null;
                ViewBag.GroupId = null;
                ViewBag.studentFolderId = null;
                ViewBag.currentUserType = "Tutor";
            }
            ViewBag.userName = user.Title+". "+ user.FirstName + ' ' + user.LastName;
            ViewBag.SessionEnded = session.Ended;
            if (user.Id == session.OwnerId) //ML 2020-06-19 - removed as it causes issues when a people keep re-arranging classes
            await _ClassSessionService.CopyFilesFromMasterToStudentFolders(user, session, activeAttendees);

            #region For One to One
            //if (session.IsOneToOne && session.RequiresGoogleAccount == true && User.IsInRole("Tutor"))
            //{
            //    if (activeAttendees.Count == 1)
            //    {
            //        var attendee = activeAttendees.FirstOrDefault();
            //        if (attendee != null)
            //        {
            //            await _ClassSessionService.GetFilesByMasterStudentDirectoryIdAndCopyToAttendeeFolder(user, session, attendee);
            //        }
            //    }
            //}

            #endregion

           


            var profile = Mappings.Mapper.Map<Models.User, DTO.UserProfileComponent>(user);
            ViewBag.UserProfileImageUrl = profile.GoogleProfilePicture;
            ViewBag.Initials = profile.Initials;
            ViewBag.ClassSessionSubscriptionFeatures = featureSet;
            //ViewBag.LiveViewData = JsonSerializer.Serialize(await _ClassSessionService.GetLiveData(session.ClassSessionId)); 
            ViewBag.HasEventHistory = await _ClassSessionService.UserHasEventHistory(id, userid);


            return View();
        }

        public async Task<IActionResult> Twilio(Guid id)
        {
            var session = await _ClassSessionService.GetById(id);
            ViewBag.ClassSessionId = session.ClassSessionId;
            return View();
        }

        public async Task<IActionResult> Complete(Guid id)
        {
            var session = await _ClassSessionService.GetById(id);
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            ViewBag.ClassSessionId = session.ClassSessionId;
            ViewBag.SessionName = session.Name;
            var activeAttendees = GetActiveAttendees(session.SessionAttendees);

            #region  DemoCourse
            if (session.Course.IsDemoCourse && User.IsInRole("Tutor"))
            {
                if (session.OwnerId != user.Id)
                    return Forbid();
                ViewBag.SessionAttendees = activeAttendees;
                return View("TutorComplete");
            }
            #endregion

            var settings = await _SettingService.Get();
            if (User.IsInRole("Tutor"))
            {
                if (await SessionComplete_UpdateEarnings(session, activeAttendees.ToList()))
                {
                    //await vendorEarningService.TransferPendingVendorEarnings(settings);
                    await vendorEarningService.TransferPendingVendorEarnings(settings, id);
                }
            }
            //comment by wizcraft
            //if (User.IsInRole("Tutor") && session.Complete)
            //    return RedirectToRoute("default", new { controller = "Home", action = "Index" });

            if (User.IsInRole("Tutor"))
            {
                if (session.OwnerId != user.Id)
                    return Forbid();
                ViewBag.SessionAttendees = activeAttendees;
                return View("TutorComplete");
            }
            else
            {
                
                if (user.IsVleUser)
                {
                    ViewBag.StoreSiteUrl= _AppSettings.VleUrl+"/events";
                }
                else
                {
                    ViewBag.StoreSiteUrl = _AppSettings.StoreSiteUrl+ "/my";
                }
                
                return View("Complete", session);
            }
        }

        private async Task<bool> SessionComplete_UpdateEarnings(ClassSession session, List<SessionAttendee> activeAttendees)
        {
            // All Attendees have been updated, nothing to do.
            if (activeAttendees.All(x => x.VendorEarningId.HasValue)) return true;

            VendorType vendorType = VendorType.Tutor;
            if (session.Course != null && session.Course.CompanyId.HasValue)
                vendorType = VendorType.Company;

            await LoadClassSessionFeatureSet(session.ClassSessionId);
            List<DTO.CommissionPerStudentTier> commissionPerStudentTiers = featureSet.ToClassSessionFeatures().Admin_CommissionPerStudent_StudentAttendancePerMonthTiers;
            // var soCut = await sessionAttendeeServiceStore.CalcStandingOutCut(session, session.Owner.TutorId.Value, featureSet.ToClassSessionFeatures().Admin_CommissionPerStudent_StudentAttendancePerMonthTiers);
            await sessionAttendeeServiceStore.UpdateStandingOutCut(session, session.Owner.TutorId.Value, activeAttendees, commissionPerStudentTiers);
            return await classSessionServiceStore.CreateVendorEarnings(session, vendorType, activeAttendees);
        }


        public async Task<IActionResult> TwilioTest(Guid id)
        {
            var session = await _ClassSessionService.GetById(id);
            ViewBag.ClassSessionId = session.ClassSessionId;
            return View();
        }

        [HttpPost("complete/{id}")]
        [Authorize(Roles = "Tutor")]
        public async Task<IActionResult> Complete(Guid id, DTO.ClassSessionComplete model)
        {
            if (ModelState.IsValid && User.IsInRole("Tutor"))
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);

                await _ClassSessionService.SendCompletionEmail(id, user.Id, model);

                
                if (user.IsVleUser)
                {
                    return Redirect(_AppSettings.VleUrl+"/events");
                }
                else
                {
                    return Redirect(_AppSettings.StoreSiteUrl + "/tutor");
                }

                
            }
            else
            {
                var session = await _ClassSessionService.GetById(id);
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                ViewBag.ClassSessionId = session.ClassSessionId;
                ViewBag.SessionName = session.Name;

                if (session.Complete)
                {
                    if (user.IsVleUser)
                    {
                        return Redirect(_AppSettings.VleUrl + "/events");
                    }
                    else
                    {
                        return Redirect(_AppSettings.StoreSiteUrl + "/tutor");
                    }
                }
                if (session.OwnerId != user.Id)
                    return Forbid();
                ViewBag.SessionAttendees = session.SessionAttendees;
                return View("TutorComplete", model);
            }
        }

        public async Task<IActionResult> AccountSetupIssue(Guid id)
        {
            ViewBag.ReturnUrl = "https://" + _HttpContext.HttpContext.Request.Host + "/Classroom/Sessions/Main/" + id;
            ViewBag.IdentitySiteUrl = _AppSettings.IdentitySiteUrl;
            return View();
        }

        private async Task LoadClassSessionFeatureSet(Guid classSessionId)
        {



            // 21 Sep changed approach - classSession -> course -> companyId set then get the FeaturesByCompany
            // AND If classSession -> course -> companyId set then get the FeaturesByTutor
            var session = await _ClassSessionService.GetById(classSessionId);

            #region DemoCourse
            if (session.Course.IsDemoCourse)
            {
                featureSet = await _DemoCourseSubscriptionFeature.GetDemoCourseSubscriptionFeature();
                return;
            }
            #endregion

            if (session.Course != null && session.Course.CompanyId.HasValue)
                featureSet = await companySubscriptionFeatureService.GetSubscriptionFeatureSetByCompanyId(
                    session.Course.CompanyId.Value);
            else
                featureSet = await tutorSubscriptionFeatureService.GetSubscriptionFeatureSetByTutorId(
                    session.Owner.TutorId.Value);

            //featureSet = await _ClassSessionSubscriptionFeatureService.GetSubscriptionFeatureSetByClassSessionId(
            //    classSessionId);
        }

        private bool IsRespectingMinutesBeforeEntry(Models.User user, Models.ClassSession session)
        {
            if (session.OwnerId == user.Id) return true; // Tutor can always enter

            var minutesBeforeEntry = featureSet.MinutesBeforeEntry(FeatureArea.Classroom, FeatureContext.ClassroomEntryTime);
            //var minutesToStart = session.StartDate.Subtract(DateTime.UtcNow).TotalMinutes;
            var minutesToStart = session.StartDate.UtcDateTime.Subtract(DateTime.UtcNow).TotalMinutes;

            return (minutesToStart <= minutesBeforeEntry);
        }
        private IList<SessionAttendee> GetActiveAttendees(IList<SessionAttendee> allAttendees)
        {
            return allAttendees.Where(x => !x.Refunded && !x.Removed && !x.IsDeleted).ToList();
        }

    }
}