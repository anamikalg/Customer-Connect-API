using LG_CustomerDataHelper;
using LG_CustomerDataProvider.Interface;
using LG_CustomerModel.LoyaltyPointManagement;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataProvider.Implimentation
{
    public class LoyaltyPointProvider : ILoyaltyPointProvider
    {
        private readonly ODbHelper _IODbHelper;
        /// <summary>
        /// Constructor and Connect with Database
        /// </summary>
        public LoyaltyPointProvider()
        {
            _IODbHelper = ODbHelper.GetInstance("defaultConnection");
        }


        public UserLoyaltyPoint GetUserCurrentLoyaltyPoints(string userId, out string message)
        {
            UserLoyaltyPoint list = null;
            message = string.Empty;
            
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)

                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_LOYALTY_POINT_PKG.LGCA_USER_LOYALTY_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new UserLoyaltyPoint
                            {
                                points = Convert.ToInt64(item.Field<decimal>("FPOINTS")),
                                pointTotalVal = Convert.ToDecimal(item.Field<decimal>("FTOTAL_POINT_VAL"))
                                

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


        public IEnumerable<UserLoyaltyPointReport> GetUserLoyaltyPointReport(string userId, out string message)
        {
            List<UserLoyaltyPointReport> list = null;
            message = string.Empty;
            
            try
            {
                OracleParameter[] oracleParam = new OracleParameter[]
                   { new OracleParameter("V_USERID",userId)
                        };

                var returnCode = string.Empty;

                var datatable = _IODbHelper.ExecuteDataSet("LGCA_LOYALTY_POINT_PKG.LGCA_USER_LOYALTY_REPORT_PROC", oracleParam);

                returnCode = Convert.ToString(datatable.Tables[1]);
                message = Convert.ToString(datatable.Tables[2]);


                if (datatable.Tables[0].Rows.Count > 0 && returnCode.Equals("1"))
                {
                    list = (from item in datatable.Tables[0].AsEnumerable()
                            select new UserLoyaltyPointReport
                            {
                                sr = Convert.ToString(item.Field<string>("Sr")),
                                userId = Convert.ToString(item.Field<string>("USER_ID")),
                                activityName = Convert.ToString(item.Field<string>("ACTIVITY_NAME")),
                                description = Convert.ToString(item.Field<string>("DESCRIPTION")),
                                transactionId = Convert.ToString(item.Field<string>("TRANS_ID")),
                                earnPoints = Convert.ToString(item.Field<string>("EARN_POINTS")),
                                redeemPoints = Convert.ToString(item.Field<string>("REDEEM_POINTS")),
                                recordDate = Convert.ToDateTime(item.Field<DateTime>("CREATION_DATE"))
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


    }
}
