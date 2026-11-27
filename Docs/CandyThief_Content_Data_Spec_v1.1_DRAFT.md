# Candy Thief 콘텐츠 확장 데이터 명세서 v1.1 — 검토용 초안

> 상태: **미승인**. 구현 지시가 아니다. 기존 CSV, 코드, 씬, 프리팹, 저장 파일을 변경하지 않는다.
> 이전 초안 `Docs/CandyThief_Content_Data_Spec_v1_DRAFT.md`(v1.0)는 덮어쓰지 않는다. v1.0의 NPC, 로어, 리액션, 의뢰 보상, 아이템, 전리품 풀, 아티팩트, 세이브 호환 규칙은 그대로 둔다. 이 문서가 바꾸는 범위는 특수 이벤트 발생·표시·예약·효과, 그 예약에 필요한 의뢰 수락 상한·출정 보류, 그리고 10장의 소문 규칙이다.

## 0. v1.0 대비 변경

폐기한다.

- 특수 이벤트를 행동 카드로 보여 주던 규칙. v1.0의 P19(2장 대체, 세 번째 카드, 단독 노출)도 폐기한다.
- `ShopUniqueEventTable`의 발생용 `Weight`. 단계 필터 `PhaseID`, `AppearWeight`는 추가하지 않는다.

확정한다.

- 특수 이벤트는 `LOOT` 행동이 처리된 뒤 뜨는 별도 팝업이다. 선택지는 2개이고 추가 턴은 쓰지 않는다.
- 기존 행동 카드 2장(`ActionHandDrawer.HandSize`)은 유지한다.
- 수색 횟수는 `phaseBefore == LOOT`인 일반 행동만 올린다. 성공과 실패를 모두 포함한다.
- 의뢰 이벤트는 출정 시작 때 서로 다른 수색 횟수로 한 번 예약하고, 그 횟수에 도달하면 반드시 발생한다.
- 같은 행동에서는 의뢰 이벤트가 일반 특수 이벤트보다 우선하고, 특수 이벤트가 뜨면 그 행동의 공통 이벤트(`EventResolver.TryDraw`)는 호출하지 않는다.
- 목표 아이템을 임시 가방에 넣은 뒤 작전 성공 또는 빈손 탈출로 정산될 때만 의뢰와 1회 기록을 저장한다.
- P22. 한 수색에서 일반 특수 이벤트는 최대 1개다. 확률을 통과한 것 중 `Priority`가 가장 높은 하나를 고르고, 같으면 균등 추첨한다.
- P23. 의뢰 등장 횟수는 탈출 행동의 최소 `TurnCost`를 남긴 뒤의 이론상 수색 횟수 안에서만 고른다. 탈출 성공은 보장하지 않는다.
- P24. 수락 중인 의뢰는 최대 3개다. 이번 가게의 의뢰 이벤트를 모두 서로 다른 횟수에 넣을 수 없으면 출정을 시작하지 않고, 플레이어가 수락 의뢰 하나를 포기한 뒤 다시 검사한다.
- 소문은 10장. 가게당 최대 2개, 개수 가중치 30/50/20, 전 가게 동시 갱신, 무료 리롤은 소문을 유지한다. 의뢰 예약 횟수는 소문이 바꾸지 않는다.

## 1. 유지하는 콘텐츠 규칙

v1.0 1장 1~4, 6~11과 2장의 P20, P21, 전리품 상한의 의미, 보호 효과의 수량, 결과 화면과 저장의 선후는 그대로다. 아래만 이벤트 문장을 바꾼 확정 규칙이다.

1. 작전 성공과 빈손 탈출에서 전리품을 지급할 수 있다. 발각, 턴 소진, 포기는 기본 미지급이다. 전리품 보호 아티팩트는 v1.0과 같이 예외로 남아 있다.
2. 한 출정의 전리품은 최대 3개다.
3. 전리품 경로에는 행동 성공, 특수 이벤트 선택지의 `GRANT_ITEM`, 수락한 의뢰 목표가 포함된다. 종료 시 결과만 보고 무작위 지급하지 않는다.
4. 특수 이벤트는 행동 카드가 아니다.
5. 1회성 이벤트와 1회성 아이템의 영구 기록은 정산 성공 시에만 쓴다. 팝업을 보기만 하거나, 아이템이 임시 가방에만 있거나, 탈출에 실패하면 기록하지 않는다.
6. 의뢰는 로비에서 수락한다. 수락 중이며 아직 완료되지 않은 의뢰는 최대 3개다. 목표 아이템을 얻고 무사히 탈출하면 완료된다. 선행 의뢰는 없다. 의뢰인은 자기 가게를 목표로 하지 않는다.
7. 재도전은 새 `RunState`다. 등장 횟수는 다시 추첨한다. 이전 예약은 프로필에 남지 않는다.

## 2. 특수 이벤트 표시와 호출 순서

근거 코드는 `V02RunHud.ResolveChoice`, `RunState.TryApplyResolved`, `EventResolver.TryDraw`, `V02RunHud.OnResultContinued`다.

행동 적용이 끝난 뒤의 순서는 다음이다.

1. `ActionResolver.TryResolve`가 성공이든 실패든 행동을 반영한다. 턴이 0 이하이거나 경보가 상한이면 이 자리에서 런이 끝난다.
2. 런이 끝났으면 특수 이벤트와 공통 이벤트를 모두 하지 않는다. `TryDraw`도 이미 `Ended`로 거절한다.
3. 행동 전 단계가 `LOOT`이면 수색 횟수를 1 올린다. `MOVE`, `INFILTRATE`, `ESCAPE`는 올리지 않는다.
4. 이번 횟수에 예약된 의뢰 이벤트가 있으면 그것만 고른다. 없으면 일반 `SEARCH` 트리거를 확률로 판정하고, 통과한 것 중 3장의 규칙으로 최대 1개를 고른다.
5. 특수 이벤트가 있으면 `EventResolver.TryDraw`를 호출하지 않는다. 없으면 기존 `TryDraw`만 호출한다.
6. 행동 결과 팝업(`V02ResultPresentation`)을 연다.
7. 계속을 누른 뒤, 런이 살아 있고 특수 이벤트가 있으면 선택지 2개 팝업을 연다. 그 전에 손패를 다시 그리지 않고, 턴 부족 알림(`lowTurnNoticePending`)도 특수 팝업 뒤로 미룬다.
8. 선택 효과를 적용한다. 턴은 빼지 않는다. 경보 변화 뒤에 종료 판정을 한다. 런이 끝나면 기존 작전 결과 팝업으로 간다. 살아 있으면 행동 카드 2장으로 돌아간다.

특수 이벤트 대기는 `RunState.PendingEventID`에 넣지 않는다. 그 값은 `EventTable` 선택지와 탈출 준비 잠금에 쓰인다. 팝업이 입력을 막는다.

탈출 준비(`V02RunHud.CommitEscapePrep`, `RunState.TryPrepareEscape`)와 공통·특수 이벤트 선택지는 수색 횟수에 넣지 않는다. `ACT_013`은 `SpawnWeight=0`이라 손패에 없고, 수색 행동으로 세지 않는다.

수색은 `PhaseTable`의 `LOOT`이다. 잠입(`INFILTRATE`)은 수색 횟수에 넣지 않는다.

## 3. 일반 특수 이벤트

`TriggerType=SEARCH`이다.

- 해당 가게에서 `LOOT` 행동이 한 번 처리될 때마다 `TriggerChance`(0~100)로 한 번 판정한다.
- `MinSearchCount`, `MaxSearchCount`는 사용하지 않고 비워 둔다.
- 같은 행동에서는 최대 1개다. 의뢰 예약이 있으면 이 판정을 하지 않는다.
- `RepeatPolicy=REPEAT`는 이후 수색에서 다시 확률을 본다. `ONCE`는 이번 출정에서 이미 떠올랐거나, 프로필에 완료 기록이 있으면 후보에서 뺀다.
- 완료 기록은 정산 성공 시에만 쓴다.
- 같은 수색에서 확률을 통과한 이벤트가 둘 이상이면 `Priority`가 가장 높은 하나만을 띄운다. `Priority`가 같으면 그 묶음에서 균등하게 하나 고른다. 한 수색의 특수 이벤트는 의뢰 이벤트와 일반 이벤트를 합쳐 최대 1개다. 의뢰 예약이 있으면 이 추첨은 하지 않는다.

## 4. 의뢰 연계 특수 이벤트

`TriggerType=COMMISSION`이다. `TriggerChance`로 매 수색마다 굴리지 않는다. 로더는 이 칸을 발생 판정에 쓰지 않는다.

### 4.1 예약 시점

`RunState.TryStart`가 스냅샷을 만들고 `RemainingTurns = snapshot.StartTurn`을 넣은 직후, 그 런 객체에만 예약한다. 소문 테이블에는 턴 열이 없다. 나중에 아티팩트가 시작 턴을 바꾸면, 그 보정이 스냅샷에 반영된 다음 예약한다.

대상은 이번 `ShopID`와 같고, 수락 중이며, 활성 `COMMISSION` 트리거가 있는 의뢰다. 한 의뢰의 활성 트리거는 하나다.

예약 횟수는 플레이어에게 보이지 않는다. 한 출정에 같은 의뢰 이벤트는 한 번만 발생한다. 예약 횟수 전에 런이 끝나면 그 이벤트는 나오지 않을 수 있다. 실패와 경보로 인한 조기 종료는 예약 단계에서 막지 않는다.

### 4.2 이론상 수색 가능 횟수

임의 상수를 쓰지 않는다. 비용은 그때의 `ActionTable`에서 읽는다.

후보 행동은 `Enabled=1`, `SpawnWeight>0`, 해당 `PhaseID`다. `ACT_013`은 뺀다. `MOVE`, `INFILTRATE`, `LOOT`, `ESCAPE` 중 후보가 없거나 `TurnCost`가 0 미만인 후보가 있으면 계산 실패다. 나눗수나 횟수를 만들어 넣지 않고 4.4의 예약 실패로 보낸다.

행동 반영은 `TurnCost`를 뺀 뒤 `SuccessTurnDelta` 또는 `FailTurnDelta`를 더한다. 선택 가능 여부는 델타 전의 `TurnCost`로 본다. 현재 CSV의 두 델타는 모든 행이 0이라, 순수 소모는 `TurnCost`와 같다.

```
successNet = TurnCost - SuccessTurnDelta
failNet = TurnCost - FailTurnDelta
minEntry(phase) = 그 단계 후보의 successNet 최소값
minLootNet = 그 단계 후보의 min(successNet, failNet) 최소값
minEscapeSelect = ESCAPE 후보의 TurnCost 최소값
escapeReserve = minEscapeSelect가 1 이상이면 그 값, 0이면 1

turnsAtLootEntry = 시작 RemainingTurns - minEntry(MOVE) - minEntry(INFILTRATE)
feasibleMax = floor( (turnsAtLootEntry - escapeReserve) / minLootNet )
```

`minLootNet`이 0 이하이면 수색이 턴을 줄이지 않거나 되돌린다. 그때는 턴으로 상한을 만들지 않고, 데이터에 적힌 `MinSearchCount`~`MaxSearchCount`를 그대로 쓴다. `minLootNet`이 1 이상이고 `turnsAtLootEntry`가 `minLootNet + escapeReserve`보다 작으면 `feasibleMax = 0`이다.

이 식의 의미는 다음과 같다.

- 이동 1회와 잠입 1회가 첫 시도에 성공하고, 각 단계에서 성공 시 턴 소모가 가장 작은 행동을 썼다고 가정한다. 실패로 같은 단계에 머무는 경우는 빼지 않는다.
- 수색 한 번도 성공·실패 중 턴 소모가 더 작은 쪽으로, 그 최소값을 모든 횟수에 쓴다. 손패에 실제로 들어온 카드와 비용 평균은 쓰지 않는다.
- 그 수색이 반영된 뒤 런이 진행 중이어야 팝업이 뜬다. `RunState.TryApplyResolved`는 남은 턴이 0 이하이고 탈출 성공이 아니면 그 행동으로 런을 끝낸다.
- 탈출 준비(`TryPrepareEscape`)는 턴을 쓰지 않고 판정도 없다. `LOOT`의 `NextPhaseID`가 `ESCAPE`일 때 단계만 옮긴다. `ACT_013`의 비용 0은 탈출 비용으로 쓰지 않는다.
- 준비 뒤에 탈출 행동 하나가 선택 가능해야 한다. 선택 조건은 `TurnCost <= RemainingTurns`다. 그래서 수색 직후 남은 턴은 `minEscapeSelect` 이상이어야 한다. 탈출 성공은 남은 턴이 그 행동으로 0이 되어도 성립하고, 사탕이 0이어도 빈손 탈출로 정산된다. 사탕 조건은 이 식에 넣지 않는다.
- `minEscapeSelect`가 0이면 그 행동은 턴 없이도 선택 조건은 통과한다. 그러나 수색이 턴을 0으로 만들면 팝업 전에 런이 끝난다. 이 경우에만 종료 규칙 때문에 1턴을 남긴다. 현재 CSV에는 해당 행동이 없고 `minEscapeSelect`는 1이다.

이 값은 이론상 상한이다. 다음을 보장하지 않는다.

- 최소 비용 카드가 2장 손패에 들어온다.
- 탈출 행동의 성공 판정을 통과한다.
- 경보 상한이나 행동 실패로 런이 일찍 끝나지 않는다.
- 이벤트가 뜬 뒤 추가로 수색하지 않는다. 예약은 그 횟수에 도달했을 때 탈출 턴이 이론상 남아 있게 할 뿐이고, 이후 소비는 막지 않는다.

현재 CSV를 이 식에 넣으면 `MOVE`, `INFILTRATE`, `LOOT`, `ESCAPE`의 최소 `TurnCost`는 모두 1이고 델타는 0이다. `ShopTable.StartTurn`은 15, 18, 22뿐이다.

```
feasibleMax = StartTurn - 1 - 1 - 1 = StartTurn - 3
```

시작 턴 15, 18, 22의 결과는 12, 15, 19다. 세 번째 1은 가장 싼 탈출 행동의 `TurnCost`다. 현재 표에서는 그 값이 1이라, 예전에 런 유지를 위해 빼던 1과 숫자가 같다. 탈출 최소 비용이 2 이상이 되면 결과는 그만큼 줄어든다. 데이터 범위 1~4는 지금 테이블에서는 줄지 않는다. 예시의 “1~4를 1~2로 줄인다”는 시작 턴이 더 작거나 최소 수색 비용이 더 클 때의 식 설명이지, 현재 가게 수치로 만드는 결과가 아니다.

실제 추첨 범위는 데이터 범위와 `1` 이상 `feasibleMax` 이하의 교집합이다. `minLootNet`이 0 이하여서 턴 상한이 없으면 `feasibleMax`와의 비교는 하지 않고, `max(MinSearchCount, 1)` 이상 `MaxSearchCount` 이하만 쓴다.

```
legal = { n | max(MinSearchCount, 1) <= n <= min(MaxSearchCount, feasibleMax) }
```

`feasibleMax`가 0이거나 교집합이 비면 그 이벤트는 배정하지 않는다. 범위를 넓히거나 0회에 예약하지 않는다.

### 4.3 중복 없는 예약

같은 가게의 활성 의뢰 이벤트를 한 묶음으로 본다. 순차로 뽑은 뒤 겹치면 다시 뽑는 방식은 쓰지 않는다. 앞선 추첨이 뒤 이벤트의 유일한 칸을 차지하면, 가능한 조합이 있어도 실패할 수 있다.

절차는 다음과 같다.

1. 이벤트마다 4.2의 `legal`을 만든다.
2. 이벤트를 수색 횟수에 연결하는 이분 그래프에서, 모든 이벤트가 서로 다른 횟수를 받는 배정이 있는지 확인한다.
3. 배정이 하나 이상이면 그 가운데 하나를 무작위로 고른다. 조합을 모두 나열할 수 있으면 그 집합에서 균등하게 고른다. 나열하기에 크면, 남은 이벤트가 아직 배정 가능할 때만 후보로 두고 그중 하나를 무작위로 고른다. 불가능한 횟수는 후보에 넣지 않는다.
4. `Priority`로 이벤트를 빼지 않는다. 데이터 범위 밖으로 보내지 않는다.

`Priority` 열은 의뢰 예약의 탈락 규칙이 아니다.

### 4.4 예약 실패

다음이면 그 가게의 의뢰 이벤트 예약은 실패다.

- 한 이벤트라도 `legal`이 비어 있다. `feasibleMax`가 0인 경우를 포함한다.
- `legal`은 있으나 서로 다른 횟수로 모두를 배정할 수 없다.

진단에는 `ShopID`, 각 `UniqueEventID`, `CommissionID`, 데이터 최소·최대, 교집합, `feasibleMax`, 시작 `RemainingTurns`, 단계별 최소 순수 소모, `minLootNet`, `escapeReserve`를 남긴다. 가능하면 횟수 합집합보다 이벤트 수가 많은 묶음을 함께 남긴다.

실패했다고 이벤트를 지우거나, 범위를 바꾸거나, 일부만 조용히 예약하지 않는다. 출정은 시작하지 않는다. `activeRunId`를 쓰지 않고, 예약 횟수도 저장하지 않는다. 기존 `HasErrors`로 다른 가게의 출정이나 콘텐츠가 없는 출정까지 막지는 않는다. 이번 가게에 넣을 의뢰 이벤트가 0개면 예약 성공이며 출정할 수 있다.

플레이어에게 이번 출정이 시작되지 않았다는 안내를 보여 준다. 안내에는 이 가게의 수락 의뢰를 서로 다른 수색 횟수에 모두 넣을 수 없다는 점과, 수락 중인 의뢰 하나를 포기한 뒤 다시 확인한다는 점을 담는다. 문구의 최종 문장은 구현 때 쓴다. 시스템이 포기할 의뢰를 고르거나, 충돌한 의뢰만 목록에서 숨기지 않는다.

안내를 닫으면 출정 준비로 돌아간다. 의뢰는 그대로다. 플레이어가 4.6의 목록에서 수락 중인 의뢰 하나를 포기하면, 같은 가게에 대해 4.2와 4.3을 다시 검사한다. 통과하면 그때의 `TryStart`에서 새로 추첨한다. 여전히 실패하면 안내를 다시 보여 준다.

포기는 `acceptedCommissionIds`에서 그 의뢰만 뺀다. `completedCommissionIds`, `everAcquiredItemIds`, 영구 보유 수량은 그대로다. 완료 전인 의뢰는 포기 뒤 다시 수락할 수 있다. 이미 완료된 `ONCE` 의뢰는 수락 목록에 없으므로 포기 대상이 아니다. 출정 전이라 임시 가방은 없다.

### 4.5 완료

선택 효과로 목표 아이템이 임시 가방에 들어와야 한다. 그 상태로 작전 성공 또는 빈손 탈출이 `ShopListManager.SettleRun`에서 저장될 때만 의뢰를 완료하고, `ONCE` 아이템·이벤트 기록을 쓴다. 발각, 턴 소진, 포기, 저장 실패에서는 완료하지 않는다. 저장이 되돌아가면 기록도 되돌아간다.

### 4.6 수락 상한과 포기 목록

수락 중이고 완료 전인 의뢰는 프로필 전체에서 최대 3개다. 이미 3개면 추가 수락은 거절한다. 이 상한은 한 가게의 이벤트 수와 별개다. 서로 다른 가게 의뢰 3개도 수락할 수 있고, 예약 검사는 출정하는 가게의 의뢰만 본다. D-023 퀘스트 보드의 슬롯 6개, 활성 3개, 수령 대기와는 다른 저장이다. `QuestTable`은 쓰지 않는다.

포기 UI 검토 결과는 다음과 같다.

- 씬, 프리팹, 스크립트에 의뢰 목록이나 퀘스트 보드가 없다. 지금 재사용할 화면 오브젝트는 없다.
- v1.0이 정의한 로비 의뢰 목록은 수락용이고 아직 프리팹이 아니다. 포기 전용 화면을 새로 만들지 않고, 그 목록의 수락 중 행에 포기를 둔다. 출정 보류 안내는 목록 자체가 아니다. 출정 시작이 거절될 때 뜨고, 같은 목록으로 이동한다.
- D-023 보드는 목표 타입이 가게 클리어와 등급 클리어이고, 제공·수락·수령·일일 교체를 가진다. v1.0은 이 보드와 `CommissionTable`을 분리했다. 의뢰 포기에 그 보드를 쓰지 않는다.

## 5. 테이블

기존 필수 CSV와 v1.0의 선택 CSV는 변경하지 않는다. 새 표가 없거나 행이 잘못되면 그 콘텐츠만 끄고, `CsvDatabase.Error`는 호출하지 않는다.

### 5.1 ShopUniqueEventTable

| 컬럼 | 타입 | 규칙 |
|---|---|---|
| `UniqueEventID` | STRING PK | `EventTable`과 공유하지 않음. 접두사 `UEVT_` |
| `ShopID` | STRING FK | 이 가게에서만 |
| `EventName` | STRING | |
| `EventDescription` | STRING | 팝업 본문 |
| `RepeatPolicy` | `ONCE` / `REPEAT` | |
| `ImageKey` | STRING | 비울 수 있음. `AssetTable` 필수 검사에 넣지 않음 |
| `Enabled` | BOOL | |
| `Notes` | STRING | |

발생 확률, 수색 범위, `Weight`는 이 표에 없다.

### 5.2 ShopUniqueEventTriggerTable

| 컬럼 | 타입 | 규칙 |
|---|---|---|
| `TriggerID` | STRING PK | |
| `UniqueEventID` | STRING FK | 활성 트리거는 이벤트당 하나 |
| `TriggerType` | `SEARCH` / `COMMISSION` | |
| `TriggerValue` | STRING | `SEARCH`는 빈 칸. `COMMISSION`은 `CommissionID` |
| `TriggerChance` | INT | `SEARCH`만 0~100. `COMMISSION`은 비우고 판정에 쓰지 않음 |
| `MinSearchCount` | INT | `COMMISSION`만. 1 이상 |
| `MaxSearchCount` | INT | `COMMISSION`만. `Min` 이상 |
| `Priority` | INT | 의뢰 예약의 탈락에는 쓰지 않음. `SEARCH` 동시 통과 시 최고값 하나, 동점이면 균등 추첨 |
| `Enabled` | BOOL | |

`COMMISSION`의 의뢰 `TargetShopID`는 이벤트의 `ShopID`와 같아야 한다. 한 `CommissionID`의 활성 트리거는 하나다. 깨진 참조는 그 행만 끈다.

### 5.3 ShopUniqueEventOptionTable

`OptionID` STRING PK, `UniqueEventID` FK, `OptionOrder` INT, `OptionName` STRING, `Description` STRING, `Enabled` BOOL.

활성 선택지는 정확히 2개다. 턴 비용과 성공률 열은 없다. `EventOptionTable`을 참조하지 않는다. ID는 `UOPT_`로 두고 기존 `OPT_`와 겹치지 않는다.

### 5.4 ShopUniqueEventOptionEffectTable

v1.0에서 열어 둔 효과 표현은 이 자식 표로 고정한다. 한 선택지에 경보와 아이템이 같이 있을 수 있다.

| 컬럼 | 타입 | 규칙 |
|---|---|---|
| `EffectRowID` | STRING PK | |
| `OptionID` | STRING FK | |
| `EffectType` | `ALERT_DELTA` / `GRANT_ITEM` | |
| `Value` | INT | 경보 증감, 또는 개수 |
| `ItemID` | STRING | `GRANT_ITEM`일 때만 |
| `Enabled` | BOOL | |

의뢰 완료 효과는 없다. 완료는 4.5의 정산만 한다. `EffectTable`은 쓰지 않는다.

효과 적용은 `RunState.TryApplyAction`과 `TryApplyEventOption`을 호출하지 않는다. 경보만 바꾼 뒤 종료 판정(`EvaluateEndConditions(false)`와 같은 결과)을 하는 새 메서드가 필요하다. `Alert`의 설정은 현재 private다. 턴과 단계는 바꾸지 않는다. `GRANT_ITEM`은 `RunState`의 임시 가방에만 넣는다.

## 6. v1.0에서 그대로 두는 표

다음 절의 열과 미결은 v1.0 3.1~3.6, 3.9~3.11과 같다. 이 문서에서 열을 추가하거나 지우지 않는다.

- `NpcTable`, `NpcRelationTable`, `ShopLoreTable`, `ShopReactionTable`
- `CommissionTable`, `CommissionRewardTable`
- `ItemTable`, `ShopLootPoolTable`, `ArtifactEffectTable`

`ShopLootPoolTable`이 종료 시 무작위 지급과 맞지 않는다는 v1.0의 미결도 유지한다. 특수 이벤트 아이템은 5.4의 `GRANT_ITEM`로 넣고, 그 풀 표로 대체하지 않는다.

저장 모델은 v1.0 4장을 유지한다. 수락 상한과 포기는 기존 `acceptedCommissionIds`만 바꾼다. 새 프로필 필드를 만들지 않는다. 수색 횟수와 의뢰 등장 예약은 프로필 필드가 아니다. `pendingRunLoot`를 프로필에 둘지는 v1.0의 문장 그대로 미결이며, 특수 이벤트 예약과는 별도다. 스키마 문자열 `candythief.v02.profiles.v1`은 유지한다.

## 7. 런타임 접점

1. 선택 로더만 새 CSV를 읽는다. `GameplayTables`에 넣지 않는다.
2. `ActionHandDrawer.Draw`와 `ComputeSuccessChance`는 수정하지 않는다.
3. 연결은 출정 시작 전의 예약 검사와 보류 안내, `V02RunHud.ResolveChoice`에서 `TryDraw` 앞의 판정, `OnResultContinued`의 팝업 순서, `RunState`의 경보 적용 메서드, `ShopListManager.SettleRun`의 확정 지급이다. 예약 실패 시 `activeRunId`를 쓰지 않는다.
4. 공통 이벤트 후보 조건(`EventResolver.IsCandidate`)은 바꾸지 않는다. 특수 이벤트가 없는 행동의 `TryDraw` 호출은 지금과 같다.
5. 작전 결과 4종 배경(`V02RunResultPopup.PlateFor`)은 바꾸지 않는다.

## 8. 아직 정하지 않은 것

P22, P23, P24는 3장, 4.2, 4.4, 4.6에 반영했다. 더 이상 미결이 아니다.

v1.0의 P20, P21, 전리품 3개의 단위, 보호 효과의 수량과 소모, `COMMISSION_COMPLETED`가 이번 런인지 누적인지, 결과 팝업과 저장 중 어느 쪽이 먼저인지는 그대로다.

이번 이벤트 개정으로 새로 연 미결은 없다. 안내 문장의 최종 표현만 구현 때 정한다. 담아야 할 정보는 4.4에 있다.

소문 쪽에서 남은 것은 10.6이다.

D-023 퀘스트 보드를 나중에 만들 때, 그 활성 3개와 이 문서의 의뢰 수락 3개를 합산할지는 이번 범위 밖이다. 지금은 별도 저장으로 둔다.

## 9. 승인 게이트

1. v1.0 파일은 유지한다. 이 v1.1이 특수 이벤트와 예약 보류의 검토 초안이다.
2. 설계 승인 전에는 신규 CSV와 코드를 만들지 않는다.
3. 구현 승인은 그 다음이다. P22~P24와 10장의 소문 규칙은 이 초안에 들어 있다. 승인 전에는 코드, CSV 값, 소문 문장을 넣지 않는다.

## 10. 소문

기존 `ShopRumorTable`, `ShopRumorCandidate`, `ShopRumorDrawer`, `ShopRumorSnapshot`을 유지한다. `EffectTable`은 쓰지 않는다. 이 장의 규칙이 D-022의 소문 수명과 다르다. D-022는 리롤할 때 소문을 다시 뽑는다. 여기서는 뽑지 않는다. `DECISIONS.md`의 그 문장은 이 작업에서 고치지 않는다.

### 10.1 개수와 갱신

가게당 활성 소문은 최대 2개다. 개수는 `GameConfig`의 `RUMOR_COUNT_WEIGHT_0/1/2`로 뽑는다. 확정 값은 30, 50, 20이다. 지금 CSV는 40, 45, 15다. 이 작업에서는 CSV를 바꾸지 않는다.

추첨 가능한 가게 전체의 소문을 한 세대로 저장한다. 작전 준비 카드는 현재 목록 4장에 해당하는 소문만 보여 준다. 갱신 조건은 둘이다.

- 작전 성공, 작전 실패, 포기 정산이 저장에 성공한 뒤
- 로비 또는 작전 준비에 들어왔을 때, 저장된 날짜가 오늘과 다를 때. 하루의 경계는 D-024와 같다. KST 05:00, 즉 `now`에서 5시간을 뺀 날짜다.

같은 진입에서 두 조건이 겹치면 한 번만 갱신한다. 출정 중에는 갱신하지 않고, `RunState.Shop`에 복사된 효과를 그 출정이 끝날 때까지 유지한다. 작전 준비를 열었다 닫는 것만으로는 갱신하지 않는다. 무료 리롤은 가게 4장만 바꾸고 소문은 유지한다. 다음 세대에 같은 `RumorID`가 다시 나와도 된다.

한 가게 안에서 같은 `RumorID`는 한 번만 넣는다. `ConflictGroup`이 비어 있지 않고 같으면 함께 넣지 않는다. 모순되는 소문은 같은 `ConflictGroup`으로 표시한다. 문장 의미로 모순을 자동 판정하지 않는다. `LORE`, `RISK`, `REWARD`는 모두 추첨 대상이고, 유형별 개수를 강제하지 않는다. 같은 유형 2개도 허용한다. 후보가 없는 가게는 `소문 없음`이며, 그것 때문에 전체 갱신을 실패시키지 않는다.

### 10.2 플레이어에게 보이는 것

효과 수치, 효과 종류, 계산 공식, 유형 배지는 보여 주지 않는다. 카드는 `HintText`만 보여 준다. `RumorText`는 카드에 넣지 않는다. 선택된 카드의 소문 영역에서만 전체 문장을 연다. 그 팝업에도 수치와 유형을 넣지 않는다.

행동 결과에는 실제로 적용된 성공 여부, 사탕, 위험도, 턴을 지금처럼 보여 준다. 소문 비율을 따로 적지 않는다.

소문은 사실만 말한다. 과장된 말투는 허용한다. 효과와 반대되는 문장, 존재하지 않는 아이템·의뢰·이벤트를 단정하는 문장은 넣지 않는다. 효과가 꺼져 있는 유형의 문장은 그 시스템이 켜지기 전에 작성하지 않는다.

문장은 주민이 말하는 대화체로 쓴다. 시스템 용어와 수치를 넣지 않는다. NPC의 행동, 가게의 변화, 최근 일을 말한다. `오늘`보다 `요즘`, `최근`, `얼마 전부터`를 쓴다. 다음 세대에 다시 나와도 어색하지 않아야 한다. 예시 문장은 말투 기준이다. 가게 표의 이름과 다르면 콘텐츠로 쓰지 않는다. 가게 이름은 `에드가 상회`다.

### 10.3 표 역할

`ShopRumorTable`은 문구와 추첨 정보다. 추가 열은 `RumorKind` = `LORE` / `RISK` / `REWARD`다. 선택 참조로 `NpcID`, `OtherNpcID`, `LoreID`를 둘 수 있다. 보이는 문장을 로어 본문과 중복 저장하지 않는다.

기존 효과 4열 `SuccessRateBonusPp`, `AlertDelta`, `CandyMultiplierDelta`, `EventRateBonusPp`는 지우지 않는다. 새 소문 행은 이 4열을 0으로 둔다. 효과는 `ShopRumorEffectTable`에만 적는다.

자식 효과가 하나라도 있는 소문은 스냅샷이 4열을 더하지 않는다. 자식 효과가 없는 옛 행만 4열을 더한다. 같은 수치를 두 곳에 적용하지 않는다.

`ShopRumorEffectTable`은 선택 로더다. 파일이 없어도 현재 게임은 동작한다. 이 표의 오류는 `HasErrors`로 올리지 않고 그 효과만 끈다.

| 열 | 타입 | 규칙 |
|---|---|---|
| `RumorEffectID` | STRING PK | |
| `RumorID` | STRING FK | |
| `EffectType` | STRING | 10.4의 닫힌 목록 |
| `Chance` | INT | 확률 효과만 1~100. 그 외에는 빈 칸 |
| `Amount` | INT | 효과량. 확률만 있는 효과는 빈 칸 |
| `TargetID` | STRING | 대상이 있을 때만 |
| `Enabled` | BOOL | |

활성 LORE는 효과 행이 없어도 된다. 지금 로더는 효과 4열이 모두 0인 활성 소문을 오류로 본다. 그 검사를 바꾸기 전에는 LORE나 4열이 0인 행을 CSV에 넣지 않는다. 넣으면 출정 전체가 막힌다.

### 10.4 효과

확률과 양이 둘 다 필요한 효과만 `Chance`와 `Amount`를 같이 쓴다. 같은 타입 여러 행은 먼저 합친 뒤 한 번 적용한다. 예외는 `ALERT_RELIEF`다. 행마다 한 번씩 굴리고, 위험도가 0 아래로는 내려가지 않는다.

아티팩트와 소문은 같은 수치의 합산 항에 넣은 뒤 한 번만 적용한다. 소문 결과에 아티팩트를 다시 곱하지 않는다. 출정 시작 때 묶음을 만들고 `RunState`가 그 묶음을 유지한다.

| EffectType | Chance | Amount | 적용 | 마일스톤 |
|---|---|---|---|---|
| `SUCCESS_RATE_PP` | 없음 | 퍼센트포인트 | 기존 성공률 식. 0~100은 지금 상하한 | 계산 경로가 있음 |
| `ALERT_GAIN_PERCENT` | 없음 | 퍼센트 | 양수 경보 증가에만 `Ceil(기본 × 합 / 100)`을 더함. 합이 음수면 증가량은 기본값 | 계산 경로를 추가할 수 있음 |
| `CANDY_GAIN_PERCENT` | 없음 | 퍼센트 | 정산 때 `가게 배율 × (1 + 합 / 100)`, 성공만 `Ceil` | 정산 경로가 있음 |
| `EVENT_RATE_PP` | 없음 | 퍼센트포인트 | 공통 이벤트 확률. 0~100 | 계산 경로가 있음 |
| `UNIQUE_EVENT_CHANCE_PP` | 없음 | 퍼센트포인트 | `SEARCH` 판정에만. 의뢰 예약은 제외 | 특수 이벤트 구현 후 |
| `LOOT_CHANCE_PP` | 없음 | 퍼센트포인트 | 전리품 추첨. 0~100. 이후 최대 3개 | 전리품 구현 후 |
| `ENABLE_ITEM` | 없음 | 없음 | `TargetID` 아이템을 그 세대의 획득 후보에 넣음. 지급은 전리품 규칙 | 전리품 구현 후 |
| `ALERT_RELIEF` | 1~100 | 줄일 위험도 | 행동 경보 적용 뒤 행마다 추첨 | 계산 경로를 추가할 수 있음 |
| `TURN_COST_EXEMPT` | 1~100 | 없음 | 선택 조건은 지금처럼 `TurnCost`를 낼 수 있어야 함. 선택된 뒤 합산 확률 한 번으로 그 행동의 턴 소모를 면제 | 계산 경로를 추가할 수 있음 |
| `JACKPOT_CANDY` | 1~100 | 추가 사탕 | 구조만 예약. 런타임은 무시 | 향후 |
| `PROTECT_LOOT` | 작성하지 않음 | 작성하지 않음 | 아티팩트 보호와 겹치므로 행을 만들지 않음 | 향후 |

`UNIQUE_EVENT_CHANCE_PP`는 의뢰 이벤트의 예약 횟수와 등장 확률을 바꾸지 않는다. 의뢰 목표를 더 일찍 찾게 하는 효과는 만들지 않는다.

꺼진 효과는 다른 효과로 대신 계산하지 않는다. `JACKPOT_CANDY`용 연출, 팝업, 추가 아이템은 만들지 않는다.

완료된 `ONCE` 의뢰·이벤트와 이미 획득한 `ONCE` 아이템을 가리키는 소문은 추첨 풀에서 뺀다. 그 세대 안에 획득하면 효과는 더 주지 않고, 문장은 다음 갱신까지 둔다.

### 10.5 콘텐츠 참조

`ShopLoreTable`은 가게에 고정된 설명이다. 소문은 그 설명이나 `NpcRelationTable`을 근거로 한 돌리는 문장이다. 의뢰와 특수 이벤트를 암시하는 문장은 그 대상이 데이터에 있을 때만 쓴다. 이번 출정에 반드시 발생한다고 쓰지 않는다. 발생은 4장의 예약과 `SEARCH` 규칙을 그대로 따른다.

### 10.6 남은 결정

- 아티팩트의 `ALERT_GAIN_REDUCTION`이 비율인지 고정 정수인지는 v1.0에 없다. 소문 경보 비율과 합치려면 단위가 같아야 한다. 그 결정 전에는 둘을 한 식에 넣지 않는다.
- 행동별 특수 상황 결과 문구를 넣을 표가 없다. 현재 결과 문구는 행동마다 성공 하나, 실패 하나다.
- D-022의 리롤 문장과 이 장의 리롤 규칙은 다르다. 결정 기록은 아직 고치지 않았다.
