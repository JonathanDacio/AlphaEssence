using AlphaEssence.Application.Dtos;
using AlphaEssence.Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlphaEssence.Web.Controllers.Api;

[ApiController]
[Route("api/usuarios")]
[Route("api/users")]
[Produces("application/json")]
[AllowAnonymous]
public class UsuariosController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsuariosController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
    }

    /// <summary>Login simplificado para o painel (retorna UserDto sem JWT).</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] PainelLoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, false);
        if (!result.Succeeded)
            return Unauthorized(new { message = "Email ou senha inválidos." });

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new PainelUserDto
        {
            Id = user.Id,
            Name = user.Nome,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "User",
            DateBirth = user.DateBirth ?? DateTime.MinValue,
            IsDeleted = user.IsDeleted
        });
    }

    /// <summary>Lista usuários filtrados por status.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] bool isDeleted = false)
    {
        var users = await _userManager.Users
            .Where(u => u.IsDeleted == isDeleted)
            .ToListAsync();

        var result = new List<PainelUserDto>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            result.Add(new PainelUserDto
            {
                Id = user.Id,
                Name = user.Nome,
                Email = user.Email!,
                Role = roles.FirstOrDefault() ?? "User",
                DateBirth = user.DateBirth ?? DateTime.MinValue,
                IsDeleted = user.IsDeleted
            });
        }

        return Ok(result);
    }

    /// <summary>Obtém um usuário por ID.</summary>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new PainelUserDto
        {
            Id = user.Id,
            Name = user.Nome,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "User",
            DateBirth = user.DateBirth ?? DateTime.MinValue,
            IsDeleted = user.IsDeleted
        });
    }

    /// <summary>Lista todas as roles disponíveis.</summary>
    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        return Ok(roles);
    }

    /// <summary>Cria um novo usuário.</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PainelCreateUserRequest request)
    {
        var user = new AppUser
        {
            UserName = request.Email,
            Email = request.Email,
            Nome = request.Name,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(new { errors = result.Errors.Select(e => e.Description) });

        if (!string.IsNullOrEmpty(request.Role))
            await _userManager.AddToRoleAsync(user, request.Role);

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new PainelUserDto
        {
            Id = user.Id,
            Name = user.Nome,
            Email = user.Email!,
            Role = roles.FirstOrDefault() ?? "User",
            DateBirth = user.DateBirth ?? DateTime.MinValue,
            IsDeleted = user.IsDeleted
        });
    }

    /// <summary>Atualiza um usuário existente.</summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] PainelUpdateUserRequest request)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        user.Nome = request.Name;
        user.Email = request.Email;
        user.UserName = request.Email;

        var updateResult = await _userManager.UpdateAsync(user);
        if (!updateResult.Succeeded)
            return BadRequest(new { errors = updateResult.Errors.Select(e => e.Description) });

        // Update role
        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
            await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (!string.IsNullOrEmpty(request.Role))
            await _userManager.AddToRoleAsync(user, request.Role);

        // Update password if provided
        if (!string.IsNullOrEmpty(request.Password))
        {
            user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, request.Password);
            var passwordUpdateResult = await _userManager.UpdateAsync(user);
            if (!passwordUpdateResult.Succeeded)
                return BadRequest(new { errors = passwordUpdateResult.Errors.Select(e => e.Description) });
            await _userManager.UpdateSecurityStampAsync(user);
        }

        return NoContent();
    }

    /// <summary>Soft-delete de um usuário.</summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        user.IsDeleted = true;
        await _userManager.UpdateAsync(user);
        return NoContent();
    }

    /// <summary>Restaura um usuário excluído.</summary>
    [HttpPatch("{id}/restore")]
    public async Task<IActionResult> Restore(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
            return NotFound();

        user.IsDeleted = false;
        await _userManager.UpdateAsync(user);
        return NoContent();
    }
}
