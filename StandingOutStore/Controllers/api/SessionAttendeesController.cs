
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using StandingOut.Data;
using StandingOut.Shared.Mapping;
using StandingOutStore.Business.Services.Interfaces;
using StandingOutStore.Extensions;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Controllers.api
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/SessionAttendees")]
    public class SessionAttendeesController : NewBaseController
    {
        private readonly ISessionAttendeeService _SessionAttendeeService;
        public SessionAttendeesController(ISessionAttendeeService sessionAttendeeService, UserManager<Models.User> userManager, IOptions<AppSettings> appSettings, ICompanyService companyService) : base(userManager, appSettings, companyService)
        {
            _SessionAttendeeService = sessionAttendeeService;

        }

        //[HttpGet("getUniqueByOwner/{id}/{cid}")]
        //[ProducesResponseType(typeof(DTO.ClassSession), 200)]
        //public async Task<IActionResult> GetUniqueByOwner(string id, Guid cid)
        //{
        //    var sessionAttendees = await _SessionAttendeeService.GetUniqueByOwner(id, cid);
        //    return Ok(Mappings.Mapper.Map<List<Models.SessionAttendee>, List<DTO.SessionAttendee>>(sessionAttendees));
        //}

        [HttpGet("getUniqueByOwner/{classSessionOwnerId}/{courseId}")]
        [ProducesResponseType(typeof(DTO.ClassSession), 200)]
        public async Task<IActionResult> GetUniqueByOwner(string classSessionOwnerId, Guid courseId)
        {
            Guid companyId = Guid.Empty;
            string createdBy = string.Empty;
            if (User.IsInRole("Admin"))
            {
               companyId= Caller.CurrentUserCompany.CompanyId;
            }
            var sessionAttendees = await _SessionAttendeeService.GetUniqueByOwner(classSessionOwnerId, courseId, companyId,Caller.CurrentUser.Id);
            return Ok(Mappings.Mapper.Map<List<Models.SessionAttendee>, List<DTO.SessionAttendee>>(sessionAttendees));
        }

        [HttpPost("Paged/{classSessionId}")]
        [ProducesResponseType(typeof(DTO.PagedList<DTO.ClassSession>), 200)]
        public async Task<IActionResult> Paged(Guid classSessionId, [FromBody]DTO.SearchModel model)
        {
            var sessionAttendees = await _SessionAttendeeService.GetPaged(model, classSessionId);
            return Ok(sessionAttendees);
        }

        [HttpGet("remove/{classSessionId}/{sessionAttendeeId}")]
        [ProducesResponseType(typeof(DTO.ClassSession), 200)]
        public async Task<IActionResult> Remove(Guid classSessionId, Guid sessionAttendeeId)
        {
            await _SessionAttendeeService.Remove(classSessionId, sessionAttendeeId);
            return Ok();
        }

        [HttpGet("undoRemove/{classSessionId}/{sessionAttendeeId}")]
        [ProducesResponseType(typeof(DTO.ClassSession), 200)]
        public async Task<IActionResult> UndoRemove(Guid classSessionId, Guid sessionAttendeeId)
        {
            await _SessionAttendeeService.UndoRemove(classSessionId, sessionAttendeeId);
            return Ok();
        }

        [HttpGet("refund/{classSessionId}/{sessionAttendeeId}")]
        [ProducesResponseType(typeof(DTO.ClassSession), 200)]
        public async Task<IActionResult> Refund(Guid classSessionId, Guid sessionAttendeeId)
        {
            var result = await _SessionAttendeeService.Refund(classSessionId, sessionAttendeeId);
            return Ok(result);
        }

        [HttpGet("refundStudent/{classSessionId}/{sessionAttendeeId}")]
        [ProducesResponseType(typeof(DTO.ClassSession), 200)]
        public async Task<IActionResult> RefundStudentInitiated(Guid classSessionId, Guid sessionAttendeeId)
        {
            var result = await _SessionAttendeeService.Refund(classSessionId, sessionAttendeeId, true);
            return Ok(result);
        }


        #region this is cancel lesson and refund service code for testing
        //[AllowAnonymous]
        //[HttpGet("RefundInitiated")]
        //public async Task<IActionResult> RefundInitiated()
        //{
        //    await _SessionAttendeeService.RefundInitiated();
        //    return Ok(true);
        //} 
        #endregion
    }
}