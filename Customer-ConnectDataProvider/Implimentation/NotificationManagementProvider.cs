using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.NotificationManagement;
using LG_CustomerUtility.Utility;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace LG_CustomerDataProvider.Implimentation
{
    public class NotificationManagementProvider : INotificationManagementProvider
    {
        private readonly ODbHelper _IODbHelper;
        public static readonly string _testMode = Convert.ToString(ConfigurationManager.AppSettings["TestingMode"]);
        /// <summary>
        /// Constructor and Connect with Database
        /// </summary>
        public NotificationManagementProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }


        public NotificationManagementFilter GetFilterNotification(NotificationManagementFilter data, out string message)
        {
            NotificationManagementFilter list = null;
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",data.userId),
                     new OracleParameter("V_DRAW",data.draw),
                     new OracleParameter("V_START",data.start),
                     new OracleParameter("V_LENGTH",data.length),
                     new OracleParameter("V_SORT_COLUMN",String.IsNullOrEmpty(data.sortColumn)?"REC_ID":data.sortColumn),
                     new OracleParameter("V_SORT_DIR",String.IsNullOrEmpty(data.sortDirection)?"DESC":data.sortDirection),
                     new OracleParameter("V_FILTER_TEXT",data.filterText),
                      new OracleParameter("V_FILTER_BY",data.filterBy),
                       new OracleParameter("V_DATE_FROM",data.dateFrom?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_TO",data.dateTo?.ToString(data.dateFormat)),
                       new OracleParameter("V_DATE_FORMAT",data.dateFormat),
                       new OracleParameter("RECORD_COUNT",OracleDbType.RefCursor,ParameterDirection.Output)
                        };

               
                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_GET_NOTI_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[2]);
                message = Convert.ToString(datatable.Tables[3]);


                if (datatable.Tables[1].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = data;
                    list.totalRowCount = Convert.ToInt64(datatable.Tables[0].Rows[0]["REC_COUNT"]);

                    list.notificationManagement = (from item in datatable.Tables[1].AsEnumerable()
                            select new NotificationManagement
                            {
                                id = Convert.ToString(item.Field<string>("REC_ID")),
                                notificationType = Convert.ToString(item.Field<string>("NOTI_TYPE")),
                                urlLink = (Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "PDF/DOC" || Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "IMAGE") ? baseUrl + Convert.ToString(item.Field<string>("URL_LINK")) : Convert.ToString(item.Field<string>("URL_LINK")),
                                subject = Convert.ToString(item.Field<string>("SUBJECT")),
                                msg = Convert.ToString(item.Field<string>("MSG")),
                                dateTo = Convert.ToDateTime(item.Field<DateTime>("DATE_TO")),
                                dateFrom = Convert.ToDateTime(item.Field<DateTime>("DATE_FROM")),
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

        public NotificationManagement GetNotificationById(string notiId, string userId, out string message)
        {
            NotificationManagement list = null;
            message = string.Empty;
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";

            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId),
                     new OracleParameter("V_NOTI_ID",notiId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_GET_NOTI_BY_ID_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new NotificationManagement
                            {
                                id = Convert.ToString(item.Field<string>("REC_ID")),
                                notificationType = Convert.ToString(item.Field<string>("NOTI_TYPE")),
                                urlLink = (Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "PDF/DOC" || Convert.ToString(item.Field<string>("NOTI_TYPE")).ToUpper() == "IMAGE") ? baseUrl + Convert.ToString(item.Field<string>("URL_LINK")) : Convert.ToString(item.Field<string>("URL_LINK")),
                                subject = Convert.ToString(item.Field<string>("SUBJECT")),
                                msg = Convert.ToString(item.Field<string>("MSG")),
                                dateTo = Convert.ToDateTime(item.Field<DateTime>("DATE_TO")),
                                dateFrom = Convert.ToDateTime(item.Field<DateTime>("DATE_FROM")),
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

        public bool CreateNotification(NotificationManagement data, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            String ImageBasePath = string.Empty;
            String ImagePath = string.Empty;
            IList<string> SavedImagePath = new List<string>();

            try
            {
                if(data.notificationType.ToUpper() != "VIDEO LINK" && data.notificationType.ToUpper() != "TEXT")
                {
                    ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadLocalUrl"].ToString() + "/";
                    ImagePath = "Notification/" + DateTime.Now.ToString("yyyy-MM-dd");
                    //IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".png", ".jpeg" };

                    IList<string> AllowedFileExtensions = System.Configuration.ConfigurationManager.AppSettings["UploadFileAllow"].ToString().Split(',').ToList();

                    if (data.fileUpload != null)
                    foreach (var obj in data.fileUpload)
                    {
                        string savedPath = null;
                        obj.fileName = Guid.NewGuid().ToString() + obj.fileName;

                        savedPath = UploadFile.SaveFileInLocation(ImageBasePath, obj.fileName, obj.fileExtension, ImagePath, obj.fileBase64, AllowedFileExtensions);

                        if (savedPath != null)
                        {
                            SavedImagePath.Add(HttpContext.Current.Server.UrlEncode(savedPath));
                        }
                        else
                        {
                            SavedImagePath = new List<string>();

                            isValid = 0;
                            message = "Some problem occurred. Please upload correct format file.";
                            break;
                        }
                    }

                }


                if (SavedImagePath.Count > 0)
                {
                    data.urlLink = SavedImagePath.FirstOrDefault();
                }


                    OracleParameter[] oracleParam = new OracleParameter[]
                     {  new OracleParameter("V_USERID",data.userId),
                        new OracleParameter("V_NOTI_TYPE",data.notificationType.ToUpper()),
                        new OracleParameter("V_URL_LINK",data.urlLink),
                        new OracleParameter("V_SUBJECT",data.subject),
                        new OracleParameter("V_MSG",data.msg),
                        new OracleParameter("V_DATE_FROM",data.dateFrom!= null ? data.dateFrom?.ToString("MM/dd/yyyy"):null),
                        new OracleParameter("V_DATE_TO",data.dateTo!= null ? data.dateTo?.ToString("MM/dd/yyyy"):null),
                        new OracleParameter("V_FOR_USER","ALL"),
                     };
                

                    var returnCode = string.Empty;

                    var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_SUBMIT_NOTI_MNG_PROC", oracleParam);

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

        public bool UpdateNotification(NotificationManagement data, out string message)
        {
            int isValid = 0;
            message = string.Empty;
            String ImageBasePath = string.Empty;
            String ImagePath = string.Empty;
            IList<string> SavedImagePath = new List<string>();
            string baseUrl = System.Configuration.ConfigurationManager.AppSettings["UploadBaseUrl"].ToString() + "/";
            try
            {
                if (data.notificationType.ToUpper() != "VIDEO LINK" && data.notificationType.ToUpper() != "TEXT")
                {
                    ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["UploadLocalUrl"].ToString() + "/";
                    ImagePath = "Notification/" + DateTime.Now.ToString("yyyy-MM-dd");
                    //IList<string> AllowedFileExtensions = new List<string> { ".jpg", ".png", ".jpeg" };

                    IList<string> AllowedFileExtensions = System.Configuration.ConfigurationManager.AppSettings["UploadFileAllow"].ToString().Split(',').ToList();

                    foreach (var obj in data.fileUpload)
                    {
                        string savedPath = null;
                        obj.fileName = Guid.NewGuid().ToString() + obj.fileName;

                        savedPath = UploadFile.SaveFileInLocation(ImageBasePath, obj.fileName, obj.fileExtension, ImagePath, obj.fileBase64, AllowedFileExtensions);

                        if (savedPath != null)
                        {
                            SavedImagePath.Add(HttpContext.Current.Server.UrlEncode(savedPath));
                        }
                        else
                        {
                            SavedImagePath = new List<string>();

                            isValid = 0;
                            message = "Some problem occurred. Please upload correct format file.";
                            break;
                        }
                    }

                }


                if (SavedImagePath.Count > 0)
                {
                    data.urlLink = SavedImagePath.FirstOrDefault();
                }
                else
                {
                    data.urlLink = data.urlLink.Replace(baseUrl, "");
                }


                OracleParameter[] oracleParam = new OracleParameter[]
                 {  new OracleParameter("V_USERID",data.userId),
                    new OracleParameter("V_NOTI_ID",data.id),
                        new OracleParameter("V_NOTI_TYPE",data.notificationType.ToUpper()),
                        new OracleParameter("V_URL_LINK",data.urlLink),
                        new OracleParameter("V_SUBJECT",data.subject),
                        new OracleParameter("V_MSG",data.msg),
                        new OracleParameter("V_DATE_FROM",data.dateFrom!= null ? data.dateFrom?.ToString("MM/dd/yyyy"):null),
                        new OracleParameter("V_DATE_TO",data.dateTo!= null ? data.dateTo?.ToString("MM/dd/yyyy"):null),
                        new OracleParameter("V_FOR_USER","ALL"),
                 };


                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_UPDATE_NOTI_MNG_PROC", oracleParam);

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

        public bool ActiveInactiveNotification(string notiId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_NOTI_ID",notiId)

                };
             

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_ACT_INACT_NOTI_MNG_PROC", oracleParam);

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

        public bool DeleteNotification(string notiId, string userId, out string message)
        {
            int isValid = 0;
            message = string.Empty;

            try
            {

                OracleParameter[] oracleParam = new OracleParameter[]
                { new OracleParameter("V_USERID",userId),
                    new OracleParameter("V_NOTI_ID",notiId)

                };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_NOTIFICATION_PKG.LGCA_DELETE_NOTI_MNG_PROC", oracleParam);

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
