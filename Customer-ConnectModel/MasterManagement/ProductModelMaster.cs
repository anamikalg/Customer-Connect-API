using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class ProductCategoryMaster
    {
        public Int64 id { get; set; }
        public string productCategoryName { get; set; }
        public string producgCategoryCode { get; set; }
        public string productCategoryCodeMd { get; set; }
    }

    public class ProductCategoryMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<ProductCategoryMaster> productCategoryMaster { get; set; }
    }


    public class ModelMaster
    {
        public Int64 id { get; set; }
        public string modelName { get; set; }
        public string modelCode { get; set; }
        public string statusCode { get; set; }
        public string productCategoryCode { get; set; }
    }

    public class ModelMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<ModelMaster> modelMaster { get; set; }
    }

    public class SubCategoryMaster
    {
        public string subCategoryName { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
    }

    
}
