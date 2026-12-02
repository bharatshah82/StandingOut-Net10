using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class PayAsYouGoDTO
    {
        public Guid ClassSessionId { get; set; }
        public decimal TotalBillableAmount { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? TutorId { get; set; }
        public string StripeCustomerId { get; set; }
        public string CurrencyCode { get; set; }
    }
    public class TutorBillingGroupDto
    {
        public Guid? CompanyId { get; set; }
        public Guid? TutorId { get; set; }
        public string StripeCustomerId { get; set; }
        public string CurrencyCode { get; set; }
        public List<PayAsYouGoDTO> Sessions { get; set; } = new List<PayAsYouGoDTO>();
        public decimal TotalCharges { get; set; }
    }
    public class TutorBillingSessionDto
    {
        public Guid ClassSessionId { get; set; }

        // From ClassSession
        public int MaxPersons { get; set; }
        public int TotalMinute { get; set; }

        // From SessionAttendees
        public int AttendedCount { get; set; }

        // Owner
        public Guid? CompanyId { get; set; }
        public Guid? TutorId { get; set; }
        public string StripeCustomerId { get; set; }
        public string CurrencyCode { get; set; }
        public decimal PerMinuteCharge { get; set; }
        public decimal ChargesPerLesson { get; set; }

        public List<TutorBillingAttendeeDto> Attendees { get; set; }
            = new List<TutorBillingAttendeeDto>();
    }

    public class TutorBillingAttendeeDto
    {
        public Guid SessionAttendeeId { get; set; }
        public bool Attended { get; set; }
    }
   
}
