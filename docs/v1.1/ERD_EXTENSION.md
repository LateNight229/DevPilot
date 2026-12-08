# PROJECT OS — ERD_EXTENSION v1.1

**Document revision:** 1.0 Draft | **Product target:** v1.1 | **Status:** design / owner review pending

**Authority:** extension của `ERD_DETAIL.md`, không thay thế schema v1.0. Đọc cùng `PRODUCT_REQUIREMENTS_DELTA.md`, `AGENT_WORKSPACE_SPEC.md`, `USER_WORKFLOW_DELTA.md`, `BUSINESS_RULES_DELTA.md` và shared docs. Business Rules có thẩm quyền về semantics; SQL là reference vật lý chứ không phải production EF migration. Nếu gặp khác biệt, ghi CR trước freeze. Không sửa 10 tài liệu v1.0 hoặc thêm implementation scope v1.0 trong bước này.

## 1. Design decision & scope

Thiết kế một module persistence mới với prefix `aw_` (Agent Workspace). Một Task vẫn là UUID trong `task`/`work_node` của core. Một Assignment gắn stage/role/generation với task; một Dispatch Intent là một logical dispatch; một Agent Run là một attempt thực tế đã giữ chỗ; một Session là identity phiên của provider có thể được dùng lại cho nhiều run. Không tạo Task, Work Session hoặc Acceptance thứ hai. Manual chỉ cần assignment/observation/report, không cần synthetic run/session. SemiAuto chỉ thực thi qua approved local authority. Auto bị loại khỏi enum và UI; mọi ingress không hợp lệ cần audit và fail closed.

### 1.1 Tổng quan vật lý

| Group | Tables | Ownership |
|---|---:|---|
| Configuration, identity and isolation | 10 | Agent Workspace |
| Assignment & context | 9 | Agent Workspace |
| Authority, queue & runtime | 9 | Agent Workspace |
| Budget and usage | 3 | Agent Workspace |
| Report, evidence & operations | 10 | Agent Workspace |
| **Extension** | **41** | Additive |
| Core v1.0 | 70 | Unchanged |
| **Combined reference** | **111** | Local SQLite |

DDL gồm 41 bảng mới (kể cả marker schema), 26 index khai báo rõ, 3 trigger phòng thủ. Tổng số index thực tế còn bao gồm SQLite autoindex do PK/UNIQUE; không cộng lẫn hai loại. Số bảng là thiết kế tham chiếu sau khi đã xét role chain, lineage, recovery và accounting, không phải yêu cầu tạo 111 bảng ngay T001. Production EF migration có thể gộp/split storage nếu chứng minh giữ mọi invariant, migration/data contract và query semantics; mọi thay đổi thiết kế cần CR. Không có table mới nào phải tạo trước v1.1 chỉ để chuẩn bị tương lai.

### 1.2 Ranh giới với v1.0

| Core table/aggregate | Reuse | Change vật lý trong SQL này |
|---|---|---|
| workspace, device, project | Owner/workspace/device/project identity | Không |
| work_node, task, milestone, goal, phase | Task UUID, WIP, lifecycle, dependency | Không |
| dependency, readiness_check, blocker, action_item | Eligibility, clarify/unblock | Không |
| criterion, criterion_revision, acceptance, acceptance_result, acceptance_invalidation | AC + owner acceptance; liên kết extension qua aw_acceptance_link | Không |
| plan_revision, plan_head, plan_milestone, plan_leaf, baseline_mapping | B0/current scope, weight, current revision | Không |
| work_session, session_segment, session_adjustment, session_overlap | Human time only | Không |
| checkpoint, checkpoint_revision | Confirmed/Pending history; aw_checkpoint_link provenance | Không |
| repository, repository_binding, source_binding, git_observation, git_activity | Source identity; aw_workspace_binding mở rộng local worktree/root | Không |
| agent_report, evidence, change_proposal | V1 inbox, evidence, proposal; link extension riêng | Không |
| ai_request | PM inference usage + consent; aw_pm_proposal_link | Không |
| audit_event, command_receipt, notification_episode, notification_delivery | Existing audit/idempotency/notification policy | Không |
| evaluation_run, progress_snapshot, engine_result, recovery_scenario | Read-only inputs/projections, không biến run thành progress | Không |
| backup_record, sync_* và tombstone | Existing backup + typed core sync | Không; extension không enqueue generic sync |

Tất cả 70 bảng core (kể cả bảng không liệt kê ở trên) giữ nguyên DDL. v1.0 `agent_report.status` vẫn giữ enum cũ; `aw_report_link.validation` là validation extension, không thay status cũ. V1 report không có assignment/run link vẫn hợp lệ. Không đổi meaning của `repository_binding` (một binding repo/device); một repo có thể có nhiều aw_workspace_binding để quản lý worktree riêng. Không nhét approval hoặc provider secret vào core workspace_settings/agent_report/change_proposal JSON.

Known upstream compatibility items: canonical `.projectos/project.json` technical master và UUID stable; split-file examples chỉ import; core writeback/sync typed command metadata refinement từ INTEGRATION_SPEC cần hoàn thiện ở v1.0 theo roadmap. Không lặng lẽ giải quyết bằng schema extension. Trước v1.1 phải đối chiếu schema EF thực tế đã release, không mặc định 70 bảng reference là DB production giống hệt.

## 2. ERD logical diagrams

### 2.1 Task, assignment and role chain
```mermaid
erDiagram
    PROJECT ||--o{ TASK : owns
    TASK ||--o{ AW_CHAIN : versions
    AW_CHAIN ||--o{ AW_STAGE : contains
    AW_STAGE ||--o{ AW_STAGE_DEPENDENCY : predecessor
    AW_STAGE ||--o{ AW_STAGE_DEPENDENCY : successor
    AW_STAGE ||--o{ AW_ASSIGNMENT : generations
    TASK ||--o{ AW_ASSIGNMENT : same_identity
    AW_PROFILE ||--o{ AW_PROFILE_REVISION : versions
    AW_PROFILE_REVISION ||--o{ AW_ASSIGNMENT : binds
    AW_ASSIGNMENT ||--o{ AW_MANUAL_OBSERVATION : reported
    AW_ASSIGNMENT ||--o{ AW_CONTEXT_PACKET : versions
    AW_PROMPT_TEMPLATE ||--o{ AW_PROMPT_REVISION : versions
    AW_PROMPT_REVISION ||--o{ AW_CONTEXT_PACKET : renders
    AW_CONTEXT_PACKET ||--o{ AW_CONTEXT_SOURCE : references
```

### 2.2 Approval and run
```mermaid
erDiagram
    DEVICE ||--o| AW_RUNTIME_CONTROL : local_fence
    TASK ||--o{ AW_TASK_FENCE : local_generation
    AW_QUEUE ||--o{ AW_INTENT : ordered
    AW_QUEUE ||--o{ AW_GRANT : authority_versions
    AW_GRANT ||--o{ AW_GRANT_MEMBER : exact_allowlist
    AW_INTENT ||--o{ AW_GRANT_MEMBER : authorized_by
    AW_ASSIGNMENT ||--o{ AW_INTENT : dispatches
    AW_INTENT ||--o{ AW_RUN : attempts
    AW_GRANT_MEMBER ||--o{ AW_RUN : authorizes
    AW_CONTEXT_PACKET ||--o{ AW_RUN : sent_bytes
    AW_SESSION |o--o{ AW_RUN : resume_identity
    AW_CAPABILITY_SNAPSHOT ||--o{ AW_RUN : capability
    AW_RUN ||--o{ AW_RUN_EVENT : observes
    AW_RUN ||--o{ AW_RUN_CONTROL : requests
    AW_WORKSPACE_BINDING ||--o{ AW_WRITER_LEASE : reserves
    AW_RUN |o--o{ AW_WRITER_LEASE : managed_writer
    AW_ASSIGNMENT |o--o{ AW_WRITER_LEASE : manual_writer
```

### 2.3 Artifact, evidence and handoff
```mermaid
erDiagram
    REPOSITORY |o--o{ AW_WORKSPACE_BINDING : local_roots
    AW_WORKSPACE_BINDING ||--o{ AW_ARTIFACT : pins
    AW_ARTIFACT ||--o{ AW_ARTIFACT_ENTRY : manifest
    AGENT_REPORT ||--o| AW_REPORT_LINK : optional_extension
    AW_RUN |o--o{ AW_REPORT_LINK : associated
    AW_ASSIGNMENT ||--o{ AW_STAGE_RESULT : reviewed_outcome
    AW_ARTIFACT ||--o{ AW_STAGE_RESULT : exact_input
    AW_STAGE_RESULT ||--o{ AW_RESULT_INVALIDATION : append
    AW_STAGE_RESULT ||--o{ AW_HANDOFF : predecessor
    AW_ASSIGNMENT ||--o{ AW_HANDOFF : target
    AW_STAGE_RESULT ||--o{ AW_EVIDENCE_LINK : proofs
    EVIDENCE ||--o{ AW_EVIDENCE_LINK : core_provenance
    ACCEPTANCE ||--o{ AW_ACCEPTANCE_LINK : owner_only
    AW_STAGE_RESULT ||--o{ AW_ACCEPTANCE_LINK : included
    CHECKPOINT_REVISION ||--o| AW_CHECKPOINT_LINK : provenance
```

### 2.4 Usage and recovery
```mermaid
erDiagram
    AW_GRANT ||--o{ AW_BUDGET_LIMIT : dimensions
    AW_BUDGET_LIMIT ||--o{ AW_BUDGET_RESERVATION : ledger
    AW_RUN ||--o{ AW_BUDGET_RESERVATION : reserves
    AW_RUN ||--o{ AW_USAGE_EVENT : telemetry
    AW_RUN |o--o{ AW_RECOVERY_CASE : incident
    AW_WRITER_LEASE |o--o{ AW_RECOVERY_CASE : uncertainty
    AW_RUN |o--o{ AW_DIAGNOSTIC_BLOB : local_payload
    CHANGE_PROPOSAL ||--o| AW_PM_PROPOSAL_LINK : advisory
    AI_REQUEST |o--o{ AW_PM_PROPOSAL_LINK : consent_usage
```

Cardinalities are physical FK direction with optional links where relevant. Composite keys keep task/project, chain/stage, intent/assignment, member/intent/grant and reservation/run/grant together. Diagram is simplified; dictionary/SQL is reference for exact nullability. Application still verifies workspace/device/role/profile/artifact scope where composite FK is not exhaustive.

## 3. Storage conventions, data classification

- IDs TEXT canonical UUID strings in production (fixtures use short readable IDs); stable IDs never use task display code. `id` per table unless composite PK. No implicit rowid as external identity.
- UTC INTEGER Unix milliseconds like core; elapsed/wall limits use integer seconds; token and attempt counts integer. All timestamp conversions and clock anomaly handling in app, expiry exclusive (`now < expires_at`). Monotonic run clock if available, preserve provenance; do not use UTC difference if unreliable.
- SQLite STRICT tables for extension, tested on SQLite 3.46.1. Target binary must support STRICT (SQLite ≥3.37) and JSON functions; platform check before migration. Core tables stay as they were. Enable `PRAGMA foreign_keys=ON` on every connection; WAL/single writer from existing design. No ON DELETE CASCADE on execution history. Index PK/UNIQUE implicit SQLite; no destructive history cleanup by FK cascade. 
- JSON fields are bounded canonical versioned typed value objects, not opaque command bags. `json_valid` checks syntax; versioned schemas, allowed properties, cardinality, enum, source IDs, authorization and content hash validated by application. For nullable composite FK, required components must be checked. All hash strings use tagged algorithm or contract-defined lowercase SHA-256, exact length/format validated by application (fixture hashes are readable placeholders). JCS for canonical JSON when integration defines; prompt hash exact transmitted UTF-8 bytes distinct from semantic packet hash. 
- Monetary telemetry uses exact canonical decimal string + ISO currency, never SQLite REAL. Budget reservation dimension `CostMicros` uses integer 1e-6 currency unit, round positive bound/spend upward conservatively for dispatch; exact usage retains original decimal; no FX implicit conversion. Overflow checked in C# checked arithmetic/decimal before SQL. If provider cannot give a reliable bound or precision/denomination cannot be represented safely, mark unknown/block hard cap. Token categories have semantics, not all add together.
- `L` = device-local (raw/authority/private); `M` = local by default, candidate redacted metadata for a future separately approved sync schema. Neither class is sync-enabled by this schema. Runtime control/grant/member/queue/intent/run/session/lease/usage/raw refs never become executable remote objects. `M` does not mean entire record is safe to sync. Core report/evidence export must still use existing allowlist and consent; strip local run/session/grant/path/raw fields. 
- `protected_ref` / `*_ref` is an opaque controlled store reference when raw bytes needed; never arbitrary executable path or URL. Store raw prompt/packet/template/output in ACL-protected local storage, redacted and bounded, encrypted where appropriate. Key material only credential store (DPAPI/protected secret mechanism), no raw API keys in SQL/JSON or logs. Resolve and verify refs within app-managed root. Protected file staging + fsync/atomic publish before DB commit, orphan cleanup after recovery, missing blob blocks execution and evidence validity; no false atomicity across DB/filesystem.
- Every mutable aggregate revision uses compare-and-swap (`UPDATE ... WHERE id AND revision`) + audit/command receipt; append-only versions preserve old data. Some immutable rows have no revision column; version or immutable ID is their revision. Audit event before/after redacted; full raw prompt/secret not audit payload. Logical history retained except explicitly authorized retention of nonessential raw diagnostics. SQL does not enforce all immutable-column guards; domain is sole writer. 

## 4. Physical data dictionary

Each subsection gives actual DDL column/constraint shape (PK/FK/UNIQUE/CHECK) and lifecycle invariants. Index catalogue follows. `L/M` classification per table is maximum possible metadata scope, default local for both. Explicit FK cross-aggregate checks and transactional guards in section 6/7 are normative supplements, not optional.

### 4.1 Configuration, identity and isolation (10 tables)

#### `aw_schema_info` — L

Marker phiên bản extension; không thay thế EF migration history.

```sql
CREATE TABLE aw_schema_info (
  id INTEGER PRIMARY KEY CHECK(id=1),
   product_version TEXT NOT NULL CHECK(product_version='1.1'),
   reference_revision INTEGER NOT NULL CHECK(reference_revision=1)
) STRICT;
```

**Invariant / application boundary:** Marker chỉ cho SQL tham chiếu; production dùng migration ledger và schema compatibility gate.

#### `aw_runtime_control` — L

Local runtime gate, epoch fence, designated device và recovery latch.

```sql
CREATE TABLE aw_runtime_control (
  device_id TEXT PRIMARY KEY NOT NULL REFERENCES device(id),
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   epoch INTEGER NOT NULL DEFAULT 0 CHECK(epoch>=0),
   managed_enabled INTEGER NOT NULL DEFAULT 0 CHECK(managed_enabled IN (0,1)),
   designated INTEGER NOT NULL DEFAULT 0 CHECK(designated IN (0,1)),
   stop_latched INTEGER NOT NULL DEFAULT 0 CHECK(stop_latched IN (0,1)),
   recovery_latched INTEGER NOT NULL DEFAULT 1 CHECK(recovery_latched IN (0,1)),
   max_global_runs INTEGER NOT NULL DEFAULT 1 CHECK(max_global_runs>0),
   max_queue_entries INTEGER NOT NULL DEFAULT 20 CHECK(max_queue_entries>0),
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(managed_enabled=0 OR designated=1)
) STRICT;
```

**Invariant / application boundary:** Không tự seed quyền. Startup/restore reset authority trước scheduler; epoch gắn external protected device state, không chỉ dựa DB đã restore.

#### `aw_policy_revision` — M

Versioned mode/policy/strategy theo global, project, task; history append-only.

```sql
CREATE TABLE aw_policy_revision (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   scope TEXT NOT NULL CHECK(scope IN ('Global','Project','Task')),
   scope_key TEXT NOT NULL,
   project_id TEXT REFERENCES project(id),
   task_id TEXT,
   version INTEGER NOT NULL CHECK(version>0),
   mode TEXT NOT NULL CHECK(mode IN ('Manual','SemiAuto','Inherit')),
   dispatch_policy TEXT NOT NULL CHECK(dispatch_policy IN ('SingleTask','AutoPrepareNext','ApprovedTaskQueue','Inherit')),
   session_strategy TEXT NOT NULL CHECK(session_strategy IN ('Recommended','New','PreferResume','Inherit')),
   limits_json TEXT NOT NULL CHECK(json_valid(limits_json) AND json_type(limits_json)='object'),
   actor TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   reason TEXT NOT NULL,
   UNIQUE(workspace_id,scope,scope_key,version),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   CHECK((scope='Global' AND scope_key=workspace_id AND project_id IS NULL AND task_id IS NULL AND mode<>'Inherit' AND dispatch_policy<>'Inherit' AND session_strategy<>'Inherit') OR
   (scope='Project' AND project_id IS NOT NULL AND scope_key=project_id AND task_id IS NULL) OR
   (scope='Task' AND project_id IS NOT NULL AND task_id IS NOT NULL AND scope_key=task_id))
) STRICT;
```

**Invariant / application boundary:** Latest committed revision theo scope là head; CAS expected version và affected generation bump. Global absent => Manual/SingleTask/Recommended; malformed/unknown persisted value => quarantine + gate blocked. Không dùng Auto.

#### `aw_task_fence` — L

Local generation fence for material mode/config/task authority changes.

```sql
CREATE TABLE aw_task_fence (
  device_id TEXT NOT NULL REFERENCES device(id),
   task_id TEXT NOT NULL,
   project_id TEXT NOT NULL,
   generation INTEGER NOT NULL DEFAULT 0 CHECK(generation>=0),
   updated_at INTEGER NOT NULL,
   reason TEXT NOT NULL,
   PRIMARY KEY(device_id,task_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id)
) STRICT;
```

**Invariant / application boundary:** Absent row = generation 0 only after valid core/environment check. On effective policy or material authority change, bump affected generation in same transaction; pending grant member pinned generation mismatches. Device epoch is broader restart/stop/restore fence.

#### `aw_profile` — M

Agent identity do owner quản lý.

```sql
CREATE TABLE aw_profile (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   name TEXT NOT NULL,
   archived_at INTEGER,
   created_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(id,workspace_id)
) STRICT;
```

**Invariant / application boundary:** Archive, không delete cascade lịch sử.

#### `aw_profile_revision` — M

Profile version: role/provider/model preference và permission preset không phải grant.

```sql
CREATE TABLE aw_profile_revision (
  id TEXT PRIMARY KEY NOT NULL,
   profile_id TEXT NOT NULL REFERENCES aw_profile(id),
   version INTEGER NOT NULL CHECK(version>0),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   provider_key TEXT NOT NULL,
   preferred_model TEXT,
   allowed_projects_json TEXT NOT NULL CHECK(json_valid(allowed_projects_json) AND json_type(allowed_projects_json)='array'),
   preset_json TEXT NOT NULL CHECK(json_valid(preset_json) AND json_type(preset_json)='object'),
   limits_json TEXT NOT NULL CHECK(json_valid(limits_json) AND json_type(limits_json)='object'),
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   UNIQUE(profile_id,version)
) STRICT;
```

**Invariant / application boundary:** Provider/model preference khác model actual. Không chứa command executable, credential raw hay quyền thực thi.

#### `aw_capability_snapshot` — L

Capability đã quan sát theo device/adapter version/auth/OS.

```sql
CREATE TABLE aw_capability_snapshot (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   provider_key TEXT NOT NULL,
   adapter_version TEXT NOT NULL,
   platform_version TEXT NOT NULL,
   credential_ref TEXT,
   verification TEXT NOT NULL CHECK(verification IN ('Verified','Unsupported','Unknown','Failed')),
   capabilities_json TEXT NOT NULL CHECK(json_valid(capabilities_json) AND json_type(capabilities_json)='object'),
   observed_at INTEGER NOT NULL,
   expires_at INTEGER NOT NULL CHECK(expires_at>observed_at),
   evidence_ref TEXT,
   reason TEXT
) STRICT;
```

**Invariant / application boundary:** Credential_ref là handle tới protected local store, không phải secret. Snapshot hết hạn hoặc thiếu enforcement => block; capability TTL từ spike.

#### `aw_workspace_binding` — L

Canonical root/path identity, repository, device và branch/worktree local.

```sql
CREATE TABLE aw_workspace_binding (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL REFERENCES project(id),
   repository_id TEXT REFERENCES repository(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   canonical_root_key TEXT NOT NULL,
   root_path TEXT NOT NULL,
   path_identity_json TEXT NOT NULL CHECK(json_valid(path_identity_json) AND json_type(path_identity_json)='object'),
   branch_ref TEXT,
   worktree_ref TEXT,
   allowed_roots_json TEXT NOT NULL CHECK(json_valid(allowed_roots_json) AND json_type(allowed_roots_json)='array'),
   status TEXT NOT NULL CHECK(status IN ('Verified','Unverified','Conflict','Retired')),
   verified_at INTEGER,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(id,project_id,device_id),
   UNIQUE(device_id,canonical_root_key,project_id)
) STRICT;
```

**Invariant / application boundary:** Canonical root key phải được xác minh bởi filesystem; không hash path string đơn thuần; kiểm tra overlap ancestor/descendant, reparse, shared Git metadata và manual external writer bằng application/OS.

#### `aw_artifact` — L

Pin immutable cho source + relevant inputs; có dirty/untracked, không chỉ HEAD.

```sql
CREATE TABLE aw_artifact (
  id TEXT PRIMARY KEY NOT NULL,
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   project_id TEXT NOT NULL REFERENCES project(id),
   parent_artifact_id TEXT REFERENCES aw_artifact(id),
   kind TEXT NOT NULL CHECK(kind IN ('GitSnapshot','FileSnapshot')),
   head_commit TEXT,
   manifest_hash TEXT NOT NULL,
   manifest_json TEXT NOT NULL CHECK(json_valid(manifest_json) AND json_type(manifest_json)='object'),
   snapshot_ref TEXT,
   verification TEXT NOT NULL CHECK(verification IN ('Verified','Unverified','Conflict')),
   observed_at INTEGER NOT NULL,
   verified_at INTEGER,
   UNIQUE(id,project_id),
   CHECK(verification<>'Verified' OR verified_at IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Manifest có paths/hashes/deleted/dirty/untracked, config/fixture/toolchain refs, base và algorithm version; raw file bytes ngoài DB; app verify lineage + actual bytes; drift ghi event/stale evidence, không overwrite pin.

#### `aw_artifact_entry` — L

Normalized manifest items để truy xuất và kiểm tra scope.

```sql
CREATE TABLE aw_artifact_entry (
  id TEXT PRIMARY KEY NOT NULL,
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   relative_ref TEXT NOT NULL,
   entry_kind TEXT NOT NULL CHECK(entry_kind IN ('Source','Dirty','Untracked','Deleted','Fixture','Config','Toolchain','Other')),
   content_hash TEXT,
   byte_count INTEGER CHECK(byte_count>=0),
   UNIQUE(artifact_id,relative_ref,entry_kind),
   CHECK(entry_kind='Deleted' OR content_hash IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Path normalized, bounded; manifest JSON canonical immutable và entries phải cùng nguồn, application kiểm tra hash/entry equality. Không chứa source bytes.

### 4.2 Assignment & context (9 tables)

#### `aw_chain` — M

Role chain versioned, finite, same core task identity.

```sql
CREATE TABLE aw_chain (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   version INTEGER NOT NULL CHECK(version>0),
   base_task_revision INTEGER NOT NULL CHECK(base_task_revision>=0),
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   definition_hash TEXT NOT NULL,
   UNIQUE(task_id,version),
   UNIQUE(id,task_id,project_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id)
) STRICT;
```

**Invariant / application boundary:** Chain version immutable khi approved; không thêm stage/đổi order ngầm. Coding-only hợp lệ nếu evidence requirements vẫn đạt.

#### `aw_stage` — M

Stage trong chain với role/order/evidence/recipe inputs.

```sql
CREATE TABLE aw_stage (
  id TEXT PRIMARY KEY NOT NULL,
   chain_id TEXT NOT NULL REFERENCES aw_chain(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   required INTEGER NOT NULL CHECK(required IN (0,1)),
   specification_json TEXT NOT NULL CHECK(json_valid(specification_json) AND json_type(specification_json)='object'),
   UNIQUE(chain_id,ordinal),
   UNIQUE(id,chain_id)
) STRICT;
```

**Invariant / application boundary:** specification_json chứa allowed profile revisions, criteria/evidence, artifact lineage rules; app kiểm tra typed schema và referential IDs.

#### `aw_stage_dependency` — M

Stage DAG edges trong một chain revision.

```sql
CREATE TABLE aw_stage_dependency (
  chain_id TEXT NOT NULL REFERENCES aw_chain(id),
   predecessor_id TEXT NOT NULL,
   successor_id TEXT NOT NULL,
   PRIMARY KEY(chain_id,predecessor_id,successor_id),
   FOREIGN KEY(predecessor_id,chain_id) REFERENCES aw_stage(id,chain_id),
   FOREIGN KEY(successor_id,chain_id) REFERENCES aw_stage(id,chain_id),
   CHECK(predecessor_id<>successor_id)
) STRICT;
```

**Invariant / application boundary:** App kiểm tra cycle và predecessor ordinal < successor ordinal, không xem fail/Cancelled là satisfied.

#### `aw_assignment` — M

Phân công stage generation; một task có nhiều assignment.

```sql
CREATE TABLE aw_assignment (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   chain_id TEXT NOT NULL,
   stage_id TEXT NOT NULL,
   generation INTEGER NOT NULL CHECK(generation>0),
   supersedes_id TEXT REFERENCES aw_assignment(id),
   profile_revision_id TEXT NOT NULL REFERENCES aw_profile_revision(id),
   binding_id TEXT REFERENCES aw_workspace_binding(id),
   input_artifact_id TEXT REFERENCES aw_artifact(id),
   base_task_revision INTEGER NOT NULL CHECK(base_task_revision>=0),
   base_plan_revision_id TEXT REFERENCES plan_revision(id),
   execution_mode TEXT NOT NULL CHECK(execution_mode IN ('Manual','SemiAuto')),
   policy_provenance_json TEXT NOT NULL CHECK(json_valid(policy_provenance_json)),
   scope_json TEXT NOT NULL CHECK(json_valid(scope_json) AND json_type(scope_json)='object'),
   status TEXT NOT NULL CHECK(status IN ('Draft','AwaitingApproval','Assigned','Active','AwaitingReview','ReworkRequired','Closed','Cancelled','Blocked')),
   outcome TEXT NOT NULL DEFAULT 'Pending' CHECK(outcome IN ('Pending','Completed','Rejected','Failed','Superseded','Cancelled')),
   actor TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   reason TEXT,
   FOREIGN KEY(chain_id,task_id,project_id) REFERENCES aw_chain(id,task_id,project_id),
   FOREIGN KEY(stage_id,chain_id) REFERENCES aw_stage(id,chain_id),
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   UNIQUE(stage_id,generation),
   UNIQUE(id,task_id,project_id),
   CHECK(status NOT IN ('Closed','Cancelled') OR outcome<>'Pending')
) STRICT;
```

**Invariant / application boundary:** Assignment status != task status; role profile match and supersedes same task/stage verified in app. No synthetic managed run for Manual.

#### `aw_manual_observation` — M

Owner/report attestation cho external manual session.

```sql
CREATE TABLE aw_manual_observation (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   state TEXT NOT NULL CHECK(state IN ('NotStarted','ReportedActive','ReportReceived','Unknown')),
   source TEXT NOT NULL CHECK(source IN ('Owner','Report')),
   report_id TEXT REFERENCES agent_report(id),
   observed_at INTEGER NOT NULL,
   recorded_at INTEGER NOT NULL,
   note TEXT,
   CHECK(source<>'Report' OR report_id IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Manual là observation, không managed telemetry; manual writer attestation ở lease/recovery; app không control process bên ngoài.

#### `aw_prompt_template` — M

Identity của template theo role.

```sql
CREATE TABLE aw_prompt_template (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   name TEXT NOT NULL,
   retired_at INTEGER,
   created_at INTEGER NOT NULL
) STRICT;
```

**Invariant / application boundary:** Template không được chứa arbitrary runtime flags; nội dung versioned, xem như untrusted input.

#### `aw_prompt_revision` — L

Immutable template revision and renderer version.

```sql
CREATE TABLE aw_prompt_revision (
  id TEXT PRIMARY KEY NOT NULL,
   template_id TEXT NOT NULL REFERENCES aw_prompt_template(id),
   version INTEGER NOT NULL CHECK(version>0),
   renderer_version TEXT NOT NULL,
   template_hash TEXT NOT NULL,
   content_ref TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   actor TEXT NOT NULL,
   UNIQUE(template_id,version)
) STRICT;
```

**Invariant / application boundary:** content_ref protected local blob; hash bytes, renderer deterministic; owner edit new revision.

#### `aw_context_packet` — L

Immutable revision of packet/prompt for assignment, hash exact transmitted bytes.

```sql
CREATE TABLE aw_context_packet (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   version INTEGER NOT NULL CHECK(version>0),
   prompt_revision_id TEXT NOT NULL REFERENCES aw_prompt_revision(id),
   artifact_id TEXT REFERENCES aw_artifact(id),
   checkpoint_revision_id TEXT REFERENCES checkpoint_revision(id),
   task_revision INTEGER NOT NULL CHECK(task_revision>=0),
   plan_revision_id TEXT REFERENCES plan_revision(id),
   rule_version TEXT NOT NULL,
   source_set_hash TEXT NOT NULL,
   packet_hash TEXT NOT NULL,
   prompt_hash TEXT NOT NULL,
   packet_ref TEXT NOT NULL,
   prompt_ref TEXT NOT NULL,
   byte_count INTEGER NOT NULL CHECK(byte_count>=0),
   readiness TEXT NOT NULL CHECK(readiness IN ('Ready','NotReady')),
   summary_json TEXT NOT NULL CHECK(json_valid(summary_json) AND json_type(summary_json)='object'),
   created_at INTEGER NOT NULL,
   UNIQUE(assignment_id,version),
   UNIQUE(id,assignment_id)
) STRICT;
```

**Invariant / application boundary:** Readiness tại lúc build là snapshot, không phải current gate; raw prompt/packet protected local; mandatory no truncation; hash recipe/actual wire bytes kiểm tra sau rendering.

#### `aw_context_source` — L

Selected refs with provenance + revision/hash + span + mandatory flag.

```sql
CREATE TABLE aw_context_source (
  id TEXT PRIMARY KEY NOT NULL,
   packet_id TEXT NOT NULL REFERENCES aw_context_packet(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   source_kind TEXT NOT NULL,
   safe_ref TEXT NOT NULL,
   source_revision TEXT,
   source_hash TEXT,
   span_json TEXT NOT NULL CHECK(json_valid(span_json)),
   mandatory INTEGER NOT NULL CHECK(mandatory IN (0,1)),
   selection_reason TEXT NOT NULL,
   UNIQUE(packet_id,ordinal),
   CHECK(mandatory=0 OR source_revision IS NOT NULL OR source_hash IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Không dedup theo title; hash/revision/span và source type. Explicit not-applicable ghi trong packet typed summary, không giả source verified.

### 4.3 Authority, queue & runtime (9 tables)

#### `aw_queue` — L

Ordered local dispatch group, immutable membership when approved.

```sql
CREATE TABLE aw_queue (
  id TEXT PRIMARY KEY NOT NULL,
   workspace_id TEXT NOT NULL REFERENCES workspace(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   policy TEXT NOT NULL CHECK(policy IN ('SingleTask','AutoPrepareNext','ApprovedTaskQueue')),
   state TEXT NOT NULL CHECK(state IN ('Draft','Approved','Active','Paused','Blocked','Completed','Cancelled')),
   order_hash TEXT,
   independent_skip INTEGER NOT NULL DEFAULT 0 CHECK(independent_skip IN (0,1)),
   pause_reason TEXT,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(state IN ('Draft','Cancelled') OR order_hash IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Queue header lưu hash finite ordered list; pause reason phân biệt DependencyWait vs recovery/user/security/budget. Không tự chèn/reorder. SingleTask giới hạn logical dispatch trong grant.

#### `aw_intent` — L

Durable request to launch/resume, independent state and generation.

```sql
CREATE TABLE aw_intent (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   queue_id TEXT NOT NULL REFERENCES aw_queue(id),
   ordinal INTEGER NOT NULL CHECK(ordinal>0),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   packet_id TEXT,
   session_strategy TEXT NOT NULL CHECK(session_strategy IN ('New','Resume')),
   requested_session_id TEXT REFERENCES aw_session(id),
   state TEXT NOT NULL CHECK(state IN ('Draft','AwaitingApproval','Queued','Claimed','Launching','Dispatched','Paused','Blocked','Cancelled','NeedsReconciliation','Finished')),
   claim_generation INTEGER NOT NULL DEFAULT 0 CHECK(claim_generation>=0),
   claimed_by TEXT,
   claimed_at INTEGER,
   launch_marker_at INTEGER,
   reason TEXT,
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(queue_id,ordinal),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK((session_strategy='New' AND requested_session_id IS NULL) OR (session_strategy='Resume' AND requested_session_id IS NOT NULL)),
   CHECK(state NOT IN ('Claimed','Launching','Dispatched','NeedsReconciliation','Finished') OR (claim_generation>0 AND claimed_at IS NOT NULL)),
   CHECK(state NOT IN ('Launching','Dispatched') OR launch_marker_at IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Draft recipe có thể chưa có packet. Launching phải persist marker/attempt trước call; recovery uses generation and per-attempt launch marker; no-effect retry new attempt. SQLite cho forward FK aw_session, resolved sau migration.

#### `aw_grant` — L

Device-local owner approval, pinned scope and finite limits.

```sql
CREATE TABLE aw_grant (
  id TEXT PRIMARY KEY NOT NULL,
   queue_id TEXT NOT NULL REFERENCES aw_queue(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   scope_type TEXT NOT NULL CHECK(scope_type IN ('SingleIntent','RoleChain','ExplicitQueue')),
   state TEXT NOT NULL CHECK(state IN ('Draft','Active','Revoked','Expired','Exhausted','Invalidated')),
   owner_actor TEXT NOT NULL,
   preview_hash TEXT NOT NULL,
   scope_hash TEXT NOT NULL,
   policy_json TEXT NOT NULL CHECK(json_valid(policy_json) AND json_type(policy_json)='object'),
   max_attempts INTEGER NOT NULL CHECK(max_attempts>0),
   max_dispatches INTEGER NOT NULL CHECK(max_dispatches>0 AND max_dispatches<=max_attempts),
   max_pre_effect_retries INTEGER NOT NULL DEFAULT 0 CHECK(max_pre_effect_retries>=0),
   max_automatic_rework INTEGER NOT NULL DEFAULT 0 CHECK(max_automatic_rework>=0),
   per_run_wall_seconds INTEGER NOT NULL CHECK(per_run_wall_seconds>0),
   total_wall_seconds INTEGER NOT NULL CHECK(total_wall_seconds>=per_run_wall_seconds),
   approved_at INTEGER,
   expires_at INTEGER NOT NULL,
   ended_at INTEGER,
   created_at INTEGER NOT NULL,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   reason TEXT,
   UNIQUE(id,queue_id),
   CHECK(expires_at>created_at),
   CHECK(approved_at IS NULL OR (approved_at>=created_at AND expires_at>approved_at)),
   CHECK(state<>'Active' OR approved_at IS NOT NULL),
   CHECK(scope_type<>'SingleIntent' OR max_dispatches=1)
) STRICT;
```

**Invariant / application boundary:** Never import/sync grant; grant envelope immutable after approval except lifecycle status/reason; exact policy/member hash computed by app; owner core start/rework authorization included explicitly; expiry exclusive.

#### `aw_grant_member` — L

Finite allowlist of approved intents with exact packet OR bounded recipe.

```sql
CREATE TABLE aw_grant_member (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   intent_id TEXT NOT NULL REFERENCES aw_intent(id),
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   profile_revision_id TEXT NOT NULL REFERENCES aw_profile_revision(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   packet_id TEXT,
   packet_hash TEXT,
   prompt_hash TEXT,
   recipe_json TEXT CHECK(json_valid(recipe_json) AND json_type(recipe_json)='object'),
   recipe_hash TEXT,
   permissions_json TEXT NOT NULL CHECK(json_valid(permissions_json) AND json_type(permissions_json)='object'),
   binding_hash TEXT NOT NULL,
   task_fence_generation INTEGER NOT NULL CHECK(task_fence_generation>=0),
   UNIQUE(grant_id,intent_id),
   UNIQUE(id,grant_id,intent_id),
   FOREIGN KEY(intent_id,assignment_id) REFERENCES aw_intent(id,assignment_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK((packet_id IS NOT NULL AND packet_hash IS NOT NULL AND prompt_hash IS NOT NULL AND recipe_json IS NULL AND recipe_hash IS NULL) OR
   (packet_id IS NULL AND packet_hash IS NULL AND prompt_hash IS NULL AND recipe_json IS NOT NULL AND recipe_hash IS NOT NULL))
) STRICT;
```

**Invariant / application boundary:** Member same queue/assignment/profile/binding/epoch, exact order, source allowlist, artifact lineage, permission/strategy/destination and revisions checked in app. Recipe not arbitrary prompt. No mutation while active.

#### `aw_session` — L

Provider session identity; local, can host several attempts, one task/role/device/workspace.

```sql
CREATE TABLE aw_session (
  id TEXT PRIMARY KEY NOT NULL,
   project_id TEXT NOT NULL,
   task_id TEXT NOT NULL,
   role TEXT NOT NULL CHECK(role IN ('PM','Coding','Review','Test','Architecture','Documentation')),
   device_id TEXT NOT NULL REFERENCES device(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   provider_key TEXT NOT NULL,
   provider_session_ref TEXT NOT NULL,
   identity_fingerprint TEXT NOT NULL,
   created_at INTEGER NOT NULL,
   last_observed_at INTEGER,
   FOREIGN KEY(task_id,project_id) REFERENCES task(id,project_id),
   UNIQUE(device_id,provider_key,identity_fingerprint)
) STRICT;
```

**Invariant / application boundary:** Không giả lập vendor GUI session. provider_session_ref handle local (không secret). Resume same binding + capability/grant + ownership; mismatch requires new approved session.

#### `aw_run` — L

Managed attempt/run; reservation begins before external call.

```sql
CREATE TABLE aw_run (
  id TEXT PRIMARY KEY NOT NULL,
   intent_id TEXT NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   member_id TEXT NOT NULL,
   assignment_id TEXT NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   project_id TEXT NOT NULL REFERENCES project(id),
   task_id TEXT NOT NULL,
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   attempt_no INTEGER NOT NULL CHECK(attempt_no>0),
   task_fence_generation INTEGER NOT NULL CHECK(task_fence_generation>=0),
   dispatch_key TEXT NOT NULL,
   packet_id TEXT NOT NULL,
   capability_id TEXT NOT NULL REFERENCES aw_capability_snapshot(id),
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   session_id TEXT REFERENCES aw_session(id),
   state TEXT NOT NULL CHECK(state IN ('Starting','Running','WaitingOwner','Cancelling','Unknown','Succeeded','Failed','Cancelled','Interrupted')),
   effect_state TEXT NOT NULL CHECK(effect_state IN ('NotInvoked','MayHaveEffect','VerifiedStarted','VerifiedNoEffect','VerifiedEnded')),
   slot_released_at INTEGER,
   slot_release_ref TEXT,
   claimed_at INTEGER NOT NULL,
   launch_marker_at INTEGER,
   started_at INTEGER,
   ended_at INTEGER,
   last_observed_at INTEGER,
   terminal_evidence_ref TEXT,
   elapsed_seconds INTEGER CHECK(elapsed_seconds>=0),
   elapsed_provenance TEXT,
   process_identity_json TEXT CHECK(json_valid(process_identity_json) AND json_type(process_identity_json)='object'),
   actual_model TEXT,
   exit_code INTEGER,
   reason TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(intent_id,attempt_no),
   UNIQUE(device_id,dispatch_key),
   UNIQUE(id,grant_id),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(member_id,grant_id,intent_id) REFERENCES aw_grant_member(id,grant_id,intent_id),
   FOREIGN KEY(intent_id,assignment_id) REFERENCES aw_intent(id,assignment_id),
   FOREIGN KEY(assignment_id,task_id,project_id) REFERENCES aw_assignment(id,task_id,project_id),
   FOREIGN KEY(packet_id,assignment_id) REFERENCES aw_context_packet(id,assignment_id),
   CHECK(ended_at IS NULL OR ended_at>=claimed_at),
   CHECK(elapsed_seconds IS NULL OR elapsed_provenance IS NOT NULL),
   CHECK(state NOT IN ('Succeeded','Failed','Cancelled','Interrupted') OR (ended_at IS NOT NULL AND terminal_evidence_ref IS NOT NULL AND effect_state IN ('VerifiedNoEffect','VerifiedEnded'))),
   CHECK(state<>'Succeeded' OR effect_state='VerifiedEnded'),
   CHECK(slot_released_at IS NULL OR (state IN ('Succeeded','Failed','Cancelled','Interrupted') AND slot_release_ref IS NOT NULL AND slot_released_at>=ended_at))
) STRICT;
```

**Invariant / application boundary:** Attempt counts once per claim, even uncertain. Terminal != stage pass. Verified process end and slot release distinct. process identity PID + creation time/ownership/correlation, not PID only. Application checks all same device/epoch/binding/project/member; launch marker persists before side effect.

#### `aw_run_event` — L

Append-only provider/app observations; correlation and replay detection.

```sql
CREATE TABLE aw_run_event (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   event_key TEXT NOT NULL,
   content_hash TEXT NOT NULL,
   event_kind TEXT NOT NULL,
   source TEXT NOT NULL,
   provider_seq INTEGER,
   provider_at INTEGER,
   observed_at INTEGER NOT NULL,
   recorded_at INTEGER NOT NULL,
   safe_payload TEXT NOT NULL CHECK(json_valid(safe_payload)),
   UNIQUE(run_id,source,event_key)
) STRICT;
```

**Invariant / application boundary:** Duplicate same hash returns original; mismatch quarantine as recovery case/audit. Out-of-order event cannot regress terminal. Raw output never here.

#### `aw_run_control` — L

Stop, permission request, owner response and correlation.

```sql
CREATE TABLE aw_run_control (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   kind TEXT NOT NULL CHECK(kind IN ('Stop','Permission','Input','Auth','Takeover')),
   request_key TEXT NOT NULL,
   request_hash TEXT NOT NULL,
   safe_request_json TEXT NOT NULL CHECK(json_valid(safe_request_json)),
   state TEXT NOT NULL CHECK(state IN ('Pending','Approved','Denied','Requested','Verified','Unknown','Expired')),
   requested_at INTEGER NOT NULL,
   resolved_at INTEGER,
   owner_actor TEXT,
   response_ref TEXT,
   reason TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(run_id,request_key)
) STRICT;
```

**Invariant / application boundary:** Permission response must be explicit, exact request and within pinned authority; no raw auth response. Stop is request until verified. State transitions application rules.

#### `aw_writer_lease` — L

Cooperative writer claim for canonical mutable root, managed or manual.

```sql
CREATE TABLE aw_writer_lease (
  id TEXT PRIMARY KEY NOT NULL,
   binding_id TEXT NOT NULL REFERENCES aw_workspace_binding(id),
   device_id TEXT NOT NULL REFERENCES device(id),
   canonical_root_key TEXT NOT NULL,
   run_id TEXT REFERENCES aw_run(id),
   manual_assignment_id TEXT REFERENCES aw_assignment(id),
   epoch INTEGER NOT NULL CHECK(epoch>=0),
   state TEXT NOT NULL CHECK(state IN ('Held','Unknown','Released')),
   acquired_at INTEGER NOT NULL,
   released_at INTEGER,
   release_evidence_ref TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK((run_id IS NOT NULL AND manual_assignment_id IS NULL) OR (run_id IS NULL AND manual_assignment_id IS NOT NULL)),
   CHECK((state='Released' AND released_at IS NOT NULL AND released_at>=acquired_at AND release_evidence_ref IS NOT NULL) OR (state<>'Released' AND released_at IS NULL))
) STRICT;
```

**Invariant / application boundary:** No TTL release. App verifies canonical alias/overlap and actual process stopped + safe workspace. Manual owner attestation separate from managed evidence. Local-only; not distributed lock or sandbox.

### 4.4 Budget and usage (3 tables)

#### `aw_budget_limit` — L

Finite grant dimension: attempts, wall, optional tokens/cost; hard vs soft.

```sql
CREATE TABLE aw_budget_limit (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   dimension TEXT NOT NULL CHECK(dimension IN ('Attempts','WallSeconds','Tokens','CostMicros')),
   unit_key TEXT NOT NULL,
   cap_units INTEGER NOT NULL CHECK(cap_units>0),
   enforcement TEXT NOT NULL CHECK(enforcement IN ('DispatchBound','Hard','Soft')),
   basis_json TEXT NOT NULL CHECK(json_valid(basis_json) AND json_type(basis_json)='object'),
   UNIQUE(grant_id,dimension,unit_key),
   UNIQUE(id,grant_id),
   CHECK((dimension='Attempts' AND unit_key='count' AND enforcement='DispatchBound') OR
   (dimension='WallSeconds' AND unit_key='seconds' AND enforcement='DispatchBound') OR
   (dimension='Tokens' AND unit_key='tokens' AND enforcement IN ('Hard','Soft')) OR
   (dimension='CostMicros' AND length(unit_key)=3 AND unit_key=upper(unit_key) AND enforcement IN ('Hard','Soft')))
) STRICT;
```

**Invariant / application boundary:** Attempts/wall caps must equal grant fields, checked by app; max attempts counts at claim. CostMicros is budget quantization only; currency code and decimal actual telemetry separate. No mixed currency. Soft cost/token never described as hard.

#### `aw_budget_reservation` — L

Per attempt/dimension ledger: committed spend plus outstanding hold, exact atomic units.

```sql
CREATE TABLE aw_budget_reservation (
  id TEXT PRIMARY KEY NOT NULL,
   grant_id TEXT NOT NULL REFERENCES aw_grant(id),
   limit_id TEXT NOT NULL,
   run_id TEXT NOT NULL,
   initial_units INTEGER NOT NULL CHECK(initial_units>0),
   spent_units INTEGER NOT NULL DEFAULT 0 CHECK(spent_units>=0),
   reserved_units INTEGER NOT NULL CHECK(reserved_units>=0),
   state TEXT NOT NULL CHECK(state IN ('Held','Uncertain','Settled')),
   created_at INTEGER NOT NULL,
   updated_at INTEGER NOT NULL,
   settlement_ref TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   UNIQUE(limit_id,run_id),
   FOREIGN KEY(limit_id,grant_id) REFERENCES aw_budget_limit(id,grant_id),
   FOREIGN KEY(run_id,grant_id) REFERENCES aw_run(id,grant_id),
   CHECK(state<>'Settled' OR (reserved_units=0 AND settlement_ref IS NOT NULL))
) STRICT;
```

**Invariant / application boundary:** Claim atomically all dims; `spent+reserved` sums per cap; actual may exceed bound, never clamp; unresolved actual keep conservative hold or explicit Unknown blocker; settlement only with proof. No floating point monetary arithmetic.

#### `aw_usage_event` — L

Raw normalized telemetry, actual/estimated/unknown; per metric, source and counter epoch.

```sql
CREATE TABLE aw_usage_event (
  id TEXT PRIMARY KEY NOT NULL,
   run_id TEXT NOT NULL REFERENCES aw_run(id),
   source TEXT NOT NULL,
   event_key TEXT NOT NULL,
   content_hash TEXT NOT NULL,
   metric TEXT NOT NULL,
   counter_epoch TEXT NOT NULL,
   counter_kind TEXT NOT NULL CHECK(counter_kind IN ('Delta','Cumulative','Final')),
   quality TEXT NOT NULL CHECK(quality IN ('Actual','Estimated','Unknown')),
   units_int INTEGER CHECK(units_int>=0),
   amount_decimal TEXT,
   currency TEXT,
   basis_json TEXT NOT NULL CHECK(json_valid(basis_json)),
   observed_at INTEGER NOT NULL,
   provider_seq INTEGER,
   UNIQUE(run_id,source,event_key,metric,counter_epoch),
   CHECK((quality='Unknown' AND units_int IS NULL AND amount_decimal IS NULL) OR
   (quality<>'Unknown' AND ((units_int IS NOT NULL AND amount_decimal IS NULL AND currency IS NULL) OR (units_int IS NULL AND amount_decimal IS NOT NULL AND currency IS NOT NULL AND length(currency)=3))))
) STRICT;
```

**Invariant / application boundary:** App validate metric/unit, decimal canonical nonnegative, counter semantics (no duplicate delta or overlapping token categories), unknown coverage. PM API telemetry stays in core ai_request. CostMicros ceil for conservative cap; retain exact decimal amount.

### 4.5 Report, evidence & operations (10 tables)

#### `aw_report_link` — L

Link existing agent_report to optional assignment/run/artifact; validation extension.

```sql
CREATE TABLE aw_report_link (
  report_id TEXT PRIMARY KEY NOT NULL REFERENCES agent_report(id),
   assignment_id TEXT REFERENCES aw_assignment(id),
   run_id TEXT,
   artifact_id TEXT REFERENCES aw_artifact(id),
   validation TEXT NOT NULL CHECK(validation IN ('Received','Validated','Invalid','Conflict','Stale','NeedsReview')),
   reasons_json TEXT NOT NULL CHECK(json_valid(reasons_json)),
   reviewed_at INTEGER,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id),
   CHECK(run_id IS NULL OR assignment_id IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Legacy report can have no extension row or no managed run. Core status separate; extension validation does not mark Accepted. Report ID/hash conflicts use core inbox/quarantine + aw_recovery_case.

#### `aw_stage_result` — L

Immutable validated role result for exact artifact/generation.

```sql
CREATE TABLE aw_stage_result (
  id TEXT PRIMARY KEY NOT NULL,
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   run_id TEXT,
   report_id TEXT REFERENCES agent_report(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   result_version INTEGER NOT NULL CHECK(result_version>0),
   outcome TEXT NOT NULL CHECK(outcome IN ('Completed','Rejected','Failed','Superseded','Cancelled')),
   validation TEXT NOT NULL CHECK(validation IN ('Validated','Invalid','Stale','NeedsReview')),
   findings_json TEXT NOT NULL CHECK(json_valid(findings_json)),
   tests_json TEXT NOT NULL CHECK(json_valid(tests_json)),
   coverage_json TEXT NOT NULL CHECK(json_valid(coverage_json)),
   decided_by TEXT NOT NULL,
   decided_at INTEGER NOT NULL,
   UNIQUE(assignment_id,result_version),
   UNIQUE(id,assignment_id),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id)
) STRICT;
```

**Invariant / application boundary:** Historical decision not overwrite; later invalidation separate. Role outcome requires deterministic stage gate or owner review; report pass != verified. Manual result may have no run; non-code stage may use approved FileSnapshot.

#### `aw_result_invalidation` — L

Append-only evidence applicability/staleness decisions.

```sql
CREATE TABLE aw_result_invalidation (
  id TEXT PRIMARY KEY NOT NULL,
   result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   new_artifact_id TEXT REFERENCES aw_artifact(id),
   disposition TEXT NOT NULL CHECK(disposition IN ('Stale','RevalidatedForArtifact')),
   reason TEXT NOT NULL,
   evidence_ref TEXT NOT NULL,
   actor TEXT NOT NULL,
   recorded_at INTEGER NOT NULL,
   CHECK(disposition<>'RevalidatedForArtifact' OR new_artifact_id IS NOT NULL)
) STRICT;
```

**Invariant / application boundary:** Only explicit review with proven unaffected scope for applicability to new artifact. Does not rewrite prior result or acceptance. Core invalidation/reopen via owner core command.

#### `aw_handoff` — L

Bàn giao result + artifact sang target assignment generation.

```sql
CREATE TABLE aw_handoff (
  id TEXT PRIMARY KEY NOT NULL,
   source_assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   source_result_id TEXT NOT NULL,
   source_run_id TEXT,
   target_assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   handoff_key TEXT NOT NULL UNIQUE,
   payload_hash TEXT NOT NULL,
   safe_summary_json TEXT NOT NULL CHECK(json_valid(safe_summary_json)),
   created_at INTEGER NOT NULL,
   FOREIGN KEY(source_result_id,source_assignment_id) REFERENCES aw_stage_result(id,assignment_id),
   FOREIGN KEY(source_run_id,source_assignment_id) REFERENCES aw_run(id,assignment_id),
   CHECK(source_assignment_id<>target_assignment_id)
) STRICT;
```

**Invariant / application boundary:** Dedup key from predecessor stage/generation + attempt (or manual result identity) + artifact + target generation; verify same task/chain lineage and validity, no automatic task acceptance.

#### `aw_evidence_link` — L

Role result ↔ core evidence; references, not duplicated acceptance.

```sql
CREATE TABLE aw_evidence_link (
  result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   evidence_id TEXT NOT NULL REFERENCES evidence(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   purpose TEXT NOT NULL,
   PRIMARY KEY(result_id,evidence_id,purpose)
) STRICT;
```

**Invariant / application boundary:** Check core node/project equality and artifact provenance; accepted evidence must not depend on expiring raw logs. No direct mutation of core evidence by provider.

#### `aw_acceptance_link` — L

Owner core acceptance ↔ reviewed artifact and stage results.

```sql
CREATE TABLE aw_acceptance_link (
  acceptance_id TEXT NOT NULL REFERENCES acceptance(id),
   result_id TEXT NOT NULL REFERENCES aw_stage_result(id),
   artifact_id TEXT NOT NULL REFERENCES aw_artifact(id),
   packet_hash TEXT,
   package_hash TEXT NOT NULL,
   PRIMARY KEY(acceptance_id,result_id)
) STRICT;
```

**Invariant / application boundary:** Insert only within owner acceptance transaction after core validation; hash canonical acceptance package; core acceptance remains sole authority; never use this link to auto accept. Legacy/no-agent acceptance needs no row.

#### `aw_checkpoint_link` — L

Optional provenance of core checkpoint revision from Agent assignment/report/run.

```sql
CREATE TABLE aw_checkpoint_link (
  checkpoint_revision_id TEXT PRIMARY KEY NOT NULL REFERENCES checkpoint_revision(id),
   assignment_id TEXT NOT NULL REFERENCES aw_assignment(id),
   run_id TEXT,
   report_id TEXT REFERENCES agent_report(id),
   FOREIGN KEY(run_id,assignment_id) REFERENCES aw_run(id,assignment_id)
) STRICT;
```

**Invariant / application boundary:** Agent checkpoint Pending until owner confirms under core rules; do not store second checkpoint state.

#### `aw_recovery_case` — L

Durable unknown launch/writer/permission/report/budget conflict and owner resolution.

```sql
CREATE TABLE aw_recovery_case (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   intent_id TEXT REFERENCES aw_intent(id),
   run_id TEXT REFERENCES aw_run(id),
   lease_id TEXT REFERENCES aw_writer_lease(id),
   kind TEXT NOT NULL,
   reason_code TEXT NOT NULL,
   state TEXT NOT NULL CHECK(state IN ('Open','Reconciling','Resolved','Isolated')),
   observed_json TEXT NOT NULL CHECK(json_valid(observed_json)),
   created_at INTEGER NOT NULL,
   resolved_at INTEGER,
   resolution_ref TEXT,
   actor TEXT,
   revision INTEGER NOT NULL DEFAULT 0 CHECK(revision>=0),
   CHECK(state NOT IN ('Resolved','Isolated') OR (resolved_at IS NOT NULL AND resolution_ref IS NOT NULL AND actor IS NOT NULL))
) STRICT;
```

**Invariant / application boundary:** Isolated != verified stop; retains unresolved original reservations. Recovery evidence and CAS before release; malformed config/quarantine can be linked by safe observed refs without intent/run.

#### `aw_diagnostic_blob` — L

Bounded protected local raw payload/log content metadata, retention tracking.

```sql
CREATE TABLE aw_diagnostic_blob (
  id TEXT PRIMARY KEY NOT NULL,
   device_id TEXT NOT NULL REFERENCES device(id),
   run_id TEXT REFERENCES aw_run(id),
   kind TEXT NOT NULL,
   protected_ref TEXT NOT NULL UNIQUE,
   content_hash TEXT NOT NULL,
   byte_count INTEGER NOT NULL CHECK(byte_count>=0),
   redacted INTEGER NOT NULL CHECK(redacted IN (0,1)),
   created_at INTEGER NOT NULL,
   retain_until INTEGER,
   pruned_at INTEGER,
   CHECK(retain_until IS NULL OR retain_until>=created_at),
   CHECK(pruned_at IS NULL OR pruned_at>=created_at)
) STRICT;
```

**Invariant / application boundary:** Never raw secret; protected store + redaction prior persistence. Keep hash/ref tombstone on pruning; active grant, required evidence, unresolved run cannot lose necessary bytes. No sync.

#### `aw_pm_proposal_link` — M

Reuse core ai_request/change_proposal for AI PM; extension context only.

```sql
CREATE TABLE aw_pm_proposal_link (
  proposal_id TEXT PRIMARY KEY NOT NULL REFERENCES change_proposal(id),
   request_id TEXT REFERENCES ai_request(id),
   assignment_id TEXT REFERENCES aw_assignment(id),
   kind TEXT NOT NULL CHECK(kind IN ('Assignment','RoleChain','Breakdown','Blocker','Summary','NextAction','Rework')),
   source_revision_hash TEXT NOT NULL,
   created_at INTEGER NOT NULL
) STRICT;
```

**Invariant / application boundary:** Core proposal state/owner approval remains authoritative for technical changes; AI PM proposal cannot grant launch or accept. App validates project scope and destination.

## 5. Indexes, constraints and access paths

Index names match accompanying DDL. Unique partial indexes provide defense-in-depth for active writer and attempt state; they do not verify external processes or actual runtime authorization. Query plans need measurement with realistic data on target Windows/SQLite build. Add FK child indexes if profiling shows need; no blanket duplicate indexes.

| Index | DDL |
|---|---|
| `aw_one_designated_local` | `CREATE UNIQUE INDEX aw_one_designated_local ON aw_runtime_control(workspace_id) WHERE designated=1` |
| `aw_capability_recent` | `CREATE INDEX aw_capability_recent ON aw_capability_snapshot(device_id,provider_key,observed_at DESC)` |
| `aw_artifact_history` | `CREATE INDEX aw_artifact_history ON aw_artifact(binding_id,observed_at DESC)` |
| `aw_assignment_task` | `CREATE INDEX aw_assignment_task ON aw_assignment(task_id,status,updated_at DESC)` |
| `aw_assignment_board` | `CREATE INDEX aw_assignment_board ON aw_assignment(project_id,status,updated_at DESC)` |
| `aw_manual_history` | `CREATE INDEX aw_manual_history ON aw_manual_observation(assignment_id,observed_at DESC)` |
| `aw_intent_queue_scan` | `CREATE INDEX aw_intent_queue_scan ON aw_intent(queue_id,state,ordinal)` |
| `aw_grant_active` | `CREATE INDEX aw_grant_active ON aw_grant(device_id,state,expires_at)` |
| `aw_one_held_attempt_per_intent` | `CREATE UNIQUE INDEX aw_one_held_attempt_per_intent ON aw_run(intent_id) WHERE slot_released_at IS NULL` |
| `aw_one_effectful_attempt` | `CREATE UNIQUE INDEX aw_one_effectful_attempt ON aw_run(intent_id) WHERE effect_state IN ('VerifiedStarted','VerifiedEnded')` |
| `aw_device_held_runs` | `CREATE INDEX aw_device_held_runs ON aw_run(device_id,project_id) WHERE slot_released_at IS NULL` |
| `aw_assignment_runs` | `CREATE INDEX aw_assignment_runs ON aw_run(assignment_id,claimed_at DESC)` |
| `aw_session_runs` | `CREATE INDEX aw_session_runs ON aw_run(session_id,claimed_at DESC)` |
| `aw_run_event_time` | `CREATE INDEX aw_run_event_time ON aw_run_event(run_id,recorded_at,id)` |
| `aw_one_writer_root` | `CREATE UNIQUE INDEX aw_one_writer_root ON aw_writer_lease(device_id,canonical_root_key) WHERE state IN ('Held','Unknown')` |
| `aw_lease_run` | `CREATE INDEX aw_lease_run ON aw_writer_lease(run_id,state)` |
| `aw_budget_ledger` | `CREATE INDEX aw_budget_ledger ON aw_budget_reservation(limit_id,state)` |
| `aw_usage_metric` | `CREATE INDEX aw_usage_metric ON aw_usage_event(run_id,metric,counter_epoch,observed_at)` |
| `aw_report_assignment` | `CREATE INDEX aw_report_assignment ON aw_report_link(assignment_id,validation)` |
| `aw_handoff_target` | `CREATE INDEX aw_handoff_target ON aw_handoff(target_assignment_id,created_at DESC)` |
| `aw_recovery_open` | `CREATE INDEX aw_recovery_open ON aw_recovery_case(device_id,state,created_at)` |
| `aw_policy_lookup` | `CREATE INDEX aw_policy_lookup ON aw_policy_revision(workspace_id,scope,scope_key,version DESC)` |
| `aw_queue_device_state` | `CREATE INDEX aw_queue_device_state ON aw_queue(device_id,state,updated_at)` |
| `aw_context_assignment` | `CREATE INDEX aw_context_assignment ON aw_context_packet(assignment_id,created_at DESC)` |
| `aw_result_artifact` | `CREATE INDEX aw_result_artifact ON aw_stage_result(artifact_id,decided_at)` |
| `aw_blob_retention` | `CREATE INDEX aw_blob_retention ON aw_diagnostic_blob(device_id,retain_until) WHERE pruned_at IS NULL` |

### 5.1 Defensive trigger catalogue

```sql
CREATE TRIGGER aw_no_retry_after_possible_effect BEFORE INSERT ON aw_run
WHEN EXISTS(SELECT 1 FROM aw_run WHERE intent_id=NEW.intent_id AND (effect_state<>'VerifiedNoEffect' OR slot_released_at IS NULL))
BEGIN SELECT RAISE(ABORT,'prior attempt not verified no-effect and released'); END;
```

```sql
CREATE TRIGGER aw_run_terminal_immutable BEFORE UPDATE OF state, effect_state, terminal_evidence_ref, ended_at ON aw_run
WHEN OLD.state IN ('Succeeded','Failed','Cancelled','Interrupted') AND
 (NEW.state IS NOT OLD.state OR NEW.effect_state IS NOT OLD.effect_state OR NEW.terminal_evidence_ref IS NOT OLD.terminal_evidence_ref OR NEW.ended_at IS NOT OLD.ended_at)
BEGIN SELECT RAISE(ABORT,'terminal run history immutable'); END;
```

```sql
CREATE TRIGGER aw_managed_lease_release_guard BEFORE UPDATE OF state ON aw_writer_lease
WHEN OLD.state<>'Released' AND NEW.state='Released' AND OLD.run_id IS NOT NULL AND NOT EXISTS(
 SELECT 1 FROM aw_run WHERE id=OLD.run_id AND state IN ('Succeeded','Failed','Cancelled','Interrupted') AND effect_state IN ('VerifiedNoEffect','VerifiedEnded'))
BEGIN SELECT RAISE(ABORT,'managed release requires terminal run evidence'); END;
```

### 5.2 Common read paths

| View / query | Path | Notes |
|---|---|---|
| Settings effective mode | aw_policy_revision latest per scope, aw_task_fence, runtime_control | Resolve three fields independently, provenance; no row default Manual only with valid environment |
| Agent board | task → assignment by project/status → latest run/event | Distinguish assignment state from run state and stale/unknown |
| Queue head | aw_queue device/state → aw_intent ordinal/state → aw_grant_member/grant | Do not schedule in SQL query alone; app gate and expected revisions |
| Context preview | assignment → context_packet latest → context_source | Verify protected bytes and refs; approved version pinned |
| Session history | run by assignment/session → events/control | Paged, stable ordering, no unbounded log fetch |
| Capacity | run slot_released_at IS NULL, grouped by local device/project; writer_lease state Held/Unknown | Count attempt once, not assignment + run; human WIP separate |
| Budget | aw_budget_limit → reservations by limit; usage events | Aggregate checked integer; keep unknown holds; no recompute from raw strings without validation |
| Evidence package | task → assignment/results → invalidations, artifact, evidence links, reports | Must include blockers, missing, stale; core acceptance lookup separate |
| Resume | core checkpoint confirmed + pending, assignment/result/handoff, recovery cases | Opening view does not launch |
| Recovery | recovery_case open → intent/run/lease and event provenance | Reconcile state, never treat stale timestamp as stopped |
| Local diagnostics | diagnostic_blob by device/retention and run | Bounded pages; pruning respects unresolved/evidence references |

No new progress table or second task state table. Existing core `progress_snapshot`, `engine_result` remain authoritative for accepted-weight progress and forecast. Agent metrics derived views are separate: active slots, stage completion, elapsed, usage coverage, pending owner decisions. Stage success must not update core progress. Existing human analytics unchanged.

## 6. Integrity matrix: database versus domain/OS

SQL constraints are necessary, not sufficient. Application commands execute under single writer, stable IDs, scope checks, expected revision, audit, protected runtime capability. Do not expose direct SQL editing as supported workflow.

| Invariant | Database reference | Application / OS obligation |
|---|---|---|
| Task/project match | Composite FK task(id,project_id), chain/assignment constraints | Project belongs to correct workspace; executable leaf, task lifecycle, prerequisite and AC checks |
| Device/project/profile scope | FKs reference existing rows | Check all `device.workspace_id`, project.workspace_id, repo.project_id, profile.workspace_id and profile allowlist; match run/queue/grant/member/session/device/epoch/root/assignment consistently |
| Canonical worktree | Unique binding per device/root/project + writer partial UNIQUE across device/root | Verify real canonical identity, aliases, nested/overlap roots, reparse/junction and shared Git metadata; OS/provider sandbox separately; external writers can bypass cooperative DB lease |
| Auto hidden | CHECK mode only Manual/SemiAuto/Inherit with global no Inherit | Reject at UI, config, importer, API, migration, runtime; invalid persisted environment blocks, not silently fallback |
| Local designated device | Partial unique one designated per workspace in DB | Not distributed lock. Protected device authority, transfer verification, offline old device blocks affected takeover. No duplicate launch solely because local DB says designated |
| Mode switch fence | aw_task_fence generation + member/run pinned generation | Bump affected tasks atomically, invalidate old approval; verify actual effective values and descendants; no resume via config |
| Chain DAG | Stage same-chain FK, unique ordinal, no self edge | Detect cycles, order, allowed role/profile and required stage/evidence; no dynamic expansion |
| Assignment state | Enum + terminal outcome CHECK | AW-BR-018 full transition matrix; assignment closed != task accepted; role match |
| Exact or recipe grant | XOR fields, caps/expiry/active approval timestamp | Hash actual bytes, bounded recipe schema/lineage, same queue/member order, approval explicit, permission and expiry at now; never infer approval from row existence |
| Queue order | UNIQUE(queue,ordinal) | Validate finite membership/order hash, max entries, skip independent only approved; freeze after approve |
| Launch dedup | Unique attempt/dispatch key; one held attempt per intent; no retry after possible effect trigger | Dedup command receipt, idempotency correlation; claim generation and last-second fence; no blind retry after timeout; never create run on sync |
| Unknown run & writer | Held slot partial index; terminal constraints and release trigger; writer partial UNIQUE Held/Unknown | Verify actual stop/identity/side effects before terminal/release; proof refs real, not strings from untrusted report; retain ambiguous resources |
| Terminal event | Immutable terminal core fields trigger + event unique key | Validate transitions, ordering, event hash, provider ownership, not merely exit 0; quarantine conflicting terminal evidence |
| Session resume | Resume requires session ref; session identity unique | Same task/role/provider/device/workspace; verified support and explicit approval; no GUI history guarantee |
| Budget nonnegative | Integer units/positive caps, per-limit/run UNIQUE, settled zero hold + proof | Atomic aggregate cap check and checked arithmetic; attempt charge at claim; reserve wall; actual can exceed, never clamp; no hard budget without enforcement |
| Usage provenance | Quality/nullable numeric constraints + dedup event key | Validate decimals/counter epochs/delta vs cumulative/known coverage, token category overlap; no actual invented from estimate |
| Artifact and packet | Hash fields, immutable revision uniqueness, manifest entry FK | Validate complete relevant dirty/untracked refs, exact content bytes, source allowlist, freshness and role artifact identity; no automatic checkout/merge |
| Report linkage | V1 report optional link, run belongs assignment composite FK | Validate version, same task/project/role/artifact, dedup same project/report ID + hash; no execution from report; legacy no synthetic run |
| Review and evidence | Result version, handoff/evidence relations, invalidations append | Deterministic stage gate; mandatory FAIL/NOT_RUN blocks; stale artifact evidence re-review; verify source result/target same task/chain/approved generation |
| Owner acceptance | Link existing acceptance, no second acceptance state | Only core owner command can create acceptance; expected task/artifact revision, valid AC/results, no known fail, aggregate exact package; no auto increase weight |
| Backup/restore/sync | All authority tables local by design, schema marker | External non-restored generation/credential fence, revoke restored authority, do not rehydrate pending launch; sync only typed whitelist, no generic extension table sync |
| SQL tampering | CHECK/unique/FK defense-in-depth | Local DB attacker may modify data or bypass triggers; verify protected authority/fingerprint at runtime, no security claim against arbitrary OS admin |

### 6.1 Canonical root, run and authority identity

`binding_id` identifies app mapping, `canonical_root_key` identifies actual normalized mutable root across mappings on same device. The partial index keys `(device_id,canonical_root_key)` not project/repository ID, so duplicate mappings to same root cannot hold two leases. App checks overlapping roots and actual filesystem identity (not just lowercase string hash), shared `.git` refs and external process/writer. Read-only stage can omit writer lease only if actual permission and isolated testing side effects are enforced. All managed attempts still count one active slot, regardless of writer. The schema has no distributed mutex claim.

For authority, compare device/epoch and current task fence generation against grant/member/run; pin role profile/template version, canonical workspace identity, mode provenance, task/AC/plan/dependency revisions, capability validity and permission hash. Grant approved exact member/recipe is immutable except lifecycle. Any material mutation invalidates affected grant (new grant/revision and audit), not overwriting approved scope. Dispatch key generated from intent+attempt+device identity; duplicate commands return prior receipt for same hash, conflicting hash quarantine.

### 6.2 Artifact and role-result lineage

Artifact manifest includes version, repo/worktree, base commit when Git, dirty/untracked paths, deleted entries, relevant fixture/config/toolchain refs, content hashes and verification time. Canonical manifest is authority; `aw_artifact_entry` is normalized projection written atomically, hashes validated. FileSnapshot supports non-Git/documentation projects only if equivalent scope/provenance checks possible. Review/Test pins immutable snapshot or verifies actual content before and after; no claim a mutable root is immutable. Result may be created for a failed reviewed stage when a pin exists; missing artifact/report remains AwaitingReview/Blocked with recovery reason, not fake result. `aw_result_invalidation` adds Stale or explicit applicability decision with evidence; old history remains. Handoff key unique from predecessor result+attempt (manual result identity allowed)+artifact+target generation. Rework uses a fresh assignment generation or approved intent under same task; no cycle created in stage DAG.

## 7. Transaction boundaries and concurrency protocol

**SQL transaction is not external process transaction.** App uses existing single writer queue; each short transaction persists intent/state/audit, never holds DB write lock while waiting provider. Reads for decision on consistent snapshot; volatile checks immediately before invocation; if effect uncertain retain reservations. No exactly-once claim for CLI/API.

| TX | Command / operation | Atomic local changes | External work & failure |
|---|---|---|---|
| AW-TX-01 | Config change / switch mode | Insert policy revision, bump affected task fence, pause pending intents/queue, invalidate grants, audit+receipt | Active run safe finish/stop choice, verify no new call. No config launch |
| AW-TX-02 | Profile/chain/assignment | Immutable versions + stage edges, generation/supersedes, audit | No provider call; cycle and role validation first |
| AW-TX-03 | Context packet build | Commit artifact refs + packet/source rows after protected blobs published; audit | Reads outside writer with pinned snapshot; missing bytes/diff drift blocks; orphan blob cleanup |
| AW-TX-04 | Owner grant | Queue order hash + intent/members, grant + caps, exact preview hash, owner consent, command receipt/audit | No launch until separate valid claim; replay same hash returns existing |
| AW-TX-05 | Claim dispatch | Revalidate all gates; update intent claim generation; insert run Starting; core start/rework only explicitly owner-authorized; budget reservations incl attempt charge; writer lease if required; audit/receipt | All or none on failure. No provider call before commit |
| AW-TX-06 | Launch marker | Persist run and intent Launching marker/correlation; effect_state MayHaveEffect before possible external call, audit | Recheck fence in coordinator immediately before typed adapter. Crash after marker -> uncertain; no blind retry |
| AW-TX-07 | Observation/reconcile | Insert dedup event, verified identity/session, update run/intent state/revision, recovery case if uncertain | Probe ownership + PID creation time/correlation; event transport success != stage success |
| AW-TX-08 | Terminal & settlement | Terminal result, verified slot release/lease release if safe, budget settlement or Uncertain hold, intent Finished or Blocked as appropriate, audit | Separate proof of no live writer and usage; may commit terminal while retaining hold. No automatic rollback of files |
| AW-TX-09 | Ingest report | Core inbox/dedup, aw_report_link, review state, evidence proposals, safe audit | Validate schema/hash/path/artifact before associating; V1 remains legacy; no task Done |
| AW-TX-10 | Stage outcome/handoff | Reviewed result, evidence links, stage outcome, handoff and next draft or authorized queue state, audit | Freshness recheck, recipe actual packet generation; next launch uses AW-TX-05 again |
| AW-TX-11 | Owner acceptance | Core Acceptance/AC evidence/task transition + aw_acceptance_link + checkpoint/progress invalidation through core, audit/receipt/outbox only allowed core payload | Verify exact artifact and evidence before commit; no external push/merge/deploy |
| AW-TX-12 | Emergency stop/revoke | Persist local latch/epoch fence or scoped invalidation first; pause queues, record stop controls, audit | Then request correlated cancel/stop; uncertain result stays Unknown and holds resources |
| AW-TX-13 | Takeover/recovery | Safe writer release only after proof; recovery case resolution; manual writer reservation, checkpoint proposal, fresh fence and approval as needed | Manual external process not app controlled; owner attestation+workspace check, preserve changed files |
| AW-TX-14 | Restore/startup/upgrade | Ensure migration/version + external fence; disable dispatch, pause nonterminal queues, invalidate or quarantine restored grants, reconstruct recovery cases | Observe/reconcile only; new launch requires owner continuation, no old authority replay |
| AW-TX-15 | Usage ingest | Dedup event+counter verification, adjust spent/reserved, overrun reason/stop flag, audit | Hard cap unsupported => block; stop request can incur further cost; preserve actual not clamp |

### 7.1 Example claim algorithm (pseudocode, not executable SQL)

```text
claim(intent_id, approved_member_id, expected_revisions, command_id):
  begin single-writer transaction
  assert command receipt unique or return identical result
  read core + policy + authority + queue + workspace state
  validate AW-BR-010, 019..022, 028..037, 041..049
  assert local gate enabled, no latch, epoch + task generation match
  assert approved member matches intent, scope, packet OR bounded recipe
  assert current context/artifact valid and role capability verified
  assert queue head/allowed independent skip; no unresolved prior attempt
  assert human WIP gate if core start/rework; explicit owner authorization
  count held attempts globally and per project (one row per attempt)
  assert active + 1 <= each effective cap
  for each enabled budget dimension:
      assert checked_sum(spent + reserved + requested) <= cap
  insert run Starting (effect NotInvoked) with distinct dispatch key
  reserve attempt charge and remaining budget; reserve writer if applicable
  persist claim and core start/rework if authorized; audit; receipt
  commit
  outside DB lock: probe volatile facts, mark launch boundary, recheck fence
  invoke only verified typed adapter, persist observation or Unknown
```

One active writer per canonical mutable root is SQL unique + app OS check. One held attempt per intent is unique regardless of device. No new attempt on same intent unless prior verified no effect + slot released and policy allows bounded pre-effect retry. A retry consumes new attempt budget, no reused dispatch key; a completed effectful execution requires new approved intent for next role or rework. The app cannot count released slot merely because run terminal; `slot_released_at` only after verified reconciliation, writer safety and policy. Unknown budget may remain after safe writer/slot release, and blocks budget-dependent next launches.

### 7.2 Budget ledger example (seconds)

Grant total wall 120 minutes = 7,200 seconds; spent 1,800 seconds, outstanding hold 3,000 seconds. Next run bound 2,400 seconds is admissible (=7,200), 2,401 is denied. When one 3,000-second reservation reconciles to actual 2,100 seconds, the transaction updates spent and unused hold once; actual over bound recorded as overrun without clipping. Unknown actual retains conservative hold (or explicit uncertain blocker). `Attempts` limit charged 1 on claim; `WallSeconds` uses per-run bound; hard token/cost optional only if enforceable. CostMicros is integer conservative dispatch accounting, not exact vendor invoice. Sum by grant/dimension/currency, not across overlapping token categories or currencies. Any project/device/profile additional cap must intersect effective grant constraints and serialize checks; aggregate shared caps across grants need application registry and validation, not just per-grant ledger. Pilot defaults from BUSINESS_RULES_DELTA; owner still selects actual finite grant caps and expiry.

## 8. Local data, cloud sync, retention and backup

| Classification | Examples | Policy |
|---|---|---|
| Never executable via cloud/import/restore | runtime_control, task_fence, grant/member, queue, intent, run/session, writer lease, run control, reservations, recovery | Local only, no outbox entries; do not consume remote payload as authority |
| Local sensitive | root/path identity, raw context, prompt/template bytes, provider session refs, capability auth handle, diagnostics, raw usage | Protected store and redaction, local default; no raw keys, no unbounded logs |
| Potential redacted metadata | profile display/role, policy labels, assignment stage/outcome, role chain names, summary references | M classification only; optional future typed schema and consent; all new extension data stays local at initial release unless UPGRADE/INTEGRATION explicitly approve typed redacted metadata |
| Existing core shared data | project/task, acceptance, confirmed checkpoint, safe reviewed report/evidence where allowed | Keep current core sync contract. Avoid leaking local-only extension refs in payload; if evidence unavailable on peer show provenance/availability, no fake verification |
| Usage | actual/estimated/unknown + coverage | Local by default; export aggregates only with consent/redaction, not auth/session IDs |

Sync server RLS and typed command parity remain v1.0 responsibility. No generic ORM table replication. New metadata schema must define entity kind/typed postimage/allowed transitions/version, conflict handling, old-client compatibility, redaction and RLS before enable. Remote mode labels do not become local authority; owner locally revalidates/re-enables. If sync updates core task or dependency, invalidate affected pending execution and reconcile active; never launch from sync. Designated device row is local coordination only; if other device unreachable, affected dispatch/takeover blocked until verified or explicit isolated workload. No distributed lock guarantee.

Backups include consistent SQLite snapshot, checksums and permitted protected blobs manifest; credentials excluded or separate protected store. Do not copy DB file while WAL active. Snapshot and blob manifest boundary must be recoverable, not claim global ACID across files. Before backup prune, ensure required evidence retained. Retention of raw logs configurable after owner review; default cap per BR 10 MiB/run, packet 256 KiB, report 1 MiB, no hard-coded retention days yet. Prune raw log only after terminal/reconciled, no active grant/ref needed, no unresolved findings or accepted proof dependency; keep summary/hash/provenance and explicit pruned marker. If owner deletes/export history, preserve core integrity; no cascade. Audit and evidence safe refs remain valid or explicitly unavailable. Unknown state/unsupported schema never transformed into Success.

Restore must disable managed dispatch **before** any worker startup, including when restored DB has `Active` queue and `managed_enabled=1`. Runtime control epoch cannot be trusted if restored DB rolls back same epoch. Use external protected per-install/device epoch or equivalent un-restored generation/nonce and a startup recovery latch; require explicit fresh owner grant for restored authority. Preserve historical IDs and run/lease evidence, do not blindly drop unresolved holds; reconstruct recovery cases from saved intent+attempt state. Old process may still be live even if restored backup predates it: inspect owned process registry/adapter and workspace before authorizing affected root. If proof missing, isolate or block. Backup/restore not a permission-grant mechanism. Exact protected local fence implementation and backup policy in ARCHITECTURE_EXTENSION/UPGRADE_PLAN.

## 9. Migration and compatibility

### 9.1 Preconditions & release sequencing

- Default roadmap: complete/accept v1.0 first. No v1.1 migrations applied by T001–T078. D2 compatibility review may propose minimal v1.0 changes through CR (stable UUID, command-only acceptance, schema guard, additive migration, source refs, immutable history), not implement Agent Runtime prematurely.
- Inspect actual v1.0 EF migration history, SQLite versions, schema fingerprint, pending writes/sync, core `agent_report` dedup and backup status. Stop sync/writers safely; no active managed runtime in v1.0, but detect manual external writer before first managed dispatch. Snapshot protected refs + DB consistent backup and test restore on copy. Verify enough disk space and migration lock.
- Check version compatibility at app startup before DB write. v1.0 must reject newer incompatible schema for writing; marker in reference is not enough for old binaries that do not know it. Add/verify a core app schema compatibility gate via owner-reviewed CR if existing implementation lacks one. Production EF migrations versioned and atomic. Reference script is intentionally one-time; rerun rejected, no `IF NOT EXISTS` to hide partial mismatch. It assumes fresh v1.0 reference schema; no live DB execution guidance as-is.

### 9.2 Staged migration plan (proposed ordering)

| Phase | Changes | Gate |
|---|---|---|
| DB-A | Marker, policy/profile/capability, task fence, workspace binding/artifact | Verify old schema unchanged; Manual default; capability rows not executable |
| DB-B | Role chain, assignment, manual observation, context/prompt versions | Old task IDs/weights/history preserved; legacy report imports |
| DB-C | Queue/intent/grant/member/session/run/event/control/lease, runtime control | Managed disabled, crash/replay/authority test; create runtime FK group transactionally (aw_intent forward ref aw_session) |
| DB-D | Budget/usage/reservations, report/result/handoff/evidence/acceptance/checkpoint links, recovery and diagnostic/PM | Validate scope and constraints, migration fixture, no implicit core status change |
| DB-E | Integrate application, provider capability spikes, Windows sandbox/stop verification, optional metadata sync review | Enable verified adapter only after owner setup, fresh grant and all release gates |

Reference DDL creates all groups in one transaction; production may split migrations by dependency graph and release milestones. No runtime launch in migration/seed. Seed no grants, sessions, leases, runs or designated device. Global policy absent means Manual/SingleTask/Recommended, runtime absent disabled + recovery latch until setup; unsupported config blocks. Do not fabricate managed runs for legacy reports. `aw_schema_info` is reference marker only; production migration ledger plus minimum app schema gate authoritative. Existing v1.0 tables stay byte-for-byte DDL in this reference; EF actual migration may need core refinements identified through compatibility review.

### 9.3 Validation after migration

Run `PRAGMA integrity_check` and `foreign_key_check` on migrated copy before activating extension; production migrator validates before final commit where feasible. Compare old/new core record counts, stable IDs, schema, baseline/plan heads, criterion revisions, acceptances and evidence, sessions/checkpoint, report/history/audit, sync cursor/outbox and tombstones. Confirm task accepted weight before/after same. Confirm no active authority seeded; first app start defaults Manual and no provider launch. Re-run old application regression suite on upgraded v1.1 build, not just SQL constraints. Need actual populated backups and Windows EF runtime tests.

### 9.4 Rollback and downgrade

No automatic drop of `aw_` tables after v1.1 data exists. On migration failure rollback transaction, preserve original backup, verify integrity, enter recovery mode. If v1.1 has run or user data, stop and reconcile provider/leases first; export relevant history/accepted core changes and reconcile against verified backup with owner. Restoring pre-upgrade backup may discard changes after upgrade; explicit confirmation required. Do not allow v1.0 app to write v1.1 DB. Read-only export or forward fix preferred if downgrade would lose data. Exact scripts and upgrade matrix in UPGRADE_PLAN.

## 10. Reason codes, provenance and security boundary

Use AW-BR-055/061 reason precedence and typed error contract. Persist safe reason code, scope, observed revision/time, retry class, correlation and next action through `aw_recovery_case`, aggregate reason, run event and core audit; no raw secrets. `Unknown` remains visible, not auto-zero. Key examples: MODE_BLOCKED, DEVICE_NOT_AUTHORIZED, STOP_LATCHED, RECOVERY_REVIEW, APPROVAL_MISSING/EXPIRED/REVOKED, stale context, artifact mismatch, unknown writer, budget unknown/unenforceable. Canonical reason names in BUSINESS_RULES_DELTA §16; do not invent alternate enum for same semantic event.

SQLite cannot enforce runtime auth, provider stop, filesystem read/write/network isolation, data-transfer consent, path aliases, canonical hash authenticity or actual owner identity. Grant row is not a capability token by itself. Every adapter call must pass the application/runtime policy layer. OS/provider capability verification and permission enforcement before enabling SemiAuto; if unsupported, Manual remains usable. No GUI scraping, arbitrary shell, unattended production deploy, push/merge, destructive source cleanup or raw key storage. Worktree only isolates code changes, not secrets. Agent report and AI proposal untrusted and cannot become executable command.

## 11. Traceability — functional requirement and business rules

Design mapping groups use canonical ID ranges from PRODUCT_REQUIREMENTS_DELTA and BUSINESS_RULES_DELTA. Persistence columns/links support the rules; the actual decision engines remain application/domain. Coverage is not implementation or test pass.

| FR range | AW-BR coverage (suffix) | Persistence anchors / application responsibility |
|---|---|---|
| AW-FR-001–AW-FR-005 | 016–018,059–061 | aw_profile/revision, capability, assignment, audit; view projections |
| AW-FR-006–AW-FR-012 | 008–015,041–045 | policy_revision, runtime_control, task_fence, manual_observation, lease; runtime checks |
| AW-FR-013–AW-FR-017 | 016–022,044 | chain/stage/dependency/assignment, core task/dependency/readiness, takeover |
| AW-FR-018–AW-FR-024 | 023–027,038,052 | packet/source/template/revision/artifact/entry/checkpoint links, renderer/export |
| AW-FR-025–AW-FR-030 | 028–031,054–057 | grant/member/intent/runtime fence, core owner acceptance and evidence |
| AW-FR-031–AW-FR-038 | 034–040,055–061 | intent/run/session/event/control/recovery, capability and protected blobs |
| AW-FR-039–AW-FR-044 | 032–037,041–042,048 | queue/intent/grant members, claim/slot/lease, budget reservations |
| AW-FR-045–AW-FR-051 | 050–054,059 | core report + link/result/invalidation/handoff/evidence/acceptance/checkpoint |
| AW-FR-052–AW-FR-056 | 019–022,054,058–059 | core AI/request/proposal + PM link; read projections and owner commands |
| AW-FR-057–AW-FR-064 | 041–049,055–061 | usage, budget, workspace, device authority, recovery, diagnostics, migration |

| AW-BR range | Data anchors and guard boundary |
|---|---|
| AW-BR-001–AW-BR-008 | Task identity + core acceptance/work_session; assignment/intent/run/queue independent; audit, local fence; no Auto enum |
| AW-BR-009–AW-BR-015 | policy_revision, task_fence, runtime_control and grant invalidation; effective resolution in app |
| AW-BR-016–AW-BR-018 | profile_revision, capability, chain/stage/dependency/assignment, manual observation |
| AW-BR-019–AW-BR-022 | core priority/readiness/WIP/dependency, assignment intent snapshot and task fence; owner core start/rework |
| AW-BR-023–AW-BR-027 | context_packet/source, prompt_revision, artifact/entry, grant_member exact/recipe |
| AW-BR-028–AW-BR-031 | grant/member, queue, intent, task generation, runtime control, run control and audit |
| AW-BR-032–AW-BR-035 | queue ordered hash, intent state, claim generation/member; app scheduler |
| AW-BR-036–AW-BR-040 | run/intent marker, session, run event/control, recovery, slot release |
| AW-BR-041–AW-BR-045 | workspace binding/lease, run held slot, manual observation, runtime control and recovery |
| AW-BR-046–AW-BR-049 | core human segments separate, usage event, budget limit/reservation, runtime stop |
| AW-BR-050–AW-BR-054 | report link, stage result, invalidation, handoff, evidence/acceptance/checkpoint links |
| AW-BR-055–AW-BR-057 | runtime latch/epoch, task fence, run control, recovery case and pause reason |
| AW-BR-058–AW-BR-061 | core proposal/AI request/audit/receipt, PM link, local diagnostics, retention and migration gate |

### 11.1 Workflow anchors

| Workflow | Main data path |
|---|---|
| AW-WF-01 | Schema marker, runtime control, policy default, migration/recovery |
| AW-WF-02 | Profile/revision, capability, protected credential reference |
| AW-WF-03 | Policy revision → task fence → grant invalidation |
| AW-WF-04 | Core priority/read models, assignment draft, PM proposal |
| AW-WF-05 | Chain/stage/dependency, assignment generations |
| AW-WF-06 | Prompt revision, context packet/source, artifact refs |
| AW-WF-07 | Manual observation, optional manual lease, report link, checkpoint |
| AW-WF-08 | Grant/member/intent/run/lease/budget |
| AW-WF-09 | Stage result/handoff → new context draft |
| AW-WF-10 | Queue ordered intents/members → claims → owner acceptance gate |
| AW-WF-11 | Session identity, run attempts, checkpoint/context |
| AW-WF-12 | Run event/control, safe diagnostics |
| AW-WF-13 | Core report and extension validation, artifact |
| AW-WF-14 | Stage result/invalidation/handoff/rework generation |
| AW-WF-15 | Existing acceptance + result links, task state and snapshot |
| AW-WF-16 | Task fence, run control, writer release, manual observation/checkpoint |
| AW-WF-17 | Separate workspaces and leases, core human session, agent run |
| AW-WF-18 | Queue pause, grant revoke, runtime latch, stop control |
| AW-WF-19 | Launch marker/run unknown/lease/recovery, observation only |
| AW-WF-20 | Budget/usage reservations, event provenance, stop conditions |
| AW-WF-21 | AI request/proposal + PM link, deterministic core validation |
| AW-WF-22 | Core checkpoint/review, assignment/handoff/run read projections |
| AW-WF-23 | Local authority fence, backup/restore, typed core sync |
| AW-WF-24 | Capability/permission/control/recovery, manual fallback |

27 AW-AT, 12 AW-NFR, 70 AW-BRT, 18 AWS-V reference scenarios remain unchanged and will be mapped in TEST_PLAN. ERD-specific constraint tests below are additive; not substitutes for application test vectors. Source matrices in prior documents remain canonical; no new requirement ID assigned here.

## 12. Executed reference schema validation

Companion files: `ERD_EXTENSION_SQLITE.sql`, `validate_erd_extension.py`, `ERD_EXTENSION_VALIDATION.json`. Apply only to in-memory test copy by validator; script defaults to `../ERD_REFERENCE_SQLITE.sql`, or pass explicit base path. No package dependency beyond Python sqlite3; actual SQLite build must support STRICT+JSON.

```bash
python validate_erd_extension.py --base ../ERD_REFERENCE_SQLITE.sql --report ERD_EXTENSION_VALIDATION.json
```

The fixture uses readable dummy IDs/hashes and simulated rows, not actual owner/provider authority. It does not call adapter, external account, repository, filesystem sandbox or cloud. SQL insert tests do not claim real permission enforcement. Results from this run:

**SQLite 3.46.1 · 45/45 checks PASS · 41 new tables, 26 explicit indexes, 3 triggers.**

| ID | Reference check | Result |
|---|---|---|
| AW-DDL-01 | Core reference has 70 tables | PASS |
| AW-DDL-02 | Additive migration creates extension | PASS |
| AW-DDL-03 | Core table SQL and all existing rows unchanged | PASS |
| AW-DDL-04 | Database integrity and FK check | PASS |
| AW-DDL-05 | No executable authority seeded by migration | PASS |
| AW-DDL-06 | Migration rerun rejected without core change | PASS |
| AW-DDL-07 | Failed reference migration rollback removes extension DDL | PASS |
| AW-DDL-08 | Runtime defaults disabled and recovery latched | PASS |
| AW-DDL-09 | Auto mode rejected by CHECK | PASS |
| AW-DDL-10 | Global Inherit rejected | PASS |
| AW-DDL-11 | Task override cannot bind cross-project task | PASS |
| AW-DDL-12 | Second local designated device rejected | PASS |
| AW-DDL-13 | Stage self dependency rejected | PASS |
| AW-DDL-14 | Manual observation requires no managed run | PASS |
| AW-DDL-15 | Cross-task assignment to chain rejected | PASS |
| AW-DDL-16 | Assignment generation duplicate rejected | PASS |
| AW-DDL-17 | Context revision duplicate rejected | PASS |
| AW-DDL-18 | Mandatory source requires revision/hash | PASS |
| AW-DDL-19 | Resume requires session identity | PASS |
| AW-DDL-20 | Claim requires generation and timestamp | PASS |
| AW-DDL-21 | Duplicate queue ordinal rejected | PASS |
| AW-DDL-22 | Active grant requires approval timestamp | PASS |
| AW-DDL-23 | Grant expiry exclusive of approved timestamp | PASS |
| AW-DDL-24 | SingleIntent cannot allow multiple dispatches | PASS |
| AW-DDL-25 | Exact approval cannot mix recipe and packet | PASS |
| AW-DDL-26 | Duplicate attempt and dispatch replay rejected | PASS |
| AW-DDL-27 | Unresolved prior attempt blocks second attempt | PASS |
| AW-DDL-28 | Run member cannot belong to different intent | PASS |
| AW-DDL-29 | Second writer same canonical root blocked | PASS |
| AW-DDL-30 | Unknown writer remains reserved | PASS |
| AW-DDL-31 | Unknown run cannot release slot | PASS |
| AW-DDL-32 | Unknown run cannot release managed lease | PASS |
| AW-DDL-33 | Terminal success needs verified outcome | PASS |
| AW-DDL-34 | Negative budget reservation rejected | PASS |
| AW-DDL-35 | Settled reservation requires proof and zero hold | PASS |
| AW-DDL-36 | Unknown usage cannot become numeric zero | PASS |
| AW-DDL-37 | Usage event replay rejected | PASS |
| AW-DDL-38 | Run event identity duplicate rejected | PASS |
| AW-DDL-39 | Terminal outcome cannot regress | PASS |
| AW-DDL-40 | Writer reusable after recorded verified release | PASS |
| AW-DDL-41 | Effectful attempt cannot rerun after release | PASS |
| AW-DDL-42 | New attempt can be represented after verified no effect and release (not permission) | PASS |
| AW-DDL-43 | Legacy report still usable without managed run | PASS |
| AW-DDL-44 | Run success does not change core task/acceptance or human session | PASS |
| AW-DDL-45 | Final foreign key and integrity checks | PASS |

### 12.1 Not executed / residual tests required

- Application state transitions and effective policy resolution (including invalid persisted Auto), command idempotency and exact/recipe grant signature/bytes, member bindings and revision drift, stale evidence, role gates and owner-only acceptance, full budget arithmetic with concurrent claims and unknown usage. SQL only validates local row constraints, not these application behaviors.
- Actual Windows provider auth/start/new/resume, capability TTL, cancel process tree/PID reuse, launch crash boundaries, filesystem/OS/provider isolation, reparse/alias/worktree overlap, concurrent external writer, network enforcement, permission escalation and hard token/cost budget. No provider spikes executed here.
- EF Core migration on actual v1.0 released schema, populated DB backup/restore/rollback, migration crash/disk full, old-client write refusal, protected external epoch store and restored older authority, multi-device sync/conflict, full regression 169 v1.0 source cases, 27 AW-AT/70 AW-BRT etc. None executed.
- FK completeness: DB deliberately leaves several cross-scope invariants to command validation (device/workspace, repo/project, role/profile, exact packet/grant binding, approval membership and provenance). Need negative tests with cross-scope rows that pass bare FK but must fail command. DB triggers only defense-in-depth, not a substitute for application state machine. Need concurrency testing beyond single SQLite connection; 45 checks are not race proofs.

## 13. Architecture implications, risks and owner decisions

| Decision | Proposal | Needs follow-up |
|---|---|---|
| AW-ERD-D01 | 41 additive `aw_` tables, no changes to 70 core DDL | Review normalization and index performance against actual EF schema |
| AW-ERD-D02 | All Agent Workspace extension data local by default, only M metadata candidate | INTEGRATION/UPGRADE define any future sync whitelist, old client/RLS compatibility |
| AW-ERD-D03 | Device epoch + per-task generation, no restore auto-authority | Protected external fence design and startup ordering, cross-device recovery tests |
| AW-ERD-D04 | Run = attempt, slot release separate, unknown holds retained | Adapter stop/identity proof and fault injection |
| AW-ERD-D05 | CostMicros for conservative budget, exact decimal telemetry | Provider pricing/precision, checked arithmetic and hard-cap enforcement test |
| AW-ERD-D06 | Protected refs for raw bytes/logs, bounded retention | Storage lifecycle, encryption/ACL, backup blob manifest and secure redaction |
| AW-ERD-D07 | Strict SQLite + partial unique indexes, 3 defensive triggers | Verify target SQLite/EF support; app guards remain required |
| AW-ERD-D08 | No automatic new run for V1 report, explicit stage result/evidence link | V2 wire schema and mapping later; no production contract finalized |
| AW-ERD-D09 | Readiness/Progress/Forecast/Acceptance stay core | Regression compare weighted acceptance, human sessions and core scope |

Open: exact SQL migration version numbers, application class mappings, adapter capabilities, credential store handle lifetime, OS sandbox enforcement, provider session identity formats, hash canonicalization version, recipe typed shape, retention policy, optional redacted sync. Numerical defaults per BR proposal (one managed run pilot, max queue 20, automatic rework/retry 0, finite owner caps/expiry); not changed here. No new estimate or release commitment. All require compatibility review and owner freeze before implementation. Architecture should not overfit reference tables to provider-specific behavior; only keep invariants and versioned boundaries.

## 14. Downstream implementation handoff

`ARCHITECTURE_EXTENSION.md` next must define module/ports, commands and query projections, single writer/runtime coordinator/fence, transaction boundaries AW-TX-01..15, recovery/stop process, blob lifecycle, capability enforcement and cloud split. `UI_UX_EXTENSION` maps Agent Workspace views to these states, no misleading Done/Stopped. `INTEGRATION_EXTENSION` defines verified provider adapters, typed packet/report/recipe/usage/event contracts and feasibility spikes. `UPGRADE_PLAN` maps migration gates, external fence and rollback. ROADMAP/TASKS/TEST_PLAN map all requirements and SQL checks plus application negative tests. V1.0 baseline remains unchanged; any compatibility patch separate CR and owner review.

### Definition of done — design only

- [x] Core-to-extension mapping, FK/PK/constraints/indexes, data dictionary, ERD diagrams and transaction boundaries.
- [x] Reference SQLite creates extension, populated core preserved, repeat/failure checks, duplicate writer/run and terminal guards tested.
- [x] Local authority vs candidate metadata separation and migration/rollback guidance.
- [ ] Owner approval of defaults, physical model and remaining compatibility changes.
- [ ] Real EF/Windows/provider/OS/security/cloud/application tests and D2 freeze.

## Appendix A — Source integrity and reference hashes

Core ZIP integrity PASS; 10/10 v1.0 documents byte-identical; original SQL byte-identical. Hashes below identify exact reviewed source and generated references, not digital signatures.

| File | SHA-256 |
|---|---|
| `ERD_DETAIL.md` | `b4c40ccaf6acfb392b717fe3a48a03f0bc317e17afd38a5246b8db84d6e987a2` |
| `ERD_REFERENCE_SQLITE.sql` | `ec0eeab2fd6bc5f4973693d50c57cf89c22da75d328877a75fcd475f13797126` |
| `SYSTEM_ARCHITECTURE.md` | `0da2b1372776a69d9c1d5381aa94001b7a66b1b51209326883d62067cfa94a5a` |
| `INTEGRATION_SPEC.md` | `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387` |
| `PRODUCT_VISION.md` | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |
| `VERSION_STRATEGY.md` | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |
| `ARCHITECTURE_EVOLUTION.md` | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |
| `PRODUCT_REQUIREMENTS_DELTA.md` | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| `AGENT_WORKSPACE_SPEC.md` | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |
| `USER_WORKFLOW_DELTA.md` | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |
| `BUSINESS_RULES_DELTA.md` | `a85a44b4e8b86d079da426b54755f771bccc196462cdd62181ea002c0ff0a82a` |
| `ERD_EXTENSION_SQLITE.sql` | `49ca988d0b7073822fa28280943b6245545193f9175a7be1b0c9ef2cfcc01773` |
| `validate_erd_extension.py` | `9585a0a6afffe79ac466f0a9a84116c6ef9e127a8320da5bd509152b1b351714` |
| `ERD_EXTENSION_VALIDATION.json` | `ebef121d5e96fc2218c6469dc9868b69d93543931f2e64ae1d9c03addc7ebd18` |
