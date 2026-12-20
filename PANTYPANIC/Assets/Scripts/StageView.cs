using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace PantyPanic
{
    // 원본 아트와 대체 도형을 같은 표시 풀로 그린다. 그림 크기는 충돌에 관여하지 않는다.
    internal sealed partial class StageView : IDisposable
    {
        internal static readonly Color Mint = new Color32(83, 255, 226, 255);
        internal static readonly Color Pink = new Color32(255, 72, 145, 255);
        static readonly Color Gold = new Color32(255, 186, 62, 255);
        static readonly Color Violet = new Color32(185, 134, 255, 255);
        static readonly Color[] ShotColors = { Pink, Gold, Violet };
        internal static readonly Color[] ZoneColors = { Gold, Pink, Violet };
        internal static readonly Color[] TierColors = { Mint, Gold, Violet, Pink };
        readonly PerformanceEffects effects;
        readonly RoundSettings settings;
        readonly GameObject root = new GameObject("Concert");
        readonly List<Object> owned = new List<Object>();
        readonly SpriteRenderer player, hitbox, shadow, grazeRing, grazeGlow;
        readonly SpriteRenderer[] bullets, glows;
        readonly StageArt art;
        readonly Sprite fallbackPlayer, fallbackBullet;
        readonly SpriteRenderer[] waves = new SpriteRenderer[3];
        readonly SpriteRenderer[] echoes = new SpriteRenderer[3];
        readonly SpriteRenderer[] pulses = new SpriteRenderer[3];
        readonly StageHud hud;
        readonly Shader spriteShader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default")
            ?? Shader.Find("Sprites/Default");
        readonly Dictionary<Texture2D, Material> materials = new Dictionary<Texture2D, Material>();

        public StageView(RoundSettings settings, int capacity, StageArt art, PerformanceEffects effects)
        {
            this.settings = settings;
            this.art = art;
            this.effects = effects;
            hud = new StageHud(settings, effects, art);
            Sprite spot = MakeSprite(64, 64, StageShapes.SoftSpot());
            SetupFestival(spot);
            Sprite ring = MakeSprite(128, 128, StageShapes.Ring());
            for (int i = 0; i < waves.Length; i++)
            {
                string zone = ((Section)i).ToString();
                waves[i] = Make(zone + " wave", ring, 5, 1, 1);
                echoes[i] = Make(zone + " echo", ring, 5, 1, 1);
                pulses[i] = Make(zone + " response", ring, 5, 1, 1);
            }
            shadow = Make("Foot shadow", spot, 2, 0.96f, 0.22f);
            grazeGlow = Make("Graze glow", spot, 5, 1, 1);
            grazeRing = Make("Graze", ring, 5, 1, 1);
            fallbackPlayer = MakeSprite(64, 64, StageShapes.Player());
            fallbackBullet = MakeSprite(64, 64, StageShapes.Disc(false));
            player = Make("Player", fallbackPlayer, 6, 0.78f, 0.78f);
            hitbox = Make("Hit circle", MakeSprite(64, 64, StageShapes.Disc(true)), 9, 1, 1);
            PrepareShot(art.gray, new Color32(27, 30, 44, 238), new Color32(161, 207, 236, 78));
            PrepareShot(art.red, new Color32(255, 213, 191, 200), new Color32(251, 69, 52, 91));
            PrepareShot(art.black, new Color32(224, 245, 255, 246), new Color32(121, 188, 238, 94));
            PrepareShot(art.pink, new Color32(255, 246, 254, 255), new Color32(255, 49, 171, 155));
            bullets = new SpriteRenderer[capacity];
            glows = new SpriteRenderer[capacity];
            var pool = new GameObject("Bullet pool").transform;
            pool.SetParent(root.transform, false);
            for (int i = 0; i < capacity; i++)
            {
                bullets[i] = Make("Shot " + i, fallbackBullet, 8, 1, 1);
                bullets[i].transform.SetParent(pool, false);
                bullets[i].gameObject.SetActive(false);
                glows[i] = Make("Shot rim", fallbackBullet, 7, 1, 1);
                glows[i].transform.SetParent(bullets[i].transform, false);
                glows[i].enabled = false;
            }
        }

        Sprite MakeSprite(int width, int height, Color32[] pixels)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, width, height), Vector2.one * 0.5f,
                height, 0, SpriteMeshType.FullRect);
            owned.Add(sprite);
            owned.Add(texture);
            return sprite;
        }

        SpriteRenderer Make(string name, Sprite art, int order, float width, float height)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(root.transform, false);
            Bind(renderer, art);
            renderer.sortingOrder = order;
            Size(renderer, width, height);
            return renderer;
        }

        // 배경과 다른 스프라이트가 같은 텍스처로 그려지지 않도록 원본별로 재질을 공유한다.
        void Bind(SpriteRenderer renderer, Sprite sprite)
        {
            renderer.sprite = sprite;
            if (!spriteShader) return;
            var texture = sprite.texture;
            if (!materials.TryGetValue(texture, out Material material))
            {
                material = new Material(spriteShader) { mainTexture = texture };
                materials.Add(texture, material);
                owned.Add(material);
            }
            renderer.sharedMaterial = material;
        }

        static void Size(SpriteRenderer renderer, float width, float height)
        {
            var size = renderer.sprite.bounds.size;
            renderer.transform.localScale = new Vector3(width / size.x, height / size.y, 1);
        }

        // 같은 비율로만 확대한다. 커스텀 피벗이 실제 판정 중심과 일치한다.
        void Fit(SpriteRenderer renderer, Sprite sprite, float scale)
        {
            if (renderer.sprite != sprite) Bind(renderer, sprite);
            renderer.transform.localScale = new Vector3(scale, scale, 1);
        }

        public void Sync(RoundSimulation round)
        {
            SyncEffects(round);
            bool onStage = round.Running || round.State == RoundState.Paused;
            player.enabled = shadow.enabled = onStage;
            Sprite pose = art.Calling(round) && art.call ? art.call : art.idle;
            if (pose) Fit(player, pose, art.playerHeight / pose.bounds.size.y);
            else Fit(player, fallbackPlayer, 0.78f);
            player.flipX = round.FacingLeft;
            Vector2 center = StageSpace.Project(round.Position);
            player.transform.localPosition = center;
            shadow.transform.localPosition = center + Vector2.down * (pose ? art.playerHeight * 0.54f : 0.36f);
            shadow.color = new Color(0, 0, 0, effects.floorShadow);
            bool blink = round.Invincible && (int)((round.Elapsed - round.LastHitAt) * 12) % 2 == 0;
            player.color = new Color(1, 1, 1, blink ? 1 - effects.hitBlink : 1);
            hitbox.transform.localPosition = center;
            hitbox.enabled = onStage && round.Focused;
            Size(hitbox, settings.hitRadius * 2, settings.hitRadius * 2);

            for (int i = 0; i < bullets.Length; i++)
            {
                ref readonly var shot = ref round.Barrage.Slots[i];
                var body = bullets[i];
                if (body.gameObject.activeSelf != shot.Active) body.gameObject.SetActive(shot.Active);
                if (!shot.Active) continue;
                body.transform.localPosition = StageSpace.Project(shot.Position);
                BulletArt style = art.Style(shot);
                if (style.sprite)
                {
                    ShowShot(i, style, round.Elapsed, shot.FiredAt);
                }
                else
                {
                    glows[i].enabled = false;
                    Fit(body, fallbackBullet, settings.bulletRadius * 2);
                    body.transform.localRotation = Quaternion.identity;
                    Color tint = style == art.pink ? Pink : ShotColors[(int)shot.Pattern];
                    body.color = shot.Response ? Color.Lerp(tint, Color.white, 0.34f) : tint;
                }
            }
        }

        static void Ring(SpriteRenderer sprite, Vector2 position, float diameter, Color color, float alpha)
        {
            sprite.enabled = alpha > 0;
            if (!sprite.enabled) return;
            sprite.transform.localPosition = position;
            sprite.transform.localScale = new Vector3(diameter, diameter, 1);
            color.a = Mathf.Clamp01(alpha);
            sprite.color = color;
        }

        void SyncEffects(RoundSimulation round)
        {
            double now = round.Elapsed;
            Vector2 shake = round.Running ? effects.Shake(now - round.LastHitAt) : Vector2.zero;
            root.transform.localPosition = shake / StageSpace.Unit;
            SyncFestival(round);

            float age = Mathf.Clamp01((float)(now - round.Hype.LastGrazeAt) / 0.30f);
            Vector2 graze = StageSpace.Project(round.Hype.GrazePosition);
            float glow = (1 - age) * effects.grazeGlow;
            Ring(grazeGlow, graze, 1.4f + age, Mint, glow * (1 - age));
            Ring(grazeRing, graze, 0.50f + 0.94f * age, Color.Lerp(Color.white, Mint, age * 4), glow);

            for (int i = 0; i < round.Audience.Length; i++)
            {
                var zone = round.Audience[i];
                Color accent = ZoneColors[i];
                Vector2 target = StageSpace.Project(zone.Target);
                waves[i].enabled = echoes[i].enabled = zone.InFlight;
                if (zone.InFlight)
                {
                    float t = zone.Progress(now);
                    Vector2 origin = StageSpace.Project(zone.Origin);
                    Ring(waves[i], Vector2.Lerp(origin, target, t), 0.47f + t * 0.55f, accent, effects.soundWave);
                    Ring(echoes[i], Vector2.Lerp(origin, target, t - 0.15f), 0.32f + t * 0.42f,
                        Color.white, effects.soundWave * 0.78f);
                }
                float pulse = Mathf.Clamp01((float)(now - zone.LastBurstAt) / 0.36f);
                Ring(pulses[i], target, 0.5f + 2.2f * pulse, accent, (1 - pulse) * effects.soundWave);
            }
        }

        public void DrawHud(RoundSimulation round, string error, float menuAge, double introTime, float fade,
            LocalRecords records, bool recordsOpen) =>
            hud.Draw(round, error, (Vector2)root.transform.localPosition * StageSpace.Unit, menuAge, introTime,
                fade, records, recordsOpen);

        public void Dispose()
        {
            hud.Dispose();
            Object.Destroy(root);
            foreach (Object asset in owned) Object.Destroy(asset);
        }
    }
}
