using LG_CustomerDataService.Interface;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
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
    public class MasterMaintenanceService : IMasterMaintenanceService
    {
        private readonly IMasterMaintenanceDataService _IMasterMaintenanceDataService;
        public MasterMaintenanceService(IMasterMaintenanceDataService IMasterMaintenanceDataService)
        {
            _IMasterMaintenanceDataService = IMasterMaintenanceDataService;
        }

        public Envelope<IEnumerable<StateMaster>> GetAllStates(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllStates(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<StateMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<StateMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<CityMaster>> GetAllCities(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllCities(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<CityMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<CityMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<LocationPincodeMaster>> GetAllLocation(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllLocation(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<LocationPincodeMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<LocationPincodeMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        
        public Envelope<IEnumerable<ProductCategoryMaster>> GetAllProductCategories(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllProductCategories(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ProductCategoryMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ProductCategoryMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<ModelMaster>> GetAllModels(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllModels(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<ModelMaster>> GetAllModelByCategory(string productMdCode, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllModels(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<SubCategoryMaster>> GetAllSubCategory(string productCode, string productName, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllSubCategory(productCode, productName , userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<SubCategoryMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<SubCategoryMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<SymptomMaster>> GetAllSymptoms(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllSymptoms(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<SymptomMaster> GetAllSymptomsById(Int64 symptomId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllSymptomsById(symptomId, userId, out message);
            return (result != null) ?
                new Envelope<SymptomMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<SymptomMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveSymptom(Int64 symptomId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveSymptom(symptomId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteSymptom(Int64 symptomId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteSymptom(symptomId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateSymptom(SymptomMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateSymptom(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> CreateSymptom(SymptomMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateSymptom(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        
        public Envelope<IEnumerable<TroubleshootMaster>> GetAllTroubleshoots(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllTroubleshoots(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<TroubleshootMaster> GetAllTroubleshootById(Int64 troubleshootId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllTroubleshootById(troubleshootId, userId, out message);
            return (result != null) ?
                new Envelope<TroubleshootMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<TroubleshootMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveTroubleshoot(Int64 troubleshootId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveTroubleshoot(troubleshootId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteTroubleshoot(Int64 troubleshootId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteTroubleshoot(troubleshootId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateTroubleshoot(TroubleshootMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateTroubleshoot(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> CreateTroubleshoot(TroubleshootMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateTroubleshoot(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        
        public Envelope<IEnumerable<FAQMaster>> GetAllFAQs(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllFAQs(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<FAQMaster> GetAllFAQById(Int64 faqId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllFAQById(faqId, userId, out message);
            return (result != null) ?
                new Envelope<FAQMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<FAQMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveFAQ(Int64 faqId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveFAQ(faqId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteFAQ(Int64 faqId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteFAQ(faqId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateFAQ(FAQMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateFAQ(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> CreateFAQ(FAQMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateFAQ(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        
        public Envelope<IEnumerable<FeedbackMaster>> GetAllFeedbacks(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllFeedbacks(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FeedbackMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FeedbackMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<FeedbackMaster> GetAllFeedbackById(Int64 feedbackId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllFeedbackById(feedbackId, userId, out message);
            return (result != null) ?
                new Envelope<FeedbackMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<FeedbackMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveFeedback(Int64 feedbackId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveFeedback(feedbackId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteFeedback(Int64 feedbackId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteFeedback(feedbackId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateFeedback(FeedbackMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateFeedback(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> CreateFeedback(FeedbackMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateFeedback(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<IEnumerable<ContactUsMaster>> GetAllContactUs(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllContactUs(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ContactUsMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ContactUsMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };

        }
        public Envelope<ContactUsMaster> GetContactUsById(Int64 contactId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetContactUsById(contactId, userId, out message);
            return (result != null) ?
                new Envelope<ContactUsMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ContactUsMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };

        }
        public Envelope<bool> UpdateContact(ContactUsMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateContact(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<IEnumerable<NotificationTemplateMaster>> GetAllNotificationTemplates(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllNotificationTemplates(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<NotificationTemplateMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<NotificationTemplateMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<NotificationTemplateMaster> GetNotificationTemplateById(Int64 templateId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetNotificationTemplateById(templateId, userId, out message);
            return (result != null) ?
                new Envelope<NotificationTemplateMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<NotificationTemplateMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveNotificationTemplate(Int64 templateId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveNotificationTemplate(templateId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateNotificationTemplate(NotificationTemplateMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateNotificationTemplate(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }


        public Envelope<IEnumerable<LoyaltyPointActivityMaster>> GetAllLoyaltyActivities(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllLoyaltyActivities(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<LoyaltyPointActivityMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<LoyaltyPointActivityMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<LoyaltyPointActivityMaster> GetLoyaltyActivityById(Int64 activityId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetLoyaltyActivityById(activityId, userId, out message);
            return (result != null) ?
                new Envelope<LoyaltyPointActivityMaster> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<LoyaltyPointActivityMaster> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> ActiveInactiveLoyaltyActivity(Int64 activityId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.ActiveInactiveLoyaltyActivity(activityId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateLoyaltyActivities(LoyaltyPointActivityMaster data)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateLoyaltyActivities(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> GetAllAMCPlanPriceDiscount(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllAMCPlanPriceDiscount(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<AMC_PLAN_PRICE_DISCOUNT> GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllAMCPlanPriceDiscountById(amcPlanPriceDiscountId, userId, out message);
            return (result != null) ?
                new Envelope<AMC_PLAN_PRICE_DISCOUNT> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMC_PLAN_PRICE_DISCOUNT> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> CreateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateAMCPlanPriceDiscount(data,userId,out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateAMCPlanPriceDiscount(data, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteAMCPlanPriceDiscount(amcPlanPriceDiscountId,userId,out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<IEnumerable<AMCRenewalDiscount>> GetAllAMCRenewalDiscount(string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllAMCRenewalDiscount(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<AMCRenewalDiscount>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<AMCRenewalDiscount>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<AMCRenewalDiscount> GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.GetAllAMCRenewalDiscountById(amcRenewalDiscountId, userId, out message);
            return (result != null) ?
                new Envelope<AMCRenewalDiscount> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCRenewalDiscount> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> CreateAMCRenewalDiscount(AMCRenewalDiscount data, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.CreateAMCRenewalDiscount(data, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateAMCRenewalDiscount(AMCRenewalDiscount data, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.UpdateAMCRenewalDiscount(data, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Created, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId, string userId)
        {
            var message = string.Empty;
            var result = _IMasterMaintenanceDataService.DeleteAMCRenewalDiscount(amcRenewalDiscountId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
    }
}
