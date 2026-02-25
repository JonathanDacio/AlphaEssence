using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Infrastructure.Persistence.Seeds
{
    // Configuração de seed para a entidade Marca.
    public class MarcaSeed : IEntityTypeConfiguration<Marca>
    {
        public void Configure(EntityTypeBuilder<Marca> builder)
        {
            builder.HasData(
                new Marca
                {
                    Id = 1,
                    Nome = "Alpha Essence"
                }
            );
        }
    }
}
