using LG_Customer.ArchitectHelperModel;
using LG_CustomerModel.Report;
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
    public class ReportManagementController : ApiController
    {
        private readonly IReportManagementService _IReportManagementService;
        /// <summary>
        /// 
        /// </summary>
        public ReportManagementController(IReportManagementService IReportManagementService)
        {
            _IReportManagementService = IReportManagementService;
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUserLogs(Envelope<UserLogFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterUserLogs(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserProduct(string recordUserId)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetUserProduct(recordUserId,userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserNewAddress(string recordUserId)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetUserNewAddress(recordUserId, userId);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUserLogWithProduct(Envelope<UserLogwithProductFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterUserLogWithProduct(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterProductEnquiry(Envelope<ProductEnquiryReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterProductEnquiry(data.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterServiceRequest(Envelope<ServiceRequestReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterServiceRequest(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterServiceRequestStatus(Envelope<ServiceRequestReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterServiceRequestStatus(data.Data);
            return Ok(getList);
        }

        
        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterServiceRequestFeedback(Envelope<ServiceRequestFeedbackFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterServiceRequestFeedback(data.Data);
            return Ok(getList);
        }

        
        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUserNotification(Envelope<UserNotificationReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterUserNotification(data.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUserGrivenaceReport(Envelope<UserGrivenaceReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterUserGrivenaceReport(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterUserFAQTroubleReport(Envelope<UserFAQTroubleshootReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterUserFAQTroubleReport(data.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterAMCExtendedReport(Envelope<AMCExtendedReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterAMCExtendedReport(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFilterLoyaltyReport(Envelope<LoyaltyReportFilter> data)
        {

            string userId = User.Identity.Name;
            var getList = _IReportManagementService.GetFilterLoyaltyReport(data.Data);
            return Ok(getList);
        }



    }
}
