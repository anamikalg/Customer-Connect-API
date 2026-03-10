using LG_Customer.ArchitectHelperModel;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using System.Web.Http.Cors;
using System.Web.Http.Results;
using System.Web.WebPages;

namespace LG_Customer.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class MasterMaintenanceController : ApiController
    {
        private readonly IMasterMaintenanceService _IMasterMaintenanceService;
        private readonly string BannerPath = ConfigurationManager.AppSettings["BannerImagePath"];
        /// <summary>
        /// 
        /// </summary>
        public MasterMaintenanceController(IMasterMaintenanceService IMasterMaintenanceService)
        {
            _IMasterMaintenanceService = IMasterMaintenanceService;
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllStates()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllStates(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllCities()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllCities(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllLocation()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllLocation(userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllProductCategories()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllProductCategories(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllModels()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllModels(userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllModelByCategory(string productMdCode)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllModelByCategory(productMdCode, userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllSubCategory(string productCode, string productName)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllSubCategory(productCode, productName, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllSymptoms()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllSymptoms(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllSymptomsById(Int64 symptomId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllSymptomsById(symptomId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveSymptom(Int64 symptomId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveSymptom(symptomId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteSymptom(Int64 symptomId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteSymptom(symptomId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateSymptom(Envelope<SymptomMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateSymptom(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateSymptom(Envelope<SymptomMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateSymptom(data.Data);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllTroubleshoots()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllTroubleshoots(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllTroubleshootById(Int64 troubleshootId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllTroubleshootById(troubleshootId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveTroubleshoot(Int64 troubleshootId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveTroubleshoot(troubleshootId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteTroubleshoot(Int64 troubleshootId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteTroubleshoot(troubleshootId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateTroubleshoot(Envelope<TroubleshootMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateTroubleshoot(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateTroubleshoot(Envelope<TroubleshootMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateTroubleshoot(data.Data);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFAQs()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllFAQs(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFAQById(Int64 faqId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllFAQById(faqId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveFAQ(Int64 faqId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveFAQ(faqId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteFAQ(Int64 faqId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteFAQ(faqId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateFAQ(Envelope<FAQMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateFAQ(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateFAQ(Envelope<FAQMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateFAQ(data.Data);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFeedbacks()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllFeedbacks(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllFeedbackById(Int64 feedbackId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllFeedbackById(feedbackId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveFeedback(Int64 feedbackId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveFeedback(feedbackId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteFeedback(Int64 feedbackId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteFeedback(feedbackId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateFeedback(Envelope<FeedbackMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateFeedback(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateFeedback(Envelope<FeedbackMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateFeedback(data.Data);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllContactUs()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllContactUs(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetContactUsById(Int64 contactId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetContactUsById(contactId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateContact(Envelope<ContactUsMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateContact(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllNotificationTemplates()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllNotificationTemplates(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetNotificationTemplateById(Int64 templateId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetNotificationTemplateById(templateId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveNotificationTemplate(Int64 templateId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveNotificationTemplate(templateId, userId);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateNotificationTemplate(Envelope<NotificationTemplateMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateNotificationTemplate(data.Data);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllLoyaltyActivities()
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllLoyaltyActivities(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetLoyaltyActivityById(Int64 activityId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetLoyaltyActivityById(activityId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult ActiveInactiveLoyaltyActivity(Int64 activityId)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.ActiveInactiveLoyaltyActivity(activityId, userId);
            return Ok(getList);
        }


        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateLoyaltyActivities(Envelope<LoyaltyPointActivityMaster> data)
        {

            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateLoyaltyActivities(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllAMCPlanPriceDiscount()
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllAMCPlanPriceDiscount(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllAMCPlanPriceDiscountById(amcPlanPriceDiscountId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateAMCPlanPriceDiscount(Envelope<AMC_PLAN_PRICE_DISCOUNT> data)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateAMCPlanPriceDiscount(data.Data, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateAMCPlanPriceDiscount(Envelope<AMC_PLAN_PRICE_DISCOUNT> data)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateAMCPlanPriceDiscount(data.Data, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteAMCPlanPriceDiscount(amcPlanPriceDiscountId, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllAMCRenewalDiscount()
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllAMCRenewalDiscount(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.GetAllAMCRenewalDiscountById(amcRenewalDiscountId, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult CreateAMCRenewalDiscount(Envelope<AMCRenewalDiscount> data)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.CreateAMCRenewalDiscount(data.Data, userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateAMCRenewalDiscount(Envelope<AMCRenewalDiscount> data)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.UpdateAMCRenewalDiscount(data.Data, userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId)
        {
            string userId = User.Identity.Name;
            var getList = _IMasterMaintenanceService.DeleteAMCRenewalDiscount(amcRenewalDiscountId, userId);
            return Ok(getList);
        }       

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetAllBannerImage()
        {
            string userId = User.Identity.Name;
            var result = GetBannerImages();
            string message = result != null ? "Data found." : "No banner images found.";
            var response = new Envelope<object>
            {
                Data = result,
                Message = message,
                MessageCode = result != null ? (int)Acceptable.Found : (int)NotAcceptable.NotFound
            };
            return Ok(response);
        }

        private object GetBannerImages()
        {
            var imageNames = ConfigurationManager.AppSettings["BannerImages"]?.Split(',');
            var baseUrl = ConfigurationManager.AppSettings["BannerImageAccessPath"];

            if (imageNames == null)
                return null;

            var images = imageNames.Select((path, index) => new
            {
                Id = index + 1,
                ImageName = imageNames[index],
                ImagePath = path,
                Image_Path = baseUrl + path.Replace("\\", "/"),
                IsActive = true,
                IsDeleted = false
            });
            return images;
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetBannerImageById(int bannerImageId)
        {            
            var imageNames = ConfigurationManager.AppSettings["BannerImages"]?.Split(',');
            var baseUrl = ConfigurationManager.AppSettings["BannerImageAccessPath"];

            if (imageNames == null || bannerImageId < 1 || bannerImageId > imageNames.Length)
                return NotFound();

            var path = imageNames[bannerImageId - 1];
            var imageName = imageNames[bannerImageId - 1];
            var fullUrl = baseUrl + path.Replace("\\", "/");

            var image = new
            {
                Id = bannerImageId,
                ImageName = imageName,
                ImagePath = path,
                Image_Path = fullUrl,
                IsActive = true,
                IsDeleted = false
            };

            return Ok(new Envelope<object> { Data = image, Message = image != null ? "Data found" : "No data found", MessageCode = image != null ? (int)Acceptable.Found : (int)NotAcceptable.NotFound });
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult UpdateBannerImage(int bannerImageId, [FromBody] Envelope<BannerImageResponseViewModel> request)
        {
            var imageNames = ConfigurationManager.AppSettings["BannerImages"]?.Split(',');

            if (imageNames == null || bannerImageId < 1 || bannerImageId > imageNames.Length)
                return BadRequest("Invalid ID");

            if (request == null || request.Data == null)
                return BadRequest("Invalid data.");

            var bannerImage = request.Data;

            // Validate image path if needed
            if (string.IsNullOrEmpty(bannerImage.Image_Path))
                return BadRequest("Image path is required.");

            var fileName = imageNames[bannerImageId - 1];
            var filePath = Path.Combine(BannerPath, fileName);

            try
            {
                // Convert base64 to image and save file
                var base64Data = bannerImage.Image_Path.Substring(bannerImage.Image_Path.IndexOf(",") + 1);
                var bytes = Convert.FromBase64String(base64Data);

                // Save the uploaded file
                File.WriteAllBytes(filePath, bytes);
                return Ok(new Envelope<bool> { Data = true, MessageCode = (int)Acceptable.Created, Message = "Banner Image Updated." });  // Return true if the image update was successful
            }
            catch (Exception ex)
            {
                // Log error (optional)
                return Ok(new Envelope<bool> { Data = false, MessageCode = (int)Acceptable.Created, Message = ex.Message }); // Return false if an error occurred while saving the image
            }
        }
    }
}
