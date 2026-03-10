using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class ReportData : AbstractGlobalUser
    {
        public Int64 HeaderId {  get; set; }
        public string HeaderName {  get; set; }
        public int HeaderCount {  get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
}
