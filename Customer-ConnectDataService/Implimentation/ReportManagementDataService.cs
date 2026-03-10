using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class ReportManagementDataService : IReportManagementDataService
    {
        private readonly IReportManagementProvider _IReportManagementProvider;

        public ReportManagementDataService(IReportManagementProvider IReportManagementProvider)
        {
            _IReportManagementProvider = IReportManagementProvider;
        }


        public UserLogFilter GetFilterUserLogs(UserLogFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterUserLogs(data, out message);
        }

        public IEnumerable<UserProduct> GetUserProduct(string recordUserId, string userId, out string message)
        {
            return _IReportManagementProvider.GetUserProduct(recordUserId,  userId, out message);
        }

        public IEnumerable<UserNewAddress> GetUserNewAddress(string recordUserId, string userId, out string message)
        {
            return _IReportManagementProvider.GetUserNewAddress(recordUserId, userId, out message);
        }

        public UserLogwithProductFilter GetFilterUserLogWithProduct(UserLogwithProductFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterUserLogWithProduct(data, out message);
        }
        public ProductEnquiryReportFilter GetFilterProductEnquiry(ProductEnquiryReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterProductEnquiry(data, out message);
        }

        public ServiceRequestReportFilter GetFilterServiceRequest(ServiceRequestReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterServiceRequest(data, out message);
        }

        public ServiceRequestReportFilter GetFilterServiceRequestStatus(ServiceRequestReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterServiceRequestStatus(data, out message);
        }

        public ServiceRequestFeedbackFilter GetFilterServiceRequestFeedback(ServiceRequestFeedbackFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterServiceRequestFeedback(data, out message);
        }

        public UserNotificationReportFilter GetFilterUserNotification(UserNotificationReportFilter data, out string message)
        {

            return _IReportManagementProvider.GetFilterUserNotification(data, out message);
        }

        public UserGrivenaceReportFilter GetFilterUserGrivenaceReport(UserGrivenaceReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterUserGrivenaceReport(data, out message);
        }
        public UserFAQTroubleshootReportFilter GetFilterUserFAQTroubleReport(UserFAQTroubleshootReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterUserFAQTroubleReport(data, out message);
        }


        public AMCExtendedReportFilter GetFilterAMCExtendedReport(AMCExtendedReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterAMCExtendedReport(data, out message);
        }
        public LoyaltyReportFilter GetFilterLoyaltyReport(LoyaltyReportFilter data, out string message)
        {
            return _IReportManagementProvider.GetFilterLoyaltyReport(data, out message);
        }
    }
}