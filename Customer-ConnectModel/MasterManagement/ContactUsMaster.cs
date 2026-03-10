using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class ContactUsMaster : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public Int64 sequence { get; set; }
        public string numberType { get; set; } // Like WhatsAPP 
        public string number { get; set; }
        public string url { get; set; }
        public bool isActive { get; set; }
        public string phoneTag { get; set; }

        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    
}
