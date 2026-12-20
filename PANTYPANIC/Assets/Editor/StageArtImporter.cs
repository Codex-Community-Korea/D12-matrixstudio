using UnityEditor;
using UnityEngine;

namespace PantyPanic.Editor
{
    // 자동 슬라이스가 손가락이나 레이스 조각을 별도 스프라이트로 분리하지 않도록 한다.
    internal sealed class StageArtImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            string path = assetPath.StartsWith("Assets/Art/") ? assetPath.Substring("Assets/Art/".Length) :
                assetPath.StartsWith("Assets/") ? assetPath.Substring("Assets/".Length) : "";
            Vector2 pivot;
            switch (path)
            {
                case "UI/Title_Logo.png":
                case "Player/Player_Victory.png":
                case "Player/Player_Fail.png":
                case "Background/Stage_Background.png":
                case "Audience/Audience_Idle.png":
                case "Audience/Audience_Hype.png":
                    pivot = Vector2.one * 0.5f;
                    ((TextureImporter)assetImporter).maxTextureSize = 4096;
                    break;
                case "Player/Player_Idle.png":
                case "Player/Player_Call.png":
                    // 같은 935×1683 캔버스의 신발 중점과 몸통을 공통 기준으로 사용한다.
                    pivot = new Vector2(0.486f, 0.55f);
                    break;
                case "Bullets/Bullet_Gray.png":
                case "Bullets/Bullet_Red.png":
                case "Bullets/Bullet_Black.png":
                    pivot = new Vector2(0.5f, 0.35f);
                    break;
                case "Bullets/Bullet_Pink.png":
                    pivot = new Vector2(0.5f, 0.535f);
                    break;
                default:
                    return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = true;
            importer.filterMode = FilterMode.Trilinear;
            importer.wrapMode = TextureWrapMode.Clamp;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteGenerateFallbackPhysicsShape = false;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = pivot;
            importer.SetTextureSettings(settings);
        }
    }
}
