namespace DnDApp.Api.Model
{
    // Melyik class / subclass melyik szinten milyen képességet ad (pl. Fighter 2: Action Surge)
    // Szintlépésnél ebből látszik, mit kap a karakter.
    public class ClassFeature
    {
        public int Id { get; set; }

        public int ClassId { get; set; }
        public CharacterClass Class { get; set; } = null!;

        // null = minden subclass megkapja; kitöltve = csak ez a subclass
        public int? SubClassId { get; set; }
        public SubClass? SubClass { get; set; }

        public int FeatureId { get; set; }
        public Feature Feature { get; set; } = null!;

        public int Level { get; set; }
    }
}
