using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using MubiPokemonUI;
using PokeNRO.Core;
using PokeNRO.NPC;
using PokeNRO.Pet;

namespace PokeNRO.UI
{
    /// <summary>
    /// Auto-bootstraps all PokeNRO runtime singletons, 7-Tab Pet UI overlay,
    /// 24 NRO Skill icon overrides (Skill.paint), and 166 NPC Trainer visuals (Npc.paint).
    /// Zero Unity Scene edits required.
    /// </summary>
    public class PokeNroRuntimeBootstrap : MonoBehaviour
    {
        public static PokeNroRuntimeBootstrap Instance { get; private set; }
        public static bool IsPetModalOpen => Instance != null && Instance._petModalObj != null && Instance._petModalObj.activeSelf;

        private static readonly string[] TabFileNames =
        {
            "tab_01_attribute",
            "tab_02_friendship",
            "tab_03_skill",
            "tab_04_equip",
            "tab_05_train",
            "tab_06_evolve",
            "tab_07_gene"
        };

        private static readonly string[] TabLabels =
        {
            "Thuộc Tính",
            "Thân Mật",
            "Kỹ Năng",
            "Trang Bị",
            "Huấn Luyện",
            "Tiến Hoá",
            "Gen"
        };

        private static Image[] _skillIconImages;
        private static bool _skillIconsLoaded;
        private static readonly Dictionary<int, Image> _npcTrainerImageCache = new Dictionary<int, Image>();
        private static readonly HashSet<int> _npcTrainerMissing = new HashSet<int>();

        private GameObject _hudBtnObj;
        private GameObject _petModalObj;
        private PokePet7TabController _tabController;
        private UnityEngine.UI.Image[] _tabBtnBgs;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInit()
        {
            try
            {
                if (Instance != null) return;
                GameObject root = new GameObject("PokeNRO_RuntimeRoot");
                DontDestroyOnLoad(root);

                root.AddComponent<PokeNroConfigLoader>();
                root.AddComponent<PokeEggDetuSystem>();
                root.AddComponent<PokeNpcTrainerManager>();
                root.AddComponent<PokeNroSkillIconOverride>();
                Instance = root.AddComponent<PokeNroRuntimeBootstrap>();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PokeNRO] AutoInit error: " + ex.Message);
            }
        }

        private void Awake()
        {
            try
            {
                if (Instance != null && Instance != this) { Destroy(gameObject); return; }
                Instance = this;

                Canvas canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 960;

                CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1280f, 720f);
                scaler.matchWidthOrHeight = 0.5f;

                gameObject.AddComponent<GraphicRaycaster>();

                BuildHudButton(transform);
                if (_hudBtnObj != null) _hudBtnObj.SetActive(false);
                BuildPet7TabModal(transform);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[PokeNRO] Awake error: " + ex.Message);
            }
        }

        private void Update()
        {
            if (_hudBtnObj != null && _hudBtnObj.activeSelf)
                _hudBtnObj.SetActive(false);
        }

        private void BuildHudButton(Transform parent)
        {
            _hudBtnObj = new GameObject("BtnPokePet7Tab", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            _hudBtnObj.transform.SetParent(parent, false);
            RectTransform rt = _hudBtnObj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.sizeDelta = new Vector2(124f, 42f);
            rt.anchoredPosition = new Vector2(-18f, -180f);

            UnityEngine.UI.Image bg = _hudBtnObj.GetComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.05f, 0.52f, 0.72f, 0.94f);

            Outline outline = _hudBtnObj.AddComponent<Outline>();
            outline.effectColor = new Color(1f, 0.84f, 0.25f, 0.95f);
            outline.effectDistance = new Vector2(2f, -2f);

            GameObject txtObj = new GameObject("Label", typeof(RectTransform), typeof(Text));
            txtObj.transform.SetParent(_hudBtnObj.transform, false);
            RectTransform trt = txtObj.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;

            Text txt = txtObj.GetComponent<Text>();
            txt.text = "PET 7-TAB";
            txt.alignment = TextAnchor.MiddleCenter;
            txt.fontSize = 15;
            txt.fontStyle = FontStyle.Bold;
            txt.color = Color.white;
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            _hudBtnObj.GetComponent<Button>().onClick.AddListener(OpenPetModal);
        }

        private void BuildPet7TabModal(Transform parent)
        {
            _petModalObj = new GameObject("PokePet7TabModal", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            _petModalObj.transform.SetParent(parent, false);
            RectTransform rootRt = _petModalObj.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;
            _petModalObj.GetComponent<UnityEngine.UI.Image>().color = new Color(0.02f, 0.05f, 0.12f, 0.86f);

            GameObject window = new GameObject("Window", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            window.transform.SetParent(_petModalObj.transform, false);
            RectTransform wrt = window.GetComponent<RectTransform>();
            wrt.anchorMin = new Vector2(0.06f, 0.06f);
            wrt.anchorMax = new Vector2(0.94f, 0.94f);
            wrt.offsetMin = Vector2.zero;
            wrt.offsetMax = Vector2.zero;
            window.GetComponent<UnityEngine.UI.Image>().color = new Color(0.04f, 0.09f, 0.18f, 0.98f);

            _tabController = window.AddComponent<PokePet7TabController>();
            _tabController.tabPanels = new GameObject[7];
            _tabBtnBgs = new UnityEngine.UI.Image[7];

            // Top tab bar
            GameObject tabBar = new GameObject("TabBar", typeof(RectTransform), typeof(HorizontalLayoutGroup));
            tabBar.transform.SetParent(window.transform, false);
            RectTransform tbrt = tabBar.GetComponent<RectTransform>();
            tbrt.anchorMin = new Vector2(0.01f, 0.89f);
            tbrt.anchorMax = new Vector2(0.91f, 0.98f);
            tbrt.offsetMin = Vector2.zero;
            tbrt.offsetMax = Vector2.zero;
            HorizontalLayoutGroup hlg = tabBar.GetComponent<HorizontalLayoutGroup>();
            hlg.spacing = 6f;
            hlg.childControlWidth = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth = true;
            hlg.childForceExpandHeight = true;

            Font defaultFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            for (int i = 0; i < 7; i++)
            {
                int idx = i;
                GameObject btnObj = new GameObject("TabBtn_" + i, typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
                btnObj.transform.SetParent(tabBar.transform, false);
                UnityEngine.UI.Image bImg = btnObj.GetComponent<UnityEngine.UI.Image>();
                bImg.color = new Color(0.08f, 0.22f, 0.36f, 1f);
                _tabBtnBgs[i] = bImg;

                GameObject lObj = new GameObject("Text", typeof(RectTransform), typeof(Text));
                lObj.transform.SetParent(btnObj.transform, false);
                RectTransform lrt = lObj.GetComponent<RectTransform>();
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                Text lt = lObj.GetComponent<Text>();
                lt.text = TabLabels[i];
                lt.alignment = TextAnchor.MiddleCenter;
                lt.fontSize = 14;
                lt.fontStyle = FontStyle.Bold;
                lt.color = Color.white;
                lt.font = defaultFont;

                btnObj.GetComponent<Button>().onClick.AddListener(() => SelectTab(idx));

                // Panel content
                GameObject panel = new GameObject("TabPanel_" + i, typeof(RectTransform), typeof(RawImage));
                panel.transform.SetParent(window.transform, false);
                RectTransform prt = panel.GetComponent<RectTransform>();
                prt.anchorMin = new Vector2(0.01f, 0.02f);
                prt.anchorMax = new Vector2(0.99f, 0.87f);
                prt.offsetMin = Vector2.zero;
                prt.offsetMax = Vector2.zero;

                RawImage raw = panel.GetComponent<RawImage>();
                Texture2D tex = Resources.Load<Texture2D>("UI/Pet7Tabs/" + TabFileNames[i]);
                if (tex != null) raw.texture = tex;
                else raw.color = new Color(0.06f, 0.14f, 0.25f, 1f);

                _tabController.tabPanels[i] = panel;
            }

            // Close button
            GameObject closeObj = new GameObject("BtnClose", typeof(RectTransform), typeof(UnityEngine.UI.Image), typeof(Button));
            closeObj.transform.SetParent(window.transform, false);
            RectTransform crt = closeObj.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.92f, 0.89f);
            crt.anchorMax = new Vector2(0.99f, 0.98f);
            crt.offsetMin = Vector2.zero;
            crt.offsetMax = Vector2.zero;
            closeObj.GetComponent<UnityEngine.UI.Image>().color = new Color(0.75f, 0.15f, 0.2f, 1f);

            GameObject cTxtObj = new GameObject("X", typeof(RectTransform), typeof(Text));
            cTxtObj.transform.SetParent(closeObj.transform, false);
            RectTransform ctrt = cTxtObj.GetComponent<RectTransform>();
            ctrt.anchorMin = Vector2.zero;
            ctrt.anchorMax = Vector2.one;
            ctrt.offsetMin = Vector2.zero;
            ctrt.offsetMax = Vector2.zero;
            Text cTxt = cTxtObj.GetComponent<Text>();
            cTxt.text = "✕";
            cTxt.alignment = TextAnchor.MiddleCenter;
            cTxt.fontSize = 20;
            cTxt.fontStyle = FontStyle.Bold;
            cTxt.color = Color.white;
            cTxt.font = defaultFont;

            closeObj.GetComponent<Button>().onClick.AddListener(ClosePetModal);

            _petModalObj.SetActive(false);
        }

        public static void ClosePetModalStatic()
        {
            if (Instance != null) Instance.ClosePetModal();
        }

        private void OpenPetModal()
        {
            var petUi = DragonHeraPetUI.Instance ?? FindObjectOfType<DragonHeraPetUI>();
            if (petUi == null)
            {
                var go = new GameObject("DragonHeraPetUI_Host");
                DontDestroyOnLoad(go);
                petUi = go.AddComponent<DragonHeraPetUI>();
            }
            petUi.Open(null, 0);
        }

        private void ClosePetModal()
        {
            if (_petModalObj != null) _petModalObj.SetActive(false);
            PokeUiIconHelper.OnModalClosed();
        }

        private void SelectTab(int index)
        {
            if (_tabController != null) _tabController.ShowTab(index);
            if (_tabBtnBgs == null) return;
            for (int i = 0; i < _tabBtnBgs.Length; i++)
            {
                if (_tabBtnBgs[i] != null)
                    _tabBtnBgs[i].color = (i == index)
                        ? new Color(0.10f, 0.65f, 0.85f, 1f)
                        : new Color(0.08f, 0.22f, 0.36f, 1f);
            }
        }

        private static Image WrapTexture(Texture2D tex)
        {
            if (tex == null) return null;
            Image img = new Image();
            img.texture = tex;
            img.w = tex.width;
            img.h = tex.height;
            return img;
        }

        /// <summary>
        /// Draws one of the 24 new NRO skill icons centered at (x, y) on the skill bar.
        /// </summary>
        public static bool TryDrawSkillIcon(mGraphics g, int skillTemplateId, int x, int y)
        {
            try
            {
                if (!_skillIconsLoaded)
                {
                    _skillIconsLoaded = true;
                    Texture2D[] textures = Resources.LoadAll<Texture2D>("UI/NROSkills");
                    if (textures != null && textures.Length > 0)
                    {
                        Array.Sort(textures, (a, b) => string.CompareOrdinal(a.name, b.name));
                        _skillIconImages = new Image[textures.Length];
                        for (int i = 0; i < textures.Length; i++)
                            _skillIconImages[i] = WrapTexture(textures[i]);
                    }
                }

                if (_skillIconImages == null || _skillIconImages.Length == 0)
                    return false;

                int idx = Mathf.Abs(skillTemplateId) % _skillIconImages.Length;
                Image icon = _skillIconImages[idx];
                if (icon == null || icon.texture == null)
                    return false;

                g.drawImageScale(icon, x - 11, y - 11, 22, 22, 0);
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Draws the mapped 166 Pokemon Trainer visual for an NRO NPC (and resolves its local .glb path).
        /// </summary>
        public static bool TryDrawNpcTrainer(mGraphics g, int npcTemplateId, int cx, int cy, int cdir)
        {
            try
            {
                if (PokeNpcTrainerManager.Instance == null || PokeNpcTrainerManager.Instance.TotalTrainers == 0)
                    return false;

                if (_npcTrainerMissing.Contains(npcTemplateId))
                    return false;

                if (!_npcTrainerImageCache.TryGetValue(npcTemplateId, out Image img))
                {
                    var entry = PokeNpcTrainerManager.Instance.GetTrainerForNroNpc(npcTemplateId);
                    if (entry == null || string.IsNullOrEmpty(entry.stem))
                    {
                        _npcTrainerMissing.Add(npcTemplateId);
                        return false;
                    }

                    // Resolve StreamingAssets/NPCs/<file>.glb path for 3D Trainer reference
                    _ = PokeNpcTrainerManager.Instance.GetLocalGlbPath(npcTemplateId);

                    Texture2D tex = Resources.Load<Texture2D>("NPCs/Previews/" + entry.stem);
                    if (tex == null)
                    {
                        _npcTrainerMissing.Add(npcTemplateId);
                        return false;
                    }

                    img = WrapTexture(StripDarkNpcBackground(tex));
                    _npcTrainerImageCache[npcTemplateId] = img;
                }

                if (img == null || img.texture == null)
                    return false;

                int transform = (cdir == 1) ? 0 : 2;
                g.drawImageScale(img, cx - 24, cy - 56, 48, 56, transform);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static Texture2D StripDarkNpcBackground(Texture2D src)
        {
            if (src == null) return null;
            try
            {
                int w = src.width, h = src.height;
                RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
                RenderTexture prev = RenderTexture.active;
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                Texture2D copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                RenderTexture.active = prev;
                RenderTexture.ReleaseTemporary(rt);

                Color32[] px = copy.GetPixels32();
                // Sample corner background color (dark navy/black box in preview PNGs)
                Color32 bg = px[0];
                bool isDarkBg = (bg.r < 42 && bg.g < 48 && bg.b < 62 && bg.a > 200);
                if (isDarkBg)
                {
                    bool[] visited = new bool[w * h];
                    Queue<int> q = new Queue<int>();
                    Action<int, int> enqueue = (x, y) =>
                    {
                        int idx = y * w + x;
                        if (visited[idx]) return;
                        Color32 c = px[idx];
                        int dr = Mathf.Abs(c.r - bg.r);
                        int dg = Mathf.Abs(c.g - bg.g);
                        int db = Mathf.Abs(c.b - bg.b);
                        if (dr + dg + db <= 45)
                        {
                            visited[idx] = true;
                            q.Enqueue(idx);
                        }
                    };
                    for (int x = 0; x < w; x++) { enqueue(x, 0); enqueue(x, h - 1); }
                    for (int y = 0; y < h; y++) { enqueue(0, y); enqueue(w - 1, y); }
                    while (q.Count > 0)
                    {
                        int idx = q.Dequeue();
                        px[idx].a = 0;
                        int x = idx % w;
                        int y = idx / w;
                        if (x > 0) enqueue(x - 1, y);
                        if (x + 1 < w) enqueue(x + 1, y);
                        if (y > 0) enqueue(x, y - 1);
                        if (y + 1 < h) enqueue(x, y + 1);
                    }
                    copy.SetPixels32(px);
                    copy.Apply();
                    copy.filterMode = FilterMode.Bilinear;
                    copy.wrapMode = TextureWrapMode.Clamp;

                    // Reject corrupted pitch-black silhouette previews (e.g. Đại Thiên Sứ [77])
                    long lumSum = 0;
                    int opaqueCnt = 0;
                    for (int k = 0; k < px.Length; k++)
                    {
                        if (px[k].a > 40)
                        {
                            lumSum += (px[k].r + px[k].g + px[k].b);
                            opaqueCnt++;
                        }
                    }
                    if (opaqueCnt < 16 || (lumSum / (float)(opaqueCnt * 3)) < 36f)
                    {
                        Destroy(copy);
                        return null;
                    }
                    return copy;
                }
                Destroy(copy);
                return src;
            }
            catch
            {
                return src;
            }
        }
    }
}
