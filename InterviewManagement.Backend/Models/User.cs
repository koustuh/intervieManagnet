using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public enum UserRole
    {
        Candidate = 1,
        HR = 2,
        Admin = 3,
        SuperAdmin = 4
    }

    public class User
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string PhoneNumber { get; set; }
        public UserRole Role { get; set; }
        public int? CompanyId { get; set; }
        public Company Company { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLogin { get; set; }

        // Navigation properties
        public CandidateProfile CandidateProfile { get; set; }
        public HRProfile HRProfile { get; set; }
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
        public ICollection<Interview> InterviewsAsInterviewer { get; set; } = new List<Interview>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}
