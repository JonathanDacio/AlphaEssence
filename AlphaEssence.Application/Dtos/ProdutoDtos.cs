using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Application.Dtos;

public class ProdutoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string ImagemUrl { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public decimal PrecoPix { get; set; }
    public decimal Custo { get; set; }
    public int Estoque { get; set; }
    public string TextoParcelas { get; set; } = string.Empty;
    public int Avaliacao { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public List<string> Beneficios { get; set; } = [];
}

public class CreateProdutoRequest
{
    [Required, StringLength(200)]
    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    [Required, Range(0.01, 99999)]
    public decimal Preco { get; set; }

    [Range(0, 99999)]
    public decimal Custo { get; set; }

    public string Categoria { get; set; } = string.Empty;
    public string ImagemUrl { get; set; } = string.Empty;
    public List<string> Beneficios { get; set; } = [];
}

public class UpdateProdutoRequest
{
    [Required, StringLength(200)]
    public string Nome { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    [Required, Range(0.01, 99999)]
    public decimal Preco { get; set; }

    public decimal Custo { get; set; }
    public int Estoque { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string ImagemUrl { get; set; } = string.Empty;
    public List<string> Beneficios { get; set; } = [];
}
