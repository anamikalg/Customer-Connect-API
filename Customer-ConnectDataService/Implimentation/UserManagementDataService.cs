using System;
using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.UserManagement;
using System.Collections.Generic;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;

namespace LG_CustomerDataService.Implimentation
{
    /// <summary>
    /// 
    /// </summary>
    public class UserManagementDataService : IUserManagementDataService
    {
        private readonly IUserManagementProvider _IUserManagementProvider;
        public UserManagementDataService(IUserManagementProvider IUserManagementProvider)
        {
            _IUserManagementProvider = IUserManagementProvider;
        }

      

        public ServiceUserProfile ValidateUserCredentials(string UserName, string UserPassword, out string ReturnMessage)
        {
            return _IUserManagementProvider.ValidateUserCredentials(UserName, UserPassword, out ReturnMessage);
        }

        public OTPResponse SignUpCustomer(SignUpCustomer data, out string message)
        {
            return _IUserManagementProvider.SignUpCustomer(data, out message);
        }
        public ServiceUserProfile ValidateCustomerCredentials(string userName, string userPassword, out string message)
        {
            return _IUserManagementProvider.ValidateCustomerCredentials(userName, userPassword, out message);
        }
        public SocialLoginResponse ValidateCustomerBySocial(RegisterCustomerAsSocial data, out string message)
        {
            return _IUserManagementProvider.ValidateCustomerBySocial(data, out message);
        }
        public SocialLoginResponse updateSocialCustomerProfile(ServiceUserSocialProfile data, out string message)
        {
            return _IUserManagementProvider.updateSocialCustomerProfile(data, out message);
        }
        public OTPResponse ForgetPasswordRequest(ForgetPasswordRequest data, out string message)
        {
            return _IUserManagementProvider.ForgetPasswordRequest(data, out message);
        }
        public OTPResponse ResendOTP(OTPResendRegisteredRequest data, out string message)
        {
            return _IUserManagementProvider.ResendOTP(data, out message);
        }
        public OTPResponse ValidateOTP(ValidateOTP data, out string message)
        {
            return _IUserManagementProvider.ValidateOTP(data, out message);
        }
        public bool ForgetPassword(ForgetPassword data, out string message)
        {
            return _IUserManagementProvider.ForgetPassword(data, out message);
        }
        public bool ChangePassword(ChangePassword data, out string message)
        {
            return _IUserManagementProvider.ChangePassword(data, out message);
        }
        public bool Logout(Logout data, out string message)
        {
            return _IUserManagementProvider.Logout(data, out message);
        }
        public bool DeactivateAccount(string userId, out string message)
        {
            return _IUserManagementProvider.DeactivateAccount(userId, out message);
        }
        public ServiceUserProfile GetCustomerProfile(string userName, out string message)
        {
            return _IUserManagementProvider.GetCustomerProfile(userName, out message);
        }
        public bool updateCustomerProfile(ServiceUserProfile data, out string message)
        {
            return _IUserManagementProvider.updateCustomerProfile(data, out message);
        }

        public bool updateSignUpCustomerProfile(ServiceUserProfile data, out string message)
        {
            return _IUserManagementProvider.updateSignUpCustomerProfile(data, out message);
        }

        public bool CheckEmail(string userEmail, out string message)
        {
            return _IUserManagementProvider.CheckEmail(userEmail, out message);
        }
        public bool CheckMobile(string mobileNumber, out string message)
        {
            return _IUserManagementProvider.CheckMobile(mobileNumber, out message);
        }

        public bool SubmitUserFCM(UserFCM data, out string message)
        {
            return _IUserManagementProvider.SubmitUserFCM(data, out message);
        }

        public UserFCM GetUserFCM(string userId, out string message)
        {
            return _IUserManagementProvider.GetUserFCM(userId, out message);
        }

        public IEnumerable<UserNotification> GetUserNotification(string userId, out string message)
        {
            return _IUserManagementProvider.GetUserNotification(userId, out message);
        }

        public UserNotificationCount GetUserNotificationCount(string userId, out string message)
        {
            return _IUserManagementProvider.GetUserNotificationCount(userId, out message);
        }

        public UserShareCode GetUserShareCode(string userId, out string message)
        {
            return _IUserManagementProvider.GetUserShareCode(userId, out message);
        }
        public bool SubmitContactUsEmail(ContactUs_Email data, out string message)
        {
            return _IUserManagementProvider.SubmitContactUsEmail(data, out message);
        }
        public IEnumerable<Question> GetQuestions(string categoryType, out string message)
        {
            return _IUserManagementProvider.GetQuestions(categoryType, out message);
        }
        public bool SubmitFeedback(Feedback data, out string message)
        {
            return _IUserManagementProvider.SubmitFeedback(data, out message);
        }
    }
}
