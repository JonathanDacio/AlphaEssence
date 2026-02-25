using System.Threading.Tasks;
using AlphaEssence.Application.DTOs;

namespace AlphaEssence.Application.Interfaces
{
    public interface ISettingsService
    {
        Task<GlobalSettingsVm> GetGlobalSettingsAsync();
        Task<bool> SaveGlobalSettingsAsync(GlobalSettingsVm settings);
    }
}
