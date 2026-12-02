using StandingOut.Data.Entity;
using StandingOut.Data.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
namespace StandingOut.Data.Models
{
   public class PayoutFailure : EntityBase
    {
        public PayoutFailure()
        {

        }
        [Key]
        public Guid Id { get; set; }
        public Guid LessonId { get; set; }
        public VendorType VendorType { get; set; }
        public Guid VendorId { get; set; }
        public decimal PayoutAmount  { get; set; }
        public decimal StripeBalance { get; set; }
        public string CurrencyCode { get; set; }
        public string FailureReason { get; set; }
    }
}
