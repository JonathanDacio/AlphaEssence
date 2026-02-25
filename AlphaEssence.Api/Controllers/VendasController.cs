using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Api.Controllers;

/// <summary>Estatísticas de vendas para AlphaPainel.</summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class VendasController : ControllerBase
{
    private readonly IVendasService _vendasService;

    public VendasController(IVendasService vendasService)
    {
        _vendasService = vendasService;
    }

    /// <summary>Retorna estatísticas de vendas agrupadas por período.</summary>
    [HttpGet("stats")]
    public async Task<IActionResult> Stats([FromQuery] string period = "Mes")
    {
        var result = await _vendasService.ObterEstatisticasVendasAsync(period);
        return Ok(result);
    }
}
