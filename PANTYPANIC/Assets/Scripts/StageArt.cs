using System;
using UnityEngine;

namespace PantyPanic
{
    [Serializable]
    public sealed class BulletArt
    {
        public Sprite sprite;
        [Min(0.01f), Tooltip("Visible width excluding transparent padding. Independent of collision radius.")]
        public float width;
        [Tooltip("Degrees per second. Use a negative value for clockwise rotation.")]
        public float degreesPerSecond;

        public BulletArt(float width, float speed)
        {
            this.width = width;
            degreesPerSecond = speed;
        }

        internal float Angle(double elapsed, double firedAt) =>
            (float)((elapsed - firedAt) * degreesPerSecond % 360.0);
    }

    [Serializable]
    public sealed class StageArt
    {
        [Header("Performer")]
        public Sprite idle;
        public Sprite call;
        [Min(0.1f)] public float playerHeight = 1.03f;
        [Min(0)] public float callSeconds = 0.5f;

        [Header("Shots")]
        public BulletArt gray = new BulletArt(0.39f, 48);
        public BulletArt red = new BulletArt(0.39f, -60);
        public BulletArt black = new BulletArt(0.39f, 78);
        public BulletArt pink = new BulletArt(0.40f, -90);
        [Min(2)] public int pinkEvery = 4;

        [Header("Festival")]
        public Sprite backdrop;
        public Sprite audienceIdle;
        public Sprite audienceHype;

        [Header("Title and report")]
        public Sprite titleLogo;
        public Sprite victory;
        public Sprite fail;
        [Range(0, 0.08f)] public float logoPulse = 0.022f;
        [Range(0, 1)] public float introVolume = 0.68f;
        [Range(0.1f, 3)] public float countSeconds = 1.15f;

        internal Sprite Portrait(string grade) => grade switch
        {
            "S" or "A" when victory => victory,
            "F" when fail => fail,
            _ => idle
        };

        // 절대 종료 시각을 비교해 0.7 - 0.2 같은 부동소수점 오차로 한 프레임 더 남지 않게 한다.
        internal bool Calling(RoundSimulation round) =>
            (round.Running || round.State == RoundState.Paused) &&
            round.Elapsed + 1e-8 < round.LastCallAt + callSeconds;

        internal BulletArt Style(in Bullet shot)
        {
            if (shot.MaxSequence > 0 && (shot.MaxSequence - 1) % Math.Max(2, pinkEvery) == 0)
                return pink;
            return shot.Pattern switch
            {
                Pattern.Fan => red,
                Pattern.Spiral => black,
                _ => gray
            };
        }

#if UNITY_EDITOR
        // 씬을 열어 둔 상태에서 파일을 추가했거나 메타데이터가 다시 만들어진 경우에도 Play에서 찾는다.
        internal void ResolveMissing()
        {
            if (!idle) idle = Find("Player/Player_Idle");
            if (!call) call = Find("Player/Player_Call");
            if (!gray.sprite) gray.sprite = Find("Bullets/Bullet_Gray");
            if (!red.sprite) red.sprite = Find("Bullets/Bullet_Red");
            if (!black.sprite) black.sprite = Find("Bullets/Bullet_Black");
            if (!pink.sprite) pink.sprite = Find("Bullets/Bullet_Pink");
            if (!backdrop) backdrop = Find("Background/Stage_Background");
            if (!audienceIdle) audienceIdle = Find("Audience/Audience_Idle");
            if (!audienceHype) audienceHype = Find("Audience/Audience_Hype");
            if (!titleLogo) titleLogo = Find("UI/Title_Logo");
            if (!victory) victory = Find("Player/Player_Victory");
            if (!fail) fail = Find("Player/Player_Fail");
        }

        static Sprite Find(string name)
        {
            string path = name + ".png";
            var sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/" + path);
            return sprite ? sprite : UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/" + path);
        }
#endif
    }
}
