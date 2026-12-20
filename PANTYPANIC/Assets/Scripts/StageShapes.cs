using UnityEngine;

namespace PantyPanic
{
    // 한 번 생성해서 공유하는 효과 마스크와 에셋 누락 시의 대체 도형.
    internal static class StageShapes
    {
        public static Color32[] Player()
        {
            var pixels = new Color32[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float dx = Mathf.Abs(x - 31.5f);
                float dy = y - 31.5f;
                float edge = dx + Mathf.Abs(dy) * 0.86f;
                if (edge > 27) continue;
                Color32 color = new Color32(65, 255, 225, 255);
                if (edge < 21) color = new Color32(11, 54, 85, 255);
                if (edge > 24 || (dx < 2 && dy > 18)) color = new Color32(220, 255, 255, 255);
                if (dx < 12 && dy > 4 && dy < 11) color = new Color32(129, 254, 241, 255);
                if (dx < 4 && dy > -14 && dy < -7) color = new Color32(54, 201, 217, 255);
                pixels[y * 64 + x] = color;
            }
            return pixels;
        }

        public static Color32[] Disc(bool hitbox)
        {
            var pixels = new Color32[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float radius = Mathf.Sqrt((x - 31.5f) * (x - 31.5f) + (y - 31.5f) * (y - 31.5f));
                if (radius > 32) continue;
                Color32 color = new Color32(255, 255, 255, 255);
                if (hitbox && radius > 25) color = new Color32(22, 8, 44, 255);
                if (hitbox && radius < 18) color = new Color32(255, 16, 68, 255);
                if (!hitbox && radius > 15 && radius < 23) color = new Color32(149, 126, 166, 255);
                color.a = (byte)(255 * Mathf.Clamp01(32 - radius));
                pixels[y * 64 + x] = color;
            }
            return pixels;
        }

        // 축소된 알파에서 희미한 잡점을 제외한 폭과 실제 불투명도 가중 중심을 구한다.
        public static bool Silhouette(Color32[] pixels, int width, int height, out Vector2 center, out float span)
        {
            int left = width, right = -1;
            double mass = 0, cx = 0, cy = 0;
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int a = pixels[y * width + x].a;
                if (a < 64) continue;
                left = Mathf.Min(x, left);
                right = Mathf.Max(x, right);
                mass += a;
                cx += (x + 0.5) * a;
                cy += (y + 0.5) * a;
            }
            center = mass > 0 ? new Vector2((float)(cx / mass / width), (float)(cy / mass / height)) : Vector2.zero;
            span = (right - left + 1f) / width;
            return mass > 0;
        }

        // 두 방향으로 훑어 윤곽까지의 거리를 근사한다. 1080p 기준 약 1px의 테두리와 짧은 후광이다.
        public static Color32[] ShotRim(Color32[] pixels, int width, int height, int pad, Color edge, Color halo)
        {
            int w = width + 2 * pad, h = height + 2 * pad;
            var distance = new float[w * h];
            System.Array.Fill(distance, (float)pad);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                if (pixels[y * width + x].a >= 96) distance[(y + pad) * w + x + pad] = 0;

            void Pass(int start, int end, int step)
            {
                for (int i = start; i != end; i += step)
                {
                    int row = i - step * w;
                    float side = Mathf.Min(distance[row], distance[i - step]) + 1;
                    float corner = Mathf.Min(distance[row - 1], distance[row + 1]) + 1.4142f;
                    distance[i] = Mathf.Min(distance[i], Mathf.Min(side, corner));
                }
            }
            Pass(w + 1, w * (h - 1) - 1, 1);
            Pass(w * (h - 1) - 2, w, -1);
            var result = new Color32[w * h];
            for (int i = 0; i < result.Length; i++)
            {
                float d = distance[i];
                float outer = Mathf.Clamp01(1 - d / pad);
                float line = Mathf.Clamp01((6 - d) / 2);
                var tint = Color.Lerp(halo, edge, line);
                tint.a = Mathf.Lerp(halo.a * outer * outer, edge.a, line);
                result[i] = tint;
            }
            return result;
        }

        // 흰색 알파 마스크 하나를 조명, 접지 그림자, 잔광이 서로 다른 색으로 공유한다.
        public static Color32[] SoftSpot()
        {
            var pixels = new Color32[64 * 64];
            for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 32f;
                float fade = Mathf.Clamp01(1 - r * r);
                pixels[y * 64 + x] = new Color32(255, 255, 255, (byte)(255 * fade * fade * fade));
            }
            return pixels;
        }

        public static Color32[] Ring()
        {
            var pixels = new Color32[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float dx = x - 63.5f, dy = y - 63.5f;
                float distance = Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - 59f);
                byte alpha = (byte)(255 * Mathf.Clamp01(3.6f - distance));
                pixels[128 * y + x] = new Color32(255, 255, 255, alpha);
            }
            return pixels;
        }

        public static Color32[] Beam()
        {
            var pixels = new Color32[128 * 128];
            for (int y = 0; y < 128; y++)
            for (int x = 0; x < 128; x++)
            {
                float t = 1 - y / 127f;
                float radius = Mathf.Abs(x - 63.5f) / (4 + 59 * t);
                float edge = 1 - Mathf.SmoothStep(0, 1, radius);
                float fade = Mathf.Clamp01((1 - t) * 5) * (1 - 0.55f * t);
                pixels[128 * y + x] = new Color32(255, 255, 255, (byte)(255 * edge * fade));
            }
            return pixels;
        }
    }
}
