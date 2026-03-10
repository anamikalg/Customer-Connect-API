using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class UserImpressionFeedback
    {
        public Int64 id { get; set; }
        public string userId { get; set; }
        public string module { get; set; }
        public string isliked { get; set; }
        public string remarks { get; set; }

    }
}
