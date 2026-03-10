using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface IUserMaintenanceDataService
    {
        bool Logout(Logout data, out string message);

        UserMasterPortalFilter GetFilterUsers(UserMasterPortalFilter data, out string message);

        UserMasterPortalFilter GetUserAddressForApproval(UserMasterPortalFilter data, out string message);

        bool UserAddressApproval(UserAddressApprovalReq data, out string message);
    }
}
