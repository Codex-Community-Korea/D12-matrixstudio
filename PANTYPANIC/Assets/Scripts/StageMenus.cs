using UnityEngine;

namespace PantyPanic
{
    // 공연 HUD와 같은 960×540 좌표. 장식은 게임의 탄 풀이나 난수를 사용하지 않는다.
    internal sealed partial class StageHud
    {
        static readonly Color HotPink = new Color(1, 0.008f, 0.235f);
        static readonly Color Silver = new Color(0.63f, 0.69f, 0.8f);
        static readonly Color Paper = new Color(0.005f, 0.005f, 0.008f);
        static readonly Color Rule = new Color(0.082f, 0.087f, 0.104f);
        static readonly Color Smoke = new Color(0, 0, 0, 0.72f);
        Texture2D vignette, print, shine;

        void CreatePrintTextures()
        {
            // 마스크는 한 번만 만든다. 인쇄 망점은 인물 뒤에만 남긴다.
            vignette = Mask(256, 144, (x, y) => Mathf.Clamp01(0.4f + x * x * 0.47f + y * y * 0.53f));
            print = Mask(432, 540, (x, y) =>
            {
                float dx = Mathf.Repeat(x * 216, 6) - 3;
                float dy = Mathf.Repeat(y * 270, 6) - 3;
                return Mathf.Clamp01(1.8f - dx * dx - dy * dy) * (0.35f + 0.55f * Mathf.Abs(x));
            });
            shine = Mask(64, 64, (x, y) => Mathf.Clamp01(1 - Mathf.Sqrt(Mathf.Abs(x)) - Mathf.Sqrt(Mathf.Abs(y))) * 1.8f);
        }

        static Texture2D Mask(int width, int height, System.Func<float, float, float> alpha)
        {
            var pixels = new Color32[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float opacity = alpha((2 * x + 1f) / width - 1, (2 * y + 1f) / height - 1);
                pixels[y * width + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(opacity)));
            }
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        public void Dispose()
        {
            Object.Destroy(vignette);
            Object.Destroy(print);
            Object.Destroy(shine);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (debugRing) Object.Destroy(debugRing);
#endif
        }

        void Image(Texture2D texture, float x, float y, float w, float h, Color tint)
        {
            GUI.color = tint;
            GUI.DrawTexture(Area(x, y, w, h), texture);
        }

        // 메뉴 파일은 단일 스프라이트다. 피벗 대신 원본 사각형의 중앙에 맞춘다.
        void Picture(Sprite sprite, float cx, float cy, float w, float h, Color tint)
        {
            if (!sprite) return;
            Vector2 size = sprite.rect.size;
            size *= Mathf.Min(w / size.x, h / size.y);
            Image(sprite.texture, cx - size.x / 2, cy - size.y / 2, size.x, size.y, tint);
        }

        void Glint(float x, float y, float size, Color color) =>
            Image(shine, x - size / 2, y - size / 2, size, size, color);

        void Aligned(float x, float y, float w, float h, string value, int size, Color color, bool right = false)
        {
            label.alignment = right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
            Text(x, y, w, h, value, size, color);
            label.alignment = TextAnchor.MiddleCenter;
        }

        void Key(float x, float y, int width, string key, string action, int space)
        {
            Box(x, y + 2, width, 21, new Color(0.22f, 0.23f, 0.27f));
            Box(x, y, width, 20, Silver);
            Box(x, y, width, 1, Color.white);
            Text(x, y, width, 20, key, 12, Color.black);
            Aligned(x + width + 9, y - 1, space, 22, action, 13, Color.white);
        }

        void Logo(float cx, float cy, float w, float h)
        {
            if (art.titleLogo)
            {
                Picture(art.titleLogo, cx + 2, cy + 6, w, h, Smoke);
                Picture(art.titleLogo, cx, cy, w, h, Color.white);
                return;
            }
            int size = Mathf.RoundToInt(Mathf.Min(w * 0.22f, h * 0.47f));
            for (int i = 0; i < 2; i++)
            {
                float top = cy + (i - 1.24f) * size * 0.82f;
                string word = i == 0 ? "PANTY" : "PANIC";
                Text(cx - w / 2 + 4, top + 6, w, size * 1.24f, word, size, Color.black, true);
                Text(cx - w / 2, top, w, size * 1.24f, word, size, i == 0 ? Silver : HotPink, true);
            }
        }

        void DrawTitle(float age, double introTime, string error, LocalRecords records)
        {
            float phase = Mathf.Repeat((float)settings.music.Beats(introTime), 1);
            float pulse = Mathf.Pow(1 - phase, 4);
            Image(vignette, 0, 0, 960, 540, Color.black);
            DrawFallingShots(age);

            Box(230, 32, 91, 1, Silver);
            Box(639, 32, 91, 1, Silver);
            Glint(321, 32, 23, Color.white);
            Glint(639, 32, 23, Color.white);
            Text(280, 18, 400, 27, "M A T R I X S T U D I O     P R E S E N T S", 12, Silver);

            float zoom = 1 + art.logoPulse * pulse;
            Logo(480, 191, 575 * zoom, 286 * zoom);

            Box(318, 343, 324, 31, Smoke);
            Aligned(332, 343, 102, 31, "BEST SCORE", 13, Silver);
            Aligned(433, 343, 153, 31, records.BestScore.ToString("N0"), 19, Color.white, true);
            Box(598, 348, 1, 21, Rule);
            Text(601, 343, 40, 31, records.BestGrade, 21, RecordColor(records), true);

            float blink = 0.5f + 0.5f * Mathf.Cos(age * 4.7f);
            Box(272, 386, 416, 46, Smoke);
            Box(272, 386, 416, 2, HotPink);
            Box(272, 430, 416, 2, HotPink);
            Glint(294, 409, 28 + 10 * pulse, HotPink);
            Glint(666, 409, 28 + 10 * pulse, HotPink);
            Color prompt = Color.Lerp(HotPink, Color.white, blink);
            prompt.a = 0.46f + blink * 0.54f;
            Text(294, 384, 372, 49, "PRESS SPACE TO START", 24, prompt, true);
            bool failed = !string.IsNullOrEmpty(error);
            Text(140, 439, 680, 24, failed ? error : "DUSTSUCKER     /     JENS KIILSTOFTE", 12,
                failed ? HotPink : Silver);
            Box(0, 480, 960, 60, Color.black);
            Box(0, 480, 960, 1, Rule);
            Key(44, 499, 78, "ARROWS", "MOVE", 66);
            Key(219, 499, 63, "SHIFT", "FOCUS", 72);
            Key(386, 499, 77, "Z  X  C", "CALL   L / C / R", 129);
            Key(611, 499, 46, "ESC", "PAUSE", 75);
            Key(762, 499, 34, "R", "MY RECORDS", 125);
        }

        static Color RecordColor(LocalRecords records) =>
            records.Plays == 0 ? Silver : GradeStyle(records.BestGrade).color;

        void DrawRecords(LocalRecords records, float age)
        {
            Image(vignette, 0, 0, 960, 540, Color.black);
            DrawFallingShots(age);
            Box(203, 44, 554, 452, Paper);
            Box(203, 44, 554, 4, HotPink);
            Aligned(235, 61, 270, 22, "P A N T Y    P A N I C", 12, HotPink);
            Aligned(513, 61, 211, 22, "MATRIXSTUDIO   /   LIVE", 12, Silver, true);
            Aligned(232, 81, 494, 60, "MY RECORDS", 44, Color.white);
            Box(235, 147, 490, 2, Silver);

            Color accent = RecordColor(records);
            Image(print, 235, 155, 111, 111, new Color(accent.r, accent.g, accent.b, 0.38f));
            Text(235, 155, 111, 111, records.BestGrade, 88, accent, true);
            Aligned(370, 165, 355, 24, "BEST SCORE", 15, Silver);
            Aligned(368, 185, 357, 72, records.BestScore.ToString("N0"),
                records.BestScore >= 10000000 ? 40 : 54, Color.white);
            Box(235, 273, 490, 2, HotPink);
            Row(279, "MOST GRAZES", records.MostGrazes);
            Row(327, "SHOWS PLAYED", records.Plays);
            Row(375, "SHOWS CLEARED", records.Clears);
            Key(360, 449, 82, "ESC  /  R", "BACK TO TITLE", 160);

            void Row(int y, string name, int count)
            {
                Aligned(237, y, 265, 46, name, 15, Silver);
                Aligned(485, y, 238, 46, count.ToString("N0"), 23, Color.white, true);
                Box(235, y + 46, 490, 1, Rule);
            }
        }

        void DrawFallingShots(float age)
        {
            Matrix4x4 saved = GUI.matrix;
            for (int i = 0; i < 10; i++)
            {
                int row = i / 2;
                bool right = i % 2 == 1;
                Sprite sprite = ((row + (right ? 2 : 0)) % 4) switch
                {
                    0 => art.pink.sprite, 1 => art.gray.sprite, 2 => art.red.sprite, _ => art.black.sprite
                };
                if (!sprite) continue;
                float t = Mathf.Repeat(age * (right ? 0.074f : 0.066f) + i * 0.10f + 0.12f, 1);
                float x = 66 + (row * 47 % 79) + Mathf.Sin(age * 0.84f + i) * 13;
                if (right) x = 960 - x;
                float y = -60 + t * 600;
                float w = 60 + i * 17 % 52;
                float angle = i * 53 + age * (right ? -17 : 20);
                GUIUtility.RotateAroundPivot(angle, Area(x, y, 0, 0).position);
                float opacity = Mathf.Clamp01(Mathf.Min(y + 12, 483 - y) / 63);
                Picture(sprite, x + 2, y + 5, w, w, new Color(0, 0, 0, 0.75f * opacity));
                Picture(sprite, x, y, w, w, new Color(1, 1, 1, 0.94f * opacity));
                GUI.matrix = saved;
            }
        }

        internal static (string name, Color color) GradeStyle(string grade) => grade switch
        {
            "S" => ("LEGENDARY", new Color(1, 0.62f, 0.055f)),
            "A" => ("ON FIRE", HotPink),
            "B" => ("SOLID SHOW", Silver),
            "C" => ("NOT BAD", Color.white),
            "D" => ("DEAD CROWD", new Color(0.35f, 0.35f, 0.37f)),
            _ => ("SHOW CANCELLED", new Color(1, 0.032f, 0.045f))
        };

        internal static int CountScore(int final, float progress)
        {
            if (progress >= 1 || final <= 0) return final;
            double left = 1 - Mathf.Clamp01(progress);
            return System.Math.Min(final - 1, (int)(final * (1 - left * left * left)));
        }

        void DrawReport(RoundSimulation round, float age, LocalRecords records)
        {
            var stats = round.Stats;
            var style = GradeStyle(stats.Grade);
            float progress = age / Mathf.Max(0.1f, art.countSeconds);
            float stampAge = age - art.countSeconds;
            int final = CountScore(stats.FinalScore, progress);
            Color accent = style.color;
            DrawCover(stats.Grade, stampAge, accent);

            // 표지와 성적표를 45:55로 나누고 판정과 무관한 UI 시간으로만 점수를 올린다.
            Box(432, 0, 528, 540, Paper);
            Box(432, 0, 3, 540, accent);
            Box(435, 0, 1, 540, Silver);
            Aligned(468, 18, 250, 20, "P A N T Y    P A N I C", 12, HotPink);
            Aligned(740, 18, 184, 20, round.HP > 0 ? "SHOW COMPLETE" : "GAME OVER", 12, accent, true);
            Text(462, 40, 467, 45, "PERFORMANCE REPORT", 34, Color.white, true);
            Box(468, 91, 456, 2, Silver);

            if (stampAge >= 0)
                Stamp(stats.Grade, stampAge, accent);
            else
                Text(463, 105, 148, 138, "?", 94, Rule, true);

            Aligned(642, 101, 134, 23, "FINAL SCORE", 14, Silver);
            Aligned(640, 120, 285, 59, final.ToString("N0"), final >= 10000000 ? 32 : 47, Color.white);
            Aligned(642, 218, 139, 27, "PREVIOUS BEST", 12, Silver);
            Aligned(777, 218, 145, 27, records.PreviousBest.ToString("N0"), 15, Color.white, true);
            if (stampAge >= 0)
            {
                Box(642, 181, 280, 33, accent);
                Text(642, 181, 280, 33, style.name, 20, Color.black, true);
                if (records.NewRecord)
                {
                    float flash = Mathf.Exp(-stampAge * 6);
                    Box(785, 102, 137, 22, Color.Lerp(HotPink, Color.white, flash));
                    Text(785, 102, 137, 22, "NEW RECORD!", 14, Color.black, true);
                    Glint(919, 103, 17 + flash * 46, Color.white);
                }
            }
            else
            {
                Box(642, 196, 280, 3, Rule);
                Box(642, 196, 280 * Mathf.Clamp01(progress), 3, accent);
            }
            Box(468, 249, 456, 2, Silver);

            Metric(0, "GRAZE", stats.Grazes.ToString("N0"));
            Metric(1, "AVG HYPE", stats.AverageHype.ToString("0.0"));
            Metric(2, "MAX HYPE TIME", $"{stats.Seconds(HypeTier.Max):0.0} s");
            Metric(3, "CALLS", stats.Calls.ToString());
            Metric(4, "REMAINING HP", $"{round.HP} / {settings.maxHP}");

            var peak = round.Timeline.PeakEntry;
            string entry = peak.HasValue ? TierNames[(int)peak.Value] : "NO ENTRY";
            Aligned(469, 446, 253, 24, "PEAK ENTRY    /    " + entry, 12, Silver);
            Aligned(702, 446, 221, 24, $"SHOW TIME    /    {stats.PlaySeconds:0.0} s", 12, Silver, true);
            Box(468, 478, 456, 1, Rule);
            Key(472, 497, 67, "SPACE", "RETRY", 90);
            Key(739, 497, 46, "ESC", "BACK TO TITLE", 133);
        }

        void Metric(int line, string name, string value)
        {
            float top = 252 + line * 38;
            Aligned(470, top, 280, 38, name, 15, Silver);
            Aligned(710, top, 209, 38, value, 21, Color.white, true);
            Box(468, top + 37, 456, 1, Rule);
        }

        void DrawCover(string grade, float stampAge, Color accent)
        {
            // 마이크와 얼굴을 중심으로 서로 다른 캔버스를 같은 표지에 맞춘다.
            Box(0, 0, 432, 540, new Color(0, 0, 0, 0.68f));
            Color ink = accent;
            ink.a = 0.33f;
            Image(print, 0, 0, 432, 540, ink);
            Box(0, 0, 432, 6, accent);
            Aligned(21, 12, 280, 24, "MATRIXSTUDIO    /    LIVE", 12, Color.white);
            Aligned(320, 12, 88, 24, "VOL. 01", 12, Color.white, true);
            Box(21, 40, 387, 1, Silver);
            if (grade == "S" && stampAge >= 0)
            {
                Firework(82, 152, stampAge, accent);
                Firework(342, 96, stampAge - 0.33f, accent);
                Firework(301, 275, stampAge - 0.78f, Color.white);
            }

            Sprite photo = art.Portrait(grade);
            bool idle = photo == art.idle;
            float height = idle ? 845 : grade == "F" ? 491 : 563;
            float y = idle ? 24 : grade == "F" ? 46 : 50;
            float x = grade == "F" ? 205 : 216;
            Picture(photo, x - 5, y + height / 2 + 5, height, height, Smoke);
            Picture(photo, x, y + height / 2, height, height, Color.white);
            Logo(213, 429, 318, 152);
            Box(0, 505, 432, 35, Color.black);
            Aligned(22, 509, 230, 23, "D U S T S U C K E R", 12, Silver);
            for (int i = 0; i < 44; i++)
                Box(278 + i * 3, 513, (i * 7 % 11) < 5 ? 1 : 2, 17, Color.white);
        }

        void Stamp(string grade, float age, Color accent)
        {
            float t = Mathf.Clamp01(age / 0.22f);
            float zoom = 1 + 0.65f * (1 - t) * (1 - t) - 0.075f * Mathf.Sin(t * Mathf.PI);
            var saved = GUI.matrix;
            Vector2 pivot = Area(542, 170, 0, 0).position;
            GUIUtility.RotateAroundPivot(-9 - (1 - t) * 9, pivot);
            GUIUtility.ScaleAroundPivot(new Vector2(zoom, zoom), pivot);
            Text(455, 89, 177, 174, grade, 149, Color.black, true);
            Text(453, 85, 177, 174, grade, 149, Color.white, true);
            Text(452, 87, 177, 174, grade, 149, accent, true);
            GUI.matrix = saved;
            float sparkle = Mathf.Clamp01(1 - Mathf.Abs(age - 0.25f) * 3);
            if (sparkle > 0) Glint(594, 125, 86 * sparkle, Color.white);
        }

        void Firework(float x, float y, float age, Color tint)
        {
            if (age < 0) return;
            float t = Mathf.Repeat(age, 2.35f);
            if (t > 1.15f) return;
            float radius = 94 * (1 - Mathf.Exp(-3 * t));
            if (t < 0.24f) Glint(x, y, 96 * (1 - t / 0.24f), Color.white);
            for (int i = 0; i < 30; i++)
            {
                float a = i * Mathf.PI / 15 + x;
                float reach = radius * (0.67f + (i * 7 % 13) / 31f);
                float px = x + Mathf.Cos(a) * reach;
                float py = y + Mathf.Sin(a) * reach + 45 * t * t;
                tint.a = Mathf.Clamp01((1.15f - t) * 1.5f);
                Box(px, py, 2, 2, tint);
                if (i % 3 == 0) Glint(px, py, 15, tint);
            }
        }
    }
}
