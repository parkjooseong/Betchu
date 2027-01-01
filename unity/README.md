# BETCHU · 배츄

두 사람이 한 기기를 번갈아 쓰며 약속을 지키고 배츄를 키우는 오프라인 게임입니다. 플레이어마다 배츄 한 마리를 고릅니다. 계정, 서버, 결제가 필요하지 않습니다.

## Windows에서 시작하기

1. `Betchu-Windows.zip`의 **전체 내용**을 한 폴더에 풀고 `Betchu.exe`를 실행하세요. 실행 파일과 `Betchu_Data`, `UnityPlayer.dll` 등은 같은 위치에 둡니다.
2. 처음이라면 **연습 모드 시작**을 누르세요. 각자 배츄와 이름을 고르고 **우리의 첫 약속 시작**을 누릅니다.
3. 마당에서 **첫 약속 보내기**를 누르고 파트너에게 기기를 건넵니다. 상대가 **내 차례 시작**을 누른 뒤 성공 또는 실패를 예상하고 승인하면 100 C가 잠깁니다.
4. 연습 모드에서는 **지금 마감하고 판정하기**로 기다리는 시간을 건너뜁니다. 상대가 실제 결과를 선택하고 **최종 승인**하면 정산됩니다. 첫 약속에 성공하면 알이 깨지고 보너스 100 C와 10 XP를 받습니다. 첫 약속에서 실패해도 걸었던 코인은 돌아옵니다.
5. **도전자에게 돌려주기**로 배츄를 확인합니다. 마당의 **플레이어 전환**으로 다른 사람도 첫 약속을 시작할 수 있습니다.

마우스로 조작하고 `Esc`로 뒤로 갑니다. 첫 화면에서 `Esc`를 누르면 종료를 확인합니다. 마당 오른쪽 위 톱니바퀴에서 이름 변경, 움직임 줄이기, 저장 후 첫 화면으로 이동, 현재 모드의 새 게임을 선택할 수 있습니다.

## 네 배츄와 성장 도감

| 배츄 | 알의 색과 무늬 | 숙련 칭호 |
| --- | --- | --- |
| Starlight | 연보라색과 별 | 별자리 수호자 |
| Wave | 하늘색과 파도 | 너울의 춤꾼 |
| Sunset | 살구색과 지는 해 | 노을빛 파수꾼 |
| Forest | 연두색과 새싹 | 새싹지기 |

알에는 얼굴 없이 무늬만 들어갑니다. 첫 성공으로 부화한 뒤 **일반 약속 성공 횟수**를 모읍니다. 첫 약속에 실패한 경우 다음 일반 약속의 첫 성공으로도 부화할 수 있습니다.

| 일반 약속 성공 | 달라지는 점 |
| --- | --- |
| 20회 | 중간 성장 |
| 40회 | 최종 진화 |
| 60회 | 숙련 오라, 칭호, 전용 장신구 |
| 80회 | 도전 달성 기록 |

첫 화면의 **성장 도감**에서 네 배츄의 알부터 숙련까지 미리 볼 수 있습니다. 오른쪽 위 **앞모습**과 **뒷모습**을 선택하거나 큰 그림을 클릭해 돌아보세요. 캐릭터나 성장 단계를 바꿀 때는 같은 방향을 유지하고 도감을 다시 열면 앞모습으로 시작합니다. 알 뒤쪽은 무늬 없는 껍질입니다. 도감 열람은 실제 성장 기록에 영향을 주지 않습니다.

Unity판은 Starlight의 보랏빛 꼬리와 금색 별, Forest의 초록색 무늬와 호박색 뿔 등에 반투명 효과를 줍니다. 게임 실행 중 그림을 처음 불러올 때만 효과를 적용하고 원본 PNG는 그대로 둡니다. 캐릭터 이름은 영어로 표시하며 기존 저장 기록의 별명은 유지합니다.

## 약속, 장비와 협동전

- **일상 모드**는 기기 시계를 사용합니다. 마감과 판정 시각은 한국 시간 기준입니다. 판정 가능 시각부터 24시간 안에 최종 승인해야 합니다. 일반 약속을 실패하면 건 코인을 잃고 무효 처리하면 원금이 돌아옵니다. 코인을 걸지 않아도 약속을 만들 수 있습니다.
- **연습 모드**에서는 승인 이후 즉시 마감할 수 있고 요일에 관계없이 협동전에 도전할 수 있습니다. 진행 기록은 일상 모드와 분리됩니다.
- **약속**에서 추천 약속 20개 중 하나를 고르거나 제목과 성공 조건을 직접 적습니다. 초안으로 저장하고 다시 편집할 수 있습니다. 상대는 승인을 결정하거나 수정 요청을 보낼 수 있습니다.
- **가방**에서 게임 안의 코인이나 보상 뽑기권으로 장비를 얻고 무기, 방어구, 장신구를 장착할 수 있습니다. 확률과 최근 획득 기록을 확인할 수 있고, 중복 장비는 조각으로 바뀝니다.
- **협동**에서 두 사람의 일반 약속 성공과 실패를 합쳐 주 10회를 채우면 먹구름 걷어 내기가 열립니다. 일상 모드는 토요일과 일요일에 주 1회 도전하며 월요일에 새 주가 시작됩니다. 두 사람이 모두 참여해 합산 전투력이 목표 이상이면 일반 뽑기권을 각자 한 장씩 받습니다.

## 저장 위치

Unity Windows판은 `%USERPROFILE%\AppData\LocalLow\Betchu\BETCHU`에 `couple.save`와 `practice.save`를 JSON으로 저장합니다. 기존 기록을 갱신할 때 직전 파일을 `.bak`으로 남깁니다. 다른 PC로 옮길 때는 게임을 종료하고 두 저장 파일과 백업 파일을 함께 복사하세요. 이름과 약속 내용은 이 기기에 평문으로 저장됩니다.

## Unity로 열고 빌드하기

1. Unity Hub에서 이 문서와 `Assets`, `Packages`, `ProjectSettings`가 있는 `unity` 폴더를 추가합니다. 사용한 에디터는 **6000.7.1f1**입니다.
2. `Assets/Scenes/Main.unity`를 열고 Play를 누릅니다. 화면과 입력은 `Assets/Scripts/UnityBetchu.cs`에서 시작합니다. 그림은 `Assets/Resources/Art`에 포함됩니다.
3. Windows 64비트 빌드는 에디터의 **BETCHU → Build Windows** 메뉴를 사용합니다. 실행 파일은 `Builds/Windows/Betchu.exe`입니다. Windows 빌드 지원 모듈이 필요합니다.

아래 PowerShell 명령은 이 문서가 있는 폴더에서 실행합니다.

```powershell
$editor = 'C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe'
& $editor -batchmode -nographics -quit -job-worker-count 2 -projectPath "$PWD" -buildTarget StandaloneWindows64 -executeMethod BuildBetchu.BuildWindows -logFile "$PWD\build.log" | Out-Host
```

## 검증과 개발용 도구

- Windows에서 `& .\Checks\Check.ps1`을 실행하면 .NET Framework 4.x로 공용 게임 규칙과 화면 전환을 검사합니다. 테스트 전용 저장 폴더를 사용하고 렌더링 결과를 `../output/UnityChecks`에 남깁니다. 이 화면은 데스크톱 렌더러로 그립니다.
- 빌드한 Unity 플레이어는 아래 명령으로 별도 검사할 수 있습니다. 제목 화면 진입, 게임 이미지 로드, 메모리 안에서 JSON 저장과 복원, 첫 약속 부화를 검사한 뒤 종료합니다. 성공하면 로그에 `BETCHU_PLAYER_OK`가 남습니다. 그래픽 출력과 입력 장치 동작은 이 검사에 포함되지 않습니다.

```powershell
& .\Builds\Windows\Betchu.exe -batchmode -nographics -betchu-check -logFile "$PWD\player-check.log" | Out-Host
Select-String -Path .\player-check.log -Pattern 'BETCHU_PLAYER_OK'
```

- `Desktop/Build.ps1`은 같은 규칙과 화면 코드를 쓰는 개발용 Windows Forms 버전을 만듭니다. 이 버전은 `%LOCALAPPDATA%\BetchuLocal`의 별도 XML 저장 파일을 사용합니다.
- 단독 실행판도 빌드할 때 Stars와 카페24 써라운드를 내장합니다. 글꼴을 설치할 필요가 없습니다. `output/BetchuGame/Betchu.exe`가 이 버전이며 Unity 실행판은 `output/Betchu-Windows/Betchu.exe`입니다.
- `Tools/gear.cjs`는 장비 아이콘을 다시 만들 때 쓰는 선택 도구입니다. 빌드에 필요한 PNG는 이미 포함되어 있습니다.

## 글꼴

한글 제목과 이름, 버튼에는 카페24(주)가 제공하는 카페24 써라운드를 사용했습니다. Copyright ⓒ Cafe24 Corp. All Rights Reserved. SIL Open Font License 1.1 전문은 프로젝트의 `Assets/StreamingAssets/Licenses/Cafe24Ssurround-OFL.txt`와 Windows판의 `Betchu_Data/StreamingAssets/Licenses/Cafe24Ssurround-OFL.txt`에 있습니다. 지원하지 않는 문자가 있는 경우 기기에 설치된 글꼴로 표시합니다.

초록색 BETCHU 로고와 영문 캐릭터 이름에는 사용자가 제공한 Stars Regular를 적용했습니다. 이 글꼴의 재배포 허용 범위는 확인되지 않았습니다. 외부 공개 전 사용 권한을 확인하거나 공개 가능한 글꼴로 교체하세요.
