using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public abstract class FeedbackBase : AbstractGlobalUser
    {
        public Int64 id { get; set; }
        public Int64 sequence { get; set; }
        public string feedbackQuesType { get; set; }
        public string questionHeading { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }

        public override string userId { get; set; }
        public override string userRole { get; set; }
    }

    public class FeedbackMaster : FeedbackBase
    {
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class FeedbackMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<FeedbackMaster> feedbackMaster { get; set; }

    }
}
