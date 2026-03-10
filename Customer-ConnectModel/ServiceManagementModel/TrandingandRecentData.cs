using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class TrandingandRecentData : AbstractGlobalUser
    {
        public List<Module> TrandingModules { get; set; }
        public List<Module> RecentModules { get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class SearchData : AbstractGlobalUser
    {
        public List<Module> modules { get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class Module
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class  AMCRenewalDiscount
    {
        public Int64 ID { get; set; }
        public string RENEWAL_DISCOUNT { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted {  get; set; }
    }

    public class AMC_PLAN_PRICE_DISCOUNT
    {
        public Int64 ID { get; set; }
        public string PRODUCT_CODE { get; set; }
        public string AMC_TYPE { get; set; }
        public string AMC_TYPE_DESC { get; set; }
        public string AMC_PRICE_COMPARISON_TEXT { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class FeedbackExperience
    {
        public string Experience { get; set; }
    }

    public class BannerImageModel
    {
        public int ID { get; set; }
        public FileUpload fileUpload { get; set; }
    }
}
