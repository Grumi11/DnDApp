using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Proficiency katalógus: minden, amiben valaki jártas lehet.
    // A típustól függően más mező van kitöltve:
    //   Armor       → ArmorCategory (pl. Heavy)
    //   Weapon      → WeaponCategory (pl. Martial), vagy csak Name, ha konkrét fegyver (pl. "Longsword")
    //   SavingThrow → Ability (pl. Wisdom)
    //   Skill       → Ability is (pl. Stealth → Dexterity)
    //   Tool        → csak Name
    [Index(nameof(Type), nameof(Name), IsUnique = true)]
    public class Proficiency
    {
        public int Id { get; set; }

        public ProficiencyType Type { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public ArmorCategory? ArmorCategory { get; set; }
        public WeaponCategory? WeaponCategory { get; set; }
        public Ability? Ability { get; set; }
    }
}
