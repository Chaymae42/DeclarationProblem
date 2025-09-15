using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemovePersonFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration");

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration");

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
