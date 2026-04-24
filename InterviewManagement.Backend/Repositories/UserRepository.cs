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
    public interface IUserRepository : IRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
        Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role);
        Task<IEnumerable<User>> GetCompanyEmployeesAsync(int companyId);
        Task<PagedResult<User>> GetUsersPaginatedAsync(int pageNumber, int pageSize, UserRole? roleFilter = null);
    }

    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet
                .Include(u => u.CandidateProfile)
                .Include(u => u.HRProfile)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<User>> GetUsersByRoleAsync(UserRole role)
        {
            return await _dbSet
                .Where(u => u.Role == role)
                .ToListAsync();
        }

        public async Task<IEnumerable<User>> GetCompanyEmployeesAsync(int companyId)
        {
            return await _dbSet
                .Where(u => u.CompanyId == companyId)
                .ToListAsync();
        }

        public async Task<PagedResult<User>> GetUsersPaginatedAsync(int pageNumber, int pageSize, UserRole? roleFilter = null)
        {
            var query = _dbSet.AsQueryable();

            if (roleFilter.HasValue)
            {
                query = query.Where(u => u.Role == roleFilter);
            }

            var totalRecords = await query.CountAsync();
            var users = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<User>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = totalRecords,
                TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                Data = users
            };
        }
    }
}
