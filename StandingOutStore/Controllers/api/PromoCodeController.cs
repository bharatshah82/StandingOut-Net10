using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StandingOut.Data.Enums;
using StandingOut.Shared.Mapping;
using StandingOutStore.Business.Services.Interfaces;
using System.Threading.Tasks;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Controllers.api
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/PromoCode")]
    public class PromoCodeController : Controller
    {
        private readonly IPromoCodeService _PromoCodeService;
        private readonly IVoucherCodeService _VoucherCodeService;
        private readonly UserManager<Models.User> _UserManager;
        public PromoCodeController(IPromoCodeService promoCodeService, IVoucherCodeService voucherCodeService, UserManager<Models.User> userManager)
        {
            _PromoCodeService = promoCodeService;
            _VoucherCodeService = voucherCodeService;
            _UserManager = userManager;
        }

        [HttpPost("find")]
        [ProducesResponseType(typeof(DTO.PromoCode), 200)]
        public async Task<IActionResult> Get([FromBody]DTO.PromoCode model)
        {
            var promoCode = await _PromoCodeService.GetByName(model.Name);
            if (promoCode == null || (promoCode.MaxUses.HasValue && promoCode.MaxUses.Value <= await _PromoCodeService.GetUses(promoCode.PromoCodeId)))
                return Ok(null);
            return Ok(Mappings.Mapper.Map<Models.PromoCode, DTO.PromoCode>(promoCode));
        }
        [HttpPost("findVoucher")]
        [ProducesResponseType(typeof(DTO.SearchVoucher), 200)]
        public async Task<IActionResult> FindVoucher([FromBody] DTO.SearchVoucher model)
        {
            DTO.VoucherCode voucher = null;
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            if(user.UserType == UserRoleType.Student || user.UserType==UserRoleType.Parent)
            {
                model.UserId = user.Id;
                voucher = await _VoucherCodeService.FindVoucher(model);
            }

            if (voucher == null)
                return Ok(null);
            return Ok(voucher);
        }
    }
}