using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using AlphaEssence.Application.Interfaces;
using AlphaEssence.Infrastructure.Services;
using AlphaEssence.Infrastructure.Repositories;
using AlphaEssence.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace AlphaEssence.Infrastructure
{
    /// <summary>Registro central de serviÃ§os de infraestrutura.</summary>
    public static class DependencyInjection
    {
        /// <summary>Adiciona serviÃ§os de infraestrutura.</summary>
        /// <param name="services">ServiÃ§os.</param>
        /// <param name="configuration">ConfiguraÃ§Ã£o.</param>
        /// <returns>ServiÃ§os.</returns>
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            // DbContext e RepositÃ³rios
            var connStr = configuration.GetConnectionString("DefaultConnection");
            
            // Configura SQL Server
            services.AddDbContext<AlphaEssenceContext>(opts => opts.UseSqlServer(connStr));

            // Configura Identity
            services.AddIdentity<AlphaEssence.Infrastructure.Entities.AppUser, Microsoft.AspNetCore.Identity.IdentityRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireLowercase = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequiredLength = 6;
            })
                .AddEntityFrameworkStores<AlphaEssenceContext>()
                .AddDefaultTokenProviders();

            // Registra serviÃ§os de persistÃªncia real
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IEstoqueRepository, EstoqueRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
            services.AddScoped<IVendasService, VendasService>();
            
            // services.AddScoped<IUserService, UserService>(); // Removed - using Identity
            services.AddScoped<IProdutoService, ProdutoService>(); // Bridge class

            return services;
        }
    }
}
