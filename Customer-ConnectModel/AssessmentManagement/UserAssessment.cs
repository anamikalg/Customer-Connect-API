using Newtonsoft.Json;
using FluentValidation;
using System.Collections.Generic;
using FluentValidation.Attributes;
using LG_CustomerModel.AbstractModel;
using System;

namespace LG_CustomerModel.AssessmentManagement
{
    /// <summary>
    /// Assessment Mgmt
    /// </summary>
    [Validator(typeof(AssessmentModelValidator))]
    [JsonObject(MemberSerialization.OptIn)]
    public class UserAssessment : AbstractGlobalUser
    {
        [JsonProperty]
        public override string userId { get; set; }
        [JsonProperty]
        public override string userRole { get; set; }
        [JsonProperty]
        public string Latitude { get; set; }
        [JsonProperty]
        public string Longitude { get; set; }
        [JsonProperty]
        public string NearBy { get; set; }

       
    }


    [JsonObject(MemberSerialization.OptIn)]
    public class FilteredOutlet
    {
        [JsonProperty]
        public string BranchName { get; set; }
        [JsonProperty]
        public string GtmCode { get; set; }
    }

    /// <summary>
    /// class to get filteredOut back to
    /// client
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class GetFilteredOutlet
    {
        [JsonProperty]
        public IEnumerable<FilteredOutlet> List { get; set; }
    }

    [Validator(typeof(FilterSSEModelValidator))]
    [JsonObject(MemberSerialization.OptIn)]
    public class GetFilterSSE : AbstractGlobalUser
    {
        [JsonProperty]
        public override string userId { get; set; }
        [JsonProperty]
        public override string userRole { get; set; }
        [JsonProperty]
        public string GtmCode { get; set; }

        
    }


    /// <summary>
    /// class get back result to client
    /// as called GetFilterSSE class 
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class UserDetail
    {
        [JsonProperty]
        public string ResourceName { get; set; }
        [JsonProperty]
        public string ResourceId { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class GetUserDetail
    {
        [JsonProperty]
        public IEnumerable<UserDetail> List { get; set; }
    }

    /// <summary>
    /// Class to Submit the Assessment
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class SubmitAssessment : AbstractGlobalUser
    {
        [JsonProperty]
        public override string userId { get; set; }
        [JsonProperty]
        public override string userRole { get; set; }

        [JsonProperty]
        public string GTMCode { get; set; }

        [JsonProperty]
        public string ResourceId { get; set; }

        [JsonProperty]
        public IList<QuestionSheet> List { get; set; }

        
        //[JsonProperty]
        //public Dictionary<int, Dictionary<string,string>>List { get; set; }        
    }

    public class QuestionSheet
    {
        public string QuestionId { get; set; }
        public string ReasonId { get; set; }
        public string AnswerValue { get; set; }
    }























    /// <summary>
    /// FluentValidation Validator
    /// </summary>
    public class FilterSSEModelValidator : AbstractValidator<GetFilterSSE>
    {
        public FilterSSEModelValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("UserId can't be blank")
                .Length(3, 100).WithMessage("UserId length can't be more than 100 ");

            RuleFor(x => x.GtmCode).NotEmpty().WithMessage("GTMCode can't be blank");
        }
    }

    public class AssessmentModelValidator : AbstractValidator<UserAssessment>
    {
        public AssessmentModelValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("UserId can't be blank")
                .Length(3, 100).WithMessage("UserId length can't be more than 100 ");

            RuleFor(x => x.Latitude).NotEmpty().WithMessage("LatCoordinate can't be blank");

            RuleFor(x => x.Longitude).NotEmpty().WithMessage("LongCoordinate can't be blank");

            RuleFor(x => x.NearBy).NotEmpty().WithMessage("NearBy location can't be blank");
        }
    }
}
