using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public class BestCarePlan : AbstractGlobalUser
    {
        public string PlanType { get; set; }
        public string PlanName { get; set; }
        public int PlanCount { get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
    public class BestCarePlanNew : AbstractGlobalUser
    {
        public string productModel { get; set; }
        public string serialNo { get; set; }
        public string aMCAvailable { get; set; }
        public int aMCExpiryDays { get; set; }
        public int serviceAvailed { get; set; }       
        public string amcStatus { get; set; }
        public string status { get; set; }
        public string amcRefNo { get; set; }
        public string amcType { get; set; }
        public string amcDesc { get; set; }
        public DateTime? amcStartDate { get; set; }
        public DateTime? amcEndDate { get; set; }
        public string amcInvoiceNo { get; set; }
        public long id { get; set; }
        public string productCategoryCode { get; set; }
        public string PRODUCT_CODE_MD { get; set; }
        public string productCategoryName { get; set; }
        public string productIconLink { get; set; }
        public DateTime? purchaseDate { get; set; }
        public string productUserManualUrl { get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
    public class AMCProductDetailRequest
    {
        public string Model { get; set; }
        public string SerialNo { get; set; }
    }
    public class AMCProductDetails : AbstractGlobalUser
    {
        public string ProductName { get; set; }
        public string Model { get; set; }
        public string SerialNo { get; set; }
        public DateTime? PurchaseDate { get; set; }
        public DateTime? AMCStartDate {  get; set; }
        public DateTime? AMCEndDate { get; set; }
        public string AMCTypeCode {  get; set; }
        public string AMCTypeName {  get; set; }
        public override string userId { get; set; }
        public override string userRole { get; set; }
    }
}
