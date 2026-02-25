using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Infrastructure.Services
{
    public class DbAuditService : IAuditService
    {
        private readonly AlphaEssenceContext _context;

        public DbAuditService(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AuditLogEntry entry)
        {
            if (entry.Timestamp == default) entry.Timestamp = DateTime.UtcNow;
            await _context.AuditLogs.AddAsync(entry);
            await _context.SaveChangesAsync();
        }

        public async Task ClearAsync()
        {
            // Truncate table or delete all. Safe mode: delete all.
            var all = await _context.AuditLogs.ToListAsync();
            _context.AuditLogs.RemoveRange(all);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<AuditLogEntry>> GetAllAsync()
        {
            var list = await _context.AuditLogs
                .OrderByDescending(x => x.Timestamp)
                .Take(1000) // Limit to last 1000 to prevent performance issues
                .ToListAsync();
            return list;
        }
    }
}
