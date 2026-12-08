# PROJECT OS — Version Strategy

**Document revision:** 1.0 · **Date:** 2026-12-08 · **Status:** Proposed delivery policy; owner-approved mode intent recorded  
**Related:** PRODUCT_VISION.md, ARCHITECTURE_EVOLUTION.md, original PROJECT_OS_DESIGN_V1.zip

## 1. Decision: design ahead, implement incrementally

Design v1.1 before writing v1.0 code so extension seams can be checked cheaply. Implement the v1.0 scope first; use it from M1/M2 onward. Do not make v1.0 deliverables depend on unavailable v1.1 code. Do not prebuild speculative agent runtime, tables, hidden screens or orchestration services during v1.0. Add only proven compatibility changes that are necessary for an existing v1.0 task and explicitly approved.

The owner has agreed to the v1.1 direction and mode configuration, but the ten v1.0 design documents remain a draft awaiting review, and no baseline calendar or implementation acceptance is established. This shared document is not a grant to start T001 or to change estimates.

## 2. Scope matrix

| Feature family | v1.0 | v1.1 | Future Auto |
|---|---|---|---|
| Portfolio / planning / execution / memory | Full existing scope | Preserve | Preserve unless approved change |
| Git and manifest read/proposal/writeback | Existing M4 policy | Reuse, no authority expansion by runtime | TBD |
| Agent context and report files | Manual, V1 contracts | Compatible reader + richer versioned contracts | TBD |
| AI assistant | Explicit proposal, M5 | Add PM suggestions, not dispatch authority | TBD |
| Agent assignment, role, run, handoff | Not in v1.0 | Implement | TBD |
| Manual dispatch policy | Existing manual workflow | First-class mode and config | Retained |
| SemiAuto dispatch policy | Excluded | Approved launch/session/role chain | Retained |
| Auto dispatch policy | Excluded | Reserved, hidden and rejected | Only after separately approved spec |
| Cloud Sync | Existing M6 full release | Additive compatibility; metadata sync scope to review | TBD |
| Multi-agent autonomous operation / production deploy | Excluded | Excluded | Not committed |

Existing 78 task IDs and 169 source test IDs are not renumbered. v1.1 uses a separate namespace (proposed AW-T001…, AW-FR-001…, AW-TEST-001…). Exact counts, effort and new milestones are derived in the v1.1 Roadmap and Tasks, not guessed here. Existing code tasks remain T001–T078 even after v1.1 planning.

## 3. Repository documentation layout

```text
ProjectOS/
├── AGENTS.md                        # kickoff, active release rules (later)
├── README.md                        # repo overview (later)
├── docs/
│   ├── PRODUCT_VISION.md
│   ├── VERSION_STRATEGY.md
│   ├── ARCHITECTURE_EVOLUTION.md
│   ├── v1.0/                       # preserved baseline, not duplicated
│   │   ├── PRODUCT_REQUIREMENTS.md
│   │   ├── USER_WORKFLOW.md
│   │   ├── BUSINESS_RULES.md
│   │   ├── ERD_DETAIL.md
│   │   ├── SYSTEM_ARCHITECTURE.md
│   │   ├── UI_UX_DESIGN.md
│   │   ├── INTEGRATION_SPEC.md
│   │   ├── ROADMAP.md
│   │   ├── TASKS.md
│   │   └── TEST_PLAN.md
│   ├── v1.1/                       # future release; delta only
│   │   ├── PRODUCT_REQUIREMENTS_DELTA.md
│   │   ├── AGENT_WORKSPACE_SPEC.md
│   │   ├── USER_WORKFLOW_DELTA.md
│   │   ├── BUSINESS_RULES_DELTA.md
│   │   ├── ERD_EXTENSION.md
│   │   ├── ARCHITECTURE_EXTENSION.md
│   │   ├── UI_UX_EXTENSION.md
│   │   ├── INTEGRATION_EXTENSION.md
│   │   ├── UPGRADE_PLAN.md
│   │   ├── ROADMAP.md
│   │   ├── TASKS.md
│   │   └── TEST_PLAN.md
│   └── operations/                 # kickoff and live state, not design baseline
│       ├── PROJECT_STATUS.md
│       ├── CHECKPOINT.md
│       ├── DECISIONS.md
│       ├── CHANGELOG.md
│       └── PM_AGENT.md
├── references/                    # v1.0 reference SQL/JSON/contracts
├── src/
└── tests/
```

Original ZIP places v1.0 docs in `docs/`. In a future repo layout move the directory contents to `docs/v1.0/` without modifying bytes, then resolve references relative to version folder. Root README/AGENTS and operations documents must use active version paths; preserve design file hashes in reference backlog. Do not blindly overwrite existing README or Git config. This current package contains only the three shared documents plus a README with placement instructions; no empty spec placeholders should masquerade as finished design.

## 4. Document precedence and change control

| Situation | Authority |
|---|---|
| Active v1.0 feature implementation | Approved v1.0 PRD, rules, task AC and architecture; approved recorded amendments |
| v1.1-specific behavior after activation | Approved v1.1 delta plus unchanged v1.0 rules; explicit conflict resolution required |
| Scope/release governance | Owner-approved version policy and decision log |
| Runtime status and acceptance | Actual task ledger/app evidence; not design docs or chat |
| Integration wire contract | Approved version-specific schema; illustrative snippets not authoritative |
| Conflict or ambiguity | Stop affected implementation, raise owner decision; no newest-file-wins |

For v1.1 each delta references source sections and classifies changes Add / Extend / Preserve / Replace / Defer. Replace requires explicit justification, compatibility impact, migration, tests and approval. Defer cannot silently remove v1.0 deliverable. Task code, FR code and document version are different identity types. Product v1.1, manifest schema version, DB migration version, provider SDK version and AI prompt template revision advance independently.

Change record template: ID, date, reason, target release, impacted FR/WF/RULE/DB/UI/INT/task/test IDs, options, decision, risk, estimate delta, acceptance, owner approval, effective revision. Baseline original remains immutable; later approved plan revision reflects new scope. Update JSON references and checksums together when actual v1.0 amendment is authorized. Preserve original archive and history.

## 5. Delivery gates

| Gate | Required evidence | Result |
|---|---|---|
| D0 shared direction | Product vision, version policy, architecture evolution review; owner mode intent captured | Can start v1.1 delta design |
| D1 v1.1 design complete | 12 deltas, cross-reference mapping, migration and tests, explicit exclusions; unresolved capability risks documented | Ready for compatibility review, not build approval |
| D2 compatibility review | Each proposed seam mapped to existing v1.0 task or approved change request; baseline docs checked | v1.0 design may be frozen after owner sign-off |
| K0 kickoff | Git repo, active release, AGENTS/PM instructions, status ledger, environment verified, capacity/baseline decision | T001 may enter Ready if actual DoR met |
| M1 | Original G-M1, actual demo and acceptance | First usable version |
| M2 | Original G-M2, dogfood ≥3 workdays, checkpoint evidence | Use app to manage its own development |
| M4 | Original G-M4, manual report/context/Git contracts working | Review future adapter feasibility and workflow pain |
| M5 | Original G-M5, AI proposal and forecast, local regression | Review v1.1 priority vs remaining v1.0 |
| M6 | Original G-M6, full v1.0 acceptance and backup | Default earliest v1.1 implementation activation |
| AW-Ready | v1.1 scope review against actual code, migration tested on real v1.0 fixtures, provider spike accepted, new backlog approved | v1.1 implementation may begin |
| AW-Release | Manual and SemiAuto acceptance, hidden Auto enforcement, regression, privacy, recovery, installer, dogfood | Release v1.1 |

M0–M6 original gates are not replaced by this abbreviated matrix. Default complete v1.0 through M6 before executing v1.1 backlog. Alternative: owner can explicitly replan after M4/M5 to prioritize Agent Workspace, but this is a new approved roadmap revision, not permission to silently skip Cloud Sync. A local-complete M5 build cannot be relabeled full v1.0 without formal decision and unmet scope disclosure.

## 6. Design sequence for v1.1 (after shared documents)

| Order | File | Deliverable / gate |
|---:|---|---|
| 1 | PRODUCT_REQUIREMENTS_DELTA.md | Extension FR/NFR/AT, mode semantics, acceptance rights, exclusions |
| 2 | AGENT_WORKSPACE_SPEC.md | Agent roles, assignment/run/session/queue, UX behaviors, authority model |
| 3 | USER_WORKFLOW_DELTA.md | Manual, SemiAuto, mixed-mode, handoff, pause, rework, recovery |
| 4 | BUSINESS_RULES_DELTA.md | Mode resolution, approvals, run/assignment state machine, queue gates, budget |
| 5 | ERD_EXTENSION.md | Entities, relations, invariants, indexes, ownership, migration |
| 6 | ARCHITECTURE_EXTENSION.md | Module, adapters, runtime, process/sandbox isolation, event flow |
| 7 | UI_UX_EXTENSION.md | Dispatch Center, mode selector, run board, prompt preview, approval inbox |
| 8 | INTEGRATION_EXTENSION.md | Provider capability matrix, versioned contracts, reports/usage, failure handling |
| 9 | UPGRADE_PLAN.md | Migration/rollback, local data preservation, sync interoperability |
| 10 | ROADMAP.md | New milestones, work packages, dependencies, estimates and reserve |
| 11 | TASKS.md | Stable extension task IDs, AC, test refs, dependency graph |
| 12 | TEST_PLAN.md | Test cases, provider smoke, security, recovery, regression and owner UAT |

After all deltas: architecture compatibility review across both versions, decision log, kickoff. Keep docs future scope dormant until approved. Do not spend time making an entire second implementation before the first usable version exists. Use capped feasibility spikes only where a choice materially affects design; a spike is not production code.

## 7. Configuration and release policy

Confirmed owner intent: Manual (hands-on), SemiAuto (delegate with app dispatch), future Auto (hidden). Proposed global default Manual; project/task overrides with Inherit. No v1.0 runtime mode selector required; existing behavior is Manual. On v1.1 upgrade all existing tasks inherit Manual unless owner explicitly sets another mode. Do not infer SemiAuto from old agent reports or AI settings.

SemiAuto can auto-prepare next task and start a new session within an explicit valid approval. Default approval is one task/run or bounded role chain; optional preapproved queue is subject to acceptance/dependency boundaries, time/budget and capability checks. Approval must be explicit; switching mode alone is not approval. Auto unavailable even via imported config or forged API command. Unknown/unsupported policy blocks dispatch, explicit review required. Mode metadata can be synchronized if later approved, but approvals and executable dispatch authority are local/device-bound. Sync must never trigger execution on a second device.

## 8. Versioning / release branch proposal

Use normal task branches (existing `feat/Txxx-...`, etc.) for active v1.0; extension branch naming proposed `feat/AW-Txxx-...` after activation. Avoid long-lived divergent full codebases. Tag owner-accepted builds; v0.1 Alpha to v0.6 RC Local and v1.0 from existing roadmap. v1.1 release numbering for intermediate builds TBD. Release notes distinguish shipped vs proposed features. Do not create a second repo or a second task ledger solely for v1.1.

CI gates: active release tests always; compatibility check before any approved seam change; v1.1 tests include complete v1.0 regression. Lock dependencies and validate schema versions; newer incompatible clients use explicit read-only/upgrade-required behavior rather than destructive downgrade. Backup before DB migration; preserve baseline, accepted records, IDs and checkpoint history. App version and contract versions do not automatically match.

## 9. Effort and risk policy

v1.0 remains 310h base estimate plus 62h reserve, 200/310/484h low/base/high from original roadmap. No effort is counted as accepted just because documents exist. No v1.1 estimate is fixed yet: provider runtime, cancellation, isolation, permission enforcement, output collection and recovery are significant scope beyond the manual Agent Workspace concept. Re-estimate after detailed design and feasibility checks; do not add v1.1 time to v1.0 progress denominator. Design work itself consumes time and should be limited by an agreed review gate; no invented start date or weekly capacity.

| Risk | Control |
|---|---|
| Continuous design expansion delays useful app | D1/D2 exit criteria, freeze v1.0, M1/M2 vertical delivery |
| Speculative foundations increase complexity | No v1.1 tables/services before needed, compatibility seams only |
| Provider access changes | Capability probe and fallback, no dependence on private GUI automation |
| Approval scope misunderstood | Explicit run/role chain/queue limits and exact revision binding |
| Old version corrupts new state | Version compatibility check, backup, restore/read-only policy |
| New mode unintentionally starts agents | Manual default, no auto launch on startup/sync/import, hidden Auto deny |
| App manages agent time as human hours | Separate metrics, no automatic progress credit |

## 10. Agent instructions for development (policy, not actual AGENTS.md)

At kickoff agent reads active release status first. For v1.0, implement exactly approved Txxx, use v1.0 docs and approved compatibility notes; future v1.1 docs are informative only. Never implement AW features because a future spec exists. Do not change scope, schema, estimate, contracts or acceptance without change control. Every task reports evidence, tests with truthful PASS/FAIL/NOT_RUN, next action and blocker; owner accepts. PM agent workflow used to develop PROJECT OS manually is independent of the product's own v1.1 runtime.

## 11. Current state

- v1.0 design: 10/10 documents drafted; 0/78 tasks accepted in the recorded design status, actual repo state not independently inspected.
- Shared direction: three documents in this package, ready for review.
- v1.1 detailed design: not started by this package; 12 planned documents, no code, no committed estimate.
- Auto: reserved concept, hidden/unavailable in v1.1; no runtime spec or implementation.
- Original archive unchanged. No approval recorded for baseline dates, production migration or external provider usage.
