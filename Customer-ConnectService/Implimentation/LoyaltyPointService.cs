using LG_CustomerDataService.Interface;
using LG_CustomerModel.LoyaltyPointManagement;
using LG_CustomerService.Interface;
using LG_CustomerUtility;
using LG_CustomerUtility.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Implimentation
{
    public class LoyaltyPointService : ILoyaltyPointService
    {

        private readonly ILoyaltyPointDataService _ILoyaltyPointDataService;
        public LoyaltyPointService(ILoyaltyPointDataService ILoyaltyPointDataService)
        {
            _ILoyaltyPointDataService = ILoyaltyPointDataService;
        }


        public Envelope<UserLoyaltyPoint> GetUserCurrentLoyaltyPoints(string userId)
        {
            var message = string.Empty;
            var result = _ILoyaltyPointDataService.GetUserCurrentLoyaltyPoints(userId, out message);
            return (result != null) ?
                new Envelope<UserLoyaltyPoint> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<UserLoyaltyPoint> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }

        public Envelope<IEnumerable<UserLoyaltyPointReport>> GetUserLoyaltyPointReport(string userId)
        {
            var message = string.Empty;
            var result = _ILoyaltyPointDataService.GetUserLoyaltyPointReport(userId, out message);
            return (result != null) ?
                new Envelope<IEnumerable<UserLoyaltyPointReport>> { Data = result, MessageCode = (int)Acceptable.Found, Message = message } :
                new Envelope<IEnumerable<UserLoyaltyPointReport>> { Data = result, MessageCode = (int)NotAcceptable.NotFound, Message = message };
        }
    }
}
