using System.Collections.Generic;
using System.Threading.Tasks;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Application.Interfaces
{
    public interface IPermissionService
    {
        Task<IEnumerable<PermissionSetting>> GetAllAsync();
        Task<PermissionSetting?> GetByKeyAsync(string key);
        Task<bool> SaveAsync(PermissionSetting setting);
        Task<bool> UpdateRolesAsync(string key, IEnumerable<string> canView, IEnumerable<string> canEdit);
        bool IsAllowed(string key, string role, bool edit = false);
    }
}
