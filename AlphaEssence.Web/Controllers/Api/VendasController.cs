using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AlphaEssence.Application.Interfaces;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace AlphaEssence.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Gerente")]
    [Produces("application/json")]
    public class VendasController : ControllerBase
    {
        private readonly IVendasService _vendasService;

        public VendasController(IVendasService vendasService)
        {
            _vendasService = vendasService;
        }

        [HttpGet("stats")]
        [AllowAnonymous]
        public async Task<IActionResult> GetStats([FromQuery] string period = "Mes")
        {
            var stats = await _vendasService.ObterEstatisticasVendasAsync(period);
            return Ok(stats);
        }
    }
}
