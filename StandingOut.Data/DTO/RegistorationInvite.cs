using System;
using System.ComponentModel.DataAnnotations;

namespace StandingOut.Data.DTO
{
    public class RegistorationInvite
    {
        public RegistorationInvite()
        {
        }

        public Guid RegistorationInviteId { get; set; }
        public string UserId { get; set; }
        public string InviteType { get; set; }
        public string Email { get; set; }
        public string InviteByUserId { get; set; }
        public string CompanyUserId { get; set; }
        public bool InviteSent { get; set; } = false;
       
    }
}
