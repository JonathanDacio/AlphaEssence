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
    public class DbPermissionService : IPermissionService
    {
        private readonly AlphaEssenceContext _context;

        public DbPermissionService(AlphaEssenceContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PermissionSetting>> GetAllAsync()
        {
            return await _context.PermissionSettings.ToListAsync();
        }

        public async Task<PermissionSetting?> GetByKeyAsync(string key)
        {
            return await _context.PermissionSettings.FirstOrDefaultAsync(x => x.Key == key);
        }

        public async Task<bool> SaveAsync(PermissionSetting setting)
        {
            var existing = await _context.PermissionSettings.FirstOrDefaultAsync(x => x.Key == setting.Key);
            if (existing == null)
            {
                await _context.PermissionSettings.AddAsync(setting);
            }
            else
            {
                existing.CanViewRoles = setting.CanViewRoles;
                existing.CanEditRoles = setting.CanEditRoles;
                _context.PermissionSettings.Update(existing);
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateRolesAsync(string key, IEnumerable<string> canView, IEnumerable<string> canEdit)
        {
            var existing = await _context.PermissionSettings.FirstOrDefaultAsync(x => x.Key == key);
            if (existing == null) return false;

            existing.CanViewRoles = canView.Distinct().ToList();
            existing.CanEditRoles = canEdit.Distinct().ToList();
            
            _context.PermissionSettings.Update(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public bool IsAllowed(string key, string role, bool edit = false)
        {
            // Note: This matches the synchronous signature of the interface.
            //Ideally this should be async, but we must stick to the interface.
            // Using .Result is risky but necessary to keep contract, or we change interface (User said keep contracts).
            // Better approach: Cache simple permissions or use scoped DbContext properly. 
            // Since this is scoped service, we can do sync call if strictly needed, but EF Core sync methods should be used.
            
            var s = _context.PermissionSettings.FirstOrDefault(x => x.Key == key);
            if (s == null) return false;
            
            var list = edit ? s.CanEditRoles : s.CanViewRoles;
            return list.Any(r => string.Equals(r, role, StringComparison.OrdinalIgnoreCase));
        }
    }
}
