using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class UserNotificationReport
    {
        public Int64 srNo { get; set; }
        public Int64 id { get; set; }
        public string userName { get; set; }
        public string userId { get; set; }
        public string notiRecId { get; set; }
        public string notiType { get; set; }
        public string subject { get; set; }
        public string message { get; set; }
        public string urlLink { get; set; }
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public DateTime? createdDate { get; set; }
   
    }

    public class UserNotificationReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }

        public IEnumerable<UserNotificationReport> userNotificationReport { get; set; }

    }
}
