using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeriLimani.Panel.Migrations;

/// <inheritdoc />
public partial class _20261219105053_AddSolidCpCustomerMapping : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "SolidCpUserId",
            table: "Customers",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "SolidCpUsername",
            table: "Customers",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "SolidCpUserId",
            table: "Customers");

        migrationBuilder.DropColumn(
            name: "SolidCpUsername",
            table: "Customers");
    }
}
