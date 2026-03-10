using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LG_CustomerModel.Feedback
{
    public class Question
    {
        public int QuestionId {  get; set; }
        public string QuestionText { get; set; }
        public int QuestionType { get; set; }
        public bool IsRequired {  get; set; }
        public List<QuestionOption> QuestionOptions { get; set; }
    }

    public class QuestionOption
    {
        public int OptionId {  get; set; }
        public int QuestionId { get; set; }
        public string OptionText { get; set; }
    }

    public class Feedback
    {
        public int FeedbackId {  get; set; }
        public int UserId {  get; set; }
        public DateTime SubmissionDate { get; set; }
        public string FeedExp { get; set; }
        public long ProductId { get; set; } 
        public string ServiceTicketNumber { get; set; }
        public string AmcRefNumber { get; set; }
        public List<FeedbackDetail> FeedbackDetails { get; set; }
    }

    public class FeedbackDetail
    {
        public int FeedbackDetailId {  get; set; }
        public int FeedbackId { get; set; }
        public int QuestionId { get; set; }
        public string AnswerText { get; set; }
    }
}
