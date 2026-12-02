using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StandingOut.Data;
using StandingOut.Shared;
using StandingOutStore.Business.Services.Interfaces;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Business.Services
{
   
    public class DemoCourseSubscriptionFeature: IDemoCourseSubscriptionFeature
    {
        private readonly IUnitOfWork _UnitOfWork;
        public DemoCourseSubscriptionFeature( IUnitOfWork unitOfWork ,ISubscriptionFeatureService subscriptionFeatureService)
        {
            _UnitOfWork = unitOfWork;
        }

        public async Task<SubscriptionFeatureSet> GetDemoCourseSubscriptionFeature()
        {
            // A4520A7C-AD29-4E53-B55E-76B564FAFFEE this is professional subscription id
            var subscriptionFeatures = await _UnitOfWork.Repository<Models.SubscriptionFeature>()
               .Get(x => x.SubscriptionId == Guid.Parse("A4520A7C-AD29-4E53-B55E-76B564FAFFEE"),
                   includeProperties: "Feature, Subscription");
            var featureSet = new SubscriptionFeatureSet(subscriptionFeatures);
            return featureSet;
        }

    }
}
