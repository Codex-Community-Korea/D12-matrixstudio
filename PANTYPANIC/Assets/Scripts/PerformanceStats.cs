using System;
using UnityEngine;

namespace PantyPanic
{
    [Serializable]
    public sealed class ScoreSettings
    {
        [Min(0)] public int grazePoints = 100;
        [Min(0)] public float peakMultiplier = 1.5f;
        [Min(0)] public float averageWeight = 20;
        [Min(0)] public int hpBonus = 200;
        [Header("Points per second")]
        [Min(0)] public float low, hot = 5, crazy = 10, max = 20;
        [Header("Minimum score for each grade")]
        [Min(0)] public int gradeC = 3000, gradeB = 7000, gradeA = 13000, gradeS = 21000;

        internal string Grade(int score, int hp) => hp <= 0 ? "F" :
            score >= gradeS ? "S" : score >= gradeA ? "A" :
            score >= gradeB ? "B" : score >= gradeC ? "C" : "D";
    }

    internal sealed class PerformanceStats
    {
        readonly ScoreSettings settings;
        readonly double[] seconds = new double[4];
        double integral, elapsed;
        public int Calls { get; private set; }
        public int Hits { get; private set; }
        public int Grazes { get; private set; }
        public int PeakGrazes { get; private set; }
        public double GrazePoints { get; private set; }
        public double PeakPoints { get; private set; }
        public double PlaySeconds => elapsed;
        public double AverageHype => elapsed > 0 ? integral / elapsed : 0;
        public double Seconds(HypeTier tier) => seconds[(int)tier];
        public double HypeBonus { get; private set; }
        public double TierBonus { get; private set; }
        public int HealthBonus { get; private set; }
        public int FinalScore { get; private set; }
        public string Grade { get; private set; }

        public PerformanceStats(ScoreSettings settings) => this.settings = settings;

        public void Reset()
        {
            Array.Clear(seconds, 0, seconds.Length);
            integral = elapsed = GrazePoints = PeakPoints = HypeBonus = TierBonus = 0;
            Calls = Hits = Grazes = PeakGrazes = HealthBonus = FinalScore = 0;
            Grade = null;
        }

        public void RecordCall() => Calls++;
        public void RecordHit() => Hits++;

        public void RecordTime(HypeTier tier, double average, double duration)
        {
            elapsed += duration;
            integral += average * duration;
            seconds[(int)tier] += duration;
        }

        public void RecordGraze(int count, float multiplier, bool peak)
        {
            double points = count * (double)settings.grazePoints * multiplier * (peak ? settings.peakMultiplier : 1);
            Grazes += count;
            GrazePoints += points;
            if (!peak) return;
            PeakGrazes += count;
            PeakPoints += points;
        }

        public void Finish(int hp)
        {
            HypeBonus = AverageHype * settings.averageWeight;
            TierBonus = seconds[0] * settings.low + seconds[1] * settings.hot +
                seconds[2] * settings.crazy + seconds[3] * settings.max;
            HealthBonus = hp * settings.hpBonus;
            // 구간 경계에서 누적된 부동소수점 오차만 보정한 뒤 한 번 내린다.
            FinalScore = (int)Math.Floor(GrazePoints + HypeBonus + TierBonus + HealthBonus + 1e-7);
            Grade = settings.Grade(FinalScore, hp);
        }
    }
}
