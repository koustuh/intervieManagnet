using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InterviewManagement.Backend.Data;
using InterviewManagement.Backend.DTOs;
using InterviewManagement.Backend.Models;

namespace InterviewManagement.Backend.Repositories
{
    public interface IJobApplicationRepository : IRepository<JobApplication>
    {
        Task<IEnumerable<JobApplication>> GetCandidateApplicationsAsync(int candidateId);
        Task<IEnumerable<JobApplication>> GetCompanyApplicationsAsync(int companyId);
        Task<IEnumerable<JobApplication>> GetApplicationsByStatusAsync(ApplicationStatus status);
        Task<PagedResult<JobApplication>> GetApplicationsPaginatedAsync(int pageNumber, int pageSize, int? candidateId = null, int? companyId = null, ApplicationStatus? statusFilter = null);
        Task<JobApplication> GetApplicationWithDetailsAsync(int applicationId);
    }

    public class JobApplicationRepository : Repository<JobApplication>, IJobApplicationRepository
    {
        public JobApplicationRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<JobApplication>> GetCandidateApplicationsAsync(int candidateId)
        {
            return await _dbSet
                .Where(ja => ja.CandidateId == candidateId)
                .Include(ja => ja.Company)
                .Include(ja => ja.Interviews)
                .Include(ja => ja.StatusHistory)
                .OrderByDescending(ja => ja.AppliedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetCompanyApplicationsAsync(int companyId)
        {
            return await _dbSet
                .Where(ja => ja.CompanyId == companyId)
                .Include(ja => ja.Candidate)
                .Include(ja => ja.Interviews)
                .OrderByDescending(ja => ja.AppliedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetApplicationsByStatusAsync(ApplicationStatus status)
        {
            return await _dbSet
                .Where(ja => ja.Status == status)
                .Include(ja => ja.Candidate)
                .Include(ja => ja.Company)
                .ToListAsync();
        }

        public async Task<PagedResult<JobApplication>> GetApplicationsPaginatedAsync(int pageNumber, int pageSize, int? candidateId = null, int? companyId = null, ApplicationStatus? statusFilter = null)
        {
            var query = _dbSet.AsQueryable();

            if (candidateId.HasValue)
            {
                query = query.Where(ja => ja.CandidateId == candidateId);
            }

            if (companyId.HasValue)
            {
                query = query.Where(ja => ja.CompanyId == companyId);
            }

            if (statusFilter.HasValue)
            {
                query = query.Where(ja => ja.Status == statusFilter);
            }

            var totalRecords = await query.CountAsync();
            var applications = await query
                .Include(ja => ja.Company)
                .Include(ja => ja.Candidate)
                .Include(ja => ja.Interviews)
                .OrderByDescending(ja => ja.AppliedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<JobApplication>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                Data = applications
            };
        }

        public async Task<JobApplication> GetApplicationWithDetailsAsync(int applicationId)
        {
            return await _dbSet
                .Where(ja => ja.Id == applicationId)
                .Include(ja => ja.Candidate)
                .Include(ja => ja.Company)
                .Include(ja => ja.Interviews)
                    .ThenInclude(i => i.InterviewRounds)
                    .ThenInclude(ir => ir.Questions)
                .Include(ja => ja.OfferDocuments)
                .Include(ja => ja.StatusHistory)
                .FirstOrDefaultAsync();
        }
    }
}
