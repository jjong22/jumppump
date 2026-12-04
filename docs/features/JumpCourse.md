# JumpCourse

> 기능 폴더: `Assets/_Project/Features/JumpCourse/` · 상태: 구현 중 (프로토타입) · 담당: @

## 목표
시작 지점에서 골까지 발판을 건너는 장애물 코스. 체크포인트, 낙사 리스폰, 기록 타이머로 "다시 한 번" 하게 만드는 루프를 만든다.

## 규칙
- **런 시작**: 씬 시작 또는 Restart 입력 시 시작 지점으로 리스폰, 타이머·사망 수·체크포인트 초기화. `CourseEvents.RunStarted`.
- **체크포인트**: 트리거에 플레이어(`IRespawnable`)가 들어오면 **마지막으로 밟은** 체크포인트가 리스폰 지점이 된다(뒤로 돌아가 이전 체크포인트를 밟으면 그쪽으로 바뀜). 활성 체크포인트는 깃발이 초록색. `CourseEvents.CheckpointReached(index)`.
- **킬존**: 맵 아래의 큰 트리거. 들어오면 사망 수 +1, 현재 리스폰 지점으로 순간이동. `CourseEvents.PlayerDied(deaths)`.
- **골**: 트리거에 들어오면 타이머 정지, HUD에 `CLEAR!`와 기록. 한 런에 한 번만. 클리어 후에도 이동·낙사는 가능(기록은 고정). `CourseEvents.GoalReached(time)`.
- **움직이는 발판** (`MovingPlatform`): 시작 위치 ↔ 시작+offset 을 SmoothStep으로 왕복, 양 끝에서 대기.
- **회전 발판** (`RotatingPlatform`): 로컬 Y축 회전. 십자 모양 프리팹.
- **사라지는 발판** (`DisappearingPlatform`): 위쪽 트리거에 플레이어가 닿으면 `_delay`초 깜빡인 뒤 사라지고 `_hiddenTime`초 후 복귀.
- 발판 스크립트는 `DefaultExecutionOrder(-50)`, `CourseManager`는 `-100`.

## 수치
발판·체크포인트별 수치는 레벨 배치값이라 각 인스턴스의 인스펙터(`[SerializeField]`)에 둔다: 이동 offset·왕복 시간·대기 시간, 회전 속도, 사라지는 지연·숨김 시간. HUD 글자 크기·토스트 시간은 `CourseHud` 인스펙터.

## 입력
- `Player/Restart` — R / 게임패드 Select (이 PR에서 `InputSystem_Actions.inputactions`에 추가)

## UI
- 좌상단: `TIME m:ss.cc`, `DEATHS n`, 조작 힌트
- 체크포인트 통과 시 중앙에 `CHECKPOINT n` 1.5초
- 골: 중앙에 `CLEAR!` + 최종 기록 + "Press R to run again"
- `CourseHud`가 런타임에 uGUI Canvas와 Legacy Text를 만든다(TMP 리소스 불필요).

## 아트·사운드
- 그레이박스 URP/Lit 머티리얼: `Materials/` (발판 회색, 움직이는 발판 하늘색, 회전 보라, 사라짐 빨강, 체크포인트 파랑→초록, 골 금색)
- 프리팹: `Prefabs/` — Platform, MovingPlatform, RotatingPlatform, DisappearingPlatform, Checkpoint, Goal, KillZone, CourseSystems(CourseManager + CourseHud)
- 씬: `Assets/_Project/Scenes/JumpMap.unity` (Build Settings 0번)

## 다른 기능과의 관계
- `Game.Core.IRespawnable`: 트리거에 들어온 콜라이더의 부모에서 찾는다. 플레이어 타입을 직접 참조하지 않는다. `CourseManager._player`는 `MonoBehaviour`로 받고 `IRespawnable`로 캐스팅한다(Restart용).
- `Game.Core.CourseEvents`: 런 시작/체크포인트/사망/골 이벤트를 발행한다. HUD도 이 이벤트를 구독한다.

## 완료 조건
- [x] 체크포인트 트리거 → 리스폰 지점 갱신
- [x] 맵 아래로 떨어지면 체크포인트(없으면 시작점)로 리스폰, 사망 수 증가
- [x] 골 도달 시 타이머 정지, CLEAR와 기록 표시
- [x] R로 처음부터 재시작
- [x] 움직이는 발판이 플레이어를 태워 나른다
- [x] JumpMap 씬: 발판 19개(난이도 점진), 체크포인트 3, 골, 킬존

## 안 하는 것
- 최고 기록 저장, 리더보드, 메뉴·일시정지 화면
- 발판에 플레이어가 끼였을 때(엘리베이터 아래) 압사 처리
- 사운드, 파티클
