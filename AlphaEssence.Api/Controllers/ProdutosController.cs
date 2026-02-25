using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _produtoService;

    public ProdutosController(IProdutoService produtoService)
    {
        _produtoService = produtoService;
    }

    /// <summary>Lista todos os produtos (público).</summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
    public async Task<IActionResult> GetAll()
    {
        var produtos = await _produtoService.ObterTodosProdutosAsync();
        var response = produtos.Select(MapToResponse);
        return Ok(response);
    }

    /// <summary>Obtém produto por ID (público).</summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ProdutoResponse), 200)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> GetById(int id)
    {
        var produto = await _produtoService.ObterProdutoPorIdAsync(id);
        if (produto == null)
            return NotFound(new { message = $"Produto {id} não encontrado." });

        return Ok(MapToResponse(produto));
    }

    /// <summary>Filtra produtos por categoria (público).</summary>
    [HttpGet("categoria/{nome}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<ProdutoResponse>), 200)]
    public async Task<IActionResult> GetByCategoria(string nome)
    {
        var todos = await _produtoService.ObterTodosProdutosAsync();
        var filtrados = todos.Where(p =>
            p.Categoria.Equals(nome, StringComparison.OrdinalIgnoreCase));
        return Ok(filtrados.Select(MapToResponse));
    }

    /// <summary>Cria um novo produto (Admin).</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ProdutoResponse), 201)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Create([FromBody] CreateProdutoRequest request)
    {
        var produto = new Produto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            Preco = request.Preco,
            Custo = request.Custo,
            Categoria = request.Categoria,
            ImagemUrl = request.ImagemUrl,
            Beneficios = request.Beneficios
        };

        var criado = await _produtoService.CriarAsync(produto);
        return CreatedAtAction(nameof(GetById), new { id = criado.Id }, MapToResponse(criado));
    }

    /// <summary>Atualiza um produto existente (Admin).</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProdutoRequest request)
    {
        var produto = new Produto
        {
            Id = id,
            Nome = request.Nome,
            Descricao = request.Descricao,
            Preco = request.Preco,
            Custo = request.Custo,
            Categoria = request.Categoria,
            ImagemUrl = request.ImagemUrl,
            Beneficios = request.Beneficios
        };

        var ok = await _produtoService.AtualizarAsync(produto);
        if (!ok) return NotFound(new { message = $"Produto {id} não encontrado." });

        return NoContent();
    }

    /// <summary>Remove um produto (Admin).</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    [ProducesResponseType(403)]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _produtoService.RemoverAsync(id);
        if (!ok) return NotFound(new { message = $"Produto {id} não encontrado." });

        return NoContent();
    }

    private static ProdutoResponse MapToResponse(Produto p) => new()
    {
        Id = p.Id,
        Nome = p.Nome,
        Descricao = p.Descricao,
        ImagemUrl = p.ImagemUrl,
        Preco = p.Preco,
        PrecoPix = p.PrecoPix,
        TextoParcelas = p.TextoParcelas,
        Avaliacao = p.Avaliacao,
        Categoria = p.Categoria,
        Beneficios = p.Beneficios
    };
}
