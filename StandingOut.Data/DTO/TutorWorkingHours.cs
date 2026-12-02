using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class TutorWorkingHours
    {
        public Guid? WorkingHourId { get; set; }

        [Required]
        public Guid TutorId { get; set; }
        
        [Required]
        public string Timezone { get; set; }
        
        public List<WorkingHour> WorkingHoursData { get; set; }
    }
    public class WorkingHour
    {
        [Required]
        public int Day { get; set; }
        [Required]
        public string ShortName { get; set; }
        [Required]
        public string DayName { get; set; }
        [Required]
        public bool Enabled { get; set; }
        public List<Slot> Slots { get; set; }
    }

    public class Slot
    {
        [Required]
        public string StartTime { get; set; }
        [Required]
        public string EndTime { get; set; }
    }



}
