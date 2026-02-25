namespace AlphaEssence.Application.Dtos;

public class PainelUserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime DateBirth { get; set; }
    public bool IsDeleted { get; set; }
}

public class PainelLoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class PainelCreateUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class PainelUpdateUserRequest
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? Password { get; set; }
}

public class PainelCategoriaDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Imagem { get; set; }
    public string? Descricao { get; set; }
}

public class CategoryStatDto
{
    public string Categoria { get; set; } = string.Empty;
    public int Qty { get; set; }
}

public class SaleStatDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Vendas { get; set; }
    public decimal Custo { get; set; }
    public int Period { get; set; }
}
