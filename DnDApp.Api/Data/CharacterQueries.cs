using DnDApp.Api.Model;
using Microsoft.EntityFrameworkCore;

namespace DnDApp.Api.Data
{
    public static class CharacterQueries
    {
        // Mindent betölt, ami a karakterlap és a statok számolásához kell.
        // AsSplitQuery: több kisebb lekérdezés egy óriási join helyett (sok listát töltünk be egyszerre)
        public static IQueryable<Character> WithEverything(this IQueryable<Character> characters) =>
            characters
                .Include(c => c.Race).ThenInclude(r => r.Modifiers)
                .Include(c => c.Race).ThenInclude(r => r.Features).ThenInclude(rf => rf.Feature)
                .Include(c => c.Race).ThenInclude(r => r.Proficiencies).ThenInclude(rp => rp.Proficiency)
                .Include(c => c.Classes).ThenInclude(cl => cl.Class).ThenInclude(cc => cc.Proficiencies).ThenInclude(cp => cp.Proficiency)
                .Include(c => c.Classes).ThenInclude(cl => cl.Class).ThenInclude(cc => cc.Features).ThenInclude(cf => cf.Feature)
                .Include(c => c.Proficiencies).ThenInclude(p => p.Proficiency)
                .Include(c => c.Classes).ThenInclude(cl => cl.SubClass)
                .Include(c => c.Spells).ThenInclude(cs => cs.Spell)
                .Include(c => c.ResourceUsages)
                .Include(c => c.Inventory).ThenInclude(inv => inv.Items).ThenInclude(item => item.Modifiers)
                .Include(c => c.Inventory).ThenInclude(inv => inv.Items).ThenInclude(item => item.DamageBonuses)
                .Include(c => c.Inventory).ThenInclude(inv => inv.Items).ThenInclude(item => item.Spells).ThenInclude(s => s.Spell)
                .AsSplitQuery();
    }
}
