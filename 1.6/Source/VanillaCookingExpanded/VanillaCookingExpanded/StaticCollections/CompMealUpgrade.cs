using Verse;

namespace VanillaCookingExpanded
{
    public sealed class CompProperties_MealUpgrade : CompProperties
    {
        public CompProperties_MealUpgrade()
        {
            compClass = typeof(CompMealUpgrade);
        }
    }

    public sealed class CompMealUpgrade : ThingComp
    {
        public ThingDef OriginalDef;

        public override void PostExposeData()
        {
            Scribe_Defs.Look(ref OriginalDef, "vceOriginalMealDef");
        }

        // Each stack has one origin so the bill can count exactly the meals it could have produced.
        public override bool AllowStackWith(Thing other)
        {
            return OriginalDef == other.TryGetComp<CompMealUpgrade>()?.OriginalDef;
        }

        public override void PostSplitOff(Thing piece)
        {
            piece.TryGetComp<CompMealUpgrade>().OriginalDef = OriginalDef;
        }
    }
}
