using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Data
{
    // A tárgygenerátor sablon katalógusa: a 2014 PHB fegyverei és páncéljai, gyógyitalok,
    // lőszer alapok, és üres varázstárgy alapok (gyűrű, köpeny...), amikre a DM tesz bónuszt.
    public static class TemplateCatalog
    {
        private static LocalizedText T(string en, string hu) => new(en, hu);

        // ár: aranyban (gp) → rézben tároljuk
        private static int Gp(decimal gp) => (int)(gp * 100);

        // Csak azokat a sablonokat adja hozzá, amik (angol név alapján) még nincsenek az adatbázisban,
        // így ha bővül a katalógus (pl. Net, Wand), az új elemek nullázás nélkül is bekerülnek.
        public static async Task SeedAsync(AppDbContext db)
        {
            var templates = new List<ItemTemplate>();
            templates.AddRange(Weapons());
            templates.AddRange(Armors());
            templates.AddRange(Potions());
            templates.AddRange(AmmunitionBases());
            templates.AddRange(WondrousBases());

            var existing = (await db.ItemTemplates.ToListAsync()).Select(t => t.Name.Get("en")).ToHashSet();
            var missing = templates.Where(t => !existing.Contains(t.Name.Get("en"))).ToList();
            if (missing.Count == 0) return;

            db.ItemTemplates.AddRange(missing);
            await db.SaveChangesAsync();
        }

        // ===================== Fegyverek =====================

        private const WeaponProperty Light = WeaponProperty.Light, Finesse = WeaponProperty.Finesse,
            Heavy = WeaponProperty.Heavy, TwoHanded = WeaponProperty.TwoHanded, Versatile = WeaponProperty.Versatile,
            Thrown = WeaponProperty.Thrown, Reach = WeaponProperty.Reach, Loading = WeaponProperty.Loading,
            Ammo = WeaponProperty.Ammunition, Special = WeaponProperty.Special, None = WeaponProperty.None;

        private static WeaponTemplate Melee(string en, string hu, WeaponCategory category, int count, int sides, DamageType type,
            WeaponProperty props, decimal weight, decimal gp, string? icon = null, int? rangeNormal = null, int? rangeLong = null) => new()
        {
            Name = T(en, hu), WearSlot = WearSlot.Hand, Category = category,
            DamageDiceCount = count, DamageDiceSides = sides, DamageType = type, Properties = props,
            RangeNormal = rangeNormal, RangeLong = rangeLong,   // hajítható fegyvereknél
            Weight = weight, ValueInCopper = Gp(gp), Icon = icon
        };

        private static WeaponTemplate Ranged(string en, string hu, WeaponCategory category, int count, int sides, DamageType type,
            WeaponProperty props, decimal weight, decimal gp, AmmunitionType? ammo, int rangeNormal, int rangeLong, string icon) => new()
        {
            Name = T(en, hu), WearSlot = WearSlot.Hand, Category = category, IsRanged = true,
            DamageDiceCount = count, DamageDiceSides = sides, DamageType = type, Properties = props,
            AmmunitionType = ammo, RangeNormal = rangeNormal, RangeLong = rangeLong,
            Weight = weight, ValueInCopper = Gp(gp), Icon = icon
        };

        private static IEnumerable<ItemTemplate> Weapons()
        {
            const WeaponCategory S = WeaponCategory.Simple, M = WeaponCategory.Martial;
            const DamageType B = DamageType.Bludgeoning, P = DamageType.Piercing, Sl = DamageType.Slashing;

            return new ItemTemplate[]
            {
                // Egyszerű közelharci
                Melee("Club", "Bunkó", S, 1, 4, B, Light, 2, 0.1m),
                Melee("Dagger", "Tőr", S, 1, 4, P, Finesse | Light | Thrown, 1, 2, "dagger", 20, 60),
                Melee("Greatclub", "Nagy bunkó", S, 1, 8, B, TwoHanded, 10, 0.2m),
                Melee("Handaxe", "Kézi fejsze", S, 1, 6, Sl, Light | Thrown, 2, 5, "axe", 20, 60),
                Melee("Javelin", "Gerely", S, 1, 6, P, Thrown, 2, 0.5m, null, 30, 120),
                Melee("Light Hammer", "Könnyű kalapács", S, 1, 4, B, Light | Thrown, 2, 2, null, 20, 60),
                Melee("Mace", "Buzogány", S, 1, 6, B, None, 4, 5),
                Melee("Quarterstaff", "Bot", S, 1, 6, B, Versatile, 4, 0.2m),
                Melee("Sickle", "Sarló", S, 1, 4, Sl, Light, 2, 1),
                Melee("Spear", "Lándzsa", S, 1, 6, P, Thrown | Versatile, 3, 1, null, 20, 60),

                // Egyszerű távolsági
                Ranged("Light Crossbow", "Könnyű számszeríj", S, 1, 8, P, Ammo | Loading | TwoHanded, 5, 25, AmmunitionType.Bolt, 80, 320, "crossbow"),
                Ranged("Dart", "Dobónyíl", S, 1, 4, P, Finesse | Thrown, 0.25m, 0.05m, null, 20, 60, "dagger"),
                Ranged("Shortbow", "Rövid íj", S, 1, 6, P, Ammo | TwoHanded, 2, 25, AmmunitionType.Arrow, 80, 320, "bow"),
                Ranged("Sling", "Parittya", S, 1, 4, B, Ammo, 0, 0.1m, AmmunitionType.SlingBullet, 30, 120, "rope"),

                // Harci közelharci
                Melee("Battleaxe", "Csatabárd", M, 1, 8, Sl, Versatile, 4, 10, "axe"),
                Melee("Flail", "Cséphadaró", M, 1, 8, B, None, 2, 10),
                Melee("Glaive", "Glefa", M, 1, 10, Sl, Heavy | Reach | TwoHanded, 6, 20, "axe"),
                Melee("Greataxe", "Kétkezes bárd", M, 1, 12, Sl, Heavy | TwoHanded, 7, 30, "axe"),
                Melee("Greatsword", "Kétkezes kard", M, 2, 6, Sl, Heavy | TwoHanded, 6, 50),
                Melee("Halberd", "Alabárd", M, 1, 10, Sl, Heavy | Reach | TwoHanded, 6, 20, "axe"),
                Melee("Lance", "Kopja", M, 1, 12, P, Reach | Special, 6, 10),
                Melee("Longsword", "Hosszú kard", M, 1, 8, Sl, Versatile, 3, 15),
                Melee("Maul", "Kétkezes pöröly", M, 2, 6, B, Heavy | TwoHanded, 10, 10),
                Melee("Morningstar", "Hajnalcsillag", M, 1, 8, P, None, 4, 15),
                Melee("Pike", "Pika", M, 1, 10, P, Heavy | Reach | TwoHanded, 18, 5),
                Melee("Rapier", "Rapír", M, 1, 8, P, Finesse, 2, 25),
                Melee("Scimitar", "Szablya", M, 1, 6, Sl, Finesse | Light, 3, 25),
                Melee("Shortsword", "Rövid kard", M, 1, 6, P, Finesse | Light, 2, 10),
                Melee("Trident", "Szigony", M, 1, 6, P, Thrown | Versatile, 4, 5, null, 20, 60),
                Melee("War Pick", "Harci csákány", M, 1, 8, P, None, 2, 5, "axe"),
                Melee("Warhammer", "Harci kalapács", M, 1, 8, B, Versatile, 2, 15),
                Melee("Whip", "Ostor", M, 1, 4, Sl, Finesse | Reach, 3, 2, "rope"),

                // Harci távolsági
                Ranged("Blowgun", "Fúvócső", M, 1, 1, P, Ammo | Loading, 1, 10, AmmunitionType.BlowgunNeedle, 25, 100, "bow"),
                Ranged("Hand Crossbow", "Kézi számszeríj", M, 1, 6, P, Ammo | Light | Loading, 3, 75, AmmunitionType.Bolt, 30, 120, "crossbow"),
                Ranged("Heavy Crossbow", "Nehéz számszeríj", M, 1, 10, P, Ammo | Heavy | Loading | TwoHanded, 18, 50, AmmunitionType.Bolt, 100, 400, "crossbow"),
                Ranged("Longbow", "Hosszú íj", M, 1, 8, P, Ammo | Heavy | TwoHanded, 2, 50, AmmunitionType.Arrow, 150, 600, "bow"),
                // Net: nincs sebzése, a találat megbénítja (restrained) a célpontot
                NetTemplate(),
            };
        }

        private static WeaponTemplate NetTemplate() => new()
        {
            Name = T("Net", "Háló"), WearSlot = WearSlot.Hand, Category = WeaponCategory.Martial, IsRanged = true,
            DamageDiceCount = 0, DamageDiceSides = 0, DamageType = DamageType.Bludgeoning,
            Properties = Special | Thrown, RangeNormal = 5, RangeLong = 15, Weight = 3, ValueInCopper = Gp(1), Icon = "rope",
            Description = T("A Large or smaller creature hit by a net is restrained until it is freed (DC 10 Strength check, or 5 slashing damage to the net).",
                            "A hálóval eltalált Nagy vagy kisebb lény megbénul (restrained), amíg ki nem szabadul (DC 10 Erő próba, vagy 5 vágó sebzés a hálóra).")
        };

        // ===================== Páncélok =====================

        private static ArmorTemplate Armor(string en, string hu, ArmorCategory category, int ac, int? maxDex,
            int? strength, bool stealthDisadvantage, decimal weight, decimal gp) => new()
        {
            Name = T(en, hu), WearSlot = category == ArmorCategory.Shield ? WearSlot.Hand : WearSlot.Body,
            Category = category, BaseArmorClass = ac, MaxDexBonus = maxDex, StrengthRequirement = strength,
            StealthDisadvantage = stealthDisadvantage, Weight = weight, ValueInCopper = Gp(gp)
        };

        private static IEnumerable<ItemTemplate> Armors()
        {
            const ArmorCategory L = ArmorCategory.Light, Md = ArmorCategory.Medium, H = ArmorCategory.Heavy;
            return new ItemTemplate[]
            {
                Armor("Padded Armor", "Párnázott vért", L, 11, null, null, true, 8, 5),
                Armor("Leather Armor", "Bőrvért", L, 11, null, null, false, 10, 10),
                Armor("Studded Leather", "Szegecselt bőrvért", L, 12, null, null, false, 13, 45),
                Armor("Hide Armor", "Nyersbőr vért", Md, 12, 2, null, false, 12, 10),
                Armor("Chain Shirt", "Rövid láncing", Md, 13, 2, null, false, 20, 50),
                Armor("Scale Mail", "Pikkelyvért", Md, 14, 2, null, true, 45, 50),
                Armor("Breastplate", "Mellvért", Md, 14, 2, null, false, 20, 400),
                Armor("Half Plate", "Félvért", Md, 15, 2, null, true, 40, 750),
                Armor("Ring Mail", "Gyűrűs vért", H, 14, 0, null, true, 40, 30),
                Armor("Chain Mail", "Láncing", H, 16, 0, 13, true, 55, 75),
                Armor("Splint Armor", "Sínvért", H, 17, 0, 15, true, 60, 200),
                Armor("Plate Armor", "Lemezvért", H, 18, 0, 15, true, 65, 1500),
                Armor("Shield", "Pajzs", ArmorCategory.Shield, 2, null, null, false, 6, 10),
            };
        }

        // ===================== Gyógyitalok =====================

        private static ConsumableTemplate Potion(string en, string hu, int count, int bonus, Rarity rarity, decimal gp) => new()
        {
            Name = T(en, hu), Icon = "potion", Rarity = rarity, UseCost = ActionCost.Action,
            HealDiceCount = count, HealDiceSides = 4, HealBonus = bonus, Weight = 0.5m, ValueInCopper = Gp(gp),
            Description = T($"Regain {count}d4 + {bonus} hit points.", $"Visszaad {count}d4 + {bonus} HP-t.")
        };

        private static IEnumerable<ItemTemplate> Potions() => new ItemTemplate[]
        {
            Potion("Potion of Healing", "Gyógyital", 2, 2, Rarity.Common, 50),
            Potion("Potion of Greater Healing", "Erős gyógyital", 4, 4, Rarity.Uncommon, 150),
            Potion("Potion of Superior Healing", "Kiváló gyógyital", 8, 8, Rarity.Rare, 450),
            Potion("Potion of Supreme Healing", "Legfelsőbb gyógyital", 10, 20, Rarity.VeryRare, 1350),
        };

        // ===================== Lőszer alapok (a generátorral lesz belőlük különleges) =====================

        private static AmmunitionTemplate AmmoBase(string en, string hu, AmmunitionType type, decimal weight, decimal gp, string icon) => new()
        {
            Name = T(en, hu), AmmunitionType = type, Weight = weight, ValueInCopper = Gp(gp), Icon = icon
        };

        private static IEnumerable<ItemTemplate> AmmunitionBases() => new ItemTemplate[]
        {
            AmmoBase("Arrow", "Nyílvessző", AmmunitionType.Arrow, 0.05m, 0.05m, "arrow"),
            AmmoBase("Bolt", "Számszeríjvessző", AmmunitionType.Bolt, 0.075m, 0.05m, "bolt"),
            AmmoBase("Sling Bullet", "Parittyagolyó", AmmunitionType.SlingBullet, 0.075m, 0.04m, "gem"),
            AmmoBase("Blowgun Needle", "Fúvócső-tű", AmmunitionType.BlowgunNeedle, 0.02m, 0.02m, "arrow"),
        };

        // ===================== Varázstárgy alapok (üresek, a DM tesz rájuk bónuszt) =====================

        private static ItemTemplate Wondrous(string en, string hu, WearSlot? slot, decimal weight, string icon) => new()
        {
            Name = T(en, hu), WearSlot = slot, Weight = weight, Icon = icon
        };

        private static IEnumerable<ItemTemplate> WondrousBases() => new[]
        {
            Wondrous("Ring", "Gyűrű", WearSlot.Ring, 0, "ring"),
            Wondrous("Amulet", "Amulett", WearSlot.Throat, 0, "amulet"),
            Wondrous("Cloak", "Köpeny", WearSlot.Shoulders, 1, "cloak"),
            Wondrous("Boots", "Csizma", WearSlot.Feet, 1, "boots"),
            Wondrous("Gloves", "Kesztyű", WearSlot.Hands, 1, "gloves"),
            Wondrous("Bracers", "Karvédő", WearSlot.Arms, 1, "bracer"),
            Wondrous("Belt", "Öv", WearSlot.Waist, 1, "belt"),
            Wondrous("Helmet", "Sisak", WearSlot.Head, 2, "head"),
            Wondrous("Circlet", "Diadém", WearSlot.Head, 0, "head"),
            Wondrous("Goggles", "Szemüveg", WearSlot.Face, 0, "mask"),
            Wondrous("Robe", "Köntös", WearSlot.Torso, 4, "armor"),
            Wondrous("Torch", "Fáklya", WearSlot.Hand, 1, "torch"),
            // Egykezes varázspálca (kézben tartott tárgy; varázslatot a generátorban lehet rá tenni)
            Wondrous("Wand", "Varázspálca", WearSlot.Hand, 1, "wand"),
            Wondrous("Gem", "Drágakő", null, 0, "gem"),
            Wondrous("Scroll", "Tekercs", null, 0, "scroll"),
        };
    }
}
