using System;

namespace InterviewManagement.Backend.DTOs
{
    public class OfferDocumentDto
    {
        public int Id { get; set; }
        public int JobApplicationId { get; set; }
        public string DocumentName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string DocumentType { get; set; }
        public DateTime UploadedDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsAccepted { get; set; }
        public DateTime? AcceptedDate { get; set; }
    }

    public class CreateOfferDocumentRequest
    {
        public int JobApplicationId { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class UpdateOfferDocumentRequest
    {
        public string DocumentName { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
}
