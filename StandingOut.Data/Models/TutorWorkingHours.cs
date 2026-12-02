using StandingOut.Data.Entity;
using StandingOut.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StandingOut.Data.Models
{
    [Table("TutorWorkingHours")]
    public class TutorWorkingHours:EntityBase
    {
        public TutorWorkingHours() { }


        [Key]
        public Guid WorkingHourId { get; set; }
        [Required]
        public Guid TutorId { get; set; }
        [Required]
        public string WorkingHoursData { get; set; }
        [Required]
        public string Timezone { get; set; }
    }
}
