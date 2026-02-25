namespace AlphaEssence.Infrastructure.Entities
{
    // Usuário simples para autenticação por cookie
    public class AppUser : Microsoft.AspNetCore.Identity.IdentityUser
    {
        public string Nome { get; set; } = string.Empty;
        // Email, Password, Id handled by IdentityUser
        
        public DateTime? DateBirth { get; set; }
        public DateTime DataCadastro { get; set; } = DateTime.Now;
        public bool IsDeleted { get; set; }

        // Custom properties
        public string? Endereco { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }
    }
}
