using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Net;
using System.Net.Http;
using Newtonsoft.Json;
//using System.Net.Http.Headers;
//using System.Net.Http.Formatting;
using System.Threading.Tasks;
using System.Threading;
using LG_CustomerUtility;

namespace LG_Customer.ArchitectHelperModel
{
    /// <summary>
    /// Wrapper around the API Response
    /// </summary>
    public class ResponseWrappingHandler : DelegatingHandler
    {
        /// <summary>
        /// Async Method
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var response = await base.SendAsync(request, cancellationToken);
            return BuildApiResponse(request, response);
        }

        /// <summary>
        /// Validate API Response
        /// </summary>
        /// <param name="request"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private HttpResponseMessage BuildApiResponse(HttpRequestMessage request, HttpResponseMessage response)
        {
            var isValid = false;
            object content;
            var modelStates = new Dictionary<string, string>();

            if (response.TryGetContentValue(out content) && !response.IsSuccessStatusCode)
            {
                HttpError error = content as HttpError;
                if (error != null)
                {
                    isValid = true;

                    if (error.ModelState != null)
                    {

                        var httpErrorObject = response.Content.ReadAsStringAsync().Result;
                        var anonymousErrorObject = new { message = "", ModelState = new Dictionary<string, string[]>() };
                        var deserializedErrorObject = JsonConvert.DeserializeAnonymousType(httpErrorObject, anonymousErrorObject);
                        var modelStateKeys = deserializedErrorObject.ModelState.Select(kvp => string.Join(". ", kvp.Key));
                        var modelStateValues = deserializedErrorObject.ModelState.Select(kvp => string.Join(". ", kvp.Value));

                        for (int i = 0; i < modelStateValues.Count(); i++)
                        {
                            modelStates.Add(modelStateKeys.ElementAt(i).Substring(10), modelStateValues.ElementAt(i));
                        }
                    }
                }
            }

            if (isValid != false)
            {
                var resultSet = new Envelope<ResponsePackage>();
                var modelData = new ResponsePackage(modelStates);
                resultSet.Data = modelData;
                resultSet.MessageCode = (int)response.StatusCode;
                resultSet.Message = "Model is not Valid";
                if ((int)response.StatusCode == 500)
                {
                    resultSet.Message = "Internal Server Error, Please Contact Administrator";
                }
                else if((int)response.StatusCode == 401)
                {
                    resultSet.Message = "Unauthorized";
                }

                var Response = request.CreateResponse(response.StatusCode, resultSet);

                foreach (var header in response.Headers)
                {
                    Response.Headers.Add(header.Key, header.Value);
                }
                return Response;
            }
            else
                return response;
        }
    }
}