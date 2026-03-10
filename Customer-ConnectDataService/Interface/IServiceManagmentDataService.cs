using LG_CustomerModel.AMCModel;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface IServiceManagmentDataService
    {
        bool SubmitMyProduct(MyProducts data, out string message);
        IEnumerable<MyProducts> GetUserProducts(string userId, out string message);
        IEnumerable<MyProducts> GetAllProducts(out string message);
        IEnumerable<MyProducts> GetUserProductsV1(string userId, out string message);
        MyProductFilter GetAllFilterProducts(MyProductFilter data, out string message);
        bool DeleteUserProduct(DeleteProduct data, out string message);

        bool SubmitServiceRequest(ServiceRequest data, out string message);
        bool CheckServiceRequest(CheckServiceRequest data, out string message);
        string GetServiceCharge(CheckServiceRequest data, out string message);
        IEnumerable<TrackServiceRequest> GetTrackServiceRequest(string userId, out string message);
        IEnumerable<Product> GetProducts(string userId,out string message);
        bool CancelServiceRequest(CancelServiceRequest data, out string message);
        IEnumerable<TrackServiceRequest> GetAllServiceRequest(out string message);
        ServiceRequestFilter GetAllFilterServiceRequest(ServiceRequestFilter data, out string message);

        ProductLink SubmitProductEnquiry(ProductEnquiry data, out string message);
        ProductLink SubmitProductEnquiryForMoreDetail(ProductEnquiry data, out string message);
        IEnumerable<ProductEnquiry> GetProductEnquiry(string userId, out string message);
        IEnumerable<ProductEnquiry> GetAllProductEnquiry(out string message);
        ProductEnquiryFilter GetAllFilterProductEnquiry(ProductEnquiryFilter data, out string message);

        bool SubmitServiceAMCRequest(ExtendedWarranty data, out string message);

        bool SubmitUserFeedback(ServiceFeedback data, out string message);
        bool SubmitUserContactRequest(UserContactUs data, out string message);

        bool SubmitUserFeedbackImpression(UserImpressionFeedback data, out string message);

        AMCResponse GetAMCDatePrice(AMCDatePriceRequest data, out string message);
        List<AMCResponse> GetAMCDatePrice(List<AMCDatePriceRequest> data, out string message);
        AMCResponse AMCPurchaseRequest(AMCPurchaseRequest data, out string message);
        AMCResponse AMCPurchaseRequestNew(AMCPurchaseRequestNew data, out string message);
        List<AMCResponse> AMCPurchaseRequestNewList(List<AMCPurchaseRequestNew> data, out string message);
        string AMCPurchasePaymentStatus(string userId, string orderId, out string message);
        string AMCStatus(string userId, AMCStatusModel model, out string message);
        string UpdatePaymentStatus(out string message);
        bool AMCPineStatusUpdate(PineStausUpdate data, out string message);

        bool SubmitFeedbackReminderAction(ServiceFeedbackReminder data, out string message);
        string Getpaymentresponse(decimal amount, string order_id,string userid, string output, string chair);
        ProdWNTPeriod GetWarrantyPeriod(string userId,string prod_Code, out string message);
        IEnumerable<AMCCategoryResponse> GetAMCCategory(AMCCategoryRequest data, out string message);
        List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryList(List<AMCCategoryRequest> data, out string message);
        IEnumerable<AMCTypeNameResponse> GetAMCTypeName(AMCTypeNameRequest data, out string message);
        IEnumerable<AMCCategoryResponse> GetAMCCategoryRenew(AMCCategoryRequest data, out string message);
        List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryRenewList(List<AMCCategoryRequest> data, out string message);
    }
}
