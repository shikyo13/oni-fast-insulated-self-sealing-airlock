using HarmonyLib;

namespace FastInsulatedSelfSealingAirLock
{
    [HarmonyPatch(typeof(Db), nameof(Db.Initialize))]
    public static class DatabasePatches
    {
        public static void Prefix()
        {
            string prefix = "STRINGS.BUILDINGS.PREFABS." + AirlockConstants.BuildingId.ToUpperInvariant();
            Strings.Add(prefix + ".NAME", ModStrings.Building.NAME);
            Strings.Add(prefix + ".EFFECT", ModStrings.Building.EFFECT);
            Strings.Add(prefix + ".DESC", ModStrings.Building.DESC);
        }

        public static void Postfix()
        {
            if (!RegisterResearchUnlock(Db.Get().Techs.TryGet(AirlockConstants.Tech)))
            {
                UnityEngine.Debug.LogWarning("[FISSAC] Research tech " + AirlockConstants.Tech
                    + " is unavailable; the airlock research unlock was not registered.");
            }
            ModUtil.AddBuildingToPlanScreen(
                AirlockConstants.Category,
                AirlockConstants.BuildingId,
                "doors",
                AirlockConstants.AfterBuildingId,
                ModUtil.BuildingOrdering.After);
        }

        internal static bool RegisterResearchUnlock(Tech tech)
        {
            if (tech == null) return false;
            if (!tech.unlockedItemIDs.Contains(AirlockConstants.BuildingId))
                tech.unlockedItemIDs.Add(AirlockConstants.BuildingId);
            return true;
        }
    }
}
