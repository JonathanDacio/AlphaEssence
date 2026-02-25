using System;
using System.Threading.Tasks;
using AlphaEssence.Infrastructure.Entities;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AlphaEssence.Infrastructure.Persistence.Seed
{
    public static class DatabaseSeeder
    {
        public static async Task EnsureSeededAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var services = scope.ServiceProvider;
            var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");

            try
            {
                var context = services.GetRequiredService<AlphaEssenceContext>();
                
                // 1. Aplica Migrations Pendentes de forma síncrona/bloqueante
                if (context.Database.IsSqlServer())
                {
                    logger.LogInformation("Aplicando migrations pendentes...");
                    await context.Database.MigrateAsync();
                }

                // 2. Inicia o resto em background em outra thread
                _ = Task.Run(async () => {
                    try 
                    {
                        using var innerScope = serviceProvider.CreateScope();
                        var innerServices = innerScope.ServiceProvider;
                        var innerContext = innerServices.GetRequiredService<AlphaEssenceContext>();
                        var userManager = innerServices.GetRequiredService<UserManager<AppUser>>();
                        var roleManager = innerServices.GetRequiredService<RoleManager<IdentityRole>>();
                        
                        // Seed Roles, Usuários, Permissões e Custos
                        await ContextSeed.SeedRolesAsync(userManager, roleManager);
                        await ContextSeed.SeedPermissionsAsync(innerContext);
                        await ContextSeed.SeedProductCostsAsync(innerContext);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[API Seeding Background] Erro: {ex.Message}");
                    }
                });

                logger.LogInformation("Database migration finalizada. Seeding continuando em background.");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ocorreu um erro ao migrar o banco de dados.");
                throw;
            }
        }
    }
}
