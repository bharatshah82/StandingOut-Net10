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
using StandingOut.Data.Enums;
using Mapping = StandingOut.Shared.Mapping;
using StandingOut.Shared.Helpers.GoogleHelper;
using System.Linq.Dynamic.Core;
using StandingOut.Shared.Mapping;
using StandingOut.Data.Models;
using StandingOut.Data.DTO;

namespace StandingOutStore.Business.Services
{
    public class AssessmentService : IAssessmentService
    {
        private readonly IUnitOfWork _UnitOfWork;
        private readonly IGoogleHelper _GoogleHelper;
        public AssessmentService(IUnitOfWork unitOfWork, IGoogleHelper googleHelper)
        {
            _UnitOfWork = unitOfWork;
            _GoogleHelper = googleHelper;
        }
        public async Task<string> UpsertAssessmentTag(DTO.AssessmentTag tag)
        {
            if (tag.AssessmentTagId == Guid.Empty)
            {
                var assessmentTag = Mapping.Mappings.Mapper.Map<DTO.AssessmentTag, Models.AssessmentTag>(tag);
                await _UnitOfWork.Repository<Models.AssessmentTag>().Insert(assessmentTag);
                return "Assessment Tag Insert Succssfully";
            }
            else if (tag.AssessmentTagId != Guid.Empty)
            {
                var assessmentTag = await GetAssessmentTagById(tag.AssessmentTagId);
                if (assessmentTag != null)
                {
                    await _UnitOfWork.Repository<Models.AssessmentTag>().Update(assessmentTag);
                    return "Assessment Tag Updated Succssfully";
                }
                return "Assessment Tag not found"; ;

            }
            return "Sql operation Failed"; ;
        }

        public async Task<Models.AssessmentTag> GetAssessmentTagById(Guid assessmentTagId)
        {
            var assessmentTag = await _UnitOfWork.Repository<Models.AssessmentTag>().GetSingle(x => x.AssessmentTagId == assessmentTagId);
            return assessmentTag;

        }
        public async Task<List<DTO.AssessmentTag>> GetAssessmentTags(Guid classSessionId, string folderName)
        {
            if (folderName == "Master")
            {
                var tags = await _UnitOfWork.Repository<Models.AssessmentTag>().Get(x => x.ClassSessionId == classSessionId && x.FolderName == folderName);
                return Mapping.Mappings.Mapper.Map<List<Models.AssessmentTag>, List<DTO.AssessmentTag>>(tags.ToList());
            }
            if (folderName == "Shared")
            {
                var tags = await _UnitOfWork.Repository<Models.AssessmentTag>().Get(x => x.ClassSessionId == classSessionId && x.FolderName == folderName);
                return Mapping.Mappings.Mapper.Map<List<Models.AssessmentTag>, List<DTO.AssessmentTag>>(tags.ToList());
            }
            if (folderName == "Tutor")
            {
                var tags = await _UnitOfWork.Repository<Models.AssessmentTag>().Get(x => x.ClassSessionId == classSessionId && x.FolderName == folderName);
                return Mapping.Mappings.Mapper.Map<List<Models.AssessmentTag>, List<DTO.AssessmentTag>>(tags.ToList());
            }
            var allTags = await _UnitOfWork.Repository<Models.AssessmentTag>().Get(x => x.ClassSessionId == classSessionId);
            return Mapping.Mappings.Mapper.Map<List<Models.AssessmentTag>, List<DTO.AssessmentTag>>(allTags.ToList());
        }
        public async Task<string> RemoveAssessmentTagByFileId(string fileId)
        {
            var tag = await _UnitOfWork.Repository<Models.AssessmentTag>().GetSingle(x => x.FileId == fileId);
            if (tag != null)
            {
                await _UnitOfWork.Repository<Models.AssessmentTag>().Delete(tag);
                return "Assessment Tag Remove Succssfully";
            }
            return "Assessment Tag not found";
        }

        public async Task<DTO.PagedList<DTO.AssessmentResult>> GetAssessments(DTO.AssessmentSearch model, UserRoleType role, string userId)
        {
            var result = new DTO.PagedList<DTO.AssessmentResult>();

            #region Query
            var ctx = _UnitOfWork.GetContext();
            IQueryable<AssessmentResult> query =
                from gfp in ctx.GoogleFilePermissions
                    .Include(x => x.User)
                    .Include(x => x.ClassSession)
                        .ThenInclude(x => x.Course)
                    .Include(x => x.ClassSession)
                        .ThenInclude(x => x.Owner)
                    .Include(x => x.ClassSession)
                        .ThenInclude(x => x.StudyLevel)

                join at in ctx.AssessmentTags on new { gfp.FileId, gfp.ClassSessionId, gfp.FolderName } equals new { at.FileId, at.ClassSessionId, at.FolderName }
                join ass in ctx.Assessments   on new { at.AssessmentTagId, StudentUserId = gfp.UserId } equals new { ass.AssessmentTagId, ass.StudentUserId}
                into assGroup

                from ass in assGroup.DefaultIfEmpty()

                where !gfp.IsDeleted
                && !at.IsDeleted && (ass == null || !ass.IsDeleted)
                && gfp.ClassSession.MasterFilesCopied == true
                && !string.IsNullOrEmpty(gfp.AssessmentFileId)

                #region Selecting
                select new AssessmentResult
                {
                    // GoogleFilePermission Data
                    GoogleFilePermissionId = gfp.GoogleFilePermissionId,
                    CourseName = gfp.ClassSession.Course.Name,
                    CourseId = gfp.ClassSession.Course.CourseId,
                    StudyLevelName = gfp.ClassSession.StudyLevel.Name,
                    StudyLevelId = gfp.ClassSession.StudyLevelId,
                    SessionName = gfp.ClassSession.Name,
                    ClassSessionId = gfp.ClassSessionId,
                    StartDate = gfp.ClassSession.StartDate,
                    StudentName = gfp.User.FullName,
                    StudentUserId = gfp.User.Id,


                    FileId = gfp.AssessmentFileId,

                    // AssessmentTag Data
                    AssessmentTagId = at.AssessmentTagId,
                    AssessmentName = at.DocumentTitle,
                    TutorName = at.TutorUser.FullName,
                    TutorUserId = at.TutorUser.Id,
                    CourseCode = at.CourseCode,
                    CompletionDate = at.CompletionDate,
                    SharedDate = at.SharedDate,


                    // Assessment (NULL SAFE)
                    AssessmentId = ass != null ? ass.AssessmentId : (Guid?)null,
                    SubmitedDate = ass != null ? ass.SubmittedDate.ToString() : "",
                    AssessmentStatus = ass != null ? ass.AssessmentStatus.ToString() : AssessmentStatus.Pending.ToString(),
                    Grade = ass != null ? ass.Grade : "",
                    Mark = ass != null ? ass.Mark : 0

                };
            #endregion
            #endregion

            #region Searching
            if (!string.IsNullOrEmpty(model.CourseName))
            {
                query = query.Where(o => o.CourseName.ToLower().Contains(model.CourseName.ToLower()));
            }

            if (!string.IsNullOrEmpty(model.StudyLevelName))
            {
                query = query.Where(o => o.StudyLevelName.ToLower().Contains(model.StudyLevelName.ToLower()));
            }

            if (!string.IsNullOrEmpty(model.TutorName))
            {
                query = query.Where(o => o.TutorName.ToLower().Contains(model.TutorName.ToLower()));
            }

            if (!string.IsNullOrEmpty(model.StudentName))
            {
                query = query.Where(o => o.StudentName.ToLower().Contains(model.StudentName.ToLower()));
            }

            if (!string.IsNullOrEmpty(model.AssessmentStatus))
            {
                query = query.Where(o => o.AssessmentStatus.ToString().ToLower().Contains(model.AssessmentStatus.ToLower()));
            }

            if (model.StartDate.HasValue)
            {
                query = query.Where(o => o.StartDate >= model.StartDate.Value.ToLocalTime());
            }
            #endregion

            #region Sorting
            System.Reflection.PropertyInfo prop = typeof(DTO.AssessmentResult).GetProperty(model.SortType);
            if (prop != null && (model.Order == "ASC" || model.Order == "DESC") && !model.SortType.Trim().Contains(" "))
            {
                query = query.OrderBy($"{model.SortType.Trim().Replace(" ", "")} {model.Order}");
            }
            else
            {

                if (model.SortType == "CourseName")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.CourseName) : query.OrderByDescending(o => o.CourseName);
                }
                if (model.SortType == "StudyLevelName")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.StudyLevelName) : query.OrderByDescending(o => o.StudyLevelName);
                }
                else if (model.SortType == "SessionName")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.SessionName) : query.OrderByDescending(o => o.SessionName);
                }
                else if (model.SortType == "StartDate")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.StartDate) : query.OrderByDescending(o => o.StartDate);
                }
                else if (model.SortType == "TutorName")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.TutorName) : query.OrderByDescending(o => o.TutorName);
                }
                else if (model.SortType == "StudentName")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.StudentName) : query.OrderByDescending(o => o.StudentName);
                }
                else if (model.SortType == "Assessment")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.AssessmentName) : query.OrderByDescending(o => o.AssessmentName);
                }
                else if (model.SortType == "SubmitedDate")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.SubmitedDate) : query.OrderByDescending(o => o.SubmitedDate);
                }
                else if (model.SortType == "Status")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.AssessmentStatus) : query.OrderByDescending(o => o.AssessmentStatus);
                }
                else if (model.SortType == "Grade")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.Grade) : query.OrderByDescending(o => o.Grade);
                }
                else if (model.SortType == "Mark")
                {
                    query = model.Order == "ASC" ? query.OrderBy(o => o.Mark) : query.OrderByDescending(o => o.Mark);
                }

            }
            #endregion

            #region Filtering

            IQueryable<AssessmentResult> filteredQuery = query;

            if (role == UserRoleType.Company)
            {
                var companyTutorUserIds = ctx.CompanyTutors.Include(x => x.Tutor).ThenInclude(x => x.Users).Where(x => x.Company.AdminUserId == userId).Select(x => x.Tutor.Users.FirstOrDefault().Id);
                if (companyTutorUserIds.Any())
                {
                    filteredQuery = filteredQuery.Where(x => companyTutorUserIds.Contains(x.TutorUserId));
                }
            }
            else if (role == UserRoleType.Tutor || role == UserRoleType.CompanyTutor)
            {
                filteredQuery = filteredQuery.Where(x => x.TutorUserId == userId);
            }
            else if (role == UserRoleType.Student)
            {
                filteredQuery = filteredQuery.Where(x => x.StudentUserId == userId);
            }
            else if (role == UserRoleType.Parent)
            {
                filteredQuery = filteredQuery.Where(x => x.StudentUserId == userId);
            }

            result.Paged.Page = model.Page;
            result.Paged.Take = model.Take;
            result.Paged.TotalCount = await filteredQuery.CountAsync();
            result.Data = await filteredQuery.Skip((model.Page - 1) * model.Take).Take(model.Take).ToListAsync();
            result.Paged.TotalPages = (int)Math.Ceiling((double)result.Paged.TotalCount / result.Paged.Take);

            #endregion

            return result;

        }

        public async Task<AssessmentFile> GetAssessmentFile(Guid assessmentTagId, string fileId)
        {
            AssessmentFile file = null;
            #region New Code
            var tag = await _UnitOfWork.Repository<Models.AssessmentTag>().GetSingle(x => x.AssessmentTagId == assessmentTagId, includeProperties: "ClassSession.Owner");
            var fileObj = await _GoogleHelper.GetFile(tag.ClassSession.Owner, fileId);
            if (fileObj != null)
            {
                file = new AssessmentFile()
                {
                    FileId = fileObj.Id,
                    MimeType = fileObj.MimeType,
                    Name = fileObj.Name,
                    WebContentLink = fileObj.WebContentLink
                };

            }

            #endregion
            #region Old Code
            //var tag = await _UnitOfWork.Repository<Models.AssessmentTag>().GetSingle(x => x.AssessmentTagId == assessmentTagId, includeProperties: "ClassSession.Owner");
            //if (tag.FolderName == "Shared")
            //{

            //    var fileObj = await _GoogleHelper.GetFile(tag.ClassSession.Owner, tag.FileId);
            //    if (fileObj != null)
            //    {
            //        file = new AssessmentFile()
            //        {
            //            FileId = fileObj.Id,
            //            MimeType = fileObj.MimeType,
            //            Name = fileObj.Name,
            //            WebContentLink = fileObj.WebContentLink
            //        };

            //    }
            //}
            //if (tag.FolderName == "Master")
            //{
            //    if (user.Id != tag.ClassSession.Owner.Id)
            //    {
            //        var attendee = await _UnitOfWork.Repository<Models.SessionAttendee>().GetSingle(o => o.ClassSessionId == tag.ClassSessionId && o.UserId == user.Id);
            //        var fileList = await _GoogleHelper.GetAttendeeDirectoryFiles(tag.ClassSession.Owner, tag.ClassSession, attendee);
            //        var fileObj = fileList.Files.FirstOrDefault();
            //        if (fileObj != null)
            //        {
            //            file = new AssessmentFile()
            //            {
            //                FileId = fileObj.Id,
            //                MimeType = fileObj.MimeType,
            //                Name = fileObj.Name,
            //                WebContentLink = fileObj.WebContentLink
            //            };
            //        }
            //    }
            //}
            #endregion
            return file;
        }

        private async Task<bool> UpdateGoogleFilePermission(Guid assessmentId)
        {
            bool result = false;
            var assessment = await _UnitOfWork.Repository<Models.Assessment>().GetSingle(x => x.AssessmentId == assessmentId);
            if (assessment != null)
            {
                var gp = await _UnitOfWork.Repository<Models.GoogleFilePermission>().GetSingle(x => x.AssessmentFileId == assessment.FileId, includeProperties: "ClassSession.Owner,SessionAttendee");
                if (gp != null)
                {
                    bool resp = await _GoogleHelper.UpdateFilePermissionForAssessmentFile(assessment.ClassSession.Owner, assessment.FileId, gp.SessionAttendee.Email, false);
                    if (resp)
                    {
                        gp.IsWriteable = false;
                        await _UnitOfWork.Repository<Models.GoogleFilePermission>().Update(gp);
                        result = true;
                    }
                }
            }
            return result;
        }

        public async Task<bool> SubmitAssessment(Guid assessmentTagId, string fileId, string userId)
        {

            var tag = await _UnitOfWork.Repository<Models.AssessmentTag>().GetSingle(x => x.AssessmentTagId == assessmentTagId);
            if (tag != null)
            {
                var assessment = new Models.Assessment()
                {
                    ClassSessionId = tag.ClassSessionId,
                    TutorUserId = tag.TutorUserId,
                    StudentUserId = userId,
                    AssessmentTagId = assessmentTagId,
                    FileId = fileId,
                    AssessmentStatus = AssessmentStatus.Submitted,
                    SubmittedDate = DateTimeOffset.Now
                };
                int result = await _UnitOfWork.Repository<Models.Assessment>().Insert(assessment);
                if (result > 0 && assessment.AssessmentId != Guid.Empty)
                {
                    await UpdateGoogleFilePermission(assessment.AssessmentId);
                }
                return result > 0;
            }
            return false;
        }
        public async Task<bool> ConfirmAssessment(DTO.ConfirmAssessment ca)
        {
            bool result = false;
            var assessment = await _UnitOfWork.Repository<Models.Assessment>().GetSingle(x => x.AssessmentId == ca.AssessmentId);
            if (assessment != null)
            {
                assessment.AssessmentStatus =  AssessmentStatus.Marked;
                assessment.Grade = ca.Grade;
                assessment.Mark = ca.Mark;
                result = await _UnitOfWork.Repository<Models.Assessment>().Update(assessment) > 0;
            }
            return result;
        }

    }


}
