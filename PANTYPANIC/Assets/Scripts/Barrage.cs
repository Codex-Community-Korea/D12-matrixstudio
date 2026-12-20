using System;
using UnityEngine;

namespace PantyPanic
{
    internal enum Pattern { Fan, Diagonal, Spiral }

    internal struct Bullet
    {
        public bool Active, Response, Near, Rewarded;
        public Vector2 Position, Velocity;
        public Pattern Pattern;
        // 표시용 생성 정보. 이미 발사된 탄은 이후 HYPE가 변해도 외형을 유지한다.
        public double FiredAt;
        public int MaxSequence;
    }

    internal sealed class Barrage
    {
        readonly RoundSettings settings;
        readonly HypeMeter hype;
        // 기본 3종과 응답 3종은 각각 소수 발수를 이월한다.
        readonly float[] fractions = new float[6];
        readonly double[] shotTimes = new double[RoundSettings.RateLimit];
        readonly int[] exits;
        int oldest, recentCount;
        // 같은 인덱스의 표시 오브젝트와 함께 재사용한다. 발사 도중에는 할당하지 않는다.
        public readonly Bullet[] Slots;
        int cursor, maxSequence;
        double maxEnteredAt;
        public bool Spawning { get; set; }
        public float SpeedScale { get; set; }
        public float DensityScale { get; set; }
        public float GrazeDistance => Mathf.Max(settings.hype.grazeRadius, settings.hitRadius) + settings.bulletRadius;

        public Barrage(RoundSettings settings, HypeMeter hype)
        {
            this.settings = settings;
            this.hype = hype;
            Slots = new Bullet[Math.Max(1, settings.capacity)];
            exits = new int[Slots.Length];
        }

        public void Reset()
        {
            Array.Clear(Slots, 0, Slots.Length);
            Array.Clear(fractions, 0, fractions.Length);
            cursor = oldest = recentCount = maxSequence = 0;
            maxEnteredAt = double.NegativeInfinity;
            Spawning = true;
            SpeedScale = DensityScale = 1;
        }

        // 발사 일정과 분리한 공통 발사 경로. 각도는 위쪽 0°, 오른쪽이 양수다.
        public void Emit(Pattern pattern, float x, int baseCount, float firstAngle, float lastAngle,
            double now, bool response = false, int limit = int.MaxValue, bool scaleDensity = true)
        {
            if (!Spawning || limit <= 0) return;
            if (hype.Tier == HypeTier.Max && maxEnteredAt != hype.TierChangedAt)
            {
                maxEnteredAt = hype.TierChangedAt;
                maxSequence = 0;
            }
            var band = hype.Band;
            // 가장자리 보완탄은 한 경로에 한 발만 보내고 기존 사선탄의 소수 이월량을 건드리지 않는다.
            int count = baseCount;
            if (scaleDensity)
            {
                int emitter = (int)pattern + (response ? 3 : 0);
                float scaled = baseCount * band.density * DensityScale + fractions[emitter];
                count = Mathf.FloorToInt(scaled + 0.00001f);
                fractions[emitter] = Mathf.Max(0, scaled - count);
            }

            // 최근 1초 창을 사용해 초 경계에 두 배의 탄이 몰리지 않게 한다.
            while (recentCount > 0 && now - shotTimes[oldest] >= 1)
            {
                oldest = (oldest + 1) % shotTimes.Length;
                recentCount--;
            }
            int budget = Mathf.Clamp(settings.maxPerSecond, 1, shotTimes.Length) - recentCount;
            count = Math.Min(Math.Min(count, limit), Math.Min(settings.maxPerBurst, budget));
            for (int i = 0; i < count; i++)
            {
                int checkedSlots = 0;
                while (Slots[cursor].Active)
                {
                    if (++checkedSlots == Slots.Length) return;
                    cursor = (cursor + 1) % Slots.Length;
                }
                float t = count == 1 ? 0.5f : (float)i / (count - 1);
                float angle = Mathf.Clamp(Mathf.Lerp(firstAngle, lastAngle, t), -85, 85) * Mathf.Deg2Rad;
                Slots[cursor] = new Bullet
                {
                    Active = true,
                    Response = response,
                    Pattern = pattern,
                    FiredAt = now,
                    MaxSequence = hype.Tier == HypeTier.Max ? ++maxSequence : 0,
                    Position = new Vector2(x, settings.emitterY),
                    Velocity = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * (settings.bulletSpeed * band.speed * SpeedScale)
                };
                shotTimes[(oldest + recentCount) % shotTimes.Length] = now;
                recentCount++;
                cursor = (cursor + 1) % Slots.Length;
            }
        }

        public bool MoveAndCheck(float dt, Vector2 playerFrom, Vector2 playerTo, bool invincible, out int grazes)
        {
            float radius = settings.hitRadius + settings.bulletRadius;
            // 0.39f + 0.10f가 0.49f보다 작아지는 등 반경 합산과 좌표 차감의 반올림 오차만 흡수한다.
            const float tangentTolerance = 0.000001f;
            float outer = GrazeDistance + tangentTolerance;
            float outerSquared = outer * outer;
            float left = Mathf.Min(-RoundSimulation.HalfWidth - settings.bulletRadius, settings.minPosition.x - outer);
            float right = Mathf.Max(RoundSimulation.HalfWidth + settings.bulletRadius, settings.maxPosition.x + outer);
            float top = Mathf.Max(4 + settings.bulletRadius, settings.maxPosition.y + outer);
            bool hit = false;
            grazes = 0;
            for (int i = 0; i < Slots.Length; i++)
            {
                ref Bullet bullet = ref Slots[i];
                if (!bullet.Active) continue;
                Vector2 before = bullet.Position;
                bullet.Position += bullet.Velocity * dt;
                Vector2 start = before - playerFrom;
                Vector2 end = bullet.Position - playerTo;
                float closest = ClosestDistanceSquared(start, end);
                if (closest <= radius * radius)
                {
                    bullet.Active = false;
                    hit = true;
                    continue;
                }
                if (invincible || bullet.Rewarded)
                {
                    bullet.Near = false;
                }
                else
                {
                    // 상대 선분이 한 번에 원을 통과해도 진입과 이탈을 같은 스텝에서 처리한다.
                    // 무적 중 진입한 탄은 밖으로 나갔다가 새로 진입해야 한다.
                    if (start.sqrMagnitude > outerSquared && closest <= outerSquared)
                        bullet.Near = true;
                    if (bullet.Near && end.sqrMagnitude > outerSquared)
                    {
                        bullet.Near = false;
                        exits[grazes++] = i;
                    }
                }

                // 가장자리에서 바깥으로 빠진 마지막 선분도 먼저 판정한 뒤 회수한다.
                if (bullet.Position.x < left || bullet.Position.x > right || bullet.Position.y > top ||
                    bullet.Position.y < -RoundSimulation.HalfHeight - settings.bulletRadius)
                    bullet.Active = false;
            }
            if (hit && !invincible)
            {
                // 다른 탄이 같은 순간 이탈하더라도 피격을 우선한다.
                grazes = 0;
                for (int i = 0; i < Slots.Length; i++) Slots[i].Near = false;
            }
            // 피해로 취소된 후보는 보상 이력을 남기지 않는다.
            for (int i = 0; i < grazes; i++) Slots[exits[i]].Rewarded = true;
            return hit;
        }

        // 상대 이동 선분에서 가장 가까운 지점으로 판정해 빠른 탄의 관통을 방지한다.
        static float ClosestDistanceSquared(Vector2 start, Vector2 end)
        {
            Vector2 delta = end - start;
            float lengthSquared = delta.sqrMagnitude;
            if (lengthSquared == 0) return start.sqrMagnitude;
            float t = Mathf.Clamp01(-Vector2.Dot(start, delta) / lengthSquared);
            return (start + delta * t).sqrMagnitude;
        }
    }
}
