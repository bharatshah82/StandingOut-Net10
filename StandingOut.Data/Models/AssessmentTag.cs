using StandingOut.Data.Entity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StandingOut.Data.Models
{
    [Table("AssessmentTag")]
    public class AssessmentTag : EntityBase
    {
        public AssessmentTag()
        {
           
        }

        [Key]
        public Guid AssessmentTagId { get; set; }
        [Required]
        [ForeignKey("ClassSession")]
        public Guid ClassSessionId { get; set; }
        [Required]
        [ForeignKey("TutorUser")]
        public string TutorUserId { get; set; }

        [StringLength(50)]
        [Required]
        public string FolderName { get; set; }

        [StringLength(100)]
        [Required]
        public string FileId { get; set; }

        [StringLength(250)]
        [Required]
        public string DocumentTitle { get; set; }

        [StringLength(100)]
        public string CourseCode { get; set; }

        [StringLength(100)]
        public string ModuleLeader { get; set; }
        [Required]
        public DateTimeOffset SharedDate { get; set; }
        [Required]
        public DateTimeOffset CompletionDate { get; set; }

        
        public virtual User TutorUser { get; set; }
        public virtual ClassSession ClassSession { get; set; }

    }
}
