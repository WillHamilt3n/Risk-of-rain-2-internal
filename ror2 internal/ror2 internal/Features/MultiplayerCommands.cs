using System;
using System.Reflection;
using RoR2;
using UnityEngine;

namespace RoR2Internal.Features
{
    public static class MultiplayerCommands
    {
        private static Type _consoleCommandType;
        private static MethodInfo _callCmdSendConsoleCommand;

        public static void Init()
        {
            try
            {
                var asm = typeof(RoR2.Run).Assembly;
                foreach (var type in asm.GetTypes())
                {
                    var method = type.GetMethod("CallCmdSendConsoleCommand",
                        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                    if (method != null)
                    {
                        _callCmdSendConsoleCommand = method;
                        _consoleCommandType = type;
                        Debug.Log("Found CallCmdSendConsoleCommand in " + type.FullName);
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("MultiplayerCommands.Init: " + ex);
            }
        }

        public static void GiveItem(string itemName, int count)
        {
            if (_callCmdSendConsoleCommand != null && _consoleCommandType != null)
            {
                var obj = UnityEngine.Object.FindObjectOfType(_consoleCommandType);
                if (obj != null)
                {
                    _callCmdSendConsoleCommand.Invoke(obj, new object[] { "team_give_item 0 " + itemName + " " + count });
                }
            }
        }

        public static void GiveMoney(uint amount)
        {
            if (_callCmdSendConsoleCommand != null && _consoleCommandType != null)
            {
                var obj = UnityEngine.Object.FindObjectOfType(_consoleCommandType);
                if (obj != null)
                {
                    _callCmdSendConsoleCommand.Invoke(obj, new object[] { "team_give_money 0 " + amount });
                }
            }
        }

        public static void TrySetLunarCoins(uint amount)
        {
            var body = LocalUserManager.GetFirstLocalUser()?.cachedBody;
            if (body != null && body.isLocalPlayer)
            {
                var netUser = LocalUserManager.GetFirstLocalUser()?.currentNetworkUser;
                if (netUser != null)
                {
                    netUser.CallCmdSetNetLunarCoins(amount);
                }
            }
        }

        public static void TryHealCombo()
        {
            var body = LocalUserManager.GetFirstLocalUser()?.cachedBody;
            if (body != null && body.isLocalPlayer)
            {
                body.healthComponent.CallCmdHealFull();
                body.healthComponent.CallCmdRechargeShieldFull();
            }
        }
    }
}
