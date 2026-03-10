using LG_Customer.ArchitectHelperModel;
using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace LG_Customer.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class UserMaintenanceController : ApiController
    {

        private readonly IUserMaintenanceService _IUserMaintenanceService;
        /// <summary>
        /// 
        /// </summary>
        public UserMaintenanceController(IUserMaintenanceService IUserMaintenanceService)
        {
            _IUserMaintenanceService = IUserMaintenanceService;
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult Logout(Envelope<Logout> data)
        {

            string userId = User.Identity.Name;
            var getList = _IUserMaintenanceService.Logout(data.Data);
            return Ok(getList);
        }

        
        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUsers(Envelope<UserMasterPortalFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IUserMaintenanceService.GetFilterUsers(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserAddressForApproval(Envelope<UserMasterPortalFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IUserMaintenanceService.GetUserAddressForApproval(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UserAddressApproval(Envelope<UserAddressApprovalReq> data)
        {

            //string userId = User.Identity.Name;
            var getList = _IUserMaintenanceService.UserAddressApproval(data.Data);
            return Ok(getList);
        }
    }
}
