using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using AlphaEssence.Infrastructure;
using AlphaEssence.Infrastructure.Persistence;
using AlphaEssence.Infrastructure.Services;
using AlphaEssence.Web.Services;
using AlphaEssence.Application.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;


// Configurar timezone do Brasil (HorÃ¡rio de BrasÃ­lia)
TimeZoneInfo brasiliaTimeZone = TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time");

var builder = WebApplication.CreateBuilder(args);

// ====================
// MVC Controllers + Views
// ====================
builder.Services.AddControllersWithViews();

// ====================
// Infra/ServiÃ§os do aplicativo
// ====================
builder.Services.AddInfrastructure(builder.Configuration);

// ====================
// JWT Authentication for API
// ====================
var jwtSecret = builder.Configuration["JwtSettings:Secret"] ?? "AlphaEssence2026SuperSecretKeyMustBe32CharsLong!";
var jwtIssuer = builder.Configuration["JwtSettings:Issuer"] ?? "AlphaEssence.Api";
var jwtAudience = builder.Configuration["JwtSettings:Audience"] ?? "AlphaEssence.Clients";
var key = Encoding.UTF8.GetBytes(jwtSecret);

builder.Services.AddAuthentication(options =>
{
    // Cookies are default for Web, JWT for API
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Login";
    options.AccessDeniedPath = "/Home/AcessoNegado";
});

builder.Services.AddAuthorization(options =>
{
    // Legacy Policies (Mantendo por retrocompatibilidade temporÃ¡ria se necessÃ¡rio)
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Administrador"));
    options.AddPolicy("Manager", policy => policy.RequireRole("Administrador", "Gerente"));

    // Claims-based Policies
    // Produtos
    options.AddPolicy("PodeVisualizarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosView));
    options.AddPolicy("PodeCriarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosCreate));
    options.AddPolicy("PodeEditarProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosEdit));
    options.AddPolicy("PodeExcluirProduto", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.ProdutosDelete));

    // Categorias
    options.AddPolicy("PodeVisualizarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasView));
    options.AddPolicy("PodeCriarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasCreate));
    options.AddPolicy("PodeEditarCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasEdit));
    options.AddPolicy("PodeExcluirCategoria", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.CategoriasDelete));

    // Estoque
    options.AddPolicy("PodeVisualizarEstoque", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.EstoqueView));
    options.AddPolicy("PodeEditarEstoque", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.EstoqueEdit));

    // Promocoes
    options.AddPolicy("PodeVisualizarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesView));
    options.AddPolicy("PodeCriarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesCreate));
    options.AddPolicy("PodeEditarPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesEdit));
    options.AddPolicy("PodeExcluirPromocao", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PromocoesDelete));

    // Banners
    options.AddPolicy("PodeVisualizarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersView));
    options.AddPolicy("PodeCriarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersCreate));
    options.AddPolicy("PodeEditarBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersEdit));
    options.AddPolicy("PodeExcluirBanner", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.BannersDelete));

    // Usuarios e Relatorios
    options.AddPolicy("PodeVisualizarDashboard", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.DashboardView));
    options.AddPolicy("PodeVisualizarRelatorios", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.RelatoriosView));
    
    // Usuarios (CRUD)
    options.AddPolicy("PodeVisualizarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosView));
    options.AddPolicy("PodeCriarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosCreate));
    options.AddPolicy("PodeEditarUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosEdit));
    options.AddPolicy("PodeExcluirUsuario", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.UsuariosDelete));
    options.AddPolicy("PodeGerenciarPermissoes", policy => policy.RequireClaim("Permission", AlphaEssence.Application.Constants.Permissions.PermissoesGerenciar));
});
builder.Services.AddScoped<IReportService, EmptyReportService>();
builder.Services.AddScoped<IPermissionService, AlphaEssence.Infrastructure.Services.DbPermissionService>();
builder.Services.AddScoped<ISettingsService, AlphaEssence.Infrastructure.Services.DbSettingsService>();
builder.Services.AddScoped<IAuditService, AlphaEssence.Infrastructure.Services.DbAuditService>();
builder.Services.AddScoped<IPromotionsService, DbPromotionsService>();
builder.Services.AddScoped<AlphaEssence.Application.Interfaces.IOrderService, AlphaEssence.Infrastructure.Services.DbOrderService>();
builder.Services.AddScoped<AlphaEssence.Application.Interfaces.ICheckoutService, AlphaEssence.Infrastructure.Services.CheckoutService>();


// ... existing code ...


builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AlphaEssenceContext>();
        
        // Aplica migrations de forma síncrona para garantir integridade do esquema
        context.Database.Migrate();
        
        // Inicia o seeding pesado em background para acelerar o início do servidor
        _ = Task.Run(async () => {
            try 
            {
                using var innerScope = app.Services.CreateScope();
                var innerServices = innerScope.ServiceProvider;
                var innerContext = innerServices.GetRequiredService<AlphaEssenceContext>();
                var userManager = innerServices.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<AlphaEssence.Infrastructure.Entities.AppUser>>();
                var roleManager = innerServices.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Microsoft.AspNetCore.Identity.IdentityRole>>();
                
                await ContextSeed.SeedRolesAsync(userManager, roleManager);
                await ContextSeed.SeedPermissionsAsync(innerContext);
                await ContextSeed.SeedProductCostsAsync(innerContext);
                
                var dataLimite = new DateTime(2026, 2, 23);
                var pedidos = await innerContext.Pedidos
                    .Where(p => p.DataPedido < dataLimite && p.DataPedido.Hour >= 3)
                    .ToListAsync();

                if (pedidos.Any())
                {
                    foreach (var p in pedidos) p.DataPedido = p.DataPedido.AddHours(-3);
                    await innerContext.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Seeding Background] Erro: {ex.Message}");
            }
        });
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erro fatal na migração do banco.");
    }
}

try 
{
    var _ = app.Services; // Test access
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] App built successfully. Services accessible.\n");
}
catch (Exception ex)
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] App built but Services threw: {ex.Message}\n");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// ====================
// Pipeline HTTP
// ====================
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

// ====================
// Rotas MVC padrÃ£o
// ====================


app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.MapControllers(); // Enable API Controllers

try
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] Starting app.Run()...\n");
    app.Run();
}
catch (Exception ex)
{
    System.IO.File.AppendAllText("startup_debug.txt", $"[{DateTime.Now}] app.Run() failed: {ex}\n");
    throw;
}


app.Run();