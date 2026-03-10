using LG_Customer.ArchitectHelperModel;
using LG_CustomerUtility;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;
using LG_CustomerModel.AMCModel;

namespace LG_Customer.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class ServiceManagmentController : ApiController
    {
        private readonly IServiceManagmentService _IServiceManagmentService;
        /// <summary>
        /// 
        /// </summary>
        public ServiceManagmentController(IServiceManagmentService IServiceManagmentService)
        {
            _IServiceManagmentService = IServiceManagmentService;

        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitMyProduct(Envelope<MyProducts> List)
        {
            var getList = _IServiceManagmentService.SubmitMyProduct(List.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserProducts(string userId)
        {
            var getList = _IServiceManagmentService.GetUserProducts(userId);
            return Ok(getList);
        }

        /// <summary>
        /// Noor, This is for test huge data.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpGet]
        [DeflateCompression]
        [Authorize]
        [Route("api/V1/GetUserProducts/{userId}")]
        public IHttpActionResult GetUserProductsV1(string userId)
        {
            var getList = _IServiceManagmentService.GetUserProductsV1(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllProducts()
        {
            var getList = _IServiceManagmentService.GetAllProducts();
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFilterProducts(Envelope<MyProductFilter> List)
        {
            var getList = _IServiceManagmentService.GetAllFilterProducts(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteUserProduct(Envelope<DeleteProduct> List)
        {
            var getList = _IServiceManagmentService.DeleteUserProduct(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitServiceRequest(Envelope<ServiceRequest> List)
        {
            var getList = _IServiceManagmentService.SubmitServiceRequest(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CheckServiceRequest(Envelope<CheckServiceRequest> List)
        {
            var getList = _IServiceManagmentService.CheckServiceRequest(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetServiceCharge(Envelope<CheckServiceRequest> List)
        {
            var getList = _IServiceManagmentService.GetServiceCharge(List.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetTrackServiceRequest(string userId, bool isCompleted)
        {
            var getList = _IServiceManagmentService.GetTrackServiceRequest(userId, isCompleted);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetTrackServiceRequest(string userId, bool isCompleted,string productCode)
        {
            var getList = _IServiceManagmentService.GetTrackServiceRequest(userId, isCompleted, productCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetProducts()
        {
            string userId = User.Identity.Name;
            var getList = _IServiceManagmentService.GetProducts(userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CancelServiceRequest(Envelope<CancelServiceRequest> List)
        {
            var getList = _IServiceManagmentService.CancelServiceRequest(List.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllServiceRequest()
        {
            var getList = _IServiceManagmentService.GetAllServiceRequest();
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFilterServiceRequest(Envelope<ServiceRequestFilter> List)
        {
            var getList = _IServiceManagmentService.GetAllFilterServiceRequest(List.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitProductEnquiry(Envelope<ProductEnquiry> List)
        {
            var getList = _IServiceManagmentService.SubmitProductEnquiry(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitProductEnquiryForMoreDetail(Envelope<ProductEnquiry> List)
        {
            var getList = _IServiceManagmentService.SubmitProductEnquiryForMoreDetail(List.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetProductEnquiry(string userId)
        {
            var getList = _IServiceManagmentService.GetProductEnquiry(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllProductEnquiry()
        {
            var getList = _IServiceManagmentService.GetAllProductEnquiry();
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFilterProductEnquiry(Envelope<ProductEnquiryFilter> List)
        {
            var getList = _IServiceManagmentService.GetAllFilterProductEnquiry(List.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitServiceAMCRequest(Envelope<ExtendedWarranty> List)
        {
            var getList = _IServiceManagmentService.SubmitServiceAMCRequest(List.Data);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitUserFeedback(Envelope<ServiceFeedback> List)
        {
            var getList = _IServiceManagmentService.SubmitUserFeedback(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitUserContactRequest(Envelope<UserContactUs> List)
        {
            var getList = _IServiceManagmentService.SubmitUserContactRequest(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitUserFeedbackImpression(Envelope<UserImpressionFeedback> List)
        {
            var getList = _IServiceManagmentService.SubmitUserFeedbackImpression(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCDatePrice(Envelope<AMCDatePriceRequest> List)
        {
            var getList = _IServiceManagmentService.GetAMCDatePrice(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCDatePriceList(Envelope<List<AMCDatePriceRequest>> List)
        {
            var getList = _IServiceManagmentService.GetAMCDatePrice(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCPurchaseRequest(Envelope<AMCPurchaseRequest> List)
        {
            var getList = _IServiceManagmentService.AMCPurchaseRequest(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCPurchaseRequestNew(Envelope<AMCPurchaseRequestNew> List)
        {
            var getList = _IServiceManagmentService.AMCPurchaseRequestNew(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCPurchaseRequestNewList(Envelope<List<AMCPurchaseRequestNew>> List)
        {
            var getList = _IServiceManagmentService.AMCPurchaseRequestNewList(List.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCPurchasePaymentStatus(string orderId)
        {
            var userId = User.Identity.Name;
            var getList = _IServiceManagmentService.AMCPurchasePaymentStatus(userId, orderId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCStatus(Envelope<AMCStatusModel> model)
        {
            var userId = User.Identity.Name;
            var getList = _IServiceManagmentService.AMCStatus(userId, model.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdatePaymentStatus()
        {
            var getList = _IServiceManagmentService.UpdatePaymentStatus();
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult AMCPineStatusUpdate(Envelope<PineStausUpdate> List)
        {
            var getList = _IServiceManagmentService.AMCPineStatusUpdate(List.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitFeedbackReminderAction(Envelope<ServiceFeedbackReminder> List)
        {
            var getList = _IServiceManagmentService.SubmitFeedbackReminderAction(List.Data);
            return Ok(getList);
        }
        [HttpGet]
        [DeflateCompression]

        public IHttpActionResult Getpaymentresponse(decimal amount, string order_id, string userid, string output, string chair)
        {

            var getList = _IServiceManagmentService.Getpaymentresponse(amount, order_id, userid, output, chair);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetWarrantyPeriod(string product_Code)
        {
            var userId = User.Identity.Name;
            var getList = _IServiceManagmentService.GetWarrantyPeriod(userId,product_Code);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCCategory(Envelope<AMCCategoryRequest> data)
        {
            var userId = User.Identity.Name;
            data.Data.userId = userId;
            var getList = _IServiceManagmentService.GetAMCCategory(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCCategoryList(Envelope<List<AMCCategoryRequest>> data)
        {
            var userId = User.Identity.Name;
            foreach (var d in data.Data)
            { 
                d.userId= userId;
            }
            var getList = _IServiceManagmentService.GetAMCCategoryList(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCTypeName(Envelope<AMCTypeNameRequest> data)
        {
            var userId = User.Identity.Name;
            data.Data.userId = userId;
            var getList = _IServiceManagmentService.GetAMCTypeName(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCCategoryRenew(Envelope<AMCCategoryRequest> data)
        {
            var userId = User.Identity.Name;
            data.Data.userId = userId;
            var getList = _IServiceManagmentService.GetAMCCategoryRenew(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCCategoryRenewList(Envelope<List<AMCCategoryRequest>> data)
        {
            var userId = User.Identity.Name;
            foreach (var item in data.Data)
            {
                item.userId = userId;
            }
            var getList = _IServiceManagmentService.GetAMCCategoryRenewList(data.Data);
            return Ok(getList);
        }
    }
}
