using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using FluentValidation;
using FluentValidation.Attributes;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;

namespace LG_CustomerModel.UserManagement
{
    /// <summary>
    /// Classes for UserManagement
    /// FluentValidation Validation Enabled herewith
    /// </summary>
    public class UserManagement
    {
    }

    [Validator(typeof(UserValidator))]
    public class ValidateCredentials
    {
        public string UserName { get; set; }
        public string UserPassword { get; set; }
    }



    public class ServiceUserProfile
    {
        public string userId { get; set; }
        public string authority { get; set; }
        public string city { get; set; }
        public string phoneNo { get; set; }
        public string countryCode { get; set; }
        public string email { get; set; }
        public bool enabled { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string address { get; set; }
        public string address2 { get; set; }
        public string pincode { get; set; }
        public string postalCode { get; set; }
        public string state { get; set; }
        public string stateCode { get; set; }
        public string region { get; set; }
        public string regionCode { get; set; }
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
        public bool isCheckTermCondition { get; set; }
        public string isFeedbackReminder { get; set; }
        public string userShareCode { get; set; }
        public List<FileUpload> fileUpload { get; set; }

    }

    public class ServiceUserSocialProfile
    {
        public string socialToken { get; set; }
        public string authority { get; set; }
        public string city { get; set; }
        public string phoneNo { get; set; }
        public string countryCode { get; set; }
        public string email { get; set; }
        public bool enabled { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string address { get; set; }
        public string address2 { get; set; }
        public string pincode { get; set; }
        public string postalCode { get; set; }
        public string state { get; set; }
        public string stateCode { get; set; }
        public string region { get; set; }
        public string regionCode { get; set; }
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
        public bool isCheckTermCondition { get; set; }
        public string isFeedbackReminder { get; set; }
        public string userShareCode { get; set; }
        public List<FileUpload> fileUpload { get; set; }
    }

    public class RegisterCustomerAsSocial
    {
        public string fullname { get; set; }
        public string userName { get; set; }
        public string provider { get; set; }
        public string providerId { get; set; }
        public string token { get; set; }

    }

    public class SocialLoginResponse
    {
        public string userId { get; set; }
        public string socialLoginToken { get; set; }
        public string email { get; set; }
        public string phone { get; set; }

    }

   
    public class SignUpCustomer
    {
        public string userName { get; set; }
        public string newPassword { get; set; }
        public string confirmPassword { get; set; }
    }
   

    public class ForgetPasswordRequest
    {
        public string userName { get; set; }
    }

    public class ForgetPassword
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string OTPTranscationId { get; set; }
        public string confirmPassword { get; set; }
        public string newPassword { get; set; }

    }

    public class OTPResponse
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string OTPTranscationId { get; set; }
        
    }


    public class OTPRegistered
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string OTP { get; set; }
        public string sendVIA { get; set; }

        
    }

    public class OTPResendRegisteredRequest
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string OTP { get; set; }
        public string sendTo { get; set; }
        public string sendVIA { get; set; }
        public string oldTransactionReffId { get; set; }
        public string module { get; set; }
    }

    public class OTPResendRegistered
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string sendTo { get; set; }
        public string sendVIA { get; set; }
        public string OTP { get; set; }
        public string module { get; set; }
    }

    public class ValidateOTP
    {
        public string userName { get; set; }
        public string userId { get; set; }
        public string OTPTranscationId { get; set; }
        public string OTP { get; set; }
    }
   

    public class ChangePassword : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }
        public string oldPassword { get; set; }
        public string newPassword { get; set; }
        public string confirmPassword { get; set; }

    }

    public class Logout
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string loginId { get; set; }
    }


    public class UserFCM
    {
        public Int64 id { get; set; }
        public string userId { get; set; }
        public string platform { get; set; }
        public string deviceId { get; set; }
        public string FCMToken { get; set; }
        public string userIMEI { get; set; }

    }

    public class authmodel
    {
        public string iss { get; set; }
        public string azp { get; set; }
        public string aud { get; set; }
        public string sub { get; set; }
        public string email { get; set; }
        public string email_verified { get; set; }
        public string name { get; set; }
        public string picture { get; set; }
        public string given_name { get; set; }
        public string family_name { get; set; }
        public string locale { get; set; }
        public string iat { get; set; }
        public string exp { get; set; }
        public string alg { get; set; }
        public string kid { get; set; }
        public string typ { get; set; }

    }

    /// <summary>
    /// To get User Data
    /// Based on login credentials 
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class UserProfile
    {
        [JsonProperty]
        public string UserId { get; set; }

        [JsonProperty]
        public string UserName { get; set; }

        [JsonProperty]
        public string DesignationId { get; set; }

        [JsonProperty]
        public string Designation { get; set; }

        [JsonProperty]
        public IEnumerable<BranchMaster> BranchList { get; set; }

        [JsonProperty]
        public IEnumerable<RegionMaster> RegionList { get; set; }

        [JsonProperty]
        public IEnumerable<ZoneMaster> ZoneList { get; set; }

        //   public IEnumerable<ResourceManagement> Resource { get; set; }
    }

    [Validator(typeof(SyncValidator))]
    public class SyncUserData : AbstractGlobalUser
    {
        

        public override string userId { get; set; }

        

        public override string userRole { get; set; }
    }

    /// <summary>
    /// class to get user sync data
    /// </summary>
    public class SyncData
    {
        public IEnumerable<ResourceManagement> ResourceList { get; set; }
        public IEnumerable<ProductCategoryMaster> ProductList { get; set; }
        public IEnumerable<ProductCategoryMaster> CategoryList { get; set; }
        public IEnumerable<ModelMaster> ModelList { get; set; }
        public IEnumerable<OutletMaster> OutletList { get; set; }

    }

    [JsonObject(MemberSerialization.OptIn)]
    public class AttendanceReport
    {
        /// <summary>
        /// we need to change class format
        /// not a well formated logic to get the data
        /// </summary>
        [JsonProperty]
        public string RegionOffice { get; set; }
        [JsonProperty]
        public string BranchOffice { get; set; }
        [JsonProperty]
        public string SD { get; set; }
        [JsonProperty]
        public string SSE { get; set; }
        [JsonProperty]
        public string Temp { get; set; }
        [JsonProperty]
        public string TotalCount { get; set; }
        [JsonProperty]
        public string D1_P { get; set; }
        [JsonProperty]
        public string D1_L { get; set; }
        [JsonProperty]
        public string D1_WO { get; set; }
        [JsonProperty]
        public string D1_H { get; set; }
        [JsonProperty]
        public string D2_P { get; set; }
        [JsonProperty]
        public string D2_L { get; set; }
        [JsonProperty]
        public string D2_WO { get; set; }
        [JsonProperty]
        public string D2_H { get; set; }
        [JsonProperty]
        public string D3_P { get; set; }
        [JsonProperty]
        public string D3_L { get; set; }
        [JsonProperty]
        public string D3_WO { get; set; }
        [JsonProperty]
        public string D3_H { get; set; }
        [JsonProperty]
        public string D4_P { get; set; }
        [JsonProperty]
        public string D4_L { get; set; }
        [JsonProperty]
        public string D4_WO { get; set; }
        [JsonProperty]
        public string D4_H { get; set; }
    }


    [JsonObject(MemberSerialization.OptIn)]
    public class GetAttendance
    {
        [JsonProperty]
        public IEnumerable<AttendanceReport> List { get; set; }
    } 


    /// <summary>
    /// FluentValidation Validator
    /// </summary>
    public class UserValidator : AbstractValidator<ValidateCredentials>
    {
        public UserValidator()
        {
            RuleFor(x => x.UserName).NotEmpty().WithMessage("UserName can't be blank")
                .Length(0, 50).WithMessage("UserName length can't be more than 50 ");

            RuleFor(x => x.UserPassword).NotEmpty().WithMessage("UserPassword can't be blank")
              .Length(0, 50).WithMessage("UserPassword length can't be more than 50 ");
        }
    }

    /// <summary>
    /// FluentValidation Validator 
    /// Sync Data
    /// </summary>
    public class SyncValidator : AbstractValidator<SyncUserData>
    {
        public SyncValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("UserId can't be blank")
                .Length(0, 100).WithMessage("UserId length can't be more than 100 ");
        }
    }
}
