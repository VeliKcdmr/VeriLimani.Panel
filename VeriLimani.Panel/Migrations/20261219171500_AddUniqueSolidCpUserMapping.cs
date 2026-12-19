using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeriLimani.Panel.Migrations;

/// <inheritdoc />
public partial class _20261219171500_AddUniqueSolidCpUserMapping : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // NULL olmayan SolidCP kullanıcı kimliklerinin benzersiz olmasını sağlar.
        migrationBuilder.CreateIndex(
            name: "IX_Customers_SolidCpUserId",
            table: "Customers",
            column: "SolidCpUserId",
            unique: true,
            filter: "[SolidCpUserId] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        // Geri alma sırasında yalnızca eklenen benzersiz indeksi kaldırır.
        migrationBuilder.DropIndex(
            name: "IX_Customers_SolidCpUserId",
            table: "Customers");
    }
}