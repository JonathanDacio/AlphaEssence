using System.Security.Claims;
using AlphaEssence.Application.Dtos;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlphaEssence.Web.Controllers.Api;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProdutoService _produtoService;

    public PedidosController(IPedidoRepository pedidoRepository, IProdutoService produtoService)
    {
        _pedidoRepository = pedidoRepository;
        _produtoService = produtoService;
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    /// <summary>Cria um novo pedido (autenticado).</summary>
    [HttpPost]
    [ProducesResponseType(typeof(PedidoResponse), 201)]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Create([FromBody] CriarPedidoRequest request)
    {
        var userId = GetUserId();

        var pedido = new Pedido
        {
            UserId = userId,
            Endereco = request.Endereco,
            Numero = request.Numero,
            Cep = request.Cep,
            Cidade = request.Cidade,
            Estado = request.Estado,
            MetodoPagamento = request.MetodoPagamento,
            DataPedido = DateTime.UtcNow,
            Status = "Pendente"
        };

        decimal total = 0;
        foreach (var item in request.Itens)
        {
            var produto = await _produtoService.ObterProdutoPorIdAsync(item.ProdutoId);
            if (produto == null)
                return BadRequest(new { message = $"Produto {item.ProdutoId} não encontrado." });

            var pedidoItem = new PedidoItem
            {
                ProdutoId = item.ProdutoId,
                NomeProduto = produto.Nome,
                Quantidade = item.Quantidade,
                PrecoUnitario = produto.PrecoPix
            };

            total += pedidoItem.PrecoUnitario * pedidoItem.Quantidade;
            pedido.Itens.Add(pedidoItem);
        }

        pedido.Total = total;
        await _pedidoRepository.AddAsync(pedido);
        await _pedidoRepository.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, MapToResponse(pedido));
    }

    /// <summary>Histórico de pedidos do usuário logado.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<PedidoResponse>), 200)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var pedidos = await _pedidoRepository.ListarPorUsuarioAsync(userId);

        return Ok(pedidos.Select(MapToResponse));
    }

    /// <summary>Detalhe de um pedido do usuário logado.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PedidoResponse), 200)]
    [ProducesResponseType(404)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();
        var pedido = await _pedidoRepository.ObterPorIdAsync(id);

        if (pedido == null || pedido.UserId != userId)
            return NotFound(new { message = "Pedido não encontrado." });

        return Ok(MapToResponse(pedido));
    }

    private static PedidoResponse MapToResponse(Pedido p) => new()
    {
        Id = p.Id,
        DataPedido = p.DataPedido,
        Total = p.Total,
        Status = p.Status,
        Endereco = $"{p.Endereco}, {p.Numero} - {p.Cidade}/{p.Estado} - CEP {p.Cep}",
        MetodoPagamento = p.MetodoPagamento,
        Itens = p.Itens.Select(i => new PedidoItemResponse
        {
            ProdutoId = i.ProdutoId,
            NomeProduto = i.NomeProduto,
            Quantidade = i.Quantidade,
            PrecoUnitario = i.PrecoUnitario
        }).ToList()
    };
}
