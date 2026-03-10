using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Net.Http;
using System.Collections.Generic;
using System.Net;

namespace LG_Customer.ArchitectHelperModel
{
    /// <summary>
    /// Token Validation
    /// </summary>
    public class TokenAuthentication : DelegatingHandler
    {
        private string key { get; set; }
        private string value { get; set; }

        const string Origin = "Origin";
        const string AccessControlRequestMethod = "Access-Control-Request-Method";
        const string AccessControlRequestHeaders = "Access-Control-Request-Headers";
        const string AccessControlAllowOrigin = "Access-Control-Allow-Origin";
        const string AccessControlAllowMethods = "Access-Control-Allow-Methods";
        const string AccessControlAllowHeaders = "Access-Control-Allow-Headers";

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public TokenAuthentication(string key, string value)
        {
            this.key = key;
            this.value = value;
            //TEdUcmlnZ2Vy:TEdUcmlnZ2Vy  [LGTrigger : LGTrigger test server key]

            // TEdAbXlUcmlnZ2VyMTIz:cFJvRG1vdkA4NzQ=  [LG@myTrigger123  : pRoDmov@874  prod server key]
        }

        /// <summary>
        /// Get Header value and Validate it with default one
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns>return based on Header value.If matched then pass control to respective controller otherwise return back to client</returns>

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {


            bool isCorsRequest = request.Headers.Contains(Origin);
            bool isPreflightRequest = request.Method == HttpMethod.Options;
            if (isCorsRequest)
            {
                if (isPreflightRequest)
                {
                    return Task.Factory.StartNew<HttpResponseMessage>(() =>
                    {
                        HttpResponseMessage response = new HttpResponseMessage(HttpStatusCode.OK);
                        response.Headers.Add(AccessControlAllowOrigin, request.Headers.GetValues(Origin).First());

                        string accessControlRequestMethod = request.Headers.GetValues(AccessControlRequestMethod).FirstOrDefault();
                        if (accessControlRequestMethod != null)
                        {
                            response.Headers.Add(AccessControlAllowMethods, accessControlRequestMethod);
                        }

                        string requestedHeaders = string.Join(", ", request.Headers.GetValues(AccessControlRequestHeaders));
                        if (!string.IsNullOrEmpty(requestedHeaders))
                        {
                            response.Headers.Add(AccessControlAllowHeaders, requestedHeaders);
                        }

                        return response;
                    }, cancellationToken);
                }
                else
                {
                    var credentials = validatekey(request);
                    if (credentials != null && credentials[0].Trim() == key &&
                        credentials[1].Trim() == value)
                    {
                        return base.SendAsync(request, cancellationToken);
                    }
                    else
                    {
                        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                        var tsc = new TaskCompletionSource<HttpResponseMessage>();
                        tsc.SetResult(response);
                        return tsc.Task;
                    }

                }
            }
            else
            {
                var credentials = validatekey(request);
                if (credentials != null && credentials[0].Trim() == key &&
                    credentials[1].Trim() == value)
                {
                    return base.SendAsync(request, cancellationToken);
                }
                else
                {
                    var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);
                    var tsc = new TaskCompletionSource<HttpResponseMessage>();
                    tsc.SetResult(response);
                    return tsc.Task;
                }
                // return base.SendAsync(request, cancellationToken);
            }

        }


        /// <summary>
        /// This method get the header value
        /// decrypt it and match with the values 
        /// </summary>
        /// <param name="message"></param>
        /// <returns>return header values</returns>
        private string[] validatekey(HttpRequestMessage message)
        {
            IEnumerable<string> Messagevalue = null;

            if (message.Headers == null) return null;

            if (message.Headers.TryGetValues("Authorization", out Messagevalue))
            {
                var MessageKeyValue = Messagevalue.First().Split(':');
                var credential = Messagevalue.First().Split(':');

                var credentials = Encoding.ASCII.GetString(
                     Convert.FromBase64String(MessageKeyValue[0])) + ':' + Encoding.ASCII.GetString(
                     Convert.FromBase64String(MessageKeyValue[1]));

                credential = credentials.Split(':');
                return credential.Length == 2 ? credential : null;
            }
            return null;
        }
    }
}