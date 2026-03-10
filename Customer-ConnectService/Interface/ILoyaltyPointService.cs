using LG_CustomerModel.LoyaltyPointManagement;
using LG_CustomerUtility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerService.Interface
{
    public interface ILoyaltyPointService
    {
        Envelope<UserLoyaltyPoint> GetUserCurrentLoyaltyPoints(string userId);
        Envelope<IEnumerable<UserLoyaltyPointReport>> GetUserLoyaltyPointReport(string userId);
    }
}
