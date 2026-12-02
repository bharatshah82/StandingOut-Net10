using System;
using System.Collections.Generic;

namespace StandingOut.Data.DTO
{
    public class SessionWhiteBoardShareLoad
    {
        public Guid SessionWhiteBoardId { get; set; }
        public string Name { get; set; }
        public DateTime SharedDate { get; set; }

        public List<string> SharedWith { get; set; }
        public string SharedBy { get; set; }
        public string GroupName { get; set; }
        public int TotalPages { get; set; }
        public int NoOfShareCount { get; set; }
    }
}
