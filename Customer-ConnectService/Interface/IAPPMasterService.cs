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
    public interface IAPPMasterService
    {
        Envelope<String> GetStaticCommonData();
        Envelope<IEnumerable<StateMaster>> GetAllStates(string userId);
        Envelope<IEnumerable<CityMaster>> GetAllCitiesByState(string userId, string stateCode);
        Envelope<IEnumerable<LocationMaster>> GetAllLocationsByCity(string userId, string cityName, string stateCode);
        Envelope<IEnumerable<LocationPincodeMaster>> GetAllPincodesByLocation(string userId, string regionCode, string cityName, string stateCode);

        Envelope<IEnumerable<ProductCategoryMaster>> GetAllProductCategories(string categoryFor, string userId);
        Envelope<IEnumerable<ModelMaster>> GetAllModelsByCategory(string userId, string categoryCode);
        Envelope<IEnumerable<SubCategoryMaster>> GetAllSubCatByCategory(string userId, string categoryCode, string categoryName);

        Envelope<IEnumerable<SymptomMaster>> GetAllActiveSymptoms(string userId);
        Envelope<IEnumerable<SymptomMaster>> GetAllActiveSymptomsByProduct(string categoryCode, string categoryName, string userId);
        Envelope<IEnumerable<ServiceTypeMaster>> GetAllActiveServiceTypes(string userId);
        Envelope<IEnumerable<WarrantyStatusMaster>> GetAllActiveWarrantyStatus(string userId);
        Envelope<IEnumerable<WarrantyExtensionMaster>> GetAllActiveWarrantyExtensions(string userId);

        Envelope<IEnumerable<TroubleshootMaster>> GetAllActiveTroubleshoot(string userId);
        Envelope<IEnumerable<TroubleshootMaster>> GetAllActiveTroubleshootByCategory(string userId, string categoryCode);
        Envelope<IEnumerable<FAQMaster>> GetAllActiveFAQ(string userId);
        Envelope<IEnumerable<FAQMaster>> GetAllActiveFAQByCategory(string userId, string categoryCode);

        Envelope<IEnumerable<FeedbackMaster>> GetAllActiveFeedbackQues(string userId);
        Envelope<IEnumerable<ContactUsMaster>> GetAllActiveContactUsDetails(string userId);
        Envelope<IEnumerable<BestCarePlan>> GetBestCarePlan(string userId);
        Envelope<IEnumerable<BestCarePlanNew>> GetBestCarePlanNew(string userId);
        Envelope<IEnumerable<MyProducts>> GetBestCarePlanProduct(string userId, string amcType);
        Envelope<AMCProductDetails> GetAMCProductDetails(string userId,AMCProductDetailRequest objAmcProduct);
        Envelope<IEnumerable<ReportData>> GetReportData(string userId);
        Envelope<IEnumerable<ReportData>> GetReportDataNew(string userId);
        Envelope<TrandingandRecentData> GetTrandingandRecentModules(string userId);
        Envelope<SearchData> GetSearchData(string userId);
        Envelope<AMCRenewalDiscount> GetAMCRenewalDiscount(string userId);
        Envelope<bool> SubmitScheduleMaintenanceServiceRequest(ScheduleMaintenanceServiceRequest data);
        Envelope<bool> CheckScheduleMaintenanceServiceRequest(CheckScheduleMaintenanceServiceRequest data);
        Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> GetAMCPlanPriceDiscount(string userId, string amcPlan);
        Envelope<IEnumerable<FeedbackExperience>> GetFeedbackExperiences(string userId);
    }
}
