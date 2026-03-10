using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.NotificationManagement
{
    public class UserNotification
    {
        public Int64 id { get; set; }
        public string notificationType { get; set; }
        public string urlLink { get; set; }
        public string subject { get; set; }
        public string msg { get; set; }
        public DateTime? dateFrom { get; set; }
        public DateTime? dateTo { get; set; } 
    }

    public class UserNotificationCount
    {
        public string notiCount { get; set; }
    }

    public class UserShareCode
    {
        public Int64 id { get; set; }
        public string userId { get; set; }
        public string userShareCode { get; set; }
    }

    
}

