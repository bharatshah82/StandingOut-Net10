using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class WeeklyBillingSummary
    {
        public string Month { get; set; }
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
        public int NumberOfSession { get; set; }
        public int NumberOfAttendees { get; set; }
        public int MinuteUsed { get; set; }
        public decimal Costs { get; set; }
        public bool IsPaid { get; set; }
        public DateTimeOffset? PaymentCollectionDate { get; set; }
    }
}
