using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class ScheduleMaintenanceServiceRequest : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public Int64 myProductReffId { get; set; }
        public string symptomName { get; set; }
        public DateTime? scheduleDateTime { get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
}
