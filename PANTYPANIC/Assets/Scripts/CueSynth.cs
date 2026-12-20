using System;
using UnityEngine;

namespace PantyPanic
{
    // 씬을 준비할 때만 PCM을 생성한다. 게임에서 쓰는 난수와 무관한 고정 시드다.
    internal sealed class CueSynth : IDisposable
    {
        const int Rate = 48000;
        const float Tau = 2 * Mathf.PI;
        public readonly AudioClip graze, hit, call, rise, horn, stamp, click, clap;

        public CueSynth()
        {
            var random = new System.Random(83);
            float slow = 0, fast = 0;
            float Air(float bandwidth)
            {
                float noise = (float)random.NextDouble() * 2 - 1;
                slow += 0.11f * (noise - slow);
                fast += bandwidth * (noise - fast);
                return fast - slow;
            }

            // 짧게 열렸다 닫히는 대역 잡음과 지나가며 낮아지는 휘파람.
            graze = Make("Graze wind", 0.115f, t =>
            {
                float gust = Mathf.Sin(Mathf.PI * t / 0.115f);
                return gust * gust * (Air(0.32f + 0.52f * gust) + 0.13f * Sweep(t, 2760, -14700));
            });

            hit = Make("Body hit", 0.36f, t =>
            {
                float thump = Drop(t, 62, 215, 33) * Mathf.Exp(-13 * t);
                float wobble = Mathf.Sin(Tau * 164 * t + 2.25f * Mathf.Sin(Tau * 9 * t));
                return thump + 0.74f * Air(0.91f) * Mathf.Exp(-46 * t)
                    + 0.48f * wobble * Mathf.Sin(Mathf.Min(1, t * 14) * 1.57f) * Mathf.Exp(-7 * t);
            });

            // 808 계열의 킥에 작은 스피커에서도 들리는 배음과 하강 음파를 더한다.
            call = Make("Call bass", 0.36f, t =>
            {
                float sub = Drop(t, 57, 137, 48) + 0.38f * Drop(t, 114, 274, 48);
                return sub * Mathf.Exp(-7.5f * t) + 0.38f * Drop(t, 210, 956, 14) * Mathf.Exp(-9 * t)
                    + 0.22f * Air(0.85f) * Mathf.Exp(-83 * t);
            });
            clap = Make("Response clap", 0.19f, t =>
                Air(0.68f) * (Mathf.Exp(-23 * t) + 0.55f * Mathf.Exp(-180 * Mathf.Abs(t - 0.024f))));

            rise = Make("Hype rise", 0.43f, t =>
                Sweep(t, 330, 1820) * Mathf.Exp(-5 * t) + Chime(t - 0.09f, 660)
                + Chime(t - 0.17f, 988) + Chime(t - 0.25f, 1320));
            horn = Make("Max DJ horn", 0.86f, t =>
                Horn(t, 0.19f) + Horn(t - 0.235f, 0.55f) + 0.16f * Horn(t - 0.335f, 0.51f));

            stamp = Make("Grade impact", 0.65f, t =>
                1.25f * Drop(t, 48, 174, 31) * Mathf.Exp(-6.4f * t)
                + Air(0.93f) * (1.74f * Mathf.Exp(-35 * t) + 0.23f * Mathf.Exp(-6.5f * t))
                + 0.4f * Sweep(t, 146, -80) * Mathf.Exp(-8 * t) + 0.2f * Chime(t, 1174));
            click = Make("Menu click", 0.065f, t =>
                Sweep(t, 1046, 6700) * Mathf.Exp(-53 * t) + 0.8f * Air(0.94f) * Mathf.Exp(-110 * t));
        }

        static float Sweep(float t, float hz, float slope) =>
            Mathf.Sin(Tau * t * (hz + 0.5f * slope * t));

        // 순간 주파수가 지수적으로 떨어지는 발진기의 위상.
        static float Drop(float t, float hz, float extra, float rate) =>
            Mathf.Sin(Tau * (hz * t + extra * (1 - Mathf.Exp(-rate * t)) / rate));

        static float Chime(float t, float hz) => t <= 0 ? 0 :
            Mathf.Sin(Tau * hz * t) * Mathf.Clamp01(240 * t) * Mathf.Exp(-14 * t);

        static float Horn(float t, float duration)
        {
            if (t <= 0 || t >= duration) return 0;
            float phase = Tau * (369 * t + 0.68f * (1 - Mathf.Exp(-72 * t)) - 18 * t * t);
            float brass = Mathf.Sin(phase) + 0.62f * Mathf.Sin(phase * 2) + 0.4f * Mathf.Sin(phase * 3)
                + 0.28f * Mathf.Sin(phase * 4) + 0.15f * Mathf.Sin(phase * 5);
            return (brass + 0.5f * Mathf.Sin(phase * 1.258f)) *
                Mathf.Clamp01(t * 110) * Mathf.Clamp01((duration - t) * 14);
        }

        static AudioClip Make(string name, float seconds, Func<float, float> sample)
        {
            var data = new float[Mathf.RoundToInt(seconds * Rate)];
            float peak = 0;
            for (int i = 0; i < data.Length; i++)
            {
                float edge = Mathf.Clamp01(Mathf.Min(i / 96f, (data.Length - 1 - i) / 720f));
                float v = (float)Math.Tanh(sample(i / (float)Rate)) * edge;
                peak = Mathf.Max(peak, Mathf.Abs(v));
                data[i] = v;
            }
            float gain = 0.88f / Mathf.Max(0.01f, peak);
            for (int i = 0; i < data.Length; i++) data[i] *= gain;
            var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        public void Dispose()
        {
            foreach (var clip in new[] { graze, hit, call, clap, rise, horn, stamp, click })
                UnityEngine.Object.Destroy(clip);
        }
    }
}
