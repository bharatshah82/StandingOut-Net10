using StandingOut.Data.Entity;
using System;
using System.ComponentModel.DataAnnotations;

namespace StandingOut.Data.Models
{
    public class InActiveWhiteboard : EntityBase
    {
        public InActiveWhiteboard()
        {

        }

        [Key]
        public Guid InActiveWhiteboardId { get; set; }
        public Guid ClassSessionId { get; set; }
        public Guid SessionWhiteBoardId { get; set; }
        public string UserId { get; set; }
        
    }
}