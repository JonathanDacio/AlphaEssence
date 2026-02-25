using System.Collections.Generic;

namespace AlphaEssence.Application.Dtos
{
    public class CheckoutItemDto
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }

    public class CheckoutRequest
    {
        public string UserId { get; set; } = string.Empty;
        public List<CheckoutItemDto> Itens { get; set; } = new();
        public decimal Total { get; set; }
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string MetodoPagamento { get; set; } = string.Empty;
    }

    public class CheckoutResult
    {
        public bool Sucesso { get; set; }
        public int PedidoId { get; set; }
        public string? MensagemErro { get; set; }
    }
}
