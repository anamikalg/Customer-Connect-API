using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LG_CustomerModel.MasterManagement;
//using System.Data.OracleClient;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using System.IO;
using LG_CustomerUtility.Utility;
using LG_CustomerModel.ServiceManagementModel;
using LG_CustomerModel.CommonModel;
using Newtonsoft.Json.Linq;

namespace LG_CustomerDataProvider.Implimentation
{
    public class APPMasterProvider : IAPPMasterProvider
    {
        private readonly ODbHelper _IODbHelper;



        public APPMasterProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");

        }

        public IEnumerable<ContactUsMaster> GetAllActiveContactUsDetails(string userId, out string message)
        {
            List<ContactUsMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_CONTACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ContactUsMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                sequence = Convert.ToInt64(item.Field<Int64>("SEQ")),
                                number = Convert.ToString(item.Field<string>("CONTACT_NUMBER")),
                                numberType = Convert.ToString(item.Field<string>("NUMBER_TYPE")),
                                url = Convert.ToString(item.Field<string>("URL")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveContactUsDetails)} Exception Occur UserId : " + userId + " Message :" + ex.Message);


            }

            return list;
        }

        public IEnumerable<FAQMaster> GetAllActiveFAQ(string userId, out string message)
        {
            List<FAQMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",null)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new FAQMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CAT_CODE")),
                                sequence = Convert.ToInt64(item.Field<decimal>("SEQ")),
                                questionHeading = Convert.ToString(item.Field<string>("QUES_HEADING")),
                                answer = Convert.ToString(item.Field<string>("ANSWER")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveFAQ)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<FAQMaster> GetAllActiveFAQByCategory(string userId, string categoryCode, out string message)
        {
            List<FAQMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",categoryCode)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new FAQMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CAT_CODE")),
                                sequence = Convert.ToInt64(item.Field<decimal>("SEQ")),
                                questionHeading = Convert.ToString(item.Field<string>("QUES_HEADING")),
                                answer = Convert.ToString(item.Field<string>("ANSWER")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveFAQByCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<FeedbackMaster> GetAllActiveFeedbackQues(string userId, out string message)
        {
            List<FeedbackMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_FEEDBACK_QUES_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new FeedbackMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                sequence = Convert.ToInt64(item.Field<Int64>("SEQ")),
                                questionHeading = Convert.ToString(item.Field<string>("QUES_HEADING")),
                                feedbackQuesType = Convert.ToString(item.Field<string>("QUES_TYPE")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveFeedbackQues)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }


        public IEnumerable<ServiceTypeMaster> GetAllActiveServiceTypes(string userId, out string message)
        {
            List<ServiceTypeMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_SER_TYPE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ServiceTypeMaster
                            {
                                id = Convert.ToInt32(item.Field<Int64>("ID")),
                                serviceType = Convert.ToString(item.Field<string>("SERVICE_TYPE")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                            }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveServiceTypes)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<SymptomMaster> GetAllActiveSymptoms(string userId, out string message)
        {
            List<SymptomMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",null),
                   new OracleParameter("V_PROD_CAT_NAME",null)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_SYMPTOMS_TYPE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new SymptomMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                symptom = Convert.ToString(item.Field<string>("SYMPTOM")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CATEGORY")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_ID")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                            }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveSymptoms)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<SymptomMaster> GetAllActiveSymptomsByProduct(string categoryCode, string categoryName, string userId, out string message)
        {

            List<SymptomMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",categoryCode),
                   new OracleParameter("V_PROD_CAT_NAME",categoryName)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_SYMPTOMS_TYPE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new SymptomMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                symptom = Convert.ToString(item.Field<string>("SYMPTOM")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CATEGORY")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_ID")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                            }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveSymptomsByProduct)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<TroubleshootMaster> GetAllActiveTroubleshoot(string userId, out string message)
        {
            List<TroubleshootMaster> list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",null)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_TROUBLESHOOT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new TroubleshootMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CAT_CODE")),
                                heading = Convert.ToString(item.Field<string>("HEADING")),
                                description = Convert.ToString(item.Field<string>("DESCRIPTION")),
                                contentType = Convert.ToString(item.Field<string>("CONTENT_TYPE")),
                                linkUrl = Convert.ToString(item.Field<string>("LINK_URL")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveTroubleshoot)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<TroubleshootMaster> GetAllActiveTroubleshootByCategory(string userId, string categoryCode, out string message)
        {
            List<TroubleshootMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PROD_CAT_CODE",categoryCode)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_ACTIVE_TROUBLESHOOT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new TroubleshootMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_CAT")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CAT_CODE")),
                                heading = Convert.ToString(item.Field<string>("HEADING")),
                                description = Convert.ToString(item.Field<string>("DESCRIPTION")),
                                contentType = Convert.ToString(item.Field<string>("CONTENT_TYPE")),
                                linkUrl = Convert.ToString(item.Field<string>("LINK_URL")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveTroubleshootByCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<WarrantyExtensionMaster> GetAllActiveWarrantyExtensions(string userId, out string message)
        {
            List<WarrantyExtensionMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_WARR_EXT_TYPE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new WarrantyExtensionMaster
                            {
                                id = Convert.ToInt32(item.Field<string>("ID")),
                                WarrantyExtension = Convert.ToString(item.Field<string>("WARRANTY_EXT")),
                                amcType = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                            }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveWarrantyExtensions)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<WarrantyStatusMaster> GetAllActiveWarrantyStatus(string userId, out string message)
        {
            List<WarrantyStatusMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_WARR_STAT_TYPE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new WarrantyStatusMaster
                            {
                                id = Convert.ToInt32(item.Field<Int64>("ID")),
                                warrantyStatus = Convert.ToString(item.Field<string>("WARRANTY_STATUS")),
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                            }).ToList();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllActiveWarrantyStatus)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<CityMaster> GetAllCitiesByState(string userId, string stateCode, out string message)
        {
            List<CityMaster> list = new List<CityMaster>();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_STATE_CODE",stateCode)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_CITIES_BY_STATE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new CityMaster
                            {
                                stateCode = Convert.ToString(item.Field<string>("STATE_CODE")),
                                stateName = Convert.ToString(item.Field<string>("STATE_NAME")),
                                cityName = Convert.ToString(item.Field<string>("CITY_NAME"))


                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllCitiesByState)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<LocationMaster> GetAllLocationsByCity(string userId, string cityName, string stateCode, out string message)
        {
            List<LocationMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_STATE_CODE",stateCode),
                   new OracleParameter("V_CITY_NAME",cityName)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_LOC_BY_CITY_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new LocationMaster
                            {
                                stateCode = Convert.ToString(item.Field<string>("STATE_CODE")),
                                stateName = Convert.ToString(item.Field<string>("STATE_NAME")),
                                cityName = Convert.ToString(item.Field<string>("CITY_NAME")),
                                region = Convert.ToString(item.Field<string>("REGION")),
                                regionCode = Convert.ToString(item.Field<string>("REGION_CODE"))

                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllLocationsByCity)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<ModelMaster> GetAllModelsByCategory(string userId, string categoryCode, out string message)
        {
            List<ModelMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PRODUCT_CODE_MD",categoryCode)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_MODEL_BY_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode == "1")
                {
                    list = datatable.Tables[0].AsEnumerable()
                        .Select(item => new ModelMaster
                        {
                            id = item.Field<object>("ID") != DBNull.Value ? Convert.ToInt64(item["ID"]) : 0,
                            modelCode = item.Field<string>("MODEL_CODE") ?? string.Empty,
                            modelName = item.Field<string>("MODEL_DESC") ?? string.Empty,
                            productCategoryCode = item.Field<string>("PRODUCT_CODE") ?? string.Empty,
                            statusCode = item.Field<string>("STATUS_CODE") ?? string.Empty,
                        })
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllModelsByCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<SubCategoryMaster> GetAllSubCatByCategory(string userId, string categoryCode, string categoryName, out string message)
        {
            List<SubCategoryMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PRODUCT_CODE",categoryCode.Trim()),
                   new OracleParameter("V_PRODUCT_NAME",categoryName.Trim())
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_SUB_CAT_BY_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new SubCategoryMaster
                            {
                                subCategoryName = Convert.ToString(item.Field<string>("PRODUCT_SUB_CAT")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_NAME")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CODE"))

                            }).ToList();

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllSubCatByCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<LocationPincodeMaster> GetAllPincodesByLocation(string userId, string regionCode, string cityName, string stateCode, out string message)
        {

            List<LocationPincodeMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_STATE_CODE",stateCode),
                   new OracleParameter("V_CITY_NAME",cityName),
                   new OracleParameter("V_REGION_CODE",regionCode)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_PINCODE_BY_LOC_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new LocationPincodeMaster
                            {
                                stateCode = Convert.ToString(item.Field<string>("STATE_CODE")),
                                stateName = Convert.ToString(item.Field<string>("STATE_NAME")),
                                cityName = Convert.ToString(item.Field<string>("CITY_NAME")),
                                address1 = Convert.ToString(item.Field<string>("ADDRESS_LOCAL2_INFO")),
                                address2 = Convert.ToString(item.Field<string>("ADDRESS_LOCAL3_INFO")),
                                pinCode = Convert.ToString(item.Field<string>("PIN_CODE")),
                                postalCode = Convert.ToString(item.Field<string>("POSTAL_CODE")),
                                regionCode = Convert.ToString(item.Field<string>("REGION_CODE"))
                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllPincodesByLocation)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<ProductCategoryMaster> GetAllProductCategories(string categoryFor, string userId, out string message)
        {
            List<ProductCategoryMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_CAT_FOR",String.IsNullOrEmpty(categoryFor)?"ALL":categoryFor)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_PROD_CAT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ProductCategoryMaster
                            {
                                id = Convert.ToInt64(item.Field<Int64>("ID")),
                                producgCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("PRODUCT_DESC")),
                                productCategoryCodeMd = Convert.ToString(item.Field<string>("PRODUCT_CODE_MD"))

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllProductCategories)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<StateMaster> GetAllStates(string userId, out string message)
        {
            List<StateMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_PKG.LGCA_GET_ALL_STATES_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new StateMaster
                            {
                                stateCode = Convert.ToString(item.Field<string>("STATE_CODE")),
                                stateName = Convert.ToString(item.Field<string>("STATE_NAME"))

                            }).ToList();
                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAllStates)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public String GetStaticCommonData(out string message)
        {
            String list = null;
            message = string.Empty;

            try
            {
                message = "Data not found";

                using (StreamReader r = new StreamReader(System.Web.Hosting.HostingEnvironment.MapPath("~/Common/CommonStatic.json")))
                {
                    list = r.ReadToEnd();

                    message = "Data found";

                }

                if (!string.IsNullOrEmpty(list))
                {
                    JObject jsonObj = JObject.Parse(list);

                    // Optional: Add this field to your JSON if it doesn't exist yet
                    var lastUpdatedStr = (string)jsonObj["CommonStaticData"]?["LastUpdated"];

                    DateTime lastUpdated;
                    int flag = 0;

                    if (DateTime.TryParse(lastUpdatedStr, out lastUpdated))
                    {
                        // Compare with current date
                        if (lastUpdated < DateTime.Now.AddMonths(-2))
                        {
                            flag = 1;
                        }
                    }

                    // Add flag field
                    jsonObj["CommonStaticData"]["flag"] = flag;

                    list = jsonObj.ToString();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetStaticCommonData)} Exception Occur Message :" + ex.Message);
            }

            return list;

        }
        public IEnumerable<BestCarePlan> GetBestCarePlan(string userId, out string message)
        {
            List<BestCarePlan> list = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_EXTENDED_WNT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new BestCarePlan
                            {
                                PlanType = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                PlanName = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                PlanCount = Convert.ToInt32(item.Field<decimal>("PRODUCT_COUNT")),
                                userId = userId
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetBestCarePlan)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public IEnumerable<BestCarePlanNew> GetBestCarePlanNew(string userId, out string message)
        {
            List<BestCarePlanNew> list = null;
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            string prodManual = System.Configuration.ConfigurationManager.AppSettings["ProdUserManualUrl"].ToString();
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("P_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_WNT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new BestCarePlanNew
                            {
                                productModel = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                serialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                                aMCAvailable = Convert.ToString(item.Field<string>("AMC_AVAILABLE")),
                                aMCExpiryDays = Convert.ToInt32(item.Field<decimal>("AMC_EXPIRY_DAYS")),
                                serviceAvailed = Convert.ToInt32(item.Field<decimal>("Service_Availed")),
                                productCategoryCode = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_CODE")),
                                productCategoryName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                                productIconLink = baseUrl + Convert.ToString(item.Field<string>("PROD_CAT_ICON_LINK")),
                                PRODUCT_CODE_MD = Convert.ToString(item.Field<string>("PRODUCT_CODE_MD")),
                                productUserManualUrl = prodManual + Convert.ToString(item.Field<string>("MODEL_CODE")),
                                purchaseDate = (Convert.ToString(item.Field<DateTime?>("PURCHASE_DATE")) != null ? Convert.ToDateTime(item.Field<DateTime?>("PURCHASE_DATE")) : default(DateTime)),
                                amcStatus = Convert.ToString(item.Field<string>("AMC_STATUS_CODE")),
                                status = Convert.ToString(item.Field<string>("AMC_STATUS")),
                                amcRefNo = Convert.ToString(item.Field<string>("AMC_RECEIPT_NO")),
                                amcType = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                amcDesc = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                amcStartDate = item.Field<DateTime?>("AMCSTARTDATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMCSTARTDATE")),//Convert.ToDateTime(item.Field<DateTime?>("AMC_START_DATE")),
                                amcEndDate = item.Field<DateTime?>("AMCENDDATE") == null ? (DateTime?)null : Convert.ToDateTime(item.Field<DateTime?>("AMCENDDATE")), //Convert.ToDateTime(item.Field<DateTime?>("AMC_END_DATE")),
                                amcInvoiceNo = Convert.ToString(item.Field<string>("INVOICE_NO")),
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                userId = Convert.ToString(item.Field<decimal>("USER_ENTITY"))
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetBestCarePlanNew)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public IEnumerable<MyProducts> GetBestCarePlanProduct(string userId, string amcType, out string message)
        {
            List<MyProducts> list = null;
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            string prodManual = System.Configuration.ConfigurationManager.AppSettings["ProdUserManualUrl"].ToString();
            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["InvImageAccessPath"].ToString() + "/";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_AMC_TYPE",amcType)
                };
                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_EXT_WNT_PROD_PROC", oracleParam);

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
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetBestCarePlanProduct)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public AMCProductDetails GetAMCProductDetails(string userId, AMCProductDetailRequest objAmcProduct, out string message)
        {
            AMCProductDetails data = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
              { new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_MODEL_CODE",objAmcProduct.Model),
                    new OracleParameter("P_SERIAL_NO",objAmcProduct.SerialNo)
              };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_PROD_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    var item = datatable.Tables[0].Rows[0];
                    data = new AMCProductDetails()
                    {
                        ProductName = Convert.ToString(item.Field<string>("SERVICE_PRODUCT_NAME")),
                        Model = Convert.ToString(item.Field<string>("MODEL_CODE")),
                        SerialNo = Convert.ToString(item.Field<string>("SERIAL_NO")),
                        PurchaseDate = item.Field<DateTime?>("DATEOFPURCHASE"),
                        AMCStartDate = item.Field<DateTime?>("AMCSTARTDATE"),
                        AMCEndDate = item.Field<DateTime?>("AMCENDDATE"),
                        AMCTypeCode = Convert.ToString(item.Field<string>("AMC_TYPE_CODE")),
                        AMCTypeName = Convert.ToString(item.Field<string>("AMC_TYPE_NAME")),
                        userId = userId
                    };
                }
            }
            catch (Exception ex)
            {
                data = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAMCProductDetails)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return data;
        }
        public IEnumerable<ReportData> GetReportData(string userId, out string message)
        {
            List<ReportData> list = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                  { new OracleParameter("V_USERID",userId)
                       };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_RPT_HD_CNT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ReportData
                            {
                                HeaderId = Convert.ToInt64(item.Field<decimal>("SNo")),
                                HeaderName = Convert.ToString(item.Field<string>("TYPE")),
                                HeaderCount = Convert.ToInt32(item.Field<decimal>("TOTAL_COUNT")),
                                userId = userId
                            }).ToList();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetReportData)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public IEnumerable<ReportData> GetReportDataNew(string userId, out string message)
        {
            List<ReportData> list = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                  { new OracleParameter("V_USERID",userId)
                       };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_CNT_RPT_HEADER_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            where Convert.ToInt32(item.Field<decimal>("SNo")) <= 7
                            select new ReportData
                            {
                                HeaderId = Convert.ToInt64(item.Field<decimal>("SNo")),
                                HeaderName = Convert.ToString(item.Field<string>("TYPE")),
                                HeaderCount = Convert.ToInt32(item.Field<decimal>("TOTAL_COUNT")),
                                userId = userId
                            }).ToList();
                }

                //if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                //{
                //    list = (from item in datatable.Tables[0].AsEnumerable()
                //            select new ReportData
                //            {
                //                HeaderId = Convert.ToInt64(item.Field<decimal>("SNo")),
                //                HeaderName = Convert.ToString(item.Field<string>("TYPE")),
                //                HeaderCount = Convert.ToInt32(item.Field<decimal>("TOTAL_COUNT")),
                //                userId = userId
                //            }).ToList();
                //}

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetReportDataNew)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public TrandingandRecentData GetTrandingandRecentModules(string userId, out string message)
        {
            TrandingandRecentData data = null;
            List<Module> trandingModules = null;
            List<Module> recentModules = null;
            message = string.Empty;
            try
            {
                trandingModules.Add(new Module
                {
                    id = 1,
                    name = "Extended Warranty"
                });
                trandingModules.Add(new Module
                {
                    id = 2,
                    name = "Track Service"
                });
                trandingModules.Add(new Module
                {
                    id = 3,
                    name = "Location"
                });
                trandingModules.Add(new Module
                {
                    id = 4,
                    name = "Accessories"
                });

                recentModules.Add(new Module
                {
                    id = 5,
                    name = "Settings"
                });

                data.TrandingModules = trandingModules;
                data.RecentModules = recentModules;
            }
            catch (Exception ex)
            {
                data = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetTrandingandRecentModules)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return data;
        }
        public SearchData GetSearchData(string userId, out string message)
        {
            SearchData data = null;
            List<Module> modules = null;
            message = string.Empty;
            try
            {
                modules.Add(new Module
                {
                    id = 1,
                    name = "Settings"
                });
            }
            catch (Exception ex)
            {
                data = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetSearchData)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return data;
        }
        public AMCRenewalDiscount GetAMCRenewalDiscount(string userId, out string message)
        {
            AMCRenewalDiscount data = null;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                  { new OracleParameter("V_USERID",userId)
                       };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_GET_AMC_RNW_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    var item = datatable.Tables[0].Rows[0];
                    data = new AMCRenewalDiscount()
                    {
                        ID = Convert.ToInt64(item.Field<decimal>("AMC_RENEWAL_DISCOUNT_ID")),
                        RENEWAL_DISCOUNT = Convert.ToString(item.Field<string>("RENEWAL_DISCOUNT"))
                    };
                }
            }
            catch (Exception ex)
            {
                data = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAMCRenewalDiscount)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return data;
        }
        public int SubmitScheduleMaintenanceServiceRequest(ScheduleMaintenanceServiceRequest data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
               { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId),
                    new OracleParameter("V_SCHEDULE_DATE_TIME",data.scheduleDateTime!= null ? data.scheduleDateTime?.ToString("MM/dd/yyyy HH:mm:ss"):null),//MM/DD/YYYY HH24:MI:SS
                     new OracleParameter("V_SYMPTOM",data.symptomName)
               };



                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_SBT_AMC_MNT_SRV_SCH_PROC", oracleParam);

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
        public int CheckScheduleMaintenanceServiceRequest(CheckScheduleMaintenanceServiceRequest data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_REFF_ID",data.myProductReffId)

                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_SERVICE_PKG.LGCA_CHECK_SMSR_REQUEST_PROC", oracleParam);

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
        public IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAMCPlanPriceDiscount(string userId, string AmcPlan, out string message)
        {
            List<AMC_PLAN_PRICE_DISCOUNT> list = new List<AMC_PLAN_PRICE_DISCOUNT>();
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                 {
                     new OracleParameter("P_USERID",userId),
                     new OracleParameter("P_AMCPLAN",AmcPlan)
                    };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMC_PLAN_PRICE_DISCOUNT
                            {
                                PRODUCT_CODE = string.Empty,
                                AMC_TYPE = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                AMC_TYPE_DESC = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                AMC_PRICE_COMPARISON_TEXT = string.Empty
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(APPMasterProvider.GetAMCPlanPriceDiscount)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }
            return list;
        }
        public IEnumerable<FeedbackExperience> GetFeedbackExperiences(string userId, out string message)
        {
            List<FeedbackExperience> list = new List<FeedbackExperience>();
            message = "Feedback experience list";
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[] {
                    new OracleParameter("P_USERID",userId)
                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_GET_FEED_EXP", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0] != null && datatable.Tables[0].Rows.Count > 0)
                {
                    int totalProductPurchased = Convert.ToInt32(datatable.Tables[0].Rows[0]["TotalProductPurchased"]);
                    int totalServicesAvailed = Convert.ToInt32(datatable.Tables[0].Rows[0]["TotalServicesAvailed"]);
                    int totalAMCPurchased = Convert.ToInt32(datatable.Tables[0].Rows[0]["TotalAMCPurchased"]);

                    if (totalProductPurchased > 0)
                        list.Add(new FeedbackExperience
                        {
                            Experience = "Purchase"
                        });

                    if (totalServicesAvailed > 0)
                        list.Add(new FeedbackExperience
                        {
                            Experience = "Service"
                        });

                    if (totalAMCPurchased > 0)
                        list.Add(new FeedbackExperience
                        {
                            Experience = "My LG best Care"
                        });
                }
            }
            catch (Exception ex)
            {
                message = "Some problem occurred.";
            }
            return list;
        }
    }
}
