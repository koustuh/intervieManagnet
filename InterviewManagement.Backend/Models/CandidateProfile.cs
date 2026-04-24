using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public class CandidateProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string Resume { get; set; } // File path/URL
        public string LinkedInUrl { get; set; }
        public string CurrentCompany { get; set; }
        public string CurrentDesignation { get; set; }
        public int YearsOfExperience { get; set; }
        public string Skills { get; set; } // JSON or comma-separated
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}
