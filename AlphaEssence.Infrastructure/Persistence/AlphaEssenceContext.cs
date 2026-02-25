using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AlphaEssence.Domain.Entities;
using AlphaEssence.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace AlphaEssence.Infrastructure.Persistence
{
    /// <summary>DbContext do EF Core com Identity.</summary>
    public class AlphaEssenceContext : IdentityDbContext<AppUser>
    {
        public AlphaEssenceContext(DbContextOptions<AlphaEssenceContext> options)
            : base(options)
        {
        }

        public DbSet<Suplemento> Suplementos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Marca> Marcas { get; set; }
        // Users is inherited from IdentityDbContext
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<PedidoItem> PedidoItens { get; set; }
        public DbSet<ProdutoImagem> ProdutoImagens { get; set; }
        public DbSet<Cupom> Cupons { get; set; }
        public DbSet<PermissionSetting> PermissionSettings { get; set; }
        public DbSet<GlobalSetting> GlobalSettings { get; set; }
        public DbSet<AuditLogEntry> AuditLogs { get; set; }
        public DbSet<Banner> Banners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Task 1: Decimal Precision (Financial)
            modelBuilder.Entity<Cupom>().Property(c => c.Percentual).HasPrecision(18, 2);
            modelBuilder.Entity<Pedido>().Property(p => p.Total).HasPrecision(18, 2);
            modelBuilder.Entity<PedidoItem>().Property(pi => pi.PrecoUnitario).HasPrecision(18, 2);
            modelBuilder.Entity<Suplemento>().Property(s => s.Custo).HasPrecision(18, 2);
            modelBuilder.Entity<Suplemento>().Property(s => s.Preco).HasPrecision(18, 2);

            // Task 2: Value Comparer for Permission Lists (Warning 10620)
            var stringListComparer = new ValueComparer<List<string>>(
                (c1, c2) => c1 != null && c2 != null && c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToList());
            
            // Re-enable Identity tables by removing Ignore calls
            // Identity tables are required for SignInManager to work correctly

            modelBuilder.ApplyConfiguration(new Seeds.MarcaSeed());
            modelBuilder.ApplyConfiguration(new Seeds.CategoriaSeed());
            modelBuilder.ApplyConfiguration(new Seeds.ProdutoSeed());

            // Convert Lists to JSON/String for simple storage in SQL Server
            modelBuilder.Entity<PermissionSetting>()
                .Property(e => e.CanViewRoles)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(stringListComparer);
            
            modelBuilder.Entity<PermissionSetting>()
                .Property(e => e.CanEditRoles)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList())
                .Metadata.SetValueComparer(stringListComparer);
        }
    }
}
