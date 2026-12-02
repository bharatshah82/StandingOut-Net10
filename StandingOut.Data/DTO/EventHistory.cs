using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class EventHistory
    {

        public Guid ClassSessionId { get; set; }
        public Guid UserId { get; set; }
        public Guid TutorId { get; set; }
        public string EventJsonData { get; set; }
        public List<EventHistoryData> EventList { get; set; }

    }

    public class EventHistoryData
    {
        public string EventTitle { get; set; }
        public string EventValue { get; set; }
        public int? PaneIndex { get; set; }
        

    }
}
