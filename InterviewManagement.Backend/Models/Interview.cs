using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public enum InterviewStatus
    {
        Scheduled = 1,
        InProgress = 2,
        Completed = 3,
        Cancelled = 4,
        Rescheduled = 5
    }

    public class Interview
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public JobApplication JobApplication { get; set; }
        public int InterviewerId { get; set; }
        public User Interviewer { get; set; }
        public int? HRId { get; set; }
        public User HR { get; set; }
        public InterviewStatus Status { get; set; } = InterviewStatus.Scheduled;
        public DateTime ScheduledDate { get; set; }
        public DateTime? ActualDate { get; set; }
        public string Location { get; set; } // Virtual or physical location
        public string MeetingLink { get; set; } // Video call link if virtual
        public int RoundNumber { get; set; } = 1;
        public string Feedback { get; set; }
        public int? Rating { get; set; } // 1-5
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<InterviewRound> InterviewRounds { get; set; } = new List<InterviewRound>();
        public ICollection<InterviewQuestion> InterviewQuestions { get; set; } = new List<InterviewQuestion>();
    }
}
