using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    public interface IAuditService
    {
        Task AddAsync(AuditLogEntry entry);
        Task ClearAsync();
        Task<IReadOnlyList<AuditLogEntry>> GetAllAsync();
    }
}
