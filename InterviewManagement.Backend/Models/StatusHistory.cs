using System;

namespace InterviewManagement.Backend.Models
{
    public class StatusHistory
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public JobApplication JobApplication { get; set; }
        public ApplicationStatus PreviousStatus { get; set; }
        public ApplicationStatus NewStatus { get; set; }
        public string Remarks { get; set; }
        public int ChangedById { get; set; }
        public string ChangedByName { get; set; }
        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}
