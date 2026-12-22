using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MubiPokemonEditor
{
    /// <summary>
    /// Automatically re-skins ALL NRO map ground tileset strips (t_*.png across x1/x2/x3/x4)
    /// using authentic Pokémon terrain textures from Assets/Resources/Pokedex/Terrain/.
    /// Preserves exact tile dimensions and pixel alpha masks so map collision stays 100% intact.
    /// </summary>
    public static class MubiReplaceAllGroundTilesets
    {
        private static readonly string[] BiomeFiles = {
            "poke_ground_meadow.png",
            "poke_ground_forest.png",
            "poke_ground_stone.png",
            "poke_ground_ice.png",
            "poke_ground_volcano.png",
            "poke_ground_cosmic.png",
        };

        [MenuItem("MUBI Pokemon/Replace All Map Ground Tilesets")]
        public static void ReplaceAllGrounds()
        {
            string terrainDir = Path.Combine(Application.dataPath, "Resources/Pokedex/Terrain");
            if (!Directory.Exists(terrainDir))
            {
                Debug.LogError("[MUBI Terrain] Missing folder: " + terrainDir);
                return;
            }

            Texture2D[] biomes = new Texture2D[BiomeFiles.Length];
            for (int i = 0; i < BiomeFiles.Length; i++)
            {
                string p = Path.Combine(terrainDir, BiomeFiles[i]);
                if (!File.Exists(p)) continue;
                var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                tex.LoadImage(File.ReadAllBytes(p));
                biomes[i] = tex;
            }

            string resDir = Path.Combine(Application.dataPath, "Resources");
            if (!Directory.Exists(resDir)) return;

            string[] candidates = Directory.GetFiles(resDir, "t_*.png", SearchOption.AllDirectories);
            int replaced = 0;

            foreach (string file in candidates)
            {
                string name = Path.GetFileNameWithoutExtension(file);
                if (!name.StartsWith("t_")) continue;
                if (!int.TryParse(name.Substring(2), out int tileSetId)) continue;

                Texture2D src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                src.LoadImage(File.ReadAllBytes(file));
                // NRO ground tilesets are vertical strips where height >= width * 4
                if (src.height < src.width * 4) continue;

                int biomeIdx = System.Math.Abs(tileSetId) % biomes.Length;
                Texture2D bio = biomes[biomeIdx] ?? biomes[0];
                if (bio == null) continue;

                int tileSize = src.width;
                Color32[] srcPx = src.GetPixels32();
                Color32[] bioPx = bio.GetPixels32();
                int bw = bio.width, bh = bio.height;

                for (int y = 0; y < src.height; y++)
                {
                    int localY = y % tileSize;
                    int by = Mathf.Clamp((localY * bh) / tileSize, 0, bh - 1);
                    for (int x = 0; x < src.width; x++)
                    {
                        int idx = y * src.width + x;
                        byte a = srcPx[idx].a;
                        if (a < 18) continue; // Keep transparent pixels untouched!

                        int bx = Mathf.Clamp((x * bw) / tileSize, 0, bw - 1);
                        Color32 bc = bioPx[by * bw + bx];
                        // Subtle luminance modulation from original tile keeps bevel/depth crisp
                        float lum = (0.299f * srcPx[idx].r + 0.587f * srcPx[idx].g + 0.114f * srcPx[idx].b) / 255f;
                        float shade = Mathf.Lerp(0.76f, 1.12f, lum);
                        srcPx[idx] = new Color32(
                            (byte)Mathf.Clamp(bc.r * shade, 0, 255),
                            (byte)Mathf.Clamp(bc.g * shade, 0, 255),
                            (byte)Mathf.Clamp(bc.b * shade, 0, 255),
                            a
                        );
                    }
                }

                src.SetPixels32(srcPx);
                src.Apply();
                File.WriteAllBytes(file, src.EncodeToPNG());
                replaced++;
            }

            AssetDatabase.Refresh();
            Debug.Log($"[MUBI Terrain] Successfully re-skinned {replaced} NRO ground tileset files with Pokémon terrain!");
        }
    }
}
