using System;
using UnityEngine;

namespace PantyPanic
{
    // 두 소스를 번갈아 예약한다. 인트로만 반복하고 본 공연 재생기의 샘플 위치는 건드리지 않는다.
    internal sealed class TitleMusic
    {
        readonly AudioClip song;
        readonly AudioSource[] sources = new AudioSource[2];
        readonly double[] starts = new double[2];
        double length;
        int next;
        public double Position { get; private set; }

        public TitleMusic(GameObject owner, AudioClip song)
        {
            this.song = song;
            for (int i = 0; i < sources.Length; i++)
            {
                var source = owner.AddComponent<AudioSource>();
                source.playOnAwake = false;
                source.loop = false;
                source.spatialBlend = 0;
                source.clip = song;
                sources[i] = source;
            }
        }

        public void Update(MusicSettings music, float gain)
        {
            double intro = song && song.loadState == AudioDataLoadState.Loaded
                ? Math.Min(music.mainAt, (double)song.samples / song.frequency) : 0;
            if (intro <= 0.1)
            {
                if (length > 0) Stop();
                return;
            }
            double now = AudioSettings.dspTime;
            if (length != intro || now >= starts[1 - next] + length)
            {
                // 처음 들어왔거나 두 예약을 모두 지나친 경우에만 새 기준점을 잡는다.
                Stop();
                length = intro;
                next = 0;
                Schedule(0, now + 0.06);
                Schedule(1, starts[0] + length);
            }
            if (now >= starts[next] + length)
            {
                Schedule(next, starts[1 - next] + length);
                next = 1 - next;
            }
            Position = Math.Max(0, now - starts[next]);
            double edge = Math.Min(Position, length - Position);
            float volume = music.volume * gain * Mathf.Clamp01((float)edge / 0.055f);
            sources[0].volume = sources[1].volume = volume;
        }

        void Schedule(int i, double start)
        {
            starts[i] = start;
            sources[i].timeSamples = 0;
            sources[i].PlayScheduled(start);
            sources[i].SetScheduledEndTime(start + length);
        }

        public void Stop()
        {
            foreach (var source in sources)
                if (source) source.Stop();
            length = Position = 0;
        }
    }
}
