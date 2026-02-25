using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Web.Models
{
    public class EstoqueVm
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string? ImagemUrl { get; set; }
        public string? Categoria { get; set; }
        
        [Display(Name = "Estoque Atual")]
        public int Estoque { get; set; }

        public decimal Preco { get; set; }
    }
}
