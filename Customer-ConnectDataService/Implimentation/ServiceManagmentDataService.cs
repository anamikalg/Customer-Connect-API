using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.AMCModel;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class ServiceManagmentDataService : IServiceManagmentDataService
    {
        private readonly IServiceManagmentProvider _IServiceManagmentProvider;
        public ServiceManagmentDataService(IServiceManagmentProvider IServiceManagmentProvider)
        {
            _IServiceManagmentProvider = IServiceManagmentProvider;
        }

        public bool SubmitMyProduct(MyProducts data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitMyProduct(data, out message));
        }
        public IEnumerable<MyProducts> GetUserProducts(string userId, out string message)
        {
            return _IServiceManagmentProvider.GetUserProducts(userId, out message);
        }

        public IEnumerable<MyProducts> GetUserProductsV1(string userId, out string message)
        {
            return _IServiceManagmentProvider.GetUserProductsV1(userId, out message);
        }

        public IEnumerable<MyProducts> GetAllProducts(out string message)
        {
            return _IServiceManagmentProvider.GetAllProducts( out message);
        }
        public MyProductFilter GetAllFilterProducts(MyProductFilter data, out string message)
        {
            return _IServiceManagmentProvider.GetAllFilterProducts(data, out message);
        }

        public bool DeleteUserProduct(DeleteProduct data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.DeleteUserProduct(data, out message));
        }

        public bool SubmitServiceRequest(ServiceRequest data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitServiceRequest(data, out message));
        }
        public bool CheckServiceRequest(CheckServiceRequest data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.CheckServiceRequest(data, out message));
        }
        public string GetServiceCharge(CheckServiceRequest data, out string message)
        {
            return _IServiceManagmentProvider.GetServiceCharge(data, out message);
        }

        public IEnumerable<TrackServiceRequest> GetTrackServiceRequest(string userId, out string message)
        {
            return _IServiceManagmentProvider.GetTrackServiceRequest(userId, out message);
        }

        public IEnumerable<Product> GetProducts(string userId, out string message)
        {
            return _IServiceManagmentProvider.GetProducts(userId, out message);
        }
    
        public bool CancelServiceRequest(CancelServiceRequest data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.CancelServiceRequest(data, out message));
        }
        public IEnumerable<TrackServiceRequest> GetAllServiceRequest(out string message)
        {
            return _IServiceManagmentProvider.GetAllServiceRequest(out message);
        }
    
        public ServiceRequestFilter GetAllFilterServiceRequest(ServiceRequestFilter data, out string message)
        {
            return _IServiceManagmentProvider.GetAllFilterServiceRequest(data, out message);
        }
        
        public ProductLink SubmitProductEnquiry(ProductEnquiry data, out string message)
        {
            return _IServiceManagmentProvider.SubmitProductEnquiry(data, out message);
        }
        public ProductLink SubmitProductEnquiryForMoreDetail(ProductEnquiry data, out string message)
        {
            return _IServiceManagmentProvider.SubmitProductEnquiryForMoreDetail(data, out message);
        }
        public IEnumerable<ProductEnquiry> GetProductEnquiry(string userId, out string message)
        {
            return _IServiceManagmentProvider.GetProductEnquiry(userId, out message);
        }
        public IEnumerable<ProductEnquiry> GetAllProductEnquiry(out string message)
        {
            return _IServiceManagmentProvider.GetAllProductEnquiry(out message);
        }
        public ProductEnquiryFilter GetAllFilterProductEnquiry(ProductEnquiryFilter data, out string message)
        {
            return _IServiceManagmentProvider.GetAllFilterProductEnquiry(data, out message);
        }

        public bool SubmitServiceAMCRequest(ExtendedWarranty data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitServiceAMCRequest(data, out message));
        }


        public bool SubmitUserFeedback(ServiceFeedback data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitUserFeedback(data, out message));
        }
        public bool SubmitUserContactRequest(UserContactUs data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitUserContactRequest(data, out message));
        }

        public bool SubmitUserFeedbackImpression(UserImpressionFeedback data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitUserFeedbackImpression(data, out message));
        }

        public AMCResponse GetAMCDatePrice(AMCDatePriceRequest data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCDatePrice(data, out message);
        }
        public List<AMCResponse> GetAMCDatePrice(List<AMCDatePriceRequest> data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCDatePrice(data, out message);
        }

        public AMCResponse AMCPurchaseRequest(AMCPurchaseRequest data, out string message)
        {
           return _IServiceManagmentProvider.AMCPurchaseRequest(data, out message);
        }

        public AMCResponse AMCPurchaseRequestNew(AMCPurchaseRequestNew data, out string message)
        {
            return _IServiceManagmentProvider.AMCPurchaseRequestNew(data, out message);
        }
        public List<AMCResponse> AMCPurchaseRequestNewList(List<AMCPurchaseRequestNew> data, out string message)
        {
            return _IServiceManagmentProvider.AMCPurchaseRequestNewList(data, out message);
        }

        public string AMCPurchasePaymentStatus(string userId, string orderId, out string message)
        {
            return Convert.ToString(_IServiceManagmentProvider.AMCPurchasePaymentStatus(userId, orderId, out message));
        }

        public string AMCStatus(string userId, AMCStatusModel model, out string message)
        {
            return Convert.ToString(_IServiceManagmentProvider.AMCStatus(userId, model, out message));
        }

        public string UpdatePaymentStatus(out string message)
        {
            return Convert.ToString(_IServiceManagmentProvider.UpdatePaymentStatus(out message));
        }

        public bool AMCPineStatusUpdate(PineStausUpdate data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.AMCPineStatusUpdate(data, out message));
        }

        public bool SubmitFeedbackReminderAction(ServiceFeedbackReminder data, out string message)
        {
            return Convert.ToBoolean(_IServiceManagmentProvider.SubmitFeedbackReminderAction(data, out message));
        }
        public string Getpaymentresponse(decimal amount, string order_id,string userid, string output, string chair)
        {
            return _IServiceManagmentProvider.Getpaymentresponse(amount, order_id, userid,output,chair);
        }
        public ProdWNTPeriod GetWarrantyPeriod(string userId, string prod_Code, out string message)
        {
            return _IServiceManagmentProvider.GetWarrantyPeriod(userId, prod_Code, out message);
        }
        public IEnumerable<AMCCategoryResponse> GetAMCCategory(AMCCategoryRequest data, out string message) 
        {
            return _IServiceManagmentProvider.GetAMCCategory(data, out message);
        }
        public List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryList(List<AMCCategoryRequest> data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCCategoryList(data, out message);
        }
        public IEnumerable<AMCTypeNameResponse> GetAMCTypeName(AMCTypeNameRequest data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCTypeName(data, out message);
        }
        public IEnumerable<AMCCategoryResponse> GetAMCCategoryRenew(AMCCategoryRequest data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCCategoryRenew(data, out message);
        }
        public List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryRenewList(List<AMCCategoryRequest> data, out string message)
        {
            return _IServiceManagmentProvider.GetAMCCategoryRenewList(data, out message);
        }
    }
}
