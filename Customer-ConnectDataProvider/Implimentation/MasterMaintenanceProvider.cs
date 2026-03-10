using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.Feedback;
using LG_CustomerModel.MasterManagement;
using LG_CustomerModel.ServiceManagementModel;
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
    public class MasterMaintenanceProvider : IMasterMaintenanceProvider
    {
        private readonly ODbHelper _IODbHelper;

        public MasterMaintenanceProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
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

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_STATES_PROC", oracleParam);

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
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllStates)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public IEnumerable<CityMaster> GetAllCities(string userId, out string message)
        {
            List<CityMaster> list = new List<CityMaster>();
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                   
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_CITIES_PROC", oracleParam);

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
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllCities)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public IEnumerable<LocationPincodeMaster> GetAllLocation(string userId, out string message)
        {
            List<LocationPincodeMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_LOC_PROC", oracleParam);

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
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllLocation)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public IEnumerable<ProductCategoryMaster> GetAllProductCategories(string userId, out string message)
        {
            List<ProductCategoryMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_PROD_CAT_PROC", oracleParam);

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
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllProductCategories)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public IEnumerable<ModelMaster> GetAllModels(string userId, out string message)
        {
            List<ModelMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                  
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_MODEL_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ModelMaster
                            {
                                //id = Convert.ToInt64(item.Field<Int64>("ID")),
                                modelCode = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                modelName = Convert.ToString(item.Field<string>("MODEL_DESC")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                statusCode = Convert.ToString(item.Field<string>("STATUS_CODE")),
                            }).ToList();

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllModels)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<ModelMaster> GetAllModelByCategory(string productMdCode,  string userId, out string message)
        {
            List<ModelMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PRODUCT_CODE_MD",productMdCode.Trim())
                   

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_MODEL_BY_CAT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new ModelMaster
                            {
                                //id = Convert.ToInt64(item.Field<Int64>("ID")),
                                modelCode = Convert.ToString(item.Field<string>("MODEL_CODE")),
                                modelName = Convert.ToString(item.Field<string>("MODEL_DESC")),
                                productCategoryCode = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                statusCode = Convert.ToString(item.Field<string>("STATUS_CODE")),
                            }).ToList();

                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllModelByCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }

        public IEnumerable<SubCategoryMaster> GetAllSubCategory(string productCode, string productName, string userId, out string message)
        {
            List<SubCategoryMaster> list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_PRODUCT_CODE",productCode.Trim()),
                   new OracleParameter("V_PRODUCT_NAME",productName.Trim())
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_SUB_CAT_BY_PROD_PROC", oracleParam);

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
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllSubCategory)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }


        public IEnumerable<SymptomMaster> GetAllSymptoms(string userId, out string message)
        {
            List<SymptomMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 symtomId = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                     new OracleParameter("V_SYMPTOM_ID",symtomId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_SYMPTOM_PROC", oracleParam);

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
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))
                            }).ToList();

                 


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllSymptoms)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public SymptomMaster GetAllSymptomsById(Int64 symptomId, string userId, out string message)
        {
            SymptomMaster list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                     new OracleParameter("V_SYMPTOM_ID",symptomId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_SYMPTOM_PROC", oracleParam);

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
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).FirstOrDefault();


                }



            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllSymptomsById)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public bool ActiveInactiveSymptom(Int64 symptomId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_SYMPTOM_ID",symptomId)

                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_SYMPTOM_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.ActiveInactiveSymptom)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteSymptom(Int64 symptomId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_SYMPTOM_ID",symptomId)

                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DELETE_SYMPTOM_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.DeleteSymptom)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return Convert.ToBoolean(isValid);
        }
        public bool UpdateSymptom(SymptomMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_SYMPTOM_ID",data.id),
                    new OracleParameter("V_PRODUCT_ID",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_SYMPTOM",data.symptom),
                    new OracleParameter("V_STATUS",data.isActive? "ACTIVE":"INACTIVE"),
                    new OracleParameter("V_DELETE",data.isDeleted? "Y":"N"),

                };
                
                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_SYMPTOM_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.UpdateSymptom)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.UpdateSymptom)} Request Json : " + JSON.SerializeObject(data));
            }

            return Convert.ToBoolean(isValid);
        }
        public bool CreateSymptom(SymptomMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_ID",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_SYMPTOM",data.symptom)
                };

              

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CREATE_SYMPTOM_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some problem occurred.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.CreateSymptom)} Exception Occur UserId : " + data.userId + " Message :" + ex.Message);

                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.CreateSymptom)} Request Json : " + JSON.SerializeObject(data) );
            }

            return Convert.ToBoolean(isValid);
        }


        public IEnumerable<TroubleshootMaster> GetAllTroubleshoots(string userId, out string message)
        {
            List<TroubleshootMaster> list = null;
            message = string.Empty;


            try
            {
                Int64 troubleshootId = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TROUBLESHOOT_ID",troubleshootId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_TROUB_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllTroubleshoots)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public TroubleshootMaster GetAllTroubleshootById(Int64 troubleshootId, string userId, out string message)
        {
            TroubleshootMaster list = null;
            message = string.Empty;


            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TROUBLESHOOT_ID",troubleshootId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_TROUB_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).FirstOrDefault();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
                CustomLogging.LogMessage(TracingLevel.INFO, $"{nameof(MasterMaintenanceProvider.GetAllTroubleshootById)} Exception Occur UserId : " + userId + " Message :" + ex.Message);
            }

            return list;
        }
        public bool ActiveInactiveTroubleshoot(Int64 troubleshootId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TROUBLESHOOT_ID",troubleshootId)

                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_TROUB_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteTroubleshoot(Int64 troubleshootId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TROUBLESHOOT_ID",troubleshootId)

                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DELETE_TROUB_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool UpdateTroubleshoot(TroubleshootMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_TROUBLESHOOT_ID",data.id),
                    new OracleParameter("V_PRODUCT_CAT_CODE",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_CONTENT_TYPE",data.contentType),
                    new OracleParameter("V_HEADING",data.heading),
                    new OracleParameter("V_DESCRIPTION",data.description),
                    new OracleParameter("V_LINK_URL",data.linkUrl),
                    new OracleParameter("V_STATUS",data.isActive? "ACTIVE":"INACTIVE"),
                    new OracleParameter("V_DELETE",data.isDeleted? "Y":"N"),

                };

               

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_TROUB_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool CreateTroubleshoot(TroubleshootMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_CAT_CODE",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_CONTENT_TYPE",data.contentType),
                    new OracleParameter("V_HEADING",data.heading),
                    new OracleParameter("V_DESCRIPTION",data.description),
                    new OracleParameter("V_LINK_URL",data.linkUrl)

                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CREATE_TROUB_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }


        public IEnumerable<FAQMaster> GetAllFAQs(string userId, out string message)
        {
            List<FAQMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_FAQ_ID",id)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_FAQ_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).ToList();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public FAQMaster GetAllFAQById(Int64 faqId, string userId, out string message)
        {
            FAQMaster list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_FAQ_ID",faqId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_FAQ_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).FirstOrDefault();
                }





            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public bool ActiveInactiveFAQ(Int64 faqId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_FAQ_ID",faqId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteFAQ(Int64 faqId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_FAQ_ID",faqId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DELETE_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool UpdateFAQ(FAQMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_FAQ_ID",data.id),
                    new OracleParameter("V_PRODUCT_CAT_CODE",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_QUES_HEADING",data.questionHeading),
                    new OracleParameter("V_ANSWER",data.answer),
                    new OracleParameter("V_STATUS",data.isActive? "ACTIVE":"INACTIVE"),
                    new OracleParameter("V_DELETE",data.isDeleted? "Y":"N")
                };

                
                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool CreateFAQ(FAQMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_PRODUCT_CAT_CODE",data.productCategoryCode),
                    new OracleParameter("V_PRODUCT_CATEGORY",data.productCategoryName),
                    new OracleParameter("V_QUES_HEADING",data.questionHeading),
                    new OracleParameter("V_ANSWER",data.answer)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CREATE_FAQ_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<FeedbackMaster> GetAllFeedbacks(string userId, out string message)
        {
            List<FeedbackMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_FEEDBACK_ID",id)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_FEEDBACK_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).ToList();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public FeedbackMaster GetAllFeedbackById(Int64 feedbackId, string userId, out string message)
        {
            FeedbackMaster list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_FEEDBACK_ID",feedbackId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_FEEDBACK_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field <string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))

                            }).FirstOrDefault();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public bool ActiveInactiveFeedback(Int64 feedbackId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_FEEDBACK_ID",feedbackId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_FEEDBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteFeedback(Int64 feedbackId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_FEEDBACK_ID",feedbackId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DELETE_FEEDBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool UpdateFeedback(FeedbackMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_FEEDBACK_ID",data.id),
                     new OracleParameter("V_QUES_HEADING",data.questionHeading),
                      new OracleParameter("V_QUES_TYPE",data.feedbackQuesType),
                       new OracleParameter("V_STATUS",data.isActive? "ACTIVE":"INACTIVE"),
                    new OracleParameter("V_DELETE",data.isDeleted? "Y":"N"),
                    new OracleParameter("V_SEQ",data.sequence)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_FEEDBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool CreateFeedback(FeedbackMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_QUES_HEADING",data.questionHeading),
                      new OracleParameter("V_QUES_TYPE",data.feedbackQuesType)
                  
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CREATE_FEEDBACK_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<ContactUsMaster> GetAllContactUs(string userId, out string message)
        {
            List<ContactUsMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                       new OracleParameter("V_CONTACT_ID",id)
                     
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_CONTACT_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                phoneTag  = Convert.ToString(item.Field<string>("PHONE_TAG")),
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))


                            }).ToList();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public ContactUsMaster GetContactUsById(Int64 contactId, string userId, out string message)
        {
            ContactUsMaster list = null;
            message = string.Empty;

            try
            {
                
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                       new OracleParameter("V_CONTACT_ID",contactId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_CONTACT_PROC", oracleParam);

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
                                isActive = Convert.ToString(item.Field<string>("STATUS")) == "ACTIVE" ? true : false,
                                phoneTag = Convert.ToString(item.Field<string>("PHONE_TAG")),
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATE_DATE"))


                            }).FirstOrDefault();
                }




            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }

        public bool UpdateContact(ContactUsMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_CONTACT_ID",data.id),
                     new OracleParameter("V_CONTACT_NUMBER",data.number),
                      new OracleParameter("V_NUMBER_TYPE",data.numberType),
                       new OracleParameter("V_URL",data.url),
                    new OracleParameter("V_PHONE_TAG",data.phoneTag)
                };

               
                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_CONTACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<NotificationTemplateMaster> GetAllNotificationTemplates(string userId, out string message)
        {
            IEnumerable<NotificationTemplateMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_TEMPLATE_ID",id)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_NOTI_TEMPLATE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new NotificationTemplateMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                templateName = Convert.ToString(item.Field<string>("TEMPLATE_NAME")),
                                templateDesc = Convert.ToString(item.Field<string>("TEMPLATE_VAL")),
                                templateTag = Convert.ToString(item.Field<string>("TEMPLATE_TAG")),
                                isActive = Convert.ToString(item.Field<string>("IS_ACTIVE")) == "Y" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATED_DATE"))

                            }).ToList();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }

        public NotificationTemplateMaster GetNotificationTemplateById(Int64 templateId, string userId, out string message)
        {
            NotificationTemplateMaster list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_TEMPLATE_ID",templateId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_NOTI_TEMPLATE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new NotificationTemplateMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                templateName = Convert.ToString(item.Field<string>("TEMPLATE_NAME")),
                                templateDesc = Convert.ToString(item.Field<string>("TEMPLATE_VAL")),
                                templateTag = Convert.ToString(item.Field<string>("TEMPLATE_TAG")),
                                isActive = Convert.ToString(item.Field<string>("IS_ACTIVE")) == "Y" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATED_DATE"))

                            }).FirstOrDefault();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }

        public bool ActiveInactiveNotificationTemplate(Int64 templateId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TEMPLATE_ID",templateId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_NOTI_TEM_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public bool UpdateNotificationTemplate(NotificationTemplateMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_TEMPLATE_ID",data.id),
                    new OracleParameter("V_TEMPLATE_NAME",data.templateName),
                     new OracleParameter("V_TEMPLATE_DESC",data.templateDesc)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_NOTI_TEMPLATE_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }


        public IEnumerable<LoyaltyPointActivityMaster> GetAllLoyaltyActivities(string userId, out string message)
        {
            IEnumerable<LoyaltyPointActivityMaster> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_ACTIVITY_ID",id)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_LOY_ACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new LoyaltyPointActivityMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                activityName = Convert.ToString(item.Field<string>("ACTIVITY_NAME")),
                                activityDesc = Convert.ToString(item.Field<string>("ACTIVITY_DESC")),
                                activityTag= Convert.ToString(item.Field<string>("ACTIVITY_TAG")),
                                points = Convert.ToInt64(item.Field<decimal>("POINTS")),
                                isActive = Convert.ToString(item.Field<string>("IS_ACTIVE")) == "Y" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATED_DATE"))

                            }).ToList();
                    
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public LoyaltyPointActivityMaster GetLoyaltyActivityById(Int64 activityId, string userId, out string message)
        {
            LoyaltyPointActivityMaster list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                   new OracleParameter("V_ACTIVITY_ID",activityId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_LOY_ACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new LoyaltyPointActivityMaster
                            {
                                id = Convert.ToInt64(item.Field<decimal>("ID")),
                                activityName = Convert.ToString(item.Field<string>("ACTIVITY_NAME")),
                                activityDesc = Convert.ToString(item.Field<string>("ACTIVITY_DESC")),
                                activityTag = Convert.ToString(item.Field<string>("ACTIVITY_TAG")),
                                points = Convert.ToInt64(item.Field<decimal>("POINTS")),
                                isActive = Convert.ToString(item.Field<string>("IS_ACTIVE")) == "Y" ? true : false,
                                isDeleted = Convert.ToString(item.Field<string>("IS_DELETED")) == "Y" ? true : false,
                                createdBy = Convert.ToString(item.Field<string>("CREATED_BY")),
                                creationDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE")),
                                lastUpdatedBy = Convert.ToString(item.Field<string>("LAST_UPDATED_BY")),
                                lastUpdatedDate = Convert.ToDateTime(item.Field<DateTime>("LAST_UPDATED_DATE"))


                            }).FirstOrDefault();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public bool ActiveInactiveLoyaltyActivity(Int64 activityId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_TEMPLATE_ID",activityId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_ACT_INACT_LOY_ACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool UpdateLoyaltyActivities(LoyaltyPointActivityMaster data, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_ACTIVITY_ID",data.id),
                    new OracleParameter("V_ACTIVITY_NAME",data.activityName),
                     new OracleParameter("V_ACTIVITY_DESC",data.activityDesc),
                    new OracleParameter("V_POINTS",data.points)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPDATE_LOY_ACT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<AMC_PLAN_PRICE_DISCOUNT> GetAllAMCPlanPriceDiscount(string userId, out string message)
        {
            IEnumerable<AMC_PLAN_PRICE_DISCOUNT> list = null;
            message=string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",id)
                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            orderby Convert.ToInt64(item.Field<decimal>("ID")) // Sorting by ID
                            select new AMC_PLAN_PRICE_DISCOUNT
                            {
                                ID = Convert.ToInt64(item.Field<decimal>("ID")),
                                AMC_TYPE = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                AMC_TYPE_DESC = Convert.ToString(item.Field<string>("AMC_TYPe_DESC")),
                                AMC_PRICE_COMPARISON_TEXT = Convert.ToString(item.Field<string>("AMC_PRICE_COMPARISON_TEXT")),
                                PRODUCT_CODE = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                IsActive = true,
                                IsDeleted = false
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public AMC_PLAN_PRICE_DISCOUNT GetAllAMCPlanPriceDiscountById(Int64 amcPlanPriceDiscountId, string userId, out string message)
        {
            AMC_PLAN_PRICE_DISCOUNT list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   {
                       new OracleParameter("P_USERID",userId),
                       new OracleParameter("P_ID",amcPlanPriceDiscountId)
                    };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMC_PLAN_PRICE_DISCOUNT
                            {
                                ID = Convert.ToInt64(item.Field<decimal>("ID")),
                                AMC_TYPE = Convert.ToString(item.Field<string>("AMC_TYPE")),
                                AMC_TYPE_DESC = Convert.ToString(item.Field<string>("AMC_TYPE_DESC")),
                                AMC_PRICE_COMPARISON_TEXT = Convert.ToString(item.Field<string>("AMC_PRICE_COMPARISON_TEXT")),
                                PRODUCT_CODE = Convert.ToString(item.Field<string>("PRODUCT_CODE")),
                                IsActive = true,
                                IsDeleted = false
                            }).FirstOrDefault();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public bool CreateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_AMC_TYPE",data.AMC_TYPE),
                    new OracleParameter("P_AMC_TYPE_DESC",data.AMC_TYPE_DESC),
                     new OracleParameter("P_AMC_PRICE_COMPARISON_TEXT",data.AMC_PRICE_COMPARISON_TEXT),
                    new OracleParameter("P_PRODUCT_CODE",data.PRODUCT_CODE)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CRT_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }
            return Convert.ToBoolean(isValid);
        }
        public bool UpdateAMCPlanPriceDiscount(AMC_PLAN_PRICE_DISCOUNT data, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",data.ID),
                    new OracleParameter("P_AMC_TYPE",data.AMC_TYPE),
                    new OracleParameter("P_AMC_TYPE_DESC",data.AMC_TYPE_DESC),
                    new OracleParameter("P_AMC_PRICE_COMPARISON_TEXT",data.AMC_PRICE_COMPARISON_TEXT),
                    new OracleParameter("P_PRODUCT_CODE",data.PRODUCT_CODE)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPD_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteAMCPlanPriceDiscount(Int64 amcPlanPriceDiscountId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { 
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",amcPlanPriceDiscountId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DEL_AMC_PLN_PRC_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }

        public IEnumerable<AMCRenewalDiscount> GetAllAMCRenewalDiscount(string userId, out string message)
        {
            IEnumerable<AMCRenewalDiscount> list = null;
            message = string.Empty;

            try
            {
                Int64 id = 0;
                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",id)
                };

                var returnCode = string.Empty;
                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_AMC_REN_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);

                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMCRenewalDiscount
                            {
                                ID = Convert.ToInt64(item.Field<decimal>("AMC_RENEWAL_DISCOUNT_ID")),
                                RENEWAL_DISCOUNT = Convert.ToString(item.Field<string>("RENEWAL_DISCOUNT")),
                                IsActive = true,
                                IsDeleted = false
                            }).ToList();
                }
            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public AMCRenewalDiscount GetAllAMCRenewalDiscountById(Int64 amcRenewalDiscountId, string userId, out string message)
        {
            AMCRenewalDiscount list = null;
            message = string.Empty;

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   {
                       new OracleParameter("P_USERID",userId),
                       new OracleParameter("P_ID",amcRenewalDiscountId)
                    };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_GET_ALL_AMC_REN_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new AMCRenewalDiscount
                            {
                                ID = Convert.ToInt64(item.Field<decimal>("AMC_RENEWAL_DISCOUNT_ID")),
                                RENEWAL_DISCOUNT = Convert.ToString(item.Field<string>("RENEWAL_DISCOUNT")),
                                IsActive = true,
                                IsDeleted = false
                            }).FirstOrDefault();
                }

            }
            catch (Exception ex)
            {
                list = null;
                message = "Some error occurs while fetching data.";
            }

            return list;
        }
        public bool CreateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                { 
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_RENEWAL_DISCOUNT",data.RENEWAL_DISCOUNT)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_CRT_AMC_REN_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }
            return Convert.ToBoolean(isValid);
        }
        public bool UpdateAMCRenewalDiscount(AMCRenewalDiscount data, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",data.ID),
                    new OracleParameter("P_RENEWAL_DISCOUNT",data.RENEWAL_DISCOUNT)
                };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_UPD_AMC_REN_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);

            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
        public bool DeleteAMCRenewalDiscount(Int64 amcRenewalDiscountId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                {
                    new OracleParameter("P_USERID",userId),
                    new OracleParameter("P_ID",amcRenewalDiscountId)
                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_MASTER_MAINTENANCE_PKG.LGCA_DEL_AMC_REN_DIS_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);
                isValid = Convert.ToInt32(returnCode);


            }
            catch (Exception ex)
            {
                isValid = 0;
                message = "Some error occurs.";
            }

            return Convert.ToBoolean(isValid);
        }
    }
}
