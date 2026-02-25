using System.Collections.Generic;

namespace AlphaEssence.Web.Models
{
    public class RelatorioFinanceiroVm
    {
        public string Periodo { get; set; } = "Dia"; // Dia, Mes, Ano
        public List<string> Labels { get; set; } = new List<string>();
        public List<decimal> DadosLucro { get; set; } = new List<decimal>();
        public List<decimal> DadosVendas { get; set; } = new List<decimal>();
        public List<decimal> DadosCusto { get; set; } = new List<decimal>();
        
        public decimal TotalLucroPeriodo { get; set; }
    }
}
