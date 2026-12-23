# 컴터니 (Comterny)

![컴터니 타이틀 화면](docs/readme/title.jpg)

**컴퓨터공학 이론이 곧 공략이 되는 어드벤처 퍼즐 게임**입니다.
컴퓨터 부품들이 일하는 회사에서 스택, 논리 게이트, 다익스트라 같은 개념으로 퍼즐을 풀고, 마지막에 포인터로 랜섬웨어를 막습니다. 전체 플레이는 약 15분입니다.

| | |
|---|---|
| **바로 플레이** | **https://mapilae.github.io/Comterny/** (설치 없음, PC 브라우저 권장, 약 105MB) |
| 버전 | 1.1 |
| 엔진 | Unity 6000.3.6f1, URP 17.3.0 |
| 플랫폼 | 웹(공개), Windows, Android(비공개 테스트) |
| 개발 | 마피레 ([기여자 목록](https://github.com/Mapilae/Comterny/graphs/contributors)) |

## 목차
1. [빠른 실행](#1-빠른-실행)
2. [게임 소개](#2-게임-소개)
3. [조작법](#3-조작법)
4. [개발 환경에서 실행하기](#4-개발-환경에서-실행하기)
5. [빌드하기](#5-빌드하기)
6. [문제 해결](#6-문제-해결)
7. [프로젝트 구조](#7-프로젝트-구조)
8. [개발 배경](#8-개발-배경)
9. [문의, 저작권, 팀 문서](#9-문의-저작권-팀-문서)

---

## 1. 빠른 실행

가장 빠른 방법은 웹 버전입니다. 설치할 것이 없습니다.

1. PC의 Chrome 또는 Edge에서 https://mapilae.github.io/Comterny/ 을 엽니다. 처음에는 약 105MB를 내려받으므로 로딩이 끝날 때까지 기다립니다.
2. "스마트폰으로 플레이 하고 있나요?" 창에서 PC는 **NO**, 휴대폰은 **YES**(조이스틱 사용)를 누릅니다.
3. 난이도와 플레이 방식을 고르고, 이름을 입력한 뒤 **출근하기**를 누르면 시작합니다.

| 메뉴 | 설명 |
|---|---|
| 전체 플레이 | 1구역부터 보스전까지 |
| 보스전만 플레이 | 랜섬웨어 보스전만 바로 시작 |
| 이어하기 | 저장된 지점부터 재개 |

직접 코드를 열어 실행하려면 [4. 개발 환경에서 실행하기](#4-개발-환경에서-실행하기)로 가세요.

## 2. 게임 소개

플레이어는 기술팀 사원 **유저 디버그**입니다. 랜섬웨어가 회장의 파일을 잠그자, 램(주기억부서), 프로세서(중앙처리부서), 컴파일러(시스템소프트웨어부서)와 함께 여섯 구역을 지나며 회사를 복구합니다.

### 스테이지

| 1. 주기억부서 | 2. 시스템버스 정류장 | 3. 중앙처리부서 |
|:---:|:---:|:---:|
| ![주기억부서](docs/readme/stage1_memory.jpg) | ![시스템버스 정류장](docs/readme/stage2_busstop.jpg) | ![중앙처리부서](docs/readme/stage3_cpu.jpg) |
| 스택, 큐로 벌레 잡기 | 이진 트리 정리, DFS로 버스 노선 입력 | 논리 게이트로 쿨러 복구, 패리티 비트로 통신 오류 찾기 |

| 4. 시스템소프트웨어부서 | 5. 운영체제로 가는 길 | 6. 랜섬웨어 보스전 |
|:---:|:---:|:---:|
| ![시스템소프트웨어부서](docs/readme/stage4_software.jpg) | ![운영체제로 가는 길](docs/readme/stage5_os.jpg) | ![랜섬웨어 보스전](docs/readme/stage6_boss.jpg) |
| 2진수 덧셈과 변환으로 기계어 번역 | 그리디로 다리 건너기, 다익스트라로 잠금 해제 | 포인터 산술로 방화벽 복구 |

### 보스전 규칙

화면 위에 `int* fw = 0x2000;` 처럼 시작 주소가 나옵니다. 열쇠에 적힌 식의 주소를 계산해 맞는 자리에 꽂습니다.

```
*(fw+3)  →  0x2000 + 3 × 4(int 크기)  =  0x200C
```

- 방화벽 **5곳**을 모두 복구하면 클리어입니다.
- 공격을 **3번** 맞으면 게임 오버입니다. 맞을 때마다 플레이어 이름이 암호화됩니다.
- **3곳**을 복구하면 2페이즈가 시작되고, 30초가 지날 때마다 복구한 방화벽 하나가 다시 뚫립니다.
- 램을 구출하면 맞아도 열쇠를 잃지 않고, 프로세서를 구출하면 주변 바이러스를 지워 줍니다.
- **쉬움 모드**는 방화벽에 `(fw+?)` 힌트를 보여 주고, **컴공 모드**는 숨깁니다.

### 이어하기

대사, 컷신, 퍼즐이 없는 안정된 순간의 상태를 10초마다, 그리고 게임을 나갈 때 자동 저장합니다. 보스전은 중간 저장 없이 처음부터 다시 시작합니다.

## 3. 조작법

| 키 | 일반 구역 | 보스전 |
|----|------|------|
| W A S D / 방향키 | 이동 | 이동 |
| Shift | 누른 채 이동하면 달리기 (왼쪽 Ctrl도 가능) | 누른 채 이동하면 천천히 움직이기 |
| Space | 상호작용, 대사 넘기기 | 스킬 |
| 마우스 클릭 / 휠 | 대사 넘기기, 퍼즐 조작 | |
| R | | 게임 오버나 클리어 후 다시 시작 |
| ESC | 일시정지 메뉴 | |

휴대폰에서는 화면의 조이스틱과 버튼을 사용합니다.

일시정지 메뉴에서 **배경음 볼륨**, **캐릭터 음성 볼륨**을 조절하고, 창으로 뜨는 퍼즐이 막히면 **미니게임 건너뛰기**를 할 수 있습니다. (스택, 큐, 그리디 다리는 맵에서 직접 푸는 퍼즐이라 건너뛰기가 없습니다.)

---

## 4. 개발 환경에서 실행하기

### 준비물
| 항목 | 내용 |
|---|---|
| Git | 저장소를 내려받을 때 필요합니다. |
| Unity Hub, Unity **6000.3.6f1** | 버전이 다르면 변환 과정에서 오류가 날 수 있습니다. [Unity 아카이브](https://unity.com/releases/editor/archive)에서 받습니다. |
| 디스크 여유 공간 | 저장소만 약 1.2GB이고, 처음 열 때 만들어지는 `Library` 폴더 공간이 더 필요합니다. |

에디터에서 실행만 한다면 추가 모듈은 필요 없습니다. 빌드할 때만 해당 모듈을 Unity Hub의 **Installs → 톱니바퀴 → Add modules**에서 설치합니다.

| 빌드 대상 | 필요한 모듈 |
|---|---|
| 웹 | Web Build Support (WebGL) |
| Windows | Windows Build Support |
| Android | Android Build Support (SDK, NDK, OpenJDK 포함) |

### 실행 순서
1. 저장소를 내려받습니다.
   ```powershell
   git clone https://github.com/Mapilae/Comterny.git
   ```
2. Unity Hub → **Projects → Add → Add project from disk** 에서 `Comterny` 폴더를 선택합니다.
   `Assets`, `Packages`, `ProjectSettings`가 바로 들어 있는 폴더여야 합니다.
3. 프로젝트를 엽니다. 처음에는 `Library` 폴더를 만드느라 시간이 걸립니다.
4. 위쪽 **Play** 버튼을 누릅니다. 어떤 씬이 열려 있어도 `MainMenu`부터 시작합니다.
5. 메인 메뉴가 나오면 [1. 빠른 실행](#1-빠른-실행)의 2번부터 똑같이 진행합니다.

<details>
<summary>Hub 없이 PowerShell로 열기</summary>

```powershell
& "<Unity 설치 경로>\6000.3.6f1\Editor\Unity.exe" -projectPath "<프로젝트 경로>\Comterny"

# 예시
& "C:\Program Files\Unity\Hub\Editor\6000.3.6f1\Editor\Unity.exe" -projectPath "D:\work\Comterny"
```
</details>

<details>
<summary>코드 편집기용 .sln 파일 만들기</summary>

`.sln`, `.csproj`는 git에 올리지 않으므로 직접 만듭니다.
1. **Edit → Preferences → External Tools**에서 External Script Editor를 고릅니다. (Visual Studio, Rider, VS Code)
2. **Regenerate project files**를 누르면 프로젝트 루트에 `Comterny.sln`이 생깁니다.
</details>

### 개발용 메뉴
| 메뉴 | 기능 |
|---|---|
| Tools → Play From First Scene | Play를 누르면 항상 첫 씬부터 시작 (기본값 켜짐). 지금 열린 씬만 테스트하려면 끕니다. |
| Tools → Save Data → Print / Delete | 저장 데이터 확인 / 삭제. 처음부터 다시 테스트할 때 씁니다. |
| Tools → Build WebGL (GitHub Pages) | 웹 버전 빌드 |
| Tools → Sheet → 시나리오 시트 다운로드 | 시나리오 시트의 대사를 프로젝트로 가져오기 |
| Tools → Voice → 보이스 DB 갱신 | 음성 파일과 대사 연결 갱신 ([음성 작업 규칙](VOICE_SHEET_GUIDE.md)) |

## 5. 빌드하기

씬 목록은 이미 설정되어 있으므로 따로 추가하지 않아도 됩니다.
`MainMenu` → `MemoryDept` → `BusStop` → `CentralProcessingDept` → `SystemSoftware` → `GoToOS` → `RansomwareBoss`

### 웹
1. 메뉴 **Tools → Build WebGL (GitHub Pages)**를 누르고 출력 폴더를 고릅니다.
   GitHub Pages에서 압축이 풀리도록 Gzip과 Decompression Fallback이 자동으로 설정됩니다.
2. `index.html`을 더블클릭하면 실행되지 않습니다. 출력 폴더에서 로컬 서버를 켜고 http://localhost:8000 으로 엽니다.
   ```powershell
   cd <출력 폴더>
   python -m http.server 8000
   ```
3. 배포할 때는 출력 폴더의 내용을 `gh-pages` 브랜치에 올립니다.

명령줄로도 빌드할 수 있습니다. 프로젝트가 에디터에 열려 있으면 먼저 닫습니다.
```powershell
& "<Unity 설치 경로>\6000.3.6f1\Editor\Unity.exe" -batchmode -quit -projectPath . -buildTarget WebGL -executeMethod WebGLBuilder.Build -webglOut Builds/WebGL
```

### Windows
1. **File → Build Profiles**에서 **Windows**를 고르고 **Switch Platform**을 누릅니다.
2. **Build**를 누르고 빈 폴더를 고릅니다.
3. 만들어진 `Comterny.exe`를 실행합니다.

### Android
1. **File → Build Profiles**에서 **Android**를 고르고 **Switch Platform**을 누릅니다.
2. 서명 키(`*.keystore`)는 저장소에 없습니다. 테스트용이라면 **Project Settings → Player → Publishing Settings**에서 **Custom Keystore**를 끕니다. 배포용 키는 팀 내부에서 전달받습니다.
3. **Build**를 눌러 APK를 만듭니다. Android 7.1(API 25) 이상에서 실행됩니다.

## 6. 문제 해결

| 문제 | 해결 방법 |
|------|----------|
| 웹 버전이 오래 로딩됨 | 처음에 약 105MB를 받습니다. 로딩이 멈춘 것 같으면 새로고침(F5)합니다. |
| 웹에서 소리가 안 남 | 브라우저가 자동 재생을 막은 상태일 수 있습니다. 화면을 한 번 클릭합니다. |
| 웹에서 키보드가 안 먹힘 | 게임 화면을 한 번 클릭해 포커스를 줍니다. |
| Unity Hub에서 `Please add a valid project` 오류 | `Assets`, `Packages`, `ProjectSettings`가 바로 들어 있는 폴더를 고릅니다. |
| 프로젝트를 열면 빈 `Untitled` 씬이 보임 | 정상입니다. 그대로 Play를 누르거나 `Assets/01. Scenes/MainMenu.unity`를 엽니다. |
| Play를 누르면 항상 메인 메뉴부터 시작함 | **Tools → Play From First Scene**의 체크를 끕니다. |
| 직접 빌드한 웹 버전이 빈 화면으로 나옴 | `index.html`을 직접 열지 말고 [로컬 서버](#웹)로 엽니다. |
| Android 빌드가 keystore 오류로 멈춤 | [Android](#android) 2번을 참고합니다. |
| 처음부터 다시 하고 싶음 | 메인 메뉴에서 **새로 시작**을 고릅니다. 에디터에서는 **Tools → Save Data → Delete**를 씁니다. |

## 7. 프로젝트 구조

```
Comterny
├─ Assets
│  ├─ 01. Scenes          게임 씬 (Boss/RansomwareBoss.unity가 보스전)
│  ├─ 02. Scripts         게임 코드
│  │  ├─ RansomwareBossFight   보스전
│  │  ├─ SheetData             시나리오 시트 연동
│  │  └─ Voice                 캐릭터 음성
│  ├─ 04. Prefabs         퍼즐 등 프리팹
│  ├─ Editor              빌드, 개발용 메뉴
│  └─ Resources           대사 데이터 (dialogue.tsv)
├─ Packages, ProjectSettings
├─ docs                   문서와 이미지
└─ VOICE_SHEET_GUIDE.md   음성 작업 규칙
```

사용한 도구: Unity, Spine(캐릭터 애니메이션), ElevenLabs(캐릭터 음성), Claude(코드 보조, 함께 작성한 커밋은 이력에 표시)

## 8. 개발 배경

| BIC 2025 루키부문 | 전시 부스 |
|:---:|:---:|
| <img src="docs/readme/bic2025_poster.jpg" width="260" alt="BIC 2025 컴터니 포스터"> | <img src="docs/readme/bic2025_booth.jpg" width="300" alt="BIC 2025 컴터니 부스"> |

컴터니는 2025년 캡스톤디자인에서 5개 구역 데모로 시작해, 2025년 8월 부산 벡스코에서 열린 **BIC 2025 루키부문**에 전시했습니다. 현장에서 출시를 기대하는 관람객이 많아, 2026년 캡스톤디자인에서 랜섬웨어 보스전, 이어하기, 캐릭터 음성, 웹 버전을 더해 처음부터 끝까지 플레이할 수 있는 게임으로 완성했습니다.

## 9. 문의, 저작권, 팀 문서

- 버그 제보와 문의: [GitHub Issues](https://github.com/Mapilae/Comterny/issues)
- 라이선스: 별도로 지정하지 않았습니다. 사용한 폰트와 에셋의 저작권은 [이슈 #26](https://github.com/Mapilae/Comterny/issues/26)에 정리합니다.
- 팀 문서: [기획서](https://docs.google.com/document/d/1XNY8ATNEtwMKyMukeV8BUeJsLT2HTG19R69q0W4weGI/edit?tab=t.0), [시나리오 시트](https://docs.google.com/spreadsheets/d/156fvxlO_H1pA03kz_f6NPqZxSZ7FuM6Qk09v6qHuyzM/edit?gid=0#gid=0)
