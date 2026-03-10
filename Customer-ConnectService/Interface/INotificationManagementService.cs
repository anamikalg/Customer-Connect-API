using LG_CustomerModel.NotificationManagement;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Interface
{
    public interface INotificationManagementService
    {
        Envelope<NotificationManagementFilter> GetFilterNotification(NotificationManagementFilter data);
        Envelope<NotificationManagement> GetNotificationById(string notiId, string userId);

        Envelope<bool> CreateNotification(NotificationManagement data);
        Envelope<bool> UpdateNotification(NotificationManagement data);

        Envelope<bool> ActiveInactiveNotification(string notiId, string userId);
        Envelope<bool> DeleteNotification(string notiId, string userId);
    }
}
