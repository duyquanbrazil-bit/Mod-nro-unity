using System.Collections.Generic;
using UnityEngine;

namespace PokeNRO.UI
{
    /// <summary>
    /// Loads the 24 new Dragon Hera-style NRO skill icons from Assets/Resources/UI/NROSkills/.
    /// Keeps original NRO melee combat skills while swapping only the icon sprites.
    /// </summary>
    public class PokeNroSkillIconOverride : MonoBehaviour
    {
        public static PokeNroSkillIconOverride Instance { get; private set; }
        private readonly Dictionary<int, UnityEngine.Sprite> _cache = new Dictionary<int, UnityEngine.Sprite>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            PreloadAll();
        }

        private void PreloadAll()
        {
            _cache.Clear();
            UnityEngine.Sprite[] loaded = Resources.LoadAll<UnityEngine.Sprite>("UI/NROSkills");
            for (int i = 0; i < loaded.Length; i++)
                _cache[i] = loaded[i];
            Debug.Log($"[PokeNroSkillIconOverride] Preloaded {_cache.Count} skill icon sprites.");
        }

        public UnityEngine.Sprite GetSkillIcon(int skillTemplateId)
        {
            if (_cache.Count == 0) return null;
            if (_cache.TryGetValue(skillTemplateId, out var s)) return s;
            return _cache[Mathf.Abs(skillTemplateId) % _cache.Count];
        }
    }
}
