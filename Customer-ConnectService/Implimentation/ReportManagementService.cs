using LG_CustomerDataService.Interface;
using LG_CustomerModel.Report;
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
    public class ReportManagementService : IReportManagementService
    {
        private readonly IReportManagementDataService _IReportManagementDataService;
        public ReportManagementService(IReportManagementDataService IReportManagementDataService)
        {
            _IReportManagementDataService = IReportManagementDataService;

        }

        public Envelope<UserLogFilter> GetFilterUserLogs(UserLogFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterUserLogs(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserLogFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserLogFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<IEnumerable<UserProduct>> GetUserProduct(string recordUserId, string userId)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetUserProduct(recordUserId, userId, out retrunMessage);
            return (getList != null) ?
                new Envelope<IEnumerable<UserProduct>> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<IEnumerable<UserProduct>> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<IEnumerable<UserNewAddress>> GetUserNewAddress(string recordUserId, string userId)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetUserNewAddress(recordUserId,userId, out retrunMessage);
            return (getList != null) ?
                new Envelope<IEnumerable<UserNewAddress>> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<IEnumerable<UserNewAddress>> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<UserLogwithProductFilter> GetFilterUserLogWithProduct(UserLogwithProductFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterUserLogWithProduct(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserLogwithProductFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserLogwithProductFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }
        public Envelope<ProductEnquiryReportFilter> GetFilterProductEnquiry(ProductEnquiryReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterProductEnquiry(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<ProductEnquiryReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<ProductEnquiryReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<ServiceRequestReportFilter> GetFilterServiceRequest(ServiceRequestReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterServiceRequest(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<ServiceRequestReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<ServiceRequestReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<ServiceRequestReportFilter> GetFilterServiceRequestStatus(ServiceRequestReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterServiceRequestStatus(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<ServiceRequestReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<ServiceRequestReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<ServiceRequestFeedbackFilter> GetFilterServiceRequestFeedback(ServiceRequestFeedbackFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterServiceRequestFeedback(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<ServiceRequestFeedbackFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<ServiceRequestFeedbackFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<UserNotificationReportFilter> GetFilterUserNotification(UserNotificationReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterUserNotification(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserNotificationReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserNotificationReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<UserGrivenaceReportFilter> GetFilterUserGrivenaceReport(UserGrivenaceReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterUserGrivenaceReport(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserGrivenaceReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserGrivenaceReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }
        public Envelope<UserFAQTroubleshootReportFilter> GetFilterUserFAQTroubleReport(UserFAQTroubleshootReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterUserFAQTroubleReport(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<UserFAQTroubleshootReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<UserFAQTroubleshootReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<AMCExtendedReportFilter> GetFilterAMCExtendedReport(AMCExtendedReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterAMCExtendedReport(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<AMCExtendedReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<AMCExtendedReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };

        }
        public Envelope<LoyaltyReportFilter> GetFilterLoyaltyReport(LoyaltyReportFilter data)
        {
            var retrunMessage = string.Empty;
            var getList = _IReportManagementDataService.GetFilterLoyaltyReport(data, out retrunMessage);
            return (getList != null) ?
                new Envelope<LoyaltyReportFilter> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<LoyaltyReportFilter> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }
    }
}
