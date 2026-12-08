# PROJECT OS — BUSINESS_RULES_DELTA v1.1

**Document revision:** 1.0 Draft | **Product target:** v1.1 | **Status:** design / owner review pending

**Authority:** bổ sung cho `BUSINESS_RULES.md` v1.0; đọc cùng `PRODUCT_REQUIREMENTS_DELTA.md`, `AGENT_WORKSPACE_SPEC.md`, `USER_WORKFLOW_DELTA.md` và ba shared docs. Không thay 56 FR, 78 task, baseline hoặc rule version của v1.0. Nếu phát hiện mâu thuẫn, ghi Change Request (CR), không tự chọn một phiên bản để bypass. IDs AW-BR và AW-BRT độc lập với RULE và BR-T gốc. Các giá trị đề xuất cần owner review trước freeze. Tất cả test vector ứng dụng: NOT_RUN.

## 1. Invariant, thuật ngữ và authority

| ID | Normative rule |
|---|---|
| AW-BR-001 | Một task UUID/core acceptance duy nhất. Assignment, intent, attempt/run, session, artifact, handoff, report, grant và queue là identity khác nhau; không tạo task mới cho mỗi role/run. Không dùng display code Txxx làm identity. |
| AW-BR-002 | Mọi quyết định từ consistent snapshot: as_of_utc, core/workspace revisions, rule_version, config revision, device/epoch, source references. Mutation có expected revision, actor, reason, correlation, audit. Timestamps UTC; human calendar theo core; elapsed dùng monotonic khi có thể, không suy ra elapsed khi thiếu dữ kiện. |
| AW-BR-003 | Owner là authority cho grant, core start/rework/accept, mode change, scope/baseline, permission expansion. AI/agent/report/sync/import chỉ cung cấp proposal/evidence; không có quyền gọi command owner. Runtime chỉ dùng typed request đã được kiểm tra; không chạy command từ report/prompt. |
| AW-BR-004 | Task, Assignment, Intent, Run, Queue, report validation và manual observation có state riêng. Process success ≠ report validity ≠ stage pass ≠ task accepted. Derived view không tự sửa core state. |
| AW-BR-005 | Fail closed với thiếu quyền, version không hỗ trợ, unknown writer, stale mandatory context, budget hard-cap không enforce. Unknown không bằng false/zero/success. Giữ history, source, observed time và reason. Core/Manual vẫn dùng được khi runtime lỗi. |
| AW-BR-006 | Side effect external không ACID cùng SQLite. Persist intent, reserve resources, claim generation trước call; recheck ngay trước side effect. Không tuyên bố exactly-once provider nếu không được chứng minh. Không blind retry khi launch uncertain. |
| AW-BR-007 | Approval không sync; local device, epoch, grant revision và explicit enable là bắt buộc. Restart/restore/import/mode change/notification click không tự cấp quyền, không auto launch. |
| AW-BR-008 | Không đưa Auto vào UI hoặc runtime v1.1. Reject Auto/unknown config qua mọi input path; invalid persisted state quarantine và chặn runtime. Không tự fallback sang SemiAuto. |

**Terms:** `Managed` = app khởi chạy bằng adapter đã xác minh; `Manual` = owner quản lý external session, app không sở hữu process. `Dispatch` = một authorized attempt để start/resume; interactive response trong cùng active run không phải new dispatch nhưng phải validate quyền. `Role chain` = DAG/list hữu hạn của stage có artifact prerequisites; `Queue` = tập intent có thứ tự và authority cụ thể. `Grant` = approval record có binding. `Lease` = reservation writer phối hợp nội bộ, không phải OS security boundary. `Artifact pin` = identity đầy đủ của source/inputs đã review. `Evidence` có provenance và verification. `Core` = v1.0 domain/application.

## 2. Registry cấu hình và giới hạn

Các default dưới đây là proposal triển khai pilot, không phải giá trị owner đã chốt. Không áp dụng vào rule registry v1.0. Số chính sách phải có version; thay đổi material audit, invalidate affected pending grants. Runtime capability hard limits luôn có thể thu hẹp authority; không có override nào mở rộng quyền ngầm.

| Key | Default đề xuất | Validation / unit | Scope |
|---|---|---|---|
| ExecutionMode | Manual | Manual, SemiAuto; Inherit chỉ project/task; Auto rejected | Global/project/task |
| DispatchPolicy | SingleTask | SingleTask, AutoPrepareNext, ApprovedTaskQueue; Inherit ở cấp con | Global/project/task |
| SessionStrategy | Recommended | Recommended, New, PreferResume; Inherit ở cấp con; không bypass binding | Global/project/task |
| ManagedEnabled | false | explicit local owner enable sau capability verification | Device |
| DispatchDevice | none until designated | một designated device theo policy; không coi là distributed lock | Owner/device |
| MaxGlobalActiveRuns | 1 pilot | positive integer; >1 cần owner + isolation/concurrency test | Device |
| MaxProjectActiveRuns | 1 pilot | positive integer ≤ global safety cap | Project |
| MaxMutableWriters | 1 | invariant, không override theo từng canonical workspace | Workspace |
| SingleGrantMaxDispatches | 1 | exactly 1 logical dispatch, gồm start hoặc resume; retry launch giới hạn riêng | Grant |
| MaxAutomaticRework | 0 | nonnegative; sau blocking failure phải owner recovery review kể cả nếu grant còn lượt | Grant |
| MaxPreEffectRetries | 0 pilot | bounded integer; chỉ chứng minh chưa external effect; mỗi attempt audit | Grant |
| MaxQueueEntries | 20 đề xuất | positive integer, exact finite allowlist; no dynamic append | Device/queue |
| MaxAttempts | owner chọn hữu hạn | integer ≥1, gồm mọi launch attempt đã reserve, kể cả uncertain | Grant/queue |
| GrantExpiry | owner chọn bắt buộc | UTC instant > now; exclusive; không auto renew | Grant |
| PerRunWallLimit | owner chọn bắt buộc | positive integer seconds; timer stop request, không bảo đảm provider dừng tức thì | Grant/run |
| TotalWallBudget | owner chọn hữu hạn | positive integer seconds, sum agent elapsed, không union | Grant/queue |
| StopGrace | 15s đề xuất | positive seconds, sau đó verify/escalate only owned process | Adapter/device |
| ObservationStale | 60s đề xuất | seconds; chỉ áp dụng khi capability có heartbeat/observable liveness contract | Adapter |
| ClaimTimeout | 30s đề xuất | seconds; worker claim expiry không chứng minh process đã stop | Device |
| PacketMaxBytes | 256 KiB đề xuất | UTF-8 serialized bytes; mandatory fields không truncate | Device/grant |
| ReportMaxBytes | 1 MiB | giữ cap v1.0 cho file report; override chỉ thu hẹp | Integration |
| LogMaxPerRun | 10 MiB đề xuất | bounded redacted log; truncate có marker, giữ critical summary/evidence | Device |
| Token/CostCaps | optional; không default thành 0 | integer tokens, decimal currency; hard vs soft; Unknown distinct | Grant |
| Network/Tools/Write | deny unless allowlisted | typed least-privilege, enforcement verified; review read-only default | Grant |

AW-BR-009 — Config mutation atomic với audit + affected generation bump; tăng giới hạn không tự sửa grant đã duyệt. Giảm limit dưới active reservations: không kill tùy tiện; block new work, show over-limit và áp dụng stop policy. Max wall/expiry/attempt không được để null cho managed grant. Capability TTL, retention, actual safe timeout/caps và OS enforcement cần provider spike + owner chốt; numeric defaults không phải benchmark. Unsupported timing observability không tạo fake heartbeat.

## 3. Mode resolution và switching

AW-BR-010 — Resolve riêng mode, policy, strategy: task explicit > project explicit > global. Inherit = không có override, global không Inherit. Giá trị tại level quyết định phải valid; invalid effective value → MODE_BLOCKED. Invalid import/command không được persist; invalid legacy global environment block managed cả khi task override valid. Invalid parent không ảnh hưởng descendant có explicit valid override nếu môi trường global vẫn valid và không có safety conflict. UI hiện provenance. Giới hạn thực thi = giao của caps/permissions từ safety, device, grant, project, profile và task, không phải lấy override lớn nhất.

```text
resolve(field, task, project, global):
    if global.environment_invalid: return Blocked
    for level in [task, project, global]:
        if level[field] == Inherit and level != global: continue
        if level[field] not in allowed(field): return Blocked(level)
        return (level[field], level)
    return Blocked
```

| ID | Event | Effect bắt buộc |
|---|---|---|
| AW-BR-011 | Manual effective | Runtime Start/Resume/interactive execution không được gọi cho intent mới; copy/export/import report được phép. Manual observation source riêng; không tạo synthetic managed run. |
| AW-BR-012 | Manual → SemiAuto | Draft only. Không tái kích hoạt grant cũ; fresh explicit grant. Không tự launch khi đổi global/project/task. |
| AW-BR-013 | SemiAuto → Manual | Fence affected new intents; pause queue entries; invalidate pending launch authority theo mode generation. Active run có thể finish under pinned authority nếu owner chọn và authority vẫn valid; nếu takeover same root cần xác minh stop trước. Không grant new scope hoặc resume. |
| AW-BR-014 | Mode change cùng launch claim | Serialize intent claim/mode generation; recheck ngay trước external call. Nếu race không chứng minh no-effect: NeedsReconciliation, request correlated stop khi cần; giữ reservations. |
| AW-BR-015 | Parent config changed / role profile changed | Chỉ descendants effective change bị invalidation; không rewrite history. Profile archive chặn new assignment/dispatch, giữ history; active run không tự mở rộng, owner chọn safe finish/stop. Auto attempt rejected + audit. |

## 4. Profile, role, assignment và chain

AW-BR-016 — Profile revision immutable after binding; model preference không bảo đảm model actual. Capability snapshot gồm adapter/version, auth, start/resume/observe/stop, enforceable permissions, usage, tested OS, observed time, expiry. Missing capability = unsupported/unknown, not available. Chỉ credential reference; không copy key vào packet. Profile không chứa executable arbitrary command.

| Role | Default permitted purpose | Default denied |
|---|---|---|
| PM | Read approved facts, structured proposal | Launch, accept, mutate scope |
| Coding | Approved path writes + approved test | Merge/push/deploy, permission expansion |
| Review | Read pinned artifact, findings | Source writes |
| Test | Read artifact, approved isolated test/build writes | Production data, modifying reviewed source |
| Architecture | Read and propose architecture | Unapproved implementation/design change |
| Documentation | Approved documentation writes | Product code unless separately approved |

AW-BR-017 — Chain is versioned finite ordered stages, each stage has role, allowed profile revision(s), prerequisite stage IDs, evidence requirements and artifact input/output rules. Reject cycle/self-edge/unknown stage. Coding-only allowed only if owner-approved required evidence still satisfied; Review/Test-only needs valid pinned artifact. Cannot drop mandatory stage/AC just to pass. Rework creates new attempt/linked stage generation on same task, not cyclic dependency or duplicate weighted work.

AW-BR-018 — Assignment transitions (all unlisted transitions denied; same-state duplicate event idempotent, metadata update via versioned command):

| From | To | Guard / effect |
|---|---|---|
| Draft | AwaitingApproval / Cancelled | Valid identity, proposed stage; owner cancel |
| AwaitingApproval | Assigned / Cancelled / Blocked | Explicit owner grant or Manual assignment; deny if blockers |
| Assigned | Active | Verified managed start or owner-recorded Manual observation, core rules independently satisfied |
| Assigned | Blocked / Cancelled | Gate fails or owner cancels before start |
| Active | AwaitingReview | Report/evidence candidate, or verified terminal with missing report (flag missing) |
| Active | Blocked | Unknown run, interruption, dependency invalidation, permission issue |
| AwaitingReview | Closed / ReworkRequired / Blocked | Stage reviewed outcome; blocking finding; unresolved evidence |
| ReworkRequired / Blocked | AwaitingApproval / Cancelled | Owner resolves/reviews; fresh or still-covered bounded authority; no active unknown writer |
| Active / AwaitingReview | Cancelled | Owner explicitly cancels assignment after managed run terminal/reconciled and no writer; retain evidence |

Closed/Cancelled terminal for that assignment; reassign creates linked new assignment, old history preserved. Stage outcome independent: Pending, Completed, Rejected, Failed, Superseded, Cancelled; Closed may have failed outcome and is not equivalent to task acceptance. Owner may close administrative assignment only when no active/unknown writer. A rejected stage cannot satisfy chain prerequisite. Manual observation states NotStarted, ReportedActive, ReportReceived, Unknown; source owner/report, observed_at; no direct Managed state mutation.

## 5. PM selection, eligibility và core lifecycle

AW-BR-019 — Deterministic PM candidate selection reuses v1.0 priority tiers/score/tie-break, eligibility and coverage; no replacement priority formula. Candidate includes task UUID, stage, core/input revisions, reason, missing prerequisites, effective mode and action type. Selection never mutates task or starts agent. Order decision classes per affected task: security/recovery/conflict → dependency/clarity unblock → review/rework → acceptance → next eligible stage or task; unrelated eligible work still ranked by core priority. Owner override may reorder proposal, not bypass gates or approved queue ordering.

AW-BR-020 — Coding/new implementation requires project Active; executable leaf, task Ready or legitimate InProgress continuation, clarity mandatory checks, actual valid prerequisite acceptance, core WIP; Backlog/Blocked/Cancelled/Done not execution eligible (reopen/resolve through core first). Review/Test of existing artifact may operate on InProgress/InReview with appropriate owner-approved stage and valid dependency/evidence gates; no disguised coding. Clarify/Unblock actions distinct and no coding rights. Paused/Archived project has no new managed execution until allowed core state.

AW-BR-021 — Owner approves explicit core start for Ready task as part of managed dispatch request (or separate core command); reserve WIP and validate in same local application transaction before external launch. If launch fails, record failure/recovery and core state honestly; no automatic rollback to Ready if work may have occurred. Existing InProgress resume does not add WIP count. Rework from InReview requires owner-authorized core transition; stage rework proposal alone not transition. Core WIP cap (2 leaf InProgress default in v1.0) separate from run concurrency. Owner acceptance only core command; assignment close cannot affect progress.

AW-BR-022 — Dependency reopen/invalidation immediately blocks dependent new work and invalidates affected pending intents; active runs flagged and paused for follow-up, default request stop if prerequisite authority materially invalid; historical accepted tasks retain core acceptance_review_required semantics. Do not mark Cancelled prerequisite satisfied. Recheck milestone acceptance edge via core. No new execution while prerequisite invalid even if report says PASS.

## 6. Context, prompt, source revision và artifact

AW-BR-023 — Mandatory packet: task/project UUID + revisions, role/stage, objective, scope/out-of-scope, input/output, AC, prerequisites with evidence refs, estimate/next action, applicable rule/test refs, approved workspace/permissions, source provenance and current artifact/checkpoint (or explicit not applicable). Unknown required fact blocks managed launch. Pending checkpoint/AI proposal separately labeled, not confirmed. Manual can export incomplete draft labeled NOT_READY, never imply eligibility.

AW-BR-024 — Deterministic selection priority: mandatory constraints and evidence → relevant task/role references → verified checkpoint/handoff → optional supporting excerpts. Dedup exact source/revision/span; no full repo/chat by default. Exclude secrets and paths outside approved root; redaction before preview/hash; user edits produce new revision. Source ref records document/path, revision/hash, span, source type and selection reason. Stable ordering, template revision + renderer version, same approved input produces same canonical packet/prompt. Hash exact transmitted UTF-8 bytes (normalization and canonical JSON per integration contract; raw bytes hash distinct). No silent truncation of mandatory AC or dependencies. If mandatory exceeds cap, block; optional removal shown and re-preview.

AW-BR-025 — Freshness check against current core task/AC/dependency/plan, selected source refs, role/profile/template and workspace artifact. Unrelated changed file may remain valid only if provably outside all bindings and relevant scope; uncertain drift blocks. Time age alone does not prove stale/valid. Preserve original approved packet, never overwrite hash. Explicit owner edit invalidates exact grant. Runtime input may include approved envelope transport metadata only; no unapproved prompt suffix.

AW-BR-026 — Artifact identity uses repo/workspace/device context and immutable commit or verified snapshot plus complete relevant dirty/untracked manifest, hashes and base; HEAD alone insufficient for dirty worktree. Review/Test uses same pinned source and relevant inputs (fixtures, config, toolchain refs where required). Detect source change during review/test; affected evidence stale, if cannot prove unaffected treat stale. No silent checkout/stash/reset/clean/commit/merge. Artifact lineage cannot be asserted solely from agent text.

AW-BR-027 — Packet recipe for downstream role may be approved before artifact exists only if exact task/stage/order, template/renderer revisions, required fields, source allowlist, permitted predecessor artifact lineage, destination, permissions, caps and freshness conditions fixed. Material owner changes/new data category/source outside recipe → fresh preview approval. Recipe is not arbitrary agent-generated prompt. Validate actual derived bytes and log hash at claim.

## 7. Approval rules

AW-BR-028 — Grant has owner identity, local device and epoch, grant ID/revision, scope type SingleIntent/RoleChain/ExplicitQueue, exact allowed task/core revisions, stage/role/profile/model constraints, workspace identity, permissions/allowed data destination, exact packet/prompt hashes OR bounded recipe, session strategy/binding, cap values, expiry, stop policy and audit consent. Grant states Draft, Active, Revoked, Expired, Exhausted, Invalidated (terminal except Draft→Active; derived expiration effective at now >= expiry even if status job not run). New authority is new grant/revision with explicit owner confirmation, not mutation of old grant. Expiry no grace for new starts.

AW-BR-029 — Preview before approve: exact prompt or recipe, artifact, selected source set, read/write/test paths, network/tool permissions and destinations, expected report, cost basis/unknown, hard/soft enforcement, run time, attempts, expiry, chain/queue order and stop limits. No blanket project-wide authorization. Approval transaction dedup command ID + payload hash; same ID same payload returns existing result, same ID different hash conflict. Approval can authorize core start/rework explicitly in envelope but not task acceptance.

AW-BR-030 — Immediately before each launch/resume verify: grant Active; now < expiry; local epoch/device matches; no revocation/stop; intent member exact binding or valid recipe; role/capability/permission; task eligible; artifact freshness; budgets; resource claim. Validate at claim and before external effect. Return reason list, no launch if any false/unknown. If provider requires extra permission: deny by default; supported interactive prompt may be presented to owner; explicit response only for exact request within verified boundary, otherwise stop and fresh grant. No auto-answer from AI or report.

AW-BR-031 — Revoke/expire/invalidate fences new starts/resumes immediately; active run notify and request stop on revoke, expiry or invalidated permission/security scope by conservative pilot policy. If merely a mode switch with existing valid grant use AW-BR-013. A late result must be recorded honestly without reopening authority. Grant invalidation cannot release writer or budget before verified reconciliation; no rollback of source automatically. Completion/exhaustion of reserved attempt count blocks new dispatch, does not cancel already-authorized in-flight run solely for consuming its slot.

## 8. Queue and dispatch state machines

AW-BR-032 — Policies:

| Policy | After terminal + valid reviewed stage report | Task boundary |
|---|---|---|
| SingleTask | Stop after one dispatch, no second role/session launch | Owner decision |
| AutoPrepareNext | Prepare draft next stage/task, never launch without fresh grant | May prepare dependency-waiting draft |
| ApprovedTaskQueue | Next listed item only if all gates and authority pass | Wait owner acceptance where required; independent item only if approved order/policy permits |

SingleTask means one dispatch, not all roles. Bounded role chain may use ApprovedTaskQueue. Manual ignores runtime policy, retains checklist. Queue never inserts/reorders automatically. Rework always recovery review before retry after blocking finding; new attempts must fit grant and stage scope. Queue completion doesn't accept task.

AW-BR-033 — Queue state machine (unlisted transitions denied):

| From | To | Guard |
|---|---|---|
| Draft | Approved / Cancelled | Owner grant / owner cancel |
| Approved | Active / Paused / Blocked / Cancelled | Explicit run/continue; gates; stop or revoke |
| Active | Paused / Blocked / Completed / Cancelled | Owner pause/restart/failure/gate; all items resolved; owner cancel with active runs handled separately |
| Paused / Blocked | Active / Cancelled | Explicit recovery/continuation, except normal dependency wait may resume after owner acceptance within live approved queue and no recovery latch; revalidate all |

Completed/Cancelled terminal; new queue for new scope. Model `pause_reason` distinguishes DependencyWait (may auto-continue after owner acceptance) from Recovery, UserPause, Failure, Security, Budget, Revoke, Stop (explicit recovery required). Never auto resume on restart/reset/restore. Queue cancel blocks new dispatch; active runs retain independent state, request stop if user chose; UI cannot claim all stopped until verified.

AW-BR-034 — Intent transition matrix:

| From | To | Guard |
|---|---|---|
| Draft | AwaitingApproval / Cancelled | Packet ready / owner cancel |
| AwaitingApproval | Queued / Blocked / Cancelled | Grant committed and membership validated / failure |
| Queued | Claimed / Paused / Blocked / Cancelled | Atomic gate & reservations / policy / owner cancel |
| Claimed | Launching / Paused / Blocked / Cancelled / NeedsReconciliation | Pre-effect check; pause/cancel only proven no effect; uncertainty preserves reservations |
| Launching | Dispatched / NeedsReconciliation / Blocked | Verified external start / uncertain / verified no effect |
| Dispatched | Finished / NeedsReconciliation | Verified terminal + outcome recorded / lost outcome |
| Paused / Blocked | Queued / Cancelled | Explicit valid continuation (dependency wait exception), no prior possible external effect |
| NeedsReconciliation | Dispatched / Finished / Blocked / Cancelled | Verified live/terminal/no-effect respectively; no blind retry |

Finished/Cancelled terminal. After proven no-effect failure, retry via new attempt generation only when bounded authority and retry policy allow; no second dispatch on same successful intent. Intent records stage outcome separately; Finished with failed process/report is allowed but does not satisfy chain. Claim generation and idempotency key unique (device, intent, attempt); duplicate messages do not reserve twice.

AW-BR-035 — Scheduler scans explicit ordered entries, deterministic stable order, one local writer transaction per claim. Head blocked: stop related chain; skip only unrelated independent item if owner approved skip policy and no global/security/resource conflict. No starvation-driven scope expansion. Priorities may propose revised queue, not change existing order. Every item revalidates just before call. A waiting dependency can be visible draft/queued-blocked, never launch before actual acceptance. At most one worker holds current claim generation.

## 9. Launch sequence, race and recovery

AW-BR-036 — Durable sequence:

```text
1  read consistent state + validate owner grant and current candidate
2  transaction: revalidate revisions, dedup, reserve attempt/time/budget/WIP,
   claim workspace and persist intent+attempt(Starting)+audit; commit
3  outside writer: probe volatile capability/artifact/lease; check stop and epoch
4  transaction: persist Launching marker + correlation before external request
5  recheck local fence immediately before call; invoke typed adapter
6  persist verified session/process identity and observation, or Unknown
7  reconcile terminal + report + release confirmed reservations; notify owner
8  compute next eligible draft/authorized item; repeat all gates, never reuse claim
```

External process cannot be atomically fenced by SQLite alone. Coordinator serializes local launch vs stop/config commands; no long-running provider wait in writer transaction. If stop occurs after last check but before provider call returns, mark uncertain/request correlated stop, retain lease; do not claim no process started. Gate checks for paths and permissions require real OS/provider enforcement, not string validation alone. No retry of network timeout after request without authoritative no-effect proof.

AW-BR-037 — Crash recovery:

| Boundary | Recovery |
|---|---|
| Before grant commit | No authority; no launch |
| Grant committed, unclaimed | Pause at startup; explicit continue and revalidate |
| Claim persisted, no launch marker | Prove no-effect from protocol/worker state; release only after verification; explicit recovery |
| Launch marker, provider response absent | NeedsReconciliation, run Unknown; retain attempt/writer/budget; no automatic retry |
| PID/session saved, app crash | Reattach observation only if verified correlation and ownership, no start/resume |
| Terminal observed before report commit | Reconcile terminal event idempotently; missing report blocks chain |
| During cancellation | Reconcile; Cancelling/Unknown until actual terminal verified |
| During handoff | Rebuild draft from committed evidence, no startup auto launch |

PID reuse check requires creation time and ownership/correlation, not PID alone; no kill arbitrary process. Provider idempotency only if tested and contract supported. Claim timeout/worker loss ≠ process stop. Verified no-effect can release writer after checks; unknown spend remains reserved separately. Restore/backup must start with dispatch disabled/recovery fence even if DB shows queue Active.

## 10. Session and run lifecycle

AW-BR-038 — New session for new task or role by default; explicit Resume only same project/task/role/provider/device/workspace and valid session identity, context/approval and supported capability. Same-role rework may Resume; if unavailable, draft New from confirmed checkpoint + current evidence. Fallback execution requires explicit grant or valid recipe. New session is not necessarily vendor GUI history; no scraping or GUI automation. Interactive permission response continues same run only if supported and approved; cannot bypass expiry/stop/mode restrictions.

AW-BR-039 — Run states and transition guards (unlisted denied; late terminal during Cancelling records actual outcome):

| From | To | Guard |
|---|---|---|
| Starting | Running / WaitingOwner | Verified provider/process observation |
| Starting | Failed / Cancelled / Interrupted | Verified outcome/no start; not guessed |
| Starting | Unknown / Cancelling | Uncertain launch / correlated stop request |
| Running | WaitingOwner / Cancelling / Unknown | Verified request / stop request / observation loss |
| WaitingOwner | Running / Cancelling / Unknown | Valid owner response under current authority / stop / observation loss |
| Running / WaitingOwner / Starting / Cancelling / Unknown | Succeeded / Failed / Cancelled / Interrupted | Verified terminal outcome + identity; Interrupted only if no live process remains |
| Cancelling | Unknown / Running / WaitingOwner | Stop uncertain / verified still live; keep stop intent, retry only within safe policy |
| Unknown | Running / WaitingOwner / Cancelling | Reconcile verified live / correlated stop |

Terminal immutable as history; conflicting terminal evidence quarantined and flagged, not overwritten; separate resolution record. Verified success requires execution result, not report text. Exit 0 alone may indicate transport/process success but not report/test/task success. Missing/unobservable provider heartbeat cannot be synthesized. Track event identity, observed UTC, provider timestamp if available, source, sequence if supported. Dedup by event identity/hash; older events do not regress terminal state; out-of-order ambiguous events require reconciliation. A cancelled IO wait is not process cancelled.

AW-BR-040 — Stop request starts Cancelling when correlated run can be controlled; stop grace timer prompts verification/allowed escalation only on owned process tree. If cannot confirm, Unknown, keep writer. No claim Windows Job Object alone stops remote calls; adapter contract must prove relevant side effects ended. Verified terminal and writer safe are separate checks. WaitingOwner not proof process suspended. UI shows last observation time/source and stale flag.

## 11. Workspace isolation, concurrency and takeover

AW-BR-041 — Canonical workspace identity includes repo UUID, device, resolved root/worktree/branch, base artifact, dirty manifest, allowed roots and path identity. Case aliases, junctions, symlinks, reparse points and traversal validated using platform semantics; ambiguous root blocks. Cooperative writer lease unique per canonical mutable root; not global OS lock. External Manual writer attestation separate; if owner editing or unknown, managed writer denied until safe handover. Separate worktree does not authorize filesystem/network access. Review read-only pinned snapshot; test writes confined to approved isolated build/test scope.

AW-BR-042 — Count active/reserved managed attempts globally and per project including Starting, Running, WaitingOwner, Cancelling, Unknown and unlaunched claimed reservations. Count each attempt once by ID. Exclude terminal only after verified release (writer and count may remain held during reconciliation). Under transaction require `active_global + 1 <= effective_global_cap` and `active_project + 1 <= effective_project_cap` and writer available. Read-only stage still consumes managed slot; if mutable writer policy applies it also reserves lease. Concurrent isolated runs only after capability verification and owner approval. Human WIP via core independently; one human primary session/device unchanged.

AW-BR-043 — Dirty worktree: show baseline and diff; owner explicitly approve preservation and exact allowed write scope or choose isolated root. Detect drift before launch/handoff, block if unapproved. No automatic merge/push/checkout/reset/stash/clean; production deployment out of runtime scope. No auto cleanup of unknown workspace or external edits. Merge decision owner outside orchestrator.

AW-BR-044 — Human takeover: block new affected intents; choose finish or stop existing run; verify stop/terminal + writer release, collect preserved partial diff/report and provenance; confirmed core checkpoint requires owner review. External Manual writer release owner attestation + current workspace checks (not managed telemetry). Only then owner writes same root. Return to SemiAuto requires revalidation and new approval, no session transfer assumption. Independent workspace can continue only if safe and approved.

AW-BR-045 — Device transfer requires old dispatch disabled/reconciled and workspace writer safe, new local enable/epoch/grant. Offline unreachable old device blocks affected takeover; no distributed lock claim or auto failover. Separate independent workload only after verified isolation + explicit owner decision. Sync/restore metadata never execution authority; no remote process stop guarantee. Device revocation in cloud not proof local process ended.

## 12. Usage, reservations and budget arithmetic

AW-BR-046 — Human time from confirmed core segments only. Agent wall time per verified attempt = monotonic elapsed when available, otherwise reliable end-start UTC with provenance; invalid/missing timestamps -> Unknown/partial. Sum agent elapsed across runs (parallel runs additive), display wall span separately if desired. Never credit agent elapsed to human capacity, forecast velocity or accepted weight. Owner coordination time subset of human confirmed time, no double counting. PM inference usage distinct from execution usage.

AW-BR-047 — Usage event keyed by run/provider event ID + source/hash. Incremental events sum only unique deltas; cumulative snapshots take latest verified nondecreasing counter within same counter epoch; reset/negative/conflict review, not subtract or double count. Do not sum overlapping token categories (e.g. cached input subset). Actual, Estimated, Unknown types; cost decimal + currency + price basis/version if calculated; no currency mixing without explicit conversion provenance. Known subtotal + unknown count + coverage `known_runs/total_relevant_runs`, empty coverage Unknown. Subscription name not evidence API access/remaining quota/zero cost.

AW-BR-048 — Per budget dimension d (attempts, wall seconds, optional verified hard tokens/cost) maintain committed known spend S_d and outstanding reservations R_d for not fully reconciled attempts. Claim prospective bound b_d >0 (for an enabled finite dimension), atomic `S_d + sum(R_d) + b_d <= cap_d`; equality allowed. Each reservation keyed attempt/dimension; measured spend moves from reserved to committed without double-counting. If actual > reserved, record real spend, overrun, fence new launches and stop per policy; do not clamp actual. For attempts b=1 charged upon claim (even uncertain/no-effect failure; conservative pilot counts all actual attempts). Duplicate claim no charge. For wall reserve per-run maximum, actual elapsed may exceed after stop request; cap is dispatch bound not guarantee. Terminal known actual releases unused amount only after verified reconciliation; unknown actual retains conservative full bound or unknown-spend block, never assumes unused. Exact accounting implementation may store consumed + remaining reservation; same invariant. If required total cannot be bounded/enforced, hard-budget launch denied. All dimensions and concurrency must pass together.

AW-BR-049 — Hard token/cost caps only when provider/adapter verified enforcement across child tools/calls; estimate or polling cannot guarantee hard ceiling. Unsupported hard cap -> BUDGET_UNKNOWN/PERMISSION_UNENFORCEABLE, block. Owner may create separate bounded single-run/time/attempt grant with explicit soft estimate and risk if permitted, not quietly downgrade original hard cap. Soft cap crossing fences future dispatch, requests stop per configured policy, shows possible further usage. Unknown spend blocks further budget-dependent launches until reconciled/explicit new safe authority; never convert Unknown to zero. Wall cap requests stop using monotonic timer; if app sleeping/restarted and elapsed uncertain pause/reconcile. Approval expiry checked using UTC; rollback/invalid clock blocks new dispatch until trusted time resolved.

**Worked example (illustrative, not a default):** grant wall budget 120 min, spent 30, active reservation 50, next proposed 40 -> 120 allowed if other caps pass. Proposed 41 -> 121 denied. If first run terminal actual 35 min, after reconciliation spent=65, remaining reservation=0 (assuming no next claim yet), available=55. If actual unknown, keep 50 reserved and show uncertain; do not report remaining 90. Two simultaneous claim attempts cannot both spend the same 40-minute availability because the writer transaction serializes reservation.

## 13. Report, handoff and evidence validation

AW-BR-050 — Reuse v1.0 inbox/dedup key (project_id, report_id) with raw/canonical hash per existing integration. Same ID/hash -> idempotent; same ID/different hash -> conflict quarantine, never overwrite. Validate version/schema, size, scope and path, task/project/revision consistency, stage/run refs if provided, packet/artifact pin and evidence. V1 report missing assignment/run accepted as legacy review candidate; no invented managed run. Untrusted report can't launch commands, mutate grants or core state. Validation states Received, Validated, Invalid, Conflict, Stale, NeedsReview; validation success not evidence PASS.

AW-BR-051 — Coding handoff requires verified changed files/artifact pin, changes/decisions, tests/results, unresolved work, blockers, next action and evidence refs. Review needs exact input artifact, AC and diff; outputs severity, findings, evidence and rework suggestions. Test requires exact artifact, fixture/env/command refs and actual result PASS/FAIL/BLOCKED/NOT_RUN (DEFERRED only explicit non-required scope). Missing/unverified output cannot auto progress chain; no known blocking finding or required fail tolerated. A reported PASS not verified until required evidence checked. Role stage Closed/Completed only after required validation/review. For preapproved role chain, deterministic stage gate may record validated outcome under existing policy; owner acceptance still separate.

AW-BR-052 — Handoff identity stage predecessor + attempt + artifact + target stage generation; dedup idempotently. Verify predecessor outcome valid, artifact lineage, required AC/role rules, no stale/known fail, next grant recipe covers actual payload. If review/test on X then source changes to Y, relevant evidence stale; require re-review/retest unless scope unaffected demonstrably and owner review accepts evidence applicability. Never claim X evidence proves Y by default. No silent overwrite of historical review/test.

AW-BR-053 — Rework: any blocking finding/mandatory FAIL/invalid report pauses related chain; propose same task/next action and bounded attempt, record reason, impact, artifact and evidence invalidation. Default zero automatic rework after blocking failure, owner recovery review required. Resume only AW-BR-038; new or still-covered grant must satisfy current bounds; no infinite retry or automatic dropping of failing AC. Core InReview→InProgress via owner-authorized command. If cap exhausted, block and owner choose fresh scope/grant/manual; no repeated work counted as earned weight.

AW-BR-054 — Acceptance package aggregates source refs, exact artifact, role outcomes, AC coverage, tests, conflicting findings, mandatory missing evidence and confirmed/pending checkpoint separately. Missing/known fail/stale evidence cannot be hidden by summary. Core RULE-020–030 acceptance remains owner-only with mandatory AC evidence or permissible attestation and reason, no known fail; attestation cannot manufacture missing required role/test evidence under current approved chain. Owner acceptance uses expected current task/artifact revision; concurrent drift denies accept. Task acceptance increments weighted scope once under core. Reopen invalidates applicable current acceptance and downstream execution gate, history immutable.

## 14. Stop precedence, failure handling and recovery commands

AW-BR-055 — For new launch gate reason priority (all reasons retained): global stop/recovery/device/invalid mode → security/permission → uncertain writer/launch → approval invalid/expired → core eligibility/dependency/revision → context/artifact → capability/auth → resource/budget/queue. No reason priority allows bypass. On emergency stop persist local latch + epoch fence before cancel requests; block all local managed starts/resumes and pending continuation. Pause queue alone blocks new claims but not necessarily active run; explicit cancel/revoke applies scoped stop. Manual external sessions cannot be cancelled by app; clearly indicate uncontrolled.

AW-BR-056 — Stop scope:

| Trigger | New dispatch | Active work / recovery |
|---|---|---|
| Emergency Stop, recovery latch, wrong device | All local blocked | Emergency Stop requests verified correlated stop; restart only observe/reconcile; wrong device never launch |
| Permission escalation/security uncertainty | Affected intent, global if boundary uncertain | Deny, stop affected safely, review |
| Unknown launch/writer | Workspace/dependents; global if no isolation | Retain lease, reconcile |
| Dependency invalid / revision drift | Affected task/descendants | Alert, request safe stop if authority materially invalid; revalidate |
| Test fail/missing report | Affected chain | No automatic rework; review |
| Budget/expiry/revoke | Grant/queue | Stop per AW-BR-031/049; retain unknown budget |
| Provider offline | Provider-scoped | Core/Manual usable; reconcile active |
| User pause | Affected queue | Existing run may finish if authority valid |

AW-BR-057 — Reset Emergency Stop requires owner, verified/reconciled affected ownership or explicit safe isolation, no unresolved security incident in target scope. Reset clears latch only; queue remains paused until explicit continuation and new grant if epoch invalidated. Recovery command requires evidence and expected revision; cannot manually set Unknown→Cancelled just to release writer. If cannot prove safe stop, retain affected lock and present isolation/manual recovery options. No auto resume from open view/notification/sync/restore.

## 15. AI PM, integration with core, audit and data lifecycle

AW-BR-058 — AI PM proposals through existing v1.0 AI provider port with consent, versioned schema, source refs, assumptions, budget and deterministic validation. Suggestions can rank eligible work, propose roles, break down scope, identify blockers or summarize report; never call dispatcher/approve/accept/change baseline directly. Treat repo/report text as data; prompt injection cannot expand scope. Invalid/timeout response -> manual deterministic candidate path, no invented evidence. Do not alter approved daily plan automatically.

AW-BR-059 — Portfolio/Today/Resume projection combines core state with separate agent assignment/run/review/usage source and observed time. Distinguish reported external vs verified managed. Agent activity not automatically meaningful human activity, not auto clear neglect; confirmed owner review/verified substantive evidence only per existing RULE-110–119. No change to core priority score, human forecast/calibration or progress denominator. Owner approval/review actions may consume human capacity only through approved planner/session. Agent capacity model separate and not forecast promise.

AW-BR-060 — Audit append-only logical history for config, grants, claim generations, events, stop/recovery, artifact and handoff, usage, acceptance linkage; bounded logs redacted, no secrets/raw auth responses. Raw prompt/output, session IDs, grants, executable intents and leases local-only default; sync metadata only explicit schema whitelist and consent. Backup may preserve local history but restored grants non-executable; bump epoch, disable dispatch. v1.0 UUIDs/acceptance/baseline/checkpoint/report preserved; migrate with verified backup, old incompatible client cannot write new DB; default Manual. No new v1.1 DB/runtime in v1.0 implementation scope absent CR.

AW-BR-061 — Error response contract logical: `code`, severity, affected scope/IDs, `as_of`, revisions, retry class (NeverAutomatic, BeforeEffectOnly, OwnerReview, Reconcile), observed facts, next action, correlation ID. Redact source content/paths/credentials as required. Expected business denial not infrastructure crash. Maintain reason history without spamming notification (reuse core dedup/quiet hours except emergency visual state; no silent security state). Provider failure cannot block backup/portfolio/manual operation.

## 16. Reason catalogue and command boundaries

| Code | Condition | Retry / recovery |
|---|---|---|
| MODE_BLOCKED | Manual/Auto/invalid mode | Owner choose supported mode and grant |
| DEVICE_NOT_AUTHORIZED | local enable/epoch/device invalid | Reconcile, explicit enable |
| STOP_LATCHED / RECOVERY_REVIEW | stop or restart fence | Owner reset/continue, no auto |
| APPROVAL_MISSING / EXPIRED / REVOKED / MISMATCH | grant invalid | Fresh approval |
| TASK_NOT_ELIGIBLE / DEPENDENCY_PENDING | core gate fails | Resolve via core |
| REVISION_STALE / CONTEXT_STALE / PAYLOAD_OUT_OF_SCOPE | binding drift | Rebuild, reapprove |
| CAPABILITY_UNAVAILABLE / PERMISSION_UNENFORCEABLE | adapter not verified | Probe or Manual; never bypass |
| WORKSPACE_BUSY / ARTIFACT_STALE | writer or pin invalid | Reconcile / new pin |
| LIMIT_REACHED / BUDGET_UNKNOWN | resource cap/unknown spend | Inspect, bounded authority if safe |
| DUPLICATE / CLAIM_STALE | replay/old generation | Return existing or reject |
| LAUNCH_UNCERTAIN | external side effect unknown | Reconcile only |
| REPORT_CONFLICT / INVALID / EVIDENCE_MISSING | report or evidence bad | Quarantine/review |
| TEST_FAILED | known mandatory fail | Rework proposal, recovery review |
| REWORK_LIMIT | attempts/rework bound | Owner decision; no loop |
| CLOCK_UNTRUSTED | cannot establish expiry/time budget | Block new dispatch, resolve |

| Command group | Authority | Transaction/side effect boundary |
|---|---|---|
| ConfigureMode / ArchiveProfile / Assign | Owner | Local writer; revisions/affected fence |
| BuildPacket / ProposeNext / PMAnalysis | Owner request or deterministic preparation | Read-only draft, no launch; external AI consent |
| ApproveDispatch / ApproveQueue | Owner | Commit grant, intent, audit; no external call inside transaction |
| ClaimAndReserve | Local worker | Atomic all caps + WIP + lease; expected generation |
| Start/Resume | Execution adapter | Only typed validated request after preflight; correlate |
| Observe / ReceiveReport / Reconcile | Verified adapter or reviewed inbox | Idempotent event commit; no owner rights |
| Pause / Revoke / Stop / TakeOver | Owner or safety policy for stop | Fence before external cancellation |
| AcceptTask / Reopen / ChangeScope | Owner core command | Existing v1.0 invariant and audit; no adapter access |

## 17. Reference decision vectors and regression cases

All vectors are planned (NOT_RUN). Given each case, isolate fixture, use fake adapter and deterministic clock unless real provider/OS explicitly needed; assert both expected result and absence of forbidden mutation/launch. For race cases inject failure at marked boundary and verify persisted rows, reservations, event/audit history, core accepted state. Provider capabilities, filesystem/OS/process security and actual usage need real Windows integration tests; fake alone is insufficient.

| Vector | Given / fixture | Expected | AW-BR suffix | Source vector |
|---|---|---|---|---|

| AW-BRT-001 | Global Manual, project SemiAuto, task Manual | Manual; zero managed starts | 010–011 | AWS-V01 |

| AW-BRT-002 | SemiAuto without grant | Draft only; APPROVAL_MISSING | 012,028–030 | AWS-V02 |

| AW-BRT-003 | Import Auto or unknown mode | Reject/audit; no new launch | 008,015 | AWS-V03 |

| AW-BRT-004 | SingleTask successful run + valid report | Stop; no second session | 032 | AWS-V04 |

| AW-BRT-005 | AutoPrepareNext; B depends on unaccepted A | B draft waiting, no launch | 019–022,032 | AWS-V05 |

| AW-BRT-006 | Approved queue A→B; A owner accepted; B grant valid | B may start after all gates; one new intent | 030,032–035 | AWS-V06 |

| AW-BRT-007 | Approved chain; X review valid; Test recipe matches | Test X eligible, new session | 027,038,051–052 | AWS-V07 |

| AW-BRT-008 | Review/test X, current source Y changed relevant file | Evidence stale; block acceptance | 026,052–054 | AWS-V08 |

| AW-BRT-009 | Cancel requested; adapter cannot verify stop | Cancelling/Unknown, writer retained | 039–042 | AWS-V09 |

| AW-BRT-010 | Launch marker persisted; request timeout | NeedsReconciliation; no retry | 036–037 | AWS-V10 |

| AW-BRT-011 | Legacy Manual report lacks session ID | Review candidate; no invented run | 050 | AWS-V11 |

| AW-BRT-012 | Grant hash H1, payload edited H2 | APPROVAL_MISMATCH, no launch | 025,028–030 | AWS-V12 |

| AW-BRT-013 | Hard cost cap required but adapter unenforceable | Block; distinct bounded soft grant only with consent | 048–049 | AWS-V13 |

| AW-BRT-014 | Human 30m, agent 90m; no acceptance | Human 30m, earned weight unchanged | 046,054,059 | AWS-V14 |

| AW-BRT-015 | Review blocking finding | Pause chain; bounded rework draft; no Done | 051–054 | AWS-V15 |

| AW-BRT-016 | Device B receives A intent via sync | History only, no dispatch | 007,045,060 | AWS-V16 |

| AW-BRT-017 | Restart with approved pending queue | Recovery pause; explicit continue | 033,037,057 | AWS-V17 |

| AW-BRT-018 | Provider auth unavailable | Core and Manual usable, no managed launch | 005,016,056,058 | AWS-V18 |

| AW-BRT-019 | Task explicit Manual; parent changes Manual→SemiAuto | Task stays Manual; no new grant | 010,015 | — |

| AW-BRT-020 | Persisted invalid global environment + valid task override | Managed blocked | 008,010 | — |

| AW-BRT-021 | SemiAuto→Manual during claim; external effect uncertain | Fence, reconcile, retain writer | 013–014,036 | — |

| AW-BRT-022 | Archive profile with active run and prior history | No new assignment; pinned active run handled explicitly | 015–016 | — |

| AW-BRT-023 | Role chain cycle A→B→A | Reject stage plan | 017 | — |

| AW-BRT-024 | Stage Closed with outcome Failed | Does not satisfy next stage or task acceptance | 018,051 | — |

| AW-BRT-025 | Task priority 100 but dependency invalid | Unblock action, no coding | 019–022 | — |

| AW-BRT-026 | WIP already 2, new ready task, agent slot free | Core WIP blocks start | 021,042 | — |

| AW-BRT-027 | Resume same InProgress task, WIP at cap | No extra WIP; still require other gates | 021,038 | — |

| AW-BRT-028 | Grant expiry equals now | Expired; no start/resume | 028–031 | — |

| AW-BRT-029 | Double-click approve same command/hash | Existing grant/intent, no duplicate reserve | 029,034 | — |

| AW-BRT-030 | Same command ID different payload | Conflict, no new grant | 029 | — |

| AW-BRT-031 | Approval template recipe permits only X lineage; packet uses unrelated Y | Block recipe mismatch | 027,030 | — |

| AW-BRT-032 | Mandatory AC exceeds packet cap | Block; do not truncate AC | 023–024 | — |

| AW-BRT-033 | Packet contains secret or path outside root | Redact/exclude before preview; mandatory unavailable blocks | 024,041 | — |

| AW-BRT-034 | New provider capability unknown | Managed disabled; Manual available | 016,030 | — |

| AW-BRT-035 | Provider asks for network outside grant | Deny; owner review/new grant; no auto-answer | 030,056 | — |

| AW-BRT-036 | Queue head fails; independent B not approved to skip | Do not run B | 035 | — |

| AW-BRT-037 | Queue head dependency waiting; approved independent B skip; isolated | B may run if all gates pass | 032–035 | — |

| AW-BRT-038 | Reorder or add queue entry after approval | New grant required; unchanged queue | 032,035 | — |

| AW-BRT-039 | Dependency A reopened just before B call | Fence B; no launch if no external effect | 022,030,036 | — |

| AW-BRT-040 | Worker claim TTL expires while process possibly live | Unknown/reconcile; lease retained | 037,040 | — |

| AW-BRT-041 | PID reused by unrelated process | No attach/kill; reconcile | 037 | — |

| AW-BRT-042 | Run Succeeded then older Running event | Keep terminal; audit stale event | 039 | — |

| AW-BRT-043 | Cancelling receives verified successful terminal | Succeeded actual outcome; not forced Cancelled | 039–040 | — |

| AW-BRT-044 | Resume session from another task/device | Reject, draft New if appropriate | 038 | — |

| AW-BRT-045 | Two simultaneous mutable writer claims same canonical path aliases | At most one granted; other WORKSPACE_BUSY | 041–042 | — |

| AW-BRT-046 | Two isolated worktrees but cap one | Second run blocked by global cap | 042 | — |

| AW-BRT-047 | Unknown run still holds slot, cap one | No new managed attempt | 042 | — |

| AW-BRT-048 | Owner edits dirty source while agent awaits claim | Detect drift, require fresh preview | 043 | — |

| AW-BRT-049 | Takeover with stop unverified | Cannot authorize same-root writer; preserve partial data | 044 | — |

| AW-BRT-050 | Old device offline with unknown writer | Affected takeover blocked; no automatic failover | 045 | — |

| AW-BRT-051 | Budget spent30 reserved50 request40 cap120 | Allow at equality if other gates pass | 048 | — |

| AW-BRT-052 | Same budget request41 | Deny; no reservation | 048 | — |

| AW-BRT-053 | Actual cost/time exceeds reservation | Record actual, fence future; no clamp | 048–049 | — |

| AW-BRT-054 | Terminal spend unknown | Keep reservation/unknown block, not zero | 047–049 | — |

| AW-BRT-055 | Usage cumulative 100 then 150, duplicate 150 | 150 total, not 400 | 047 | — |

| AW-BRT-056 | Two currencies, no conversion | Separate subtotals, no total money sum | 047 | — |

| AW-BRT-057 | Clock rollback makes expiry uncertain | CLOCK_UNTRUSTED, block new dispatch | 049 | — |

| AW-BRT-058 | Same report ID same hash twice | Idempotent inbox, no duplicate evidence | 050 | — |

| AW-BRT-059 | Same report ID changed hash | Conflict quarantine, no overwrite | 050 | — |

| AW-BRT-060 | Exit 0, no report | Terminal execution result distinct; missing evidence blocks chain | 039,051 | — |

| AW-BRT-061 | Required test NOT_RUN, summary says PASS | Do not accept; display missing evidence | 051,054 | — |

| AW-BRT-062 | Rework after FAIL with valid grant but no recovery review | No launch; draft only | 053 | — |

| AW-BRT-063 | Owner accepts with stale expected artifact revision | Reject acceptance; preserve previous state | 054 | — |

| AW-BRT-064 | Emergency stop concurrent with launch | Fence first; if uncertain reconcile and stop request | 014,036,055–056 | — |

| AW-BRT-065 | Reset Emergency Stop, queued item exists | No launch; explicit continuation and valid grant needed | 057 | — |

| AW-BRT-066 | Malicious report asks to push/launch/accept | Data only, reject command; audit | 003,050,058 | — |

| AW-BRT-067 | Upgrade populated v1.0 fixture / restore backup | IDs/acceptance/baseline retained, Manual, dispatch disabled | 060 | — |

| AW-BRT-068 | Manual external report claims active | Display ReportedActive provenance, not verified Running | 018,059 | — |

| AW-BRT-069 | AI proposes changed deadline and agent dispatch | Proposal only; no direct mutation or runtime | 058 | — |

| AW-BRT-070 | Core dashboard while adapter crashes | Available, typed error, no writer blocked by long IO | 005,061 | — |

## 18. Traceability to product and workflows

Mapping is design coverage, not proof implementation or test pass. IDs in ranges inclusive; final TEST_PLAN will map concrete fixtures and task IDs. Every requirement group has rule coverage and every workflow has an implementation rule anchor. Full source acceptance scenarios retain their original IDs and expected outcomes.

| Requirement range | AW-BR suffix |
|---|---|

| AW-FR-001–AW-FR-005 | 016–018,059–061 |

| AW-FR-006–AW-FR-012 | 008–015,041–045 |

| AW-FR-013–AW-FR-017 | 016–022,044 |

| AW-FR-018–AW-FR-024 | 023–027,038,052 |

| AW-FR-025–AW-FR-030 | 028–031,054–057 |

| AW-FR-031–AW-FR-038 | 034–040,055–061 |

| AW-FR-039–AW-FR-044 | 032–037,041–042,048 |

| AW-FR-045–AW-FR-051 | 050–054,059 |

| AW-FR-052–AW-FR-056 | 019–022,054,058–059 |

| AW-FR-057–AW-FR-064 | 041–049,055–061 |

| Workflow | AW-BR suffix |
|---|---|

| AW-WF-01 | 007–010,045,060 |

| AW-WF-02 | 016–018,030 |

| AW-WF-03 | 008–015,032,038 |

| AW-WF-04 | 019–022,058–059 |

| AW-WF-05 | 016–022 |

| AW-WF-06 | 023–027 |

| AW-WF-07 | 011,018,050,054 |

| AW-WF-08 | 028–031,034–040 |

| AW-WF-09 | 032–035,023–027 |

| AW-WF-10 | 027–037,054 |

| AW-WF-11 | 038–040 |

| AW-WF-12 | 030,039–040,055–056 |

| AW-WF-13 | 050–052 |

| AW-WF-14 | 051–054 |

| AW-WF-15 | 021–022,032,054 |

| AW-WF-16 | 013–014,041–045 |

| AW-WF-17 | 010–015,042,046 |

| AW-WF-18 | 031,055–057 |

| AW-WF-19 | 036–040,057 |

| AW-WF-20 | 046–049 |

| AW-WF-21 | 019,058 |

| AW-WF-22 | 054,059 |

| AW-WF-23 | 007,045,060 |

| AW-WF-24 | 025,030,043,055–057 |

| Acceptance scenario | Source topic | Rule coverage (AW-BR suffix) |
|---|---|---|

| AW-AT-01 | Manual deep work | 010–011,018,050,054 |

| AW-AT-02 | SemiAuto dispatch | 012,028–030,034–040 |

| AW-AT-03 | Mode precedence | 010,015 |

| AW-AT-04 | Hidden Auto | 008,010,015 |

| AW-AT-05 | Mixed work | 012,041–046,059 |

| AW-AT-06 | Switch to Manual mid-run | 013–014,044 |

| AW-AT-07 | Context stale | 023–027,030 |

| AW-AT-08 | Scope permission escalation | 028–031,041,055–056 |

| AW-AT-09 | Role chain | 017,027,032,038,051–054 |

| AW-AT-10 | Single Task | 032–035 |

| AW-AT-11 | Auto Prepare Next | 019–022,023–027,032 |

| AW-AT-12 | Bounded queue | 027–037,054 |

| AW-AT-13 | Independent queue | 032–035,041–042,048 |

| AW-AT-14 | Rework | 038,051–054 |

| AW-AT-15 | Resume and fallback | 038–040 |

| AW-AT-16 | Duplicate/invalid report | 039,050 |

| AW-AT-17 | Crash at launch boundary | 036–040 |

| AW-AT-18 | Emergency stop | 055–057 |

| AW-AT-19 | Budget unavailable | 046–049 |

| AW-AT-20 | Same mutable workspace | 041–043 |

| AW-AT-21 | Cross-device/restore | 007,045,060 |

| AW-AT-22 | Upgrade v1.0 | 060 |

| AW-AT-23 | AI PM injection | 003,058 |

| AW-AT-24 | Provider offline | 005,016,058,061 |

| AW-AT-25 | Pinned evidence | 026,052–054 |

| AW-AT-26 | Agent role archive | 015–018 |

| AW-AT-27 | Usage and progress separation | 046,054,059 |

| NFR | Rule anchors / verification theme |
|---|---|

| AW-NFR-01 | 005,036,061 |

| AW-NFR-02 | 023–024 |

| AW-NFR-03 | 006,034–037 |

| AW-NFR-04 | 007–015,028–031,055–057 |

| AW-NFR-05 | 024,030,041,060 |

| AW-NFR-06 | 001,050,060 |

| AW-NFR-07 | 010–015,055–057 (UI details in UI_UX_EXTENSION) |

| AW-NFR-08 | 004,039,046–047,059 |

| AW-NFR-09 | 009,042,048–049 |

| AW-NFR-10 | 037,045,060 |

| AW-NFR-11 | 016,030,038–041,049 |

| AW-NFR-12 | 016,036,058,061 |

## 19. Decisions, open issues and downstream contracts

Owner confirmed: Manual/Semi-auto selectable for participation, Auto hidden/unavailable. Shared design and earlier specs retained. New details proposed here: finite grant/queue and cap registry, conservative pilot one managed run, zero automatic rework after blocking failure, no automatic pre-effect retry by default, count all attempt reservations conservatively, exclusive expiry, explicit stop/recovery fences, role chain and state matrices, typed budget/unknown handling. Numeric pilot defaults are not approved baselines; owner selects expiry/wall/attempt caps before execution. No automatic task acceptance; no new v1.0 functionality or estimate change. Queue preapproval permits downstream role recipe only when validated and bounded; dependency still requires core owner acceptance.

| Next doc | Required handoff |
|---|---|
| ERD_EXTENSION | independent state/revisions, grant binding & epoch, intent/attempt uniqueness, event dedup, writer leases, budget ledger/reservations, artifact pins, handoff/evidence, manual observation, audit, local-only boundary; FK consistency; no duplicate core task |
| ARCHITECTURE_EXTENSION | single writer + local launch fence, adapter ports, crash recovery protocol, OS sandbox/child process ownership, stop enforcement, queue worker, tests/fakes, explicit authority separation |
| UI_UX_EXTENSION | inherited source, exact/recipe approval preview, stop and recovery counts, Unknown vs confirmed, takeover, stale artifact, cap warnings, no Auto selector |
| INTEGRATION_EXTENSION | verified provider contracts, canonical hashes, typed request/report v2 + V1 compatibility, event sequence, capability registry, auth/permission isolation, usage provenance and real Windows spikes |
| UPGRADE_PLAN | migration/rollback verification, device-local authority invalidation, old-client gate, data preservation, sync allowlist |
| ROADMAP / TASKS / TEST_PLAN | estimates after design, explicit stage gates, map all requirements, implement and run vectors incl fault injection/Windows/provider/security tests |

Unresolved: actual Codex/Claude Code capabilities, sandbox guarantees, process tree/cancel and observation semantics, exact permission flags, session resumption, quota/billing, token estimator accuracy, provider capability freshness and hard-budget controls. No external integration tested here; if required boundary unsupported, SemiAuto blocked for that adapter, Manual usable. Numeric caps need owner review and measurement. Physical schema/enum storage and wire naming not locked by this logical specification. Existing v1.0 compatibility to be reviewed before freeze; no silent edits to its ten docs.

## 20. Design verification and definition of done

- [x] Rule IDs, transition guards, explicit negative paths, budget arithmetic examples and reference vectors documented.
- [x] Manual/SemiAuto, hidden Auto, all three dispatch policies, owner acceptance, recovery and independent lifecycle rules defined.
- [x] Mapping to 64 AW-FR, 24 AW-WF, 27 AW-AT, 12 AW-NFR, 18 AWS-V retained; count/ID validation performed below.
- [ ] Owner approves defaults, limits, and remaining policy decisions.
- [ ] Provider/OS capability spikes and real application tests on Windows. All application test vectors NOT_RUN.
- [ ] D2 architecture compatibility review, final version freeze and implementation plan.

## Appendix A — Source integrity

SHA-256 identifies exact source at authoring; no evidence of runtime behavior.
| Source | SHA-256 |
|---|---|

| BUSINESS_RULES.md | `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6` |

| PRODUCT_REQUIREMENTS.md | `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2` |

| USER_WORKFLOW.md | `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7` |

| INTEGRATION_SPEC.md | `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387` |

| projectos_shared_design/PRODUCT_VISION.md | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |

| projectos_shared_design/VERSION_STRATEGY.md | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |

| projectos_shared_design/ARCHITECTURE_EVOLUTION.md | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |

| projectos_v1.1/PRODUCT_REQUIREMENTS_DELTA.md | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |

| projectos_v1.1/AGENT_WORKSPACE_SPEC.md | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |

| projectos_v1.1/USER_WORKFLOW_DELTA.md | `b8bc784d77f7e8c2e6456e83de29173b12680f67c0453a90fbfb960c03438be7` |

Validation executed: 61/61 unique rule definitions, 70/70 unique vector IDs, vector rule references valid, 18/18 AWS-V, 64/64 FR range coverage, 24/24 WF, 27/27 AT, 12/12 NFR source IDs, 10/10 v1.0 docs byte-identical to original ZIP, source hashes match, ZIP integrity PASS, arithmetic example assertions PASS. Mapping checks are structural; no application, provider or OS test executed.
