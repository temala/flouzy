using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class invoiceestimateseparation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_Clients_ClientId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_Currencies_CurrencyId",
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

            migrationBuilder.RenameTable(
                name: "Estimates",
                newName: "InvoiceBase");

            migrationBuilder.RenameColumn(
                name: "EstimateId",
                table: "InvoiceLines",
                newName: "InvoiceBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLines_EstimateId",
                table: "InvoiceLines",
                newName: "IX_InvoiceLines_InvoiceBaseId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_UserCompanyId",
                table: "InvoiceBase",
                newName: "IX_InvoiceBase_UserCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_IdentifierPatternId",
                table: "InvoiceBase",
                newName: "IX_InvoiceBase_IdentifierPatternId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_CurrencyId",
                table: "InvoiceBase",
                newName: "IX_InvoiceBase_CurrencyId");

            migrationBuilder.RenameIndex(
                name: "IX_Estimates_ClientId",
                table: "InvoiceBase",
                newName: "IX_InvoiceBase_ClientId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InvoiceBase",
                table: "InvoiceBase",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceBase_Clients_ClientId",
                table: "InvoiceBase",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceBase_Currencies_CurrencyId",
                table: "InvoiceBase",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceBase_InvoiceIdPatterns_IdentifierPatternId",
                table: "InvoiceBase",
                column: "IdentifierPatternId",
                principalTable: "InvoiceIdPatterns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceBase_UserCompany_UserCompanyId",
                table: "InvoiceBase",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLines_InvoiceBase_InvoiceBaseId",
                table: "InvoiceLines",
                column: "InvoiceBaseId",
                principalTable: "InvoiceBase",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceBase_Clients_ClientId",
                table: "InvoiceBase");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceBase_Currencies_CurrencyId",
                table: "InvoiceBase");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceBase_InvoiceIdPatterns_IdentifierPatternId",
                table: "InvoiceBase");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceBase_UserCompany_UserCompanyId",
                table: "InvoiceBase");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceLines_InvoiceBase_InvoiceBaseId",
                table: "InvoiceLines");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InvoiceBase",
                table: "InvoiceBase");

            migrationBuilder.RenameTable(
                name: "InvoiceBase",
                newName: "Estimates");

            migrationBuilder.RenameColumn(
                name: "InvoiceBaseId",
                table: "InvoiceLines",
                newName: "EstimateId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceLines_InvoiceBaseId",
                table: "InvoiceLines",
                newName: "IX_InvoiceLines_EstimateId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceBase_UserCompanyId",
                table: "Estimates",
                newName: "IX_Estimates_UserCompanyId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceBase_IdentifierPatternId",
                table: "Estimates",
                newName: "IX_Estimates_IdentifierPatternId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceBase_CurrencyId",
                table: "Estimates",
                newName: "IX_Estimates_CurrencyId");

            migrationBuilder.RenameIndex(
                name: "IX_InvoiceBase_ClientId",
                table: "Estimates",
                newName: "IX_Estimates_ClientId");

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
                name: "FK_Estimates_Currencies_CurrencyId",
                table: "Estimates",
                column: "CurrencyId",
                principalTable: "Currencies",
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
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceLines_Estimates_EstimateId",
                table: "InvoiceLines",
                column: "EstimateId",
                principalTable: "Estimates",
                principalColumn: "Id");
        }
    }
}
