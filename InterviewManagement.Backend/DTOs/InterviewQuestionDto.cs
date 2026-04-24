using System;

namespace InterviewManagement.Backend.DTOs
{
    public class InterviewQuestionDto
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public int? InterviewRoundId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public string Difficulty { get; set; }
        public string Category { get; set; }
        public int SequenceNumber { get; set; }
        public string Notes { get; set; }
    }

    public class CreateInterviewQuestionRequest
    {
        public int InterviewId { get; set; }
        public int? InterviewRoundId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Difficulty { get; set; }
        public string Category { get; set; }
        public int SequenceNumber { get; set; }
        public string Notes { get; set; }
    }

    public class UpdateInterviewQuestionRequest
    {
        public string Question { get; set; }
        public string Answer { get; set; }
        public int Difficulty { get; set; }
        public string Category { get; set; }
        public int SequenceNumber { get; set; }
        public string Notes { get; set; }
    }
}
