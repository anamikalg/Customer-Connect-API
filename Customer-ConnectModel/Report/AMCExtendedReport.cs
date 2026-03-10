using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class AMCExtendedReport
    {
        public Int64 srNo { get; set; }
        public string tnxNO { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string customerName { get; set; }
        public string mobileNumber { get; set; }
        public string emailId { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pincode { get; set; }
        public string productCode { get; set; }
        public string productCategoryName { get; set; }
        public string model { get; set; }
        public string serialNo { get; set; }
        public string warrantyStatus { get; set; }
        public string warrantyExt { get; set; }
        public string amount { get; set; }
        public string lgTnxNo { get; set; }
        public DateTime? recordDatetime { get; set; }
    }

   
    public class AMCExtendedReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
  

        public IEnumerable<AMCExtendedReport> AMCExtendedReport { get; set; }

    }
}
