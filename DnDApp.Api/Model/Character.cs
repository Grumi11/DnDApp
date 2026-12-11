using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Egy karakternek pontosan egy saját inventoryja (táskája) van
    [Index(nameof(InventoryId), IsUnique = true)]
    public class Character
    {
        public int Id { get; set; }

        // Melyik kampánytagsághoz tartozik (ebből jön a user és a kampány)
        public int CampaignMemberId { get; set; }
        public CampaignMember CampaignMember { get; set; } = null!;

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public int RaceId { get; set; }
        public Race Race { get; set; } = null!;

        public int InventoryId { get; set; }
        public Inventory Inventory { get; set; } = null!;

        public AbilityScores Abilities { get; set; } = new();

        // HP
        public int MaxHitPoints { get; set; }
        public int CurrentHitPoints { get; set; }
        public int TemporaryHitPoints { get; set; }

        // Halálmentők
        public int DeathSaveSuccesses { get; set; }
        public int DeathSaveFailures { get; set; }

        public bool Inspiration { get; set; }

        [MaxLength(30)]
        public string Alignment { get; set; } = string.Empty;
        public string Backstory { get; set; } = string.Empty;

        // Minden pénz rézben tárolva (1 gp = 100 cp)
        public int Copper { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Ha meghal / visszavonul: false, de megmarad az előzményekben
        public bool IsActive { get; set; } = true;

        // A kör állapota (BG3-szerűen): elhasználta-e már az actiont, bonus actiont, reactiont
        public bool ActionUsed { get; set; }
        public bool BonusActionUsed { get; set; }
        public bool ReactionUsed { get; set; }

        // Ismert / előkészített varázslatok
        public List<CharacterSpell> Spells { get; set; } = new();

        // Elhasznált erőforrások (spellslot, Second Wind, ...)
        public List<CharacterResourceUsage> ResourceUsages { get; set; } = new();

        // Multiclass: minden classhoz egy sor a szintjével
        public List<CharacterClassLevel> Classes { get; set; } = new();

        // Választott / DM által adott proficiencyk (a classból és fajból járók számolódnak)
        public List<CharacterProficiency> Proficiencies { get; set; } = new();

        // Számolt értékek (csak getter, nem lesz oszlop). A Classes-t Include-olni kell hozzá!
        public int TotalLevel => Classes.Sum(c => c.Level);
        public int ProficiencyBonus => 2 + (TotalLevel - 1) / 4;
    }
}
