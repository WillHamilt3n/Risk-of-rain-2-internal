using HarmonyLib;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(PauseTintController), "OnPauseStart")]
    static class PauseTintController_OnPauseStart_Patch
    {
        static bool Prefix()
        {
            return false;
        }
    }
}
