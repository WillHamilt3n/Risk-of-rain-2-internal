using HarmonyLib;
using RoR2;
using UnityEngine;
using UnityEngine.Networking;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(NetworkBehaviour), "get_hasAuthority")]
    static class NetworkBehaviour_hasAuthority_Patch
    {
        static bool Prefix(NetworkBehaviour __instance, ref bool __result)
        {
            if (__instance is HealthComponent hc && hc.body != null && hc.body.isLocalPlayer)
            {
                __result = true;
                return false;
            }

            if (__instance is Inventory inv)
            {
                var body = LocalUserManager.GetFirstLocalUser()?.cachedBody;
                if (body != null && body.inventory == inv)
                {
                    __result = true;
                    return false;
                }
            }

            return true;
        }
    }
}
