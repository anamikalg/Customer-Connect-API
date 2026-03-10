using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface IAPPMasterDataService
    {
        String GetStaticCommonData(out string message);
        IEnumerable<StateMaster> GetAllStates(string userId, out string message);
        IEnumerable<CityMaster> GetAllCitiesByState(string userId, string stateCode, out string message);
        IEnumerable<LocationMaster> GetAllLocationsByCity(string userId, string cityName, string stateCode, out string message);
        IEnumerable<LocationPincodeMaster> GetAllPincodesByLocation(string userId, string regionCode, string cityName, string stateCode, out string message);

        IEnumerable<ProductCategoryMaster> GetAllProductCategories(string categoryFor, string userId, out string message);
        IEnumerable<ModelMaster> GetAllModelsByCategory(string userId, string categoryCode, out string message);
        IEnumerable<SubCategoryMaster> GetAllSubCatByCategory(string userId, string categoryCode, string categoryName, out string message);

        IEnumerable<SymptomMaster> GetAllActiveSymptoms(string userId, out string message);
        IEnumerable<SymptomMaster> GetAllActiveSymptomsByProduct(string categoryCode, string categoryName, string userId, out string message);

        IEnumerable<ServiceTypeMaster> GetAllActiveServiceTypes(string userId, out string message);
        
        IEnumerable<WarrantyStatusMaster> GetAllActiveWarrantyStatus(string userId, out string message);
        IEnumerable<WarrantyExtensionMaster> GetAllActiveWarrantyExtensions(string userId, out string message);

        IEnumerable<TroubleshootMaster> GetAllActiveTroubleshoot(string userId, out string message);
        IEnumerable<TroubleshootMaster> GetAllActiveTroubleshootByCategory(string userId, string categoryCode, out string message);
        IEnumerable<FAQMaster> GetAllActiveFAQ(string userId, out string message);
        IEnumerable<FAQMaster> GetAllActiveFAQByCategory(string userId, string categoryCode, out string message);

        IEnumerable<FeedbackMaster> GetAllActiveFeedbackQues(string userId, out string message);
        IEnumerable<ContactUsMaster> GetAllActiveContactUsDetails(string userId, out string message);
        IEnumerable<BestCarePlan> GetBestCarePlan(string userId, out string message);
        IEnumerable<BestCarePlanNew> GetBestCarePlanNew(string userId, out string message);
        IEnumerable<MyProducts> GetBestCarePlanProduct(string userId, string amcType, out string message);
        AMCProductDetails GetAMCProductDetails(string userId, AMCProductDetailRequest objAmcProduct, out string message);
        IEnumerable<ReportData> GetReportData(string  userId, out string message);
        IEnumerable<ReportData> GetReportDataNew(string userId, out string message);
        TrandingandRecentData GetTrandingandRecentModules(string userId, out string message);
        SearchData GetSearchData(string userId, out string message);
        AMCRenewalDiscount GetAMCRenewalDiscount(string userId, out string message);
        bool SubmitScheduleMaintenanceServiceRequest(ScheduleMaintenanceServiceRequest data, out string message);
        bool CheckScheduleMaintenanceServiceRequest(CheckScheduleMaintenanceServiceRequest data, out string message);
        IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAMCPlanPriceDiscount(string userId, string amcPlan, out string message);
        IEnumerable<FeedbackExperience> GetFeedbackExperiences(string userId,out string message);
    }
}
