using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class UserFAQTroubleshootReport
    {
        public Int64 srNo { get; set; }
        public Int64 id { get; set; }
        public string module { get; set; }
        public string userName { get; set; }
        public string userId { get; set; }
       
        public string email { get; set; }
        public string phoneNo { get; set; }
        public string state { get; set; }
        public string address { get; set; }
        public string isLiked { get; set; }
        public string remarks { get; set; }
        public DateTime? submissionDate { get; set; }
    }


    public class UserFAQTroubleshootReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public string module { get; set; }

        public IEnumerable<UserFAQTroubleshootReport> userFAQTroubleshootReportDetail { get; set; }

    }
}
