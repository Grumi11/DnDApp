using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DnDApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class ItemGenerator : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceCount",
                table: "WeaponTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceSides",
                table: "WeaponTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageType",
                table: "WeaponTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceCount",
                table: "Weapons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceSides",
                table: "Weapons",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageType",
                table: "Weapons",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceCount",
                table: "WeaponTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceSides",
                table: "WeaponTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageType",
                table: "WeaponTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceCount",
                table: "Weapons");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceSides",
                table: "Weapons");

            migrationBuilder.DropColumn(
                name: "ExtraDamageType",
                table: "Weapons");
        }
    }
}
