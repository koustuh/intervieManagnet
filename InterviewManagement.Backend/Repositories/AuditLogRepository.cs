using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using InterviewManagement.Backend.Data;
using InterviewManagement.Backend.Models;

namespace InterviewManagement.Backend.Repositories
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(int userId);
        Task<IEnumerable<AuditLog>> GetAuditLogsByActionAsync(AuditAction action);
        Task<IEnumerable<AuditLog>> GetEntityAuditLogsAsync(string entityType, int entityId);
        Task<IEnumerable<AuditLog>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }

    public class AuditLogRepository : Repository<AuditLog>, IAuditLogRepository
    {
        public AuditLogRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AuditLog>> GetUserAuditLogsAsync(int userId)
        {
            return await _dbSet
                .Where(al => al.UserId == userId)
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByActionAsync(AuditAction action)
        {
            return await _dbSet
                .Where(al => al.Action == action)
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetEntityAuditLogsAsync(string entityType, int entityId)
        {
            return await _dbSet
                .Where(al => al.EntityType == entityType && al.EntityId == entityId)
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditLog>> GetAuditLogsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(al => al.CreatedAt >= startDate && al.CreatedAt <= endDate)
                .OrderByDescending(al => al.CreatedAt)
                .ToListAsync();
        }
    }
}
