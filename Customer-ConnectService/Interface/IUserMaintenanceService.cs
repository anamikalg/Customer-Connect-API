using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Interface
{
    public interface IUserMaintenanceService
    {
        Envelope<bool> Logout(Logout data);

        Envelope<UserMasterPortalFilter> GetFilterUsers(UserMasterPortalFilter data);

        Envelope<UserMasterPortalFilter> GetUserAddressForApproval(UserMasterPortalFilter data);

        Envelope<bool> UserAddressApproval(UserAddressApprovalReq data);
    }
}
