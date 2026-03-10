using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class UserContactUs : AbstractGlobalUser
    {
        
        public Int64 id { get; set; }
        public string esclationMessage { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
        
    }
}
