using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class UserLogBase
    {
        public Int64? srNo { get; set; }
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
        public string IMEI { get; set; }
        public DateTime? lastLoginDateTime { get; set; }
    }


    public class UserProduct
    {
        public Int64? productSrNo { get; set; }
        public Int64 productId { get; set; }
        public string productCategory { get; set; }
        public string productCategoryName { get; set; }
        public string model { get; set; }
        public string serialNo { get; set; }
        public DateTime? purchaseDate { get; set; }
        public DateTime? productRegistrationDate { get; set; }
        public string status { get; set; } 
    }


    public class UserNewAddress
    {
        public Int64? addressSrNo { get; set; }
        public Int64 recId { get; set; }
        public string state { get; set; }
        public string city { get; set; }
        public string locality { get; set; }
        public string address { get; set; }
        public string pincode { get; set; }
        public string status { get; set; }
    }

    public class UserLogwithProduct 
    {
        public Int64? srNo { get; set; }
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
        public string IMEI { get; set; }
        public DateTime? lastLoginDateTime { get; set; }

        public Int64? productId { get; set; }
        public string productCategory { get; set; }
        public string productCategoryName { get; set; }
        public string model { get; set; }
        public string serialNo { get; set; }
        public DateTime? purchaseDate { get; set; }
        public DateTime? productRegistrationDate { get; set; }
        public string status { get; set; }
    }
    

    public class UserLogFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public IEnumerable<UserLogBase> userLogDetail { get; set; }

    }


    public class UserLogwithProductFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public string productCode { get; set; }
        public string model { get; set; }

        public IEnumerable<UserLogwithProduct> userLogwithProduct { get; set; }

    }
}
