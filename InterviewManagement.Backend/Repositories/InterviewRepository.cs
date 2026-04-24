using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InterviewManagement.Backend.Data;
using InterviewManagement.Backend.Models;

namespace InterviewManagement.Backend.Repositories
{
    public interface IInterviewRepository : IRepository<Interview>
    {
        Task<IEnumerable<Interview>> GetInterviewsByApplicationAsync(int applicationId);
        Task<IEnumerable<Interview>> GetInterviewsByInterviewerAsync(int interviewerId);
        Task<Interview> GetInterviewWithDetailsAsync(int interviewId);
        Task<IEnumerable<Interview>> GetUpcomingInterviewsAsync();
        Task<IEnumerable<Interview>> GetCompletedInterviewsAsync(int applicationId);
    }

    public class InterviewRepository : Repository<Interview>, IInterviewRepository
    {
        public InterviewRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Interview>> GetInterviewsByApplicationAsync(int applicationId)
        {
            return await _dbSet
                .Where(i => i.JobApplicationId == applicationId)
                .Include(i => i.Interviewer)
                .Include(i => i.HR)
                .Include(i => i.InterviewRounds)
                    .ThenInclude(ir => ir.Questions)
                .OrderByDescending(i => i.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Interview>> GetInterviewsByInterviewerAsync(int interviewerId)
        {
            return await _dbSet
                .Where(i => i.InterviewerId == interviewerId)
                .Include(i => i.JobApplication)
                    .ThenInclude(ja => ja.Candidate)
                .Include(i => i.InterviewRounds)
                .OrderByDescending(i => i.ScheduledDate)
                .ToListAsync();
        }

        public async Task<Interview> GetInterviewWithDetailsAsync(int interviewId)
        {
            return await _dbSet
                .Where(i => i.Id == interviewId)
                .Include(i => i.JobApplication)
                    .ThenInclude(ja => ja.Candidate)
                .Include(i => i.JobApplication)
                    .ThenInclude(ja => ja.Company)
                .Include(i => i.Interviewer)
                .Include(i => i.HR)
                .Include(i => i.InterviewRounds)
                    .ThenInclude(ir => ir.Questions)
                .Include(i => i.InterviewQuestions)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Interview>> GetUpcomingInterviewsAsync()
        {
            return await _dbSet
                .Where(i => i.ScheduledDate > DateTime.UtcNow && i.Status != InterviewStatus.Cancelled)
                .Include(i => i.JobApplication)
                    .ThenInclude(ja => ja.Candidate)
                .OrderBy(i => i.ScheduledDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Interview>> GetCompletedInterviewsAsync(int applicationId)
        {
            return await _dbSet
                .Where(i => i.JobApplicationId == applicationId && i.Status == InterviewStatus.Completed)
                .Include(i => i.InterviewRounds)
                .OrderByDescending(i => i.ActualDate)
                .ToListAsync();
        }
    }
}
