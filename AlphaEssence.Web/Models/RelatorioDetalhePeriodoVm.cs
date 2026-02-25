using System;
using System.Collections.Generic;

namespace AlphaEssence.Web.Models
{
    public class RelatorioDetalhePeriodoVm
    {
        public string Periodo { get; set; } = string.Empty; // "Dia", "Mes", "Ano"
        public string Label { get; set; } = string.Empty;   // "10h", "15", "Fev"
        public string DescricaoPeriodo { get; set; } = string.Empty; // "11 de Fevereiro de 2026 - 10h"
        public List<PedidoDetalheVm> Pedidos { get; set; } = new();
        public decimal TotalVendas { get; set; }
        public decimal TotalCusto { get; set; }
        public decimal TotalLucro { get; set; }
    }

    public class PedidoDetalheVm
    {
        public int PedidoId { get; set; }
        public DateTime DataPedido { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public string EmailUsuario { get; set; } = string.Empty;
        public List<ItemDetalheVm> Itens { get; set; } = new();
        public decimal TotalPedido { get; set; }
        public decimal CustoPedido { get; set; }
        public decimal LucroPedido { get; set; }
    }

    public class ItemDetalheVm
    {
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal CustoUnitario { get; set; }
        public decimal SubtotalVenda { get; set; }
        public decimal SubtotalCusto { get; set; }
        public decimal LucroItem { get; set; }
    }
}
