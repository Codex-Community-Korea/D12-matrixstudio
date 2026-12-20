using System;
using UnityEngine;

namespace PantyPanic
{
    // DSP 시계로 오디오 버퍼 사이를 보간하고 실제 샘플 위치와 어긋나면 다시 맞춘다.
    internal sealed class MusicPlayback
    {
        readonly AudioSource source;
        readonly AudioClip clip;
        const double Lead = 0.06;
        const double DriftLimit = 0.05;
        double scheduled, origin, position;
        bool reschedule;

        public MusicPlayback(AudioSource source, AudioClip clip)
        {
            this.source = source;
            this.clip = clip;
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0;
            source.pitch = 1;
            source.clip = clip;
            if (clip != null && clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        }

        public string Check(MusicSettings music, double start)
        {
            if (clip == null || clip.loadState == AudioDataLoadState.Failed) return "Main BGM missing or unreadable";
            if (clip.loadState != AudioDataLoadState.Loaded) return "Loading BGM - press SPACE again";
            if (!music.Valid((double)clip.samples / clip.frequency)) return "Check section times, BPM and track length";
            if (start < 0 || start >= music.endAt) return "Test start must be before the show ends";
            return null;
        }

        public void Play(double start, float volume)
        {
            Stop();
            position = start;
            source.volume = volume;
            source.timeSamples = (int)Math.Round(start * clip.frequency);
            scheduled = AudioSettings.dspTime + Lead;
            origin = scheduled - start;
            source.PlayScheduled(scheduled);
        }

        public bool TryRead(double endAt, out double now)
        {
            double dsp = AudioSettings.dspTime;
            now = position;
            if (dsp < scheduled) return true;
            double predicted = dsp - origin;
            if (!source.isPlaying)
            {
                // 프레임 정지 중 파일 전체가 끝난 경우와 재생 실패를 구분한다.
                if (predicted >= clip.length && position > 0)
                {
                    now = endAt;
                    return true;
                }
                return dsp - scheduled < 0.25;
            }
            double sample = (double)source.timeSamples / clip.frequency;
            if (Math.Abs(sample - predicted) > DriftLimit)
            {
                origin = dsp - sample;
                predicted = sample;
            }
            now = position = Math.Max(position, Math.Min(endAt, predicted));
            return true;
        }

        public void Pause()
        {
            reschedule = AudioSettings.dspTime < scheduled || !source.isPlaying;
            if (reschedule) source.Stop();
            else source.Pause();
        }

        public void Resume()
        {
            if (reschedule)
            {
                Play(position, source.volume);
                return;
            }
            source.UnPause();
            scheduled = AudioSettings.dspTime;
            origin = scheduled - position;
        }

        public void Stop()
        {
            if (source != null) source.Stop();
            scheduled = origin = position = 0;
            reschedule = false;
        }
    }
}
