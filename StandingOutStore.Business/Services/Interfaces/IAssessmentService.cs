using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Models = StandingOut.Data.Models;
using DTO = StandingOut.Data.DTO;
using StandingOut.Data.Models;
using StandingOut.Data.Enums;
using StandingOut.Data.DTO;

namespace StandingOutStore.Business.Services.Interfaces
{
    public interface IAssessmentService
    {
        Task<string> UpsertAssessmentTag(DTO.AssessmentTag tag);
        Task<Models.AssessmentTag> GetAssessmentTagById(Guid assessmentTagId);
        Task<List<DTO.AssessmentTag>> GetAssessmentTags(Guid classSessionId, string folderName);
        Task<string> RemoveAssessmentTagByFileId(string fileId);
        Task<DTO.PagedList<DTO.AssessmentResult>> GetAssessments(DTO.AssessmentSearch model,UserRoleType role, string userId);
        Task<AssessmentFile> GetAssessmentFile(Guid assessmentTagId, string fileId);
        Task<bool> SubmitAssessment(Guid assessmentTagId, string fileId,string userId);
        Task<bool> ConfirmAssessment(DTO.ConfirmAssessment ca);
    }
}
