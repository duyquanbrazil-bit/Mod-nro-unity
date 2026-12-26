using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Auto-bootstrapping Dragon Hera HUD overlay for Mod-nro-unity (Unity 2022.3.62f1).
    /// Drops 3 glowing HUD buttons in the top-right corner (TIẾN HOÁ, EVENT, POKÉMON) + Toast banner.
    /// Zero scene setup required: activates automatically on play via RuntimeInitializeOnLoadMethod.
    /// </summary>
    public class HudPokeButtons : MonoBehaviour
    {
        private static HudPokeButtons _instance;
        private GameObject _hudBar;
        private EventModalUI _modal;
        private GameObject _toastObj;
        private Text _toastText;
        private float _toastHideAt;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInit()
        {
            if (_instance != null) return;
            GameObject root = new GameObject("MubiPokemonUI_Root");
            DontDestroyOnLoad(root);
            _instance = root.AddComponent<HudPokeButtons>();
        }

        private void Awake()
        {
            EnsureEventSystem();

            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 950;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            BuildHudBar(transform);
            if (_hudBar != null) _hudBar.SetActive(false);
            BuildToast(transform);

            _modal = gameObject.AddComponent<EventModalUI>();
            _modal.Build(transform);

            MubiCommandBridge.OnToast += ShowToast;
        }

        private void OnDestroy()
        {
            MubiCommandBridge.OnToast -= ShowToast;
        }

        private void Update()
        {
            // Legacy flat buttons (TIẾN HOÁ / EVENT / POKÉMON) are permanently superseded
            // by the unified Dragon Hera floating emblem dock (PokeOnGuiDock).
            if (_hudBar != null && _hudBar.activeSelf)
                _hudBar.SetActive(false);

            if (_toastObj != null && _toastObj.activeSelf && Time.unscaledTime >= _toastHideAt)
                _toastObj.SetActive(false);
        }

        public static void OpenEventModal(int tabIndex = 0)
        {
            if (_instance == null) AutoInit();
            if (_instance != null && _instance._modal != null)
                _instance._modal.Show(tabIndex);
        }

        public static void ShowQuickToast(string msg)
        {
            if (_instance == null) AutoInit();
            if (_instance != null) _instance.ShowToast(msg);
        }

        private void BuildHudBar(Transform parent)
        {
            _hudBar = new GameObject("TopRightPokeHUD", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            _hudBar.transform.SetParent(parent, false);
            RectTransform rt = _hudBar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(340f, 52f);
            rt.anchoredPosition = new Vector2(-18f, -120f);

            HorizontalLayoutGroup hlg = _hudBar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 10f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            MubiTheme.CreateButton(_hudBar.transform, "BtnEvo", "TIẾN HOÁ", MubiTheme.Purple, Color.white, 15, () =>
            {
                _modal.Show(3);
            }, MubiTheme.Gold);

            MubiTheme.CreateButton(_hudBar.transform, "BtnEvent", "EVENT", MubiTheme.Gold, new Color(0.08f, 0.08f, 0.12f, 1f), 16, () =>
            {
                _modal.Show(0);
            }, Color.white);

            MubiTheme.CreateButton(_hudBar.transform, "BtnPoke", "POKÉMON", MubiTheme.Cyan, new Color(0.05f, 0.08f, 0.14f, 1f), 15, () =>
            {
                _modal.Show(4);
            }, MubiTheme.Gold);
        }

        private void BuildToast(Transform parent)
        {
            Image toastBg = MubiTheme.CreateBox(parent, "ToastBanner", new Color(0.06f, 0.09f, 0.16f, 0.94f), MubiTheme.Gold, 1.5f);
            _toastObj = toastBg.gameObject;
            RectTransform rt = toastBg.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(460f, 44f);
            rt.anchoredPosition = new Vector2(0f, -20f);

            _toastText = MubiTheme.CreateLabel(toastBg.transform, "ToastText", "", 16, MubiTheme.Gold, TextAnchor.MiddleCenter, FontStyle.Bold);
            _toastText.rectTransform.anchorMin = Vector2.zero;
            _toastText.rectTransform.anchorMax = Vector2.one;
            _toastText.rectTransform.offsetMin = new Vector2(12f, 4f);
            _toastText.rectTransform.offsetMax = new Vector2(-12f, -4f);
            _toastObj.SetActive(false);
        }

        private void ShowToast(string msg)
        {
            if (_toastObj == null || _toastText == null) return;
            _toastText.text = msg;
            _toastObj.SetActive(true);
            _toastHideAt = Time.unscaledTime + 2.2f;
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            GameObject es = new GameObject("MubiUI_EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }
    }
}
