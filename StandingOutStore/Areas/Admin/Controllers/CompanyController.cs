using StandingOutStore.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StandingOutStore.Extensions;
using StandingOut.Shared.Helpers.AzureFileHelper;
using Microsoft.AspNetCore.Identity;
using StandingOut.Data;
using Microsoft.Extensions.Options;


namespace StandingOutStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Super Admin")]
    [CompanyBaseAuth]
    public class CompanyController : NewBaseController
    {
        private readonly IDashboardService _DashboardService;
        private readonly ICompanyService companyService;
        private readonly IAzureFileHelper azureFileHelper;
        private readonly UserManager<StandingOut.Data.Models.User> userManager;
        private readonly IOptions<AppSettings> appSettings;

        public CompanyController(IDashboardService dashboardService, ICompanyService companyService,
            IAzureFileHelper azureFileHelper, UserManager<StandingOut.Data.Models.User> userManager,
            IOptions<AppSettings> appSettings) :base(userManager, appSettings)
        {
            _DashboardService = dashboardService;
            this.companyService = companyService;
            this.azureFileHelper = azureFileHelper;
            this.userManager = userManager;
            this.appSettings = appSettings;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
