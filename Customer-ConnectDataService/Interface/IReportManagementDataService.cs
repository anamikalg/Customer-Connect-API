using LG_CustomerModel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface IReportManagementDataService
    {
        UserLogFilter GetFilterUserLogs(UserLogFilter data, out string message);
        IEnumerable<UserProduct> GetUserProduct(string recordUserId, string userId, out string message);
        IEnumerable<UserNewAddress> GetUserNewAddress(string recordUserId, string userId, out string message);

        UserLogwithProductFilter GetFilterUserLogWithProduct(UserLogwithProductFilter data, out string message);
        ProductEnquiryReportFilter GetFilterProductEnquiry(ProductEnquiryReportFilter data, out string message);

        ServiceRequestReportFilter GetFilterServiceRequest(ServiceRequestReportFilter data, out string message);
        ServiceRequestReportFilter GetFilterServiceRequestStatus(ServiceRequestReportFilter data, out string message);

        ServiceRequestFeedbackFilter GetFilterServiceRequestFeedback(ServiceRequestFeedbackFilter data, out string message);

        UserNotificationReportFilter GetFilterUserNotification(UserNotificationReportFilter data, out string message);

        UserGrivenaceReportFilter GetFilterUserGrivenaceReport(UserGrivenaceReportFilter data, out string message);
        UserFAQTroubleshootReportFilter GetFilterUserFAQTroubleReport(UserFAQTroubleshootReportFilter data, out string message);


        AMCExtendedReportFilter GetFilterAMCExtendedReport(AMCExtendedReportFilter data, out string message);
        LoyaltyReportFilter GetFilterLoyaltyReport(LoyaltyReportFilter data, out string message);

    }
}
