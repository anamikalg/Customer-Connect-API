using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerUtility.Utility
{
    public static class UploadFile
    {

        public static string UploadInvoiceFile(string fileName, string fileExtension, string filePath, string fileBase64, IList<string> allowExtension)
        {
            
            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["InvImagePath"].ToString() + "/";
            string ImagePath = filePath;
            fileName = fileName.Replace('/', '_').Replace('\\', '_');
            var ext = fileName.Substring(fileName.LastIndexOf('.'));
            var extension = ext.ToLower();

            if (!allowExtension.Contains(extension))
            {
                return null;
            }
            else
            {
                if (!System.IO.Directory.Exists(ImageBasePath + ImagePath))
                {
                    System.IO.Directory.CreateDirectory(ImageBasePath + ImagePath);
                }

                var path = ImageBasePath + ImagePath + "/" + fileName;

                File.WriteAllBytes(path, Convert.FromBase64String(fileBase64));

                return ImagePath + "/" + fileName;

            }


        }

        public static string UploadUserProfileImage(string fileName, string fileExtension, string filePath, string fileBase64, IList<string> allowExtension)
        {

            string ImageBasePath = System.Configuration.ConfigurationManager.AppSettings["UsrImagePath"].ToString() + "/";
            string ImagePath = filePath;
            fileName = fileName.Replace('/', '_').Replace('\\', '_');
            var ext = fileName.Substring(fileName.LastIndexOf('.'));
            var extension = ext.ToLower();

            if (!allowExtension.Contains(extension))
            {
                return null;
            }
            else
            {
                if (!System.IO.Directory.Exists(ImageBasePath + ImagePath))
                {
                    System.IO.Directory.CreateDirectory(ImageBasePath + ImagePath);
                }

                var path = ImageBasePath + ImagePath + "/" + fileName;

                File.WriteAllBytes(path, Convert.FromBase64String(fileBase64));

                return ImagePath + "/" + fileName;

            }


        }


        public static string SaveFileInLocation(String fileBasePath, string fileName, string fileExtension, string filePath, string fileBase64, IList<string> allowExtension)
        {

            string ImageBasePath = fileBasePath; //System.Configuration.ConfigurationManager.AppSettings["InvImagePath"].ToString() + "/";
            string ImagePath = filePath;
            fileName = fileName.Replace('/', '_').Replace('\\', '_');
            var ext = fileName.Substring(fileName.LastIndexOf('.'));
            var extension = ext.ToLower();

            if (!allowExtension.Contains(extension))
            {
                return null;
            }
            else
            {
                if (!System.IO.Directory.Exists(ImageBasePath + ImagePath))
                {
                    System.IO.Directory.CreateDirectory(ImageBasePath + ImagePath);
                }

                var path = ImageBasePath + ImagePath + "/" + fileName;

                File.WriteAllBytes(path, Convert.FromBase64String(fileBase64));

                return ImagePath + "/" + fileName;

            }


        }
    }
}