using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.AssessmentManagement
{
    public class MOTAssessmentMaster
    {
        public IEnumerable<MOTAssessmentParameter> Parameters { get; set; }
    }

    public class MOTAssessmentParameter
    {
        public Int64 Id { get; set; }
        public string ParameterName { get; set; }
        public string WeightagePer { get; set; }
        public Int64 DisplaySeq { get; set; }
        public string DefaultValue { get; set; }

        public IEnumerable<MOTAssessmentQuestion> Questions { get; set; }
    }

    public class MOTAssessmentQuestion
    {
        public Int64 Id { get; set; }
        public Int64 ParameterId { get; set; }
        public string QuestionName { get; set; }
        public Int64 DisplaySeq { get; set; }
        public string DefaultValue { get; set; }

        public IEnumerable<MOTAssessmentReason> Reasons { get; set; }
    }

    public class MOTAssessmentReason
    {
        public Int64 Id { get; set; }
        public Int64 QuestionId { get; set; }
        public string ReasonName { get; set; }
        public Int64 DisplaySeq { get; set; }
        public string DefaultValue { get; set; }
    }
}
