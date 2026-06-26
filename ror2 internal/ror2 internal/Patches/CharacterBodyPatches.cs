using HarmonyLib;
using RoR2;
using RoR2Internal.Features;
using UnityEngine;

namespace RoR2Internal.Patches
{
    [HarmonyPatch(typeof(HealthComponent), nameof(HealthComponent.TakeDamage))]
    static class HealthComponent_TakeDamage_Patch
    {
        static bool Prefix(HealthComponent __instance, DamageInfo damageInfo)
        {
            if (Plugin.EnableGodMode.Value)
            {
                if (__instance.body != null && __instance.body.isPlayerControlled)
                {
                    damageInfo.rejected = true;
                }
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(HealthComponent), "FixedUpdate")]
    static class HealthComponent_FixedUpdate_Patch
    {
        static void Postfix(HealthComponent __instance)
        {
            if (!Plugin.EnableStatOverrides.Value) return;
            if (__instance.body == null || !__instance.body.isPlayerControlled) return;

            if (Plugin.InfiniteHealth.Value && __instance.health < __instance.fullHealth)
                __instance.health = __instance.fullHealth;

            if (Plugin.InfiniteShield.Value && __instance.shield < __instance.fullShield)
                __instance.shield = __instance.fullShield;

            if (Plugin.EnableGodMode.Value || Plugin.InfiniteHealth.Value)
                MultiplayerCommands.TryHealCombo();
        }
    }

    [HarmonyPatch(typeof(CharacterBody), nameof(CharacterBody.RecalculateStats))]
    static class CharacterBody_RecalculateStats_Postfix
    {
        static void Postfix(CharacterBody __instance)
        {
            if (!Plugin.EnableStatOverrides.Value) return;
            if (!__instance.isPlayerControlled) return;

            var t = Traverse.Create(__instance);

            float hm = Plugin.HealthMultiplier.Value;
            if (hm > 0f && hm != 1f)
                t.Property("maxHealth").SetValue(__instance.maxHealth * hm);

            float sm = Plugin.ShieldMultiplier.Value;
            if (sm > 0f && sm != 1f)
                t.Property("maxShield").SetValue(__instance.maxShield * sm);

            float dm = Plugin.DamageMultiplier.Value;
            if (dm > 0f && dm != 1f)
                t.Property("damage").SetValue(__instance.damage * dm);

            float mm = Plugin.MoveSpeedMultiplier.Value;
            if (mm > 0f && mm != 1f)
                t.Property("moveSpeed").SetValue(__instance.moveSpeed * mm);

            float am = Plugin.AttackSpeedMultiplier.Value;
            if (am > 0f && am != 1f)
                t.Property("attackSpeed").SetValue(__instance.attackSpeed * am);

            float arm = Plugin.ArmorMultiplier.Value;
            if (arm > 0f && arm != 1f)
                t.Property("armor").SetValue(__instance.armor * arm);

            float cr = Plugin.CritMultiplier.Value;
            if (cr > 0f && cr != 1f)
                t.Property("crit").SetValue(__instance.crit * cr);

            float rg = Plugin.RegenMultiplier.Value;
            if (rg > 0f && rg != 1f)
                t.Property("regen").SetValue(__instance.regen * rg);

            float jm = Plugin.JumpMultiplier.Value;
            if (jm > 0f && jm != 1f)
                t.Property("jumpPower").SetValue(__instance.jumpPower * jm);
        }
    }

    [HarmonyPatch(typeof(GenericSkill), "RunRecharge")]
    static class GenericSkill_RunRecharge_Patch
    {
        static void Postfix(GenericSkill __instance)
        {
            if (!Plugin.EnableStatOverrides.Value) return;
            if (__instance.characterBody == null || !__instance.characterBody.isPlayerControlled) return;

            if (Plugin.NoCooldowns.Value)
            {
                __instance.stock = __instance.maxStock;
            }
            else if (Plugin.CooldownMultiplier.Value != 1f)
            {
                var t = Traverse.Create(__instance);
                float interval = t.Field("finalRechargeInterval").GetValue<float>();
                float stopwatch = t.Field("rechargeStopwatch").GetValue<float>();
                float target = interval / Plugin.CooldownMultiplier.Value;
                if (stopwatch < target)
                    t.Field("rechargeStopwatch").SetValue(target);
            }
        }
    }

    [HarmonyPatch(typeof(EquipmentSlot), "FixedUpdate")]
    static class EquipmentSlot_FixedUpdate_Patch
    {
        static void Postfix(EquipmentSlot __instance)
        {
            if (!Plugin.EnableStatOverrides.Value) return;
            if (!Plugin.NoEquipmentCooldown.Value) return;

            var body = __instance.characterBody;
            if (body == null || !body.isPlayerControlled) return;

            var t = Traverse.Create(__instance);
            var cooldown = t.Field("cooldownRemaining");
            if (cooldown.FieldExists())
            {
                float val = cooldown.GetValue<float>();
                if (val > 0f)
                    cooldown.SetValue(Mathf.Max(0f, val - Time.fixedDeltaTime * 99f));
            }
        }
    }
}
