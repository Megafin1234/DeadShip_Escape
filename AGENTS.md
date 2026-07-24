# Deadship: Orpheus 작업 규칙

이 문서는 저장소 전체에 적용되는 기본 작업 규칙이다. 하위 디렉터리에 더 구체적인 `AGENTS.md`가 존재할 경우 해당 범위에서는 하위 문서의 규칙을 함께 적용한다.

## 1. 프로젝트 개요

- Project: **Deadship: Orpheus**
- Engine: **Unity**
- Language: **C#**
- Unity version: `6000.4.0f1`
- Current phase: 기존 프로토타입 시스템을 단계적으로 확장하는 단계

## 2. Current Development Direction

현재 프로젝트는 기존 프로토타입 시스템 위에 캐릭터, 스킬, 전투, 맵, 퀘스트 콘텐츠를 단계적으로 확장하는 단계다.

현재 작업 목표와 범위는 다음 문서 또는 사용자의 최신 프롬프트를 따른다.

- `Docs/Design/CURRENT_IMPLEMENTATION_SCOPE.md`
- 사용자의 현재 작업 요청

## 3. Sources of Truth

### 기능 의도와 요구사항

1. 사용자의 최신 작업 요청
2. `Docs/Design` 아래 승인된 기획 문서
3. `Docs/Design/CURRENT_IMPLEMENTATION_SCOPE.md`

### 현재 구현 상태

1. 실제 현재 코드와 에셋
2. `Docs/Engineering/CURRENT_IMPLEMENTATION.md`
3. `Docs/Engineering/CODEBASE_MAP.md`
4. `Docs/Engineering/IMPLEMENTATION_RISKS.md`

기획 문서와 현재 코드가 다를 경우, 이를 오류로 간주하지 말고 신규 구현 또는 변경 요구인지 구분해서 보고한다. 확인하지 않은 문서나 예상 구조를 실제 구현처럼 단정하지 않는다.

## Unity 에셋 및 Inspector 작업 원칙

Codex 또는 작업자는 코드 작업과 Unity Editor Inspector 작업을 구분한다.

### 허용될 수 있는 작업

다음 작업은 필요성이 명확하고 영향 범위가 작다면 수행할 수 있다.

- 새 C# 스크립트 생성
- 기존 C# 스크립트 수정
- 단순 컴포넌트 추가
- 단순 serialized field 수치 조정
- 테스트용 기본값 입력
- Enemy, Bullet 등 전투 프리팹에 단순 컴포넌트 추가
- ScriptableObject의 단순 수치 입력

단, `.unity`, `.prefab`, `.asset` 파일을 수정한 경우 반드시 어떤 오브젝트/에셋을 왜 수정했는지 보고한다.

### 직접 수행하지 않는 작업

다음 작업은 사용자의 명시적 승인 없이 직접 수행하지 않는다.

- UI Canvas 계층 구조 변경
- RectTransform 배치 수정
- Button OnClick 연결
- EventSystem 수정
- InputSystem UI Input Module 수정
- Canvas Scaler 수정
- ScrollView 구조 수정
- 기존 UI 프리팹 연결 변경
- 복잡한 프리팹 계층 구조 변경
- ProjectSettings 수정
- Packages 수정
- `.meta` 파일 수정

UI 작업이 필요한 경우, UI 로직용 C# 코드는 작성할 수 있다.  
다만 실제 배치와 Inspector 연결은 사용자가 Unity Editor에서 수동으로 할 수 있도록 체크리스트로 제공한다.

체크리스트에는 다음을 포함한다.

- 대상 Canvas 또는 UI GameObject
- 추가할 Component
- 연결할 serialized field 이름
- 연결 대상 오브젝트
- Button OnClick에 연결할 대상 메서드
- 권장 기본값
- 수동 테스트 방법

### 참조 연결 원칙

인스펙터 연결을 피하기 위해 전역 검색으로 억지 우회하지 않는다.

- 같은 GameObject의 필수 컴포넌트는 `GetComponent` 사용을 우선한다.
- 부모/자식 범위의 명확한 참조는 `GetComponentInParent`, `GetComponentInChildren` 사용을 우선한다.
- 씬 전역 참조가 필요한 경우 serialized field, 명시적 초기화 메서드, 기존 매니저/서비스 구조를 우선 검토한다.
- `FindObjectOfType`, `GameObject.Find`, `Resources.Load`를 사용한 전역 자동 연결은 원칙적으로 금지한다.
- 전역 검색 API가 불가피한 경우 사용 이유, 대안, 호출 위치를 먼저 보고하고 승인 후 최소 범위로 사용한다.
- 전역 검색 API는 `Update`, `FixedUpdate`, 반복 루프 안에서 호출하지 않는다.

## 4. 기본 작업 원칙

- 기존 시스템의 동작을 최대한 유지한다.
- 승인 없이 대규모 리팩터링하지 않는다.
- 기존 패턴으로 구현 가능한 경우 새로운 아키텍처를 추가하지 않는다.
- 수정 전에 영향받는 파일과 구현 계획을 먼저 제시한다.
- 한 작업에서는 하나의 기능 단위만 수정한다.
- 확인하지 못한 구조를 추측하여 구현하지 않는다.
- 요청 범위를 벗어난 정리, 이름 변경, 폴더 이동, 포맷 일괄 변경을 함께 수행하지 않는다.
- 기존의 사용자 변경 사항과 작업 중인 파일을 보존한다.
- 런타임 결과를 확인하지 않았다면 완료 보고에 반드시 `확인 불가`로 표시한다.

## 5. 수정 금지 및 승인 필요 범위



명시적인 요청 없이 다음 작업을 수행하지 않는다.

- `.unity` 파일 수정
- `.prefab` 파일 수정
- ScriptableObject `.asset` 파일 수정
- `ProjectSettings` 변경
- `Packages/manifest.json` 또는 패키지 잠금 파일 변경
- 패키지 추가, 제거 또는 버전 변경
- 대규모 클래스·폴더·네임스페이스 재구성
- 기존 public API 또는 serialized data 구조의 호환성을 깨는 변경

다음 항목은 항상 금지한다.

- `.meta` 파일 삭제 또는 임의 재생성
- GUID를 바꾸기 위한 파일 재생성
- 사용 여부를 확인하지 않은 에셋·스크립트 삭제
- 사용자 승인 없이 저장소 전체를 대상으로 한 기계적 재작성

## 6. Unity 안전 규칙

- 기존 serialized field 이름을 임의로 변경하지 않는다.
- MonoBehaviour 클래스명과 파일명을 임의로 변경하지 않는다.
- ScriptableObject 구조를 변경하기 전에 기존 `.asset`, 씬, 프리팹에 미치는 영향을 GUID와 사용처 기준으로 조사한다.
- `SerializeField`의 타입 변경, 필드 삭제, 배열 구조 변경은 직렬화 마이그레이션 작업으로 취급한다.
- 씬 또는 Inspector 연결이 필요한 경우 코드를 억지로 자동 연결하지 않는다.
- `FindAnyObjectByType`, `FindWithTag`, `Resources.Load` 또는 런타임 자동 생성은 Inspector 연결을 피하기 위한 임시 수단으로 추가하지 않는다.
- Inspector 작업이 필요한 경우 대상 GameObject, Component, field, 연결할 에셋 또는 오브젝트를 완료 보고에 단계별로 설명한다.
- 현재 씬에 배치된 플레이어·동료 바디와 `PlayerSquadBridge` 바인딩 구조를 확인하지 않고 프리팹 생성 방식으로 교체하지 않는다.
- `AreaTransitionController`의 현재 Base/Raid 동일 씬 전환 구조를 확인하지 않고 `SceneManager` 기반 구조를 추가하지 않는다.
- Input System을 수정할 때 구 `UnityEngine.Input` 사용처와 `InputSystemUIInputModule` 연결을 모두 조사한다.
- Unity Editor, 컴파일 또는 Play Mode를 실제로 실행하지 않았다면 성공했다고 보고하지 않는다.

## 7. 작업 전 조사 절차

작업을 시작하기 전에 다음을 수행한다.

1. `git status --short`로 기존 변경 사항을 확인한다.
2. 관련 클래스, 메서드, serialized field, ScriptableObject 정의를 검색한다.
3. 관련 씬·프리팹·에셋을 수정해야 하는 요청이라면 GUID와 Inspector 참조를 읽기 전용으로 확인한다.
4. 호출자와 피호출자, 데이터 생성 위치, 상태 소유자를 확인한다.
5. 영향받는 파일 목록과 구현 계획을 사용자에게 먼저 제시한다.
6. 확인되지 않은 런타임 동작은 계획 단계에서 `확인 불가`로 분리한다.

우선 확인할 주요 진입점은 다음과 같다.

- 전체 조립: `Assets/Scripts/bridge/PlayerSquadBridge.cs`
- 플레이어 전투: `Assets/Scripts/player_companion/PlayerController.cs`, `PlayerShooter.cs`, `PlayerHealth.cs`
- 동료 전투: `Assets/Scripts/player_companion/CompanionAIController.cs`, `CompanionShooter.cs`
- 적 전투: `Assets/Scripts/Enemy.cs`, `EnemyShooter.cs`, `EnemyHealth.cs`
- 레이드: `Assets/Scripts/Raid/RaidSessionController.cs`, `AreaTranstionController.cs`
- 아이템: `Assets/Scripts/itemSystem`, `Assets/Scripts/UI/RaidOverlayUIController.cs`
- 퀘스트: `Assets/Scripts/Quest/QuestManager.cs`
- 실제 게임 씬: `Assets/Scenes/Practice_TopDown.unity`

## 8. 구현 계획 규칙

구현 전 계획에는 최소한 다음을 포함한다.

- 변경 목적과 완료 조건
- 수정 예정 파일
- 유지해야 할 기존 동작
- 사용하려는 기존 클래스·메서드·데이터 구조
- Inspector 또는 씬 연결 필요 여부
- 저장 데이터 및 기존 ScriptableObject 에셋 영향
- 실행 검증 계획과 실행하지 못하는 항목

현재 작업 범위는 `Docs/Design/CURRENT_IMPLEMENTATION_SCOPE.md`와 사용자의 최신 요청을 기준으로 정한다. 범위 안의 작업도 한 번에 전체 구조를 교체하지 않고, 독립적으로 검증 가능한 기능 단위로 나눈다. 기능 범위를 넘는 리팩터링, 데이터 구조 변경, 씬 전환 구조 변경은 별도 승인과 계획이 필요하다.

## 9. 검증 규칙

- 변경 파일과 직접 관련된 정적 검증부터 수행한다.
- Unity Editor 실행이 허용된 경우 컴파일 오류, Console, Play Mode 재현 절차를 구분해 기록한다.
- 씬 전환, 레이드 시작·탈출·전멸, 인벤토리 이동, 아이템 소비, 퀘스트 보상은 서로 다른 회귀 항목으로 본다.
- 실행하지 않은 테스트를 통과했다고 표현하지 않는다.
- 런타임 코드 변경 후 Editor를 실행하지 않았다면 `정적 검토 완료 / Unity 컴파일 및 Play Mode 확인 불가`라고 보고한다.
- 문서만 변경한 작업은 런타임 검증 대상이 아님을 명시하고 변경 범위를 확인한다.

## 10. 완료 보고 양식

완료 보고는 다음 형식을 사용한다.

```text
작업 결과
- 구현하거나 수정한 기능:
- 유지한 기존 동작:

변경 파일
- path/to/file

검증
- 수행한 정적 검증:
- Unity 컴파일:
- Play Mode:
- 확인 불가 항목:

Unity Editor 수동 작업
1. 대상 Scene/GameObject/Component:
2. 연결할 field와 대상:
3. 확인할 동작:

남은 위험 또는 후속 작업
- 없음 / 구체적인 항목
```

Unity Editor 수동 작업이 없다면 해당 항목에 `없음`이라고 명시한다.
