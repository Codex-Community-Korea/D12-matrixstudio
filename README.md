# PANTY PANIC

**대학전쟁 AI 게임 해커톤 · D12 matrixstudio · 개인 출품작**<br>
2026년 12월 20일 · 서울대학교 39동 · Campus War: AI Game Build

<p align="center"><img src="PANTYPANIC/Assets/UI/Title_Logo.png" width="360" alt="PANTY PANIC"></p>

**공격 버튼을 누르면 내가 피할 탄이 더 많아집니다.**

힙합 아티스트가 되어 관객들이 무대 위로 던지는 속옷을 피하세요. 관객에게 호응을 요청하면 더 많은 탄이 날아옵니다. 탄을 아슬아슬하게 스칠수록 관객은 열광하고, 공연은 더 위험해집니다. **158초를 버티면 완주**입니다. 전설로 남을 공연을 만들려면 스스로 위험을 불러들여야 합니다.

Windows PC · 키보드 · 2D 탄막 슈팅 액션 · 1인 · 한 곡 2분 38초 · 16:9

[실행과 조작](#실행과-조작) · [첫 공연 가이드](#한-판-체험하기) · [Codex 활용](#codex-활용-기록) · [QA 결과](#qa-결과) · [제작과 출처](#제작-구분과-출처)

## 실행과 조작

**Windows x64 빌드**<br>
실행용 ZIP이 있다면 전체를 한 폴더에 풀고 `PantyPanic.exe`를 실행하세요. `PantyPanic_Data`, `MonoBleedingEdge`와 동봉 DLL을 같은 위치에 두세요. 별도 설치나 로그인, 전용 컨트롤러는 필요하지 않습니다. 실행 파일은 소스 저장소와 별도로 관리합니다.

**Unity 프로젝트**<br>
Unity Hub에서 저장소 안의 [PANTYPANIC](PANTYPANIC) 폴더를 **Unity 6.4 (6000.4.0f1)**로 여세요. 패키지 복원과 임포트가 끝나면 [Main.unity](PANTYPANIC/Assets/Scenes/Main.unity)를 열고 **Play**를 누르세요. Game 뷰를 클릭한 뒤 **Space**로 공연을 시작합니다. 이미지와 음원은 씬에 연결돼 있습니다.

| 키 | 동작 |
|---|---|
| 방향키 | 상하좌우·대각선 이동 |
| Shift 유지 | 정밀 이동과 실제 피격점 표시 |
| Z / X / C | 왼쪽 사선탄 / 중앙 방사탄 / 오른쪽 회전탄 유도 |
| Space | 공연 시작 또는 성적표에서 재도전 |
| Esc | 공연 일시정지·재개 또는 성적표·기록에서 타이틀 복귀 |
| R | 타이틀에서 MY RECORDS 열기·닫기 |

## 한 판 체험하기

1. **처음 16초에 X를 눌러 보세요.** 음파가 중앙 관객석에 닿으면 표시가 CALL에서 LIVE로 바뀌고 방사탄이 올라옵니다. Z와 C를 더하면 세 구역이 함께 반응합니다.
2. **Shift를 누르고 탄 옆을 스치세요.** 피격점을 지키며 근접 범위에서 빠져나오면 GRAZE가 뜨고 HYPE가 2 오릅니다. 같은 탄의 보상은 한 번뿐입니다.
3. **남은 체력으로 위험을 조절하세요.** 체력은 5칸입니다. 피격 시 한 칸과 HYPE 20을 잃고 1.5초 동안 무적이 됩니다. 이때는 근접 보상도 없습니다. 근접 회피가 2초간 없으면 HYPE가 초당 4씩 줄어듭니다.
4. **99초에 카운트다운을 확인하세요.** 104~136초의 PERFORMANCE PEAK는 진입 직전의 HYPE로 탄막 편성이 정해집니다. MAX로 들어가면 세 구역이 함께 발사하고 MAX PERFORMANCE가 표시됩니다. PEAK 내내 근접 점수에 ×1.5가 추가됩니다.
5. **성적표를 비교하세요.** 체력 5로 한 번도 스치지 않고 완주하면 1,000점 D입니다. MAX로 PEAK에서 단 한 번 스치면 450점을 얻습니다. HP가 0이면 점수와 관계없이 F입니다.

### CALL & RESPONSE와 HYPE

CALL은 0.3초 뒤 관객석에 닿아 3초 동안 추가 탄막을 만듭니다. 각 구역의 재사용 대기 시간은 발사부터 3초입니다. 기본 탄막도 계속 날아옵니다. 호출 자체에는 점수가 없으므로 추가 탄을 어떻게 피할지가 중요합니다.

| HYPE | 새 탄 밀도 | 새 탄 속도 | 근접 점수 배율 |
|---|---:|---:|---:|
| LOW · 0 이상 25 미만 | ×1 | ×1 | ×1 |
| HOT · 25 이상 50 미만 | ×1.3 | ×1 | ×1.5 |
| CRAZY · 50 이상 80 미만 | ×1.6 | ×1.15 | ×2 |
| MAX · 80~100 | ×2 | ×1.3 | ×3 |

이미 발사된 탄의 속도와 음악의 박자는 유지됩니다. PEAK 중에도 실시간 HYPE가 바뀌며 HUD에는 추가 배율이 반영됩니다.

**성적표와 기록**　근접 점수, 시간 가중 평균 HYPE, 단계별 체류 시간과 남은 체력을 합산합니다. 완주 등급은 S 21,000점, A 13,000점, B 7,000점, C 3,000점부터이며 그 아래는 D입니다. 최고 점수와 당시 등급, 최다 GRAZE, 플레이·완주 횟수는 같은 기기의 사용자별 PlayerPrefs에 저장됩니다.

## Codex 활용 기록

| 단계 | Codex로 수행한 작업 | 확인한 결과 |
|---|---|---|
| 기획 | 위험·보상 규칙을 [게임 명세](GAME_DESIGN.md)와 [단계별 작업 목록](TODO.md)으로 구체화 | 근접 회피, 호출, PEAK, 등급 기준을 정하고 구현 순서를 분리 |
| 구현 | C#으로 탄막 풀·상대 이동 판정·음악 시계·채점·로컬 기록을 구현 | 한 곡에서 관객의 추가 발사와 실시간 난이도 변화, 성공·실패와 재도전을 연결 |
| 연출 | 실사 이미지의 투명 여백을 분석하고 무대 좌표와 조명을 맞춤. 효과음 8종을 코드로 합성 | 그림 크기와 판정 반경을 분리하고, 음악과 관객 반응을 연동 |
| 디버깅 | 놓친 근접 판정과 가장자리 정지 생존을 재현하고 저장 횟수 상한 오류를 수정 | [프로젝트 QA 스킬](.agents/skills/panty-panic-qa/SKILL.md)로 실측과 모의 시험을 나눠 회귀 검사 |

## QA 결과

| 검사 | 결과와 범위 |
|---|---|
| 실제 Unity Play | 시험용 HP 200·MAX 고정으로 158초 완주. 정지·재개 후 음악 시각 일치. 세 판의 S → F → D 결과가 3회 플레이·2회 완주로 집계됨 |
| 실제 저장 | 격리한 PlayerPrefs 검사 27건 통과. 새 Play 세션에서 다섯 항목을 다시 읽고 시험 키 제거 |
| 모의 시험 | GRAZE·피격 915건, 공연·메뉴·음향 등 523건, 이동·CALL·부하 등 364건 통과. 30·60·144fps에서 비교 |
| Windows x86_64 Mono | 빌드·ZIP 무결성 확인. Main에서 0초·HP 5·HYPE 0으로 시작하도록 설정. 일반 빌드에서 F3와 구간 이동 코드 제외 |

**남은 확인 사항**　Windows PC의 실제 실행과 재실행 후 기록 유지, 세 해상도에서의 표시, 기본 체력 한 곡 완주와 청음이 남았습니다. Editor 부하 시험에서 약 1초의 긴 프레임을 관측했습니다. 양끝 경계선 정지 완주는 0/6,110회였으며, 상단 안쪽 두 지점에서는 정지해도 C 또는 D로 완주할 수 있었습니다. [QA 보고서](QA_REPORT.md)에 재현 조건과 미검증 항목을 구분했습니다.

**개발 환경과 범위**　Unity 6.4 · C# · URP 2D · Input System 1.19.0 · Windows x64 Mono. 한 명의 아티스트와 한 곡을 구현했습니다. 추가 캐릭터와 스테이지, 온라인 랭킹은 포함하지 않습니다.

## 제작 구분과 출처

- **게임 아트**　참가자 설명에 따르면 행사 당일 ChatGPT 이미지 생성 기능으로 [플레이어 4장](PANTYPANIC/Assets/Player), [탄막 4장](PANTYPANIC/Assets/Bullets), [무대](PANTYPANIC/Assets/Background/Stage_Background.png), [관객 2장](PANTYPANIC/Assets/Audience)을 제작했습니다. [현재 타이틀 로고](PANTYPANIC/Assets/UI/Title_Logo.png)는 참가자가 교체한 파일입니다. 초기 기록의 코드 기반 로고와 구분하며 교체본의 제작 경위는 확인이 필요합니다.
- **직접 구현**　조명, 음파, 잔광, 피격점은 Unity에서 생성합니다. [CueSynth.cs](PANTYPANIC/Assets/Scripts/CueSynth.cs)는 바람, 타격, CALL, 응답 박수, 단계 상승, 에어혼, 등급 임팩트, 메뉴 클릭을 합성합니다.
- **BGM**　[Dustsucker](https://machinimasound.com/legacy-tracks) — Jens Kiilstofte (Machinimasound) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). 참가자가 제공한 출처와 라이선스 표기입니다. [원본 MP3](PANTYPANIC/Assets/Audio/BGM/MainBGM.mp3)는 약 166.74초입니다. 파일 편집 없이 타이틀에서 0~16초를 반복하고 공연에서는 0~158초를 재생합니다.
- **관객 효과음**　DRAGON-STUDIO · [Pixabay Content License](https://pixabay.com/service/license-summary/) · [이용약관](https://pixabay.com/service/terms/). 게임에서 재생 시점·길이·음량을 조절합니다.
  - [Crowd Cheer and Applause](https://pixabay.com/sound-effects/people-crowd-cheer-and-applause-406644/) · [Crowd_Cheer.mp3](PANTYPANIC/Assets/Audio/SFX/Crowd_Cheer.mp3) · 공연 시작, HYPE 상승, PEAK 진입, S·A 성적표
  - [Crowd Booing](https://pixabay.com/sound-effects/people-crowd-booing-494319/) · [Crowd_Boo.mp3](PANTYPANIC/Assets/Audio/SFX/Crowd_Boo.mp3) · D·F 성적표
- **키보드 입력**　[Unity Input System 1.19.0](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/index.html) · [Unity Companion License](https://unity3d.com/legal/licenses/unity_companion_license). 프로젝트 패키지는 [manifest.json](PANTYPANIC/Packages/manifest.json)과 [packages-lock.json](PANTYPANIC/Packages/packages-lock.json)에 기록했습니다.

행사 당일 기존 Unity 프로젝트의 입력·카메라 설정을 확인한 뒤 게임을 구현했습니다. 사전 준비의 전체 내역은 별도 확인이 필요합니다. Windows 시험 ZIP에는 음원 크레딧을 동봉했으며 시연 영상의 출처 표기는 별도 확인 대상입니다.

## 개발 자료

[게임 명세](GAME_DESIGN.md) · [개발 및 제출 체크리스트](TODO.md) · [QA 보고서](QA_REPORT.md) · [QA 스킬](.agents/skills/panty-panic-qa/SKILL.md) · [작업 지침](AGENTS.md)

<details>
<summary>날짜별 Codex 활용 기록과 검증 근거</summary>

각 항목은 해당 시점의 구현과 검증 결과입니다. 최신 빌드 상태는 위 QA 결과를 참고하세요.

### 2026-12-20 17:11~17:22 KST · 심사용 저장소 정리

- **요청과 작업**　Unity 소스와 제출 증빙 누락을 막고 빌드·개인 설정·민감정보를 분리하도록 요청받았다. Codex로 루트 `.gitignore`를 작성하고 README.md의 실행·체험·출처·QA 안내를 정리했다. QA_REPORT.md와 TODO.md에는 제출 후보와 남은 확인 항목을 기록했다.
- **점검**　Git의 추적·미추적 목록과 실제 파일을 대조했다. 제출 후보 143개 중 프로젝트 파일은 136개이며 이 중 61개는 필수 메타데이터다. 에셋 참조·패키지 의존성·파일 크기·민감정보 패턴과 제외 규칙 34건을 검사했다. Windows ZIP의 Mono 일반 빌드 런타임과 시험 코드 제외 여부를 재확인했다. ZIP은 Git에서 제외한 Builds 폴더에 별도 보관하고 원본과 SHA-256이 일치하는지 확인했다.
- **한계**　게임 코드·설정·아트·음원은 변경하지 않았다. 실제 Windows 실행과 커밋·업로드·접수 확인은 남아 있다.

### 2026-12-20 16:22~17:03 KST · 최종 QA와 Windows 시험 빌드

- **요청과 작업**　최종 QA 절차를 재사용하고 확실한 중대 결함을 수정하도록 요청받았다. Codex로 `.agents/skills/panty-panic-qa/SKILL.md`를 작성·검증하고 문서·씬·C# 22개를 대조했다. 임시 시험 코드로 로직, 실제 Unity Play, 별도 PlayerPrefs 키를 검사하고 복사본에서 Windows x86_64 Mono 빌드를 만들었다.
- **수정**　누적 횟수가 정수 상한을 넘으면 다음 실행에서 최고점까지 사라지는 사례를 재현했다. `Assets/Scripts/LocalRecords.cs`에서 횟수 증가만 제한했다. 점수·패턴·아트·씬·프로젝트 설정은 유지했다. QA_REPORT.md, README.md, TODO.md에 결과를 기록했다.
- **회귀**　저장 검사 27개, GRAZE 915개, 공연·화면·음향 등 523개, 추가 로직 364개를 통과했다. 새 Play 세션에서 저장 표본을 다시 읽었다. 실제 158초 MAX 부하 시험에서 167발, 모의 공연에서 최대 179발을 관측했다. S→F→D 후 3판·2완주를 확인했다. 운영 키 불변과 시험 키·코드 제거를 확인했다.
- **빌드와 한계**　Windows 빌드 성공과 ZIP 무결성을 확인했다. 셰이더와 Unity Services 경고, 긴 프레임, 상단 안쪽 정지 완주는 [QA 보고서](QA_REPORT.md)에 기록했다. Windows 실기 실행·종료 후 기록, 세 해상도의 실제 출력, 기본 HP 한 곡과 청음은 **사용자 확인 필요**다.

### 2026-12-20 16:11~16:18 KST · 로컬 기록과 MY RECORDS

- **요청과 조사**　공연이 끝나면 최고 기록과 누적 횟수를 저장하고 타이틀과 성적표에서 확인하도록 요청받았다. Codex로 한 판의 점수를 확정하는 PerformanceStats.Finish와 결과 전환을 추적했다. 기존 영구 저장 코드는 없었다.
- **구현**　LocalRecords.cs와 메타데이터를 추가했다. RoundSimulation.cs와 PanicStage.cs에서 결과 최초 전환 시에만 저장하고, StageView.cs·StageHud.cs·StageMenus.cs에 최고점, 직전 기록, 신기록 강조와 R 메뉴를 연결했다. 채점·밸런스와 씬은 변경하지 않았다. README.md와 TODO.md를 갱신했다.
- **검증**　격리된 PlayerPrefs 키에서 최초 상태·0점·동점·최고점 및 등급 교체·독립적인 최다 GRAZE·중복 방지 등 16개 검사를 통과했다. Unity Play에서 구간을 단축해 일시정지 후 완주, 재도전 후 게임 오버, R·Esc 복귀를 시험했다. 디스크에 1,000점 D, 플레이 2회, 완주 1회가 기록됐고 Play 종료 후 새 세션에서 그대로 복원됐다.
- **최종 확인**　검증용 키와 임시 코드를 제거했다. 일반·개발·Editor 조건 컴파일과 기존 모의 검사 1,438개를 통과했다. 실제 키로 새로 연 타이틀에서 0점과 미달성 등급을 확인했고 Unity 콘솔 오류·경고는 없었다. 독립 실행 PC 프로그램을 종료하고 다시 실행하는 시험은 **사용자 확인 필요**다.

### 2026-12-20 15:35~15:57 KST · 근접 판정, 탄막 가독성과 좌우 끝 회피

- **요청과 원인**　실제 플레이 중 근접 누락, 작은 탄, 좌우 끝 정지 완주가 보고됐다. Codex로 이전 코드를 보관해 비교했다. 상대 이동 검사는 이미 공통이었다. 빠른 탄의 회수 직전과 무적이 끝나는 스텝에서 놓치던 이탈을 재현했다. 원본 여백이 가시 폭을 줄였고 기존 발사선은 하단 모서리를 지나지 않았다.
- **변경**　마지막 이동 검사와 무적 종료 시점 분리, 근접 반경 0.32 → 0.39, 접선 오차 보정, 잔광 강조, 불투명 부분 기준 크기·피벗과 윤곽, 가장자리 사선·교차 및 개발용 F3를 적용했다. 피격 거리 0.17, 이동 경계, 음악·점수 공식과 HYPE 증감 규칙은 유지했다.
- **대상**　Main.unity, Scripts의 Barrage·RoundSimulation·HypeMeter·ShowTimeline·StageArt·ShotPresentation·StageShapes·StageView·PerformanceEffects·PanicStage·StageHud·StageMenus·StageDebug, 신규 스크립트 메타데이터, GAME_DESIGN.md·TODO.md·README.md.
- **판정과 회귀**　Unity 내장 컴파일러로 Editor·Development Build·일반 빌드 조건을 검사했다. 저장소 밖 모의 시험에서 30·60·144fps로 피격·근접·이탈, 기본탄과 응답탄, MAX 외형, 무적·풀 재사용 등 915개 검사와 게임·외형·무대·메뉴·오디오 523개 검사를 통과했다. 고속 시험의 회수 직전과 무적 종료 직후는 각각 0회에서 1회로 바뀌었다.
- **경로 비교**　CALL 없이 0.1유닛 간격의 10,540점에 대해 고정 LOW/HOT/CRAZY/MAX 순으로 피격 경로가 닿지 않는 점은 1,470/1,118/1,050/772개에서 모두 0개로 감소했다. 0.01 간격 1,033,201점에서도 전부 한 번 이상 닿았다. 60fps 기본 상태의 양쪽 끝 124곳에서 정지 완주는 95곳 → 0곳이다. 각 611개 높이에서 기본 및 단계 고정 4종으로 확장한 시험은 정지 완주 0/6,110회다. 양쪽 끝에서 접근하는 탄을 보고 상하로 움직인 모의 경로는 세 프레임 조건에서 모두 체력 5로 완주했다.
- **Unity Play와 한계**　기본 시작·세 구역 호출·F3 전환·일시정지·실패와 재시작을 확인했다. 테스트 중에만 103초부터 MAX를 유지해 검은 탄과 핑크탄, 높은 밀도에서의 표시를 확인했다. 실제 Play에서 최대 161발, 시험용 HP를 늘려 세 구역을 3초마다 호출한 158초 모의 공연에서 최대 179/200발이었다. 임시 계측을 제거하고 0초·HYPE 0에서 재확인했다. Play 중 재컴파일 경고는 일반 재실행에서 재현되지 않았다. 목표 PC의 독립 실행 성능과 체감 난이도는 **사용자 확인 필요**다.

### 2026-12-20 15:16~15:28 KST · 관객 반응과 합성 효과음

- **요청**　관객 MP3 2종과 힙합 공연에 맞는 합성음을 연결하고, 과도한 중첩과 재시작 뒤에 남는 소리를 막으면서 판정과 점수를 유지한다.
- **Codex 활용과 변경**　제공된 MP3의 길이와 음량을 분석했다. 야유의 평균 레벨이 환호보다 약 4dB 높아 기본 음량을 낮췄다. Codex로 발진기·필터·감쇠를 구현해 요청한 7종과 기존 응답용 손뼉을 합성했다. 관객음과 근접 회피를 각각 전용 채널로 분리하고 결과음 시점을 등급 표시와 맞췄다.
- **대상**　`Assets/Scripts/CueSynth.cs`와 메타데이터, StageSound.cs, PerformanceEffects.cs, PanicStage.cs, `Assets/Scenes/Main.unity`, README·TODO. 씬 검사 중 교체된 로고와 기존 참조가 달라 Unity에서 새 스프라이트 식별자를 확인해 연결했다. 로고와 MP3 원본은 변경하지 않았다.
- **Unity Play**　실제 AudioSource 출력에서 공연 시작·PEAK 환호, 근접 바람, CALL·피격 등 합성음과 F 등급 야유를 확인했다. 환호 중 Esc 정지·재개, 실패 후 Space 재도전을 시험했다. 구간 시험값은 0초로 복원했다. 임시 출력 측정 코드를 제거하고 Main 씬을 다시 열어 Play에서 컴파일 오류나 실행 예외가 없음을 확인했다.
- **자동 검사**　Unity 내장 Roslyn으로 런타임·Editor 코드를 컴파일했다. 저장소 밖에서 합성 파형과 모의 재생 79개 및 회귀 검사 445개를 통과했다. 30·60·144fps 일반·MAX 모의 공연 6회 모두 158초간 변경 전후의 판정, 점수와 탄막 표본이 일치했다. 실제 BGM의 0·104·120초부터 각각 4초를 효과음과 합친 오프라인 테스트에서는 최대 진폭이 1을 넘지 않았다.
- **사용자 확인 필요**　HYPE 상승과 MAX 진입, S·A·B·C·D 등급의 재생 분기는 모의 검사로 확인했다. 목표 PC 스피커에서의 음량·청감과 독립 실행 빌드의 오디오는 확인하지 못했다.

### 2026-12-20 14:45~15:12 KST · 타이틀과 공연 성적표

- **요청과 작업**　2000년대 힙합 앨범과 잡지 표지 스타일의 시작·결과 화면을 요청받았다. Codex로 누락된 로고를 제작하고, 인트로 반복과 본 공연을 분리했다. 실제 기록을 사용한 점수 카운트업과 등급 인쇄, S 폭죽, Space 재도전과 Esc 복귀를 연결했다. 기존 점수식과 난이도를 유지했다.
- **대상**　`Assets/Scripts`의 StageMenus, TitleMusic, PanicStage, RoundSimulation, StageArt, StageHud, StageView, `Editor/StageArtImporter.cs`, `Scenes/Main.unity`, 타이틀 PNG와 Victory·Fail을 포함한 관련 메타데이터, README·GAME_DESIGN·TODO.
- **문제 해결**　회전 장식이 여백에 그려져 화면 가장자리를 마지막에 가리도록 수정했다. Play 중 재컴파일 뒤 발생한 NullReferenceException은 무대와 오디오를 비활성화할 때 해제하고 활성화할 때 다시 만들도록 고쳤다. 같은 조건에서 타이틀 복원과 Space 시작을 확인했다.
- **Unity Play**　기본 설정에서 2분 38초·HP 5·HYPE 0 시작, PEAK 전 실패 시 CALL 3회·HP 0/5·F와 타이틀 복귀를 확인했다. 구간과 체력을 일시 조절한 시험을 포함해 S·D·F의 사진과 문구, 카운트업, S 폭죽과 재도전을 확인했다. 씬 기본값은 시작 0초·HP 5·HYPE 0이다.
- **자동 검사**　Unity 6.4 내장 Roslyn으로 런타임·Editor 코드를 경고 없이 컴파일했다. 저장소 밖에서 메뉴·초기화 106개, 모의 DSP 118개, 기존 검사 244개를 통과했다. 30·60·144fps 일반 및 MAX 부하 조건의 158초 모의 공연 6회에서 변경 전후의 판정·점수·탄막 표본이 일치했다. PNG 12종의 씬 참조와 임포트 설정을 대조했다.
- **남은 확인**　A·B·C는 문구와 색상을 자동 검사했다. 실제 표지 배치, 독립 실행 PC의 전체 화면, 스피커에서의 인트로 반복과 재시작 음향은 **사용자 확인 필요**다. 오디오 확인 중 연결이 끊겨 재생 예약과 초기화는 모의 시계로 검증했다. 재컴파일 시 참조 경고는 위 제한 항목에 기록했다.

### 2026-12-20 14:43 KST · Phase 7 무대·관객과 Phase 8 공연 연출

- **요청과 작업**　기존 캐릭터와 탄막, 밸런스와 득점을 유지하면서 실사 사진에 공연 연출을 맞추기 위해 Codex로 사진의 바닥·LED·조명 기구 위치와 URP 2D 설정을 조사했다. 표시 전용 좌표 변환, 구역별 관객 반응, 그라데이션 조명, 잔광·점멸·흔들림과 효과음을 연결했다. 밝은 바닥에서 흐리던 회색 탄 뒤에 음영을 추가하고 다시 시험했다.
- **변경 파일**　Main.unity, 무대·관객 PNG 3장의 .meta, Editor/StageArtImporter, Scripts의 PanicStage·RoundSimulation·StageArt·StageView·StageShapes·StageHud와 새 FestivalStage·PerformanceEffects·StageSound 및 메타데이터, README·GAME_DESIGN·TODO를 갱신했다. 기존 전체 화면 설정을 유지했다.
- **Unity Play**　Free Aspect에서 시작·이동과 앞뒤 경계, 개별 CALL·세 구역 동시 반응, 일시정지와 재개를 확인했다. 103초·HYPE 100으로 시작해 카운트다운, 104초 PEAK, 진입 기록과 실시간 4단계, 근접 집계·피격과 F 결과를 확인했다. Space로 156초부터 재시작해 158초 D 결과를 확인하고 두 시험값을 0으로 복원해 INTRO 재시작을 확인했다. 이번 시험 구간의 Editor 로그에서 컴파일 오류와 런타임 예외를 찾지 못했다.
- **검증**　Unity 내장 Roslyn으로 런타임 및 Editor 코드를 경고 없이 컴파일했다. 저장소 밖에서 외형 33개, 게임 로직 132개, 모의 음악 재생 21개, 화면·연출 35개, 효과음 파형·모의 재생 23개를 검사했다. 30·60·144fps에서 일반과 MAX 부하 조건으로 158초씩 이전 버전과 비교해 6회 모두 플레이어·탄막 표본·판정·점수가 일치했다. 카메라와 HUD 계산은 8개 화면 크기로 확인했고, 신규 PNG 원본 해시 3개와 스프라이트 참조 9개를 대조했다.
- **사용자 확인 필요**　독립 실행 빌드와 목표 PC는 이번 구간 시험에 포함되지 않았다. 실제 키를 누른 순간의 Shift 표시, 짧은 잔광·흔들림과 상승 연출, 스피커 음량 균형 및 MAX의 실제 프레임 성능은 추가로 확인한다.

### 2026-12-20 14:02~14:15 KST · Phase 7 플레이어·탄막

- **요청과 작업**　기존 판정과 밸런스를 유지하며 실사 PNG를 적용해 달라는 요청에 따라 Codex로 이미지의 투명 영역과 발 위치를 측정했다. 캔버스와 피벗을 통일하고 CALL 성공, 방향 전환, 회전, 검은 탄 발광과 MAX의 부분 교체를 연결했다.
- **변경 파일**　Main.unity, PNG 6개의 .meta, Scripts의 StageArt·StageView·StageShapes·StageHud·PanicStage·Barrage·RoundSimulation, Editor의 StageArtImporter와 신규 Unity 메타데이터, README·GAME_DESIGN·TODO를 갱신했다.
- **발견과 수정**　0.5초 경계에서 자세 복귀가 늦어질 수 있어 종료 시각 비교를 수정했다. 첫 Unity Play에서 일부 스프라이트에 배경이 표시되어 URP 2D Unlit 셰이더와 텍스처별 공유 재질을 사용했다. 상단으로 이동해도 얼굴을 가리지 않도록 겹치는 구간 안내를 하단으로 옮겼다.
- **재검증**　Unity에서 6개 모두 전체 크기의 단일 스프라이트로 임포트됐고 두 자세의 피벗은 (454.41, 925.65) 픽셀로 같았다. Play에서 기본 자세·호응·좌우 이동·기본 3색과 발광, 게임 오버와 Space 재시작, 104초·HYPE 100 시험에서 MAX 핑크와 세 구역 응답을 확인했다. 종료 후 시험값은 각각 0으로 복원됐다.
- **회귀 시험**　임시 Mono 검사에서 외형 33개, 기존 게임 로직 132개, 모의 오디오 21개를 통과했다. 이전 Phase 6과 같은 입력으로 30·60·144fps에서 일반 경로와 MAX 부하 경로를 158초씩 비교했다. 플레이어 위치·체력·HYPE·근접·점수·피격·호출 기록과 표본 탄의 위치·속도·판정이 6회 모두 일치했다.
- **확인 필요**　입력 자동화가 Shift 단독 누르기를 지원하지 않아 판정점 이미지는 코드와 생성 픽셀로 검증했다. 실제 Shift 표시, PNG 누락 상태의 Game 뷰와 독립 실행 빌드는 직접 확인하지 않았다.

### 2026-12-20 13:33~13:48 KST · Phase 5·6

- **요청과 작업**　확정 음원에 맞춰 한 곡을 진행하고 완주와 흥행을 따로 평가하도록 요청받았다. Codex로 로컬 MP3를 읽어 길이·감쇠 구간과 추정 박자를 조사했다. 기존 20초 자동 시작을 Space 시작과 158초 종료로 바꾸고, 구간별 발사·PEAK·정지·재시작·점수·결과를 연결했다.
- **변경 파일**　`PANTYPANIC/Assets/Scripts/`에 MusicPlayback, ShowTimeline, PerformanceStats와 각각의 메타데이터를 추가했다. PanicStage, RoundSimulation, Barrage, HypeMeter, AudienceSection, StageView, StageHud, Main.unity와 루트 README·GAME_DESIGN·TODO를 수정했다. MP3는 작업 전후 SHA-256이 일치했다.
- **검증**　Unity 6.4 내장 Roslyn과 프로젝트 참조·컴파일 설정으로 경고 없이 컴파일했다. 저장소 밖 임시 Mono 시험에서 게임 로직 132개와 오디오 장치를 모의한 재생 제어 21개를 통과했다. 30·60·144fps에서 158초 완주 D, 중앙 정지 시 피격 5회로 F, PEAK 경계와 재시작을 확인했다. 시험용으로 HP를 늘리고 HYPE를 MAX로 고정해 3초마다 전 구역을 호출했을 때 동시 탄은 최대 174/200발이었다.
- **수정과 재검증**　왼쪽 발사선 옆에서 정지한 채 Z를 반복해 S를 얻는 경로가 있었다. MAX 사선 방향을 8박 주기로 움직이게 한 뒤 같은 경로는 PEAK에서 실패했다. 103초에 왼쪽 끝으로 피하는 경로는 Z 없이 42회 근접 4,733점 C, Z 사용 시 140회 근접 35,451~35,452점 S였다. 프레임별 판정 시점 차이로 총점이 1점 달라졌다.
- **확인 필요**　이전 Editor 연결 시간 초과와 임시 빌드의 패키지 관리자 소켓 제한으로 이번 검증은 파일·컴파일·로직·모의 재생에 한정했다. 실기기 음향·입력·표시·성능과 PC 빌드는 검증하지 않았다.

### 2026-12-20 13:08–13:20 KST · Phase 3·4

- **요청과 작업**　위험을 감수한 회피가 관객의 열기와 다음 탄막의 난이도를 높이도록 Codex로 기존 충돌·발사 코드와 입력을 확장했다. 피격 우선, 무적·풀 재사용 예외, 구역별 음파 도착과 추가 발사, 단계·관객 연출과 HUD를 연결했다. 사용자가 기존 Phase 1·2의 기본 플레이를 Unity Editor에서 확인했다.
- **변경 파일**　`PANTYPANIC/Assets/Scripts/`에 HypeMeter, AudienceSection, StageHud와 메타데이터를 추가했다. 기존 C# 5개, Main 씬의 설정값, 게임 명세 §6·8·15, README와 TODO를 갱신했다.
- **컴파일과 로직 검증**　프로젝트의 Unity 컴파일 설정과 내장 Roslyn으로 경고 없이 컴파일했다. 임시 Mono 검사에서 기존 26개와 신규 57개 항목을 통과했다. 발사 직후 남던 극히 짧은 계산 구간을 정리하고 같은 조건에서 재검증했다.
- **플레이 비교**　30·60·144fps 모의 입력에서 같은 경로로 시작해 약 2.25초 동안 X 없이 근접 0회, X 사용 시 응답탄 근접 1회와 HYPE +2를 확인했다. 25회 연속 재시작에서 이전 판의 상태가 남지 않았다.
- **부하와 제한사항**　시험에서만 체력을 늘리고 열기 감소와 피격에 따른 열기 손실을 꺼 MAX를 유지했다. 180초간 세 구역을 3초마다 호출했을 때 동시 탄은 최대 178/200발이었다. 90발로 상한을 낮춘 과부하 시험에서도 초과하지 않았다. 실제 Unity의 키 입력·화면·렌더링 성능과 하단 모서리의 난이도는 추가 확인이 필요하다.

### 2026-12-20 12:32–12:58 KST · Phase 1·2

- **요청과 작업**　Main 씬에서 즉시 탄막을 피할 수 있도록 Codex로 입력 설정을 조사하고, C# 로직·임시 도형·HUD를 작성했다. Main Camera에 실행 컴포넌트를 연결하고 시작 씬을 Main으로 설정했다.
- **변경 파일**　`PANTYPANIC/Assets/Scripts/`의 위 C# 5개와 Unity 메타데이터, `Assets/Scenes/Main.unity`, `ProjectSettings/EditorBuildSettings.asset`, 루트 README와 TODO를 변경했다.
- **검증**　Unity 내장 Roslyn으로 엔진과 프로젝트 Input System DLL을 참조해 경고 없이 컴파일했다. 별도 Mono 테스트에서 이동·판정·무적·탄 풀·정지·완주·실패·재시작·도형 데이터 등 26개 검사를 통과했다. 30·60·144fps 모의 입력에서 왼쪽 끝의 시작 높이에 정지하면 방사탄에 맞고, 정밀 이동으로 상하 회피하면 완주했다.
- **확인 필요**　Unity 창 연결이 시간 초과되어 실제 Play 입력, HUD·스프라이트 표시와 콘솔은 확인하지 못했다. 임시 복사본의 macOS 빌드는 샌드박스에서 Unity Package Manager의 로컬 소켓 생성이 차단되어 완료하지 못했다. 독립 실행 배포본은 아직 없다.

</details>

<details>
<summary>음악 타임라인, 점수 공식, Inspector 설정과 구현 세부 사항</summary>

## 음악과 점수

| 공연 시간 | 주요 변화 |
|---|---|
| 0~16초 INTRO | 조작 안내와 관객석 순차 발사 |
| 16~48초 MAIN THEME | 박자에 맞춰 방사와 좌우 사선을 교대 |
| 48~69초 STRINGS | 좌우 대칭 회전과 나선 |
| 69~80초 BREAK | 밀도와 속도를 각각 70%로 낮춘 넓은 나선 |
| 80~104초 BUILD UP | 복합 패턴을 늘리고 마지막 5초에 PEAK 예고 |
| 104~136초 PERFORMANCE PEAK | 진입 단계별 4개 편성, 변동하는 실시간 HYPE와 별도로 근접 보너스 적용 |
| 136~158초 OUTRO | 밀도·속도·조명 감소. 154초부터 기본탄과 응답탄 생성 중단, 157초에 잔탄 정리, 158초에 음악 정지와 결과 전환 |

- **공연 중**　근접마다 100점 × 보상 직전 HYPE 배율 × 구간 배율을 누적한다. MAX에서 PEAK 근접 1회는 450점이다. CALL 입력만으로 점수나 HYPE를 얻지 않는다.
- **정산**　누적 근접 점수에 시간 가중 평균 HYPE × 20, LOW·HOT·CRAZY·MAX 체류 초당 각각 0·5·10·20점, 남은 HP × 200점을 더하고 마지막에 한 번 내린다. 정지 시간은 제외하며 PEAK 점수는 전체 근접 점수에 이미 포함된다.
- **초기 등급**　완주 시 S 21,000점 이상, A 13,000점 이상, B 7,000점 이상, C 3,000점 이상, 그 아래는 D다. 근접 없이 체력 5로 완주하면 1,000점 D다.

## 타이틀과 공연 성적표

타이틀에서는 [TitleMusic](PANTYPANIC/Assets/Scripts/TitleMusic.cs)이 Dustsucker의 첫 16초(Music → Main At)를 두 재생기에 번갈아 예약한다. 로고는 인트로 박자에 맞춰 움직이고 양옆의 탄막은 화면 장식으로만 쓰인다. Space를 누르면 0.16초 동안 화면과 음악이 잦아든다. 두 예약을 모두 멈춘 뒤 본 공연을 새로 시작한다.

[StageMenus](PANTYPANIC/Assets/Scripts/StageMenus.cs)는 결과 화면의 왼쪽 45%에 표지 사진을, 오른쪽 55%에 **PERFORMANCE REPORT**를 표시한다. 확정 점수까지 숫자가 올라간 뒤 등급이 찍힌다. GRAZE, 평균 HYPE, MAX 유지 시간, 성공한 CALL 수, 잔여 HP, PEAK 진입 단계, 실제 공연 시간을 함께 보여 준다. 메뉴에서는 이동·발사·피격·시간 집계가 멈춘다. 재도전과 타이틀 복귀 시 한 판의 통계와 탄막, 쿨타임을 초기화하고 누적 기록은 유지한다.

| 등급 | 표지 사진 | 문구 | 강조색과 효과 |
|---|---|---|---|
| S | Victory | LEGENDARY | 골드와 폭죽 |
| A | Victory | ON FIRE | 핫핑크 |
| B | Idle | SOLID SHOW | 실버 |
| C | Idle | NOT BAD | 화이트 |
| D | Idle | DEAD CROWD | 그레이 |
| F | Fail | SHOW CANCELLED | 레드 |

**Main Camera → Panic Stage → Art → Title and report**에서 로고 확대 폭(Logo Pulse, 2.2%), 공연 대비 인트로 음량(Intro Volume, 68%), 점수 표시 시간(Count Seconds, 1.15초)을 조절한다. 채점에는 영향을 주지 않는다.

## 로컬 최고 기록

타이틀의 **BEST SCORE** 옆에 해당 점수를 달성한 등급이 표시된다. **R**을 누르면 **MY RECORDS**에서 최고 점수·당시 등급, 한 판 최다 GRAZE, 누적 플레이 횟수, 공연 완주 횟수를 확인할 수 있다. **Esc** 또는 **R**로 돌아간다. 첫 실행에는 수치가 0이고 등급은 `-`다.

- 성적표의 **FINAL SCORE**는 이번 판의 최종 점수, **PREVIOUS BEST**는 이번 판 직전까지의 최고 점수다. 이전 점수를 넘으면 점수 카운트업 뒤 **NEW RECORD!**가 나타난다. 동점이면 먼저 달성한 등급을 유지한다. 첫 판이 0점이면 등급을 저장하되 신기록 표시는 생략한다.
- 게임 오버와 완주는 결과가 확정될 때 각각 한 판으로 집계한다. 생존한 판만 완주 횟수에 더한다. F도 최고 점수를 세울 수 있다. 한 판 최다 GRAZE는 점수와 별개로 갱신한다. 일시정지·재개, 중도 종료, 결과 화면 대기, 재시작 입력 자체는 횟수를 늘리지 않는다.
- [LocalRecords](PANTYPANIC/Assets/Scripts/LocalRecords.cs)가 다섯 항목을 JSON으로 묶어 Unity PlayerPrefs 키 `PantyPanic.Records.v1`에 저장하고 즉시 `Save()`를 호출한다. 같은 기기와 사용자 환경에서 다음 실행 시 불러온다. 별도 로그인이나 서버 동기화는 없다. Editor의 구간 시험도 결과에 도달하면 집계된다.
- 누적 플레이와 완주 횟수는 각각 2,147,483,647에서 멈춘다. 상한에서도 최고점·등급·최다 GRAZE는 계속 갱신한다. 읽을 수 없는 기록은 빈 상태로 표시한다. 기존 기록을 보존하며 결과를 시험하려면 별도 OS 시험 계정을 사용한다.

## 구현 범위와 조정

- **F3**는 Editor와 Development Build에서만 판정 범위·이동 경계·활성 탄 수·FPS를 표시한다. 기본값은 꺼짐이다. 일반 Windows 빌드에는 해당 입력과 표시 코드가 없다.

- PC 기준 화면은 1920×1080이다. 독립 실행은 모니터 기본 해상도의 전체 화면 창(FullScreenWindow)으로 설정돼 있다. 정사영 카메라와 HUD가 같은 16:9 영역을 사용하며 더 넓거나 높은 화면에서는 양옆 또는 위아래에 검은 여백을 둔다.
- **Main Camera → Panic Stage → Settings**에서 이동·체력·탄막을 조절한다. Hype에 시작값·반경·증감량·단계 배율, Calls에 음파 비행 시간·쿨타임·활성 시간·응답 간격과 발수가 있다.
- **Music**에서 BPM(추정 90), 첫 박 오프셋(0초), 구간 경계·종료 시각, 예고·정리 시간, PEAK 발사 상한과 MAX 사선 변화량을 바꾼다. **Scoring**에서 근접 기본 점수·PEAK 배율·체류 점수·평균과 HP 계수·등급 하한을 조정한다.
- **구간 시험**　Editor에서 Play 후 Space를 누르기 전에 Panic Stage → Test Start Seconds를 98로, Settings → Hype → Initial Value를 100으로 두면 카운트다운과 MAX 진입을 바로 시험할 수 있다. 피격은 피한다. 이전 구간의 점수는 생성하지 않는다. 두 값의 기본값은 0이며 빌드에는 구간 건너뛰기가 없다.
- 기본 상한은 Max Per Burst 16발, Max Per Second 최근 1초 합계 72발, Capacity 동시 200발이다. 풀 용량은 Play 전에 설정한다. MAX를 바로 확인하려면 Play 중 Hype → Initial Value를 100으로 바꾸고 결과 화면에서 Space를 누른다. 기본 초기값은 0이다.
- [PanicStage](PANTYPANIC/Assets/Scripts/PanicStage.cs)는 입력과 카메라, [RoundSimulation](PANTYPANIC/Assets/Scripts/RoundSimulation.cs)은 게임 시계와 한 판의 상태, [Barrage](PANTYPANIC/Assets/Scripts/Barrage.cs)는 기본탄과 응답탄의 공통 발사·회수·판정을 담당한다.
- [HypeMeter](PANTYPANIC/Assets/Scripts/HypeMeter.cs)는 단계와 근접 횟수를 관리하고 회피 직전의 점수 배율과 횟수를 이벤트로 전달한다. [AudienceSection](PANTYPANIC/Assets/Scripts/AudienceSection.cs)은 세 구역에 각각 독립된 타이머를 사용한다.
- [StageView](PANTYPANIC/Assets/Scripts/StageView.cs), [StageShapes](PANTYPANIC/Assets/Scripts/StageShapes.cs), [StageHud](PANTYPANIC/Assets/Scripts/StageHud.cs)가 화면 표시를 담당한다. [StageArt](PANTYPANIC/Assets/Scripts/StageArt.cs)가 자세와 탄막별 표시 설정을 관리한다.
- [MusicPlayback](PANTYPANIC/Assets/Scripts/MusicPlayback.cs)이 DSP 시각과 재생 샘플을 맞추고, [ShowTimeline](PANTYPANIC/Assets/Scripts/ShowTimeline.cs)이 구간·박자·PEAK 편성을, [PerformanceStats](PANTYPANIC/Assets/Scripts/PerformanceStats.cs)가 시간 집계와 최종 평가를 담당한다.
- Windows x86_64 Mono 시험 빌드를 만들었다. 실제 PC의 전체 화면·가독성·음량·기록 유지 검증과 배포본 확정이 남았다. [게임 명세](GAME_DESIGN.md)와 [체크리스트](TODO.md)를 참고한다.

### 판정과 가장자리 패턴

- **피격과 GRAZE**　플레이어 피격 반경 0.07, 탄 반경 0.10으로 중심 간 거리가 0.17 이하면 피격이다. Settings → Hype → Graze Radius는 0.39다. 중심 간 거리 0.49 안에 진입해 맞지 않고 벗어나야 보상이 생긴다. 같은 판정 시점에는 피격을 우선한다.
- **판정 시점**　매 스텝에서 두 물체의 상대 이동 선분을 검사한다. 한 번에 통과한 탄도 마지막 선분을 확인한 뒤 회수한다. 무적 중에 들어온 탄은 무적이 끝난 뒤 나갔다가 새로 들어와야 한다. 보상은 탄별 한 번이며 풀 슬롯을 재사용하면 기록을 지운다.
- **Side sweeps**　MAIN THEME·STRINGS·BUILD UP·PEAK에서 2박마다 ¼박 뒤에 좌우 한 발씩 서로 다른 높이를 향해 쏘고 교차탄 한 발을 번갈아 보낸다. 플레이어를 추적하지 않는다. 시작점은 이동 경계에서 1.55 안쪽(x=±6.90), 측면 10개 높이와 뒤쪽 5개 방향을 순회한다. 교차탄은 ±33°로 출발점을 방향별 34곳에 분산한다. Inspector의 Settings → Side sweeps에서 조절한다. 보완탄도 HYPE 속도와 공통 발사 상한을 따른다.
- **[F3 표시](PANTYPANIC/Assets/Scripts/StageDebug.cs)**　빨강은 플레이어 피격, 초록은 근접, 노랑은 탄 피격, 청록은 플레이어 중심 이동 경계다. 초록과 노랑이 겹친 뒤 떨어지는 시점을 살펴본다. 무대 원근을 반영하므로 화면에서는 원이 기울어진 타원으로 보인다. 왼쪽 위에 FPS와 활성 탄 수/풀 용량이 표시된다. 일반 빌드에서는 입력과 표시 코드를 제외한다.

## 무대와 공연 연출

[FestivalStage](PANTYPANIC/Assets/Scripts/FestivalStage.cs)가 실사 무대와 관객을 그린다. 배경은 원본 비율로 확대해 외곽 일부만 화면 밖에 두고, 바닥 원근에 맞춰 플레이어·탄·음파·근접 효과의 표시 위치를 함께 변환한다. 무대 뒤쪽에서는 같은 거리도 화면에서 더 짧게 보인다. 이동과 충돌, 근접 회피는 기존 게임 좌표에서 계산한다. 관객과 조명은 플레이어·탄막보다 뒤에, Shift 판정점은 그 위에 그린다.

| HYPE | 관객 | 무대 조명 |
|---|---|---|
| LOW | 기본 자세 | 백색 |
| HOT | 박자에 맞춘 가벼운 움직임 | 보라색 맥동 |
| CRAZY | 팔을 든 환호 | 핫핑크·파랑 교차 |
| MAX | 더 큰 움직임과 카메라 플래시 | 트러스의 조명 8개가 회전 |

- **CALL**　같은 파노라마를 세 구역으로 나눴다. Z/X/C 음파가 닿으면 해당 구역이 3초간 환호하고, 이미 환호 중인 구역도 별도로 뛰며 색이 바뀐다. 음파와 응답 링, 하단 LIVE와 재사용 시간으로 순서를 확인할 수 있다.
- **중앙 LED**　현재 단계와 음악 구간, 단계 상승, PEAK 5초 전 카운트다운을 표시한다. 104~136초에는 조명과 관객 플래시를 강화한다. 큰 글자는 실시간 HYPE이고 아래 문구는 진입 단계와 추가 배율이다. 예를 들어 MAX로 진입한 뒤 HOT으로 내려가면 HOT과 MAX PERFORMANCE가 함께 표시된다.
- **판정 피드백**　근접 성공 위치에서 흰색에서 민트색으로 변하는 고리와 잔광이 0.30초, GRAZE 글자가 0.45초 보인다. 피격 시 무대가 기본 0.17초간 흔들리고 무적 동안 플레이어가 점멸한다. 상·하단 HUD는 고정된다.
- **조절**　Main Camera → Panic Stage → **Effects**에서 [무대 밝기, LED, 조명 세기·이동·박자, PEAK 강조, 관객 움직임·플래시, 음파, 잔광, 점멸과 흔들림](PANTYPANIC/Assets/Scripts/PerformanceEffects.cs)을 조절한다. Shake Pixels를 0으로 두면 흔들림이 꺼진다.

## 공연 효과음

**Main Camera → Panic Stage → Effects**에서 음량을 조절한다. Sound Masters의 Cue Volume(0.27)은 합성음 전체, Audience Volume(0.21)은 관객 MP3 전체에 곱해진다. 둘 다 0으로 놓으면 BGM만 남는다. Synthesized Cues와 Crowd Reactions에서 개별 소리와 상황별 음량을 바꿀 수 있다. BGM의 Music → Volume은 독립적이다.

| 재생 시점 | 소리 | 최대 재생 길이 | 개별 음량 기본값 |
|---|---|---:|---:|
| 공연 시작·재도전 | 환호 | 1.85초 | Start Cheer 0.66 |
| HOT·CRAZY·MAX 상승 | 환호와 전자 상승음, MAX에는 DJ 에어혼 추가 | 1.15·1.45·1.75초 | Rise Cheer 0.59에 단계별 0.8·0.9·1.0배 |
| PERFORMANCE PEAK 진입 | 환호 | 2.8초 | Peak Cheer 0.90 |
| S·A 등급이 찍힐 때 | 임팩트와 환호 | 4.44·3.15초 | Grade Cheer 1.0에 각각 1.0·0.86배 |
| B·C 등급이 찍힐 때 | 임팩트만 | 0.65초 | Impact 1.0 |
| D·F 등급이 찍힐 때 | 임팩트와 야유 | 1.9·2.592초 | Boo 0.76에 각각 0.82·1.0배 |

- [StageSound](PANTYPANIC/Assets/Scripts/StageSound.cs)가 관객음 전용 채널 하나를 사용한다. 환호 중에는 현재 재생 위치에서 음량과 종료 시점을 갱신한다. 같은 프레임에 단계가 오르고 PEAK에 진입하면 PEAK 환호를 우선한다. 남은 0.22초 동안 음량을 줄인다.
- 근접 회피음은 전용 채널에서 이전 소리가 끝나고 Graze Interval(기본 0.14초)이 지나야 다시 울린다. 같은 프레임에 여러 구역을 호출하거나 여러 응답탄 묶음이 나와도 발사음과 응답음은 각각 한 번만 울린다.
- Esc 일시정지·재개 시 세 효과음 채널도 함께 멈추고 이어진다. 결과 진입 시 공연의 잔여 소리를 정리하고 마지막 피격음을 살린다. 점수 카운트업이 끝난 순간에만 등급음을 재생한다. Space 재도전과 Esc 타이틀 복귀는 이전 판의 재생과 대기 상태를 초기화한다.

### Codex로 합성한 소리

[CueSynth.cs](PANTYPANIC/Assets/Scripts/CueSynth.cs)에서 C#으로 48kHz 모노 PCM을 계산한다. 파형의 양 끝을 부드럽게 줄이고 최대 진폭을 0.88로 맞춘다. 무대가 활성화될 때 Unity `AudioClip.Create`와 `SetData`로 클립 8개를 한 번 만들고 재도전 때도 재사용한다. 합성에 외부 API·패키지·샘플을 사용하지 않는다.

| 소리 | 합성 방식 | Inspector 음량 |
|---|---|---:|
| 근접 | 대역을 좁혔다 넓히는 바람과 낮아지는 휘파람 | Graze 0.58 |
| 피격 | 낮게 떨어지는 킥과 짧은 잡음, 익살스럽게 떨리는 음 | Hit 0.92 |
| CALL | 808 스타일 베이스와 배음, 아래로 휘는 발사음 | Call 0.86 |
| 응답탄 | 짧은 잡음 두 번을 겹친 손뼉 | Response 0.40 |
| HYPE 상승 | 상승하는 전자음과 세 음의 차임 | Rise 0.68 |
| MAX 진입 | 배음을 쌓은 두 번의 에어혼과 짧은 메아리 | Horn 0.62 |
| 등급 등장 | 저역 충격음, 타격 잡음과 금속성 잔향 | Impact 1.0 |
| 타이틀 시작·재도전·타이틀 복귀 | 빠르게 사라지는 고음 클릭 | Click 0.60 |

## 플레이어와 탄막 아트

**Main Camera → Panic Stage → Art**에서 캐릭터의 표시 높이와 Call 지속 시간, 탄막별 Width(무대 단위)와 Degrees Per Second(초당 회전각)를 조절한다. 음수는 시계 방향이다. 크기를 바꿔도 피격과 근접 반경은 바뀌지 않는다.

- **플레이어**　Idle과 Call에 같은 배율과 피벗을 사용해 발을 맞춘다. 수평 입력이 없으면 마지막 방향을 유지한다. Z/X/C가 실제 발사될 때만 Call로 0.5초간 전환한다. 일시정지 중에는 자세와 회전도 멈춘다. Shift를 누르면 흰색과 어두운 테두리를 두른 붉은 판정점이 캐릭터 위에 표시된다.
- **탄막**　[ShotPresentation](PANTYPANIC/Assets/Scripts/ShotPresentation.cs)이 처음에 각 PNG의 축소 알파를 한 번 읽는다. 알파 64/255 이상인 부분의 폭을 Width에 맞추고 불투명도 가중 중심을 회전축과 판정 중심에 맞춘다. 원본 비율을 유지하고 탄 종류별로 윤곽과 짧은 후광 한 장을 공유한다.
- **외곽선**　회색에는 짙은 테두리, 빨강에는 옅은 주황, 검정에는 밝은 청백색, 핫핑크에는 흰 테두리와 분홍빛을 입힌다. Effects → Shot Rim(0.9)으로 공통 강도를 바꾸고 Gray Shot Shadow와 Black Shot Glow로 개별 강도를 조절한다.
- **MAX**　실시간 HYPE가 MAX에 진입할 때마다 새 탄의 첫 발부터 Pink Every 간격으로 핑크 외형을 배정한다. 기본값 4에서는 1·5·9번째 순서다. 추가 발사는 없고 이미 날아가는 탄의 색은 그대로다.

| 파일 | 용도 | 이전 가시 폭(약) | 현재 가시 폭 | 초당 회전각 |
|---|---|---:|---:|---:|
| Bullet_Gray.png | 직선·사선 | 0.304 | 0.39 | +48° |
| Bullet_Red.png | 방사 | 0.305 | 0.39 | −60° |
| Bullet_Black.png | 회전·나선 | 0.314 | 0.39 | +78° |
| Bullet_Pink.png | MAX 특수 | 0.316 | 0.40 | −90° |

폭은 회전 전 외곽선을 제외한 무대 단위다. 원본 PNG의 투명 여백을 뺀 이전 폭 대비 약 24~28% 커졌다. 1920×1080 기준 약 33~34px에서 42~43px로 바뀐다.

[StageArtImporter](PANTYPANIC/Assets/Editor/StageArtImporter.cs)가 게임에 연결한 PNG 12종에 단일 스프라이트, 전체 사각형과 알파 보존 설정을 적용한다. Main 씬의 Art에 모두 연결돼 있다. 실제 위치는 `Assets/Player`, `Assets/Bullets`, `Assets/Background`, `Assets/Audience`, `Assets/UI`다. Editor는 `Assets/Art` 아래의 같은 하위 경로도 인식한다. Call이 없으면 Idle을 유지하고, 기본 캐릭터나 탄 이미지가 누락되면 대체 도형으로 표시한다. 표지용 사진이 없으면 Idle, 로고가 없으면 글자로 대체한다.

## 알려진 제한과 확인 항목

- [프로젝트 QA 스킬](.agents/skills/panty-panic-qa/SKILL.md)로 판정·진행·기록·화면·빌드를 점검했다. [QA 보고서](QA_REPORT.md)에 실제 검증과 모의 시험, 코드 검토, 미검증 항목을 구분했다.
- 60fps 모의 시험에서 좌우 끝 정지 완주는 0/6,110회였다. 상단 안쪽 x≈±7.76, y=3.55에서는 초반 이동 후 정지만으로 HP 3, C 또는 D 완주가 가능했다. 밸런스 판단이 남아 있다.
- MAX 고정 Editor 부하 시험에서 가장 긴 프레임은 약 1.01초였다. 원인과 대상 PC 재현 여부는 미확인이다. 목표 해상도에서 PAUSED와 등급 도장의 상하 잘림 여부도 확인해야 한다.

- 사용자가 Unity Editor에서 Phase 1~6 플레이를 확인했다. 무대와 메뉴는 Editor에서 구간별로 시험했다. 목표 PC의 전체 화면 시작, Shift 판정점, MAX에서의 프레임 안정성, 인트로 연결부와 BGM·효과음의 실제 음량은 **사용자 확인 필요**다.
- Play 도중 스크립트가 다시 컴파일되면 진행 중인 판을 초기화하고 타이틀로 돌아간다. 이때 Unity 로그에 미상 스크립트 참조 경고가 나타났다. Main 씬의 PanicStage 참조는 일치하며 일반 Play 재실행에서는 경고가 재현되지 않았다. 경고의 출처는 **확인 필요**다.
- 긴 프레임에서는 최신 박자에 맞춰 발사하고 놓친 묶음은 생략한다. 가장자리 장기 정지 검사는 기본 설정과 일정한 프레임 간격에서 수행했다. 임의의 설정·프레임 드롭에서 모든 위치의 생존 여부를 보장하지 않는다. 난이도와 등급 기준은 초기값이다.

</details>
