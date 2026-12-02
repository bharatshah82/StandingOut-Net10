using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Business.Services.Interfaces;
using StandingOut.Data;
using Models = StandingOut.Data.Models;

namespace StandingOut.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly IClassSessionService _ClassSessionService;
        private readonly ISettingService _SettingService;
        private readonly AppSettings _AppSettings;

        public HomeController(UserManager<Models.User> userManager, IClassSessionService classSessionService, ISettingService settingService, IOptions<AppSettings> appSettings)
        {
            _UserManager = userManager;
            _ClassSessionService = classSessionService;
            _SettingService = settingService;
            _AppSettings = appSettings.Value;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            if (user != null && user.IsVleUser)
            {
                return RedirectPermanent(_AppSettings.VleUrl + "/events");
            }
            else
            {
                return RedirectPermanent(_AppSettings.StoreSiteUrl + "/tutor");
            }

        }
    }
}
