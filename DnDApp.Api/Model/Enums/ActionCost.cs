namespace DnDApp.Api.Model
{
    // Mibe kerül egy akció a körben (BG3-ban: zöld kör, narancs háromszög, lila...)
    public enum ActionCost
    {
        Action,
        BonusAction,
        Reaction,
        Free,       // nem kerül semmibe (pl. Action Surge)
        Special     // hosszabb (pl. 1 perc, rituálé) – harcon kívül
    }
}
