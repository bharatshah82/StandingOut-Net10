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
using System.IO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using StandingOutStore.Business.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using StandingOut.Data.DTO;
using sossi = StandingOut.Shared.SOSharedServices.Interfaces;

namespace StandingOutStore.Controllers.api
{
    [Produces("application/json")]
    [Route("api/CommonPublic")]
    public class CommonPublicController : ControllerBase
    {
        private readonly ICommonPublicService _CommonPublicService;
        private IWebHostEnvironment _hostingEnvironment;
        private sossi.IPayAsYouGoService _payAsYouGoService;
        public CommonPublicController(ICommonPublicService commonPublicService, IWebHostEnvironment environment, sossi.IPayAsYouGoService payAsYouGoService)
        {
            _CommonPublicService = commonPublicService;
            _hostingEnvironment = environment;
            _payAsYouGoService= payAsYouGoService;

        }

        [HttpPost("sendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] DTO.EmailModel model)
        {
            var returnObject = await _CommonPublicService.SendMessage(model);
            return Ok(returnObject);
        }

        //This code for testing purpose on https://test.2utoring.com/
        #region Testing Code

        [HttpPost("createvoucher")]
        public async Task<IActionResult> CreateVoucher([FromBody] DTO.VoucherCode model)
        {
            var returnObject = await _CommonPublicService.CreateVoucher(model);
            return Ok(returnObject);
        }
        [HttpPost("getgmail")]
        public async Task<IActionResult> GetGmail([FromBody] DTO.GetGmailModel email)
        {
            var result = await _CommonPublicService.GetGmail(email);
            return Ok(result);
        }
        //[HttpPost("updateCourse")]
        //public async Task<IActionResult> UpdateCourse([FromBody] DTO.UpdateModel model)
        //{
        //    var returnObject = await _CommonPublicService.UpdateCourse(model);
        //    return Ok(returnObject);
        //}
        //[HttpPost("updateClassSession")]
        //public async Task<IActionResult> UpdateClassSession([FromBody] DTO.UpdateModel model)
        //{
        //    var returnObject = await _CommonPublicService.UpdateClassSession(model);
        //    return Ok(returnObject);
        //}

        [HttpGet("getErrorLog")]
        public async Task<IActionResult> GetErrorLog()
        {
            var returnObject = await _CommonPublicService.GetErrorLog();
            return Ok(returnObject);
        }

        //[HttpPost("convertUser")]
        //public async Task<Guid> ConvertUser([FromBody]  DTO.TutorRegister.TutorRegisterBasicInfo model)
        //{
        //    return await _CommonPublicService.ConvertUser(model);
        //}

        [HttpGet("approveProfile")]
        public async Task<IActionResult> ApproveProfile([FromQuery] string type, Guid id)
        {
            bool status = await _CommonPublicService.ApproveProfile(id, type);
            return Ok(status);
        }
       
       
        #endregion

    }
}

