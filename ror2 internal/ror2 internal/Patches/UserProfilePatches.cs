using HarmonyLib;
using RoR2;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(UserProfile), nameof(UserProfile.HasUnlockable), typeof(UnlockableDef))]
    static class UserProfile_HasUnlockable_Patch
    {
        static bool Prefix(ref bool __result)
        {
            if (Plugin.EnableUnlockAll.Value)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(UserProfile), nameof(UserProfile.HasUnlockable), typeof(string))]
    static class UserProfile_HasUnlockableString_Patch
    {
        static bool Prefix(ref bool __result)
        {
            if (Plugin.EnableUnlockAll.Value)
            {
                __result = true;
                return false;
            }
            return true;
        }
    }
}
