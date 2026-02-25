using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Web.Controllers.Api;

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
    [AllowAnonymous]
    public async Task<IActionResult> GetAllPainel()
    {
        var categorias = await _repository.ListarTodasAsync();
        var response = categorias.Select(c => new PainelCategoriaDto
        {
            Id = c.Id,
            Nome = c.Nome,
            Imagem = c.Imagem,
            Descricao = c.Descricao
        });

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var cat = await _repository.ObterPorIdAsync(id);
        if (cat == null) return NotFound();

        return Ok(new PainelCategoriaDto
        {
            Id = cat.Id,
            Nome = cat.Nome,
            Imagem = cat.Imagem,
            Descricao = cat.Descricao
        });
    }

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] PainelCategoriaDto dto)
    {
        var cat = new Categoria
        {
            Nome = dto.Nome,
            Imagem = dto.Imagem,
            Descricao = dto.Descricao ?? "Categoría Geral"
        };

        var criada = await _repository.CriarAsync(cat);
        dto.Id = criada.Id;

        return CreatedAtAction(nameof(GetById), new { id = criada.Id }, dto);
    }

    [HttpPut("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Update(int id, [FromBody] PainelCategoriaDto dto)
    {
        var existing = await _repository.ObterPorIdAsync(id);
        if (existing == null) return NotFound();

        // Build a detached entity so the repository doesn't conflict with EF tracking
        var updated = new Categoria
        {
            Id = id,
            Nome = dto.Nome,
            Imagem = dto.Imagem ?? existing.Imagem,
            Descricao = !string.IsNullOrEmpty(dto.Descricao) ? dto.Descricao : existing.Descricao
        };

        var ok = await _repository.AtualizarAsync(updated);
        if (!ok) return BadRequest("Erro ao atualizar categoria.");

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _repository.RemoverAsync(id);
        if (!ok) return NotFound();

        return NoContent();
    }

    /// <summary>Estatísticas: contagem de produtos por categoria.</summary>
    [HttpGet("stats")]
    [AllowAnonymous]
    public async Task<IActionResult> Stats()
    {
        var stats = await _vendasService.ObterEstatisticasPorCategoriaAsync();
        return Ok(stats);
    }
}
