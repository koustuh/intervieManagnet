using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public enum CompanyType
    {
        MNC = 1,
        Startup = 2,
        Enterprise = 3,
        SME = 4,
        Government = 5
    }

    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public CompanyType Type { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string Logo { get; set; } // File path/URL
        public string Description { get; set; }
        public double Rating { get; set; } = 0;
        public string Pros { get; set; } // JSON or comma-separated
        public string Cons { get; set; } // JSON or comma-separated
        public string HeadquartersLocation { get; set; }
        public int EmployeeCount { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<User> Employees { get; set; } = new List<User>();
        public ICollection<JobApplication> JobApplications { get; set; } = new List<JobApplication>();
    }
}
