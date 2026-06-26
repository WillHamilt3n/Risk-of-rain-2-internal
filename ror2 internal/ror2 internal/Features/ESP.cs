using System.Collections.Generic;
using RoR2;
using UnityEngine;

namespace RoR2Internal.Features
{
    public class ESP : MonoBehaviour
    {
        private Camera _camera;
        private readonly List<InteractableESP> _interactables = new List<InteractableESP>();
        private readonly List<InteractableESP> _itemPickups = new List<InteractableESP>();

        private float _nextScanTime;
        private const float ScanInterval = 0.5f;

        private static GUIStyle _labelStyle;

        private static GUIStyle GetLabelStyle()
        {
            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.LowerCenter,
                    normal = { textColor = Color.white }
                };
            }
            return _labelStyle;
        }

        private struct InteractableESP
        {
            public Transform Transform;
            public string Label;
            public Color Color;
            public Vector3 ScreenPos;
            public float Distance;
            public GUIContent Content;
        }

        private void Update()
        {
            if (!Plugin.EnableESP.Value) return;

            _camera = Camera.main;
            if (!_camera) return;

            Vector3 camPos = _camera.transform.position;

            if (Time.time >= _nextScanTime)
            {
                _nextScanTime = Time.time + ScanInterval;
                RunScan(camPos);
            }

            for (int i = 0; i < _interactables.Count; i++)
            {
                var item = _interactables[i];
                item.ScreenPos = _camera.WorldToScreenPoint(item.Transform.position + Vector3.up * 1.5f);
                item.Distance = Vector3.Distance(camPos, item.Transform.position);
                _interactables[i] = item;
            }
            for (int i = 0; i < _itemPickups.Count; i++)
            {
                var item = _itemPickups[i];
                item.ScreenPos = _camera.WorldToScreenPoint(item.Transform.position + Vector3.up * 1.5f);
                item.Distance = Vector3.Distance(camPos, item.Transform.position);
                _itemPickups[i] = item;
            }
        }

        private void RunScan(Vector3 camPos)
        {
            _interactables.Clear();
            _itemPickups.Clear();

            float range = Plugin.ESPRange.Value;

            if (Plugin.ESPShowChests.Value || Plugin.ESPShowShrines.Value)
            {
                var purchases = Resources.FindObjectsOfTypeAll<PurchaseInteraction>();
                foreach (var p in purchases)
                {
                    if (!p.gameObject.scene.isLoaded) continue;
                    if (!p.available) continue;
                    float dist = Vector3.Distance(camPos, p.transform.position);
                    if (dist > range) continue;

                    string label = p.GetDisplayName();

                    if (p.isShrine)
                    {
                        if (!Plugin.ESPShowShrines.Value) continue;
                        _interactables.Add(MakeESP(p.transform, label,
                            Plugin.ParseColor(Plugin.ESPColorShrines.Value)));
                    }
                    else if (p.GetComponent<ShopTerminalBehavior>() != null)
                    {
                        if (!Plugin.ESPShowChests.Value) continue;
                        var shop = p.GetComponent<ShopTerminalBehavior>();
                        var pickup = shop.CurrentPickup();
                        if (pickup.isValid)
                        {
                            var def = PickupCatalog.GetPickupDef(pickup.pickupIndex);
                            if (def != null)
                                label = Language.GetString(def.nameToken);
                        }
                        _interactables.Add(MakeESP(p.transform, label,
                            Plugin.ParseColor(Plugin.ESPColorChests.Value)));
                    }
                    else
                    {
                        if (!Plugin.ESPShowChests.Value) continue;
                        _interactables.Add(MakeESP(p.transform, label,
                            Plugin.ParseColor(Plugin.ESPColorChests.Value)));
                    }
                }
            }

            if (Plugin.ESPShowItems.Value)
            {
                var pickups = Resources.FindObjectsOfTypeAll<GenericPickupController>();
                foreach (var p in pickups)
                {
                    if (!p.gameObject.scene.isLoaded) continue;
                    if (!p.pickup.pickupIndex.isValid) continue;
                    float dist = Vector3.Distance(camPos, p.transform.position);
                    if (dist > range) continue;

                    var pickupDef = PickupCatalog.GetPickupDef(p.pickup.pickupIndex);
                    string label = pickupDef != null ? Language.GetString(pickupDef.nameToken) : "Item";
                    _itemPickups.Add(MakeESP(p.transform, label,
                        Plugin.ParseColor(Plugin.ESPColorItems.Value)));
                }
            }

            if (Plugin.ESPShowBarrels.Value)
            {
                var barrels = Resources.FindObjectsOfTypeAll<BarrelInteraction>();
                foreach (var b in barrels)
                {
                    if (!b.gameObject.scene.isLoaded) continue;
                    if (!b.ShouldShowOnScanner()) continue;
                    float dist = Vector3.Distance(camPos, b.transform.position);
                    if (dist > range) continue;

                    _interactables.Add(MakeESP(b.transform, b.GetDisplayName(), Color.green));
                }
            }

            if (Plugin.ESPShowTeleporter.Value)
            {
                var teleporters = Resources.FindObjectsOfTypeAll<TeleporterInteraction>();
                foreach (var t in teleporters)
                {
                    if (!t.gameObject.scene.isLoaded) continue;
                    float dist = Vector3.Distance(camPos, t.transform.position);
                    if (dist > range) continue;

                    string label = "Teleporter";
                    if (t.isIdle) label += " (Idle)";
                    else if (t.isCharging) label += $" (Charging {(int)(t.chargeFraction * 100f)}%)";
                    else if (t.isCharged)
                    {
                        string ctx = t.GetContextString(null);
                        label = !string.IsNullOrEmpty(ctx) ? ctx : "Teleporter (Charged)";
                    }
                    else if (t.isInFinalSequence) label += " (Active)";

                    _interactables.Add(MakeESP(t.transform, label,
                        Plugin.ParseColor(Plugin.ESPColorTeleporter.Value)));
                }
            }
        }

        private static InteractableESP MakeESP(Transform transform, string label, Color color)
        {
            return new InteractableESP
            {
                Transform = transform,
                Label = label,
                Color = color,
                Content = new GUIContent(label)
            };
        }

        private void OnGUI()
        {
            if (!Plugin.EnableESP.Value) return;
            if (!_camera) _camera = Camera.main;
            if (!_camera) return;

            bool showBox = Plugin.ESPRenderBoxes.Value;
            bool showLabel = Plugin.ESPRenderLabels.Value;
            bool showDist = Plugin.ESPRenderDistance.Value;
            var style = GetLabelStyle();

            for (int i = 0; i < _interactables.Count; i++)
                DrawESPBox(_interactables[i], style, showBox, showLabel, showDist);

            for (int i = 0; i < _itemPickups.Count; i++)
                DrawESPBox(_itemPickups[i], style, showBox, showLabel, showDist);
        }

        private void DrawESPBox(InteractableESP item, GUIStyle style, bool showBox, bool showLabel, bool showDist)
        {
            if (item.ScreenPos.z < 0) return;

            float scale = Mathf.Clamp(50f / item.Distance, 1f, 6f);

            float x = item.ScreenPos.x;
            float y = Screen.height - item.ScreenPos.y;

            float boxSize = 16f * scale;

            if (showBox)
            {
                Color bg = new Color(0, 0, 0, 0.5f);
                DrawUtils.DrawRect(new Rect(x - 1, y - 1, boxSize + 2, boxSize + 2), bg);
                DrawUtils.DrawRect(new Rect(x, y, boxSize, boxSize), item.Color);
            }

            if (showLabel)
            {
                style.fontSize = (int)(15f * scale);

                if (showDist)
                    item.Content.text = $"{item.Label} ({item.Distance:F0}m)";
                else
                    item.Content.text = item.Label;

                Vector2 labelSize = style.CalcSize(item.Content);
                Color bg = new Color(0, 0, 0, 0.5f);
                DrawUtils.DrawRect(
                    new Rect(x - labelSize.x / 2f - 2, y + boxSize + 2, labelSize.x + 4, labelSize.y),
                    bg);

                GUI.Label(
                    new Rect(x - labelSize.x / 2f, y + boxSize + 2, labelSize.x, labelSize.y),
                    item.Content, style);
            }
        }
    }

    internal static class DrawUtils
    {
        private static Texture2D _whiteTexture;

        private static Texture2D GetWhiteTexture()
        {
            if (_whiteTexture == null)
            {
                _whiteTexture = new Texture2D(1, 1);
                _whiteTexture.SetPixel(0, 0, Color.white);
                _whiteTexture.Apply();
            }
            return _whiteTexture;
        }

        public static void DrawRect(Rect rect, Color color)
        {
            var tex = GetWhiteTexture();
            var oldColor = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, tex);
            GUI.color = oldColor;
        }
    }
}
