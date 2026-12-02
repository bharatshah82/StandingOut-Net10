using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Infrastructure;
using StandingOut.Data.Enums;
using StandingOutStore.Business.Services;
using StandingOutStore.Business.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DTO = StandingOut.Data.DTO;
using Models = StandingOut.Data.Models;

namespace StandingOutStore.Controllers.api
{
    [Authorize]
    [Produces("application/json")]
    [Route("api/SessionDocuments")]
    public class SessionDocumentsController : Controller
    {
        private readonly ISessionDocumentService _SessionDocumentService;
        private readonly ISessionAttendeeService _SessionAttendeeService;
        private readonly UserManager<Models.User> _UserManager;
        private readonly IAssessmentService _AssessmentService;
        public SessionDocumentsController(ISessionDocumentService sessionDocumentService, ISessionAttendeeService sessionAttendeeService,
            UserManager<Models.User> userManager, IAssessmentService assessmentService)
        {
            _SessionDocumentService = sessionDocumentService;
            _SessionAttendeeService = sessionAttendeeService;
            _UserManager = userManager;
            _AssessmentService = assessmentService;
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("getMasterFiles/{classSessionId}")]
        [ProducesResponseType(typeof(Google.Apis.Drive.v3.Data.FileList), 200)]
        public async Task<IActionResult> GetMasterFiles(Guid classSessionId)
        {
            var files = await _SessionDocumentService.GetMasterFiles(classSessionId);
            return Ok(files);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("{type}/files/{classSessionId}")]
        [ProducesResponseType(typeof(Google.Apis.Drive.v3.Data.FileList), 200)]
        public async Task<IActionResult> GetFiles(Guid classSessionId, MaterialFileType type)
        {
            var files = await _SessionDocumentService.GetFiles(classSessionId, type);
            return Ok(files);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpPost("upload/{classSessionId}")]
        [ProducesResponseType(typeof(Google.Apis.Drive.v3.Data.File), 200)]
        public async Task<IActionResult> Post(ICollection<IFormFile> file, Guid classSessionId)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var model = await _SessionDocumentService.UploadToMaster(classSessionId, file.First());
            return Ok(model);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpPost("{type}/upload/{classSessionId}")]
        [ProducesResponseType(typeof(Google.Apis.Drive.v3.Data.File), 200)]
        public async Task<IActionResult> PostByType(ICollection<IFormFile> file, Guid classSessionId, MaterialFileType type)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var model = new List<Google.Apis.Drive.v3.Data.File>();
            if (file.Count > 0)
                foreach (var item in file)
                {
                    Google.Apis.Drive.v3.Data.File res = await _SessionDocumentService.UploadTo(classSessionId, item, type);
                    model.Add(res);
                }


            return Ok(model);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpDelete("{classSessionId}/{fileId}")]
        [ProducesResponseType(typeof(Google.Apis.Drive.v3.Data.File), 200)]
        public async Task<IActionResult> Delete(Guid classSessionId, string fileId)
        {
            await _SessionDocumentService.Delete(classSessionId, fileId);
            await _SessionDocumentService.DeleteGoogleFilePermissions(classSessionId, fileId);
            await _AssessmentService.RemoveAssessmentTagByFileId(fileId);
            return Ok();
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("attendees/{classSessionId}")]
        [ProducesResponseType(typeof(List<DTO.SessionAttendeeFileUploader>), 200)]
        public async Task<IActionResult> GetAttendeesForFileUpload(Guid classSessionId)
        {
            var model = await _SessionAttendeeService.GetForFileUpload(classSessionId);
            return Ok(model);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpPatch("attendees/{classSessionId}")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<IActionResult> UpdatePermissions(Guid classSessionId, [FromBody] DTO.SessionAttendeeFileUploaderComplete model)
        {
            if (model.FileIds.Count == 0 || model.SessionAttendees.Count == 0)
                return BadRequest();

            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            await _SessionDocumentService.UpdatePermissions(classSessionId, user, model.FileIds, model.SessionAttendees);
            return Ok();
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpPatch("shareFile/{classSessionId}")]
        public async Task<IActionResult> ShareFile(Guid classSessionId, [FromBody] DTO.SessionAttendeeFileUploaderComplete model)
        {
            if (model.FileIds.Count == 0 || model.SessionAttendees.Count == 0)
                return BadRequest();
            if (!User.IsInRole("Tutor"))
                return BadRequest();

            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            await _SessionDocumentService.ShareFile(classSessionId, user, model.FileIds, model.SessionAttendees);
            return Ok();
        }


        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("sendRequestToLinkGoogleAccount/{sessionAttendeeId}")]
        [ProducesResponseType(typeof(List<DTO.SessionAttendeeFileUploader>), 200)]
        public async Task<IActionResult> SendRequestToLinkGoogleAccount(Guid sessionAttendeeId)
        {
            var model = await _SessionDocumentService.SendRequestToLinkGoogleAccount(sessionAttendeeId);
            return Ok(model);
        }
        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("getGoogleFilePermission/{classSessionId}/{fileId}")]
        [ProducesResponseType(typeof(List<DTO.GoogleFilePermission>), 200)]
        public async Task<IActionResult> GetGoogleFilePermission(Guid classSessionId, string fileId)
        {
            var model = await _SessionDocumentService.GetGoogleFilePermissions(classSessionId, fileId);
            return Ok(model);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpPost("upsertAssessmentTag")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> UpsertAssessmentTag([FromBody] DTO.AssessmentTag tag)
        {
            var result = await _AssessmentService.UpsertAssessmentTag(tag);
            return Ok(result);
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("getAssessmentTagById/{id}")]
        [ProducesResponseType(typeof(DTO.AssessmentTag), 200)]
        public async Task<IActionResult> GetAssessmentTag(Guid id)
        {
            var tag = await _AssessmentService.GetAssessmentTagById(id);
            if (tag != null)
            {
                var assessmentTag = StandingOut.Shared.Mapping.Mappings.Mapper.Map<Models.AssessmentTag, DTO.AssessmentTag>(tag);
                return Ok(assessmentTag);
            }
            return NotFound();
        }

        [Authorize(Roles = "Tutor, Admin")]
        [HttpGet("getAssessmentTag/{classSessionId}/{type}")]
        [ProducesResponseType(typeof(List<DTO.AssessmentTag>), 200)]
        public async Task<IActionResult> GetAssessmentTag(Guid classSessionId, string type)
        {
            var tages = await _AssessmentService.GetAssessmentTags(classSessionId, type);
            return Ok(tages);
        }
        [Authorize(Roles = "Tutor, Admin")]
        [HttpDelete("removeAssessmentTagByFileId/{id}")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<IActionResult> RemoveAssessmentTagByFileId(string id)
        {
            var result = await _AssessmentService.RemoveAssessmentTagByFileId(id);
            return Ok(result);
        }

        
        [HttpPost("getAssessments")]
        public async Task<IActionResult> GetAssessments([FromBody] DTO.AssessmentSearch model)
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
           
            var result = await _AssessmentService.GetAssessments(model, user.UserType.Value, user.Id);
            return Ok(result);
        }
        
        [HttpGet("getAssessmentFile/{id}/{fileId}")]
        public async Task<IActionResult> GetAssessmentFile(Guid id, string fileId)
        {
            var result = await _AssessmentService.GetAssessmentFile(id, fileId);
            return Ok(result);
        }
        
        [HttpGet("submitAssessment/{id}/{fileId}")]
        public async Task<IActionResult> SubmitAssessment(Guid id,string fileId)
        {
            var user = await _UserManager.FindByEmailAsync(User.Identity.Name);
            var result = await _AssessmentService.SubmitAssessment(id, fileId, user.Id);
            return Ok(result);
        }
        [HttpPost("confirmAssessment")]
        public async Task<IActionResult> ConfirmAssessment([FromBody] DTO.ConfirmAssessment ca)
        {
            var result = await _AssessmentService.ConfirmAssessment(ca);
            return Ok(result);
        }
    }
}