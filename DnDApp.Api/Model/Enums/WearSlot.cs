namespace DnDApp.Api.Model
{
    // Milyen fajta helyre vehető fel egy tárgy (Item.WearSlot).
    // Ebből számoljuk ki, melyik konkrét EquipmentSlot(ok)ba mehet:
    //   Ring → Ring1 vagy Ring2
    //   Hand → fegyver, pajzs, fáklya; a pontos kéz a tárgy típusától függ (EquipmentRules)
    //   a többi → az azonos nevű slot
    public enum WearSlot
    {
        Head,
        Face,
        Throat,
        Shoulders,
        Body,
        Torso,
        Arms,
        Hands,
        Waist,
        Feet,
        Ring,
        Hand
    }
}
