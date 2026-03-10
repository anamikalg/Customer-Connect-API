using LG_Customer.ArchitectHelperModel;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Web.Http;
using System.Web.Http.Cors;

namespace LG_Customer.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class APPMasterController : ApiController
    {
        private readonly IAPPMasterService _IAPPMasterService;        
        /// <summary>
        /// 
        /// </summary>
        public APPMasterController(IAPPMasterService IAPPMasterService)
        {
            _IAPPMasterService = IAPPMasterService;
        }

        
        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult GetStaticCommonData()
        {

            //string userId = "ADMIN";
            var getList = _IAPPMasterService.GetStaticCommonData();
            Envelope<Object> res = new Envelope<object>();
            try
            {
                Object data = JsonConvert.DeserializeObject<Object>(getList.Data);
                
                res.Data = data;
                res.Message = getList.Message;
                res.MessageCode = getList.MessageCode;
            }
            catch(Exception ex)
            {
                res.Data = null;
                res.Message = "Some error occurs while fetching data.";
                res.MessageCode = 404;
            }
          
            return Ok(res);
        }
        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult GetAllStates()
        {

            string userId = "ADMIN";
            var getList = _IAPPMasterService.GetAllStates(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult GetAllCitiesByState(string stateCode)
        {
            string userId = "ADMIN";
            var getList = _IAPPMasterService.GetAllCitiesByState(userId, stateCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult GetAllLocationsByCity(string cityName, string stateCode)
        {
            string userId = "ADMIN";
            var getList = _IAPPMasterService.GetAllLocationsByCity(userId, cityName, stateCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult GetAllPincodesByLocation(string regionCode, string cityName, string stateCode)
        {
            string userId = "ADMIN";
            var getList = _IAPPMasterService.GetAllPincodesByLocation(userId, regionCode,  cityName,  stateCode);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllProductCategories(string categoryFor)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllProductCategories(categoryFor, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllModelsByCategory(string categoryCode)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllModelsByCategory(userId,categoryCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllSubCatByCategory(string categoryCode, string categoryName)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllSubCatByCategory(userId, categoryCode, categoryName);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveSymptoms()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveSymptoms(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveSymptomsByProduct(string categoryCode, string categoryName)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveSymptomsByProduct(categoryCode, categoryName,userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveServiceTypes()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveServiceTypes(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveWarrantyStatus()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveWarrantyStatus(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveWarrantyExtensions()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveWarrantyExtensions(userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveTroubleshoot()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveTroubleshoot(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveTroubleshootByCategory(string categoryCode)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveTroubleshootByCategory(userId,categoryCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveFAQ()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveFAQ(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveFAQByCategory(string categoryCode)
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveFAQByCategory(userId,categoryCode);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveFeedbackQues()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveFeedbackQues(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllActiveContactUsDetails()
        {
            string userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAllActiveContactUsDetails(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetBestCarePlan()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetBestCarePlan(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetBestCarePlanNew()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetBestCarePlanNew(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetBestCarePlanProduct(string amcType)
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetBestCarePlanProduct(userId, amcType);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCProductDetails(AMCProductDetailRequest objAmcProduct)
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAMCProductDetails(userId, objAmcProduct);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetReportData()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetReportData(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetReportDataNew()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetReportDataNew(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetTrandingandRecentModules()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetTrandingandRecentModules(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetSearchData()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetSearchData(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCRenewalDiscount()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAMCRenewalDiscount(userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitScheduleMaintenanceServiceRequest(Envelope<ScheduleMaintenanceServiceRequest> list)
        {
            var getList = _IAPPMasterService.SubmitScheduleMaintenanceServiceRequest(list.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CheckScheduleMaintenanceServiceRequest(Envelope<CheckScheduleMaintenanceServiceRequest> list)
        {
            var getList = _IAPPMasterService.CheckScheduleMaintenanceServiceRequest(list.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAMCPlanPriceDiscount(AMCPlanPriceDiscountRequest request)
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetAMCPlanPriceDiscount(userId, request.AmcPlan);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetFeedbackExperiences()
        {
            var userId = User.Identity.Name;
            var getList = _IAPPMasterService.GetFeedbackExperiences(userId);
            return Ok(getList);
        }       
    }
}
