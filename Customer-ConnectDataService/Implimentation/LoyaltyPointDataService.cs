using LG_CustomerDataProvider.Interface;
using LG_CustomerDataService.Interface;
using LG_CustomerModel.LoyaltyPointManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Implimentation
{
    public class LoyaltyPointDataService : ILoyaltyPointDataService
    {
        private readonly ILoyaltyPointProvider _ILoyaltyPointProvider;

        public LoyaltyPointDataService(ILoyaltyPointProvider ILoyaltyPointProvider)
        {
            _ILoyaltyPointProvider = ILoyaltyPointProvider;
        }

        public UserLoyaltyPoint GetUserCurrentLoyaltyPoints(string userId, out string message)
        {
            return _ILoyaltyPointProvider.GetUserCurrentLoyaltyPoints(userId, out message);
        }

        public IEnumerable<UserLoyaltyPointReport> GetUserLoyaltyPointReport(string userId, out string message)
        {
            return _ILoyaltyPointProvider.GetUserLoyaltyPointReport(userId, out message);
        }
    }
    
}
