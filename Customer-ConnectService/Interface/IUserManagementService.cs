using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerModel.UserManagement;
using LG_CustomerUtility;
using System.Collections.Generic;

namespace LG_CustomerService.Interface
{
    public interface IUserManagementService
    {
        Envelope<ServiceUserProfile> ValidateUserCredentials(string UserName, string UserPassword);

        Envelope<OTPResponse> SignUpCustomer(SignUpCustomer data);

        Envelope<ServiceUserProfile> ValidateCustomerCredentials(string userName, string userPassword);

        Envelope<SocialLoginResponse> ValidateCustomerBySocial(RegisterCustomerAsSocial data);

        Envelope<SocialLoginResponse> updateSocialCustomerProfile(ServiceUserSocialProfile data);

        Envelope<OTPResponse> ForgetPasswordRequest(ForgetPasswordRequest data);

        Envelope<OTPResponse> ResendOTP(OTPResendRegisteredRequest data);

        Envelope<OTPResponse> ValidateOTP(ValidateOTP data);

        Envelope<bool> ForgetPassword(ForgetPassword data);

        Envelope<bool> ChangePassword(ChangePassword data);

        Envelope<bool> Logout(Logout data);

        Envelope<bool> DeactivateAccount(string userId);

        Envelope<ServiceUserProfile> GetCustomerProfile(string userName);

        Envelope<bool> updateCustomerProfile(ServiceUserProfile data);

        Envelope<bool> updateSignUpCustomerProfile(ServiceUserProfile data);

        Envelope<bool> CheckEmail(string userEmail);

        Envelope<bool> CheckMobile(string mobileNumber);


        Envelope<bool> SubmitUserFCM(UserFCM data);

        Envelope<UserFCM> GetUserFCM(string userId);

        Envelope<IEnumerable<UserNotification>> GetUserNotification(string userId);

        Envelope<UserNotificationCount> GetUserNotificationCount(string userId);

        Envelope<UserShareCode> GetUserShareCode(string userId);

        Envelope<bool> SubmitContactUsEmail(ContactUs_Email data);

        Envelope<IEnumerable<Question>> GetQuestions(string categoryType);

        Envelope<bool> SubmitFeedback(Feedback data);
        
    }
}
