using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.WarrantyManagmentModel
{
    public abstract class ExtendedWarrantyBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public Int64 myProductReffId { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productModel { get; set; }
        public string serialNo { get; set; }

        public Int64 warrantyStatusId { get; set; }
        public string warrantyExtension { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }


    public class ExtendedWarranty : ExtendedWarrantyBase
    {
        public string warrantyStatusName { get; set; }
    }

    public class ExtendedWarrantyFilter : AbstractGlobalFilter
    {
        public IEnumerable<ExtendedWarranty> extendedWarranty { get; set; }

    }


}
