using StandingOut.Data.Entity;
using StandingOut.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StandingOut.Data.Models
{
    [Table("Assessment")]
    public class Assessment: EntityBase
    {
        public Assessment() { }

        [Key]
        public Guid AssessmentId { get; set; }
        [Required]
        [ForeignKey("ClassSession")]
        public Guid ClassSessionId { get; set; }
        [Required]
        [ForeignKey("TutorUser")]
        public string TutorUserId { get; set; }
        [Required]
        [ForeignKey("StudentUser")]
        public string StudentUserId { get; set; }
        [Required]
        [ForeignKey("AssessmentTag")]
        public Guid AssessmentTagId { get; set; }
        [StringLength(100)]
        public string FileId { get; set; }
        public AssessmentStatus AssessmentStatus { get; set; }
        public DateTimeOffset SubmittedDate { get; set; }
        [StringLength(50)]
        public string Grade { get; set; }
        public decimal Mark { get; set; }


        public virtual ClassSession ClassSession { get; set; }
        public virtual User TutorUser { get; set; }
        public virtual User StudentUser { get; set; }
        public virtual AssessmentTag AssessmentTag { get; set; }



    }
}
