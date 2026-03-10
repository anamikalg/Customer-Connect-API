using System.Collections.Generic;
using Newtonsoft.Json;

namespace LG_Customer.ArchitectHelperModel
{
    /// <summary>
    /// capture error messages while
    /// getting null model values from
    /// frontend
    /// </summary>
    [JsonObject(MemberSerialization.Fields)]
    public class ResponsePackage
    {
        /// <summary>
        /// 
        /// </summary>       
        private Dictionary<string, string> modelStateValidation;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="modelStateErrors"></param>
        public ResponsePackage(Dictionary<string, string> modelStateErrors)
        {
            this.modelStateValidation = modelStateErrors;
        }
    }
}