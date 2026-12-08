# PROJECT OS — Integration Specification

**Version:** 1.0 — Draft for owner review  
**Status:** Design only; reference JSON schemas validated, runtime adapters not implemented  
**Date:** 2026-12-07  
**Dependencies:** PRODUCT_REQUIREMENTS.md v1.0, USER_WORKFLOW.md v1.0, BUSINESS_RULES.md v1.0, ERD_DETAIL.md v1.0, SYSTEM_ARCHITECTURE.md v1.0, UI_UX_DESIGN.md v1.0.  
**Companion:** `projectos_integration_v1/` (schemas, fixtures, agent templates, validation report). Move into `src/ProjectOS.Contracts/JsonSchemas`, `tests/fixtures/integration` and `docs/templates` when implementing. Example IDs, dates, URLs and test evidence are synthetic.

## 1. Goals and scope

Project OS collects actual technical signals and maintains a consistent portfolio without asking the owner to update Git, documents, AI chat and application separately. The system must work offline; external systems supply observations or proposals, never bypass the business rule pipeline.

| Integration | Release | Trace | Contract |
|---|---|---|---|
| Backup/export/import | M0/M1 | FR-090, WF-21 | SQLite consistent backup / portable export |
| Evidence references | M2 | FR-034/035, 065, WF-10/11 | Safe evidence DTO |
| Git local / watcher | M4 | FR-060/061/065, WF-13, RULE-130–139 | GitObservation |
| Markdown / manifest | M4 | FR-062, WF-02/13 | Manifest V1 / staged importer |
| Agent report / context | M4 | FR-063/065, WF-14 | AgentReport V1 / TaskContext V1 |
| Remote GitHub/GitLab | M4 | FR-064, WF-13 | Remote issue/milestone observations |
| AI assistant | M5 | FR-082–085, WF-20, RULE-140–145 | AIProposal V1 |
| Cloud sync | M6 | FR-091–094, WF-22, RULE-150–159 | Sync V1 envelope / typed commands |

Out of scope: autonomous multi-agent orchestration, AI-managed priorities, automatic Git push/checkout/reset, RAG/vector DB, mobile, web UI, team collaboration, keylogging, advanced Gantt. No required remote service in M0–M4. No live repository/account is modified by this document.

## 2. Integration architecture and trust boundary

```mermaid
flowchart LR
    Git[Git local and remote] --> Adapters[Read-only adapters]
    Files[Manifest and Markdown] --> Adapters
    Agent[Codex or Claude report] --> Adapters
    Adapters --> V[Schema and semantic validation]
    V --> Inbox[Proposal Inbox]
    Inbox --> Owner[Owner review]
    Owner --> App[Application commands]
    App --> DB[(SQLite)]
    DB --> Engine[Deterministic engines]
    App --> WB[Approved writeback intent]
    WB --> Files
    DB --> Outbox[Persistent sync outbox]
    Outbox <--> Cloud[Validated sync API M6]
    DB --> AI[Explicit redacted context M5]
    AI --> V
```

- Domain remains free of transport, credentials, HTTP and file I/O. External input -> Contracts -> Infrastructure adapter -> Application -> Domain command -> Persistence. UI queries read committed projections only.
- No external actor writes SQLite directly. All approved changes use single writer, short transaction, audit, command receipt, revision guards and outbox where enabled. Network/file I/O outside transaction; durable intent bridges the boundary.
- Report/document content is untrusted, including instructions addressed to the model or app. Source label is self-declared, not authentication. No code execution, raw SQL, dynamic type loading, terminal commands or automatic acceptance from any input.
- An observation is a sourced fact (e.g. HEAD); candidate is a proposal; confirmed data is accepted via command. Derived score/progress is recomputed, not imported as truth.

## 3. Source of truth and field ownership

| Data | Authority | Integration behavior |
|---|---|---|
| Project technical name/goal, milestone, task definition, scope schedule, dependency, criteria | One active technical source binding per entity (repo manifest, explicitly mapped remote master, or SQLite standalone) | External changes staged and validated; owner approval creates current-plan revision; original baseline immutable |
| Task execution state, acceptance, evidence verification | Project OS approved domain commands | Repo/remote status is a proposal; if source publishes status projection, approved writeback is required for fields designated repo-master; never infer Done from source |
| Project lifecycle, value, priorities, calendar, allocation, daily plan, review | SQLite committed owner state | Sync allowed under typed command; no default repo writeback |
| Checkpoint history, blocker management, session segments | Project OS | Agent proposes content; confirmation creates version; repo report is provenance not history authority |
| Git facts | Git adapter | Read-only and timestamped; no earned progress or hours inferred |
| Baseline / rule versions / acceptance history | Immutable approved history in Project OS | Sync approved records; no import overwrite |
| Local repo path / executable path / hotkey | Device | Never cloud sync |
| Credentials and token | Windows protected store | Never export, repo, logs, AI or sync |
| Derived progress, priority, forecast | Engines with rule/input revision | Cache only; recompute on validated data |

Source binding stores `(project_id, entity_kind, entity_key, repository_id, adapter, external_key, source_revision, content_hash, master, retired_at)` as ERD. Unique active master; many evidence/link sources allowed. Switch master only by explicit preview, mapping, approval and audit. Remote master v1 is externally edited/read-only in app (owner edits remote manually and refreshes); UI must not claim it can write remote. To edit in app, owner explicitly changes master or links an approved writable manifest. If source missing, keep last confirmed data stale; missing rows never mean delete. Reconcile source even after cloud projection arrives.

### 3.1 Identity, version and timestamps

All canonical IDs UUID v4 lowercase (fixtures illustrative); task code T010 is display/mapping only, unique within project, never globally unique. Bind repo identity separately from path. External numeric identifiers normalized as strings scoped by provider host/repo/kind. Do not reassign ID when renaming or moving file. Duplicate title is not a match. Time UTC ISO 8601 ending Z, date-only `YYYY-MM-DD` interpreted using plan timezone/BR due-exclusive policy; never use wall-clock last-write-wins. Duration integer minutes; null Unknown (zero legitimate only when allowed). Distinguish `manifest_revision` (monotonic within manifest), `base_revision` (local task revision in context), `base_manifest_sha256` (actual source bytes), local revision, server revision, schema_version, rule version. Never compare unrelated revision numbers.

### 3.2 Compatibility and limits

Use JSON UTF-8, strict parser: no duplicate keys, comments, trailing commas, NaN/infinity, unpaired surrogate, unsafe integer, arbitrary types. Reject unknown schema versions (read-only export possible). V1 closed envelope properties; additive change requires negotiated supported schema version when breaking strict validation. JSON Schema Draft 2020-12, format checking enabled, semantic validation mandatory. `projectos.example` schema IDs are identifiers, not network requests. Resolve schemas locally, no external ref download. Max nesting 32; report/context/AI output 1 MiB, manifest 32 MiB (allow 10k tasks subject to cap), sync request/response 4 MiB, Markdown per file 4 MiB; configurable lower limits, reject before full read, no unbounded archive expansion. Limits are proposed initial engineering defaults, benchmark later. Bounded array/string caps in schemas; process aggregate references in memory efficiently.

For payload identity use SHA-256 of RFC 8785 JCS UTF-8 canonical JSON after strict parsing, excluding self `payload_hash` for sync change; manifest source hash is SHA-256 raw file bytes (BOM/line ending changes matter). Use tested JCS library, do not assume ordinary serializer is canonical; fixture hash uses ASCII integer values only. Hash is integrity/dedup, not signature or authorization. Redaction must not silently change approved postimage; unsafe input rejected or create separate sanitized proposal with distinct hash and provenance. Never include raw sensitive payload in logs.

## 4. Repository registration, discovery and relink

**Ports:** IGitReader, IRepositoryWatcher, IPathPolicy, IRemoteIssueReader. Owner selects local root; canonicalize actual Windows path, verify directory exists and Git trusted executable; `git -C root rev-parse --show-toplevel`, `--git-dir`, `--git-common-dir`, `--is-bare-repository` as supported. Bare repo read-only limited, no working tree manifest. Resolve worktree gitdir separately; linked submodules are distinct optional repositories, no recursion by default. Confirm repo ID/remote fingerprint via normalized remote host/path (strip username/password/token/query; no secrets). If same repo on second machine, relink by owner confirmation; no matching on name only. Multiple repositories per project; distinct bindings, one technical owner per entity. Never auto-link whole disk.

On repo moved/deleted: mark binding Missing, retain project/checkpoint/evidence and last observation time; allow Relink, compare identity and source hashes, owner confirm. Permission failure separately distinguish AccessDenied; Git missing or unsupported version yields GitUnavailable. Manual standalone project still works.

Path policy: allow only explicit linked roots and named approved docs/output paths. Resolve normalized absolute target and all parent reparse points; reject traversal `..`, absolute paths in input, UNC/ADS/device paths unless explicitly supported (default deny), symlink/junction escapes, unexpected hardlinks for writeback, path casing ambiguity. Verify actual file handle and identity, recheck before replacement; avoid trust based only on string prefix. Git metadata indirection outside root requires explicit read-only authorization for gitdir; never allow arbitrary external source read. No network shares by default; detect unsupported filesystem and disable writeback.

## 5. Git Local Adapter

| Read operation | Example argv after `git -C <root>` | Result |
|---|---|---|
| Worktree root | `rev-parse --show-toplevel` | Canonical root |
| HEAD | `rev-parse --verify HEAD` | Object ID or unborn |
| Status | `--no-optional-locks status --porcelain=v2 -z --branch --untracked-files=normal --ignore-submodules=all` | Branch, index/worktree changes, untracked refs |
| Commit metadata | `log -n 100 --format=... HEAD --` | Controlled fields, bounded history |
| Commit evidence | `cat-file -t <validated-object-id>` | Type verification only |

Use fixed argument arrays, no shell, trusted Git path, `GIT_TERMINAL_PROMPT=0`, optional locks disabled, sanitized environment (no arbitrary GIT_DIR/GIT_WORK_TREE/GIT_CONFIG overrides or credential env), no external diff, hooks, arbitrary filters or commands from report. Threat model includes malicious repo config: review local filter/fsmonitor settings and disable unsafe execution paths (e.g. `-c core.fsmonitor=false`), test with malicious fixtures; do not scan untrusted repo automatically until safety proven. No auto fetch, pull, push, reset, checkout, clean, submodule update. A status read can be expensive; timeout suggested 10s, bounded output 4 MiB, cancel/kill process tree, no secrets in argv. No raw diff/source files by default. Git porcelain `-z` parse bytes with NUL delimiters; support rename extra path field, staged/unstaged codes, untracked, ignored, unmerged, detached HEAD, unborn, SHA-1/SHA-256 object ID lengths; never parse human localized output. Invalid UTF-8 path handled as opaque safe reference or unsupported warning, no wrong path mutation.

Observation fields: repo/device ID, observed_at, HEAD nullable, branch nullable, dirty nullable, changed_refs (kind, safe relative path, old path when rename), status, source hash. `git_activity` dedup `(repository_id, activity_kind, external_key)`; commit object ID as external key, record occurred_at vs observed_at separately; bounded history with continuation and coverage. Scan HEAD+status before/after if needed; snapshot inconsistency -> stale/retry rather than claim atomic view. Commit mention T010 only suggestion to map evidence; user confirm ambiguous codes, branch mapping does not imply acceptance or work time. Remote URL sanitized; no commit body by default, optional short redacted summary. UI last_success_at separate last_attempt, last known data not overwritten with null/0 upon failure.

## 6. Watcher and periodic reconciliation

Watcher hints only, not source of truth. Watch `.projectos/project.json`, reports, approved Markdown paths and Git metadata; ignore `.git` object bulk, dependency/build dirs, context temp files, and generated backup folders. Startup/wake/manual and default every 10min reconcile; overflow triggers bounded full refresh. Per repo single-flight scan, debounce 750ms, coalesce dirty flag; if event arrives during scan, schedule one follow-up. Backoff 3 attempts for transient file instability, then retain pending/error until next scan. Rate limit parallel repo scans (default 2); do not block writer/UI. Use cancellation on unlink/exit and discard stale result if binding changed. FileSystemWatcher events may reorder/duplicate/lose; compare actual hash and stable file identity, not events count. Agent publish temp outside watched final extension, flush, rename same volume to unique final filename; reader opens bounded bytes once, validates after stable size/hash and repeats if file changed. Handle watcher overflow, network disconnect, locked file, antivirus, malformed JSON separately. Refresh when app active, not while computer off. Emit reason codes and timestamps, not raw files.

## 7. Markdown onboarding/import

Import owner-selected PLAN.md, TASKS.md, ARCHITECTURE.md, README or structured plan. M4 importer uses Markdig AST with explicit mapping profile (headings, Markdown tables, task lists). Do not parse arbitrary Markdown as authoritative task structure. Extract candidate hierarchy, explicit IDs, dates, descriptions, estimates only when unambiguous; table header mapping preview. Architecture docs reference only by default, not fabricate tasks. Unknown deadline/estimate -> null; ambiguous dates or conflicting IDs -> row issues; checked checkbox is suggested status, not accepted. HTML treated as text; no script, image fetch or external link following. Preserve source provenance (relative path, raw hash, line range), owner selects source master. Stable identity map via source_binding external_key; if original doc lacks IDs, propose UUID once on approved import and persist mapping; rename match requires owner if uncertain. Duplicate code or missing references block affected rows. No deletion when row omitted.

Import stages: select -> parse -> normalize -> validate -> diff (create/update/unchanged/conflict/unmapped) -> owner chooses subset -> dependency closure validation -> approved command -> receipt. One coherent group transactional; don't apply half a plan silently. Re-import unchanged hash no-op; same task ID new definition creates proposal, accepted scope remains intact. Export manifest option only after owner preview; legacy split sources cannot be simultaneously authoritative with canonical manifest.

## 8. Manifest V1 — canonical technical document

**New design refinement:** `.projectos/project.json` is a single canonical envelope containing project, goals, milestones, phases, tasks, dependencies. This replaces the earlier illustrative multi-file master (`project.json`, `milestones.json`, `tasks.json`) to simplify atomic publication and avoid mixed revisions. Split files remain import-only compatibility input; after owner converts, move/mark them non-authoritative. This is a proposal for owner review, not an already approved architectural change. If split canonical is required later, use immutable generation folders and atomic pointer, never independent overwrites.

```text
repo/
  .projectos/
    project.json            # canonical technical definitions, owner-approved
    reports/<report-id>.json # append-only proposals, no secret
    context/<context-id>.json # app-generated task packet, local by default
    checkpoints/            # legacy checkpoint import only, not master
  docs/PLAN.md               # import/reference or generated view, not second master
  AGENTS.md
  CLAUDE.md
```

`project-manifest.schema.json` required fields: schema_version, manifest_id, manifest_revision, previous_sha256, project{id,code,name,description}, timezone, goals, milestones, phases, tasks, dependencies. Milestone holds date-only schedule, deliverable, required, weight mode/rollup, criteria. Task holds parent/milestone/phase refs, estimate, weight, planned completion date, input/output/goal/scope/next action, criteria, dependency reviewed flag. Criteria IDs stable, revisions immutable after approval. Dependencies typed prerequisite/dependent with project_id,node_id, cross-project allowed within same workspace. No task status/acceptance in canonical V1 technical envelope: execution state remains app-owned; source states read only proposals (clarification of ownership per earlier docs). No owner priorities, baseline approval, session, credential or AI key. Manifest revision grows on publish; initial revision 0 previous_sha256 null; subsequent previous_sha256 links last confirmed raw bytes. Detect Git branch change/revert/divergence -> explicit reconcile even if revision decreases; do not assume a linear Git history. First import binds manifest_id/project_id; mismatched project ID quarantined or explicit mapping/new project, never silent replacement.

Semantic checks beyond schema: globally unique node/criterion IDs; same-project hierarchy, no self/cyclic parent/dependency graph, workspace-owned cross refs, milestone/phase membership, date ordering, valid timezone, container has no leaf weight, positive required leaf weight if approval policy needs it, null unknown allowed in draft, unit consistent, valid goal ref, criterion version monotonic and non-reused identity; validate deliverable mapping/scope revisions under RULE-031–059. Import creates draft technical current scope; owner approves and sets baseline explicitly via plan workflow. Missing elements never implicitly cancel; generate explicit removal proposal, retain historical baseline and acceptance mapping. Definitions that affect accepted task trigger re-review/invalidation per Business Rules. Technical projection re-read after writeback; raw manifest bytes and logical values differ intentionally (hash vs parsed state).

## 9. Agent contract — Codex / Claude / manual

Agent integration uses portable files and explicit owner instructions; no dependence on private chat logs, agent extension internals, API subscription, shell auto-launch, MCP or multi-agent orchestrator. Any agent able to read context/write JSON can participate. The app does not start or control Codex/Claude. Owner opens IDE/agent and gives approved context. `AGENTS.md` and `CLAUDE.md` templates in companion can be merged, not overwrite existing project rules; instruct agent not to edit master unless separate owner-approved writeback procedure. If tool does not honor instruction, manual report import still works.

### 9.1 Task context packet (outbound)

`task-context.schema.json`: schema_version, context_id, project_id, repository_id, task_id, task_code, base_revision, base_manifest_sha256, generated_at, task_title, goal, scope, input/output, next_action, criteria, dependencies with satisfaction, confirmed_checkpoint, source_refs. App chooses target and builds snapshot from canonical state; no secrets/absolute paths/raw code; preview then export. Base revision captured from task, manifest hash nullable for standalone or unbound; stale context explicitly visible, no automatic overwrite. Context file device-local by default, `.gitignore` it; clipboard/export explicit. Context is informative, not authorization for commands. Agent reads repository docs as normal under owner's tool permissions; Project OS report cannot authorize more access. Can copy context summary without file.

### 9.2 Report format and publishing

`agent-report.schema.json`: schema_version=1, report_id UUID, project_id/repository_id, task_id (nullable only non-task report), task_code optional value (key required nullable), created_at UTC, source Codex/Claude/Manual/Other, base_revision, base_manifest_sha256, status_proposal NoChange/InProgress/Blocked/InReview/Done, completed/remaining/blockers/decisions, next_action, evidence_refs, estimate_remaining (minutes/null). Required keys with nullable unknown, never fill invented values. `task_id` UUID from context; T010 in task_code only. Missing task/base context -> review/mapping only; no automatic mutation. `Done` agent proposal maps to candidate InReview; actual Done only owner AcceptTask with AC. `NoChange` can still update proposed checkpoint. `Blocked` requires reason; status proposals checked against current state and WIP. NoChange/summary without task cannot claim task execution. Remaining 0 not evidence of done. Evidence list typed kind, repo ID, safe_ref, optional hash, short summary. Reject executable action payload, path outside root, raw secret. Report timestamp is claimed time, received_at measured locally; don't infer work hours. Future timestamp/skew flags review.

Example fixture `examples/agent-report.json` uses synthetic T010. Agent writes temp file `<id>.tmp`, flushes then same-volume rename `<id>.json` (unique, no overwrite). Retry identical report same ID and exact logical payload; if new content use new ID. No task manifest editing or repo commit/push as part of reporting. Agent may state tests not run, failed or unverified; never fabricate pass. Owner may approve report and later separately approve source code changes using normal Git workflow.

```mermaid
sequenceDiagram
  participant O as Owner
  participant P as Project OS
  participant A as Agent
  participant R as Repo
  O->>P: Select task / export context
  P-->>A: TaskContext with base revision
  A->>R: Work in owner-authorized environment
  A->>R: Publish report file
  R-->>P: Watcher hint / reconcile
  P->>P: Strict validation and dedup
  P-->>O: Pending review and diff
  O->>P: Approve selected proposal
  P->>P: Revalidate then commit or prepare writeback
  P-->>O: Receipt / updated checkpoint and progress
```

### 9.3 Ingestion state machine

Received -> Invalid / PendingReview / Conflict; PendingReview -> Applied / Rejected / Conflict. `Applied` means selected allowed changes committed (and writeback reconciled if applicable), not task accepted. Status `Stale` exists on change_proposal, not agent_report: report stays PendingReview/Conflict with reason. Identity `(project_id, external_report_id)` + canonical hash. Same ID+hash -> no duplicate candidate, no new evidence/earned weight, audit no-op; same ID different hash -> store both safe variants, flag Conflict; don't overwrite earlier accepted facts. Unknown source/project/task mismatch -> quarantine or mapping review; no auto create. Missing base -> manual mapping + fresh preview; stale base -> compare new context, approve updated proposal, never blindly apply. Validate project binding and source hash. Store raw hash/error metadata when input unsafe, no raw secrets; quarantine is restricted local storage, default TTL 30d (proposed), manual delete/export redacted. Invalid report has no side effects on domain. Approval pins proposal hash+revision+selected field set; if task changes while reviewing, return STALE and refresh. Rejection receipt audited; same rejected report replay does not reopen it. Multiple report history remains append-only; newest report is not necessarily confirmed checkpoint.

### 9.4 Evidence verification

Git Commit validate object exists and type in bound repo, not proof all AC passed; remote PR/MR verify via mapped host/repo; test evidence approved relative file with hash, timestamp, manual run result; document/attestation owner verification. Do not execute test command from report. `evidence.verification_state` Pending/verified/invalidation according to ERD actual enum (map adapter result in Application); missing ref -> pending/unavailable. UI shows source, observed time and why evidence stale. Acceptance verifies specific criterion revisions and validity; task reopen/source change invalidates relevant evidence/acceptance per Domain, not erasing history. No downloaded untrusted HTML rendered as UI.

## 10. Source reconciliation and approved writeback

Use base/local/source three-way diff. Base is last confirmed source hash+mapped definitions; local includes owner-approved proposals not yet published; source actual read. If no base, first import explicit mapping. If local unchanged and source changed, proposal only; if source unchanged and approved technical mutation pending, writeback eligible; if both changed same field or aggregate critical fields, conflict, not auto merge. Independent noncritical metadata merge only whitelist per BR, revalidate. Missing source row not deletion; explicit remove scope revision. Changes unrelated to technical source never writeback.

### 10.1 Durable saga and limitations

1. Owner approves exact diff, expected raw SHA-256, target repo/path and task/plan revision. Persist `change_proposal` Approved and `writeback_intent` Prepared + intended hash; stage deterministic postimage and original backup on device, verify hash/permissions. ERD stores references in safe diff/backup_ref; production migration must define protected staging metadata, no separate untracked authoritative state.
2. Worker acquires per-repo in-process gate and cooperative exclusive lock for Project OS-aware writers; check file identity, trusted root, expected bytes/hash and current revision, and lock capability. Other Git/IDE writers need not respect lock. **No general atomic compare-and-swap exists for ordinary filesystem replacement.** Do not promise protection against uncooperative concurrent writer. Default writeback disabled until owner opts in; require quiescent repo (no active agent writing manifest), use preview/export-only when exclusive safety cannot be established. Never claim conflict-free automatic overwrite.
3. Stage temp same directory/volume, flush, check expected source immediately before replace; use Windows supported atomic replacement and backup of actual replaced file (not stale copy), no fallback copy-over on unsupported FS. Preserve replaced bytes and compare to expected; if mismatch, flag conflict and preserve both variants, no auto rollback overwrite. If source already desired, verify intent and readback (idempotent). Read final bytes and parse, verify exact intended hash. Recheck identity and revision. Keep canonical projection old until successful readback/owner validation.
4. Writer transaction applies approved projection/revision, audit, receipt, outbox and sets Reconciled/Applied; if domain revision changed, don't falsely mark applied: retain file as external observation, conflict/review. Filesystem and DB are not one ACID transaction.
5. Recovery after crash: expected hash -> retry under same constraints; intended hash -> verify/reconcile; other hash -> Conflict; missing target -> stop/recover from verified backup with explicit owner approval. `FileWritten` is durable intermediate state or inferred from exact hash. Never retry overwrite with newly fetched hash without approval. No automatic Git staging/commit/push. Backup retention tied to intent and unresolved conflict.

One canonical manifest file minimizes multi-file failure. Legacy migration/export of multiple files is non-atomic, journal per file and explicit preview; no cross-file all-or-nothing promise. If safe writeback not yet implemented, support export patch/desired file for owner to apply manually, then normal reconciliation. User cannot approve a stale hash. UI shows Prepared/Applying/Conflict/Failed/Reconciled and actionable next step.

## 11. Remote adapters — GitHub and GitLab

Optional, read-only. GitHub REST: repository metadata, issues, milestones, pull request metadata; GitLab REST v4: projects, issues, milestones, merge requests. APIs and token permissions verified at implementation; no write API in V1. Host allowlist (github.com/api.github.com, gitlab.com; self-hosted opt-in exact HTTPS host and certificate verification, block private/network addresses unless explicit approved enterprise host), no arbitrary report URLs as requests. OAuth/token least read permissions, project-scoped where supported; GitLab read_api or narrower supported scope. Never require admin/full repository write. Credential store opaque key, connection test owner initiated, no token in URL/logs. Respect HTTPS redirect policy, no authorization header forwarded across origins. Remote adapter port returns normalized item list, continuation, observed_at, error, freshness.

| Entity | External identity | Normalized fields |
|---|---|---|
| Issue | provider + host + immutable project/repo ID + issue number/IID | title, sanitized description, open/closed, labels, due date if present, updated_at, milestone key |
| Milestone | same scope + milestone stable ID | title, description, start/due dates if present, open/closed |
| PR/MR | same scope + PR/MR number | title, state, merged flag, head/base ref, URL safe ref |

GitHub list issues may include PRs: identify via pull_request field, do not duplicate issue/task. GitLab IID scoped to project; use project ID and URL-encode path/params. Use provider-specific pagination (GitHub Link rel=next; GitLab Link or X-Next-Page as applicable; keyset where supported); don't guess page numbers or trust unvalidated URL. Default page size 50, bounded pages/time; partial scan coverage, never infer missing as deletion. ETag/If-None-Match if supported; cache only last successful complete page + cursor, 304 retains data. Updated-since incremental where supported, periodic full reconciliation. Rate limits inspect Retry-After and provider headers, backoff 2s exponential+jitter max 5m local default, honor longer server delay. 401/403 distinguish invalid auth/permissions/rate limits, pause until reauth or allowed time. 404 could be inaccessible, not deletion. 429 throttle; 5xx retry bounded; no automatic credential fallback. No internet required for local Git or canonical app.

Owner maps external item to UUID or creates draft; remote closed/merged is evidence/proposal only. Remote-master definitions editable externally only in V1, as §3. Multiple remote items can link evidence but one master. API adapter integration tests with paginated fake responses, real read-only test repository at M4 with consent. Never send entire local project to provider just for list read.

## 12. AI provider interface (M5)

Ports `IAiProvider`, `IAiContextBuilder`, `IAiOutputValidator`, `IAiBudgetPolicy`. Provider interface logical methods ValidateConfiguration, EstimateRequest (estimated), GenerateProposalAsync(input, cancellation), GetUsage. OpenAI/Anthropic/local optional; exact model identifiers and SDK versions chosen and pinned in M5, not assumed now. Consumer ChatGPT/Claude subscription does not imply API credits. Owner selects provider/model, explicit API credential, budget and consent. No background paid calls, no automatic provider switch.

Input: request_id, type (Clarification, Breakdown, Summary, Recovery, PortfolioAnswer, PriorityExplanation), task/project targets and base revisions, snapshot as-of/rule version, source refs and bounded redacted facts, output schema version, prompt template version/hash, token budget. Preview provider, selected docs and payload summary; no raw source unless separately opted in, never secrets, no private data unrelated to task. Secrets detection is imperfect: allowlist first, review and redact; warn before external transmission. Prompt separates trusted instructions from untrusted document/report strings, no tool execution enabled. Provider result structured JSON constrained where supported; parser rejects unsupported schema/ops even if provider claims success.

`ai-proposal.schema.json`: proposal_id/request_id, project_id, created_at, type, facts with source refs, assumptions, unknowns, suggestions, confidence label (not calibrated probability), estimate_basis, typed changes. Allowed v1 operations: ClarifyTask (goal/scope/input/output/next action/estimate/criteria draft), ProposeBreakdown (children draft), DraftRecoveryScenario (text assumptions only). Summary/portfolio explanation may have no mutation. AI recovery proposals feed deterministic What-if engine; no AI-generated forecast treated as authoritative. No generic JSON patch, no status/approval/deadline mutation, no SQL/terminal/tools. Owner chooses specific proposal, app revalidates IDs/revisions, AC, dependency and capacity. Create stable IDs in app for new children upon approved command; draft scope revision required before membership changes. If type incompatible with changes or source references not provided in request -> reject/mark invalid. AI cannot accept task, decide rule, mutate deadline or approve schedule; owner can later choose recovery using normal commands.

Budget: per request max input/output token estimate, optional per-day/month limits; if unset ask explicit consent for paid request. Reserve estimated upper cost before dispatch, track actual usage if provider supplies, unknown billing not zero. Timeout default 60s; cancel best effort, may incur charges. At most one transient retry only when known safe/idempotent or owner accepts possible duplicate billing, within budget; rate limit respect Retry-After; malformed output manual repair/preview, not uncontrolled repair calls. Keep request_id/provider/model/usage/error/status, redacted metadata in `ai_request`; raw prompt/response opt-in and bounded, never cloud by default. No secret in exception or diagnostics. Fallback manual clarification/recovery templates; offline core unchanged.

## 13. Cloud synchronization V1 (M6)

Local SQLite remains authoritative for committed local working state; Supabase canonical synchronized dataset validates accepted owner changes. Not a generic table replication API, and not copying SQLite file to cloud drive. Sync source projections with provenance only; actual repo remains technical master. Data owner = authenticated user, one personal dataset mapping per local workspace. Device registered per account, revocable; no service role/secret key in desktop. Cloud design is protocol reference, not deployed server.

### 13.1 Data classification

| Class | Cloud policy |
|---|---|
| Canonical project/task/plan revision, acceptance, confirmed checkpoint, session history, calendar, allocation, approved settings/rule versions | Sync sanitized typed aggregates and immutable history |
| Repo logical identity and source binding/projection | Sync sanitized identity/provenance, no path or raw code; reconcile actual repo on device |
| Evidence | Sync safe logical refs/verification metadata; file remains local unless explicit future scope |
| Derived score, forecast, temporary plans | Recompute; historical approved snapshot if explicitly classified, no cached engine truth |
| Raw agent report, proposal inbox, AI request raw content, Git observation | Local by default; approved resulting domain change syncs |
| Device settings/paths, credential, logs, backups, sync transport state | Local only |

Use ERD classes C/H/L/R as source of truth; exact table-to-aggregate projection and redaction mapping must be reviewed in M6. Do not serialize EF entity graph or entire DB. No cross-user aggregate references. Privacy preview before first sync and account change. Existing local data stays after disconnect. Archive preferred; delete via typed tombstone, not unrestricted CRUD.

### 13.2 API surface and wire schema

Logical endpoints (not actual Supabase default URLs): POST `/v1/devices/register`, `/v1/sync/push`, `/v1/sync/pull`, `/v1/sync/ack`, `/v1/sync/snapshot`, `/v1/devices/revoke`, `/v1/sync/resolve`. HTTPS, Bearer user access token, publishable key if platform requires, application protocol version. Server gets owner from verified token, not request owner_id. Request_id/correlation ID bounded; device_id registered and dataset ownership checked each request. Snapshot/register/revoke/resolve control DTO exact schema and typed command payload/postimage registry are M6 implementation deliverables; no generic fallback. Companion provides five sync envelope schemas, not full server contract for every aggregate. Never enable writes before registry and parity gates pass.

| Endpoint | Request | Response / semantics |
|---|---|---|
| register | dataset selection, device id, label, client version | registered device, server min version, initial watermark; explicit first sync mapping |
| push | sync-push.schema.json | sync-push-result.schema.json; ordered results per change, CAS revisions, sequence/watermark |
| pull | sync-pull.schema.json | sync-pull-result.schema.json; ordered atomic changes after cursor |
| ack | sync-ack.schema.json | acknowledged durable sequence, idempotent; never beyond fetched watermark |
| snapshot | dataset/device and snapshot continuation | pinned snapshot watermark, bounded pages, verified checksum; staging DB before activation |
| revoke | target registered device, expected revision | explicit owner revoke, audit; old token device requests denied |
| resolve | conflict id/current base revisions + approved typed command | ordinary CAS change receipt; no special force write |

Push shape: change_id, created_at, command_type allowlist, aggregate_versions[] (aggregate kind/id, base_server_revision nullable only new, local_revision), command_payload object, payload_hash. One cross-aggregate business command is atomic unit; multiple independent changes in batch may individually succeed/fail, process in order, defer dependent changes on prior failure. Max 50 changes, 100 affected aggregates/change subject to size limit; do not split atomic command to meet cap, reject with actionable size error. Aggregate kinds Portfolio/Roadmap/Task/Execution/DailyPlan/Allocation/Calendar/RuleSet/Review/Settings/Evidence/Tombstone; payload allowlist in companion command_type is candidate registry. M6 must define strict per-command and postimage schemas, owner/parent/version checks, expected affected aggregate set and rejection of extra fields. `command_payload` and `state` objects in reference envelopes deliberately only shape-checked; **never accept them as arbitrary JSON patches or raw SQL**. Until a command has full server validator and parity test, return UNSUPPORTED_COMMAND. Sample UpdateProject payload changes name only; sample postimage is minimal protocol illustration, not full aggregate schema.

### 13.3 Push pipeline and idempotency

```mermaid
sequenceDiagram
  participant L as Local writer
  participant Q as Outbox
  participant S as Sync API
  participant D as Postgres
  L->>Q: Domain change and outbox in one transaction
  Q->>S: Push same change_id and payload hash
  S->>D: Auth and transaction CAS + invariant validation
  D-->>S: Stored receipt and dataset sequence
  S-->>Q: Applied or Duplicate / Conflict
  Q->>L: Persist ack and server version
```

Local commit creates outbox durably in same transaction as owner command if sync enabled. Separate local and server revisions. ERD outbox single aggregate columns can represent primary aggregate + typed group metadata in payload, but production migration must guarantee group identity and ordered affected aggregate versions, plus persistent base postimage where conflict diff needed; don't infer group from primary ID alone. Never mutate payload/hash under same change_id once dispatched. One inflight per affected aggregate group; subsequent local changes wait for predecessor ack, then form fresh change with current base server revision and validated intent. Persist intent and link predecessor before dispatch; if base assignment not yet known, keep pending draft, don't send; production outbox state must distinguish draft/finalized. Can coalesce independent display updates before first dispatch only with audit, never collapse acceptance/history. Retries same finalized bytes and ID; receipt key dataset+change_id and canonical hash, owner/device validated. Same ID+hash returns original result without another sequence; same ID different hash conflict, no mutation. Lost ack retry receipt; if server already committed, mark ack only after local writer stores result. If local newer pending state, do not overwrite it with ack postimage; update base/version mapping and reconcile.

Server transaction locks dataset or deterministic aggregate+graph constraints, validates ownership and device, checks all expected versions (null only nonexistent create and no tombstone), validates exact affected set and domain invariant, applies command, appends immutable change record + sequence and stores receipt atomically. Dataset sequence assigned under serialized dataset lock/counter (not unconstrained sequence that can expose later commit before earlier commit); contiguous visible ordering, no skip. No last-write-wins by timestamp. Return conflict current versions, safe error; pull actual state for diff. Per-command rejection no writes except sanitized receipt/audit where appropriate. HTTP 200 with per-item statuses for valid batch; auth/schema errors whole request, retry semantics §15. Never expose service role to client. Sync API implementation choice (Edge Function + transactional Postgres function vs thin backend runtime) remains M6 spike; if server parity unavailable disable cloud writes.

### 13.4 Pull, cursor, snapshot and ack

Pull after highest durable cursor, server returns sequence-ordered atomic change groups with postimages, hashes, versions, next_cursor, watermark, has_more. Check dataset, schema, order (expected cursor+1 unless explicit snapshot boundary), hash, IDs, all postimages and dependencies. Apply parents before children in one writer transaction or capture conflict group durably without partial authoritative apply. On stale pending local edit persist base/local/remote safe payload + remote seq and reason; freeze affected auto-execution only if gate impacted. A pull echo of own acknowledged change updates receipt/version without replaying mutation; if echo arrives before ack, match stable change ID/hash via stored receipt or push result, reconcile idempotently. `sync_inbox` unique change ID/sequence; replay same hash no-op; mismatch stops and diagnoses. Cursor moves only after apply or durable conflict capture; unsupported schema/invalid hash stops at first unsupported record, never skip silently. ACK separate request after DB commit, retry; ack cannot exceed server-issued watermark. Server keeps per-device durable cursor. Realtime optional signal only, pull authoritative. Bounded page and byte budget; if next atomic group exceeds cap return explicit error, do not truncate. Snapshot for first sync/stale cursor pinned to consistent watermark, verify pages/checksum and refs in staging DB, reconcile with local pending edits via preview, atomically activate safe snapshot or merge, then pull after watermark. Do not discard local changes during bootstrap or restore.

### 13.5 Conflict decision table

| Condition | Policy |
|---|---|
| Duplicate ID + identical payload | No-op receipt |
| Different content same ID | Conflict, retain both; reject overwrite |
| Independent append-only confirmed history | Union by stable ID, validate parent/semantics |
| Different independent display tags (whitelisted only) | Merge if base present, no removal conflict and valid |
| Same field differs or aggregate critical (deadline/scope/AC/status/priority/graph/approved plan) | Manual 3-way review, no auto merge |
| Delete vs edit | Tombstone hides stale item; retain edit conflict; explicit restore only |
| Concurrent offline sessions | Keep both; union elapsed portfolio time, mark allocation uncertain; owner correction |
| Repo path differs | Per-device binding, not conflict |
| Remote changes again before resolution | Stale preview; re-read and require new approval |

Resolution owner selects local/remote/validated merge, preview impact, create new revision + audit + ordinary CAS command; selecting remote may discard pending local intent only after explicit owner approval and preservation in conflict history. If other aggregate conflicts gate acceptance or dependency, leave pending and show reason. No global session lock when offline. Tombstone min 90 days plus all active device acks or explicit revocation/full resnapshot; no resurrection by stale replay. Keep history per ERD/BR; retention does not mean automatic deletion of accepted history. Revoked stale device cannot push; re-register/rebootstrap after owner confirms.

### 13.6 Cloud security and release gate

Use authenticated owner identity from verified JWT, dataset membership and registered active device every endpoint; deny cross-tenant and cross-device actions. No authorization based on editable user_metadata. RLS on all exposed tables, appropriate SELECT and UPDATE USING/WITH CHECK if exposed; revoke direct table mutations for clients so sync CAS/invariant path cannot be bypassed. Private schema for internal tables/functions, prefer SECURITY INVOKER; if privileged function unavoidable, fixed search_path, explicit auth/ownership checks, narrow grants, no dynamic arbitrary SQL, revoke default PUBLIC EXECUTE. No desktop service_role. Security-invoker views or no public view. Rate limits and payload quotas per owner/device; validate ownership inside transaction; audit safe actor/device/request identifiers. Tokens in DPAPI protected storage; refresh/revoke/sign-out and account change explicit; expired/revoked credentials do not erase local DB. Token revocation and registered device check separate; server must reject revoked device even with valid JWT. TLS verify certificate; no insecure fallback. Current Supabase API/CLI changes reviewed again before M6; no production configuration assumed. Gate: two-account negative RLS/API tests, direct CRUD bypass tests, concurrency CAS and graph parity, idempotency crash replay, offline conflict restore, security advisors, tested rollback. Until all pass, cloud write disabled.

## 14. Backup, restore and portable import/export

M0 SQLite consistent backup API, checksum, app/schema version, workspace ID, created_at; backup metadata no credentials. Retention configurable, unresolved intent backups protected. Export portable JSON/Markdown from committed snapshot with schema version, canonical IDs and provenance; redact/omit credentials, local path, raw logs and raw AI/report content. Import preview with mapping; no raw SQL import or arbitrary archive extraction. Restore: pause workers and sync, create pre-restore backup, stage candidate database, verify checksum/integrity/FKs/schema/workspace, migrate staged copy if supported, switch only on success; keep old DB if failure. Restore cloud-bound workspace requires review of remote watermark and device identity before reconnect; old outbox IDs may have been acked, check receipts, never blindly replay or reset cursor. If stale beyond retention full snapshot and explicit merge. Credential recovery separate; app remains local-only if login unavailable.

## 15. Error contract, retry and observability

Normalized result contains correlation_id, adapter, operation, status, error_code, safe_message, retryable, retry_after_utc nullable, observed_at, last_success_at; no secret, raw request or stack trace in user text. Keep safe structured logs with operation latency, counts, version, hash prefix, bytes, queue depth, stale age, retry attempts. No raw prompts, token, remote URL userinfo or absolute path in exported diagnostics. Retention proposed 14d logs, 30d quarantine; unresolved conflicts/intent not automatically purged. Default max concurrency 2 read scans, one writer, one push per dataset. Exponential backoff with jitter, no busy loops, honor server Retry-After even beyond max local delay. Manual Retry obeys rate limit.

| Code | Meaning | Recovery |
|---|---|---|
| SOURCE_MISSING / GIT_UNAVAILABLE / ACCESS_DENIED | Repo unavailable | Relink/configure; retain last good state |
| FILE_UNSTABLE / WATCHER_OVERFLOW | Incomplete scan | Bounded retry/full reconcile |
| PATH_DENIED / SIZE_LIMIT / SECRET_DETECTED | Unsafe payload | Quarantine metadata; no automatic retry |
| INVALID_JSON / SCHEMA_UNSUPPORTED / SEMANTIC_INVALID | Contract invalid | Fix input or upgrade; no apply |
| MAPPING_REQUIRED / SOURCE_CONFLICT / STALE_REVISION | Identity or version disagreement | Owner review fresh diff |
| DUPLICATE / ID_HASH_CONFLICT | Replay or ID collision | No-op or conflict |
| WRITEBACK_CONFLICT / WRITEBACK_UNSUPPORTED | Source changed or FS unsafe | Export/manual apply; preserve data |
| AUTH_REQUIRED / DEVICE_REVOKED / FORBIDDEN | Access failure | Pause remote, reauth/re-register explicit |
| RATE_LIMITED / TIMEOUT / NETWORK_ERROR | Transient | Backoff; cache stale |
| BUDGET_EXCEEDED / AI_INVALID_OUTPUT | AI unavailable | Manual fallback; no uncontrolled retry |
| UNSUPPORTED_COMMAND / CURSOR_GAP / SNAPSHOT_REQUIRED | Sync protocol gate | Stop, upgrade or preview snapshot |
| STORAGE_ERROR / INTEGRITY_FAILURE | Local failure | Safe mode/restore; no destructive retry |

HTTP mapping for owned sync API: 400 invalid request, 401 invalid/expired token, 403 forbidden/revoked, 409 conflict at request level, 413 limit, 422 semantic invalid, 426 unsupported version (or stable documented alternative), 429 rate, 5xx transient; valid push batch 200 + per-change statuses. No retry of permanent 4xx except explicit recovery; 409 refresh/review; timeout ambiguous push retry identical ID. UI status independent from project health: Disabled/Offline/Pending/Syncing/Synced/Conflict/Error, show last success, pending count, stale age, watermark. Synced only no relevant pending and durable cursor caught up to known watermark; not guarantee no future remote change. Notifications per RULE-120–129, aggregate errors, don't spam.

## 16. Security threat model and data minimization

| Threat | Control / test |
|---|---|
| Malicious report asks to execute command | Strict closed schema and no execution capability |
| Path traversal, junction, hardlink, TOCTOU | Handle-aware validation, deny escapes, manual writeback fallback |
| Git repo config invokes helper | Trusted Git, fixed flags/env, disable unsafe feature, adversarial tests before enable |
| Replay/duplicate report or sync | Stable IDs and hash receipts, CAS |
| Prompt injection via docs | Untrusted data, scoped context, no tools, proposal gate |
| Secret copied into report/log/AI | Allowlist, redaction, review, quarantine metadata; cannot guarantee detection |
| Cross-user cloud access | Verified owner + RLS + grants + server-side ownership tests |
| Client bypass via direct CRUD | Restricted API and grants, invariant checks |
| Stale device resurrects deleted item | Tombstone, device revocation, snapshot |
| Crash between file and DB | Durable saga, readback, safe retry |
| Remote URL SSRF/credential forwarding | Host allowlist, TLS, no untrusted redirects, bounded request |
| Resource exhaustion | Size/depth/array/time/concurrency caps, rate limits |

Windows DPAPI protects secrets under user context; not defense against malware running as that user; SQLite not encrypted by default. Protect LocalAppData ACLs and recommend disk encryption; no claim secrets removed from already committed history. Don't upload raw secrets to fix redaction. No credentials in sample fixtures. Disconnect integrations individually, revoke tokens explicitly, clear cached unsafe data only with owner confirmation and audit.

## 17. Application ports and ERD mapping

| Port/use case | Writes via application command | ERD target |
|---|---|---|
| LinkRepository / Relink | Register/UpdateBinding | repository, repository_binding, source_binding |
| IGitReader | RecordObservation, RecordActivity | git_observation, git_activity |
| IManifestReader / MarkdownImporter | StageImport, ApprovePlanRevision | change_proposal, source_binding, plan_revision, plan_head, plan_milestone, plan_leaf, work_node/task/criterion |
| IAgentReportReader | IngestReport, ReviewProposal | agent_report, change_proposal, evidence, checkpoint_revision |
| IApprovedManifestWriter | Prepare/Record/ReconcileIntent | writeback_intent, change_proposal, command_receipt |
| IRemoteIssueReader | RecordRemoteObservation, StageMapping | source_binding, git_activity, change_proposal |
| IAiProvider | RecordRequest, StageAiProposal | ai_request, change_proposal |
| ISyncTransport | EnqueueChange, ApplyAck, ApplyRemoteGroup, ResolveConflict | sync_binding/outbox/entity_version/cursor/inbox/conflict/tombstone |
| IBackupService | Backup/Restore | backup_record, audit_event |

Use scoped DbContext per command/query; no HTTP or filesystem I/O under writer lock. Source proposal approval and actual commit separated; outbox and audit atomic with local mutation. Derived evaluation after commit, stale snapshot discarded by revision. Repository binding and raw content local, no accidental sync through serializer. ERD additive migration needed if staging/group/predecessor metadata not representable safely in current reference; document at M4/M6, do not change previous SQL silently. Evidence table is M2, may reference repo M4; nullable before integration enabled, ensure migration ordering. `agent_report` status names and `change_proposal` state use exact ERD enums; UI maps normalized codes not extra DB status.

## 18. End-to-end example — resume T010 (synthetic)

Owner links ecommerce repo, imports existing plan via preview, maps T010 UUID, approves current plan and retains original baseline. App reads Git HEAD and task revision 3, exports context. Codex reads task packet, works on migration test, writes report with InReview, completed/remaining, evidence ref and remaining estimate 15m. App receives file, validates and stages candidate; no progress increment. Owner checks result manually, confirms checkpoint and moves task InReview if valid. Owner verifies AC and accepts task through standard command, then app computes progress using approved leaf weight; if technical definition changed, owner first approves source writeback/reconcile. On another device M6, accepted domain history arrives via typed sync, repo local path relinked separately. If laptop also changed task offline, conflict visible, no overwritten status. If report arrives again same hash, no duplicate. If T010 was cancelled/reopened after context export, stale review blocks direct apply. Scenario is illustration, not actual project state.

## 19. Integration acceptance tests (design catalogue)

Schema tests already executed in companion; all other tests here are specifications, not executed. Use fake clock, temporary repositories, real SQLite, mocked HTTP, isolated Windows VM, two test cloud accounts when M6. Capture before/after revision, audit, DB row count, source hash and UI reason.

| ID | Case | Expected |
|---|---|---|
| INT-T01 | Link repo / duplicate path | Correct identity; reject duplicate binding |
| INT-T02 | Detached HEAD/unborn/SHA256 repo | Nullable branch/HEAD correct, no crash |
| INT-T03 | Unicode rename and NUL status | Accurate safe refs, no localized parser |
| INT-T04 | Git timeout / malicious config | Bounded cancellation; no unsafe execution |
| INT-T05 | Repo moved | Retain task/checkpoint, stale, relink preview |
| INT-T06 | Watcher event burst/overflow | Coalesce, periodic reconcile finds changes |
| INT-T07 | Partial report write | Wait stable; no premature candidate |
| INT-T08 | Path escape/junction/oversize | Reject/quarantine metadata |
| INT-T09 | Markdown ambiguous date/id | Null/issue, no automatic approval |
| INT-T10 | Reimport same plan | No duplicate task or scope |
| INT-T11 | Missing row on import | No delete; explicit removal proposal |
| INT-T12 | Manifest cyclic parent/dependency | Reject semantic invalid |
| INT-T13 | Scope change after approved baseline | New revision only; B0 unchanged |
| INT-T14 | Valid report from Codex/Claude | PendingReview with provenance |
| INT-T15 | Same ID/hash reimport | Idempotent no duplicate |
| INT-T16 | Same ID/different hash | Conflict, preserve variants |
| INT-T17 | Unknown project/task or stale revision | Mapping/review, no mutation |
| INT-T18 | Agent Done and missing AC | Candidate InReview, no progress |
| INT-T19 | Report contains shell/prompt injection | No execution, reject unsupported field |
| INT-T20 | Evidence file missing/hash changed | Unverified/stale, acceptance gate |
| INT-T21 | Approve then task revision changes | Stale preview; no apply |
| INT-T22 | Writeback source hash unchanged | Readback reconciles intent once |
| INT-T23 | Crash before/after replacement | Retry base or reconcile postimage |
| INT-T24 | Concurrent external file edit | Conflict and preserved replaced bytes; no auto rollback |
| INT-T25 | Unsupported filesystem / lock | Manual export fallback |
| INT-T26 | Remote page next/PR issue duplicate | Bounded paging, correct normalized identity |
| INT-T27 | 401/403/429/5xx | Appropriate auth/retry and cached stale data |
| INT-T28 | Remote 404/partial page | No implicit deletion |
| INT-T29 | AI unavailable/budget/timeout | Core unchanged, manual fallback |
| INT-T30 | AI proposal unsupported op or fabricated source | Reject invalid output |
| INT-T31 | AI input changed during request | Stale review, no mutation |
| INT-T32 | Secret fixture in export/report | No external transmission/log raw secret |
| INT-T33 | Local offline edit then restart | Domain + outbox durable |
| INT-T34 | Push ack lost | Same change ID receipt, one sequence |
| INT-T35 | Batch cross-aggregate invariant fails | Atomic group rollback, dependent deferred |
| INT-T36 | Pull replay/cursor gap/schema unsupported | No duplicate, stop at gap, no silent advance |
| INT-T37 | Pull conflict capture then crash | Durable conflict/cursor, ack safe |
| INT-T38 | Two devices change deadline | Three-way review, no last-write-wins |
| INT-T39 | Offline sessions overlap | Union portfolio time, attribution review |
| INT-T40 | Delete vs offline edit | Tombstone visibility, no resurrection |
| INT-T41 | Different account/revoked device | Denied; local preserved |
| INT-T42 | Cross-user read/write/direct CRUD | Deny at server and RLS |
| INT-T43 | Snapshot+concurrent changes | Pinned watermark, then pull without gap |
| INT-T44 | Restore old DB/cloud binding | Pause, receipt check/rebootstrap preview |
| INT-T45 | Local backup restore invalid | Original database preserved |
| INT-T46 | Queue flood / many repos | Bounded memory/time, UI responsive |
| INT-T47 | Sync command unknown/extra payload | UNSUPPORTED_COMMAND; no generic mutation |
| INT-T48 | Repo source projection synced to other PC | No path/source write until actual repo reconciled |
| INT-T49 | Owner approves subset of report | Only approved fields commit, audit exact diff |
| INT-T50 | Disconnect cloud/API provider | Local core unaffected, no data delete |

## 20. Implementation sequencing and gates

M0 backup/restore and credential abstraction -> M1 manual import/export foundations -> M2 evidence/checkpoint context -> M4 Git reader, watcher, Markdown/manifest import, report inbox, writeback safe fallback, remote read adapter -> M5 AI context/provider/proposal -> M6 typed sync registry, server transaction/auth/RLS, device lifecycle, snapshot/conflict, performance/security. Deliver vertical slices: report ingest before full writeback, local Git before remote, manual workflow before AI. Each feature behind capability flag until acceptance; no production connection needed for unit tests. Exact provider SDK version, installer permission, cloud control DTO, command payload registry, safe Windows replacement behavior, JCS library and performance thresholds verified in respective milestones. Integration scope retained even when disabled during development.

### 20.1 Traceability and contract decisions

FR-060/061/065 -> §§4–6,9; FR-062 -> §§7–8,10; FR-063 -> §9; FR-064 -> §11; FR-082–085 -> §12; FR-090 -> §14; FR-091–094 -> §§13–15; FR-034/035/016 -> §§8–10; NFR security/offline -> §§2,13–16. WF-02/13/14/20/21/22 -> matching flows; RULE-130–159 implemented as validation requirements, not independent UI logic. UI-14 Inbox, UI-17 Settings, UI-09 Resume, UI-07 Task Detail show provenance and errors. ERD mapping §17, Architecture §§12–16. Decisions for owner review: canonical single envelope `project.json`, technical definitions separated from execution status, strict UUID task identity, report paths/limits, JCS hashing, no unsafe automatic writeback, remote-master external-only edit V1, staged cloud typed registry. Existing PRD split file and earlier example `suggested_status`/T010 `task_id` are illustrative superseded by `status_proposal` and UUID; update cross-doc examples after approval. No product functionality removed; safety gate prevents unsafe automation.

## 21. Reference materials and validation status

Technical references checked for design (implementation must reverify versions):
- Git status porcelain and optional locks: https://git-scm.com/docs/git-status
- GitHub REST rate limits: https://docs.github.com/en/rest/using-the-rest-api/rate-limits-for-the-rest-api
- GitHub pagination: https://docs.github.com/en/rest/using-the-rest-api/using-pagination-in-the-rest-api
- GitLab REST: https://docs.gitlab.com/api/rest/
- Supabase RLS: https://supabase.com/docs/guides/database/postgres/row-level-security
- Supabase database functions: https://supabase.com/docs/guides/database/functions
- Supabase API security: https://supabase.com/docs/guides/api/securing-your-api
- Supabase changelog: https://supabase.com/changelog.md (CLI v3 changes noted, no CLI assumption in wire protocol)
- JCS canonical JSON: https://www.rfc-editor.org/rfc/rfc8785
- JSON Schema Draft 2020-12: https://json-schema.org/draft/2020-12

Reference pack: 9 Draft 2020-12 schemas, 9 positive and 16 negative fixture tests executed via Python jsonschema with format checking. This validates shape, not cross-reference, revision, path, security, cloud or domain invariants. No Git repository, Windows app, C# adapter, HTTP API, Supabase account or database has been deployed/tested by this work. Cloud envelopes intentionally incomplete for typed payload semantics/control endpoints; M6 gate. All 50 integration test scenarios above are planned, not PASS claims. No external paid call made.

## 22. Definition of Done — specification

- Scope traces to PRD/WF/BR/ERD/Architecture/UI; no hidden dual master.
- File contracts include sample and schema; owner review and semantic validation documented.
- Writeback crash/replay/concurrency limitations explicit.
- Cloud protocol specifies identity, ownership, idempotency, cursor and conflict; deferred exact typed registry and tests mandatory before enable.
- Agent templates and safe fallback included; integration can be developed without changing deterministic business rules.
- Owner reviews new decisions before implementation. Next design document: ROADMAP.md (release milestones, capacity, dependencies, acceptance gates and estimates, not fixed deadlines without owner capacity).
