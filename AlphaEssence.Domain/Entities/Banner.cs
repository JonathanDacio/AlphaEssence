using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Domain.Entities
{
    public class Banner
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required]
        public string DesktopImageUrl { get; set; } = string.Empty;

        [Required]
        public string MobileImageUrl { get; set; } = string.Empty;

        public int Ordem { get; set; }

        public bool Ativo { get; set; } = true;
    }
}
