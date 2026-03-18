using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyShop.Models
{
    public class Product
    {
        public int ProductKey { get; set; }

        public int CartItemKey { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public decimal Price { get; set; }

        public decimal DiscountedPrice { get; set; }
        public int ProductCategorykey { get; set; }

        public string Brand { get; set; }

        public string ImageURl { get; set; }

        public int RetVal { get; set; }

        public int Quantity { get; set; }

        public DateTime CreatedOn { get; set; }

        public int WishListKey { get; set; }
        public DateTime AddedCartFrom { get; set; }

    }
}