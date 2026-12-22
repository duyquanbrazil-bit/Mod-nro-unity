using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    /// <summary>
    /// Plays crisp HD Pokémon Elemental & Legendary Skill VFX (from Poke Dai Chien Ky_Nang_Skill + 3D VFX)
    /// with screen-space glow bursts, shockwaves, and Pokémon skill audio.
    /// </summary>
    public class MubiSkillVFXManager : MonoBehaviour
    {
        public static MubiSkillVFXManager Instance { get; private set; }

        private Canvas _vfxCanvas;
        private readonly List<Texture2D> _skillTextures = new List<Texture2D>();

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Enforce crisp Ultra-HD rendering globally on Android/PC
            QualitySettings.antiAliasing = 4;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.globalTextureMipmapLimit = 0;

            LoadSkillTextures();
            BuildVfxCanvas();
        }

        void LoadSkillTextures()
        {
            var all = Resources.LoadAll<Texture2D>("Pokedex/SkillVFX");
            foreach (var tex in all)
            {
                if (tex == null) continue;
                tex.filterMode = FilterMode.Trilinear;
                tex.anisoLevel = 16;
                _skillTextures.Add(tex);
            }
        }

        void BuildVfxCanvas()
        {
            var go = new GameObject("MubiSkillVFX_Canvas");
            go.transform.SetParent(transform, false);
            _vfxCanvas = go.AddComponent<Canvas>();
            _vfxCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _vfxCanvas.sortingOrder = 950;
            var scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
        }

        /// <summary>
        /// Triggers an elemental/legendary skill burst at normalized screen position (0..1, 0..1).
        /// </summary>
        public void PlaySkillBurst(string elementTag, Vector2 normalizedPos, Color tint)
        {
            if (_vfxCanvas == null) return;
            Texture2D tex = null;
            if (_skillTextures.Count > 0)
            {
                int idx = Mathf.Abs(elementTag.GetHashCode()) % _skillTextures.Count;
                tex = _skillTextures[idx];
            }
            StartCoroutine(CoAnimateBurst(tex, normalizedPos, tint));
            MubiMusicManager.Instance?.PlayRandomSkillSFX();
        }

        private IEnumerator CoAnimateBurst(Texture2D tex, Vector2 normPos, Color tint)
        {
            var go = new GameObject("SkillBurstFX");
            go.transform.SetParent(_vfxCanvas.transform, false);
            var img = go.AddComponent<RawImage>();
            img.raycastTarget = false;
            img.texture = tex;
            img.color = tint;

            var rt = img.rectTransform;
            rt.anchorMin = normPos;
            rt.anchorMax = normPos;
            rt.sizeDelta = new Vector2(220, 220);

            float t = 0f;
            float dur = 0.55f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float p = Mathf.Clamp01(t / dur);
                float scale = Mathf.Lerp(0.45f, 1.85f, 1f - Mathf.Pow(1f - p, 3f));
                rt.localScale = Vector3.one * scale;
                rt.localRotation = Quaternion.Euler(0, 0, p * 45f);
                var c = tint;
                c.a = p < 0.25f ? (p / 0.25f) : (1f - (p - 0.25f) / 0.75f);
                img.color = c;
                yield return null;
            }
            Destroy(go);
        }
    }
}
