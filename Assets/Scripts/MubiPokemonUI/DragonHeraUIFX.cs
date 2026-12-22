using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MubiPokemonUI
{
    using Image = UnityEngine.UI.Image;
    using Sprite = UnityEngine.Sprite;
    /// <summary>
    /// Lightweight 60fps UI VFX animation helper for MUBI Dragon Hera windows:
    /// - Elastic window pop-in / close fade
    /// - Tactile card tap punch
    /// - Breathing glow shimmer pulse on Tiến hóa / CTA buttons
    /// - Radial evolution flash burst when evolving or crafting
    /// </summary>
    public class DragonHeraUIFX : MonoBehaviour
    {
        public void PlayPopIn(RectTransform target, CanvasGroup cg = null, float duration = 0.22f)
        {
            if (target == null) return;
            StopCoroutine("CoPopIn");
            StartCoroutine(CoPopIn(target, cg, duration));
        }

        private IEnumerator CoPopIn(RectTransform rt, CanvasGroup cg, float dur)
        {
            float t = 0f;
            rt.localScale = Vector3.one * 0.84f;
            if (cg != null) cg.alpha = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / dur);
                // Ease-out back overshoot
                float s = 1f + 2.2f * Mathf.Pow(u - 1f, 3f) + 1.2f * Mathf.Pow(u - 1f, 2f);
                rt.localScale = Vector3.one * Mathf.LerpUnclamped(0.84f, 1f, s);
                if (cg != null) cg.alpha = Mathf.SmoothStep(0f, 1f, u * 1.4f);
                yield return null;
            }
            rt.localScale = Vector3.one;
            if (cg != null) cg.alpha = 1f;
        }

        public void PlayTapPunch(RectTransform target)
        {
            if (target == null) return;
            StartCoroutine(CoPunch(target, 0.14f));
        }

        private IEnumerator CoPunch(RectTransform rt, float dur)
        {
            float t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float u = t / dur;
                float scale = 1f + Mathf.Sin(u * Mathf.PI) * 0.08f;
                rt.localScale = Vector3.one * scale;
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        public void StartButtonPulse(RectTransform target, float amp = 0.035f, float speed = 3.2f)
        {
            if (target != null) StartCoroutine(CoPulse(target, amp, speed));
        }

        private IEnumerator CoPulse(RectTransform rt, float amp, float speed)
        {
            while (rt != null && rt.gameObject.activeInHierarchy)
            {
                float s = 1f + Mathf.Sin(Time.unscaledTime * speed) * amp;
                rt.localScale = Vector3.one * s;
                yield return null;
            }
        }

        public void PlayEvolutionFlash(Transform parent, Color glowColor)
        {
            if (parent == null) return;
            StartCoroutine(CoFlash(parent, glowColor));
        }

        private IEnumerator CoFlash(Transform parent, Color glow)
        {
            var go = new GameObject("VFX_EvoFlash", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(180f, 180f);
            var img = go.GetComponent<Image>();
            img.color = glow;
            img.raycastTarget = false;

            float t = 0f, dur = 0.45f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float u = Mathf.Clamp01(t / dur);
                rt.localScale = Vector3.one * Mathf.Lerp(0.4f, 3.2f, u);
                var c = glow; c.a = (1f - u) * 0.85f;
                img.color = c;
                yield return null;
            }
            Destroy(go);
        }
    }
}
