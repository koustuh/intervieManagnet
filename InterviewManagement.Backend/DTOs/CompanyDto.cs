using System;

namespace InterviewManagement.Backend.DTOs
{
    public class CompanyDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string Logo { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public string Pros { get; set; }
        public string Cons { get; set; }
        public string HeadquartersLocation { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class CreateCompanyRequest
    {
        public string Name { get; set; }
        public int Type { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string Logo { get; set; }
        public string Description { get; set; }
        public string Pros { get; set; }
        public string Cons { get; set; }
        public string HeadquartersLocation { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class UpdateCompanyRequest
    {
        public string Name { get; set; }
        public string Website { get; set; }
        public string LinkedInUrl { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }
        public string Pros { get; set; }
        public string Cons { get; set; }
        public string HeadquartersLocation { get; set; }
        public int EmployeeCount { get; set; }
    }
}
