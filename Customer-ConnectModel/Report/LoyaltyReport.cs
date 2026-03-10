using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class LoyaltyReport
    {
        public Int64 srNo { get; set; }
        public string tnxNO { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string mobileNumber { get; set; }
        public string emailId { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string pincode { get; set; }
        public string address { get; set; }
        public string activityName { get; set; }
        public DateTime? transDateTime { get; set; }
        public string remark { get; set; }
        public string points { get; set; }
        public string transType { get; set; }
        public string closingPoints { get; set; }
    }
   
    public class LoyaltyReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        
        public IEnumerable<LoyaltyReport> loyaltyReport { get; set; }

    }
}
