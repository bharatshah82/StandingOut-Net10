using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StandingOutStore.Business.Services.Interfaces;
using StandingOutStore.Extensions;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using StandingOut.Data.Enums;
using System.Linq;

namespace StandingOutStore.Areas.Admin.Controllers
{
    // ####################
    // TODO amend for Company Settings and Account 
    // ####################





    [Area("Admin")]
    [Authorize]
    //[CompanyBaseAuth]
    public class AccountController : Controller
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly ITutorService _TutorService;
        private readonly IStripeService _StripeService;
        private readonly IUserService _UserService;

        public AccountController(UserManager<Models.User> userManager, ITutorService tutorService, IStripeService stripeService, IUserService userService)
        {
            _UserManager = userManager;
            _TutorService = tutorService;
            _StripeService = stripeService;
            _UserService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            var existingLogins = await _UserService.GetUserLoginInfo(user.Id);
            ViewBag.HasGoogleAccountLinked = existingLogins.Any(o => o.LoginProvider == "Google");
            return View();
        }

        public async Task<IActionResult> Account()
        {
            return View(null);
        }

        public async Task<IActionResult> SubscriptionIssue()
        {
            return View(null);
        }

        public async Task<IActionResult> Subscription()
        {
            return View();
        }

        public async Task<IActionResult> Prices()
        {
            return View(null);
        }

        public async Task<IActionResult> Cancel()
        {
            return View(null);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(DTO.TutorCancel model)
        {
            return View(null);
        }

        public async Task<IActionResult> Payout(bool error = false, bool? success = null)
        {
            return View(null);
        }

        public async Task<IActionResult> PayoutRedirect()
        {
            return View(null);
        }

        public async Task<IActionResult> PayoutOAuth(string code, string state)
        {
            return View(null);
        }

        public async Task<IActionResult> ChangePassword()
        {
            return View(null);
        }

        public async Task<IActionResult> LinkAccount()
        {
            return View(null);
        }
    }

}