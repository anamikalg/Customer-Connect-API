using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class UserMaintenanceDataService : IUserMaintenanceDataService
    {
        private readonly IUserMaintenanceProvider _IUserMaintenanceProvider;

        public UserMaintenanceDataService(IUserMaintenanceProvider IUserMaintenanceProvider)
        {
            _IUserMaintenanceProvider = IUserMaintenanceProvider;
        }


        public bool Logout(Logout data, out string message)
        {
            return _IUserMaintenanceProvider.Logout(data, out message);
        }

        public UserMasterPortalFilter GetFilterUsers(UserMasterPortalFilter data, out string message)
        {
            return _IUserMaintenanceProvider.GetFilterUsers(data, out message);
        }

        public UserMasterPortalFilter GetUserAddressForApproval(UserMasterPortalFilter data, out string message)
        {
            return _IUserMaintenanceProvider.GetUserAddressForApproval(data, out message);
        }

        public bool UserAddressApproval(UserAddressApprovalReq data, out string message)
        {
            return _IUserMaintenanceProvider.UserAddressApproval(data, out message);
        }

    }
}
