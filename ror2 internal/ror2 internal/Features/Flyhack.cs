using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using RoR2;
using UnityEngine;

namespace RoR2Internal.Features
{
    public class Flyhack : MonoBehaviour
    {
        private Vector3 _flyPosition;
        private bool _init;
        private static float _toggleCooldown;

        private void Update()
        {
            HandleToggle();

            bool enabled = Plugin.EnableFlyhack.Value;
            Camera cam = Camera.main;
            var body = LocalUserManager.GetFirstLocalUser()?.cachedBody;

            if (!enabled || !cam || !body)
            {
                _init = false;
                return;
            }

            if (!_init)
            {
                _flyPosition = body.transform.position;
                _init = true;
            }

            Vector3 forward = cam.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude > 0.001f) forward.Normalize();
            Vector3 right = cam.transform.right;
            right.y = 0f;
            if (right.sqrMagnitude > 0.001f) right.Normalize();

            Vector3 move = Vector3.zero;
            if (Input.GetKey(KeyCode.W)) move += forward;
            if (Input.GetKey(KeyCode.S)) move -= forward;
            if (Input.GetKey(KeyCode.A)) move -= right;
            if (Input.GetKey(KeyCode.D)) move += right;
            if (Input.GetKey(KeyCode.Space)) move += Vector3.up;
            if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) move += Vector3.down;

            if (move.sqrMagnitude > 0.001f)
            {
                move.Normalize();
                _flyPosition += move * (Plugin.FlyhackSpeed.Value * Time.deltaTime);
            }

            if (Vector3.Distance(body.transform.position, _flyPosition) > 30f)
                _flyPosition = body.transform.position;

            TeleportHelper.TeleportBody(body, _flyPosition);

            object motor = Traverse.Create(body).Property("characterMotor").GetValue();
            if (motor != null)
            {
                var vel = Traverse.Create(motor).Property("velocity");
                if (vel.PropertyExists())
                    vel.SetValue(Vector3.zero);
            }
        }

        private static void HandleToggle()
        {
            KeyboardShortcut shortcut = Plugin.ToggleFlyhack.Value;
            if (_toggleCooldown > 0f)
            {
                _toggleCooldown -= Time.unscaledDeltaTime;
                return;
            }
            if (shortcut.IsDown())
            {
                Plugin.EnableFlyhack.Value = !Plugin.EnableFlyhack.Value;
                _toggleCooldown = 0.3f;
            }
        }
    }
}
