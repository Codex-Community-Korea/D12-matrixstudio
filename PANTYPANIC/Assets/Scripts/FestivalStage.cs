using UnityEngine;

namespace PantyPanic
{
    internal sealed partial class StageView
    {
        // 원본 사진의 트러스에 달린 등기구 중심. 카메라 비율이 바뀌어도 사진과 함께 움직인다.
        static readonly int[] Fixtures = { 486, 542, 590, 711, 959, 1080, 1129, 1183 };
        static readonly Color Blue = new Color32(85, 157, 255, 255);
        static readonly Color Purple = new Color32(180, 117, 255, 255);
        static readonly Color Rose = new Color32(255, 55, 135, 255);
        static readonly Color WhiteLight = new Color32(240, 246, 255, 255);
        readonly SpriteRenderer[] cones = new SpriteRenderer[Fixtures.Length];
        readonly SpriteRenderer[] lamps = new SpriteRenderer[Fixtures.Length];
        readonly SpriteRenderer[] washes = new SpriteRenderer[Fixtures.Length];
        readonly SpriteRenderer[] crowds = new SpriteRenderer[3];
        readonly SpriteRenderer[] flashes = new SpriteRenderer[9];
        readonly Sprite[] quiet = new Sprite[3], cheering = new Sprite[3];
        SpriteRenderer backdrop;

        void SetupFestival(Sprite spot)
        {
            if (art.backdrop)
            {
                float width = 1672 * StageSpace.PhotoScale / StageSpace.Unit;
                var size = art.backdrop.bounds.size;
                backdrop = Make("Festival stage", art.backdrop, 0, width, width * size.y / size.x);
                backdrop.transform.localPosition = StageSpace.Photo(836, 470.5f);
            }
            var beam = MakeSprite(128, 128, StageShapes.Beam());
            for (int i = 0; i < Fixtures.Length; i++)
            {
                cones[i] = Make("Spotlight", beam, 1, 1, 1);
                lamps[i] = Make("Fixture", spot, 2, 1.2f, 1.2f);
                lamps[i].transform.localPosition = StageSpace.Photo(Fixtures[i], 123);
                washes[i] = Make("Floor wash", spot, 1, 3.3f, 0.97f);
            }

            // 양쪽 휴대폰이 잘리지 않는 경계로 나눈다. 원본을 복사하거나 픽셀을 읽지 않는다.
            Sprite panorama = art.audienceIdle ? art.audienceIdle : art.audienceHype;
            if (!panorama) return;
            Slice(panorama, quiet);
            if (art.audienceHype && art.audienceHype != panorama) Slice(art.audienceHype, cheering);
            for (int i = 0; i < crowds.Length; i++)
            {
                Vector2 size = quiet[i].bounds.size;
                crowds[i] = Make((Section)i + " audience", quiet[i], 3, size.x, size.y);
                for (int j = 0; j < 3; j++)
                    flashes[3 * i + j] = Make("Camera flash", spot, 4, 0.52f, 0.52f);
            }
        }

        void Slice(Sprite panorama, Sprite[] parts)
        {
            float[] cuts = { 0, 750f / 2172, 1440f / 2172, 1 };
            var rect = panorama.rect;
            float pixelsPerUnit = rect.width * StageSpace.Unit / 976;
            for (int i = 0; i < parts.Length; i++)
            {
                int left = Mathf.RoundToInt(cuts[i] * rect.width);
                int right = Mathf.RoundToInt(cuts[i + 1] * rect.width);
                var slice = new Rect(rect.x + left, rect.y, right - left, rect.height);
                parts[i] = Sprite.Create(panorama.texture, slice, Vector2.one * 0.5f,
                    pixelsPerUnit, 0, SpriteMeshType.FullRect);
                owned.Add(parts[i]);
            }
        }

        void SyncFestival(RoundSimulation round)
        {
            var timeline = round.Timeline;
            int tier = (int)round.Hype.Tier;
            float beat = (float)settings.music.Beats(round.Elapsed);
            float pulse = round.State == RoundState.Ready ? 0 : timeline.Pulse * effects.beatPulse;
            float peak = timeline.InPeak ? effects.peakBoost : 0;
            float entry = effects.Entry(round.Elapsed - settings.music.peakAt);
            float rise = effects.Rise(round);
            if (backdrop)
            {
                float light = effects.backdropBrightness * (1 - timeline.Fade * 0.65f);
                backdrop.color = new Color(light, light, light);
            }
            // 모든 연출은 공연 시각을 기준으로 계산해 정지와 재개를 따른다.
            float power = effects.lightIntensity * (1 - timeline.Fade) *
                (1 + 0.3f * timeline.Intensity + 0.28f * peak + 0.55f * entry + 0.42f * rise);
            for (int i = 0; i < Fixtures.Length; i++)
            {
                bool outerPair = i == 0 || i == 7;
                bool innerPair = i == 3 || i == 4;
                bool enabled = tier == 3 || peak > 0 || outerPair || innerPair || (tier >= 1 && (i == 1 || i == 6));
                cones[i].enabled = lamps[i].enabled = washes[i].enabled = enabled;
                if (!enabled) continue;
                Vector2 source = lamps[i].transform.localPosition;
                float side = i < 4 ? -1 : 1;
                float phase = Mathf.Min(i, 7 - i) * 1.37f;
                Color tint = tier == 0 ? WhiteLight : tier == 1 ? Purple : i % 2 == 0 ? Rose : Blue;
                float x = source.x * 1.26f;
                float y = -0.86f + (i % 2) * 0.68f;
                if (tier >= 3 || peak > 0)
                {
                    float angle = beat * 0.78f + phase;
                    x += side * (3.65f * Mathf.Sin(angle) - 1.45f) * effects.sweep;
                    y += Mathf.Cos(angle) * 0.94f * effects.sweep;
                }
                else if (tier == 2)
                    x += side * (4.1f * Mathf.Sin(beat * 0.55f + phase) - 2) * effects.sweep;
                else if (tier == 1)
                    x += side * Mathf.Sin(beat * 0.38f + phase) * effects.sweep;

                var target = new Vector2(Mathf.Clamp(x, -7, 7), Mathf.Clamp(y, -2.5f, 0.58f));
                Vector2 delta = target - source;
                cones[i].transform.localPosition = (source + target) * 0.5f;
                cones[i].transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(delta.x, -delta.y) * Mathf.Rad2Deg);
                float width = tier == 0 ? 2.6f : 2.15f;
                Size(cones[i], width, delta.magnitude);
                washes[i].transform.localPosition = target;
                float strength = power * (0.085f + 0.024f * tier + pulse * (tier == 0 && peak == 0 ? 0 : 0.08f));
                cones[i].color = Alpha(tint, Mathf.Min(0.34f, strength));
                washes[i].color = Alpha(tint, Mathf.Min(0.27f, strength * 0.9f));
                lamps[i].color = Alpha(tint, strength * 2.8f);
            }

            float left = -488 / StageSpace.Unit;
            for (int i = 0; i < crowds.Length; i++)
            {
                var crowd = crowds[i];
                if (!crowd) continue;
                bool called = round.Audience[i].Active(round.Elapsed);
                bool loud = called || tier >= 2;
                Sprite image = loud && cheering[i] ? cheering[i] : quiet[i];
                if (crowd.sprite != image) Bind(crowd, image);
                float call = called ? effects.callReaction : 0;
                float jump = tier == 3 ? 10 : tier == 2 ? 5 : tier == 1 ? 2.6f : 0;
                float lift = effects.crowdMotion * Mathf.Min(21, (jump + 4 * peak + 6 * call) * pulse + 4 * call);
                Vector2 size = image.bounds.size;
                crowd.transform.localPosition = new Vector2(left + size.x / 2, (270 - 284 + lift) / StageSpace.Unit - size.y / 2);
                left += size.x;
                float energy = (round.AutoLit(i) ? 0.09f : 0) + 0.25f * call + 0.04f * tier + 0.12f * pulse * peak;
                Color shade = Color.Lerp(new Color(0.71f, 0.73f, 0.8f), Color.white, energy * 2);
                crowd.color = Color.Lerp(shade, ZoneColors[i], 0.18f * call);

                // 3개 구역에서 작은 카메라 불빛을 엇갈리게 터뜨린다.
                for (int j = 0; j < 3; j++)
                {
                    int index = i * 3 + j;
                    var flash = flashes[index];
                    float period = peak > 0 ? 1.5f : 4;
                    float elapsed = Mathf.Repeat(beat + index * 1.63f, period);
                    float alpha = Mathf.Clamp01(1 - elapsed * 5) * effects.cameraFlashes *
                        (peak + entry + call * 0.7f + (tier == 3 ? 0.85f : tier == 2 ? 0.38f : 0));
                    flash.enabled = alpha > 0;
                    if (!flash.enabled) continue;
                    float flashX = i * 320 + 64 + 99 * j + (index * 17 % 23);
                    float flashY = 458 + index * 19 % 26 - lift;
                    flash.transform.localPosition = StageSpace.World(flashX, flashY);
                    flash.color = Alpha(WhiteLight, alpha);
                }
            }
        }

        static Color Alpha(Color color, float alpha)
        {
            color.a = Mathf.Clamp01(alpha);
            return color;
        }
    }
}
