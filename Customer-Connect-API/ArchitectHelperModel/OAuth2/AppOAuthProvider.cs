using LG_CustomerDataHelper;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Cookies;
using Microsoft.Owin.Security.OAuth;
using System;
using System.Collections.Generic;
using System.Data.OracleClient;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;

namespace LG_Customer.ArchitectHelperModel.OAuth2
{
    using LG_CustomerModel.UserManagement;
    using LG_CustomerService.Implimentation;
    using LG_CustomerService.Interface;
    using LG_CustomerUtility;

    /// <summary>  
    /// Application OAUTH Provider class.  
    /// </summary>  
    using Microsoft.Owin.Security;
    using Microsoft.Owin.Security.Cookies;
    using Microsoft.Owin.Security.OAuth;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Linq;
    using System.Security.Claims;
    using System.Threading.Tasks;
    using System.Web;

    /// <summary>
    /// Application OAUTH Provider class.
    /// </summary>
    public class AppOAuthProvider : OAuthAuthorizationServerProvider
    {
        #region Private Properties

        /// <summary>
        /// Public client ID property.
        /// </summary>
        private readonly string _publicClientId;

        /// <summary>
        /// Database Store property.
        /// </summary>
        /// 

        private string _platform = null;
        private string _social_login = null;


        #endregion

        #region Default Constructor method.

        /// <summary>
        /// Default Constructor method.
        /// </summary>
        /// <param name="publicClientId">Public client ID parameter</param>
        public AppOAuthProvider(string publicClientId)
        {
            //TODO: Pull from configuration
            if (publicClientId == null)
            {
                throw new ArgumentNullException(nameof(publicClientId));
            }

            // Settings.
            _publicClientId = publicClientId;

        }

        #endregion

        #region Grant resource owner credentials override method.

        /// <summary>
        /// Grant resource owner credentials overload method.
        /// </summary>
        /// <param name="context">Context parameter</param>
        /// <returns>Returns when task is completed</returns>
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            // Initialization.
            string usernameVal = context.UserName;
            string passwordVal = context.Password;
            string message = string.Empty;

            _platform = Convert.ToString(HttpContext.Current.Request.Form.GetValues("platform")?.GetValue(0));

            _social_login = Convert.ToString(HttpContext.Current.Request.Form.GetValues("social_login")?.GetValue(0));

            if (String.IsNullOrEmpty(_platform))
                _platform = "mobile";

            if (String.IsNullOrEmpty(_social_login))
                _social_login = "false";

            AuthUser authUser = new AuthUser();

            ServiceUserProfile data = null;

            if (_platform.ToLower() == "web")
            {
                data = authUser.ValidatePortalUserLogin(usernameVal, passwordVal, out message);
            }
            else
            {
                if (_social_login.ToLower() == "false")
                {
                    data = authUser.ValidateUserLogin(usernameVal, passwordVal,out message);
                }
                else if (_social_login.ToLower() == "true")
                {
                    string userid = Convert.ToString(HttpContext.Current.Request.Form.GetValues("userid")?.GetValue(0));
                    string social_token = Convert.ToString(HttpContext.Current.Request.Form.GetValues("social_login_token")?.GetValue(0));
                    string email = Convert.ToString(HttpContext.Current.Request.Form.GetValues("email")?.GetValue(0));
                    string phone = Convert.ToString(HttpContext.Current.Request.Form.GetValues("phone")?.GetValue(0));

                    data = authUser.ValidateUserSocialLogin(userid, email, phone, social_token, out message);
                }
            }

            var user = data;

            // Verification.
            if (user == null)
            {
                // Settings.
                context.SetError("invalid_grant", message);

                // Retuen info.
                return;
            }

            // Initialization.
            var claims = new List<Claim>();
            //var userInfo = user.FirstOrDefault();

            // Setting
            claims.Add(new Claim(ClaimTypes.Name, user.userId));//userInfo.username));

            // Setting Claim Identities for OAUTH 2 protocol.
            ClaimsIdentity oAuthClaimIdentity = new ClaimsIdentity(claims, OAuthDefaults.AuthenticationType);
            ClaimsIdentity cookiesClaimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationType);

            // Setting user authentication.
            //AuthenticationProperties properties = CreateProperties(user.userId);//userInfo.username);
            AuthenticationProperties properties = CreateProperties(user);
            AuthenticationTicket ticket = new AuthenticationTicket(oAuthClaimIdentity, properties);

            // Grant access to authorize user.
            context.Validated(ticket);
            context.Request.Context.Authentication.SignIn(cookiesClaimIdentity);


        }

        #endregion




        #region Token endpoint override method.

        /// <summary>
        /// Token endpoint override method
        /// </summary>
        /// <param name="context">Context parameter</param>
        /// <returns>Returns when task is completed</returns>
        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            //IDictionary<string, string> prop = new Dictionary<string, string>();
            foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
            {
                // Adding.

                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }


            //context.AdditionalResponseParameters.Add("Data", prop);

            context.AdditionalResponseParameters.Add("Message", "Authenticate Successfully.");
            context.AdditionalResponseParameters.Add("MessageCode", 200);

            object userId = "";
            object token = "";
            context.AdditionalResponseParameters.TryGetValue("userId", out userId);
            context.AdditionalResponseParameters.TryGetValue("loginId", out token);

            AuthUser authUser = new AuthUser();
            int res = authUser.updateLogin(Convert.ToString(userId), Convert.ToString(token), _platform);
            var claims = new List<Claim>()
                    {
                        new Claim(ClaimTypes.Sid, Convert.ToString(userId))                   

                    };
            ClaimsIdentity oAuthIdentity = new ClaimsIdentity(claims,
                    Startup.OAuthOptions.AuthenticationType);

            // Return info.
            return Task.FromResult<object>(null);

        }






        #endregion

        #region Validate Client authntication override method

        /// <summary>
        /// Validate Client authntication override method
        /// </summary>
        /// <param name="context">Contect parameter</param>
        /// <returns>Returns validation of client authentication</returns>
        public override Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            // Resource owner password credentials does not provide a client ID.
            if (context.ClientId == null)
            {
                // Validate Authoorization.
                context.Validated();
            }

            // Return info.
            return Task.FromResult<object>(null);
        }

        #endregion

        #region Validate client redirect URI override method

        /// <summary>
        /// Validate client redirect URI override method
        /// </summary>
        /// <param name="context">Context parmeter</param>
        /// <returns>Returns validation of client redirect URI</returns>
        public override Task ValidateClientRedirectUri(OAuthValidateClientRedirectUriContext context)
        {
            // Verification.
            if (context.ClientId == _publicClientId)
            {
                // Initialization.
                Uri expectedRootUri = new Uri(context.Request.Uri, "/");

                // Verification.
                if (expectedRootUri.AbsoluteUri == context.RedirectUri)
                {
                    // Validating.
                    context.Validated();
                }
            }

            // Return info.
            return Task.FromResult<object>(null);
        }

        #endregion

        #region Create Authentication properties method.

        /// <summary>
        /// Create Authentication properties method.
        /// </summary>
        /// <param name="userName">User name parameter</param>
        /// <returns>Returns authenticated properties.</returns>
        public static AuthenticationProperties CreateProperties(string userName)
        {
            // Settings.
            IDictionary<string, string> data = new Dictionary<string, string>
                                               {
                                                   { "userName", userName }
                                               };

            // Return info.
            return new AuthenticationProperties(data);
        }

        public static AuthenticationProperties CreateProperties(ServiceUserProfile user)
        {
            // Settings.
            IDictionary<string, string> data = new Dictionary<string, string>
                                               {
                                                   { "userId", user.userId },
                                                   { "authority", user.authority },
                                                   { "city", user.city },
                                                   { "phoneNo", user.phoneNo },
                                                   { "countryCode", user.countryCode },
                                                   { "email", user.email },
                                                   { "firstName", user.firstName },
                                                   { "lastName", user.lastName },
                                                   { "address", user.address },
                                                   { "pincode", user.pincode },
                                                   { "postalCode", user.postalCode },
                                                   { "state", user.state },
                                                   { "region", user.region },
                                                   { "regionCode", user.regionCode },
                                                   { "stateCode", user.stateCode },
                                                   { "loginId", Guid.NewGuid().ToString() },
                                                   { "isFeedbackReminder", String.IsNullOrEmpty(user.isFeedbackReminder)?"false": user.isFeedbackReminder},
                                                   { "version", Convert.ToString(ConfigurationManager.AppSettings["AppVersion"]) },
                                                   { "iosversion", Convert.ToString(ConfigurationManager.AppSettings["IOSAppVersion"]) }
                                               };




            // Return info.
            return new AuthenticationProperties(data);
        }




        #endregion
    }




}