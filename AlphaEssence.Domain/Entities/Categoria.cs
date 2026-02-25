namespace AlphaEssence.Domain.Entities
{
    /// <summary>Categoria de produtos/suplementos para agrupamento e consultas.</summary>
    public class Categoria
    {
        /// <summary>Identificador único da categoria no domínio/persistência.</summary>
        public int Id { get; set; }

        /// <summary>Nome curto e amigável para listagens e filtros.</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Descrição detalhada para páginas ou metadados.</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Imagem/ícone da categoria em base64.</summary>
        public string? Imagem { get; set; }

        /// <summary>Relacionamento 1:N com suplementos; permite navegação e carregamento relacionado.</summary>
        public ICollection<Suplemento> Suplementos { get; set; } = new List<Suplemento>();
    }
}