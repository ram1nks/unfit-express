// Written with Claude; edited by Ahmet: import rules for UI sprites
using UnityEditor;
using UnityEngine;

namespace UnfitExpress.UI.EditorTools
{
    /// <summary>Import rules for the art in Assets/UI/Sprites.</summary>
    public sealed class UiSpriteImporter : AssetPostprocessor
    {
        private const string Folder = "Assets/UI/Sprites/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = assetPath.EndsWith("_tile.png") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            importer.spriteBorder = assetPath.EndsWith("label_shadow_9slice.png") ? Vector4.one * 100f : Vector4.zero;

            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            importer.SetTextureSettings(settings);
        }
    }
}
