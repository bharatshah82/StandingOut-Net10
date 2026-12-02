using StandingOut.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace StandingOut.Data.DTO
{
   public class PagedCompany
    {
        public string UserId { get; set; }
        public Guid CompanyId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string ContactNo { get; set; }
        public string CountryName { get; set; }
        public DateTime RegisterDate { get; set; }
        public string RegisterationNo { get; set; }
        public int ProfileApproval { get; set; }
        public string PayoutSetuped { get; set; }
        public string ProfileCompleted { get; set; }
        public int NoOfTutor { get; set; }

    }
}
