# PROJECT OS — Development Tasks v1.1

**Version:** 1.0 Draft | **Status:** NOT_STARTED | **Scope:** Future Agent Workspace; not active v1.0 backlog.

## 1. Execution contract and authority

70 leaf tasks from 35 work packages, all base estimates in net human focused hours (includes AI supervision, review, tests). No new v1.0 tasks. T001–T078 remain active until accepted G-M6 unless owner explicitly rebaselines. AW-Txxx is a display code; actual manifest identity must be UUID. No automatic grant, acceptance, merge/push/deploy or Auto mode. All estimates proposed, not deadlines. S0 uses approved disposable environments only. A blocked spike is evidence, not a successful capability gate.

Read shared PRODUCT_VISION, VERSION_STRATEGY, ARCHITECTURE_EVOLUTION, approved v1.0 design and applicable v1.1 docs. Conflicts require a decision record. Do not use this task list to implement future scope during v1.0. All source test cases remain NOT_RUN at product level. Candidate refs below are starting points; TEST_PLAN will define canonical coverage, distinct fixtures and actual statuses.

## 2. Milestone budget and dependencies

| Stage | Tasks | Low/Base/High WP estimate | Cumulative base | Gate |
|---|---:|---:|---:|---|
| S0 — Compatibility & Technical Spike | 12 | 42/70/128h | 70h | AW-Ready |
| S1 — Manual Agent Workspace | 14 | 55/89/150h | 159h | G-AW-S1 |
| S2 — Managed Single Dispatch | 14 | 72/116/204h | 275h | G-AW-S2 |
| S3 — Role Chain & Handoff | 10 | 44/68/118h | 343h | G-AW-S3 |
| S4 — Approved Queue & Budget | 10 | 52/86/154h | 429h | G-AW-S4 |
| S5 — Full Integration & Release | 10 | 48/82/144h | 511h | AW-Release |

**Total:** 70 tasks / 511h base; 313h low, 898h high at work-package level; reserve 128h (25%, rounded up), envelope 639h. Task DAG CPM 427h, excluding owner gates and waiting. Solo effort remains 511h. Reserve not a task and not earned weight. No fabricated leaf low/high precision. Re-estimate at AW-Ready, S1, S2.

All tasks require preceding accepted milestone gate as well as explicit dependencies. Final task in each milestone includes owner gate review; acceptance of that task alone is not the milestone acceptance. The dependency graph is a planning dependency, not an execution grant. S1 dogfood ≥3 workdays and S5 mixed-mode ≥5 workdays; elapsed observation not included as engineering hours.

## 3. Implementation protocol for Codex

1. PM selects exactly one ready leaf (or separately owner-approved isolated independent tasks within WIP); confirm prerequisite evidence and approved scope.
2. Build task packet from required source sections, actual repository state and last confirmed checkpoint. Do not copy all previous chats. If a referenced capability/decision is missing, record blocker.
3. Create task branch/worktree only when owner-approved; never assume permission to alter remote or unrelated files. Follow v1.0 conventions; protect secrets.
4. Implement scope, run required focused tests and negative cases, preserve source evidence and artifact identity. For spike record exact versions, observed result, limitation and safe fallback.
5. Return report: UUID/task display code, scope, changed files, decisions, tests expected/actual, evidence refs, risks, next action and checkpoint. Never claim PASS if NOT_RUN; do not set Done.
6. Owner reviews and accepts through Core semantics; failed/missing required evidence remains In Review/Blocked. Only accepted dependencies satisfy subsequent tasks.

## 4. Task index

| Task | Stage/WP | Objective | Base h | Dependencies |
|---|---|---|---:|---|
| AW-T001 | S0 / WP-AW-00-01 | Compare accepted v1.0 binary and compatibility matrix | 6 | G-M6 |
| AW-T002 | S0 / WP-AW-00-01 | Resolve compatibility change requests and capture fixtures | 6 | AW-T001 |
| AW-T003 | S0 / WP-AW-00-02 | Probe provider installation and authentication | 4 | AW-T002 |
| AW-T004 | S0 / WP-AW-00-02 | Prove Codex New and exact Resume | 6 | AW-T003 |
| AW-T005 | S0 / WP-AW-00-03 | Probe scoped permissions and isolation | 7 | AW-T004 |
| AW-T006 | S0 / WP-AW-00-03 | Probe stop and launch uncertainty | 7 | AW-T005 |
| AW-T007 | S0 / WP-AW-00-04 | Probe contracts and usage semantics | 5 | AW-T004 |
| AW-T008 | S0 / WP-AW-00-04 | Probe manual report, artifact and queue recipe | 5 | AW-T007 |
| AW-T009 | S0 / WP-AW-00-05 | Probe Claude isolated-host installation and auth | 7 | AW-T004 |
| AW-T010 | S0 / WP-AW-00-05 | Probe Claude permission/session/cancellation | 7 | AW-T009 |
| AW-T011 | S0 / WP-AW-00-06 | Rehearse migration and validate backup fixture | 6 | AW-T006, AW-T008, AW-T010 |
| AW-T012 | S0 / WP-AW-00-06 | AW-Ready decision and re-estimation | 4 | AW-T011 |
| AW-T013 | S1 / WP-AW-01-01 | Implement AW schema gate and DB-A/B migrations | 9 | AW-T012 |
| AW-T014 | S1 / WP-AW-01-01 | Protected storage and core-safe initialization | 7 | AW-T013 |
| AW-T015 | S1 / WP-AW-01-02 | Implement versioned profiles and role definitions | 6 | AW-T014 |
| AW-T016 | S1 / WP-AW-01-02 | Capability registry and provider setup read model | 5 | AW-T015 |
| AW-T017 | S1 / WP-AW-01-03 | Implement effective policy resolution | 5 | AW-T014 |
| AW-T018 | S1 / WP-AW-01-03 | Reject Auto and enforce config boundary | 5 | AW-T017 |
| AW-T019 | S1 / WP-AW-01-04 | Implement assignment and single-stage lifecycle | 7 | AW-T016, AW-T018 |
| AW-T020 | S1 / WP-AW-01-04 | Implement deterministic PM candidate eligibility | 6 | AW-T019 |
| AW-T021 | S1 / WP-AW-01-05 | Implement role-aware context builder | 9 | AW-T020 |
| AW-T022 | S1 / WP-AW-01-05 | Implement prompt preview and export | 7 | AW-T021 |
| AW-T023 | S1 / WP-AW-01-06 | Implement manual and legacy report ingestion | 7 | AW-T022 |
| AW-T024 | S1 / WP-AW-01-06 | Link manual evidence and owner acceptance | 6 | AW-T023 |
| AW-T025 | S1 / WP-AW-01-07 | Build Manual UI and core navigation | 6 | AW-T024 |
| AW-T026 | S1 / WP-AW-01-07 | Manual dogfood and S1 gate | 4 | AW-T025 |
| AW-T027 | S2 / WP-AW-02-01 | Implement DB-C/D minimum runtime persistence | 9 | AW-T026 |
| AW-T028 | S2 / WP-AW-02-01 | Implement device authority and external fence | 7 | AW-T027 |
| AW-T029 | S2 / WP-AW-02-02 | Implement explicit grant and exact approval preview | 8 | AW-T028 |
| AW-T030 | S2 / WP-AW-02-02 | Implement deterministic dispatch gate | 8 | AW-T029 |
| AW-T031 | S2 / WP-AW-02-03 | Implement atomic claim and workspace reservation | 8 | AW-T030 |
| AW-T032 | S2 / WP-AW-02-03 | Implement minimum budget and durable launch marker | 8 | AW-T031 |
| AW-T033 | S2 / WP-AW-02-04 | Implement pinned Codex protocol adapter | 10 | AW-T032 |
| AW-T034 | S2 / WP-AW-02-04 | Implement validated New Session and turn start | 10 | AW-T033 |
| AW-T035 | S2 / WP-AW-02-05 | Implement event ingestion and verified run lifecycle | 10 | AW-T034 |
| AW-T036 | S2 / WP-AW-02-05 | Implement stop, watchdog and reconciliation | 10 | AW-T035 |
| AW-T037 | S2 / WP-AW-02-06 | Implement single-run report, permission and telemetry | 8 | AW-T036 |
| AW-T038 | S2 / WP-AW-02-06 | Verify real Codex safety and diagnostics | 8 | AW-T037 |
| AW-T039 | S2 / WP-AW-02-07 | Build approval, monitor and recovery UI | 7 | AW-T038 |
| AW-T040 | S2 / WP-AW-02-07 | Mixed-mode pilot and S2 gate | 5 | AW-T039 |
| AW-T041 | S3 / WP-AW-03-01 | Implement versioned role chain and stage dependencies | 6 | AW-T040 |
| AW-T042 | S3 / WP-AW-03-01 | Implement reassign and supersede history | 6 | AW-T041 |
| AW-T043 | S3 / WP-AW-03-02 | Implement artifact pin and drift validation | 8 | AW-T042 |
| AW-T044 | S3 / WP-AW-03-02 | Implement Review and Test result validation | 8 | AW-T043 |
| AW-T045 | S3 / WP-AW-03-03 | Implement handoff, rework and evidence invalidation | 8 | AW-T044 |
| AW-T046 | S3 / WP-AW-03-03 | Implement acceptance package and Core link | 8 | AW-T045 |
| AW-T047 | S3 / WP-AW-03-04 | Implement exact Resume identity and strategy | 6 | AW-T044 |
| AW-T048 | S3 / WP-AW-03-04 | Implement renewed context from confirmed checkpoint | 6 | AW-T047 |
| AW-T049 | S3 / WP-AW-03-05 | Implement full Human Takeover and next-draft policy | 7 | AW-T046, AW-T048 |
| AW-T050 | S3 / WP-AW-03-05 | Role chain UX and S3 gate | 5 | AW-T049 |
| AW-T051 | S4 / WP-AW-04-01 | Implement bounded queue grants and recipe validation | 10 | AW-T050 |
| AW-T052 | S4 / WP-AW-04-01 | Implement ordered scheduler and stop conditions | 10 | AW-T051 |
| AW-T053 | S4 / WP-AW-04-02 | Implement complete usage ledger and settlement | 8 | AW-T052 |
| AW-T054 | S4 / WP-AW-04-02 | Implement usage analytics read model and UI | 6 | AW-T053 |
| AW-T055 | S4 / WP-AW-04-03 | Implement Claude isolated SDK bridge and auth | 12 | AW-T050 |
| AW-T056 | S4 / WP-AW-04-03 | Implement Claude execution, cancellation and provider gate | 12 | AW-T055 |
| AW-T057 | S4 / WP-AW-04-04 | Exercise concurrency and queue recovery faults | 9 | AW-T054, AW-T056 |
| AW-T058 | S4 / WP-AW-04-04 | Validate controlled multi-run and isolation limits | 7 | AW-T057 |
| AW-T059 | S4 / WP-AW-04-05 | Build bounded queue approval and continuation UX | 6 | AW-T058 |
| AW-T060 | S4 / WP-AW-04-05 | Run production-path queue pilot and S4 gate | 6 | AW-T059 |
| AW-T061 | S5 / WP-AW-05-01 | Implement structured AI PM proposal path | 8 | AW-T060 |
| AW-T062 | S5 / WP-AW-05-01 | Implement PM report synthesis and review UI | 6 | AW-T061 |
| AW-T063 | S5 / WP-AW-05-02 | Integrate Agent views with Core navigation and tray | 8 | AW-T060 |
| AW-T064 | S5 / WP-AW-05-02 | Integrate forecast/progress continuity and analytics | 6 | AW-T063 |
| AW-T065 | S5 / WP-AW-05-03 | Implement verified installer and migration/backup flow | 10 | AW-T064 |
| AW-T066 | S5 / WP-AW-05-03 | Verify restore fence, sync allowlist and rollback drill | 8 | AW-T065 |
| AW-T067 | S5 / WP-AW-05-04 | Execute full Core and AW regression/security suite | 12 | AW-T062, AW-T066 |
| AW-T068 | S5 / WP-AW-05-04 | Execute performance, accessibility and operational tests | 12 | AW-T067 |
| AW-T069 | S5 / WP-AW-05-05 | Mixed-mode dogfood and owner UAT | 7 | AW-T068 |
| AW-T070 | S5 / WP-AW-05-05 | Package release and operational handover | 5 | AW-T069 |

## 5. Task specifications

### S0 — Compatibility & Technical Spike
Gate: AW-Ready · 70h base · Evidence & approved backlog; no real production run.

#### AW-T001 — Compare accepted v1.0 binary and compatibility matrix

**Work package:** WP-AW-00-01 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** None | **Required prior gate:** G-M6

**Objective / scope:** Đối chiếu C01–C23 với code, executable, schema và test evidence thực tế; ghi từng disposition Keep/Clarify/CR/Later

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-03, AWA-04, AWA-17, AWA-23. **UI:** AW-UI-01, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-03, AWA-04, AWA-17, AWA-23 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Compatibility / change review:** C01, C02, C03, C04, C05, C06, C07, C08, C09, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19, C20, C21, C22, C23.

**Expected outputs:** Spike/decision evidence cho Compare accepted v1.0 binary and compatibility matrix ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- 23 mục có evidence, owner, gap và task v1.0 liên quan; thiếu release G-M6 thì BLOCKED
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-22.
- Candidate integration: None specific.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T002 — Resolve compatibility change requests and capture fixtures

**Work package:** WP-AW-00-01 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T001 | **Required prior gate:** G-M6

**Objective / scope:** Đối chiếu CR-C01–08, tạo bản fixture v1.0 đã khử dữ liệu nhạy cảm, ghi quyết định owner và hash

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-03, AWA-04, AWA-17, AWA-23. **UI:** AW-UI-01, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-03, AWA-04, AWA-17, AWA-23 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Compatibility / change review:** CR-C01, CR-C02, CR-C03, CR-C04, CR-C05, CR-C06, CR-C07, CR-C08.

**Expected outputs:** Spike/decision evidence cho Resolve compatibility change requests and capture fixtures ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Mỗi CR có quyết định hoặc blocker; fixture có UUID, baseline, session, report, outbox; không sửa baseline ngầm
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-22.
- Candidate integration: None specific.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T003 — Probe provider installation and authentication

**Work package:** WP-AW-00-02 | **Estimate:** 4h | **Status:** NOT_STARTED | **Dependencies:** AW-T002 | **Required prior gate:** G-M6

**Objective / scope:** SP-01: kiểm tra binary/version/auth, pin protocol, điều khoản và route thanh toán trên Windows

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-038, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-11. **Architecture:** AWA-07, AWA-20. **UI:** AW-UI-02.

**Input context:** ROADMAP.md §5 / WP-AW-00-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-038, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-11 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-20 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-01.

**Expected outputs:** Spike/decision evidence cho Probe provider installation and authentication ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không log credential; native login và API tách biệt; unsupported version/auth -> managed disabled
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-15.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-06, AW-IT-08, AW-IT-09, AW-IT-58.
- Candidate upgrade: None specific.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T004 — Prove Codex New and exact Resume

**Work package:** WP-AW-00-02 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T003 | **Required prior gate:** G-M6

**Objective / scope:** SP-02/03: disposable read-only repo, tạo thread/turn, lưu ID và thử Resume sai ID

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-038, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-11. **Architecture:** AWA-07, AWA-20. **UI:** AW-UI-02.

**Input context:** ROADMAP.md §5 / WP-AW-00-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-038, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-11 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-20 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-02, SP-03.

**Expected outputs:** Spike/decision evidence cho Prove Codex New and exact Resume ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Có raw event đã redacted, correlation chính xác; wrong ID không tạo turn mới; kết quả chưa chứng minh production readiness
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-15.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-06, AW-IT-08, AW-IT-09, AW-IT-58.
- Candidate upgrade: None specific.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T005 — Probe scoped permissions and isolation

**Work package:** WP-AW-00-03 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T004 | **Required prior gate:** G-M6

**Objective / scope:** SP-04/05/06: thử sentinel ngoài root, junction, network, credential, child tool và permission request

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24. **Architecture:** AWA-09, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-04, SP-05, SP-06.

**Expected outputs:** Spike/decision evidence cho Probe scoped permissions and isolation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Các deny bắt buộc được chứng minh trên môi trường được phép; không dùng bypass; nếu fail khóa managed
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-08, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21.
- Candidate integration: AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-53, AW-IT-60.
- Candidate upgrade: AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T006 — Probe stop and launch uncertainty

**Work package:** WP-AW-00-03 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T005 | **Required prior gate:** G-M6

**Objective / scope:** SP-07: kill/crash tại trước/sau marker, start, observe và cancel; kiểm tra external fence trên Windows

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24. **Architecture:** AWA-09, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-07.

**Expected outputs:** Spike/decision evidence cho Probe stop and launch uncertainty ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Ghi terminal proof hoặc Unknown giữ reservation; không khởi chạy trùng; ghi limitation và stop latency
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-08, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21.
- Candidate integration: AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-53, AW-IT-60.
- Candidate upgrade: AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T007 — Probe contracts and usage semantics

**Work package:** WP-AW-00-04 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T004 | **Required prior gate:** G-M6

**Objective / scope:** SP-08/09: malformed/duplicate/oversized events, counters và billing quality; chạy offline validator

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-060. **Workflow:** AW-WF-06, AW-WF-10, AW-WF-13, AW-WF-20. **Architecture:** AWA-08, AWA-14, AWA-15. **UI:** AW-UI-05, AW-UI-10, AW-UI-12.

**Input context:** ROADMAP.md §5 / WP-AW-00-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-06, AW-WF-10, AW-WF-13, AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14, AWA-15 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-08, SP-09.

**Expected outputs:** Spike/decision evidence cho Probe contracts and usage semantics ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Counter không double count; Unknown không thành 0; hard cap chưa chứng minh phải disabled; lưu output giới hạn
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-16, AW-AT-19, AW-AT-25.
- Candidate integration: AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50.
- Candidate upgrade: AW-UP-T05, AW-UP-T30, AW-UP-T31.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T42, AW-UX-T43, AW-UX-T54, AW-UX-T58.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T008 — Probe manual report, artifact and queue recipe

**Work package:** WP-AW-00-04 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T007 | **Required prior gate:** G-M6

**Objective / scope:** SP-11/12: mapping V1/AW report, drift và bounded recipe prototype

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-060. **Workflow:** AW-WF-06, AW-WF-10, AW-WF-13, AW-WF-20. **Architecture:** AWA-08, AWA-14, AWA-15. **UI:** AW-UI-05, AW-UI-10, AW-UI-12.

**Input context:** ROADMAP.md §5 / WP-AW-00-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-06, AW-WF-10, AW-WF-13, AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14, AWA-15 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-11, SP-12.

**Expected outputs:** Spike/decision evidence cho Probe manual report, artifact and queue recipe ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không tạo run giả; B chờ A accepted; recipe không mở scope; chỉ feasibility, chưa production queue
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-16, AW-AT-19, AW-AT-25.
- Candidate integration: AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50.
- Candidate upgrade: AW-UP-T05, AW-UP-T30, AW-UP-T31.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T42, AW-UX-T43, AW-UX-T54, AW-UX-T58.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T009 — Probe Claude isolated-host installation and auth

**Work package:** WP-AW-00-05 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T004 | **Required prior gate:** G-M6

**Objective / scope:** SP-10: dựng WSL2 hoặc isolated host disposable, pin SDK/bridge và route auth riêng

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-12, AW-WF-24. **Architecture:** AWA-07, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-02, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-12, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-10.

**Expected outputs:** Spike/decision evidence cho Probe Claude isolated-host installation and auth ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Ghi version/terms và interop; Windows native Manual; không tự chuyển API billing
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-08, AW-AT-15, AW-AT-20.
- Candidate integration: AW-IT-28, AW-IT-29, AW-IT-60.
- Candidate upgrade: AW-UP-T23, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T010 — Probe Claude permission/session/cancellation

**Work package:** WP-AW-00-05 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T009 | **Required prior gate:** G-M6

**Objective / scope:** SP-10: kiểm thử exact identity, filesystem/network denial, stop/child và unknown recovery

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-12, AW-WF-24. **Architecture:** AWA-07, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-02, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-12, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Spike references:** SP-10.

**Expected outputs:** Spike/decision evidence cho Probe Claude permission/session/cancellation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Bằng chứng riêng Claude, fail closed nếu không đủ; không kế thừa kết quả Codex
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-08, AW-AT-15, AW-AT-20.
- Candidate integration: AW-IT-28, AW-IT-29, AW-IT-60.
- Candidate upgrade: AW-UP-T23, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T011 — Rehearse migration and validate backup fixture

**Work package:** WP-AW-00-06 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T006, AW-T008, AW-T010 | **Required prior gate:** G-M6

**Objective / scope:** Chạy SQL tham chiếu và thử migration trên bản sao schema v1.0 thực tế; backup/restore và parity

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-17, AWA-20, AWA-23. **UI:** AW-UI-01, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-17, AWA-20, AWA-23 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Spike/decision evidence cho Rehearse migration and validate backup fixture ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Core rows/weights/outbox giữ nguyên; không tạo grant/run; rollback thử lỗi; ghi chênh lệch EF/STRICT
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-56.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T012 — AW-Ready decision and re-estimation

**Work package:** WP-AW-00-06 | **Estimate:** 4h | **Status:** NOT_STARTED | **Dependencies:** AW-T011 | **Required prior gate:** G-M6

**Objective / scope:** Tổng hợp SP-01–12, CR, rủi ro và scope; trình owner quyết định go/no-go

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ thử nghiệm disposable/được cấp quyền; không dùng production data/runtime hoặc credential thật trong fixture/log.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-17, AWA-20, AWA-23. **UI:** AW-UI-01, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-00-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-17, AWA-20, AWA-23 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Compatibility / change review:** C01, C02, C03, C04, C05, C06, C07, C08, C09, C10, C11, C12, C13, C14, C15, C16, C17, C18, C19, C20, C21, C22, C23, CR-C01, CR-C02, CR-C03, CR-C04, CR-C05, CR-C06, CR-C07, CR-C08.

**Spike references:** SP-01, SP-02, SP-03, SP-04, SP-05, SP-06, SP-07, SP-08, SP-09, SP-10, SP-11, SP-12.

**Expected outputs:** Spike/decision evidence cho AW-Ready decision and re-estimation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Có gate receipt AW-Ready, version pin, scope và estimate revision; provider chưa đạt không tự pass
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-56.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** AW-Ready — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

### S1 — Manual Agent Workspace
Gate: G-AW-S1 · 89h base · Manual usable independently; no managed runtime.

#### AW-T013 — Implement AW schema gate and DB-A/B migrations

**Work package:** WP-AW-01-01 | **Estimate:** 9h | **Status:** NOT_STARTED | **Dependencies:** AW-T012 | **Required prior gate:** AW-Ready

**Objective / scope:** Bổ sung EF mapping cấu hình, profile, workspace, artifact, chain/context theo FK order; feature flags off

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-062.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-005, AW-BR-007, AW-BR-008, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-13, AWA-17. **UI:** AW-UI-01, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-01-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-005, AW-BR-007, AW-BR-008, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-13, AWA-17 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement AW schema gate and DB-A/B migrations ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- So sánh SQL reference, FK/integrity; old binary prewrite guard và rollback trên fixture; Core schema/rows không đổi
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-22, AW-AT-24.
- Candidate integration: AW-IT-54, AW-IT-55.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T19.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T56, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T014 — Protected storage and core-safe initialization

**Work package:** WP-AW-01-01 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T013 | **Required prior gate:** AW-Ready

**Objective / scope:** Protected blob reference, DPAPI/ACL, schema/feature gate, composition root và DI tests

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-005, AW-BR-007, AW-BR-008, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-23. **Architecture:** AWA-13, AWA-17. **UI:** AW-UI-01, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-01-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-005, AW-BR-007, AW-BR-008, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-13, AWA-17 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Protected storage and core-safe initialization ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không lưu raw secret, orphan blob được xử lý; startup offline chạy Core; runtime disabled, no grant seed
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-22, AW-AT-24.
- Candidate integration: AW-IT-54, AW-IT-55.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T19.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T56, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T015 — Implement versioned profiles and role definitions

**Work package:** WP-AW-01-02 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T014 | **Required prior gate:** AW-Ready

**Objective / scope:** Profile CRUD/archive, immutable revision, role template/prefs và allowed scope; không execution

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-001, AW-FR-002, AW-FR-005.
**Rules:** AW-BR-002, AW-BR-005, AW-BR-015, AW-BR-016, AW-BR-060. **Workflow:** AW-WF-02. **Architecture:** AWA-05, AWA-07. **UI:** AW-UI-02.

**Input context:** ROADMAP.md §5 / WP-AW-01-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-002, AW-BR-005, AW-BR-015, AW-BR-016, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-07 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement versioned profiles and role definitions ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Hai profile cùng provider độc lập; archive chặn assignment mới, giữ history; PM không có launch port
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-26.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-58.
- Candidate upgrade: AW-UP-T23, AW-UP-T32, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T016 — Capability registry and provider setup read model

**Work package:** WP-AW-01-02 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T015 | **Required prior gate:** AW-Ready

**Objective / scope:** Lưu capability snapshot, version/auth/quality reason, local credential reference; Manual không cần binary

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-003.
**Rules:** AW-BR-002, AW-BR-005, AW-BR-015, AW-BR-016, AW-BR-060. **Workflow:** AW-WF-02. **Architecture:** AWA-05, AWA-07. **UI:** AW-UI-02.

**Input context:** ROADMAP.md §5 / WP-AW-01-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-002, AW-BR-005, AW-BR-015, AW-BR-016, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-07 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Capability registry and provider setup read model ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Unknown capability không được verified; thay version invalidates snapshot; UI không hiện credential
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-26.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-58.
- Candidate upgrade: AW-UP-T23, AW-UP-T32, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T017 — Implement effective policy resolution

**Work package:** WP-AW-01-03 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T014 | **Required prior gate:** AW-Ready

**Objective / scope:** Resolver mode/policy/strategy theo task > project > global, revision và invalidation

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-006, AW-FR-007.
**Rules:** AW-BR-008, AW-BR-009, AW-BR-010, AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-057. **Workflow:** AW-WF-03, AW-WF-16. **Architecture:** AWA-06, AWA-08. **UI:** AW-UI-03.

**Input context:** ROADMAP.md §5 / WP-AW-01-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-008, AW-BR-009, AW-BR-010, AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-03, AW-WF-16 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement effective policy resolution ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Global Manual; Inherit đúng từng field; sibling override giữ nguyên; mode đổi không launch
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-03, AW-AT-04.
- Candidate integration: AW-IT-02, AW-IT-03.
- Candidate upgrade: AW-UP-T20, AW-UP-T21, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T60.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T018 — Reject Auto and enforce config boundary

**Work package:** WP-AW-01-03 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T017 | **Required prior gate:** AW-Ready

**Objective / scope:** Typed commands/import/load validation, quarantine invalid persisted config, task fence change

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-011.
**Rules:** AW-BR-008, AW-BR-009, AW-BR-010, AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-057. **Workflow:** AW-WF-03, AW-WF-16. **Architecture:** AWA-06, AWA-08. **UI:** AW-UI-03.

**Input context:** ROADMAP.md §5 / WP-AW-01-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-008, AW-BR-009, AW-BR-010, AW-BR-011, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-015, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-03, AW-WF-16 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Reject Auto and enforce config boundary ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Auto/unknown từ mọi path bị reject; audit reason; no fallback SemiAuto; chưa bật runtime
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-03, AW-AT-04.
- Candidate integration: AW-IT-02, AW-IT-03.
- Candidate upgrade: AW-UP-T20, AW-UP-T21, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T60.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T019 — Implement assignment and single-stage lifecycle

**Work package:** WP-AW-01-04 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T016, AW-T018 | **Required prior gate:** AW-Ready

**Objective / scope:** Stable UUID, finite single-stage chain, generation/revision, assignment transitions và board query

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-004, AW-FR-013, AW-FR-015.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-017, AW-BR-018, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022. **Workflow:** AW-WF-04, AW-WF-05. **Architecture:** AWA-05, AWA-06, AWA-08. **UI:** AW-UI-04.

**Input context:** ROADMAP.md §5 / WP-AW-01-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-017, AW-BR-018, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022 ; USER_WORKFLOW_DELTA.md: AW-WF-04, AW-WF-05 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement assignment and single-stage lifecycle ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không tạo duplicate task; invalid transition/cycle reject; profile archive history giữ nguyên
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-26.
- Candidate integration: AW-IT-14.
- Candidate upgrade: AW-UP-T03, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T11, AW-UX-T12, AW-UX-T13.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T020 — Implement deterministic PM candidate eligibility

**Work package:** WP-AW-01-04 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T019 | **Required prior gate:** AW-Ready

**Objective / scope:** Dùng priority/readiness/DAG/WIP của Core, candidate reason và snapshot

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-014.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-017, AW-BR-018, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022. **Workflow:** AW-WF-04, AW-WF-05. **Architecture:** AWA-05, AWA-06, AWA-08. **UI:** AW-UI-04.

**Input context:** ROADMAP.md §5 / WP-AW-01-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-017, AW-BR-018, AW-BR-019, AW-BR-020, AW-BR-021, AW-BR-022 ; USER_WORKFLOW_DELTA.md: AW-WF-04, AW-WF-05 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement deterministic PM candidate eligibility ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Task blocked/dependency reopen không eligible; tie-break Core unchanged; không tự start task
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-26.
- Candidate integration: AW-IT-14.
- Candidate upgrade: AW-UP-T03, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T11, AW-UX-T12, AW-UX-T13.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T021 — Implement role-aware context builder

**Work package:** WP-AW-01-05 | **Estimate:** 9h | **Status:** NOT_STARTED | **Dependencies:** AW-T020 | **Required prior gate:** AW-Ready

**Objective / scope:** Task snapshot mandatory scope/AC/dependency, source allowlist, checkpoint, pin revision, dedup và budget

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-018, AW-FR-019, AW-FR-023.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-060. **Workflow:** AW-WF-06. **Architecture:** AWA-08, AWA-14. **UI:** AW-UI-05.

**Input context:** ROADMAP.md §5 / WP-AW-01-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-06 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement role-aware context builder ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Thiếu mandatory thì block; unrelated file chỉ valid khi chứng minh; không đọc secret/full history mặc định
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-07, AW-AT-24.
- Candidate integration: AW-IT-11, AW-IT-12.
- Candidate upgrade: AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T022 — Implement prompt preview and export

**Work package:** WP-AW-01-05 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T021 | **Required prior gate:** AW-Ready

**Objective / scope:** Template revision, renderer, immutable packet hash, redacted preview, copy/export V1/AW

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-020, AW-FR-021, AW-FR-022.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-060. **Workflow:** AW-WF-06. **Architecture:** AWA-08, AWA-14. **UI:** AW-UI-05.

**Input context:** ROADMAP.md §5 / WP-AW-01-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-06 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement prompt preview and export ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Edit sinh revision mới; preview khớp bytes export; token estimate label; không gửi provider trong Manual
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-07, AW-AT-24.
- Candidate integration: AW-IT-11, AW-IT-12.
- Candidate upgrade: AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T023 — Implement manual and legacy report ingestion

**Work package:** WP-AW-01-06 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T022 | **Required prior gate:** AW-Ready

**Objective / scope:** V1/AW parser, dedup/quarantine, standalone mapping và manual observation source

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** AW-FR-008, AW-FR-045.
**Rules:** AW-BR-001, AW-BR-003, AW-BR-004, AW-BR-011, AW-BR-050, AW-BR-054, AW-BR-060. **Workflow:** AW-WF-07, AW-WF-13, AW-WF-15. **Architecture:** AWA-14. **UI:** AW-UI-10, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-01-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-003, AW-BR-004, AW-BR-011, AW-BR-050, AW-BR-054, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-07, AW-WF-13, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement manual and legacy report ingestion ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Same ID/hash idempotent; different hash conflict; không synthetic repo/run; report không thực thi command
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-16, AW-AT-22.
- Candidate integration: AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-57.
- Candidate upgrade: AW-UP-T05, AW-UP-T29, AW-UP-T30, AW-UP-T31.
- Candidate UX (surface-linked): AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T024 — Link manual evidence and owner acceptance

**Work package:** WP-AW-01-06 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T023 | **Required prior gate:** AW-Ready

**Objective / scope:** Core inbox, checkpoint proposal, evidence/AC review, owner command acceptance và audit

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-003, AW-BR-004, AW-BR-011, AW-BR-050, AW-BR-054, AW-BR-060. **Workflow:** AW-WF-07, AW-WF-13, AW-WF-15. **Architecture:** AWA-14. **UI:** AW-UI-10, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-01-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-003, AW-BR-004, AW-BR-011, AW-BR-050, AW-BR-054, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-07, AW-WF-13, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Link manual evidence and owner acceptance ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không known FAIL/NOT_RUN/stale được accept; task weight chỉ cập nhật sau Core acceptance; không fake agent time
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-16, AW-AT-22.
- Candidate integration: AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-57.
- Candidate upgrade: AW-UP-T05, AW-UP-T29, AW-UP-T30, AW-UP-T31.
- Candidate UX (surface-linked): AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T025 — Build Manual UI and core navigation

**Work package:** WP-AW-01-07 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T024 | **Required prior gate:** AW-Ready

**Objective / scope:** AW manual screens, task detail/inbox/Resume routes, accessible settings, mode source và error actions

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-008, AW-BR-011, AW-BR-059. **Workflow:** AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-15, AW-WF-22. **Architecture:** AWA-18, AWA-21. **UI:** AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-04, AW-UI-05, AW-UI-10, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-01-07 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-008, AW-BR-011, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-15, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Build Manual UI and core navigation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Copy/export/import dùng typed commands; Auto ẩn; keyboard/DPI; offline core và Manual usable
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-03, AW-AT-04, AW-AT-16, AW-AT-22, AW-AT-24, AW-AT-26.
- Candidate integration: AW-IT-02, AW-IT-03, AW-IT-36, AW-IT-41, AW-IT-56.
- Candidate upgrade: AW-UP-T19, AW-UP-T31, AW-UP-T32, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41, AW-UX-T52, AW-UX-T54, AW-UX-T56, AW-UX-T60.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T026 — Manual dogfood and S1 gate

**Work package:** WP-AW-01-07 | **Estimate:** 4h | **Status:** NOT_STARTED | **Dependencies:** AW-T025 | **Required prior gate:** AW-Ready

**Objective / scope:** Chạy regression manual, profile archive, upgrade fixture; ghi tối thiểu 3 ngày làm việc dogfood và owner sign-off

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không launch/resume managed Agent; không tạo runtime authority.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-008, AW-BR-011, AW-BR-059. **Workflow:** AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-15, AW-WF-22. **Architecture:** AWA-18, AWA-21. **UI:** AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-04, AW-UI-05, AW-UI-10, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-01-07 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-008, AW-BR-011, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-15, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Manual dogfood and S1 gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Không managed launch; mandatory cases pass; elapsed dogfood riêng; G-AW-S1 chỉ owner accept
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-03, AW-AT-04, AW-AT-16, AW-AT-22, AW-AT-24, AW-AT-26.
- Candidate integration: AW-IT-02, AW-IT-03, AW-IT-36, AW-IT-41, AW-IT-56.
- Candidate upgrade: AW-UP-T19, AW-UP-T31, AW-UP-T32, AW-UP-T33.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41, AW-UX-T52, AW-UX-T54, AW-UX-T56, AW-UX-T60.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** G-AW-S1 — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

### S2 — Managed Single Dispatch
Gate: G-AW-S2 · 116h base · One verified Codex managed run; safe mixed mode.

#### AW-T027 — Implement DB-C/D minimum runtime persistence

**Work package:** WP-AW-02-01 | **Estimate:** 9h | **Status:** NOT_STARTED | **Dependencies:** AW-T026 | **Required prior gate:** G-AW-S1

**Objective / scope:** FK-ordered tables cho intent/grant/session/run/event/control/lease/budget/recovery, migration và single writer

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-061.
**Rules:** AW-BR-002, AW-BR-006, AW-BR-007, AW-BR-009, AW-BR-014, AW-BR-045, AW-BR-057, AW-BR-060. **Workflow:** AW-WF-18, AW-WF-19, AW-WF-23. **Architecture:** AWA-09, AWA-12, AWA-13, AWA-17. **UI:** AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-002, AW-BR-006, AW-BR-007, AW-BR-009, AW-BR-014, AW-BR-045, AW-BR-057, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-18, AW-WF-19, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-12, AWA-13, AWA-17 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement DB-C/D minimum runtime persistence ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Migrations dependency đúng; constraint duplicate/Unknown; actual EF parity; không active rows seed
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-60.
- Candidate upgrade: AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T25, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T028 — Implement device authority and external fence

**Work package:** WP-AW-02-01 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T027 | **Required prior gate:** G-AW-S1

**Objective / scope:** Local designated device, epoch ngoài backup, scoped generation, stop latch, startup reconcile

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-002, AW-BR-006, AW-BR-007, AW-BR-009, AW-BR-014, AW-BR-045, AW-BR-057, AW-BR-060. **Workflow:** AW-WF-18, AW-WF-19, AW-WF-23. **Architecture:** AWA-09, AWA-12, AWA-13, AWA-17. **UI:** AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-002, AW-BR-006, AW-BR-007, AW-BR-009, AW-BR-014, AW-BR-045, AW-BR-057, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-18, AW-WF-19, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-12, AWA-13, AWA-17 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement device authority and external fence ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Restore/restart/sync không grant; mismatch hoặc missing fence fail closed; fence durability tested
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-60.
- Candidate upgrade: AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T25, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T029 — Implement explicit grant and exact approval preview

**Work package:** WP-AW-02-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T028 | **Required prior gate:** G-AW-S1

**Objective / scope:** Owner typed command, immutable intent/member snapshot, device/epoch, expiry/attempt/runtime, paths/permission

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-025, AW-FR-026, AW-FR-029.
**Rules:** AW-BR-003, AW-BR-005, AW-BR-021, AW-BR-025, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-055. **Workflow:** AW-WF-08, AW-WF-12, AW-WF-18. **Architecture:** AWA-06, AWA-08, AWA-09. **UI:** AW-UI-06.

**Input context:** ROADMAP.md §5 / WP-AW-02-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-005, AW-BR-021, AW-BR-025, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-055 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-12, AW-WF-18 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08, AWA-09 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement explicit grant and exact approval preview ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Hash preview binds reviewed bytes; finite caps required; revoke/expiry exclusive; AI/report cannot approve
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-07, AW-AT-08, AW-AT-10.
- Candidate integration: AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-26, AW-IT-50.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T51, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T030 — Implement deterministic dispatch gate

**Work package:** WP-AW-02-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T029 | **Required prior gate:** G-AW-S1

**Objective / scope:** Revalidate readiness, WIP, context, scope, provider, isolation, budgets, local authority; ordered reasons

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-028, AW-FR-030.
**Rules:** AW-BR-003, AW-BR-005, AW-BR-021, AW-BR-025, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-055. **Workflow:** AW-WF-08, AW-WF-12, AW-WF-18. **Architecture:** AWA-06, AWA-08, AWA-09. **UI:** AW-UI-06.

**Input context:** ROADMAP.md §5 / WP-AW-02-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-005, AW-BR-021, AW-BR-025, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-055 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-12, AW-WF-18 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08, AWA-09 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement deterministic dispatch gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Fresh snapshot required; stale or unsupported hard cap blocked; core start only explicit owner; no bypass
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-07, AW-AT-08, AW-AT-10.
- Candidate integration: AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-26, AW-IT-50.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T51, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T031 — Implement atomic claim and workspace reservation

**Work package:** WP-AW-02-03 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T030 | **Required prior gate:** G-AW-S1

**Objective / scope:** Single writer TX05, unique intent/run and canonical root lease, slot and budget reservation

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-039, AW-FR-044, AW-FR-059.
**Rules:** AW-BR-006, AW-BR-014, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-048, AW-BR-049. **Workflow:** AW-WF-08, AW-WF-19, AW-WF-20. **Architecture:** AWA-09, AWA-10, AWA-13, AWA-15. **UI:** AW-UI-07, AW-UI-12, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-006, AW-BR-014, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-048, AW-BR-049 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-19, AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-13, AWA-15 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement atomic claim and workspace reservation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Concurrent claims only one winner; rollback all on failure; overlapping alias paths rejected; Unknown retains slot/lease
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-17, AW-AT-19, AW-AT-20.
- Candidate integration: AW-IT-10, AW-IT-13, AW-IT-16, AW-IT-22, AW-IT-50, AW-IT-51.
- Candidate upgrade: AW-UP-T18, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T57, AW-UX-T58, AW-UX-T61, AW-UX-T62, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T032 — Implement minimum budget and durable launch marker

**Work package:** WP-AW-02-03 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T031 | **Required prior gate:** G-AW-S1

**Objective / scope:** Finite attempts/wall cap, reservation accounting, TX06 marker, final fence recheck, no blind retry

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-058.
**Rules:** AW-BR-006, AW-BR-014, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-048, AW-BR-049. **Workflow:** AW-WF-08, AW-WF-19, AW-WF-20. **Architecture:** AWA-09, AWA-10, AWA-13, AWA-15. **UI:** AW-UI-07, AW-UI-12, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-006, AW-BR-014, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-048, AW-BR-049 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-19, AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-13, AWA-15 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement minimum budget and durable launch marker ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Insufficient cap/unsupported hard cap deny; crash after marker -> Unknown; no external call inside DB transaction
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-17, AW-AT-19, AW-AT-20.
- Candidate integration: AW-IT-10, AW-IT-13, AW-IT-16, AW-IT-22, AW-IT-50, AW-IT-51.
- Candidate upgrade: AW-UP-T18, AW-UP-T24.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T57, AW-UX-T58, AW-UX-T61, AW-UX-T62, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T033 — Implement pinned Codex protocol adapter

**Work package:** WP-AW-02-04 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T032 | **Required prior gate:** G-AW-S1

**Objective / scope:** C# stdio transport, schema/version lock, bounded JSON-RPC correlation and native auth route; fakes

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-031.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-030, AW-BR-036, AW-BR-038, AW-BR-060. **Workflow:** AW-WF-08, AW-WF-11, AW-WF-12. **Architecture:** AWA-07, AWA-09, AWA-16. **UI:** AW-UI-08.

**Input context:** ROADMAP.md §5 / WP-AW-02-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-030, AW-BR-036, AW-BR-038, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-11, AW-WF-12 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-09, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement pinned Codex protocol adapter ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Malformed/unknown protocol fail closed; stdout/stderr separate, no shell interpolation/secret leaks
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-17.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-06, AW-IT-07, AW-IT-58.
- Candidate upgrade: AW-UP-T23, AW-UP-T24, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T53.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T034 — Implement validated New Session and turn start

**Work package:** WP-AW-02-04 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T033 | **Required prior gate:** G-AW-S1

**Objective / scope:** Use validated launch ticket, actual thread/start and turn/start correlation, allowed workspace, observe start receipt

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-032.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-030, AW-BR-036, AW-BR-038, AW-BR-060. **Workflow:** AW-WF-08, AW-WF-11, AW-WF-12. **Architecture:** AWA-07, AWA-09, AWA-16. **UI:** AW-UI-08.

**Input context:** ROADMAP.md §5 / WP-AW-02-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-030, AW-BR-036, AW-BR-038, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-11, AW-WF-12 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-09, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement validated New Session and turn start ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No Running from receipt alone; no duplicate turn on uncertainty; real provider calls only authorized disposable pilot
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-17.
- Candidate integration: AW-IT-01, AW-IT-04, AW-IT-06, AW-IT-07, AW-IT-58.
- Candidate upgrade: AW-UP-T23, AW-UP-T24, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T53.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T035 — Implement event ingestion and verified run lifecycle

**Work package:** WP-AW-02-05 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T034 | **Required prior gate:** G-AW-S1

**Objective / scope:** Bounded event pump, normalized observation, dedup, late event rules, session/process identity and read model

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-034, AW-FR-038.
**Rules:** AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-061. **Workflow:** AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24. **Architecture:** AWA-09, AWA-11, AWA-12, AWA-16. **UI:** AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-11, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement event ingestion and verified run lifecycle ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Out-of-order events don't regress terminal; Unknown distinct from failed; Core UI responsive under flood
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-17, AW-AT-18, AW-AT-20, AW-AT-21, AW-AT-24.
- Candidate integration: AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-53, AW-IT-60.
- Candidate upgrade: AW-UP-T17, AW-UP-T18, AW-UP-T22.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T036 — Implement stop, watchdog and reconciliation

**Work package:** WP-AW-02-05 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T035 | **Required prior gate:** G-AW-S1

**Objective / scope:** Emergency stop/revoke, correlated cancel/owned process tree, startup recovery, lease release proof and isolation

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-035, AW-FR-036.
**Rules:** AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-061. **Workflow:** AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24. **Architecture:** AWA-09, AWA-11, AWA-12, AWA-16. **UI:** AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-12, AW-WF-18, AW-WF-19, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-11, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement stop, watchdog and reconciliation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Stop request not terminal; crash preserves reservations; no retry or auto rollback; sentinel tests fail closed
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-17, AW-AT-18, AW-AT-20, AW-AT-21, AW-AT-24.
- Candidate integration: AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-53, AW-IT-60.
- Candidate upgrade: AW-UP-T17, AW-UP-T18, AW-UP-T22.
- Candidate UX (surface-linked): AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T037 — Implement single-run report, permission and telemetry

**Work package:** WP-AW-02-06 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T036 | **Required prior gate:** G-AW-S1

**Objective / scope:** Normalize structured output, exact permission response, report validation, usage quality and protected logs

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-009, AW-FR-037, AW-FR-040, AW-FR-057.
**Rules:** AW-BR-005, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-039, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-055, AW-BR-060. **Workflow:** AW-WF-08, AW-WF-12, AW-WF-13, AW-WF-20, AW-WF-24. **Architecture:** AWA-14, AWA-15, AWA-16, AWA-19. **UI:** AW-UI-06, AW-UI-08, AW-UI-12, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-02-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-039, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-055, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-12, AW-WF-13, AW-WF-20, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-14, AWA-15, AWA-16, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement single-run report, permission and telemetry ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Out-of-scope permission denied; no report commands; Unknown usage nonzero semantics; SingleTask stops after one
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-10, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20.
- Candidate integration: AW-IT-05, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-42, AW-IT-48, AW-IT-49, AW-IT-50.
- Candidate upgrade: AW-UP-T24, AW-UP-T30, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T42, AW-UX-T43, AW-UX-T49, AW-UX-T50, AW-UX-T51, AW-UX-T53, AW-UX-T58, AW-UX-T59, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T038 — Verify real Codex safety and diagnostics

**Work package:** WP-AW-02-06 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T037 | **Required prior gate:** G-AW-S1

**Objective / scope:** Windows disposable pilot: fault injection, sentinels, cap enforcement, bounded logs and correlation evidence

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-060, AW-FR-063.
**Rules:** AW-BR-005, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-039, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-055, AW-BR-060. **Workflow:** AW-WF-08, AW-WF-12, AW-WF-13, AW-WF-20, AW-WF-24. **Architecture:** AWA-14, AWA-15, AWA-16, AWA-19. **UI:** AW-UI-06, AW-UI-08, AW-UI-12, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-02-06 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-039, AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-050, AW-BR-055, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-12, AW-WF-13, AW-WF-20, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-14, AWA-15, AWA-16, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Verify real Codex safety and diagnostics ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No unauthorized dispatch; actual cancellation or Unknown; redacted diagnostics; provider disabled on any mandatory failure
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-10, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20.
- Candidate integration: AW-IT-05, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-42, AW-IT-48, AW-IT-49, AW-IT-50.
- Candidate upgrade: AW-UP-T24, AW-UP-T30, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T42, AW-UX-T43, AW-UX-T49, AW-UX-T50, AW-UX-T51, AW-UX-T53, AW-UX-T58, AW-UX-T59, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T039 — Build approval, monitor and recovery UI

**Work package:** WP-AW-02-07 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T038 | **Required prior gate:** G-AW-S1

**Objective / scope:** Preview/approve, reason codes, live events, pause/stop and safe mode switch controls

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-010.
**Rules:** AW-BR-007, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-044, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-059. **Workflow:** AW-WF-08, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19. **Architecture:** AWA-18, AWA-21. **UI:** AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-08, AW-UI-11, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-07 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-007, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-044, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Build approval, monitor and recovery UI ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No double click launch; stop reachable keyboard/DPI; take over same root blocked until proof
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-05, AW-AT-06, AW-AT-18.
- Candidate integration: AW-IT-02, AW-IT-10, AW-IT-18, AW-IT-52, AW-IT-53.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T35.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T40, AW-UX-T41, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T51, AW-UX-T52, AW-UX-T53, AW-UX-T55, AW-UX-T56, AW-UX-T60, AW-UX-T63, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T040 — Mixed-mode pilot and S2 gate

**Work package:** WP-AW-02-07 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T039 | **Required prior gate:** G-AW-S1

**Objective / scope:** Owner Manual A + one approved Codex B isolated; verify human WIP/time, queue stop, fault recovery

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Không bật Approved Queue tự chuyển role/task hoặc Claude managed; mặc định một managed run.

**Primary FR:** AW-FR-012.
**Rules:** AW-BR-007, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-044, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-059. **Workflow:** AW-WF-08, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19. **Architecture:** AWA-18, AWA-21. **UI:** AW-UI-01, AW-UI-03, AW-UI-06, AW-UI-08, AW-UI-11, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-02-07 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-007, AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-044, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-08, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Mixed-mode pilot and S2 gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Both workflows operate independently; no unauthorized action; verified provider/security tests pass; G-AW-S2 owner sign-off
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-05, AW-AT-06, AW-AT-18.
- Candidate integration: AW-IT-02, AW-IT-10, AW-IT-18, AW-IT-52, AW-IT-53.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T35.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T40, AW-UX-T41, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T51, AW-UX-T52, AW-UX-T53, AW-UX-T55, AW-UX-T56, AW-UX-T60, AW-UX-T63, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** G-AW-S2 — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

### S3 — Role Chain & Handoff
Gate: G-AW-S3 · 68h base · Role sessions, exact Resume, takeover, Auto Prepare Next draft.

#### AW-T041 — Implement versioned role chain and stage dependencies

**Work package:** WP-AW-03-01 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T040 | **Required prior gate:** G-AW-S2

**Objective / scope:** Coding-only or explicit ordered multi-role DAG, stage evidence inputs, allowed role/profile

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-016.
**Rules:** AW-BR-001, AW-BR-004, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-022. **Workflow:** AW-WF-05, AW-WF-14, AW-WF-16. **Architecture:** AWA-05, AWA-14. **UI:** AW-UI-04, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-03-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-004, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-022 ; USER_WORKFLOW_DELTA.md: AW-WF-05, AW-WF-14, AW-WF-16 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement versioned role chain and stage dependencies ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Cycle/unknown role rejected; stage cannot start if predecessor invalid; no duplicate core task
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-14.
- Candidate integration: AW-IT-07, AW-IT-14, AW-IT-44, AW-IT-47.
- Candidate upgrade: AW-UP-T03, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T042 — Implement reassign and supersede history

**Work package:** WP-AW-03-01 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T041 | **Required prior gate:** G-AW-S2

**Objective / scope:** Assignment generation, stage revision, archive/reassign and fence previous intent

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-017.
**Rules:** AW-BR-001, AW-BR-004, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-022. **Workflow:** AW-WF-05, AW-WF-14, AW-WF-16. **Architecture:** AWA-05, AWA-14. **UI:** AW-UI-04, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-03-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-004, AW-BR-016, AW-BR-017, AW-BR-018, AW-BR-022 ; USER_WORKFLOW_DELTA.md: AW-WF-05, AW-WF-14, AW-WF-16 ; ARCHITECTURE_EXTENSION.md: AWA-05, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement reassign and supersede history ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Old authority invalidated; active writer not silently released; history immutable
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-14.
- Candidate integration: AW-IT-07, AW-IT-14, AW-IT-44, AW-IT-47.
- Candidate upgrade: AW-UP-T03, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T043 — Implement artifact pin and drift validation

**Work package:** WP-AW-03-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T042 | **Required prior gate:** G-AW-S2

**Objective / scope:** Commit/base, dirty/untracked relevant file hashes, test input manifest and canonical workspace identity

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-046.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054. **Workflow:** AW-WF-13, AW-WF-14. **Architecture:** AWA-08, AWA-14. **UI:** AW-UI-05, AW-UI-09, AW-UI-10.

**Input context:** ROADMAP.md §5 / WP-AW-03-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054 ; USER_WORKFLOW_DELTA.md: AW-WF-13, AW-WF-14 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement artifact pin and drift validation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- HEAD-only insufficient; X->Y stale unless scoped unaffected proven; unsafe paths reject
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-16, AW-AT-25.
- Candidate integration: AW-IT-37, AW-IT-39, AW-IT-40.
- Candidate upgrade: AW-UP-T29, AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T044 — Implement Review and Test result validation

**Work package:** WP-AW-03-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T043 | **Required prior gate:** G-AW-S2

**Objective / scope:** Typed findings, severity, PASS/FAIL/BLOCKED/NOT_RUN, evidence and exact artifact refs

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-047, AW-FR-048.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054. **Workflow:** AW-WF-13, AW-WF-14. **Architecture:** AWA-08, AWA-14. **UI:** AW-UI-05, AW-UI-09, AW-UI-10.

**Input context:** ROADMAP.md §5 / WP-AW-03-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054 ; USER_WORKFLOW_DELTA.md: AW-WF-13, AW-WF-14 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement Review and Test result validation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Review/test on wrong artifact rejected; mandatory not-run not PASS; agent assertions distinguished from verification
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-16, AW-AT-25.
- Candidate integration: AW-IT-37, AW-IT-39, AW-IT-40.
- Candidate upgrade: AW-UP-T29, AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T045 — Implement handoff, rework and evidence invalidation

**Work package:** WP-AW-03-03 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T044 | **Required prior gate:** G-AW-S2

**Objective / scope:** TX10, predecessor pin + stage generation dedup, same-task rework draft and affected result invalidation

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-049, AW-FR-051.
**Rules:** AW-BR-003, AW-BR-004, AW-BR-022, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054. **Workflow:** AW-WF-14, AW-WF-15. **Architecture:** AWA-14. **UI:** AW-UI-09, AW-UI-10, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-03-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-004, AW-BR-022, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054 ; USER_WORKFLOW_DELTA.md: AW-WF-14, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement handoff, rework and evidence invalidation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Blocking finding pauses chain; no automatic rework by default; new code requires affected review/test
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-14, AW-AT-25.
- Candidate integration: AW-IT-39, AW-IT-40, AW-IT-47, AW-IT-57.
- Candidate upgrade: AW-UP-T29, AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T49, AW-UX-T50, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T046 — Implement acceptance package and Core link

**Work package:** WP-AW-03-03 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T045 | **Required prior gate:** G-AW-S2

**Objective / scope:** Aggregate required AC/test/evidence, conflicts and checkpoints; TX11 owner decision only

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-050.
**Rules:** AW-BR-003, AW-BR-004, AW-BR-022, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054. **Workflow:** AW-WF-14, AW-WF-15. **Architecture:** AWA-14. **UI:** AW-UI-09, AW-UI-10, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-03-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-004, AW-BR-022, AW-BR-050, AW-BR-051, AW-BR-052, AW-BR-053, AW-BR-054 ; USER_WORKFLOW_DELTA.md: AW-WF-14, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-14 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement acceptance package and Core link ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- All roles pass does not equal Done; fail/stale blocks; Core acceptance atomic, baseline unchanged
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-14, AW-AT-25.
- Candidate integration: AW-IT-39, AW-IT-40, AW-IT-47, AW-IT-57.
- Candidate upgrade: AW-UP-T29, AW-UP-T30.
- Candidate UX (surface-linked): AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T49, AW-UX-T50, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T047 — Implement exact Resume identity and strategy

**Work package:** WP-AW-03-04 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T044 | **Required prior gate:** G-AW-S2

**Objective / scope:** Match task/role/provider/device/root/session, current context and authority; provider capability checks

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-033.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-030, AW-BR-038, AW-BR-040. **Workflow:** AW-WF-11, AW-WF-19. **Architecture:** AWA-07, AWA-08, AWA-12. **UI:** AW-UI-05, AW-UI-08, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-03-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-030, AW-BR-038, AW-BR-040 ; USER_WORKFLOW_DELTA.md: AW-WF-11, AW-WF-19 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-08, AWA-12 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement exact Resume identity and strategy ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Wrong session or unsupported Resume never starts implicit thread; fallback draft requires new approval
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-15.
- Candidate integration: AW-IT-08, AW-IT-09, AW-IT-11.
- Candidate upgrade: None specific.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T53, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T048 — Implement renewed context from confirmed checkpoint

**Work package:** WP-AW-03-04 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T047 | **Required prior gate:** G-AW-S2

**Objective / scope:** Role handoff packet, revision/hash, partial diff and remaining work, New fallback preview

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-024.
**Rules:** AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-030, AW-BR-038, AW-BR-040. **Workflow:** AW-WF-11, AW-WF-19. **Architecture:** AWA-07, AWA-08, AWA-12. **UI:** AW-UI-05, AW-UI-08, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-03-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-023, AW-BR-024, AW-BR-025, AW-BR-026, AW-BR-027, AW-BR-030, AW-BR-038, AW-BR-040 ; USER_WORKFLOW_DELTA.md: AW-WF-11, AW-WF-19 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-08, AWA-12 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement renewed context from confirmed checkpoint ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No full transcript required; mandatory scope preserved; stale approval rejected
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-15.
- Candidate integration: AW-IT-08, AW-IT-09, AW-IT-11.
- Candidate upgrade: None specific.
- Candidate UX (surface-linked): AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T53, AW-UX-T54.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T049 — Implement full Human Takeover and next-draft policy

**Work package:** WP-AW-03-05 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T046, AW-T048 | **Required prior gate:** G-AW-S2

**Objective / scope:** Fence new dispatch, wait finish/verified stop, preserve diff, checkpoint and Manual writer handover; auto prepare next

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** AW-FR-041.
**Rules:** AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-032, AW-BR-044, AW-BR-052, AW-BR-057, AW-BR-059. **Workflow:** AW-WF-09, AW-WF-14, AW-WF-16, AW-WF-22. **Architecture:** AWA-09, AWA-14, AWA-18. **UI:** AW-UI-07, AW-UI-09, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-03-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-032, AW-BR-044, AW-BR-052, AW-BR-057, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-09, AW-WF-14, AW-WF-16, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-14, AWA-18 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement full Human Takeover and next-draft policy ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Unknown writer blocks; next is draft only; no launch without new approval; same task identity
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-06, AW-AT-09, AW-AT-11, AW-AT-15.
- Candidate integration: AW-IT-43, AW-IT-52.
- Candidate upgrade: AW-UP-T18, AW-UP-T21, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T40, AW-UX-T41, AW-UX-T57, AW-UX-T61, AW-UX-T62.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T050 — Role chain UX and S3 gate

**Work package:** WP-AW-03-05 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T049 | **Required prior gate:** G-AW-S2

**Objective / scope:** Handoff/rework/Resume/Takeover UI and manual-approval chain rehearsal with independent sessions

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt. Chỉ chuẩn bị next draft và explicit approval từng lượt; chưa tự chạy Approved Queue.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-032, AW-BR-044, AW-BR-052, AW-BR-057, AW-BR-059. **Workflow:** AW-WF-09, AW-WF-14, AW-WF-16, AW-WF-22. **Architecture:** AWA-09, AWA-14, AWA-18. **UI:** AW-UI-07, AW-UI-09, AW-UI-11.

**Input context:** ROADMAP.md §5 / WP-AW-03-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-012, AW-BR-013, AW-BR-014, AW-BR-032, AW-BR-044, AW-BR-052, AW-BR-057, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-09, AW-WF-14, AW-WF-16, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-14, AWA-18 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Role chain UX and S3 gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Artifact X reviewed/tested exactly; affected stale evidence blocked; owner acceptance and G-AW-S3 recorded
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-06, AW-AT-09, AW-AT-11, AW-AT-15.
- Candidate integration: AW-IT-43, AW-IT-52.
- Candidate upgrade: AW-UP-T18, AW-UP-T21, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T40, AW-UX-T41, AW-UX-T57, AW-UX-T61, AW-UX-T62.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** G-AW-S3 — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

### S4 — Approved Queue & Budget
Gate: G-AW-S4 · 86h base · Bounded automatic dispatch; verified provider(s); optional multi-run.

#### AW-T051 — Implement bounded queue grants and recipe validation

**Work package:** WP-AW-04-01 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T050 | **Required prior gate:** G-AW-S3

**Objective / scope:** Exact member IDs/order, deterministic recipe, revision allowlist, finite caps and expiry; validate at launch

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-027, AW-FR-042.
**Rules:** AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-15, AW-WF-18. **Architecture:** AWA-08, AWA-09, AWA-13. **UI:** AW-UI-06, AW-UI-07.

**Input context:** ROADMAP.md §5 / WP-AW-04-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-15, AW-WF-18 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-09, AWA-13 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement bounded queue grants and recipe validation ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Unlisted fifth entry denied; changed recipe/context outside authority requires review; no queue expansion
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-12, AW-AT-13.
- Candidate integration: AW-IT-12, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T51, AW-UX-T57, AW-UX-T61, AW-UX-T62, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T052 — Implement ordered scheduler and stop conditions

**Work package:** WP-AW-04-01 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T051 | **Required prior gate:** G-AW-S3

**Objective / scope:** DependencyWait vs UserPause/Recovery latch, claim per entry, head blocking and explicit skip rules

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-043.
**Rules:** AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-15, AW-WF-18. **Architecture:** AWA-08, AWA-09, AWA-13. **UI:** AW-UI-06, AW-UI-07.

**Input context:** ROADMAP.md §5 / WP-AW-04-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-027, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-15, AW-WF-18 ; ARCHITECTURE_EXTENSION.md: AWA-08, AWA-09, AWA-13 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement ordered scheduler and stop conditions ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- B cannot start before A accepted; owner accepted triggers eligible next only if live grant; failures stop related chain
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-12, AW-AT-13.
- Candidate integration: AW-IT-12, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47.
- Candidate upgrade: AW-UP-T21, AW-UP-T22, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T51, AW-UX-T57, AW-UX-T61, AW-UX-T62, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T053 — Implement complete usage ledger and settlement

**Work package:** WP-AW-04-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T052 | **Required prior gate:** G-AW-S3

**Objective / scope:** Dedup delta/cumulative events, reserve/spend/uncertain hold, overrun and provider quality/currency

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-20. **Architecture:** AWA-15, AWA-19. **UI:** AW-UI-12.

**Input context:** ROADMAP.md §5 / WP-AW-04-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-15, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement complete usage ledger and settlement ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Replay no double count; unknown retains uncertainty; hard limits only verified; no mixed unit totals
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-19, AW-AT-27.
- Candidate integration: AW-IT-34, AW-IT-35, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-57.
- Candidate upgrade: AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T42, AW-UX-T43, AW-UX-T58.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T054 — Implement usage analytics read model and UI

**Work package:** WP-AW-04-02 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T053 | **Required prior gate:** G-AW-S3

**Objective / scope:** Project/provider/run breakdown, actual vs estimated vs unknown coverage, human time separate

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-064.
**Rules:** AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-20. **Architecture:** AWA-15, AWA-19. **UI:** AW-UI-12.

**Input context:** ROADMAP.md §5 / WP-AW-04-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-046, AW-BR-047, AW-BR-048, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-20 ; ARCHITECTURE_EXTENSION.md: AWA-15, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement usage analytics read model and UI ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- 30m human/120m agent remains separate; no false zero billing or progress changes
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-19, AW-AT-27.
- Candidate integration: AW-IT-34, AW-IT-35, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-57.
- Candidate upgrade: AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T42, AW-UX-T43, AW-UX-T58.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T055 — Implement Claude isolated SDK bridge and auth

**Work package:** WP-AW-04-03 | **Estimate:** 12h | **Status:** NOT_STARTED | **Dependencies:** AW-T050 | **Required prior gate:** G-AW-S3

**Objective / scope:** Pinned TypeScript bridge via private bounded IPC, explicit auth route, validated ticket and session mapping

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-24. **Architecture:** AWA-07, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-02, AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-04-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement Claude isolated SDK bridge and auth ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No native Windows managed without verified isolation; wrong version/auth disables; no implicit API billing
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-15, AW-AT-17, AW-AT-20.
- Candidate integration: AW-IT-04, AW-IT-08, AW-IT-09, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-60.
- Candidate upgrade: AW-UP-T23, AW-UP-T24, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T056 — Implement Claude execution, cancellation and provider gate

**Work package:** WP-AW-04-03 | **Estimate:** 12h | **Status:** NOT_STARTED | **Dependencies:** AW-T055 | **Required prior gate:** G-AW-S3

**Objective / scope:** Exact New/Resume, events/permission/cancel/usage, isolated sentinel and crash tests independent of Codex

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-005, AW-BR-006, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060. **Workflow:** AW-WF-02, AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-24. **Architecture:** AWA-07, AWA-10, AWA-12, AWA-16. **UI:** AW-UI-02, AW-UI-08, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-04-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-005, AW-BR-006, AW-BR-028, AW-BR-029, AW-BR-030, AW-BR-031, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-049, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-02, AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-07, AWA-10, AWA-12, AWA-16 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement Claude execution, cancellation and provider gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Required capability verified or provider blocked with owner CR; no fake success or shared authority
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-02, AW-AT-08, AW-AT-15, AW-AT-17, AW-AT-20.
- Candidate integration: AW-IT-04, AW-IT-08, AW-IT-09, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-60.
- Candidate upgrade: AW-UP-T23, AW-UP-T24, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T53, AW-UX-T55, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T057 — Exercise concurrency and queue recovery faults

**Work package:** WP-AW-04-04 | **Estimate:** 9h | **Status:** NOT_STARTED | **Dependencies:** AW-T054, AW-T056 | **Required prior gate:** G-AW-S3

**Objective / scope:** Race claims, budget/lease atomicity, stop vs launch, restart/restore, delayed terminal, root aliases

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-006, AW-BR-014, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-23. **Architecture:** AWA-09, AWA-10, AWA-12, AWA-21. **UI:** AW-UI-07, AW-UI-12, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-04-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-006, AW-BR-014, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-12, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Exercise concurrency and queue recovery faults ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- One writer, Unknown retains reservations; no auto retry; exact queue order; fault evidence captured
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-12, AW-AT-13, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21.
- Candidate integration: AW-IT-10, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-34, AW-IT-35, AW-IT-51, AW-IT-53, AW-IT-54, AW-IT-60.
- Candidate upgrade: AW-UP-T17, AW-UP-T18, AW-UP-T22, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T57, AW-UX-T58, AW-UX-T61, AW-UX-T62, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T058 — Validate controlled multi-run and isolation limits

**Work package:** WP-AW-04-04 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T057 | **Required prior gate:** G-AW-S3

**Objective / scope:** Stress isolated roots, shared Git metadata boundaries, WIP/slots and bounded event resources

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-006, AW-BR-014, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-23. **Architecture:** AWA-09, AWA-10, AWA-12, AWA-21. **UI:** AW-UI-07, AW-UI-12, AW-UI-13.

**Input context:** ROADMAP.md §5 / WP-AW-04-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-006, AW-BR-014, AW-BR-035, AW-BR-036, AW-BR-037, AW-BR-038, AW-BR-039, AW-BR-040, AW-BR-041, AW-BR-042, AW-BR-043, AW-BR-044, AW-BR-045, AW-BR-048, AW-BR-055, AW-BR-056, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-09, AWA-10, AWA-12, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Validate controlled multi-run and isolation limits ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Default one managed run; >1 requires separate proof and owner enable; unsafe combinations blocked
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-12, AW-AT-13, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21.
- Candidate integration: AW-IT-10, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-34, AW-IT-35, AW-IT-51, AW-IT-53, AW-IT-54, AW-IT-60.
- Candidate upgrade: AW-UP-T17, AW-UP-T18, AW-UP-T22, AW-UP-T27.
- Candidate UX (surface-linked): AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T55, AW-UX-T57, AW-UX-T58, AW-UX-T61, AW-UX-T62, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T059 — Build bounded queue approval and continuation UX

**Work package:** WP-AW-04-05 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T058 | **Required prior gate:** G-AW-S3

**Objective / scope:** Queue member/recipe preview, dependency gate, reasons, pause/revoke and auto next session display

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-027, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-038, AW-BR-052, AW-BR-054, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-14, AW-WF-15. **Architecture:** AWA-18, AWA-20, AWA-21. **UI:** AW-UI-06, AW-UI-07, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-04-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-027, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-038, AW-BR-052, AW-BR-054, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-14, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-20, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Build bounded queue approval and continuation UX ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- No fifth entry, no auto skip, no hidden approval; role completion not task acceptance
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-12, AW-AT-13.
- Candidate integration: AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-53.
- Candidate upgrade: AW-UP-T22, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T51, AW-UX-T57, AW-UX-T61, AW-UX-T62, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T060 — Run production-path queue pilot and S4 gate

**Work package:** WP-AW-04-05 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T059 | **Required prior gate:** G-AW-S3

**Objective / scope:** Approved chain plus dependent B and independent intents on disposable roots; re-probe both providers

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-027, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-038, AW-BR-052, AW-BR-054, AW-BR-057. **Workflow:** AW-WF-10, AW-WF-14, AW-WF-15. **Architecture:** AWA-18, AWA-20, AWA-21. **UI:** AW-UI-06, AW-UI-07, AW-UI-09.

**Input context:** ROADMAP.md §5 / WP-AW-04-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-027, AW-BR-030, AW-BR-031, AW-BR-032, AW-BR-033, AW-BR-034, AW-BR-035, AW-BR-038, AW-BR-052, AW-BR-054, AW-BR-057 ; USER_WORKFLOW_DELTA.md: AW-WF-10, AW-WF-14, AW-WF-15 ; ARCHITECTURE_EXTENSION.md: AWA-18, AWA-20, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Run production-path queue pilot and S4 gate ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Automatic new session only permitted after all gates; stop on failure/Unknown; independent Claude evidence or owner CR; G-AW-S4
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-09, AW-AT-12, AW-AT-13.
- Candidate integration: AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-53.
- Candidate upgrade: AW-UP-T22, AW-UP-T29.
- Candidate UX (surface-linked): AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T51, AW-UX-T57, AW-UX-T61, AW-UX-T62, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** G-AW-S4 — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

### S5 — Full Integration & Release
Gate: AW-Release · 82h base · Integrated PM, regression, upgrade, UAT and signed release.

#### AW-T061 — Implement structured AI PM proposal path

**Work package:** WP-AW-05-01 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T060 | **Required prior gate:** G-AW-S4

**Objective / scope:** Reuse Core AI provider with consent, source refs, schema, budget, deterministic validation and fallback

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-052.
**Rules:** AW-BR-003, AW-BR-005, AW-BR-019, AW-BR-058, AW-BR-060. **Workflow:** AW-WF-21. **Architecture:** AWA-06, AWA-08. **UI:** AW-UI-14.

**Input context:** ROADMAP.md §5 / WP-AW-05-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-005, AW-BR-019, AW-BR-058, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-21 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement structured AI PM proposal path ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Malicious source/report cannot call launch/grant/accept; invalid proposal quarantined; offline deterministic candidate
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-23, AW-AT-24.
- Candidate integration: AW-IT-56, AW-IT-59.
- Candidate upgrade: AW-UP-T30, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T47, AW-UX-T48.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T062 — Implement PM report synthesis and review UI

**Work package:** WP-AW-05-01 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T061 | **Required prior gate:** G-AW-S4

**Objective / scope:** Aggregate blockers, evidence gaps, suggested next steps and owner decisions, no authority escalation

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-053.
**Rules:** AW-BR-003, AW-BR-005, AW-BR-019, AW-BR-058, AW-BR-060. **Workflow:** AW-WF-21. **Architecture:** AWA-06, AWA-08. **UI:** AW-UI-14.

**Input context:** ROADMAP.md §5 / WP-AW-05-01 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-003, AW-BR-005, AW-BR-019, AW-BR-058, AW-BR-060 ; USER_WORKFLOW_DELTA.md: AW-WF-21 ; ARCHITECTURE_EXTENSION.md: AWA-06, AWA-08 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement PM report synthesis and review UI ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Distinguish sourced fact vs suggestion; no fabricated test/usage; owner apply only typed valid proposal
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-23, AW-AT-24.
- Candidate integration: AW-IT-56, AW-IT-59.
- Candidate upgrade: AW-UP-T30, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T47, AW-UX-T48.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T063 — Integrate Agent views with Core navigation and tray

**Work package:** WP-AW-05-02 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T060 | **Required prior gate:** G-AW-S4

**Objective / scope:** Today, Portfolio, Resume, Inbox, tray, notification dedup and checkpoint sources

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-054, AW-FR-055.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-019, AW-BR-046, AW-BR-059. **Workflow:** AW-WF-04, AW-WF-17, AW-WF-22. **Architecture:** AWA-04, AWA-18, AWA-19. **UI:** AW-UI-01, AW-UI-12, AW-UI-14, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-019, AW-BR-046, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-04, AW-WF-17, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-04, AWA-18, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Integrate Agent views with Core navigation and tray ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Core read model remains source; notification click navigate only; stop reachable; manual/offline usable
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-05, AW-AT-24, AW-AT-27.
- Candidate integration: AW-IT-55, AW-IT-56, AW-IT-57.
- Candidate upgrade: AW-UP-T04, AW-UP-T29, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T42, AW-UX-T43, AW-UX-T47, AW-UX-T48, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T56, AW-UX-T58, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T064 — Integrate forecast/progress continuity and analytics

**Work package:** WP-AW-05-02 | **Estimate:** 6h | **Status:** NOT_STARTED | **Dependencies:** AW-T063 | **Required prior gate:** G-AW-S4

**Objective / scope:** Separate agent workload from human capacity, accepted leaf progress and forecast; daily/weekly review

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** AW-FR-056.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-019, AW-BR-046, AW-BR-059. **Workflow:** AW-WF-04, AW-WF-17, AW-WF-22. **Architecture:** AWA-04, AWA-18, AWA-19. **UI:** AW-UI-01, AW-UI-12, AW-UI-14, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-02 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-019, AW-BR-046, AW-BR-059 ; USER_WORKFLOW_DELTA.md: AW-WF-04, AW-WF-17, AW-WF-22 ; ARCHITECTURE_EXTENSION.md: AWA-04, AWA-18, AWA-19 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Integrate forecast/progress continuity and analytics ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Human time/weight unchanged by run success; role completion separate; no priority formula override
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-05, AW-AT-24, AW-AT-27.
- Candidate integration: AW-IT-55, AW-IT-56, AW-IT-57.
- Candidate upgrade: AW-UP-T04, AW-UP-T29, AW-UP-T32.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T42, AW-UX-T43, AW-UX-T47, AW-UX-T48, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T56, AW-UX-T58, AW-UX-T59.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T065 — Implement verified installer and migration/backup flow

**Work package:** WP-AW-05-03 | **Estimate:** 10h | **Status:** NOT_STARTED | **Dependencies:** AW-T064 | **Required prior gate:** G-AW-S4

**Objective / scope:** DB-A–D EF parity, maintenance lock, backup manifest + restore rehearsal, actual old client guard

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-005, AW-BR-007, AW-BR-045, AW-BR-057, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-19, AW-WF-23. **Architecture:** AWA-13, AWA-17, AWA-20. **UI:** AW-UI-13, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-005, AW-BR-007, AW-BR-045, AW-BR-057, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-19, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-13, AWA-17, AWA-20 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Implement verified installer and migration/backup flow ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Populated v1.0 preserved; rollback on injected error; old executable denied writes; no destructive downgrade
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-58, AW-IT-60.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T20, AW-UP-T21, AW-UP-T22, AW-UP-T23, AW-UP-T24, AW-UP-T25, AW-UP-T26, AW-UP-T27, AW-UP-T28.
- Candidate UX (surface-linked): AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T49, AW-UX-T50, AW-UX-T55, AW-UX-T59, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T066 — Verify restore fence, sync allowlist and rollback drill

**Work package:** WP-AW-05-03 | **Estimate:** 8h | **Status:** NOT_STARTED | **Dependencies:** AW-T065 | **Required prior gate:** G-AW-S4

**Objective / scope:** Local authority outside restore, protected payload handling, Core sync typed allowlist, device transfer and recovery

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-005, AW-BR-007, AW-BR-045, AW-BR-057, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-19, AW-WF-23. **Architecture:** AWA-13, AWA-17, AWA-20. **UI:** AW-UI-13, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-03 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-005, AW-BR-007, AW-BR-045, AW-BR-057, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-19, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-13, AWA-17, AWA-20 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Verify restore fence, sync allowlist and rollback drill ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Restore/sync cannot launch; unresolved writer blocks takeover; Core DTO receiver does not need AW FK; evidence for R2/R3
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-21, AW-AT-22.
- Candidate integration: AW-IT-54, AW-IT-55, AW-IT-58, AW-IT-60.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T20, AW-UP-T21, AW-UP-T22, AW-UP-T23, AW-UP-T24, AW-UP-T25, AW-UP-T26, AW-UP-T27, AW-UP-T28.
- Candidate UX (surface-linked): AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T49, AW-UX-T50, AW-UX-T55, AW-UX-T59, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T067 — Execute full Core and AW regression/security suite

**Work package:** WP-AW-05-04 | **Estimate:** 12h | **Status:** NOT_STARTED | **Dependencies:** AW-T062, AW-T066 | **Required prior gate:** G-AW-S4

**Objective / scope:** Run canonical TEST_PLAN mandatory suites, provider negatives, recovery/permissions, regression of Core and release defect triage

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-21, AW-WF-22, AW-WF-23, AW-WF-24. **Architecture:** AWA-16, AWA-19, AWA-21. **UI:** AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-04, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-21, AW-WF-22, AW-WF-23, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-16, AWA-19, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**NFR release references:** AW-NFR-01, AW-NFR-02, AW-NFR-03, AW-NFR-04, AW-NFR-05, AW-NFR-06, AW-NFR-07, AW-NFR-08, AW-NFR-09, AW-NFR-10, AW-NFR-11, AW-NFR-12.

**Expected outputs:** Implementation/test evidence cho Execute full Core and AW regression/security suite ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- All mandatory scope tests executed with evidence; no P0/P1/blocking defect; failed cases not relabeled
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-02, AW-AT-03, AW-AT-04, AW-AT-05, AW-AT-06, AW-AT-07, AW-AT-08, AW-AT-09, AW-AT-10, AW-AT-11, AW-AT-12, AW-AT-13, AW-AT-14, AW-AT-15, AW-AT-16, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21, AW-AT-22, AW-AT-23, AW-AT-24, AW-AT-25, AW-AT-26, AW-AT-27.
- Candidate integration: AW-IT-01, AW-IT-02, AW-IT-03, AW-IT-04, AW-IT-05, AW-IT-06, AW-IT-07, AW-IT-08, AW-IT-09, AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-51, AW-IT-52, AW-IT-53, AW-IT-54, AW-IT-55, AW-IT-56, AW-IT-57, AW-IT-58, AW-IT-59, AW-IT-60.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T20, AW-UP-T21, AW-UP-T22, AW-UP-T23, AW-UP-T24, AW-UP-T25, AW-UP-T26, AW-UP-T27, AW-UP-T28, AW-UP-T29, AW-UP-T30, AW-UP-T31, AW-UP-T32, AW-UP-T33, AW-UP-T34, AW-UP-T35, AW-UP-T36.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T47, AW-UX-T48, AW-UX-T49, AW-UX-T50, AW-UX-T51, AW-UX-T52, AW-UX-T53, AW-UX-T54, AW-UX-T55, AW-UX-T56, AW-UX-T57, AW-UX-T58, AW-UX-T59, AW-UX-T60, AW-UX-T61, AW-UX-T62, AW-UX-T63, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T068 — Execute performance, accessibility and operational tests

**Work package:** WP-AW-05-04 | **Estimate:** 12h | **Status:** NOT_STARTED | **Dependencies:** AW-T067 | **Required prior gate:** G-AW-S4

**Objective / scope:** Windows cold/warm/idle/p95, output flood, DPI 100–200%, keyboard/screen reader and log/privacy drills

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-21, AW-WF-22, AW-WF-23, AW-WF-24. **Architecture:** AWA-16, AWA-19, AWA-21. **UI:** AW-UI-01, AW-UI-02, AW-UI-03, AW-UI-04, AW-UI-05, AW-UI-06, AW-UI-07, AW-UI-08, AW-UI-09, AW-UI-10, AW-UI-11, AW-UI-12, AW-UI-13, AW-UI-14, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-04 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-055, AW-BR-056, AW-BR-057, AW-BR-058, AW-BR-059, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-21, AW-WF-22, AW-WF-23, AW-WF-24 ; ARCHITECTURE_EXTENSION.md: AWA-16, AWA-19, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**NFR release references:** AW-NFR-01, AW-NFR-02, AW-NFR-03, AW-NFR-04, AW-NFR-05, AW-NFR-06, AW-NFR-07, AW-NFR-08, AW-NFR-09, AW-NFR-10, AW-NFR-11, AW-NFR-12.

**Expected outputs:** Implementation/test evidence cho Execute performance, accessibility and operational tests ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Measure against NFR with fixture/environment; record failures and remediation, no unsupported benchmark claim
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-02, AW-AT-03, AW-AT-04, AW-AT-05, AW-AT-06, AW-AT-07, AW-AT-08, AW-AT-09, AW-AT-10, AW-AT-11, AW-AT-12, AW-AT-13, AW-AT-14, AW-AT-15, AW-AT-16, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21, AW-AT-22, AW-AT-23, AW-AT-24, AW-AT-25, AW-AT-26, AW-AT-27.
- Candidate integration: AW-IT-01, AW-IT-02, AW-IT-03, AW-IT-04, AW-IT-05, AW-IT-06, AW-IT-07, AW-IT-08, AW-IT-09, AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-51, AW-IT-52, AW-IT-53, AW-IT-54, AW-IT-55, AW-IT-56, AW-IT-57, AW-IT-58, AW-IT-59, AW-IT-60.
- Candidate upgrade: AW-UP-T01, AW-UP-T02, AW-UP-T03, AW-UP-T04, AW-UP-T05, AW-UP-T06, AW-UP-T07, AW-UP-T08, AW-UP-T09, AW-UP-T10, AW-UP-T11, AW-UP-T12, AW-UP-T13, AW-UP-T14, AW-UP-T15, AW-UP-T16, AW-UP-T17, AW-UP-T18, AW-UP-T19, AW-UP-T20, AW-UP-T21, AW-UP-T22, AW-UP-T23, AW-UP-T24, AW-UP-T25, AW-UP-T26, AW-UP-T27, AW-UP-T28, AW-UP-T29, AW-UP-T30, AW-UP-T31, AW-UP-T32, AW-UP-T33, AW-UP-T34, AW-UP-T35, AW-UP-T36.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T04, AW-UX-T05, AW-UX-T06, AW-UX-T07, AW-UX-T08, AW-UX-T09, AW-UX-T10, AW-UX-T11, AW-UX-T12, AW-UX-T13, AW-UX-T14, AW-UX-T15, AW-UX-T16, AW-UX-T17, AW-UX-T18, AW-UX-T19, AW-UX-T20, AW-UX-T21, AW-UX-T22, AW-UX-T23, AW-UX-T24, AW-UX-T25, AW-UX-T26, AW-UX-T27, AW-UX-T28, AW-UX-T29, AW-UX-T30, AW-UX-T31, AW-UX-T32, AW-UX-T33, AW-UX-T34, AW-UX-T35, AW-UX-T36, AW-UX-T37, AW-UX-T38, AW-UX-T39, AW-UX-T40, AW-UX-T41, AW-UX-T42, AW-UX-T43, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T47, AW-UX-T48, AW-UX-T49, AW-UX-T50, AW-UX-T51, AW-UX-T52, AW-UX-T53, AW-UX-T54, AW-UX-T55, AW-UX-T56, AW-UX-T57, AW-UX-T58, AW-UX-T59, AW-UX-T60, AW-UX-T61, AW-UX-T62, AW-UX-T63, AW-UX-T64.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T069 — Mixed-mode dogfood and owner UAT

**Work package:** WP-AW-05-05 | **Estimate:** 7h | **Status:** NOT_STARTED | **Dependencies:** AW-T068 | **Required prior gate:** G-AW-S4

**Objective / scope:** At least five workdays mixed use, owner review accepted scope, bugs and limitations, R1–R8 evidence

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-059, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-07, AW-WF-08, AW-WF-10, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-22, AW-WF-23. **Architecture:** AWA-20, AWA-21. **UI:** AW-UI-01, AW-UI-13, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-059, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-07, AW-WF-08, AW-WF-10, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-22, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-20, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Mixed-mode dogfood and owner UAT ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- Calendar dogfood recorded separately; no mandatory failure unresolved; reduced scope requires explicit CR
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-02, AW-AT-03, AW-AT-04, AW-AT-05, AW-AT-06, AW-AT-07, AW-AT-08, AW-AT-09, AW-AT-10, AW-AT-11, AW-AT-12, AW-AT-13, AW-AT-14, AW-AT-15, AW-AT-16, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21, AW-AT-22, AW-AT-23, AW-AT-24, AW-AT-25, AW-AT-26, AW-AT-27.
- Candidate integration: AW-IT-01, AW-IT-02, AW-IT-03, AW-IT-04, AW-IT-05, AW-IT-06, AW-IT-07, AW-IT-08, AW-IT-09, AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-51, AW-IT-52, AW-IT-53, AW-IT-54, AW-IT-55, AW-IT-56, AW-IT-57, AW-IT-58, AW-IT-59, AW-IT-60.
- Candidate upgrade: AW-UP-T34, AW-UP-T35, AW-UP-T36.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T59, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

#### AW-T070 — Package release and operational handover

**Work package:** WP-AW-05-05 | **Estimate:** 5h | **Status:** NOT_STARTED | **Dependencies:** AW-T069 | **Required prior gate:** G-AW-S4

**Objective / scope:** Versioned installer, signed release per plan, runbook, compatibility/rollback, known limitations and owner release decision

**Out of scope:** Không thay đổi Core semantics, không triển khai Auto, không mở rộng scope/authority, không tự merge/push/deploy. Không sửa tài liệu v1.0 ngoài CR owner duyệt.

**Primary FR:** Cross-cutting / discovery / gate; no primary FR allocation.
**Rules:** AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-059, AW-BR-060, AW-BR-061. **Workflow:** AW-WF-01, AW-WF-07, AW-WF-08, AW-WF-10, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-22, AW-WF-23. **Architecture:** AWA-20, AWA-21. **UI:** AW-UI-01, AW-UI-13, AW-UI-15.

**Input context:** ROADMAP.md §5 / WP-AW-05-05 ; PRODUCT_REQUIREMENTS_DELTA.md: primary FR và invariant ; BUSINESS_RULES_DELTA.md: AW-BR-001, AW-BR-002, AW-BR-003, AW-BR-004, AW-BR-005, AW-BR-006, AW-BR-007, AW-BR-008, AW-BR-057, AW-BR-059, AW-BR-060, AW-BR-061 ; USER_WORKFLOW_DELTA.md: AW-WF-01, AW-WF-07, AW-WF-08, AW-WF-10, AW-WF-16, AW-WF-17, AW-WF-18, AW-WF-22, AW-WF-23 ; ARCHITECTURE_EXTENSION.md: AWA-20, AWA-21 ; ERD_EXTENSION.md và INTEGRATION_EXTENSION.md: chỉ đọc phần liên quan scope/contract ; UPGRADE_PLAN.md: gate và tương thích.

**Expected outputs:** Implementation/test evidence cho Package release and operational handover ; Danh sách file thay đổi hoặc fixture/hash, test command + kết quả + môi trường; blocker/limitation; checkpoint và next action.

**Acceptance criteria:**
- AW-Release receipt only after R1–R8; runtime disabled by default on upgrade; Auto hidden; no automatic deployment
- Owner kiểm tra scope, evidence và required test của task; không còn known blocking failure. Nếu không đủ bằng chứng, BLOCKED/In Review, không Done.

**Test requirements:**
- Kiểm thử các điều kiện trong acceptance criteria (positive + negative); chọn test source IDs liên quan trực tiếp, ghi rõ lý do nếu chưa áp dụng tại milestone này.
- Lưu test command, phiên bản build/provider/OS nếu áp dụng, expected/actual, artifact hash hoặc fixture ref; không đánh dấu PASS từ tài liệu hoặc mock cho provider thật.
- Source acceptance scenarios: AW-AT-01, AW-AT-02, AW-AT-03, AW-AT-04, AW-AT-05, AW-AT-06, AW-AT-07, AW-AT-08, AW-AT-09, AW-AT-10, AW-AT-11, AW-AT-12, AW-AT-13, AW-AT-14, AW-AT-15, AW-AT-16, AW-AT-17, AW-AT-18, AW-AT-19, AW-AT-20, AW-AT-21, AW-AT-22, AW-AT-23, AW-AT-24, AW-AT-25, AW-AT-26, AW-AT-27.
- Candidate integration: AW-IT-01, AW-IT-02, AW-IT-03, AW-IT-04, AW-IT-05, AW-IT-06, AW-IT-07, AW-IT-08, AW-IT-09, AW-IT-10, AW-IT-11, AW-IT-12, AW-IT-13, AW-IT-14, AW-IT-15, AW-IT-16, AW-IT-17, AW-IT-18, AW-IT-19, AW-IT-20, AW-IT-21, AW-IT-22, AW-IT-23, AW-IT-24, AW-IT-25, AW-IT-26, AW-IT-27, AW-IT-28, AW-IT-29, AW-IT-30, AW-IT-31, AW-IT-32, AW-IT-33, AW-IT-34, AW-IT-35, AW-IT-36, AW-IT-37, AW-IT-38, AW-IT-39, AW-IT-40, AW-IT-41, AW-IT-42, AW-IT-43, AW-IT-44, AW-IT-45, AW-IT-46, AW-IT-47, AW-IT-48, AW-IT-49, AW-IT-50, AW-IT-51, AW-IT-52, AW-IT-53, AW-IT-54, AW-IT-55, AW-IT-56, AW-IT-57, AW-IT-58, AW-IT-59, AW-IT-60.
- Candidate upgrade: AW-UP-T34, AW-UP-T35, AW-UP-T36.
- Candidate UX (surface-linked): AW-UX-T01, AW-UX-T02, AW-UX-T03, AW-UX-T44, AW-UX-T45, AW-UX-T46, AW-UX-T49, AW-UX-T50, AW-UX-T52, AW-UX-T55, AW-UX-T56, AW-UX-T59, AW-UX-T63.

**Handoff:** Báo cáo task ID, scope thực tế, files/commits/diff, test evidence, unresolved risks, confirmed/pending checkpoint, next action; owner nghiệm thu trước task phụ thuộc.

**Milestone exit:** AW-Release — Owner sign-off after all tasks and milestone exit conditions; this task completion does not grant authority automatically.

## 6. Release ownership and test-plan handoff

Primary FR 64/64 uniquely allocated. BR/WF/AT/UX/IT/UP references may recur across tasks and are not counted as unique test executions. TEST_PLAN shall explicitly map all source test vectors (including BR decision vectors, reference schema validators, Core suites, 12 NFR, 27 AT, 64 UX, 60 IT, 36 UP, provider spikes) to canonical cases and task owners. Use fail-closed gate for unknown provider capability. No assumed full coverage from reference presence.

| Source | Owner leaf(s) | Rule |
|---|---|---|
| C01–C23 / CR-C01–08 | AW-T001/002, AW-T012 | Record each disposition and owner approval; D2 pre-v1.0 decisions are still required, S0 rechecks actual build. |
| SP-01–12 | AW-T003–AW-T010; AW-T012 | Evidence and capability gating, repeat relevant production tests at S2/S4. |
| S1 Manual gate | AW-T026 | ≥3 workdays; no runtime. |
| S2 Managed gate | AW-T040 | Minimum budget/lease and stop/recovery before live run. |
| S5 release | AW-T069/070 | R1–R8, ≥5 workdays mixed-mode dogfood, real Windows/provider/security/regression. |

## 7. Planning limitations and change control

- Task split, individual estimates and candidate test associations are proposed. Scope, milestones and WP totals unchanged. No production implementation or provider verification performed.
- Technical spike findings can cause re-estimation or owner CR. Do not mark full release if required provider fails; reduced scope needs explicit owner approval.
- DB table grouping and migration ordering must be validated against actual EF model; SQL reference alone not proof.
- Claude managed adapter depends on isolated host and verified auth/permissions; Manual remains available. Auto remains hidden and rejected.
- Shared/v1.0 compatibility decisions must be settled at D2 before T001; future S0 does not defer these decisions.
- Full traceability of canonical test cases is next document, not established by this backlog.

## 8. Reference validation

- 35/35 WP with exact base sums; 70 unique leaf task IDs; 64/64 unique primary FR; 12/12 spike refs; C01–C23 and CR-C01–08 covered.
- Dependency graph topological order and CPM 427h; 511h base total; 13 original design docs match ZIP.
- Checked source IDs against existing documents and ZIP CRC. This is document/graph validation, not execution of any application tests.

