using System;
using System.IO;
using System.Configuration;
using System.Web.Http.ExceptionHandling;

namespace LG_CustomerUtility.Utility
{
    /// <summary>
    /// Exceptiong Logger
    /// </summary>
    public class GlobalExceptionLogger : ExceptionLogger
    {
        public override void Log(ExceptionLoggerContext ex)
        {
            string folderPath = ConfigurationManager.AppSettings["ErrorLog"];
            if (!(Directory.Exists(folderPath)))
            {
                Directory.CreateDirectory(folderPath);
            }
            FileStream objFileStrome = new FileStream(folderPath + "\\LGCAlog.txt", FileMode.Append, FileAccess.Write);
            StreamWriter objStreamWriter = new StreamWriter(objFileStrome);
            objStreamWriter.WriteLine("Message: " + ex.Exception.Message);
            objStreamWriter.WriteLine("Inner Exception" + ex.Exception.InnerException);
            objStreamWriter.WriteLine("StackTrace: " + ex.Exception.StackTrace);
            objStreamWriter.WriteLine("Date/Time: " + DateTime.Now.ToString());
            objStreamWriter.WriteLine("============================================");
            objStreamWriter.Flush();
            objStreamWriter.Close();
            objFileStrome.Close();
        }
    }
}
