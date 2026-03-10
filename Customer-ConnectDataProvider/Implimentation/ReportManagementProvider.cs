using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.Report;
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
    public class ReportManagementProvider : IReportManagementProvider
    {
        private readonly ODbHelper _IODbHelper;

        public ReportManagementProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }


        public UserLogFilter GetFilterUserLogs(UserLogFilter data, out string message)
        {
            UserLogFilter list = null;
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
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_LOG_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userLogDetail = (from item in datatable.Tables[1].AsEnumerable()
                                          select new UserLogBase
                                          {
                                              srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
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

                                          }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserLogs)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserLogs)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }

        public IEnumerable<UserProduct> GetUserProduct(string recordUserId, string userId, out string message)
        {
            List<UserProduct> list = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                       new OracleParameter("V_REC_USERID",recordUserId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_MAPP_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new UserProduct
                            {
                                productSrNo = Convert.ToInt64(item.Field<decimal>("SR_NO")),
                                productId = Convert.ToInt64(item.Field<decimal>("ID")),
                                productCategory = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")),
                                productRegistrationDate = item.Field<DateTime?>("PROD_REG_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PROD_REG_DATE")),
                                status = Convert.ToString(item.Field<string>("STATUS"))

                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetUserProduct)} Exception Occur UserId : " + userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetUserProduct)} Request Json : " + JSON.SerializeObject(recordUserId));
            }

            return list;
        }

        public IEnumerable<UserNewAddress> GetUserNewAddress(string recordUserId, string userId, out string message)
        {
            List<UserNewAddress> list = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                       new OracleParameter("V_REC_USERID",recordUserId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_ADDRESS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new UserNewAddress
                            {
                                addressSrNo = Convert.ToInt64(item.Field<decimal>("SR_NO")),
                                recId = Convert.ToInt64(item.Field<decimal>("ID")),
                                state = Convert.ToString(item.Field<string>("STATE")),
                                city = Convert.ToString(item.Field<string>("CITY")),
                                locality = Convert.ToString(item.Field<string>("REGION")),
                                address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                pincode = Convert.ToString(item.Field<string>("PINCODE")),
                                status = Convert.ToString(item.Field<string>("STATUS"))

                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetUserNewAddress)} Exception Occur UserId : " + userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetUserNewAddress)} Request Json : " + JSON.SerializeObject(recordUserId));
            }

            return list;
        }


        public UserLogwithProductFilter GetFilterUserLogWithProduct(UserLogwithProductFilter data, out string message)
        {
            UserLogwithProductFilter list = null;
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
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_PROD_CAT",String.IsNullOrEmpty(data.productCode)?"N/A":data.productCode),
                       new OracleParameter("V_MODEL",String.IsNullOrEmpty(data.model)?"N/A":data.model),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_PRODUCT_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userLogwithProduct = (from item in datatable.Tables[1].AsEnumerable()
                                               select new UserLogwithProduct
                                               {
                                                   srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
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
                                                   productId = item.Field<decimal?>("PROD_ID") == null ? 0 : Convert.ToInt64(item.Field<decimal?>("PROD_ID")),
                                                   productCategory = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                                   productCategoryName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                                   model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                                   serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                                   purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")),
                                                   productRegistrationDate = item.Field<DateTime?>("PROD_REG_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PROD_REG_DATE")),
                                                   status = Convert.ToString(item.Field<string>("STATUS"))


                                               }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserLogWithProduct)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserLogWithProduct)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }

        public ProductEnquiryReportFilter GetFilterProductEnquiry(ProductEnquiryReportFilter data, out string message)
        {
            ProductEnquiryReportFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"ENQ_NO":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                      new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_PROD_CAT",String.IsNullOrEmpty(data.productCode)?"N/A":data.productCode),
                       new OracleParameter("V_SUB_CAT",String.IsNullOrEmpty(data.productSubCategory)?"N/A":data.productSubCategory),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_PRODUCT_ENQ_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.productEnquiryDetail = (from item in datatable.Tables[1].AsEnumerable()
                                                 select new ProductEnquiryReport
                                                 {
                                                     srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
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


                                                     enqNo = Convert.ToString(item.Field<string>("ENQ_NO")),
                                                     productCode = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                                     productName = Convert.ToString(item.Field<string>("PRODUCT_NAME")),
                                                     productSubCategory = Convert.ToString(item.Field<string>("PROD_SUB_CAT")),
                                                     prodState = Convert.ToString(item.Field<string>("PROD_STATE")),
                                                     moreInfo = Convert.ToString(item.Field<string>("MORE_INFO")),
                                                     callBackRequest = Convert.ToString(item.Field<string>("CALL_BACK_REQ")),
                                                     submissionDate = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),



                                                 }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterProductEnquiry)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterProductEnquiry)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }

        public ServiceRequestReportFilter GetFilterServiceRequest(ServiceRequestReportFilter data, out string message)
        {
            ServiceRequestReportFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"CN_NO":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                     new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_PROD_CAT",String.IsNullOrEmpty(data.productCode)?"N/A":data.productCode),
                       new OracleParameter("V_MODEL",String.IsNullOrEmpty(data.model)?"N/A":data.model),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_SR_REQ_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.serviceRequestReport = (from item in datatable.Tables[1].AsEnumerable()
                                                 select new ServiceRequestReport
                                                 {
                                                     srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                     ticketNo = Convert.ToString(item.Field<string>("CN_NO")),
                                                     customerName = Convert.ToString(item.Field<string>("CUSTOMER_NAME")),
                                                     firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                     lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                     mobile = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                     email = Convert.ToString(item.Field<string>("EMAIL_ADDR")),
                                                     countryCode = Convert.ToString(item.Field<string>("COUNTRY_CODE")),
                                                     postalCode = Convert.ToString(item.Field<string>("POSTAL_CODE")),
                                                     state = Convert.ToString(item.Field<string>("STATE_NAME")),
                                                     city = Convert.ToString(item.Field<string>("CITY_NAME")),
                                                     locality = Convert.ToString(item.Field<string>("REGION")),
                                                     address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                     pinCode = Convert.ToString(item.Field<string>("PIN_CODE")),
                                                     productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                                     productName = Convert.ToString(item.Field<string>("PRODUCT_NAME")),
                                                     model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                                     serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),

                                                     purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")),
                                                     serviceType = Convert.ToString(item.Field<string>("SERVICE_TYPE")),
                                                     symptom = Convert.ToString(item.Field<string>("SYMPTOM")),
                                                     symptomDesc = Convert.ToString(item.Field<string>("SYMPTOM_DESC")),
                                                     visitDateTime = item.Field<DateTime?>("RECEIPT_TIMESTAMP") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("RECEIPT_TIMESTAMP")),
                                                     warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                                     userRemark = Convert.ToString(item.Field<string>("CONSULTATION_CONTENT")),
                                                     userId = Convert.ToString(item.Field<string>("USER_ID")),
                                                     serviceDateTime = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),
                                                     RNANo = Convert.ToString(item.Field<string>("RNA_NO")),
                                                     requestStatus = Convert.ToString(item.Field<string>("REQ_STATUS")),
                                                     remark = Convert.ToString(item.Field<string>("REMARKS")),
                                                     status = Convert.ToString(item.Field<string>("STATUS")),
                                                     deletedDate = item.Field<DateTime?>("DELETE_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("DELETE_DATETIME")),
                                                     reminderDatetime = item.Field<DateTime?>("REMINDER_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("REMINDER_DATETIME"))



                                                 }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequest)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequest)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }


        public ServiceRequestReportFilter GetFilterServiceRequestStatus(ServiceRequestReportFilter data, out string message)
        {
            ServiceRequestReportFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"CN_NO":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                     new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_PROD_CAT",String.IsNullOrEmpty(data.productCode)?"N/A":data.productCode),
                       new OracleParameter("V_MODEL",String.IsNullOrEmpty(data.model)?"N/A":data.model),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_SR_REQ_STATUS_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.serviceRequestReport = (from item in datatable.Tables[1].AsEnumerable()
                                                 select new ServiceRequestReport
                                                 {
                                                     srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                     ticketNo = Convert.ToString(item.Field<string>("CN_NO")),
                                                     customerName = Convert.ToString(item.Field<string>("CUSTOMER_NAME")),
                                                     firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                     lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                     mobile = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                     email = Convert.ToString(item.Field<string>("EMAIL_ADDR")),
                                                     countryCode = Convert.ToString(item.Field<string>("COUNTRY_CODE")),
                                                     postalCode = Convert.ToString(item.Field<string>("POSTAL_CODE")),
                                                     state = Convert.ToString(item.Field<string>("STATE_NAME")),
                                                     city = Convert.ToString(item.Field<string>("CITY_NAME")),
                                                     locality = Convert.ToString(item.Field<string>("REGION")),
                                                     address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                     pinCode = Convert.ToString(item.Field<string>("PIN_CODE")),
                                                     productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                                     productName = Convert.ToString(item.Field<string>("PRODUCT_NAME")),
                                                     model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                                     serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),

                                                     purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")),
                                                     serviceType = Convert.ToString(item.Field<string>("SERVICE_TYPE")),
                                                     symptom = Convert.ToString(item.Field<string>("SYMPTOM")),
                                                     symptomDesc = Convert.ToString(item.Field<string>("SYMPTOM_DESC")),
                                                     visitDateTime = item.Field<DateTime?>("RECEIPT_TIMESTAMP") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("RECEIPT_TIMESTAMP")),
                                                     warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                                     userRemark = Convert.ToString(item.Field<string>("CONSULTATION_CONTENT")),
                                                     userId = Convert.ToString(item.Field<string>("USER_ID")),
                                                     serviceDateTime = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),
                                                     RNANo = Convert.ToString(item.Field<string>("RNA_NO")),
                                                     requestStatus = Convert.ToString(item.Field<string>("REQ_STATUS")),
                                                     remark = Convert.ToString(item.Field<string>("REMARKS")),
                                                     status = Convert.ToString(item.Field<string>("STATUS")),
                                                     deletedDate = item.Field<DateTime?>("DELETE_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("DELETE_DATETIME")),
                                                     reminderDatetime = item.Field<DateTime?>("REMINDER_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("REMINDER_DATETIME"))



                                                 }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequestStatus)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequestStatus)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }


        public ServiceRequestFeedbackFilter GetFilterServiceRequestFeedback(ServiceRequestFeedbackFilter data, out string message)
        {
            ServiceRequestFeedbackFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"CREATION_DATE":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                     new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_PROD_CAT",String.IsNullOrEmpty(data.productCode)?"N/A":data.productCode),
                       new OracleParameter("V_MODEL",String.IsNullOrEmpty(data.model)?"N/A":data.model),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_SR_FEEDBACK_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.serviceRequestFeedbackReport = datatable.Tables[1].AsEnumerable() 
                                                         .Select(item => new ServiceRequestFeedback
                                                         {
                                                             srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                             ticketNo = Convert.ToString(item.Field<string>("SR_TICKET_NO")),
                                                             customerName = Convert.ToString(item.Field<string>("CUSTOMER_NAME")),
                                                             firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                             lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                             mobile = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                             email = Convert.ToString(item.Field<string>("EMAIL_ADDR")),
                                                             countryCode = Convert.ToString(item.Field<string>("COUNTRY_CODE")),
                                                             postalCode = Convert.ToString(item.Field<string>("POSTAL_CODE")),
                                                             state = Convert.ToString(item.Field<string>("STATE_NAME")),
                                                             city = Convert.ToString(item.Field<string>("CITY_NAME")),
                                                             locality = Convert.ToString(item.Field<string>("REGION")),
                                                             address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                             pinCode = Convert.ToString(item.Field<string>("PIN_CODE")),
                                                             productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                                             productName = Convert.ToString(item.Field<string>("PRODUCT_NAME")),
                                                             model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                                             serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),

                                                             purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")),
                                                             serviceType = Convert.ToString(item.Field<string>("SERVICE_TYPE")),
                                                             symptom = Convert.ToString(item.Field<string>("SYMPTOM")),
                                                             symptomDesc = Convert.ToString(item.Field<string>("SYMPTOM_DESC")),
                                                             visitDateTime = item.Field<DateTime?>("RECEIPT_TIMESTAMP") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("RECEIPT_TIMESTAMP")),
                                                             warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                                             userRemark = Convert.ToString(item.Field<string>("CONSULTATION_CONTENT")),
                                                             userId = Convert.ToString(item.Field<string>("USER_ID")),
                                                             serviceDateTime = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),
                                                             RNANo = Convert.ToString(item.Field<string>("RNA_NO")),
                                                             requestStatus = Convert.ToString(item.Field<string>("REQ_STATUS")),
                                                             remark = Convert.ToString(item.Field<string>("REMARKS")),
                                                             status = Convert.ToString(item.Field<string>("STATUS")),
                                                             deletedDate = item.Field<DateTime?>("DELETE_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("DELETE_DATETIME")),
                                                             reminderDatetime = item.Field<DateTime?>("REMINDER_DATETIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("REMINDER_DATETIME")),

                                                             submissionDate = item.Field<DateTime?>("SUBMIT_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("SUBMIT_DATE")),
                                                             //Q1 = Convert.ToString(item.Field<string>("Q1")),
                                                             //Q2 = Convert.ToString(item.Field<string>("Q2")),
                                                             //Q3 = Convert.ToString(item.Field<string>("Q3")),
                                                             feedbackDesc = Convert.ToString(item.Field<string>("FEEDBACK_DESC")),
                                                             feedbackExp = Convert.ToString(item.Field<string>("FEEDBACK_EXP"))

                                                         })
                                                 .OrderByDescending(x => x.submissionDate)
                                                 .ThenByDescending(x => x.ticketNo)
                                                 .Select((x, index) => {
                                                     x.srNo = index + 1;  // Dynamically assign srNo
                                                     return x;
                                                 })
                                                 .ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequestFeedback)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterServiceRequestFeedback)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }

        public UserNotificationReportFilter GetFilterUserNotification(UserNotificationReportFilter data, out string message)
        {
            UserNotificationReportFilter list = null;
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

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_NOTI_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userNotificationReport = (from item in datatable.Tables[1].AsEnumerable()
                                                         select new UserNotificationReport
                                                         {
                                                             srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                             id = Convert.ToInt64(item.Field<decimal>("ID")),
                                                             notiRecId = Convert.ToString(item.Field<string>("NOTI_REC_ID")),
                                                             notiType = Convert.ToString(item.Field<string>("NOTI_TYPE")),
                                                             userName = Convert.ToString(item.Field<string>("USERNAME")),
                                                             subject = Convert.ToString(item.Field<string>("SUBJECT")),
                                                             message = Convert.ToString(item.Field<string>("MSG")),
                                                             urlLink = Convert.ToString(item.Field<string>("URL_LINK")),
                                                             userId = Convert.ToString(item.Field<string>("TO_USER")),
                                                             fromDate = item.Field<DateTime?>("DATE_FROM") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("DATE_FROM")),
                                                             toDate = item.Field<DateTime?>("DATE_TO") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("DATE_TO")),
                                                             createdDate = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE"))
                                                             

                                                         }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserNotification)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserNotification)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }

        public UserGrivenaceReportFilter GetFilterUserGrivenaceReport(UserGrivenaceReportFilter data, out string message)
        {
            UserGrivenaceReportFilter list = null;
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
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                    

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_USER_GRIEV_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userGrivenaceReportDetail = (from item in datatable.Tables[1].AsEnumerable()
                                                         select new UserGrivenaceReport
                                                         {
                                                             srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                             id = Convert.ToInt64(item.Field<decimal>("ID")),
                                                             userId = Convert.ToString(item.Field<string>("USER_ID")),
                                                             userName  = Convert.ToString(item.Field<string>("USERNAME")),
                                                             email = Convert.ToString(item.Field<string>("EMAIL")),
                                                             phoneNo  = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                             state  = Convert.ToString(item.Field<string>("STATE")),
                                                             address  = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                             message = Convert.ToString(item.Field<string>("MESSAGE")),
                                                             

                                                             submissionDate = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),
                                                             
                                                         }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserGrivenaceReport)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserGrivenaceReport)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }
        public UserFAQTroubleshootReportFilter GetFilterUserFAQTroubleReport(UserFAQTroubleshootReportFilter data, out string message)
        {
            UserFAQTroubleshootReportFilter list = null;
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
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),
                       new OracleParameter("V_MODULE",String.IsNullOrEmpty(data.module)?"ALL":data.module.ToUpper()),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_FEED_IMPR_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.userFAQTroubleshootReportDetail = (from item in datatable.Tables[1].AsEnumerable()
                                                      select new UserFAQTroubleshootReport
                                                      {
                                                          srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                          id = Convert.ToInt64(item.Field<decimal>("ID")),
                                                          userId = Convert.ToString(item.Field<string>("USER_ID")),
                                                          userName = Convert.ToString(item.Field<string>("USERNAME")),
                                                          email = Convert.ToString(item.Field<string>("EMAIL")),
                                                          phoneNo = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                          state = Convert.ToString(item.Field<string>("STATE")),
                                                          address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                          remarks = Convert.ToString(item.Field<string>("REMARKS")),
                                                          isLiked = Convert.ToString(item.Field<string>("IS_LIKED")),
                                                          module = Convert.ToString(item.Field<string>("MODULE")),

                                                          submissionDate = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),

                                                      }).ToList();

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserFAQTroubleReport)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterUserFAQTroubleReport)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }


        public AMCExtendedReportFilter GetFilterAMCExtendedReport(AMCExtendedReportFilter data, out string message)
        {
            AMCExtendedReportFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"RECORDCREATIONTIME":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                     new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("V_SEARCH_TEXT",data.searchText),
                       new OracleParameter("V_STATE",String.IsNullOrEmpty(data.state)?"N/A":data.state),

                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_AMC_EXT_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.AMCExtendedReport = (from item in datatable.Tables[1].AsEnumerable()
                                                            select new AMCExtendedReport
                                                            {
                                                                srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                                tnxNO = Convert.ToString(item.Field<string>("TICKETNO")),
                                                                firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                                lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                                customerName = Convert.ToString(item.Field<string>("CUSTOMERNAME")),
                                                                mobileNumber = Convert.ToString(item.Field<string>("MOBILENUMBER")),
                                                                emailId = Convert.ToString(item.Field<string>("EMAILID")),
                                                                state = Convert.ToString(item.Field<string>("STATE")),
                                                                city = Convert.ToString(item.Field<string>("CITY")),
                                                                locality = Convert.ToString(item.Field<string>("LOCALITY")),
                                                                address = Convert.ToString(item.Field<string>("ADDRESS")),
                                                                pincode = Convert.ToString(item.Field<string>("PINCODE")),
                                                                productCode = Convert.ToString(item.Field<string>("PRODUCT")),
                                                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT_NAME")),
                                                                model = Convert.ToString(item.Field<string>("MODEL")),
                                                                serialNo = Convert.ToString(item.Field<string>("SERIALNUMBER")),
                                                                warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                                                warrantyExt = Convert.ToString(item.Field<string>("WARRANTY_EXT")),
                                                                amount = Convert.ToString(item.Field<string>("AMOUNT")),
                                                                lgTnxNo = Convert.ToString(item.Field<string>("LG_UNIQUE_TXN_NO")),
                                                                recordDatetime = item.Field<DateTime?>("RECORDCREATIONTIME") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("RECORDCREATIONTIME")),

                                                            }).ToList();

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterAMCExtendedReport)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterAMCExtendedReport)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }


        public LoyaltyReportFilter GetFilterLoyaltyReport(LoyaltyReportFilter data, out string message)
        {
            LoyaltyReportFilter list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"CREATION_DATE":data.sortColumn),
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

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_PORTAL_REPORT_PKG.LGCA_LOYALTY_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.loyaltyReport = (from item in datatable.Tables[1].AsEnumerable()
                                              select new LoyaltyReport
                                              {
                                                  srNo = Convert.ToInt64(item.Field<decimal>("SR_No")),
                                                  tnxNO = Convert.ToString(item.Field<string>("TRANS_ID")),
                                                  firstName = Convert.ToString(item.Field<string>("FIRSTNAME")),
                                                  lastName = Convert.ToString(item.Field<string>("LASTNAME")),
                                                  mobileNumber = Convert.ToString(item.Field<string>("PHONE_NO")),
                                                  emailId = Convert.ToString(item.Field<string>("EMAIL")),
                                                  state = Convert.ToString(item.Field<string>("STATE")),
                                                  city = Convert.ToString(item.Field<string>("CITY")),
                                                  address = Convert.ToString(item.Field<string>("ADDRESS_LINE1_INFO")),
                                                  pincode = Convert.ToString(item.Field<string>("PINCODE")),
                                                  activityName = Convert.ToString(item.Field<string>("ACTIVITY_NAME")),
                                                  remark = Convert.ToString(item.Field<string>("DESCRIPTION")),
                                                  points = Convert.ToString(item.Field<string>("POINTS")),
                                                  transType = Convert.ToString(item.Field<string>("TRANS_TYPE")),
                                                  closingPoints = Convert.ToString(item.Field<string>("CLOSING_POINTS")),
                                                  transDateTime = item.Field<DateTime?>("CREATION_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("CREATION_DATE")),

                                              }).ToList();

    }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterLoyaltyReport)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ReportManagementProvider.GetFilterLoyaltyReport)} Request Json : " + JSON.SerializeObject(data));
            }

            return list;
        }
    }
}
