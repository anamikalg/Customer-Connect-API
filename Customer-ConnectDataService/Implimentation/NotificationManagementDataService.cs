using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.NotificationManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class NotificationManagementDataService : INotificationManagementDataService
    {
        private readonly INotificationManagementProvider _INotificationManagementProvider;

        public NotificationManagementDataService(INotificationManagementProvider INotificationManagementProvider)
        {
            _INotificationManagementProvider = INotificationManagementProvider;
        }

        public NotificationManagementFilter GetFilterNotification(NotificationManagementFilter data, out string message)
        {
            return _INotificationManagementProvider.GetFilterNotification(data, out message);
        }
        public NotificationManagement GetNotificationById(string notiId, string userId, out string message)
        {
            return _INotificationManagementProvider.GetNotificationById(notiId, userId, out message);
        }

        public bool CreateNotification(NotificationManagement data, out string message)
        {
            return _INotificationManagementProvider.CreateNotification(data, out message);
        }
        public bool UpdateNotification(NotificationManagement data, out string message)
        {
            return _INotificationManagementProvider.UpdateNotification(data, out message);
        }

        public bool ActiveInactiveNotification(string notiId, string userId, out string message)
        {
            return _INotificationManagementProvider.ActiveInactiveNotification(notiId, userId, out message);
        }
        public bool DeleteNotification(string notiId, string userId, out string message)
        {
            return _INotificationManagementProvider.DeleteNotification(notiId, userId, out message);
        }
    }
}
