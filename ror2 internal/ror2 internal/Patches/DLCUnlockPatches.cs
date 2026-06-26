using HarmonyLib;
using RoR2;
using RoR2.ExpansionManagement;
using RoR2.EntitlementManagement;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(Run), nameof(Run.IsExpansionEnabled))]
    static class Run_IsExpansionEnabled_Patch
    {
        static bool Prefix(ref bool __result)
        {
            if (Plugin.EnableUnlockDLC.Value)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(SurvivorDef), nameof(SurvivorDef.CheckRequiredExpansionEnabled))]
    static class SurvivorDef_CheckRequiredExpansionEnabled_Patch
    {
        static bool Prefix(ref bool __result)
        {
            if (Plugin.EnableUnlockDLC.Value)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }
}
