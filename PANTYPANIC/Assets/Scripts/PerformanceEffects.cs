using System;
using UnityEngine;

namespace PantyPanic
{
    [Serializable]
    public sealed class PerformanceEffects
    {
        [Header("Stage and LED")]
        [Range(0, 1)] public float backdropBrightness = 0.64f;
        [Range(0, 1)] public float floorShadow = 0.72f;
        [Range(0, 1)] public float grayShotShadow = 0.92f;
        [Range(0, 1)] public float blackShotGlow = 1f;
        [Range(0, 1)] public float shotRim = 0.9f;
        [Range(0, 1)] public float ledBrightness = 0.95f;
        [Range(0, 2)] public float equalizer = 1f;

        [Header("Spotlights")]
        [Range(0, 2)] public float lightIntensity = 1f;
        [Range(0, 2)] public float sweep = 1f;
        [Range(0, 2)] public float beatPulse = 1f;
        [Range(0, 2)] public float peakBoost = 1f;
        [Range(0, 4)] public float peakEntrySeconds = 1.6f;

        [Header("Audience")]
        [Range(0, 2)] public float crowdMotion = 1f;
        [Range(0, 2)] public float callReaction = 1f;
        [Range(0, 2)] public float cameraFlashes = 0.8f;

        [Header("Gameplay feedback")]
        [Range(0, 2)] public float soundWave = 1f;
        [Range(0, 1)] public float grazeGlow = 0.85f;
        [Range(0, 2)] public float tierRise = 1f;
        [Range(0, 1)] public float hitBlink = 0.65f;
        [Range(0, 8)] public float shakePixels = 3.2f;
        [Range(0, 0.5f)] public float shakeSeconds = 0.17f;

        [Header("Sound masters")]
        [Range(0, 1)] public float cueVolume = 0.27f;
        [Range(0, 1)] public float audienceVolume = 0.21f;

        [Header("Synthesized cues")]
        [Range(0, 1)] public float grazeVolume = 0.58f;
        [Range(0, 1)] public float hitVolume = 0.92f;
        [Range(0, 1)] public float callVolume = 0.86f;
        [Range(0, 1)] public float responseVolume = 0.4f;
        [Range(0, 1)] public float riseVolume = 0.68f;
        [Range(0, 1)] public float hornVolume = 0.62f;
        [Range(0, 1)] public float impactVolume = 1f;
        [Range(0, 1)] public float clickVolume = 0.6f;
        [Range(0.12f, 0.5f)] public float grazeInterval = 0.14f;

        [Header("Crowd reactions")]
        [Range(0, 1)] public float startCheerVolume = 0.66f;
        [Range(0, 1)] public float riseCheerVolume = 0.59f;
        [Range(0, 1)] public float peakCheerVolume = 0.9f;
        [Range(0, 1)] public float gradeCheerVolume = 1f;
        [Range(0, 1)] public float booVolume = 0.76f;

        internal float Rise(RoundSimulation round) => round.Hype.TierRose
            ? tierRise * Mathf.Clamp01(1 - (float)(round.Elapsed - round.Hype.TierChangedAt) / 0.75f) : 0;

        internal float Entry(double sincePeak) => sincePeak >= 0 && peakEntrySeconds > 0
            ? peakBoost * Mathf.Clamp01(1 - (float)sincePeak / peakEntrySeconds) : 0;

        internal Vector2 Shake(double sinceHit)
        {
            if (sinceHit >= shakeSeconds || shakeSeconds <= 0 || sinceHit < 0) return Vector2.zero;
            float t = (float)sinceHit / shakeSeconds;
            return new Vector2(Mathf.Cos(t * 23), 0.65f * Mathf.Sin(t * 29)) * (shakePixels * (1 - t) * (1 - t));
        }
    }

    // 960×540 기준 화면. 원본 사진의 LED와 트러스, 무대 뒤/앞 가장자리에 맞춘 표시 전용 좌표.
    internal static class StageSpace
    {
        public const float Unit = 54f;
        public const float PhotoScale = 1056f / 1672f;
        public static float Fit(int width, int height) => Mathf.Min(width / 960f, height / 540f);
        public static Vector2 World(float x, float y) => new Vector2((x - 480) / Unit, (270 - y) / Unit);
        public static Vector2 Photo(float x, float y) => World(-48 + PhotoScale * x, -12 + PhotoScale * y);

        // 같은 원근 변환을 적용해 직선 탄도와 플레이어·음파의 접점을 유지한다.
        public static Vector2 Project(Vector2 point)
        {
            float depth = (3.55f - point.y) / 6.10f;
            float perspective = 0.70f / Mathf.Max(0.5f, 1 - 0.30f * depth);
            return new Vector2(point.x * 0.98f * perspective, (76 - 216 * depth * perspective) / Unit);
        }
    }
}
