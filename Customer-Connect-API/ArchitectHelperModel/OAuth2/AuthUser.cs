using LG_CustomerDataHelper;
using LG_CustomerModel.UserManagement;
using LG_CustomerUtility.Utility;
using System;
using System.Collections.Generic;
//using System.Data.OracleClient;
using Oracle.ManagedDataAccess.Client;

using System.Linq;
using System.Web;
using System.Data;

namespace LG_Customer.ArchitectHelperModel.OAuth2
{
    public class AuthUser
    {
        private readonly ODbHelper _IODbHelper ;

        public AuthUser()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }

        public ServiceUserProfile ValidateUserLogin(string UserName, string UserPassword,out string returnMessage)
       {
            var getList = new ServiceUserProfile();
            returnMessage = string.Empty;

            OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERNAME",OracleDbType.Varchar2,UserName,ParameterDirection.Input),
                new OracleParameter("V_PASSWORD",OracleDbType.Varchar2,Encryption.SHA512(UserPassword),ParameterDirection.Input) };

            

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
                //IS_FEED_REMINDER

                return getList;
            }
            else
            {
               
                return null;
            }

        }


        public ServiceUserProfile ValidateUserSocialLogin(string userid, string email, string phone, string socialLoginToken,out string returnMessage)
        {
            var getList = new ServiceUserProfile();
            returnMessage = string.Empty;

           
            OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",OracleDbType.Varchar2,userid,ParameterDirection.Input),
                new OracleParameter("V_EMAIL",OracleDbType.Varchar2,email,ParameterDirection.Input),
               new OracleParameter("V_PHONE",OracleDbType.Varchar2,phone,ParameterDirection.Input),
               new OracleParameter("V_SOCIAL_LOGIN_TOKEN",OracleDbType.Varchar2,socialLoginToken,ParameterDirection.Input)};



            var returnCode = string.Empty;

            var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SOCIAL_LOGIN_PROC", oracleParam);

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

                return getList;
            }
            else
            {

                return null;
            }

        }


        public ServiceUserProfile ValidatePortalUserLogin(string UserName, string UserPassword,out string returnMessage)
        {
            var getList = new ServiceUserProfile();
            returnMessage = string.Empty;
            try
            { 
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERNAME",OracleDbType.Varchar2,UserName,ParameterDirection.Input),
                //new OracleParameter("V_PASSWORD",OracleDbType.Varchar2, UserPassword,ParameterDirection.Input) };
                new OracleParameter("V_PASSWORD",OracleDbType.Varchar2,Encryption.SHA512(UserPassword),ParameterDirection.Input) };





                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_PORTAL_USER_LOGIN_PROC", oracleParam);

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



                    return getList;
                }
                else
                {

                    return null;
                }
            }
            catch (Exception ex)
            {
                getList = null;
                return null;
            }

        }

        public int updateLogin(string userId,string userToken,string platform)
        {
            var returnMessage = string.Empty;

            try
            {


                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",OracleDbType.Varchar2,userId,ParameterDirection.Input),
                new OracleParameter("V_USER_TOKEN",OracleDbType.Varchar2,userToken,ParameterDirection.Input) };


                var returnCode = string.Empty;

                if(platform.ToLower() == "web")
                {
                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_SUBMIT_PORTAL_LOGIN_PROC", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    returnMessage = Convert.ToString(datatable.Tables[2]);
                }
                else
                {
                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_USER_PKG.LGCA_SUBMIT_LOGIN_PROC", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    returnMessage = Convert.ToString(datatable.Tables[2]);
                }
                

            }
            catch(Exception ex)
            {
                return 0;
            }

            return 1;
            

        }
    }
}