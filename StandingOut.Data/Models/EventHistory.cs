using StandingOut.Data.Entity;
using System;
using System.ComponentModel.DataAnnotations;

namespace StandingOut.Data.Models
{
    public class EventHistory : EntityBase
    {
        public EventHistory()
        {
           
        }

        [Key]
        public Guid EventHistoryId { get; set; }

        public Guid ClassSessionId { get; set; }
        public Guid? UserId { get; set; }
        public Guid? TutorId { get; set; }
        public string EventJsonData { get; set; }
    }
}
