using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlphaEssence.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCustoToSuplemento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Custo",
                table: "Suplementos",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 1,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 2,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 3,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 4,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 5,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 6,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 7,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 8,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 9,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 10,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 11,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 12,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 13,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 14,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 15,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 18,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 19,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 20,
                column: "Custo",
                value: 0m);

            migrationBuilder.UpdateData(
                table: "Suplementos",
                keyColumn: "Id",
                keyValue: 21,
                column: "Custo",
                value: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Custo",
                table: "Suplementos");
        }
    }
}
