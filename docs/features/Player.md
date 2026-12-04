# Player

> 기능 폴더: `Assets/_Project/Features/Player/` · 상태: 구현 중 (프로토타입) · 담당: @

## 목표
3인칭 점프맵에서 플레이어가 카메라 기준으로 걷고·달리고·점프해서 발판을 건너갈 수 있게 한다. 점프 조작이 "손에 붙는" 느낌(코요테 타임, 점프 버퍼, 가변 점프)이 이 게임의 핵심이다.

## 규칙
- 이동은 `CharacterController` 기반. 입력 방향은 **카메라의 수평 forward/right** 기준. 캐릭터는 이동 방향으로 회전한다.
- Sprint를 누르고 있는 동안 최고 속도가 Sprint 속도로 바뀐다(공중에서도 적용).
- 점프
  - 지면에 있거나, 지면을 떠난 지 `CoyoteTime` 이내면 점프 가능(점프로 떠난 경우는 제외).
  - 착지 `JumpBufferTime` 전에 누른 점프는 착지 순간 실행된다.
  - 상승 중 점프 버튼을 떼면 중력이 `JumpCutGravityMultiplier`배가 되어 낮게 뛴다(가변 점프).
  - 하강 중에는 중력 `FallGravityMultiplier`배, 낙하 속도는 `MaxFallSpeed`로 제한.
  - 머리가 천장에 닿으면 상승 속도를 0으로.
- 움직이는/회전하는 발판: 밟고 있는 콜라이더의 Transform을 기억해 매 프레임 그 이동량·Y회전량만큼 플레이어를 옮긴다. 발판 스크립트는 `DefaultExecutionOrder(-50)`으로 플레이어보다 먼저 움직인다.
- 리스폰(`IRespawnable.Respawn`)은 위치·회전을 순간이동시키고 속도·점프 상태를 초기화, 카메라를 즉시 스냅한다.
- 카메라
  - 마우스(픽셀당 각도) / 오른쪽 스틱(초당 각도)으로 궤도 회전. Pitch는 `MinPitch..MaxPitch`로 제한.
  - Pivot은 SmoothDamp로 따라간다. Pivot→카메라 방향으로 SphereCast해서 가려지면 즉시 당기고, 풀리면 천천히 복귀(플레이어 자신의 콜라이더·트리거는 무시).
  - 플레이 시작 시 커서 잠금. Esc로 해제, 게임 화면 좌클릭으로 다시 잠금. 커서가 풀려 있으면 시점 회전을 받지 않는다.

## 수치
데이터: `Assets/_Project/Features/Player/Data/`
- `PlayerMovementSettings.asset` — 이동·점프·중력 (걷기 6, 달리기 9.5 m/s, 점프 높이 2.2 m, 코요테 0.12 s, 버퍼 0.15 s 등)
- `ThirdPersonCameraSettings.asset` — 거리, pivot 오프셋, pitch 범위, 감도, 충돌 반경

값은 각 에셋 인스펙터의 툴팁에 단위와 의미가 적혀 있다. 여기에 수치를 다시 적지 않는다.

## 입력
`Assets/InputSystem_Actions.inputactions`의 `Player` 맵 (프로젝트 와이드 액션, 컴포넌트에 에셋을 지정하면 그걸 사용)
- `Move` — WASD / 왼쪽 스틱
- `Look` — 마우스 / 오른쪽 스틱
- `Jump` — Space / South(A) 버튼
- `Sprint` — Left Shift / 왼쪽 스틱 누르기
- Esc(커서 해제)는 `Keyboard.current`로 직접 읽는다(Input System).

## UI
- 없음 (HUD는 JumpCourse)

## 아트·사운드
- 그레이박스: 캡슐 + 바이저 큐브, URP/Lit 머티리얼 `Art/M_Player.mat`, `Art/M_PlayerVisor.mat`
- 프리팹: `Prefabs/PlayerRig.prefab` (Player + Main Camera. 카메라 참조가 프리팹 안에서 연결되어 있다)

## 다른 기능과의 관계
- `Game.Core.IRespawnable`을 구현한다. 코스(JumpCourse)는 트리거에 들어온 콜라이더에서 이 인터페이스를 찾아 리스폰시킨다. Player는 JumpCourse를 모른다.

## 완료 조건
- [x] 카메라 기준 걷기·달리기, 이동 방향으로 회전
- [x] 점프: 코요테 타임, 점프 버퍼, 가변 높이
- [x] 3인칭 궤도 카메라: 시점 회전, pitch 제한, 부드러운 추적, 벽 충돌 당김
- [x] 움직이는·회전하는 발판 위에서 같이 이동
- [x] 튜닝 값 전부 ScriptableObject

## 안 하는 것
- 애니메이션·캐릭터 모델, 사운드
- 발판에서 점프할 때 발판 속도 상속(관성)
- 경사면 미끄러짐, 벽 점프, 대시, 더블 점프
- 카메라 자동 회전(뒤따라 돌기), 감도 옵션 UI
