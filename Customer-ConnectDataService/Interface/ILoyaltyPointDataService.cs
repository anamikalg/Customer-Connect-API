using LG_CustomerModel.LoyaltyPointManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerDataService.Interface
{
    public interface ILoyaltyPointDataService
    {
        UserLoyaltyPoint GetUserCurrentLoyaltyPoints(string userId, out string message);
        IEnumerable<UserLoyaltyPointReport> GetUserLoyaltyPointReport(string userId, out string message);
    }
}
