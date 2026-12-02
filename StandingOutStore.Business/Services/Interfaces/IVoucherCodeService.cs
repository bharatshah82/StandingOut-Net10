using System;
using System.Collections.Generic;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Threading.Tasks;
using StandingOut.Data.DTO.CompanyRegister;
using StandingOut.Data.Models;
using Microsoft.AspNetCore.Http;

namespace StandingOutStore.Business.Services.Interfaces
{
    public interface IVoucherCodeService : IDisposable
    {
        Task<Models.VoucherCode> CreateOrUpdateVoucher(DTO.VoucherCode model);
        Task<DTO.VoucherCode> FindVoucher(DTO.SearchVoucher model);
        Task<DTO.VoucherCode> GetById(Guid VoucherCodeId);
        Task<bool> Delete(Guid VoucherCodeId);
        Task<DTO.PagedList<DTO.VoucherCode>> GetPaged(DTO.SearchModel model);
    }
}
