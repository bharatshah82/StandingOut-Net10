using System;
using System.Collections.Generic;
using System.Text;

namespace StandingOut.Data.DTO
{
    public class SubscriptionViewModel
    {
        public SubscriptionViewModel()
        {
        }
        public int SequenceNo { get; set; }
        public decimal SubscriptionPrice { get; set; }
        public string Price { get; set; }

    }
}
