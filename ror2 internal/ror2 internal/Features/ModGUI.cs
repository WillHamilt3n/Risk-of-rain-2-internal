using BepInEx.Configuration;
using RoR2;
using System.Globalization;
using UnityEngine;
using UnityEngine.Networking;

namespace RoR2Internal.Features
{
    public class ModGUI : MonoBehaviour
    {
        private bool _showMenu;
        private Rect _windowRect = new Rect(100, 100, 450, 520);
        private Vector2 _scrollPos;
        private int _selectedTab;
        private GUISkin _customSkin;

        private readonly string[] _tabs = { "Stats", "Cheats", "ESP", "Travel", "Items", "Info" };

        private string _moneyInput = "";
        private string _lunarInput = "";

        private static Texture2D _logo;
        private static Texture2D _bgDark;
        private static Texture2D _bgPanel;
        private static Texture2D _bgAccent;

        private void Start()
        {
            LoadLogo();
            CreateTextures();
        }

        private void LoadLogo()
        {
            try
            {
                string path = "C:\\Users\\willi\\Pictures\\applogo.png";
                if (System.IO.File.Exists(path))
                {
                    byte[] data = System.IO.File.ReadAllBytes(path);
                    _logo = new Texture2D(2, 2);
                    ImageConversion.LoadImage(_logo, data);
                }
            }
            catch { }
        }

        private static void CreateTextures()
        {
            _bgDark = MakeTex(4, 4, new Color(0.08f, 0.08f, 0.14f));
            _bgPanel = MakeTex(4, 4, new Color(0.12f, 0.12f, 0.20f));
            _bgAccent = MakeTex(4, 4, new Color(0.10f, 0.10f, 0.17f));
        }

        private static Texture2D MakeTex(int w, int h, Color c)
        {
            var tex = new Texture2D(w, h);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    tex.SetPixel(x, y, c);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }

        private static Texture2D MakePanelTex(int w, int h, Color fill, Color border)
        {
            var tex = new Texture2D(w, h);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (x == 0 || y == 0 || x == w - 1 || y == h - 1)
                        tex.SetPixel(x, y, border);
                    else
                        tex.SetPixel(x, y, fill);
                }
            }
            tex.Apply();
            return tex;
        }

        private void ApplyStyles()
        {
            if (_customSkin != null) return;

            _customSkin = Object.Instantiate(GUI.skin);
            var skin = _customSkin;

            skin.window.normal.background = _bgDark;
            skin.window.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            skin.window.fontSize = 12;
            skin.window.border = new RectOffset(2, 2, 2, 2);

            skin.label.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            skin.label.fontSize = 12;

            skin.box.normal.background = _bgPanel;
            skin.box.normal.textColor = new Color(0.95f, 0.95f, 0.95f);
            skin.box.fontSize = 12;
            skin.box.fontStyle = FontStyle.Bold;
            skin.box.border = new RectOffset(2, 2, 2, 2);

            var borderBox = MakePanelTex(4, 4, new Color(0.12f, 0.12f, 0.20f), new Color(0.20f, 0.20f, 0.35f));
            skin.box.normal.background = borderBox;

            skin.toggle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            skin.toggle.onNormal.textColor = new Color(0.90f, 0.90f, 0.90f);
            skin.toggle.fontSize = 12;

            skin.button.normal.background = MakeTex(4, 4, new Color(0.15f, 0.15f, 0.28f));
            skin.button.hover.background = MakeTex(4, 4, new Color(0.20f, 0.20f, 0.35f));
            skin.button.active.background = MakeTex(4, 4, new Color(0.25f, 0.25f, 0.42f));
            skin.button.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            skin.button.hover.textColor = Color.white;
            skin.button.active.textColor = Color.white;
            skin.button.fontSize = 12;
            skin.button.border = new RectOffset(2, 2, 2, 2);

            skin.textField.normal.background = MakeTex(4, 4, new Color(0.06f, 0.06f, 0.10f));
            skin.textField.focused.background = MakeTex(4, 4, new Color(0.08f, 0.08f, 0.14f));
            skin.textField.normal.textColor = new Color(0.85f, 0.85f, 0.85f);
            skin.textField.focused.textColor = Color.white;
            skin.textField.fontSize = 12;
            skin.textField.border = new RectOffset(1, 1, 1, 1);

            skin.horizontalSlider.normal.background = MakeTex(4, 4, new Color(0.08f, 0.08f, 0.12f));
            skin.horizontalSliderThumb.normal.background = MakeTex(4, 4, new Color(0.25f, 0.50f, 0.80f));
            skin.horizontalSliderThumb.hover.background = MakeTex(4, 4, new Color(0.30f, 0.55f, 0.85f));
            skin.horizontalSliderThumb.active.background = MakeTex(4, 4, new Color(0.35f, 0.60f, 0.90f));
            skin.horizontalSliderThumb.border = new RectOffset(2, 2, 2, 2);

            skin.verticalScrollbar.normal.background = MakeTex(4, 4, new Color(0.06f, 0.06f, 0.10f));
            skin.verticalScrollbarThumb.normal.background = MakeTex(4, 4, new Color(0.20f, 0.20f, 0.35f));
            skin.verticalScrollbarUpButton.normal.background = MakeTex(4, 4, new Color(0.12f, 0.12f, 0.20f));
            skin.verticalScrollbarDownButton.normal.background = MakeTex(4, 4, new Color(0.12f, 0.12f, 0.20f));

            skin.settings.cursorColor = new Color(0.50f, 0.70f, 1.0f);
        }

        private void Update()
        {
            if (Plugin.ToggleMenu.Value.IsDown())
                _showMenu = !_showMenu;

            if (Plugin.ToggleESP.Value.IsDown())
            {
                var current = Plugin.EnableESP.Value;
                Plugin.EnableESP.Value = !current;
            }
        }

        private void OnGUI()
        {
            if (!_showMenu) return;

            ApplyStyles();

            var oldSkin = GUI.skin;
            GUI.skin = _customSkin;
            _windowRect = GUI.Window(69420, _windowRect, DrawWindow, "");
            GUI.skin = oldSkin;
        }

        private void DrawWindow(int windowId)
        {
            GUI.DragWindow(new Rect(0, 0, _windowRect.width, 28));

            var titleRect = new Rect(0, 0, _windowRect.width, 28);
            GUI.Box(titleRect, "");

            float logoSize = 22f;
            float logoY = 3f;

            if (_logo != null)
            {
                float aspect = (float)_logo.width / _logo.height;
                float lw = logoSize * aspect;
                float lh = logoSize;
                if (lw > logoSize * 2f) { lw = logoSize * 2f; lh = lw / aspect; }
                GUI.DrawTexture(new Rect(6, logoY + (logoSize - lh) / 2f, lw, lh), _logo);
            }

            float titleX = _logo != null ? 6 + logoSize * 2f + 4 : 6;
            GUI.Label(new Rect(titleX, 0, 200, 28), "RoR2 Internal", GUI.skin.window);

            float contentY = 32;
            _selectedTab = GUI.Toolbar(new Rect(10, contentY, _windowRect.width - 20, 22), _selectedTab, _tabs);

            float scrollY = contentY + 28;
            _scrollPos = GUI.BeginScrollView(
                new Rect(10, scrollY, _windowRect.width - 20, _windowRect.height - scrollY - 8),
                _scrollPos,
                new Rect(0, 0, _windowRect.width - 40, GetScrollHeight()));

            switch (_selectedTab)
            {
                case 0: DrawStatsTab(); break;
                case 1: DrawCheatsTab(); break;
                case 2: DrawESPTab(); break;
                case 3: DrawTravelTab(); break;
                case 4: DrawItemsTab(); break;
                case 5: DrawInfoTab(); break;
            }

            GUI.EndScrollView();
        }

        private float GetScrollHeight()
        {
            if (_selectedTab == 4) return 5000f;
            return 700f;
        }

        private string[] _statInputs = new string[12];

        private void DrawStatsTab()
        {
            Plugin.EnableStatOverrides.Value = GUILayout.Toggle(
                Plugin.EnableStatOverrides.Value, "Enable Stat Overrides");

            GUI.enabled = Plugin.EnableStatOverrides.Value;

            DrawSliderInput("Health", Plugin.HealthMultiplier, 0.01f, 1000f, 0);
            DrawSliderInput("Shield", Plugin.ShieldMultiplier, 0.01f, 1000f, 1);
            DrawSliderInput("Damage", Plugin.DamageMultiplier, 0.01f, 1000f, 2);
            DrawSliderInput("Move Speed", Plugin.MoveSpeedMultiplier, 0.01f, 100f, 3);
            DrawSliderInput("Attack Speed", Plugin.AttackSpeedMultiplier, 0.01f, 100f, 4);
            DrawSliderInput("Armor", Plugin.ArmorMultiplier, 0.01f, 100f, 5);
            DrawSliderInput("Crit Chance", Plugin.CritMultiplier, 0.01f, 100f, 6);
            DrawSliderInput("Cooldown Rate", Plugin.CooldownMultiplier, 0.01f, 100f, 7);
            DrawSliderInput("Regen", Plugin.RegenMultiplier, 0.01f, 1000f, 8);
            DrawSliderInput("Jump Power", Plugin.JumpMultiplier, 0.01f, 100f, 9);

            GUI.enabled = true;
        }

        private void DrawCheatsTab()
        {
            Plugin.EnableGodMode.Value = GUILayout.Toggle(Plugin.EnableGodMode.Value, "God Mode (Immortal)");
            Plugin.InfiniteHealth.Value = GUILayout.Toggle(Plugin.InfiniteHealth.Value, "Infinite Health");
            Plugin.InfiniteShield.Value = GUILayout.Toggle(Plugin.InfiniteShield.Value, "Infinite Shield");
            Plugin.NoCooldowns.Value = GUILayout.Toggle(Plugin.NoCooldowns.Value, "No Cooldowns (Abilities)");
            Plugin.NoEquipmentCooldown.Value = GUILayout.Toggle(Plugin.NoEquipmentCooldown.Value, "No Cooldowns (Equipment)");
            Plugin.EnableUnlockAll.Value = GUILayout.Toggle(Plugin.EnableUnlockAll.Value, "Unlock All Characters/Items");
            Plugin.EnableUnlockDLC.Value = GUILayout.Toggle(Plugin.EnableUnlockDLC.Value, "Unlock All DLC Content");
            GUILayout.Space(5);
            GUILayout.Label("Teleporter", GUI.skin.box);
            DrawSliderInput("Charge Speed", Plugin.ChargeSpeedMultiplier, 0.1f, 100f, 10);

            GUILayout.Space(10);
            GUILayout.Label("Currency", GUI.skin.box);

            uint curMoney = Plugin.GetPlayerMoney();
            uint curLunar = Plugin.GetPlayerLunarCoins();
            GUILayout.Label($"Current Money: {curMoney}");
            GUILayout.Label($"Current Lunar Coins: {curLunar}");

            GUILayout.BeginHorizontal();
            _moneyInput = GUILayout.TextField(_moneyInput, GUILayout.Width(100));
            if (GUILayout.Button("Set Money", GUILayout.Width(100)))
            {
                if (uint.TryParse(_moneyInput, out uint val))
                {
                    if (NetworkServer.active)
                        Plugin.SetPlayerMoney(val);
                    else
                        MultiplayerCommands.GiveMoney(val - Plugin.GetPlayerMoney());
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            _lunarInput = GUILayout.TextField(_lunarInput, GUILayout.Width(100));
            if (GUILayout.Button("Set Lunar Coins", GUILayout.Width(100)))
            {
                if (uint.TryParse(_lunarInput, out uint val))
                {
                    if (NetworkServer.active)
                        Plugin.SetPlayerLunarCoins(val);
                    else
                        MultiplayerCommands.TrySetLunarCoins(val);
                }
            }
            GUILayout.EndHorizontal();
        }

        private int _editingColor = -1;

        private void DrawESPTab()
        {
            Plugin.EnableESP.Value = GUILayout.Toggle(Plugin.EnableESP.Value, "Enable ESP (F6)");
            GUI.enabled = Plugin.EnableESP.Value;
            GUILayout.BeginHorizontal();
            GUILayout.Label("Max Range", GUILayout.Width(90));
            Plugin.ESPRange.Value = GUILayout.HorizontalSlider(Plugin.ESPRange.Value, 10f, 1000f);
            GUILayout.Label($"{Plugin.ESPRange.Value:F0}m", GUILayout.Width(40));
            GUILayout.EndHorizontal();

            GUILayout.Space(5);
            GUILayout.Label("Filters", GUI.skin.box);

            Plugin.ESPShowItems.Value = GUILayout.Toggle(Plugin.ESPShowItems.Value, "Show Item Pickups");
            Plugin.ESPShowChests.Value = GUILayout.Toggle(Plugin.ESPShowChests.Value, "Show Chests / Terminals");
            Plugin.ESPShowShrines.Value = GUILayout.Toggle(Plugin.ESPShowShrines.Value, "Show Shrines");
            Plugin.ESPShowTeleporter.Value = GUILayout.Toggle(Plugin.ESPShowTeleporter.Value, "Show Teleporter");
            Plugin.ESPShowBarrels.Value = GUILayout.Toggle(Plugin.ESPShowBarrels.Value, "Show Barrels");

            GUILayout.Space(5);
            GUILayout.Label("Rendering", GUI.skin.box);

            Plugin.ESPRenderBoxes.Value = GUILayout.Toggle(Plugin.ESPRenderBoxes.Value, "Draw Boxes");
            Plugin.ESPRenderLabels.Value = GUILayout.Toggle(Plugin.ESPRenderLabels.Value, "Draw Labels");
            Plugin.ESPRenderDistance.Value = GUILayout.Toggle(Plugin.ESPRenderDistance.Value, "Show Distance");

            GUILayout.Space(5);
            GUILayout.Label("Colors", GUI.skin.box);

            DrawColorRow("Items", 0, Plugin.ESPColorItems);
            DrawColorRow("Chests", 1, Plugin.ESPColorChests);
            DrawColorRow("Shrines", 2, Plugin.ESPColorShrines);
            DrawColorRow("Teleporter", 3, Plugin.ESPColorTeleporter);

            GUI.enabled = true;
        }

        private void DrawColorRow(string label, int index, ConfigEntry<string> config)
        {
            Color c = Plugin.ParseColor(config.Value);
            GUILayout.BeginHorizontal();
            GUILayout.Label(label, GUILayout.Width(70));
            if (GUILayout.Button("Color", GUILayout.Width(50)))
                _editingColor = _editingColor == index ? -1 : index;

            Color oldBg = GUI.backgroundColor;
            GUI.backgroundColor = c;
            GUILayout.Box("", GUILayout.Width(30), GUILayout.Height(18));
            GUI.backgroundColor = oldBg;

            if (_editingColor == index)
            {
                GUILayout.EndHorizontal();

                GUILayout.BeginHorizontal();
                GUILayout.Space(10);
                GUILayout.Label("R", GUILayout.Width(12));
                float r = GUILayout.HorizontalSlider(c.r, 0f, 1f);
                GUILayout.Space(10);
                GUILayout.Label("G", GUILayout.Width(12));
                float g = GUILayout.HorizontalSlider(c.g, 0f, 1f);
                GUILayout.Space(10);
                GUILayout.Label("B", GUILayout.Width(12));
                float b = GUILayout.HorizontalSlider(c.b, 0f, 1f);
                GUILayout.EndHorizontal();

                config.Value = Plugin.ColorToString(new Color(r, g, b));
            }
            else
            {
                GUILayout.EndHorizontal();
            }
        }

        private void DrawTravelTab()
        {
            Plugin.EnableFlyhack.Value = GUILayout.Toggle(Plugin.EnableFlyhack.Value, "Enable Flyhack");
            GUI.enabled = Plugin.EnableFlyhack.Value;
            DrawSliderInput("Speed", Plugin.FlyhackSpeed, 1f, 100f, 11);

            GUILayout.Space(10);
            GUILayout.Label("Controls", GUI.skin.box);
            DrawKeyBind("W", "Move Forward");
            DrawKeyBind("S", "Move Backward");
            DrawKeyBind("A", "Strafe Left");
            DrawKeyBind("D", "Strafe Right");
            DrawKeyBind("Space", "Move Up");
            DrawKeyBind("Ctrl", "Move Down");
            GUI.enabled = true;
        }

        private string _itemSearch = "";
        private Vector2 _itemScrollPos;

        private void DrawItemsTab()
        {
            var body = LocalUserManager.GetFirstLocalUser()?.cachedBody;
            if (!body)
            {
                GUILayout.Label("Must be in-game to edit items");
                return;
            }

            var inventory = body.inventory;
            if (inventory == null)
            {
                GUILayout.Label("No inventory available");
                return;
            }

            GUILayout.Label("Current Items", GUI.skin.box);

            bool hasItems = false;
            foreach (var idx in ItemCatalog.allItems)
            {
                var def = ItemCatalog.GetItemDef(idx);
                string name = Language.GetString(def.nameToken);
                if (IsItemHidden(name)) continue;

                int count = inventory.GetItemCountEffective(idx);
                if (count <= 0) continue;
                hasItems = true;
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{name} x{count}");
                if (GUILayout.Button("-1", GUILayout.Width(35)))
                    inventory.RemoveItemPermanent(idx, 1);
                if (GUILayout.Button("Clear", GUILayout.Width(45)))
                    inventory.RemoveItemPermanent(idx, count);
                GUILayout.EndHorizontal();
            }

            if (!hasItems)
                GUILayout.Label("No items");

            if (GUILayout.Button("Clear All Items"))
            {
                foreach (var idx in ItemCatalog.allItems)
                {
                    int c = inventory.GetItemCountEffective(idx);
                    if (c > 0) inventory.RemoveItemPermanent(idx, c);
                }
            }

            GUILayout.Space(8);
            GUILayout.Label("Search & Add Items", GUI.skin.box);

            _itemSearch = GUILayout.TextField(_itemSearch);

            _itemScrollPos = GUILayout.BeginScrollView(_itemScrollPos,
                GUILayout.Height(300f));

            foreach (var idx in ItemCatalog.allItems)
            {
                var def = ItemCatalog.GetItemDef(idx);
                string name = Language.GetString(def.nameToken);
                if (IsItemHidden(name)) continue;
                if (!string.IsNullOrEmpty(_itemSearch) &&
                    name.IndexOf(_itemSearch, System.StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                int current = inventory.GetItemCountEffective(idx);
                GUILayout.BeginHorizontal();
                GUILayout.Label($"({current}) {name}");
                if (GUILayout.Button("+1", GUILayout.Width(35)))
                    GiveItemServer(idx, 1);
                if (GUILayout.Button("+10", GUILayout.Width(40)))
                    GiveItemServer(idx, 10);
                GUILayout.EndHorizontal();
            }

            GUILayout.EndScrollView();
        }

        private static bool IsItemHidden(string name)
        {
            return string.IsNullOrEmpty(name) || name.StartsWith("ITEM_");
        }

        private void DrawInfoTab()
        {
            GUILayout.Label("RoR2 Internal");
            GUILayout.Label("Version: 1.1.0");
            GUILayout.Label("Author: Warlock");
            GUILayout.Label("");
            GUILayout.Label("Controls:");
            GUILayout.Space(3);
            DrawKeyBind("F7", "Toggle Menu");
            DrawKeyBind("F6", "Toggle ESP");
            DrawKeyBind("F8", "Toggle Flyhack");
            GUILayout.Space(8);
        }

        private void DrawKeyBind(string key, string action)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Box(key, GUILayout.Width(40), GUILayout.Height(20));
            GUILayout.Space(5);
            GUILayout.Label(action);
            GUILayout.EndHorizontal();
        }

        private void DrawSliderInput(string label, ConfigEntry<float> config, float min, float max, int idx)
        {
            GUILayout.BeginHorizontal();

            GUILayout.Label(label, GUILayout.Width(90));

            if (string.IsNullOrEmpty(_statInputs[idx]))
                _statInputs[idx] = config.Value.ToString("F2");

            _statInputs[idx] = GUILayout.TextField(_statInputs[idx], GUILayout.Width(65));

            if (float.TryParse(_statInputs[idx], NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float parsed))
            {
                config.Value = Mathf.Clamp(parsed, min, max);
            }

            float cur = config.Value;
            float slider = GUILayout.HorizontalSlider(cur, min, max);
            if (slider != cur)
            {
                config.Value = slider;
                _statInputs[idx] = slider.ToString("F2");
            }

            GUILayout.EndHorizontal();
        }

        private bool DrawToggle(string label, ConfigEntry<bool> config)
        {
            return GUILayout.Toggle(config.Value, label);
        }

        private static void GiveItemServer(ItemIndex idx, int count)
        {
            var inventory = LocalUserManager.GetFirstLocalUser()?.cachedBody?.inventory;
            if (inventory == null) return;

            if (NetworkServer.active)
            {
                inventory.GiveItemPermanent(idx, count);
            }
            else
            {
                var nameDef = ItemCatalog.GetItemDef(idx);
                if (nameDef != null)
                {
                    string itemName = nameDef.name.Replace("ItemDef.", "");
                    MultiplayerCommands.GiveItem(itemName, count);
                }
            }
        }
    }
}
