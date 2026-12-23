using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PokeNRO.NPC
{
    [Serializable]
    public class TrainerNpcEntry
    {
        public int npc_index;
        public int nro_npc_id_suggested;
        public string file;
        public string stem;
        public string display_name;
        public string category;
        public string suggested_role;
        public float glb_size_kb;
        public string unity_path;
    }

    [Serializable]
    public class TrainerNpcCatalog
    {
        public string version;
        public int total_trainers;
        public TrainerNpcEntry[] trainers;
    }

    /// <summary>
    /// Maps EVERY NRO NPC ID to one of the 166 Pokemon Trainer 3D .glb models.
    /// Put the 166 .glb files into Assets/StreamingAssets/NPCs/ and npc_trainers_all166.json into Assets/Resources/Config/.
    /// </summary>
    public class PokeNpcTrainerManager : MonoBehaviour
    {
        public static PokeNpcTrainerManager Instance { get; private set; }
        private readonly Dictionary<int, TrainerNpcEntry> _byNpcId = new Dictionary<int, TrainerNpcEntry>();
        private TrainerNpcEntry[] _all = Array.Empty<TrainerNpcEntry>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadCatalog();
        }

        public void LoadCatalog()
        {
            TextAsset ta = Resources.Load<TextAsset>("Config/npc_trainers_all166");
            if (ta == null)
            {
                Debug.LogWarning("[PokeNpcTrainerManager] Missing Resources/Config/npc_trainers_all166.json");
                return;
            }
            var cat = JsonUtility.FromJson<TrainerNpcCatalog>(ta.text);
            if (cat?.trainers == null || cat.trainers.Length == 0) return;
            _all = cat.trainers;
            _byNpcId.Clear();
            foreach (var t in _all) _byNpcId[t.nro_npc_id_suggested] = t;
            Debug.Log($"[PokeNpcTrainerManager] Loaded {_all.Length} Trainer NPCs.");
        }

        public TrainerNpcEntry GetTrainerForNroNpc(int nroNpcId)
        {
            if (_all.Length == 0) return null;
            if (_byNpcId.TryGetValue(nroNpcId, out var exact)) return exact;
            return _all[Mathf.Abs(nroNpcId) % _all.Length];
        }

        public string GetLocalGlbPath(int nroNpcId)
        {
            var e = GetTrainerForNroNpc(nroNpcId);
            return e == null ? null : Path.Combine(Application.streamingAssetsPath, "NPCs", e.file);
        }

        public int TotalTrainers => _all.Length;
    }
}
