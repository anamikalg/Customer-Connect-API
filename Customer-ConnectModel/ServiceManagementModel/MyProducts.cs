using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public abstract class MyProductBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryCodeMd { get; set; }
        public string productCategoryName { get; set; }
        public string productIconLink { get; set; }
        public string productModel { get; set; }
        public string serialNo { get; set; }
        public DateTime? purchaseDate { get; set; }
        public bool isFeedback
        {
            get
            {
                return purchaseDate.HasValue && (DateTime.Now - purchaseDate.Value).TotalDays <= 15;
            }
        }
        public bool? isAMCFeedback { get; set; }
        public bool? isFeedbackDone { get; set; }
        public bool? isAMCFeedbackDone { get; set; }
        public List<FileUpload> fileUpload { get; set; }
        public string productUserManualUrl { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
    

    public class MyProducts : MyProductBase
    {
        public string amcStatus { get; set; }
        public string status { get; set; }
        public string amcRefNo { get; set; }
        public string amcType { get; set; }
        public string amcDesc { get; set; }
        public DateTime? amcStartDate { get; set; }
        public DateTime? amcEndDate { get; set; }
        public string amcInvoiceNo { get; set; }
        public string amcPlanRemaininginDays { get; set; }
        public string productWarrantyStatus {  get; set; }
        public DateTime? Payment_Date { get; set; }
        public int ShowDownloadLink {  get; set; }
    }

    public class MyProductFilter : AbstractGlobalFilter
    {
        public IEnumerable<MyProducts> myProducts { get; set; }

    }

    public class DeleteProduct
    {
        public string userId { get; set; }
        public string productReffId { get; set; }
    }


  



}

