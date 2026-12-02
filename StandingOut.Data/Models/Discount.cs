using StandingOut.Data.Entity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StandingOut.Data.Models
{
    public class Discount : EntityBase
    {
        public Discount()
        {
           
        }
        [Key]
        public Guid DiscountId { get; set; }
        [ForeignKey("VoucherCode")]
        public Guid VoucherCodeId { get; set; }
        [ForeignKey("User")]
        public string UserId { get; set; }
        [ForeignKey("Course")]
        public Guid CourseId { get; set; }

        public virtual VoucherCode VoucherCode { get; set; }
        public virtual Course Course { get; set; }
        public virtual User User { get; set; }

    }
}
