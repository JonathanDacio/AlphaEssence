using System;

namespace AlphaEssence.Web.Models
{
    public class AdminDashboardVm
    {
        public decimal TotalVendas { get; set; }
        public decimal TotalCusto { get; set; }
        public decimal Lucro { get; set; }
        public int ProdutosVendidos { get; set; }
    }
}
