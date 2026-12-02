using StandingOutStore.Business.Services.Interfaces;
using StandingOut.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Mapping = StandingOut.Shared.Mapping;
using System.Linq.Dynamic.Core;
using StandingOut.Shared.Mapping;

namespace StandingOutStore.Business.Services
{
    public class VoucherCodeService : IVoucherCodeService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private bool _Disposed;
        private readonly IHostingEnvironment _Enviroment;
        private readonly AppSettings _AppSettings;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly UserManager<Models.User> _UserManager;
        public VoucherCodeService(IUnitOfWork unitOfWork, IHostingEnvironment hosting, IHttpContextAccessor httpContext, IOptions<AppSettings> appSettings, UserManager<Models.User> userManager)
        {
            _UnitOfWork = unitOfWork;
            _Enviroment = hosting;
            _HttpContext = httpContext;
            _AppSettings = appSettings.Value;
            _UserManager = userManager;

        }
        public void Dispose()
        {
            if (!_Disposed)
            {
                GC.Collect();
            }
        }

        public async Task<Models.VoucherCode> CreateOrUpdateVoucher(DTO.VoucherCode model)
        {
            
            if (model.VoucherCodeId==null)
            {
                var dbModel = Mappings.Mapper.Map<DTO.VoucherCode, Models.VoucherCode>(model);
                await _UnitOfWork.Repository<Models.VoucherCode>().Insert(dbModel);
                return dbModel;
            }
            else
            {
                var dbModel = await _UnitOfWork.Repository<Models.VoucherCode>().GetSingle(x => x.VoucherCodeId == model.VoucherCodeId);
                dbModel.StartDate = model.StartDate;
                dbModel.EndDate = model.EndDate;
                await _UnitOfWork.Repository<Models.VoucherCode>().Update(dbModel);
                return dbModel;
            }
            
        }
        public async Task<DTO.VoucherCode> FindVoucher(DTO.SearchVoucher model)
        {
            var voucher = await _UnitOfWork.Repository<Models.VoucherCode>().GetSingle(x => x.VoucherCodeValue == model.VoucherCode && x.EndDate > DateTime.Now, includeProperties: "Discounts");
            if (voucher != null && voucher.Discounts.Any(x => x.UserId == model.UserId))
            {
                return null;
            }
            return Mappings.Mapper.Map<Models.VoucherCode, DTO.VoucherCode>(voucher);
        }

        public async Task<bool> Delete(Guid VoucherCodeId)
        {
            string includes = "Discounts";
            var dbModel = await _UnitOfWork.Repository<Models.VoucherCode>().GetSingle(x => x.VoucherCodeId == VoucherCodeId, includeProperties: includes);
            if (dbModel != null && dbModel.Discounts.Count==0)
            {
                await _UnitOfWork.Repository<Models.VoucherCode>().Delete(dbModel);
                return true;
            }
            return false;

        }

        public async Task<List<Models.VoucherCode>> VoucherList()
        {
            return await _UnitOfWork.Repository<Models.VoucherCode>().Get();

        }

        public async Task<DTO.PagedList<DTO.VoucherCode>> GetPaged(DTO.SearchModel model)
        {
            string includes = "Discounts";
            IQueryable<Models.VoucherCode> data = _UnitOfWork.Repository<Models.VoucherCode>().GetQueryable(includeProperties: includes);

            if (!string.IsNullOrWhiteSpace(model.Search))
            {
                string search = model.Search.ToLower();
                data = data.Where(o => (o.VoucherCodeValue != null && o.VoucherCodeValue.ToLower().Contains(search)));
            }

            var result = new DTO.PagedList<DTO.VoucherCode>();

            System.Reflection.PropertyInfo prop = typeof(Models.VoucherCode).GetProperty(model.SortType);
            if (prop != null && (model.Order == "ASC" || model.Order == "DESC") && !model.SortType.Trim().Contains(" ")) //These are checks are to reduce the likelyhood of SQL Injection
            {
                data = data.OrderBy($"{model.SortType.Trim().Replace(" ", "")} {model.Order}"); //Sames for these bits
            }
            else
            {
                //perform some manual sorting (if required, this should only be for sub-objects).
            }

            result.Data = Mapping.Mappings.Mapper.Map<List<Models.VoucherCode>, List<DTO.VoucherCode>>(await data.Skip((model.Page - 1) * model.Take).Take(model.Take).ToListAsync());
            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;
            result.Paged.TotalCount = data.Count();

            if (result.Paged.TotalCount > 0)
                result.Paged.TotalPages = (int)Math.Ceiling(Convert.ToDecimal(result.Paged.TotalCount) / Convert.ToDecimal(result.Paged.Take));
            else
                result.Paged.TotalPages = 0;

            return result;
        }

        public async Task<DTO.VoucherCode> GetById(Guid VoucherCodeId)
        {

            var model = await _UnitOfWork.Repository<Models.VoucherCode>().GetSingle(x=>x.VoucherCodeId==VoucherCodeId,includeProperties: "Discounts");
            return Mappings.Mapper.Map<Models.VoucherCode, DTO.VoucherCode>(model);
        }
    }
}
