using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.DTOs
{
    public class InterviewRoundDto
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public int RoundNumber { get; set; }
        public string Type { get; set; }
        public string Status { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string InterviewerName { get; set; }
        public string Feedback { get; set; }
        public int? Score { get; set; }
        public string Comments { get; set; }
        public List<InterviewQuestionDto> Questions { get; set; }
    }

    public class CreateInterviewRoundRequest
    {
        public int InterviewId { get; set; }
        public int RoundNumber { get; set; }
        public int Type { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string InterviewerName { get; set; }
    }

    public class UpdateInterviewRoundRequest
    {
        public int Status { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string Feedback { get; set; }
        public int? Score { get; set; }
        public string Comments { get; set; }
    }
}
