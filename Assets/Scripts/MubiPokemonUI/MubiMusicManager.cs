using System;
using System.Collections.Generic;
using UnityEngine;

namespace MubiPokemonUI
{
    /// <summary>
    /// Replaces legacy NRO client music with authentic Poke Dai Chien BGM (.mp3) and Pokémon SFX (.ogg).
    /// Auto-mutes old NRO AudioSources and switches BGM smoothly across Login, Town, Map, Boss, Event & Pokedex.
    /// </summary>
    public class MubiMusicManager : MonoBehaviour
    {
        public static MubiMusicManager Instance { get; private set; }

        [Range(0f, 1f)] public float bgmVolume = 0.65f;
        [Range(0f, 1f)] public float sfxVolume = 0.85f;
        public bool isMuted = false;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<string, AudioClip> _bgmClips = new Dictionary<string, AudioClip>();
        private readonly Dictionary<string, AudioClip> _sfxClips = new Dictionary<string, AudioClip>();
        private string _currentBgmKey = "";
        private float _muteCheckTimer = 0f;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.volume = bgmVolume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.volume = sfxVolume;

            PreloadAudio();
            PlayBGM("bgm_login");
        }

        void PreloadAudio()
        {
            string[] bgmKeys = {
                "bgm_login", "bgm_town", "bgm_map_1", "bgm_map_2",
                "bgm_battle", "bgm_boss", "bgm_event", "bgm_pokedex", "bgm_victory"
            };
            foreach (var k in bgmKeys)
            {
                var clip = Resources.Load<AudioClip>("Pokedex/Audio/BGM/" + k);
                if (clip != null) _bgmClips[k] = clip;
            }
            var allSfx = Resources.LoadAll<AudioClip>("Pokedex/Audio/SFX");
            foreach (var c in allSfx)
            {
                if (c != null) _sfxClips[c.name] = c;
            }
        }

        void Update()
        {
            _muteCheckTimer += Time.unscaledDeltaTime;
            if (_muteCheckTimer >= 0.75f)
            {
                _muteCheckTimer = 0f;
                MuteLegacyNroAudio();
                AutoSwitchContextBgm();
            }
        }

        private void MuteLegacyNroAudio()
        {
            // Keep only our own AudioSources audible so old NRO music never overlaps Pokémon BGM
            var sources = FindObjectsOfType<AudioSource>();
            foreach (var src in sources)
            {
                if (src == _bgmSource || src == _sfxSource) continue;
                if (src.isPlaying && src.loop)
                {
                    src.Stop();
                    src.mute = true;
                }
            }
        }

        private void AutoSwitchContextBgm()
        {
            if (PokeDaiChienEventUI.IsOpen) { PlayBGM("bgm_event"); return; }
            if (DragonHeraPetUI.IsOpen) { PlayBGM("bgm_pokedex"); return; }

            bool inGame = false;
            try
            {
                var gs = Type.GetType("GameScr, Assembly-CSharp")?.GetField("instance")?.GetValue(null);
                var curr = Type.GetType("GameCanvas, Assembly-CSharp")?.GetField("currentScreen")?.GetValue(null);
                inGame = (gs != null && curr != null && curr == gs);
            }
            catch { }

            PlayBGM(inGame ? "bgm_town" : "bgm_login");
        }

        public void PlayBGM(string key)
        {
            if (_currentBgmKey == key && _bgmSource.isPlaying) return;
            if (!_bgmClips.TryGetValue(key, out var clip) || clip == null) return;
            _currentBgmKey = key;
            _bgmSource.clip = clip;
            _bgmSource.volume = isMuted ? 0f : bgmVolume;
            _bgmSource.Play();
        }

        public void PlaySFX(string key)
        {
            if (isMuted) return;
            if (_sfxClips.TryGetValue(key, out var clip) && clip != null)
            {
                _sfxSource.PlayOneShot(clip, sfxVolume);
            }
        }

        public void PlayRandomSkillSFX()
        {
            if (isMuted || _sfxClips.Count == 0) return;
            int idx = UnityEngine.Random.Range(1, 21);
            PlaySFX("sfx_skill_" + idx.ToString("00"));
        }

        public void ToggleMute()
        {
            isMuted = !isMuted;
            _bgmSource.volume = isMuted ? 0f : bgmVolume;
        }
    }
}
