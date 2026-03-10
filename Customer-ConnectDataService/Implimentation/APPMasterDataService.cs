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
    public class APPMasterDataService : IAPPMasterDataService
    {
        private readonly IAPPMasterProvider _IAPPMasterProvider;
        public APPMasterDataService(IAPPMasterProvider IAPPMasterProvider)
        {
            _IAPPMasterProvider = IAPPMasterProvider;
        }

        public String GetStaticCommonData(out string message)
        {
            return _IAPPMasterProvider.GetStaticCommonData(out message);
        }
        public IEnumerable<StateMaster> GetAllStates(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllStates(userId, out message);
        }
        public IEnumerable<CityMaster> GetAllCitiesByState(string userId, string stateCode, out string message)
        {
            return _IAPPMasterProvider.GetAllCitiesByState(userId, stateCode, out message);
        }
        public IEnumerable<LocationMaster> GetAllLocationsByCity(string userId, string cityName, string stateCode, out string message)
        {
            return _IAPPMasterProvider.GetAllLocationsByCity(userId, cityName, stateCode, out message);
        }
        public IEnumerable<LocationPincodeMaster> GetAllPincodesByLocation(string userId, string regionCode, string cityName, string stateCode, out string message)
        {
            return _IAPPMasterProvider.GetAllPincodesByLocation(userId, regionCode, cityName, stateCode, out message);
        }
         
        public IEnumerable<ProductCategoryMaster> GetAllProductCategories(string categoryFor, string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllProductCategories(categoryFor, userId, out message);
        }
        public IEnumerable<ModelMaster> GetAllModelsByCategory(string userId, string categoryCode, out string message)
        {
            return _IAPPMasterProvider.GetAllModelsByCategory(userId, categoryCode, out message);
        }

        public IEnumerable<SubCategoryMaster> GetAllSubCatByCategory(string userId, string categoryCode, string categoryName, out string message)
        {
            return _IAPPMasterProvider.GetAllSubCatByCategory(userId, categoryCode, categoryName, out message);
        }


        public IEnumerable<SymptomMaster> GetAllActiveSymptoms(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveSymptoms(userId, out message);
        }
        public IEnumerable<SymptomMaster> GetAllActiveSymptomsByProduct(string categoryCode, string categoryName, string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveSymptomsByProduct(categoryCode, categoryName, userId, out message);
        }

        public IEnumerable<ServiceTypeMaster> GetAllActiveServiceTypes(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveServiceTypes(userId, out message);
        }
        public IEnumerable<WarrantyStatusMaster> GetAllActiveWarrantyStatus(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveWarrantyStatus(userId, out message);
        }
        public IEnumerable<WarrantyExtensionMaster> GetAllActiveWarrantyExtensions(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveWarrantyExtensions(userId, out message);
        }
        
        public IEnumerable<TroubleshootMaster> GetAllActiveTroubleshoot(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveTroubleshoot(userId, out message);
        }
        public IEnumerable<TroubleshootMaster> GetAllActiveTroubleshootByCategory(string userId, string categoryCode, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveTroubleshootByCategory(userId, categoryCode, out message);
        }
        public IEnumerable<FAQMaster> GetAllActiveFAQ(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveFAQ(userId, out message);
        }
        public IEnumerable<FAQMaster> GetAllActiveFAQByCategory(string userId, string categoryCode, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveFAQByCategory(userId, categoryCode, out message);
        }
        
        public IEnumerable<FeedbackMaster> GetAllActiveFeedbackQues(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveFeedbackQues(userId, out message);
        }
        public IEnumerable<ContactUsMaster> GetAllActiveContactUsDetails(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAllActiveContactUsDetails(userId, out message);
        }

        public IEnumerable<BestCarePlan> GetBestCarePlan(string userId,out string message)
        {
            return _IAPPMasterProvider.GetBestCarePlan(userId, out message);
        }

        public IEnumerable<BestCarePlanNew> GetBestCarePlanNew(string userId, out string message)
        {
            return _IAPPMasterProvider.GetBestCarePlanNew(userId, out message);
        }

        public IEnumerable<MyProducts> GetBestCarePlanProduct(string userId, string amcType, out string message)
        {
            return _IAPPMasterProvider.GetBestCarePlanProduct(userId, amcType, out message);
        }
        public AMCProductDetails GetAMCProductDetails(string userId, AMCProductDetailRequest objAmcProduct, out string message)
        {
            return _IAPPMasterProvider.GetAMCProductDetails(userId, objAmcProduct, out message);
        }
        public IEnumerable<ReportData> GetReportData(string userId, out string message)
        {
            return _IAPPMasterProvider.GetReportData(userId, out message);
        }
        public IEnumerable<ReportData> GetReportDataNew(string userId, out string message)
        {
            return _IAPPMasterProvider.GetReportDataNew(userId, out message);
        }
        public TrandingandRecentData GetTrandingandRecentModules(string userId, out string message)
        {
            return _IAPPMasterProvider.GetTrandingandRecentModules(userId, out message);
        }
        public SearchData GetSearchData(string userId, out string message)
        {
            return _IAPPMasterProvider.GetSearchData(userId, out message);
        }
        public AMCRenewalDiscount GetAMCRenewalDiscount(string userId, out string message)
        {
            return _IAPPMasterProvider.GetAMCRenewalDiscount(userId, out message);
        }
        public bool SubmitScheduleMaintenanceServiceRequest(ScheduleMaintenanceServiceRequest data,out string message)
        {
            return Convert.ToBoolean(_IAPPMasterProvider.SubmitScheduleMaintenanceServiceRequest(data, out message));
        }
        public bool CheckScheduleMaintenanceServiceRequest(CheckScheduleMaintenanceServiceRequest data, out string message)
        {
            return Convert.ToBoolean(_IAPPMasterProvider.CheckScheduleMaintenanceServiceRequest(data,out message));
        }
        public IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAMCPlanPriceDiscount(string userId, string amcPlan, out string message)
        {
            return _IAPPMasterProvider.GetAMCPlanPriceDiscount(userId, amcPlan, out message);
        }
        public IEnumerable<FeedbackExperience> GetFeedbackExperiences(string userId, out string message)
        {
            return _IAPPMasterProvider.GetFeedbackExperiences(userId, out message);
        }
    }
}
