using System;
using UnityEngine;

namespace PantyPanic
{
    [Serializable]
    public sealed class RoundSettings
    {
        [Header("Stage / player")]
        public Vector2 start = new Vector2(0, 1.5f);
        public Vector2 minPosition = new Vector2(-8.45f, -2.55f);
        public Vector2 maxPosition = new Vector2(8.45f, 3.55f);
        [Min(0)] public float speed = 6f;
        [Min(0)] public float focusSpeed = 2.5f;
        [Min(0.01f)] public float hitRadius = 0.07f;
        [Min(1)] public int maxHP = 5;
        [Min(1)] public int damage = 1;
        [Min(0)] public float invincibility = 1.5f;
        public MusicSettings music = new MusicSettings();
        public ScoreSettings scoring = new ScoreSettings();

        [Header("Audience / projectiles")]
        public float emitterY = -3.35f;
        [Min(0)] public float sideOffset = 5.8f;
        [Min(0.01f)] public float bulletRadius = 0.10f;
        [Min(0.1f)] public float bulletSpeed = 2.8f;
        [Range(1, 1000)] public int capacity = 200;
        [Range(1, 100)] public int maxPerBurst = 16;
        public const int RateLimit = 500;
        [Range(1, RateLimit)] public int maxPerSecond = 72;
        public HypeSettings hype = new HypeSettings();
        public CallSettings calls = new CallSettings();

        [Header("Fan")]
        [Range(1, 64)] public int fanCount = 7;
        [Range(0, 85)] public float fanHalfAngle = 60f;

        [Header("Diagonal")]
        [Range(1, 64)] public int diagonalCount = 4;
        public Vector2 diagonalAngles = new Vector2(15, 45);

        [Header("Side sweeps")]
        [Range(1, 8)] public int sweepBeats = 2;
        [Range(0.5f, 4)] public float sweepInset = 1.55f;
        [Range(2, 24)] public int sweepLanes = 10;
        [Range(5, 45)] public float crossAngle = 33;
        [Range(4, 48)] public int crossLanes = 34;

        [Header("Spiral")]
        [Range(1, 64)] public int spiralCount = 3;
        [Range(0, 45)] public float spiralHalfAngle = 12f;
        [Range(1, 80)] public float spiralLimit = 48f;
        [Range(-45, 45)] public float spiralStep = 12f;
    }

    internal enum RoundState { Ready, Playing, Paused, PerformancePeak, Cleared, GameOver, Result }

    // 입력 장치, 씬 및 렌더링과 독립적인 한 판의 상태.
    internal sealed class RoundSimulation
    {
        public const float HalfHeight = 5f;
        public const float Aspect = 16f / 9f;
        public const float HalfWidth = HalfHeight * Aspect;

        readonly RoundSettings settings;
        public readonly Barrage Barrage;
        public readonly HypeMeter Hype;
        public readonly AudienceSection[] Audience;
        public readonly ShowTimeline Timeline;
        public readonly PerformanceStats Stats;
        public RoundState State { get; private set; }
        public bool Running => State == RoundState.Playing || State == RoundState.PerformancePeak;
        public bool AutoLit(int i) => (Running || State == RoundState.Paused) && (Timeline.LitSections & (1 << i)) != 0;
        public Vector2 Position { get; private set; }
        public int HP { get; private set; }
        public bool Focused { get; private set; }
        public bool FacingLeft { get; private set; }
        public double LastCallAt { get; private set; }
        public double LastHitAt { get; private set; }
        public double Elapsed { get; private set; }
        public double Remaining => Math.Max(0, settings.music.endAt - Elapsed);
        public bool Invincible => Elapsed < protectedUntil;
        public float Multiplier => Hype.Band.score * (Timeline.InPeak ? settings.scoring.peakMultiplier : 1);
        double protectedUntil;
        RoundState PlayState => Timeline.InPeak ? RoundState.PerformancePeak : RoundState.Playing;

        public RoundSimulation(RoundSettings settings)
        {
            this.settings = settings;
            Hype = new HypeMeter(settings.hype);
            Barrage = new Barrage(settings, Hype);
            Timeline = new ShowTimeline(settings, Barrage);
            Stats = new PerformanceStats(settings.scoring);
            Hype.Grazed += (count, multiplier) => Stats.RecordGraze(count, multiplier, Timeline.InPeak);
            Audience = new[]
            {
                new AudienceSection(Section.Left, settings),
                new AudienceSection(Section.Center, settings),
                new AudienceSection(Section.Right, settings)
            };
            Reset(0);
            State = RoundState.Ready;
        }

        void Reset(double start)
        {
            HP = settings.maxHP;
            Position = ClampPosition(settings.start);
            Elapsed = start;
            protectedUntil = 0;
            Focused = false;
            FacingLeft = false;
            LastCallAt = double.NegativeInfinity;
            LastHitAt = double.NegativeInfinity;
            Hype.Reset(start);
            Stats.Reset();
            foreach (var section in Audience) section.Reset();
            Barrage.Reset();
            Timeline.Reset(start, Hype.Tier);
        }

        public bool TryCall(Section section)
        {
            if (!Running || !Audience[(int)section].Launch(Elapsed, Position)) return false;
            LastCallAt = Elapsed;
            Stats.RecordCall();
            return true;
        }

        public void StartOrRestart(double start = 0)
        {
            if (State != RoundState.Ready && State != RoundState.Result) return;
            Reset(start);
            State = PlayState;
        }

        // 같은 판에서 결과 전환이 처음 일어난 호출만 기록을 집계한다.
        public bool ShowResult()
        {
            if (State != RoundState.Cleared && State != RoundState.GameOver) return false;
            State = RoundState.Result;
            return true;
        }

        public void ReturnToTitle()
        {
            if (State != RoundState.Result) return;
            Reset(0);
            State = RoundState.Ready;
        }

        public void TogglePause()
        {
            if (Running) State = RoundState.Paused;
            else if (State == RoundState.Paused) State = PlayState;
        }

        Vector2 ClampPosition(Vector2 p)
        {
            p.x = Mathf.Clamp(p.x, settings.minPosition.x, settings.maxPosition.x);
            p.y = Mathf.Clamp(p.y, settings.minPosition.y, settings.maxPosition.y);
            return p;
        }

        // 음원 절대 위치까지 판정을 따라잡되, 긴 프레임에서 지나간 발사를 한꺼번에 복원하지 않는다.
        public void AdvanceTo(double target, Vector2 input, bool focus)
        {
            if (!Running) return;
            Focused = focus;
            if (input.x != 0) FacingLeft = input.x < 0;
            var velocity = Vector2.ClampMagnitude(input, 1f) * (focus ? settings.focusSpeed : settings.speed);
            var music = settings.music;
            double end = Math.Min(music.endAt, target);
            double clearAt = music.endAt - music.clearBeforeEnd;
            while (Elapsed < end && HP > 0)
            {
                const double step = 1.0 / 60;
                double next = end - Elapsed <= step + 1e-7 ? end : Elapsed + step;
                double boundary = music.NextBoundary(music.At(Elapsed));
                next = Math.Min(next, Math.Min(boundary, music.NextTick(Elapsed)));
                if (boundary - next < 1e-7 && boundary <= end) next = boundary;
                if (Elapsed < clearAt) next = Math.Min(next, clearAt);
                // 무적 종료 후의 짧은 구간을 앞 스텝과 함께 무시하지 않는다.
                if (Invincible) next = Math.Min(next, protectedUntil);
                float dt = (float)(next - Elapsed);
                Vector2 from = Position;
                Position = ClampPosition(Position + velocity * dt);
                Hype.AdvanceTime(Elapsed, next, Stats);
                Timeline.SetPosition(next, Hype.BeforeReward);
                State = PlayState;
                bool hit = Barrage.MoveAndCheck(dt, from, Position, Invincible, out int grazes);
                bool damaged = hit && !Invincible;
                if (damaged)
                {
                    HP = Math.Max(0, HP - settings.damage);
                    LastHitAt = next;
                    protectedUntil = next + settings.invincibility;
                    Stats.RecordHit();
                }
                Hype.Resolve(next, damaged, grazes, Position);
                if (Elapsed < clearAt && next >= clearAt)
                    Array.Clear(Barrage.Slots, 0, Barrage.Slots.Length);
                Elapsed = next;
                if (HP == 0 || Remaining <= 0) break;
                Timeline.EmitDue(next, end);
                foreach (var section in Audience)
                    section.Advance(next, Barrage, end - next <= 15.0 / music.bpm);
            }

            if (HP > 0 && Remaining > 0) return;
            State = HP == 0 ? RoundState.GameOver : RoundState.Cleared;
            Stats.Finish(HP);
            Focused = false;
            Barrage.Reset();
            Barrage.Spawning = false;
            foreach (var section in Audience) section.Reset();
        }
    }
}
