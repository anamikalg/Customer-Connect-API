using LG_CustomerModel.AbstractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.MasterManagement
{
    public class SymptomBase : AbstractGlobalUser
    {
        public override string userId { get; set; }
        public override string userRole { get; set; }

        public Int64 id { get; set; }
        public string productCategoryCode { get; set; }
        public string productCategoryName { get; set; }
        public string symptom { get; set; }
        public bool isActive { get; set; }
        public bool isDeleted { get; set; }
    }

    public class SymptomMaster : SymptomBase
    {
        public string createdBy { get; set; }
        public DateTime creationDate { get; set; }
        public string lastUpdatedBy { get; set; }
        public DateTime? lastUpdatedDate { get; set; }
    }

    public class SymptomMasterFilter : AbstractGlobalFilter
    {
        public IEnumerable<SymptomMaster> symptomMaster { get; set; }

    }
}
