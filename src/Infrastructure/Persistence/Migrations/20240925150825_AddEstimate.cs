using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEstimate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLines_Invoices_InvoiceId",
                table: "InvoiceLines");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_Clients_ClientId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_InvoiceIdPatterns_IdentifierPatternId",
                table: "Invoices");

            migrationBuilder.DropForeignKey(
                name: "FK_Invoices_UserCompany_UserCompanyId",
                table: "Invoices");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Invoices",
                table: "Invoices");

            migrationBuilder.RenameTable(
                name: "Invoices",
                newName: "Estimates");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "InvoiceLines",
                newName: "EstimateId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLines_InvoiceId",
                table: "InvoiceLines",
                newName: "IX_InvoiceLines_EstimateId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_UserCompanyId",
                table: "Estimates",
                newName: "IX_Estimates_UserCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_IdentifierPatternId",
                table: "Estimates",
                newName: "IX_Estimates_IdentifierPatternId");

            migrationBuilder.RenameIndex(
                name: "IX_Invoices_ClientId",
                table: "Estimates",
                newName: "IX_Estimates_ClientId");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Estimates",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "IdentifierPatternId",
                table: "Estimates",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Identifier",
                table: "Estimates",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "DueDate",
                table: "Estimates",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "BillingDate",
                table: "Estimates",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "Discriminator",
                table: "Estimates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishDate",
                table: "Estimates",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Estimates",
                table: "Estimates",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_Clients_ClientId",
                table: "Estimates",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_InvoiceIdPatterns_IdentifierPatternId",
                table: "Estimates",
                column: "IdentifierPatternId",
                principalTable: "InvoiceIdPatterns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLines_Estimates_EstimateId",
                table: "InvoiceLines",
                column: "EstimateId",
                principalTable: "Estimates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_Clients_ClientId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_InvoiceIdPatterns_IdentifierPatternId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLines_Estimates_EstimateId",
                table: "InvoiceLines");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Estimates",
                table: "Estimates");

            migrationBuilder.DropColumn(
                name: "Discriminator",
                table: "Estimates");

            migrationBuilder.DropColumn(
                name: "PublishDate",
                table: "Estimates");

            migrationBuilder.RenameTable(
                name: "Estimates",
                newName: "Invoices");

            migrationBuilder.RenameColumn(
                name: "EstimateId",
                table: "InvoiceLines",
                newName: "InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLines_EstimateId",
                table: "InvoiceLines",
                newName: "IX_InvoiceLines_InvoiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_UserCompanyId",
                table: "Invoices",
                newName: "IX_Invoices_UserCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_IdentifierPatternId",
                table: "Invoices",
                newName: "IX_Invoices_IdentifierPatternId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_ClientId",
                table: "Invoices",
                newName: "IX_Invoices_ClientId");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdentifierPatternId",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Identifier",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "DueDate",
                table: "Invoices",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "BillingDate",
                table: "Invoices",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Invoices",
                table: "Invoices",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLines_Invoices_InvoiceId",
                table: "InvoiceLines",
                column: "InvoiceId",
                principalTable: "Invoices",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_Clients_ClientId",
                table: "Invoices",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_InvoiceIdPatterns_IdentifierPatternId",
                table: "Invoices",
                column: "IdentifierPatternId",
                principalTable: "InvoiceIdPatterns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Invoices_UserCompany_UserCompanyId",
                table: "Invoices",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id");
        }
    }
}
