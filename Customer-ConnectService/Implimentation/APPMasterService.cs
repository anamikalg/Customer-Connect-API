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
    public class APPMasterService : IAPPMasterService
    {
        private readonly IAPPMasterDataService _IAPPMasterDataService;
        public APPMasterService(IAPPMasterDataService IAPPMasterDataService)
        {
            _IAPPMasterDataService = IAPPMasterDataService;
        }

        public Envelope<String> GetStaticCommonData()
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetStaticCommonData(out message);
            return (result != null) ?
                new Envelope<String> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<String> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<StateMaster>> GetAllStates(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllStates(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<StateMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<StateMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<CityMaster>> GetAllCitiesByState(string userId, string stateCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllCitiesByState(userId, stateCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<CityMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<CityMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<LocationMaster>> GetAllLocationsByCity(string userId, string cityName, string stateCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllLocationsByCity(userId, cityName, stateCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<LocationMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<LocationMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<LocationPincodeMaster>> GetAllPincodesByLocation(string userId, string regionCode, string cityName, string stateCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllPincodesByLocation(userId, regionCode, cityName, stateCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<LocationPincodeMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<LocationPincodeMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<ProductCategoryMaster>> GetAllProductCategories(string categoryFor, string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllProductCategories(categoryFor, userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ProductCategoryMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ProductCategoryMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<ModelMaster>> GetAllModelsByCategory(string userId, string categoryCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllModelsByCategory(userId, categoryCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ModelMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<SubCategoryMaster>> GetAllSubCatByCategory(string userId, string categoryCode, string categoryName)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllSubCatByCategory(userId, categoryCode, categoryName, out message);
            return (result != null) ?
                new Envelope<IEnumerable<SubCategoryMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<SubCategoryMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<SymptomMaster>> GetAllActiveSymptoms(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveSymptoms(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<SymptomMaster>> GetAllActiveSymptomsByProduct(string categoryCode, string categoryName, string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveSymptomsByProduct(categoryCode, categoryName, userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<SymptomMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<ServiceTypeMaster>> GetAllActiveServiceTypes(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveServiceTypes(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ServiceTypeMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ServiceTypeMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }


        public Envelope<IEnumerable<WarrantyStatusMaster>> GetAllActiveWarrantyStatus(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveWarrantyStatus(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<WarrantyStatusMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<WarrantyStatusMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<WarrantyExtensionMaster>> GetAllActiveWarrantyExtensions(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveWarrantyExtensions(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<WarrantyExtensionMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<WarrantyExtensionMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<TroubleshootMaster>> GetAllActiveTroubleshoot(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveTroubleshoot(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<TroubleshootMaster>> GetAllActiveTroubleshootByCategory(string userId, string categoryCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveTroubleshootByCategory(userId, categoryCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TroubleshootMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<FAQMaster>> GetAllActiveFAQ(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveFAQ(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<FAQMaster>> GetAllActiveFAQByCategory(string userId, string categoryCode)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveFAQByCategory(userId, categoryCode, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FAQMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<FeedbackMaster>> GetAllActiveFeedbackQues(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveFeedbackQues(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FeedbackMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FeedbackMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<ContactUsMaster>> GetAllActiveContactUsDetails(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAllActiveContactUsDetails(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ContactUsMaster>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ContactUsMaster>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<BestCarePlan>> GetBestCarePlan(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetBestCarePlan(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<BestCarePlan>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<BestCarePlan>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<BestCarePlanNew>> GetBestCarePlanNew(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetBestCarePlanNew(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<BestCarePlanNew>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<BestCarePlanNew>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<MyProducts>> GetBestCarePlanProduct(string userId, string amcType)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetBestCarePlanProduct(userId, amcType, out message);
            return (result != null) ?
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<AMCProductDetails> GetAMCProductDetails(string userId, AMCProductDetailRequest objAmcProduct)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAMCProductDetails(userId, objAmcProduct, out message);
            return (result != null) ?
                new Envelope<AMCProductDetails> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCProductDetails> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<ReportData>> GetReportData(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetReportData(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ReportData>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ReportData>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<ReportData>> GetReportDataNew(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetReportDataNew(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ReportData>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ReportData>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<TrandingandRecentData> GetTrandingandRecentModules(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetTrandingandRecentModules(userId, out message);
            return (result != null) ?
                new Envelope<TrandingandRecentData> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<TrandingandRecentData> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<SearchData> GetSearchData(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetSearchData(userId, out message);
            return (result != null) ?
                new Envelope<SearchData> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
            new Envelope<SearchData> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<AMCRenewalDiscount> GetAMCRenewalDiscount(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAMCRenewalDiscount(userId, out message);
            return (result != null) ?
                new Envelope<AMCRenewalDiscount> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCRenewalDiscount> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> SubmitScheduleMaintenanceServiceRequest(ScheduleMaintenanceServiceRequest data)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.SubmitScheduleMaintenanceServiceRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CheckScheduleMaintenanceServiceRequest(CheckScheduleMaintenanceServiceRequest data)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.CheckScheduleMaintenanceServiceRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> GetAMCPlanPriceDiscount(string userId, string amcPlan)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetAMCPlanPriceDiscount(userId, amcPlan, out message);
            return (result != null) ?
                new Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<AMC_PLAN_PRICE_DISCOUNT>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<FeedbackExperience>> GetFeedbackExperiences(string userId)
        {
            var message = string.Empty;
            var result = _IAPPMasterDataService.GetFeedbackExperiences(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<FeedbackExperience>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<FeedbackExperience>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
    }
}
