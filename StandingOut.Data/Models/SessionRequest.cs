using StandingOut.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace StandingOut.Data.Models
{
    [Table("SessionRequest")]
    public class SessionRequest : EntityBase
    {
        public SessionRequest()
        {
            TimeSlots = new List<SessionRequestTimeSlot>();
        }

        [Key]
        public Guid SessionRequestId { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        public string RequestUserId { get; set; }

        [ForeignKey(nameof(RequestUserId))]
        public virtual User RequestUser { get; set; }

        [Required]
        public Guid TutorId { get; set; }

        [ForeignKey(nameof(TutorId))]
        public virtual Tutor Tutor { get; set; }

        public Guid? CompanyId { get; set; }

        [ForeignKey(nameof(CompanyId))]
        public virtual Company Company { get; set; }

        [Required]
        public Guid SubjectId { get; set; }

        [ForeignKey(nameof(SubjectId))]
        public virtual Subject Subject { get; set; }

        [Required]
        public Guid StudyLevelId { get; set; }

        [ForeignKey(nameof(StudyLevelId))]
        public virtual StudyLevel StudyLevel { get; set; }

        public bool IsUnder18 { get; set; }

        [Required]
        public int MaxClassSize { get; set; }

        public bool RequiresGoogleAccount { get; set; } = true;

        [Required]
        public string InviteEmails { get; set; }

        public string RequestStatus { get; set; }

        public virtual ICollection<SessionRequestTimeSlot> TimeSlots { get; set; }
    }

    [Table("SessionRequestTimeSlot")]
    public class SessionRequestTimeSlot : EntityBase
    {
        [Key]
        public Guid SessionRequestTimeSlotId { get; set; }

        [Required]
        public Guid SessionRequestId { get; set; }

        [ForeignKey(nameof(SessionRequestId))]
        public virtual SessionRequest SessionRequest { get; set; }

        [Required]
        public int SlotNo { get; set; }

        [Required]
        public DateTimeOffset StartDate { get; set; }

        [Required]
        public DateTimeOffset EndDate { get; set; }
    }
}
