using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http;
using System.Web.Http.Dispatcher;
using System.Net.Http;

namespace LG_Customer.ArchitectHelperModel
{
    /// <summary>
    /// Custom Controller Selector,
    /// To Enable Version within API
    /// QueryString,AcceptHeader and Custom Header
    /// </summary> 
    public class CustomControllerSelector : DefaultHttpControllerSelector
    {
        HttpConfiguration _config;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        public CustomControllerSelector(HttpConfiguration config) : base(config)
        {
            _config = config;
        }

        /// <summary>
        /// override method
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public override HttpControllerDescriptor SelectController(HttpRequestMessage request)
        {
            var controllers = GetControllerMapping();
            var routeData = request.GetRouteData();

            var controllerName = routeData.Values["controller"].ToString();

            string versionNumber = "1";
            #region Accept Version As QueryString
            //var versionQueryString = HttpUtility.ParseQueryString(request.RequestUri.Query);
            //if (versionQueryString["v"] != null)
            //{
            //    versionNumber = versionQueryString["v"];
            //}
            #endregion

            #region Accept Version As CustomeHeader Variable
            string customHeader = "customApiVersion";
            if (request.Headers.Contains(customHeader))
            {
                versionNumber = request.Headers.GetValues(customHeader).FirstOrDefault();

                if (versionNumber.Contains(","))
                {
                    versionNumber = versionNumber.Substring(0, versionNumber.IndexOf(","));
                }
            }
            #endregion

            #region AcceptHeader As Version
            //var acceptHeader = request.Headers.Accept
            //    .Where(a => a.Parameters.Count(p => p.Name.ToLower() == "version") > 0);

            //if(acceptHeader.Any())
            //{
            //    versionNumber = acceptHeader.First().Parameters.First(p => p.Name.ToLower() == "version").Value;
            //}

            #endregion

            if (versionNumber == "1")
            {
                controllerName = controllerName + "v1";
            }

            HttpControllerDescriptor controllerDescriptor;
            if (controllers.TryGetValue(controllerName, out controllerDescriptor))
                return controllerDescriptor;

            return null;
        }
    }
}