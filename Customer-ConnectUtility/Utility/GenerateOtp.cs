using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerUtility.Utility
{
    public static class  GenerateOtp
    {
        public static readonly string _testMode = Convert.ToString(ConfigurationManager.AppSettings["TestingMode"]);
        public static readonly string _testOTP = Convert.ToString(ConfigurationManager.AppSettings["TestOTP"]);

        public static int GetOtp()
        {
            try
            {
                if(_testMode == "ON")
                {
                    return Convert.ToInt32(_testOTP);
                }

                int min = 1000;
                int max = 9999;
                int otp = 0;

                Random rdm = new Random();
                otp = rdm.Next(min, max);


                return otp;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
