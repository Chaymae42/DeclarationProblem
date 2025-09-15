using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemovePersonFKCompletely : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Supprimer complètement la contrainte de clé étrangère PersonId
            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restaurer la contrainte de clé étrangère si on revient en arrière
            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
