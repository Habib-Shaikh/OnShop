using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyShop.Models
{
    public class ProductOrder
    {
        public int OrderKey { get; set; }
        public decimal TotalMRPAmount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountedAmount { get; set; }
        public decimal PlatFormFee { get; set; }
        public decimal HandlingFee { get; set; }

    }
}