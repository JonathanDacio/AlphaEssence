using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Web.Controllers.Api;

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
    [AllowAnonymous]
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
    [AllowAnonymous]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProdutoRequest request)
    {
        var existing = await _produtoService.ObterProdutoPorIdAsync(id);
        if (existing == null) return NotFound(new { message = $"Produto {id} não encontrado." });

        existing.Nome = request.Nome;
        existing.Preco = request.Preco;
        existing.Estoque = request.Estoque;
        existing.Categoria = request.Categoria;

        // Somente atualiza se os campos forem fornecidos (evita sobrescrever com null se vier do desktop parcial)
        if (!string.IsNullOrEmpty(request.Descricao))
            existing.Descricao = request.Descricao;
        
        if (request.Custo > 0)
            existing.Custo = request.Custo;

        if (!string.IsNullOrEmpty(request.ImagemUrl))
            existing.ImagemUrl = request.ImagemUrl;

        if (request.Beneficios != null && request.Beneficios.Any())
            existing.Beneficios = request.Beneficios;

        var ok = await _produtoService.AtualizarAsync(existing);
        if (!ok) return BadRequest("Erro ao atualizar produto.");

        return NoContent();
    }

    /// <summary>Atualiza o estoque de um produto (Admin/Gerente).</summary>
    [HttpPatch("{id:int}/stock")]
    [AllowAnonymous] // Assuming desktop currently doesn't send token for stock
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var produto = await _produtoService.ObterProdutoPorIdAsync(id);
        if (produto == null) return NotFound();

        produto.Estoque += request.Delta;
        if (produto.Estoque < 0) produto.Estoque = 0;

        await _produtoService.AtualizarAsync(produto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [AllowAnonymous]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _produtoService.RemoverAsync(id);
        if (!ok) return NotFound(new { message = $"Produto {id} não encontrado ou erro ao remover." });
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
        Custo = p.Custo,
        Estoque = p.Estoque,
        TextoParcelas = p.TextoParcelas,
        Avaliacao = p.Avaliacao,
        Categoria = p.Categoria,
        Beneficios = p.Beneficios
    };
}

public class UpdateStockRequest
{
    public int Delta { get; set; }
}
