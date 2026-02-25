using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaRepository _repository;
    private readonly IVendasService _vendasService;

    public CategoriasController(ICategoriaRepository repository, IVendasService vendasService)
    {
        _repository = repository;
        _vendasService = vendasService;
    }

    /// <summary>Lista todas as categorias (público).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<CategoriaResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var categorias = await _repository.ListarTodasAsync();
        var response = categorias.Select(c => new CategoriaResponse
        {
            Id = c.Id,
            Nome = c.Nome,
            Descricao = c.Descricao
        });

        return Ok(response);
    }

    /// <summary>Lista todas as categorias detalhadas para o painel.</summary>
    [HttpGet("painel")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetAllPainel()
    {
        var categorias = await _repository.ListarTodasAsync();
        var response = categorias.Select(c => new PainelCategoriaDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Imagem = c.Imagem
        });

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetById(int id)
    {
        var cat = await _repository.ObterPorIdAsync(id);
        if (cat == null) return NotFound();

        return Ok(new PainelCategoriaDto
        {
            Id = cat.Id,
            Nome = cat.Nome,
            Imagem = cat.Imagem
        });
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] PainelCategoriaDto dto)
    {
        var cat = new Categoria
        {
            Nome = dto.Nome,
            Imagem = dto.Imagem,
            Descricao = "Criada via API"
        };

        var criada = await _repository.CriarAsync(cat);
        dto.Id = criada.Id;

        return CreatedAtAction(nameof(GetById), new { id = criada.Id }, dto);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] PainelCategoriaDto dto)
    {
        var cat = new Categoria
        {
            Id = id,
            Nome = dto.Nome,
            Imagem = dto.Imagem,
            Descricao = "Atualizada via API"
        };

        var ok = await _repository.AtualizarAsync(cat);
        if (!ok) return NotFound();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _repository.RemoverAsync(id);
        if (!ok) return NotFound();

        return NoContent();
    }

    /// <summary>Estatísticas: contagem de produtos por categoria.</summary>
    [HttpGet("stats")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Stats()
    {
        var stats = await _vendasService.ObterEstatisticasPorCategoriaAsync();
        return Ok(stats);
    }
}
