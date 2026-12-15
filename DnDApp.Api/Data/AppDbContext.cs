using DnDApp.Api.Model;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Data
{
    // IdentityDbContext: a saját táblák mellett az Identity táblái is létrejönnek
    // (AspNetUsers, AspNetRoles, ...). <User, szerepkör típusa, kulcs típusa>
    public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Kampány
        public DbSet<Campaign> Campaigns => Set<Campaign>();
        public DbSet<CampaignMember> CampaignMembers => Set<CampaignMember>();

        // Karakter
        public DbSet<Character> Characters => Set<Character>();
        public DbSet<Race> Races => Set<Race>();
        public DbSet<RaceFeature> RaceFeatures => Set<RaceFeature>();
        public DbSet<RaceSpell> RaceSpells => Set<RaceSpell>();
        public DbSet<RaceProficiency> RaceProficiencies => Set<RaceProficiency>();
        public DbSet<Feature> Features => Set<Feature>();
        public DbSet<RaceModifier> RaceModifiers => Set<RaceModifier>();

        // Class
        public DbSet<CharacterClass> Classes => Set<CharacterClass>();
        public DbSet<SubClass> SubClasses => Set<SubClass>();
        public DbSet<CharacterClassLevel> CharacterClassLevels => Set<CharacterClassLevel>();
        public DbSet<ClassFeature> ClassFeatures => Set<ClassFeature>();
        public DbSet<ClassSpell> ClassSpells => Set<ClassSpell>();
        public DbSet<ClassProficiency> ClassProficiencies => Set<ClassProficiency>();
        public DbSet<Proficiency> Proficiencies => Set<Proficiency>();
        public DbSet<CharacterProficiency> CharacterProficiencies => Set<CharacterProficiency>();

        // Spell
        public DbSet<Spell> Spells => Set<Spell>();
        public DbSet<CharacterSpell> CharacterSpells => Set<CharacterSpell>();
        public DbSet<CharacterResourceUsage> CharacterResourceUsages => Set<CharacterResourceUsage>();

        // Tárgyak
        public DbSet<Inventory> Inventories => Set<Inventory>();
        public DbSet<Item> Items => Set<Item>();
        public DbSet<Weapon> Weapons => Set<Weapon>();
        public DbSet<Armor> Armors => Set<Armor>();
        public DbSet<Ammunition> Ammunition => Set<Ammunition>();
        public DbSet<Consumable> Consumables => Set<Consumable>();
        public DbSet<ItemModifier> ItemModifiers => Set<ItemModifier>();
        public DbSet<ItemDamageBonus> ItemDamageBonuses => Set<ItemDamageBonus>();
        public DbSet<ItemSpell> ItemSpells => Set<ItemSpell>();
        public DbSet<ItemTemplate> ItemTemplates => Set<ItemTemplate>();
        public DbSet<WeaponTemplate> WeaponTemplates => Set<WeaponTemplate>();
        public DbSet<ArmorTemplate> ArmorTemplates => Set<ArmorTemplate>();
        public DbSet<AmmunitionTemplate> AmmunitionTemplates => Set<AmmunitionTemplate>();
        public DbSet<ConsumableTemplate> ConsumableTemplates => Set<ConsumableTemplate>();
        public DbSet<ItemTemplateModifier> ItemTemplateModifiers => Set<ItemTemplateModifier>();
        public DbSet<ItemTemplateDamageBonus> ItemTemplateDamageBonuses => Set<ItemTemplateDamageBonus>();
        public DbSet<ItemTemplateSpell> ItemTemplateSpells => Set<ItemTemplateSpell>();

        // NPC
        public DbSet<CreatureTemplate> CreatureTemplates => Set<CreatureTemplate>();
        public DbSet<Npc> Npcs => Set<Npc>();
        public DbSet<Shop> Shops => Set<Shop>();

        // Típus szintű beállítások: minden LocalizedText mező jsonb oszlop lesz, JSON átalakítással
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);

            configurationBuilder.Properties<LocalizedText>()
                .HaveConversion<LocalizedTextConverter, LocalizedTextComparer>()
                .HaveColumnType("jsonb");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Az Identity saját beállításai, ez mindig kell
            base.OnModelCreating(modelBuilder);

            // Öröklés: minden osztálynak saját tábla (Items + Weapons + Armors),
            // a leszármazott sor Id-ja megegyezik az ős soréval
            modelBuilder.Entity<Item>().UseTptMappingStrategy();
            modelBuilder.Entity<ItemTemplate>().UseTptMappingStrategy();

            // Adatbázis szintű alapérték is, hogy a már meglévő sorok 1 darabot kapjanak (ne 0-t)
            modelBuilder.Entity<Item>().Property(i => i.Quantity).HasDefaultValue(1);

            // Egy-az-egyhez: a Shop tartalmazza az idegen kulcsot (NpcId)
            modelBuilder.Entity<Shop>()
                .HasOne(s => s.Npc)
                .WithOne(n => n.Shop)
                .HasForeignKey<Shop>(s => s.NpcId);
        }
    }
}
