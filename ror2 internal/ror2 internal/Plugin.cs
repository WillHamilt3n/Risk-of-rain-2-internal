using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using RoR2;
using RoR2Internal.Features;
using UnityEngine;

namespace RoR2Internal
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGUID = "com.ror2.internal";
        public const string PluginName = "RoR2 Internal";
        public const string PluginVersion = "1.1.0";

        private static Plugin _instance;
        public static Plugin Instance => _instance;

        internal static ConfigEntry<bool> EnableStatOverrides { get; private set; }
        internal static ConfigEntry<float> HealthMultiplier { get; private set; }
        internal static ConfigEntry<float> ShieldMultiplier { get; private set; }
        internal static ConfigEntry<float> DamageMultiplier { get; private set; }
        internal static ConfigEntry<float> MoveSpeedMultiplier { get; private set; }
        internal static ConfigEntry<float> AttackSpeedMultiplier { get; private set; }
        internal static ConfigEntry<float> ArmorMultiplier { get; private set; }
        internal static ConfigEntry<float> CritMultiplier { get; private set; }
        internal static ConfigEntry<float> CooldownMultiplier { get; private set; }
        internal static ConfigEntry<float> RegenMultiplier { get; private set; }
        internal static ConfigEntry<float> JumpMultiplier { get; private set; }

        internal static ConfigEntry<bool> EnableUnlockAll { get; private set; }
        internal static ConfigEntry<bool> EnableUnlockDLC { get; private set; }
        internal static ConfigEntry<bool> EnableESP { get; private set; }
        internal static ConfigEntry<float> ESPRange { get; private set; }
        internal static ConfigEntry<bool> ESPShowItems { get; private set; }
        internal static ConfigEntry<bool> ESPShowChests { get; private set; }
        internal static ConfigEntry<bool> ESPShowShrines { get; private set; }
        internal static ConfigEntry<bool> ESPShowTeleporter { get; private set; }
        internal static ConfigEntry<bool> ESPShowBarrels { get; private set; }
        internal static ConfigEntry<bool> ESPRenderBoxes { get; private set; }
        internal static ConfigEntry<bool> ESPRenderLabels { get; private set; }
        internal static ConfigEntry<bool> ESPRenderDistance { get; private set; }
        internal static ConfigEntry<string> ESPColorItems { get; private set; }
        internal static ConfigEntry<string> ESPColorChests { get; private set; }
        internal static ConfigEntry<string> ESPColorShrines { get; private set; }
        internal static ConfigEntry<string> ESPColorTeleporter { get; private set; }
        internal static ConfigEntry<bool> EnableGodMode { get; private set; }
        internal static ConfigEntry<bool> InfiniteHealth { get; private set; }
        internal static ConfigEntry<bool> InfiniteShield { get; private set; }
        internal static ConfigEntry<bool> NoCooldowns { get; private set; }
        internal static ConfigEntry<bool> NoEquipmentCooldown { get; private set; }
        internal static ConfigEntry<float> ChargeSpeedMultiplier { get; private set; }

        internal static ConfigEntry<KeyboardShortcut> ToggleMenu { get; private set; }
        internal static ConfigEntry<KeyboardShortcut> ToggleESP { get; private set; }
        internal static ConfigEntry<KeyboardShortcut> ToggleFlyhack { get; private set; }

        internal static ConfigEntry<bool> EnableFlyhack { get; private set; }
        internal static ConfigEntry<float> FlyhackSpeed { get; private set; }

        private void Awake()
        {
            _instance = this;

            EnableStatOverrides = Config.Bind("Stats", "EnableStatOverrides", true, "Override character stats");
            HealthMultiplier = Config.Bind("Stats", "HealthMultiplier", 1f, "Health multiplier (0.0 - 9999)");
            ShieldMultiplier = Config.Bind("Stats", "ShieldMultiplier", 1f, "Shield multiplier");
            DamageMultiplier = Config.Bind("Stats", "DamageMultiplier", 1f, "Damage multiplier");
            MoveSpeedMultiplier = Config.Bind("Stats", "MoveSpeedMultiplier", 1f, "Move speed multiplier");
            AttackSpeedMultiplier = Config.Bind("Stats", "AttackSpeedMultiplier", 1f, "Attack speed multiplier");
            ArmorMultiplier = Config.Bind("Stats", "ArmorMultiplier", 1f, "Armor multiplier");
            CritMultiplier = Config.Bind("Stats", "CritMultiplier", 1f, "Crit chance multiplier");
            CooldownMultiplier = Config.Bind("Stats", "CooldownMultiplier", 1f, "Cooldown multiplier");
            RegenMultiplier = Config.Bind("Stats", "RegenMultiplier", 1f, "Regen multiplier");
            JumpMultiplier = Config.Bind("Stats", "JumpMultiplier", 1f, "Jump power multiplier");

            EnableUnlockAll = Config.Bind("Unlockables", "EnableUnlockAll", true, "Unlock all characters and items");
            EnableUnlockDLC = Config.Bind("Unlockables", "EnableUnlockDLC", true, "Unlock all DLC content (expansions)");
            EnableGodMode = Config.Bind("Cheats", "EnableGodMode", false, "God mode (immune to damage)");
            InfiniteHealth = Config.Bind("Cheats", "InfiniteHealth", false, "Infinite health");
            InfiniteShield = Config.Bind("Cheats", "InfiniteShield", false, "Infinite shield");
            NoCooldowns = Config.Bind("Cheats", "NoCooldowns", false, "No skill cooldowns");
            NoEquipmentCooldown = Config.Bind("Cheats", "NoEquipmentCooldown", false, "No equipment cooldown");
            ChargeSpeedMultiplier = Config.Bind("Cheats", "ChargeSpeedMultiplier", 1f, "Teleporter charge speed (1x = normal)");

            EnableESP = Config.Bind("ESP", "EnableESP", false, "Show items/chests through walls");
            ESPRange = Config.Bind("ESP", "ESPRange", 200f, "Max range for ESP rendering");
            ESPShowItems = Config.Bind("ESP", "ESPShowItems", true, "Show item pickups");
            ESPShowChests = Config.Bind("ESP", "ESPShowChests", true, "Show chests and terminals");
            ESPShowShrines = Config.Bind("ESP", "ESPShowShrines", true, "Show shrines");
            ESPShowTeleporter = Config.Bind("ESP", "ESPShowTeleporter", true, "Show teleporter");
            ESPShowBarrels = Config.Bind("ESP", "ESPShowBarrels", true, "Show barrels");
            ESPRenderBoxes = Config.Bind("ESP", "ESPRenderBoxes", true, "Draw colored boxes");
            ESPRenderLabels = Config.Bind("ESP", "ESPRenderLabels", true, "Draw text labels");
            ESPRenderDistance = Config.Bind("ESP", "ESPRenderDistance", false, "Show distance on labels");
            ESPColorItems = Config.Bind("ESP", "ESPColorItems", "0,1,1", "Item pickup color (R,G,B)");
            ESPColorChests = Config.Bind("ESP", "ESPColorChests", "1,1,0", "Chest color (R,G,B)");
            ESPColorShrines = Config.Bind("ESP", "ESPColorShrines", "1,0,1", "Shrine color (R,G,B)");
            ESPColorTeleporter = Config.Bind("ESP", "ESPColorTeleporter", "1,0.84,0", "Teleporter color (R,G,B)");

            ToggleMenu = Config.Bind("Controls", "ToggleMenu", new KeyboardShortcut(KeyCode.F7), "Toggle the mod menu");
            ToggleESP = Config.Bind("Controls", "ToggleESP", new KeyboardShortcut(KeyCode.F6), "Toggle ESP overlay");
            ToggleFlyhack = Config.Bind("Controls", "ToggleFlyhack", new KeyboardShortcut(KeyCode.F8), "Toggle flyhack");

            EnableFlyhack = Config.Bind("Travel", "EnableFlyhack", false, "Enable flyhack movement");
            FlyhackSpeed = Config.Bind("Travel", "FlyhackSpeed", 15f, "Flyhack movement speed");

            Harmony harmony = new Harmony(PluginGUID);
            harmony.PatchAll();

            Features.MultiplayerCommands.Init();

            var guiObj = new GameObject("RoR2Internal_ModGUI");
            DontDestroyOnLoad(guiObj);
            guiObj.AddComponent<ModGUI>();
            guiObj.AddComponent<ESP>();
            guiObj.AddComponent<Flyhack>();

            Logger.LogInfo($"Plugin {PluginName} v{PluginVersion} loaded.");
        }

        internal static Color ParseColor(string rgb)
        {
            string[] parts = rgb.Split(',');
            if (parts.Length == 3 &&
                float.TryParse(parts[0], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out float r) &&
                float.TryParse(parts[1], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out float g) &&
                float.TryParse(parts[2], System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out float b))
            {
                return new Color(r, g, b);
            }
            return Color.white;
        }

        internal static string ColorToString(Color c)
        {
            return $"{c.r},{c.g},{c.b}";
        }

        internal static void SetPlayerMoney(uint amount)
        {
            var master = LocalUserManager.GetFirstLocalUser()?.cachedMaster;
            if (master != null) master.money = amount;
        }

        internal static uint GetPlayerMoney()
        {
            var master = LocalUserManager.GetFirstLocalUser()?.cachedMaster;
            return master != null ? master.money : 0u;
        }

        internal static void SetPlayerLunarCoins(uint amount)
        {
            var user = LocalUserManager.GetFirstLocalUser();
            if (user?.currentNetworkUser?.localUser?.userProfile != null)
                user.currentNetworkUser.localUser.userProfile.coins = amount;
        }

        internal static uint GetPlayerLunarCoins()
        {
            var user = LocalUserManager.GetFirstLocalUser();
            if (user?.currentNetworkUser != null)
                return user.currentNetworkUser.lunarCoins;
            return 0u;
        }
    }
}
