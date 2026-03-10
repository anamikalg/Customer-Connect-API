using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.Report;
using LG_CustomerModel.UserManagement;
using LG_CustomerUtility.Utility;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataProvider.Implimentation
{
    public class UserMaintenanceProvider : IUserMaintenanceProvider
    {
        private readonly ODbHelper _IODbHelper;

        public UserMaintenanceProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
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

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_PORTAL_SUBMIT_LOGOUT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserMaintenanceProvider.Logout)} Exception Occur UserId : " + data.loginId + " Message :" + ex.Message);
            }

            return Convert.ToBoolean(isValid);
        }


        public UserMasterPortalFilter GetFilterUsers(UserMasterPortalFilter data, out string message)
        {
            UserMasterPortalFilter list = null;
            message = string.Empty;
           

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"ID":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                      new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       
                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_FILTER_SR_USER_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userMaster = (from item in datatable.Tables[1].AsEnumerable()
                                                   select new UserMasterPortal
                                                   {
                                                       userId = Convert.ToString(item.Field<string>("ID")),
                                                       firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                       lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                       mobile = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                       email = Convert.ToString(item.Field<string>("EMAIL")),
                                                       state = Convert.ToString(item.Field<string>("STATE")),
                                                       city = Convert.ToString(item.Field<string>("CITY")),
                                                       locality = Convert.ToString(item.Field<string>("REGION")) ,
                                                       address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                       pinCode = Convert.ToString(item.Field<string>("PINCODE")),
                                                       IMEI = Convert.ToString(item.Field<string>("IMEI")),
                                                       lastLoginDateTime = item.Field<DateTime?>("LAST_LOGIN_TIME") == null? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("LAST_LOGIN_TIME")),
                                                       userAddressApproval = new UserAddressApproval() {
                                                           recId = Convert.ToString(item.Field<string>("REQ_ID")),
                                                           state = Convert.ToString(item.Field<string>("N_STATE")),
                                                           city = Convert.ToString(item.Field<string>("N_CITY")),
                                                           locality = Convert.ToString(item.Field<string>("N_REGION")),
                                                           address = Convert.ToString(item.Field<string>("N_ADDRESS_LINE1_INFO")),
                                                           pinCode = Convert.ToString(item.Field<string>("N_PINCODE"))
                                                       }

                                                   }).ToList();

 
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserMaintenanceProvider.GetFilterUsers)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }

            return list;
        }

        public UserMasterPortalFilter GetUserAddressForApproval(UserMasterPortalFilter data, out string message)
        {
            UserMasterPortalFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"ID":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                       new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_GET_USER_ADD_APP_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userMaster = (from item in datatable.Tables[1].AsEnumerable()
                                       select new UserMasterPortal
                                       {
                                           userId = Convert.ToString(item.Field<string>("ID")),
                                           firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                           lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                           mobile = Convert.ToString(item.Field<string>("PHONE_NO")),
                                           email = Convert.ToString(item.Field<string>("EMAIL")),
                                           state = Convert.ToString(item.Field<string>("STATE")),
                                           city = Convert.ToString(item.Field<string>("CITY")),
                                           locality = Convert.ToString(item.Field<string>("REGION")),
                                           address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                           pinCode = Convert.ToString(item.Field<string>("PINCODE")),
                                           IMEI = Convert.ToString(item.Field<string>("IMEI")),
                                           lastLoginDateTime = item.Field<DateTime?>("LAST_LOGIN_TIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("LAST_LOGIN_TIME")),
                                           userAddressApproval = new UserAddressApproval()
                                           {
                                               recId = Convert.ToString(item.Field<string>("REQ_ID")),
                                               state = Convert.ToString(item.Field<string>("N_STATE")),
                                               city = Convert.ToString(item.Field<string>("N_CITY")),
                                               locality = Convert.ToString(item.Field<string>("N_REGION")),
                                               address = Convert.ToString(item.Field<string>("N_ADDRESS_LINE1_INFO")),
                                               pinCode = Convert.ToString(item.Field<string>("N_PINCODE"))
                                           }

                                       }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserMaintenanceProvider.GetUserAddressForApproval)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }

            return list;
        }

        public bool UserAddressApproval(UserAddressApprovalReq data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",data.userId),
                        new OracleParameter("V_RECID",data.recordId),
                        new OracleParameter("V_APPROVE_REJ",data.aprroval.ToUpper())
                        };

                

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_USER_MNG_PKG.LGCA_APPROVE_USER_ADDRESS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Something went wrong.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(UserMaintenanceProvider.UserAddressApproval)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }

            return Convert.ToBoolean(isValid);
        }
    }
}
