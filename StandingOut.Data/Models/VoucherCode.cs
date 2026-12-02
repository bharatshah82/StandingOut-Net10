using StandingOut.Data.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StandingOut.Data.Models
{
    public class VoucherCode : EntityBase
    {
        public VoucherCode()
        {
            Discounts ??= new List<Discount>();
        }

        [Key]
        public Guid VoucherCodeId { get; set; }
        public string VoucherCodeValue { get; set; }
        [Column(TypeName = "decimal(5,2)")]
        public decimal PercentageDiscount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public virtual List<Discount> Discounts { get; set; }

    }
}
