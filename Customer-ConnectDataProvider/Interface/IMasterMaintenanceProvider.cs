using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataProvider.Interface
{
    public interface IMasterMaintenanceProvider
    {
        IEnumerable<StateMaster> GetAllStates(string userId, out string message);
        IEnumerable<CityMaster> GetAllCities(string userId,  out string message);        
        IEnumerable<LocationPincodeMaster> GetAllLocation(string userId, out string message);

        IEnumerable<ProductCategoryMaster> GetAllProductCategories(string userId, out string message);
        IEnumerable<ModelMaster> GetAllModels(string userId, out string message);
        IEnumerable<ModelMaster> GetAllModelByCategory(string productMdCode, string userId, out string message);
        IEnumerable<SubCategoryMaster> GetAllSubCategory(string productCode, string productName, string userId, out string message);

        IEnumerable<SymptomMaster> GetAllSymptoms(string userId, out string message);
        SymptomMaster GetAllSymptomsById(Int64 symptomId, string userId, out string message);
        bool ActiveInactiveSymptom(Int64 symptomId, string userId, out string message);
        bool DeleteSymptom(Int64 symptomId, string userId, out string message);
        bool UpdateSymptom(SymptomMaster data, out string message);
        bool CreateSymptom(SymptomMaster data, out string message);

        IEnumerable<TroubleshootMaster> GetAllTroubleshoots(string userId, out string message);
        TroubleshootMaster GetAllTroubleshootById(Int64 troubleshootId, string userId, out string message);
        bool ActiveInactiveTroubleshoot(Int64 troubleshootId, string userId, out string message);
        bool DeleteTroubleshoot(Int64 troubleshootId, string userId, out string message);
        bool UpdateTroubleshoot(TroubleshootMaster data, out string message);
        bool CreateTroubleshoot(TroubleshootMaster data, out string message);


        IEnumerable<FAQMaster> GetAllFAQs(string userId, out string message);
        FAQMaster GetAllFAQById(Int64 faqId, string userId, out string message);
        bool ActiveInactiveFAQ(Int64 faqId, string userId, out string message);
        bool DeleteFAQ(Int64 faqId, string userId, out string message);
        bool UpdateFAQ(FAQMaster data, out string message);
        bool CreateFAQ(FAQMaster data, out string message);

        IEnumerable<FeedbackMaster> GetAllFeedbacks(string userId, out string message);
        FeedbackMaster GetAllFeedbackById(Int64 feedbackId, string userId, out string message);
        bool ActiveInactiveFeedback(Int64 feedbackId, string userId, out string message);
        bool DeleteFeedback(Int64 feedbackId, string userId, out string message);
        bool UpdateFeedback(FeedbackMaster data, out string message);
        bool CreateFeedback(FeedbackMaster data, out string message);

        IEnumerable<ContactUsMaster> GetAllContactUs(string userId, out string message);
        ContactUsMaster GetContactUsById(Int64 contactId, string userId, out string message);
        bool UpdateContact(ContactUsMaster data, out string message);


        IEnumerable<NotificationTemplateMaster> GetAllNotificationTemplates(string userId, out string message);
        NotificationTemplateMaster GetNotificationTemplateById(Int64 templateId, string userId, out string message);
        bool ActiveInactiveNotificationTemplate(Int64 templateId, string userId, out string message);
        bool UpdateNotificationTemplate(NotificationTemplateMaster data, out string message);

        IEnumerable<LoyaltyPointActivityMaster> GetAllLoyaltyActivities(string userId, out string message);
        LoyaltyPointActivityMaster GetLoyaltyActivityById(Int64 activityId, string userId, out string message);
        bool ActiveInactiveLoyaltyActivity(Int64 activityId, string userId, out string message);
        bool UpdateLoyaltyActivities(LoyaltyPointActivityMaster data, out string message);

        IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAllAMCPlanPriceDiscount(string userId, out string message);
        AMC_PLAN_PRICE_DISCOUNT GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId, string userId, out string message);
        bool CreateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message);
        bool UpdateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message);
        bool DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId, string userId, out string message);

        IEnumerable<AMCRenewalDiscount> GetAllAMCRenewalDiscount(string userId, out string message);
        AMCRenewalDiscount GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId, string userId, out string message);
        bool CreateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message);
        bool UpdateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message);
        bool DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId, string userId, out string message);
    }
}
