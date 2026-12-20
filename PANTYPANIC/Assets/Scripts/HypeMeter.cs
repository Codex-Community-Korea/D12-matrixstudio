using System;
using UnityEngine;

namespace PantyPanic
{
    public enum HypeTier { Low, Hot, Crazy, Max }

    [Serializable]
    public struct HypeBand
    {
        [Range(0, 100)] public int threshold;
        [Min(0)] public float density, speed, score;

        public HypeBand(int threshold, float density, float speed, float score)
        {
            this.threshold = threshold;
            this.density = density;
            this.speed = speed;
            this.score = score;
        }
    }

    [Serializable]
    public sealed class HypeSettings
    {
        [Min(0)] public float grazeRadius = 0.39f;
        [Range(0, 100)] public float initialValue;
        [Min(0)] public float grazeGain = 2;
        [Min(0)] public float hitLoss = 20;
        [Min(0)] public float decayDelay = 2;
        [Min(0)] public float decayPerSecond = 4;
        public HypeBand low = new HypeBand(0, 1, 1, 1);
        public HypeBand hot = new HypeBand(25, 1.3f, 1, 1.5f);
        public HypeBand crazy = new HypeBand(50, 1.6f, 1.15f, 2);
        public HypeBand max = new HypeBand(80, 2, 1.3f, 3);

        public HypeBand Band(HypeTier tier) => tier switch
        {
            HypeTier.Max => max,
            HypeTier.Crazy => crazy,
            HypeTier.Hot => hot,
            _ => low
        };
    }

    internal sealed class HypeMeter
    {
        readonly HypeSettings settings;
        double value, decayFrom;
        public float Value => (float)value;
        public HypeTier Tier { get; private set; }
        public HypeBand Band => settings.Band(Tier);
        public int Grazes { get; private set; }
        public double LastGrazeAt { get; private set; }
        public Vector2 GrazePosition { get; private set; }
        public double TierChangedAt { get; private set; }
        public bool TierRose { get; private set; }
        // 같은 시점의 모든 회피에 보상 직전 배율을 전달한다. 최종 점수는 여기서 계산하지 않는다.
        public event Action<int, float> Grazed;

        public HypeMeter(HypeSettings settings) => this.settings = settings;

        public void Reset(double start = 0)
        {
            value = Mathf.Clamp(settings.initialValue, 0, 100);
            decayFrom = start + settings.decayDelay;
            Tier = CurrentTier();
            Grazes = 0;
            LastGrazeAt = TierChangedAt = double.NegativeInfinity;
            GrazePosition = Vector2.zero;
            TierRose = false;
        }

        HypeTier CurrentTier() => Value >= settings.max.threshold ? HypeTier.Max :
            Value >= settings.crazy.threshold ? HypeTier.Crazy :
            Value >= settings.hot.threshold ? HypeTier.Hot : HypeTier.Low;

        // 감소 유예, 단계 경계, 0 도달을 나눠 초 단위로 적분한다. 피격·보상은 구간 끝의 사건이다.
        public void AdvanceTime(double from, double now, PerformanceStats stats)
        {
            double decaySeconds = Math.Max(0, now - Math.Max(from, decayFrom));
            double rate = settings.decayPerSecond;
            double falling = rate > 0 ? Math.Min(decaySeconds, value / rate) : 0;
            stats.RecordTime(Tier, value, now - from - decaySeconds);
            double endValue = Math.Max(0, value - falling * rate);
            HypeTier band = Tier;
            double top = value;
            while (top > endValue)
            {
                double bottom = band == HypeTier.Low ? endValue :
                    Math.Min(top, Math.Max(endValue, settings.Band(band).threshold));
                stats.RecordTime(band, (top + bottom) * 0.5, (top - bottom) / rate);
                top = bottom;
                if (top > endValue) band--;
            }
            value = endValue;
            if (decaySeconds > falling) stats.RecordTime(CurrentTier(), value, decaySeconds - falling);
        }

        public HypeTier BeforeReward => CurrentTier();

        public void Resolve(double now, bool damaged, int grazes, Vector2 position)
        {
            if (damaged)
            {
                value = Math.Max(0, value - settings.hitLoss);
                LastGrazeAt = double.NegativeInfinity;
            }
            else if (grazes > 0)
            {
                float multiplier = settings.Band(CurrentTier()).score;
                value = Math.Min(100, value + grazes * settings.grazeGain);
                Grazes += grazes;
                GrazePosition = position;
                LastGrazeAt = now;
                decayFrom = now + settings.decayDelay;
                Grazed?.Invoke(grazes, multiplier);
            }
            HypeTier next = CurrentTier();
            if (next == Tier) return;
            TierRose = next > Tier;
            TierChangedAt = now;
            Tier = next;
        }
    }
}
