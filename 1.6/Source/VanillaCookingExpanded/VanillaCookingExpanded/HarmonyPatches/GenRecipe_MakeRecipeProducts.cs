using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaCookingExpanded
{
    [HarmonyPatch(typeof(GenRecipe), nameof(GenRecipe.MakeRecipeProducts))]
    public static class VanillaCookingExpanded_GenRecipe_MakeRecipeProducts_Patch
    {
        public static IEnumerable<Thing> Postfix(IEnumerable<Thing> values, RecipeDef recipeDef, Pawn worker)
        {
            List<Thing> products = values.ToList();
            if (recipeDef.products == null || worker == null)
                return products;

            if (Rand.Chance(worker.GetStatValue(InternalDefOf.VCE_FoodImprovementChance)))
            {
                for (int i = 0; i < products.Count; i++)
                {
                    Thing product = products[i];
                    if (StaticCollections.allowedMeals.Contains(product.def) &&
                        StaticCollections.MealUpgrades.TryGetValue(product.def, out ThingDef upgradedDef))
                        products[i] = Upgrade(product, upgradedDef);
                }
            }

            if (Rand.Chance(worker.GetStatValue(InternalDefOf.VCEF_FoodCondimentChance)))
            {
                foreach (Thing product in products)
                {
                    if (product.def.ingestible?.IsMeal != true)
                        continue;

                    CompIngredients ingredients = product.TryGetComp<CompIngredients>();
                    if (ingredients == null)
                        continue;

                    ThingDef condiment = DefDatabase<ThingDef>.AllDefsListForReading
                        .Where(def => def.thingCategories?.Contains(InternalDefOf.VCE_Condiments) == true &&
                            def != InternalDefOf.VCE_DigestibleResurrectorNanites)
                        .RandomElement();
                    ingredients.RegisterIngredient(condiment);
                }
            }

            return products;
        }

        private static Thing Upgrade(Thing original, ThingDef upgradedDef)
        {
            // ThingMaker initializes components from the destination def, including the grill's cold transform.
            Thing upgraded = ThingMaker.MakeThing(upgradedDef);
            upgraded.stackCount = original.stackCount;
            upgraded.StyleDef = original.StyleDef;
            upgraded.StyleSourcePrecept = original.StyleSourcePrecept;
            upgraded.overrideGraphicIndex = original.overrideGraphicIndex;

            CompIngredients originalIngredients = original.TryGetComp<CompIngredients>();
            CompIngredients upgradedIngredients = upgraded.TryGetComp<CompIngredients>();
            if (originalIngredients != null && upgradedIngredients != null)
            {
                foreach (ThingDef ingredient in originalIngredients.ingredients)
                    upgradedIngredients.RegisterIngredient(ingredient);
            }

            // The recipe already rolled food poisoning. Carry the result over without rolling again.
            CompFoodPoisonable poison = original.TryGetComp<CompFoodPoisonable>();
            if (poison != null && poison.PoisonPercent > 0f)
                upgraded.TryGetComp<CompFoodPoisonable>()?.SetPoisoned(poison.Cause);

            upgraded.TryGetComp<CompMealUpgrade>().OriginalDef = original.def;
            original.Destroy();
            return upgraded;
        }
    }
}
