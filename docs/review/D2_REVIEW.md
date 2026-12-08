# D2 — Full Design & Architecture Compatibility Review

**State:** preliminary kickoff review only, full semantic audit and signoff pending. No changes to original 25 design docs. Owner approved keep-scope policy, not each disposition. PM must complete review before T001. This is a review work item, not a new development feature or AW task.

## 1. Preliminary findings (source-backed)
| ID | Source / finding | Proposed minimal disposition | Gate |
|---|---|---|---|
| CR-C01 | v1.0 INTEGRATION_SPEC §8 states single canonical `.projectos/project.json` replaces earlier split illustration; SYSTEM_ARCHITECTURE §12 retains illustrative files | Owner decide canonical single envelope; split import-only, no execution state in technical master. Correct examples/references only. | D2 signoff before freeze |
| CR-C02 | INTEGRATION_SPEC §9.2 requires `status_proposal`, UUID task_id, task_code display; §20.1 notes old examples | Owner approve canonical schema, Done proposal→InReview only; correct old examples, no double master. | D2 signoff |
| CR-C03 | UPGRADE_PLAN CR-C03, SYSTEM_ARCHITECTURE §10.2 newer-schema guard | Preserve existing guard at T005/T073, test incompatible old binary later. No AW schema now. | D2 clarify; implementation evidence M0/M6 and AW-Ready |
| CR-C04 | UPGRADE_PLAN CR-C04 + T044/045/058 existing ports | Reuse existing Application seams, no managed interfaces or speculative classes in v1.0. | D2 clarify; G-M4/M5 |
| CR-C05 | UPGRADE_PLAN CR-C05 + Core sync tasks T064–072 | Typed allowlist; no AW authority/sensitive payload, no new AW cloud contract. | G-M6, AW-Ready |
| CR-C06 | Shared ARCHITECTURE_EVOLUTION §5 wrong cross reference as recorded in UPGRADE_PLAN | Editorial correction via approved revision: INTEGRATION_SPEC §8 and §20.1, not §22. | D2 |
| CR-C07 | UPGRADE_PLAN CR-C07 and INTEGRATION_EXTENSION §19: standalone Manual mapping and recipe semantics | No invented repo/run; preserve legacy parser, verify during AW-Ready/S1. | Deferred with explicit disposition |
| CR-C08 | UPGRADE_PLAN CR-C08: actual provider/Windows isolation and schema parity not verified | Technical spikes in v1.1; no claims of verified safety; fail closed. | AW-Ready/S2, not blocker for v1.0 unless Core seam issue |
| K-D01 | TASKS §2 says ledger pre-M4 and app owns execution status after preview; ROADMAP G-M1/G-M2 requires actual app dogfood | Proposed one logical pre-M4 technical ledger + reviewed app mirror, app owns actual work sessions/checkpoints; explicit M4 cutover, no dual master. Confirm Owner in D2. | D2 |
| K-D02 | T002 includes AGENTS.md deliverable; kickoff now seeds policy | Keep T002 effort/scope and CI/architecture test; review existing rule instead of overwriting. No T002 credit now. | D2 clarify |

## 2. Review checklist (PM must fill evidence, not simply mark checked)
- [ ] All 25 docs actually reviewed by module; list source refs and reviewer. Verify scope FR/NFR, exclusion, default rules, acceptance and release gates. Cross-check mapping and missing requirements/ambiguous semantics; record exact finding or no issue with reason.
- [ ] Check BR formulas/fixtures, task readiness, dependency/reopen/acceptance, baseline invariants, WIP and session lifecycle, checkpoint vs report status, unknown handling; compare ERD and architecture/contract/UI to each rule.
- [ ] Check architecture layering, transaction boundaries, migration/old binary guard, source master, offline behavior, local authority, credential and sync. Check reference SQL and contracts vs requirements; no test result without actual run.
- [ ] Check ROADMAP M0–M6, TASKS and TEST_PLAN mappings, task DAG, estimates, prerequisite gates and dogfood exception. Check v1.1 S0–S5 only for compatibility, no implementation now.
- [ ] Review all 23 C01–C23 compatibility points from UPGRADE_PLAN, give disposition Keep/Clarify/CR/Later and evidence/ref/task. Resolve 8 CR above; any new issue gets new ID, severity, affected requirements/tasks and minimum fix, not unapproved scope change.
- [ ] Assess overengineering: propose simpler implementation only when preserving all existing invariants and acceptance; no automatic scope cuts or premature AW tables/services.
- [ ] Review actual repo/toolchain (read-only); record missing environment, dependency version, no provider/Windows capability assumptions. Actual runtime tests not available until code exists.
- [ ] Owner decision bundle includes blocking vs deferred issue, exact proposed changes, estimated impact, any scope ambiguity, no new feature. Owner explicitly approves exact dispositions and design snapshot.
- [ ] After approval, update only approved changes; retain originals/history, validate references/hash inventory, mark DESIGN_APPROVED only when no blocking issues and Owner accepted resulting revision. Do not confuse technical validation with design approval.

## 3. Review output template
For each finding: ID / severity (blocking, major, minor, deferred) / source sections / evidence / conflict / recommendation / affected FR BR task contract / effort impact / status / Owner decision ref. For deferred: milestone and safety gate. For review coverage: doc/section, reviewed by, findings, outstanding unknowns. For validation: command, result, environment, limitation. Final decision summary: gate eligibility, exact CR list, scope unchanged?, owner approval pending/accepted. Use signoff template separately.

## 4. Actual checks done at packaging
See PACK_VALIDATION.json and DESIGN_SHA256.json. These establish byte identity, counts, DAG/dependency and estimate checks only; not semantic design signoff. Original packs reference validation output remains historical, not rerun here. Full D2 and all app/provider checks remain pending. Do not start T001 until gate approved.
