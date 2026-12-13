using System.Collections.Generic;
using HarmonyLib;
using KSerialization;
using UnityEngine;

namespace FastInsulatedSelfSealingAirLock
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class AirlockConstructionCosts : KMonoBehaviour
    {
        [Serialize]
        private float[] constructionMass;

        // Doors saved before configurable recipes only consumed the original metal.
        internal float[] Mass => constructionMass ?? TUNING.BUILDINGS.CONSTRUCTION_MASS_KG.TIER3;

        internal void Record(float[] mass) => constructionMass = (float[])mass.Clone();
    }

    [HarmonyPatch(typeof(BuildingDef), nameof(BuildingDef.Build), new[] {
        typeof(int), typeof(Orientation), typeof(Storage), typeof(IList<Tag>),
        typeof(float), typeof(bool), typeof(float) })]
    internal static class RecordAirlockConstructionPatch
    {
        private static void Postfix(BuildingDef __instance, GameObject __result)
        {
            if (__instance.PrefabID == AirlockConstants.BuildingId && __result != null)
            {
                __result.GetComponent<AirlockConstructionCosts>()?.Record(__instance.Mass);
                __result.GetComponent<AirlockAutomation>()?.OnBuilt();
            }
        }
    }

    [HarmonyPatch(typeof(Deconstructable), "SpawnItemsFromConstruction", new[] {
        typeof(float), typeof(byte), typeof(int), typeof(WorkerBase) })]
    internal static class RefundAirlockConstructionPatch
    {
        private static void Prefix(Deconstructable __instance, out float[] __state)
        {
            __state = null;
            var costs = __instance.GetComponent<AirlockConstructionCosts>();
            var building = __instance.GetComponent<Building>();
            if (costs == null || building?.Def.PrefabID != AirlockConstants.BuildingId) return;
            // Let the native refund routine retain its disease, temperature, and debris
            // handling. The swap lasts only for this synchronous call on the sim thread.
            __state = building.Def.Mass;
            building.Def.Mass = costs.Mass;
        }

        private static void Finalizer(Deconstructable __instance, float[] __state)
        {
            if (__state != null) __instance.GetComponent<Building>().Def.Mass = __state;
        }
    }
}
