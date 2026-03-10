using LG_CustomerDataService.Interface;
using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Implimentation
{
    public class UserMaintenanceService : IUserMaintenanceService
    {
        private readonly IUserMaintenanceDataService _IUserMaintenanceDataService;
        public UserMaintenanceService(IUserMaintenanceDataService IUserMaintenanceDataService)
        {
            _IUserMaintenanceDataService = IUserMaintenanceDataService;

        }



        public Envelope<bool> Logout(Logout data)
        {
            var message = string.Empty;
            var result = _IUserMaintenanceDataService.Logout(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<UserMasterPortalFilter> GetFilterUsers(UserMasterPortalFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IUserMaintenanceDataService.GetFilterUsers(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserMasterPortalFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserMasterPortalFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<UserMasterPortalFilter> GetUserAddressForApproval(UserMasterPortalFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IUserMaintenanceDataService.GetUserAddressForApproval(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserMasterPortalFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserMasterPortalFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<bool> UserAddressApproval(UserAddressApprovalReq data)
        {
            var message = string.Empty;
            var result = _IUserMaintenanceDataService.UserAddressApproval(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }


    }
}
