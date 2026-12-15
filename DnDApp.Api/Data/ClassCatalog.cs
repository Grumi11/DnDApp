using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Data
{
    // A class katalógus (2014 PHB + Artificer). Csak a hiányzó classokat adja hozzá (angol név alapján).
    // Egyelőre: hit die, varázslási típus és képesség, subclass szint, jártasságok.
    // A class featureök (Rage, Sneak Attack, ...) és a class spell listák később jönnek.
    public static class ClassCatalog
    {
        private static LocalizedText T(string en, string hu) => new(en, hu);

        // Egy class leírása. A jártasság-listában a "*" előtag jelzi, hogy multiclassnál is jár.
        private record ClassDef(string En, string Hu, string DescEn, string DescHu, int HitDie,
            SpellcastingType Casting, Ability? CastAbility, int SubClassLevel, string[] Proficiencies);

        private static readonly ClassDef[] Classes =
        {
            new("Barbarian", "Barbár",
                "A fierce warrior who channels primal rage in battle.",
                "Vad harcos, aki a csatában ősi dühét szabadítja el.",
                12, SpellcastingType.None, null, 3,
                new[] { "Light", "Medium", "*Shield", "*Simple weapons", "*Martial weapons", "Strength", "Constitution" }),
            new("Bard", "Bárd",
                "An inspiring magician whose power echoes the music of creation.",
                "Lelkesítő mágus, akinek ereje a teremtés zenéjét visszhangozza.",
                8, SpellcastingType.Full, Ability.Charisma, 3,
                new[] { "*Light", "Simple weapons", "Hand Crossbow", "Longsword", "Rapier", "Shortsword", "Dexterity", "Charisma" }),
            new("Cleric", "Pap",
                "A priestly champion who wields divine magic in service of a higher power.",
                "Papi bajnok, aki egy felsőbb hatalom szolgálatában isteni mágiát forgat.",
                8, SpellcastingType.Full, Ability.Wisdom, 1,
                new[] { "*Light", "*Medium", "*Shield", "Simple weapons", "Wisdom", "Charisma" }),
            new("Druid", "Druida",
                "A priest of the Old Faith, wielding the powers of nature and taking animal forms.",
                "A Régi Hit papja, aki a természet erőit forgatja, és állati alakokat ölt.",
                8, SpellcastingType.Full, Ability.Wisdom, 2,
                new[] { "*Light", "*Medium", "*Shield", "Club", "Dagger", "Dart", "Javelin", "Mace", "Quarterstaff",
                        "Scimitar", "Sickle", "Sling", "Spear", "Herbalism kit", "Intelligence", "Wisdom" }),
            new("Fighter", "Harcos",
                "A master of martial combat, skilled with a variety of weapons and armor.",
                "A fegyveres harc mestere, sokféle fegyverben és páncélban jártas.",
                10, SpellcastingType.None, null, 3,
                new[] { "*Light", "*Medium", "Heavy", "*Shield", "*Simple weapons", "*Martial weapons", "Strength", "Constitution" }),
            new("Monk", "Szerzetes",
                "A master of martial arts, harnessing the power of the body in pursuit of perfection.",
                "A harcművészetek mestere, aki a test erejét a tökéletesség szolgálatába állítja.",
                8, SpellcastingType.None, null, 3,
                new[] { "*Simple weapons", "*Shortsword", "Strength", "Dexterity" }),
            new("Paladin", "Paladin",
                "A holy warrior bound to a sacred oath.",
                "Szent harcos, akit szent eskü köt.",
                10, SpellcastingType.Half, Ability.Charisma, 3,
                new[] { "*Light", "*Medium", "Heavy", "*Shield", "*Simple weapons", "*Martial weapons", "Wisdom", "Charisma" }),
            new("Ranger", "Vadász",
                "A warrior who uses martial prowess and nature magic to combat threats on the edges of civilization.",
                "Harcos, aki fegyverforgatással és természetmágiával küzd a civilizáció peremén leselkedő veszélyek ellen.",
                10, SpellcastingType.Half, Ability.Wisdom, 3,
                new[] { "*Light", "*Medium", "*Shield", "*Simple weapons", "*Martial weapons", "Strength", "Dexterity" }),
            new("Rogue", "Zsivány",
                "A scoundrel who uses stealth and trickery to overcome obstacles and enemies.",
                "Gazfickó, aki lopakodással és csellel győzi le az akadályokat és az ellenfeleket.",
                8, SpellcastingType.None, null, 3,
                new[] { "*Light", "Simple weapons", "Hand Crossbow", "Longsword", "Rapier", "Shortsword",
                        "*Thieves' tools", "Dexterity", "Intelligence" }),
            new("Sorcerer", "Mágus",
                "A spellcaster who draws on inherent magic from a gift or bloodline.",
                "Varázshasználó, akinek a mágia veleszületett adomány vagy vérvonal öröksége.",
                6, SpellcastingType.Full, Ability.Charisma, 1,
                new[] { "Dagger", "Dart", "Sling", "Quarterstaff", "Light Crossbow", "Constitution", "Charisma" }),
            new("Warlock", "Boszorkánymester",
                "A wielder of magic derived from a bargain with an extraplanar entity.",
                "Mágiahasználó, akinek ereje egy másvilági lénnyel kötött alkuból ered.",
                8, SpellcastingType.Pact, Ability.Charisma, 1,
                new[] { "*Light", "*Simple weapons", "Wisdom", "Charisma" }),
            new("Wizard", "Varázsló",
                "A scholarly magic-user capable of manipulating the structures of reality.",
                "Tudós mágiahasználó, aki képes a valóság szerkezetét alakítani.",
                6, SpellcastingType.Full, Ability.Intelligence, 2,
                new[] { "Dagger", "Dart", "Sling", "Quarterstaff", "Light Crossbow", "Intelligence", "Wisdom" }),
            new("Artificer", "Feltaláló",
                "A master of invention who channels magic into objects.",
                "A feltalálás mestere, aki tárgyakba csatornázza a mágiát.",
                8, SpellcastingType.Half, Ability.Intelligence, 3,
                new[] { "*Light", "*Medium", "*Shield", "Simple weapons", "*Thieves' tools", "*Tinker's tools",
                        "Constitution", "Intelligence" }),
        };

        // Konkrét fegyverek és eszközök, amik a jártasság katalógusból még hiányozhatnak
        private static readonly string[] Weapons =
        {
            "Hand Crossbow", "Longsword", "Rapier", "Shortsword", "Club", "Dagger", "Dart", "Javelin", "Mace",
            "Quarterstaff", "Scimitar", "Sickle", "Sling", "Spear", "Light Crossbow"
        };
        private static readonly string[] Tools = { "Thieves' tools", "Tinker's tools", "Herbalism kit" };

        public static async Task SeedAsync(AppDbContext db)
        {
            var existing = (await db.Classes.ToListAsync()).Select(c => c.Name.Get("en")).ToHashSet();
            var missing = Classes.Where(c => !existing.Contains(c.En)).ToList();
            if (missing.Count == 0) return;

            var proficiencies = await EnsureProficienciesAsync(db);

            foreach (var def in missing)
            {
                var cls = new CharacterClass
                {
                    Name = T(def.En, def.Hu),
                    Description = T(def.DescEn, def.DescHu),
                    HitDie = def.HitDie,
                    SpellcastingType = def.Casting,
                    SpellcastingAbility = def.CastAbility,
                    SubClassLevel = def.SubClassLevel
                };
                foreach (var entry in def.Proficiencies)
                {
                    bool onMulticlass = entry.StartsWith('*');
                    string name = entry.TrimStart('*');
                    cls.Proficiencies.Add(new ClassProficiency { Proficiency = proficiencies[name], GrantedOnMulticlass = onMulticlass });
                }
                db.Classes.Add(cls);
            }
            await db.SaveChangesAsync();
        }

        // Betölti a jártasság katalógust, és hozzáadja, ami a classokhoz kell, de még nincs benne
        private static async Task<Dictionary<string, Proficiency>> EnsureProficienciesAsync(AppDbContext db)
        {
            var all = await db.Proficiencies.ToListAsync();
            var byName = new Dictionary<string, Proficiency>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in all) byName.TryAdd(p.Name, p);

            void Add(Proficiency p)
            {
                if (byName.ContainsKey(p.Name)) return;
                db.Proficiencies.Add(p);
                byName[p.Name] = p;
            }

            foreach (var a in Enum.GetValues<Ability>())
                Add(new Proficiency { Type = ProficiencyType.SavingThrow, Name = a.ToString(), Ability = a });
            foreach (var c in Enum.GetValues<ArmorCategory>())
                Add(new Proficiency { Type = ProficiencyType.Armor, Name = c.ToString(), ArmorCategory = c });
            Add(new Proficiency { Type = ProficiencyType.Weapon, Name = "Simple weapons", WeaponCategory = WeaponCategory.Simple });
            Add(new Proficiency { Type = ProficiencyType.Weapon, Name = "Martial weapons", WeaponCategory = WeaponCategory.Martial });
            foreach (var w in Weapons) Add(new Proficiency { Type = ProficiencyType.Weapon, Name = w });
            foreach (var t in Tools) Add(new Proficiency { Type = ProficiencyType.Tool, Name = t });

            return byName;
        }
    }
}
