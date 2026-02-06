using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class addCurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "UserSettings",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "CurrencyId",
                table: "Estimates",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateTable(
                name: "Currencies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Currencies", x => x.Id);
                });
            
            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Id", "Name", "Code", "Symbol", "Created", "CreatedBy" },
                values: new object[] { 1, "Euro", "EUR", "€", DateTime.Now, "Migration" });

            migrationBuilder.CreateIndex(
                name: "IX_UserSettings_CurrencyId",
                table: "UserSettings",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Product_CurrencyId",
                table: "Product",
                column: "CurrencyId");

            migrationBuilder.CreateIndex(
                name: "IX_Estimates_CurrencyId",
                table: "Estimates",
                column: "CurrencyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Estimates_Currencies_CurrencyId",
                table: "Estimates",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_Currencies_CurrencyId",
                table: "Product",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserSettings_Currencies_CurrencyId",
                table: "UserSettings",
                column: "CurrencyId",
                principalTable: "Currencies",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Estimates_Currencies_CurrencyId",
                table: "Estimates");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_Currencies_CurrencyId",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_UserSettings_Currencies_CurrencyId",
                table: "UserSettings");

            migrationBuilder.DropTable(
                name: "Currencies");

            migrationBuilder.DropIndex(
                name: "IX_UserSettings_CurrencyId",
                table: "UserSettings");

            migrationBuilder.DropIndex(
                name: "IX_Product_CurrencyId",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Estimates_CurrencyId",
                table: "Estimates");

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "CurrencyId",
                table: "Estimates");
        }
    }
}
