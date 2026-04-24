using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public enum RoundStatus
    {
        Pending = 1,
        Cleared = 2,
        Failed = 3,
        OnHold = 4
    }

    public enum RoundType
    {
        PhoneScreen = 1,
        TechnicalRound = 2,
        ManagementRound = 3,
        HRRound = 4,
        GroupDiscussion = 5,
        FinalRound = 6
    }

    public class InterviewRound
    {
        public int Id { get; set; }
        public int InterviewId { get; set; }
        public Interview Interview { get; set; }
        public int RoundNumber { get; set; }
        public RoundType Type { get; set; }
        public RoundStatus Status { get; set; } = RoundStatus.Pending;
        public DateTime ScheduledDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public string InterviewerName { get; set; }
        public string Feedback { get; set; }
        public int? Score { get; set; } // 0-100
        public string Comments { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<InterviewQuestion> Questions { get; set; } = new List<InterviewQuestion>();
    }
}
