using CCA.Util;
using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.AMCModel;
using LG_CustomerModel.CommonModel;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerUtility.Utility;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LG_CustomerDataProvider.Implimentation
{
    public class ServiceManagmentProvider : IServiceManagmentProvider
    {
        private readonly ODbHelper _IODbHelper;

        public ServiceManagmentProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }


        public int SubmitMyProduct(MyProducts data, out string message)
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
                     new OracleParameter("V_MODEL_CODE",data.productModel),
                     new OracleParameter("V_SERIAL_NO",data.serialNo),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName),
                     new OracleParameter("V_PURCHASE_DATE",data.purchaseDate!= null ? data.purchaseDate?.ToString("MM/dd/yyyy"):null),
                     new OracleParameter("V_FILE_URL",string.Join(",", SavedImagePath.ToArray()))
                };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SUBMIT_USER_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }

        public IEnumerable<MyProducts> GetUserProducts(string userId, out string message)
        {
            List<MyProducts> list = new List<MyProducts>();
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "";
            string prodManual = System.Configuration.ConfigurationManager.AppSettings["ProdUserManualUrl"].ToString();
            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["InvImageAccessPath"].ToString() + "/";
            DateTime currentDate = DateTime.Now.Date;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_USER_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new MyProducts
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                userId = Convert.ToString(item.Field<decimal>("USER_ENTITY")),
                                productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                productCategoryCodeMd = Convert.ToString(item.Field<string>("PRODUCT_CODE_MD")),
                                productModel = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                productIconLink = baseUrl + Convert.ToString(item.Field<string>("PROD_CAT_ICON_LINK")),
                                productUserManualUrl = prodManual + Convert.ToString(item.Field<string>("MODEL_CODE")),
                                purchaseDate = (Convert.ToString(item.Field<DateTime?>("PURCHASE_DATE")) != null ? Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")) : default(DateTime)),
                                //purchaseDate = (Convert.ToString(item.Field<string>("PURCHASE_DATE")) != null ? (DateTime.ParseExact(Convert.ToString(item.Field<string>("PURCHASE_DATE")), "MM/dd/yyyy", null)) : default(DateTime)),
                                amcStatus = Convert.ToString(item.Field<string>("AMC_STATUS_CODE")),
                                status = Convert.ToString(item.Field<string>("AMC_STATUS")),
                                amcRefNo = Convert.ToString(item.Field<string>("AMC_RECEIPT_NO")),
                                amcType = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                amcDesc = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                amcStartDate = item.Field<DateTime?>("AMC_START_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMC_START_DATE")),//Convert.ToDateTime(item.Field<DateTime?>("AMC_START_DATE")),
                                amcEndDate = item.Field<DateTime?>("AMC_END_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMC_END_DATE")), //Convert.ToDateTime(item.Field<DateTime?>("AMC_END_DATE")),
                                amcInvoiceNo = Convert.ToString(item.Field<string>("INVOICE_NO")),
                                fileUpload = String.IsNullOrEmpty(Convert.ToString(item.Field<string>("PROD_FILE_URL"))) ? null :
                                (from i in Convert.ToString(item.Field<string>("PROD_FILE_URL"))?.Split(',')?.AsEnumerable()
                                 select new FileUpload { filePath = ImageBasePath + Convert.ToString(i) }).ToList(),
                                amcPlanRemaininginDays = Convert.ToString(item.Field<decimal?>("AMC_Remaining_Days") ?? 0),
                                //amcPlanRemaininginDays = string.IsNullOrEmpty(item.Field<string>("AMC_Remaining_Days")) ? "0" : Convert.ToString(item.Field<string>("AMC_Remaining_Days")),
                                Payment_Date = (DateTime?)null, // item.Field<DateTime?>("PAYMENT_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PAYMENT_DATE"))
                                isAMCFeedback = item["isAMCFeedback"] != DBNull.Value && Convert.ToInt32(item["isAMCFeedback"]) == 1,
                                isFeedbackDone = item["isFeedbackDone"] != DBNull.Value && Convert.ToInt32(item["isFeedbackDone"]) == 1,
                                isAMCFeedbackDone = item["isAMCFeedbackDone"] != DBNull.Value && Convert.ToInt32(item["isAMCFeedbackDone"]) == 1
                            }).ToList();
                }

                if (list != null && list.Count > 0)
                {
                    foreach (var item in list)
                    {
                        if (item.amcStartDate != null && item.purchaseDate != null)
                        {
                            DateTime paymentDate = item.purchaseDate.Value.Date;
                            int daysDifference = (currentDate - paymentDate).Days;
                            if (daysDifference > 15)
                                item.ShowDownloadLink = 1;
                            else
                                item.ShowDownloadLink = 0;
                        }
                        else
                        {
                            item.ShowDownloadLink = 0;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Something went wrong.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetUserProducts)} Exception Occur UserId : " + userId + " Message :" + ex.Message);

            }

            return list;
        }

        public IEnumerable<MyProducts> GetUserProductsV1(string userId, out string message)
        {
            List<MyProducts> list = new List<MyProducts>();
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            string prodManual = System.Configuration.ConfigurationManager.AppSettings["ProdUserManualUrl"].ToString();
            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["InvImageAccessPath"].ToString() + "/";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_USER_PROD_PROC_V1", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new MyProducts
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                userId = Convert.ToString(item.Field<decimal>("USER_ENTITY")),
                                productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                productModel = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                productIconLink = baseUrl + Convert.ToString(item.Field<string>("PROD_CAT_ICON_LINK")),
                                productUserManualUrl = prodManual + Convert.ToString(item.Field<string>("MODEL_CODE")),
                                purchaseDate = (Convert.ToString(item.Field<DateTime?>("PURCHASE_DATE")) != null ? Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")) : default(DateTime)),
                                //purchaseDate = (Convert.ToString(item.Field<string>("PURCHASE_DATE")) != null ? (DateTime.ParseExact(Convert.ToString(item.Field<string>("PURCHASE_DATE")), "MM/dd/yyyy", null)) : default(DateTime)),
                                amcStatus = Convert.ToString(item.Field<string>("AMC_STATUS_CODE")),
                                status = Convert.ToString(item.Field<string>("AMC_STATUS")),
                                amcRefNo = Convert.ToString(item.Field<string>("AMC_RECEIPT_NO")),
                                amcType = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                amcDesc = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                amcStartDate = item.Field<DateTime?>("AMC_START_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMC_START_DATE")),//Convert.ToDateTime(item.Field<DateTime?>("AMC_START_DATE")),
                                amcEndDate = item.Field<DateTime?>("AMC_END_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMC_END_DATE")), //Convert.ToDateTime(item.Field<DateTime?>("AMC_END_DATE")),
                                amcInvoiceNo = Convert.ToString(item.Field<string>("INVOICE_NO")),
                                fileUpload = String.IsNullOrEmpty(Convert.ToString(item.Field<string>("PROD_FILE_URL"))) ? null : (from i in Convert.ToString(item.Field<string>("PROD_FILE_URL"))?.Split(',')?.AsEnumerable()
                                                                                                                                   select new FileUpload { filePath = ImageBasePath + Convert.ToString(i) }).ToList()

                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Something went wrong.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetUserProductsV1)} Exception Occur UserId : " + userId + " Message :" + ex.Message);

            }

            return list;
        }

        public IEnumerable<MyProducts> GetAllProducts(out string message)
        {
            IEnumerable<MyProducts> list = new List<MyProducts>();
            message = string.Empty;

            try
            {
                list = new List<MyProducts>();
                message = "Product record.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }

        public MyProductFilter GetAllFilterProducts(MyProductFilter data, out string message)
        {
            MyProductFilter list = new MyProductFilter();
            message = string.Empty;

            try
            {
                list = new MyProductFilter();
                message = "Product added successfully.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }


        public int DeleteUserProduct(DeleteProduct data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.productReffId)

                };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_DELETE_USER_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }


        public int SubmitServiceRequest(ServiceRequest data, out string message)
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
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId),
                     new OracleParameter("V_MODEL_CODE",data.productModel),
                     new OracleParameter("V_SERIAL_NO",data.serialNo),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName),
                     new OracleParameter("V_PURCHASE_DATE",data.purchaseDate!= null ? data.purchaseDate?.ToString("MM/dd/yyyy"):null),
                     new OracleParameter("V_SYMPTOM",data.symptomName),
                     new OracleParameter("V_SYMPTOM_DESC",data.symptomDescription),
                     new OracleParameter("V_WARRANTY_STATUS",data.warrantyStatusName),
                     new OracleParameter("V_SERVICE_TYPE",data.serviceTypeName),
                     new OracleParameter("V_PREF_VISIT_DATETIME",data.prefferVisitDate!= null ? data.prefferVisitDate?.ToString("MM/dd/yyyy HH:mm:ss"):null),//MM/DD/YYYY HH24:MI:SS
                     new OracleParameter("V_REQ_DESC",data.requestDescription),
                     new OracleParameter("V_FILE_URL",string.Join(",", SavedImagePath.ToArray())),
                     new OracleParameter("V_TIME_SLOT",data.timeSlot),
                     new OracleParameter("V_REQUEST_TYPE",data.requestType)
                };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SUBMIT_SR_REQUEST_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }


        public int CheckServiceRequest(CheckServiceRequest data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId),
                     new OracleParameter("V_MODEL_CODE",data.productModel),
                     new OracleParameter("V_SERIAL_NO",data.serialNo),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName)

                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_CHECK_SR_REQUEST_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);
            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }

        public string GetServiceCharge(CheckServiceRequest data, out string message)
        {
            string isValid = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId),
                     new OracleParameter("V_MODEL_CODE",data.productModel),
                     new OracleParameter("V_SERIAL_NO",data.serialNo),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_OOW_CHARGES_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    isValid = Convert.ToString(datatable.Tables[0].Rows[0]["OOW_CHARGE"]);
                }
            }
            catch (Exception ex)
            {
                isValid = null;
                message = "Some problem occurred.";
            }

            return isValid;
        }


        public IEnumerable<TrackServiceRequest> GetTrackServiceRequest(string userId, out string message)
        {
            IEnumerable<TrackServiceRequest> list = new List<TrackServiceRequest>();
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                   new OracleParameter("V_USERID",userId)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_TRACK_SR_REQUEST_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new TrackServiceRequest
                            {
                                requestNumber = Convert.ToString(item.Field<string>("DEALNET_CONSULTATION_NO")),
                                RNANo = Convert.ToString(item.Field<string>("RNA_NO")),
                                productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT_NAME")),
                                productModel = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                productIconLink = baseUrl + Convert.ToString(item.Field<string>("PROD_CAT_ICON_LINK")),
                                serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                remarks = Convert.ToString(item.Field<string>("REMARK")),
                                status = Convert.ToString(item.Field<string>("STATUS")),
                                isCompleted = Convert.ToString(item.Field<string>("IS_COMPLETED")) == "1" ? true : false,
                                myProductReffId = Convert.ToInt64(item.Field<decimal>("PRODUCT_REFF_ID")),
                                purchaseDate = (Convert.ToString(item.Field<DateTime?>("PURCHASE_DATE")) != null ? Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")) : default(DateTime)),
                                requestType = Convert.ToString(item.Field<string>("REQUEST_TYPE")),
                                isFeedback = item["IsFeedback"] != DBNull.Value && Convert.ToInt32(item["IsFeedback"]) == 1,
                                isFeedbackDone = item["IsFeedbackDone"] != DBNull.Value && Convert.ToInt32(item["IsFeedbackDone"]) == 1
                            }).ToList();
                }


            }
            catch (Exception ex)
            {
                list = null;
                message = "Something went wrong.";
            }

            return list;
        }
        public IEnumerable<Product> GetProducts(string userId, out string message)
        {
            IEnumerable<Product> list = new List<Product>();
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("P_USERID",userId)
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_PRODUCTS", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new Product
                            {
                                productCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                productIconLink = baseUrl + Convert.ToString(item.Field<string>("PROD_CAT_ICON_LINK"))
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Something went wrong.";
            }
            return list;
        }

        public int CancelServiceRequest(CancelServiceRequest data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.ticketNumber)
                };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_CANCEL_SR_REQUEST_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;

        }

        public IEnumerable<TrackServiceRequest> GetAllServiceRequest(out string message)
        {
            IEnumerable<TrackServiceRequest> list = new List<TrackServiceRequest>();
            message = string.Empty;

            try
            {
                list = new List<TrackServiceRequest>();
                message = "Service request.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }


        public ServiceRequestFilter GetAllFilterServiceRequest(ServiceRequestFilter data, out string message)
        {
            ServiceRequestFilter list = new ServiceRequestFilter();
            message = string.Empty;

            try
            {
                list = new ServiceRequestFilter();
                message = "Service request.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }



        public ProductLink SubmitProductEnquiry(ProductEnquiry data, out string message)
        {
            ProductLink list = new ProductLink();

            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName),
                     new OracleParameter("V_PROD_SUB_CAT",data.productSubCategoryName),
                     new OracleParameter("V_STATE",data.stateName),
                     new OracleParameter("V_MORE_INFO",data.moreInformation),
                     new OracleParameter("V_CALL_BACK_REQ",data.isCallback == true ? 'Y' : 'N')
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_PROD_ENQ_REQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    var item = datatable.Tables[0].Rows[0];
                    list.recordId = Convert.ToString(item.Field<string>("REQ_ID"));
                    list.productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CODE"));
                    list.productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_NAME"));
                    list.productLink = Convert.ToString(item.Field<string>("PROD_LINK"));

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some problem occurred.";
            }

            return list;
        }

        public ProductLink SubmitProductEnquiryForMoreDetail(ProductEnquiry data, out string message)
        {
            ProductLink obj = null;
            message = string.Empty;

            try
            {
                obj = new ProductLink();
                message = "Service request submitted successfully.";
            }
            catch (Exception ex)
            {
                obj = null;
            }

            return obj;
        }

        public IEnumerable<ProductEnquiry> GetProductEnquiry(string userId, out string message)
        {
            IEnumerable<ProductEnquiry> list = new List<ProductEnquiry>();
            message = string.Empty;

            try
            {
                list = new List<ProductEnquiry>();
                message = "Service request.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }

        public IEnumerable<ProductEnquiry> GetAllProductEnquiry(out string message)
        {
            IEnumerable<ProductEnquiry> list = new List<ProductEnquiry>();
            message = string.Empty;

            try
            {
                list = new List<ProductEnquiry>();
                message = "Service request.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }
        public ProductEnquiryFilter GetAllFilterProductEnquiry(ProductEnquiryFilter data, out string message)
        {
            ProductEnquiryFilter list = new ProductEnquiryFilter();
            message = string.Empty;

            try
            {
                list = new ProductEnquiryFilter();
                message = "Filtered product enquiry.";
            }
            catch (Exception ex)
            {
                list = null;
            }

            return list;
        }

        public int SubmitServiceAMCRequest(ExtendedWarranty data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId),
                     new OracleParameter("V_MODEL_CODE",data.productModel),
                     new OracleParameter("V_SERIAL_NO",data.serialNo),
                     new OracleParameter("V_PRODUCT_CODE",data.productCategoryCode),
                     new OracleParameter("V_PRODUCT_NAME",data.productCategoryName),
                     new OracleParameter("V_PURCHASE_DATE",data.purchaseDate!= null ? data.purchaseDate?.ToString("MM/dd/yyyy"):null),
                     new OracleParameter("V_WARRANTY_STATUS",data.warrantyStatusName),
                     new OracleParameter("V_WARRANTY_EXTENSION",data.warrantyExtensionName)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SR_AMC_REQUEST_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetUserProducts)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }

            return isValid;
        }

        public int SubmitUserFeedback(ServiceFeedback data, out string message)
        {

            int isValid = 0;
            message = string.Empty;

            try
            {

                String dataXml = Utility.CreateXML(data.serviceFeedbackList);

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                new OracleParameter("V_SR_TICKET_NO",data.serviceTicketNo),
                    new OracleParameter("V_SR_FEEDBACK_XML",dataXml)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SR_FEEDBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }


        public int SubmitUserContactRequest(UserContactUs data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_MESSAGE",data.esclationMessage)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SUBMIT_ESCLATION_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }

        public int SubmitUserFeedbackImpression(UserImpressionFeedback data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_MODULE",data.module),
                    new OracleParameter("V_IS_LIKED",data.isliked),
                    new OracleParameter("V_REMARKS",data.remarks)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_IMP_FEEBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }


        public AMCResponse GetAMCDatePrice(AMCDatePriceRequest data, out string message)
        {
            AMCResponse list = new AMCResponse();

            message = string.Empty;

            try
            {
                //data.requestId = DateTime.Now.ToString("yyyyMMddTHHmmss") + Guid.NewGuid().ToString();
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",data.userId),
                    // new OracleParameter("P_TRANSID",data.requestId),
                     new OracleParameter("P_PRODUCT_ID",data.productReffId),
                     new OracleParameter("P_MODEL_CODE",data.modelCode),
                     new OracleParameter("P_SERIAL_NO",data.serialNo),
                     new OracleParameter("P_AMC_TYPE",data.amcType),
                     new OracleParameter("P_PURCHASE_DATE",data.purchaseDate.ToString("dd-MM-yyyy"))
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_DNET_MOB_AMC_PKG.REQ_AMC_DATE_PRICE", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    var item = datatable.Tables[0].Rows[0];
                    list.userId = Convert.ToString(item.Field<string>("USERID"));
                    //message += datatable.Tables[0].Rows[0]["USERID"].GetType()+"---";
                    list.requestId = Convert.ToString(item.Field<string>("REQ_ID"));
                    //message += datatable.Tables[0].Rows[0]["REQ_ID"].GetType() + "---";
                    list.productReffId = Convert.ToInt64(item.Field<decimal>("PRODUCT_ID"));
                    //message += datatable.Tables[0].Rows[0]["PRODUCT_ID"].GetType() + "---";
                    list.modelCode = Convert.ToString(item.Field<string>("MODEL_CODE"));
                    //message += datatable.Tables[0].Rows[0]["MODEL_CODE"].GetType() + "---";
                    list.serialNo = Convert.ToString(item.Field<string>("SERIAL_NO"));
                    //message += datatable.Tables[0].Rows[0]["SERIAL_NO"].GetType() + "---";
                    list.amcType = Convert.ToString(item.Field<string>("AMC_TYPE"));
                    //message += datatable.Tables[0].Rows[0]["AMC_TYPE"].GetType() + "---";
                    list.purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE"));
                    //message += datatable.Tables[0].Rows[0]["PURCHASE_DATE"].GetType() + "---";
                    list.amcPrice = Convert.ToDecimal(item.Field<decimal>("AMC_PRICE"));
                    //message += datatable.Tables[0].Rows[0]["AMC_PRICE"].GetType() + "---";
                    list.amcDiscount = Convert.ToDecimal(item.Field<decimal>("AMC_DC"));
                    //message += datatable.Tables[0].Rows[0]["AMC_DC"].GetType() + "---";
                    list.discountPercentage = Convert.ToDecimal(item.Field<decimal>("DISC_PERCENT"));
                    //message += datatable.Tables[0].Rows[0]["DISC_PERCENT"].GetType() + "---";
                    list.amcStartDate = item.Field<DateTime?>("START_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("START_DATE"));
                    //message += datatable.Tables[0].Rows[0]["START_DATE"].GetType() + "---";
                    list.amcEndDate = item.Field<DateTime?>("END_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("END_DATE"));
                    //message += datatable.Tables[0].Rows[0]["END_DATE"].GetType() + "---";
                    list.productCode = Convert.ToString(item.Field<string>("PRODUCT_CODE"));
                    //message += datatable.Tables[0].Rows[0]["PRODUCT_CODE"].GetType() + "---";
                    list.technicalGrade = Convert.ToString(item.Field<string>("TECHNICAL_GRADE"));
                    //message += datatable.Tables[0].Rows[0]["TECHNICAL_GRADE"].GetType() + "---";
                    list.countLine = Convert.ToDecimal(item.Field<decimal>("COUNT_LINE"));
                    //message += datatable.Tables[0].Rows[0]["COUNT_LINE"].GetType() + "---";
                    list.customerCode = Convert.ToString(item.Field<string>("CUSTOMER_CODE"));
                    //message += datatable.Tables[0].Rows[0]["CUSTOMER_CODE"].GetType() + "---";
                    list.mfgDate = item.Field<DateTime?>("MFG_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("MFG_DATE"));
                    //message += datatable.Tables[0].Rows[0]["USERID"].GetType() + "---";
                    list.taxRate = Convert.ToDecimal(item.Field<decimal>("TAX_RATE"));
                    //message += datatable.Tables[0].Rows[0]["TAX_RATE"].GetType() + "---";
                    list.taxAmt = Convert.ToDecimal(item.Field<decimal>("TAX_AMT"));
                    //message += datatable.Tables[0].Rows[0]["TAX_AMT"].GetType() + "---";
                    list.baseAmt = Convert.ToDecimal(item.Field<decimal>("BASE_AMT"));
                    //message += datatable.Tables[0].Rows[0]["BASE_AMT"].GetType() + "---";
                    list.cessRate = Convert.ToDecimal(item.Field<decimal>("CESS_RATE"));
                    //message += datatable.Tables[0].Rows[0]["CESS_RATE"].GetType() + "---";
                    list.cessAmt = Convert.ToDecimal(item.Field<decimal>("CESS_AMT"));
                    //message += datatable.Tables[0].Rows[0]["CESS_AMT"].GetType() + "---";
                    list.baseAmtWithTax = Convert.ToDecimal(item.Field<decimal>("BASE_TAX_AMT"));
                    //message += datatable.Tables[0].Rows[0]["BASE_TAX_AMT"].GetType() + "---";
                    list.netPayAmt = Convert.ToDecimal(item.Field<decimal>("NETPAY_AMT"));
                    //message += datatable.Tables[0].Rows[0]["NETPAY_AMT"].GetType() + "---";
                    list.state = Convert.ToString(item.Field<string>("STATE"));
                    //message += datatable.Tables[0].Rows[0]["STATE"].GetType() + "---";
                    list.amcGroupId = Convert.ToString(item.Field<string>("AMC_GROUP_ID"));
                    //message += datatable.Tables[0].Rows[0]["AMC_GROUP_ID"].GetType() + "---";
                    list.LGTransactionId = Convert.ToString(item.Field<string>("LG_TRAN_ID"));
                    //message += datatable.Tables[0].Rows[0]["LG_TRAN_ID"].GetType() + "---";
                    list.createdBy = Convert.ToString(item.Field<string>("CREATED_BY"));
                    //message += datatable.Tables[0].Rows[0]["CREATED_BY"].GetType() + "---";
                    list.creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE"));
                    //message += datatable.Tables[0].Rows[0]["CREATION_DATE"].GetType() + "---";
                    list.lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY"));
                    //message += datatable.Tables[0].Rows[0]["LAST_UPDATED_BY"].GetType() + "---";
                    list.lastUpdatedDate = item.Field<DateTime?>("LAST_UPDATED_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("LAST_UPDATED_DATE"));
                    //message += datatable.Tables[0].Rows[0]["LAST_UPDATED_DATE"].GetType()+"---";
                    list.amcTypeDesc = Convert.ToString(item.Field<string>("AMC_TYPE_DESC"));
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetAMCDatePrice)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }

            return list;
        }

        public List<AMCResponse> GetAMCDatePrice(List<AMCDatePriceRequest> data, out string message)
        {
            List<AMCResponse> list = new List<AMCResponse>();

            message = string.Empty;
            string userid = data.Select(x => x.userId).FirstOrDefault();
            try
            {
                foreach (AMCDatePriceRequest item1 in data)
                {
                    //data.requestId = DateTime.Now.ToString("yyyyMMddTHHmmss") + Guid.NewGuid().ToString();
                    OracleParameter[] oracleParam = new OracleParameter[]
                    {
                    new OracleParameter("P_USERID",item1.userId),
                    // new OracleParameter("P_TRANSID",data.requestId),
                     new OracleParameter("P_PRODUCT_ID",item1.productReffId),
                     new OracleParameter("P_MODEL_CODE",item1.modelCode),
                     new OracleParameter("P_SERIAL_NO",item1.serialNo),
                     new OracleParameter("P_AMC_TYPE",item1.amcType),
                     new OracleParameter("P_PURCHASE_DATE",item1.purchaseDate.ToString("dd-MM-yyyy"))
                    };

                    var returnCode = string.Empty;

                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_DNET_MOB_AMC_PKG.REQ_AMC_DATE_PRICE", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    message = Convert.ToString(datatable.Tables[2]);

                    if (returnCode == "1")
                    {
                        var item = datatable.Tables[0].Rows[0];

                        list.Add(new AMCResponse
                        {
                            userId = item["USERID"] == DBNull.Value ? string.Empty : item["USERID"].ToString(),
                            requestId = item["REQ_ID"] == DBNull.Value ? string.Empty : item["REQ_ID"].ToString(),
                            productReffId = item["PRODUCT_ID"] == DBNull.Value ? 0 : Convert.ToInt64(item["PRODUCT_ID"]),
                            modelCode = item["MODEL_CODE"] == DBNull.Value ? string.Empty : item["MODEL_CODE"].ToString(),
                            serialNo = item["SERIAL_NO"] == DBNull.Value ? string.Empty : item["SERIAL_NO"].ToString(),
                            amcType = item["AMC_TYPE"] == DBNull.Value ? string.Empty : item["AMC_TYPE"].ToString(),
                            purchaseDate = item["PURCHASE_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(item["PURCHASE_DATE"]),
                            amcPrice = item["AMC_PRICE"] == DBNull.Value ? 0 : Convert.ToDecimal(item["AMC_PRICE"]),
                            amcDiscount = item["AMC_DC"] == DBNull.Value ? 0 : Convert.ToDecimal(item["AMC_DC"]),
                            discountPercentage = item["DISC_PERCENT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["DISC_PERCENT"]),
                            amcStartDate = item["START_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(item["START_DATE"]),
                            amcEndDate = item["END_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(item["END_DATE"]),
                            productCode = item["PRODUCT_CODE"] == DBNull.Value ? string.Empty : item["PRODUCT_CODE"].ToString(),
                            technicalGrade = item["TECHNICAL_GRADE"] == DBNull.Value ? string.Empty : item["TECHNICAL_GRADE"].ToString(),
                            countLine = item["COUNT_LINE"] == DBNull.Value ? 0 : Convert.ToDecimal(item["COUNT_LINE"]),
                            customerCode = item["CUSTOMER_CODE"] == DBNull.Value ? string.Empty : item["CUSTOMER_CODE"].ToString(),
                            mfgDate = item["MFG_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(item["MFG_DATE"]),
                            taxRate = item["TAX_RATE"] == DBNull.Value ? 0 : Convert.ToDecimal(item["TAX_RATE"]),
                            taxAmt = item["TAX_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["TAX_AMT"]),
                            baseAmt = item["BASE_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["BASE_AMT"]),
                            cessRate = item["CESS_RATE"] == DBNull.Value ? 0 : Convert.ToDecimal(item["CESS_RATE"]),
                            cessAmt = item["CESS_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["CESS_AMT"]),
                            baseAmtWithTax = item["BASE_TAX_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["BASE_TAX_AMT"]),
                            netPayAmt = item["NETPAY_AMT"] == DBNull.Value ? 0 : Convert.ToDecimal(item["NETPAY_AMT"]),
                            state = item["STATE"] == DBNull.Value ? string.Empty : item["STATE"].ToString(),
                            amcGroupId = item["AMC_GROUP_ID"] == DBNull.Value ? string.Empty : item["AMC_GROUP_ID"].ToString(),
                            LGTransactionId = item["LG_TRAN_ID"] == DBNull.Value ? string.Empty : item["LG_TRAN_ID"].ToString(),
                            createdBy = item["CREATED_BY"] == DBNull.Value ? string.Empty : item["CREATED_BY"].ToString(),
                            creationDate = item["CREATION_DATE"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(item["CREATION_DATE"]),
                            lastUpdatedBy = item["LAST_UPDATED_BY"] == DBNull.Value ? string.Empty : item["LAST_UPDATED_BY"].ToString(),
                            lastUpdatedDate = item["LAST_UPDATED_DATE"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(item["LAST_UPDATED_DATE"]),
                            amcTypeDesc = item["AMC_TYPE_DESC"] == DBNull.Value ? string.Empty : item["AMC_TYPE_DESC"].ToString()
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetAMCDatePrice)} Exception Occur UserId : " + userid + " Message :" + ex.Message);
            }

            string transId = list.Select(x => x.LGTransactionId).FirstOrDefault();

            foreach (var t in list)
            {
                t.LGTransactionId = transId;
            }

            return list;
        }


        public AMCResponse AMCPurchaseRequest(AMCPurchaseRequest data, out string message)
        {
            AMCResponse list = new AMCResponse();

            message = string.Empty;

            try
            {
                data.requestId = DateTime.Now.ToString("yyyyMMddTHHmmss") + Guid.NewGuid().ToString();
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("P_USERID",data.userId),
                     new OracleParameter("P_REQ_ID",data.requestId),
                     new OracleParameter("P_PRODUCT_ID",data.productReffId),
                     new OracleParameter("P_MODEL_CODE",data.modelCode),
                     new OracleParameter("P_SERIAL_NO",data.serialNo),
                     new OracleParameter("P_AMC_TYPE",data.amcType),
                     new OracleParameter("P_PURCHASE_DATE",data.purchaseDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_AMC_PRICE",data.amcPrice),
                     new OracleParameter("P_AMC_DC",data.amcDiscount),
                     new OracleParameter("P_DISC_PERCENT",data.discountPercentage),
                     new OracleParameter("P_START_DATE",data.amcStartDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_END_DATE",data.amcEndDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_PRODUCT_CODE",data.productCode),
                     new OracleParameter("P_TECHNICAL_GRADE",data.technicalGrade),
                     new OracleParameter("P_COUNT_LINE",data.countLine),
                     new OracleParameter("P_CUSTOMER_CODE",data.customerCode),
                     new OracleParameter("P_MFG_DATE",data.mfgDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_TAX_RATE",data.taxRate),
                     new OracleParameter("P_TAX_AMT",data.taxAmt),
                     new OracleParameter("P_BASE_AMT",data.baseAmt),
                     new OracleParameter("P_BASE_TAX_AMT",data.baseAmtWithTax),
                     new OracleParameter("P_CESS_RATE",data.cessRate),
                     new OracleParameter("P_CESS_AMT",data.cessAmt),
                     new OracleParameter("P_NETPAY_AMT",data.finalPayAmount),
                     new OracleParameter("P_STATE",data.state),
                     new OracleParameter("P_LG_TRANX_ID",data.LGTransactionId),
                     new OracleParameter("P_GROUPID",data.amcGroupId),
                     new OracleParameter("P_AMC_PURCHASE_TYPE",data.amcPurchaseType),
                };


                var returnCode = string.Empty;
                //if (data.amcPurchaseType.ToUpper() == "RENEW")
                //{
                int ProductMonth = Convert.ToInt16(data.serialNo.Substring(1, 2));
                int ProductYear = Convert.ToInt16(data.serialNo.Substring(0, 1));

                DateTime dateAMCStartDate = data.amcStartDate;
                int AMCStartMonth = dateAMCStartDate.Month;
                int AMCStartYear = dateAMCStartDate.Year;

                DateTime dateAMCEndDate = data.amcEndDate;
                int AMCEndMonth = dateAMCEndDate.Month;
                int AMCEndYear = dateAMCEndDate.Year;

                DateTime CurrentDate = DateTime.UtcNow.AddMinutes(330);

                if (data.productCode.Trim().Substring(0, 2).ToUpper() == "AC")
                {
                    DateTime DateBefore8Years = dateAMCEndDate.AddYears(-8);

                    if ((DateBefore8Years.Year >
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                     || (DateBefore8Years.Year ==
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                         && DateBefore8Years.Month > ProductMonth)
                                     || (DateBefore8Years.Year ==
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                         && DateBefore8Years.Month == ProductMonth && DateBefore8Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                    {
                        returnCode = "0";
                        message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 8 years age.";
                        return null;
                    }


                }
                else
                {
                    DateTime DateBefore6Years = dateAMCEndDate.AddYears(-6);

                    if ((DateBefore6Years.Year >
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month > ProductMonth)
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month == ProductMonth && DateBefore6Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                    {
                        returnCode = "0";
                        message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 6 years age.";
                        return null;
                    }

                }
                //}

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_DNET_MOB_AMC_PKG.REQ_AMC_PURCHASE", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    var item = datatable.Tables[0].Rows[0];
                    list.userId = Convert.ToString(item.Field<decimal>("USERID"));
                    list.requestId = Convert.ToString(item.Field<string>("REQ_ID"));
                    list.productReffId = Convert.ToInt64(item.Field<decimal>("PRODUCT_ID"));
                    list.modelCode = Convert.ToString(item.Field<string>("MODEL_CODE"));
                    list.serialNo = Convert.ToString(item.Field<string>("SERIAL_NO"));
                    list.amcType = Convert.ToString(item.Field<string>("AMC_TYPE"));
                    list.purchaseDate = item.Field<DateTime?>("PURCHASE_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE"));
                    list.amcPrice = Convert.ToDecimal(item.Field<decimal>("AMC_PRICE"));
                    list.amcDiscount = Convert.ToDecimal(item.Field<decimal>("AMC_DC"));
                    list.discountPercentage = Convert.ToDecimal(item.Field<decimal>("DISC_PERCENT"));
                    list.amcStartDate = item.Field<DateTime?>("START_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("START_DATE"));
                    list.amcEndDate = item.Field<DateTime?>("END_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("END_DATE"));
                    list.productCode = Convert.ToString(item.Field<string>("PRODUCT_CODE"));
                    list.technicalGrade = Convert.ToString(item.Field<string>("TECHNICAL_GRADE"));
                    list.mfgDate = item.Field<DateTime?>("MFG_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("MFG_DATE"));
                    list.taxRate = Convert.ToDecimal(item.Field<decimal>("TAX_RATE"));
                    list.taxAmt = Convert.ToDecimal(item.Field<decimal>("TAX_AMT"));
                    list.baseAmt = Convert.ToDecimal(item.Field<decimal>("BASE_AMT"));
                    list.cessRate = Convert.ToDecimal(item.Field<decimal>("CESS_RATE"));
                    list.cessAmt = Convert.ToDecimal(item.Field<decimal>("CESS_AMT"));
                    list.baseAmtWithTax = Convert.ToDecimal(item.Field<decimal>("BASE_TAX_AMT"));
                    list.netPayAmt = Convert.ToDecimal(item.Field<decimal>("NETPAY_AMT"));
                    list.state = Convert.ToString(item.Field<string>("STATE"));
                    list.amcGroupId = Convert.ToString(item.Field<decimal>("AMC_GROUP_ID"));
                    list.LGTransactionId = Convert.ToString(item.Field<string>("LG_TRAN_ID"));
                    list.createdBy = Convert.ToString(item.Field<decimal>("CREATED_BY"));
                    list.creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE"));
                    list.lastUpdatedBy = Convert.ToString(item.Field<decimal>("LAST_UPDATED_BY"));
                    list.lastUpdatedDate = item.Field<DateTime?>("LAST_UPDATED_DATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("LAST_UPDATED_DATE"));

                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCPurchaseRequest)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

            }

            return list;
        }

        public AMCResponse AMCPurchaseRequestNew(AMCPurchaseRequestNew data, out string message)
        {
            AMCResponse list = new AMCResponse();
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
                            list = null;
                            message = "Some problem occurred. Please upload correct format image.";
                            break;
                        }
                    }
                }


                data.requestId = DateTime.Now.ToString("yyyyMMddTHHmmss") + Guid.NewGuid().ToString();
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("P_USERID",data.userId),
                     new OracleParameter("P_REQ_ID",data.requestId),
                     new OracleParameter("P_PRODUCT_ID",data.productReffId),
                     new OracleParameter("P_MODEL_CODE",data.modelCode),
                     new OracleParameter("P_SERIAL_NO",data.serialNo),
                     new OracleParameter("P_AMC_TYPE",data.amcType),
                     new OracleParameter("P_PURCHASE_DATE",data.purchaseDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_AMC_PRICE",data.amcPrice),
                     new OracleParameter("P_AMC_DC",data.amcDiscount),
                     new OracleParameter("P_DISC_PERCENT",data.discountPercentage),
                     new OracleParameter("P_START_DATE",data.amcStartDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_END_DATE",data.amcEndDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_PRODUCT_CODE",data.productCode),
                     new OracleParameter("P_TECHNICAL_GRADE",data.technicalGrade),
                     new OracleParameter("P_COUNT_LINE",data.countLine),
                     new OracleParameter("P_CUSTOMER_CODE",data.customerCode),
                     new OracleParameter("P_MFG_DATE",data.mfgDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_TAX_RATE",data.taxRate),
                     new OracleParameter("P_TAX_AMT",data.taxAmt),
                     new OracleParameter("P_BASE_AMT",data.baseAmt),
                     new OracleParameter("P_BASE_TAX_AMT",data.baseAmtWithTax),
                     new OracleParameter("P_CESS_RATE",data.cessRate),
                     new OracleParameter("P_CESS_AMT",data.cessAmt),
                     new OracleParameter("P_NETPAY_AMT",data.finalPayAmount),
                     new OracleParameter("P_STATE",data.state),
                     new OracleParameter("P_LG_TRANX_ID",data.LGTransactionId),
                     new OracleParameter("P_GROUPID",data.amcGroupId),
                     new OracleParameter("P_AMC_PURCHASE_TYPE",data.amcPurchaseType),
                     new OracleParameter("P_FILE_URL",string.Join(",", SavedImagePath.ToArray()))
                };


                var returnCode = string.Empty;
                //if (data.amcPurchaseType.ToUpper() == "RENEW")
                //{
                int ProductMonth = Convert.ToInt16(data.serialNo.Substring(1, 2));
                int ProductYear = Convert.ToInt16(data.serialNo.Substring(0, 1));

                DateTime dateAMCStartDate = data.amcStartDate;
                int AMCStartMonth = dateAMCStartDate.Month;
                int AMCStartYear = dateAMCStartDate.Year;

                DateTime dateAMCEndDate = data.amcEndDate;
                int AMCEndMonth = dateAMCEndDate.Month;
                int AMCEndYear = dateAMCEndDate.Year;

                DateTime CurrentDate = DateTime.UtcNow.AddMinutes(330);

                if (data.productCode.Trim().Substring(0, 2).ToUpper() == "AC")
                {
                    DateTime DateBefore8Years = dateAMCEndDate.AddYears(-8);

                    if ((DateBefore8Years.Year >
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                     || (DateBefore8Years.Year ==
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                         && DateBefore8Years.Month > ProductMonth)
                                     || (DateBefore8Years.Year ==
                                         (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                         ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                         : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                         && DateBefore8Years.Month == ProductMonth && DateBefore8Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                    {
                        returnCode = "0";
                        message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 8 years age.";
                        return null;
                    }


                }
                else
                {
                    DateTime DateBefore6Years = dateAMCEndDate.AddYears(-6);

                    if ((DateBefore6Years.Year >
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month > ProductMonth)
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month == ProductMonth && DateBefore6Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                    {
                        returnCode = "0";
                        message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 6 years age.";
                        return null;
                    }

                }
                //}

                var datatable = _IODbHelper.ExecuteDataSet("REQ_AMC_PURCHASE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    var item = datatable.Tables[0].Rows[0];

                    list.userId = DataRowHelper.GetValue<decimal>(item, "USERID").ToString();
                    list.requestId = DataRowHelper.GetValue<decimal>(item, "REQ_ID").ToString();
                    list.productReffId = DataRowHelper.GetValue<long>(item, "PRODUCT_ID");
                    list.modelCode = DataRowHelper.GetValue<string>(item, "MODEL_CODE");
                    list.serialNo = DataRowHelper.GetValue<string>(item, "SERIAL_NO");
                    list.amcType = DataRowHelper.GetValue<string>(item, "AMC_TYPE");

                    list.purchaseDate = DataRowHelper.GetNullableDate(item, "PURCHASE_DATE");
                    list.amcPrice = DataRowHelper.GetValue<decimal>(item, "AMC_PRICE");
                    list.amcDiscount = DataRowHelper.GetValue<decimal>(item, "AMC_DC");
                    list.discountPercentage = DataRowHelper.GetValue<decimal>(item, "DISC_PERCENT");
                    list.amcStartDate = DataRowHelper.GetNullableDate(item, "START_DATE");
                    list.amcEndDate = DataRowHelper.GetNullableDate(item, "END_DATE");
                    list.productCode = DataRowHelper.GetValue<string>(item, "PRODUCT_CODE");
                    list.technicalGrade = DataRowHelper.GetValue<string>(item, "TECHNICAL_GRADE");
                    list.mfgDate = DataRowHelper.GetNullableDate(item, "MFG_DATE");
                    list.taxRate = DataRowHelper.GetValue<decimal>(item, "TAX_RATE");
                    list.taxAmt = DataRowHelper.GetValue<decimal>(item, "TAX_AMT");
                    list.baseAmt = DataRowHelper.GetValue<decimal>(item, "BASE_AMT");
                    list.cessRate = DataRowHelper.GetValue<decimal>(item, "CESS_RATE");
                    list.cessAmt = DataRowHelper.GetValue<decimal>(item, "CESS_AMT");
                    list.baseAmtWithTax = DataRowHelper.GetValue<decimal>(item, "BASE_TAX_AMT");
                    list.netPayAmt = DataRowHelper.GetValue<decimal>(item, "NETPAY_AMT");
                    list.state = DataRowHelper.GetValue<string>(item, "STATE");
                    list.amcGroupId = DataRowHelper.GetValue<string>(item, "AMC_GROUP_ID");
                    list.LGTransactionId = DataRowHelper.GetValue<string>(item, "LG_TRAN_ID");
                    list.createdBy = DataRowHelper.GetValue<string>(item, "CREATED_BY");
                    list.creationDate = DataRowHelper.GetValue<DateTime>(item, "CREATION_DATE");
                    list.lastUpdatedBy = DataRowHelper.GetValue<string>(item, "LAST_UPDATED_BY");
                    list.lastUpdatedDate = DataRowHelper.GetNullableDate(item, "LAST_UPDATED_DATE");
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCPurchaseRequestNew)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

            }

            return list;
        }

        public static class DataRowHelper
        {
            public static T GetValue<T>(DataRow row, string columnName)
            {
                if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                    return default;

                var value = row[columnName];

                try
                {
                    // Handle nullable types
                    Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);

                    if (targetType == typeof(string))
                        return (T)(object)value.ToString();

                    if (targetType == typeof(decimal))
                        return (T)(object)Convert.ToDecimal(value);

                    if (targetType == typeof(long))
                        return (T)(object)Convert.ToInt64(value);

                    if (targetType == typeof(int))
                        return (T)(object)Convert.ToInt32(value);

                    if (targetType == typeof(DateTime))
                        return (T)(object)Convert.ToDateTime(value);

                    return (T)Convert.ChangeType(value, targetType);
                }
                catch
                {
                    // Return default value if conversion fails
                    return default;
                }
            }

            public static DateTime? GetNullableDate(DataRow row, string columnName)
            {
                if (!row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
                    return null;

                DateTime result;
                return DateTime.TryParse(row[columnName].ToString(), out result) ? (DateTime?)result : null;
            }
        }

        public List<AMCResponse> AMCPurchaseRequestNewList(List<AMCPurchaseRequestNew> datas, out string message)
        {
            List<AMCResponse> list = new List<AMCResponse>();
            message = string.Empty;
            String ImagePath = string.Empty;
            string userId = string.Empty;
            IList<string> SavedImagePath = new List<string>();
            try
            {
                foreach (var data in datas)
                {
                    userId = data.userId;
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
                                list = null;
                                message = "Some problem occurred. Please upload correct format image.";
                                break;
                            }
                        }
                    }

                    data.requestId = DateTime.Now.ToString("yyyyMMddTHHmmss") + Guid.NewGuid().ToString();
                    OracleParameter[] oracleParam = new OracleParameter[]
                    { new OracleParameter("P_USERID",data.userId),
                     new OracleParameter("P_REQ_ID",data.requestId),
                     new OracleParameter("P_PRODUCT_ID",data.productReffId),
                     new OracleParameter("P_MODEL_CODE",data.modelCode),
                     new OracleParameter("P_SERIAL_NO",data.serialNo),
                     new OracleParameter("P_AMC_TYPE",data.amcType),
                     new OracleParameter("P_PURCHASE_DATE",data.purchaseDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_AMC_PRICE",data.amcPrice),
                     new OracleParameter("P_AMC_DC",data.amcDiscount),
                     new OracleParameter("P_DISC_PERCENT",data.discountPercentage),
                     new OracleParameter("P_START_DATE",data.amcStartDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_END_DATE",data.amcEndDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_PRODUCT_CODE",data.productCode),
                     new OracleParameter("P_TECHNICAL_GRADE",data.technicalGrade),
                     new OracleParameter("P_COUNT_LINE",data.countLine),
                     new OracleParameter("P_CUSTOMER_CODE",data.customerCode),
                     new OracleParameter("P_MFG_DATE",data.mfgDate.ToString("dd-MM-yyyy")),
                     new OracleParameter("P_TAX_RATE",data.taxRate),
                     new OracleParameter("P_TAX_AMT",data.taxAmt),
                     new OracleParameter("P_BASE_AMT",data.baseAmt),
                     new OracleParameter("P_BASE_TAX_AMT",data.baseAmtWithTax),
                     new OracleParameter("P_CESS_RATE",data.cessRate),
                     new OracleParameter("P_CESS_AMT",data.cessAmt),
                     new OracleParameter("P_NETPAY_AMT",data.finalPayAmount),
                     new OracleParameter("P_STATE",data.state),
                     new OracleParameter("P_LG_TRANX_ID",data.LGTransactionId),
                     new OracleParameter("P_GROUPID",data.amcGroupId),
                     new OracleParameter("P_AMC_PURCHASE_TYPE",data.amcPurchaseType),
                     new OracleParameter("P_FILE_URL",string.Join(",", SavedImagePath.ToArray()))
                    };


                    var returnCode = string.Empty;
                    //if (data.amcPurchaseType.ToUpper() == "RENEW")
                    //{
                    int ProductMonth = Convert.ToInt16(data.serialNo.Substring(1, 2));
                    int ProductYear = Convert.ToInt16(data.serialNo.Substring(0, 1));

                    DateTime dateAMCStartDate = data.amcStartDate;
                    int AMCStartMonth = dateAMCStartDate.Month;
                    int AMCStartYear = dateAMCStartDate.Year;

                    DateTime dateAMCEndDate = data.amcEndDate;
                    int AMCEndMonth = dateAMCEndDate.Month;
                    int AMCEndYear = dateAMCEndDate.Year;

                    DateTime CurrentDate = DateTime.UtcNow.AddMinutes(330);

                    if (data.productCode.Trim().Substring(0, 2).ToUpper() == "AC")
                    {
                        DateTime DateBefore8Years = dateAMCEndDate.AddYears(-8);

                        if ((DateBefore8Years.Year >
                                             (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                             ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                             : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                         || (DateBefore8Years.Year ==
                                             (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                             ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                             : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                             && DateBefore8Years.Month > ProductMonth)
                                         || (DateBefore8Years.Year ==
                                             (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                             ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                             : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                             && DateBefore8Years.Month == ProductMonth && DateBefore8Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                        {
                            returnCode = "0";
                            message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 8 years age.";
                            return null;
                        }


                    }
                    else
                    {
                        DateTime DateBefore6Years = dateAMCEndDate.AddYears(-6);

                        if ((DateBefore6Years.Year >
                                            (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                            ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                            : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                        || (DateBefore6Years.Year ==
                                            (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                            ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                            : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                            && DateBefore6Years.Month > ProductMonth)
                                        || (DateBefore6Years.Year ==
                                            (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                            ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                            : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                            && DateBefore6Years.Month == ProductMonth && DateBefore6Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                        {
                            returnCode = "0";
                            message = $"AMC is not applicable for \"{data.productCode.Trim().Substring(0, 2).ToUpper()}\" after 6 years age.";
                            return null;
                        }

                    }
                    //}

                    var datatable = _IODbHelper.ExecuteDataSet("REQ_AMC_PURCHASE_PROC", oracleParam);

                    returnCode = Convert.ToString(datatable.Tables[1]);
                    message = Convert.ToString(datatable.Tables[2]);

                    if (returnCode == "1")
                    {
                        var row = datatable.Tables[0].Rows[0];

                        list.Add(new AMCResponse
                        {
                            userId = Convert.ToString(row["USERID"]),
                            requestId = Convert.ToString(row["REQ_ID"]),
                            productReffId = row.IsNull("PRODUCT_ID") ? 0 : Convert.ToInt64(row["PRODUCT_ID"]),
                            modelCode = Convert.ToString(row["MODEL_CODE"]),
                            serialNo = Convert.ToString(row["SERIAL_NO"]),
                            amcType = Convert.ToString(row["AMC_TYPE"]),
                            purchaseDate = row.IsNull("PURCHASE_DATE") ? (DateTime?)null : Convert.ToDateTime(row["PURCHASE_DATE"]),
                            amcPrice = row.IsNull("AMC_PRICE") ? 0 : Convert.ToDecimal(row["AMC_PRICE"]),
                            amcDiscount = row.IsNull("AMC_DC") ? 0 : Convert.ToDecimal(row["AMC_DC"]),
                            discountPercentage = row.IsNull("DISC_PERCENT") ? 0 : Convert.ToDecimal(row["DISC_PERCENT"]),
                            amcStartDate = row.IsNull("START_DATE") ? (DateTime?)null : Convert.ToDateTime(row["START_DATE"]),
                            amcEndDate = row.IsNull("END_DATE") ? (DateTime?)null : Convert.ToDateTime(row["END_DATE"]),
                            productCode = Convert.ToString(row["PRODUCT_CODE"]),
                            technicalGrade = Convert.ToString(row["TECHNICAL_GRADE"]),
                            mfgDate = row.IsNull("MFG_DATE") ? (DateTime?)null : Convert.ToDateTime(row["MFG_DATE"]),
                            taxRate = row.IsNull("TAX_RATE") ? 0 : Convert.ToDecimal(row["TAX_RATE"]),
                            taxAmt = row.IsNull("TAX_AMT") ? 0 : Convert.ToDecimal(row["TAX_AMT"]),
                            baseAmt = row.IsNull("BASE_AMT") ? 0 : Convert.ToDecimal(row["BASE_AMT"]),
                            cessRate = row.IsNull("CESS_RATE") ? 0 : Convert.ToDecimal(row["CESS_RATE"]),
                            cessAmt = row.IsNull("CESS_AMT") ? 0 : Convert.ToDecimal(row["CESS_AMT"]),
                            baseAmtWithTax = row.IsNull("BASE_TAX_AMT") ? 0 : Convert.ToDecimal(row["BASE_TAX_AMT"]),
                            netPayAmt = row.IsNull("NETPAY_AMT") ? 0 : Convert.ToDecimal(row["NETPAY_AMT"]),
                            state = Convert.ToString(row["STATE"]),
                            amcGroupId = Convert.ToString(row["AMC_GROUP_ID"]),
                            LGTransactionId = Convert.ToString(row["LG_TRAN_ID"]),
                            createdBy = Convert.ToString(row["CREATED_BY"]),
                            creationDate = row.IsNull("CREATION_DATE") ? DateTime.MinValue : Convert.ToDateTime(row["CREATION_DATE"]),
                            lastUpdatedBy = Convert.ToString(row["LAST_UPDATED_BY"]),
                            lastUpdatedDate = row.IsNull("LAST_UPDATED_DATE") ? (DateTime?)null : Convert.ToDateTime(row["LAST_UPDATED_DATE"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCPurchaseRequestNew)} Exception Occur UserId : " + userId + " Message :" + ex.Message);

            }

            return list;
        }

        public string AMCPurchasePaymentStatus(string userId, string orderId, out string message)
        {
            string status = string.Empty;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("p_order_id",orderId)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_PAYMENT_STATUS", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables.Count > 0 && returnCode.Equals("1"))
                {
                    status = Convert.ToString(datatable.Tables[0].Rows[0]["payment_status"]);
                }
                else
                {
                    return null;
                }


            }
            catch (Exception ex)
            {
                message = "Some problem occurred." + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCPurchasePaymentStatus)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return status;
        }

        public string AMCStatus(string userId, AMCStatusModel model, out string message)
        {
            string status = string.Empty;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("p_model",model.Model),
                    new OracleParameter("p_serialnumber",model.SerialNo)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_STATUS", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables.Count > 0 && returnCode.Equals("1"))
                {
                    status = Convert.ToString(datatable.Tables[0].Rows[0]["amc_status"]);
                }
                else
                {
                    return null;
                }


            }
            catch (Exception ex)
            {
                message = "Some problem occurred." + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCStatus)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return status;
        }

        public string UpdatePaymentStatus(out string message)
        {
            string status = string.Empty;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[] { };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_UPD_PAYMENT_STATUS", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode.Equals("1"))
                    status = "True";
                else
                    status = "False";
            }
            catch (Exception ex)
            {
                message = "Some problem occurred." + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.UpdatePaymentStatus)} Exception Occur UserId : system Message :" + ex.Message);
            }
            return status;
        }


        /// <summary>
        /// Noor, for payment status and hlpno update etc.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public int AMCPineStatusUpdate(PineStausUpdate data, out string message)
        {
            int isValid = -1;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("P_PPC_MERCHANTID",data.merchantId),
                    new OracleParameter("P_PPC_MERCHANTACCESSCODE",data.merchantAccessCode),
                     new OracleParameter("P_PPC_UNIQUEMERCHANTTXNID",data.uniqueMerchantTxnId),
                     new OracleParameter("P_PPC_PINEPGTXNSTATUS",data.PinepgTxnStatus),
                     new OracleParameter("P_PPC_TRANSCOMPDATETIME",data.transCompDatetime!= null ? data.transCompDatetime?.ToString("MM/dd/yyyy"):null),
                     new OracleParameter("P_PPC_AMOUNT", data.amount),
                     new OracleParameter("P_PPC_TXNRESPONSECODE", data.txnResponseCode),
                     new OracleParameter("P_PPC_TXNRESPONSEMESSAGE", data.txnResponseMessage),
                     new OracleParameter("P_PPC_ACQUIRERNAME", data.acquirerName),
                     new OracleParameter("P_PPC_PINEPGTRANSACTIONID", data.pinepgTransactionId),
                     new OracleParameter("P_PPC_DIA_SECRET", data.diaSecret),
                     new OracleParameter("P_PPC_DIA_SECRET_TYPE", data.diaSecretType),
                     new OracleParameter("P_PPC_CAPTUREDAMOUNT", data.capturedAmount),
                     new OracleParameter("P_PPC_REFUNDEDAMOUNT", data.refundedAmount),
                     new OracleParameter("P_PPC_PAYMENTMODE", data.paymentMode),
                     new OracleParameter("P_PPC_PARENT_TXNSTATUS", data.parentTxnStatus),
                     new OracleParameter("P_PPC_PARENTTXNRESPONSECODE", data.parentTxnResponseCode),
                     new OracleParameter("P_PPC_PARENTTXNRESPONSEMESSAGE", data.parentTxnResponseMessage),
                     new OracleParameter("P_PPC_RRN", data.rrn),
                     new OracleParameter("P_PPC_AUTHCODE", data.authCode),
                     new OracleParameter("P_CREATED_BY", data.createdBy)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSetLG("LGCA_DNET_MOB_AMC_PKG.DLR_AMC_WEB_CALL_BACK_UPD", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[0]);
                isValid = Convert.ToInt32(returnCode);

                if (isValid == 0)
                {
                    message = "Status updated successfully.";
                    isValid = 1;
                }
                else
                {
                    message = Convert.ToString(datatable.Tables[1]);
                    isValid = 0;
                }


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred." + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.AMCPineStatusUpdate)} Exception Occur UserId : " + data.createdBy + " Message :" + ex.Message);
            }

            return isValid;
        }


        public int SubmitFeedbackReminderAction(ServiceFeedbackReminder data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {



                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_REMINDER_TYPE",data.reminderOperation)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SR_FEED_REMINDER_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                isValid = Convert.ToInt32(returnCode);




            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
            }

            return isValid;
        }
        string ccaRequest = "";
        public string strEncRequest = "";
        string workingKey = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["workingkey"].ToString());
        public string strAccessCode = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["strAccessCode"].ToString());// put the access key in the quotes provided here.
        public string Getpaymentresponse(decimal amount, string order_id, string userid, string output, string chair)
        {


            string isValid = null;
            string message = string.Empty;
            try
            {

                CryptLib _crypt = new CryptLib();
                string plainText = order_id + "_" + userid + "_" + amount;
                String iv = chair;//CryptLib.GenerateRandomIV(32); //16 bytes = 128 bits
                string key = CryptLib.getHashSha256("fdhJmdjKfdfd", 32); //32 bytes = 256 bits
                String cypherText = _crypt.encrypt(plainText, key, iv);
                //Console.WriteLine("iv=" + iv);
                //Console.WriteLine("key=" + key);
                //Console.WriteLine("Cypher text=" + cypherText);
                //Console.WriteLine("Plain text =" + _crypt.decrypt(output, key, iv));
                var dicrpt = _crypt.decrypt(output, key, iv);
                if (dicrpt.Trim() != plainText.Trim())
                {
                    return "Failed";
                }

                string hashValue = Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["HashValue"]);

                string HashData = hashValue;

                CCACrypto ccaCrypto = new CCACrypto();

                NameValueCollection FormFields = new NameValueCollection();

                FormFields.Add("merchant_id", Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["merchant_id"].ToString()));
                FormFields.Add("channel", "10"); //Standard(0),Direct(2)
                FormFields.Add("currency", Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["currency"].ToString()));
                FormFields.Add("amount", Convert.ToString(amount));
                FormFields.Add("order_id", Convert.ToString(order_id));
                //FormFields.Add("redirect_url", "http://localhost:49812/Payment");
                FormFields.Add("redirect_url", Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["redirect_url"].ToString()));
                FormFields.Add("cancel_url", Convert.ToString(System.Configuration.ConfigurationManager.AppSettings["cancel_url"].ToString()));
                for (int i = 0; i < FormFields.Keys.Count; i++)
                {
                    ccaRequest = ccaRequest + FormFields.Keys[i] + "=" + FormFields[FormFields.Keys[i]] + "&";


                }

                var returnCode = string.Empty;
                strEncRequest = ccaCrypto.Encrypt(ccaRequest, workingKey);

                returnCode = "success";
                message = "success";
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("p_order_id",order_id),
                     new OracleParameter("p_amount",amount),
                     new OracleParameter("p_request_DATE",DateTime.Now),
                     new OracleParameter("p_userid",userid)

                };
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_HDFC_REQ_PAYMENTGATWAY", oracleParam);
            }
            catch (Exception ex)
            {
                return "Failed";
            }

            return strEncRequest;
        }
        public ProdWNTPeriod GetWarrantyPeriod(string userId, string prod_Code, out string message)
        {
            ProdWNTPeriod list = new ProdWNTPeriod();

            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_PRODUCT_CODE",prod_Code)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_PROD_WNT_PRD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (returnCode == "1")
                {
                    var item = datatable.Tables[0].Rows[0];
                    list.Product_Code = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE"));
                    list.Warranty_Period = Convert.ToInt32(item.Field<decimal>("WARRANTY_PERIOD"));
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetWarrantyPeriod)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public IEnumerable<AMCCategoryResponse> GetAMCCategory(AMCCategoryRequest data, out string message)
        {
            IEnumerable<AMCCategoryResponse> list = new List<AMCCategoryResponse>();
            message = string.Empty;
            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
               {
                    new OracleParameter("P_USERID",data.userId),
                    new OracleParameter("P_PRODUCT_CATEGORY_NAME",data.productCategoryName),
                    new OracleParameter("P_PRODUCT_CODE",data.productCode),
                    new OracleParameter("P_PURCHASE_DATE",data.purchaseDate.ToString("dd-MM-yyyy"))
               };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_CATEGORY", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMCCategoryResponse
                            {
                                AMC_CATEGORY = Convert.ToString(item.Field<string>("AMC_CATEGORY")),
                                AMC_SUB_CAT = Convert.ToString(item.Field<string>("AMC_SUB_CAT"))
                            }).ToList();
                }
                else if (returnCode.Equals("1"))
                {
                    returnCode = "0";
                    message = "No AMC category found.";
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetAMCCategory)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }
            return list;
        }
        public List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryList(List<AMCCategoryRequest> dataList, out string message)
        {
            List<IEnumerable<AMCCategoryResponse>> resultList = new List<IEnumerable<AMCCategoryResponse>>();
            message = string.Empty;

            try
            {
                foreach (var data in dataList)
                {
                    IEnumerable<AMCCategoryResponse> list = new List<AMCCategoryResponse>();

                    try
                    {
                        OracleParameter[] oracleParam = new OracleParameter[]
                        {
                            new OracleParameter("P_USERID", data.userId),
                            new OracleParameter("P_PRODUCT_CATEGORY_NAME", data.productCategoryName),
                            new OracleParameter("P_PRODUCT_CODE", data.productCode),
                            new OracleParameter("P_PURCHASE_DATE", data.purchaseDate.ToString("dd-MM-yyyy"))
                        };

                        var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_CATEGORY_HC", oracleParam);

                        string returnCode = Convert.ToString(datatable.Tables[1]);
                        string responseMessage = Convert.ToString(datatable.Tables[2]);

                        if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                        {
                            list = datatable.Tables[0].AsEnumerable()
                                .Select(item => new AMCCategoryResponse
                                {
                                    AMC_CATEGORY = Convert.ToString(item.Field<string>("AMC_CATEGORY")),
                                    AMC_SUB_CAT = Convert.ToString(item.Field<string>("AMC_SUB_CAT"))
                                })
                                .ToList();
                        }
                        else if (returnCode.Equals("1"))
                        {
                            returnCode = "0";
                            responseMessage = "No AMC category found.";
                        }

                        // Add to main list
                        resultList.Add(list);
                    }
                    catch (Exception exInner)
                    {
                        // Handle per-request exception gracefully
                        resultList.Add(null);
                        message += $"Error for UserId: {data.userId}. ERROR: {exInner.Message}\n";
                        CustomLogging.LogMessage(TracingLevel.INFO,
                            $"{nameof(ServiceManagmentProvider.GetAMCCategory)} Exception Occurred. UserId: {data.userId}. Message: {exInner.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                message += "General error: " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.ERROR,
                    $"{nameof(ServiceManagmentProvider.GetAMCCategory)} General Exception: {ex.Message}");
            }

            return resultList;
        }
        public IEnumerable<AMCTypeNameResponse> GetAMCTypeName(AMCTypeNameRequest data, out string message)
        {
            IEnumerable<AMCTypeNameResponse> list = new List<AMCTypeNameResponse>();
            message = string.Empty;
            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
               {
                    new OracleParameter("P_USERID",data.userId),
                    new OracleParameter("P_AMC_CATEGORY",data.AMC_CATEGORY),
                    new OracleParameter("P_AMC_SUB_CAT",data.AMC_SUB_CAT),
                    new OracleParameter("P_AMCPLAN",data.AMC_Plan)
               };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_TYPE_NAME", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMCTypeNameResponse
                            {
                                AMC_TYPE_CODE = Convert.ToString(item.Field<string>("AMC_TYPE_CODE")),
                                AMC_TYPE_NAME = Convert.ToString(item.Field<string>("AMC_TYPE_NAME"))
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetAMCTypeName)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }
            return list;
        }
        public IEnumerable<AMCCategoryResponse> GetAMCCategoryRenew(AMCCategoryRequest data, out string message)
        {
            IEnumerable<AMCCategoryResponse> list = new List<AMCCategoryResponse>();
            message = string.Empty;
            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
               {
                    new OracleParameter("P_USERID",data.userId),
                    new OracleParameter("P_PRODUCT_CATEGORY_NAME",data.productCategoryName),
                    new OracleParameter("P_PRODUCT_CODE",data.productCode)
               };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_CATEGORY_RENEW", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMCCategoryResponse
                            {
                                AMC_CATEGORY = Convert.ToString(item.Field<string>("AMC_CATEGORY")),
                                AMC_SUB_CAT = Convert.ToString(item.Field<string>("AMC_SUB_CAT"))
                            }).ToList();
                }
                else if (returnCode.Equals("1"))
                {
                    returnCode = "0";
                    message = "No AMC category found.";
                }
            }
            catch (Exception ex)
            {
                list = null;
                message += "Some problem occurred. ERROR : " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(ServiceManagmentProvider.GetAMCCategory)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
            }
            return list;
        }
        public List<IEnumerable<AMCCategoryResponse>> GetAMCCategoryRenewList(List<AMCCategoryRequest> dataList, out string message)
        {
            List<IEnumerable<AMCCategoryResponse>> resultList = new List<IEnumerable<AMCCategoryResponse>>();
            message = string.Empty;

            try
            {
                foreach (var data in dataList)
                {
                    IEnumerable<AMCCategoryResponse> list = new List<AMCCategoryResponse>();

                    try
                    {
                        OracleParameter[] oracleParam = new OracleParameter[]
                        {
                    new OracleParameter("P_USERID", data.userId),
                    new OracleParameter("P_PRODUCT_CATEGORY_NAME", data.productCategoryName),
                    new OracleParameter("P_PRODUCT_CODE", data.productCode)
                        };

                        var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_CATEGORY_RENEW_HC", oracleParam);

                        string returnCode = Convert.ToString(datatable.Tables[1]);
                        string responseMessage = Convert.ToString(datatable.Tables[2]);

                        if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                        {
                            list = datatable.Tables[0].AsEnumerable()
                                .Select(item => new AMCCategoryResponse
                                {
                                    AMC_CATEGORY = Convert.ToString(item.Field<string>("AMC_CATEGORY")),
                                    AMC_SUB_CAT = Convert.ToString(item.Field<string>("AMC_SUB_CAT"))
                                })
                                .ToList();
                        }
                        else if (returnCode.Equals("1"))
                        {
                            returnCode = "0";
                            responseMessage = "No AMC category found.";
                        }

                        // Add result for this request to the main list
                        resultList.Add(list);
                    }
                    catch (Exception exInner)
                    {
                        // Handle errors for this particular request and continue
                        resultList.Add(null);
                        message += $"Error for UserId: {data.userId}. ERROR: {exInner.Message}\n";
                        CustomLogging.LogMessage(TracingLevel.INFO,
                            $"{nameof(ServiceManagmentProvider.GetAMCCategoryRenew)} Exception Occurred. UserId: {data.userId}. Message: {exInner.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                message += "General error: " + ex.Message;
                CustomLogging.LogMessage(TracingLevel.ERROR,
                    $"{nameof(ServiceManagmentProvider.GetAMCCategoryRenew)} General Exception: {ex.Message}");
            }

            return resultList;
        }
    }
}