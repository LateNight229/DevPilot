# PROJECT OS — ERD & Data Model Specification

**Version:** 1.0 (design draft) · **Date:** 2026-12-07 · **Owner:** Phạm Quốc Tiến  
**Inputs:** PRODUCT_REQUIREMENTS.md v1.0, USER_WORKFLOW.md v1.0, BUSINESS_RULES.md v1.0.  
**Target:** C#/.NET WPF + EF Core + SQLite local-first; optional Supabase/PostgreSQL M6.

## 1. Mục đích và quyết định kiến trúc

ERD phải phục vụ cả vòng đời project, kế hoạch, thời gian thực thi, bằng chứng nghiệm thu, phân tích tiến độ, AI/agent, Git, backup và sync. Không biến SQLite thành một bản sao log của Git. Không dùng một bảng task duy nhất chứa mọi thứ. M0–M6 là phạm vi release, không phải yêu cầu tạo tất cả bảng ngay M0. Không có team membership, mobile, web dashboard, keylogging, RAG, orchestration multi-agent hoặc Gantt nâng cao.

**Chọn modular relational model, một SQLite database/workspace, single owner.** Workspace ID được tạo offline, không phụ thuộc Supabase Auth. Cloud account mapping chỉ có khi bật sync. Các aggregate có stable ID và revision. Một process điều phối writer; UI/read models đọc snapshot. Domain logic không phụ thuộc SQLite/Postgres. Không triển khai event sourcing toàn phần: lưu current state + immutable business history + projection cache.

- `work_node` là identity chung của Milestone/Task/Action để dependency, evidence và execution có FK thực; subtype là 1:1, không cho Action giả làm task. Goal, phase không phải executable node.
- `plan_revision` chứa frozen membership, weights và dates. `plan_head` trỏ B0, selected baseline và current plan; baseline B0 bất biến. Không lấy current estimate để sửa weight lịch sử.
- Work session, checkpoint, evidence, acceptance là các khái niệm khác nhau. Git fact không tự sinh giờ làm hoặc Done.
- Không ghi phần trăm authoritative vào project/task. Derived results có `as_of`, input revision, rule version và reasons. Không biến unknown thành 0.
- Schema SQL kèm theo là **reference DDL kiểm chứng constraint cơ bản**, không phải migration production hay đủ toàn bộ logic. Các invariant nhiều hàng và liên module bắt buộc ở domain transaction; EF migration/provider mapping thiết kế tiếp.

## 2. Data ownership và vòng đời

| Nhóm | Source of truth | Sync policy |
|---|---|---|
| Project standalone, task/AC kỹ thuật | SQLite owner-approved | Canonical |
| Goal/milestone/task/AC linked | Manifest repo hoặc remote master đã chọn; SQLite projection accepted | Sync bản accepted có provenance, không dual-master |
| Priority/calendar/plan/review | SQLite owner-approved | Canonical |
| Scope/acceptance/session/checkpoint/audit | Immutable history + validated current state | Sync redacted canonical/history |
| Git observations, path, raw reports | Local adapter; untrusted input | Local only; chỉ verified facts/approved projection sync |
| Derived calculations | Pure engines từ committed snapshot | Rebuildable; progress history persisted |
| Credentials, token, API key | Windows protected store | Không DB/Git/export/cloud/log; alias không chứa secret |

**Policy ký hiệu:** C = canonical eligible sync; H = history eligible sync (redacted/confirmed); L = local only; R = rebuildable local projection. Eligible không nghĩa upload mặc định trước M6. Redaction và whitelist payload bắt buộc, raw path/source/prompt/credential không được gửi. Mỗi table thuộc một module, chỉ module owner sửa trực tiếp; khác module dùng application service/command.

## 3. Quy ước dữ liệu và kiểu dữ liệu vật lý

| Logical type | SQLite reference | PostgreSQL mapping | C# |
|---|---|---|---|
| ID | TEXT canonical UUID lowercase | uuid | Guid |
| UTC | INTEGER Unix milliseconds | timestamptz | DateTimeOffset / converter |
| DATE | TEXT YYYY-MM-DD | date | DateOnly |
| INT | INTEGER signed 64-bit | bigint hoặc integer theo range | long/int |
| MIN | INTEGER >=0 | integer >=0 | int |
| BOOL | INTEGER 0/1 | boolean | bool |
| TEXT | TEXT | text | string |
| JSON | TEXT json_valid | jsonb | versioned typed DTO |

ID dùng UUID v4 client-generated (không dựa vào clock, path hoặc code); UUID validation trong application. `?` nullable, không có `?` NOT NULL; `PK`, `>table` là FK `table.id`, `=x` default SQL. FK composite và unique ghi riêng. UTC millis giữ precision thống nhất, PostgreSQL mapping phải round-trip millis; date-only deadline chuyển thành exclusive start of next local date và lưu timezone/version. Timezone IANA, Windows mapping adapter. Timezone change áp dụng tương lai sau preview. Session monotonic elapsed seconds độc lập wall clock; duration active/correction tính giây, không làm tròn từng segment. Estimate phút, weight nguyên dương theo mode; percent trong snapshots dùng ppm (0–1,000,000 tương ứng 0–100%), không dùng float để so ngưỡng. Tính Decimal/rational từ source facts, ppm chỉ là presentation/persistence projection; không dùng ppm đã round để quyết định threshold. Gap = actual_ppm − expected_ppm chỉ cùng revision. Priority factors/score dùng decimal string trong versioned JSON payload để giữ precision; unknown null có reason. Enum lưu stable string PascalCase; UI `In Progress` ↔ `InProgress`, `In Review` ↔ `InReview`; unknown enum import quarantine. Không reuse code task đã retired. `revision` là local optimistic counter, không so với server revision; `workspace.revision` tăng một lần mỗi committed domain transaction, không tăng khi heartbeat/cache/log technical.

## 4. ERD overview

Các diagram tập trung đường quan hệ cốt lõi; data dictionary §5 là đầy đủ. Quan hệ 0..1 được biểu diễn `o|`, 1 là `||`, 0..N `o{`. FK RESTRICT mặc định, không cascade lịch sử.

### 4.1 Portfolio & roadmap

```mermaid
erDiagram
    WORKSPACE ||--o{ PROJECT : owns
    PROJECT ||--o{ GOAL : defines
    PROJECT ||--o{ WORK_NODE : registers
    WORK_NODE ||--o| MILESTONE : subtype
    WORK_NODE ||--o| TASK : subtype
    WORK_NODE ||--o| ACTION_ITEM : subtype
    GOAL o|--o{ MILESTONE : targets
    MILESTONE ||--o{ PHASE : groups
    MILESTONE o|--o{ TASK : contains
    TASK o|--o{ TASK : parent
    WORK_NODE ||--o{ DEPENDENCY : prerequisite
    WORK_NODE ||--o{ DEPENDENCY : dependent
    WORK_NODE ||--o{ CRITERION : defines
    CRITERION ||--o{ CRITERION_REVISION : versions
    WORK_NODE ||--o{ ACCEPTANCE : signoff
    ACCEPTANCE ||--o{ ACCEPTANCE_RESULT : checks
    CRITERION_REVISION ||--o{ ACCEPTANCE_RESULT : evaluated
    ACCEPTANCE ||--o{ ACCEPTANCE_INVALIDATION : invalidated
    PROJECT ||--o{ PLAN_REVISION : plans
    PROJECT ||--o| PLAN_HEAD : selects
    PLAN_REVISION ||--o{ PLAN_MILESTONE : freezes
    MILESTONE ||--o{ PLAN_MILESTONE : versions
    PLAN_MILESTONE ||--o{ PLAN_LEAF : scope
    TASK ||--o{ PLAN_LEAF : versions
    PLAN_LEAF ||--o{ BASELINE_MAPPING : original
    BASELINE_MAPPING ||--o{ BASELINE_MAPPING_MEMBER : replacements
    PLAN_LEAF ||--o{ BASELINE_MAPPING_MEMBER : current
```

### 4.2 Planning & execution

```mermaid
erDiagram
    WORKSPACE ||--o{ CALENDAR_RULE : availability
    WORKSPACE ||--o{ CALENDAR_EXCEPTION : exceptions
    WORKSPACE ||--o{ ALLOCATION_REVISION : weekly
    ALLOCATION_REVISION ||--o{ ALLOCATION_ITEM : budgets
    PROJECT ||--o{ ALLOCATION_ITEM : receives
    WORKSPACE ||--o{ DAILY_PLAN : days
    DAILY_PLAN ||--o{ DAILY_PLAN_REVISION : versions
    DAILY_PLAN ||--o{ DAILY_PLAN_ITEM : identities
    DAILY_PLAN_REVISION ||--o{ DAILY_PLAN_SLOT : schedules
    DAILY_PLAN_ITEM ||--o{ DAILY_PLAN_SLOT : versions
    DAILY_PLAN_ITEM ||--o{ PLAN_ITEM_OUTCOME : outcomes
    WORK_NODE ||--o{ DAILY_PLAN_ITEM : targets
    DEVICE ||--o{ WORK_SESSION : records
    WORK_NODE ||--o{ WORK_SESSION : works_on
    DAILY_PLAN_ITEM o|--o{ WORK_SESSION : tracks
    WORK_SESSION ||--o{ SESSION_SEGMENT : intervals
    SESSION_SEGMENT ||--o{ SESSION_ADJUSTMENT : corrections
    WORK_SESSION o|--o{ CHECKPOINT : captures
    PROJECT ||--o{ CHECKPOINT : context
    CHECKPOINT ||--o{ CHECKPOINT_REVISION : versions
```

### 4.3 Intelligence, integration & sync

```mermaid
erDiagram
    RULE_SET ||--o{ EVALUATION_RUN : config
    WORKSPACE ||--o{ EVALUATION_RUN : evaluates
    EVALUATION_RUN ||--o{ PROGRESS_SNAPSHOT : records
    PLAN_REVISION ||--o{ PROGRESS_SNAPSHOT : scoped
    EVALUATION_RUN ||--o{ ENGINE_RESULT : derives
    EVALUATION_RUN ||--o{ RECOVERY_SCENARIO : simulates
    PROJECT ||--o{ REPOSITORY : links
    REPOSITORY ||--o{ REPOSITORY_BINDING : local_path
    DEVICE ||--o{ REPOSITORY_BINDING : has
    REPOSITORY ||--o{ GIT_ACTIVITY : observes
    WORK_NODE ||--o{ EVIDENCE : supports
    AGENT_REPORT o|--o{ CHANGE_PROPOSAL : suggests
    CHANGE_PROPOSAL ||--o{ WRITEBACK_INTENT : applies
    WORKSPACE ||--o{ SYNC_OUTBOX : pushes
    WORKSPACE ||--o{ SYNC_INBOX : receives
    SYNC_INBOX o|--o{ SYNC_CONFLICT : captures
    WORKSPACE ||--o{ TOMBSTONE : deletes
```

## 5. Data dictionary — physical reference tables

Mỗi bảng liệt kê toàn bộ cột, PK/FK/default, constraint và index bổ sung. Index không ghi UNIQUE là non-unique. Mặc định FK ON DELETE/UPDATE NO ACTION; physical purge qua command riêng. Các FK child không có prefix index phải bổ sung sau query-plan review trước production (đặc biệt bảng lớn). JSON bắt buộc valid syntax nhưng schema validation ở domain. Không tự suy ra null là empty array: JSON collection empty dùng `[]`, object dùng `{}` theo contract. Các table reference tạo đầy đủ để review quan hệ, migration thực tế chia theo release.


### 5.1 System domain


#### `workspace` — M0 / C

Một dataset cá nhân độc lập account; không tạo user giả khi offline.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `name` | `TEXT` | — |
| `created_at` | `UTC` | — |
| `revision` | `INT` | `=0` |

Constraints: `CHECK(revision>=0)`.

#### `device` — M0 / C

Thiết bị có stable ID; cloud chỉ nhận metadata được phép.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `label` | `TEXT` | — |
| `registered_at` | `UTC` | — |
| `revoked_at` | `UTC?` | — |
| `last_seen_at` | `UTC?` | — |

#### `rule_set` — M0 / H

Config version bất biến đã duyệt; settings rule registry BR §2.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `version` | `INT` | — |
| `config` | `JSON` | — |
| `schema_version` | `INT` | — |
| `approved_at` | `UTC` | — |
| `reason` | `TEXT` | — |

Constraints: `UNIQUE(workspace_id,version)`; `CHECK(version>0 AND schema_version>0)`.

#### `workspace_settings` — M0 / C

Cấu hình owner, active rule, timezone và lịch mặc định.

| Column | Type | Key / default |
|---|---|---|
| `workspace_id` | `ID` | `PK >workspace` |
| `active_rule_id` | `ID` | `>rule_set` |
| `timezone` | `TEXT` | — |
| `settings` | `JSON` | — |
| `revision` | `INT` | `=0` |
| `updated_at` | `UTC` | — |

#### `device_settings` — M0 / L

Theme, tray, hotkey, startup, quiet override, provider credential aliases only.

| Column | Type | Key / default |
|---|---|---|
| `device_id` | `ID` | `PK >device` |
| `settings` | `JSON` | — |
| `updated_at` | `UTC` | — |

#### `notification_episode` — M3 / L

Condition lifecycle, dedup, severity and snooze/dismiss/resolution separate.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `project_id` | `ID?` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `rule_key` | `TEXT` | — |
| `target_key` | `TEXT` | — |
| `severity` | `TEXT` | — |
| `opened_at` | `UTC` | — |
| `last_evaluated_at` | `UTC` | — |
| `resolved_at` | `UTC?` | — |
| `reason_codes` | `JSON` | — |
| `payload` | `JSON` | — |

Constraints: `CHECK(severity IN ('Info','Warning','Critical'))`.

Indexes: `UNIQUE:workspace_id,rule_key,target_key WHERE resolved_at IS NULL`; `workspace_id,resolved_at,severity`.

#### `notification_delivery` — M3 / L

Per-device delivery, suppress, snooze, ack và error history.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `episode_id` | `ID` | `>notification_episode` |
| `device_id` | `ID` | `>device` |
| `attempted_at` | `UTC` | — |
| `status` | `TEXT` | — |
| `delivered_at` | `UTC?` | — |
| `acknowledged_at` | `UTC?` | — |
| `snooze_until` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Indexes: `episode_id,device_id,attempted_at`.

#### `audit_event` — M0 / H

Immutable business mutation history, redacted before/after, correlation.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `device_id` | `ID?` | `>device` |
| `command_id` | `ID` | — |
| `correlation_id` | `ID` | — |
| `actor` | `TEXT` | — |
| `source` | `TEXT` | — |
| `entity_kind` | `TEXT` | — |
| `entity_id` | `ID` | — |
| `operation` | `TEXT` | — |
| `occurred_at` | `UTC` | — |
| `recorded_at` | `UTC` | — |
| `before_json` | `JSON?` | — |
| `after_json` | `JSON?` | — |
| `reason` | `TEXT?` | — |

Indexes: `workspace_id,recorded_at`; `entity_kind,entity_id,recorded_at`; `command_id`.

#### `command_receipt` — M0 / L

Idempotency gate for commands; same ID different hash conflict.

| Column | Type | Key / default |
|---|---|---|
| `command_id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `request_hash` | `TEXT` | — |
| `result` | `JSON` | — |
| `committed_at` | `UTC` | — |

#### `backup_record` — M0 / L

Backup metadata only; file held outside DB.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `created_at` | `UTC` | — |
| `schema_version` | `INT` | — |
| `checksum` | `TEXT` | — |
| `local_ref` | `TEXT` | — |
| `verification_state` | `TEXT` | — |
| `verified_at` | `UTC?` | — |
| `error_code` | `TEXT?` | — |

### 5.2 Portfolio domain


#### `project` — M1 / C

Aggregate root, lifecycle và giá trị owner; health là derived.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `code` | `TEXT` | — |
| `name` | `TEXT` | — |
| `description` | `TEXT?` | — |
| `lifecycle` | `TEXT` | — |
| `previous_lifecycle` | `TEXT?` | — |
| `value_rating` | `INT?` | — |
| `activated_at` | `UTC?` | — |
| `resumed_at` | `UTC?` | — |
| `next_review_date` | `DATE?` | — |
| `pause_reason` | `TEXT?` | — |
| `created_at` | `UTC` | — |
| `updated_at` | `UTC` | — |
| `revision` | `INT` | `=0` |

Constraints: `UNIQUE(workspace_id,code)`; `CHECK(lifecycle IN ('Draft','Active','Paused','Completed','Archived'))`; `CHECK(value_rating BETWEEN 1 AND 5)`; `CHECK(lifecycle <> 'Paused' OR (pause_reason IS NOT NULL AND next_review_date IS NOT NULL))`.

Indexes: `workspace_id,lifecycle`; `workspace_id,next_review_date`.

#### `goal` — M1 / C

Goal và tiêu chí kết quả cấp project.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `title` | `TEXT` | — |
| `description` | `TEXT?` | — |
| `required` | `BOOL` | `=1` |
| `retired_at` | `UTC?` | — |
| `revision` | `INT` | `=0` |

Constraints: `UNIQUE(id,project_id)`.

#### `work_node` — M1 / C

Stable identity dùng chung milestone/task/action; subtype phải khớp kind.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `kind` | `TEXT` | — |
| `created_at` | `UTC` | — |
| `retired_at` | `UTC?` | — |

Constraints: `UNIQUE(id,project_id)`; `CHECK(kind IN ('Milestone','Task','Action'))`.

Indexes: `project_id,kind`.

#### `milestone` — M1 / C

Deliverable và mốc hiện tại; lịch/weight lấy từ plan revision.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK >work_node` |
| `project_id` | `ID` | `>project` |
| `goal_id` | `ID?` | — |
| `code` | `TEXT` | — |
| `title` | `TEXT` | — |
| `deliverable` | `TEXT?` | — |
| `revision` | `INT` | `=0` |

Constraints: `UNIQUE(id,project_id)`; `UNIQUE(project_id,code)`; `FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id)`; `FOREIGN KEY(goal_id,project_id) REFERENCES goal(id,project_id)`.

Indexes: `project_id`.

#### `phase` — M1 / C

Nhóm hiển thị optional trong milestone, không có progress riêng bắt buộc.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `milestone_id` | `ID` | `>milestone` |
| `name` | `TEXT` | — |
| `sort_order` | `INT` | `=0` |
| `retired_at` | `UTC?` | — |

Constraints: `UNIQUE(id,milestone_id)`.

#### `task` — M1 / C

Leaf hoặc container; estimate, readiness và acceptance hiện tại.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK >work_node` |
| `project_id` | `ID` | `>project` |
| `milestone_id` | `ID?` | — |
| `phase_id` | `ID?` | — |
| `parent_task_id` | `ID?` | — |
| `code` | `TEXT` | — |
| `title` | `TEXT` | — |
| `is_container` | `BOOL` | `=0` |
| `status` | `TEXT` | — |
| `goal` | `TEXT?` | — |
| `scope` | `TEXT?` | — |
| `input_spec` | `TEXT?` | — |
| `output_spec` | `TEXT?` | — |
| `next_action` | `TEXT?` | — |
| `estimate_minutes` | `MIN?` | — |
| `remaining_minutes` | `MIN?` | — |
| `dependency_reviewed` | `BOOL` | `=0` |
| `readiness_confirmed_revision` | `INT?` | — |
| `acceptance_review_required` | `BOOL` | `=0` |
| `created_at` | `UTC` | — |
| `updated_at` | `UTC` | — |
| `revision` | `INT` | `=0` |

Constraints: `UNIQUE(id,project_id)`; `UNIQUE(id,milestone_id)`; `UNIQUE(project_id,code)`; `FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id)`; `FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id)`; `FOREIGN KEY(phase_id,milestone_id) REFERENCES phase(id,milestone_id)`; `FOREIGN KEY(parent_task_id,project_id) REFERENCES task(id,project_id)`; `CHECK(phase_id IS NULL OR milestone_id IS NOT NULL)`; `CHECK(parent_task_id IS NULL OR parent_task_id<>id)`; `CHECK(status IN ('Backlog','Ready','InProgress','Blocked','InReview','Done','Cancelled'))`; `CHECK(status<>'Done' OR (remaining_minutes IS NOT NULL AND remaining_minutes=0))`.

Indexes: `project_id,status`; `milestone_id,status`; `parent_task_id`.

#### `dependency` — M1 / C

Graph finish-to-start prerequisite → dependent; có thể cross-project.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `prerequisite_node_id` | `ID` | `>work_node` |
| `dependent_node_id` | `ID` | `>work_node` |
| `created_at` | `UTC` | — |
| `retired_at` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Constraints: `CHECK(prerequisite_node_id<>dependent_node_id)`.

Indexes: `UNIQUE:prerequisite_node_id,dependent_node_id WHERE retired_at IS NULL`; `dependent_node_id,retired_at`; `prerequisite_node_id,retired_at`.

#### `criterion` — M1 / C

Identity AC của task/milestone; nội dung nằm ở revision.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `node_id` | `ID` | `>work_node` |
| `code` | `TEXT` | — |
| `retired_at` | `UTC?` | — |

Constraints: `UNIQUE(node_id,code)`; `UNIQUE(id,node_id)`.

#### `criterion_revision` — M1 / H

AC immutable, version và mandatory flag; không sửa AC đã nghiệm thu.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `criterion_id` | `ID` | `>criterion` |
| `version` | `INT` | — |
| `statement` | `TEXT` | — |
| `mandatory` | `BOOL` | `=1` |
| `created_at` | `UTC` | — |
| `reason` | `TEXT` | — |

Constraints: `UNIQUE(criterion_id,version)`; `CHECK(version>0)`; `UNIQUE(id,criterion_id)`.

#### `acceptance` — M1 / H

Owner sign-off immutable; invalidation là event riêng.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `node_id` | `ID` | `>work_node` |
| `node_revision` | `INT` | — |
| `plan_revision_id` | `ID?` | `>plan_revision` |
| `accepted_at` | `UTC` | — |
| `actor` | `TEXT` | — |
| `reason` | `TEXT` | — |
| `command_id` | `ID` | — |

Constraints: `UNIQUE(command_id,node_id)`; `UNIQUE(id,node_id)`.

Indexes: `node_id,accepted_at`.

#### `acceptance_result` — M1 / H

Kết quả từng AC tại version đã nghiệm thu.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `acceptance_id` | `ID` | `>acceptance` |
| `criterion_revision_id` | `ID` | `>criterion_revision` |
| `result` | `TEXT` | — |
| `attestation` | `TEXT?` | — |
| `evidence_refs` | `JSON` | — |
| `recorded_at` | `UTC` | — |

Constraints: `UNIQUE(acceptance_id,criterion_revision_id)`; `CHECK(result IN ('Pass','Fail','Attested','NotApplicable'))`; `CHECK(result<>'Attested' OR attestation IS NOT NULL)`.

#### `acceptance_invalidation` — M1 / H

Lịch sử reopen hoặc evidence mất hiệu lực; không xóa sign-off.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `acceptance_id` | `ID` | `>acceptance` |
| `reason` | `TEXT` | — |
| `invalidated_at` | `UTC` | — |
| `actor` | `TEXT` | — |
| `command_id` | `ID` | — |

Constraints: `UNIQUE(acceptance_id,command_id)`.

#### `blocker` — M2 / C

Blocker cụ thể, action gỡ, lịch review và resolution.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `node_id` | `ID` | `>work_node` |
| `kind` | `TEXT` | — |
| `summary` | `TEXT` | — |
| `severity` | `TEXT` | — |
| `next_action` | `TEXT?` | — |
| `next_review_date` | `DATE?` | — |
| `opened_at` | `UTC` | — |
| `resolved_at` | `UTC?` | — |
| `resolution` | `TEXT?` | — |
| `revision` | `INT` | `=0` |

Constraints: `CHECK(resolved_at IS NULL OR resolution IS NOT NULL)`.

Indexes: `node_id,resolved_at`.

#### `action_item` — M2 / C

Clarify, Unblock, Review, PlanProject, ContextReview; không mang weight.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK >work_node` |
| `project_id` | `ID` | `>project` |
| `target_node_id` | `ID?` | `>work_node` |
| `kind` | `TEXT` | — |
| `issue_key` | `TEXT` | — |
| `title` | `TEXT` | — |
| `estimate_minutes` | `MIN` | — |
| `status` | `TEXT` | — |
| `outcome` | `TEXT?` | — |
| `next_review_date` | `DATE?` | — |
| `created_at` | `UTC` | — |
| `closed_at` | `UTC?` | — |
| `revision` | `INT` | `=0` |

Constraints: `FOREIGN KEY(id,project_id) REFERENCES work_node(id,project_id)`; `CHECK(estimate_minutes>0)`; `CHECK(status IN ('Open','InProgress','Done','Cancelled'))`.

Indexes: `UNIQUE:project_id,issue_key WHERE closed_at IS NULL`; `project_id,status`.

#### `readiness_check` — M2 / H

7 tiêu chí owner-confirmed theo revision task; stale nếu đổi input.

| Column | Type | Key / default |
|---|---|---|
| `task_id` | `ID` | `>task` |
| `task_revision` | `INT` | — |
| `check_key` | `TEXT` | — |
| `passed` | `BOOL` | — |
| `reason` | `TEXT?` | — |
| `confirmed_at` | `UTC?` | — |

Constraints: `PRIMARY KEY(task_id,task_revision,check_key)`; `CHECK(check_key IN ('Goal','Scope','InputOutput','Dependency','Acceptance','NextAction','Estimate'))`.

### 5.3 Planning domain


#### `plan_revision` — M1 / H

Snapshot phạm vi/lịch một project; B0, B1, current chọn qua head.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `version` | `INT` | — |
| `parent_id` | `ID?` | — |
| `kind` | `TEXT` | — |
| `status` | `TEXT` | — |
| `reason` | `TEXT` | — |
| `created_at` | `UTC` | — |
| `approved_at` | `UTC?` | — |
| `approved_by` | `TEXT?` | — |

Constraints: `UNIQUE(project_id,version)`; `UNIQUE(id,project_id)`; `FOREIGN KEY(parent_id,project_id) REFERENCES plan_revision(id,project_id)`; `CHECK(version>0)`; `CHECK(kind IN ('Baseline','Current'))`; `CHECK(status IN ('Draft','Approved','Rejected'))`; `CHECK(status<>'Approved' OR (approved_at IS NOT NULL AND approved_by IS NOT NULL))`.

Indexes: `project_id,status`.

#### `plan_head` — M1 / C

Pointer riêng original/selected baseline/current; B0 không đổi.

| Column | Type | Key / default |
|---|---|---|
| `project_id` | `ID` | `PK >project` |
| `original_baseline_id` | `ID?` | — |
| `selected_baseline_id` | `ID?` | — |
| `current_plan_id` | `ID?` | — |
| `revision` | `INT` | `=0` |

Constraints: `FOREIGN KEY(original_baseline_id,project_id) REFERENCES plan_revision(id,project_id)`; `FOREIGN KEY(selected_baseline_id,project_id) REFERENCES plan_revision(id,project_id)`; `FOREIGN KEY(current_plan_id,project_id) REFERENCES plan_revision(id,project_id)`.

#### `plan_milestone` — M1 / H

Frozen membership, lịch, weight mode và rollup weight của revision.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `plan_revision_id` | `ID` | — |
| `project_id` | `ID` | — |
| `milestone_id` | `ID` | — |
| `start_date` | `DATE?` | — |
| `due_date` | `DATE?` | — |
| `due_exclusive` | `UTC?` | — |
| `timezone` | `TEXT` | — |
| `weight_mode` | `TEXT` | — |
| `rollup_weight` | `INT?` | — |
| `required` | `BOOL` | `=1` |
| `acceptance_spec` | `JSON` | — |

Constraints: `FOREIGN KEY(plan_revision_id,project_id) REFERENCES plan_revision(id,project_id)`; `FOREIGN KEY(milestone_id,project_id) REFERENCES milestone(id,project_id)`; `UNIQUE(plan_revision_id,milestone_id)`; `UNIQUE(id,project_id)`; `CHECK(weight_mode IN ('EffortMinutes','Points'))`; `CHECK(rollup_weight IS NULL OR rollup_weight>0)`; `CHECK(start_date IS NULL OR due_date IS NULL OR start_date<=due_date)`; `CHECK((due_date IS NULL)=(due_exclusive IS NULL))`.

Indexes: `milestone_id,plan_revision_id`.

#### `plan_leaf` — M1 / H

Leaf membership immutable sau approval; weight nullable cho draft/unknown.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `plan_milestone_id` | `ID` | — |
| `project_id` | `ID` | — |
| `task_id` | `ID` | — |
| `weight` | `INT?` | — |
| `planned_completion_date` | `DATE?` | — |
| `planned_completion_exclusive` | `UTC?` | — |
| `required` | `BOOL` | `=1` |
| `deliverable_spec` | `JSON` | — |

Constraints: `FOREIGN KEY(plan_milestone_id,project_id) REFERENCES plan_milestone(id,project_id)`; `FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id)`; `UNIQUE(plan_milestone_id,task_id)`; `CHECK(weight IS NULL OR weight>0)`; `CHECK((planned_completion_date IS NULL)=(planned_completion_exclusive IS NULL))`.

Indexes: `task_id`; `plan_milestone_id,planned_completion_exclusive`.

#### `baseline_mapping` — M1 / H

Owner-approved mapping gốc → current scope theo cặp revision.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `original_leaf_id` | `ID` | `>plan_leaf` |
| `current_plan_id` | `ID` | `>plan_revision` |
| `version` | `INT` | — |
| `mode` | `TEXT` | — |
| `reason` | `TEXT` | — |
| `approved_at` | `UTC` | — |
| `approved_by` | `TEXT` | — |

Constraints: `UNIQUE(original_leaf_id,current_plan_id,version)`; `CHECK(mode IN ('ReplacementAll','Removed','Unchanged','Unknown'))`.

#### `baseline_mapping_member` — M1 / H

Các replacement leaf cần đạt toàn bộ deliverable gốc.

| Column | Type | Key / default |
|---|---|---|
| `mapping_id` | `ID` | `>baseline_mapping` |
| `replacement_leaf_id` | `ID` | `>plan_leaf` |

Constraints: `PRIMARY KEY(mapping_id,replacement_leaf_id)`.

#### `calendar_rule` — M3 / C

Working windows theo weekday và effective range, versioned.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `weekday` | `INT` | — |
| `start_minute` | `INT` | — |
| `end_minute` | `INT` | — |
| `effective_from` | `DATE` | — |
| `effective_to` | `DATE?` | — |
| `timezone` | `TEXT` | — |
| `revision` | `INT` | `=0` |

Constraints: `CHECK(weekday BETWEEN 1 AND 7)`; `CHECK(start_minute>=0 AND end_minute<=1440 AND start_minute<end_minute)`; `CHECK(effective_to IS NULL OR effective_to>=effective_from)`.

Indexes: `workspace_id,weekday,effective_from`.

#### `calendar_exception` — M3 / C

Ngày nghỉ, override availability, commitments; UTC interval.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `local_date` | `DATE` | — |
| `timezone` | `TEXT` | — |
| `kind` | `TEXT` | — |
| `start_at` | `UTC?` | — |
| `end_at` | `UTC?` | — |
| `reason` | `TEXT` | — |
| `revision` | `INT` | `=0` |

Constraints: `CHECK(kind IN ('DayOff','Available','Commitment'))`; `CHECK((start_at IS NULL AND end_at IS NULL AND kind='DayOff') OR (start_at IS NOT NULL AND end_at IS NOT NULL AND end_at>start_at))`.

Indexes: `workspace_id,local_date`.

#### `allocation_revision` — M3 / C

Budget tuần đã duyệt, giữ lịch sử; snapshot policy/availability.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `week_start` | `DATE` | — |
| `timezone` | `TEXT` | — |
| `version` | `INT` | — |
| `status` | `TEXT` | — |
| `reserve_minutes` | `MIN` | — |
| `capacity_snapshot` | `JSON` | — |
| `approved_at` | `UTC?` | — |
| `reason` | `TEXT` | — |

Constraints: `UNIQUE(workspace_id,week_start,version)`; `CHECK(status IN ('Draft','Approved','Superseded'))`; `CHECK(status<>'Approved' OR approved_at IS NOT NULL)`.

Indexes: `UNIQUE:workspace_id,week_start WHERE status='Approved'`.

#### `allocation_item` — M3 / C

Budget theo project và tùy chọn ngày; không vượt capacity.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `allocation_revision_id` | `ID` | `>allocation_revision` |
| `project_id` | `ID` | `>project` |
| `local_date` | `DATE?` | — |
| `minutes` | `MIN` | — |

Indexes: `allocation_revision_id,project_id`.

#### `priority_override` — M3 / C

Override/pin có lý do và expiry, không bypass gate.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `kind` | `TEXT` | — |
| `payload` | `JSON` | — |
| `reason` | `TEXT` | — |
| `valid_from` | `UTC` | — |
| `valid_until` | `UTC?` | — |
| `revoked_at` | `UTC?` | — |
| `created_at` | `UTC` | — |

Constraints: `CHECK(valid_until IS NULL OR valid_until>valid_from)`.

Indexes: `project_id,valid_from`.

#### `daily_plan` — M3 / C

Một logical plan mỗi workspace/local date.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `local_date` | `DATE` | — |
| `timezone` | `TEXT` | — |
| `created_at` | `UTC` | — |

Constraints: `UNIQUE(workspace_id,local_date)`.

#### `daily_plan_revision` — M3 / C

Draft/Approved/Closed/Superseded; capacity input frozen.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `daily_plan_id` | `ID` | `>daily_plan` |
| `version` | `INT` | — |
| `base_revision_id` | `ID?` | `>daily_plan_revision` |
| `status` | `TEXT` | — |
| `available_minutes` | `MIN` | — |
| `commitment_minutes` | `MIN` | — |
| `buffer_minutes` | `MIN` | — |
| `net_minutes` | `MIN` | — |
| `input_revision` | `INT` | — |
| `rule_set_id` | `ID` | `>rule_set` |
| `created_at` | `UTC` | — |
| `approved_at` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Constraints: `UNIQUE(daily_plan_id,version)`; `CHECK(status IN ('Draft','Approved','Closed','Superseded'))`; `CHECK(net_minutes=max(0,available_minutes-commitment_minutes-buffer_minutes))`; `CHECK(status NOT IN ('Approved','Closed') OR approved_at IS NOT NULL)`.

Indexes: `UNIQUE:daily_plan_id WHERE status='Approved' OR status='Closed'`.

#### `daily_plan_item` — M3 / C

Stable logical item identity qua replan, link task/action và carry-over.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `daily_plan_id` | `ID` | `>daily_plan` |
| `node_id` | `ID` | `>work_node` |
| `carry_from_item_id` | `ID?` | `>daily_plan_item` |
| `created_at` | `UTC` | — |

Constraints: `UNIQUE(id,daily_plan_id)`.

Indexes: `node_id`.

#### `daily_plan_slot` — M3 / C

Membership/version, duration, pin, ordering, unscheduled reason.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `plan_revision_id` | `ID` | `>daily_plan_revision` |
| `item_id` | `ID` | `>daily_plan_item` |
| `start_at` | `UTC?` | — |
| `end_at` | `UTC?` | — |
| `duration_minutes` | `MIN` | — |
| `sort_order` | `INT` | — |
| `pinned` | `BOOL` | `=0` |
| `schedule_state` | `TEXT` | — |
| `reason_codes` | `JSON` | — |

Constraints: `UNIQUE(plan_revision_id,item_id)`; `CHECK(duration_minutes>0)`; `CHECK(schedule_state IN ('Scheduled','Unscheduled','Cancelled'))`; `CHECK((schedule_state='Scheduled' AND start_at IS NOT NULL AND end_at IS NOT NULL AND end_at>start_at) OR (schedule_state<>'Scheduled' AND start_at IS NULL AND end_at IS NULL))`.

Indexes: `plan_revision_id,sort_order`.

#### `plan_item_outcome` — M3 / H

Append-only kết quả timebox; không đồng nghĩa task accepted.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `item_id` | `ID` | `>daily_plan_item` |
| `status` | `TEXT` | — |
| `summary` | `TEXT?` | — |
| `recorded_at` | `UTC` | — |
| `actor` | `TEXT` | — |
| `command_id` | `ID` | — |

Constraints: `UNIQUE(item_id,command_id)`; `CHECK(status IN ('Pending','InProgress','Completed','Partial','Skipped','Cancelled'))`.

Indexes: `item_id,recorded_at`.

### 5.4 Execution domain


#### `work_session` — M2 / C

Một primary open session/device, timezone cố định; node là task/action.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `device_id` | `ID` | `>device` |
| `node_id` | `ID` | `>work_node` |
| `plan_item_id` | `ID?` | `>daily_plan_item` |
| `predecessor_id` | `ID?` | `>work_session` |
| `status` | `TEXT` | — |
| `work_kind` | `TEXT` | — |
| `timezone` | `TEXT` | — |
| `started_at` | `UTC` | — |
| `ended_at` | `UTC?` | — |
| `last_heartbeat_at` | `UTC?` | — |
| `revision` | `INT` | `=0` |

Constraints: `CHECK(status IN ('Running','Paused','Interrupted','Stopped'))`; `CHECK(work_kind IN ('Execution','Administration'))`; `CHECK(ended_at IS NULL OR ended_at>=started_at)`; `CHECK(status<>'Stopped' OR ended_at IS NOT NULL)`.

Indexes: `UNIQUE:device_id WHERE status IN ('Running','Paused')`; `node_id,started_at`; `device_id,started_at`.

#### `session_segment` — M2 / H

Active/pause interval, monotonic duration seconds, uncertain flag.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `session_id` | `ID` | `>work_session` |
| `kind` | `TEXT` | — |
| `start_at` | `UTC` | — |
| `end_at` | `UTC?` | — |
| `elapsed_seconds` | `INT?` | — |
| `confirmed` | `BOOL` | `=0` |
| `heartbeat_at` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Constraints: `CHECK(kind IN ('Active','Pause'))`; `CHECK(end_at IS NULL OR end_at>=start_at)`; `CHECK(elapsed_seconds IS NULL OR elapsed_seconds>=0)`; `CHECK(confirmed=0 OR (end_at IS NOT NULL AND elapsed_seconds IS NOT NULL))`.

Indexes: `UNIQUE:session_id WHERE end_at IS NULL`; `session_id,start_at`.

#### `session_adjustment` — M2 / H

Correction append-only; original segment không ghi đè.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `segment_id` | `ID` | `>session_segment` |
| `version` | `INT` | — |
| `corrected_start_at` | `UTC` | — |
| `corrected_end_at` | `UTC` | — |
| `confirmed_seconds` | `INT` | — |
| `reason` | `TEXT` | — |
| `actor` | `TEXT` | — |
| `recorded_at` | `UTC` | — |

Constraints: `UNIQUE(segment_id,version)`; `CHECK(corrected_end_at>=corrected_start_at AND confirmed_seconds>=0)`.

#### `session_overlap` — M6 / C

Cross-device overlap cần owner phân xử, không double count.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `session_a_id` | `ID` | `>work_session` |
| `session_b_id` | `ID` | `>work_session` |
| `start_at` | `UTC` | — |
| `end_at` | `UTC` | — |
| `resolution` | `JSON?` | — |
| `resolved_at` | `UTC?` | — |

Constraints: `CHECK(session_a_id<session_b_id AND end_at>start_at)`; `UNIQUE(session_a_id,session_b_id,start_at,end_at)`.

#### `checkpoint` — M2 / C

Checkpoint stream theo project/node/session; revision immutable.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `session_id` | `ID?` | `>work_session` |
| `created_at` | `UTC` | — |

Indexes: `project_id,node_id`.

#### `checkpoint_revision` — M2 / H

Draft/Pending/Confirmed version, structured context và provenance.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `checkpoint_id` | `ID` | `>checkpoint` |
| `version` | `INT` | — |
| `status` | `TEXT` | — |
| `summary` | `TEXT?` | — |
| `completed` | `JSON` | — |
| `remaining` | `JSON` | — |
| `blockers` | `JSON` | — |
| `decisions` | `JSON` | — |
| `next_action` | `TEXT?` | — |
| `remaining_minutes` | `MIN?` | — |
| `context_refs` | `JSON` | — |
| `source` | `TEXT` | — |
| `base_node_revision` | `INT?` | — |
| `base_plan_revision_id` | `ID?` | `>plan_revision` |
| `created_at` | `UTC` | — |
| `confirmed_at` | `UTC?` | — |
| `confirmed_by` | `TEXT?` | — |

Constraints: `UNIQUE(checkpoint_id,version)`; `CHECK(status IN ('Draft','Pending','Confirmed'))`; `CHECK(status<>'Confirmed' OR (confirmed_at IS NOT NULL AND confirmed_by IS NOT NULL AND summary IS NOT NULL AND next_action IS NOT NULL))`.

Indexes: `checkpoint_id,status,version`.

#### `review_record` — M3 / H

Daily/weekly/project review, snapshots và decisions; revision history.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `project_id` | `ID?` | `>project` |
| `kind` | `TEXT` | — |
| `period_start` | `DATE` | — |
| `period_end` | `DATE` | — |
| `timezone` | `TEXT` | — |
| `version` | `INT` | — |
| `status` | `TEXT` | — |
| `summary` | `JSON` | — |
| `decisions` | `JSON` | — |
| `approved_at` | `UTC?` | — |
| `created_at` | `UTC` | — |

Constraints: `CHECK(kind IN ('Daily','Weekly','Project'))`; `CHECK(period_end>=period_start)`; `CHECK(status IN ('Draft','Approved'))`; `CHECK(status<>'Approved' OR approved_at IS NOT NULL)`.

Indexes: `workspace_id,kind,period_start`; `project_id,period_start`.

#### `meaningful_activity` — M3 / H

Facts từ session/acceptance/review/Git; không dùng scan như hoạt động.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `kind` | `TEXT` | — |
| `source_key` | `TEXT` | — |
| `occurred_at` | `UTC` | — |
| `recorded_at` | `UTC` | — |
| `source_refs` | `JSON` | — |
| `invalidated_at` | `UTC?` | — |

Constraints: `UNIQUE(project_id,kind,source_key)`.

Indexes: `project_id,occurred_at`.

### 5.5 Intelligence domain


#### `evaluation_run` — M1 / H

Consistent as_of + input_revision + rule_version, reason/source trace.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `rule_set_id` | `ID` | `>rule_set` |
| `as_of` | `UTC` | — |
| `input_revision` | `INT` | — |
| `timezone` | `TEXT` | — |
| `trigger_key` | `TEXT` | — |
| `created_at` | `UTC` | — |

Constraints: `UNIQUE(workspace_id,trigger_key,rule_set_id,input_revision)`.

Indexes: `workspace_id,as_of`.

#### `progress_snapshot` — M1 / H

Historical actual/expected/gap theo cùng revision, nullable unknown.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `run_id` | `ID` | `>evaluation_run` |
| `project_id` | `ID` | `>project` |
| `milestone_id` | `ID?` | `>milestone` |
| `plan_revision_id` | `ID` | `>plan_revision` |
| `scope_kind` | `TEXT` | — |
| `earned_weight` | `INT?` | — |
| `total_weight` | `INT?` | — |
| `actual_ppm` | `INT?` | — |
| `expected_ppm` | `INT?` | — |
| `coverage_ppm` | `INT?` | — |
| `acceptance_state` | `TEXT` | — |
| `reasons` | `JSON` | — |
| `source_refs` | `JSON` | — |

Constraints: `CHECK(scope_kind IN ('Original','SelectedBaseline','Current'))`; `CHECK(actual_ppm BETWEEN 0 AND 1000000)`; `CHECK(expected_ppm BETWEEN 0 AND 1000000)`; `CHECK(coverage_ppm BETWEEN 0 AND 1000000)`; `CHECK(total_weight IS NULL OR total_weight>0)`; `CHECK(earned_weight IS NULL OR (earned_weight>=0 AND (total_weight IS NULL OR earned_weight<=total_weight)))`.

Indexes: `project_id,scope_kind,run_id`; `milestone_id,run_id`.

#### `engine_result` — M3 / R

Derived health/priority/capacity/clarity/forecast/focus, immutable per run; typed payload version.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `run_id` | `ID` | `>evaluation_run` |
| `project_id` | `ID?` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `kind` | `TEXT` | — |
| `result_key` | `TEXT` | — |
| `availability` | `TEXT` | — |
| `coverage_ppm` | `INT?` | — |
| `confidence` | `TEXT?` | — |
| `payload` | `JSON` | — |
| `payload_version` | `INT` | — |
| `reasons` | `JSON` | — |
| `source_refs` | `JSON` | — |
| `assumptions` | `JSON` | — |

Constraints: `UNIQUE(run_id,kind,result_key)`; `CHECK(availability IN ('Known','Unknown','NotApplicable','NotEligible','Conflict'))`; `CHECK(coverage_ppm BETWEEN 0 AND 1000000)`.

Indexes: `project_id,kind`; `node_id,kind`.

#### `recovery_scenario` — M5 / C

What-if/recovery proposal, inputs and tradeoffs; không mutate trực tiếp.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `run_id` | `ID` | `>evaluation_run` |
| `base_plan_revision_id` | `ID?` | `>plan_revision` |
| `status` | `TEXT` | — |
| `proposal` | `JSON` | — |
| `comparison` | `JSON` | — |
| `created_at` | `UTC` | — |
| `decided_at` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Constraints: `CHECK(status IN ('Draft','Approved','Rejected','Stale','Applied'))`.

### 5.6 Integration domain


#### `repository` — M4 / C

Repo identity logical, nhiều repo/project; không chứa machine path.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `label` | `TEXT` | — |
| `remote_fingerprint` | `TEXT?` | — |
| `status` | `TEXT` | — |
| `created_at` | `UTC` | — |
| `revision` | `INT` | `=0` |

Indexes: `project_id`.

#### `repository_binding` — M4 / L

Root path per device, current scan status; tuyệt đối không sync path.

| Column | Type | Key / default |
|---|---|---|
| `repository_id` | `ID` | `>repository` |
| `device_id` | `ID` | `>device` |
| `root_path` | `TEXT` | — |
| `status` | `TEXT` | — |
| `last_scan_at` | `UTC?` | — |
| `last_success_at` | `UTC?` | — |
| `last_error_code` | `TEXT?` | — |

Constraints: `PRIMARY KEY(repository_id,device_id)`; `UNIQUE(device_id,root_path)`.

#### `source_binding` — M4 / C

Một technical master/node hoặc project; source revision + stable external ID.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `entity_kind` | `TEXT` | — |
| `entity_key` | `TEXT` | — |
| `repository_id` | `ID?` | `>repository` |
| `adapter` | `TEXT` | — |
| `external_key` | `TEXT` | — |
| `source_revision` | `TEXT?` | — |
| `content_hash` | `TEXT?` | — |
| `last_observed_at` | `UTC?` | — |
| `master` | `BOOL` | `=0` |
| `retired_at` | `UTC?` | — |

Indexes: `UNIQUE:project_id,entity_kind,entity_key WHERE master=1 AND retired_at IS NULL`; `repository_id,external_key`.

#### `git_observation` — M4 / L

Read-only scan facts; branch, HEAD, dirty, file refs; local cache.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `repository_id` | `ID` | `>repository` |
| `device_id` | `ID` | `>device` |
| `observed_at` | `UTC` | — |
| `head_commit` | `TEXT?` | — |
| `branch` | `TEXT?` | — |
| `dirty` | `BOOL?` | — |
| `changed_refs` | `JSON` | — |
| `status` | `TEXT` | — |
| `source_hash` | `TEXT?` | — |

Indexes: `repository_id,device_id,observed_at`.

#### `git_activity` — M4 / H

Verified commit/remote activity dedup, không suy ra hours/Done.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `repository_id` | `ID` | `>repository` |
| `activity_kind` | `TEXT` | — |
| `external_key` | `TEXT` | — |
| `occurred_at` | `UTC` | — |
| `observed_at` | `UTC` | — |
| `metadata` | `JSON` | — |

Constraints: `UNIQUE(repository_id,activity_kind,external_key)`.

Indexes: `repository_id,occurred_at`.

#### `evidence` — M2 / C

Evidence ref test/commit/MR/attestation; không lưu source code.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `node_id` | `ID` | `>work_node` |
| `repository_id` | `ID?` | `>repository` |
| `kind` | `TEXT` | — |
| `safe_ref` | `TEXT` | — |
| `content_hash` | `TEXT?` | — |
| `verification_state` | `TEXT` | — |
| `recorded_at` | `UTC` | — |
| `verified_at` | `UTC?` | — |
| `invalidated_at` | `UTC?` | — |

Indexes: `node_id,verification_state`.

#### `agent_report` — M4 / L

Envelope report, hash, status, provenance; invalid content quarantine local.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID?` | `>project` |
| `node_id` | `ID?` | `>work_node` |
| `external_report_id` | `TEXT` | — |
| `schema_version` | `INT?` | — |
| `content_hash` | `TEXT` | — |
| `source` | `TEXT` | — |
| `base_revision` | `INT?` | — |
| `created_at` | `UTC?` | — |
| `received_at` | `UTC` | — |
| `status` | `TEXT` | — |
| `safe_payload` | `JSON?` | — |
| `reason_codes` | `JSON` | — |

Constraints: `CHECK(status IN ('Received','Invalid','PendingReview','Conflict','Applied','Rejected'))`.

Indexes: `UNIQUE:project_id,external_report_id,content_hash WHERE project_id IS NOT NULL`; `project_id,status`.

#### `change_proposal` — M4 / L

Unified import/agent/AI/manual diff candidate và approved intent.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `project_id` | `ID` | `>project` |
| `report_id` | `ID?` | `>agent_report` |
| `source_kind` | `TEXT` | — |
| `base_revision` | `INT` | — |
| `status` | `TEXT` | — |
| `safe_diff` | `JSON` | — |
| `source_refs` | `JSON` | — |
| `created_at` | `UTC` | — |
| `decided_at` | `UTC?` | — |
| `reason` | `TEXT?` | — |

Constraints: `CHECK(status IN ('PendingReview','Approved','Applying','Applied','Rejected','Conflict','Stale','Failed'))`.

Indexes: `project_id,status`.

#### `writeback_intent` — M4 / L

Saga file write-back, CAS hash, backup ref, read-back reconciliation.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `proposal_id` | `ID` | `>change_proposal` |
| `repository_id` | `ID` | `>repository` |
| `device_id` | `ID` | `>device` |
| `expected_hash` | `TEXT` | — |
| `intended_hash` | `TEXT` | — |
| `status` | `TEXT` | — |
| `backup_ref` | `TEXT?` | — |
| `created_at` | `UTC` | — |
| `updated_at` | `UTC` | — |
| `attempt_count` | `INT` | `=0` |
| `error_code` | `TEXT?` | — |

Constraints: `UNIQUE(proposal_id,repository_id,device_id)`; `CHECK(status IN ('Prepared','FileWritten','Reconciled','Conflict','Failed'))`.

#### `ai_request` — M5 / L

Provider/budget/consent metadata, sanitized proposal ref, no secret/raw prompt default.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `project_id` | `ID?` | `>project` |
| `proposal_id` | `ID?` | `>change_proposal` |
| `provider` | `TEXT` | — |
| `model` | `TEXT?` | — |
| `consent_at` | `UTC?` | — |
| `status` | `TEXT` | — |
| `input_refs` | `JSON` | — |
| `usage` | `JSON?` | — |
| `created_at` | `UTC` | — |
| `finished_at` | `UTC?` | — |
| `error_code` | `TEXT?` | — |

Indexes: `workspace_id,created_at`.

### 5.7 Sync domain


#### `sync_binding` — M6 / L

Cloud account mapping confirmed; dataset partition, no token.

| Column | Type | Key / default |
|---|---|---|
| `workspace_id` | `ID` | `PK >workspace` |
| `cloud_user_id` | `ID` | — |
| `remote_dataset_id` | `ID` | — |
| `state` | `TEXT` | — |
| `connected_at` | `UTC` | — |
| `last_sync_at` | `UTC?` | — |
| `last_error_code` | `TEXT?` | — |

#### `sync_outbox` — M6 / L

Atomic aggregate change, CAS base server revision, stable change ID.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `aggregate_kind` | `TEXT` | — |
| `aggregate_id` | `ID` | — |
| `base_server_revision` | `INT?` | — |
| `local_revision` | `INT` | — |
| `payload` | `JSON` | — |
| `payload_hash` | `TEXT` | — |
| `status` | `TEXT` | — |
| `created_at` | `UTC` | — |
| `acked_at` | `UTC?` | — |
| `attempt_count` | `INT` | `=0` |
| `next_retry_at` | `UTC?` | — |

Constraints: `CHECK(status IN ('Pending','Sending','Acked','Conflict','Error'))`.

Indexes: `workspace_id,status,next_retry_at`; `aggregate_kind,aggregate_id,local_revision`.

#### `sync_entity_version` — M6 / L

Local mapping aggregate -> server revision (not local revision).

| Column | Type | Key / default |
|---|---|---|
| `workspace_id` | `ID` | `>workspace` |
| `aggregate_kind` | `TEXT` | — |
| `aggregate_id` | `ID` | — |
| `server_revision` | `INT` | — |
| `last_synced_hash` | `TEXT` | — |
| `updated_at` | `UTC` | — |

Constraints: `PRIMARY KEY(workspace_id,aggregate_kind,aggregate_id)`.

#### `sync_cursor` — M6 / L

Pull cursor acknowledged only after durable apply/conflict capture.

| Column | Type | Key / default |
|---|---|---|
| `workspace_id` | `ID` | `>workspace` |
| `device_id` | `ID` | `>device` |
| `cursor` | `INT` | `=0` |
| `updated_at` | `UTC` | — |

Constraints: `PRIMARY KEY(workspace_id,device_id)`; `CHECK(cursor>=0)`.

#### `sync_inbox` — M6 / L

Remote change receipt with hash and durable applied/conflict state.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `remote_change_id` | `ID` | — |
| `remote_sequence` | `INT` | — |
| `payload_hash` | `TEXT` | — |
| `status` | `TEXT` | — |
| `received_at` | `UTC` | — |

Constraints: `UNIQUE(workspace_id,remote_change_id)`; `UNIQUE(workspace_id,remote_sequence)`.

#### `sync_conflict` — M6 / L

Keep base/local/remote versions; owner resolution creates new change.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `inbox_id` | `ID?` | `>sync_inbox` |
| `aggregate_kind` | `TEXT` | — |
| `aggregate_id` | `ID` | — |
| `base_revision` | `INT?` | — |
| `remote_revision` | `INT` | — |
| `base_payload` | `JSON?` | — |
| `local_payload` | `JSON` | — |
| `remote_payload` | `JSON` | — |
| `status` | `TEXT` | — |
| `resolution` | `JSON?` | — |
| `created_at` | `UTC` | — |
| `resolved_at` | `UTC?` | — |

Constraints: `CHECK(status IN ('Open','Resolved','Superseded'))`; `CHECK(status<>'Resolved' OR (resolved_at IS NOT NULL AND resolution IS NOT NULL))`.

Indexes: `workspace_id,status`; `aggregate_kind,aggregate_id`.

#### `tombstone` — M6 / C

Delete marker with retention and server sequence; stale replay rejected.

| Column | Type | Key / default |
|---|---|---|
| `id` | `ID` | `PK` |
| `workspace_id` | `ID` | `>workspace` |
| `entity_kind` | `TEXT` | — |
| `entity_id` | `ID` | — |
| `deleted_at` | `UTC` | — |
| `retain_until` | `UTC` | — |
| `server_sequence` | `INT?` | — |
| `reason` | `TEXT` | — |

Constraints: `UNIQUE(workspace_id,entity_kind,entity_id)`; `CHECK(retain_until>=deleted_at)`.

## 6. Invariants — database vs domain enforcement

SQL CHECK validates single-row shape, FK validates identity existence and selected project boundaries, UNIQUE ensures stable identity and idempotency. Business invariants spanning several rows need one application command/transaction over a consistent snapshot; do not assume EF navigation or UI validation enforces them. Validate on import and sync too. All owner commands use expected workspace/aggregate revision, command ID and input hash; reject stale. Server sync must revalidate aggregate constraints independently of client.

| ID | Invariant | Enforcement |
|---|---|---|
| DB-01 | Exactly one subtype per work_node; kind matches subtype; same project | Domain transaction + composite FK; node and subtype created together |
| DB-02 | All rows belong to one local workspace; references cannot cross dataset (except dependencies within same workspace) | Domain; one workspace DB; cloud dataset composite FK and RLS |
| DB-03 | Task parent same project/milestone, no tree cycle; only leaves carry weight and execute | Composite FK + graph validator; container transition has scope revision |
| DB-04 | Phase belongs to task milestone; task/milestone/goal codes stable | Composite FK, UNIQUE; code reuse/retirement policy domain |
| DB-05 | Dependency distinct, no cycle, finish-to-start leaf/milestone only; dependent executable leaf; no cancelled satisfaction | SQL self/duplicate gate + DAG traversal on all active edges; no partial commit |
| DB-06 | Seven readiness checks current revision, dependencies satisfied, no blocker; WIP <= cap for new start | Domain; read under writer transaction; existing task resume exception |
| DB-07 | Valid task state transitions; Done needs accepted current AC + no known Fail, remaining 0 | SQL enum/remaining check + domain state machine; acceptance + status atomic |
| DB-08 | Acceptance results belong to node's exact AC revision; mandatory set frozen in sign-off; evidence refs exist and validated | Domain; check criterion → node path; audit snapshot; no free-text ID substitution |
| DB-09 | Baseline/head pointers are approved, same project, correct kind; original B0 never changes once set | Composite FK + guarded command; reject UPDATE B0; approved plan children immutable |
| DB-10 | Unique leaf per project plan revision across milestones; current leaf task/milestone relationship valid; no parent weight | Domain set validation; SQL UNIQUE within each milestone |
| DB-11 | Baseline split/merge mapping references matching baseline leaf and approved current revision, replacement members match current revision | Domain; mapping of each tracked baseline (original/selected); no invented credit; removed can preserve prior valid acceptance |
| DB-12 | Baseline weights positive and complete; schedule complete when approving baseline; current incomplete allowed with Unknown | CHECK + domain; exception planned beyond due requires reason |
| DB-13 | Capacity non-negative; windows union; approved allocation not over budget; slots fit net time and availability, no overlap | SQL scalar checks + domain interval sweep (local calendar converted UTC) |
| DB-14 | Exactly one effective approved/closed daily revision per day; replan preserves pinned/completed; same plan slot membership | SQL partial unique + domain; supersede old and insert new in same tx |
| DB-15 | Daily item carry-over links original item/target, no duplicate active carry for target/timebox; no phantom task | Domain; slot item and revision must share daily_plan_id |
| DB-16 | Max one open primary per device (Running/Paused); interrupted requires review; desired online owner lease | Partial unique + domain + optional server lease, not promised offline |
| DB-17 | Segment interval valid and non-overlap, at most one open segment; active elapsed monotonic, pause never credited | SQL checks + unique; domain interval sweep; correction uses effective segment and revalidates |
| DB-18 | Cross-device overlapping time union once for portfolio; exclude overlaps from project allocation/throughput until resolved | Analytics interval union; session_overlap owner resolution; no progress mutation |
| DB-19 | Checkpoint Confirmed requires explicit summary/remaining/next action and blockers known/none; new Pending doesn't replace latest Confirmed | SQL minimal checks + domain semantics; scope/task revision freshness; immutable revision history |
| DB-20 | Approved daily plan, accepted scope, AC, checkpoint history and snapshots not silently overwritten | Domain write whitelist; DB access limited to module repository; migration tests |
| DB-21 | Snapshot based on one input revision and rule version; no stale result applied as fresh | Evaluation run immutable + compare revision before publish; dedup logical target+scope+run in domain |
| DB-22 | Source ownership one technical master; report ID+hash idempotent; same ID different hash conflict | Partial unique + reconciliation transaction; validate same project and source mapping |
| DB-23 | No credential/raw source in sync/audit/export; sanitize all JSON, URLs, refs; no arbitrary command from input | Strict DTO allowlist, bounded parser, redaction; secret scanning as defense in depth |
| DB-24 | Sync change CAS by aggregate revision; no silent merge critical edits; cursor advances after durable apply/conflict | Local transaction + server RPC/transaction; idempotency ledger; no clock winner |
| DB-25 | Tombstone prevents resurrection; no purge before retention and required device ack | Server+local policy; revoke stale device/full resync only explicit owner action |
| DB-26 | Current acceptance invalidated on reopen; historical acceptance preserved; dependent Done review required | Domain; no destructive history rewrite; block future execution until revalidated |

### 6.1 Identity and references

`work_node` identity stable even after milestone/task retired. `task.milestone_id` denotes current placement, historical scope reads `plan_leaf → plan_milestone`, never reconstructs old plan from current task rows. `plan_leaf.deliverable_spec` and `plan_milestone.acceptance_spec` store frozen title/AC revision IDs, mandatory flags and deliverable definition at approval. `acceptance` records exact `node_revision`, plan revision if applicable, results and evidence refs; original deliverable equivalence confirmed by owner mapping. Identity of original/selected baseline mapping is `(baseline_leaf_id,current_plan_id,version)` even though reference field named `original_leaf_id`; it can reference B0 or B1. Mapping versions immutable; latest approved version applies. Use explicit empty replacement for Removed, require nonempty for ReplacementAll. If mapping is Unknown, actual baseline Unknown, not zero. A task can have no milestone when backlog; no weight until plan membership. `work_node` Action may target milestone/task, or null for project-level actions, never itself; cross-project dependency is allowed but action target must be same project. `node_id` used in general tables validates compatible subtype by command.

### 6.2 History semantics

Immutable after approval: plan_revision contents, plan_milestone, plan_leaf, criterion_revision, acceptance/result, checkpoint_revision, session_adjustment, audit_event, rule_set, progress_snapshot and evaluation_run. Drafts may be edited until approval with expected revision; history transition (Superseded/Closed) is only metadata and logged, not changing approved content. `acceptance_invalidation` append-only; acceptance effective if latest appropriate sign-off not invalidated and no unresolved review_required. `session_segment` mutable until closed/confirmed; later correction only append. `meaningful_activity.invalidated_at` records correction, not destructive delete. `review_record` versions cannot both be effective for same project/global period; validator handles nullable project key. `engine_result` cache may be expired/recomputed, historical signed-off explanations used by decisions should be captured in plan/recovery/audit snapshots (not depend on cache retention). `evaluation_run` with referenced history cannot purge. `rule_set` config schema registry has all keys from BR §2; values validated before activation, defaults reset creates new version.

### 6.3 Structured JSON contracts (logical shape)

| Field | Required logical shape / validation |
|---|---|
| rule_set.config | schema_version, rule keys, thresholds, weight map, timezone policy; validate weights sum=100 |
| plan_leaf.deliverable_spec / plan_milestone.acceptance_spec | title, scope, deliverable, mandatory criterion_revision_ids, source refs, captured_at |
| acceptance_result.evidence_refs | evidence IDs and verified/ref metadata; validate belongs to node; attestation mandatory when result Attested |
| checkpoint_revision.* | completed/remaining/blockers/decisions arrays with text and optional safe refs; context_refs includes branch, commit, repo ID, relative file refs, AC/evidence IDs, pending unknown flags |
| engine_result.payload | typed by kind + payload_version: Health severity, priority 5 factor raw/normalized/weight, coverage, effective score/override; capacity intervals; forecast scenarios, blockers and confidence; clarity checklist; focus allocation and thresholds |
| reasons / reason_codes | list of `{code,target_id?,detail?,source_ref?}` or enum codes where context implicit; registry BR §16 |
| allocation_revision.capacity_snapshot | timezone/calendar revision, available/commitment/buffer/net and approved day allocations |
| recovery_scenario.proposal/comparison | alternatives, source revisions, delta scope/deadline/effort/capacity, other projects impact, unknowns; no direct execution |
| sync_outbox.payload / sync_conflict.* | versioned aggregate envelope, stable IDs, base server revision, operations with allowlisted fields; no local path, token or untrusted raw report |
| audit before/after | redacted allowed fields, old/new revision, reason, actor/source; not entire database or source file |
| change_proposal.safe_diff | typed allowlisted changes, exact source refs/base revisions, assumptions, validation errors; no shell command |
| review_record.summary/decisions | planned/actual confirmed/uncertain, accepted tasks, carried items, allocation/forecast snapshots, decisions and next review |

JSON fields have schema version via containing record or envelope; define and pin schemas in INTEGRATION_SPEC. Do not query core joins via JSON; evidence refs are validated by domain rather than relational join in reference, option to normalize into acceptance_evidence when many-to-many query becomes hot. Local date formats, UUID format, textual size limits, type affinity, enum coverage and JSON field schema need app validators and migration tests; reference DDL is not strict-type production hardening.

## 7. Transaction boundaries & write protocol

All commands validate source ownership, expected revision, actor, active constraints; one writer connection transaction (short, no await external I/O while holding write lock). Insert command receipt and audit with mutation; if M6 enabled, create sanitized outbox event in same transaction. After commit enqueue invalidation; computations run from immutable read snapshot and publish only if revision current (historical output clearly tagged). Duplicate same command/hash returns prior result, different hash conflict. SQLite busy retry bounded with backoff, no UI freeze. Local `workspace.revision` increments once per semantic commit; local device setting/cache/log/heartbeat updates don't necessarily invalidate domain plan; session confirmed updates do. Server uses independent revision per aggregate, not workspace counter.

| Command | Atomic writes / validation | After commit |
|---|---|---|
| RegisterProject | project, goal, node(s)/subtype(s), plan head draft, source binding as appropriate, audit | Refresh portfolio, Needs Planning |
| ApproveScopeRevision | validate expected head, membership/AC/dependency graph; insert approved revision+children+mapping, move head, audit, outbox | Snapshot progress; invalidate health/forecast/priority/plan |
| SetBaseline | first approved baseline sets B0 once; later rebaseline only selected head; preserve original | Compare historical and current gaps |
| MarkTaskReady | validate all 7 current checks/dependencies; task revision/status, audit | Refresh eligibility |
| StartSession | validate task/action, project, WIP, device session lock; start session+active segment; update task if Ready | heartbeat timer |
| Pause/Resume/Stop | segment close/open, session state and heartbeat, optional Pending checkpoint on stop | Analytics/context update |
| SwitchProject | stop/pause old as appropriate (switch closes old), save checkpoint or Pending; create new session after gate, never two open | Load context or show actionable error |
| AcceptTask | owner sign-off; result rows, task status Done and remaining=0, audit | Recompute progress; release eligible dependents |
| AcceptMilestone | verify current required leaves/AC/prerequisites; sign-off at exact revision | Progress/health/project review |
| Reopen | invalidation record, task state/remaining and dependent review flags, audit | Recompute graph, gap and forecast |
| ApproveDailyPlan/Replan | check pins/completed/capacity; supersede old, insert approved revision/slots; retain item IDs | Update Today view |
| ApplyReview | persist approved review and carry-over logical links; approved changes separately validated | Update allocation/planner inputs |
| ConfirmCheckpoint | append confirmed revision after matching source and target revision | Resume freshness |
| ImportReport | validate schema/hash, quarantine or candidate + review inbox; no automatic Done | Notify owner |
| ApproveProposal (repo master) | prepare intent and audit only | Filesystem saga below |
| ApplyRemoteChange | validate CAS/idempotency/source, domain transaction or durable conflict; inbox + cursor | Recompute affected subset |
| ResolveConflict | choose/merge diff, validate latest revisions and invariants, append resolution/outbox | Retry push; keep conflict if server moved |

### 7.1 Filesystem vs database — no distributed transaction fiction

1. Owner approves diff with expected manifest hash; persist writeback_intent Prepared in DB. Don't apply linked task state yet.
2. Adapter acquires app-level repo lock, rechecks source hash, validates target path and content. Write temp files and backup originals, atomic replace per file where supported. Multi-file protocol needs manifest generation/commit marker or journal, not assumed atomic across files.
3. Record FileWritten only when intended hashes observed; crash recovery compares expected/intended/actual on startup (if intended present, reconcile; if original present, retry safely; otherwise conflict). Read-back validates schema, source and whole aggregate.
4. Commit authoritative projection, audit, proposal Applied, intent Reconciled in DB together; sync approved projection only. On failure leave pending/conflict, not Done. User edits between steps are conflicts, not overwrite. Integration spec defines exact journal and backup retention.

## 8. Queries, indexes & performance

Reference indexes are workload-driven, not exhaustive production tuning. Each FK high-volume child needs prefix index (especially acceptance_result, criterion_revision, plan leaves, session segments, sync child). Composite index order follows equality prefix then range/order. No indexing JSON blobs unless demonstrated need. Index every primary and uniqueness via DB; avoid duplicate indexes with same left prefix where not needed. SQLite enable `PRAGMA foreign_keys=ON` for every connection before transaction; verify `foreign_key_check` after migration/import. WAL mode + busy timeout on local supported filesystem, one writer; no live SQLite DB on shared network/cloud folder. Keep transactions short; page query results and avoid EF N+1. `AsNoTracking` for projections; use parameterized queries.

| Screen / query | Query strategy | Index / constraint |
|---|---|---|
| Portfolio | project filter lifecycle + latest derived result by valid run | project(workspace_id,lifecycle), engine_result(project_id,kind), evaluation_run(workspace_id,as_of) |
| Current roadmap | plan_head → current revision → plan_milestone → plan_leaf → task + effective acceptance | unique revision/milestone, unique leaf membership, task(milestone_id,status) |
| Weighted progress | aggregate current membership and valid acceptance at revision; no join to session | plan_leaf(plan_milestone_id,planned_completion_exclusive), acceptance(node_id,accepted_at) |
| Dependency candidates | adjacency list both directions, graph validation in memory on snapshot | dependency(prerequisite_node_id,retired_at), (dependent_node_id,retired_at) |
| Resume | project/node, latest confirmed checkpoint across streams, pending independently | checkpoint(project_id,node_id), checkpoint_revision(checkpoint_id,status,version) |
| Today | one daily_plan + active approved revision and slots ordered, outcomes latest | UNIQUE(workspace_id,local_date), slot(revision,sort_order), outcome(item_id,recorded_at) |
| Session analytics | confirmed intervals intersect window; correction/overlap view | work_session(node_id,started_at), session_segment(session_id,start_at) |
| Notifications | open episodes, severity and device delivery history | notification_episode(workspace_id,resolved_at,severity), delivery(episode_id,device_id,attempted_at) |
| Agent review | pending report/proposal by project; hash dedup | report(project_id,status), proposal(project_id,status) |
| Sync | pending outbox by retry time; sequence ordered pull | outbox(workspace_id,status,next_retry_at), inbox UNIQUE(workspace_id,remote_sequence) |
| History charts | project + scope + run; page by as_of | progress_snapshot(project_id,scope_kind,run_id), evaluation_run(workspace_id,as_of) |

Example query (latest confirmed checkpoint, not latest draft):

```sql
SELECT c.id, r.* FROM checkpoint c
JOIN checkpoint_revision r ON r.checkpoint_id = c.id
WHERE c.project_id = :project_id AND c.node_id = :node_id
  AND r.status = 'Confirmed'
ORDER BY r.confirmed_at DESC, r.version DESC, r.id DESC LIMIT 1;
```

Owner should see newer pending separately; if confirmed_at tie stable ID resolves display ordering (not correctness/conflict). Work session overlapping ranges use [start,end), not closed interval. Fetch session intervals that began before window and intersect it; don't filter by started_at >= window start only. Use `EXPLAIN QUERY PLAN` on seeded 20 projects/10,000 tasks + realistic history, benchmark startup/dashboard and RAM/CPU PRD on Windows target machine. No performance measurements claimed here. Derived cache rebuild on schema/rule change; never discard business history used in baseline/acceptance/audit. For full search, basic parameterized search initially; optional FTS for docs metadata later, not RAG.

## 9. Local-first + Supabase sync data design (M6)

No Supabase connection/project created. Local app remains operational without cloud. PostgreSQL schema is separate migration stream; not copy SQLite file or SQL literally. Use Supabase Auth for cloud identity, app retains stable workspace/device UUID offline. Cloud private schema stores aggregate payload + revisions and canonical relational projections as needed; prefer a small sync API over exposing 70 tables for arbitrary writes. Cloud row ownership on `dataset_id` and owner user ID. This is a design, not deployed/verified Postgres migration.

### 9.1 Server logical ERD

```mermaid
erDiagram
    AUTH_USERS ||--o{ CLOUD_DATASET : owns
    CLOUD_DATASET ||--o{ CLOUD_DEVICE : registers
    CLOUD_DATASET ||--o{ CLOUD_AGGREGATE : versions
    CLOUD_DATASET ||--o{ CLOUD_CHANGE : commits
    CLOUD_DEVICE ||--o{ CLOUD_CHANGE : submits
    CLOUD_DEVICE ||--o| DEVICE_ACK : acknowledges
    CLOUD_DATASET ||--o{ CLOUD_TOMBSTONE : retains
    CLOUD_DATASET ||--o| OWNER_SESSION_LEASE : coordinates
```

| Server table (logical) | PK / FK / important columns |
|---|---|
| cloud_dataset | dataset_id uuid PK; owner_id uuid FK auth.users; workspace_id uuid; next_sequence bigint; UNIQUE(owner_id,workspace_id) |
| cloud_device | (dataset_id,device_id) PK, FK dataset; label, registered_at, revoked_at, last_seen_at |
| cloud_aggregate | (dataset_id,aggregate_kind,aggregate_id) PK; server_revision bigint >0; schema_version, payload jsonb, payload_hash, updated_at; tombstoned flag |
| cloud_change | (dataset_id,sequence) PK; UNIQUE(dataset_id,change_id); composite FK dataset/device; aggregate key, base/new server revision, request hash, validated payload/change envelope, accepted_at |
| device_ack | (dataset_id,device_id) PK/FK cloud_device; last_sequence bigint >=0, acknowledged_at |
| cloud_tombstone | (dataset_id,entity_kind,entity_id) PK; delete_sequence, deleted_at, retain_until, reason |
| owner_session_lease | dataset_id PK/FK; device_id composite FK, lease_token hash, expires_at, version; optional online coordination, no offline guarantee |

Cloud aggregate boundaries: project technical aggregate (scope/head/tasks/AC/dependencies), daily plan aggregate (per day), calendar/allocation aggregate, rule set/settings, checkpoint stream, append-only session/history, review. Critical cross-project graph or cross-aggregate update validates all affected revisions in one command; do not accept partial changes. Server aggregate JSON is a transport/persistence envelope with versioned typed schema and validation, **not** an excuse to bypass invariants. Choose normalized server projections for any server query/constraint needed; maintain in same transaction. Server must validate structural and owner authorization plus semantic invariants on relevant aggregate graph (e.g. cross-project cycles, acceptance, approved revision conflict). If a rule cannot safely validate, reject/require review; no blind generic JSON writes. Integration spec must define full server schema/RPC/validator and max payload. Store no repo source or absolute path.

### 9.2 Sync protocol

- Push ordered pending changes per aggregate; one in flight per aggregate; later local changes may be coalesced only when history/idempotency preserved. Base server revision is last ack, not local version. First create base null/0 per agreed protocol. `change_id` + request hash dedup; same ID different hash error. Server validates device registered and not revoked, auth user owns dataset, schema version, aggregate CAS, all domain rules. Commit aggregate(s), tombstone, append change and sequence under dataset lock (monotonic commit order) atomically. Return ack/new revisions, change sequence. No server revision increment for duplicate.
- Pull changes after durable cursor ordered by sequence; pagination. Validate payload; apply parents before children in envelope, transaction. If local unsent changes overlap, capture base/local/remote, mark conflict, persist inbox, then advance cursor (don't lose remote payload). Unknown schema stops at that change, requires upgrade/quarantine with explicit durable mechanism; no skipping silently. Ack highest durable sequence only after apply or conflict stored. Server remote ack cannot imply local success before commit.
- Concurrent edits: append history union by IDs after validation; limited independent metadata auto-merge (tag add only if same base available and no removal); critical status/scope/deadline/graph/plan/priority conflict review even disjoint fields within aggregate. Delete wins visibility; edit retained as conflict; restore explicit new version. Sync conflict freezes affected auto execution only, other projects continue.
- Git linked projection sync carries provenance. On receiving remote technical projection, compare actual local manifest; mismatch review, don't overwrite repo. Remote technical change cannot mutate local repo without owner approved writeback. Local machine path mapping independent, missing path relink.
- Offline sessions may overlap; both stored, overlap union analytics, owner allocates or trims. Optional online lease advisory with expiry + token, not source of truth about historical execution. Offline reconnect doesn't retroactively erase session.
- Retry with backoff, network/auth errors leave Pending; recover Sending on restart. Synced only when outbox ack and pull current; conflict/error visible. On disconnect retain DB, disable sync; different account explicit dataset mapping/new workspace, never upload silently. Restore from backup pauses sync and compares current server revision before replay; stale cursor/outbox cannot resurrect tombstone.
- Tombstone retain >=90 days and until all relevant active devices ack delete sequence. Explicitly revoke stale device before purge and require full snapshot resync (not replay old edits). Full resync fetches snapshot at watermark, validates local unsent changes against it; owner conflict review. Never physically delete history automatically because 90 days elapsed.

### 9.3 Security / RLS

Use publishable key + authenticated owner session; never service-role/secret key in WPF. Dataset ownership must come from trusted `auth.uid()` and dataset row, not user-editable JWT metadata. All exposed tables enable RLS; use explicit grants, private schema for internal tables and no anonymous data access. Public API preferably scoped read functions plus validated mutation RPC; direct generic INSERT/UPDATE/DELETE revoked. Example ownership policy shape for an exposed read-only dataset table (illustrative, not deploy script):

```sql
alter table public.cloud_dataset enable row level security;
create policy owner_read_dataset on public.cloud_dataset
  for select to authenticated
  using (owner_id = (select auth.uid()));
```

Child policies use dataset ownership check and indexed dataset FK, composite keys prevent cross-dataset references. UPDATE if explicitly exposed needs USING + WITH CHECK and SELECT policy; cannot change owner_id/dataset_id via client. Prefer security invoker; if privileged RPC absolutely necessary, isolate function, revoke default public execute, fixed search_path, explicit auth/ownership/device and input validation, least privilege, independent server tests. RLS alone doesn't enforce business semantics. Views use security_invoker where supported or not exposed. Server tests two accounts, anonymous, revoked device, forged dataset IDs, stale CAS, conflict, service-role isolation. Review Data API exposure config/GRANT when M6 implemented.

## 10. Backup, migrations, retention and privacy

- Local db under user app data; ACL per Windows user. SQLite not encrypted by default; device encryption/BitLocker and optional encrypted backup recommended; encryption threat model and key storage decision in SYSTEM_ARCHITECTURE. Credential store protected, never included in backups. Repo source/paths excluded from portable export by default. Full local DB backup can contain device paths; require explicit opt-in for such backup + local encryption, otherwise use sanitized snapshot with device bindings removed (don't claim full DB backup is redacted by default).
- Consistent SQLite backup via supported backup API/snapshot, not copying live WAL files. Before migration/restore create verified backup. Hash/checksum, schema version and manifest, test restore temp DB `integrity_check` + `foreign_key_check`, semantic validation, close active connections and atomic swap, rollback on failure. Never overwrite original on disk full. Daily/weekly retention 7/4 per BR, preserve last verified good. Backup record local metadata does not prove backup contents recoverable; test restore.
- EF Core migrations by module/release, local database schema version; use single schema migration lock and transactions where supported; rebuild table safely for unsupported ALTER. Preserve UUIDs, history, null semantics and revision heads; no destructive reset on mismatch. Backfill explicit Unknown instead of fabricate facts. Upgrade test from each supported prior release. Postgres migrations separate provider; conversion mapping explicit. Version gates: clients older than required sync schema read-only/review, no corrupt writes.
- Retention: business audit, approval, checkpoint history, scope revisions and historical progress retained until explicit archive/export/purge; no silent deletion. Derived cache can prune by age only when not needed by approved records; evaluation run referenced by progress preserved. Technical scans/notifications logs configurable; proposed local defaults git_observation 30d, notification delivery 90d, diagnostics 30d, derived result cache 30d; keep latest successful scan and unresolved evidence/conflict. These are new proposed defaults, not owner-approved. Purge command preview graph of FK dependents, export first, tombstone sync, then transaction ordered children before parents. Project Archive preferred; deleting task/milestone never implicitly deletes baseline credit or history. Hard-delete historical aggregate only explicit whole-history purge (warn impact).
- Data minimization: no keylogging, full source snapshots or secrets; raw invalid report quarantined outside canonical DB only after redaction, bounded size and retention; store hash/error code if unsafe. Evidence safe refs relative or sanitized HTTPS (strip credential/query token); AI request stores metadata not raw prompt by default; scoped context/consent/budget before sending. Audit sensitive before/after allowlist.

## 11. Example: E-commerce Web Demo scope change

Illustrative IDs are symbols, production UUIDs. No real repository accessed.

| Record | Value |
|---|---|
| Project | P-Ecommerce Active |
| Milestone | M-WebDemo |
| B0 / current C0 | A=120, B=180, C=240, D=60 effort minutes; total 600 |
| Acceptance | A, B valid owner sign-off, earned 300 |
| Current revision C1 | Add E weight 400, total 1000; reason extra requirement |
| Head | original=B0, selected=B0, current=C1 |
| Progress snapshot | B0 50%, C1 30%; gap by each own schedule |
| Sessions | C 70 minutes confirmed, task still InProgress |
| Checkpoint | C next action, remaining estimate and blockers; newer Pending not replacing Confirmed |

B0 weights remain unchanged, C1 new leaves use new IDs but same task IDs for unchanged deliverables. Add owner-approved mapping for baseline equivalence. A/B acceptance remains valid if deliverables unchanged. If C split into C-a and C-b, C original weight earned only after both replacement deliverables accepted with mapping; if unknown, baseline actual Unknown. No session duration contributes direct progress. When user changes deadline, C2 revision freezes new schedule; B0 date/old snapshots remain. Forecast computed from remaining effort/calendar; no field overwriting original/current date. If task T010 done later, acceptance+status transition triggers new evaluation run.

## 12. Release migration plan and module boundaries

| Release | Tables/features introduced (dependency order adjusted at implementation) |
|---|---|
| M0 | workspace/device/rule_set/settings/audit/command_receipt/backup. SQLite, backup, migrations. |
| M1 | project/goal/work_node/milestone/phase/task/dependency/criterion/acceptance + plan revisions/head/leaves/mapping, evaluation/progress. Basic acceptance evidence metadata required even before Git. |
| M2 | blocker/action/readiness/session/segments/adjustment/checkpoint/evidence. Add minimal manual evidence in M1 if needed for acceptance; full evidence metadata here. |
| M3 | calendar/allocation/priority/daily plan/slots/outcome/reviews/activity/engine_result/notifications. Backfill nullable session.plan_item_id FK after daily_plan_item exists. |
| M4 | repository/binding/source/git facts/agent_report/change_proposal/writeback. Add nullable evidence.repository_id FK when repository exists; manual evidence before M4. |
| M5 | recovery_scenario/ai_request + typed forecasts and explanations. |
| M6 | session_overlap, sync_binding/outbox/entity_version/cursor/inbox/conflict/tombstone, separate server schema and auth. |

Reference DDL creates all tables together (forward references supported by SQLite). Phased migrations must create target tables first or defer nullable FK columns/add via migration; never ship a schema with unresolved references. Specifically `work_session.plan_item_id` M3, `evidence.repository_id` M4, `acceptance.plan_revision_id` M1 after plan tables. M2 task readiness/blocker/action requirements need minimal M1 manual planning gate to avoid allowing invalid task completion; full UI and automation M2. M3 calendar required before forecast; M5 consumes earlier facts. M4 integration does not require M6 cloud. If Sync introduced later, initial upload is explicit approved bootstrap snapshot with revisions, not reusing old audit events as outbox. Each module registers repository interfaces; use cross-module IDs and read ports, no direct write to another module's table. A single local database is deliberate for atomic multi-domain commands; extraction later requires event/outbox and saga design rather than assuming distributed SQL atomicity.

## 13. Ưu điểm, nhược điểm và maintainability

| Decision | Lợi ích | Chi phí/rủi ro | Cách giảm thiểu |
|---|---|---|---|
| Relational + shared work_node | FK chung, dependency/evidence/session thống nhất | Subtype invariant cần domain, join thêm | Transaction factory, tests, typed repositories |
| Current state + immutable plan/AC history | Trace baseline, scope change, reopen chính xác | Nhiều rows, query effective history phức tạp | Read model, index, typed revisions; không event sourcing toàn phần |
| Separate session/checkpoint/acceptance | Không nhầm thời gian, code và deliverable | Nhiều bước workflow | Quick capture, agent proposals, owner review nhẹ |
| Versioned JSON for engine/proposals | Thay thuật toán dễ, tránh hàng chục bảng per engine | Ít SQL constraints trên nested fields | Versioned DTO, schema validate, normalize when hot |
| UUID local-first | Tạo offline, merge đa máy, không phụ thuộc server | Index lớn hơn integer | Stable canonical text local, PostgreSQL uuid, realistic benchmark |
| One SQLite per workspace | Offline, deployment đơn giản, transaction xuyên module | Single writer, không share live DB nhiều máy | WAL, queue writer, small transactions; sync logical events |
| Aggregate sync CAS | Bảo vệ scope/deadline/plan, idempotent | Conflict UI và server validation phức tạp | M6 sau core; explicit revisions/ack, no blind LWW |
| Git master for linked technical data | Không cập nhật hai nguồn thủ công | File/DB không atomic, source stale | Saga, hash/read-back, source ownership |
| Derived cache separated | Forecast/priority đổi rule không sửa dữ liệu gốc | Invalidation correctness | Single input revision, reason/source trace, tests |

**Dễ mở rộng:** thêm loại action, rule factor, adapter Git/agent, AI provider, dashboard, forecast algorithm qua typed domain/version. Thêm milestone/phase/task không đổi schema cơ bản. Dễ tách module read-only analytics hoặc integration adapter vì dữ liệu input rõ. **Khó hơn:** tách planning và acceptance thành service độc lập vì cần transaction cùng graph/scope; sync conflict và offline global consistency là khó nhất; thay identity hoặc baseline semantics sau khi có history rất tốn migration. Không khuyến nghị microservices; modular monolith với application service + domain interfaces đủ. Tách read model/adapter trước nếu cần, write model giữ chung tới khi có lý do đo được. Không thêm team membership/RBAC đa người vì ngoài phạm vi.

**So với DB chỉ có Project–Task–Milestone:** nhiều bảng hơn vì phải lưu plan history, session recovery, approvals, revision/sync. Không cần tạo 70 màn hình CRUD hay 70 services. Một phần là join/history/technical tables. Ưu tiên triển khai từng release và dùng app từ M1/M2. Không ép user nhập từng table; UI workflow sinh records qua command.

## 14. Traceability — requirement, workflow, rule family

| Domain | FR | WF | RULE |
|---|---|---|---|
| Portfolio + plan revisions | 001–006,010–016,020–023 | 02–05,12 | 010–035,050–059 |
| Clarity + blockers + action | 012–014,051,080–081 | 05,07,11 | 020–030,040–049 |
| Execution + checkpoint + evidence | 030–035,065 | 09–11,15 | 100–109,130–139 |
| Daily/weekly planning + review | 040–045,050–053 | 06–08,17–18 | 070–089,110–119 |
| Health/forecast/recovery | 022–025,053,085 | 06–08,19 | 060–069,090–099,160–165 |
| Git/agent | 060–065,035 | 02,10,13–14 | 130–139 |
| Background/focus/notifications | 070–073,093 | 01,15–16 | 110–129 |
| AI | 082–085 | 05,19–20 | 140–145 |
| System/backup/settings | 090,093,070 | 01,15,21 | 001–008,120–129,150–159 |
| Sync | 091–092,094 | 22 | 150–159 |

All 56 FR and 22 workflows covered at domain storage level; tray UI/hotkey, IDE launch, provider API, parser, scheduling computation and sync transport are behavior not standalone database entities. Formal FR→test mapping remains TEST_PLAN. Reference includes table purpose/release, no actual EF/C# code or deployed server.

## 15. Validation plan and acceptance gates

| Test | Expected |
|---|---|
| DDL-01 | SQLite reference executes, all FK definitions valid and empty foreign_key_check |
| DDL-02 | Cross-project milestone assignment rejected by composite FK |
| DDL-03 | Duplicate code within same project rejected; same code across project allowed |
| DDL-04 | Duplicate active dependency rejected; self-edge rejected |
| DDL-05 | Invalid negative weight, bool, status, malformed JSON rejected |
| DDL-06 | Second open session same device rejected; other device allowed for reconciliation |
| DDL-07 | Two open segments same session rejected |
| DDL-08 | Two approved/closed daily revisions same logical day rejected |
| DDL-09 | Done with missing/positive remaining rejected |
| DDL-10 | Scope addition current plan leaves baseline unchanged; progress calculation example verified |
| DDL-11 | Invalid FK referencing nonexistent task/project rejected; FK integrity after seed |
| DOMAIN-01 | Cycle including cross-project rejected, transaction rollback (not SQL constraint) |
| DOMAIN-02 | Missing mandatory AC, stale readiness, unmet dependency, WIP excess reject Ready/Done/start |
| DOMAIN-03 | B0 immutable, approved revision and historical snapshots immutable; mapping split/merge/unknown |
| DOMAIN-04 | Replan pins, capacity overlap, carry-over dedup; consistent approval |
| DOMAIN-05 | Crash/recovery, sleep, segment overlap, correction, cross-device union |
| DOMAIN-06 | Report duplicate/conflicting hash, stale base, repo write-back crash recovery |
| DOMAIN-07 | Cloud RLS isolation, CAS, cursor durable, tombstone and stale device full resync |
| DOMAIN-08 | Restore temp validation, migration from supported versions, disk full rollback |

DDL smoke tests are independent from application unit/integration tests. Do not mark DOMAIN tests passed merely because schema creates. Results recorded below after execution.

## 16. Open decisions and limitations

- Owner approval pending: UUID v4 text local, shared work_node, modular relational approach, proposed technical retention, one DB/workspace, aggregate sync API and optional online lease. These choices support PRD/BR but not explicitly approved individually.
- Need exact provider versions, EF Core migrations, C# aggregate boundaries, DI/write queue, index benchmarks, backup encryption/key policy, migration rollback strategy in SYSTEM_ARCHITECTURE. Integration spec must pin JSON schemas, command contracts, source writeback journal, auth and cloud RPC. UI uses same status vocabulary and Unknown reasons.
- Reference DDL constraints are intentionally insufficient for cross-row semantic rules. No claims of fully immutable SQL rows, complete tenant/RLS enforcement, cycle checking, server sync implementation or production readiness. No Supabase database touched. SQL reference used SQLite runtime in this environment, not Windows packaged EF Core provider; repeat tests on target runtime.
- Schema can be refined before coding; 70 table count is a design outcome, not KPI or requirement. Do not create all tables in M0 or over-engineer early release. Keep baseline and acceptance history stable through later revisions. Full benchmark and actual app test results not yet available.

## 17. References (technical verification)

- SQLite foreign keys: https://www.sqlite.org/foreignkeys.html
- SQLite partial indexes: https://www.sqlite.org/partialindex.html
- Supabase row level security: https://supabase.com/docs/guides/database/postgres/row-level-security
- Supabase changelog (checked 2026-12-07 for design context): https://supabase.com/changelog.md

## 18. Definition of Done — ERD design

- [x] Logical domains, ER diagrams, data dictionary, PK/FK/constraints/indexes, source ownership and sync policy.
- [x] Baseline/plan/acceptance history, session/context, rule outputs, Git/AI/notification, backup/sync mapped to requirements.
- [x] Transaction boundaries, deletion/retention, migration, security, advantages/disadvantages and extensibility.
- [x] Reference SQLite DDL with smoke validation (details below).
- [ ] Owner review/approve proposed decisions.
- [ ] Production EF migrations, PostgreSQL schema/RPC, domain tests, benchmark, threat model and implementation.

**Next:** `SYSTEM_ARCHITECTURE.md` — solution/project structure, MVVM, domain/application/infrastructure boundaries, background process lifecycle, dependency injection, event/recompute pipeline, transaction ownership, module contracts, Git/AI adapters, sync/backup security, deployment and failure handling.

### Appendix A — Executed SQLite reference smoke tests

Runtime: Python sqlite3 / SQLite 3.46.1, in-memory database, foreign_keys=ON. Reference DDL: 70 tables, 62 explicit indexes (plus SQLite automatic indexes). Test fixtures symbolic IDs; not production UUIDs.

| Test | Result |
|---|---|
| DDL-01 | PASS |
| DDL-02 | PASS |
| DDL-03 | PASS |
| DDL-04 | PASS |
| DDL-05 | PASS |
| DDL-06 | PASS |
| DDL-07 | PASS |
| DDL-08 | PASS |
| DDL-09 | PASS |
| DDL-10 | PASS |
| DDL-11 | PASS |

11/11 smoke checks passed; integrity_check returned ok; foreign_key_check returned no violations after fixtures. DDL-10 verifies 600/300 and 1000/300 using simplified valid acceptance fixtures; it does not prove baseline immutability, full AC gate or mapping logic. All DOMAIN tests remain pending implementation.
