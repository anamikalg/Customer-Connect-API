using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class ProductEnquiryReport
    {
        public Int64 srNo { get; set; }
        public string enqNo { get; set; }
        public string productCode { get; set; }
        public string productName { get; set; }
        public string productSubCategory { get; set; }
        public string prodState { get; set; }
        public string moreInfo { get; set; }
        public string callBackRequest { get; set; }
        public DateTime? submissionDate { get; set; }
        public string userId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pinCode { get; set; }
    }

    public class ProductEnquiryReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public string productCode { get; set; }
        public string productSubCategory { get; set; }

        public IEnumerable<ProductEnquiryReport> productEnquiryDetail { get; set; }

    }

    //row_number() over(ORDER BY P.'||V_SORT_COLUMN||' '|| V_SORT_DIR||') SR_NO,
    //      P.ENQ_NO, P.PRODUCT_CODE, P.PRODUCT_NAME, P.PROD_SUB_CAT, P.STATE PROD_STATE, P.MORE_INFO, P.CALL_BACK_REQ, P.CREATION_DATE,
    //        U.FIRSTNAME, U.LASTNAME, U.PHONE_NO, U.EMAIL, U.STATE, U.CITY, U.REGION,U.ADDRESS_LINE1_INFO,U.PINCODE
}
