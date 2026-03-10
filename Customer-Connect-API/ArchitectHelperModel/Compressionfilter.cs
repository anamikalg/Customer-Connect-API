using System.IO;
using System.Net.Http;
using System.Web.Http.Filters;
using Ionic.Zlib;

namespace LG_Customer.ArchitectHelperModel
{
    /// <summary>
    /// 
    /// </summary>
    public class Compressionfilter
    {
    }
    /// <summary>
    /// filter will execute at every time when
    /// response sent back to the client
    /// </summary>
    public class DeflateCompressionAttribute : ActionFilterAttribute
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="actionContext"></param>
        public override void OnActionExecuted(HttpActionExecutedContext actionContext)
        {
            var content = actionContext.Response.Content;
            //  string contentencoding = ApiHeaderValue.AppContentEncoding.ToString();

            //if (contentencoding == "GZip")
            //{
            var bytes = content == null ? null : content.ReadAsByteArrayAsync().Result;
            var zlibbedContent = bytes == null ? new byte[0] : CompressionHelper.DeflateByte(bytes);

            actionContext.Response.Content = new ByteArrayContent(zlibbedContent);
            actionContext.Response.Content.Headers.Remove("Content-Type");
            actionContext.Response.Content.Headers.Add("Content-encoding", "GZip");
            actionContext.Response.Content.Headers.Add("Content-Type", "application/json");
            base.OnActionExecuted(actionContext);
            // }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CompressionHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static byte[] DeflateByte(byte[] str)
        {
            if (str == null)
            {
                return null;
            }
            using (var output = new MemoryStream())
            {
                using (var compressor = new GZipStream(
                 output, CompressionMode.Compress, CompressionLevel.BestSpeed))
                {
                    compressor.Write(str, 0, str.Length);
                }
                return output.ToArray();
            }
        }
    }
}