using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyShop.Models
{
    public class Address
    {
        public string FullName { get; set; }

        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string PinCode { get; set; }

        public string MobileNumber { get; set; }
     
        public string Locality { get; set; }
      
         public string Landmark { get; set; }
    }
}