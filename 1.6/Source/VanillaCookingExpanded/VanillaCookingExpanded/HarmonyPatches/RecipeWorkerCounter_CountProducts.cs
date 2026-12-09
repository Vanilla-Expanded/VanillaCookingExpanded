using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace VanillaCookingExpanded
{
    [HarmonyPatch(typeof(RecipeWorkerCounter), nameof(RecipeWorkerCounter.CountProducts))]
    internal static class RecipeWorkerCounter_CountProducts
    {
        private static void Postfix(RecipeWorkerCounter __instance, Bill_Production bill, ref int __result)
        {
            ThingDef original = bill.recipe.products[0].thingDef;
            if (!StaticCollections.MealUpgrades.TryGetValue(original, out ThingDef upgraded))
                return;

            ISlotGroup stockpile = bill.GetIncludeSlotGroup();
            if (stockpile != null)
            {
                __result += Count(stockpile.HeldThings, __instance, bill, original, upgraded);
                return;
            }

            Map map = bill.Map;
            // Match vanilla's resource-counter shortcut for unrestricted bills. Loose meals
            // on the ground should only count when the original product would also count there.
            if (original.CountAsResource && !bill.includeEquipped &&
                bill.hpRange.min == 0f && bill.hpRange.max == 1f &&
                bill.qualityRange.min == QualityCategory.Awful &&
                bill.qualityRange.max == QualityCategory.Legendary && !bill.limitToAllowedStuff)
            {
                foreach (SlotGroup storage in map.haulDestinationManager.AllGroupsListForReading)
                    __result += Count(storage.HeldThings, __instance, bill, original, upgraded, freshOnly: true);
            }
            else
            {
                __result += Count(map.listerThings.ThingsOfDef(upgraded), __instance, bill, original, upgraded);
                foreach (IHaulSource source in map.haulDestinationManager.AllHaulSourcesListForReading)
                    __result += Count(source.GetDirectlyHeldThings(), __instance, bill, original, upgraded);
            }

            foreach (Pawn pawn in map.mapPawns.SpawnedPawnsInFaction(Faction.OfPlayer))
            {
                Thing carried = pawn.carryTracker?.CarriedThing;
                if (Counts(carried, __instance, bill, original, upgraded))
                    __result += carried.stackCount;
            }

            if (bill.includeEquipped)
            {
                foreach (Pawn pawn in map.mapPawns.FreeColonistsSpawned)
                    __result += Count(pawn.inventory.innerContainer, __instance, bill, original, upgraded);
            }
        }

        private static int Count(IEnumerable<Thing> things, RecipeWorkerCounter counter,
            Bill_Production bill, ThingDef original, ThingDef upgraded, bool freshOnly = false)
        {
            int count = 0;
            foreach (Thing thing in things)
            {
                if (Counts(thing, counter, bill, original, upgraded) && (!freshOnly || !thing.IsNotFresh()))
                    count += thing.stackCount;
            }
            return count;
        }

        private static bool Counts(Thing thing, RecipeWorkerCounter counter, Bill_Production bill,
            ThingDef original, ThingDef upgraded)
        {
            return thing?.def == upgraded && thing.TryGetComp<CompMealUpgrade>()?.OriginalDef == original &&
                counter.CountValidThing(thing, bill, upgraded);
        }
    }
}
