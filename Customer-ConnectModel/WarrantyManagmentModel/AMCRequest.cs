using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.AMCModel
{
    public class AMCDatePriceRequest : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }
        public string requestId { get; set; }
        public Int64 productReffId { get; set; }
        public string modelCode { get; set; }
        public string serialNo { get; set; }
        public string amcType { get; set; }
        public DateTime purchaseDate { get; set; }
    }

    public class AMCPurchaseRequest : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }
        public string requestId { get; set; }
        public Int64 productReffId { get; set; }
        public string modelCode { get; set; }
        public string serialNo { get; set; }
        public string amcType { get; set; }
        public DateTime purchaseDate { get; set; }
        public decimal finalPayAmount { get; set; }
        public decimal amcPrice { get; set; }
        public decimal amcDiscount { get; set; }
        public decimal discountPercentage { get; set; }
        public DateTime amcStartDate { get; set; }
        public DateTime amcEndDate { get; set; }
        public string productCode { get; set; }
        public string technicalGrade { get; set; }
        public decimal countLine { get; set; }
        public string customerCode { get; set; }
        public DateTime mfgDate { get; set; }
        public decimal taxRate { get; set; }
        public decimal taxAmt { get; set; }
        public decimal baseAmt { get; set; }
        public decimal cessRate { get; set; }
        public decimal cessAmt { get; set; }
        public decimal baseAmtWithTax { get; set; }
        public string state { get; set; }
        public string amcGroupId { get; set; }
        public string LGTransactionId { get; set; }
        public string amcPurchaseType { get; set; }
    }

    public class AMCPurchaseRequestNew : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }
        public string requestId { get; set; }
        public Int64 productReffId { get; set; }
        public string modelCode { get; set; }
        public string serialNo { get; set; }
        public string amcType { get; set; }
        public DateTime purchaseDate { get; set; }
        public decimal finalPayAmount { get; set; }
        public decimal amcPrice { get; set; }
        public decimal amcDiscount { get; set; }
        public decimal discountPercentage { get; set; }
        public DateTime amcStartDate { get; set; }
        public DateTime amcEndDate { get; set; }
        public string productCode { get; set; }
        public string technicalGrade { get; set; }
        public decimal countLine { get; set; }
        public string customerCode { get; set; }
        public DateTime mfgDate { get; set; }
        public decimal taxRate { get; set; }
        public decimal taxAmt { get; set; }
        public decimal baseAmt { get; set; }
        public decimal cessRate { get; set; }
        public decimal cessAmt { get; set; }
        public decimal baseAmtWithTax { get; set; }
        public string state { get; set; }
        public string amcGroupId { get; set; }
        public string LGTransactionId { get; set; }
        public string amcPurchaseType { get; set; }
        public List<FileUpload> fileUpload { get; set; }
    }

    public class AMCResponse
    {
        public string userId { get; set; }
        public string requestId { get; set; }
        public Int64 productReffId { get; set; }
        public string modelCode { get; set; }
        public string serialNo { get; set; }
        public string amcType { get; set; }
        public string amcTypeDesc { get; set; }
        public DateTime? purchaseDate { get; set; }
        public decimal amcPrice { get; set; }
        public decimal amcDiscount { get; set; }
        public decimal discountPercentage { get; set; }
        public DateTime? amcStartDate { get; set; }
        public DateTime? amcEndDate { get; set; }
        public string productCode { get; set; }
        public string technicalGrade { get; set; }
        public decimal countLine { get; set; }
        public string customerCode{ get; set; }
        public DateTime? mfgDate { get; set; }
        public decimal taxRate { get; set; }
        public decimal taxAmt { get; set; }
        public decimal baseAmt { get; set; }
        public decimal cessRate { get; set; }
        public decimal cessAmt { get; set; }
        public decimal baseAmtWithTax { get; set; }
        public decimal netPayAmt { get; set; }
        public string state { get; set; }
        public string amcGroupId { get; set; }
        public string LGTransactionId { get; set; }
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class ProdWNTPeriod
    {
        public string Product_Code { get; set; }
        public int Warranty_Period { get; set; }
    }
    public class PineStausUpdate
    {
        public long merchantId { get; set; }
        public string merchantAccessCode { get; set; }
        public string uniqueMerchantTxnId { get; set; }
        public int PinepgTxnStatus { get; set; }
        public DateTime? transCompDatetime { get; set; }
        public decimal amount { get; set; }
        public long txnResponseCode{ get; set; }
        public string txnResponseMessage{ get; set; }
        public string acquirerName{ get; set; }
        public long pinepgTransactionId{ get; set; }
        public string diaSecret { get; set; }
        public string diaSecretType { get; set; }
        public decimal capturedAmount { get; set; }
        public decimal refundedAmount{ get; set; }
        public int paymentMode{ get; set; }
        public int parentTxnStatus{ get; set; }
        public int parentTxnResponseCode{ get; set; }
        public string parentTxnResponseMessage{ get; set; }
        public string rrn{ get; set; }
        public string authCode{ get; set; }
        public string createdBy{ get; set; }
    }

    public class AMCCategoryRequest
    {
        public string userId { get; set; }
        public string productCategoryName { get; set; }
        public string productCode {  get; set; }
        public DateTime purchaseDate { get; set; }
    }
    public class AMCTypeNameRequest
    {
        public string userId { get; set; }
        public string AMC_CATEGORY { get; set; }
        public string AMC_SUB_CAT { get; set; }
        public string AMC_Plan { get; set; }
    }
    public class AMCCategoryResponse
    {
        public string AMC_CATEGORY { get; set; }
        public string AMC_SUB_CAT { get; set; }
    }
    public class AMCTypeNameResponse
    {
        public string AMC_TYPE_CODE { get; set; }
        public string AMC_TYPE_NAME { get; set; }
    }
}
