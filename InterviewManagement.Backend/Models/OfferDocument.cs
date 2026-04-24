using System;

namespace InterviewManagement.Backend.Models
{
    public class OfferDocument
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public JobApplication JobApplication { get; set; }
        public string DocumentName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; } // PDF, Word, etc.
        public long FileSize { get; set; }
        public string DocumentType { get; set; } // Offer Letter, Contract, etc.
        public DateTime UploadedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }
        public bool IsAccepted { get; set; } = false;
        public DateTime? AcceptedDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
