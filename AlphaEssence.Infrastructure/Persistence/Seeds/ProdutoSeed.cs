using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using AlphaEssence.Domain.Entities;

namespace AlphaEssence.Infrastructure.Persistence.Seeds
{
    // Configuração de seed para a entidade Suplemento.
    public class ProdutoSeed : IEntityTypeConfiguration<Suplemento>
    {
        public void Configure(EntityTypeBuilder<Suplemento> builder)
        {
            builder.HasData(
                // Pré-treino
                new Suplemento
                {
                    Id = 1,
                    Nome = "All Day Ronnie Coleman pote 300g",
                    Descricao = "Pré-treino com fórmula balanceada para energia, foco e desempenho ao longo do dia. Ideal para treinos intensos, com sabor Frutas Amarelas e excelente solubilidade.",
                    Preco = 99.90m,
                    Custo = 59.90m,
                    Peso = "300g",
                    Sabor = "Frutas Amarelas",
                    ImagemPrincipal = "/img/PRE TREINO/All Day Ronnie Coleman pote 300g/All-Day-ronnie-coleman-FRUTAS-AMARELAS-Alpha-Essence-1.png",
                    CategoriaId = 1,
                    MarcaId = 1
                },

                // Creatina 300g
                new Suplemento
                {
                    Id = 2,
                    Nome = "Creatina 300 g",
                    Descricao = "Creatina monohidratada de alta pureza para aumento de força, potência e desempenho. Sem adição de sabor, perfeita para combinar com sua bebida favorita.",
                    Preco = 75.10m,
                    Custo = 45.00m,
                    Peso = "300g",
                    Sabor = "Neutro",
                    ImagemPrincipal = "/img/CREATINA/Creatina 300g/creatine-alpha-essence-300g-1.png",
                    CategoriaId = 2,
                    MarcaId = 1
                },

                // 100% Whey Refil 900G
                new Suplemento
                {
                    Id = 3,
                    Nome = "100% Whey Refil 900G",
                    Descricao = "Whey protein concentrado com ótimo perfil de aminoácidos, indicado para recuperação muscular e aumento de massa magra. Textura cremosa e excelente custo-benefício.",
                    Preco = 138.90m,
                    Custo = 85.00m,
                    Peso = "900g",
                    Sabor = "Baunilha",
                    ImagemPrincipal = "/img/WHEY PROTEIN/100_ Whey Refil 900G/BAUNILHA/100_-Whey-Refil-BAUNILHA-900G-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // Barras proteicas
                new Suplemento
                {
                    Id = 4,
                    Nome = "Power Protein Bar 90G",
                    Descricao = "Barra proteica prática para o dia a dia, com alto teor de proteínas e baixo açúcar. Ideal como lanche entre refeições ou pós-treino.",
                    Preco = 123.41m,
                    Custo = 75.00m,
                    Peso = "90g",
                    Sabor = "Bombom de avelã com coco",
                    ImagemPrincipal = "/img/BARRAS PROTEICAS/Power Protein Bar 90G/Bombom de avelã com coco/Power-Protein-Bar-90G-Bombom-de-avelã-com-coco-Alpha-Essence-1.png",
                    CategoriaId = 4,
                    MarcaId = 1
                },

                // Iso Clear Whey
                new Suplemento
                {
                    Id = 5,
                    Nome = "Iso Clear Whey Pote 405g",
                    Descricao = "Proteína isolada de rápida absorção com textura leve e refrescante. Zero glúten e açúcar, ideal para quem busca alta pureza e digestão fácil.",
                    Preco = 229.90m,
                    Custo = 140.00m,
                    Peso = "405g",
                    Sabor = "Abacaxi com Coco",
                    ImagemPrincipal = "/img/WHEY PROTEIN/Iso Clear Whey Pote 405g/Abacaxi com Coco/Iso-Clear-Whey-Pote-405g-ABACAXI-COM-COCO-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // Creatina 500g
                new Suplemento
                {
                    Id = 6,
                    Nome = "Creatina 500g",
                    Descricao = "Creatina monohidratada em pote de 500g para maior rendimento. Aumenta força, potência e auxilia na performance em treinos repetitivos.",
                    Preco = 119.90m,
                    Custo = 72.00m,
                    Peso = "500g",
                    Sabor = "Neutro",
                    ImagemPrincipal = "/img/CREATINA/Creatina 500g/Creatina-500g-Alpha-Essence-1.png",
                    CategoriaId = 2,
                    MarcaId = 1
                },

                // Creatina Creapure 250g
                new Suplemento
                {
                    Id = 7,
                    Nome = "Creatina Creapure 250g",
                    Descricao = "Creatina Creapure® certificada, referência mundial em pureza e qualidade. Ideal para quem busca máxima confiança e solubilidade.",
                    Preco = 139.90m,
                    Custo = 90.00m,
                    Peso = "250g",
                    Sabor = "Neutro",
                    ImagemPrincipal = "/img/CREATINA/Creatina Creapure 250g/Creatina-Creapure-250g-Alpha-Essence-1.png",
                    CategoriaId = 2,
                    MarcaId = 1
                },

                // Creatine 120 Caps
                new Suplemento
                {
                    Id = 8,
                    Nome = "Creatine 120 Caps",
                    Descricao = "Creatina em cápsulas, formato prático para consumo diário. Facilita a dosagem e transporte sem necessidade de preparo.",
                    Preco = 89.90m,
                    Custo = 52.00m,
                    Peso = "120 cápsulas",
                    Sabor = "Neutro",
                    ImagemPrincipal = "/img/CREATINA/Creatine 120 Caps/Creatine-120-Caps-Alpha-Essence-1.png",
                    CategoriaId = 2,
                    MarcaId = 1
                },

                // Femini Whey 900G
                new Suplemento
                {
                    Id = 9,
                    Nome = "Femini Whey 900G",
                    Descricao = "Whey desenvolvido com perfil pensado para mulheres, oferecendo nutrição de qualidade com sabor suave e textura agradável.",
                    Preco = 149.90m,
                    Custo = 92.00m,
                    Peso = "900g",
                    Sabor = "Baunilha",
                    ImagemPrincipal = "/img/WHEY PROTEIN/Femini Whey 900G/Baunilha/Femini-Whey-900G-BAUNILHA-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // Whey Pro 1Kg
                new Suplemento
                {
                    Id = 10,
                    Nome = "Whey Pro 1Kg",
                    Descricao = "Blend proteico equilibrado para ganho de massa magra e recuperação. Sabor agradável e ótimo custo-benefício em embalagem de 1Kg.",
                    Preco = 199.90m,
                    Custo = 120.00m,
                    Peso = "1Kg",
                    Sabor = "Chocolate",
                    ImagemPrincipal = "/img/WHEY PROTEIN/Whey Pro 1Kg/Chocolate/Whey-Pro-1KgCHOCOLATE-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // IsoWhey 900g
                new Suplemento
                {
                    Id = 11,
                    Nome = "Whey Protein Isolado IsoWhey 900g",
                    Descricao = "Whey isolado de alta pureza, baixo em lactose e de rápida absorção. Ideal para quem busca alto teor proteico com excelente digestão.",
                    Preco = 239.90m,
                    Custo = 150.00m,
                    Peso = "900g",
                    Sabor = "Chocolate",
                    ImagemPrincipal = "/img/WHEY PROTEIN/Whey Protein Isolado IsoWhey 900g/Chocolate/Whey-Protein-Isolado-IsoWhey-900g-CHOCOLATE-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // Power Protein Crisp
                new Suplemento
                {
                    Id = 12,
                    Nome = "Power Protein Crisp",
                    Descricao = "Barra proteica crocante com alto teor de proteína. Excelente opção de lanche prático e saboroso.",
                    Preco = 9.90m,
                    Custo = 5.50m,
                    Peso = "90g",
                    Sabor = "Cookies",
                    ImagemPrincipal = "/img/BARRAS PROTEICAS/Power Protein Crisp/Cookies/Power-Protein-Crisp-Cookies-Alpha-Essence-1.png",
                    CategoriaId = 4,
                    MarcaId = 1
                },

                // Top Whey Bar 41g
                new Suplemento
                {
                    Id = 13,
                    Nome = "Top Whey Bar 41g",
                    Descricao = "Barra proteica de 41g com excelente perfil nutricional e sabores clássicos.",
                    Preco = 8.90m,
                    Custo = 5.00m,
                    Peso = "41g",
                    Sabor = "Amendoim",
                    ImagemPrincipal = "/img/BARRAS PROTEICAS/Top Whey Bar 41g/Amendoim/Top-Whey-Bar-41g-Amendoim-Alpha-Essence-1.png",
                    CategoriaId = 4,
                    MarcaId = 1
                },

                // Top Whey 3W + Performance 1,8Kg
                new Suplemento
                {
                    Id = 14,
                    Nome = "Top Whey 3W + Performance 1,8Kg",
                    Descricao = "Whey blend 3W com performance superior, alto teor proteico e excelente sabor.",
                    Preco = 249.90m,
                    Custo = 155.00m,
                    Peso = "1,8Kg",
                    Sabor = "Baunilha",
                    ImagemPrincipal = "/img/WHEY PROTEIN/Top Whey 3W + Performance 1,8Kg/Baunilha/Top-Whey-3W + Performance -1,8Kg-BAUNILHA-Alpha-Essence-1.png",
                    CategoriaId = 3,
                    MarcaId = 1
                },

                // Mass Titanium Refil 3Kg
                new Suplemento
                {
                    Id = 15,
                    Nome = "Mass Titanium Refil 3Kg",
                    Descricao = "Hipercalórico para ganho de massa com perfil energético e sabor cremoso.",
                    Preco = 179.90m,
                    Custo = 105.00m,
                    Peso = "3Kg",
                    Sabor = "Chocolate",
                    ImagemPrincipal = "/img/HIPERCALÓRICOS/Mass Titanium Refil 3Kg/Chocolate/Mass-Titanium-Refil-3Kg-Chocolate-Alpha-Essence-1.png",
                    CategoriaId = 5,
                    MarcaId = 1
                },

                // Night Train (pré-treino)
                new Suplemento
                {
                    Id = 18,
                    Nome = "Night Train",
                    Descricao = "Pré-treino para foco e energia com sabores cítricos e frutas vermelhas.",
                    Preco = 119.90m,
                    Custo = 72.00m,
                    Peso = "300g",
                    Sabor = "Citrus",
                    ImagemPrincipal = "/img/PRE TREINO/Night Train/Citrus/Night Train-CITRUS-Alpha-Essence-1.png",
                    CategoriaId = 1,
                    MarcaId = 1
                },

                // Horus 300g (pré-treino)
                new Suplemento
                {
                    Id = 19,
                    Nome = "Horus 300g",
                    Descricao = "Pré-treino avançado com ampla variedade de sabores para alta performance.",
                    Preco = 139.90m,
                    Custo = 85.00m,
                    Peso = "300g",
                    Sabor = "BLUE ICE",
                    ImagemPrincipal = "/img/PRE TREINO/Horus 300g/BLUE ICE/Horus-300g-BLUE-ICE-Alpha-Essence-1.png",
                    CategoriaId = 1,
                    MarcaId = 1
                },

                // Égide 300g (pré-treino)
                new Suplemento
                {
                    Id = 20,
                    Nome = "Égide 300g",
                    Descricao = "Pré-treino com perfil balanceado e sabores refrescantes para diversos paladares.",
                    Preco = 129.90m,
                    Custo = 78.00m,
                    Peso = "300g",
                    Sabor = "Frutas Vermelhas",
                    ImagemPrincipal = "/img/PRE TREINO/Égide 300g/Frutas Vermelhas/Égide-300g-Frutas-Vermelhas-Alpha-Essence-1.png",
                    CategoriaId = 1,
                    MarcaId = 1
                },

                // Fire Black 60 Caps (termogênico)
                new Suplemento
                {
                    Id = 21,
                    Nome = "Fire Black 60 Caps",
                    Descricao = "Termogênico em cápsulas para suporte ao metabolismo e definição.",
                    Preco = 69.90m,
                    Custo = 42.00m,
                    Peso = "60 cápsulas",
                    Sabor = "Neutro",
                    ImagemPrincipal = "/img/TERMOGÊNICOS/Fire Black 60 Caps/Fire-Black-60-Caps-Alpha-Essence-1.png",
                    CategoriaId = 6,
                    MarcaId = 1
                }
            );
        }
    }
}