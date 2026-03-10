using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.LoyaltyPointManagement
{
    public class UserLoyaltyPointReport
    {
        public string sr { get; set; }
        public string userId { get; set; }
        public string transactionId { get; set; }
        public string activityName { get; set; }
        public string description { get; set; }
        public string earnPoints { get; set; }
        public string redeemPoints { get; set; }
        public DateTime? recordDate { get; set; }
    }
}
