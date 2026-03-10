using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.NotificationManagement
{
  
    public class NotificationManagementBase
    {
        
        public string id { get; set; }
        public string notificationType { get; set; }
        public string subject { get; set; }
        public string msg { get; set; }
        public DateTime? dateFrom { get; set; }
        public DateTime? dateTo { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
        public List<FileUpload> fileUpload { get; set; }
        public string urlLink { get; set; }

        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class NotificationManagement : NotificationManagementBase
    {
        public  string userId { get; set; }
        public  string userRole { get; set; }
    }

    public class NotificationManagementFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public IEnumerable<NotificationManagementBase> notificationManagement { get; set; }

    }
}

