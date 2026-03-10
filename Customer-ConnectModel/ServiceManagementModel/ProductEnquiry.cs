using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public abstract class ProductEnquiryBase : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }

        public Int64 id { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productSubCategoryName { get; set; }
        public string stateCode { get; set; }
        public string stateName { get; set; }
        public string moreInformation { get; set; }
        public bool isCallback { get; set; }
    }

    public class ProductEnquiry : ProductEnquiryBase
    {

    }

    public class ProductEnquiryFilter : AbstractGlobalFilter
    {
        public IEnumerable<ProductEnquiry> productEnquiry { get; set; }

    }

    public class ProductLink
    {
        public string recordId { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productLink { get; set; }
    }

    
}
