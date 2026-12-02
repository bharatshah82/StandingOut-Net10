using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using StandingOut.Data.Models;
using StandingOut.Shared;

namespace StandingOutStore.Business.Services.Interfaces
{
    public interface IDemoCourseSubscriptionFeature
    {
        Task<SubscriptionFeatureSet> GetDemoCourseSubscriptionFeature();
    }
}
