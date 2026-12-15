using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DnDApp.Api.Migrations
{
    /// <inheritdoc />
    public partial class DamageListsAndItemSpells : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceCount",
                table: "AmmunitionTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceSides",
                table: "AmmunitionTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageType",
                table: "AmmunitionTemplates");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceCount",
                table: "Ammunition");

            migrationBuilder.DropColumn(
                name: "ExtraDamageDiceSides",
                table: "Ammunition");

            migrationBuilder.DropColumn(
                name: "ExtraDamageType",
                table: "Ammunition");

            migrationBuilder.CreateTable(
                name: "ItemDamageBonuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    DiceCount = table.Column<int>(type: "integer", nullable: false),
                    DiceSides = table.Column<int>(type: "integer", nullable: false),
                    DamageType = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemDamageBonuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemDamageBonuses_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemSpells",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemId = table.Column<int>(type: "integer", nullable: false),
                    ChargesUsed = table.Column<int>(type: "integer", nullable: false),
                    SpellId = table.Column<int>(type: "integer", nullable: false),
                    MaxCharges = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemSpells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemSpells_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemSpells_Spells_SpellId",
                        column: x => x.SpellId,
                        principalTable: "Spells",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemTemplateDamageBonuses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemTemplateId = table.Column<int>(type: "integer", nullable: false),
                    DiceCount = table.Column<int>(type: "integer", nullable: false),
                    DiceSides = table.Column<int>(type: "integer", nullable: false),
                    DamageType = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTemplateDamageBonuses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemTemplateDamageBonuses_ItemTemplates_ItemTemplateId",
                        column: x => x.ItemTemplateId,
                        principalTable: "ItemTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ItemTemplateSpells",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ItemTemplateId = table.Column<int>(type: "integer", nullable: false),
                    SpellId = table.Column<int>(type: "integer", nullable: false),
                    MaxCharges = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemTemplateSpells", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemTemplateSpells_ItemTemplates_ItemTemplateId",
                        column: x => x.ItemTemplateId,
                        principalTable: "ItemTemplates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemTemplateSpells_Spells_SpellId",
                        column: x => x.SpellId,
                        principalTable: "Spells",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemDamageBonuses_ItemId",
                table: "ItemDamageBonuses",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSpells_ItemId",
                table: "ItemSpells",
                column: "ItemId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemSpells_SpellId",
                table: "ItemSpells",
                column: "SpellId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTemplateDamageBonuses_ItemTemplateId",
                table: "ItemTemplateDamageBonuses",
                column: "ItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTemplateSpells_ItemTemplateId",
                table: "ItemTemplateSpells",
                column: "ItemTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemTemplateSpells_SpellId",
                table: "ItemTemplateSpells",
                column: "SpellId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ItemDamageBonuses");

            migrationBuilder.DropTable(
                name: "ItemSpells");

            migrationBuilder.DropTable(
                name: "ItemTemplateDamageBonuses");

            migrationBuilder.DropTable(
                name: "ItemTemplateSpells");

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

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceCount",
                table: "AmmunitionTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceSides",
                table: "AmmunitionTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageType",
                table: "AmmunitionTemplates",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceCount",
                table: "Ammunition",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageDiceSides",
                table: "Ammunition",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ExtraDamageType",
                table: "Ammunition",
                type: "integer",
                nullable: true);
        }
    }
}
