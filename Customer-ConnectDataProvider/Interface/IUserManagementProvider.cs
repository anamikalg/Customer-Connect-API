using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerModel.UserManagement;
using System.Collections.Generic;

namespace LG_CustomerDataProvider.Interface
{
    public interface IUserManagementProvider
    {
        ServiceUserProfile ValidateUserCredentials(string UserName, string UserPassword, out string ReturnMessage);

        OTPResponse SignUpCustomer(SignUpCustomer data, out string message);

        ServiceUserProfile ValidateCustomerCredentials(string userName, string userPassword, out string message);

        SocialLoginResponse ValidateCustomerBySocial(RegisterCustomerAsSocial data , out string message);

        SocialLoginResponse updateSocialCustomerProfile(ServiceUserSocialProfile data, out string message);

        OTPResponse ForgetPasswordRequest(ForgetPasswordRequest data, out string message);

        OTPResponse RegisterOTP(OTPResendRegistered data, out string message);

        OTPResponse ResendOTP(OTPResendRegisteredRequest data, out string message);

        OTPResponse ValidateOTP(ValidateOTP data, out string message);

        bool ForgetPassword(ForgetPassword data, out string message);

        bool ChangePassword(ChangePassword data, out string message);

        bool Logout(Logout data, out string message);

        bool DeactivateAccount(string userId, out string message);

        ServiceUserProfile GetCustomerProfile(string userName, out string message);

        bool updateCustomerProfile(ServiceUserProfile data, out string message);

        bool updateSignUpCustomerProfile(ServiceUserProfile data, out string message);


        bool CheckEmail(string userEmail, out string message);

        bool CheckMobile(string mobileNumber, out string message);

        bool SubmitUserFCM(UserFCM data, out string message);

        UserFCM GetUserFCM(string userId, out string message);

        IEnumerable<UserNotification> GetUserNotification(string userId, out string message);

        UserNotificationCount GetUserNotificationCount(string userId, out string message);

        UserShareCode GetUserShareCode(string userId, out string message);

        bool SubmitContactUsEmail(ContactUs_Email data,out string message);

        IEnumerable<Question> GetQuestions(string categoryType, out string message);

        bool SubmitFeedback(Feedback data, out string message);

    }
}
