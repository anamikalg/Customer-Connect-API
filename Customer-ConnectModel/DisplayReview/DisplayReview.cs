using Newtonsoft.Json;
using FluentValidation;
using System.Collections.Generic;
using FluentValidation.Attributes;
using LG_CustomerModel.AbstractModel;

namespace LG_CustomerModel.DisplayReview
{
    /// <summary>
    /// Dispaly Review Class
    /// </summary>
    [Validator(typeof(DisplayModelValidator))]
    [JsonObject(MemberSerialization.OptIn)]
    public class DisplayReview 
    {
        public  string userId { get; set; }
        public  string userRole { get; set; }

        [JsonProperty]
        public IList<string> ListResource { get; set; }

        [JsonProperty]
        public IList<string> ListOutlet { get; set; }

        [JsonProperty]
        public string ModelId { get; set; }
    }

    public class ProudctBranch
    {
        public string BranchName { get; set; }
        public string ProductName { get; set; }
        public string ProductCategory { get; set; }
        public string CategoryQty { get;set;}        
    } 
       
    /// <summary>
    /// Bind data to LG Display Review
    /// </summary>
    [JsonObject(MemberSerialization.OptIn)]
    public class GetLGDisplayReview
    {
        [JsonProperty]
        public IEnumerable<ProudctBranch> List { get; set; }
    }

    /// <summary>
    /// Competitor Display 
    /// </summary>
    [Validator(typeof(DisplayCompetitorModelValidator))]
    [JsonObject(MemberSerialization.OptIn)]
    public class CompetitorDisplay 
    {
        public  string UserId { get; set; }
        public  string UserRole { get; set; }

        [JsonProperty]
        public IList<string> ListResource { get; set; }

        [JsonProperty]
        public IList<string> ListOutlet { get; set; }


        [JsonProperty]
        public string DisplaySales { get; set; }
    }


    [JsonObject(MemberSerialization.OptIn)]
    public class DisplayCompetitor
    {
        [JsonProperty]
        public string Branch { get; set; }
        [JsonProperty]
        public string Product { get; set; }
        [JsonProperty]
        public string Competitor { get; set; }
        [JsonProperty]
        public string LGShare { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class GetCompetitorData
    {
        [JsonProperty]
        public IEnumerable<DisplayCompetitor>List { get; set; }
    }

    /// <summary>
    /// FluentValidation Validator 
    /// </summary>
    public class DisplayModelValidator : AbstractValidator<DisplayReview>
    {
        public DisplayModelValidator()
        {
            RuleFor(x => x.userId).NotEmpty().WithMessage("UserId can't be blank")
                .Length(0, 100).WithMessage("UserId length can't be more than 100 ");

            RuleFor(x => x.ModelId).NotEmpty().WithMessage("ModelId can't be blank");
        }
    }


    public class DisplayCompetitorModelValidator : AbstractValidator<CompetitorDisplay>
    {
        public DisplayCompetitorModelValidator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("UserId can't be blank")
              .Length(0, 100).WithMessage("UserId length can't be more than 100 ");

            RuleFor(x => x.DisplaySales).NotEmpty().WithMessage("Display Sales can't be blank")
                .Length(0, 100).WithMessage("Display Sales length can't be more than 100 ");
        }
    }
} 