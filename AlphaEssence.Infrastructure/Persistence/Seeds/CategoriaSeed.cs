using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Infrastructure.Persistence.Seeds
{
    // Configuração de seed para a entidade Categoria.
    public class CategoriaSeed : IEntityTypeConfiguration<Categoria>
    {
        public void Configure(EntityTypeBuilder<Categoria> builder)
        {
            builder.HasData(
                new Categoria
                {
                    Id = 1,
                    Nome = "Pré-Treino",
                    Descricao = "Suplementos para energia e foco antes do treino"
                },
                new Categoria
                {
                    Id = 2,
                    Nome = "Creatina",
                    Descricao = "Creatinas de alta pureza para performance"
                },
                new Categoria
                {
                    Id = 3,
                    Nome = "Whey Protein",
                    Descricao = "Proteínas de alta qualidade para recuperação muscular"
                },
                new Categoria
                {
                    Id = 4,
                    Nome = "Barras Proteicas",
                    Descricao = "Barras práticas com alto teor proteico"
                },
                new Categoria
                {
                    Id = 5,
                    Nome = "Hipercalóricos",
                    Descricao = "Suplementos para ganho de massa"
                },
                new Categoria
                {
                    Id = 6,
                    Nome = "Termogênicos",
                    Descricao = "Suplementos para metabolismo e definição"
                }
            );
        }
    }
}