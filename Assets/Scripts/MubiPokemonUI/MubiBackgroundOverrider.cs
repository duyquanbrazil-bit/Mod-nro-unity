using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    public class MubiBackgroundOverrider : MonoBehaviour
    {
        private Texture2D _loginBg;
        private Texture2D _mapSkyBg;
        private Texture2D _logoTex;
        private RawImage _bgImage;
        private RawImage _logoImage;

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _loginBg = Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_login_bg")
                    ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_login_bg");
            _mapSkyBg = Resources.Load<Texture2D>("Pokedex/Backgrounds/mubi_map_sky_bg")
                     ?? Resources.Load<Texture2D>("Pokedex/BG/mubi_map_sky_bg");
            _logoTex = Resources.Load<Texture2D>("Pokedex/BG/pokemon_logo")
                    ?? Resources.Load<Texture2D>("Pokedex/Backgrounds/pokemon_logo");
            BuildCanvases();
        }

        void BuildCanvases()
        {
            // Background Canvas (behind NRO world)
            var go = new GameObject("PokeMon_BG_Canvas");
            go.transform.SetParent(transform, false);
            var c = go.AddComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = -100;
            var sc = go.AddComponent<CanvasScaler>();
            sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            sc.referenceResolution = new Vector2(1280, 720);

            var imgGo = new GameObject("BG_Image");
            imgGo.transform.SetParent(go.transform, false);
            _bgImage = imgGo.AddComponent<RawImage>();
            _bgImage.raycastTarget = false;
            var rt = _bgImage.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
            if (_loginBg != null)
            {
                _bgImage.texture = _loginBg;
                _bgImage.color = Color.white;
            }
            else
            {
                _bgImage.color = new Color(0.10f, 0.22f, 0.42f, 1f);
            }

            // Login Logo Overlay (top-center on Login screen, hides in-game)
            var logoCanvasGo = new GameObject("PokeMon_Logo_Canvas");
            logoCanvasGo.transform.SetParent(transform, false);
            var lc = logoCanvasGo.AddComponent<Canvas>();
            lc.renderMode = RenderMode.ScreenSpaceOverlay;
            lc.sortingOrder = 50;
            var lsc = logoCanvasGo.AddComponent<CanvasScaler>();
            lsc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            lsc.referenceResolution = new Vector2(1280, 720);

            var lGo = new GameObject("PokeMon_Logo");
            lGo.transform.SetParent(logoCanvasGo.transform, false);
            _logoImage = lGo.AddComponent<RawImage>();
            _logoImage.raycastTarget = false;
            _logoImage.texture = _logoTex;
            var lrt = _logoImage.rectTransform;
            lrt.anchorMin = new Vector2(0.32f, 0.66f);
            lrt.anchorMax = new Vector2(0.68f, 0.96f);
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
        }

        private bool _hasEnteredGame = false;

        void Update()
        {
            bool onLoginOrServer = false;
            bool isCreateChar = false;
            try
            {
                var scr = GameCanvas.currentScreen;
                if (scr != null)
                {
                    if (GameScr.instance != null && scr == GameScr.instance)
                        _hasEnteredGame = true;
                    else if (scr is LoginScr || scr is ServerListScreen || scr is ServerScr)
                    {
                        _hasEnteredGame = false;
                        onLoginOrServer = true;
                    }
                    else if (CreateCharScr.instance != null && scr == CreateCharScr.instance)
                    {
                        _hasEnteredGame = false;
                        isCreateChar = true;
                    }
                }
            }
            catch { }

            if (_bgImage != null)
            {
                Texture2D target = _hasEnteredGame ? (_mapSkyBg != null ? _mapSkyBg : _loginBg) : _loginBg;
                if (target != null)
                {
                    if (_bgImage.texture != target) _bgImage.texture = target;
                    if (_bgImage.color != Color.white) _bgImage.color = Color.white;
                }
                else
                {
                    _bgImage.color = new Color(0.06f, 0.14f, 0.28f, 1f);
                }
            }
            if (_logoImage != null)
            {
                bool showLogo = !_hasEnteredGame && onLoginOrServer && !isCreateChar && _logoTex != null && !PokeUiIconHelper.IsAnyPokemonModalOpen();
                if (_logoImage.gameObject.activeSelf != showLogo) _logoImage.gameObject.SetActive(showLogo);
            }
        }
    }
}
