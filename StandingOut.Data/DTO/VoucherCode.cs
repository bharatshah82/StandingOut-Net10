using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class VoucherCode
    {
        public VoucherCode()
        {

        }
        public Guid? VoucherCodeId { get; set; }
        public string VoucherCodeValue { get; set; }
        public decimal PercentageDiscount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int UsedCount { get; set; }
    }

    public class SearchVoucher
    {
        public string VoucherCode { get; set; }
        public string UserId { get; set; }
        public Guid CourseId { get; set; }
    }
}
