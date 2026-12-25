using System;
using System.Reflection;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Safe reflection bridge to NRO client's Service.gI().chat(cmd) & gameplay state checks.
    /// Zero hard compile coupling — works across all Mod-nro-unity versions with 1.5s anti-spam cooldown.
    /// </summary>
    public static class MubiCommandBridge
    {
        private static float _lastSendTime = -10f;
        private const float CooldownSec = 1.5f;

        private static MethodInfo _serviceGi;
        private static MethodInfo _serviceChat;
        private static FieldInfo _panelField;
        private static FieldInfo _panelIsShow;
        private static bool _resolved;

        public static Action<string> OnToast;

        private static Type FindType(string name)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = asm.GetType(name);
                if (t != null) return t;
            }
            return null;
        }

        private static void EnsureResolved()
        {
            if (_resolved) return;
            _resolved = true;

            Type svc = FindType("Service");
            if (svc != null)
            {
                _serviceGi = svc.GetMethod("gI", BindingFlags.Public | BindingFlags.Static);
                _serviceChat = svc.GetMethod("chat", BindingFlags.Public | BindingFlags.Instance, null, new[] { typeof(string) }, null);
            }

            Type gc = FindType("GameCanvas");
            if (gc != null)
            {
                _panelField = gc.GetField("panel", BindingFlags.Public | BindingFlags.Static);
                if (_panelField != null)
                    _panelIsShow = _panelField.FieldType.GetField("isShow", BindingFlags.Public | BindingFlags.Instance);
            }
        }

        public static bool ShouldShowHud()
        {
            try
            {
                if (GameCanvas.currentScreen == null || GameScr.instance == null)
                    return false;
                if (GameCanvas.currentScreen != GameScr.gI())
                    return false;
                if (GameCanvas.isLoading || Char.myCharz() == null)
                    return false;
                if (GameCanvas.panel != null && GameCanvas.panel.isShow)
                    return false;
                if (ChatTextField.gI().isShow)
                    return false;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool Send(string command, string toastLabel = null) => SendCommand(command, toastLabel);

        public static bool SendCommand(string command, string toastLabel = null)
        {
            if (Time.unscaledTime - _lastSendTime < CooldownSec)
            {
                OnToast?.Invoke("Chờ 1.5s trước khi bấm lại...");
                return false;
            }
            _lastSendTime = Time.unscaledTime;
            EnsureResolved();

            try
            {
                if (_serviceGi != null && _serviceChat != null)
                {
                    object svc = _serviceGi.Invoke(null, null);
                    if (svc != null)
                    {
                        _serviceChat.Invoke(svc, new object[] { command });
                        OnToast?.Invoke(toastLabel ?? ("Đã gửi lệnh: " + command));
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[MubiCommandBridge] Chat invoke failed: " + ex.Message);
            }

            Debug.Log("[MubiCommandBridge] Preview command: " + command);
            OnToast?.Invoke(toastLabel ?? ("Lệnh: " + command));
            return false;
        }

        public static void CloseLegacyNroPanel()
        {
            try
            {
                if (GameCanvas.panel != null && GameCanvas.panel.isShow)
                {
                    GameCanvas.panel.hide();
                    GameCanvas.panel.isShow = false;
                }
                if (GameCanvas.panel2 != null && GameCanvas.panel2.isShow)
                {
                    GameCanvas.panel2.hide();
                    GameCanvas.panel2.isShow = false;
                }
            }
            catch
            {
                EnsureResolved();
                try
                {
                    if (_panelField != null)
                    {
                        object panel = _panelField.GetValue(null);
                        if (panel != null && _panelIsShow != null)
                        {
                            _panelIsShow.SetValue(panel, false);
                        }
                    }
                }
                catch { }
            }
        }
    }
}
