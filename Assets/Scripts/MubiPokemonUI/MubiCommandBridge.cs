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
        private static FieldInfo _gameScrStarted;
        private static MethodInfo _chatTfGi;
        private static FieldInfo _chatTfIsShow;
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

            Type gs = FindType("GameScr");
            if (gs != null)
                _gameScrStarted = gs.GetField("isGameStarted", BindingFlags.Public | BindingFlags.Static);

            Type ctf = FindType("ChatTextField");
            if (ctf != null)
            {
                _chatTfGi = ctf.GetMethod("gI", BindingFlags.Public | BindingFlags.Static);
                _chatTfIsShow = ctf.GetField("isShow", BindingFlags.Public | BindingFlags.Instance);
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
            EnsureResolved();
            try
            {
                if (GameCanvas.currentScreen == null || GameScr.instance == null || GameCanvas.currentScreen != GameScr.instance)
                    return false;
                if (GameCanvas.isLoading || Char.myCharz() == null)
                    return false;
                if (_gameScrStarted != null)
                {
                    bool started = (bool)_gameScrStarted.GetValue(null);
                    if (!started) return false;
                }
                if (_chatTfGi != null && _chatTfIsShow != null)
                {
                    object ctfObj = _chatTfGi.Invoke(null, null);
                    if (ctfObj != null && (bool)_chatTfIsShow.GetValue(ctfObj)) return false;
                }
                if (_panelField != null && _panelIsShow != null)
                {
                    object pObj = _panelField.GetValue(null);
                    if (pObj != null && (bool)_panelIsShow.GetValue(pObj)) return false;
                }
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
