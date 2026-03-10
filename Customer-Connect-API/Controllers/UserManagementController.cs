using System.Web.Http;
using System.Web.Http.Cors;
using LG_CustomerModel.UserManagement;
using LG_CustomerService.Interface;
using LG_Customer.ArchitectHelperModel;
using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using LG_Customer.Resolver;
using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;

namespace LG_Customer.Controllers
{
    /// <summary>
    /// Controller to Manage User like... 
    /// Login Credentials/ Validate Credentials/ App Sync 
    /// Vivek Kumar (ValueFirst) (2021)
    /// </summary>
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class UserManagementController : ApiController
    {
        private readonly IUserManagementService _IUserManagementService;
        /// <summary>
        /// constructor and service connector
        /// </summary>
        public UserManagementController(IUserManagementService IUserManagementService)
        {
            _IUserManagementService = IUserManagementService;
        }

        /// <summary>
        /// User Login Validator
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateModelStateFilter]
        [DeflateCompression]
        public IHttpActionResult ValidateLogin(Envelope<ValidateCredentials> List)
        {
            var getList = _IUserManagementService.ValidateUserCredentials(List.Data.UserName.Trim(), List.Data.UserPassword.Trim());
            return Ok(getList);
        }
        
        /// <summary>
        /// this is test API
        /// </summary>
        /// <param name="List"></param>
        /// <returns></returns>
        //[HttpPost]
        //[ValidateModelStateFilter]
        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult Test()
        {
            return Ok("Valid CAll");
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult SignUpCustomer(Envelope<SignUpCustomer> data)
        {
            var getList = _IUserManagementService.SignUpCustomer(data.Data);
            return Ok(getList);
        }

        //Envelope<ServiceUserProfile> ValidateCustomerCredentials(string userName, string userPassword);

        [HttpPost]
       // [DeflateCompression]
        public IHttpActionResult ValidateCustomerBySocial(Envelope<RegisterCustomerAsSocial> data)
        {
            var getList = _IUserManagementService.ValidateCustomerBySocial(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult updateSocialCustomerProfile(Envelope<ServiceUserSocialProfile> data)
        {
            var getList = _IUserManagementService.updateSocialCustomerProfile(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult ForgetPasswordRequest(Envelope<ForgetPasswordRequest> data)
        {
            var getList = _IUserManagementService.ForgetPasswordRequest(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult ResendOTP(Envelope<OTPResendRegisteredRequest> data)
        {
            var getList = _IUserManagementService.ResendOTP(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult ValidateOTP(Envelope<ValidateOTP> data)
        {
            var getList = _IUserManagementService.ValidateOTP(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult ForgetPassword(Envelope<ForgetPassword> data)
        {
            var getList = _IUserManagementService.ForgetPassword(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult ChangePassword(Envelope<ChangePassword> data)
        {
            var getList = _IUserManagementService.ChangePassword(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult Logout(Envelope<Logout> data)
        {
            var getList = _IUserManagementService.Logout(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetCustomerProfile(string userId)
        {
            string userids = ClaimsHelper.GetUserId(User);
            if (userids == userId)
            {
                var getList = _IUserManagementService.GetCustomerProfile(userId);
                return Ok(getList);
            }
            else
            {
                return Unauthorized();
            }
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult updateCustomerProfile(Envelope<ServiceUserProfile> data)
        {
            var getList = _IUserManagementService.updateCustomerProfile(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        public IHttpActionResult updateSignUpCustomerProfile(Envelope<ServiceUserProfile> data)
        {
            var getList = _IUserManagementService.updateSignUpCustomerProfile(data.Data);
            return Ok(getList);
        }
        

        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult CheckEmail(string userEmail)
        {
            var getList = _IUserManagementService.CheckEmail(userEmail);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        public IHttpActionResult CheckMobile(string mobileNumber)
        {
            var getList = _IUserManagementService.CheckMobile(mobileNumber);
            return Ok(getList);
        }

        
        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserFCM(string userId)
        {
            var getList = _IUserManagementService.GetUserFCM(userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitUserFCM(Envelope<UserFCM> data)
        {
            var getList = _IUserManagementService.SubmitUserFCM(data.Data);
            return Ok(getList);
        }

        
        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserNotification(string userId)
        {
            var getList = _IUserManagementService.GetUserNotification(userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserNotificationCount(string userId)
        {
            var getList = _IUserManagementService.GetUserNotificationCount(userId);
            return Ok(getList);
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserShareCode(string userId)
        {
            var getList = _IUserManagementService.GetUserShareCode(userId);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitContactUsEmail(Envelope<ContactUs_Email> data)
        {
            var getList = _IUserManagementService.SubmitContactUsEmail(data.Data);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetQuestions(string categoryType)
        {
            var getList = _IUserManagementService.GetQuestions(categoryType);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult SubmitFeedback(Envelope<Feedback> data)
        {
            var getList = _IUserManagementService.SubmitFeedback(data.Data);
            return Ok(getList);
        }

        [HttpPost]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult DeactivateAccount()
        {
            string userId = ClaimsHelper.GetUserId(User);
            var getList = _IUserManagementService.DeactivateAccount(userId);
            return Ok(getList);
        }
    }
}
