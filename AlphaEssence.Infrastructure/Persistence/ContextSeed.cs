using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AlphaEssence.Infrastructure.Entities;
using AlphaEssence.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using AlphaEssence.Infrastructure.Persistence;

namespace AlphaEssence.Infrastructure.Persistence
{
    public static class ContextSeed
    {
        public static async Task SeedRolesAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Check and create Roles
            string[] roles = { "Administrador", "Gerente", "Usuario" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var allPermissions = new[] {
                AlphaEssence.Application.Constants.Permissions.ProdutosView, AlphaEssence.Application.Constants.Permissions.ProdutosCreate, AlphaEssence.Application.Constants.Permissions.ProdutosEdit, AlphaEssence.Application.Constants.Permissions.ProdutosDelete,
                AlphaEssence.Application.Constants.Permissions.CategoriasView, AlphaEssence.Application.Constants.Permissions.CategoriasCreate, AlphaEssence.Application.Constants.Permissions.CategoriasEdit, AlphaEssence.Application.Constants.Permissions.CategoriasDelete,
                AlphaEssence.Application.Constants.Permissions.EstoqueView, AlphaEssence.Application.Constants.Permissions.EstoqueEdit,
                AlphaEssence.Application.Constants.Permissions.PromocoesView, AlphaEssence.Application.Constants.Permissions.PromocoesCreate, AlphaEssence.Application.Constants.Permissions.PromocoesEdit, AlphaEssence.Application.Constants.Permissions.PromocoesDelete,
                AlphaEssence.Application.Constants.Permissions.BannersView, AlphaEssence.Application.Constants.Permissions.BannersCreate, AlphaEssence.Application.Constants.Permissions.BannersEdit, AlphaEssence.Application.Constants.Permissions.BannersDelete,
                AlphaEssence.Application.Constants.Permissions.DashboardView, AlphaEssence.Application.Constants.Permissions.RelatoriosView,
                AlphaEssence.Application.Constants.Permissions.UsuariosView, AlphaEssence.Application.Constants.Permissions.UsuariosCreate, AlphaEssence.Application.Constants.Permissions.UsuariosEdit, AlphaEssence.Application.Constants.Permissions.UsuariosDelete,
                AlphaEssence.Application.Constants.Permissions.PermissoesGerenciar
            };

            var gerentePermissions = new[] {
                AlphaEssence.Application.Constants.Permissions.ProdutosView, AlphaEssence.Application.Constants.Permissions.ProdutosCreate, AlphaEssence.Application.Constants.Permissions.ProdutosEdit, AlphaEssence.Application.Constants.Permissions.ProdutosDelete,
                AlphaEssence.Application.Constants.Permissions.CategoriasView, AlphaEssence.Application.Constants.Permissions.CategoriasCreate, AlphaEssence.Application.Constants.Permissions.CategoriasEdit, AlphaEssence.Application.Constants.Permissions.CategoriasDelete,
                AlphaEssence.Application.Constants.Permissions.EstoqueView, AlphaEssence.Application.Constants.Permissions.EstoqueEdit,
                AlphaEssence.Application.Constants.Permissions.PromocoesView, AlphaEssence.Application.Constants.Permissions.PromocoesCreate, AlphaEssence.Application.Constants.Permissions.PromocoesEdit, AlphaEssence.Application.Constants.Permissions.PromocoesDelete,
                AlphaEssence.Application.Constants.Permissions.BannersView, AlphaEssence.Application.Constants.Permissions.BannersCreate, AlphaEssence.Application.Constants.Permissions.BannersEdit, AlphaEssence.Application.Constants.Permissions.BannersDelete,
                AlphaEssence.Application.Constants.Permissions.DashboardView, AlphaEssence.Application.Constants.Permissions.RelatoriosView
            };

            var adminRole = await roleManager.FindByNameAsync("Administrador");
            if (adminRole != null)
            {
                var currentClaims = await roleManager.GetClaimsAsync(adminRole);
                var existingPermissions = new HashSet<string>(currentClaims.Where(c => c.Type == "Permission").Select(c => c.Value));
                
                foreach (var p in allPermissions)
                {
                    if (!existingPermissions.Contains(p))
                        await roleManager.AddClaimAsync(adminRole, new System.Security.Claims.Claim("Permission", p));
                }
            }

            var gerenteRole = await roleManager.FindByNameAsync("Gerente");
            if (gerenteRole != null)
            {
                var currentClaims = await roleManager.GetClaimsAsync(gerenteRole);
                var existingPermissions = new HashSet<string>(currentClaims.Where(c => c.Type == "Permission").Select(c => c.Value));
                
                foreach (var p in gerentePermissions)
                {
                    if (!existingPermissions.Contains(p))
                        await roleManager.AddClaimAsync(gerenteRole, new System.Security.Claims.Claim("Permission", p));
                }
            }

            // Remove unwanted roles
            string[] rolesParaRemover = { "Admin", "User", "Manager" };
            foreach (var roleName in rolesParaRemover)
            {
                var role = await roleManager.FindByNameAsync(roleName);
                if (role != null)
                {
                    await roleManager.DeleteAsync(role);
                }
            }

            // Seed Admin (alpha.local)
            var adminUser = await userManager.FindByEmailAsync("admin@alpha.local");
            if (adminUser == null)
            {
                var admin = new AppUser
                {
                    UserName = "admin@alpha.local",
                    Email = "admin@alpha.local",
                    Nome = "Administrador Local",
                    EmailConfirmed = true,
                    DataCadastro = DateTime.UtcNow
                };
                await userManager.CreateAsync(admin, "Admin@1234");
                await userManager.AddToRoleAsync(admin, "Administrador");
            }

            // Seed Admin (alphaessence.com)
            var adminEssence = await userManager.FindByEmailAsync("admin@alphaessence.com");
            if (adminEssence == null)
            {
                var admin = new AppUser
                {
                    UserName = "admin@alphaessence.com",
                    Email = "admin@alphaessence.com",
                    Nome = "Administrador Essence",
                    EmailConfirmed = true,
                    DataCadastro = DateTime.UtcNow
                };
                await userManager.CreateAsync(admin, "Admin@1234");
                await userManager.AddToRoleAsync(admin, "Administrador");
            }

            // Seed Gerente
            var gerenteUser = await userManager.FindByEmailAsync("gerente@alpha.local");
            if (gerenteUser == null)
            {
                var gerente = new AppUser
                {
                    UserName = "gerente@alpha.local",
                    Email = "gerente@alpha.local",
                    Nome = "Gerente",
                    EmailConfirmed = true,
                    DataCadastro = new DateTime(2025, 01, 01)
                };
                await userManager.CreateAsync(gerente, "123456");
                await userManager.AddToRoleAsync(gerente, "Gerente");
            }

            // Seed Usuario
            var comonUser = await userManager.FindByEmailAsync("usuario@alpha.local");
            if (comonUser == null)
            {
                var usuario = new AppUser
                {
                    UserName = "usuario@alpha.local",
                    Email = "usuario@alpha.local",
                    Nome = "Usuário Comum",
                    EmailConfirmed = true,
                    DataCadastro = new DateTime(2025, 01, 01)
                };
                await userManager.CreateAsync(usuario, "123456");
                await userManager.AddToRoleAsync(usuario, "Usuario");
            }
        }
        public static async Task SeedPermissionsAsync(AlphaEssenceContext context)
        {
            if (!context.PermissionSettings.Any())
            {
                var permissions = new List<PermissionSetting>
                {
                    // PERMISSÕES ADMINISTRATIVAS
                    new PermissionSetting { Key = "Admin.Permissoes",  CanViewRoles = new(){"Administrador"}, CanEditRoles = new(){"Administrador"} },
                    new PermissionSetting { Key = "Admin.Contas",      CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador"} },
                    new PermissionSetting { Key = "Admin.Relatorios",  CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissionSetting { Key = "Admin.Configuracoes", CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissionSetting { Key = "Admin.Integracoes", CanViewRoles = new(){"Administrador"}, CanEditRoles = new(){"Administrador"} },
                    new PermissionSetting { Key = "Admin.Logs",        CanViewRoles = new(){}, CanEditRoles = new(){} },
                    new PermissionSetting { Key = "Admin.Cupons",      CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    
                    // PERMISSÕES DO GERENTE
                    new PermissionSetting { Key = "Gerente.Index",     CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissionSetting { Key = "Gerente.Produtos",  CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissionSetting { Key = "Gerente.Cupons",    CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissionSetting { Key = "Gerente.Banners",   CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                    new PermissionSetting { Key = "Gerente.Usuarios",  CanViewRoles = new(){"Administrador","Gerente"}, CanEditRoles = new(){"Administrador","Gerente"} },
                };

                await context.PermissionSettings.AddRangeAsync(permissions);
                await context.SaveChangesAsync();
            }
        }
        public static async Task SeedProductCostsAsync(AlphaEssenceContext context)
        {
            // Logic from update_custos.sql + Stock initialization
            var updates = new Dictionary<int, decimal>
            {
                {1, 59.90m}, {2, 45.00m}, {3, 85.00m}, {4, 75.00m}, {5, 140.00m},
                {6, 72.00m}, {7, 90.00m}, {8, 52.00m}, {9, 92.00m}, {10, 120.00m},
                {11, 150.00m}, {12, 5.50m}, {13, 5.00m}, {14, 155.00m}, {15, 105.00m},
                {18, 72.00m}, {19, 85.00m}, {20, 78.00m}, {21, 42.00m}
            };

            var ids = updates.Keys.ToList();
            var products = context.Suplementos.Where(p => ids.Contains(p.Id)).ToList();
            bool changed = false;

            foreach (var p in products)
            {
                if (updates.TryGetValue(p.Id, out var cust))
                {
                    if (p.Custo != cust)
                    {
                        p.Custo = cust;
                        changed = true;
                    }
                }
                
                // Initialize stock if 0
                if (p.Estoque == 0)
                {
                    p.Estoque = 100; // Default stock
                    changed = true;
                }
            }
            
            // Also initialize stock for others not in the list
            var otherProducts = context.Suplementos.Where(p => !ids.Contains(p.Id) && p.Estoque == 0).ToList();
            foreach(var p in otherProducts)
            {
                p.Estoque = 50;
                changed = true;
            }

            if (changed)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}
