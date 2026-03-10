
using LG_Customer.ArchitectHelperModel;
using LG_CustomerService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Cors;

namespace LG_Customer.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    public class LoyaltyPointController : ApiController
    {

        private readonly ILoyaltyPointService _ILoyaltyPointService;
        /// <summary>
        /// 
        /// </summary>
        public LoyaltyPointController(ILoyaltyPointService ILoyaltyPointService)
        {
            _ILoyaltyPointService = ILoyaltyPointService;
        }


        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserCurrentLoyaltyPoints(string userId)
        {
           
            var getList = _ILoyaltyPointService.GetUserCurrentLoyaltyPoints(userId);
            return Ok(getList);
        }

        [HttpGet]
        [DeflateCompression]
        [Authorize]
        public IHttpActionResult GetUserLoyaltyPointReport(string userId)
        {

            var getList = _ILoyaltyPointService.GetUserLoyaltyPointReport(userId);
            return Ok(getList);
        }

       
    }
}
