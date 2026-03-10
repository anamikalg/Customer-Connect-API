using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{

    public class NotificationTemplateBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public string templateName { get; set; }
        public string templateDesc { get; set; }
        public string templateTag { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class NotificationTemplateMaster : NotificationTemplateBase
    {
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class NotificationTemplateMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<NotificationTemplateMaster> notificationTemplateMaster { get; set; }

    }


}
