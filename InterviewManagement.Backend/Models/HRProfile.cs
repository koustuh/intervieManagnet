using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.Models
{
    public class HRProfile
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
        public string Department { get; set; }
        public string LinkedInUrl { get; set; }
        public string Designation { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Interview> InterviewsManaged { get; set; } = new List<Interview>();
    }
}
