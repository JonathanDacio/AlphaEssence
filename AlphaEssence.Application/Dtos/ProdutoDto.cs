using System.Collections.Generic;

namespace AlphaEssence.Application.Dtos
{
    /// <summary>DTO de Produto para integração entre camadas.</summary>
    public class ProdutoDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string ImagemUrl { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public string TextoParcelas { get; set; } = string.Empty;
        public decimal PrecoPix { get; set; }
        public int Avaliacao { get; set; }

        public string Categoria { get; set; } = string.Empty;
        public List<string> Beneficios { get; set; } = new();
        public List<ProdutoVariacaoDto> Variacoes { get; set; } = new();
    }

    /// <summary>DTO de variação de produto com imagens.</summary>
    public class ProdutoVariacaoDto
    {
        public string Nome { get; set; } = string.Empty;
        public List<string> Imagens { get; set; } = new();
    }
}
