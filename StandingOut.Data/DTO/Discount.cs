using StandingOut.Data.Entity;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StandingOut.Data.DTO
{
    public class Discount 
    {
        public Discount()
        {
           
        }
      
        public Guid DiscountId { get; set; }
      
        public Guid VoucherCodeId { get; set; }
      
        public string UserId { get; set; }
      
        public Guid CourseId { get; set; }

    }
}
