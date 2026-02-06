using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class entitiesbyuser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserSettings",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "39796009-19bb-48ce-b35c-652d61ee6881");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "UserCompany",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "39796009-19bb-48ce-b35c-652d61ee6881");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Product",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "39796009-19bb-48ce-b35c-652d61ee6881");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "MessageTemplates",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "39796009-19bb-48ce-b35c-652d61ee6881");

            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "InvoiceIdPatterns",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "39796009-19bb-48ce-b35c-652d61ee6881");

            migrationBuilder.AlterColumn<int>(
                name: "UserCompanyId",
                table: "Estimates",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserCompanyId",
                table: "Clients",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_UserId",
                table: "Product",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageTemplates_UserId",
                table: "MessageTemplates",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_InvoiceIdPatterns_UserId",
                table: "InvoiceIdPatterns",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Clients_UserCompanyId",
                table: "Clients",
                column: "UserCompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clients_UserCompany_UserCompanyId",
                table: "Clients",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InvoiceIdPatterns_AspNetUsers_UserId",
                table: "InvoiceIdPatterns",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MessageTemplates_AspNetUsers_UserId",
                table: "MessageTemplates",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_AspNetUsers_UserId",
                table: "Product",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSettings_AspNetUsers_UserId",
                table: "UserSettings",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clients_UserCompany_UserCompanyId",
                table: "Clients");

            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_InvoiceIdPatterns_AspNetUsers_UserId",
                table: "InvoiceIdPatterns");

            migrationBuilder.DropForeignKey(
                name: "FK_MessageTemplates_AspNetUsers_UserId",
                table: "MessageTemplates");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_AspNetUsers_UserId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSettings_AspNetUsers_UserId",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_UserSettings_UserId",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_Product_UserId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_MessageTemplates_UserId",
                table: "MessageTemplates");

            migrationBuilder.DropIndex(
                name: "IX_InvoiceIdPatterns_UserId",
                table: "InvoiceIdPatterns");

            migrationBuilder.DropIndex(
                name: "IX_Clients_UserCompanyId",
                table: "Clients");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "UserCompany");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "MessageTemplates");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "InvoiceIdPatterns");

            migrationBuilder.DropColumn(
                name: "UserCompanyId",
                table: "Clients");

            migrationBuilder.AlterColumn<int>(
                name: "UserCompanyId",
                table: "Estimates",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_UserCompany_UserCompanyId",
                table: "Estimates",
                column: "UserCompanyId",
                principalTable: "UserCompany",
                principalColumn: "Id");
        }
    }
}
