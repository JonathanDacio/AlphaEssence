namespace AlphaEssence.Domain.Entities
{
    /// <summary>Marca de suplementos/produtos para filtros e relatórios.</summary>
    public class Marca
    {
        /// <summary>Identificador único da marca.</summary>
        public int Id { get; set; }

        /// <summary>Nome comercial da marca (ex.: "AlphaEssence").</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Relacionamento 1:N com suplementos produzidos pela marca.</summary>
        public ICollection<Suplemento> Suplementos { get; set; } = new List<Suplemento>();
    }
}
