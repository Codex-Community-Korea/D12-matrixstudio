using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PantyPanic
{
    internal sealed partial class StageView
    {
        // 동일 이미지의 모든 탄은 중심을 보정한 스프라이트와 외곽선 한 장을 공유한다.
        readonly Dictionary<Sprite, (Sprite body, Sprite rim, float width)> shotImages = new();

        void PrepareShot(BulletArt style, Color edge, Color halo)
        {
            Sprite source = style.sprite;
            if (!source || shotImages.ContainsKey(source)) return;
            var rect = source.rect;
            const int w = 192, pad = 24;
            int h = Mathf.Max(1, Mathf.RoundToInt(w * rect.height / rect.width));
            Color32[] pixels = ReadShot(source, w, h);
            if (pixels == null || !StageShapes.Silhouette(pixels, w, h, out var center, out float span))
            {
                shotImages.Add(source, (source, null, source.bounds.size.x));
                return;
            }

            // 원본 텍스처와 비율을 유지한다. 투명 여백과 가는 끈은 질량 중심에 거의 기여하지 않는다.
            var body = Sprite.Create(source.texture, rect, center, source.pixelsPerUnit, 0, SpriteMeshType.FullRect);
            owned.Add(body);
            int tw = w + pad * 2, th = h + pad * 2;
            var texture = new Texture2D(tw, th, TextureFormat.RGBA32, true);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Trilinear;
            texture.SetPixels32(StageShapes.ShotRim(pixels, w, h, pad, edge, halo));
            texture.Apply(true, true);
            var pivot = new Vector2((center.x * w + pad) / tw, (center.y * h + pad) / th);
            var rim = Sprite.Create(texture, new Rect(0, 0, tw, th), pivot,
                w / body.bounds.size.x, 0, SpriteMeshType.FullRect);
            owned.Add(rim);
            owned.Add(texture);
            shotImages.Add(source, (body, rim, body.bounds.size.x * span));
        }

        // 임포트의 Read/Write를 켜지 않고 준비 시에만 축소한 알파를 읽는다.
        static Color32[] ReadShot(Sprite sprite, int width, int height)
        {
            if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return null;
            var previous = RenderTexture.active;
            var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            var copy = new Texture2D(width, height, TextureFormat.RGBA32, false);
            try
            {
                var source = sprite.texture;
                var rect = sprite.rect;
                Graphics.Blit(source, target, new Vector2(rect.width / source.width, rect.height / source.height),
                    new Vector2(rect.x / source.width, rect.y / source.height));
                RenderTexture.active = target;
                copy.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
                return copy.GetPixels32();
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
                Object.Destroy(copy);
            }
        }

        void ShowShot(int index, BulletArt style, double elapsed, double firedAt)
        {
            var body = bullets[index];
            var glow = glows[index];
            // Play 중 Inspector에서 스프라이트를 바꿔도 다음 초기화 전까지 새 원본을 표시한다.
            if (!shotImages.TryGetValue(style.sprite, out var image))
                image = (style.sprite, null, style.sprite.bounds.size.x);
            Fit(body, image.body, style.width / image.width);
            body.color = Color.white;
            body.transform.localRotation = Quaternion.Euler(0, 0, style.Angle(elapsed, firedAt));
            glow.enabled = image.rim;
            if (!image.rim) return;
            if (glow.sprite != image.rim) Bind(glow, image.rim);
            float strength = style == art.black ? effects.blackShotGlow :
                style == art.gray ? effects.grayShotShadow : 1;
            glow.color = new Color(1, 1, 1, strength * effects.shotRim);
        }
    }
}
