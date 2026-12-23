using System;
using System.Collections.Generic;
using UnityEngine;

namespace PokeNRO.Pet
{
    [Serializable]
    public class PokeDetuTemplate
    {
        public string name;
        public string tier;
        public string role;
        public int hp;
        public int ki;
        public int atk;
        public int def;
        public int crit;
        public int growth;
        public int weight;
    }

    [Serializable]
    public class PokeEggTierConfig
    {
        public string tier;
        public int itemId;
        public string name;
        public float rate;
        public float statMult;
        public int dailyLimit;
    }

    [Serializable]
    public class PokeEggSystemRoot
    {
        public PokeEggTierConfig[] eggTiers;
        public PokeDetuTemplate[] pets;
    }

    /// <summary>
    /// Replaces old NRO De Tu 100% with Pokemon hatched from Boss-dropped Pokemon Eggs (3950..3954).
    /// Reads tunable stats & weights exported from PokeNRO Dual Admin Panel Pro.
    /// </summary>
    public class PokeEggDetuSystem : MonoBehaviour
    {
        public static PokeEggDetuSystem Instance { get; private set; }
        public bool RemoveOldNroDetu = true;
        public readonly List<PokeDetuTemplate> PetPool = new List<PokeDetuTemplate>();
        public readonly Dictionary<int, PokeEggTierConfig> EggByItemId = new Dictionary<int, PokeEggTierConfig>();

        public event Action<PokeDetuTemplate, PokeEggTierConfig> OnEggHatched;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadPanelConfig();
        }

        public void LoadPanelConfig()
        {
            PetPool.Clear();
            EggByItemId.Clear();
            TextAsset ta = Resources.Load<TextAsset>("Config/pokenro_panel_master_config");
            if (ta != null)
            {
                var root = JsonUtility.FromJson<PokeEggSystemRoot>(ta.text);
                if (root?.eggTiers != null)
                    foreach (var e in root.eggTiers) EggByItemId[e.itemId] = e;
                if (root?.pets != null)
                    PetPool.AddRange(root.pets);
            }

            if (PetPool.Count == 0)
            {
                // Safe defaults matching Dual Admin Panel Pro
                PetPool.Add(new PokeDetuTemplate { name = "Ash Pikachu", tier = "RARE", role = "Speed / Single", hp = 3200, ki = 1800, atk = 420, def = 150, crit = 18, growth = 6, weight = 25 });
                PetPool.Add(new PokeDetuTemplate { name = "Primal Groudon", tier = "LEGEND", role = "Tank / CC", hp = 9200, ki = 2600, atk = 690, def = 480, crit = 12, growth = 9, weight = 8 });
                PetPool.Add(new PokeDetuTemplate { name = "Mega Rayquaza", tier = "LEGEND", role = "Pure DPS", hp = 7200, ki = 3000, atk = 980, def = 310, crit = 25, growth = 9, weight = 8 });
                PetPool.Add(new PokeDetuTemplate { name = "Celebi", tier = "EPIC", role = "Pure Support", hp = 4600, ki = 3200, atk = 320, def = 280, crit = 10, growth = 7, weight = 14 });
                PetPool.Add(new PokeDetuTemplate { name = "White Kyurem", tier = "JDGM", role = "AOE SP.ATK", hp = 8400, ki = 4200, atk = 1050, def = 350, crit = 22, growth = 10, weight = 4 });
            }
            Debug.Log($"[PokeEggDetuSystem] Ready. RemoveOldNroDetu={RemoveOldNroDetu}, PetPool={PetPool.Count}");
        }

        public bool IsPokemonEggItem(int itemId) => itemId >= 3950 && itemId <= 3954;

        /// <summary>Client-side preview roll (final authoritative roll happens on Java VPS server).</summary>
        public PokeDetuTemplate RollRandomPet(int eggItemId)
        {
            if (PetPool.Count == 0) return null;
            float totalWeight = 0f;
            foreach (var p in PetPool) totalWeight += Mathf.Max(0.1f, p.weight);
            float r = UnityEngine.Random.Range(0f, totalWeight);
            PokeDetuTemplate picked = PetPool[0];
            foreach (var p in PetPool)
            {
                r -= Mathf.Max(0.1f, p.weight);
                if (r <= 0f) { picked = p; break; }
            }
            EggByItemId.TryGetValue(eggItemId, out var eggCfg);
            OnEggHatched?.Invoke(picked, eggCfg);
            return picked;
        }
    }
}
