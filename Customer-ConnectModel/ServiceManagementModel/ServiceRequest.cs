using LG_CustomerModel.AbstractModel;
using LG_CustomerModel.CommonModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
    public abstract class ServiceRequestBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public Int64 myProductReffId { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productModel { get; set; }
        public string serialNo { get; set; }
        public Int64 serviceTypeId { get; set; }
        public Int64 symptomId { get; set; }
        public string symptomDescription { get; set; }
        public DateTime? purchaseDate { get; set; }
        public DateTime? prefferVisitDate { get; set; }
        public Int64 warrantyStatusId { get; set; }
        public string requestDescription { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }

        public List<FileUpload> fileUpload { get; set; }

    }

    public class ServiceRequest : ServiceRequestBase
    {
        public string serviceTypeName { get; set; }
        public string symptomName { get; set; }
        public string warrantyStatusName { get; set; }
        public string timeSlot { get; set; }
        public string requestType { get; set; }
    }




    public class TrackServiceRequest
    {
        public string requestNumber { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productModel { get; set; }
        public string productIconLink { get; set; }
        public string serialNo { get; set; }
        public string warrantyStatus { get; set; }
        public string status { get; set; }
        public string RNANo { get; set; }
        public string remarks { get; set; }
        public bool? isFeedbackDone { get; set; }
        public bool isCompleted { get; set; }
        public Int64 myProductReffId { get; set; }
        public DateTime? purchaseDate { get; set; }
        public bool? isFeedback { get; set; }
        public string requestType { get; set; } = string.Empty;
    }

    public class Product
    {
        public string productCode { get; set; }
        public string productName { get; set; }
        public string productIconLink { get; set; }
    }


    public class CancelServiceRequest
    {
        public string ticketNumber { get; set; }
        public string userId { get; set; }

    }

    public class CheckServiceRequest : AbstractGlobalUser
    {
        public Int64 myProductReffId { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string productModel { get; set; }
        public string serialNo { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class CheckScheduleMaintenanceServiceRequest : AbstractGlobalUser
    {
        public Int64 myProductReffId { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class ServiceRequestFilter : AbstractGlobalFilter
    {
        public IEnumerable<TrackServiceRequest> serviceRequest { get; set; }

    }

}
