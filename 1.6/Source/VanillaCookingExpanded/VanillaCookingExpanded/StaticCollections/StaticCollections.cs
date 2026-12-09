using System.Collections.Generic;
using Verse;

namespace VanillaCookingExpanded
{
    [StaticConstructorOnStartup]
    public static class StaticCollections
    {
        internal static readonly Dictionary<ThingDef, ThingDef> MealUpgrades = new Dictionary<ThingDef, ThingDef>
        {
            { InternalDefOf.MealSimple, InternalDefOf.MealFine },
            { InternalDefOf.MealFine, InternalDefOf.MealLavish },
            { InternalDefOf.MealFine_Meat, InternalDefOf.MealLavish_Meat },
            { InternalDefOf.MealFine_Veg, InternalDefOf.MealLavish_Veg },
            { InternalDefOf.VCE_SimpleBake, InternalDefOf.VCE_FineBake },
            { InternalDefOf.VCE_FineBake, InternalDefOf.VCE_LavishBake },
            { InternalDefOf.VCE_SimpleGrill, InternalDefOf.VCE_FineGrill },
            { InternalDefOf.VCE_FineGrill, InternalDefOf.VCE_LavishGrill },
        };

        public static List<ThingDef> allowedMeals = new List<ThingDef>(MealUpgrades.Keys);
    }
}
