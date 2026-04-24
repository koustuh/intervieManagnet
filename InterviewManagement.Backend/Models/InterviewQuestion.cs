using System;

namespace InterviewManagement.Backend.Models
{
    public enum QuestionDifficulty
    {
        Easy = 1,
        Medium = 2,
        Hard = 3
    }

    public class InterviewQuestion
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public Interview Interview { get; set; }
        public int? InterviewRoundId { get; set; }
        public InterviewRound InterviewRound { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public QuestionDifficulty Difficulty { get; set; }
        public string Category { get; set; } // Technical, Behavioral, etc.
        public int SequenceNumber { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
