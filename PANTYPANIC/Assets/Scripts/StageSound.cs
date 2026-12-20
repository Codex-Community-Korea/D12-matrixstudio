using System;
using UnityEngine;

namespace PantyPanic
{
    // 공연 이벤트를 읽기만 한다. 메뉴 시간은 정지한 공연 시계와 분리한다.
    internal sealed class StageSound : IDisposable
    {
        readonly PerformanceEffects mix;
        readonly CueSynth sounds = new CueSynth();
        readonly AudioSource cues, wind, crowd;
        readonly AudioClip cheer, boo;
        double through, nextGraze;
        int calls;
        bool inPeak, stamped;
        float crowdEnd, crowdLevel;

        public StageSound(GameObject owner, PerformanceEffects effects, AudioClip cheer, AudioClip boo)
        {
            mix = effects;
            this.cheer = cheer;
            this.boo = boo;
            cues = Channel(owner);
            wind = Channel(owner);
            wind.clip = sounds.graze;
            crowd = Channel(owner);
            Prepare(cheer, "Crowd_Cheer");
            Prepare(boo, "Crowd_Boo");
        }

        static AudioSource Channel(GameObject owner)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = source.loop = false;
            source.spatialBlend = 0;
            source.priority = 160;
            return source;
        }

        static void Prepare(AudioClip clip, string name)
        {
            if (!clip || clip.loadState == AudioDataLoadState.Failed ||
                (clip.loadState == AudioDataLoadState.Unloaded && !clip.LoadAudioData()))
                Debug.LogWarning($"SFX unavailable: {name}. Check Main Camera / Panic Stage.");
        }

        void Play(AudioClip clip, float level)
        {
            float gain = mix.cueVolume * level;
            if (gain > 0) cues.PlayOneShot(clip, gain);
        }

        public void Select() => Play(sounds.click, mix.clickVolume);

        public void Reset()
        {
            cues.Stop();
            wind.Stop();
            crowd.Stop();
            crowdEnd = crowdLevel = 0;
            through = double.NegativeInfinity;
            nextGraze = 0;
            calls = 0;
            inPeak = stamped = false;
        }

        public void BeginShow()
        {
            Reset();
            React(cheer, mix.startCheerVolume, 1.85f);
        }

        public void Pause()
        {
            cues.Pause();
            wind.Pause();
            crowd.Pause();
        }

        public void Resume()
        {
            cues.UnPause();
            wind.UnPause();
            crowd.UnPause();
        }

        // 한 채널에서만 관객음을 재생한다. 환호 도중 더 큰 반응이 오면 현재 위치에서 이어 간다.
        void React(AudioClip clip, float level, float seconds)
        {
            if (!clip || clip.loadState != AudioDataLoadState.Loaded || level * mix.audienceVolume <= 0) return;
            if (crowd.clip == clip && crowd.isPlaying)
            {
                crowdLevel = Mathf.Max(crowdLevel, level);
                crowdEnd = Mathf.Min(clip.length, Mathf.Max(crowdEnd, CrowdTime + seconds));
                return;
            }
            crowd.Stop();
            crowd.clip = clip;
            crowdEnd = Mathf.Min(seconds, clip.length);
            crowdLevel = level;
            crowd.volume = level * mix.audienceVolume;
            crowd.Play();
        }

        float CrowdTime => (float)crowd.timeSamples / crowd.clip.frequency;

        void FadeCrowd()
        {
            if (!crowd.isPlaying) return;
            float left = crowdEnd - CrowdTime;
            if (left <= 0) crowd.Stop();
            else crowd.volume = crowdLevel * mix.audienceVolume * Mathf.Clamp01(left / 0.22f);
        }

        // 같은 프레임에 모인 근접·CALL·응답은 종류별로 한 번만 울린다.
        public void Sync(RoundSimulation round)
        {
            double now = round.Elapsed;
            bool hit = round.LastHitAt > through;
            if (round.State == RoundState.Result)
            {
                // 마지막 피격만 남긴다. 실패 직전 환호가 야유나 성적표에 섞이지 않게 한다.
                cues.Stop();
                wind.Stop();
                crowd.Stop();
                if (hit) Play(sounds.hit, mix.hitVolume);
                return;
            }

            if (hit) Play(sounds.hit, mix.hitVolume);
            else if (round.Hype.LastGrazeAt > through && now >= nextGraze && !wind.isPlaying)
            {
                wind.volume = mix.cueVolume * mix.grazeVolume;
                if (wind.volume > 0) wind.Play();
                nextGraze = now + mix.grazeInterval;
            }

            if (round.Stats.Calls > calls) Play(sounds.call, mix.callVolume);
            calls = round.Stats.Calls;
            foreach (var section in round.Audience)
            {
                if (section.LastBurstAt <= through) continue;
                Play(sounds.clap, mix.responseVolume);
                break;
            }

            bool entering = !inPeak && round.Timeline.InPeak;
            bool rising = round.Hype.TierRose && round.Hype.TierChangedAt > through;
            if (rising)
            {
                bool max = round.Hype.Tier == HypeTier.Max;
                Play(sounds.rise, mix.riseVolume * (max ? 0.6f : 1));
                if (max) Play(sounds.horn, mix.hornVolume);
            }
            if (entering) React(cheer, mix.peakCheerVolume, 2.8f);
            else if (rising)
            {
                int tier = (int)round.Hype.Tier;
                React(cheer, mix.riseCheerVolume * (0.7f + 0.1f * tier), 0.85f + 0.3f * tier);
            }
            FadeCrowd();
            inPeak = round.Timeline.InPeak;
            through = now;
        }

        public void Report(string grade, float age, float countSeconds)
        {
            if (!stamped && age >= countSeconds)
            {
                stamped = true;
                Play(sounds.stamp, mix.impactVolume);
                switch (grade)
                {
                    case "S": React(cheer, mix.gradeCheerVolume, 4.44f); break;
                    case "A": React(cheer, mix.gradeCheerVolume * 0.86f, 3.15f); break;
                    case "D": React(boo, mix.booVolume * 0.82f, 1.9f); break;
                    case "F": React(boo, mix.booVolume, 2.592f); break;
                }
            }
            FadeCrowd();
        }

        public void Dispose()
        {
            if (cues) cues.Stop();
            if (wind) wind.Stop();
            if (crowd) crowd.Stop();
            sounds.Dispose();
        }
    }
}
