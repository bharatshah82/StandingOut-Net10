using System;
using System.Collections.Generic;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Threading.Tasks;
using StandingOut.Data.Models;
using Microsoft.AspNetCore.Http;
using StandingOut.Data.DTO;

namespace StandingOutStore.Business.Services.Interfaces
{
    public interface ICommonPublicService
    {
        Task<bool> SendMessage(DTO.EmailModel model);
        Task<bool> UpdateCourse(DTO.UpdateModel model);
        Task<bool> UpdateClassSession(DTO.UpdateModel model);
        Task<List<Models.ErrorLog>> GetErrorLog();
        Task<bool> UpdateStripPlan(DTO.UpdateStripPlanModel model);
        Task<Guid> ConvertUser(DTO.TutorRegister.TutorRegisterBasicInfo model);
        Task<bool> ApproveProfile(Guid Id, string UserType);
        Task<string> CreateVoucher(DTO.VoucherCode model);
        Task<string> GetGmail(DTO.GetGmailModel email);

    }
}
