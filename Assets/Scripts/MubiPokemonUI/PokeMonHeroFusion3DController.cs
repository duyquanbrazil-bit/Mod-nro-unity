using System;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// 3D Fusion Hero Character Controller (Main Character).
    /// Provides selectable Ultra-HD 3D Fusion Hero models stored in Resources/Pokedex/HeroFusion3D/:
    /// 0: Dark Mega Mewtwo X (Base Fusion)
    /// 1: Overlord Dark Mega Mewtwo X (Bá Chủ Fusion)
    /// 2: Resonance Dark Mega Mewtwo X (Cộng Hưởng Fusion)
    /// 3: Overlord Ash-Greninja (Nhẫn Giả Fusion)
    /// </summary>
    public class PokeMonHeroFusion3DController : MonoBehaviour
    {
        public static PokeMonHeroFusion3DController Instance { get; private set; }

        [Serializable]
        public class HeroFusionForm
        {
            public string key;
            public string displayName;
            public string elementTag;
            public string resourcePath;
            public Color auraColor;
        }

        public static readonly HeroFusionForm[] Forms = {
            new HeroFusionForm {
                key = "mewtwo_base",
                displayName = "Dark Mega Mewtwo X (Fusion)",
                elementTag = "Psychic / Fighting",
                resourcePath = "Pokedex/HeroFusion3D/hero_fusion_mewtwo_base",
                auraColor = new Color(0.68f, 0.30f, 1.00f)
            },
            new HeroFusionForm {
                key = "mewtwo_overlord",
                displayName = "Overlord Mewtwo X (Bá Chủ)",
                elementTag = "Psychic / Dark",
                resourcePath = "Pokedex/HeroFusion3D/hero_fusion_mewtwo_overlord",
                auraColor = new Color(1.00f, 0.45f, 0.14f)
            },
            new HeroFusionForm {
                key = "mewtwo_resonance",
                displayName = "Resonance Mewtwo X (Cộng Hưởng)",
                elementTag = "Psychic / Cosmic",
                resourcePath = "Pokedex/HeroFusion3D/hero_fusion_mewtwo_resonance",
                auraColor = new Color(0.24f, 0.88f, 1.00f)
            },
            new HeroFusionForm {
                key = "ash_greninja",
                displayName = "Overlord Ash-Greninja (Fusion)",
                elementTag = "Water / Dark",
                resourcePath = "Pokedex/HeroFusion3D/hero_fusion_ash_greninja",
                auraColor = new Color(0.18f, 0.72f, 1.00f)
            }
        };

        public int ActiveFormIndex { get; private set; } = 1; // Default: Overlord Fusion Hero
        public HeroFusionForm CurrentForm => Forms[Mathf.Clamp(ActiveFormIndex, 0, Forms.Length - 1)];

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void SetForm(int idx)
        {
            ActiveFormIndex = (idx + Forms.Length) % Forms.Length;
            MubiMusicManager.Instance?.PlaySFX("sfx_evolve");
            MubiSkillVFXManager.Instance?.PlaySkillBurst("hero_fusion_" + CurrentForm.key, new Vector2(0.5f, 0.5f), CurrentForm.auraColor);
            try { MubiCommandBridge.SendCommand("hero_fusion_form:" + CurrentForm.key); } catch { }
        }

        public void CycleNextForm() => SetForm(ActiveFormIndex + 1);
    }
}
