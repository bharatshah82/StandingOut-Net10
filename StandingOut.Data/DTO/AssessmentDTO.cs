using StandingOut.Data.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class AssessmentTag
    {
        public Guid AssessmentTagId { get; set; }
        public Guid ClassSessionId { get; set; }
        public string TutorUserId { get; set; }
        public string FolderName { get; set; }
        public string FileId { get; set; }
        public string DocumentTitle { get; set; }
        public string CourseCode { get; set; }
        public string ModuleLeader { get; set; }
        public DateTimeOffset SharedDate { get; set; }
        public DateTimeOffset CompletionDate { get; set; }
    }
    public class AssessmentResult
    {
        public AssessmentResult() { }

        // GoogleFilePermission / ClassSession
        public Guid GoogleFilePermissionId { get; set; }
        public string CourseName { get; set; }
        public Guid CourseId { get; set; }
        public string StudyLevelName { get; set; }   // replace with real type if available
        public Guid StudyLevelId { get; set; }
        public string SessionName { get; set; }
        public Guid ClassSessionId { get; set; }
        public DateTimeOffset StartDate { get; set; }

        public string StudentName { get; set; }
        public string StudentUserId { get; set; }

        public string FileId { get; set; }

        // AssessmentTag
        public Guid AssessmentTagId { get; set; }
        public string AssessmentName { get; set; }
        public string TutorName { get; set; }
        public string TutorUserId { get; set; }

        // Assessment (nullable-safe)
        public Guid? AssessmentId { get; set; }
        public string SubmitedDate { get; set; }
        public string CourseCode { get; set; }
        public DateTimeOffset SharedDate { get; set; }
        public DateTimeOffset CompletionDate { get; set; }
        public string AssessmentStatus { get; set; }
        public string Grade { get; set; }
        public decimal? Mark { get; set; }
        public bool IsEdit { get; set; }
    }
    public class Assessment
    {
        public Guid AssessmentId { get; set; }
        public Guid ClassSessionId { get; set; }
        public string TutorUserId { get; set; }
        public string StudentUserId { get; set; }
        public Guid AssessmentTagId { get; set; }
        public string MasterFileId { get; set; }
        public string AssessmentFileId { get; set; }
        public AssessmentStatus AssessmentStatus { get; set; }
        public DateTimeOffset? SubmittedDate { get; set; }
        public DateTimeOffset CompletionDate { get; set; }
        public string Grade { get; set; }
        public decimal Mark { get; set; }
    }
    public class AssessmentFile
    {
        public string FileId { get; set; }
        public string Name { get; set; }
        public string MimeType { get; set; }
        public string WebContentLink { get; set; }

    }
    public class ConfirmAssessment
    {
        public Guid AssessmentId { get; set; }
        public string Grade { get; set; }
        public decimal Mark { get; set; }
        public bool IsEdit { get; set; } = false;
    }

}
