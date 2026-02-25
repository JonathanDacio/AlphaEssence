using System;
using System.Collections.Generic;

namespace AlphaEssence.Application.Dtos
{
    public class OrderItem
    {
        public int ProdutoId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal => PrecoUnitario * Quantidade;
    }

    public class OrderRecord
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public decimal Total { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string MetodoPagamento { get; set; } = string.Empty;
    }
}
