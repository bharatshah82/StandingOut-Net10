using StandingOut.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StandingOut.Data.Models
{
    public class ServiceWorker: EntityBase
    {
        public ServiceWorker()
        {

        }
        [Key]
        public Guid WorkerId { get; set; }
        [Required]
        public string WorkerName { get; set; }
        public int RunDay { get; set; }
        public int RunMonth { get; set; }
        public int RunYear { get; set; }
        public string Status { get; set; } // Running, Failed, Completed
        public DateTimeOffset StartedDate { get; set; }
        public DateTimeOffset? CompletedDate { get; set; }
        public int RetryCount { get; set; }
        public string ErrorMessage { get; set; }
    }
}
