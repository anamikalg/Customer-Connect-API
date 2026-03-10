using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.ServiceManagementModel
{
  
    public abstract class ServiceFeedbackBase 
    {
        public Int64 id { get; set; }
        public Int64 feedbackId { get; set; }
        public Int64 sequence { get; set; }
        public string feedbackQuesType { get; set; }
        public string questionHeading { get; set; }
        public string answer { get; set; }
        public bool isActive { get; set; }

        
    }

    public class ServiceFeedbackMaster : ServiceFeedbackBase
    {

    }

    public class ServiceFeedback : AbstractGlobalUser
    {
        public string serviceTicketNo { get; set; }
        public IEnumerable<ServiceFeedbackMaster> serviceFeedbackList { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }


    public class ServiceFeedbackReminder
    {
        public  string userId { get; set; }
        public  string userRole { get; set; }
        public string reminderOperation { get; set; }
    }

   
}
