using System;
using System.Collections.Generic;

namespace InterviewManagement.Backend.DTOs
{
    public class JobApplicationDto
    {
        public int Id { get; set; }
        public int CandidateId { get; set; }
        public int CompanyId { get; set; }
        public string JobTitle { get; set; }
        public string JobType { get; set; }
        public string JobDescription { get; set; }
        public string Status { get; set; }
        public DateTime AppliedDate { get; set; }
        public string Notes { get; set; }
        public CompanyDto Company { get; set; }
        public List<InterviewDto> Interviews { get; set; }
        public List<StatusHistoryDto> StatusHistory { get; set; }
    }

    public class CreateJobApplicationRequest
    {
        public int CompanyId { get; set; }
        public string JobTitle { get; set; }
        public int JobType { get; set; }
        public string JobDescription { get; set; }
    }

    public class UpdateJobApplicationRequest
    {
        public string JobTitle { get; set; }
        public string JobDescription { get; set; }
        public int Status { get; set; }
        public string Notes { get; set; }
    }
}
