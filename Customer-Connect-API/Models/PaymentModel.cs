using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LG_Customer.Models
{
    public class PaymentModel
    {

        public string order_id { get; set; }
        public string tracking_id { get; set; }
    }
    public class GetValues
    {
        public string Header { get; set; }
        public string Values { get; set; }
    }
}