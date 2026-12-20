using System;
using UnityEngine;

namespace PantyPanic
{
    [Serializable]
    public sealed class CallSettings
    {
        [Min(0.05f)] public float travelTime = 0.30f;
        [Min(0.05f)] public float cooldown = 3f;
        [Min(0.05f)] public float activeTime = 3f;
        [Min(0.05f)] public float burstInterval = 1f;
        [Range(1, 32)] public int burstCount = 3;
    }

    internal enum Section { Left, Center, Right }

    internal sealed class AudienceSection
    {
        const double TimeTolerance = 0.000001;
        readonly Section section;
        readonly RoundSettings settings;
        double readyAt, launchedAt, arrivesAt, activeUntil, nextBurst;
        int burstIndex;

        public bool InFlight { get; private set; }
        public Vector2 Origin { get; private set; }
        public Vector2 Target { get; private set; }
        public double LastBurstAt { get; private set; }
        public bool Active(double now) => now + TimeTolerance < activeUntil;
        public double CooldownLeft(double now) => Math.Max(0, readyAt - now);
        public bool Ready(double now) => !InFlight && CooldownLeft(now) <= TimeTolerance;
        public float Progress(double now) => InFlight
            ? Mathf.Clamp01((float)((now - launchedAt) / (arrivesAt - launchedAt))) : 0;

        public AudienceSection(Section section, RoundSettings settings)
        {
            this.section = section;
            this.settings = settings;
        }

        public void Reset()
        {
            Origin = Vector2.zero;
            Target = new Vector2(((int)section - 1) * settings.sideOffset, settings.emitterY);
            readyAt = launchedAt = arrivesAt = activeUntil = 0;
            LastBurstAt = double.NegativeInfinity;
            nextBurst = double.PositiveInfinity;
            InFlight = false;
            burstIndex = 0;
        }

        public bool Launch(double now, Vector2 player)
        {
            if (!Ready(now)) return false;
            Origin = player;
            launchedAt = now;
            arrivesAt = now + settings.calls.travelTime;
            readyAt = now + settings.calls.cooldown;
            InFlight = true;
            return true;
        }

        public void Advance(double now, Barrage barrage, bool allowEmission = true)
        {
            if (InFlight && now + TimeTolerance >= arrivesAt)
            {
                // 재호출은 같은 발사기의 활성 시간을 갱신한다. 발사기를 중첩하지 않는다.
                InFlight = false;
                activeUntil = arrivesAt + settings.calls.activeTime;
                nextBurst = arrivesAt;
                burstIndex = 0;
            }
            if (!Active(now) || now + TimeTolerance < nextBurst) return;
            nextBurst += settings.calls.burstInterval;
            int index = burstIndex++;
            if (!allowEmission || !barrage.Spawning) return;
            int count = settings.calls.burstCount;
            switch (section)
            {
                case Section.Left:
                    barrage.Emit(Pattern.Diagonal, Target.x, count, settings.diagonalAngles.x,
                        settings.diagonalAngles.y, now, true);
                    break;
                case Section.Center:
                    barrage.Emit(Pattern.Fan, Target.x, count, -settings.fanHalfAngle,
                        settings.fanHalfAngle, now, true);
                    break;
                case Section.Right:
                    // 오른쪽 끝에서 무대 안쪽으로 쏘며 묶음마다 방향을 바꾼다.
                    float arc = Mathf.Max(1, settings.spiralLimit);
                    float angle = -arc + Mathf.PingPong(index * settings.spiralStep, arc);
                    barrage.Emit(Pattern.Spiral, Target.x, count, angle - settings.spiralHalfAngle,
                        angle + settings.spiralHalfAngle, now, true);
                    break;
            }
            LastBurstAt = now;
        }
    }
}
