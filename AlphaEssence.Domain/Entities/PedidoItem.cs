using System;

namespace AlphaEssence.Domain.Entities
{
    public class PedidoItem
    {
        public int Id { get; set; }

        public int PedidoId { get; set; }
        public Pedido Pedido { get; set; } = null!;

        public int ProdutoId { get; set; }
        // Não criamos FK forte para Produto, pois o produto pode ser deletado, 
        // mas o histórico deve permanecer. Apenas guardamos o ID e o snapshot do nome/preço.

        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
    }
}
