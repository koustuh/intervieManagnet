using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InterviewManagement.Backend.Data;
using InterviewManagement.Backend.Models;

namespace InterviewManagement.Backend.Repositories
{
    public interface ICompanyRepository : IRepository<Company>
    {
        Task<Company> GetCompanyWithEmployeesAsync(int companyId);
        Task<IEnumerable<Company>> SearchCompaniesAsync(string searchTerm);
        Task<IEnumerable<Company>> GetCompaniesByTypeAsync(CompanyType type);
    }

    public class CompanyRepository : Repository<Company>, ICompanyRepository
    {
        public CompanyRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Company> GetCompanyWithEmployeesAsync(int companyId)
        {
            return await _dbSet
                .Where(c => c.Id == companyId)
                .Include(c => c.Employees)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Company>> SearchCompaniesAsync(string searchTerm)
        {
            return await _dbSet
                .Where(c => c.Name.Contains(searchTerm) || c.Website.Contains(searchTerm))
                .ToListAsync();
        }

        public async Task<IEnumerable<Company>> GetCompaniesByTypeAsync(CompanyType type)
        {
            return await _dbSet
                .Where(c => c.Type == type)
                .ToListAsync();
        }
    }
}
