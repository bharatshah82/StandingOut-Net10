using Google.Apis.Discovery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Business.Services;
using StandingOut.Business.Services.Interfaces;
using StandingOut.Data;
using StandingOut.Data.DTO;
using StandingOut.Shared;
using StandingOutStore.Business.Services;
using StandingOutStore.Business.Services.Interfaces;
using StandingOutStore.Extensions;
using System;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Controllers.api
{
    [Produces("application/json")]
    [Route("api/subscriptionFeatures")]
    public class SubscriptionFeaturesController : NewBaseController
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly IOptions<AppSettings> appSettings;
        private readonly ICompanyService _CompanyService;
        private readonly ISubscriptionFeatureService subscriptionFeatureService;
        private readonly Business.Services.Interfaces.ITutorService tutorService;
        private readonly Business.Services.Interfaces.ICompanyTutorService companyTutorService;

        public SubscriptionFeaturesController(UserManager<Models.User> userManager,
            IOptions<AppSettings> appSettings,
            ICompanyService companyService,
            ISubscriptionFeatureService subscriptionFeatureService,
            Business.Services.Interfaces.ITutorService tutorService,
            Business.Services.Interfaces.ICompanyTutorService companyTutorService
            )
            : base(userManager, appSettings, companyService)
        {
            _UserManager = userManager;
            this.appSettings = appSettings;
            _CompanyService = companyService;
            this.subscriptionFeatureService = subscriptionFeatureService;
            this.tutorService = tutorService;
            this.companyTutorService = companyTutorService;
        }

        [ProducesResponseType(typeof(ClassSessionFeatures), 200)]
        [HttpGet("getSubscriptionFeatures")]
        public async Task<IActionResult> GetSubscriptionFeatures()
        {
            SubscriptionFeatureSet featureSet = null;
            if (Caller.UserType=="Company")
            {
                //Company
                var subfeatures = await subscriptionFeatureService.GetSubscriptionFeaturesForCompany(Caller.CurrentUserCompany.CompanyId);
                featureSet = new SubscriptionFeatureSet(subfeatures);
            }
            else if (Caller.UserType=="CompanyTutor")
            {
                var CT = await companyTutorService.GetTutorCompany(Guid.Parse(Caller.CurrentUser.TutorId.ToString()));
                if (CT != null)
                {
                    //"For CompanyTutor"
                    var subfeatures = await subscriptionFeatureService.GetSubscriptionFeaturesForCompany(CT.CompanyId);
                    featureSet = new SubscriptionFeatureSet(subfeatures);
                }
            }
            if (Caller.UserType == "Tutor")
            {
                Guid.Parse(Caller.CurrentUser.TutorId.ToString());
                var subfeatures = await subscriptionFeatureService.GetSubscriptionFeaturesForTutor(Guid.Parse(Caller.CurrentUser.TutorId.ToString()));
                featureSet = new SubscriptionFeatureSet(subfeatures);
            }
            return Ok(featureSet.ToClassSessionFeatures());
        }


        [ProducesResponseType(typeof(ClassSessionFeatures), 200)]
        [HttpGet("getSubscriptionFeatures/{subscriptionId}")]
        public async Task<IActionResult> GetSubscriptionFeatures(Guid subscriptionId)
        {
            var subfeatures = await subscriptionFeatureService.GetSubscriptionFeatures(subscriptionId);
            var featureSet = new SubscriptionFeatureSet(subfeatures);
            return Ok(featureSet.ToClassSessionFeatures());
        }

        [Authorize]
        [ProducesResponseType(typeof(Models.Subscription), 200)]
        [HttpGet("getActiveSubscription")]
        public async Task<IActionResult> GetActiveSubscription()
        {
            Models.Subscription subs = null;
            if (Caller.IsAdmin && Caller.CurrentUserCompany != null)
                subs = await _CompanyService.GetActiveSubscription(Caller.CurrentUserCompany.CompanyId);
            else if (Caller.IsTutor && Caller.CurrentUser?.TutorId != null)
                subs = await tutorService.GetActiveSubscription(Caller.CurrentUser.TutorId.Value);

            return Ok(subs);
        }
    }
}