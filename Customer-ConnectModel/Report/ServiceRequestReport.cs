using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Report
{
    public class ServiceRequestReport
    {
        public Int64 srNo { get; set; }
        public string ticketNo { get; set; }
        public string customerName { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string mobile { get; set; }
        public string email { get; set; }
        public string countryCode { get; set; }
        public string postalCode { get; set; }
        public string address { get; set; }
        public string city { get; set; }
        public string state { get; set; }
        public string locality { get; set; }
        public string pinCode { get; set; }
        public string productCategoryCode { get; set; }
        public string productName { get; set;}
        public string model { get; set; }
        public string serialNo { get; set; }
       public DateTime? purchaseDate { get; set; }
        public string serviceType { get; set; }
        public string symptom { get; set; }
        public string symptomDesc { get; set; }
        public DateTime? visitDateTime { get; set; }
        public string warrantyStatus { get; set; }
        public string userRemark { get; set; }
        public string userId { get; set; }
        public DateTime? serviceDateTime { get; set; }
        public string remark { get; set; }
        public string RNANo { get; set; }
        public string requestStatus { get; set; }
        public string status { get; set; }
        public DateTime? deletedDate { get; set; }
        public DateTime? reminderDatetime { get; set; }
    }


    public class ServiceRequestFeedback : ServiceRequestReport
    {
        
        public string Q1 { get; set; }
        public string Q2 { get; set; }
        public string Q3 { get; set; }
        public string feedbackDesc { get; set; }
        public string feedbackExp {  get; set; }
        public DateTime? submissionDate { get; set; }

    }

    public class ServiceRequestFeedbackFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public string productCode { get; set; }
        public string model { get; set; }

        public IEnumerable<ServiceRequestFeedback> serviceRequestFeedbackReport { get; set; }

    }

    public class ServiceRequestReportFilter : AbstractGlobalFilter
    {
        public string userId { get; set; }
        public string userRole { get; set; }
        public string state { get; set; }
        public string productCode { get; set; }
        public string model { get; set; }

        public IEnumerable<ServiceRequestReport> serviceRequestReport { get; set; }

    }
}
