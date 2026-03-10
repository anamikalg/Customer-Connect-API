using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class UserMasterPortalBase
    {
        public string userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pinCode { get; set; }
        public string IMEI { get; set; }
        public DateTime? lastLoginDateTime { get; set; }
        public UserAddressApproval userAddressApproval { get; set; }

    }

    public class UserAddressApproval
    {
        public string recId { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pinCode { get; set; }

    }

    public class UserMasterPortal : UserMasterPortalBase
    {
        public string userId { get; set; }
        public string userRole { get; set; }
    }

    public class UserMasterPortalFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public IEnumerable<UserMasterPortalBase> userMaster { get; set; }

    }

    public class UserAddressApprovalReq
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string recordId { get; set; }
        public string aprroval { get; set; }
    }
}
