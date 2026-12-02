using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class SessionRequest
    {
        public Guid? SessionRequestId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string RequestUserId { get; set; }
        public Guid TutorId { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid SubjectId { get; set; }
        public Guid StudyLevelId { get; set; }
        public bool isUnder18 { get; set; }
        public int MaxClassSize { get; set; }
        public bool RequiresGoogleAccount { get; set; } = true;
        public string RequestStatus { get; set; }
        public List<string> InviteEmails { get; set; } = new List<string>();
        public List<TimeSlot> TimeSlots { get; set; } = new List<TimeSlot>();
    }
    public class TimeSlot
    {
        public int SlotNo { get; set; }
        public DateTimeOffset? StartDate { get; set; }
        public DateTimeOffset? EndDate { get; set; }
    }

    public class SessionRequestList: SessionRequest
    {
        public decimal PricePerPerson { get; set; }
        public string RequestUserName { get; set; }
        public string RequestUserEmail { get; set; }
        public string RequestUserContactNo { get; set; }
        public string TutorName { get; set; }
        public string SubjectName { get; set; }
        public string StudyLevelName { get; set; }
        public int LessonCount => TimeSlots?.Count ?? 0;

    }
    public class CourseRequest
    {
        public Guid SessionRequestId { get; set; }
        public decimal PricePerPerson { get; set; }
    }
}
