using UnityEngine;

namespace PantyPanic
{
    // 카메라와 동일한 960×540 기준 좌표를 쓰고 글자만 실제 화면 해상도로 그린다.
    internal sealed partial class StageHud
    {
        static readonly Color Ink = new Color32(10, 12, 19, 246);
        static readonly Color Panel = new Color32(33, 36, 46, 234);
        static readonly Color Muted = new Color32(191, 198, 211, 255);
        static readonly string[] EntryNames = { "ENTRY   LOW", "ENTRY   HOT", "ENTRY   CRAZY", "MAX PERFORMANCE" };
        static readonly string[] TierNames = { "LOW", "HOT", "CRAZY", "MAX" };
        static readonly string[] Names = { "LEFT", "CENTER", "RIGHT" };
        static readonly string[] Keys = { "Z", "X", "C" };
        static readonly string[] Parts = { "INTRO", "MAIN THEME", "STRINGS", "BREAK", "BUILD UP", "PERFORMANCE PEAK", "OUTRO" };
        readonly RoundSettings settings;
        readonly int[] tenths = new int[3];
        readonly string[] timers = new string[3];
        GUIStyle label;
        float scale, ox, oy, lastMultiplier = -1;
        int seconds = -1, hype = -1, grazes = -1, score = -1;
        string clockText, hypeText, grazeText, multiplierText, scoreText;

        readonly PerformanceEffects effects;

        readonly StageArt art;

        public StageHud(RoundSettings settings, PerformanceEffects effects, StageArt art)
        {
            this.settings = settings;
            this.effects = effects;
            this.art = art;
            CreatePrintTextures();
        }

        Rect Area(float x, float y, float w, float h) =>
            new Rect(ox + x * scale, oy + y * scale, w * scale, h * scale);

        void Box(float x, float y, float w, float h, Color color)
        {
            GUI.color = color;
            GUI.DrawTexture(Area(x, y, w, h), Texture2D.whiteTexture);
        }

        void Text(float x, float y, float w, float h, string value, int size, Color color, bool italic = false)
        {
            label.fontSize = Mathf.Max(1, Mathf.RoundToInt(size * scale));
            label.fontStyle = italic ? FontStyle.BoldAndItalic : FontStyle.Bold;
            label.normal.textColor = color;
            GUI.color = Color.white;
            GUI.Label(Area(x, y, w, h), value, label);
        }

        public void Draw(RoundSimulation round, string error, Vector2 shake, float menuAge, double introTime,
            float fade, LocalRecords records, bool recordsOpen)
        {
            scale = StageSpace.Fit(Screen.width, Screen.height);
            if (scale <= 0) return;
            ox = (Screen.width - 960 * scale) * 0.5f;
            oy = (Screen.height - 540 * scale) * 0.5f;
            Color savedColor = GUI.color;
            label ??= new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter, padding = new RectOffset(), wordWrap = false
            };
            if (round.State == RoundState.Ready)
            {
                if (recordsOpen) DrawRecords(records, menuAge);
                else DrawTitle(menuAge, introTime, error, records);
            }
            else if (round.State == RoundState.Result) DrawReport(round, menuAge, records);
            else DrawShow(round, error, shake);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (debugVisible && (round.Running || round.State == RoundState.Paused)) DrawDebug(round, shake);
#endif
            if (fade > 0) Box(0, 0, 960, 540, new Color(0, 0, 0, fade));

            // IMGUI 회전은 그룹의 클립 사각형도 회전시킨다. 행렬 복원 후 여백을 마지막에 덮는다.
            if (ox > 0)
            {
                Box(-ox / scale, 0, ox / scale, 540, Color.black);
                Box(960, 0, ox / scale, 540, Color.black);
            }
            if (oy > 0)
            {
                Box(0, -oy / scale, 960, oy / scale, Color.black);
                Box(0, 540, 960, oy / scale, Color.black);
            }
            GUI.color = savedColor;
        }

        void DrawShow(RoundSimulation round, string error, Vector2 shake)
        {
            DrawHeader(round);
            DrawLed(round, shake);
            for (int i = 0; i < round.Audience.Length; i++)
                DrawSection(i, round.Audience[i], round.Elapsed, round.AutoLit(i));
            Box(0, 516, 960, 24, Ink);
            string hint = "ARROWS   MOVE          SHIFT   FOCUS          Z / X / C   CALL          ESC   PAUSE";
            if (round.Running && round.Timeline.Current == Part.Intro)
                hint = round.Elapsed < settings.music.mainAt / 3 ? "ARROWS   Move     /     SHIFT   Focus and see your hitbox" :
                    round.Elapsed < settings.music.mainAt * 2 / 3 ? "Graze shots to raise HYPE and score more" :
                    "Z   X   C     Call the crowd for extra shots";
            bool failed = !string.IsNullOrEmpty(error);
            Text(0, 516, 960, 24, failed ? error : hint, 12, failed ? StageView.Pink : Muted);

            float age = (float)(round.Elapsed - round.Hype.LastGrazeAt);
            if (age < 0.45f && round.Running)
            {
                Vector2 p = StageSpace.Project(round.Hype.GrazePosition) * StageSpace.Unit + shake;
                float x = Mathf.Clamp(480 + p.x - 39, 0, 882);
                float y = 270 - p.y - 49 - age * 20;
                if (y < 172) y += 72 + age * 32;
                Color color = StageView.Mint;
                color.a = Mathf.Clamp01((0.45f - age) * 6);
                Text(x + 1, y + 1, 78, 21, "GRAZE", 15, new Color(0, 0, 0, color.a), true);
                Text(x, y, 78, 21, "GRAZE", 15, color, true);
            }
            if (round.State == RoundState.Paused) DrawPause(round);
        }

        void DrawHeader(RoundSimulation round)
        {
            var meter = round.Hype;
            int tier = (int)meter.Tier;
            Color accent = StageView.TierColors[tier];
            bool changed = round.Elapsed - meter.TierChangedAt < 0.85;
            int remaining = Mathf.CeilToInt((float)round.Remaining);
            if (remaining != seconds)
            {
                seconds = remaining;
                clockText = $"{remaining / 60:00}:{remaining % 60:00}";
            }
            if (hype != (int)meter.Value) hypeText = (hype = (int)meter.Value).ToString();
            if (grazes != meter.Grazes) grazeText = (grazes = meter.Grazes).ToString();
            if (score != (int)round.Stats.GrazePoints) scoreText = (score = (int)round.Stats.GrazePoints).ToString("N0");
            if (lastMultiplier != round.Multiplier)
            {
                lastMultiplier = round.Multiplier;
                multiplierText = $"x{lastMultiplier:0.##}";
            }

            Box(0, 0, 960, 54, Ink);
            Text(12, 0, 44, 52, "HP", 16, Color.white);
            float cell = 124f / settings.maxHP;
            for (int i = 0; i < settings.maxHP; i++)
                Box(56 + cell * i, 19, cell * 0.86f, 15, i < round.HP ? StageView.Pink : Panel);

            Text(195, 3, 58, 26, "HYPE", 14, Muted);
            Text(249, 2, 42, 27, hypeText, 18, Color.white);
            Text(300, 2, 84, 27, TierNames[tier], 17, accent, true);
            if (changed)
                Text(384, 3, 56, 26, meter.TierRose ? "UP!" : "DOWN", 12, Color.white);
            Text(451, 2, 56, 27, multiplierText, 18, accent);
            Box(204, 32, 294, 9, Panel);
            Box(204, 32, 294 * meter.Value / 100f, 9, accent);
            for (int i = 1; i <= 3; i++)
                Box(204 + 2.94f * settings.hype.Band((HypeTier)i).threshold, 31, 2, 11, Muted);
            Text(516, 0, 70, 52, "GRAZE", 13, Muted);
            Text(583, 0, 53, 52, grazeText, 19, Color.white);
            Text(645, 2, 181, 19, "GRAZE SCORE", 11, Muted);
            Text(645, 17, 181, 32, scoreText, 21, StageView.Pink, true);
            Text(838, 0, 112, 52, clockText, 23, Color.white);
            Box(0, 52, 960 * (float)(round.Remaining / settings.music.endAt), 2, StageView.Mint);
        }

        void DrawSection(int i, AudienceSection zone, double now, bool auto)
        {
            float x = 320 * i + 6;
            bool active = zone.Active(now);
            bool ready = zone.Ready(now);
            Color accent = StageView.ZoneColors[i];
            float left = (float)zone.CooldownLeft(now);
            int ticks = Mathf.CeilToInt(left * 10);
            if (ticks != tenths[i])
            {
                tenths[i] = ticks;
                timers[i] = $"{ticks * 0.1f:0.0}s";
            }
            Box(x, 484, 308, 31, active ? Color.Lerp(Ink, accent, 0.22f) : Ink);
            Box(x + 9, 488, 29, 20, ready ? accent : Panel);
            Text(x + 9, 487, 29, 21, Keys[i], 15, ready ? Ink : accent);
            Text(x + 46, 484, 90, 28, Names[i], 14, Color.white);
            if (active || zone.InFlight || auto)
                Text(x + 140, 484, 79, 28, zone.InFlight ? "CALL" : active ? "LIVE" : "AUTO", 13, accent, true);
            Text(x + 219, 484, 83, 28, ready ? "READY" : timers[i], 13, ready ? accent : Muted);
            Box(x, 512, 308 * Mathf.Clamp01(1 - left / settings.calls.cooldown), 3, accent);
        }

        void DrawLed(RoundSimulation round, Vector2 shake)
        {
            var timeline = round.Timeline;
            int tier = (int)round.Hype.Tier;
            float rise = effects.Rise(round);
            float entry = effects.Entry(round.Elapsed - settings.music.peakAt);
            float brightness = effects.ledBrightness;
            float x = 480 + shake.x, y = 121 - shake.y;
            Color accent = Color.Lerp(StageView.TierColors[tier], Color.white, 0.18f + rise * 0.6f);
            accent.a = brightness;
            var white = new Color(1, 1, 1, brightness);
            float beats = (float)settings.music.Beats(round.Elapsed);
            float pulse = timeline.Pulse * effects.beatPulse;
            float energy = (0.27f + 0.14f * tier + 0.32f * pulse + rise + entry) * effects.equalizer;
            for (int i = 0; i < 12; i++)
            {
                float height = Mathf.Min(54, (17 + 10 * Mathf.Sin(i * 2.2f + beats * 4) +
                    8 * Mathf.Sin(i * 0.7f - beats * 2)) * energy);
                if (height < 1) continue;
                float offset = 93 + i * 7;
                Color bar = accent;
                bar.a *= 0.64f;
                Box(x - offset - 4, y - height / 2, 4, height, bar);
                Box(x + offset, y - height / 2, 4, height, bar);
            }

            string title = rise > 0 ? "H Y P E    U P" : "H Y P E";
            string caption = Parts[(int)timeline.Current];
            double untilPeak = settings.music.peakAt - round.Elapsed;
            if (timeline.Current == Part.BuildUp && untilPeak <= settings.music.countdown)
                caption = $"PEAK IN   {Mathf.CeilToInt((float)untilPeak)}";
            else if (timeline.InPeak)
            {
                title = "PERFORMANCE PEAK";
                caption = $"{EntryNames[(int)timeline.PeakEntry.Value]}     /     x{settings.scoring.peakMultiplier:0.##}";
            }
            else if (!round.Barrage.Spawning && round.Running) caption = "FINAL BOW";
            Text(x - 180, y - 44, 360, 21, title, 12 + Mathf.RoundToInt(3 * entry), white);
            int size = 38 + Mathf.RoundToInt(5 * Mathf.Clamp01(rise + entry));
            Text(x - 119, y - 24, 238, 46, TierNames[tier], size, accent, true);
            Text(x - 180, y + 22, 360, 22, caption, 13, white, true);
            if (entry + rise > 0)
            {
                Color flash = accent;
                flash.a *= Mathf.Clamp01(entry + rise);
                float width = 178 - 90 * Mathf.Clamp01(entry + rise);
                Box(x - width, y + 46, 2 * width, 2, flash);
            }
        }

        void DrawPause(RoundSimulation round)
        {
            Box(283, 200, 394, 168, new Color(0.025f, 0.03f, 0.05f, 0.89f));
            Text(283, 210, 394, 20, Parts[(int)round.Timeline.Current], 12, Muted);
            Text(283, 231, 394, 51, "PAUSED", 43, Color.white, true);
            Text(283, 283, 394, 24, "Dodge for survival. Graze for fame.", 15, Muted);
            Box(393, 320, 174, 31, StageView.Mint);
            Text(393, 320, 174, 31, "ESC    RESUME", 16, Ink);
        }
    }
}
