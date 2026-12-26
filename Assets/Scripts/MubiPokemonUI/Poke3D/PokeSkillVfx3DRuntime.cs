using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MubiPokemonUI
{
    /// <summary>
    /// Real 3D Elemental Skill VFX Engine for Built-in Render Pipeline (Android 60 FPS safe).
    /// Renders vivid 3D projectiles, elemental beams, lightning bolts, flame vortexes,
    /// frost crystal bursts, void rifts, sword rains, and shockwave rings inside both
    /// the 3D PokéDex Showcase Stage and the 2.5D/3D 3v3 Battle Arena.
    /// </summary>
    public class PokeSkillVfx3DRuntime : MonoBehaviour
    {
        public static PokeSkillVfx3DRuntime Instance { get; private set; }

        private static Shader _vfxShader;
        private static Texture2D _softGlowTex;
        private static Texture2D _ringTex;
        private static Texture2D _beamTex;

        public static PokeSkillVfx3DRuntime Ensure()
        {
            if (Instance != null) return Instance;
            var existing = FindObjectOfType<PokeSkillVfx3DRuntime>();
            if (existing != null) { Instance = existing; return Instance; }
            var go = new GameObject("PokeSkillVfx3D_Runtime");
            DontDestroyOnLoad(go);
            Instance = go.AddComponent<PokeSkillVfx3DRuntime>();
            return Instance;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Fires a signature 3D elemental skill effect between world positions <paramref name="origin"/>
        /// and <paramref name="target"/> (parented under <paramref name="stageParent"/> so layer & camera match).
        /// </summary>
        public void SpawnSkill3D(
            Transform stageParent,
            Vector3 localOrigin,
            Vector3 localTarget,
            string element,
            Color themeColor,
            int skillIndex,
            bool isUltimate,
            int layer = 0,
            float speedScale = 1f)
        {
            if (stageParent == null) return;
            EnsureAssets();
            StartCoroutine(CoPlaySkill3D(stageParent, localOrigin, localTarget, element ?? "", themeColor, skillIndex, isUltimate, layer, Mathf.Max(0.5f, speedScale)));
        }

        private IEnumerator CoPlaySkill3D(
            Transform parent,
            Vector3 orig,
            Vector3 tgt,
            string element,
            Color col,
            int skillIdx,
            bool isUlt,
            int layer,
            float spd)
        {
            string el = element.ToLowerInvariant();
            Color coreCol = ResolveElementColor(el, col);
            Color hotCol = Color.Lerp(coreCol, Color.white, 0.55f);

            var fxRoot = new GameObject("SkillVfx3D_" + el + "_" + skillIdx);
            fxRoot.transform.SetParent(parent, false);
            fxRoot.transform.localPosition = Vector3.zero;
            fxRoot.transform.localRotation = Quaternion.identity;
            fxRoot.transform.localScale = Vector3.one;
            SetLayerRecursive(fxRoot, layer);

            Vector3 dir = (tgt - orig);
            float dist = dir.magnitude;
            if (dist < 0.25f)
            {
                // Stage showcase mode (self-centered burst around Pokémon)
                dir = new Vector3(0f, 0.12f, -1f);
                dist = 1.6f;
                tgt = orig + new Vector3(0f, 0.35f, -0.4f);
            }
            Vector3 fwd = dir.normalized;
            float dur = (isUlt ? 0.95f : (skillIdx == 2 ? 0.72f : 0.56f)) / spd;

            // 1. Charge Aura Ring at caster
            var castRing = CreateDisc(fxRoot.transform, "CastRing", orig + Vector3.up * 0.15f, _ringTex, coreCol, isUlt ? 2.4f : 1.5f, layer);

            // 2. Choose distinct 3D archetype by element & skill slot
            bool isElectric = el.Contains("electric") || el.Contains("lôi") || el.Contains("điện");
            bool isFire = el.Contains("fire") || el.Contains("lửa") || el.Contains("hỏa");
            bool isIceWater = el.Contains("ice") || el.Contains("water") || el.Contains("băng") || el.Contains("nước");
            bool isDarkGhost = el.Contains("dark") || el.Contains("ghost") || el.Contains("ma") || el.Contains("bóng tối");
            bool isSteelFairy = el.Contains("steel") || el.Contains("fairy") || el.Contains("thép") || el.Contains("tiên") || el.Contains("fighting");

            var animatedParts = new List<Transform>();
            var beams = new List<Transform>();
            var fallingSpikes = new List<(Transform tf, Vector3 startP, Vector3 endP)>();

            if (isElectric)
            {
                // Zigzag 3D Lightning Bolts dropping from sky onto target + electric orbit spheres
                int boltCount = isUlt ? 5 : (skillIdx >= 2 ? 3 : 2);
                for (int b = 0; b < boltCount; b++)
                {
                    Vector3 offset = b == 0 ? Vector3.zero : new Vector3(UnityEngine.Random.Range(-0.9f, 0.9f), 0f, UnityEngine.Random.Range(-0.7f, 0.7f));
                    var bolt = CreateLightningBolt3D(fxRoot.transform, tgt + offset + Vector3.up * 4.2f, tgt + offset, hotCol, isUlt ? 0.16f : 0.10f, layer);
                    beams.Add(bolt);
                }
            }
            else if (isFire)
            {
                // Blazing 3D Fireball projectile + Flame Pillar Tornado at target
                var orb = CreateGlowSphere(fxRoot.transform, "FireOrb", orig + Vector3.up * 0.9f, hotCol, isUlt ? 0.85f : 0.50f, layer);
                fallingSpikes.Add((orb, orig + Vector3.up * 0.9f, tgt + Vector3.up * 0.7f));

                int pillarRings = isUlt ? 6 : 4;
                for (int r = 0; r < pillarRings; r++)
                {
                    float h = 0.25f + r * 0.42f;
                    var ring = CreateDisc(fxRoot.transform, "FlameVortex_" + r, tgt + Vector3.up * h, _ringTex, Color.Lerp(coreCol, hotCol, r / (float)pillarRings), (isUlt ? 1.9f : 1.3f) + r * 0.22f, layer);
                    animatedParts.Add(ring);
                }
            }
            else if (isIceWater)
            {
                // Rising 3D Crystal Ice Spikes / Hydro Surge Geyser around target
                int spikeCount = isUlt ? 8 : 5;
                for (int i = 0; i < spikeCount; i++)
                {
                    float ang = (i / (float)spikeCount) * Mathf.PI * 2f;
                    float rad = isUlt ? 1.15f : 0.75f;
                    Vector3 basePos = tgt + new Vector3(Mathf.Cos(ang) * rad, -0.6f, Mathf.Sin(ang) * rad);
                    Vector3 topPos = tgt + new Vector3(Mathf.Cos(ang) * rad * 0.75f, isUlt ? 1.25f : 0.85f, Mathf.Sin(ang) * rad * 0.75f);
                    var sp = CreateShard3D(fxRoot.transform, "IceSpike_" + i, basePos, coreCol, new Vector3(0.24f, isUlt ? 1.5f : 1.0f, 0.24f), layer);
                    sp.localRotation = Quaternion.Euler(Mathf.Sin(ang) * 18f, ang * Mathf.Rad2Deg, -Mathf.Cos(ang) * 18f);
                    fallingSpikes.Add((sp, basePos, topPos));
                }
            }
            else if (isDarkGhost)
            {
                // Void Rift 3D Black-Hole Sphere + Criss-Cross Crescent Slashes
                var rift = CreateGlowSphere(fxRoot.transform, "VoidCore", tgt + Vector3.up * 0.95f, new Color(0.12f, 0.02f, 0.22f, 0.95f), isUlt ? 1.25f : 0.75f, layer);
                animatedParts.Add(rift);

                for (int s = 0; s < (isUlt ? 4 : 2); s++)
                {
                    var slash = CreateBeamCylinder(fxRoot.transform, "DarkSlash_" + s, tgt + Vector3.up * 0.95f, coreCol, isUlt ? 0.22f : 0.14f, isUlt ? 3.2f : 2.1f, layer);
                    slash.localRotation = Quaternion.Euler(35f + s * 42f, s * 60f, 55f);
                    beams.Add(slash);
                }
            }
            else if (isSteelFairy)
            {
                // 3D Radiant Sword / Starlight Rain plunging from above into target
                int blades = isUlt ? 7 : 4;
                for (int i = 0; i < blades; i++)
                {
                    float ang = (i / (float)blades) * Mathf.PI * 2f;
                    float rad = (i == 0) ? 0f : (isUlt ? 1.05f : 0.65f);
                    Vector3 endP = tgt + new Vector3(Mathf.Cos(ang) * rad, 0.75f, Mathf.Sin(ang) * rad);
                    Vector3 startP = endP + new Vector3(-fwd.x * 1.4f, 3.6f, -fwd.z * 1.4f);
                    var blade = CreateShard3D(fxRoot.transform, "Blade3D_" + i, startP, hotCol, new Vector3(0.16f, isUlt ? 1.85f : 1.25f, 0.16f), layer);
                    blade.LookAt(parent.TransformPoint(endP));
                    blade.Rotate(90f, 0f, 0f, Space.Self);
                    fallingSpikes.Add((blade, startP, endP));
                }
            }
            else
            {
                // Dragon / Light / Psychic / Grass / Cosmic: Hyper Energy Beam 3D + Orbiting Galaxy Rings
                Vector3 mid = (orig + tgt) * 0.5f + Vector3.up * 0.95f;
                var beam = CreateBeamCylinder(fxRoot.transform, "HyperBeam", mid, hotCol, isUlt ? 0.52f : 0.28f, Mathf.Max(1.6f, dist * 0.95f), layer);
                beam.localRotation = Quaternion.LookRotation(fwd) * Quaternion.Euler(90f, 0f, 0f);
                beams.Add(beam);

                var outerBeam = CreateBeamCylinder(fxRoot.transform, "HyperBeamAura", mid, coreCol, isUlt ? 0.88f : 0.48f, Mathf.Max(1.6f, dist * 0.95f), layer);
                outerBeam.localRotation = beam.localRotation;
                beams.Add(outerBeam);
            }

            // 3. Impact Shockwave Dome + Ground Shockwave Ring + Flying Sparks at Target
            var impactRing = CreateDisc(fxRoot.transform, "ImpactRing", tgt + Vector3.up * 0.14f, _ringTex, hotCol, 0.3f, layer);
            var impactDome = CreateGlowSphere(fxRoot.transform, "ImpactDome", tgt + Vector3.up * 0.85f, coreCol, 0.2f, layer);

            int sparkCount = isUlt ? 14 : 8;
            var sparks = new List<(Transform tf, Vector3 vel)>();
            for (int i = 0; i < sparkCount; i++)
            {
                var sp = CreateGlowSphere(fxRoot.transform, "Spark_" + i, tgt + Vector3.up * 0.75f, i % 2 == 0 ? hotCol : coreCol, isUlt ? 0.20f : 0.13f, layer);
                Vector3 vel = UnityEngine.Random.onUnitSphere;
                vel.y = Mathf.Abs(vel.y) + 0.35f;
                sparks.Add((sp, vel * UnityEngine.Random.Range(2.2f, isUlt ? 5.2f : 3.6f)));
            }

            float elapsed = 0f;
            while (elapsed < dur)
            {
                if (fxRoot == null) yield break;
                elapsed += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(elapsed / dur);
                float easeOut = 1f - Mathf.Pow(1f - u, 3f);
                float fade = u < 0.70f ? 1f : (1f - (u - 0.70f) / 0.30f);

                if (castRing != null)
                {
                    castRing.Rotate(0f, 320f * Time.unscaledDeltaTime, 0f, Space.Self);
                    float cs = Mathf.Lerp(0.6f, isUlt ? 2.5f : 1.7f, easeOut);
                    castRing.localScale = new Vector3(cs, 1f, cs);
                }

                for (int i = 0; i < animatedParts.Count; i++)
                {
                    if (animatedParts[i] == null) continue;
                    animatedParts[i].Rotate(0f, (i % 2 == 0 ? 420f : -360f) * Time.unscaledDeltaTime, 0f, Space.Self);
                    float pulse = 1f + 0.25f * Mathf.Sin(u * Mathf.PI * 3f + i);
                    animatedParts[i].localScale = Vector3.one * (pulse * Mathf.Max(0.05f, fade));
                }

                for (int i = 0; i < beams.Count; i++)
                {
                    if (beams[i] == null) continue;
                    float widthCurve = Mathf.Sin(Mathf.Clamp01(u * 1.15f) * Mathf.PI);
                    Vector3 sc = beams[i].localScale;
                    float wMul = Mathf.Max(0.02f, widthCurve);
                    beams[i].localScale = new Vector3(sc.x > 0f ? sc.x : 0.3f, sc.y, sc.z > 0f ? sc.z : 0.3f);
                    beams[i].Rotate(0f, 240f * Time.unscaledDeltaTime, 0f, Space.Self);
                    var r = beams[i].GetComponent<Renderer>();
                    if (r != null && r.material != null && r.material.HasProperty("_BaseColor"))
                    {
                        Color mc = r.material.GetColor("_BaseColor");
                        mc.a = Mathf.Clamp01(wMul * 1.25f);
                        r.material.SetColor("_BaseColor", mc);
                    }
                }

                float travelU = Mathf.Clamp01(u * 2.1f);
                for (int i = 0; i < fallingSpikes.Count; i++)
                {
                    var item = fallingSpikes[i];
                    if (item.tf == null) continue;
                    item.tf.localPosition = Vector3.Lerp(item.startP, item.endP, travelU);
                    if (u > 0.75f)
                        item.tf.localScale *= Mathf.Max(0.85f, 1f - Time.unscaledDeltaTime * 4f);
                }

                if (impactRing != null)
                {
                    float rs = Mathf.Lerp(0.35f, isUlt ? 3.8f : 2.3f, easeOut);
                    impactRing.localScale = new Vector3(rs, 1f, rs);
                    impactRing.Rotate(0f, -260f * Time.unscaledDeltaTime, 0f, Space.Self);
                }

                if (impactDome != null)
                {
                    float ds = Mathf.Sin(u * Mathf.PI) * (isUlt ? 2.4f : 1.45f);
                    impactDome.localScale = Vector3.one * Mathf.Max(0.02f, ds);
                }

                for (int i = 0; i < sparks.Count; i++)
                {
                    var s = sparks[i];
                    if (s.tf == null) continue;
                    s.tf.localPosition += s.vel * Time.unscaledDeltaTime;
                    s.tf.localScale = Vector3.one * Mathf.Max(0.01f, (isUlt ? 0.22f : 0.14f) * fade);
                }

                yield return null;
            }

            if (fxRoot != null) Destroy(fxRoot);
        }

        private static Transform CreateLightningBolt3D(Transform parent, Vector3 top, Vector3 bot, Color col, float width, int layer)
        {
            var holder = new GameObject("LightningBolt3D").transform;
            holder.SetParent(parent, false);
            holder.gameObject.layer = layer;
            int segs = 5;
            Vector3 prev = top;
            for (int i = 1; i <= segs; i++)
            {
                float t = i / (float)segs;
                Vector3 next = Vector3.Lerp(top, bot, t);
                if (i < segs)
                    next += new Vector3(UnityEngine.Random.Range(-0.45f, 0.45f), 0f, UnityEngine.Random.Range(-0.45f, 0.45f));
                Vector3 mid = (prev + next) * 0.5f;
                float len = (next - prev).magnitude;
                var seg = CreateBeamCylinder(holder, "BoltSeg_" + i, mid, col, width, len * 1.08f, layer);
                seg.localRotation = Quaternion.LookRotation((next - prev).normalized) * Quaternion.Euler(90f, 0f, 0f);
                prev = next;
            }
            return holder;
        }

        private static Transform CreateBeamCylinder(Transform parent, string name, Vector3 pos, Color col, float radius, float length, int layer)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            var c = go.GetComponent<Collider>(); if (c != null) Destroy(c);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = new Vector3(radius, length * 0.5f, radius);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MakeVfxMat(_beamTex, col, true);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        private static Transform CreateGlowSphere(Transform parent, string name, Vector3 pos, Color col, float scale, int layer)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            var c = go.GetComponent<Collider>(); if (c != null) Destroy(c);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = Vector3.one * scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MakeVfxMat(_softGlowTex, col, true);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        private static Transform CreateShard3D(Transform parent, string name, Vector3 pos, Color col, Vector3 scale, int layer)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            var c = go.GetComponent<Collider>(); if (c != null) Destroy(c);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MakeVfxMat(_beamTex, col, true);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        private static Transform CreateDisc(Transform parent, string name, Vector3 pos, Texture2D tex, Color col, float size, int layer)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = name;
            var c = go.GetComponent<Collider>(); if (c != null) Destroy(c);
            go.layer = layer;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            go.transform.localScale = new Vector3(size, size, 1f);
            var mr = go.GetComponent<MeshRenderer>();
            mr.sharedMaterial = MakeVfxMat(tex, col, true);
            mr.shadowCastingMode = ShadowCastingMode.Off;
            return go.transform;
        }

        private static Material MakeVfxMat(Texture2D tex, Color col, bool additive)
        {
            EnsureAssets();
            var mat = new Material(_vfxShader);
            if (tex != null)
            {
                if (mat.HasProperty("_MainTex")) mat.SetTexture("_MainTex", tex);
                if (mat.HasProperty("_BaseMap")) mat.SetTexture("_BaseMap", tex);
            }
            Color vivid = new Color(
                Mathf.Clamp01(col.r * 1.18f),
                Mathf.Clamp01(col.g * 1.18f),
                Mathf.Clamp01(col.b * 1.18f),
                Mathf.Clamp01(col.a <= 0.01f ? 0.92f : col.a));
            if (mat.HasProperty("_TintColor")) mat.SetColor("_TintColor", vivid);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", vivid);
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", vivid);
            if (mat.HasProperty("_Intensity")) mat.SetFloat("_Intensity", 1.85f);
            if (mat.HasProperty("_IsAdditive")) mat.SetFloat("_IsAdditive", additive ? 1f : 0f);
            if (mat.HasProperty("_SrcBlend")) mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            if (mat.HasProperty("_DstBlend")) mat.SetFloat("_DstBlend", additive ? (float)BlendMode.One : (float)BlendMode.OneMinusSrcAlpha);
            if (mat.HasProperty("_ZWrite")) mat.SetFloat("_ZWrite", 0f);
            if (mat.HasProperty("_Cull")) mat.SetFloat("_Cull", 0f);
            mat.renderQueue = (int)RenderQueue.Transparent + 35;
            return mat;
        }

        private static Color ResolveElementColor(string el, Color fallback)
        {
            if (el.Contains("fire") || el.Contains("lửa")) return new Color(1f, 0.44f, 0.10f, 0.96f);
            if (el.Contains("electric") || el.Contains("điện")) return new Color(1f, 0.92f, 0.18f, 0.96f);
            if (el.Contains("water") || el.Contains("nước")) return new Color(0.18f, 0.78f, 1f, 0.96f);
            if (el.Contains("ice") || el.Contains("băng")) return new Color(0.55f, 0.96f, 1f, 0.96f);
            if (el.Contains("grass") || el.Contains("cỏ")) return new Color(0.26f, 0.94f, 0.42f, 0.96f);
            if (el.Contains("ghost") || el.Contains("dark") || el.Contains("ma")) return new Color(0.78f, 0.28f, 1f, 0.96f);
            if (el.Contains("fairy") || el.Contains("tiên")) return new Color(1f, 0.48f, 0.88f, 0.96f);
            if (el.Contains("dragon") || el.Contains("rồng")) return new Color(0.36f, 0.62f, 1f, 0.96f);
            if (el.Contains("light") || el.Contains("psychic")) return new Color(1f, 0.92f, 0.42f, 0.96f);
            if (el.Contains("steel") || el.Contains("thép")) return new Color(0.78f, 0.92f, 1f, 0.96f);
            return new Color(fallback.r, fallback.g, fallback.b, 0.96f);
        }

        private static void EnsureAssets()
        {
            if (_vfxShader == null || !_vfxShader.isSupported)
            {
                // Guaranteed Built-in RP Android additive particle shaders first!
                _vfxShader = Shader.Find("Mobile/Particles/Additive")
                          ?? Shader.Find("Legacy Shaders/Particles/Additive")
                          ?? Shader.Find("Particles/Additive")
                          ?? Resources.Load<Shader>("Shaders/PokeBuiltinVFX")
                          ?? Shader.Find("PokeMaster/PokeBuiltinVFX")
                          ?? Shader.Find("Sprites/Default");
            }
            if (_softGlowTex == null) _softGlowTex = BuildRadialTex(64, false);
            if (_ringTex == null) _ringTex = BuildRadialTex(96, true);
            if (_beamTex == null) _beamTex = BuildBeamTex(64, 64);
        }

        private static Texture2D BuildRadialTex(int sz, bool ring)
        {
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[sz * sz];
            float c = (sz - 1) * 0.5f;
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dx = (x - c) / c, dy = (y - c) / c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float rays = 0.78f + 0.22f * Mathf.Abs(Mathf.Sin(ang * 4f));
                    float a = ring
                        ? Mathf.Clamp01((Mathf.Exp(-Mathf.Pow((r - 0.84f) * 14f, 2f)) + Mathf.Exp(-Mathf.Pow((r - 0.56f) * 16f, 2f)) * 0.70f) * (r <= 1f ? 1f : 0f))
                        : Mathf.Clamp01(Mathf.Pow(Mathf.Max(0f, 1f - r), 1.65f) * rays);
                    px[y * sz + x] = new Color(1f, 1f, 1f, a);
                }
            }
            tex.SetPixels(px); tex.Apply();
            return tex;
        }

        private static Texture2D BuildBeamTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                float ny = (y / (float)(h - 1)) * 2f - 1f;
                float edge = Mathf.Clamp01(1f - ny * ny);
                for (int x = 0; x < w; x++)
                {
                    float u = x / (float)w;
                    float streak = 0.72f + 0.28f * Mathf.Sin(u * Mathf.PI * 8f);
                    px[y * w + x] = new Color(1f, 1f, 1f, edge * streak);
                }
            }
            tex.SetPixels(px); tex.Apply();
            return tex;
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            if (go == null) return;
            go.layer = layer;
            for (int i = 0; i < go.transform.childCount; i++)
                SetLayerRecursive(go.transform.GetChild(i).gameObject, layer);
        }
    }
}
