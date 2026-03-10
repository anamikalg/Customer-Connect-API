using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class MasterMaintenanceDataService : IMasterMaintenanceDataService
    {
        private readonly IMasterMaintenanceProvider _IMasterMaintenanceProvider;

        public MasterMaintenanceDataService(IMasterMaintenanceProvider IMasterMaintenanceProvider)
        {
            _IMasterMaintenanceProvider = IMasterMaintenanceProvider;
        }

        public IEnumerable<StateMaster> GetAllStates(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllStates(userId, out message);
        }
        public IEnumerable<CityMaster> GetAllCities(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllCities(userId, out message);
        }
        public IEnumerable<LocationPincodeMaster> GetAllLocation(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllLocation(userId, out message);
        }

        public IEnumerable<ProductCategoryMaster> GetAllProductCategories(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllProductCategories(userId, out message);
        }
        public IEnumerable<ModelMaster> GetAllModels(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllModels(userId, out message);
        }
        public IEnumerable<ModelMaster> GetAllModelByCategory(string productMdCode, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllModelByCategory(productMdCode, userId, out message);
        }
        public IEnumerable<SubCategoryMaster> GetAllSubCategory(string productCode, string productName, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllSubCategory(productCode, productName,userId, out message);
        }

        public IEnumerable<SymptomMaster> GetAllSymptoms(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllSymptoms(userId, out message);
        }
        public SymptomMaster GetAllSymptomsById(Int64 symptomId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllSymptomsById(symptomId,userId, out message);
        }
        public bool ActiveInactiveSymptom(Int64 symptomId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveSymptom(symptomId, userId, out message);
        }
        public bool DeleteSymptom(Int64 symptomId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteSymptom(symptomId, userId, out message);
        }
        public bool UpdateSymptom(SymptomMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateSymptom(data, out message);
        }
        public bool CreateSymptom(SymptomMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.CreateSymptom(data, out message);
        }

        public IEnumerable<TroubleshootMaster> GetAllTroubleshoots(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllTroubleshoots( userId, out message);
        }
        public TroubleshootMaster GetAllTroubleshootById(Int64 troubleshootId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllTroubleshootById(troubleshootId, userId, out message);
        }
        public bool ActiveInactiveTroubleshoot(Int64 troubleshootId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveTroubleshoot(troubleshootId, userId, out message);
        }
        public bool DeleteTroubleshoot(Int64 troubleshootId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteTroubleshoot(troubleshootId, userId, out message);
        }
        public bool UpdateTroubleshoot(TroubleshootMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateTroubleshoot(data, out message);
        }
        public bool CreateTroubleshoot(TroubleshootMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.CreateTroubleshoot(data, out message);
        }


        public IEnumerable<FAQMaster> GetAllFAQs(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllFAQs(userId, out message);
        }
        public FAQMaster GetAllFAQById(Int64 faqId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllFAQById(faqId,userId, out message);
        }
        public bool ActiveInactiveFAQ(Int64 faqId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveFAQ(faqId, userId, out message);
        }
        public bool DeleteFAQ(Int64 faqId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteFAQ(faqId, userId, out message);
        }
        public bool UpdateFAQ(FAQMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateFAQ(data, out message);
        }
        public bool CreateFAQ(FAQMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.CreateFAQ(data, out message);
        }
        
        public IEnumerable<FeedbackMaster> GetAllFeedbacks(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllFeedbacks(userId, out message);
        }
        public FeedbackMaster GetAllFeedbackById(Int64 feedbackId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllFeedbackById(feedbackId, userId, out message);
        }
        public bool ActiveInactiveFeedback(Int64 feedbackId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveFeedback(feedbackId, userId, out message);
        }
        public bool DeleteFeedback(Int64 feedbackId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteFeedback(feedbackId, userId, out message);
        }
        public bool UpdateFeedback(FeedbackMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateFeedback(data, out message);
        }
        public bool CreateFeedback(FeedbackMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.CreateFeedback(data, out message);
        }

        public IEnumerable<ContactUsMaster> GetAllContactUs(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllContactUs(userId, out message);
        }
        public ContactUsMaster GetContactUsById(Int64 contactId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetContactUsById(contactId, userId, out message);
        }
        public bool UpdateContact(ContactUsMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateContact(data, out message);
        }

        public IEnumerable<NotificationTemplateMaster> GetAllNotificationTemplates(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllNotificationTemplates(userId, out message);
        }
        public NotificationTemplateMaster GetNotificationTemplateById(Int64 templateId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetNotificationTemplateById(templateId, userId, out message);
        }
        public bool ActiveInactiveNotificationTemplate(Int64 templateId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveNotificationTemplate(templateId, userId, out message);
        }
        public bool UpdateNotificationTemplate(NotificationTemplateMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateNotificationTemplate(data, out message);
        }



        public IEnumerable<LoyaltyPointActivityMaster> GetAllLoyaltyActivities(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllLoyaltyActivities( userId, out message);
        }
        public LoyaltyPointActivityMaster GetLoyaltyActivityById(Int64 activityId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetLoyaltyActivityById(activityId, userId, out message);
        }
        public bool ActiveInactiveLoyaltyActivity(Int64 activityId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.ActiveInactiveLoyaltyActivity(activityId, userId, out message);
        }
        public bool UpdateLoyaltyActivities(LoyaltyPointActivityMaster data, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateLoyaltyActivities(data, out message);
        }

        public IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAllAMCPlanPriceDiscount(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllAMCPlanPriceDiscount(userId, out message);
        }
        public AMC_PLAN_PRICE_DISCOUNT GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllAMCPlanPriceDiscountById(amcPlanPriceDiscountId, userId, out message);
        }
        public bool CreateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.CreateAMCPlanPriceDiscount(data, userId, out message);
        }
        public bool UpdateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateAMCPlanPriceDiscount(data, userId, out message);
        }
        public bool DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteAMCPlanPriceDiscount(amcPlanPriceDiscountId, userId, out message);
        }

        public IEnumerable<AMCRenewalDiscount> GetAllAMCRenewalDiscount(string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllAMCRenewalDiscount(userId, out message);
        }
        public AMCRenewalDiscount GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.GetAllAMCRenewalDiscountById(amcRenewalDiscountId, userId, out message);
        }
        public bool CreateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.CreateAMCRenewalDiscount(data, userId, out message);
        }
        public bool UpdateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.UpdateAMCRenewalDiscount(data, userId, out message);
        }
        public bool DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId, string userId, out string message)
        {
            return _IMasterMaintenanceProvider.DeleteAMCRenewalDiscount(amcRenewalDiscountId, userId, out message);
        }
    }
}
