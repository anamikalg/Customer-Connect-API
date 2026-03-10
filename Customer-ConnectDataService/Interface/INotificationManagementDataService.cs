using LG_CustomerModel.NotificationManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface INotificationManagementDataService
    {
        NotificationManagementFilter GetFilterNotification(NotificationManagementFilter data, out string message);
        NotificationManagement GetNotificationById(string notiId, string userId, out string message);

        bool CreateNotification(NotificationManagement data, out string message);
        bool UpdateNotification(NotificationManagement data, out string message);

        bool ActiveInactiveNotification(string notiId, string userId, out string message);
        bool DeleteNotification(string notiId, string userId, out string message);
    }
}
