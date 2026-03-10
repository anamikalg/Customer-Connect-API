//using System.Data.OracleClient;
using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.CommonModel;
using LG_CustomerModel.ContactUs;
using LG_CustomerModel.Feedback;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerModel.UserManagement;
using LG_CustomerUtility.Utility;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web;
using System.Web.Script.Serialization;

namespace LG_CustomerDataProvider.Implimentation
{
    /// <summary>
    /// UserManagement Class
    /// Manbeer Singh Makhloga(ValueFirst)
    /// </summary>
    public class UserManagementProvider : IUserManagementProvider
    {
        private readonly ODbHelper _IODbHelper;
        public static readonly string _testMode = Convert.ToString(ConfigurationManager.AppSettings["TestingMode"]);
        /// <summary>
        /// Constructor and Connect with Database
        /// </summary>
        public UserManagementProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }

        /// <summary>
        /// validate user credentials 
        /// </summary>
        /// <param name="UserName">UserName</param>
        /// <param name="UserPassword">Password</param>
        /// <param name="ReturnMessage">message return from database</param>
        /// <returns></returns>
        public ServiceUserProfile ValidateUserCredentials(string UserName, string UserPassword, out string ReturnMessage)
        {
            var getList = new ServiceUserProfile();
            var returnMessage = string.Empty;

            OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERNAME",UserName),
                new OracleParameter("V_USERPASSWORD",Encryption.SHA512(UserPassword)) };

            var returnCode = string.Empty;

            var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_USER_LOGIN_PROC", oracleParam);

            returnCode = Convert.ToString(datatable.Tables[1]);
            returnMessage = Convert.ToString(datatable.Tables[2]);


            if (datatable.Tables.Count > 0 && returnCode.Equals("1"))
            {
                getList.userId = Convert.ToString(datatable.Tables[0].Rows[0]["ID"]);
                getList.authority = Convert.ToString(datatable.Tables[0].Rows[0]["authority"]);
                getList.city = Convert.ToString(datatable.Tables[0].Rows[0]["city"]);
                getList.phoneNo = Convert.ToString(datatable.Tables[0].Rows[0]["phone_no"]);
                getList.countryCode = Convert.ToString(datatable.Tables[0].Rows[0]["country_code"]);
                getList.email = Convert.ToString(datatable.Tables[0].Rows[0]["email"]);
                getList.enabled = Convert.ToString(datatable.Tables[0].Rows[0]["enabled"]) == "1" ? true : false;
                getList.firstName = Convert.ToString(datatable.Tables[0].Rows[0]["firstname"]);
                getList.lastName = Convert.ToString(datatable.Tables[0].Rows[0]["lastname"]);
                getList.postalCode = Convert.ToString(datatable.Tables[0].Rows[0]["postal_code"]);
                getList.state = Convert.ToString(datatable.Tables[0].Rows[0]["state"]);
                getList.stateCode = Convert.ToString(datatable.Tables[0].Rows[0]["STATE_CODE"]);
                getList.pincode = Convert.ToString(datatable.Tables[0].Rows[0]["pincode"]);
                getList.address = Convert.ToString(datatable.Tables[0].Rows[0]["address_line1_info"]);
                getList.region = Convert.ToString(datatable.Tables[0].Rows[0]["region"]);
                getList.regionCode = Convert.ToString(datatable.Tables[0].Rows[0]["REGION_CODE"]);
                getList.createdBy = Convert.ToString(datatable.Tables[0].Rows[0]["created_by"]);
                getList.creationDate = Convert.ToDateTime(datatable.Tables[0].Rows[0]["creation_date"]);
                getList.lastUpdatedBy = Convert.ToString(datatable.Tables[0].Rows[0]["last_updated_by"]);
                getList.lastUpdatedDate = Convert.ToDateTime(datatable.Tables[0].Rows[0]["last_updated_date"]);
                getList.isCheckTermCondition = Convert.ToString(datatable.Tables[0].Rows[0]["IS_CHECK_TERMCONDITION"]) == "Y" ? true : false;
                getList.isFeedbackReminder = Convert.ToString(datatable.Tables[0].Rows[0]["IS_FEED_REMINDER"]) == "Y" ? "true" : "false";

                ReturnMessage = returnMessage;
                return getList;
            }
            else
            {
                ReturnMessage = returnMessage;
                return null;
            }
        }



        public OTPResponse SignUpCustomer(SignUpCustomer data, out string message)
        {
            OTPResponse obj = null;
            message = string.Empty;

            string Otp = Convert.ToString(GenerateOtp.GetOtp());

            try
            {
                if (data.newPassword == data.confirmPassword)
                {
                    OracleParameter[] oracleParam = new OracleParameter[]
                    { new OracleParameter("V_USERNAME",data.userName),
                        new OracleParameter("V_PASSWORD",Encryption.SHA512(data.newPassword)) };

                    var returnCode = string.Empty;

                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SR_USER_SIGNUP_PROC", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    message = Convert.ToString(datatable.Tables[2]);

                    if (returnCode == "1")
                    {
                        OTPResendRegistered req = new OTPResendRegistered();
                        req.userName = data.userName;
                        req.sendTo = data.userName;
                        req.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                        req.OTP = Otp;
                        req.module = "SIGNUP";
                        if (data.userName.Contains("@"))
                        {

                            req.sendVIA = "EMAIL";

                        }
                        else
                        {
                            req.sendVIA = "SMS";
                        }

                        string otpMessage = String.Empty;

                        obj = RegisterOTP(req, out otpMessage);

                        message = otpMessage;

                        if (String.IsNullOrEmpty(obj.OTPTranscationId))
                        {
                            obj = null;
                        }
                        else
                        {
                            if (data.userName.Contains("@"))
                            {
                                List<string> EmailCcList = Convert.ToString(ConfigurationManager.AppSettings["CCMails"]).Split(',').ToList();

                                string _subject = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailSubject"]);
                                string _body = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailBobyRegister"]);
                                _body = _body.Replace("$OTP$", Otp).Replace("\\n", "<br/>");

                                int sendEmail = EmailService.SendEmail(data.userName.Trim(), _subject, _body, EmailCcList);

                                if (sendEmail != 1)
                                {
                                    obj = null;
                                    message = "Email not send please check your email id or try after sometime.";
                                }
                            }
                        }

                    }


                }
                else
                {
                    message = "New password and confirm password not matched.";
                    obj = null;
                }

            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public ServiceUserProfile ValidateCustomerCredentials(string userName, string userPassword, out string message)
        {
            ServiceUserProfile obj = new ServiceUserProfile();
            message = string.Empty;

            try
            {
                obj = new ServiceUserProfile();
                obj.userId = "577619";
                obj.email = "vivek.kumar119@vfirst.com";
                obj.authority = "ROLE_USER";
                obj.phoneNo = "8512895189";
                obj.countryCode = "IN";
                obj.enabled = true;
                obj.firstName = "Subhash";
                obj.lastName = "Saxena";
                obj.postalCode = "HR0238";
                obj.address = "3 / 1B, RAIL VIHAR    SEC 56";
                obj.state = "HARYANA";
                obj.city = "GURGAON";
                obj.pincode = "120002";

                message = "Login successfully";
            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public SocialLoginResponse ValidateCustomerBySocial(RegisterCustomerAsSocial data, out string message)
        {
            SocialLoginResponse obj = new SocialLoginResponse();
            message = string.Empty;
            try
            {
                if (data.provider == "Google")
                {
                    string URL = ConfigurationManager.AppSettings["authurl"].ToString(); //"https://oauth2.googleapis.com/tokeninfo";
                                                                                         //string token = "eyJhbGciOiJSUzI1NiIsImtpZCI6IjZmOTc3N2E2ODU5MDc3OThlZjc5NDA2MmMwMGI2NWQ2NmMyNDBiMWIiLCJ0eXAiOiJKV1QifQ.eyJpc3MiOiJodHRwczovL2FjY291bnRzLmdvb2dsZS5jb20iLCJhenAiOiI3NzQ4MzEwNDg0NTAtdDlwNjQzZjI1cnRzdDUxbnQ0dWs4aGRxb2g1bWZtdjUuYXBwcy5nb29nbGV1c2VyY29udGVudC5jb20iLCJhdWQiOiI3NzQ4MzEwNDg0NTAtanNwOXBzMXBjNjBoOWJmcWY4OWJuZ2tmaTE1ZGs4bjkuYXBwcy5nb29nbGV1c2VyY29udGVudC5jb20iLCJzdWIiOiIxMDU0NzIxMzEyMTA3NDQ2MjYxODAiLCJlbWFpbCI6ImxvdmlzaGthbHJhMTJAZ21haWwuY29tIiwiZW1haWxfdmVyaWZpZWQiOnRydWUsIm5hbWUiOiJMb3Zpc2ggS2FscmEiLCJwaWN0dXJlIjoiaHR0cHM6Ly9saDMuZ29vZ2xldXNlcmNvbnRlbnQuY29tL2EvQUNnOG9jS1NaYkMtOEloYzVrM1hGWVlmOE0xWFR3aDNUUEUxcVpUQzIwamNKd1Z5PXM5Ni1jIiwiZ2l2ZW5fbmFtZSI6IkxvdmlzaCIsImZhbWlseV9uYW1lIjoiS2FscmEiLCJsb2NhbGUiOiJlbiIsImlhdCI6MTcwOTU1MjQyNywiZXhwIjoxNzA5NTU2MDI3fQ.fwbWi9GFQW7OSkkEsWKFQHoYYMoZnmNIb1KNNgrir6_P5oDn3HP-867ALttsUdJ1XPYVKatl1jJ9Fd5nJ1Ui7X_aAHvvg1QBHoM0qv0_aTsC4CTVpa9lA_TBflEi43FN98sRtxrr1xmweixrNmBMZotG81qapr2JJsTV1vDte7Yx6A8YdhxPKyCHbGlvUEhsu4rPMWoh8og1Cy7CTqF7bFFP-XEWe7gqHUANLUhIlLgEgPAII5JFZtmFD0rP1EpDbueIdSt1aGneRRvvqhwYGD05pCW2q0vwXLDNScJj1NkzcT8RpGdRF5X7QhzkWqVnqk0Ayela00sMfqSUWW-kcQ";
                    if (!string.IsNullOrEmpty(data.token))
                    {

                        string urlParameters = "?id_token=" + data.token + "";
                        HttpClient client = new HttpClient();
                        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                        client.BaseAddress = new Uri(URL);

                        // Add an Accept header for JSON format.
                        client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));

                        // List data response.
                        HttpResponseMessage response = client.GetAsync(urlParameters).Result;  // Blocking call! Program will wait here until a response is received or a timeout occurs.
                        if (response.IsSuccessStatusCode)
                        {
                            // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ValidateCustomerBySocial" + data.userName + "_.txt"), "\nData:-------Login_--------\n" + 1);
                            // Parse the response body.
                            JavaScriptSerializer js = new JavaScriptSerializer();
                            string customersString = response.Content.ReadAsStringAsync().Result;
                            string json = customersString;
                            dynamic blogObject = js.Deserialize<dynamic>(json);
                            string name = blogObject["email"];
                            if (name == data.userName)
                            {
                                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ValidateCustomerBySocial" + data.userName + "_.txt"), "\nData:-------Login_--------\n" + 1 + "\n" + name + "\n" + data.userName);

                                OracleParameter[] oracleParam = new OracleParameter[]
                                { new OracleParameter("V_FULLNAME",data.fullname),
                        new OracleParameter("V_USERNAME",data.userName),
                        new OracleParameter("V_PROVIDER",data.provider),
                       new OracleParameter("V_PROVIDERID",data.providerId)};


                                var returnCode = string.Empty;


                                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_REGISTER_SOCIAL_USER_PROC", oracleParam);

                                returnCode = Convert.ToString(datatable.Tables[1]);
                                message = Convert.ToString(datatable.Tables[2]);

                                if (returnCode == "1")
                                {

                                    obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                                    obj.socialLoginToken = Convert.ToString(datatable.Tables[0].Rows[0]["SOCIAL_LOGIN_TOKEN"]);
                                    obj.email = Convert.ToString(datatable.Tables[0].Rows[0]["EMAIL"]);
                                    obj.phone = Convert.ToString(datatable.Tables[0].Rows[0]["PHONE"]);
                                }
                                else
                                {
                                    obj = null;
                                }

                            }

                        }
                        else
                        {
                            obj = null;
                            message = "Something went wrong.";
                        }
                    }
                    else
                    {
                        OracleParameter[] oracleParam = new OracleParameter[]
                                  { new OracleParameter("V_FULLNAME",data.fullname),
                        new OracleParameter("V_USERNAME",data.userName),
                        new OracleParameter("V_PROVIDER",data.provider),
                       new OracleParameter("V_PROVIDERID",data.providerId)};


                        var returnCode = string.Empty;


                        var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_REGISTER_SOCIAL_USER_PROC", oracleParam);

                        returnCode = Convert.ToString(datatable.Tables[1]);
                        message = Convert.ToString(datatable.Tables[2]);

                        if (returnCode == "1")
                        {

                            obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                            obj.socialLoginToken = Convert.ToString(datatable.Tables[0].Rows[0]["SOCIAL_LOGIN_TOKEN"]);
                            obj.email = Convert.ToString(datatable.Tables[0].Rows[0]["EMAIL"]);
                            obj.phone = Convert.ToString(datatable.Tables[0].Rows[0]["PHONE"]);
                        }
                        else
                        {
                            obj = null;
                        }
                    }
                }
                else
                {
                    OracleParameter[] oracleParam = new OracleParameter[]
                              { new OracleParameter("V_FULLNAME",data.fullname),
                        new OracleParameter("V_USERNAME",data.userName),
                        new OracleParameter("V_PROVIDER",data.provider),
                       new OracleParameter("V_PROVIDERID",data.providerId)};


                    var returnCode = string.Empty;


                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_REGISTER_SOCIAL_USER_PROC", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    message = Convert.ToString(datatable.Tables[2]);

                    if (returnCode == "1")
                    {

                        obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                        obj.socialLoginToken = Convert.ToString(datatable.Tables[0].Rows[0]["SOCIAL_LOGIN_TOKEN"]);
                        obj.email = Convert.ToString(datatable.Tables[0].Rows[0]["EMAIL"]);
                        obj.phone = Convert.ToString(datatable.Tables[0].Rows[0]["PHONE"]);
                    }
                    else
                    {
                        obj = null;
                    }
                }
            }
            catch (Exception ex)
            {
                obj = null;
                message = "Something went wrong.";
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ValidateCustomerBySocial_" + data.userName + "_.txt"), "\nData:-------Login_--------\n" + ex.Message + "\n" + ex.StackTrace + "\n" + ex.Message);
            }

            return obj;
        }

        public SocialLoginResponse updateSocialCustomerProfile(ServiceUserSocialProfile data, out string message)
        {
            SocialLoginResponse obj = new SocialLoginResponse();
            message = string.Empty;
            String ImagePath = string.Empty;
            IList<string> SavedImagePath = new List<string>();
            try
            {
                ImagePath = data.phoneNo.ToString() + "/" + DateTime.Now.ToString("yyyy-MM-dd");
                IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".png", ".jpeg" };

                if (data.fileUpload != null)
                {
                    foreach (var objFile in data.fileUpload)
                    {
                        string savedPath = null;

                        savedPath = UploadFile.UploadUserProfileImage(objFile.fileName, objFile.fileExtension, ImagePath, objFile.fileBase64, AllowedFileExtensions);

                        if (savedPath != null)
                        {
                            SavedImagePath.Add(HttpContext.Current.Server.UrlEncode(savedPath));
                        }
                        else
                        {
                            SavedImagePath = new List<string>();
                            
                            message = "Some problem occurred. Please upload correct format image.";
                            break;
                        }
                    }
                }


                data.countryCode = "IN";

                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_SOCIAL_LOGIN_TOKEN",data.socialToken),
                        new OracleParameter("V_PHONE_NO",data.phoneNo),
                        new OracleParameter("V_COUNTRY_CODE",data.countryCode),
                        new OracleParameter("V_EMAIL",data.email),
                        new OracleParameter("V_FIRSTNAME",data.firstName),
                        new OracleParameter("V_LASTNAME",data.lastName),
                        new OracleParameter("V_PINCODE",data.pincode),
                        new OracleParameter("V_POSTAL_CODE",data.postalCode),
                        new OracleParameter("V_ADDRESS_LINE1_INFO",data.address),
                        new OracleParameter("V_ADDRESS_LINE2_INFO",data.address2),
                        new OracleParameter("V_REGION",data.region),
                        new OracleParameter("V_STATE",data.state),
                        new OracleParameter("V_CITY",data.city),
                        new OracleParameter("V_IS_TERMCONDITION",data.isCheckTermCondition? 'Y': 'N'),
                        new OracleParameter("V_SHARE_USER_CODE",data.userShareCode),
                        new OracleParameter("V_FILE_URL",string.Join(",", SavedImagePath.ToArray()))
              };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_UPDATE_SIGNUP_SOCIAL_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0)
                {

                    obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                    obj.socialLoginToken = Convert.ToString(datatable.Tables[0].Rows[0]["SOCIAL_LOGIN_TOKEN"]);
                    obj.email = Convert.ToString(datatable.Tables[0].Rows[0]["EMAIL"]);
                    obj.phone = Convert.ToString(datatable.Tables[0].Rows[0]["PHONE"]);
                }


            }
            catch (Exception ex)
            {
                obj = null;
                message = "Something went wrong.";
            }

            return obj;
        }

        public OTPResponse ForgetPasswordRequest(ForgetPasswordRequest data, out string message)
        {
            OTPResponse obj = new OTPResponse();
            message = string.Empty;
            string Otp = Convert.ToString(GenerateOtp.GetOtp());

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERNAME",data.userName)
                       };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_FORGET_PASS_REQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    OTPResendRegistered req = new OTPResendRegistered();
                    req.userName = data.userName;
                    req.sendTo = data.userName;
                    req.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USERID"]);
                    req.OTP = Otp;
                    req.module = "FORGETPASSWORD";

                    if (data.userName.Contains("@"))
                    {

                        req.sendVIA = "EMAIL";

                    }
                    else
                    {
                        req.sendVIA = "SMS";
                    }

                    string otpMessage = String.Empty;

                    obj = RegisterOTP(req, out otpMessage);

                    message = otpMessage;

                    if (String.IsNullOrEmpty(obj.OTPTranscationId))
                    {
                        obj = null;
                    }
                    else
                    {
                        if (data.userName.Contains("@"))
                        {
                            List<string> EmailCcList = Convert.ToString(ConfigurationManager.AppSettings["CCMails"]).Split(',').ToList();
                            string _subject = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailSubject"]);
                            string _body = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailBobyForgetPassword"]);
                            _body = _body.Replace("$OTP$", Otp).Replace("\\n", "<br/>");

                            int sendEmail = EmailService.SendEmail(data.userName.Trim(), _subject, _body, EmailCcList);

                            if (sendEmail != 1)
                            {
                                obj = null;
                                message = "Email not send please check your email id or try after sometime.";
                            }
                        }
                    }
                }
                else
                {
                    obj = null;
                }
            }
            catch (Exception ex)
            {
                obj = null;
                message = "Email not send please check your email id or try after sometime.";
            }

            return obj;
        }

        public OTPResponse RegisterOTP(OTPResendRegistered data, out string message)
        {
            OTPResponse obj = new OTPResponse();
            message = string.Empty;

            try
            {


                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                        new OracleParameter("V_OTP",data.OTP),
                    new OracleParameter("V_SEND_VIA",data.sendVIA),
                    new OracleParameter("V_SEND_TO",data.sendTo),
                    new OracleParameter("V_TESTMODE",_testMode),
                    new OracleParameter("V_MODULE",data.module)};

                var returnCode = string.Empty;


                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_REG_OTP_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    obj.userId = data.userId;
                    obj.userName = data.userName;
                    obj.OTPTranscationId = Convert.ToString(datatable.Tables[0].Rows[0]["TRANSACTION_ID"]);
                }
                else
                {
                    obj = null;
                }




            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public OTPResponse ResendOTP(OTPResendRegisteredRequest data, out string message)
        {
            OTPResponse obj = new OTPResponse();
            message = string.Empty;
            string Otp = Convert.ToString(GenerateOtp.GetOtp());
            data.OTP = Otp;
            data.sendTo = data.userName;
            data.module = "FORGETPASSWORD";

            if (data.userName.Contains("@"))
            {

                data.sendVIA = "EMAIL";

            }
            else
            {
                
                data.sendVIA = "SMS";
            }

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                new OracleParameter("V_TRANSACTION_ID",data.oldTransactionReffId),
                        new OracleParameter("V_OTP",data.OTP),
                    new OracleParameter("V_SEND_VIA",data.sendVIA),
                    new OracleParameter("V_SEND_TO",data.sendTo),
                    new OracleParameter("V_TESTMODE",_testMode)};



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_REG_OTP_RESEND_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    obj.userId = data.userId;
                    obj.userName = data.userName;
                    obj.OTPTranscationId = Convert.ToString(datatable.Tables[0].Rows[0]["TRANSACTION_ID"]);

                    if (String.IsNullOrEmpty(obj.OTPTranscationId))
                    {
                        obj = null;
                    }
                    else
                    {
                        if (data.userName.Contains("@"))
                        {
                            List<string> EmailCcList = Convert.ToString(ConfigurationManager.AppSettings["CCMails"]).Split(',').ToList();
                            string _subject = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailSubject"]);
                            string _body = Convert.ToString(ConfigurationManager.AppSettings["OTPEmailBobyForgetPassword"]);
                            _body = _body.Replace("$OTP$", Otp).Replace("\\n", "<br/>");

                            int sendEmail = EmailService.SendEmail(data.userName.Trim(), _subject, _body, EmailCcList);

                            if (sendEmail != 1)
                            {
                                obj = null;
                                message = "Email not send please check your email id or try after sometime.";
                            }
                        }
                    }
                }
                else
                {
                    obj = null;
                }
            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public OTPResponse ValidateOTP(ValidateOTP data, out string message)
        {

            OTPResponse obj = new OTPResponse();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",data.userId),
                 new OracleParameter("V_TRANSACTION_ID",data.OTPTranscationId),
                new OracleParameter("V_OTP",data.OTP)};


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_OTP_VALIDATE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    obj.userId = data.userId;
                    obj.userName = data.userName;
                    obj.OTPTranscationId = Convert.ToString(datatable.Tables[0].Rows[0]["TRANSACTION_ID"]);
                }
                else
                {
                    obj = null;
                }

            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public bool ForgetPassword(ForgetPassword data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 { new OracleParameter("V_USERID",data.userId),
                        new OracleParameter("V_PASSWORD",Encryption.SHA512(data.newPassword)),
                 new OracleParameter("V_TRANSACTION_ID",data.OTPTranscationId)};


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SUBMIT_FORGET_PASS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
            }

            return Convert.ToBoolean(isValid);
        }

        public bool ChangePassword(ChangePassword data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 { new OracleParameter("V_USERID",data.userId),
                 new OracleParameter("V_NEW_PASSWORD",Encryption.SHA512(data.newPassword))};


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_CHANGE_USER_PASS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }

        public bool Logout(Logout data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",data.userId),
                        new OracleParameter("V_USER_TOKEN",data.loginId)
                        };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SUBMIT_LOGOUT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }

        public bool DeactivateAccount(string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("V_USERID",userId)
                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_DISABLE_USER_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);
            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }

        public ServiceUserProfile GetCustomerProfile(string userName, out string message)
        {
            var getList = new ServiceUserProfile();
            var returnMessage = string.Empty;
            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["UsrImageAccessPath"].ToString() + "/";

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userName),
                new OracleParameter("V_REQUESTED_BY",userName) };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_GET_SER_USER_PROF_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                returnMessage = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables.Count > 0 && returnCode.Equals("1"))
                {
                    getList.userId = Convert.ToString(datatable.Tables[0].Rows[0]["ID"]);
                    getList.authority = Convert.ToString(datatable.Tables[0].Rows[0]["authority"]);
                    getList.city = Convert.ToString(datatable.Tables[0].Rows[0]["city"]);
                    getList.phoneNo = Convert.ToString(datatable.Tables[0].Rows[0]["phone_no"]);
                    getList.countryCode = Convert.ToString(datatable.Tables[0].Rows[0]["country_code"]);
                    getList.email = Convert.ToString(datatable.Tables[0].Rows[0]["email"]);
                    getList.enabled = Convert.ToString(datatable.Tables[0].Rows[0]["enabled"]) == "1" ? true : false;
                    getList.firstName = Convert.ToString(datatable.Tables[0].Rows[0]["firstname"]);
                    getList.lastName = Convert.ToString(datatable.Tables[0].Rows[0]["lastname"]);
                    getList.postalCode = Convert.ToString(datatable.Tables[0].Rows[0]["postal_code"]);
                    getList.state = Convert.ToString(datatable.Tables[0].Rows[0]["state"]);
                    getList.stateCode = Convert.ToString(datatable.Tables[0].Rows[0]["STATE_CODE"]);
                    getList.pincode = Convert.ToString(datatable.Tables[0].Rows[0]["pincode"]);
                    getList.address = Convert.ToString(datatable.Tables[0].Rows[0]["address_line1_info"]);
                    getList.address2 = Convert.ToString(datatable.Tables[0].Rows[0]["address_line2_info"]);
                    getList.region = Convert.ToString(datatable.Tables[0].Rows[0]["region"]);
                    getList.regionCode = Convert.ToString(datatable.Tables[0].Rows[0]["REGION_CODE"]);
                    getList.createdBy = Convert.ToString(datatable.Tables[0].Rows[0]["created_by"]);
                    getList.creationDate = Convert.ToDateTime(datatable.Tables[0].Rows[0]["creation_date"]);
                    getList.lastUpdatedBy = Convert.ToString(datatable.Tables[0].Rows[0]["last_updated_by"]);
                    getList.lastUpdatedDate = Convert.ToDateTime(datatable.Tables[0].Rows[0]["last_updated_date"]);
                    getList.isCheckTermCondition = Convert.ToString(datatable.Tables[0].Rows[0]["IS_CHECK_TERMCONDITION"]) == "Y" ? true : false;
                    getList.fileUpload = String.IsNullOrEmpty(Convert.ToString(datatable.Tables[0].Rows[0]["USR_FILE_URL"])) ? null : (from i in Convert.ToString(datatable.Tables[0].Rows[0]["USR_FILE_URL"])?.Split(',')?.AsEnumerable()
                                                                                                                                        select new FileUpload { filePath = ImageBasePath + Convert.ToString(i) }).ToList();

                    message = returnMessage;
                    return getList;
                }
                else
                {
                    message = returnMessage;
                    return null;
                }
            }
            catch (Exception ex)
            {
                getList = null;
                message = "Something went wrong.";
            }

            return getList;
        }



        public bool updateCustomerProfile(ServiceUserProfile data, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            String ImagePath = string.Empty;
            IList<string> SavedImagePath = new List<string>();
            try
            {
                ImagePath = data.userId.ToString() + "/" + DateTime.Now.ToString("yyyy-MM-dd");
                IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".png", ".jpeg" };

                if (data.fileUpload != null)
                {
                    foreach (var obj in data.fileUpload)
                    {
                        string savedPath = null;

                        savedPath = UploadFile.UploadUserProfileImage(obj.fileName, obj.fileExtension, ImagePath, obj.fileBase64, AllowedFileExtensions);

                        if (savedPath != null)
                        {
                            SavedImagePath.Add(HttpContext.Current.Server.UrlEncode(savedPath));
                        }
                        else
                        {
                            SavedImagePath = new List<string>();

                            isValid = 0;
                            message = "Some problem occurred. Please upload correct format image.";
                            break;
                        }
                    }
                }


                data.countryCode = "IN";

                OracleParameter[] oracleParam = new OracleParameter[]
               { 
                    new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PHONE_NO",data.phoneNo),
                    new OracleParameter("V_COUNTRY_CODE",data.countryCode),
                    new OracleParameter("V_EMAIL",data.email),
                    new OracleParameter("V_FIRSTNAME",data.firstName),
                    new OracleParameter("V_LASTNAME",data.lastName),
                    new OracleParameter("V_PINCODE",data.pincode),
                    new OracleParameter("V_POSTAL_CODE",data.postalCode),
                    new OracleParameter("V_ADDRESS_LINE1_INFO",data.address),
                    new OracleParameter("V_ADDRESS_LINE2_INFO",data.address2),
                    new OracleParameter("V_REGION",data.region),
                    new OracleParameter("V_STATE",data.state),
                    new OracleParameter("V_CITY",data.city),
                    new OracleParameter("V_CREATED_BY",data.userId),
                    new OracleParameter("V_FILE_URL",string.Join(",", SavedImagePath.ToArray()))
               };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_UPDATE_SR_USER_PROF_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }

        public bool updateSignUpCustomerProfile(ServiceUserProfile data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                data.countryCode = "IN";

                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_SIGNUP_ID",data.userId),
                        new OracleParameter("V_PHONE_NO",data.phoneNo),
                        new OracleParameter("V_COUNTRY_CODE",data.countryCode),
                        new OracleParameter("V_EMAIL",data.email),
                        new OracleParameter("V_FIRSTNAME",data.firstName),
                        new OracleParameter("V_LASTNAME",data.lastName),
                        new OracleParameter("V_PINCODE",data.pincode),
                        new OracleParameter("V_POSTAL_CODE",data.postalCode),
                        new OracleParameter("V_ADDRESS_LINE1_INFO",data.address),
                        new OracleParameter("V_REGION",data.region),
                        new OracleParameter("V_STATE",data.state),
                        new OracleParameter("V_CITY",data.city),
                    new OracleParameter("V_CREATED_BY",data.userId),
                    new OracleParameter("V_IS_TERMCONDITION",data.isCheckTermCondition? 'Y': 'N'),
                    new OracleParameter("V_SHARE_USER_CODE",data.userShareCode)
               };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_UPDATE_SIGNUP_PROF_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);

        }

        public bool CheckEmail(string userEmail, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 { new OracleParameter("V_EMAIL",userEmail)};


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_CHECK_EMAIL_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }

        public bool CheckMobile(string mobileNumber, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 { new OracleParameter("V_MOBILE_NO",mobileNumber)};


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_CHECK_MOBILE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);

        }

        public bool SubmitUserFCM(UserFCM data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 { new OracleParameter("V_USERID",data.userId),
                 new OracleParameter("V_PLATFORM",data.platform),
                 new OracleParameter("V_DEVICE_ID",data.deviceId),
                 new OracleParameter("V_FCM_TOKEN",data.FCMToken),
                 new OracleParameter("V_IMEI",String.IsNullOrEmpty(data.userIMEI)?null:data.userIMEI)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SUBMIT_FCM_TOKEN_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
            }

            return Convert.ToBoolean(isValid);
        }


        public UserFCM GetUserFCM(string userId, out string message)
        {
            UserFCM obj = new UserFCM();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_GET_FCM_TOKEN_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    obj.id = Convert.ToInt64(datatable.Tables[0].Rows[0]["ID"]);
                    obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["USER_ID"]);
                    obj.platform = Convert.ToString(datatable.Tables[0].Rows[0]["PLATFORM"]);
                    obj.deviceId = Convert.ToString(datatable.Tables[0].Rows[0]["DEVICE_ID"]);
                    obj.FCMToken = Convert.ToString(datatable.Tables[0].Rows[0]["FCM_TOKEN"]);

                }
                else
                {
                    obj = null;
                }

            }
            catch (Exception ex)
            {
                obj = null;
                message = "Something went wrong.";
            }

            return obj;
        }

        public IEnumerable<UserNotification> GetUserNotification(string userId, out string message)
        {
            List<UserNotification> list = null;
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_GET_USER_NOTI", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new UserNotification
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                notificationType = Convert.ToString(item.Field<string>("NOTI_TYPE")),
                                urlLink = (Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "PDF/DOC" || Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "IMAGE") ? baseUrl + Convert.ToString(item.Field<string>("URL_LINK")) : Convert.ToString(item.Field<string>("URL_LINK")),
                                subject = Convert.ToString(item.Field<string>("SUBJECT")),
                                msg = Convert.ToString(item.Field<string>("MSG")),
                                dateFrom = Convert.ToDateTime(item.Field<DateTime>("DATE_FROM")),
                                dateTo = Convert.ToDateTime(item.Field<DateTime>("DATE_TO"))
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.ERROR : " + ex.Message;
                //message = "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserManagementProvider.GetUserNotification)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }


        public UserNotificationCount GetUserNotificationCount(string userId, out string message)
        {
            UserNotificationCount obj = new UserNotificationCount();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_GET_USER_NOTI_COUNT", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    obj.notiCount = Convert.ToString(datatable.Tables[0].Rows[0]["NOTI_COUNT"]);

                }
                else
                {
                    obj.notiCount = "0";
                }

            }
            catch (Exception ex)
            {
                obj.notiCount = "0";
                message = "Something went wrong. Error:" + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserManagementProvider.GetUserNotificationCount)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return obj;
        }


        public UserShareCode GetUserShareCode(string userId, out string message)
        {
            UserShareCode obj = new UserShareCode();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_USER_SHARE_CODE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {

                    obj.id = Convert.ToInt64(datatable.Tables[0].Rows[0]["ID"]);
                    obj.userId = Convert.ToString(datatable.Tables[0].Rows[0]["CODE_USER_ID"]);
                    obj.userShareCode = Convert.ToString(datatable.Tables[0].Rows[0]["SHARE_CODE"]);

                }
                else
                {
                    obj = null;
                }

            }
            catch (Exception ex)
            {
                obj = null;
                message = "Something went wrong.";
            }

            return obj;
        }


        public bool SubmitContactUsEmail(ContactUs_Email data, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            String ImagePath = string.Empty;
            IList<string> SavedImagePath = new List<string>();

            try
            {
                ImagePath = data.userId.ToString() + "/" + DateTime.Now.ToString("yyyy-MM-dd");
                IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".png", ".jpeg" };

                if (data.fileUpload != null)
                {
                    foreach (var obj in data.fileUpload)
                    {
                        string savedPath = null;

                        savedPath = UploadFile.UploadInvoiceFile(obj.fileName, obj.fileExtension, ImagePath, obj.fileBase64, AllowedFileExtensions);

                        if (savedPath != null)
                        {
                            SavedImagePath.Add(HttpContext.Current.Server.UrlEncode(savedPath));
                        }
                        else
                        {
                            SavedImagePath = new List<string>();

                            isValid = 0;
                            message = "Some problem occurred. Please upload correct format image.";
                            break;
                        }
                    }
                }


                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                 new OracleParameter("V_NAME",data.Name),
                 new OracleParameter("V_CONTACT_NUMBER",data.Contact_Number),
                 new OracleParameter("V_PRODUCT_CATEGORY",data.Product_Category),
                 new OracleParameter("V_LG_REF_NO",data.LG_REF_Number),
                 new OracleParameter("V_DESCRIPTION",data.Issue_Description),
                 new OracleParameter("V_FILE_PATH",string.Join(",", SavedImagePath.ToArray()))
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SBT_CUST_EMAIL_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);
                if (isValid == 1)
                {
                    string _subject = "Contact Us - LG Service India";
                    string _body = Convert.ToString(ConfigurationManager.AppSettings["ContactUsEmailBody"]);
                    string email = Convert.ToString(ConfigurationManager.AppSettings["ContactUsEmail"]);
                    List<string> EmailCcList = Convert.ToString(ConfigurationManager.AppSettings["CCMails"]).Split(',').ToList();
                    _body = _body.Replace("$NAME$", data.Name).Replace("\\n", "<br/>");

                    int sendEmail = EmailService.SendEmail(email, _subject, _body, EmailCcList);

                    if (sendEmail != 1)
                    {
                        message = "Email not send please check your email id or try after sometime.";
                    }
                }
            }
            catch (Exception)
            {
                isValid = 0;
                message = "Something went wrong.";
            }
            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<Question> GetQuestions(string categoryType, out string message)
        {
            List<Question> list = null;
            List<QuestionOption> list2 = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("V_CATEGORY_TYPE",categoryType),
                    new OracleParameter("DATA_CURSOR1",OracleDbType.RefCursor,ParameterDirection.Output),
                    new OracleParameter("DATA_CURSOR2",OracleDbType.RefCursor,ParameterDirection.Output)                   
                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSetWithParameter("LGCA_SERVICE_PKG.LGCA_GET_QUESTIONS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new Question
                            {
                                QuestionId = Convert.ToInt32(item.Field<decimal>("QUESTIONID")),
                                QuestionText = item.Field<string>("QUESTIONTEXT"),
                                QuestionType = Convert.ToInt32(item.Field<decimal>("QUESTIONTYPE")),
                                IsRequired = Convert.ToBoolean(item.Field<Int16>("ISREQUIRED"))
                            }).ToList();
                }

                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list2 = (from item in datatable.Tables[1].AsEnumerable()
                             select new QuestionOption
                             {
                                 OptionId = Convert.ToInt32(item.Field<decimal>("OPTIONID")),
                                 QuestionId = Convert.ToInt32(item.Field<decimal>("QUESTIONID")),
                                 OptionText = Convert.ToString(item.Field<string>("OPTIONTEXT"))
                             }).ToList();
                }

                if (list != null && list.Count > 0)
                {
                    foreach (var q in list)
                    {
                        q.QuestionOptions = list2.Where(x => x.QuestionId == q.QuestionId).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserManagementProvider.GetQuestions)} Exception Occur Message : " + ex.Message);
            }
            return list;
        }

        public bool SubmitFeedback(Feedback data, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                    {
                        new OracleParameter("V_USERID",OracleDbType.Varchar2)
                        {
                            Value=data.UserId.ToString(),
                            Size = 50
                        },
                        new OracleParameter("V_FEED_EXP",OracleDbType.Varchar2)
                        {
                            Value=data.FeedExp,
                            Size = 50
                        },
                        new OracleParameter("V_PROD_ID",OracleDbType.Int64)
                        {
                            Value=data.ProductId,
                            Size = 50
                        },
                        new OracleParameter("V_AMC_REF_NO",OracleDbType.Varchar2)
                        {
                            Value=data.AmcRefNumber,
                            Size = 50
                        },
                        new OracleParameter("V_SR_TICKET_NO",OracleDbType.Varchar2)
                        {
                            Value=data.ServiceTicketNumber,
                            Size = 50
                        },
                        new OracleParameter("DATA_CURSOR", OracleDbType.RefCursor)
                        {
                            Direction = ParameterDirection.Output
                        }                        
                    };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSetWithParameter("LGCA_SERVICE_PKG.LGCA_SBT_FDBK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    foreach (var d in data.FeedbackDetails)
                    {
                        isValid = SubmitFeedbackDetails(datatable.Tables[0].Rows[0]["ID"].ToString(), d.QuestionId.ToString(), d.AnswerText, out message);
                    }
                }
            }
            catch (Exception)
            {
                isValid = 0;
                message = "Something went wrong.";
            }
            return Convert.ToBoolean(isValid);
        }
        public int SubmitFeedbackDetails(string feedbackId, string questionId, string answerText, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                    {
                        new OracleParameter("V_FEEDBACKID",OracleDbType.Varchar2)
                        {
                            Value=feedbackId,
                            Size = 50
                        },
                        new OracleParameter("V_QUESTIONID",OracleDbType.Varchar2)
                        {
                            Value = questionId,
                            Size = 50
                        },
                        new OracleParameter("V_ANSWERTEXT",OracleDbType.Varchar2)
                        {
                            Value=answerText,
                            Size=2000
                        },
                        new OracleParameter("DATA_CURSOR", OracleDbType.RefCursor)
                        {
                            Direction = ParameterDirection.Output
                        }
                    };
                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSetWithParameter("LGCA_SERVICE_PKG.LGCA_SBT_FDBK_DTL_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);
            }
            catch (Exception)
            {
                isValid = 0;
                message = "Something went wrong.";
            }
            return isValid;
        }
    }
}
