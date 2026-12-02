
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Shared.Mapping;
using StandingOutStore.Extensions;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace StandingOutStore.Controllers.api
{
    [Authorize(Roles = "Super Admin")]
    [Produces("application/json")]
    [Route("api/Voucher")]
    public class VoucherController : NewBaseController
    {
        private readonly UserManager<Models.User> _UserManager;
        private readonly IVoucherCodeService _voucherCodeService;
        public VoucherController(IVoucherCodeService voucherCodeService, UserManager<Models.User> userManager, IOptions<AppSettings> appSettings, ICompanyService companyService) : base(userManager, appSettings, companyService)
        {
            _UserManager = userManager;
            _voucherCodeService = voucherCodeService;
        }


        [HttpPost("Paged")]
        [ProducesResponseType(typeof(DTO.PagedList<DTO.VoucherCode>), 200)]
        public async Task<IActionResult> Paged([FromBody]DTO.SearchModel model)
        {
            var list = await _voucherCodeService.GetPaged(model);
            return Ok(list);
        }


        [HttpPost("")]
        [ProducesResponseType(typeof(DTO.VoucherCode), 200)]
        public async Task<IActionResult> Post([FromBody] DTO.VoucherCode model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var returnModel = await _voucherCodeService.CreateOrUpdateVoucher(model);
            return Ok(Mappings.Mapper.Map<Models.VoucherCode, DTO.VoucherCode>(returnModel));
        }

       
        [HttpGet("getById/{id}")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<IActionResult> GetById(Guid id)
        {
            var model = await _voucherCodeService.GetById(id);
            return Ok(model);
        }


        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<IActionResult> Delete(Guid id)
        {
            return Ok(await _voucherCodeService.Delete(id));
        }
    }
}