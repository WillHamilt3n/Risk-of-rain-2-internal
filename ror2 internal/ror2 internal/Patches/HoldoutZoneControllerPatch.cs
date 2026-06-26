using HarmonyLib;
using RoR2;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(HoldoutZoneController), "Start")]
    static class HoldoutZoneController_Start_ChargeSpeed
    {
        static void Postfix(HoldoutZoneController __instance)
        {
            __instance.calcChargeRate += (ref float rate) =>
            {
                rate *= Plugin.ChargeSpeedMultiplier.Value;
            };
        }
    }
}
