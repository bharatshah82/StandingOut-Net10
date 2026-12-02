using StandingOut.Data.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;

namespace StandingOut.Shared.SOSharedServices.Interfaces
{
    public interface IPayAsYouGoService
    {
        Task<Models.ClassSession> UpdateSessionForBilling(Models.ClassSession currentSession);
        Task<List<TutorBillingGroupDto>> CalculateLast7DaysBillingAsync(double hr);
        Task MarkSessionsAsPaidAsync(List<Guid> classSessionIds);
    }
}
