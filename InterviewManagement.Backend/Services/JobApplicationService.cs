using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InterviewManagement.Backend.DTOs;
using InterviewManagement.Backend.Models;
using InterviewManagement.Backend.Repositories;

namespace InterviewManagement.Backend.Services
{
    public interface IJobApplicationService
    {
        Task<JobApplicationDto> GetApplicationByIdAsync(int applicationId);
        Task<IEnumerable<JobApplicationDto>> GetCandidateApplicationsAsync(int candidateId);
        Task<IEnumerable<JobApplicationDto>> GetCompanyApplicationsAsync(int companyId);
        Task<JobApplicationDto> CreateApplicationAsync(int candidateId, CreateJobApplicationRequest request);
        Task<JobApplicationDto> UpdateApplicationAsync(int applicationId, UpdateJobApplicationRequest request);
        Task DeleteApplicationAsync(int applicationId);
        Task<PagedResult<JobApplicationDto>> GetApplicationsPaginatedAsync(int pageNumber, int pageSize, int? candidateId = null);
    }

    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _applicationRepository;
        private readonly IUserRepository _userRepository;

        public JobApplicationService(IJobApplicationRepository applicationRepository, IUserRepository userRepository)
        {
            _applicationRepository = applicationRepository;
            _userRepository = userRepository;
        }

        public async Task<JobApplicationDto> GetApplicationByIdAsync(int applicationId)
        {
            var application = await _applicationRepository.GetApplicationWithDetailsAsync(applicationId);
            if (application == null)
                throw new InvalidOperationException("Application not found");

            return MapToDto(application);
        }

        public async Task<IEnumerable<JobApplicationDto>> GetCandidateApplicationsAsync(int candidateId)
        {
            var applications = await _applicationRepository.GetCandidateApplicationsAsync(candidateId);
            return applications.Select(MapToDto);
        }

        public async Task<IEnumerable<JobApplicationDto>> GetCompanyApplicationsAsync(int companyId)
        {
            var applications = await _applicationRepository.GetCompanyApplicationsAsync(companyId);
            return applications.Select(MapToDto);
        }

        public async Task<JobApplicationDto> CreateApplicationAsync(int candidateId, CreateJobApplicationRequest request)
        {
            var candidate = await _userRepository.GetByIdAsync(candidateId);
            if (candidate?.CandidateProfile == null)
                throw new InvalidOperationException("Candidate not found");

            var application = new JobApplication
            {
                CandidateId = candidate.CandidateProfile.Id,
                CompanyId = request.CompanyId,
                JobTitle = request.JobTitle,
                JobType = (JobType)request.JobType,
                JobDescription = request.JobDescription,
                Status = ApplicationStatus.Applied,
                AppliedDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _applicationRepository.AddAsync(application);
            await _applicationRepository.SaveChangesAsync();

            return MapToDto(application);
        }

        public async Task<JobApplicationDto> UpdateApplicationAsync(int applicationId, UpdateJobApplicationRequest request)
        {
            var application = await _applicationRepository.GetByIdAsync(applicationId);
            if (application == null)
                throw new InvalidOperationException("Application not found");

            application.JobTitle = request.JobTitle;
            application.JobDescription = request.JobDescription;
            application.Status = (ApplicationStatus)request.Status;
            application.Notes = request.Notes;
            application.UpdatedAt = DateTime.UtcNow;

            _applicationRepository.Update(application);
            await _applicationRepository.SaveChangesAsync();

            return MapToDto(application);
        }

        public async Task DeleteApplicationAsync(int applicationId)
        {
            var application = await _applicationRepository.GetByIdAsync(applicationId);
            if (application == null)
                throw new InvalidOperationException("Application not found");

            _applicationRepository.Delete(application);
            await _applicationRepository.SaveChangesAsync();
        }

        public async Task<PagedResult<JobApplicationDto>> GetApplicationsPaginatedAsync(int pageNumber, int pageSize, int? candidateId = null)
        {
            var result = await _applicationRepository.GetApplicationsPaginatedAsync(pageNumber, pageSize, candidateId);
            return new PagedResult<JobApplicationDto>
            {
                PageNumber = result.PageNumber,
                PageSize = result.PageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = result.TotalPages,
                Data = result.Data.Select(MapToDto).ToList()
            };
        }

        private JobApplicationDto MapToDto(JobApplication application)
        {
            return new JobApplicationDto
            {
                Id = application.Id,
                CandidateId = application.CandidateId,
                CompanyId = application.CompanyId,
                JobTitle = application.JobTitle,
                JobType = application.JobType.ToString(),
                JobDescription = application.JobDescription,
                Status = application.Status.ToString(),
                AppliedDate = application.AppliedDate,
                Notes = application.Notes,
                Company = application.Company != null ? new CompanyDto
                {
                    Id = application.Company.Id,
                    Name = application.Company.Name,
                    Type = application.Company.Type.ToString(),
                    Website = application.Company.Website,
                    Rating = application.Company.Rating
                } : null,
                Interviews = application.Interviews?.Select(i => new InterviewDto
                {
                    Id = i.Id,
                    Status = i.Status.ToString(),
                    ScheduledDate = i.ScheduledDate,
                    RoundNumber = i.RoundNumber
                }).ToList(),
                StatusHistory = application.StatusHistory?.Select(sh => new StatusHistoryDto
                {
                    Id = sh.Id,
                    NewStatus = sh.NewStatus.ToString(),
                    ChangedAt = sh.ChangedAt
                }).ToList()
            };
        }
    }
}
