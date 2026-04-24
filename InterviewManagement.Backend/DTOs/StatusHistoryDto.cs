using System;

namespace InterviewManagement.Backend.DTOs
{
    public class StatusHistoryDto
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public string PreviousStatus { get; set; }
        public string NewStatus { get; set; }
        public string Remarks { get; set; }
        public string ChangedByName { get; set; }
        public DateTime ChangedAt { get; set; }
    }

    public class CreateStatusHistoryRequest
    {
        public int JobApplicationId { get; set; }
        public int PreviousStatus { get; set; }
        public int NewStatus { get; set; }
        public string Remarks { get; set; }
    }
}
