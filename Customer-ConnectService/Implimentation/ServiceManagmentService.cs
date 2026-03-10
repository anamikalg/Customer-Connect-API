using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LG_CustomerModel.UserManagement;
using LG_CustomerModel.AMCModel;

namespace LG_CustomerService.Implimentation
{
    public class ServiceManagmentService : IServiceManagmentService
    {
        private readonly IServiceManagmentDataService _IServiceManagmentDataService;
        public ServiceManagmentService(IServiceManagmentDataService IServiceManagmentDataService)
        {
            _IServiceManagmentDataService = IServiceManagmentDataService;
        }

        public Envelope<bool> SubmitMyProduct(MyProducts data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitMyProduct(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<MyProducts>> GetUserProducts(string userId)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetUserProducts(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<MyProducts>> GetUserProductsV1(string userId)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetUserProductsV1(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<MyProducts>> GetAllProducts()
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllProducts(out message);
            return (result != null) ?
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<MyProducts>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<MyProductFilter> GetAllFilterProducts(MyProductFilter data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllFilterProducts(data, out message);
            return (result != null) ?
                new Envelope<MyProductFilter> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<MyProductFilter> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<bool> DeleteUserProduct(DeleteProduct data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.DeleteUserProduct(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }


        public Envelope<bool> SubmitServiceRequest(ServiceRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitServiceRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CheckServiceRequest(CheckServiceRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.CheckServiceRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<string> GetServiceCharge(CheckServiceRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetServiceCharge(data, out message);
            return (result != null) ?
                new Envelope<string> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<string> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<TrackServiceRequest>> GetTrackServiceRequest(string userId, bool isCompleted)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetTrackServiceRequest(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result.Where(x => x.isCompleted == isCompleted), MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<TrackServiceRequest>> GetTrackServiceRequest(string userId, bool isCompleted, string productCode)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetTrackServiceRequest(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result.Where(x => x.isCompleted == isCompleted && x.productCategoryCode.ToUpper() == productCode.ToUpper()), MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<Product>> GetProducts(string userId)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetProducts(userId,out message);
            return (result != null) ?
                new Envelope<IEnumerable<Product>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<Product>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CancelServiceRequest(CancelServiceRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.CancelServiceRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<TrackServiceRequest>> GetAllServiceRequest()
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllServiceRequest(out message);
            return (result != null) ?
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<TrackServiceRequest>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<ServiceRequestFilter> GetAllFilterServiceRequest(ServiceRequestFilter data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllFilterServiceRequest(data, out message);
            return (result != null) ?
                new Envelope<ServiceRequestFilter> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ServiceRequestFilter> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<ProductLink> SubmitProductEnquiry(ProductEnquiry data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitProductEnquiry(data, out message);
            return (result != null) ?
                new Envelope<ProductLink> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ProductLink> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<ProductLink> SubmitProductEnquiryForMoreDetail(ProductEnquiry data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitProductEnquiryForMoreDetail(data, out message);
            return (result != null) ?
                new Envelope<ProductLink> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ProductLink> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<ProductEnquiry>> GetProductEnquiry(string userId)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetProductEnquiry(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<ProductEnquiry>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ProductEnquiry>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<ProductEnquiry>> GetAllProductEnquiry()
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllProductEnquiry(out message);
            return (result != null) ?
                new Envelope<IEnumerable<ProductEnquiry>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<ProductEnquiry>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<ProductEnquiryFilter> GetAllFilterProductEnquiry(ProductEnquiryFilter data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAllFilterProductEnquiry(data, out message);
            return (result != null) ?
                new Envelope<ProductEnquiryFilter> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ProductEnquiryFilter> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitServiceAMCRequest(ExtendedWarranty data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitServiceAMCRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }


        public Envelope<bool> SubmitUserFeedback(ServiceFeedback data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitUserFeedback(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }


        public Envelope<bool> SubmitUserContactRequest(UserContactUs data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitUserContactRequest(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitUserFeedbackImpression(UserImpressionFeedback data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitUserFeedbackImpression(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<AMCResponse> GetAMCDatePrice(AMCDatePriceRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCDatePrice(data, out message);
            return (result != null) ?
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<List<AMCResponse>> GetAMCDatePrice(List<AMCDatePriceRequest> data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCDatePrice(data, out message);
            return (result != null) ?
                new Envelope<List<AMCResponse>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<List<AMCResponse>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<AMCResponse> AMCPurchaseRequest(AMCPurchaseRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCPurchaseRequest(data, out message);
            return (result != null) ?
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<AMCResponse> AMCPurchaseRequestNew(AMCPurchaseRequestNew data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCPurchaseRequestNew(data, out message);
            return (result != null) ?
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<AMCResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<List<AMCResponse>> AMCPurchaseRequestNewList(List<AMCPurchaseRequestNew> data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCPurchaseRequestNewList(data, out message);
            return (result != null) ?
                new Envelope<List<AMCResponse>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<List<AMCResponse>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<string> AMCPurchasePaymentStatus(string userId, string orderId)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCPurchasePaymentStatus(userId, orderId, out message);
            return (result != null) ?
                new Envelope<string> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<string> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<string> AMCStatus(string userId, AMCStatusModel model)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCStatus(userId, model, out message);
            return (result != null) ?
                new Envelope<string> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<string> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<string> UpdatePaymentStatus()
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.UpdatePaymentStatus(out message);
            return (result != null) ?
                new Envelope<string> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<string> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> AMCPineStatusUpdate(PineStausUpdate data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.AMCPineStatusUpdate(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitFeedbackReminderAction(ServiceFeedbackReminder data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.SubmitFeedbackReminderAction(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<string> Getpaymentresponse(decimal amount, string order_id, string userid, string output, string chair)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.Getpaymentresponse(amount, order_id, userid, output, chair);
            return (result != null) ?
                new Envelope<string> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<string> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<ProdWNTPeriod> GetWarrantyPeriod(string userId, string prod_Code)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetWarrantyPeriod(userId, prod_Code, out message);
            return (result != null) ?
                new Envelope<ProdWNTPeriod> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ProdWNTPeriod> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<AMCCategoryResponse>> GetAMCCategory(AMCCategoryRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCCategory(data, out message);
            return (result != null) ?
                new Envelope<IEnumerable<AMCCategoryResponse>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<AMCCategoryResponse>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<List<IEnumerable<AMCCategoryResponse>>> GetAMCCategoryList(List<AMCCategoryRequest> data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCCategoryList(data, out message);
            return (result != null) ?
                new Envelope<List<IEnumerable<AMCCategoryResponse>>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<List<IEnumerable<AMCCategoryResponse>>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<IEnumerable<AMCTypeNameResponse>> GetAMCTypeName(AMCTypeNameRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCTypeName(data, out message);
            return (result !=null)?
                new Envelope<IEnumerable<AMCTypeNameResponse>> { Data = result,MessageCode = (int)Acceptable.Found,Message = message } :
                new Envelope<IEnumerable<AMCTypeNameResponse>> { Data=result, MessageCode = (int)NotAcceptable.NotFound,Message = message };
        }
        public Envelope<IEnumerable<AMCCategoryResponse>> GetAMCCategoryRenew(AMCCategoryRequest data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCCategoryRenew(data, out message);
            return (result != null) ?
                new Envelope<IEnumerable<AMCCategoryResponse>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<AMCCategoryResponse>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<List<IEnumerable<AMCCategoryResponse>>> GetAMCCategoryRenewList(List<AMCCategoryRequest> data)
        {
            var message = string.Empty;
            var result = _IServiceManagmentDataService.GetAMCCategoryRenewList(data, out message);
            return (result != null) ?
                new Envelope<List<IEnumerable<AMCCategoryResponse>>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<List<IEnumerable<AMCCategoryResponse>>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
    }
}
