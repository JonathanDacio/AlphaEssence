using System.ComponentModel.DataAnnotations;

namespace AlphaEssence.Web.Models
{
    public class RegisterVm
    {
        [Required]
        [StringLength(120)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(120)]
        public string Sobrenome { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(200)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        public string? Role { get; set; } // Optional for admin creation
    }
}
