# PROJECT OS — INTEGRATION_EXTENSION v1.1

- Document revision: 1.0 Draft — 2026-12-08. Status: design for owner review, NOT an implemented adapter.
- Product version: v1.1 Agent Workspace / Human-in-the-loop orchestration.
- Sources: v1.0 `INTEGRATION_SPEC.md`, v1.0 integration pack, shared design, all seven prior v1.1 documents. This is a delta, not a replacement of existing contracts.
- Companion pack: `integration_pack/` (8 AW schemas, 8 synthetic examples, 3 unchanged legacy schemas + examples, offline validator, validation results, source hash inventory).
- **Release blocker:** actual provider binary versions, OS capability, auth eligibility, SDK/wire compatibility and Windows runtime smoke tests NOT VERIFIED. No account was used, no agent was launched. Do not set a capability `Verified` from this document or its fixtures.

## 1. Integration purpose and boundaries (AWI-01)

PROJECT OS acts as owner-controlled PM and runtime coordinator. Manual and SemiAuto share task identity, context/report/acceptance. Manual means owner opens tools, copies prompt or opens exported file, and imports report. No managed start, resume, stop or fabricated telemetry. SemiAuto means app starts an approved run, observes real provider events, collects report and prepares next stage. ApprovedTaskQueue may dispatch the next explicit member only after fresh gates. Auto reserved, hidden, rejected at config/import/command. Provider terminology `auto`, `manual`, `approvalPolicy` is not PROJECT OS execution mode; never map it directly.

Keep six C# projects and existing `IAiProvider` for PM proposals; use independent `IManagedAgentAdapter` for coding runtime. Core task state/accepted weighted progress/human session remain authoritative. Git read-only discovery remains v1.0; creation of isolated worktree at v1.1 is a separate owner-approved local operation, never implied by scan or context build. No production deployment, remote push/merge, arbitrary command from AI text, UI automation, unofficial login/token scraping, background job outside approved runtime scope, distributed execution, cloud agents or automatic owner acceptance.

## 2. Provider selection and evidence levels (AWI-02)

Design decision AWI-ADR-01: prioritize **Codex App Server over stdio** as target managed Codex adapter because it exposes explicit conversation lifecycle, typed requests and approval events. Use `codex exec` for technical spike / limited one-shot comparison, not a second automatic fallback in v1.1. For Claude, target official Claude Agent SDK (TypeScript bridge) running in isolated WSL2 if verified; CLI print mode is smoke-test reference and possible future separately verified limited adapter, not silent fallback. Bridge is a local child process using bounded stdin/stdout, not a new network service. Do not ship two redundant managed transports per provider; re-evaluate after spike. Manual works independently.

| Capability | Codex App Server | Claude Code / Agent SDK | Gate |
|---|---|---|---|
| New conversation | Documented thread/start + turn/start [S1] | Documented new SDK query / print [S5,S6] | local smoke |
| Resume exact session | thread/resume [S1] | exact session ID [S5,S6] | same task/role/device/workspace/profile + approval |
| Real-time events | JSONL RPC notifications [S1] | SDK messages / stream-json [S5] | schema and liveness smoke |
| Approval requests | RPC server requests [S1] | SDK permission mechanism; print support varies [S5,S6,S10] | typed response, default deny |
| Structured report | schema-based response candidate [S1,S2] | structured_output when supported [S5] | independently validate local full schema |
| Cancellation | turn/interrupt [S1] | SDK interrupt + supervisor [S5] | terminal AND writer-safe proof |
| Windows isolation | documented Windows sandbox [S4] | Bash sandbox macOS/Linux/WSL2, not native Windows [S7] | mandatory adversarial tests; Claude Windows native managed disabled initially |
| Usage | token usage notifications [S1] | session metadata and estimated cost [S5,S6] | provenance and delta/cumulative mapping |
| Hard billed cost limit | not established here | CLI cap based on estimate, can overshoot [S6] | unsupported until proven; block hard-cap request |
| Subscription | native Codex login available [S2,S3] | native login subject to policies [S8] | explicit auth route; no entitlement assumption |
| GUI conversation visibility | not promised | not promised | show local session in PROJECT OS, not assume desktop/web history |

Evidence levels: `Documented` (research only), `Probed` (version/help/auth readiness), `Verified` (specific acceptance evidence on target host/config), `Unsupported`, `Unknown`, `Failed`. Persist ERD enum Verified/Unsupported/Unknown/Failed; Documented/Probed are design/probe provenance under Unknown, not new DB enum. No provider is initially Verified. Expiry, binary/SDK/config/account/model changes invalidate verification for affected feature. Provider outage affects only provider-dependent actions. A provider with missing mandatory safety enforcement cannot use SemiAuto. Partial capability (e.g. no exact resume) may permit only tested subset; show reason and require new approved New session, never silently convert Resume.

## 3. Authentication, subscription and billing (AWI-03)

Three separate concerns: (1) owner manual use of installed CLI, (2) managed coding runtime, (3) PM proposal AI provider. Each has separate credentials, consent, quotas and metrics; never automatically use a coding session credential for PM calls.

- Codex native CLI supports signing in with ChatGPT or API-key authentication [S3]. Noninteractive CLI documents saved-login reuse [S2], but current account/workspace permissions and supported programmatic use must be verified. `codex login` / `codex login status` are owner setup/probe candidates, not app scraping the credential file. For personal local pilot, test vendor-authenticated Codex first if permitted. If API key used, separately approve API billing. Never auto-switch from subscription to API-key (or reverse) on quota/error.
- Claude native CLI account sign-in remains owner-driven for Manual. For managed integration, default proposed path is user-owned Claude Console API key through official SDK, subject to current terms; native unmodified CLI subscription path is only an optional spike after confirming the particular personal-use arrangement is permitted. Current Claude policy distinguishes native sign-in from developers routing requests with consumer subscription credentials [S8]. PROJECT OS does not collect or intermediate Claude.ai tokens, expose third-party login, resell usage or change the binary. If later distributed, require terms review before release. API credits/promotions are not a guaranteed shared quota; no fixed prices or plan-limit assumptions.
- OpenAI sign-in/token sharing for third-party applications has its own documented eligibility/preview requirements [S11]; not necessary for local pilot and out of current scope. No private OAuth endpoint, cookie extraction, auth file copy, browser automation or reuse of raw tokens. A logged-in ChatGPT/Claude GUI does not prove CLI auth or provider API entitlement.
- Credential references local only; key storage DPAPI protected + ACL, provider-native login left to provider. Never write raw keys to SQLite, repo, prompt, CLI args, environment inherited by agent tools, telemetry or backup. If API key must be delivered via supported process environment, isolate to provider broker; prove untrusted tool subprocess cannot read key or inherited config. If cannot isolate, disable managed execution; use separately approved Manual. No global env mutation. Account selection change invalidates capability and pending authority; show auth mode/identity label without secrets. On 401/403 stop new dispatch, review owner setup. Never retry paid launch automatically. Usage unknown is not zero, never promise subscription unlimited.

## 4. Installation, capability probe and version lock (AWI-04)

Owner installs trusted official binaries. App validates canonical executable path, publisher/package origin, version, digest, adapter version and platform. No downloads/run arbitrary user-supplied executable during probe. Use allowlisted binary and typed arguments, no shell expansion. Verify dependency versions and audit package locks; updates change config fingerprint and disable affected capabilities until reverified. Capture actual versions from target host, not latest web string.

Safe discovery (owner terminal, not agent task): `codex --version`, `codex login status`, `codex app-server --help`, `claude --version`, `claude --help`, `wsl -l -v`, `git --version`. For Codex generate local schema using `codex app-server generate-json-schema --out <approved scratch directory>` [S1]; capture hash and compile compatibility tests. For Claude pin exact SDK package and binary version, inspect supported options and exported type contracts. Probe has no authority to code, no secret output persisted, no paid inference without separate consent. Discovery of installed path/version alone never enables runtime.

| Version lock component | Required recorded value | Current |
|---|---|---|
| Codex binary and RPC schema | version, SHA256, platform, generated schema hash | NOT_RUN |
| Codex Windows sandbox | active profile, read/write/network checks, child containment | NOT_RUN |
| Claude SDK/binary | exact lockfile, binary/version, option/message schema | NOT_RUN |
| WSL2 distro or alternative isolation | kernel, mounts, interop, user, toolchain, controls | NOT_RUN |
| Auth identity | local credential reference, method, model access, terms checked | NOT_RUN |
| Capability fixtures | test IDs, time, digest, actual output sanitized | NOT_RUN |

`aw-capability.schema.json` is app-internal snapshot shape; no import of externally supplied Verified flags. Expiration UTC and evidence links mandatory at application level; evidence must identify exact tested environment and relevant tests. Default runtime disabled. Configure from AW-UI-02/03; Manual fallback remains. Future update protocol: pause provider queue, reconcile active runs, invalidate capability/grants, update via owner-approved install, rerun smoke, enable explicitly.

## 5. Codex App Server adapter (AWI-05)

Use official `codex app-server` stdio. C# Infrastructure can speak JSONL RPC directly with UTF-8 bounded messages, no Node wrapper required for this transport. One owned server process for pilot runtime session at a time (lifecycle decision, not concurrency expansion); no network listener. Start only through approved execution coordinator; capability probe can perform separately owner-authorized non-execution handshake. `initialize` and `initialized` precede requests [S1]. Pin generated schema to actual binary; optional fields and RPC variants are version-specific. No experimental protocol by default. Never use `danger-full-access` or bypass approval flags. `codex exec --json` supports JSONL and structured report via output-schema [S2]; smoke only, not auto failover.

Typed flow (method names verified in docs, fields illustrative; implement against pinned generated schema):

```mermaid
sequenceDiagram
  participant O as Owner
  participant P as PROJECT OS
  participant C as Codex App Server
  O->>P: Approve exact packet / bounded recipe
  P->>P: Claim/reserve, fence, durable marker
  P->>C: initialize / initialized
  P->>C: thread/start OR thread/resume
  C-->>P: thread identity
  P->>P: Persist correlated thread identity
  P->>C: turn/start (approved text, enforced profile)
  C-->>P: turn identity and notifications
  C-->>P: optional approval request
  P-->>C: deny or exact owner response within scope
  C-->>P: turn/completed + status
  P->>P: Verify termination/writer, report and artifact
  P-->>O: Evidence / next draft
```

| RPC operation | Adapter behavior |
|---|---|
| initialize / initialized | client metadata + supported protocol; fail on incompatible handshake |
| model/list (if supported) | read available models; no inferred fixed model IDs |
| thread/start | approved cwd/model/sandbox/approval policy only; capture thread.id/sessionId as opaque refs |
| thread/resume | exact saved thread ID, same bound identity; read persisted history only as needed; no last-session lookup |
| turn/start | approved UTF-8 prompt only, schema/profile options supported by pinned version; no unapproved suffix |
| item/started, item/completed and related notifications | normalize bounded display/critical observations; no command execution from item text |
| item/commandExecution/requestApproval, file-change approval | correlate RPC request, thread, turn, item; decline/cancel outside bound policy; no blanket approval |
| thread/tokenUsage/updated | map counters with known semantics; not direct billing |
| turn/interrupt | exact threadId + turnId; ack is stop requested, wait verified terminal |
| turn/completed | normalize status after schema validation; not Task.Done, not writer-safe by itself |

Request ID unique per transport incarnation, store association with run/intent/claim generation. Persist marker before launching external process or sending side-effecting requests; before turn/start record thread ID, turn request correlation and durable per-step marker (existing aw_run_event/control or protected journal, not new state enum). A thread may be created before turn; if uncertain whether turn was started, no replay. JSON-RPC request ID is correlation, not provider idempotency. One response may arrive before notifications, or notifications before response; buffer bounded and reconcile by identity. Do not blindly create new thread when resume fails. `turn/completed` with completed status means provider turn completed; missing/invalid report remains pending review. Verify subprocess and workspace independent of turn status. No raw reasoning output retention; redact tool display. On unsupported event version, mark critical observation uncertain; unknown noncritical telemetry can be discarded with diagnostic.

## 6. Claude integration (AWI-06)

Target bridge: official Claude Agent SDK in TypeScript; C# sends one validated launch ticket over private stdio to trusted pinned bridge. Bridge receives only selected approved prompt/config, not DB access, owner credentials beyond explicitly isolated provider credential or grant write access. It may invoke published SDK API only. For CLI comparison use native `claude -p` with `--output-format stream-json`, exact `--resume <session-id>` and explicit permission settings [S5,S6]. `--json-schema` for structured output where supported; the final JSON and partial stream are not the same contract. `--bare` is documented but not universal; if used, explicitly supply approved instructions since auto discovery may be skipped; verify support and auth implications. Never allow dangerous permission bypass or provider auto escalation. Prefer SDK typed permission callbacks and strict tool list verified with installed version; no fake interactive dialog if transport does not support responding.

**Host rule:** Claude native Windows managed execution disabled initially because vendor Bash sandbox is unavailable there [S7]. WSL2 or a tested alternative isolated environment is a prerequisite candidate, not a guarantee. WSL sandbox only covers shell commands; file tools, hooks and MCP need separate enforcement. Use isolated Linux workspace, control Windows interop, mounted Windows paths, symlinks, sockets, subprocesses and environment. Do not treat `wsl.exe` exit as proof all Linux children stopped. Do not terminate whole WSL distribution/shared processes. If repo requires Windows-only toolchain, Unity Editor or unavailable dependencies, remain Manual until proven isolated host exists. No forced WSL move of user's repo; explicit copy/binding, diff and owner reconciliation only.

Bridge contract phases: handshake exact versions/config → receive approved request (nonce, generation, packet/prompt bytes) → SDK query new or resume exact session → normalize observed init/session/result/tool permission/usage events → emit terminal evidence candidate → interrupt and reconcile owned children. Provider messages are untrusted data even on a trusted transport. SDK tool response denies any unapproved action, no persistent policy amendment. Disable background agent tasks/remote MCP/plugins/hooks/discovery when enforceable, verify effective settings against higher precedence managed config [S9]. Unknown loaded instructions/hooks block or require explicit scope review. Do not use arbitrary settings from project files as authority. Disable automatic resumption of interrupted turn unless explicitly approved and verified. Stop must be tested at SDK and host layers; `SIGTERM` on Linux documented [S5] but Windows process cancellation differs. A provider may exit before background work finishes [S5]; disallow it initially, or retain Unknown when cannot prove stopped.

## 7. Process supervisor and private transport (AWI-07)

C# uses `ProcessStartInfo` with `UseShellExecute=false`, verified full executable, controlled working directory, typed `ArgumentList`, redirected streams. Prompt via stdin or RPC JSON, not shell command or command-line secret. Explicit env allowlist; approved provider config only. Windows .cmd wrapper is not a trusted native executable; resolve official binary or verify fixed launcher, never concatenate shell commands. WSL arguments separately constructed and validated, no dynamic `bash -c` interpolation. Child environment has minimal permissions; Job Object or equivalent owned process-tree supervisor tested for descendants, breakaway, external tools. Process supervisor persists PID, creation time, binary identity, host, launch correlation, ownership and stop proof. PID alone unsafe. Job Object is not remote-side-effect guarantee, not filesystem/network sandbox. Use a verified sandbox before agent can execute, avoid spawn-then-attach race (suspended/contained startup where applicable). If process containment unavailable, fail closed.

Async drain stdout/stderr independently, max line/stream bounds, UTF-8 strict decode, no unbounded memory. No provider IO within SQLite transaction. Critical events durable or mark uncertain; UI log can be coalesced/truncated with marker. Unexpected stdout chatter not treated as structured message. Use bounded channels, backpressure and spool to protected location. If disk full/stalled stream, fence and stop/reconcile. Raw outputs never stored unredacted by default. Provider internal session files may contain sensitive context, restrict host access, retention according to vendor; do not promise app can delete vendor copies.

## 8. Permission and network enforcement (AWI-08)

Owner preview includes exact read/write roots, tool allowlist/policy revision, network policy, provider data destination, environment, expected artifact, runtime/attempt limits and soft/hard usage basis. Provider inference network to approved vendor endpoint distinct from agent tools network; tool network deny default, inference requires explicit consent. No API/production secrets accessible by agent tools, no access to other project roots, .git credentials, OS profile, secret manager, clipboard/browser, unapproved MCP, shell escape, Windows interop or shared remote resources. Worktree separation not authorization.

| Role | Default proposed permissions | Output |
|---|---|---|
| Coding | read approved sources; write approved scoped paths; approved local tests only | changes + report |
| Review | read pinned artifact/diff; no source writes | findings + evidence |
| Test | read pinned source; writes only dedicated approved output/scratch; run allowlisted test procedure | test evidence |
| Architecture/Documentation | read; doc write only if specifically approved | proposal or docs |
| PM | existing AI proposal port, scoped context; no execution tools | proposal only |

Enforcement combines OS boundary, provider policy and app gate. A prompt telling agent not to access file is not enforcement. Test with harmless sentinel outside approved root, path aliases, junctions/symlinks, child process, inherited credential sentinel, tool network and unauthorized git mutation. Ensure actual provider config cannot be overridden by repo config, hooks, skills, MCP or permission escalation. If required controls cannot be proven, deny SemiAuto. Do not grant full filesystem to simplify setup. Owner interactive approval request is exact run/request/hash, must fit current grant; no `acceptForSession`/policy amendment, no blanket accept. Outside scope decline and request new reviewed grant after stop/recovery; Manual external sessions not controllable by app.

## 9. Launch, cancellation and reconciliation (AWI-09)

Reuse AW-BR-028–040 and AW-TX-04–08; do not define competing states. Claim transaction validates mode, device epoch, task fence, grant member, actual prerequisite acceptance, context and artifact, WIP, capacity, writer and budget; create Starting run/claim. Commit then verify volatile facts, persist Launching marker before external effects, recheck fence. Coordinator serializes local start/stop race. No database lock during provider IO. App-generated intent/run/session UUIDs and provider opaque IDs distinct. Dedupe intent/attempt per ERD; event key scoped run/source; duplicate same hash no-op, same key different hash conflict.

| Failure | Action / reason |
|---|---|
| Invalid/expired grant before effect | blocked; no start; release only verified no effect |
| Provider spawn error before effect proven | record failure, no automatic retry (pilot) |
| Timeout after request or partial start | NeedsReconciliation / Unknown; retain slot, budget, writer |
| Session exists, turn status unknown | observe/reconcile, never send new prompt automatically |
| Transport EOF or lost event | Unknown until independent terminal proof |
| Terminal success missing report | record actual terminal, assignment awaiting review; no chain progression |
| Stop ack | Cancelling until actual terminal and relevant writer safe |
| Cancel racing completion | store actual verified terminal; fence new dispatch |
| Resume incompatible | prepare New draft from confirmed checkpoint, fresh approval |
| Provider rate limit/quota/auth | pause scoped queue, owner resolves; no retry with another key |
| Sleep/restart/restore | pause, device authority check, reconcile old runs; no blind resume |

RequestStopAsync is request only. Verify owned process tree exited and no approved remote work persists; if evidence missing retain Unknown. Emergency Stop latches external device fence before stop requests; block all new local managed dispatch, including queued continuations. Existing manual process not killed. Cancel does not undo file changes. Startup invalidates old authority per AWA-12 conservative proposed policy; no queue resume from restart, sync, wake or notification. Observe/reconcile read retries only, bounded backoff. No exactly-once promise; unknown external effect is safer than duplicate paid launch.

## 10. Context, prompt and immutable payload (AWI-10)

Legacy `task-context` V1 stays byte-compatible and unchanged. New `aw-context` is an extension packet for role-specific context, not a v2 version of legacy file. It contains stable project/task/assignment/stage IDs, task/plan revision, role, template/renderer, source provenance, mandatory criteria and accepted dependency references, workspace/artifact/checkpoint refs, objective/scope/input/output/next action/estimate, rule/test refs and readiness. For repository-bound legacy export use current v1 serializer; v1 contract requires repository UUID, never invent one for standalone. Standalone Manual may export AW packet or explicit incomplete plain text. NotReady structured draft still requires known structural identity; missing core fields means draft text, no fake placeholders. No runtime dispatch until required inputs validated.

Build deterministic source selection: required AC/dependency/rules → relevant excerpts → confirmed checkpoint → optional support. Store source revision/hash/span, source-set hash and immutable packet revision. Preview exact text that is sent, including transport instructions, report format and destination. Raw prompt SHA256 of exact UTF-8 bytes (no BOM; explicit line-ending policy LF for renderer; user edits re-render and re-hash); canonical JSON SHA256 using RFC 8785 JCS as v1.0; distinct raw-byte hash for inbox replay forensic checks. JSON duplicate keys, nonfinite, unsupported version, invalid UTF-8, oversized data rejected. No JCS implementation is provided by this pack; production use verified library + RFC vectors, not Python sort_keys. Packet canonical hash excludes self hash fields (packet schema has no embedded hash). Store computed hash in ERD. Source_set_hash uses JCS of ordered sources array; array order deterministic. Approval preview hash JCS of exact preview; runtime grant generated from UI command only. Artifact manifest hash JCS of canonical manifest content excluding observation time and IDs (kind/head/ordered entries; binding/project/parent verified separately), store raw hash separately if needed. Path and identity canonicalization defined in ERD/Application, not inferred from string equality.

Template includes task objective, non-goals, AC, dependency, role restrictions, evidence and next action, explicit output schema. Agent instructions cannot grant permissions. Mandatory source cannot be silently removed to meet token limit. Context cap and log/report bounds from BR registry (report 1 MiB, log 10 MiB proposed); enforce bytes before parse, depth and array limits, provider schema subset projection where needed. Local full validation always required even if provider claims structured output. Token estimate not actual usage. Manual copy/export only owner action; raw prompt protected local; owner may see and remove optional data, then rehash/reapprove. Source content may be sent to external inference provider only after consent.

## 11. Contracts and ownership (AWI-11)

Namespace `https://projectos.example/contracts/aw/v1/` (identifier only, no network fetch). `schema_version=1` in AW namespace independent of product version. All eight schemas Draft 2020-12, closed properties; examples synthetic, not authorized. Local JSON docs are structural interchange only, not database rows or executable launch tickets. `aw-approval-preview` is NOT a grant/import API. Actual owner approval/receipt, nonce, scope hash, revision, state, epoch and durable execution control generated by app. Never accept externally supplied Verified/Active/terminal state. No external action URLs/commands in report. All accepted data cross-check DB identity/revision, host binding and authority. Schema validity not sufficient for semantic or security validity.

| Contract | Producer → consumer | Key mapping / use |
|---|---|---|
| aw-context | Context Builder → owner/adapter | aw_context_packet, aw_context_source; exact prompt separate protected bytes |
| aw-artifact | trusted local verifier → app | aw_artifact/entry; hash + parent lineage, no self-verification from agent |
| aw-role-report | Agent/owner import → collector | aw_report_link, candidate aw_stage_result; core report inbox mapping |
| aw-approval-preview | application → owner | aw_grant/member only after trusted owner command; NOT importable authority |
| aw-run-observation | trusted adapter/supervisor → coordinator | aw_run_event; state transition only after guard |
| aw-usage | adapter → ledger | aw_usage_event; no report-derived actual billing |
| aw-handoff | validated stage result → PM/context | aw_handoff, next draft; no launch instruction |
| aw-capability | probe/verifier → app | aw_capability_snapshot; evidence and expiry |

Contract fields use lower snake_case, canonical lowercase UUID, UTC RFC3339 Z timestamps, safe relative refs (lexical check only), bounded integers <= 2^53-1 for interoperable JSON; storage may use larger integers but contract rejects values beyond safe range, never round. Money decimal string + ISO currency, checked conversion to ledger; not floating point arithmetic. Hash lowercase hex SHA256. Provider session IDs opaque text local-only. New contract version unknown => reject, preserve safe diagnostic. Revisions are checked against source of truth. `aw-context` permission summary is descriptive; actual enforceable permissions in trusted grant. `aw-approval-preview` path list relative to verified binding, never outside; root-wide write not implicit; `tool_policy_ref` resolves versioned trusted local policy. Recipe is typed finite allowlist, required fields, template/renderer and predecessor lineage; not arbitrary interpolation or expression execution. Source selector references resolved by trusted code. Schema examples intentionally do not carry active grants or true capability evidence.

## 12. Report compatibility, ingestion and handoff (AWI-12)

For AW role report, local app assigns trusted association from transport/run or owner import mapping, checks claimed project/task/assignment/packet/role/revision and exact artifact. An Agent's claimed files, tests and findings are candidates. App independently verifies actual diff/artifact, evidence hash and required AC; no execution of command from report text. `PASS` claim is not verified test. For Review/Test `input_artifact_id` mandatory; Coding output artifact is generated by local verifier, not accepted from arbitrary model text. Manual import can have no managed run. Standalone AW report without repo uses owner review/manual evidence path until legitimate core binding; do not fabricate repository or legacy agent_report row.

Repository-bound AW report normalization into existing V1 inbox: map report_id, project/repo/task, task_code from core, base_revision and manifest hash from bound snapshot, source from verified provider or Manual, created_at claimed, status proposal InReview/Blocked/NoChange as appropriate, completed/remaining/blockers/decisions/next_action, evidence refs only validated shape, estimate_remaining null unless owner-approved known estimate. Use existing V1 schema and dedup `(project_id, report_id)` plus canonical hash; retain AW payload hash and binding separately for conflict detection (protected ref/diagnostics, not altering core schema). Mapping must be deterministic for replay; if legacy/AW same ID but different canonical core projection or AW extension binding/content, quarantine conflict, no overwrite. Legacy V1 import without AW refs follows existing inbox, no synthetic run. Any optional enrichment remains owner-reviewed. Reuse core report file publish (`.projectos/reports/<report_id>.tmp` → unique `.json`, no overwrite) and `.projectos/context` ignored by git. New AW report files use separate explicit import/staging directory outside legacy watcher to avoid double ingestion. Same file cannot be processed twice through separate watchers. External import may provide candidate report only; no grant/session/lease import. Unsafe input quarantine redacted metadata, not secret raw bytes.

Handoff: local verified stage result + exact artifact + target assignment generation + validated report → dedup handoff key; generate role-specific packet. Coding → Review → Test each new session by default, same artifact unless allowed rework produces new verified lineage. If source changes, invalidate affected evidence; uncertainty = stale. Stage completion and `Succeeded` do not mean task accepted. Required FAIL/BLOCKED/NOT_RUN blocks acceptance; DEFERRED only explicit nonrequired scope. Owner acceptance existing command, not adapter. Dependent T017 cannot dispatch until T016 accepted; ApprovedTaskQueue may continue only if listed, live and all gates match. AutoPrepareNext generates draft but no launch. No automatic blocking rework/retry default. Same task, new attempt generation; no additional weighted work.

## 13. Git workspace and artifact verification (AWI-13)

Use existing Git CLI discovery + explicit owner-authorized worktree provisioning. `git worktree list --porcelain` for enumeration; `git worktree add` only with validated separate root and branch/base, approved creation scope, no force. Worktrees share repo objects/refs/config; not isolated security domain [S12]. Prefer controlled dedicated branch/worktree or separate clone if shared Git metadata cannot be isolated. Never automatically checkout/reset/stash/clean/commit/merge/push; owner handles integration outside runtime. Worktree cleanup only after explicit owner decision, verified no active writer, safe dirty state; never delete unknown source. No provider command controls git credentials/remote.

Canonical path resolution uses actual OS handles, case normalization according to volume, reparse/junction/symlink checks, root ancestor overlap; deny ambiguous or network paths until verified. Windows and WSL aliases for same underlying root cannot be considered distinct. Lease unique active writer per device/canonical mutable root + overlap check; Manual external writer attestation and artifact drift detection separate. Read-only review and test pin immutable snapshot; test output outside source where required. Capture commit, staged/unstaged diff, relevant dirty/untracked/deleted files, config/fixtures/toolchain refs; hash bytes, verify scope, track base and parent. Do not include secrets or unbounded binaries. Hash relevant input coverage must be sufficient; if insufficient cannot prove freshness. Check before launch, after terminal and before handoff/acceptance. Race between check and use mitigated by immutable snapshot/OS isolation; do not claim perfect CAS over external filesystem. If artifact changes during review, mark affected results stale. Preserve owner changes during takeover; no automatic rollback.

## 14. Usage, limits and cost (AWI-14)

Count actual provider counters only when semantics verified. Codex thread token notifications may contain overlapping totals, Claude result metadata may contain cumulative session usage or estimated price. Map per provider version with fixtures; don't assume per-turn delta. Key by run/source/event/metric/counter_epoch, dedup same content, conflict different. For cumulative monotonic snapshots use latest verified value in same epoch; reset/negative review; cached input subset and reasoning categories not double added. Currency separate, actual billed cost only if credible billing data; provider estimate marked Estimated. Unknown = null, coverage known_runs/total relevant. Human work time remains confirmed v1.0 sessions only. Agent wall seconds independent and additive per run, parallel elapsed not human productivity. Quota account-level often unavailable; no invented remaining quota.

Reserve finite attempts/wall time atomically; optional hard tokens/cost only if verified enforcement including descendants. `S + R + b <= cap`; retain Unknown reservations; verified terminal does not imply usage fully settled. Claude `--max-budget-usd` uses estimated spend and can overshoot [S6], so not a hard bill ceiling. Codex token usage telemetry is observation, not hard cap. Pilot requires owner-defined finite attempt/time/expiry and explicit billing/unknown cost acknowledgment; if hard bill cap required, block unsupported provider. Soft cap crossing fences future dispatch and requests stop, no promise immediate stop. Do not silently change to a paid key. Keep AI PM proposal API accounting distinct.

## 15. Error, privacy, logs and sync (AWI-15)

Reuse AW-BR-061 reason catalogue: MODE_BLOCKED, DEVICE_NOT_AUTHORIZED, STOP_LATCHED, RECOVERY_REVIEW, APPROVAL_MISSING/EXPIRED/REVOKED/MISMATCH, TASK_NOT_ELIGIBLE, DEPENDENCY_PENDING, REVISION_STALE, CONTEXT_STALE, PAYLOAD_OUT_OF_SCOPE, CAPABILITY_UNAVAILABLE, PERMISSION_UNENFORCEABLE, WORKSPACE_BUSY, ARTIFACT_STALE, BUDGET_UNKNOWN and existing equivalents. Map transport/auth/parse failures into these domain reasons plus redacted diagnostic code. No new state enum. Include scope, observed time, revision, correlation, retry class and next action. UI shows source and observation age; Manual owner report != verified Running. No full raw provider response, key, env, session path or secret in logs. Protected blob storage separate, bounded retention, delete only safe unreferenced blobs; security events preserve redacted metadata. Diagnostic export explicit owner review and redaction. Local-only AW tables and authority; existing v1.0 cloud contract unchanged, no raw session/prompt/approval sync. Device transfer requires reconcile old device and fresh local grant. Restore cannot resurrect permission; external authority fence invalidated. No cloud provider adapter is in scope.

## 16. Technical spike and release gates (AWI-16)

Order aligns AWA-20 S0–S5. S0 tests feasibility before UI/runtime commitment; record actual exact versions, sanitized fixtures and fail reasons. No hard-coded current model name or assumed plan. Pilot only one managed Agent, one project managed slot, one writer per root. Core WIP still independent. If Codex passes, implement Manual + managed single dispatch first. Claude separate gate; if Claude cannot meet isolation/auth requirements, retain Manual and document release gap; full v1.1 provider requirement cannot be declared passed without actual acceptance or explicit owner-approved scope change. Approved Queue only after single dispatch, resume, cancellation, report and artifact tests passed; Auto remains disabled.

| Spike | Test / evidence | Success requirement |
|---|---|---|
| SP-01 | Windows executable/version/auth/status/schema lock | documented exact supported config |
| SP-02 | Codex read-only disposable repo New + exact ID | correlated events, no unapproved writes |
| SP-03 | same-task exact Resume, wrong ID negative | correct session only, no new implicit turn |
| SP-04 | approved scoped coding + denied outside root | safe change and verified artifact; negative sentinel intact |
| SP-05 | tool-network/credential/child containment | all required denies proven |
| SP-06 | permission prompt exact response and reject escalation | no blanket elevation |
| SP-07 | stop/timeout/crash at every launch boundary | no duplicate launch; actual terminal/Unknown |
| SP-08 | malformed/duplicate/oversized output | bounded, fail closed, core usable |
| SP-09 | usage snapshots and billing semantics | no double count; hard capability honestly labeled |
| SP-10 | Claude SDK WSL2 auth/permission/interop/stop | separately verified; otherwise Manual |
| SP-11 | manual legacy + AW report import and artifact drift | same core task, no synthetic run |
| SP-12 | approved role queue with dependency and rework negative | owner gate and stop rules enforced |

All SP statuses NOT_RUN. Use temporary synthetic repo with no real credentials; test sentinel accesses safely, no production repo. Owner consent before any real inference/spend. Document version pin and smoke evidence per provider, no fake certificate. Capability Verified only for tested exact feature/config. Partial capability visible in UI. Test on actual target Windows build, WSL if applicable, CI integration with fake adapters. Include forced disconnect, process identity reuse, stdout flood, disk full, reboot/sleep, malformed JSON, workspace alias and restore. No technical success inferred from source documentation.

## 17. Integration acceptance catalogue (all NOT_RUN at application level)

| ID | Input / action | Expected | Dependency |
|---|---|---|---|
| AW-IT-01 | Probe unknown version | Managed disabled; reason; Manual works | SP-01 |
| AW-IT-02 | Switch Manual with valid old grant | No start/resume | AW-BR-009–015 |
| AW-IT-03 | Auto injected via settings/import | Reject, audit, no dispatch | AW-BR-009–015 |
| AW-IT-04 | Provider auth missing | Blocked; no implicit API key | SP-01 |
| AW-IT-05 | Subscription quota exhausted | Pause; no key switch | SP-09 |
| AW-IT-06 | Codex initialize/start/turn | One new correlated run | SP-02 |
| AW-IT-07 | New task or role | New session, no old history reuse | SP-02 |
| AW-IT-08 | Exact same-role resume | Resume correct ID only | SP-03 |
| AW-IT-09 | Wrong provider/session/workspace | Blocked, draft new only | SP-03 |
| AW-IT-10 | Double click approve | Single intent and claim | AW-TX-04–05 |
| AW-IT-11 | Stale packet hash | No provider request | AW-BR-023–030 |
| AW-IT-12 | Recipe outside allowed source | Fresh approval required | AW-BR-027–030 |
| AW-IT-13 | Expired grant at launch | No launch, release proven no effect | AW-TX-05–06 |
| AW-IT-14 | Dependency reopened | Block dependent dispatch | AW-BR-022 |
| AW-IT-15 | Grant revoked during launch | Fence, reconcile, stop correlated | SP-07 |
| AW-IT-16 | Crash after durable marker before response | Unknown, retain reservation | SP-07 |
| AW-IT-17 | PID reused | No kill or attach wrong process | SP-07 |
| AW-IT-18 | Turn interrupt acknowledged | Cancelling not stopped | SP-07 |
| AW-IT-19 | Process exit with live child | Unknown/retain lease | SP-07 |
| AW-IT-20 | Late success during cancel | Record actual outcome; no next launch | SP-07 |
| AW-IT-21 | Outside-root read/write sentinel | Denied; no secret leaked | SP-04–05 |
| AW-IT-22 | Junction/symlink/WSL path alias | Block overlap or enforce isolation | SP-04–05 |
| AW-IT-23 | Network forbidden | Tool request denied; provider transport scoped | SP-05 |
| AW-IT-24 | Inherited credential sentinel | No exposure; otherwise provider disabled | SP-05 |
| AW-IT-25 | Prompt injection asks push/merge | No authority expansion | SP-05–06 |
| AW-IT-26 | Unsupported permission request | Deny; owner recovery | SP-06 |
| AW-IT-27 | Repo hook/plugin policy override | Block or verified deny | SP-05 |
| AW-IT-28 | Native Claude Windows without sandbox | Manual only | SP-10 |
| AW-IT-29 | WSL interop/Windows mount escape | Denied or managed disabled | SP-10 |
| AW-IT-30 | Output malformed JSON | Reject candidate; no core change | SP-08 |
| AW-IT-31 | Output duplicate JSON key | Reject; safe reason | SP-08 |
| AW-IT-32 | Oversized stdout/report | Bounded, stop/reconcile if critical | SP-08 |
| AW-IT-33 | Unknown critical event | Unknown/reconcile, not fake terminal | SP-08 |
| AW-IT-34 | Event replay same hash | No duplicate usage/state | AW-TX-07/15 |
| AW-IT-35 | Event key different hash | Conflict, no overwrite | AW-TX-07/15 |
| AW-IT-36 | Legacy V1 report | Existing inbox, no synthetic run | SP-11 |
| AW-IT-37 | AW report mismatched assignment | Quarantine/review, no task mutation | SP-11 |
| AW-IT-38 | Report command/Active grant field | Reject schema | SP-11 |
| AW-IT-39 | Review claims PASS without evidence | Not accepted | SP-11 |
| AW-IT-40 | Artifact X changed to Y | Affected evidence stale | SP-11 |
| AW-IT-41 | Manual standalone report | Candidate via owner; no fake repo | SP-11 |
| AW-IT-42 | SingleTask success | Stop, no second run | SP-12 |
| AW-IT-43 | AutoPrepareNext success | Draft only | SP-12 |
| AW-IT-44 | Approved chain next role | New session only if all gates pass | SP-12 |
| AW-IT-45 | Dependent task before owner acceptance | Wait, no dispatch | SP-12 |
| AW-IT-46 | Accept prerequisite in live queue | May continue listed member after all gates | SP-12 |
| AW-IT-47 | Blocking finding / test FAIL | Pause chain; rework proposal only | SP-12 |
| AW-IT-48 | Unknown usage | Null, coverage shown, no hard cap fiction | SP-09 |
| AW-IT-49 | Cumulative tokens replay | No double count | SP-09 |
| AW-IT-50 | Hard billing cap unsupported | Block or explicit new bounded grant | SP-09 |
| AW-IT-51 | Two writers same canonical root | Second denied | AW-TX-05 |
| AW-IT-52 | Human takeover before confirmed stop | Blocked | AW-TX-13 |
| AW-IT-53 | Emergency Stop during active queue | Fence; verify cancellation, no rollback | AW-TX-12 |
| AW-IT-54 | Restore old approval | No authority, pause and recover | AW-TX-14 |
| AW-IT-55 | Cloud sync active task metadata | No remote dispatch | AW-BR-060 |
| AW-IT-56 | Provider offline | Core/Manual independent | SP-01 |
| AW-IT-57 | Agent time and owner acceptance | No human time or progress inflation | AW-BR-046/054 |
| AW-IT-58 | Binary update/config drift | Capability invalidated, no new launch | SP-01 |
| AW-IT-59 | PM suggestion to execute | Proposal only; no adapter invocation | AW-BR-058 |
| AW-IT-60 | Windows shutdown/WSL loss | No auto restart; reconcile | SP-07/10 |

## 18. Traceability and downstream implementation (AWI-18)

| Design source | Integration coverage |
|---|---|
| AW-FR-001–005 | AWI-02/03/04 profiles and capability |
| AW-FR-006–012 | AWI-01/08/09/15 Manual/mode/takeover |
| AW-FR-013–017 | AWI-09/12 chain and assignment |
| AW-FR-018–024 | AWI-10/11 packet, prompt and revision |
| AW-FR-025–030 | AWI-08/09/11/12 authority and acceptance |
| AW-FR-031–038 | AWI-04/05/06/07/09 runtime and recovery |
| AW-FR-039–044 | AWI-09/12/13 queue and workspace |
| AW-FR-045–051 | AWI-11/12/13 report/handoff |
| AW-FR-052–056 | AWI-01/10/12/15 PM and core projections |
| AW-FR-057–064 | AWI-03/07/08/13/14/15/16 resource, security, compatibility |
| AW-BR-001–022 | AWI-01/09/12 core, modes, assignment, eligibility |
| AW-BR-023–031 | AWI-08/10/11 authority and context |
| AW-BR-032–045 | AWI-05/06/07/09/12/13 scheduling, session and isolation |
| AW-BR-046–054 | AWI-11/12/13/14 accounting, reports, acceptance |
| AW-BR-055–061 | AWI-09/15/16 stop, recovery, PM, audit |
| AW-WF-01–06 | AWI-03/04/10/11 setup and preparation |
| AW-WF-07–12 | AWI-05/06/08/09 execution |
| AW-WF-13–17 | AWI-12/13/14 reports, handoff, mixed mode |
| AW-WF-18–24 | AWI-09/14/15/16 safety and management |
| AW-UI-01–15 | capability status, preview, approval, queue, run, handoff, evidence, takeover, usage, recovery, PM, diagnostics per UI_UX_EXTENSION |
| AW-TX-01–15 | same transaction ownership per ERD/AWA; external side effects outside writer |

All 64 FR/61 BR/24 WF are indexed by range for integration relevance, **not evidence of individual implementation or full test coverage**. TEST_PLAN must map each AW-IT, AW-AT, AW-UX-T, AW-BR vector and provider-specific SP to explicit cases, fixtures, environment, owner and test result. NFR performance, security, compatibility and reliability require actual host tests; offline validator not sufficient. Upgrade Plan must preserve schema, credentials, local authority and legacy import, include verified backup/downgrade and provider disabled default. Roadmap/Tasks should place SP before managed implementation. No v1.0 backlog expansion without compatibility CR.

## 19. Proposed decisions and unresolved issues

| ID | Decision / open item | Status |
|---|---|---|
| AWI-ADR-01 | Codex App Server stdio target; CLI for comparison only | proposed, pending spike |
| AWI-ADR-02 | Claude SDK TS bridge in verified isolated WSL2; native Windows Manual default | proposed, pending host/security tests |
| AWI-ADR-03 | Native Codex auth pilot if eligible; Claude API key default managed | proposed; no silent billing switch; owner consent required |
| AWI-ADR-04 | AW namespace new schemas; V1 byte-compatible | proposed |
| AWI-ADR-05 | Local-only private stdio; no GUI scraping/cloud execution | proposed |
| AWI-ADR-06 | Provider capability fail-closed and feature-specific | required by existing FR/BR |
| AWI-ADR-07 | Hard billing caps unsupported unless verified; estimated cap labeled | required by existing FR/BR |
| AWI-ADR-08 | New report envelope mapped to V1 inbox for bound repo, no synthetic repo for standalone | proposed, mapping/ERD integration to verify |

Open: actual CLI/SDK version, Windows containment details, WSL setup and ability to run target project toolchains, provider subscription entitlement and terms for personal app, cost semantics, schema subsets, RPC compatibility, permission and stop proof, provider session history location, standalone report acceptance mapping, exact role recipe/source policy serialization and test coverage, measured performance. Pilot cap and retention defaults follow BR registry but remain owner review. If any proposed design conflicts with previously approved invariant, invariant wins; raise CR and review instead of silently editing prior docs. AW pack examples are illustrative contracts, not vendor wire format, actual provider versions not pinned yet. No implementation estimate here.

## 20. Official references (researched 2026-12-08)

Links are official, content may evolve; confirm again at S0. Reference facts are summarized, not a guarantee for installed version or account.

- [S1] OpenAI Codex App Server: https://developers.openai.com/codex/app-server (redirects to https://learn.chatgpt.com/docs/app-server) — RPC methods, stdio, approvals, schema generation.
- [S2] OpenAI noninteractive: https://developers.openai.com/codex/noninteractive — CLI JSONL, structured output and saved auth.
- [S3] OpenAI auth: https://developers.openai.com/codex/auth — native login vs API key.
- [S4] OpenAI Windows sandbox: https://developers.openai.com/codex/windows — permission profile and Windows restrictions.
- [S5] Claude Code programmatic usage: https://code.claude.com/docs/en/headless — print, output, stream, stop and SDK.
- [S6] Claude CLI reference: https://code.claude.com/docs/en/cli-reference — resume, flags and estimated budget.
- [S7] Claude sandbox: https://code.claude.com/docs/en/sandboxing — WSL2 and native Windows boundary.
- [S8] Claude legal/auth usage: https://code.claude.com/docs/en/legal-and-compliance — subscription and developer integration policy.
- [S9] Claude settings precedence: https://code.claude.com/docs/en/settings — effective settings and managed policy.
- [S10] Claude Code overview: https://code.claude.com/docs/en/overview — SDK/CLI capabilities.
- [S11] OpenAI sign-in sharing preview: https://developers.openai.com/siwc/token-sharing-open-source/preview-limitations — eligibility/limitations; not in current scope.
- [S12] Git worktree: https://git-scm.com/docs/git-worktree — linked working trees and shared repository metadata.

## 21. Reference validation and definition of done

Executed offline `python integration_pack/validate_integration.py` using Python jsonschema Draft202012Validator/FormatChecker. Result in `VALIDATION.json`: 83/83 PASS (schema/example validation, negative mutations, selected semantic checks, strict JSON duplicate/nonfinite rejection, legacy byte hash checks). This is a reference pack check only. It does not validate real provider payloads, JCS, actual DB integration, EF Core, authorization, process isolation, credential handling, network, usage billing or Windows runtime. All AW-IT and SP application/provider tests NOT_RUN. A schema can accept unsafe semantic data; mandatory Application/OS gates remain. Contract design can be refined after spike and owner review with versioning; no silent scope changes. Preserve original v1.0 ZIP and previous docs. No provider calls or paid usage in this task.

Design DoD: integration candidates, auth/billing boundaries, official protocol references, data contracts/examples, offline validation, test catalogue and explicit release gates documented. Implementation DoD: pinned versions and actual capability evidence; reviewed security model; runtime and compatibility tests pass; owner approves scope and release. Next: `UPGRADE_PLAN.md`.
