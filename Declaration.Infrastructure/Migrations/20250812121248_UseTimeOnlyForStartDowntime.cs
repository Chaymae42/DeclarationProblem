using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UseTimeOnlyForStartDowntime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Declarations_DefectTypes_DefectTypeId",
                table: "Declarations");

            migrationBuilder.DropForeignKey(
                name: "FK_Declarations_Lines_LineId",
                table: "Declarations");

            migrationBuilder.DropForeignKey(
                name: "FK_Declarations_Persons_PersonId",
                table: "Declarations");

            migrationBuilder.DropForeignKey(
                name: "FK_Declarations_Problems_ProblemId",
                table: "Declarations");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActions_Declarations_DeclarationId",
                table: "MaintenanceActions");

            migrationBuilder.DropForeignKey(
                name: "FK_TraceabilityHeader_Declarations_DeclarationEntityId",
                table: "TraceabilityHeader");

            migrationBuilder.DropForeignKey(
                name: "FK_TraceabilityHeader_Declarations_DeclarationId",
                table: "TraceabilityHeader");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Declarations",
                table: "Declarations");

            migrationBuilder.DropColumn(
                name: "Reference",
                table: "Declarations");

            migrationBuilder.RenameTable(
                name: "Declarations",
                newName: "Declaration");

            migrationBuilder.RenameIndex(
                name: "IX_Declarations_ProblemId",
                table: "Declaration",
                newName: "IX_Declaration_ProblemId");

            migrationBuilder.RenameIndex(
                name: "IX_Declarations_PersonId",
                table: "Declaration",
                newName: "IX_Declaration_PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_Declarations_LineId",
                table: "Declaration",
                newName: "IX_Declaration_LineId");

            migrationBuilder.RenameIndex(
                name: "IX_Declarations_DefectTypeId",
                table: "Declaration",
                newName: "IX_Declaration_DefectTypeId");

            migrationBuilder.AlterColumn<string>(
                name: "TMPNumber",
                table: "Declaration",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "StartDowntime",
                table: "Declaration",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsDisabled",
                table: "Declaration",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<int>(
                name: "DefectTypeId",
                table: "Declaration",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "LineId1",
                table: "Declaration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProblemId1",
                table: "Declaration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProblemName",
                table: "Declaration",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TeamLeader",
                table: "Declaration",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Declaration",
                table: "Declaration",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Declaration_LineId1",
                table: "Declaration",
                column: "LineId1");

            migrationBuilder.CreateIndex(
                name: "IX_Declaration_ProblemId1",
                table: "Declaration",
                column: "ProblemId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_DefectTypes_DefectTypeId",
                table: "Declaration",
                column: "DefectTypeId",
                principalTable: "DefectTypes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Lines_LineId",
                table: "Declaration",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Lines_LineId1",
                table: "Declaration",
                column: "LineId1",
                principalTable: "Lines",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Problems_ProblemId",
                table: "Declaration",
                column: "ProblemId",
                principalTable: "Problems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declaration_Problems_ProblemId1",
                table: "Declaration",
                column: "ProblemId1",
                principalTable: "Problems",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActions_Declaration_DeclarationId",
                table: "MaintenanceActions",
                column: "DeclarationId",
                principalTable: "Declaration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TraceabilityHeader_Declaration_DeclarationEntityId",
                table: "TraceabilityHeader",
                column: "DeclarationEntityId",
                principalTable: "Declaration",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TraceabilityHeader_Declaration_DeclarationId",
                table: "TraceabilityHeader",
                column: "DeclarationId",
                principalTable: "Declaration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_DefectTypes_DefectTypeId",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Lines_LineId",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Lines_LineId1",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Persons_PersonId",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Problems_ProblemId",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_Declaration_Problems_ProblemId1",
                table: "Declaration");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActions_Declaration_DeclarationId",
                table: "MaintenanceActions");

            migrationBuilder.DropForeignKey(
                name: "FK_TraceabilityHeader_Declaration_DeclarationEntityId",
                table: "TraceabilityHeader");

            migrationBuilder.DropForeignKey(
                name: "FK_TraceabilityHeader_Declaration_DeclarationId",
                table: "TraceabilityHeader");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Declaration",
                table: "Declaration");

            migrationBuilder.DropIndex(
                name: "IX_Declaration_LineId1",
                table: "Declaration");

            migrationBuilder.DropIndex(
                name: "IX_Declaration_ProblemId1",
                table: "Declaration");

            migrationBuilder.DropColumn(
                name: "LineId1",
                table: "Declaration");

            migrationBuilder.DropColumn(
                name: "ProblemId1",
                table: "Declaration");

            migrationBuilder.DropColumn(
                name: "ProblemName",
                table: "Declaration");

            migrationBuilder.DropColumn(
                name: "TeamLeader",
                table: "Declaration");

            migrationBuilder.RenameTable(
                name: "Declaration",
                newName: "Declarations");

            migrationBuilder.RenameIndex(
                name: "IX_Declaration_ProblemId",
                table: "Declarations",
                newName: "IX_Declarations_ProblemId");

            migrationBuilder.RenameIndex(
                name: "IX_Declaration_PersonId",
                table: "Declarations",
                newName: "IX_Declarations_PersonId");

            migrationBuilder.RenameIndex(
                name: "IX_Declaration_LineId",
                table: "Declarations",
                newName: "IX_Declarations_LineId");

            migrationBuilder.RenameIndex(
                name: "IX_Declaration_DefectTypeId",
                table: "Declarations",
                newName: "IX_Declarations_DefectTypeId");

            migrationBuilder.AlterColumn<int>(
                name: "TMPNumber",
                table: "Declarations",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "StartDowntime",
                table: "Declarations",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time");

            migrationBuilder.AlterColumn<bool>(
                name: "IsDisabled",
                table: "Declarations",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "DefectTypeId",
                table: "Declarations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Reference",
                table: "Declarations",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Declarations",
                table: "Declarations",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Declarations_DefectTypes_DefectTypeId",
                table: "Declarations",
                column: "DefectTypeId",
                principalTable: "DefectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declarations_Lines_LineId",
                table: "Declarations",
                column: "LineId",
                principalTable: "Lines",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declarations_Persons_PersonId",
                table: "Declarations",
                column: "PersonId",
                principalTable: "Persons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Declarations_Problems_ProblemId",
                table: "Declarations",
                column: "ProblemId",
                principalTable: "Problems",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActions_Declarations_DeclarationId",
                table: "MaintenanceActions",
                column: "DeclarationId",
                principalTable: "Declarations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TraceabilityHeader_Declarations_DeclarationEntityId",
                table: "TraceabilityHeader",
                column: "DeclarationEntityId",
                principalTable: "Declarations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TraceabilityHeader_Declarations_DeclarationId",
                table: "TraceabilityHeader",
                column: "DeclarationId",
                principalTable: "Declarations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
