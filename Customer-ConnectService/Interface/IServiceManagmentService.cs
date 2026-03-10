using LG_CustomerUtility;
using LG_CustomerModel.ServiceManagementModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LG_CustomerModel.UserManagement;
using LG_CustomerModel.AMCModel;

namespace LG_CustomerService.Interface
{
    public interface IServiceManagmentService
    {
        Envelope<bool> SubmitMyProduct(MyProducts data);
        Envelope<IEnumerable<MyProducts>> GetUserProducts(string userId);
        Envelope<IEnumerable<MyProducts>> GetAllProducts();
        Envelope<IEnumerable<MyProducts>> GetUserProductsV1(string userId);
        Envelope<MyProductFilter> GetAllFilterProducts(MyProductFilter data);
        Envelope<bool> DeleteUserProduct(DeleteProduct data);


        Envelope<bool> SubmitServiceRequest(ServiceRequest data);
        Envelope<bool> CheckServiceRequest(CheckServiceRequest data);
        Envelope<string> GetServiceCharge(CheckServiceRequest data);
        Envelope<IEnumerable<TrackServiceRequest>> GetTrackServiceRequest(string userId,bool isCompleted);
        Envelope<IEnumerable<TrackServiceRequest>> GetTrackServiceRequest(string userId, bool isCompleted,string productCode);
        Envelope<IEnumerable<Product>> GetProducts(string userId);
        Envelope<bool> CancelServiceRequest(CancelServiceRequest data);
        Envelope<IEnumerable<TrackServiceRequest>> GetAllServiceRequest();
        Envelope<ServiceRequestFilter> GetAllFilterServiceRequest(ServiceRequestFilter data);
        
        Envelope<ProductLink> SubmitProductEnquiry(ProductEnquiry data);
        Envelope<ProductLink> SubmitProductEnquiryForMoreDetail(ProductEnquiry data);
        Envelope<IEnumerable<ProductEnquiry>> GetProductEnquiry(string userId);
        Envelope<IEnumerable<ProductEnquiry>> GetAllProductEnquiry();
        Envelope<ProductEnquiryFilter> GetAllFilterProductEnquiry(ProductEnquiryFilter data);

        Envelope<bool> SubmitServiceAMCRequest(ExtendedWarranty data);

        Envelope<bool> SubmitUserFeedback(ServiceFeedback data);
        Envelope<bool> SubmitUserContactRequest(UserContactUs data);

        Envelope<bool> SubmitUserFeedbackImpression(UserImpressionFeedback data);

        Envelope<AMCResponse> GetAMCDatePrice(AMCDatePriceRequest data);
        Envelope<List<AMCResponse>> GetAMCDatePrice(List<AMCDatePriceRequest> data);
        Envelope<AMCResponse> AMCPurchaseRequest(AMCPurchaseRequest data);
        Envelope<AMCResponse> AMCPurchaseRequestNew(AMCPurchaseRequestNew data);
        Envelope<List<AMCResponse>> AMCPurchaseRequestNewList(List<AMCPurchaseRequestNew> data);
        Envelope<string> AMCPurchasePaymentStatus(string userId, string orderId);
        Envelope<string> AMCStatus(string userId, AMCStatusModel model);
        Envelope<string> UpdatePaymentStatus();
        Envelope<bool> AMCPineStatusUpdate(PineStausUpdate data);


        Envelope<bool> SubmitFeedbackReminderAction(ServiceFeedbackReminder data);
        Envelope<string> Getpaymentresponse(decimal amount, string order_id,string userid,string output, string chair);
        Envelope<ProdWNTPeriod> GetWarrantyPeriod(string userId,string product_Code);
        Envelope<IEnumerable<AMCCategoryResponse>> GetAMCCategory(AMCCategoryRequest data);
        Envelope<List<IEnumerable<AMCCategoryResponse>>> GetAMCCategoryList(List<AMCCategoryRequest> data);
        Envelope<IEnumerable<AMCTypeNameResponse>> GetAMCTypeName(AMCTypeNameRequest data);
        Envelope<IEnumerable<AMCCategoryResponse>> GetAMCCategoryRenew(AMCCategoryRequest data);
        Envelope<List<IEnumerable<AMCCategoryResponse>>> GetAMCCategoryRenewList(List<AMCCategoryRequest> data);
    }
}
