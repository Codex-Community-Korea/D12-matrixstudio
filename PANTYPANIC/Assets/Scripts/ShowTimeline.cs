using System;
using UnityEngine;

namespace PantyPanic
{
    internal enum Part { Intro, MainTheme, Strings, Break, BuildUp, Peak, Outro }

    [Serializable]
    public sealed class MusicSettings
    {
        [Range(30, 300)] public float bpm = 90;
        public float firstBeatOffset;
        [Header("Section boundaries (seconds)")]
        public float mainAt = 16, stringsAt = 48, breakAt = 69, buildAt = 80;
        public float peakAt = 104, outroAt = 136, endAt = 158;
        [Min(0)] public float countdown = 5;
        [Min(0)] public float stopBeforeEnd = 4, clearBeforeEnd = 1;
        [Range(1, 48)] public int peakVolleyLimit = 16;
        [Range(0, 60)] public float maxDiagonalSweep = 36;
        [Range(0, 1)] public float volume = 0.85f;

        public bool Valid(double clipSeconds) => bpm > 0 && mainAt > 0 && mainAt < stringsAt &&
            stringsAt < breakAt && breakAt < buildAt && buildAt < peakAt && peakAt < outroAt &&
            outroAt < endAt && endAt <= clipSeconds && clearBeforeEnd >= 0 &&
            stopBeforeEnd >= clearBeforeEnd && stopBeforeEnd < endAt - outroAt;

        internal Part At(double t) => t < mainAt ? Part.Intro : t < stringsAt ? Part.MainTheme :
            t < breakAt ? Part.Strings : t < buildAt ? Part.Break : t < peakAt ? Part.BuildUp :
            t < outroAt ? Part.Peak : Part.Outro;

        internal double NextBoundary(Part part) => part switch
        {
            Part.Intro => mainAt, Part.MainTheme => stringsAt, Part.Strings => breakAt,
            Part.Break => buildAt, Part.BuildUp => peakAt, Part.Peak => outroAt, _ => endAt
        };

        public double Beats(double seconds) => (seconds - firstBeatOffset) * bpm / 60.0;
        public int Tick(double seconds) => (int)Math.Floor(Beats(seconds) * 4 + 1e-7);
        public double NextTick(double seconds) => firstBeatOffset + (Tick(seconds) + 1) * 15.0 / bpm;
    }

    // 절대 음원 위치의 1/4박 번호로 발사한다. HYPE는 발사 시각에 영향을 주지 않는다.
    internal sealed class ShowTimeline
    {
        readonly RoundSettings settings;
        readonly MusicSettings music;
        readonly Barrage barrage;
        int lastTick;
        public Part Current { get; private set; }
        public HypeTier? PeakEntry { get; private set; }
        public float Pulse { get; private set; }
        public float Intensity { get; private set; }
        public float Fade { get; private set; }
        public int LitSections { get; private set; }
        public bool InPeak => Current == Part.Peak;

        public ShowTimeline(RoundSettings settings, Barrage barrage)
        {
            this.settings = settings;
            music = settings.music;
            this.barrage = barrage;
        }

        public void Reset(double start, HypeTier tier)
        {
            lastTick = (int)Math.Ceiling(music.Beats(start) * 4 - 1e-7) - 1;
            PeakEntry = null;
            SetPosition(start, tier);
        }

        public void SetPosition(double time, HypeTier tier)
        {
            Current = music.At(time);
            if (InPeak && !PeakEntry.HasValue) PeakEntry = tier;
            double beats = music.Beats(time);
            Pulse = Mathf.Pow(1f - (float)(beats - Math.Floor(beats)), 3);
            Fade = Mathf.InverseLerp(music.outroAt, music.endAt, (float)time);
            float build = Mathf.InverseLerp(music.buildAt, music.peakAt, (float)time);
            Intensity = Current switch
            {
                Part.BuildUp => build * 0.8f,
                Part.Peak => 0.25f + 0.25f * (int)PeakEntry.Value,
                Part.Outro => (1 - Fade) * 0.5f,
                Part.Break => 0,
                _ => 0.2f
            };
            int beat = Math.Max(0, (int)Math.Floor(beats));
            LitSections = Current switch
            {
                Part.Intro => 1 << (Math.Max(0, beat / 4 - 1) % 3),
                Part.BuildUp => build > 0.65f ? 7 : 1 << (beat % 3),
                Part.Peak when PeakEntry == HypeTier.Max => 7,
                Part.Peak when PeakEntry == HypeTier.Crazy => beat % 2 == 0 ? 3 : 6,
                Part.Peak when PeakEntry == HypeTier.Hot => 1 << (beat % 3),
                _ => 0
            };
            barrage.SpeedScale = Current == Part.Break ? 0.7f : 1 - 0.46f * Fade;
            barrage.DensityScale = Current == Part.Break ? 0.7f : 1 - 0.75f * Fade;
            barrage.Spawning = time < music.endAt - music.stopBeforeEnd;
        }

        public void EmitDue(double time, double frameTarget)
        {
            int tick = music.Tick(time);
            if (tick <= lastTick) return;
            lastTick = tick;
            // 긴 프레임에서는 지나간 발사를 쌓지 않고 최신 박자만 처리한다.
            if (tick < 0 || tick < music.Tick(frameTarget) || !barrage.Spawning) return;
            // 기본 패턴이 비어 있는 1/4박에만 관객석 양 끝에서 발사한다.
            int period = 4 * Mathf.Max(1, settings.sweepBeats);
            if (tick % period == 1 && Current != Part.Intro && Current != Part.Break && Current != Part.Outro)
                SweepSides(tick / period, time);
            int beat = tick / 4;
            int half = tick / 2;
            float swing = Mathf.PingPong(half * settings.spiralStep, 2 * settings.spiralLimit)
                - settings.spiralLimit;
            switch (Current)
            {
                case Part.Intro:
                    if (tick > 0 && tick % 16 == 0)
                    {
                        int section = (beat / 4 - 1) % 3;
                        if (section == 1) Fan(4, 0);
                        else Diagonal(section == 2, 3);
                    }
                    break;
                case Part.MainTheme:
                    if (tick % 4 != 0) break;
                    if (beat % 2 == 0) Fan(settings.fanCount, beat % 4 == 0 ? -5 : 5);
                    else Diagonal(beat % 4 == 3, settings.diagonalCount);
                    break;
                case Part.Strings:
                    if (tick % 2 != 0) break;
                    float angle = 32 + swing * (beat / 8 % 2 == 0 ? 0.5f : -0.5f);
                    Spiral(-settings.sideOffset, angle, 2);
                    Spiral(settings.sideOffset, -angle, 2);
                    break;
                case Part.Break:
                    if (tick % 8 == 0)
                        barrage.Emit(Pattern.Spiral, 0, 5, swing * 0.5f - 42, swing * 0.5f + 42, time);
                    break;
                case Part.BuildUp:
                    if (tick % 2 != 0) break;
                    int count = 2 + Mathf.FloorToInt(5 * Mathf.InverseLerp(music.buildAt, music.peakAt, (float)time));
                    if (half % 2 == 0) Fan(count, 0);
                    else Diagonal(half % 4 == 3, count);
                    if (count >= 5 && tick % 4 == 0) Spiral(0, swing, 2);
                    break;
                case Part.Peak:
                    if (tick % 2 != 0) break;
                    // 편성 전체가 한 묶음의 상한을 공유한다. 응답탄과는 초당 상한을 공유한다.
                    int cap = music.peakVolleyLimit;
                    switch (PeakEntry.Value)
                    {
                        case HypeTier.Low: Fan(4, 0, cap); break;
                        case HypeTier.Hot: Fan(6, half % 2 == 0 ? -8 : 8, cap); break;
                        case HypeTier.Crazy:
                            Fan(4, 0, cap - cap / 3);
                            Spiral(half % 2 == 0 ? -3 : 3, swing * 0.6f, 2, cap / 3);
                            break;
                        case HypeTier.Max:
                            // 왼쪽 발사선 바깥에서 정지한 채 계속 스치는 경로를 8박에 걸쳐 가로지른다.
                            float sweep = Mathf.PingPong(half, 8) / 8 * music.maxDiagonalSweep;
                            Diagonal(false, 2, cap / 4, -sweep);
                            Fan(3, half % 2 == 0 ? 8 : -8, cap - cap / 2);
                            Spiral(settings.sideOffset, -30 + swing * 0.45f, settings.spiralCount, cap / 4);
                            break;
                    }
                    break;
                case Part.Outro:
                    if (tick % 4 == 0) Fan(settings.fanCount, swing * 0.3f);
                    break;
            }

            void Fan(int n, float center, int limit = int.MaxValue) =>
                barrage.Emit(Pattern.Fan, 0, n, center - settings.fanHalfAngle,
                    center + settings.fanHalfAngle, time, limit: limit);
            void Diagonal(bool right, int n, int limit = int.MaxValue, float offset = 0)
            {
                float sign = right ? -1 : 1;
                barrage.Emit(Pattern.Diagonal, -sign * settings.sideOffset, n, sign * settings.diagonalAngles.x + offset,
                    sign * settings.diagonalAngles.y + offset, time, limit: limit);
            }
            void Spiral(float x, float center, int n, int limit = int.MaxValue) =>
                barrage.Emit(Pattern.Spiral, x, n, center - settings.spiralHalfAngle,
                    center + settings.spiralHalfAngle, time, limit: limit);
        }

        void SweepSides(int wave, double time)
        {
            // 같은 간격으로 각도를 바꾸면 멀리 있는 위쪽에 큰 틈이 생긴다.
            // 높이가 올라갈수록 조준점 간격을 넓혀 인접 경로 사이의 수직 거리를 고르게 한다.
            int lanes = Mathf.Max(2, settings.sweepLanes);
            float low = Mathf.Max(0.1f, settings.minPosition.y - settings.emitterY);
            float high = settings.maxPosition.y - settings.emitterY;
            float inset = Mathf.Max(0.1f, settings.sweepInset);
            float left = settings.minPosition.x + inset;
            float right = settings.maxPosition.x - inset;
            // 바깥 세로선뿐 아니라 그 안쪽 띠도 덮도록 뒷변을 따라 시작하는 궤도를 섞는다.
            int rear = Mathf.Max(1, lanes / 2);
            float EdgeAngle(int index)
            {
                int lane = index % (lanes + rear);
                if (lane < rear)
                    return Mathf.Atan2(inset * lane / (rear - 0.5f), high) * Mathf.Rad2Deg;
                float u = (lane - rear + 0.5f) / lanes;
                float y = (low + inset * 0.5f) * Mathf.Pow((high + inset * 0.5f) / (low + inset * 0.5f), u) - inset * 0.5f;
                return Mathf.Atan2(inset, y) * Mathf.Rad2Deg;
            }
            void Single(float x, float angle) =>
                barrage.Emit(Pattern.Diagonal, x, 1, angle, angle, time, scaleDensity: false);
            Single(left, -EdgeAngle(wave));
            Single(right, EdgeAngle(wave + (lanes + rear) / 2));

            // 관객석을 따라 출발점을 옮기는 교차탄. 좌우 한 발씩 번갈아 무대 안쪽을 가로지른다.
            float slope = Mathf.Tan(settings.crossAngle * Mathf.Deg2Rad);
            float center = (left + right) * 0.5f;
            // 쉬는 구간에 건너뛴 순번을 빼서 재개 직후에도 중앙을 빠짐없이 훑는다.
            int skipped = Current == Part.BuildUp || Current == Part.Peak
                ? Mathf.RoundToInt((music.buildAt - music.breakAt) * music.bpm / (60 * Mathf.Max(1, settings.sweepBeats))) : 0;
            wave = Mathf.Max(0, wave - skipped);
            int count = Mathf.Max(2, settings.crossLanes);
            float phase = (wave / 2 % count) / (float)(count - 1);
            if (wave % 2 == 0)
                Single(Mathf.Lerp(center - high * slope, right - low * slope, phase), settings.crossAngle);
            else
                Single(Mathf.Lerp(center + high * slope, left + low * slope, phase), -settings.crossAngle);
        }
    }
}
