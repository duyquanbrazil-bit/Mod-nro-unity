using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using PokeMaster.UI;
using PokeNRO.UI;

namespace MubiPokemonUI
{
    /// <summary>
    /// Auto-bootstraps all Pokémon runtime controllers on scene load (zero Unity Scene setup required)
    /// and draws a compact 5-button icon dock in the top-right corner directly in OnGUI() above legacy NRO OnGUI().
    /// All Texture2D icons and button backgrounds are created and cached ONCE in Awake() (zero Texture2D allocations in OnGUI()).
    /// </summary>
    public class PokeOnGuiDock : MonoBehaviour
    {
        public static PokeOnGuiDock Instance { get; private set; }

        private Canvas _petHostCanvas;
        private DragonHeraPetUI _petUi;

        // All Textures & GUIStyles cached once in Awake() / first OnGUI skin bind
        private Texture2D _barBgTex;
        private Texture2D _barBorderTex;
        private Texture2D[] _btnTexNormal;
        private Texture2D[] _btnTexActive;
        private Texture2D[] _btnIcons;

        private GUIStyle _barStyle;
        private GUIStyle[] _btnStyles;
        private GUIStyle _labelStyle;
        private int _lastFontSize = -1;

        private static readonly string[] ButtonLabels =
        {
            "PokéDex 3D",
            "Trứng/Pet",
            "Đấu Trường",
            "Sự Kiện",
            "Túi PKM"
        };

        private static readonly string[] ButtonResourceIcons =
        {
            "Pokedex/UI/pdx_btn_pokeball_gold",
            "Pokedex/BagIcons/item_01",
            "Pokedex/BagIcons/item_25",
            "Pokedex/BagIcons/item_30",
            "Pokedex/UI/pdx_icon_bag"
        };

        private static readonly string[] ButtonFallbackKinds =
        {
            "pokeball",
            "egg",
            "swords",
            "gift",
            "bag"
        };

        private static readonly Color[] ButtonColors =
        {
            new Color(0.10f, 0.44f, 0.86f, 0.94f), // PokéDex 3D
            new Color(0.90f, 0.48f, 0.10f, 0.94f), // Trứng/Pet
            new Color(0.68f, 0.18f, 0.78f, 0.94f), // Đấu Trường 3v3
            new Color(0.86f, 0.62f, 0.08f, 0.94f), // Sự Kiện
            new Color(0.08f, 0.62f, 0.50f, 0.94f)  // Túi PKM
        };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInit()
        {
            try
            {
                if (Instance != null) return;
                var dockGo = new GameObject("PokeOnGuiDock_Root");
                DontDestroyOnLoad(dockGo);
                Instance = dockGo.AddComponent<PokeOnGuiDock>();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PokeOnGuiDock] AutoInit error: " + ex.Message);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            useGUILayout = false;

            EnsureEventSystem();
            EnsurePetHostCanvas();
            EnsureAllPokemonControllers();
            CacheDockTexturesAndIconsOnce();
        }

        private void EnsureAllPokemonControllers()
        {
            EnsureController<MubiBackgroundOverrider>("PokeMon_MubiBackgroundOverrider");
            EnsureController<MubiMusicManager>("PokeMon_MubiMusicManager");
            EnsureController<MubiSkillVFXManager>("PokeMon_MubiSkillVFXManager");
            _petUi = EnsureController<DragonHeraPetUI>("PokeMon_DragonHeraPetUI");
            var stage = EnsureController<Pokedex3DStageController>("PokeMon_Pokedex3DStageController");
            if (stage != null)
            {
                stage.SetStageActive(false);
            }
            EnsureController<PokeMonPetChestUI>("PokeMon_PokeMonPetChestUI");
            EnsureController<PokeMonDragonHeraBagUI>("PokeMon_PokeMonDragonHeraBagUI");
            EnsureController<PokeArena25DController>("PokeMon_PokeArena25DController");
            EnsureController<PokeDaiChienEventUI>("PokeMon_PokeDaiChienEventUI");
            EnsureController<PokeMonHeroFusion3DController>("PokeMon_PokeMonHeroFusion3DController");
        }

        private void CacheDockTexturesAndIconsOnce()
        {
            _barBgTex = MakeSolidTex(new Color(0.03f, 0.08f, 0.18f, 0.86f));
            _barBorderTex = MakeSolidTex(new Color(0.24f, 0.78f, 1.00f, 0.85f));

            int n = ButtonLabels.Length;
            _btnTexNormal = new Texture2D[n];
            _btnTexActive = new Texture2D[n];
            _btnIcons = new Texture2D[n];

            for (int i = 0; i < n; i++)
            {
                Color c = ButtonColors[i];
                _btnTexNormal[i] = MakeRoundedBtnTex(c, Color.Lerp(c, Color.white, 0.40f));
                _btnTexActive[i] = MakeRoundedBtnTex(
                    new Color(Mathf.Min(1f, c.r + 0.18f), Mathf.Min(1f, c.g + 0.18f), Mathf.Min(1f, c.b + 0.18f), 1f),
                    new Color(1f, 0.92f, 0.45f, 1f)
                );
                _btnIcons[i] = PokeUiIconHelper.GetIconTexture(ButtonResourceIcons[i], ButtonFallbackKinds[i], c);
            }
        }

        private static T EnsureController<T>(string goName) where T : MonoBehaviour
        {
            T existing = FindObjectOfType<T>();
            if (existing != null) return existing;
            var go = new GameObject(goName);
            DontDestroyOnLoad(go);
            return go.AddComponent<T>();
        }

        private static void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;
            var es = new GameObject("PokeMon_EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(es);
        }

        private void EnsurePetHostCanvas()
        {
            if (_petHostCanvas != null) return;
            var cgo = new GameObject("PokeOnGuiDock_PetHostCanvas");
            cgo.transform.SetParent(transform, false);
            _petHostCanvas = cgo.AddComponent<Canvas>();
            _petHostCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _petHostCanvas.sortingOrder = 999;

            var scaler = cgo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            cgo.AddComponent<GraphicRaycaster>();
        }

        public static bool IsAnyPokemonModalOpen() => PokeUiIconHelper.IsAnyPokemonModalOpen();

        private void OpenModalByIndex(int index)
        {
            EnsureEventSystem();
            MubiMusicManager.Instance?.PlaySFX("sfx_click");

            switch (index)
            {
                case 0: // PokéDex 3D
                    if (_petUi == null) _petUi = EnsureController<DragonHeraPetUI>("PokeMon_DragonHeraPetUI");
                    EnsurePetHostCanvas();
                    _petUi.Open(_petHostCanvas.transform);
                    break;
                case 1: // Trứng/Pet
                    PokeMonPetChestUI.Open();
                    break;
                case 2: // Đấu Trường 3v3
                    PokeArena25DController.OpenArena3v3();
                    break;
                case 3: // Sự Kiện
                    PokeDaiChienEventUI.Open(0);
                    break;
                case 4: // Túi PKM
                    PokeMonDragonHeraBagUI.Open(0);
                    break;
            }
        }

        private void Update()
        {
            bool anyOpen = PokeUiIconHelper.IsAnyPokemonModalOpen();
            if (Main.PauseNroGui != anyOpen)
            {
                Main.PauseNroGui = anyOpen;
                if (!anyOpen)
                {
                    PokeUiIconHelper.EnsureAll3DCamerasOff();
                }
            }
        }

        private void EnsureStyles(int fontSize)
        {
            if (_barStyle == null)
            {
                _barStyle = new GUIStyle(GUI.skin.box);
                _barStyle.normal.background = _barBgTex;
                _barStyle.border = new RectOffset(0, 0, 0, 0);
                _barStyle.padding = new RectOffset(0, 0, 0, 0);
            }

            if (_btnStyles == null)
            {
                int n = ButtonLabels.Length;
                _btnStyles = new GUIStyle[n];
                for (int i = 0; i < n; i++)
                {
                    var st = new GUIStyle(GUI.skin.button);
                    st.alignment = TextAnchor.LowerCenter;
                    st.fontStyle = FontStyle.Bold;
                    st.wordWrap = false;
                    st.normal.background = _btnTexNormal[i];
                    st.hover.background = _btnTexActive[i];
                    st.active.background = _btnTexActive[i];
                    st.normal.textColor = Color.white;
                    st.hover.textColor = Color.white;
                    st.active.textColor = new Color(1f, 0.95f, 0.65f, 1f);
                    st.border = new RectOffset(6, 6, 6, 6);
                    st.padding = new RectOffset(2, 2, 2, 2);
                    st.margin = new RectOffset(0, 0, 0, 0);
                    _btnStyles[i] = st;
                }
            }

            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label);
                _labelStyle.alignment = TextAnchor.MiddleCenter;
                _labelStyle.fontStyle = FontStyle.Bold;
                _labelStyle.wordWrap = false;
                _labelStyle.normal.textColor = Color.white;
                _labelStyle.padding = new RectOffset(0, 0, 0, 0);
            }

            if (_lastFontSize != fontSize)
            {
                _lastFontSize = fontSize;
                _labelStyle.fontSize = fontSize;
            }
        }

        private static Texture2D MakeSolidTex(Color col)
        {
            var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            tex.SetPixel(0, 0, col);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }

        private static Texture2D MakeRoundedBtnTex(Color fill, Color border)
        {
            const int S = 24;
            const int R = 6;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.HideAndDontSave;
            Color clear = new Color(0f, 0f, 0f, 0f);

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    int dx = x < R ? R - x : (x >= S - R ? x - (S - R - 1) : 0);
                    int dy = y < R ? R - y : (y >= S - R ? y - (S - R - 1) : 0);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > R)
                    {
                        tex.SetPixel(x, y, clear);
                    }
                    else if (d >= R - 1.5f || x <= 1 || x >= S - 2 || y <= 1 || y >= S - 2)
                    {
                        tex.SetPixel(x, y, border);
                    }
                    else
                    {
                        float grad = (float)y / S;
                        tex.SetPixel(x, y, Color.Lerp(fill * 0.80f, Color.Lerp(fill, Color.white, 0.14f), grad));
                    }
                }
            }
            tex.Apply();
            return tex;
        }

        private void OnGUI()
        {
            if (Main.PauseNroGui || PokeUiIconHelper.IsAnyPokemonModalOpen() || !MubiCommandBridge.ShouldShowHud())
                return;

            GUI.depth = -100;

            float sw = Screen.width;
            float sh = Screen.height;
            float scale = Mathf.Clamp(Mathf.Min(sw / 1280f, sh / 720f), 0.70f, 2.2f);

            int count = ButtonLabels.Length;
            float pad = Mathf.Round(5f * scale);
            float gap = Mathf.Round(5f * scale);
            float btnW = Mathf.Round(78f * scale);
            float btnH = Mathf.Round(54f * scale);

            // Keep dock compact on the right half so it never overlaps top-left HP/KI bar, chat, or joystick
            float maxTotalW = sw * 0.46f;
            float totalW = pad * 2f + count * btnW + (count - 1) * gap;
            if (totalW > maxTotalW)
            {
                btnW = Mathf.Floor((maxTotalW - pad * 2f - (count - 1) * gap) / count);
                totalW = pad * 2f + count * btnW + (count - 1) * gap;
            }
            float totalH = btnH + pad * 2f;

            float marginRight = Mathf.Round(10f * scale);
            float marginTop = Mathf.Round(8f * scale);
            Rect barRect = new Rect(sw - totalW - marginRight, marginTop, totalW, totalH);

            int fontSize = Mathf.Clamp(Mathf.RoundToInt(10.5f * scale), 9, 22);
            EnsureStyles(fontSize);

            // Subtle glowing top-right container frame
            GUI.Box(barRect, GUIContent.none, _barStyle);
            if (_barBorderTex != null)
            {
                float b = Mathf.Max(1f, Mathf.Round(1.5f * scale));
                GUI.DrawTexture(new Rect(barRect.x, barRect.y, barRect.width, b), _barBorderTex);
                GUI.DrawTexture(new Rect(barRect.x, barRect.yMax - b, barRect.width, b), _barBorderTex);
                GUI.DrawTexture(new Rect(barRect.x, barRect.y, b, barRect.height), _barBorderTex);
                GUI.DrawTexture(new Rect(barRect.xMax - b, barRect.y, b, barRect.height), _barBorderTex);
            }

            float x = barRect.x + pad;
            float y = barRect.y + pad;
            float iconSz = Mathf.Round(Mathf.Min(btnW * 0.44f, btnH * 0.52f));
            float lblH = Mathf.Round(btnH * 0.36f);

            for (int i = 0; i < count; i++)
            {
                Rect btnRect = new Rect(x, y, btnW, btnH);
                if (GUI.Button(btnRect, GUIContent.none, _btnStyles[i]))
                {
                    OpenModalByIndex(i);
                    if (Event.current != null) Event.current.Use();
                    return;
                }

                // Draw cached crisp icon centered in upper portion of button
                if (_btnIcons != null && _btnIcons[i] != null)
                {
                    Rect iconRect = new Rect(
                        btnRect.x + (btnRect.width - iconSz) * 0.5f,
                        btnRect.y + Mathf.Round(4f * scale),
                        iconSz,
                        iconSz
                    );
                    GUI.DrawTexture(iconRect, _btnIcons[i], ScaleMode.ScaleToFit, true);
                }

                // Draw crisp label in lower portion of button
                Rect lblRect = new Rect(btnRect.x + 1f, btnRect.yMax - lblH - 1f, btnRect.width - 2f, lblH);
                GUI.Label(lblRect, ButtonLabels[i], _labelStyle);

                x += btnW + gap;
            }
        }

        private void OnDestroy()
        {
            if (_barBgTex != null) Destroy(_barBgTex);
            if (_barBorderTex != null) Destroy(_barBorderTex);
            if (_btnTexNormal != null)
            {
                for (int i = 0; i < _btnTexNormal.Length; i++)
                    if (_btnTexNormal[i] != null) Destroy(_btnTexNormal[i]);
            }
            if (_btnTexActive != null)
            {
                for (int i = 0; i < _btnTexActive.Length; i++)
                    if (_btnTexActive[i] != null) Destroy(_btnTexActive[i]);
            }
            if (Instance == this) Instance = null;
        }
    }
}
