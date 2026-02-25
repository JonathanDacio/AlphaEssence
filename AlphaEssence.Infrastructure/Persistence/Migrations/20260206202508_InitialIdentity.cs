using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AlphaEssence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cep = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cupons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Codigo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Percentual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false),
                    Inicio = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Fim = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cupons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Marcas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Marcas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DataPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Endereco = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cidade = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MetodoPagamento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Suplementos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Preco = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Peso = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sabor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Beneficios = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImagemPrincipal = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoriaId = table.Column<int>(type: "int", nullable: false),
                    MarcaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Suplementos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Suplementos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Suplementos_Marcas_MarcaId",
                        column: x => x.MarcaId,
                        principalTable: "Marcas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PedidoItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    ProdutoId = table.Column<int>(type: "int", nullable: false),
                    NomeProduto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    PrecoUnitario = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PedidoItens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PedidoItens_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ProdutoImagens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SuplementoId = table.Column<int>(type: "int", nullable: false),
                    Dados = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProdutoImagens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ProdutoImagens_Suplementos_SuplementoId",
                        column: x => x.SuplementoId,
                        principalTable: "Suplementos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categorias",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Suplementos para energia e foco antes do treino", "Pré-Treino" },
                    { 2, "Creatinas de alta pureza para performance", "Creatina" },
                    { 3, "Proteínas de alta qualidade para recuperação muscular", "Whey Protein" },
                    { 4, "Barras práticas com alto teor proteico", "Barras Proteicas" },
                    { 5, "Suplementos para ganho de massa", "Hipercalóricos" },
                    { 6, "Suplementos para metabolismo e definição", "Termogênicos" }
                });

            migrationBuilder.InsertData(
                table: "Marcas",
                columns: new[] { "Id", "Nome" },
                values: new object[] { 1, "Alpha Essence" });

            migrationBuilder.InsertData(
                table: "Suplementos",
                columns: new[] { "Id", "Beneficios", "CategoriaId", "Descricao", "ImagemPrincipal", "MarcaId", "Nome", "Peso", "Preco", "Sabor" },
                values: new object[,]
                {
                    { 1, "", 1, "Pré-treino com fórmula balanceada para energia, foco e desempenho ao longo do dia. Ideal para treinos intensos, com sabor Frutas Amarelas e excelente solubilidade.", "/img/PRE TREINO/All Day Ronnie Coleman pote 300g/All-Day-ronnie-coleman-FRUTAS-AMARELAS-Alpha-Essence-1.png", 1, "All Day Ronnie Coleman pote 300g", "300g", 99.90m, "Frutas Amarelas" },
                    { 2, "", 2, "Creatina monohidratada de alta pureza para aumento de força, potência e desempenho. Sem adição de sabor, perfeita para combinar com sua bebida favorita.", "/img/CREATINA/Creatina 300g/creatine-alpha-essence-300g-1.png", 1, "Creatina 300 g", "300g", 75.10m, "Neutro" },
                    { 3, "", 3, "Whey protein concentrado com ótimo perfil de aminoácidos, indicado para recuperação muscular e aumento de massa magra. Textura cremosa e excelente custo-benefício.", "/img/WHEY PROTEIN/100_ Whey Refil 900G/BAUNILHA/100_-Whey-Refil-BAUNILHA-900G-Alpha-Essence-1.png", 1, "100% Whey Refil 900G", "900g", 138.90m, "Baunilha" },
                    { 4, "", 4, "Barra proteica prática para o dia a dia, com alto teor de proteínas e baixo açúcar. Ideal como lanche entre refeições ou pós-treino.", "/img/BARRAS PROTEICAS/Power Protein Bar 90G/Bombom de avelã com coco/Power-Protein-Bar-90G-Bombom-de-avelã-com-coco-Alpha-Essence-1.png", 1, "Power Protein Bar 90G", "90g", 123.41m, "Bombom de avelã com coco" },
                    { 5, "", 3, "Proteína isolada de rápida absorção com textura leve e refrescante. Zero glúten e açúcar, ideal para quem busca alta pureza e digestão fácil.", "/img/WHEY PROTEIN/Iso Clear Whey Pote 405g/Abacaxi com Coco/Iso-Clear-Whey-Pote-405g-ABACAXI-COM-COCO-Alpha-Essence-1.png", 1, "Iso Clear Whey Pote 405g", "405g", 229.90m, "Abacaxi com Coco" },
                    { 6, "", 2, "Creatina monohidratada em pote de 500g para maior rendimento. Aumenta força, potência e auxilia na performance em treinos repetitivos.", "/img/CREATINA/Creatina 500g/Creatina-500g-Alpha-Essence-1.png", 1, "Creatina 500g", "500g", 119.90m, "Neutro" },
                    { 7, "", 2, "Creatina Creapure® certificada, referência mundial em pureza e qualidade. Ideal para quem busca máxima confiança e solubilidade.", "/img/CREATINA/Creatina Creapure 250g/Creatina-Creapure-250g-Alpha-Essence-1.png", 1, "Creatina Creapure 250g", "250g", 139.90m, "Neutro" },
                    { 8, "", 2, "Creatina em cápsulas, formato prático para consumo diário. Facilita a dosagem e transporte sem necessidade de preparo.", "/img/CREATINA/Creatine 120 Caps/Creatine-120-Caps-Alpha-Essence-1.png", 1, "Creatine 120 Caps", "120 cápsulas", 89.90m, "Neutro" },
                    { 9, "", 3, "Whey desenvolvido com perfil pensado para mulheres, oferecendo nutrição de qualidade com sabor suave e textura agradável.", "/img/WHEY PROTEIN/Femini Whey 900G/Baunilha/Femini-Whey-900G-BAUNILHA-Alpha-Essence-1.png", 1, "Femini Whey 900G", "900g", 149.90m, "Baunilha" },
                    { 10, "", 3, "Blend proteico equilibrado para ganho de massa magra e recuperação. Sabor agradável e ótimo custo-benefício em embalagem de 1Kg.", "/img/WHEY PROTEIN/Whey Pro 1Kg/Chocolate/Whey-Pro-1KgCHOCOLATE-Alpha-Essence-1.png", 1, "Whey Pro 1Kg", "1Kg", 199.90m, "Chocolate" },
                    { 11, "", 3, "Whey isolado de alta pureza, baixo em lactose e de rápida absorção. Ideal para quem busca alto teor proteico com excelente digestão.", "/img/WHEY PROTEIN/Whey Protein Isolado IsoWhey 900g/Chocolate/Whey-Protein-Isolado-IsoWhey-900g-CHOCOLATE-Alpha-Essence-1.png", 1, "Whey Protein Isolado IsoWhey 900g", "900g", 239.90m, "Chocolate" },
                    { 12, "", 4, "Barra proteica crocante com alto teor de proteína. Excelente opção de lanche prático e saboroso.", "/img/BARRAS PROTEICAS/Power Protein Crisp/Cookies/Power-Protein-Crisp-Cookies-Alpha-Essence-1.png", 1, "Power Protein Crisp", "90g", 9.90m, "Cookies" },
                    { 13, "", 4, "Barra proteica de 41g com excelente perfil nutricional e sabores clássicos.", "/img/BARRAS PROTEICAS/Top Whey Bar 41g/Amendoim/Top-Whey-Bar-41g-Amendoim-Alpha-Essence-1.png", 1, "Top Whey Bar 41g", "41g", 8.90m, "Amendoim" },
                    { 14, "", 3, "Whey blend 3W com performance superior, alto teor proteico e excelente sabor.", "/img/WHEY PROTEIN/Top Whey 3W + Performance 1,8Kg/Baunilha/Top-Whey-3W + Performance -1,8Kg-BAUNILHA-Alpha-Essence-1.png", 1, "Top Whey 3W + Performance 1,8Kg", "1,8Kg", 249.90m, "Baunilha" },
                    { 15, "", 5, "Hipercalórico para ganho de massa com perfil energético e sabor cremoso.", "/img/HIPERCALÓRICOS/Mass Titanium Refil 3Kg/Chocolate/Mass-Titanium-Refil-3Kg-Chocolate-Alpha-Essence-1.png", 1, "Mass Titanium Refil 3Kg", "3Kg", 179.90m, "Chocolate" },
                    { 18, "", 1, "Pré-treino para foco e energia com sabores cítricos e frutas vermelhas.", "/img/PRE TREINO/Night Train/Citrus/Night Train-CITRUS-Alpha-Essence-1.png", 1, "Night Train", "300g", 119.90m, "Citrus" },
                    { 19, "", 1, "Pré-treino avançado com ampla variedade de sabores para alta performance.", "/img/PRE TREINO/Horus 300g/BLUE ICE/Horus-300g-BLUE-ICE-Alpha-Essence-1.png", 1, "Horus 300g", "300g", 139.90m, "BLUE ICE" },
                    { 20, "", 1, "Pré-treino com perfil balanceado e sabores refrescantes para diversos paladares.", "/img/PRE TREINO/Égide 300g/Frutas Vermelhas/Égide-300g-Frutas-Vermelhas-Alpha-Essence-1.png", 1, "Égide 300g", "300g", 129.90m, "Frutas Vermelhas" },
                    { 21, "", 6, "Termogênico em cápsulas para suporte ao metabolismo e definição.", "/img/TERMOGÊNICOS/Fire Black 60 Caps/Fire-Black-60-Caps-Alpha-Essence-1.png", 1, "Fire Black 60 Caps", "60 cápsulas", 69.90m, "Neutro" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PedidoItens_PedidoId",
                table: "PedidoItens",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_UserId",
                table: "Pedidos",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ProdutoImagens_SuplementoId",
                table: "ProdutoImagens",
                column: "SuplementoId");

            migrationBuilder.CreateIndex(
                name: "IX_Suplementos_CategoriaId",
                table: "Suplementos",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_Suplementos_MarcaId",
                table: "Suplementos",
                column: "MarcaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "Cupons");

            migrationBuilder.DropTable(
                name: "PedidoItens");

            migrationBuilder.DropTable(
                name: "ProdutoImagens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Suplementos");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropTable(
                name: "Marcas");
        }
    }
}
