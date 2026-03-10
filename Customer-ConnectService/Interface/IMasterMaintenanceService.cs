using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Interface
{
    public interface IMasterMaintenanceService
    {
        Envelope<IEnumerable<StateMaster>> GetAllStates(string userId);
        Envelope<IEnumerable<CityMaster>> GetAllCities(string userId);
        Envelope<IEnumerable<LocationPincodeMaster>> GetAllLocation(string userId);
        
        Envelope<IEnumerable<ProductCategoryMaster>> GetAllProductCategories(string userId);
        Envelope<IEnumerable<ModelMaster>> GetAllModels(string userId);
        Envelope<IEnumerable<ModelMaster>> GetAllModelByCategory(string productMdCode, string userId);
        Envelope<IEnumerable<SubCategoryMaster>> GetAllSubCategory(string productCode, string productName, string userId);


        Envelope<IEnumerable<SymptomMaster>> GetAllSymptoms(string userId);
        Envelope<SymptomMaster> GetAllSymptomsById(Int64 symptomId, string userId);
        Envelope<bool> ActiveInactiveSymptom(Int64 symptomId, string userId);
        Envelope<bool> DeleteSymptom(Int64 symptomId, string userId);
        Envelope<bool> UpdateSymptom(SymptomMaster data);
        Envelope<bool> CreateSymptom(SymptomMaster data);
        
        Envelope<IEnumerable<TroubleshootMaster>> GetAllTroubleshoots(string userId);
        Envelope<TroubleshootMaster> GetAllTroubleshootById(Int64 troubleshootId, string userId);
        Envelope<bool> ActiveInactiveTroubleshoot(Int64 troubleshootId, string userId);
        Envelope<bool> DeleteTroubleshoot(Int64 troubleshootId, string userId);
        Envelope<bool> UpdateTroubleshoot(TroubleshootMaster data);
        Envelope<bool> CreateTroubleshoot(TroubleshootMaster data);

        Envelope<IEnumerable<FAQMaster>> GetAllFAQs(string userId);
        Envelope<FAQMaster> GetAllFAQById(Int64 faqId, string userId);
        Envelope<bool> ActiveInactiveFAQ(Int64 faqId, string userId);
        Envelope<bool> DeleteFAQ(Int64 faqId, string userId);
        Envelope<bool> UpdateFAQ(FAQMaster data);
        Envelope<bool> CreateFAQ(FAQMaster data);
        
        Envelope<IEnumerable<FeedbackMaster>> GetAllFeedbacks(string userId);
        Envelope<FeedbackMaster> GetAllFeedbackById(Int64 feedbackId, string userId);
        Envelope<bool> ActiveInactiveFeedback(Int64 feedbackId, string userId);
        Envelope<bool> DeleteFeedback(Int64 feedbackId, string userId);
        Envelope<bool> UpdateFeedback(FeedbackMaster data);
        Envelope<bool> CreateFeedback(FeedbackMaster data);

        Envelope<IEnumerable<ContactUsMaster>> GetAllContactUs(string userId);
        Envelope<ContactUsMaster> GetContactUsById(Int64 contactId, string userId);
        Envelope<bool> UpdateContact(ContactUsMaster data);

        Envelope<IEnumerable<NotificationTemplateMaster>> GetAllNotificationTemplates(string userId);
        Envelope<NotificationTemplateMaster> GetNotificationTemplateById(Int64 templateId, string userId);
        Envelope<bool> ActiveInactiveNotificationTemplate(Int64 templateId, string userId);
        Envelope<bool> UpdateNotificationTemplate(NotificationTemplateMaster data);

        Envelope<IEnumerable<LoyaltyPointActivityMaster>> GetAllLoyaltyActivities(string userId);
        Envelope<LoyaltyPointActivityMaster> GetLoyaltyActivityById(Int64 activityId, string userId);
        Envelope<bool> ActiveInactiveLoyaltyActivity(Int64 activityId, string userId);
        Envelope<bool> UpdateLoyaltyActivities(LoyaltyPointActivityMaster data);

        Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> GetAllAMCPlanPriceDiscount(string userId);
        Envelope<AMC_PLAN_PRICE_DISCOUNT> GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId, string userId);
        Envelope<bool> CreateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId);
        Envelope<bool> UpdateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId);
        Envelope<bool> DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId, string userId);

        Envelope<IEnumerable<AMCRenewalDiscount>> GetAllAMCRenewalDiscount(string userId);
        Envelope<AMCRenewalDiscount> GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId, string userId);
        Envelope<bool> CreateAMCRenewalDiscount(AMCRenewalDiscount data, string userId);
        Envelope<bool> UpdateAMCRenewalDiscount(AMCRenewalDiscount data, string userId);
        Envelope<bool> DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId, string userId);
    }
}
