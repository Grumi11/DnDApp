using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Data
{
    // Tesztadatok fejlesztéshez. Minden rész csak akkor fut, ha az még hiányzik az adatbázisból,
    // így új részek (pl. a sablon katalógus) nullázás nélkül is bekerülnek.
    public static class DevSeeder
    {
        public static async Task SeedAsync(AppDbContext db)
        {
            if (!await db.Campaigns.AnyAsync())
                await SeedCampaignAsync(db);

            await TemplateCatalog.SeedAsync(db);
            await SpellCatalog.SeedAsync(db);
            await ClassCatalog.SeedAsync(db);

            await EnsureDmChestAsync(db);
        }

        // A DM saját ládája: ide generálhat tárgyakat, amiket még nem adott oda senkinek
        private static async Task EnsureDmChestAsync(AppDbContext db)
        {
            if (await db.Inventories.AnyAsync(i => i.Type == InventoryType.Chest)) return;
            var campaign = await db.Campaigns.FirstOrDefaultAsync();
            if (campaign == null) return;

            db.Inventories.Add(new Inventory { CampaignId = campaign.Id, Name = "DM láda", Type = InventoryType.Chest });
            await db.SaveChangesAsync();
        }

        private static async Task SeedCampaignAsync(AppDbContext db)
        {

            // Felhasználók (jelszó nélkül, csak tesztre; a regisztráció később jön)
            var dm = NewUser("dm", "dm@test.local");
            var player = NewUser("player1", "player1@test.local");

            var campaign = new Campaign { Name = "Teszt kampány", DungeonMaster = dm };
            var member = new CampaignMember { User = player, Campaign = campaign };

            // --- Jártasság katalógus: 18 skill, 6 mentődobás, páncélok, fegyverek, eszközök ---
            var proficiencies = CreateProficiencyCatalog();
            db.Proficiencies.AddRange(proficiencies.Values);
            Proficiency P(string name) => proficiencies[name];

            // --- Faj: Mountain Dwarf (2014 PHB) ---
            var dwarf = new Race { Name = T("Mountain Dwarf", "Hegyi törpe"), Speed = 25 };
            dwarf.Modifiers.Add(new RaceModifier { Target = ModifierTarget.Strength, Type = ModifierType.Bonus, Value = 2 });
            dwarf.Modifiers.Add(new RaceModifier { Target = ModifierTarget.Constitution, Type = ModifierType.Bonus, Value = 2 });
            foreach (var feature in new[]
            {
                Feat("Darkvision", "Sötétlátás",
                    "You can see in dim light within 60 feet as if it were bright light, and in darkness as if it were dim light.",
                    "60 láb távolságig a félhomályban úgy látsz, mintha világos lenne, a sötétben pedig úgy, mintha félhomály lenne."),
                Feat("Dwarven Resilience", "Törpe szívósság",
                    "Advantage on saving throws against poison, and resistance against poison damage.",
                    "Előnnyel dobsz mentőt méreg ellen, és ellenállsz a méregsebzésnek."),
                Feat("Dwarven Combat Training", "Törpe harci kiképzés",
                    "Proficiency with the battleaxe, handaxe, light hammer and warhammer.",
                    "Jártas vagy a csatabárd, kézi fejsze, könnyű kalapács és harci kalapács használatában."),
                Feat("Stonecunning", "Kőismeret",
                    "Double proficiency bonus on History checks related to the origin of stonework.",
                    "Dupla proficiency bónuszt kapsz a kőmunkák eredetével kapcsolatos Történelem próbákra."),
                Feat("Dwarven Armor Training", "Törpe páncélkiképzés",
                    "Proficiency with light and medium armor.",
                    "Jártas vagy a könnyű és közepes páncélokban.")
            })
            {
                dwarf.Features.Add(new RaceFeature { Feature = feature });
            }
            foreach (var name in new[] { "Light", "Medium", "Battleaxe", "Handaxe", "Light hammer", "Warhammer", "Smith's tools" })
                dwarf.Proficiencies.Add(new RaceProficiency { Proficiency = P(name) });

            // --- Class: Fighter (2014 PHB) ---
            var fighter = new CharacterClass { Name = T("Fighter", "Harcos"), HitDie = 10 };
            // Multiclassnál (ha nem ez a kezdő class) csak ezek járnak: könnyű, közepes páncél, pajzs, egyszerű és harci fegyverek
            foreach (var (name, onMulticlass) in new[]
            {
                ("Light", true), ("Medium", true), ("Heavy", false), ("Shield", true),
                ("Simple weapons", true), ("Martial weapons", true),
                ("Strength", false), ("Constitution", false)
            })
            {
                fighter.Proficiencies.Add(new ClassProficiency { Proficiency = P(name), GrantedOnMulticlass = onMulticlass });
            }
            fighter.Features.Add(new ClassFeature
            {
                Level = 1,
                Feature = Feat("Fighting Style: Defense", "Harcmodor: Védekezés",
                    "While you are wearing armor, you gain a +1 bonus to AC.",
                    "Amíg páncélt viselsz, +1 bónuszt kapsz az AC-dre.")
            });
            fighter.Features.Add(new ClassFeature
            {
                Level = 1,
                Feature = Feat("Second Wind", "Második szél",
                    "Bonus action: regain 1d10 + fighter level hit points. Once per short or long rest.",
                    "Bónusz akcióként visszanyersz 1d10 + harcos szint HP-t. Rövid vagy hosszú pihenőnként egyszer.",
                    ActionCost.BonusAction, 1, RechargeType.ShortRest)
            });
            fighter.Features.Add(new ClassFeature
            {
                Level = 2,
                Feature = Feat("Action Surge", "Akciólöket",
                    "Take one additional action on your turn. Once per short or long rest.",
                    "A körödben egy plusz akciót hajthatsz végre. Rövid vagy hosszú pihenőnként egyszer.",
                    ActionCost.Free, 1, RechargeType.ShortRest)
            });

            var bag = new Inventory { Campaign = campaign, Name = "Thorin táskája", Type = InventoryType.Character };

            var thorin = new Character
            {
                Name = "Thorin",
                CampaignMember = member,
                Race = dwarf,
                Inventory = bag,
                Abilities = new AbilityScores
                {
                    Strength = 15,      // + 2 faj = 17
                    Dexterity = 14,
                    Constitution = 14,  // + 2 faj = 16
                    Intelligence = 10,
                    Wisdom = 12,
                    Charisma = 8
                },
                MaxHitPoints = 22,      // 1. szint: 10 + 3, 2. szint: 6 + 3 (CON módosító +3)
                CurrentHitPoints = 22,
                Copper = 4250 // 42 gp 5 sp
            };
            thorin.Classes.Add(new CharacterClassLevel { Class = fighter, Level = 2, IsStartingClass = true });
            // Választott skillek (Fighter: Athletics, Perception; háttér: Intimidation)
            foreach (var name in new[] { "Athletics", "Perception", "Intimidation" })
                thorin.Proficiencies.Add(new CharacterProficiency { Proficiency = P(name) });

            // Tárgyak Thorin táskájában
            const WeaponProperty Light = WeaponProperty.Light, Finesse = WeaponProperty.Finesse,
                Heavy = WeaponProperty.Heavy, TwoHanded = WeaponProperty.TwoHanded, Versatile = WeaponProperty.Versatile,
                Thrown = WeaponProperty.Thrown, Loading = WeaponProperty.Loading, Ammo = WeaponProperty.Ammunition;

            bag.Items.AddRange(new Item[]
            {
                // --- Közelharci fegyverek ---
                Melee(T("Longsword", "Hosszú kard"), WeaponCategory.Martial, 8, DamageType.Slashing, Versatile, 3, 1500),
                Melee(T("Greataxe", "Kétkezes bárd"), WeaponCategory.Martial, 12, DamageType.Slashing, Heavy | TwoHanded, 7, 3000, icon: "axe"),
                Melee(T("Shortsword", "Rövid kard"), WeaponCategory.Martial, 6, DamageType.Piercing, Finesse | Light, 2, 1000),
                Melee(T("Dagger", "Tőr"), WeaponCategory.Simple, 4, DamageType.Piercing, Finesse | Light | Thrown, 1, 200, icon: "dagger"),
                new Weapon
                {
                    Name = T("Moonblade +1", "Holdpenge +1"), WearSlot = WearSlot.Hand, Category = WeaponCategory.Martial,
                    DamageDiceCount = 1, DamageDiceSides = 8, DamageType = DamageType.Slashing, Properties = Versatile,
                    Weight = 3, ValueInCopper = 500000, Rarity = Rarity.VeryRare,
                    Description = T("Its edge sheds a silvery light.", "A penge éle ezüstös fényt áraszt."),
                    Modifiers =
                    {
                        new ItemModifier { Target = ModifierTarget.AttackRoll, Type = ModifierType.Bonus, Value = 1 },
                        new ItemModifier { Target = ModifierTarget.DamageRoll, Type = ModifierType.Bonus, Value = 1 }
                    }
                },

                // --- Távolsági fegyverek (két Hand Crossbow a két kézhez) ---
                Ranged(T("Light Crossbow", "Könnyű számszeríj"), WeaponCategory.Simple, 8, Ammo | Loading | TwoHanded, 5, 2500, AmmunitionType.Bolt, 80, 320, icon: "crossbow"),
                Ranged(T("Shortbow", "Rövid íj"), WeaponCategory.Simple, 6, Ammo | TwoHanded, 2, 2500, AmmunitionType.Arrow, 80, 320, icon: "bow"),
                Ranged(T("Hand Crossbow", "Kézi számszeríj"), WeaponCategory.Martial, 6, Ammo | Light | Loading, 3, 7500, AmmunitionType.Bolt, 30, 120, icon: "crossbow"),
                Ranged(T("Hand Crossbow", "Kézi számszeríj"), WeaponCategory.Martial, 6, Ammo | Light | Loading, 3, 7500, AmmunitionType.Bolt, 30, 120, icon: "crossbow"),

                // --- Páncélok, pajzs ---
                new Armor
                {
                    Name = T("Leather Armor", "Bőrvért"), WearSlot = WearSlot.Body, Category = ArmorCategory.Light,
                    BaseArmorClass = 11, MaxDexBonus = null, Weight = 10, ValueInCopper = 1000
                },
                new Armor
                {
                    Name = T("Chain Mail", "Láncing"), WearSlot = WearSlot.Body, Category = ArmorCategory.Heavy,
                    BaseArmorClass = 16, MaxDexBonus = 0, StrengthRequirement = 13, StealthDisadvantage = true,
                    Weight = 55, ValueInCopper = 7500
                },
                new Armor
                {
                    Name = T("Shield", "Pajzs"), WearSlot = WearSlot.Hand, Category = ArmorCategory.Shield,
                    BaseArmorClass = 2, Weight = 6, ValueInCopper = 1000
                },

                // --- Varázstárgyak ---
                new Item
                {
                    Name = T("Ring of Protection", "A védelem gyűrűje"), WearSlot = WearSlot.Ring, Rarity = Rarity.Rare,
                    Description = T("+1 AC and +1 to all saving throws.", "+1 AC és +1 minden mentődobásra."), ValueInCopper = 350000,
                    Modifiers =
                    {
                        new ItemModifier { Target = ModifierTarget.ArmorClass, Type = ModifierType.Bonus, Value = 1 },
                        new ItemModifier { Target = ModifierTarget.SavingThrows, Type = ModifierType.Bonus, Value = 1 }
                    }
                },
                new Item { Name = T("Silver Ring", "Ezüstgyűrű"), WearSlot = WearSlot.Ring, Description = T("A plain silver ring.", "Egyszerű ezüstgyűrű."), ValueInCopper = 2500 },
                new Item
                {
                    Name = T("Gauntlets of Ogre Power", "Az ogreerő kesztyűje"), WearSlot = WearSlot.Hands, Rarity = Rarity.Uncommon,
                    Description = T("Your Strength becomes 19 if it was lower.", "Az Erőd 19 lesz, ha alacsonyabb volt."), Weight = 1, ValueInCopper = 800000,
                    Modifiers = { new ItemModifier { Target = ModifierTarget.Strength, Type = ModifierType.SetTo, Value = 19 } }
                },
                new Item
                {
                    Name = T("Cloak of Protection", "A védelem köpenye"), WearSlot = WearSlot.Shoulders, Rarity = Rarity.Uncommon,
                    Description = T("+1 AC and +1 to all saving throws.", "+1 AC és +1 minden mentődobásra."), Weight = 1, ValueInCopper = 350000,
                    Modifiers =
                    {
                        new ItemModifier { Target = ModifierTarget.ArmorClass, Type = ModifierType.Bonus, Value = 1 },
                        new ItemModifier { Target = ModifierTarget.SavingThrows, Type = ModifierType.Bonus, Value = 1 }
                    }
                },
                new Item
                {
                    Name = T("Swiftstep Boots", "Fürgeláb csizma"), WearSlot = WearSlot.Feet, Rarity = Rarity.Rare, IsHomeBrew = true,
                    Description = T("Homebrew: +10 ft speed.", "Homebrew: +10 láb sebesség."), Weight = 1, ValueInCopper = 400000,
                    Modifiers = { new ItemModifier { Target = ModifierTarget.Speed, Type = ModifierType.Bonus, Value = 10 } }
                },
                new Item
                {
                    Name = T("Amulet of Health", "Az egészség amulettje"), WearSlot = WearSlot.Throat, Rarity = Rarity.Rare,
                    Description = T("Your Constitution becomes 19 if it was lower.", "Az Állóképességed 19 lesz, ha alacsonyabb volt."), ValueInCopper = 800000,
                    Modifiers = { new ItemModifier { Target = ModifierTarget.Constitution, Type = ModifierType.SetTo, Value = 19 } }
                },

                // --- Különleges lőszerek (a sima végtelen, abból nincs tárgy) ---
                SpecialAmmo(T("Arrow of Thunder", "Mennydörgő nyílvessző"), AmmunitionType.Arrow, 5, 4, DamageType.Thunder, Rarity.Uncommon,
                    T("Homebrew: on a hit, +1d4 thunder damage.", "Homebrew: találatkor +1d4 mennydörgés sebzés.")),
                SpecialAmmo(T("Arrow of Poison", "Mérgezett nyílvessző"), AmmunitionType.Arrow, 5, 4, DamageType.Poison, Rarity.Uncommon,
                    T("Homebrew: on a hit, +1d4 poison damage.", "Homebrew: találatkor +1d4 méreg sebzés.")),
                SpecialAmmo(T("Bolt of Fire", "Tüzes számszeríjvessző"), AmmunitionType.Bolt, 3, 6, DamageType.Fire, Rarity.Rare,
                    T("Homebrew: on a hit, +1d6 fire damage.", "Homebrew: találatkor +1d6 tűz sebzés.")),
                new Ammunition
                {
                    Name = T("+1 Arrow", "+1 nyílvessző"), AmmunitionType = AmmunitionType.Arrow, Quantity = 10, Icon = "arrow",
                    Rarity = Rarity.Uncommon, Weight = 0.05m, ValueInCopper = 2500,
                    Modifiers =
                    {
                        new ItemModifier { Target = ModifierTarget.AttackRoll, Type = ModifierType.Bonus, Value = 1 },
                        new ItemModifier { Target = ModifierTarget.DamageRoll, Type = ModifierType.Bonus, Value = 1 }
                    }
                },

                // --- Egyéb ---
                new Item { Name = T("Helmet", "Sisak"), WearSlot = WearSlot.Head, Weight = 2, ValueInCopper = 500 },
                new Item { Name = T("Torch", "Fáklya"), WearSlot = WearSlot.Hand, Description = T("Sheds bright light in a 20-foot radius.", "Fényt ad 20 láb sugarú körben."), Weight = 1, ValueInCopper = 1 },
                new Item { Name = T("Rope (50 ft)", "Kötél (50 láb)"), Icon = "rope", Description = T("Hempen rope.", "Kenderkötél."), Weight = 10, ValueInCopper = 100 },
                HealingPotion(3)
            });

            db.Characters.Add(thorin);

            // ===================== Második karakter: Elara, 5. szintű varázsló (spellekhez) =====================
            var player2 = NewUser("player2", "player2@test.local");
            var member2 = new CampaignMember { User = player2, Campaign = campaign };

            var human = new Race { Name = T("Human", "Ember"), Speed = 30 };
            foreach (var target in new[] { ModifierTarget.Strength, ModifierTarget.Dexterity, ModifierTarget.Constitution,
                                           ModifierTarget.Intelligence, ModifierTarget.Wisdom, ModifierTarget.Charisma })
            {
                human.Modifiers.Add(new RaceModifier { Target = target, Type = ModifierType.Bonus, Value = 1 });
            }

            var wizard = new CharacterClass
            {
                Name = T("Wizard", "Varázsló"), HitDie = 6, SubClassLevel = 2,
                SpellcastingType = SpellcastingType.Full, SpellcastingAbility = Ability.Intelligence
            };
            foreach (var (name, onMulticlass) in new[]
            {
                ("Dagger", false), ("Dart", false), ("Sling", false), ("Quarterstaff", false), ("Light Crossbow", false),
                ("Intelligence", false), ("Wisdom", false)
            })
            {
                wizard.Proficiencies.Add(new ClassProficiency { Proficiency = P(name), GrantedOnMulticlass = onMulticlass });
            }
            wizard.Features.Add(new ClassFeature
            {
                Level = 1,
                Feature = Feat("Arcane Recovery", "Mágikus regeneráció",
                    "Once per day during a short rest, recover spell slots with a combined level up to half your wizard level (rounded up).",
                    "Naponta egyszer, rövid pihenő alatt visszanyerhetsz spellslotokat, összesen a varázsló szinted felének megfelelő szintig (felfelé kerekítve).",
                    null, 1, RechargeType.LongRest)
            });

            var elaraBag = new Inventory { Campaign = campaign, Name = "Elara táskája", Type = InventoryType.Character };
            var quarterstaff = Melee(T("Quarterstaff", "Bot"), WeaponCategory.Simple, 6, DamageType.Bludgeoning, Versatile, 4, 20);
            quarterstaff.EquippedSlot = EquipmentSlot.MainHand;
            elaraBag.Items.AddRange(new Item[]
            {
                quarterstaff,
                Melee(T("Dagger", "Tőr"), WeaponCategory.Simple, 4, DamageType.Piercing, Finesse | Light | Thrown, 1, 200, icon: "dagger"),
                HealingPotion(2)
            });

            var elara = new Character
            {
                Name = "Elara",
                CampaignMember = member2,
                Race = human,
                Inventory = elaraBag,
                Abilities = new AbilityScores
                {
                    Strength = 8, Dexterity = 14, Constitution = 13,   // + 1 faj mindenre
                    Intelligence = 16, Wisdom = 12, Charisma = 10
                },
                MaxHitPoints = 32,      // 6 + 4 × 4, + 2 CON × 5 szint
                CurrentHitPoints = 32,
                Copper = 1500
            };
            elara.Classes.Add(new CharacterClassLevel { Class = wizard, Level = 5, IsStartingClass = true });
            foreach (var name in new[] { "Arcana", "History", "Investigation" })
                elara.Proficiencies.Add(new CharacterProficiency { Proficiency = P(name) });

            // --- Varázslatok ---
            var fireBolt = new Spell
            {
                Name = T("Fire Bolt", "Tűznyíl"), School = SpellSchool.Evocation, Level = 0,
                CastingCost = ActionCost.Action, RangeType = RangeType.Feet, RangeInFeet = 120,
                DurationType = DurationType.Instantaneous, HasVerbal = true, HasSomatic = true,
                IsSpellAttack = true, DamageDiceCount = 1, DamageDiceSides = 10, DamageType = DamageType.Fire,
                ScalesWithCharacterLevel = true,
                Description = T("Hurl a mote of fire at a creature or object within range. Make a ranged spell attack.",
                                "Egy tűzcsóvát hajítasz egy lényre vagy tárgyra. Távolsági varázslat-támadást dobsz.")
            };
            var rayOfFrost = new Spell
            {
                Name = T("Ray of Frost", "Fagysugár"), School = SpellSchool.Evocation, Level = 0,
                CastingCost = ActionCost.Action, RangeType = RangeType.Feet, RangeInFeet = 60,
                DurationType = DurationType.Instantaneous, HasVerbal = true, HasSomatic = true,
                IsSpellAttack = true, DamageDiceCount = 1, DamageDiceSides = 8, DamageType = DamageType.Cold,
                ScalesWithCharacterLevel = true,
                Description = T("A frigid beam strikes a creature; on a hit its speed is reduced by 10 feet until your next turn.",
                                "Jeges sugár; találat esetén a célpont sebessége 10 lábbal csökken a következő körödig.")
            };
            var mageHand = new Spell
            {
                Name = T("Mage Hand", "Mágikus kéz"), School = SpellSchool.Conjuration, Level = 0,
                CastingCost = ActionCost.Action, RangeType = RangeType.Feet, RangeInFeet = 30,
                DurationType = DurationType.Minutes, DurationAmount = 1, HasVerbal = true, HasSomatic = true,
                Description = T("A spectral, floating hand appears that can manipulate objects.",
                                "Egy lebegő, szellemkéz jelenik meg, ami tárgyakat tud mozgatni.")
            };
            var magicMissile = new Spell
            {
                Name = T("Magic Missile", "Mágikus lövedék"), School = SpellSchool.Evocation, Level = 1,
                CastingCost = ActionCost.Action, RangeType = RangeType.Feet, RangeInFeet = 120,
                DurationType = DurationType.Instantaneous, HasVerbal = true, HasSomatic = true,
                DamageDiceCount = 3, DamageDiceSides = 4, DamageBonus = 3, DamageType = DamageType.Force,
                ExtraDicePerSlotLevel = 1,
                Description = T("Three glowing darts automatically hit; each deals 1d4 + 1 force damage.",
                                "Három izzó lövedék, ami automatikusan talál; mindegyik 1d4 + 1 erő sebzést okoz."),
                HigherLevelDescription = T("One more dart for each slot level above 1st.", "Minden 1. feletti slot szintenként eggyel több lövedék.")
            };
            var shield = new Spell
            {
                Name = T("Shield", "Pajzs"), School = SpellSchool.Abjuration, Level = 1,
                CastingCost = ActionCost.Reaction, RangeType = RangeType.Self,
                DurationType = DurationType.Rounds, DurationAmount = 1, HasVerbal = true, HasSomatic = true,
                Description = T("Reaction when you are hit: +5 AC until the start of your next turn.",
                                "Reakció, amikor eltalálnak: +5 AC a következő köröd elejéig.")
            };
            var detectMagic = new Spell
            {
                Name = T("Detect Magic", "Mágia érzékelése"), School = SpellSchool.Divination, Level = 1,
                CastingCost = ActionCost.Action, RangeType = RangeType.Self, IsRitual = true, RequiresConcentration = true,
                DurationType = DurationType.Minutes, DurationAmount = 10, HasVerbal = true, HasSomatic = true,
                Description = T("Sense the presence of magic within 30 feet.", "30 láb sugarú körben érzékeled a mágiát.")
            };
            var mistyStep = new Spell
            {
                Name = T("Misty Step", "Ködlépés"), School = SpellSchool.Conjuration, Level = 2,
                CastingCost = ActionCost.BonusAction, RangeType = RangeType.Self,
                DurationType = DurationType.Instantaneous, HasVerbal = true,
                Description = T("Teleport up to 30 feet to an unoccupied space you can see.",
                                "Legfeljebb 30 lábra teleportálsz egy szabad, látható helyre.")
            };
            var fireball = new Spell
            {
                Name = T("Fireball", "Tűzgolyó"), School = SpellSchool.Evocation, Level = 3,
                CastingCost = ActionCost.Action, RangeType = RangeType.Feet, RangeInFeet = 150, AreaRadiusFeet = 20,
                DurationType = DurationType.Instantaneous, HasVerbal = true, HasSomatic = true, HasMaterial = true,
                MaterialDescription = T("a tiny ball of bat guano and sulfur", "egy kis golyó denevérguanóból és kénből"),
                SaveAbility = Ability.Dexterity, DamageDiceCount = 8, DamageDiceSides = 6, DamageType = DamageType.Fire,
                ExtraDicePerSlotLevel = 1,
                Description = T("A bright streak blossoms into an explosion. Each creature in a 20-foot radius makes a Dexterity save: 8d6 fire damage, half on a success.",
                                "Egy fénycsík robbanásba torkollik. 20 láb sugarú körben mindenki Ügyesség mentőt dob: 8d6 tűz sebzés, sikeres mentőnél a fele."),
                HigherLevelDescription = T("+1d6 for each slot level above 3rd.", "Minden 3. feletti slot szintenként +1d6.")
            };
            var counterspell = new Spell
            {
                Name = T("Counterspell", "Ellenvarázslat"), School = SpellSchool.Abjuration, Level = 3,
                CastingCost = ActionCost.Reaction, RangeType = RangeType.Feet, RangeInFeet = 60,
                DurationType = DurationType.Instantaneous, HasSomatic = true,
                Description = T("Interrupt a creature casting a spell; a spell of 3rd level or lower fails.",
                                "Megszakítod egy lény varázslását; a legfeljebb 3. szintű varázslat nem sikerül.")
            };

            foreach (var spell in new[] { fireBolt, rayOfFrost, mageHand, magicMissile, shield, detectMagic, mistyStep, fireball, counterspell })
            {
                wizard.Spells.Add(new ClassSpell { Spell = spell });
                elara.Spells.Add(new CharacterSpell
                {
                    Spell = spell,
                    Class = wizard,
                    IsPrepared = spell != detectMagic   // a Detect Magic rituáléként is mehet, nincs előkészítve
                });
            }

            db.Characters.Add(elara);
            await db.SaveChangesAsync();
        }

        private static Feature Feat(string en, string hu, string descriptionEn, string descriptionHu,
            ActionCost? cost = null, int? usesPerRest = null, RechargeType? recharge = null) =>
            new()
            {
                Name = T(en, hu), Description = T(descriptionEn, descriptionHu),
                ActionCost = cost, UsesPerRest = usesPerRest, Recharge = recharge
            };

        private static Consumable HealingPotion(int quantity) => new()
        {
            Name = T("Potion of Healing", "Gyógyital"), Icon = "potion", Quantity = quantity,
            Description = T("Regain 2d4 + 2 hit points.", "Visszaad 2d4 + 2 HP-t."),
            UseCost = ActionCost.Action, HealDiceCount = 2, HealDiceSides = 4, HealBonus = 2,
            Weight = 0.5m, ValueInCopper = 5000
        };

        // A jártasság katalógus, név szerint (a nevek angolul: a felület fordítja őket)
        private static Dictionary<string, Proficiency> CreateProficiencyCatalog()
        {
            var list = new List<Proficiency>();

            // 18 skill a hozzájuk tartozó ability-vel
            var skills = new (string Name, Ability Ability)[]
            {
                ("Acrobatics", Ability.Dexterity), ("Animal Handling", Ability.Wisdom), ("Arcana", Ability.Intelligence),
                ("Athletics", Ability.Strength), ("Deception", Ability.Charisma), ("History", Ability.Intelligence),
                ("Insight", Ability.Wisdom), ("Intimidation", Ability.Charisma), ("Investigation", Ability.Intelligence),
                ("Medicine", Ability.Wisdom), ("Nature", Ability.Intelligence), ("Perception", Ability.Wisdom),
                ("Performance", Ability.Charisma), ("Persuasion", Ability.Charisma), ("Religion", Ability.Intelligence),
                ("Sleight of Hand", Ability.Dexterity), ("Stealth", Ability.Dexterity), ("Survival", Ability.Wisdom)
            };
            list.AddRange(skills.Select(s => new Proficiency { Type = ProficiencyType.Skill, Name = s.Name, Ability = s.Ability }));

            // Mentődobások (a név az ability neve)
            list.AddRange(Enum.GetValues<Ability>().Select(a =>
                new Proficiency { Type = ProficiencyType.SavingThrow, Name = a.ToString(), Ability = a }));

            // Páncélok
            list.AddRange(Enum.GetValues<ArmorCategory>().Select(c =>
                new Proficiency { Type = ProficiencyType.Armor, Name = c.ToString(), ArmorCategory = c }));

            // Fegyverek: kategóriák és néhány konkrét fegyver
            list.Add(new Proficiency { Type = ProficiencyType.Weapon, Name = "Simple weapons", WeaponCategory = WeaponCategory.Simple });
            list.Add(new Proficiency { Type = ProficiencyType.Weapon, Name = "Martial weapons", WeaponCategory = WeaponCategory.Martial });
            foreach (var weapon in new[] { "Battleaxe", "Handaxe", "Light hammer", "Warhammer",
                                           "Dagger", "Dart", "Sling", "Quarterstaff", "Light Crossbow" })
                list.Add(new Proficiency { Type = ProficiencyType.Weapon, Name = weapon });

            // Eszközök
            foreach (var tool in new[] { "Smith's tools", "Brewer's supplies", "Mason's tools", "Thieves' tools" })
                list.Add(new Proficiency { Type = ProficiencyType.Tool, Name = tool });

            return list.ToDictionary(p => p.Name);
        }

        // Rövidítés a több nyelvű szöveghez: T("Longsword", "Hosszú kard")
        private static LocalizedText T(string en, string hu) => new(en, hu);

        private static Weapon Melee(LocalizedText name, WeaponCategory category, int dieSides, DamageType damageType,
            WeaponProperty properties, decimal weight, int valueInCopper, string? icon = null) => new()
        {
            Name = name, WearSlot = WearSlot.Hand, Category = category, Icon = icon,
            DamageDiceCount = 1, DamageDiceSides = dieSides, DamageType = damageType,
            Properties = properties, Weight = weight, ValueInCopper = valueInCopper
        };

        private static Weapon Ranged(LocalizedText name, WeaponCategory category, int dieSides,
            WeaponProperty properties, decimal weight, int valueInCopper, AmmunitionType ammunitionType,
            int rangeNormal, int rangeLong, string? icon = null) => new()
        {
            Name = name, WearSlot = WearSlot.Hand, Category = category, IsRanged = true, Icon = icon,
            AmmunitionType = ammunitionType, RangeNormal = rangeNormal, RangeLong = rangeLong,
            DamageDiceCount = 1, DamageDiceSides = dieSides, DamageType = DamageType.Piercing,
            Properties = properties, Weight = weight, ValueInCopper = valueInCopper
        };

        // Homebrew különleges lőszer extra sebzéssel (pl. Arrow of Thunder: +1d4 thunder)
        private static Ammunition SpecialAmmo(LocalizedText name, AmmunitionType type, int quantity, int extraDieSides,
            DamageType extraType, Rarity rarity, LocalizedText description) => new()
        {
            Name = name, AmmunitionType = type, Quantity = quantity, Rarity = rarity, Description = description,
            DamageBonuses = { new ItemDamageBonus { DiceCount = 1, DiceSides = extraDieSides, DamageType = extraType } },
            IsHomeBrew = true, Weight = 0.05m, ValueInCopper = 5000,
            Icon = type == AmmunitionType.Bolt ? "bolt" : "arrow"
        };

        private static User NewUser(string userName, string email) => new()
        {
            UserName = userName,
            NormalizedUserName = userName.ToUpperInvariant(),
            Email = email,
            NormalizedEmail = email.ToUpperInvariant(),
            SecurityStamp = Guid.NewGuid().ToString()
        };
    }
}
