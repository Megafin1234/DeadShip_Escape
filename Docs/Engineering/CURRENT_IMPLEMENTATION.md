# Deadship: Orpheus 현재 구현 상태

## 1. 기준과 프로젝트 상태

- Project: **Deadship: Orpheus**
- Engine: **Unity**
- Language: **C#**
- Current phase: 기존 프로토타입 시스템 위에 1차 전투/스킬 구조를 확장하는 단계
- Current goal: 기존 이동, 사격, 적, 레이드, 인벤토리 구조를 유지하면서 Shield/Break와 Q/E 스킬 최소 구현
- 조사 기준: 현재 코드, 씬 YAML, 프리팹 YAML, ScriptableObject 에셋, GUID 참조
- Unity Editor 실행: 수행하지 않음
- 컴파일 및 Play Mode: **확인 불가**

## 2. 실제로 구현된 기능

### 2.1 스쿼드 런타임 생성

`Assets/Scripts/bridge/PlayerSquadBridge.cs`의 `Awake()`가 다음 상태를 메모리에서 생성한다.

- 3개 고정 포지션의 `SquadRuntime`
- 포지션별 장비 슬롯 4개, 총 12개
- 포지션별 인벤토리 24개, 총 72개
- 각 포지션 초기 해금 인벤토리 12개
- 창고 210개, 초기 해금 70개
- 퀵 슬롯 4개
- `ItemInstanceRepository`
- 능력치, 체력, 아이템 이동·사용·루트 서비스

`SeedDebugItems()`가 테스트용 강철판을 삽입하므로 현재 초기 상태는 순수한 빈 새 게임 상태가 아니다.

### 2.2 캐릭터와 편성

다음 `CharacterDefinition` 에셋 세 개가 실제 씬의 `PlayerSquadBridge`에 연결되어 있다.

- `Assets/Data/CharacterDefinitions/CD_Position1_test.asset`
  - `char_pos1_test`
  - Main Operator
  - 공격 10, 체력 80
  - 공격 패시브 +10
  - 장비 손실 보호
- `Assets/Data/CharacterDefinitions/CD_Position2_test.asset`
  - `char_pos2_test`
  - Companion
  - 공격 5, 체력 100
  - 체력 패시브 +20
- `Assets/Data/CharacterDefinitions/CD_Position3_test.asset`
  - `char_pos3_test`
  - Backline Support
  - 공격 5, 체력 75
  - CarryWeight +5
  - 인벤토리 손실 보호

`SquadFormationPanelUI`를 통한 캐릭터 배치, 포지션 교환, 해제가 구현되어 있다. 2번 포지션은 씬의 동료 바디 활성 여부에 연결된다. 3번 포지션은 합산 스탯에는 참여하지만 별도 전투 바디가 확인되지 않는다.

### 2.3 플레이어 이동과 전투

다음 기능이 코드로 구현되어 있다.

- WASD 이동: `PlayerController.Update()`
- 마우스 방향 회전: `PlayerController.RotateTowardMouse()`
- Space 대시: `PlayerController.HandleDash()`
- Mouse0 자동 사격: `PlayerShooter.Shoot()`
- R 재장전: `PlayerAmmo.Update()`
- 플레이어 총알 생성과 적 피해: `Bullet.OnTriggerEnter()`
- 공유 스쿼드 체력 피해: `PlayerHealth.TakeDamage()`
- 플레이어가 공격한 적을 전투 컨텍스트에 기록: `PlayerCombatContext`
- UI·모달·전멸 상태에서 행동 차단: `PlayerSquadBridge.CanPlayerAct()`

관련 파일은 `Assets/Scripts/player_companion`과 `Assets/Scripts/bridge/PlayerSquadBridge.cs`다.

### 2.4 동료 AI와 전투

`CompanionAIController`와 `CompanionShooter`에 다음 기능이 구현되어 있다.

- 플레이어 추적
- 최대 거리 초과 시 순간 재배치
- `PlayerCombatContext.CurrentTarget` 공유
- 공격 사거리 진입
- 시야 확인
- 사격 위치 재조정과 스트레이프
- 합산 스쿼드 공격력·발사 간격 사용
- NavMesh 기반 이동

실제 경로 탐색 및 사격 정상 여부는 Play Mode를 실행하지 않아 **확인 불가**다.

### 2.5 적 AI와 전투

`Enemy`, `EnemyAlert`, `EnemyShooter`, `EnemyHealth`에 다음 기능이 구현되어 있다.

- 순찰
- 거리·각도 기반 탐지
- 소음 및 피격 반응
- 접근, 공격 거리 유지, 스트레이프
- 시야 확인
- 버스트 사격과 재장전
- 체력과 월드 체력바
- 사망 시 퀘스트 KillEnemy 이벤트
- 사망 시 랜덤 전리품 생성

`Assets/Prefabs/Enemy.prefab`에는 적 총알과 전리품 프리팹 참조가 연결되어 있다.

### 2.6 아이템, 장비, 인벤토리

다음 기능이 구현되어 있다.

- ScriptableObject 기반 아이템 정의
- 장비, 무기, 소비 아이템, 재료, 귀중품 분류
- 아이템 인스턴스 고유 ID
- 인벤토리, 장비, 창고, 루트 컨테이너
- 잠금 슬롯
- 드래그 앤 드롭
- 빈 슬롯 이동
- 스택 병합
- 슬롯 교환
- 자동 이동
- 장비 타입별 장착 검증
- 소비 아이템 사용
- 바닥에 버리기와 줍기
- 월드 상자 및 적 전리품
- 인벤토리·창고 슬롯 해금 UI
- 아이템 즐겨찾기

핵심 파일:

- `Assets/Scripts/itemSystem/Definitions`
- `Assets/Scripts/itemSystem/Runtime`
- `Assets/Scripts/itemSystem/Service`
- `Assets/Scripts/Loot`
- `Assets/Scripts/UI/RaidOverlayUIController.cs`

`Assets/Data/Databases/DB_ItemDefinitions.asset`에는 현재 12개 아이템 정의가 등록되어 있다.

### 2.7 소비 효과와 버프

`ItemUseService`, `UsableEffectType`, `ActiveBuffType`, `PlayerSquadBridge.AddTimedBuff()`, `SquadStatCalculator.ApplyActiveBuffs()`를 통해 다음 효과가 구현되어 있다.

- 체력 회복
- 이동속도 임시 버프
- 공격력 임시 버프

독립적인 캐릭터 스킬이 아니라 소비 아이템 효과 경로다.

### 2.8 레이드와 추출

`RaidSessionController`, `AreaTransitionController`, `RaidWorldResetController`, `RaidExtractionZone`에 다음 흐름이 구현되어 있다.

- 기지 상호작용으로 레이드 시작
- 출발 전 휴대 아이템 스냅샷
- 기존 드롭 제거
- 상자 리셋
- 고정 스폰 지점의 적 재생성
- 화면 페이드
- 같은 씬 안에서 Base/Raid 위치 이동
- 추출 구역 5초 체류
- 정상 추출
- 공유 체력 전멸 후 지연 복귀
- 캐릭터 손실 보호 플래그에 따른 패널별 아이템 손실
- 기지 복귀 시 체력·바디 회복
- 레이드 결과 UI 표시

현재 `BaseArea`와 `RaidArea`는 `Assets/Scenes/Practice_TopDown.unity`에 동시에 존재한다. 별도 씬 로딩은 구현되어 있지 않다.

### 2.9 퀘스트와 NPC

다음 기능이 구현되어 있다.

- ScriptableObject 퀘스트 조건과 보상
- NPC 프로필의 퀘스트 제공
- 수주
- 적 처치 이벤트 진행
- 추출 이벤트 진행
- 아이템 제출
- 완료 상태
- 창고 보상 지급
- 퀘스트 목록 UI
- NPC 수주·제출·보상 UI

현재 데이터:

- `Assets/Data/Quests/Test_Kill_Quest.asset`
  - 적 `enemy_default` 3회 처치
- `Assets/Data/Quests/Test_submit.asset`
  - 강철판 3개 제출
  - `displayName`은 비어 있음
- `Assets/Data/Npc/New Npc Quest Profile.asset`
  - 제출 퀘스트 참조

## 3. 일부만 구현된 기능

### 3.1 능력치 반영

`SquadStatCalculator`는 다양한 능력치를 계산하지만 현재 실제 런타임 소비 범위가 제한적이다.

실제 사용이 확인된 값:

- `Attack`
- `Health`
- `MoveSpeed`
- `FireInterval`
- UI의 `CarryWeight` 표시

계산 또는 데이터는 있으나 완전한 게임플레이 연결이 확인되지 않은 값:

- `AttackRange`
- `BulletSpreadVertical`
- `BulletSpreadHorizontal`
- `WeaponStatBlock.ammoCount`
- CarryWeight 기반 인벤토리 제한

### 3.2 캐릭터 프리팹

`CharacterDefinition`에는 `characterPrefab` 필드가 있지만 세 현재 에셋 모두 비어 있고 코드 생성 사용처도 확인되지 않는다. 캐릭터 데이터와 씬 전투 바디 교체가 완전히 연결된 구조는 아니다.

### 3.3 인벤토리 슬롯 규칙

`PositionRuleDefinition`에는 다음 값이 존재한다.

- `BaseInventorySlots`
- `MaxGearBonusSlots`
- `MaxUpgradeBonusSlots`

그러나 `PlayerSquadBridge.InitializeInventorySlots()`는 포지션마다 24칸, 초기 12칸으로 고정하며 위 수치를 사용하지 않는다. 슬롯 규칙 데이터와 실제 슬롯 생성·해금이 완전히 연결되지 않았다.

### 3.4 퀵 슬롯

퀵 슬롯 UI와 1~4 입력, 소비 아이템 사용은 구현되어 있다. 다만 `SquadRuntime.QuickSlotContainer`와 별도의 `SquadRuntime.QuickSlots`가 함께 존재하며 전자는 실제 흐름 사용처가 확인되지 않는다.

### 3.5 아이템 마커와 런타임 필드

- 즐겨찾기 토글은 구현되어 있다.
- 퀘스트 마커용 `SetQuestMarked()`는 호출처가 확인되지 않는다.
- 씬의 `ItemContextMenuUI.questMarkButton`은 null이다.
- `ItemInstance.CurrentUseCount`, `CurrentDurability`, `SlotState.IsReserved`는 저장되지만 실제 로직 사용처가 확인되지 않는다.

### 3.6 레이드 결과

레이드 전후 아이템 비교와 결과 표시는 구현되어 있다. 다만 `RaidSessionController.GetCurrentRaidCarryItemNames()`가 아이템 표시명 한 개씩만 기록하므로 다음은 정확히 표현되지 않는다.

- 스택 수량 증감
- 같은 표시명을 가진 다른 아이템
- 아이템 ID 기반 비교

### 3.7 입력 시스템

- `Assets/InputSystem_Actions.inputactions`에 Player/UI 액션 맵이 존재한다.
- 게임 C#은 `UnityEngine.Input`을 사용한다.
- UI EventSystem은 Input System 패키지의 기본 Input Actions를 사용한다.

따라서 프로젝트 커스텀 Input Actions와 게임 입력의 통합은 일부만 구성된 상태다.

### 3.8 퀘스트 초기화

`QuestManager.initialQuests`에 처치 퀘스트가 씬에서 연결되어 있지만 `QuestManager.Awake()`의 초기 등록 루프가 주석 처리되어 있다. 처치 퀘스트는 현재 씬·NPC 연결 기준으로 수주 경로가 확인되지 않는다.

## 4. 미구현 기능

현재 코드와 데이터에서 다음 시스템은 확인되지 않는다.

- 영속 저장 및 로드
- 세이브 슬롯
- 퀘스트 진행 영속화
- 인벤토리·장비·편성 영속화
- 독립적인 `Skill`/`Ability` 정의
- 캐릭터별 Q/E 스킬
- 스킬 쿨다운 런타임
- 스킬 HUD
- Shield/Break 전투 상태
- Shield 흡수 및 Break 전환 피해 파이프라인
- 여러 레이드 맵을 선택하는 데이터 기반 맵 정의
- `SceneManager` 기반 맵 로딩
- 캐릭터 프리팹 생성·교체 파이프라인
- 자동화된 Unity 테스트

위 항목은 파일·참조 검색 기준으로 확인되지 않은 것이며, Unity Editor 실행 중 동적 생성되는 별도 외부 도구 상태는 **확인 불가**다.

## 5. Unity Editor에서 수동 연결되는 항목

`Assets/Scenes/Practice_TopDown.unity`에 다음 항목이 serialized field로 연결되어 있다.

### `PlayerSquadBridge`

- 아이템 데이터베이스
- 세 포지션 규칙
- 세 캐릭터 정의
- 플레이어 바디
- 동료 바디
- 퀘스트 매니저 및 UI 관련 참조

### `RaidSessionController`

- `PlayerSquadBridge`
- `SessionStateController`
- `AreaTransitionController`
- `RaidWorldResetController`
- `QuestManager`
- `RaidExtractionZone`
- `RaidResultPanelUI`

### `AreaTransitionController`

- 플레이어 Transform
- 동료 Transform
- Base 스폰 지점
- Raid 스폰 지점
- 화면 페이드 UI

### 전투 객체

- 플레이어 총알 프리팹과 fire point
- 적 총알 프리팹
- 적 전리품 프리팹
- 동료 `NavMeshAgent`, shooter, combat context, fire point
- 상호작용 레이어와 UI

### UI

- 레이드 메뉴 버튼의 persistent UnityEvent
- 인벤토리·장비·창고 패널
- 아이템 슬롯 프리팹
- 편성 패널과 캐릭터 로스터
- 퀘스트·NPC·레이드 결과·업그레이드 패널

새로운 씬 참조가 필요한 기능은 런타임 검색이나 자동 생성을 추가하기보다 Unity Editor에서 연결할 대상과 절차를 명시해야 한다.

## 6. 실제 게임 씬과 Build Settings

### 씬 상태

| 씬 | 현재 역할 |
| --- | --- |
| `Assets/Scenes/SampleScene.unity` | 카메라·조명·Global Volume 중심 기본 씬 |
| `Assets/Scenes/Practice_TopDown.unity` | 실제 게임 시스템과 UI가 연결된 주 씬 |
| `Assets/Scenes/ItemSystem_Test.unity` | `ItemSystemTestBootstrap` 수동 테스트 씬 |
| `Assets/_Recovery/*.unity` | Unity 복구 씬 |

### Build Settings

`ProjectSettings/EditorBuildSettings.asset`에는 다음 씬만 활성화되어 있다.

```text
Assets/Scenes/SampleScene.unity
```

따라서 현재 빌드를 실행했을 때 `Practice_TopDown` 게임이 자동 시작되는 구조가 아니다.

실제 빌드 실행 결과와 씬 로딩 후 Console 상태는 Unity Editor 및 빌드를 실행하지 않아 **확인 불가**다.

## 7. 현재 입력 요약

| 기능 | 실제 코드 입력 | 클래스 |
| --- | --- | --- |
| 이동 | Horizontal/Vertical | `PlayerController` |
| 대시 | Space | `PlayerController` |
| 발사 | Mouse0 | `PlayerShooter` |
| 재장전 | E | `PlayerAmmo` |
| 상호작용 | F | `PlayerInteraction` |
| 퀵 슬롯 | 1~4 | `QuickSlotInputController` |
| 레이드 오버레이 | Tab/Escape | `RaidOverlayUIController` |

현재 E는 재장전에 사용된다. 향후 목표인 Q/E 스킬에서 E를 사용하려면 재장전 키와 입력 우선순위·상태 조건을 먼저 결정해야 한다.
