using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Declaration.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_MaintenanceAction_TimeOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActions_Declaration_DeclarationId",
                table: "MaintenanceActions");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceActions_DefectTypes_DefectTypeId",
                table: "MaintenanceActions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceActions",
                table: "MaintenanceActions");

            migrationBuilder.RenameTable(
                name: "MaintenanceActions",
                newName: "MaintenanceAction");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActions_DefectTypeId",
                table: "MaintenanceAction",
                newName: "IX_MaintenanceAction_DefectTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceActions_DeclarationId",
                table: "MaintenanceAction",
                newName: "IX_MaintenanceAction_DeclarationId");

            migrationBuilder.AlterColumn<string>(
                name: "TmpNumber",
                table: "MaintenanceAction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TmpCode",
                table: "MaintenanceAction",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SonProblemChanged",
                table: "MaintenanceAction",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "RepairTime",
                table: "MaintenanceAction",
                type: "time",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProblemType",
                table: "MaintenanceAction",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<TimeSpan>(
                name: "EndTime",
                table: "MaintenanceAction",
                type: "time",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MaintenanceAction",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cavities",
                table: "MaintenanceAction",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DefectTypeId1",
                table: "MaintenanceAction",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceAction",
                table: "MaintenanceAction",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_MaintenanceAction_DefectTypeId1",
                table: "MaintenanceAction",
                column: "DefectTypeId1");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceAction_Declaration_DeclarationId",
                table: "MaintenanceAction",
                column: "DeclarationId",
                principalTable: "Declaration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceAction_DefectTypes_DefectTypeId",
                table: "MaintenanceAction",
                column: "DefectTypeId",
                principalTable: "DefectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceAction_DefectTypes_DefectTypeId1",
                table: "MaintenanceAction",
                column: "DefectTypeId1",
                principalTable: "DefectTypes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceAction_Declaration_DeclarationId",
                table: "MaintenanceAction");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceAction_DefectTypes_DefectTypeId",
                table: "MaintenanceAction");

            migrationBuilder.DropForeignKey(
                name: "FK_MaintenanceAction_DefectTypes_DefectTypeId1",
                table: "MaintenanceAction");

            migrationBuilder.DropPrimaryKey(
                name: "PK_MaintenanceAction",
                table: "MaintenanceAction");

            migrationBuilder.DropIndex(
                name: "IX_MaintenanceAction_DefectTypeId1",
                table: "MaintenanceAction");

            migrationBuilder.DropColumn(
                name: "DefectTypeId1",
                table: "MaintenanceAction");

            migrationBuilder.RenameTable(
                name: "MaintenanceAction",
                newName: "MaintenanceActions");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceAction_DefectTypeId",
                table: "MaintenanceActions",
                newName: "IX_MaintenanceActions_DefectTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_MaintenanceAction_DeclarationId",
                table: "MaintenanceActions",
                newName: "IX_MaintenanceActions_DeclarationId");

            migrationBuilder.AlterColumn<int>(
                name: "TmpNumber",
                table: "MaintenanceActions",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TmpCode",
                table: "MaintenanceActions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SonProblemChanged",
                table: "MaintenanceActions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "RepairTime",
                table: "MaintenanceActions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ProblemType",
                table: "MaintenanceActions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "EndTime",
                table: "MaintenanceActions",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(TimeSpan),
                oldType: "time",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Comments",
                table: "MaintenanceActions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Cavities",
                table: "MaintenanceActions",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_MaintenanceActions",
                table: "MaintenanceActions",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActions_Declaration_DeclarationId",
                table: "MaintenanceActions",
                column: "DeclarationId",
                principalTable: "Declaration",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MaintenanceActions_DefectTypes_DefectTypeId",
                table: "MaintenanceActions",
                column: "DefectTypeId",
                principalTable: "DefectTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
