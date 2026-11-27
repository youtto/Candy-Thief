# Candy Thief 콘텐츠 확장 데이터 명세서 v1.0 — 검토용 초안

> 상태: **미승인 / 읽기 전용 아키텍처 검토 대상**. 본 문서는 신규 콘텐츠의 논리 설계이며 구현 지시가 아니다. 기존 CSV, 코드, 씬, 프리팹, 저장 파일을 변경하지 않는다.

## 0. 근거와 보호 범위
- 근거: Cursor의 2026-11 코드 조사 보고서(사용자 제공 305행). 실제 최신 프로젝트와 차이가 있을 수 있으므로 Cursor가 파일·메서드 기준으로 재확인한다.
- 기존 필수 CSV 9종: `GameConfig`, `ShopTable`, `PhaseTable`, `ActionTable`, `EventTable`, `EventOptionTable`, `AchievementTable`, `AssetTable`, `EffectTable`. **이름·헤더·값·ID·참조 관계 모두 변경 금지.**
- `ResultFeedbackTable`, `ShopRumorTable`, `ShopRumorCandidate` 등 기존 선택 데이터도 수정 금지.
- `CsvDatabase.GameplayTables`, `LoadSheet`, `ValidateReferences`, `HasErrors`, `RunState.TryStart`의 기존 의미 유지. 신규 테이블을 필수 목록에 넣지 않는다.
- 신규 콘텐츠 로드 오류는 신규 콘텐츠만 비활성화하고 기존 런 시작을 막지 않는 **선택 로더**로 격리한다. 기존 `CsvDatabase.Error` 호출 금지. 단, 오류를 무시하지 않고 경고·진단 정보를 남긴다.
- `QuestTable`은 기존 D-026에 예약되어 있으므로 사용하지 않고 `CommissionTable` 사용.
- 기존 `ActionResolver.ComputeSuccessChance`, `EventResolver.TryDraw`, `ShopListManager.SettleRun`, `V02RunResultPopup`의 동작을 무조건 변경한다는 가정 금지. **연결 지점 검토 후 승인 필요**.

## 1. 사용자 확정 기획 규칙
1. 작전 성공과 빈손 탈출에서 전리품 지급 가능. 발각·턴 소진·포기는 기본 미지급. 단, **아티팩트의 전리품 보호 효과**는 별도 예외로 검토.
2. 한 출정에서 전리품 최대 3개. 일반 전리품은 보유 수량 누적.
3. 전리품 획득 경로: 행동 카드 성공, 가게 고유 이벤트 선택지, 수락한 의뢰의 목표. **종료 시 무조건 랜덤 지급 방식은 채택하지 않음.**
4. 아티팩트 효과: 성공률, 경보, 사탕, 턴, 전리품 확률, 특수 효과(전리품 보호 등). 장착 1슬롯으로 시작해 재화로 최대 3슬롯 개방.
5. 고유 이벤트는 런 진행 중 일정 확률로 **이벤트 행동 카드 형태**로 등장. 선택지 2개, 경보·전리품·의뢰에 영향 가능.
6. 1회성 고유 이벤트 완료는 특별 아이템 실제 획득 + 무사히 탈출한 때. 이벤트를 보기만 하거나 실패하면 완료 처리하지 않음.
7. 가게 대표 NPC 1명, 필요 시 추가. NPC 관계는 의뢰·특별 이벤트에 반영(호감도·난이도 수치 보정은 현재 범위 밖).
8. 의뢰는 **로비 의뢰 목록에서 직접 수락**. 목표 아이템 획득 후 무사히 탈출하면 자동 완료. 선행 의뢰 강제 연결 없음. 의뢰인은 자기 가게를 털라고 요청하지 않음.
9. NPC 리액션 조건: 작전 결과 4종, 특별 아이템 획득, 의뢰 완료 여부. 사탕 획득량/방문 횟수 조건은 **이번 확정 범위에서 제외**하되 스키마 확장 가능하게 설계.
10. 결과 화면 말풍선 자동 열기, X 닫기, 초상화 누르면 같은 문장 재열기. 기존 결과 배경 4종과 버튼 유지.
11. 난이도에 따라 성공률·경보·이동 턴·고유 이벤트·희귀 보상·사탕 보상이 달라질 수 있으나, **기존 계산 경로에 실제 반영되는 방식은 별도 승인 필요**. 모든 가게는 처음부터 접근 가능하며 지역 잠금 없음.

## 2. 미확정 정책 — 설계에 임의 반영 금지
- **P19** 이벤트 카드가 기존 2장 중 하나를 대체할지, 세 번째 카드로 추가될지, 단독 노출될지 미정.
- **P20** 의뢰 수락 전 목표 아이템의 등장/획득 허용 여부 미정.
- **P21** 두 번째·세 번째 아티팩트 슬롯의 재화 종류·가격·가격 테이블 형식 미정.
- 전리품 3개 상한의 의미(스택 개수/서로 다른 아이템 종류/획득 이벤트 수), 실패 시 보호 아이템의 보존 방식·최대 수량·소모 여부 미정.
- 이벤트 선택지의 경보 효과 수치, 턴 소모, 공통 이벤트와 상호배타성, 단계별 발생 가중치 미정.
- 일반 전리품을 중간 획득 시 임시 가방에 넣고 탈출 성공에만 영구 반영하는 상세 흐름은 설계 제안이며 승인 전 미확정.
- 결과 화면 표시와 실제 프로필 저장의 선후 순서는 현재 코드 흐름을 우선 확인해야 함.

## 3. 신규 논리 테이블 (기존 파일에 추가 컬럼 금지)

표기: PK=고유 키, FK=참조 키, 선택 참조/이미지 누락 시 신규 기능만 안전하게 건너뜀. 모든 신규 테이블은 **파일이 없어도 기존 게임이 정상 동작**해야 함. `Enabled`는 0/1. CSV 필드명은 제안이며 코드 조사 후 확정.

### 3.1 NpcTable
`NpcID:STRING PK`, `DisplayName:STRING`, `HomeShopID:STRING FK ShopTable.ShopID`, `RoleText:STRING`, `AppearanceText:STRING`, `PersonalityText:STRING`, `PortraitImageKey:STRING optional`, `Enabled:BOOL`, `Notes:STRING`.
- 가게별 대표 NPC는 데이터 정책, 다수 NPC 허용. 초상화 키를 기존 AssetTable의 필수 참조 검증에 묶지 않는다.

### 3.2 NpcRelationTable
`NpcID:STRING FK`, `OtherNpcID:STRING FK`, `RelationTag:STRING`, `RelationText:STRING`, `Symmetric:BOOL`, `Enabled:BOOL`.
- PK `(NpcID,OtherNpcID)` 제안. 자기 자신 참조 금지. 방향 관계 지원. RelationTag 허용 목록은 별도 확정.

### 3.3 ShopLoreTable
`LoreID:STRING PK`, `ShopID:STRING FK`, `Title:STRING`, `Body:STRING`, `Enabled:BOOL`, `Notes:STRING`.
- 활성 가게당 기본 1건. `ShopTable.Notes` 수정 금지.

### 3.4 ShopReactionTable
`ReactionID:STRING PK`, `ShopID:STRING FK`, `NpcID:STRING FK`, `Outcome:ENUM{OPERATION_SUCCESS,EMPTY_ESCAPE,CAPTURED,NO_TURNS}`, `ConditionType:ENUM{NONE,ITEM_ACQUIRED,COMMISSION_COMPLETED}`, `ConditionValue:STRING optional`, `Priority:INT`, `Weight:INT >=0`, `LineText:STRING`, `Enabled:BOOL`.
- 결과와 조건을 분리. 조건 충족 행 중 최고 Priority, 동순위 Weight 추첨. 0 가중치 제외. 팝업 생애 동안 ReactionID 고정.
- `ITEM_ACQUIRED`는 **이번 런에서 실제 획득한 아이템**으로 정의(단순 영구 보유와 구분). `COMMISSION_COMPLETED`는 이번 런 완료/과거 완료 중 무엇인지 **검토 후 결정**.
- 결과와 연결된 NPC의 가게 소속 일치가 항상 필수인지는 미정(다른 가게 NPC 카메오 고려).

### 3.5 CommissionTable
`CommissionID:STRING PK`, `GiverNpcID:STRING FK NpcTable`, `Title:STRING`, `Description:STRING`, `ObjectiveType:ENUM{STEAL_ITEM,SPECIAL_TASK}`, `TargetShopID:STRING FK ShopTable`, `TargetItemID:STRING FK ItemTable optional`, `RepeatPolicy:ENUM{ONCE,REPEAT}`, `Weight:INT >=0`, `Enabled:BOOL`, `Notes:STRING`.
- 의뢰인은 자기 소속 가게를 목표로 삼지 않음. 이번 1차는 STEAL_ITEM을 우선 지원, SPECIAL_TASK는 처리 계약 없으면 비활성/미구현으로 취급.
- **수락 전/진행 중/완료** 상태는 정적 CSV가 아닌 프로필에 저장. 선행 의뢰 요구 없음.

### 3.6 CommissionRewardTable
`RewardID:STRING PK`, `CommissionID:STRING FK`, `RewardType:ENUM{CANDY,GOLD,ITEM}`, `RewardItemID:STRING FK ItemTable optional`, `Amount:INT >=1`, `Enabled:BOOL`.
- 완료 시 1회 지급과 저장 실패 롤백 보장. 기존 골드·사탕 정산과 중복 지급 방지.

### 3.7 ShopUniqueEventTable
`UniqueEventID:STRING PK`, `ShopID:STRING FK`, `EventName:STRING`, `EventDescription:STRING`, `RepeatPolicy:ENUM{ONCE,REPEAT}`, `Weight:INT >=0`, `ImageKey:STRING optional`, `Enabled:BOOL`, `Notes:STRING`.
- **행동 카드 형태** 등장 요구. 기존 `EventTable` 및 `EventResolver`에 단순 병합 금지.
- 발생 시점·카드 슬롯·공통 이벤트 동시 발생 규칙은 P19 등 결정 전 미정. 단계 필터/발생률 설정이 필요할 수 있으므로 Cursor에게 컬럼 추가 필요성 검토 요청.
- ONCE 이벤트는 아이템 실제 획득 + 탈출 성공 시 완료 기록. 재시도 시 아이템 중복 지급 방지.

### 3.8 ShopUniqueEventOptionTable
`OptionID:STRING PK`, `UniqueEventID:STRING FK`, `OptionOrder:INT`, `OptionName:STRING`, `Description:STRING`, `Enabled:BOOL`.
- 활성 선택지 정확히 2개를 콘텐츠 검증 규칙으로 제안.
- **효과 표현 스키마 미완성**: 경보 증감, 아이템 지급, 의뢰 진행, 성공/실패 조건을 기존 EffectTable 변경 없이 표현해야 함. 옵션 테이블 컬럼 확장 vs 신규 `ShopUniqueEventOptionEffectTable` 분리 비교를 Cursor에게 요청. 기존 `EventOptionTable` 참조 불가.

### 3.9 ItemTable
`ItemID:STRING PK`, `DisplayName:STRING`, `Description:STRING`, `ItemKind:ENUM{LOOT,QUEST,ARTIFACT}`, `RepeatPolicy:ENUM{REPEAT,ONCE}`, `ExclusiveShopID:STRING FK ShopTable optional`, `ImageKey:STRING optional`, `Enabled:BOOL`, `Notes:STRING`.
- ONCE 아이템이 가게에서 직접 획득되는 경우 ExclusiveShopID 필수. **의뢰 보상 아티팩트는 가게 전리품이 아니므로 ExclusiveShopID 빈 칸 허용**. 이 예외를 로더가 구분해야 함.
- 아이템 현재 보유와 과거 획득 기록을 분리. QUEST 반납 시 보유에서 제거하되 최초 획득 기록 유지.
- 전리품 획득 경로를 ShopLootPool만으로 모두 표현 가능한지 검토 필요.

### 3.10 ShopLootPoolTable
`ShopID:STRING FK`, `ItemID:STRING FK`, `Weight:INT >=0`, `Outcomes:STRING (| 구분)`, `Enabled:BOOL`.
- 기존 Cursor 제안은 결과 정산 추첨용이므로, **사용자 확정 규칙(행동 성공·고유 이벤트·의뢰에서 발견)**과 그대로는 맞지 않음.
- `AcquisitionSource`(ACTION_SUCCESS/EVENT/COMMISSION), 단계/행동 참조, 확률·가중치·획득 조건을 이 테이블에 추가할지 별도 획득 규칙 테이블로 나눌지 Cursor가 설계 비교. `Outcomes`는 최종 보존 조건과 구분 필요.
- 한 런 전리품 최대 3개, 스택형 보유, 1회성 중복 획득 금지. 실패 시 기본 몰수, 아티팩트 예외.

### 3.11 ArtifactEffectTable
`ArtifactEffectID:STRING PK`, `ItemID:STRING FK ItemKind=ARTIFACT`, `EffectType:STRING closed enum`, `Value:INT`, `Implemented:BOOL`, `Enabled:BOOL`, `Notes:STRING`.
- 초기 효과 후보: ACTION_SUCCESS_BONUS_PP, ALERT_GAIN_REDUCTION, CANDY_BONUS_PERCENT, START_TURN_BONUS, LOOT_CHANCE_BONUS_PP, PROTECT_LOOT_ON_FAILURE.
- **주의**: 모든 효과를 `RunState.TryStart`의 가게 스냅샷 숫자만 바꾸는 것으로 구현할 수 없음. 특히 턴·전리품 보호·획득 확률은 별도 후킹 지점 필요. 기존 `EffectTable`은 건드리지 않음.
- 슬롯: 기본 1, 최대 3, 추가 슬롯 재화 개방. 가격은 미확정이므로 신규 `ArtifactSlotUpgradeTable` 필요 여부를 검토만 함.

## 4. 저장 상태 논리 모델 (기존 세이브 호환 필수)
- `ownedItems`: ItemID별 현재 수량. Unity JsonUtility는 Dictionary 직렬화 제약이 있으므로 직렬화 가능한 배열/레코드 구조 검토.
- `everAcquiredItemIds`: 과거 1회성 획득 기록. 보유/반납과 별개.
- `acceptedCommissionIds`, `completedCommissionIds`: 의뢰 수락/완료. 반복 의뢰라면 단순 완료 ID 목록만으로 충분한지 검토.
- `completedUniqueEventIds`: 성공적으로 완료된 ONCE 이벤트. `seenUniqueEventIds`는 분석용 선택 사항이며 완료 판정에 사용하지 않음.
- `ownedArtifactIds`, `equippedArtifactIds`, `unlockedArtifactSlots`(1~3). 아티팩트 보유를 ownedItems와 통합할지 중복 방지 설계 필요.
- `pendingRunLoot`: 런 중 임시 획득 전리품은 영구 인벤토리와 분리. 런 종료 및 재시작 시 상태 정리.
- 기존 `profiles.json` 스키마 문자열 `candythief.v02.profiles.v1` 유지가 현재 보고서의 제안이지만 **실제 JsonUtility 누락 필드 초기화, CopyProfileFields, 복원/롤백, 구버전 프로필 호환을 테스트한 뒤 결정**.
- 기존 `settledRunId`를 활용해 **사탕·전리품·의뢰 보상·아티팩트의 중복 지급 방지**. 저장 실패 시 전체 상태 원복. 기존 `Abandon`은 결과 팝업 없이 정산되므로 기본 전리품 미지급.

## 5. 런타임 접점과 위험
1. **CSV 로딩**: `CsvDatabase.LoadFromResources`, `GameplayTables`, `LoadSheet`, `HasErrors` / 별도 로더의 오류 격리.
2. **가게·성공률**: `ShopListDrawer.Draw`, `RunState.TryStart`, `ActionResolver.ComputeSuccessChance`; 기존 `SuccessRateBonusPp` 중복 보정 주의.
3. **이벤트 카드**: `ActionHandDrawer.Draw`는 현재 2장, `EventResolver.TryDraw`는 행동 뒤 발생. 사용자 요구는 런 중 이벤트 행동 카드 → **단순 이벤트 테이블 추가로 구현 불가**. 기존 손패·턴·공통 이벤트 규칙을 훼손할 가능성 우선 검토.
4. **전리품**: 기존 `RunLootGrant`는 표시용이며 `V02RunHud.ShowOperationResult`에서 `Present(run,null)` 전달. 행동 성공 시 임시 획득 → 최종 탈출 판정 → 지급/몰수/보호 효과 → 저장 → 표시의 시점 충돌 검토.
5. **정산**: `ShopListManager.SettleRun`, `V02AppFlow.OnEndedRunContinued`, `settledRunId`; 팝업이 정산보다 먼저 열릴 수 있으므로 기존 순서 확인. 중복 지급·저장 실패 롤백.
6. **UI**: `V02RunResultPopup`의 4종 배경/`PlateFor`/`HideArtDuplicates` 변경 금지. `Loot`는 HorizontalLayoutGroup, `Empty` 문구 겹침, `Lobby`/`Retry` raycast 충돌. 초상화는 Loot Content 바깥 별도 오버레이.
7. **저장**: `V02LocalProfileService.CreateDefault`, `CopyProfileFields`, `TryReadStore` 기존 프로필 보존. 스키마 버전 변경 시 데이터 거부 위험.
8. **난이도**: 기존 난이도 숫자 자체는 성공률 식에 반영되지 않음. 추가 경보/이동 턴/보상 보정은 새 정책이지만, 이번 구조 검토에서는 구현하지 않음.
9. **이미지**: 신규 NPC/아이템 이미지 키는 기존 필수 `AssetTable` 참조 검증을 깨지 않는 독립 처리. 누락 시 대체/숨김.

## 6. Cursor에게 요청할 검토 결과
각 항목에 **파일 경로·클래스·메서드·코드 위치**, 위험도(상/중/하), 재현 조건, 기존 기능 회귀 가능성, 비파괴적 대안, 필요한 추가 정책을 명시.
- 11개 테이블의 필요성, PK/FK, 참조 순서, 누락/중복/비활성 데이터 처리 검증.
- 위 3.8 이벤트 옵션 효과 및 3.10 획득 경로가 **미완성**임을 인정하고 안전한 최종 스키마 대안 제시.
- 이벤트 카드가 기존 손패를 변경할 때 2장 드로우, 턴 소모, 공통 이벤트, 행동 성공률, 단계 전환, 카드 표시·버튼에 미칠 영향 분석.
- 전리품 3개 상한·스택·QUEST 반납·보호 효과·실패 몰수·1회성 재등장 방지 검증.
- 아티팩트 3슬롯 재화 해금·장착 효과별 실제 적용 지점 검증.
- 프로필 호환성, 저장 실패 롤백, 재도전/포기, 중복 정산 시나리오 테스트 계획.
- 기존 CSV 수정 없이 가능한 범위와 **기존 코드에 최소 연결 수정이 불가피한 범위**를 구분.
- 4종 결과 팝업과 말풍선 오버레이 배치/입력 충돌 검증.
- 현재 프로젝트를 수정하지 않고 가능한 **읽기 전용 정적 분석/검증**만 수행. 실행·컴파일·플레이 테스트도 환경이나 산출물 변경이 우려되면 수행하지 말고 테스트 계획만 제출.

## 7. 승인 게이트
1. **이번 단계**: 설계서와 실제 프로젝트 비교, 영향 분석 보고만. 신규 CSV/코드/문서 생성·수정 없음.
2. 사용자 설계 승인 후: 신규 CSV 헤더·검증 규칙 등 확정(콘텐츠 데이터는 아직 작성하지 않음).
3. 사용자 콘텐츠 승인 후: NPC·의뢰·이벤트·아이템·리액션 데이터 작성.
4. 사용자 구현 승인 후: 단계별 코드·UI 연결 및 회귀 테스트.
