using LG_CustomerDataService.Interface;
using LG_CustomerModel.NotificationManagement;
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
    public class NotificationManagementService : INotificationManagementService
    {

        private readonly INotificationManagementDataService _INotificationManagementDataService;
        public NotificationManagementService(INotificationManagementDataService INotificationManagementDataService)
        {
            _INotificationManagementDataService = INotificationManagementDataService;
        }

        public Envelope<NotificationManagementFilter> GetFilterNotification(NotificationManagementFilter data)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.GetFilterNotification(data, out message);
            return (result != null) ?
                new Envelope<NotificationManagementFilter> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<NotificationManagementFilter> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
        public Envelope<NotificationManagement> GetNotificationById(string notiId, string userId)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.GetNotificationById(notiId, userId, out message);
            return (result != null) ?
                new Envelope<NotificationManagement> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<NotificationManagement> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CreateNotification(NotificationManagement data)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.CreateNotification(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> UpdateNotification(NotificationManagement data)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.UpdateNotification(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }

        public Envelope<bool> ActiveInactiveNotification(string notiId, string userId)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.ActiveInactiveNotification(notiId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };
        }
        public Envelope<bool> DeleteNotification(string notiId, string userId)
        {
            var message = string.Empty;
            var result = _INotificationManagementDataService.DeleteNotification(notiId, userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Accepted, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotAcceptable, Message = message };

        }
    }
}
