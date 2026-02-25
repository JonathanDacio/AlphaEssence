using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Application.Dtos;

public class CriarPedidoRequest
{
    [Required]
    public string Endereco { get; set; } = string.Empty;

    [Required]
    public string Numero { get; set; } = string.Empty;

    [Required]
    public string Cep { get; set; } = string.Empty;

    [Required]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    public string Estado { get; set; } = string.Empty;

    [Required]
    public string MetodoPagamento { get; set; } = string.Empty;

    [Required, MinLength(1)]
    public List<PedidoItemRequest> Itens { get; set; } = [];
}

public class PedidoItemRequest
{
    [Required]
    public int ProdutoId { get; set; }

    [Required, Range(1, 999)]
    public int Quantidade { get; set; }
}

public class PedidoResponse
{
    public int Id { get; set; }
    public DateTime DataPedido { get; set; }
    public decimal Total { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string MetodoPagamento { get; set; } = string.Empty;
    public List<PedidoItemResponse> Itens { get; set; } = [];
}

public class PedidoItemResponse
{
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal Subtotal => Quantidade * PrecoUnitario;
}
