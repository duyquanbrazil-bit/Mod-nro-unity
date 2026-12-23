using System;
using System.Collections.Generic;
using UnityEngine;

namespace PokeNRO.Core
{
    [Serializable]
    public class PokeCatalogItem
    {
        public int item_id;
        public int icon_id;
        public string name;
        public string category;
        public int nro_type;
        public int is_up_to_up;
        public string description;
    }

    [Serializable]
    public class PokeCatalog966
    {
        public string version;
        public int total_items;
        public PokeCatalogItem[] items;
    }

    /// <summary>
    /// Central loader for PokeNRO JSON configs placed in Assets/Resources/Config/.
    /// Enforces strict separation: NRO items (id < 3100) vs Pokemon items (id >= 3100).
    /// </summary>
    public class PokeNroConfigLoader : MonoBehaviour
    {
        public static PokeNroConfigLoader Instance { get; private set; }
        public readonly Dictionary<int, PokeCatalogItem> PokemonItemsById = new Dictionary<int, PokeCatalogItem>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAll();
        }

        public void LoadAll()
        {
            PokemonItemsById.Clear();
            TextAsset ta = Resources.Load<TextAsset>("Config/catalog_966_nro_mapping");
            if (ta != null)
            {
                var data = JsonUtility.FromJson<PokeCatalog966>(ta.text);
                if (data?.items != null)
                {
                    foreach (var it in data.items)
                        PokemonItemsById[it.item_id] = it;
                }
                Debug.Log($"[PokeNroConfigLoader] Loaded {PokemonItemsById.Count} Pokemon items (id >= 4000).");
            }
            else
            {
                Debug.LogWarning("[PokeNroConfigLoader] Missing Resources/Config/catalog_966_nro_mapping.json");
            }
        }

        public bool IsPokemonOnlyItem(int itemId) => itemId >= 3100;

        public bool TryGetPokemonItem(int itemId, out PokeCatalogItem item)
            => PokemonItemsById.TryGetValue(itemId, out item);
    }
}
