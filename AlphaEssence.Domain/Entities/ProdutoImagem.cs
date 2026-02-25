using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AlphaEssence.Domain.Entities
{
    public class ProdutoImagem
    {
        public int Id { get; set; }

        public int SuplementoId { get; set; }

        [ForeignKey("SuplementoId")]
        public Suplemento Suplemento { get; set; } = null!;

        public byte[] Dados { get; set; } = Array.Empty<byte>();

        [StringLength(50)]
        public string ContentType { get; set; } = "image/jpeg";
    }
}
