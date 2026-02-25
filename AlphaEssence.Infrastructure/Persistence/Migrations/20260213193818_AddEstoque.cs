using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlphaEssence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEstoque : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.AddColumn<int>(
                name: "Estoque",
                table: "Suplementos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 5,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 6,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 7,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 8,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 9,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 10,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 11,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 12,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 13,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 14,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 15,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 18,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 19,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 20,
                column: "Estoque",
                value: 0);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 21,
                column: "Estoque",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estoque",
                table: "Suplementos");

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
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
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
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

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");
        }
    }
}
