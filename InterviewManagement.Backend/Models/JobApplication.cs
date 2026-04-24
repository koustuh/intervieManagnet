using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public enum ApplicationStatus
    {
        Applied = 1,
        Shortlisted = 2,
        Rejected = 3,
        InterviewInProgress = 4,
        OfferExtended = 5,
        Accepted = 6,
        Declined = 7,
        Withdrawn = 8
    }

    public enum JobType
    {
        FullTime = 1,
        PartTime = 2,
        Contract = 3,
        Internship = 4,
        Freelance = 5
    }

    public class JobApplication
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public CandidateProfile Candidate { get; set; }
        public int CompanyId { get; set; }
        public Company Company { get; set; }
        public string JobTitle { get; set; }
        public JobType JobType { get; set; }
        public string JobDescription { get; set; }
        public ApplicationStatus Status { get; set; } = ApplicationStatus.Applied;
        public DateTime AppliedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
        public string Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Interview> Interviews { get; set; } = new List<Interview>();
        public ICollection<StatusHistory> StatusHistory { get; set; } = new List<StatusHistory>();
        public ICollection<OfferDocument> OfferDocuments { get; set; } = new List<OfferDocument>();
    }
}
