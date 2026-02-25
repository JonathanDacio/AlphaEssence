using System;
using System.Collections.Generic;

namespace AlphaEssence.Domain.Entities
{
    public class Pedido
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;

        public DateTime DataPedido { get; set; } = DateTime.UtcNow;
        public decimal Total { get; set; }

        public string Endereco { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Cep { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        
        public string MetodoPagamento { get; set; } = string.Empty;
        public string Status { get; set; } = "Pendente"; // Pendente, Pago, Enviado, Entregue, Cancelado
        
        public List<PedidoItem> Itens { get; set; } = new();
    }
}
