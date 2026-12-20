using UnityEngine;
using UnityEngine.InputSystem;

namespace PantyPanic
{
    [DisallowMultipleComponent, RequireComponent(typeof(Camera))]
    public sealed class PanicStage : MonoBehaviour
    {
        [SerializeField] AudioClip mainBgm = null;
        [SerializeField] AudioClip crowdCheer = null;
        [SerializeField] AudioClip crowdBoo = null;
#if UNITY_EDITOR
        [SerializeField, Min(0), Tooltip("Editor only. Start at a track position in seconds. Default 0.")]
        float testStartSeconds = 0;
#endif
        [SerializeField] RoundSettings settings = new RoundSettings();
        [SerializeField] StageArt art = new StageArt();
        [SerializeField] PerformanceEffects effects = new PerformanceEffects();

        Camera stageCamera;
        RoundSimulation round;
        LocalRecords records;
        bool recordsOpen;
        StageView view;
        GameObject menuAndCueAudio;
        MusicPlayback playback;
        TitleMusic intro;
        StageSound sound;
        string error;
        const float FadeSeconds = 0.16f;
        double leavingTitle = double.NegativeInfinity;
        double revealAt = double.NegativeInfinity;
        double menuSince;

        // Play 중 스크립트 재컴파일 시 일반 C# 객체는 사라지고 Awake는 다시 호출되지 않는다.
        // 한 번의 활성화에 속한 화면과 음원을 함께 준비하고 해제한다.
        void OnEnable()
        {
            error = null;
            recordsOpen = false;
            records = LocalRecords.Load();
            leavingTitle = revealAt = double.NegativeInfinity;
            stageCamera = GetComponent<Camera>();
            stageCamera.orthographic = true;
            stageCamera.clearFlags = CameraClearFlags.SolidColor;
            stageCamera.backgroundColor = Color.black;
            FitCamera();
            var audio = GetComponent<AudioSource>();
            if (audio == null) audio = gameObject.AddComponent<AudioSource>();
            playback = new MusicPlayback(audio, mainBgm);
            menuAndCueAudio = new GameObject("Title and cues");
            menuAndCueAudio.transform.SetParent(transform, false);
            intro = new TitleMusic(menuAndCueAudio, mainBgm);
            round = new RoundSimulation(settings);
#if UNITY_EDITOR
            art.ResolveMissing();
            // 씬이 열린 상태에서 새 에셋을 가져온 경우에도 Play에서 연결한다.
            if (!crowdCheer) crowdCheer = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Crowd_Cheer.mp3");
            if (!crowdBoo) crowdBoo = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/SFX/Crowd_Boo.mp3");
#endif
            sound = new StageSound(menuAndCueAudio, effects, crowdCheer, crowdBoo);
            view = new StageView(settings, round.Barrage.Slots.Length, art, effects);
            menuSince = Time.unscaledTimeAsDouble;
            view.Sync(round);
        }

        void FitCamera()
        {
            // 16:9 무대를 자르지 않고 더 넓거나 높은 부분은 여백으로 남긴다.
            float scale = StageSpace.Fit(stageCamera.pixelWidth, stageCamera.pixelHeight);
            if (scale > 0) stageCamera.orthographicSize = stageCamera.pixelHeight / (2 * StageSpace.Unit * scale);
        }

        void BeginShow()
        {
            double start = 0;
#if UNITY_EDITOR
            start = testStartSeconds;
#endif
            error = playback.Check(settings.music, start);
            if (error == null && (settings.calls.burstInterval <= 0 || settings.hype.grazeRadius <= settings.hitRadius))
                error = "Check call timing and graze radius";
            var h = settings.hype;
            if (error == null && !(0 < h.hot.threshold && h.hot.threshold < h.crazy.threshold &&
                h.crazy.threshold < h.max.threshold)) error = "Check HYPE thresholds";
            var scoring = settings.scoring;
            if (error == null && !(scoring.gradeC < scoring.gradeB && scoring.gradeB < scoring.gradeA &&
                scoring.gradeA < scoring.gradeS)) error = "Check grade thresholds";
            if (error != null)
            {
                Debug.LogWarning(error, this);
                return;
            }
            intro.Stop();
            round.StartOrRestart(start);
            sound.BeginShow();
            revealAt = Time.unscaledTimeAsDouble;
            playback.Play(start, settings.music.volume);
        }

        float TitleFade(double now) => double.IsNegativeInfinity(leavingTitle)
            ? 0 : Mathf.Clamp01((float)(now - leavingTitle) / FadeSeconds);

        void UpdateMenu(bool space, bool escape, bool toggleRecords)
        {
            double now = Time.unscaledTimeAsDouble;
            if (round.State == RoundState.Result)
            {
                if (escape)
                {
                    sound.Reset();
                    sound.Select();
                    playback.Stop();
                    round.ReturnToTitle();
                    menuSince = now;
                    error = null;
                }
                else if (space)
                {
                    BeginShow();
                    sound.Select();
                }
                else sound.Report(round.Stats.Grade, (float)(now - menuSince), art.countSeconds);
                return;
            }

            if (double.IsNegativeInfinity(leavingTitle) && (toggleRecords || (recordsOpen && escape)))
            {
                recordsOpen = !recordsOpen;
                sound.Select();
            }
            else if (!recordsOpen && space && double.IsNegativeInfinity(leavingTitle))
            {
                sound.Select();
                leavingTitle = now;
            }
            float fade = TitleFade(now);
            intro.Update(settings.music, art.introVolume * (1 - fade));
            if (fade < 1) return;
            leavingTitle = double.NegativeInfinity;
            BeginShow();
        }

        void PauseShow()
        {
            if (round == null || !round.Running) return;
            playback.Pause();
            sound.Pause();
            round.TogglePause();
        }

        void OnApplicationPause(bool paused)
        {
            if (paused) PauseShow();
        }

        void Update()
        {
            FitCamera();
            Keyboard keys = Keyboard.current;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            view.UpdateDebug(keys != null && keys.f3Key.wasPressedThisFrame);
#endif
            bool escape = keys != null && keys.escapeKey.wasPressedThisFrame;
            if (round.State == RoundState.Paused)
            {
                if (escape)
                {
                    error = null;
                    playback.Resume();
                    sound.Resume();
                    round.TogglePause();
                }
            }
            else if (round.State == RoundState.Ready || round.State == RoundState.Result)
            {
                UpdateMenu(keys != null && keys.spaceKey.wasPressedThisFrame, escape,
                    keys != null && keys.rKey.wasPressedThisFrame);
            }
            else if (!playback.TryRead(settings.music.endAt, out double position))
            {
                PauseShow();
                error = "BGM stopped - ESC to retry";
                Debug.LogWarning(error, this);
            }
            else
            {
                Vector2 movement = Vector2.zero;
                bool focus = false;
                if (keys != null)
                {
                    movement.x = keys.rightArrowKey.ReadValue() - keys.leftArrowKey.ReadValue();
                    movement.y = keys.upArrowKey.ReadValue() - keys.downArrowKey.ReadValue();
                    focus = keys.leftShiftKey.isPressed || keys.rightShiftKey.isPressed;
                }
                round.AdvanceTo(position, movement, focus);
                if (!round.Running)
                {
                    playback.Stop();
                    if (round.ShowResult()) records.Record(round.Stats, round.HP > 0);
                    menuSince = Time.unscaledTimeAsDouble;
                }
                else if (!escape && keys != null)
                {
                    if (keys.zKey.wasPressedThisFrame) round.TryCall(Section.Left);
                    if (keys.xKey.wasPressedThisFrame) round.TryCall(Section.Center);
                    if (keys.cKey.wasPressedThisFrame) round.TryCall(Section.Right);
                }
                sound.Sync(round);
                if (escape) PauseShow();
            }
            view.Sync(round);
        }

        void OnGUI()
        {
            if (view == null || Event.current.type != EventType.Repaint) return;
            double now = Time.unscaledTimeAsDouble;
            float fade = round.Running ? Mathf.Clamp01(1 - (float)(now - revealAt) / FadeSeconds)
                : TitleFade(now);
            view.DrawHud(round, error, (float)(now - menuSince), intro.Position, fade, records, recordsOpen);
        }

        void OnDisable()
        {
            playback?.Stop();
            intro?.Stop();
            sound?.Dispose();
            view?.Dispose();
            if (menuAndCueAudio) Destroy(menuAndCueAudio);
            view = null;
            round = null;
            sound = null;
            intro = null;
            playback = null;
        }
    }
}
