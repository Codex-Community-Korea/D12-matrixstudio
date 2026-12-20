#if UNITY_EDITOR || DEVELOPMENT_BUILD
using UnityEngine;

namespace PantyPanic
{
    internal sealed partial class StageView
    {
        public void UpdateDebug(bool toggle) => hud.UpdateDebug(toggle);
    }

    internal sealed partial class StageHud
    {
        bool debugVisible;
        Texture2D debugRing;
        int frames, fps, lastActive = -1;
        float sampleTime;
        string debugCounts;

        public void UpdateDebug(bool toggle)
        {
            if (toggle)
            {
                debugVisible = !debugVisible;
                sampleTime = 0;
                frames = fps = 0;
                lastActive = -1;
            }
            if (!debugVisible) return;
            frames++;
            sampleTime += Time.unscaledDeltaTime;
            if (sampleTime < 0.33f) return;
            fps = Mathf.RoundToInt(frames / sampleTime);
            lastActive = -1;
            sampleTime = 0;
            frames = 0;
        }

        void DrawDebug(RoundSimulation round, Vector2 shake)
        {
            if (!debugRing)
                debugRing = Mask(64, 64, (x, y) => 1.5f - 12 * Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.85f));
            var saved = GUI.matrix;
            Vector2 Pixel(Vector2 p)
            {
                Vector2 screen = StageSpace.Project(p) * StageSpace.Unit + shake;
                return Area(480 + screen.x, 270 - screen.y, 0, 0).position;
            }

            // 투영으로 기울어진 타원도 판정 원과 겹치도록 위·아래 지점과 두 높이의 가로 배율을 쓴다.
            void Circle(Vector2 p, float radius, Color color)
            {
                Vector2 top = p + Vector2.up * radius, bottom = p - Vector2.up * radius;
                Vector2 a = Pixel(top), b = Pixel(bottom);
                float widthTop = Pixel(top + Vector2.right * radius).x - a.x;
                float widthBottom = Pixel(bottom + Vector2.right * radius).x - b.x;
                var m = Matrix4x4.identity;
                m.m00 = Mathf.Sqrt(widthTop * widthBottom);
                m.m01 = (b.x - a.x) / 2;
                m.m11 = (b.y - a.y) / 2;
                m.m03 = (a.x + b.x) / 2;
                m.m13 = (a.y + b.y) / 2;
                GUI.matrix = saved * m;
                GUI.color = color;
                const float r = 1 / 0.85f;
                GUI.DrawTexture(new Rect(-r, -r, 2 * r, 2 * r), debugRing);
                GUI.matrix = saved;
            }

            void Line(Vector2 a, Vector2 b)
            {
                Vector2 d = b - a;
                GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg, a);
                GUI.color = Color.cyan;
                float thickness = Mathf.Max(1.25f, scale);
                GUI.DrawTexture(new Rect(a.x, a.y - thickness / 2, d.magnitude, thickness), Texture2D.whiteTexture);
                GUI.matrix = saved;
            }

            var min = settings.minPosition;
            var max = settings.maxPosition;
            Vector2 bl = Pixel(min), tr = Pixel(max);
            Vector2 tl = Pixel(new Vector2(min.x, max.y)), br = Pixel(new Vector2(max.x, min.y));
            Line(bl, tl);
            Line(tl, tr);
            Line(tr, br);
            Line(br, bl);
            int active = 0;
            foreach (var shot in round.Barrage.Slots)
            {
                if (!shot.Active) continue;
                active++;
                Circle(shot.Position, settings.bulletRadius, Color.yellow);
            }
            Circle(round.Position, settings.hype.grazeRadius, Color.green);
            Circle(round.Position, settings.hitRadius, Color.red);
            if (lastActive != active)
            {
                lastActive = active;
                debugCounts = $"F3   {fps} FPS   {active}/{round.Barrage.Slots.Length} SHOTS";
            }
            Box(8, 58, 442, 18, Ink);
            Text(8, 58, 218, 18, debugCounts, 11, Color.white);
            Text(226, 58, 42, 18, "HIT", 11, new Color(1, 0.3f, 0.3f));
            Text(268, 58, 66, 18, "GRAZE", 11, Color.green);
            Text(334, 58, 54, 18, "SHOT", 11, Color.yellow);
            Text(388, 58, 62, 18, "MOVE", 11, Color.cyan);
        }
    }
}
#endif
