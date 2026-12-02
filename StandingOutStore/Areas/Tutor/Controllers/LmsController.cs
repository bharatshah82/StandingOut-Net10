using System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using StandingOutStore.Extensions;
using System.Threading.Tasks;
using StandingOut.Business.Services.Interfaces;
using DTO = StandingOut.Data.DTO;
using ISessionAttendeeService = StandingOutStore.Business.Services.Interfaces.ISessionAttendeeService;
using Models = StandingOut.Data.Models;
using StandingOutStore.Business.Services.Interfaces;
using StandingOut.Business.Services;
using StandingOut.Shared;
namespace StandingOutStore.Areas.Tutor.Controllers
{
    [TutorBaseAuth]
    [Area("Tutor")]
    [Authorize]
    [ValidatePlan]
    public class LmsController : Controller
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly ITutorSubscriptionFeatureService _TutorSubscriptionFeatureService;
        private readonly ICompanySubscriptionFeatureService companySubscriptionFeatureService;
        private readonly ICompanyService companyService;
        private readonly Business.Services.Interfaces.ITutorService tutorService;
        private readonly AppSettings _AppSettings;

        public LmsController(UserManager<Models.User> userManager, ISessionAttendeeService sessionAttendeeService,
            IOptions<AppSettings> appSettings,
            ITutorSubscriptionFeatureService tutorSubscriptionFeatureService,
            ICompanySubscriptionFeatureService companySubscriptionFeatureService,
            ICompanyService companyService,
            Business.Services.Interfaces.ITutorService tutorService)
        {
            _UserManager = userManager;
            _SessionAttendeeService = sessionAttendeeService;
            _TutorSubscriptionFeatureService = tutorSubscriptionFeatureService;
            this.companySubscriptionFeatureService = companySubscriptionFeatureService;
            this.companyService = companyService;
            this.tutorService = tutorService;
            _AppSettings = appSettings.Value;
        }


        public async Task<IActionResult> View()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            ViewBag.TutorId = user.TutorId.Value;
            var companyTutor = await tutorService.GetCurrentCompanyTutor(user.TutorId.Value);
            if (companyTutor == null)
            {
                ViewBag.isCompnayTutor = null;
            }
            else {
                ViewBag.LMSUrl = companyTutor.LMSUrl;
            }
            
            return View(user);
        }

        public async Task<IActionResult> Edit()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            ViewBag.tutorId = user.TutorId.Value;
            return View(user);
        }
    }
}