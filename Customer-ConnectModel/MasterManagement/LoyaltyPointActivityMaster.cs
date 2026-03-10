using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class LoyaltyPointActivityBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public string activityName { get; set; }
        public string activityDesc { get; set; }
        public string activityTag { get; set; }
        public Int64 points { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

 
    public class LoyaltyPointActivityMaster : LoyaltyPointActivityBase
    {
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class LoyaltyPointActivityMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<LoyaltyPointActivityMaster> loyaltyPointActivityMaster { get; set; }

    }
}
