using System;
using System.Collections.Generic;
using StandingOutStore.Business.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Shared.Mapping;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using StandingOut.Data.Enums;

namespace StandingOutStore.Controllers.api
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/SessionInvites")]
    public class SessionInvitesController : Controller
    {
        private readonly ISessionInviteService _SessionInviteService;
        private readonly UserManager<Models.User> _UserManager;
        public SessionInvitesController(ISessionInviteService sessionInviteService, UserManager<Models.User> userManager)
        {
            _SessionInviteService = sessionInviteService;
            _UserManager = userManager;
        }

        //[HttpGet("getByClassSession/{id}")]
        //[ProducesResponseType(typeof(IEnumerable<DTO.SessionInvite>), 200)]
        //public async Task<IActionResult> GetByClassSession(Guid id)
        //{
        //    var sessionInvites = await _SessionInviteService.GetByClassSession(id);
        //    return Ok(Mappings.Mapper.Map<List<Models.SessionInvite>, List<DTO.SessionInvite>>(sessionInvites));
        //}

        [HttpGet("getByClassSession/{id}")]
        [ProducesResponseType(typeof(IEnumerable<DTO.SessionInvite>), 200)]
        public async Task<IActionResult> GetByClassSession(Guid id)
        {
            string createdBy = string.Empty;
            if (!User.IsInRole("Admin"))
            {
                createdBy = User.Identity.Name;
            }
                var sessionInvites = await _SessionInviteService.GetByClassSession(id, createdBy);
            return Ok(Mappings.Mapper.Map<List<Models.SessionInvite>, List<DTO.SessionInvite>>(sessionInvites));

        }
        [HttpGet("getByCourse/{id}")]
        [ProducesResponseType(typeof(IEnumerable<DTO.SessionInvite>), 200)]
        public async Task<IActionResult> GetByCourse(Guid id)
        {
            var sessionInvites = await _SessionInviteService.GetByCourse(id);
            return Ok(Mappings.Mapper.Map<List<Models.SessionInvite>, List<DTO.SessionInvite>>(sessionInvites));

        }

        [HttpPost("")]
        [ProducesResponseType(typeof(DTO.SessionInvite), 200)]
        public async Task<IActionResult> Post([FromBody] DTO.SessionInvite sessionInvite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = await _SessionInviteService.Create(Mappings.Mapper.Map<DTO.SessionInvite, Models.SessionInvite>(sessionInvite));
            return Ok(Mappings.Mapper.Map<Models.SessionInvite, DTO.SessionInvite>(model));
        }

        [AllowAnonymous]
        [HttpPost("createMultiple")]
        [ProducesResponseType(typeof(IEnumerable<DTO.SessionInvite>), 200)]
        public async Task<IActionResult> Post([FromBody] List<DTO.SessionInvite> sessionInvites)
        {
            if (!ModelState.IsValid)
            {
                return Ok();
            }
            string inviteBy = string.Empty;
            string inviteById = string.Empty;
            if (User.Identity.IsAuthenticated)
            {
                var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
                if (user.UserType == UserRoleType.Company)
                {
                    inviteBy = "Company";
                    inviteById = user.Id;
                }
                else if (user.UserType == UserRoleType.CompanyTutor)
                {
                    inviteBy = "CompanyTutor";
                    inviteById = user.Id;
                }
                else if (user.UserType == UserRoleType.Tutor)
                {
                    inviteBy = "Tutor";
                    inviteById = user.Id;
                }
                else if (user.UserType == UserRoleType.Student)
                {
                    inviteBy = "Student";
                    inviteById = user.Id;
                }
                else if (user.UserType == UserRoleType.Parent)
                {
                    inviteBy = "Parent";
                    inviteById = user.Id;
                }

            }
           
         
            foreach (var item in sessionInvites)
            {
                item.InviteBy = inviteBy;
                item.InviteById = inviteById;
            }

            var sessionInviteModels = Mappings.Mapper.Map<List<DTO.SessionInvite>, List<Models.SessionInvite>>(sessionInvites);

            var models = await _SessionInviteService.Create(sessionInviteModels);

            return Ok(Mappings.Mapper.Map<List<Models.SessionInvite>, List<DTO.SessionInvite>>(models));
        }

        [HttpPost("createBulk")]
        [ProducesResponseType(typeof(DTO.SessionInvite), 200)]
        public async Task<IActionResult> CreateBulk([FromBody] DTO.SessionInvite sessionInvite)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _SessionInviteService.CreateBulk(sessionInvite);
            return Ok();
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _SessionInviteService.Delete(id);
            return Ok();
        }
    }
}
