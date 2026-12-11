using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Model
{
    // Milyen proficiencyket ad egy class
    [PrimaryKey(nameof(ClassId), nameof(ProficiencyId))]
    public class ClassProficiency
    {
        public int ClassId { get; set; }
        public CharacterClass Class { get; set; } = null!;

        public int ProficiencyId { get; set; }
        public Proficiency Proficiency { get; set; } = null!;

        // Multiclassnál csak egy részük jár, ha nem ez a kezdő class
        // (pl. Fighterbe multiclassolva: Light, Medium, Shield, Simple, Martial igen, Heavy és mentődobások nem)
        public bool GrantedOnMulticlass { get; set; }
    }
}
