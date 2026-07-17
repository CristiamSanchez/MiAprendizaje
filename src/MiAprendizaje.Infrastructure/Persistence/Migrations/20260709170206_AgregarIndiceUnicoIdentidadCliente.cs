using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiAprendizaje.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregarIndiceUnicoIdentidadCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Identidad",
                table: "Clientes",
                column: "Identidad",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Clientes_Identidad",
                table: "Clientes");
        }
    }
}
