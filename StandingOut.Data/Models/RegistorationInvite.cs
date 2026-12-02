using StandingOut.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace StandingOut.Data.Models
{
    public class RegistorationInvite : EntityBase
    {
        public RegistorationInvite()
        {

        }

        [Key]
        public Guid RegistorationInviteId { get; set; }
        public string InviteType { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; }
        public string Email { get; set; }
        public string InviteBy { get; set; }
        public string InviteByUserId { get; set; }
        public string CompanyUserId { get; set; }
        public bool InviteSent { get; set; } = false;
        public virtual User User { get; set; }
    }
}
