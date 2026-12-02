using System;

namespace StandingOut.Data.DTO
{
    public class SessionWhiteBoardCollaborate
    {
        public Guid SessionWhiteBoardId { get; set; }
        public string Name { get; set; }
        public Guid? ParentWhiteBoardId { get; set; }
        public int TotalPageCount { get; set; }
    }
}
