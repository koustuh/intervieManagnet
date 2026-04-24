using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.DTOs
{
    public class InterviewDto
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public int InterviewerId { get; set; }
        public int? HRId { get; set; }
        public string Status { get; set; }
        public DateTime ScheduledDate { get; set; }
        public DateTime? ActualDate { get; set; }
        public string Location { get; set; }
        public string MeetingLink { get; set; }
        public int RoundNumber { get; set; }
        public string Feedback { get; set; }
        public int? Rating { get; set; }
        public List<InterviewRoundDto> InterviewRounds { get; set; }
        public List<InterviewQuestionDto> InterviewQuestions { get; set; }
    }

    public class CreateInterviewRequest
    {
        public int JobApplicationId { get; set; }
        public int InterviewerId { get; set; }
        public int? HRId { get; set; }
        public DateTime ScheduledDate { get; set; }
        public string Location { get; set; }
        public string MeetingLink { get; set; }
        public int RoundNumber { get; set; }
    }

    public class UpdateInterviewRequest
    {
        public int Status { get; set; }
        public DateTime? ActualDate { get; set; }
        public string Feedback { get; set; }
        public int? Rating { get; set; }
    }
}
