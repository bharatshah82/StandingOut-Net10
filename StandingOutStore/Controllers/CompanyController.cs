using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using StandingOut.Data.Enums;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace StandingOutStore.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ICompanyService _CompanyService;
        private readonly UserManager<StandingOut.Data.Models.User> _UserManager;
        private readonly ITutoringPlanService _TutoringPlanService;
        private readonly AppSettings _AppSettings;
        private readonly IStripePlanService _StripePlanService;
        public CompanyController(ICompanyService companyService, UserManager<StandingOut.Data.Models.User> userManager, ITutoringPlanService tutoringPlanService, IOptions<AppSettings> appSettings, IStripePlanService stripePlanService)
        {
            _CompanyService = companyService;
            _UserManager = userManager;
            _TutoringPlanService = tutoringPlanService;
            _AppSettings = appSettings.Value;
            _StripePlanService = stripePlanService;
        }

        // Route is company/{urlslug} (see startup.cs)
        //public async Task<IActionResult> View(string urlSlug)
        //{
        //    var company = await _CompanyService.GetByUrlSlug(urlSlug);
        //    if (company != null)
        //    {
        //        ViewBag.CompanyId = company.CompanyId;
        //        return View();
        //    } else
        //    {
        //        return NotFound();
        //    }
        //}
        public async Task<IActionResult> View(Guid id)
        {
            var company = await _CompanyService.GetById(id);
            if (!User.Identity.IsAuthenticated)
            {

                if (company.ProfileApprovalStatus == TutorApprovalStatus.Approved)
                {
                    ViewBag.CompanyId = id;
                    return View();
                }
                else
                {
                    ViewBag.CompanyId = null;
                    return RedirectToRoute("Default", new { controller = "Home", action = "Index" });
                }
            }
            else
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                if (user.Id == company.AdminUserId)
                {
                    ViewBag.CompanyId = id;
                    return View();
                }
                else if(User.IsInRole("Super Admin"))
                {
                    ViewBag.CompanyId = id;
                    return View();
                }
                else
                {
                    ViewBag.CompanyId = null;
                    return RedirectToRoute("Default", new { controller = "Home", action = "Index" });
                }
                //else if (company.ProfileApprovalStatus == TutorApprovalStatus.Approved && user.Id != company.AdminUserId)
                //{
                //    ViewBag.CompanyId = id;
                //    return View();
                //}
                //else
                //{
                //    ViewBag.CompanyId = null;
                //    return RedirectToRoute("Default", new { controller = "Home", action = "Index" });
                //}


            }

        }

        public async Task<IActionResult> OverView()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            ViewBag.IdentitySiteUrl = _AppSettings.IdentitySiteUrl;
            ViewBag.SubscriptionList = await _TutoringPlanService.GetSubscription();
            var stripePlans = await _StripePlanService.Get();
            return View(stripePlans);
        }
        public async Task<IActionResult> HowItWorks()
        {
            ViewBag.MainSiteUrl = _AppSettings.MainSiteUrl;
            ViewBag.IdentitySiteUrl = _AppSettings.IdentitySiteUrl;
            ViewBag.SubscriptionList = await _TutoringPlanService.GetSubscription();
            var stripePlans = await _StripePlanService.Get();
            return View(stripePlans);
        }
        public async Task<IActionResult> JoinAsTutor()
        {
            return View();
        }
    }
}
