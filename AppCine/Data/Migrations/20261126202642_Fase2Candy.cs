using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AppCine.Data.Migrations
{
    /// <inheritdoc />
    public partial class Fase2Candy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ProductosCandy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductosCandy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ItemsCandy",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompraId = table.Column<int>(type: "int", nullable: false),
                    ProductoCandyId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemsCandy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemsCandy_Compras_CompraId",
                        column: x => x.CompraId,
                        principalTable: "Compras",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemsCandy_ProductosCandy_ProductoCandyId",
                        column: x => x.ProductoCandyId,
                        principalTable: "ProductosCandy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ProductosCandy",
                columns: new[] { "Id", "Activo", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, "Pochoclos chicos", 1500m },
                    { 2, true, "Pochoclos grandes", 2500m },
                    { 3, true, "Gaseosa 500 ml", 1200m },
                    { 4, true, "Combo pochoclos + gaseosa", 3200m },
                    { 5, true, "Nachos con queso", 2000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemsCandy_CompraId",
                table: "ItemsCandy",
                column: "CompraId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemsCandy_ProductoCandyId",
                table: "ItemsCandy",
                column: "ProductoCandyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductosCandy_Nombre",
                table: "ProductosCandy",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemsCandy");

            migrationBuilder.DropTable(
                name: "ProductosCandy");
        }
    }
}
