# Deadship: Orpheus 구현 위험

## 문서 기준

- 근거: 현재 코드, Unity YAML, ScriptableObject 에셋과 참조 관계
- Unity Editor 실행: 수행하지 않음
- 컴파일 및 Play Mode: **확인 불가**

이 문서는 정적으로 확인된 결합과 잠재 위험을 기록한다. 코드 구조상 가능한 현상과 실제로 재현된 현상을 구분한다.

## 1. 위험 요약

| 위험 | 수준 | 정적으로 확인된 근거 | 실제 런타임 결과 |
| --- | --- | --- | --- |
| `PlayerSquadBridge` 책임 집중 | 높음 | 스쿼드, 스탯, 아이템, 버프, 퀘스트 제출, 레이드 손실, UI 게이트 담당 | 확인 불가 |
| 실제 게임 씬이 Build Settings에서 제외 | 높음 | Build Settings에는 `SampleScene`만 활성 | 빌드 실행 결과 확인 불가 |
| 아이템 저장소 고아 인스턴스 | 높음 | 슬롯 제거와 repository 제거가 여러 경로에서 불일치 | 메모리·저장 영향 확인 불가 |
| 보상·제출의 비원자적 처리 | 높음 | 일부 차감/지급 후 실패·롤백 없음 | 실제 재현 확인 불가 |
| 씬 serialized reference 집중 | 높음 | `Practice_TopDown.unity`가 대부분의 시스템을 직접 연결 | Editor Missing 여부 확인 불가 |
| 동료 `NavMeshAgent`/`CharacterController` 상태 충돌 | 높음 | 전환 코드가 동료 CharacterController를 항상 다시 활성화 | 실제 이동 충돌 확인 불가 |
| 입력 체계 혼재 | 중간 | 게임은 구 Input, UI는 Input System 기본 Actions | 장치별 입력 결과 확인 불가 |
| 캐릭터·맵 구조의 3인/Base-Raid 고정 | 중간 | 배열·슬롯·serialized field가 고정 구조 | 확장 후 회귀 확인 불가 |
| 싱글턴 수명 관리 | 중간 | `Instance` 설정, `DontDestroyOnLoad`와 OnDestroy 정리 없음 | 씬 재로드 증상 확인 불가 |
| 능력치 데이터와 실제 소비 불일치 | 중간 | 사거리·퍼짐·ammoCount·무게가 완전 연결되지 않음 | 체감 결과 확인 불가 |

## 2. 수정 시 회귀 가능성이 높은 부분

### 2.1 `PlayerSquadBridge`

- 파일: `Assets/Scripts/bridge/PlayerSquadBridge.cs`
- 위험 메서드:
  - `Awake()`
  - `BuildSquad()`
  - `BuildServices()`
  - `RecalculateAndApply()`
  - `CanPlayerAct()`
  - `ConsumeOneItem()`
  - `ApplyRaidWipeLoss()`
  - `UnlockInventorySlots()`
  - `TryAddRewardItemToStash()`

한 클래스가 다음 시스템의 상태와 진입점을 함께 소유한다.

- 스쿼드 생성
- 캐릭터 바인딩
- 합산 스탯 반영
- 공유 체력
- 아이템 저장소와 컨테이너
- 버프
- 퀵 슬롯
- 레이드 손실
- 슬롯 해금
- 퀘스트 제출과 보상
- UI 모달 차단

Shield/Break 또는 Q/E 스킬을 추가할 때 모든 처리를 이 클래스에 직접 추가하면 결합이 더 커진다. 다만 승인 없는 대규모 분해 리팩터링도 회귀 범위가 크므로, 현재 메서드 계약을 유지하며 한 기능 단위만 추가해야 한다.

### 2.2 `SquadStatCalculator`

- 파일: `Assets/Scripts/character/SquadStatCalculator.cs`
- 중심 메서드: `Recalculate()`, `ApplyActiveBuffs()`

캐릭터 기본 스탯, 패시브, 장비 modifier, 무기 스탯, 버프를 합산한다. Shield/Break가 합산 능력치인지 전투 중 변하는 상태인지 구분하지 않으면 재계산 때 현재 Shield 또는 Break 상태가 덮어써질 수 있다.

권장 경계:

- 최대 Shield 같은 파생 수치: `DerivedSquadStats` 후보
- 현재 Shield, Break 게이지, 쿨다운: 런타임 전투 상태 후보
- 피해 적용 순서: `PlayerHealth`/`SharedHealthService`와 명확히 연결

실제 설계는 승인된 기획 문서와 현재 피해 호출자를 모두 확인한 뒤 결정한다.

### 2.3 레이드 흐름

- `Assets/Scripts/Raid/RaidSessionController.cs`
- `Assets/Scripts/Raid/AreaTranstionController.cs`
- `Assets/Scripts/Raid/RaidWorldResetController.cs`

시작, 리셋, 전환, 추출, 전멸, 복귀 후 정리의 호출 순서가 직접 연결되어 있다. 한 단계에서 상태를 먼저 변경하거나 결과 UI를 일찍 표시하면 다음 회귀가 가능하다.

- 추출 퀘스트 중복 또는 누락
- 전멸 손실 미적용
- 드롭·적 미리 제거
- 플레이어·동료 위치 불일치
- 결과 스냅샷 시점 오류

실제 발생 여부는 Play Mode에서 확인해야 하므로 현재는 **확인 불가**다.

### 2.4 아이템 이동과 UI

- `Assets/Scripts/itemSystem/Service/ItemMoveService.cs`
- `Assets/Scripts/itemSystem/Service/AutoMoveServices.cs`
- `Assets/Scripts/itemSystem/Service/ItemInstanceRepository.cs`
- `Assets/Scripts/UI/RaidOverlayUIController.cs`

아이템은 `ItemInstanceRepository`에 저장되고 슬롯에는 ID만 들어간다. 이동·분할·소비·드롭·줍기에서 다음 불변조건을 유지해야 한다.

1. 사용 중인 모든 슬롯 ID는 repository에 존재한다.
2. repository 인스턴스는 의도된 슬롯·퀵 슬롯·임시 작업 중 하나에서 추적된다.
3. 스택 합치기 후 원본 인스턴스 수명을 정리한다.
4. 실패한 작업은 슬롯과 repository 양쪽을 원상 복구한다.

## 3. 직렬화 참조 위험

### 3.1 필드명과 타입 변경

현재 `Practice_TopDown.unity`, 프리팹, ScriptableObject 에셋은 C# serialized field 이름을 기준으로 데이터를 보유한다. 다음 변경은 데이터 유실 또는 Missing 참조를 만들 수 있다.

- `[SerializeField]` 이름 변경
- 필드 타입 변경
- `List<T>` 요소 타입 변경
- MonoBehaviour 클래스명 변경
- MonoBehaviour 파일명 변경
- ScriptableObject 클래스 계층 변경

명시적 마이그레이션 없이 변경하지 않는다. 필요한 경우 기존 에셋 YAML과 GUID 사용처를 먼저 조사한다.

### 3.2 ScriptableObject 구조

중심 정의:

- `CharacterDefinition`
- `PositionRuleDefinition`
- `ItemDefinitionBase` 및 파생 클래스
- `QuestData`
- `NpcQuestProfile`

현재 데이터 자산은 `Assets/Data`에 존재한다. 새 필드를 추가할 때 기본값이 기존 에셋에 미치는 영향과 null 허용 여부를 확인해야 한다.

특히 `CharacterDefinition.characterPrefab`은 현재 비어 있고 사용되지 않는다. 이 필드를 갑자기 필수로 만들면 기존 세 캐릭터 에셋과 씬 바디 구조가 모두 영향을 받는다.

### 3.3 파일·클래스명 오타도 현재 계약

`AreaTransitionController`의 파일은 `Assets/Scripts/Raid/AreaTranstionController.cs`다. 철자 정리는 단순 변경처럼 보여도 Unity script asset GUID, 히스토리, 외부 도구 경로에 영향을 줄 수 있으므로 별도 승인 없이 변경하지 않는다.

## 4. 씬 및 프리팹 의존성

### 4.1 단일 주 씬 집중

`Assets/Scenes/Practice_TopDown.unity`에 다음이 함께 존재한다.

- BaseArea
- RaidArea
- 플레이어와 동료 바디
- 레이드 관리자
- 퀘스트 관리자
- 인벤토리·편성·NPC·결과 UI
- 적 스폰 지점
- 루트 상자
- EventSystem

씬 YAML의 직접 수정은 작은 충돌도 광범위한 Missing 참조로 이어질 수 있다. 명시적인 씬 수정 요청 없이 변경하지 않는다.

### 4.2 Build Settings 불일치

실제 게임 구현은 `Practice_TopDown.unity`에 있지만 `ProjectSettings/EditorBuildSettings.asset`에는 `SampleScene.unity`만 활성화되어 있다. 코드 기능 검증과 빌드 진입 검증을 혼동하면 안 된다.

### 4.3 프리팹과 씬 인스턴스 혼재

다음 프리팹이 존재한다.

- `Enemy.prefab`
- `EnemyLoot.prefab`
- `DroppedItem.prefab`
- `DroppedItemSpawner.prefab`
- `ItemSlotView.prefab`
- `ConatinerPanelView.prefab`
- `CharacterMiniPanelView.prefab`
- `QuestEntryPrefab.prefab`

일부 UI나 spawner는 씬에 직접 구성된 인스턴스와 별도 프리팹이 함께 존재한다. 프리팹을 수정하면 실제 씬 객체가 프리팹 인스턴스인지, 독립 복사본인지 먼저 확인해야 한다.

### 4.4 오래된 씬 컴포넌트

`Practice_TopDown.unity`의 `LootsSpawnPoint_01`에는 다음 상태가 확인된다.

- 스크립트 GUID는 현재 `RaidLootResetController`
- `m_EditorClassIdentifier`는 `RaidLootSpawnPoint`
- `lootRoot`는 null

실제 월드 리셋은 별도의 정상 `RaidLootResetController`를 참조한다. 오래된 컴포넌트로 보이지만 Unity Inspector에서 상태를 직접 확인하지 않았으므로 원인과 안전한 삭제 여부는 **확인 불가**다.

## 5. 싱글턴 및 초기화 순서 위험

### 5.1 `PlayerSquadBridge.Instance`

`PlayerSquadBridge.Awake()`는 기존 `Instance`가 있으면 새 GameObject를 파괴한다. 다음은 확인되지 않는다.

- `DontDestroyOnLoad` 사용
- `OnDestroy()`에서 `Instance` 해제
- 씬 재로드 후 정적 참조 정리

현재 코드에는 별도 씬 로딩이 없지만 향후 맵 씬 분리 시 오래된 `Instance` 또는 새 브리지 파괴 문제가 발생할 수 있다. 실제 재현은 **확인 불가**다.

### 5.2 `SessionStateController.Instance`

`SessionStateController`도 유사하게 정적 `Instance`를 설정하지만 영속 수명과 해제 정책이 없다. `PlayerSquadBridge`와 같은 씬 수명 정책을 사용한다고 추측해서는 안 된다.

### 5.3 Unity 생명주기 의존

`PlayerSquadBridge.Awake()`는 런타임 모델과 서비스를 만든다. 다른 컴포넌트가 자신의 `Awake()`에서 `PlayerSquadBridge.Instance` 또는 `Squad`를 요구하면 Script Execution Order에 따라 문제가 생길 수 있다.

현재 연결에서 실제 NullReference가 발생하는지는 Editor Console을 확인하지 않아 **확인 불가**다. 새 컴포넌트는 불필요하게 `Awake()`에서 브리지의 완성 상태를 요구하지 말고 기존 초기화 패턴을 조사해야 한다.

## 6. 현재 코드에서 확인되는 잠재 오류

### 6.1 repository에 남는 아이템

정적으로 확인된 경로:

- `PlayerSquadBridge.ConsumeOneItem()`
  - 스택 0에서 슬롯은 비우지만 `ItemInstanceRepository.Remove()`를 호출하지 않는다.
- `RaidOverlayUIController.HandleDropAction()`
  - 바닥 아이템 생성 후 원본 슬롯만 비운다.
- `WorldDroppedItemInteractable.Interact()`
  - 줍기 전에 repository에 추가하며 실패 시 제거하지 않는다.
- `LootInteractable.ResetContainerContents()`
  - 기존 슬롯 ID만 비우고 기존 repository 인스턴스를 제거하지 않는다.

이로 인해 고아 인스턴스가 누적될 가능성이 있다. 장기 플레이에서의 실제 영향은 **확인 불가**다.

### 6.2 보상 지급 실패 무시

`QuestManager.TryClaimReward()`는 `PlayerSquadBridge.TryAddRewardItemToStash()`의 반환값을 확인하지 않고 `rewardClaimed=true`로 설정한다.

`TryAddRewardItemToStash()`도 여러 스택 중 일부를 추가한 뒤 공간 부족으로 실패할 수 있다. 따라서 창고 공간 부족 시 부분 지급 또는 지급 누락 가능성이 있다. 실제 재현은 **확인 불가**다.

### 6.3 제출·해금 롤백 부재

- `QuestManager.TryTurnInQuest()`는 제출 조건을 순차 차감한다.
- `UpgradeUnlockUIController.TryUnlockInventory()`는 비용 차감 후 해금 실패 시 롤백하지 않는다.

현재 제출 퀘스트는 조건 하나이고 해금 전에 `CanUnlock`을 검사하므로 일반 경로에서는 발생 가능성이 제한되지만, 다중 조건이나 동시 상태 변경 확장 시 위험하다.

### 6.4 포지션 해금 한도 불일치

`PositionRuleDefinition.MaxUpgradeBonusSlots`는 실제 `CanUnlockInventorySlots()`와 `UnlockInventorySlots()`에서 사용되지 않는다. P2/P3 데이터는 최대 업그레이드 4칸이지만 현재 고정 슬롯 구조상 잠긴 12칸 전체를 해금할 수 있다.

### 6.5 적 사망 중복 처리

`EnemyHealth.TakeDamage()`와 `Die()`에는 사망 처리 완료 플래그가 없다. `Destroy(gameObject)` 전 같은 프레임에 추가 피해가 들어오면 다음이 중복될 가능성이 있다.

- KillEnemy 퀘스트 이벤트
- 적 전리품 생성

실제 물리 이벤트 순서에서 재현되는지는 **확인 불가**다.

### 6.6 적 탐지와 사격 분리

`EnemyShooter.TryShoot()`은 `Enemy.HasDetectedPlayer()`를 확인하지 않고 거리와 시야만 확인한다. `Enemy`의 탐지 상태와 별도로 사격할 수 있는 구조다. 또한 `EnemyShooter.fireRate`는 실제 발사 타이밍 계산에 사용되지 않고 버스트 간격과 쿨다운이 사용된다.

### 6.7 동료 시야 마스크

`CompanionAIController.HasLineOfSightToTarget()`은 `lineOfSightMask`에 맞은 모든 collider를 장애물로 처리한다. 씬 값 `115`에는 기본 레이어가 포함되며 적 프리팹 root도 기본 레이어다. 타깃 collider가 시야 차단으로 판정될 가능성이 있다. 실제 사격 차단 여부는 **확인 불가**다.

### 6.8 동료 이동 컴포넌트

씬 시작 상태:

- 동료 `CharacterController`: 비활성
- 동료 `NavMeshAgent`: 활성

`AreaTransitionController.TeleportPlayer()`와 일부 복구 경로는 동료 `CharacterController`를 다시 활성화한다. 전환 이후 두 이동 컴포넌트가 동시에 활성화될 가능성이 있다. 실제 충돌 현상은 **확인 불가**다.

### 6.9 플레이어 사격 게이트

`PlayerShooter.Shoot()`는 `PlayerSquadBridge.CanPlayerShoot()`가 아니라 `CanPlayerMove()`를 검사한다. 현재 두 메서드는 모두 `CanPlayerAct()`를 반환하므로 결과가 같지만, 향후 이동과 사격 제한을 분리하면 잘못된 게이트가 된다.

## 7. Shield/Break와 Q/E 스킬 추가 시 주의점

### 7.1 피해 진입점 조사

Shield/Break는 최소한 다음 피해 경로를 모두 확인해야 한다.

- 플레이어 총알 → `Bullet` → `EnemyHealth.TakeDamage()`
- 적 총알 → 플레이어 피해 컴포넌트 → `PlayerHealth.TakeDamage()`
- 향후 스킬 직접 피해
- 공유 체력 → `SharedHealthService`

플레이어와 적의 Shield/Break 규칙이 같은지 다르면 동일 클래스에 억지로 합치지 않는다.

### 7.2 현재 상태와 파생 스탯 분리

- 최대 Shield, Break 저항 같은 장비·캐릭터 합산값은 `SquadStatCalculator`와 연결될 수 있다.
- 현재 Shield, 현재 Break 게이지, 쿨다운은 프레임 간 유지되는 런타임 상태다.
- `RecalculateAndApply()` 호출 때 현재 상태가 회복되거나 초기화되지 않도록 해야 한다.
- 레이드 시작, 전멸, 기지 복귀, 캐릭터 편성 변경 시 초기화 정책을 명확히 정해야 한다.

### 7.3 E 키 충돌

현재 E는 `PlayerAmmo.Update()`의 재장전에 사용된다. E 스킬을 추가하기 전에 다음을 결정해야 한다.

- 재장전 키 변경 여부
- 짧게 누르기/길게 누르기 같은 입력 분기 여부
- 사격, 재장전, 스킬의 우선순위
- UI 패널이 열린 상태의 입력 차단

기존 커스텀 Input Actions가 실제 게임 코드에 연결되어 있다고 가정하면 안 된다.

### 7.4 기존 행동 게이트 사용

Q/E 스킬은 최소한 `PlayerSquadBridge.CanPlayerAct()`와 모달 차단을 존중해야 한다. 전멸, 결과 UI, NPC·업그레이드·편성 패널이 열린 상태에서 스킬이 실행되지 않아야 한다.

스킬마다 `FindAnyObjectByType<PlayerSquadBridge>()` 같은 자동 검색을 추가하기보다 현재 플레이어 컴포넌트의 브리지 주입 패턴을 조사한다.

### 7.5 스킬 데이터 구조

현재 `SkillDefinition`은 존재하지 않는다. 새 ScriptableObject를 추가하려면 다음을 별도 결정해야 한다.

- 캐릭터별 Q/E 슬롯 소유 위치
- 효과 정의와 실행 코드의 경계
- 쿨다운 데이터
- 아이콘 및 UI
- 타기팅 방식
- 저장 대상
- 기존 세 CharacterDefinition 에셋의 기본값

기존 소비 효과 패턴으로 충분한 단일 버프 스킬이라면 `ItemUseService` 계열의 효과 적용 방식을 참고할 수 있다. 소비 아이템과 캐릭터 스킬의 수명·입력·쿨다운이 다르므로 같은 서비스에 무조건 합치지는 않는다.

## 8. 새 캐릭터 추가 시 주의점

- 현재 포지션 수는 3으로 고정되어 있다.
- 장비 슬롯은 포지션당 4개로 `PlayerSquadBridge.InitializeEquipmentSlots()`에 고정되어 있다.
- 인벤토리는 포지션당 24개로 고정되어 있다.
- `CharacterDefinition.CharacterPrefab`은 현재 사용되지 않는다.
- 씬 바디는 플레이어와 동료 두 개만 직접 연결된다.
- 3번 포지션은 스탯에는 참여하지만 전투 바디가 확인되지 않는다.
- 편성 UI 로스터의 serialized field도 현재 고정 배열이다.

기존 세 자리 중 캐릭터 정의를 교체하는 작업과 네 번째 전투 캐릭터를 추가하는 작업을 같은 범위로 취급하지 않는다.

## 9. 새 맵 추가 시 주의점

- 현재 `SessionAreaType`은 Base/Raid 두 상태다.
- `AreaTransitionController`는 Base/Raid 두 스폰 지점을 직접 참조한다.
- 두 지역은 같은 `Practice_TopDown` 씬에 존재한다.
- `RaidWorldResetController`는 특정 dropped root, loot reset controller, 적 스폰 포인트를 직접 참조한다.
- 별도 씬 저장·로드·상태 전달은 구현되어 있지 않다.

새 레이드 영역을 같은 씬에 배치하는 작업과 새로운 Unity 씬을 로딩하는 작업은 별도 기능이다. 후자는 저장 수명, 싱글턴, UI, 플레이어 바디, NavMesh 수명까지 함께 설계해야 한다.

## 10. 변경 전 필수 확인 목록

- [ ] `git status --short` 확인
- [ ] 변경할 클래스의 모든 호출자 검색
- [ ] serialized field 사용처와 씬·프리팹 GUID 확인
- [ ] 기존 ScriptableObject 에셋 기본값 영향 확인
- [ ] `PlayerSquadBridge.RecalculateAndApply()`와 상태 초기화 관계 확인
- [ ] UI 모달 상태와 입력 게이트 확인
- [ ] 레이드 시작·추출·전멸·복귀 영향 확인
- [ ] 아이템 repository와 슬롯 불변조건 확인
- [ ] Editor 수동 연결 항목 식별
- [ ] 실행하지 못한 검증을 `확인 불가`로 분리
