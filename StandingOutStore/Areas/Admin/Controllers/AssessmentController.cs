using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StandingOutStore.Extensions;
using Microsoft.AspNetCore.Identity;
using StandingOut.Data;
using Microsoft.Extensions.Options;

namespace StandingOutStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [CompanyBaseAuth]
    [ValidatePlan]
    public class AssessmentController : NewBaseController
    {
       
        private readonly UserManager<StandingOut.Data.Models.User> userManager;
        private readonly IOptions<AppSettings> appSettings;

        public AssessmentController(UserManager<StandingOut.Data.Models.User> userManager,IOptions<AppSettings> appSettings) : base(userManager, appSettings)
        {
            this.userManager = userManager;
            this.appSettings = appSettings;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
