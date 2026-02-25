using AlphaEssence.Application.Dtos;

namespace AlphaEssence.Application.Interfaces;

public interface IVendasService
{
    Task<List<SaleStatDto>> ObterEstatisticasVendasAsync(string period);
    Task<List<CategoryStatDto>> ObterEstatisticasPorCategoriaAsync();
}
