using System;

namespace InterviewManagement.Backend.DTOs
{
    public class CandidateProfileDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Resume { get; set; }
        public string LinkedInUrl { get; set; }
        public string CurrentCompany { get; set; }
        public string CurrentDesignation { get; set; }
        public int YearsOfExperience { get; set; }
        public string Skills { get; set; }
    }

    public class CreateCandidateProfileRequest
    {
        public string LinkedInUrl { get; set; }
        public string CurrentCompany { get; set; }
        public string CurrentDesignation { get; set; }
        public int YearsOfExperience { get; set; }
        public string Skills { get; set; }
    }

    public class UpdateCandidateProfileRequest
    {
        public string LinkedInUrl { get; set; }
        public string CurrentCompany { get; set; }
        public string CurrentDesignation { get; set; }
        public int YearsOfExperience { get; set; }
        public string Skills { get; set; }
    }
}
