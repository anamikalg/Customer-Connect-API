using LG_CustomerModel.UserManagement;
using LG_CustomerDataService.Interface;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using System.Collections.Generic;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;
using LG_CustomerModel.MasterManagement;

namespace LG_CustomerService.Implimentation
{
    public class UserManagementService : IUserManagementService
    {
        private readonly IUserManagementDataService _IUserManagementDataService;
        public UserManagementService(IUserManagementDataService IUserManagementDataService)
        {
            _IUserManagementDataService = IUserManagementDataService;
        }



        public Envelope<ServiceUserProfile> ValidateUserCredentials(string UserName, string UserPassword)
        {
            var retrunMessage = string.Empty;
            var getList = _IUserManagementDataService.ValidateUserCredentials(UserName, UserPassword, out retrunMessage);
            return (getList != null) ?
                new Envelope<ServiceUserProfile> { Data = getList, MessageCode = (int)Acceptable.Found, Message = retrunMessage } :
                new Envelope<ServiceUserProfile> { Data = getList, MessageCode = (int)NotAcceptable.NotFound, Message = retrunMessage };
        }

        public Envelope<OTPResponse> SignUpCustomer(SignUpCustomer data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.SignUpCustomer(data, out message);
            return (result != null) ?
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<ServiceUserProfile> ValidateCustomerCredentials(string userName, string userPassword)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ValidateCustomerCredentials(userName, userPassword, out message);
            return (result != null) ?
                new Envelope<ServiceUserProfile> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ServiceUserProfile> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };

        }

        public Envelope<SocialLoginResponse> ValidateCustomerBySocial(RegisterCustomerAsSocial data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ValidateCustomerBySocial(data, out message);
            return (result != null) ?
                new Envelope<SocialLoginResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<SocialLoginResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<SocialLoginResponse> updateSocialCustomerProfile(ServiceUserSocialProfile data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.updateSocialCustomerProfile(data, out message);
            return (result != null) ?
                new Envelope<SocialLoginResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<SocialLoginResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<OTPResponse> ForgetPasswordRequest(ForgetPasswordRequest data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ForgetPasswordRequest(data, out message);
            return (result != null) ?
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<OTPResponse> ResendOTP(OTPResendRegisteredRequest data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ResendOTP(data, out message);
            return (result != null) ?
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<OTPResponse> ValidateOTP(ValidateOTP data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ValidateOTP(data, out message);
            return (result != null) ?
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<OTPResponse> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> ForgetPassword(ForgetPassword data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ForgetPassword(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> ChangePassword(ChangePassword data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.ChangePassword(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> Logout(Logout data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.Logout(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> DeactivateAccount(string userId)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.DeactivateAccount(userId, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<ServiceUserProfile> GetCustomerProfile(string userName)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetCustomerProfile(userName, out message);
            return (result != null) ?
                new Envelope<ServiceUserProfile> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<ServiceUserProfile> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> updateCustomerProfile(ServiceUserProfile data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.updateCustomerProfile(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> updateSignUpCustomerProfile(ServiceUserProfile data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.updateSignUpCustomerProfile(data, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CheckEmail(string userEmail)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.CheckEmail(userEmail, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> CheckMobile(string mobileNumber)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.CheckMobile(mobileNumber, out message);
            return (result) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitUserFCM(UserFCM data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.SubmitUserFCM(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<UserFCM> GetUserFCM(string userId)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetUserFCM(userId, out message);
            return (result != null) ?
                new Envelope<UserFCM> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<UserFCM> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<UserNotification>> GetUserNotification(string userId)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetUserNotification(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<UserNotification>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<UserNotification>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<UserNotificationCount> GetUserNotificationCount(string userId)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetUserNotificationCount(userId, out message);
            return (result != null) ?
                new Envelope<UserNotificationCount> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<UserNotificationCount> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<UserShareCode> GetUserShareCode(string userId)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetUserShareCode(userId, out message);
            return (result != null) ?
                new Envelope<UserShareCode> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<UserShareCode> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitContactUsEmail(ContactUs_Email data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.SubmitContactUsEmail(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<Question>> GetQuestions(string categoryType)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.GetQuestions(categoryType, out message);
            return (result != null) ?
                new Envelope<IEnumerable<Question>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<Question>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<bool> SubmitFeedback(Feedback data)
        {
            var message = string.Empty;
            var result = _IUserManagementDataService.SubmitFeedback(data, out message);
            return (result != false) ?
                new Envelope<bool> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<bool> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
    }
}
