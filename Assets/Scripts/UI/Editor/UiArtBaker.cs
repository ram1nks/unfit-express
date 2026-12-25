// Written with Claude; edited by Ahmet: generates UI art and the city map
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>Makes the art that is not in the handoff: map pin, map arrow, dashed rule and the flat city map.</summary>
    internal static class UiArtBaker
    {
        private const string MapTexturePath = "Assets/UI/Map/CityMap.png";
        private const string MapAssetPath = "Assets/UI/Map/CityMap.asset";
        private const int MapPixels = 1024;
        private const float MapMetres = 230f;
        private const float RoadCell = 9f;

        private static readonly string[] BuildingFolders = { "/Prefabs/Houses/", "/Prefabs/Houses with environment/", "/Prefabs/Lunapark/", "/Prefabs/House " };

        public static void BakeSprites()
        {
            BakeShape("map_disc", 128, 128, (x, y) => new Vector2(x - 64f, y - 64f).magnitude <= 62f ? Color.white : Color.clear);
            BakeShape("dash_tile", 24, 8, (x, y) => x < 15f ? Color.white : Color.clear);

            // The arrow from the handoff's map: ink with a white outline, pointing up.
            Vector2[] arrow = { new Vector2(64f, 112f), new Vector2(112f, 14f), new Vector2(64f, 40f), new Vector2(16f, 14f) };
            BakeShape("map_arrow", 128, 128, (x, y) =>
            {
                var point = new Vector2(x, y);
                if (Contains(arrow, point))
                {
                    return UiTheme.Ink;
                }

                return DistanceTo(arrow, point) < 9f ? Color.white : Color.clear;
            });
        }

        public static RoadMap BakeCityMap()
        {
            var cells = new List<Vector2>();
            var buildings = new List<Rect>();
            var depot = new List<Rect>();
            foreach (MeshRenderer renderer in Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))
            {
                GameObject root = PrefabUtility.GetNearestPrefabInstanceRoot(renderer.gameObject);
                if (root == null)
                {
                    continue;
                }

                if (root.name.StartsWith("Road_"))
                {
                    var cell = new Vector2(renderer.bounds.center.x, renderer.bounds.center.z);
                    if (!cells.Contains(cell))
                    {
                        cells.Add(cell);
                    }

                    continue;
                }

                string source = PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(root);
                if (root.name.StartsWith("Warehouse"))
                {
                    depot.Add(Footprint(renderer.bounds));
                }
                else if (System.Array.Exists(BuildingFolders, source.Contains))
                {
                    buildings.Add(Footprint(renderer.bounds));
                }
            }

            var pixels = new Color32[MapPixels * MapPixels];
            System.Array.Fill(pixels, (Color32)UiTheme.MapGround);
            foreach (Vector2 cell in cells)
            {
                Paint(pixels, new Rect(cell - Vector2.one * RoadCell * 0.5f, Vector2.one * RoadCell), UiTheme.MapRoad);
            }

            buildings.ForEach(rect => Paint(pixels, rect, UiTheme.MapBuilding));
            depot.ForEach(rect => Paint(pixels, rect, UiTheme.Ink));

            Directory.CreateDirectory(Path.GetDirectoryName(MapTexturePath));
            var texture = new Texture2D(MapPixels, MapPixels, TextureFormat.RGBA32, false);
            texture.SetPixels32(pixels);
            WritePng(texture, MapTexturePath);
            var importer = (TextureImporter)AssetImporter.GetAtPath(MapTexturePath);
            importer.mipmapEnabled = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();

            var map = AssetDatabase.LoadAssetAtPath<RoadMap>(MapAssetPath);
            if (map == null)
            {
                map = ScriptableObject.CreateInstance<RoadMap>();
                AssetDatabase.CreateAsset(map, MapAssetPath);
            }

            map.Set(AssetDatabase.LoadAssetAtPath<Texture2D>(MapTexturePath), Vector2.zero, MapMetres, RoadCell, cells.ToArray());
            EditorUtility.SetDirty(map);
            AssetDatabase.SaveAssets();
            Debug.Log($"City map baked: {cells.Count} road tiles, {buildings.Count} building parts, {depot.Count} depot parts.");
            return map;
        }

        private static Rect Footprint(Bounds bounds)
        {
            return Rect.MinMaxRect(bounds.min.x, bounds.min.z, bounds.max.x, bounds.max.z);
        }

        private static void Paint(Color32[] pixels, Rect metres, Color color)
        {
            float perMetre = MapPixels / MapMetres;
            int x0 = Mathf.Clamp(Mathf.RoundToInt((metres.xMin + MapMetres * 0.5f) * perMetre), 0, MapPixels);
            int x1 = Mathf.Clamp(Mathf.RoundToInt((metres.xMax + MapMetres * 0.5f) * perMetre), 0, MapPixels);
            int y0 = Mathf.Clamp(Mathf.RoundToInt((metres.yMin + MapMetres * 0.5f) * perMetre), 0, MapPixels);
            int y1 = Mathf.Clamp(Mathf.RoundToInt((metres.yMax + MapMetres * 0.5f) * perMetre), 0, MapPixels);
            Color32 paint = color;
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    pixels[y * MapPixels + x] = paint;
                }
            }
        }

        private static void BakeShape(string name, int width, int height, System.Func<float, float, Color> shade)
        {
            const int samples = 4;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    Vector4 sum = Vector4.zero;
                    for (int s = 0; s < samples * samples; s++)
                    {
                        Color c = shade(x + (s % samples + 0.5f) / samples, y + (s / samples + 0.5f) / samples);
                        sum += new Vector4(c.r * c.a, c.g * c.a, c.b * c.a, c.a);
                    }

                    float alpha = sum.w / (samples * samples);
                    texture.SetPixel(x, y, sum.w > 0f ? new Color(sum.x / sum.w, sum.y / sum.w, sum.z / sum.w, alpha) : new Color(1f, 1f, 1f, 0f));
                }
            }

            WritePng(texture, $"Assets/UI/Sprites/{name}.png");
        }

        private static void WritePng(Texture2D texture, string path)
        {
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path);
        }

        private static bool Contains(Vector2[] shape, Vector2 point)
        {
            bool inside = false;
            for (int i = 0, j = shape.Length - 1; i < shape.Length; j = i++)
            {
                if (shape[i].y > point.y != shape[j].y > point.y
                    && point.x < (shape[j].x - shape[i].x) * (point.y - shape[i].y) / (shape[j].y - shape[i].y) + shape[i].x)
                {
                    inside = !inside;
                }
            }

            return inside;
        }

        private static float DistanceTo(Vector2[] shape, Vector2 point)
        {
            float best = float.MaxValue;
            for (int i = 0, j = shape.Length - 1; i < shape.Length; j = i++)
            {
                Vector2 edge = shape[i] - shape[j];
                float t = Mathf.Clamp01(Vector2.Dot(point - shape[j], edge) / edge.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(point, shape[j] + edge * t));
            }

            return best;
        }
    }
}
