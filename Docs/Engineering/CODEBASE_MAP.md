# Deadship: Orpheus 코드베이스 맵

## 문서 기준

- 조사 기준: 현재 저장소의 C# 코드, Unity YAML, ScriptableObject 에셋 및 GUID 참조
- Unity version: `6000.4.0f1`
- 실제 게임 구현 씬: `Assets/Scenes/Practice_TopDown.unity`
- Unity Editor 실행: 수행하지 않음
- 컴파일 및 Play Mode 결과: **확인 불가**

이 문서는 현재 코드의 위치와 호출 관계를 찾기 위한 지도이다. 실제 구현이 문서와 다를 경우 코드를 우선한다.

## 1. 프로젝트 구조

| 영역 | 경로 | 역할 |
| --- | --- | --- |
| 전체 런타임 조립 | `Assets/Scripts/bridge` | 스쿼드 생성, 서비스 생성, 씬 바디 바인딩 |
| 캐릭터·스쿼드 | `Assets/Scripts/character` | 캐릭터 정의, 공유 체력, 합산 능력치, 레이드 컨텍스트 |
| 플레이어·동료 | `Assets/Scripts/player_companion` | 이동, 사격, 탄약, 체력, 상호작용, 동료 AI |
| 적 | `Assets/Scripts/Enemy.cs`, `EnemyAlert.cs`, `EnemyHealth.cs`, `EnemyShooter.cs` | 탐지, 상태 전환, 사격, 사망 |
| 아이템 | `Assets/Scripts/itemSystem` | 아이템 정의, 런타임 인스턴스, 슬롯, 이동·스택·사용 서비스 |
| 루트 | `Assets/Scripts/Loot` | 상자, 적 전리품, 바닥 아이템, 레이드 루트 초기화 |
| 레이드 | `Assets/Scripts/Raid` | 시작, 추출, 전멸, 기지·레이드 전환, 적 리셋 |
| 퀘스트 | `Assets/Scripts/Quest` | 퀘스트 정의, 진행, 제출, 보상 |
| UI | `Assets/Scripts/UI` | 레이드 오버레이, 인벤토리, 편성, 퀘스트, 결과, 업그레이드 |
| 데이터 | `Assets/Data` | CharacterDefinition, PositionRuleDefinition, ItemDefinition, QuestData 에셋 |
| 씬 | `Assets/Scenes` | 기본 씬, 실제 게임 씬, 아이템 테스트 씬 |
| 프리팹 | `Assets/Prefabs` | 적, 총알, 전리품, 드롭 아이템, UI 항목 |

`Assets` 아래 C# 스크립트는 139개이며 `.asmdef`/`.asmref`는 확인되지 않았다. 프로젝트 코드는 기본 `Assembly-CSharp`에 컴파일되는 구조다.

## 2. 주요 시스템과 핵심 클래스

### 2.1 전체 조립과 상태 소유

#### `PlayerSquadBridge`

- 파일: `Assets/Scripts/bridge/PlayerSquadBridge.cs`
- 역할: 현재 프로젝트의 실질적인 composition root
- 핵심 메서드:
  - `Awake()`
  - `BuildSquad()`
  - `BuildServices()`
  - `BindExistingComponents()`
  - `RecalculateAndApply()`
  - `CanPlayerAct()`
  - `ApplyRaidWipeLoss()`
- 생성하는 런타임 객체:
  - `SquadRuntime`
  - `ItemInstanceRepository`
  - `ContainerState` 창고
  - `RaidSquadContext`
  - `SquadStatCalculator`
  - `SharedHealthService`
  - `ItemMoveService`
  - `AutoMoveService`
  - `ItemUseService`
  - `LootContainerFactory`
  - `ItemMarkerStateRepository`
  - `LootTransferService`
- 씬 연결:
  - `Assets/Scenes/Practice_TopDown.unity`에서 캐릭터 정의 3개, 포지션 규칙 3개, 아이템 DB, 플레이어 바디, 동료 바디가 serialized field로 연결된다.

`GameManager` 클래스는 `Assets/Scripts`에서 확인되지 않았다.

### 2.2 캐릭터와 스쿼드

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `CharacterDefinition` | `Assets/Scripts/character/CharacterDefinition.cs` | 캐릭터 ID, 표시명, 기본 공격·체력, 패시브, 손실 보호 정의 |
| `SquadRuntime` | `Assets/Scripts/itemSystem/Runtime/SquadRuntime.cs` | 세 포지션, 인벤토리, 장비, 퀵 슬롯, 합산 스탯, 전투 상태 보유 |
| `SquadPositionRuntime` | `Assets/Scripts/itemSystem/Runtime/SquadPositionRuntime.cs` | 포지션별 캐릭터와 인벤토리 구간 상태 |
| `RaidSquadContext` | `Assets/Scripts/character/RaidSquadContext.cs` | 스쿼드와 플레이어·동료 바디를 묶는 레이드용 컨텍스트 |
| `SquadStatCalculator` | `Assets/Scripts/character/SquadStatCalculator.cs` | 캐릭터·장비·무기·버프 능력치 합산 |
| `SharedHealthService` | `Assets/Scripts/character/SharedHealthService.cs` | 합산 최대 체력과 공유 현재 체력 관리 |
| `SquadFormationPanelUI` | `Assets/Scripts/UI/SquadFormationPanelUI.cs` | 캐릭터 배치·교환·해제 |

현재 `CharacterDefinition.CharacterPrefab`은 코드에서 생성에 사용되지 않는다. 실제 전투 바디는 씬에 배치된 `playerBody`와 `companionBody`다.

### 2.3 플레이어 전투

| 클래스 | 파일 | 핵심 메서드/역할 |
| --- | --- | --- |
| `PlayerController` | `Assets/Scripts/player_companion/PlayerController.cs` | `Update()`, `HandleDash()`, 이동·회전·대시 |
| `PlayerShooter` | `Assets/Scripts/player_companion/PlayerShooter.cs` | `Update()`, `Shoot()`, 플레이어 총알 생성 |
| `PlayerAmmo` | `Assets/Scripts/player_companion/PlayerAmmo.cs` | `CanShoot()`, 재장전 및 고정 탄창 관리 |
| `PlayerHealth` | `Assets/Scripts/player_companion/PlayerHealth.cs` | `TakeDamage()`, 공유 체력에 피해 전달 |
| `Bullet` | `Assets/Scripts/player_companion/Bullet.cs` | 적 충돌 시 `EnemyHealth.TakeDamage()` 호출 |
| `PlayerCombatContext` | `Assets/Scripts/player_companion/PlayerCombatContext.cs` | 플레이어가 공격한 현재 적 타깃 공유 |
| `PlayerInteraction` | `Assets/Scripts/player_companion/PlayerInteraction.cs` | F 입력과 `InteractableBase` 호출 |

`PlayerShooter`와 `CompanionShooter`는 `PlayerSquadBridge.Squad.DerivedStats.Attack`과 `FireInterval`을 사용한다. `PlayerController` 이동속도는 `PlayerSquadBridge.RecalculateAndApply()`에서 반영된다.

### 2.4 동료 전투

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `CompanionAIController` | `Assets/Scripts/player_companion/CompanionAIController.cs` | NavMesh 추적, 전투 위치 조정, 시야 확인, 타깃 회전 |
| `CompanionShooter` | `Assets/Scripts/player_companion/CompanionShooter.cs` | 합산 공격력과 발사 간격으로 사격 |
| `PlayerCombatContext` | `Assets/Scripts/player_companion/PlayerCombatContext.cs` | 플레이어와 동료 사이의 현재 타깃 공유 |

현재 씬에서 동료는 `NavMeshAgent`가 활성이고 `CharacterController`와 `PlayerController`가 비활성으로 직렬화되어 있다.

### 2.5 적

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `Enemy` | `Assets/Scripts/Enemy.cs` | 순찰, 접근, 유지, 스트레이프 상태 및 탐지 |
| `EnemyAlert` | `Assets/Scripts/EnemyAlert.cs` | 소음·피격 기반 경계 연동 |
| `EnemyShooter` | `Assets/Scripts/EnemyShooter.cs` | 거리·시야·버스트·재장전 기준 사격 |
| `EnemyHealth` | `Assets/Scripts/EnemyHealth.cs` | 피해, 퀘스트 KillEnemy 이벤트, 전리품 생성, 파괴 |
| `SoundManager` | `Assets/Scripts/SoundManager.cs` | 오디오가 아닌 게임 내 소음 이벤트 전달 |

`Assets/Prefabs/Enemy.prefab`에는 위 컴포넌트와 `NavMeshAgent`, 적 총알, 적 전리품 프리팹이 연결되어 있다.

### 2.6 아이템과 인벤토리

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `ItemDefinitionBase` | `Assets/Scripts/itemSystem/Definitions/ItemDefinitionBase.cs` | 공통 아이템 ScriptableObject 정의 |
| `ItemDatabase` | `Assets/Scripts/itemSystem/Definitions/ItemDatabase.cs` | 정의 ID 조회 |
| `ItemInstance` | `Assets/Scripts/itemSystem/Runtime/ItemInstance.cs` | 런타임 고유 ID와 수량 |
| `ItemInstanceRepository` | `Assets/Scripts/itemSystem/Service/ItemInstanceRepository.cs` | 런타임 아이템 인스턴스 저장소 |
| `ContainerState` | `Assets/Scripts/itemSystem/Runtime/ContainerState.cs` | 슬롯 컬렉션 |
| `SlotState` | `Assets/Scripts/itemSystem/Runtime/SlotState.cs` | 잠금·아이템 ID·슬롯 종류 |
| `ItemMoveService` | `Assets/Scripts/itemSystem/Service/ItemMoveService.cs` | 이동, 합치기, 교환 |
| `AutoMoveService` | `Assets/Scripts/itemSystem/Service/AutoMoveServices.cs` | 인벤토리·장비·창고 자동 이동 |
| `StackService` | `Assets/Scripts/itemSystem/Service/StackService.cs` | 스택 병합 |
| `ItemUseService` | `Assets/Scripts/itemSystem/ConSumable/ItemUseService.cs` | 소비 아이템 효과 적용 |
| `RaidOverlayUIController` | `Assets/Scripts/UI/RaidOverlayUIController.cs` | 인벤토리·장비·창고·루트 UI 조정 |
| `ContainerPanelView` | `Assets/Scripts/UI/ContainerPanelView.cs` | 슬롯 패널 바인딩 |
| `ItemSlotView` | `Assets/Scripts/UI/ItemSlotView.cs` | 개별 슬롯 표시 및 드래그 이벤트 |

아이템 정의 12개는 `Assets/Data/Databases/DB_ItemDefinitions.asset`에 등록되어 있다.

### 2.7 루트와 드롭

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `LootInteractable` | `Assets/Scripts/Loot/LootInteractable.cs` | 월드 상자 및 적 전리품 상호작용 |
| `LootContainerFactory` | `Assets/Scripts/Loot/LootContainerFactory.cs` | 랜덤 루트 컨테이너 생성 |
| `LootTransferService` | `Assets/Scripts/Loot/LootTransferService.cs` | 루트에서 인벤토리로 이동 |
| `DroppedItemSpawner` | `Assets/Scripts/Loot/DropItemSpawner.cs` | 바닥 드롭 프리팹 생성 |
| `WorldDroppedItemInteractable` | `Assets/Scripts/Loot/WorldDroppedItemInteractable.cs` | 바닥 아이템 줍기 |
| `RaidLootResetController` | `Assets/Scripts/Loot/RaidLootResetController.cs` | 레이드 상자 초기화 |

### 2.8 레이드, 맵 이동, 추출

| 클래스 | 파일 | 핵심 메서드/역할 |
| --- | --- | --- |
| `RaidSessionController` | `Assets/Scripts/Raid/RaidSessionController.cs` | `StartRaidSession()`, `CompleteRaidByExtraction()`, `HandlePostReturnToBase()` |
| `SessionStateController` | `Assets/Scripts/Raid/SessionStateController.cs` | Base/Raid 상태 |
| `AreaTransitionController` | `Assets/Scripts/Raid/AreaTranstionController.cs` | 페이드와 동일 씬 위치 이동 |
| `RaidWorldResetController` | `Assets/Scripts/Raid/RaidWorldResetController.cs` | 드롭, 상자, 적 리셋 |
| `RaidEnemySpawnPoint` | `Assets/Scripts/Raid/RaidEnemySpawnPoint.cs` | 지정 적 프리팹 재생성 |
| `RaidEntranceInteractable` | `Assets/Scripts/Raid/RaidEntranceInteractable.cs` | 레이드 시작 상호작용 |
| `RaidExtractionZone` | `Assets/Scripts/Raid/RaidExtractionZone.cs` | 5초 체류 후 추출 |
| `RaidResultSummary` | `Assets/Scripts/Raid/RaidResultSummary.cs` | 출발 전후 아이템 이름 비교 결과 |

`AreaTranstionController.cs`는 실제 파일명 철자가 `Transtion`이며 클래스명은 `AreaTransitionController`다. 참조 안정성을 위해 명시적 승인 없이 이름을 변경하지 않는다.

### 2.9 퀘스트

| 클래스 | 파일 | 역할 |
| --- | --- | --- |
| `QuestData` | `Assets/Scripts/Quest/QuestData.cs` | 조건·보상 ScriptableObject |
| `QuestRuntime` | `Assets/Scripts/Quest/QuestRuntime.cs` | 조건별 진행도와 완료·보상 상태 |
| `QuestManager` | `Assets/Scripts/Quest/QuestManager.cs` | 수주, 이벤트 진행, 제출, 보상 |
| `NpcQuestProfile` | `Assets/Scripts/Quest/NpcQuestProfile.cs` | NPC가 제공하는 퀘스트 |
| `QuestPanelUI` | `Assets/Scripts/UI/QuestPanelUI.cs` | 활성 퀘스트 목록 |
| `NpcInteractionPanelUI` | `Assets/Scripts/UI/NpcInteractionPanelUI.cs` | 수주·제출·보상 UI |

적 사망은 `EnemyHealth.Die()`에서 `QuestEventType.KillEnemy`, 아이템 제출은 `PlayerSquadBridge.TrySubmitQuestItems()`, 정상 추출은 `RaidSessionController.HandlePostReturnToBase()`에서 `QuestEventType.Extract`를 발행한다.

### 2.10 입력과 UI 게이트

- 프로젝트 입력 자산: `Assets/InputSystem_Actions.inputactions`
- 게임 코드 입력: `UnityEngine.Input`
- UI EventSystem: `Unity.InputSystem.UI.InputSystemUIInputModule`
- 플레이어 행동 게이트: `PlayerSquadBridge.CanPlayerAct()`
- UI 모달 게이트: `PlayerSquadBridge.SetModalBlocker()`
- 오버레이 상태: `RaidOverlayUIController.IsAnyPanelOpen`

게임 입력 사용처:

- 이동: `PlayerController.Update()` — `Horizontal`, `Vertical`
- 대시: `PlayerController.HandleDash()` — Space
- 발사: `PlayerShooter.Shoot()` — Mouse0
- 재장전: `PlayerAmmo.Update()` — E
- 상호작용: `PlayerInteraction.Update()` — F
- 퀵 슬롯: `QuickSlotInputController.Update()` — 1~4
- 메뉴: `RaidOverlayUIController.Update()` — Tab/Escape

## 3. 시스템 간 호출 관계

```text
Practice_TopDown.unity serialized references
├─ PlayerSquadBridge.Awake()
│  ├─ BuildSquad()
│  ├─ BuildServices()
│  ├─ SeedDebugItems()
│  ├─ BindExistingComponents()
│  └─ RecalculateAndApply()
│     ├─ SquadStatCalculator.Recalculate()
│     ├─ SharedHealthService
│     └─ PlayerController.SetMoveSpeed()
│
├─ RaidEntranceInteractable.Interact()
│  ├─ RaidSessionController.StartRaidSession()
│  │  ├─ RaidWorldResetController.ResetRaidWorld()
│  │  └─ PlayerSquadBridge.EnterRaid()
│  └─ AreaTransitionController.MoveToRaid()
│
├─ PlayerShooter.Shoot()
│  └─ Bullet.OnTriggerEnter()
│     ├─ EnemyHealth.TakeDamage()
│     └─ PlayerCombatContext.SetTarget()
│
├─ EnemyHealth.Die()
│  ├─ QuestManager.PublishEvent(KillEnemy)
│  └─ LootContainerFactory.CreateRandomContainer()
│
├─ LootInteractable / WorldDroppedItemInteractable
│  └─ PlayerSquadBridge
│     ├─ ItemInstanceRepository
│     ├─ LootTransferService
│     └─ AutoMoveService / ItemMoveService
│
└─ RaidExtractionZone
   └─ RaidSessionController.CompleteRaidByExtraction()
      └─ AreaTransitionController.MoveToBase()
         └─ RaidSessionController.HandlePostReturnToBase()
```

## 4. 데이터 흐름

### 4.1 캐릭터와 전투 스탯

```text
CharacterDefinition assets
    + PositionRuleDefinition assets
    + Equipment/Weapon ItemDefinition assets
    + SquadRuntime.ActiveBuffs
        ↓
SquadStatCalculator.Recalculate()
        ↓
SquadRuntime.DerivedStats
        ├─ PlayerShooter: Attack, FireInterval
        ├─ CompanionShooter: Attack, FireInterval
        ├─ PlayerController: MoveSpeed
        ├─ SharedHealthService: Health
        └─ SquadPanelView: 표시
```

`AttackRange`, 탄 퍼짐, `WeaponStatBlock.ammoCount`, `CarryWeight`는 계산 또는 표시 구조는 있으나 현재 실전 사격·탄창·인벤토리 제한으로 모두 연결되지는 않는다.

### 4.2 아이템

```text
ItemDefinitionBase asset
        ↓ definitionId
ItemInstanceRepository
        ↓ instanceId
SlotState.ItemInstanceId
        ↓
ContainerState
        ├─ Squad inventory
        ├─ Equipment
        ├─ Stash
        └─ Loot container
        ↓
ContainerPanelView / ItemSlotView
```

슬롯은 인스턴스 객체 자체가 아니라 `ItemInstanceId`를 저장한다. 따라서 슬롯을 비울 때 저장소 인스턴스 수명도 함께 관리해야 한다.

### 4.3 레이드

```text
StartRaidSession()
    ↓ 출발 아이템 표시명 스냅샷
ResetRaidWorld()
    ↓
EnterRaid() + MoveToRaidRoutine()
    ↓
전투 / 루트 / 퀘스트
    ↓
Extraction 또는 Wipe
    ↓
MoveToBaseRoutine()
    ↓
RecoverAfterReturnToBase()
    + ApplyRaidWipeLoss() 또는 Extract 이벤트
    + RaidResultSummary
```

현재 레이드 결과 비교는 아이템 ID와 스택 수량이 아니라 표시명 목록을 사용한다.

## 5. 수정 시 중심이 되는 진입점

| 변경 목적 | 먼저 확인할 진입점 |
| --- | --- |
| 스쿼드 초기화·전체 연결 | `PlayerSquadBridge.Awake()/BuildSquad()/BuildServices()` |
| 합산 능력치 | `SquadStatCalculator.Recalculate()` |
| 플레이어 피해·사격 | `PlayerHealth.TakeDamage()`, `PlayerShooter.Shoot()` |
| Shield/Break 피해 통합 | `PlayerHealth`, `EnemyHealth`, `Bullet`, 적 총알 피해 경로 |
| Q/E 입력 | 현재 `UnityEngine.Input` 사용처와 `PlayerSquadBridge.CanPlayerAct()` |
| 스킬 효과·버프 | `ItemUseService.ApplyEffect()`, `PlayerSquadBridge.AddTimedBuff()`, `SquadStatCalculator.ApplyActiveBuffs()` |
| 캐릭터 추가 | `CharacterDefinition`, `PlayerSquadBridge.BuildSquad()`, `SquadFormationPanelUI` |
| 아이템 이동 | `ItemMoveService.MoveItem()`, `AutoMoveService`, `RaidOverlayUIController` |
| 레이드 시작·종료 | `RaidSessionController` |
| 맵 위치 이동 | `AreaTransitionController` |
| 적 생성·초기화 | `RaidWorldResetController`, `RaidEnemySpawnPoint` |
| 퀘스트 진행·보상 | `QuestManager.PublishEvent()/TryTurnInQuest()/TryClaimReward()` |
| UI 입력 차단 | `PlayerSquadBridge.CanPlayerAct()/SetModalBlocker()` |

## 6. 주요 serialized field 연결

`Assets/Scenes/Practice_TopDown.unity`에서 다음 연결이 확인된다.

- `PlayerSquadBridge`
  - `position1Rule`, `position2Rule`, `position3Rule`
  - `position1Character`, `position2Character`, `position3Character`
  - `itemDatabase`
  - `playerBody`, `companionBody`
- `RaidSessionController`
  - `PlayerSquadBridge`
  - `SessionStateController`
  - `AreaTransitionController`
  - `RaidWorldResetController`
  - `QuestManager`
  - `RaidExtractionZone`
  - `RaidResultPanelUI`
- `AreaTransitionController`
  - 플레이어·동료 Transform
  - Base/Raid 스폰 지점
  - 화면 페이드 UI
- 플레이어
  - `PlayerShooter` 총알 프리팹과 fire point
  - `PlayerAmmo` 탄약 UI
  - `PlayerInteraction` 상호작용 UI
- 동료
  - `CompanionAIController` 플레이어 타깃, `PlayerCombatContext`, `CompanionShooter`, `NavMeshAgent`
- 적 프리팹
  - `Enemy`, `EnemyHealth`, `EnemyShooter`, 적 총알, 적 전리품

Inspector 연결의 정확한 런타임 정상 여부는 Unity Editor와 Play Mode를 실행하지 않아 **확인 불가**다.
