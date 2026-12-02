using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Shared.Mapping;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Razor.TagHelpers;
using StandingOutStore.Business.Services.Interfaces;
using System.Linq;
using System;
using StandingOut.Data.Enums;

namespace StandingOutStore.ViewComponents
{
    public class IntercomViewComponent : ViewComponent
    {
        private readonly IUserService _UserService;
        private readonly string _IntercomAppId = "qoskikpv";
        private readonly ICompanyService _CompanyService;
        private readonly ITutorService _TutorService;
        private readonly ICourseService _CourseService;

        public IntercomViewComponent(IUserService userService, ICompanyService companyService, ITutorService tutorService,ICourseService courseService)
        {
            _UserService = userService;
            _CompanyService = companyService;
            _TutorService = tutorService;
            _CourseService = courseService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["IntercomAppId"] = _IntercomAppId;
            if (User.Identity.IsAuthenticated)
            {
                #region Old Code
                //var localUser = await _UserService.GetByEmail(User.Identity.Name);
                //var user = Mappings.Mapper.Map<Models.User, DTO.Intercom.IntercomUser>(localUser);
                //ViewData["IntercomName"] = user.Name;
                //ViewData["IntercomEmail"] = user.Email;
                //ViewData["IntercomCreatedAt"] = user.CreatedAt;
                //ViewData["UserId"] = localUser.Id;
                //var company = await _CompanyService.GetByAdminUser(localUser);
                //ViewData["isCompany"] = company != null && company.AdminUserId == localUser.Id;
                //ViewData["isTutor"] = localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false;
                //ViewData["isParent"] = localUser.IsParent && !(localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false) && !(company != null && company.AdminUserId == localUser.Id);
                //ViewData["isStudent"] = !localUser.IsParent && !(localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false) && !(company != null && company.AdminUserId == localUser.Id);
                #endregion

                #region New Code
                var localUser = await _UserService.GetByEmail(User.Identity.Name);
                if (localUser!=null)
                {
                    var user = Mappings.Mapper.Map<Models.User, DTO.Intercom.IntercomUser>(localUser);
                    var existingLogins = await _UserService.GetUserLoginInfo(localUser.Id);
                    var isGooleLinked = existingLogins.Any(o => o.LoginProvider == "Google");
                    ViewData["IntercomName"] = user.Name;
                    ViewData["IntercomEmail"] = user.Email;
                    ViewData["IntercomCreatedAt"] = user.CreatedAt;
                    ViewData["UserId"] = localUser.Id;
                    var company = await _CompanyService.GetByAdminUser(localUser);
                    ViewData["isCompany"] = company != null && company.AdminUserId == localUser.Id;
                    ViewData["isTutor"] = localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false;
                    ViewData["isParent"] = localUser.IsParent && !(localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false) && !(company != null && company.AdminUserId == localUser.Id);
                    ViewData["isStudent"] = !localUser.IsParent && !(localUser.TutorId.HasValue && localUser.Tutor.IsDeleted == false) && !(company != null && company.AdminUserId == localUser.Id);
                    ViewData["isGoogle"] = isGooleLinked;
                    //ViewData["signedUpDate"] = localUser.CreatedDate.Value.Ticks.ToString();
                    ViewData["signedUpDate"] = localUser.CreatedDate.Value.ToString("dd/MM/yyyy");



                    if (localUser.TutorId.HasValue)
                    {
                        DTO.UserIntercom userIntercom = await _UserService.UserIntercomDetail(false, (Guid)localUser.TutorId, localUser.Id);
                        ViewData["isApproved"] = localUser.Tutor.ProfileApprovalStatus == TutorApprovalStatus.Approved ? true : false;
                        ViewData["isDBSCertified"] = localUser.Tutor.DbsApprovalStatus == TutorApprovalStatus.Approved ? true : false;
                        ViewData["lastCourseCreated"] = userIntercom.LastCourseCreated;
                        ViewData["lastClassroomSession"] = userIntercom.LastClassroomSession;
                        ViewData["lastDemoClassroom"] = userIntercom.LastDemoClassroom;
                        var getTutorCompany = await _TutorService.GetTutorCompany((Guid)localUser.TutorId);
                        if (getTutorCompany == null)
                        {
                            // In case of Normal Tutor
                            var subscription = await _TutorService.GetActiveSubscription((Guid)localUser.TutorId);
                            ViewData["subscription"] = subscription != null ? subscription.SubscriptionName : "";
                        }
                        else if (getTutorCompany != null)
                        {
                            //In case of Company Tutor
                            var subscription = await _CompanyService.GetActiveSubscription(getTutorCompany.CompanyId);
                            ViewData["subscription"] = subscription != null ? subscription.SubscriptionName : "";
                        }
                    }
                    else if (company != null && company.AdminUserId == localUser.Id)
                    {
                        //In case of Company

                        DTO.UserIntercom userIntercom = await _UserService.UserIntercomDetail(true, company.CompanyId, localUser.Id);
                        ViewData["isApproved"] = company.ProfileApprovalStatus == TutorApprovalStatus.Approved ? true : false;
                        ViewData["lastCourseCreated"] = userIntercom.LastCourseCreated;
                        var subscription = await _CompanyService.GetActiveSubscription(company.CompanyId);
                        ViewData["subscription"] = subscription != null ? subscription.SubscriptionName : "";
                    }
                    //else
                    //{
                    //    ViewData["subscription"] = "";
                    //    ViewData["isApproved"] = false;
                    //    ViewData["isDBSCertified"] = false;
                    //} 
                }

                #endregion
                return View();
            }
            else
                return View();
        }
    }
}
