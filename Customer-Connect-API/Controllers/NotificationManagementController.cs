using LG_Customer.ArchitectHelperModel;
using LG_CustomerModel.NotificationManagement;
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
    public class NotificationManagementController : ApiController
    {
        private readonly INotificationManagementService _INotificationManagementService;
        /// <summary>
        /// 
        /// </summary>
        public NotificationManagementController(INotificationManagementService INotificationManagementService)
        {
            _INotificationManagementService = INotificationManagementService;
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterNotification(Envelope<NotificationManagementFilter> data)
        {

            //string userId = User.Identity.Name;
            var getList = _INotificationManagementService.GetFilterNotification(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetNotificationById(string notiId)
        {

            string userId = User.Identity.Name;
            var getList = _INotificationManagementService.GetNotificationById(notiId,userId);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
     //   [Authorize]
        public IHttpActionResult CreateNotification(Envelope<NotificationManagement> data)
        {

            //string userId = User.Identity.Name;
            var getList = _INotificationManagementService.CreateNotification(data.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateNotification(Envelope<NotificationManagement> data)
        {

            //string userId = User.Identity.Name;
            var getList = _INotificationManagementService.UpdateNotification(data.Data);
            return Ok(getList);
        }

       

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveNotification(string notiId)
        {

            string userId = User.Identity.Name;
            var getList = _INotificationManagementService.ActiveInactiveNotification(notiId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteNotification(string notiId)
        {

            string userId = User.Identity.Name;
            var getList = _INotificationManagementService.DeleteNotification(notiId, userId);
            return Ok(getList);
        }
        



    }
}
