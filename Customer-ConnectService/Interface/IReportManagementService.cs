using LG_CustomerModel.Report;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Interface
{
    public interface IReportManagementService
    {
        Envelope<UserLogFilter> GetFilterUserLogs(UserLogFilter data);
        Envelope<IEnumerable<UserProduct>> GetUserProduct(string recordUserId, string userId);
        Envelope<IEnumerable<UserNewAddress>> GetUserNewAddress(string recordUserId, string userId);

        Envelope<UserLogwithProductFilter> GetFilterUserLogWithProduct(UserLogwithProductFilter data);
        Envelope<ProductEnquiryReportFilter> GetFilterProductEnquiry(ProductEnquiryReportFilter data);

        Envelope<ServiceRequestReportFilter> GetFilterServiceRequest(ServiceRequestReportFilter data);
        Envelope<ServiceRequestReportFilter> GetFilterServiceRequestStatus(ServiceRequestReportFilter data);

        Envelope<ServiceRequestFeedbackFilter> GetFilterServiceRequestFeedback(ServiceRequestFeedbackFilter data);

        Envelope<UserNotificationReportFilter> GetFilterUserNotification(UserNotificationReportFilter data);

        Envelope<UserGrivenaceReportFilter> GetFilterUserGrivenaceReport(UserGrivenaceReportFilter data);
        Envelope<UserFAQTroubleshootReportFilter> GetFilterUserFAQTroubleReport(UserFAQTroubleshootReportFilter data);

        Envelope<AMCExtendedReportFilter> GetFilterAMCExtendedReport(AMCExtendedReportFilter data);
        Envelope<LoyaltyReportFilter> GetFilterLoyaltyReport(LoyaltyReportFilter data);

    }
}
