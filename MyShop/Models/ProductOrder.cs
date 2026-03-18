using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyShop.Models
{
    public class ProductOrder
    {
        public int OrderKey { get; set; }

        public string TrackingNumber { get; set; }

        public string CartItemKeys { get; set; }

        public decimal TotalMRPAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountedAmount { get; set; }
        public decimal PlatFormFee { get; set; }
        public decimal HandlingFee { get; set; }

        public DateTime CreatedOn { get; set; }
        public DateTime PlacedOn { get; set; }

        public decimal MrpAmount { get; set; }

    }
}