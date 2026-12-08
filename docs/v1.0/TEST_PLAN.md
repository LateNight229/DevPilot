# PROJECT OS — TEST PLAN & Release Acceptance Specification

**Version:** 1.0 Draft | **Date:** 2026-12-07 | **Scope:** M0–M6 / T001–T078  
**Owner:** Product Owner | **Execution status:** NOT_RUN (application not implemented / not executed here)  
**Companion:** `TEST_CASES_REFERENCE.json` — machine-readable source catalogue and candidate mappings, not a live status ledger.

## 1. Purpose, source authority and scope

Mục tiêu: chứng minh Project OS thực sự giải quyết mất ngữ cảnh, trễ milestone, xung đột ưu tiên và task mơ hồ, không chỉ có UI đẹp. Đây là bản đặc tả kiểm thử cuối của bộ 10 tài liệu; không thay đổi PRD, roadmap, 310h base + 62h contingency hay các hard rules. M0–M6 vẫn là full scope; không bổ sung multi-agent tự trị, mobile/web dashboard, quản lý team, keylogging, RAG/vector DB hoặc Gantt nâng cao. Không mặc định dùng repo/credential thật.

Nguồn quyết định: PRD cho FR/NFR/AT; Business Rules cho oracle tính toán; ERD cho invariants; Architecture cho boundary; UX cho interaction; Integration Spec và schema pack cho wire format; Roadmap cho gate; Tasks cho ownership/candidate. Nếu hai nguồn mâu thuẫn, lập design issue, không tự sửa oracle để code pass. Các mã nguồn giữ nguyên. Test candidates là nơi có thể viết/chạy slice, không tự đồng nghĩa test đầy đủ đã pass. Full regression T076; live UAT T077; owner release T078. Gate sớm dùng các slice có thật, phần chưa triển khai ghi DEFERRED cùng gate hoàn thiện.

### 1.1 Source integrity

Các SHA-256 dưới đây nhận diện chính xác đầu vào đã đọc; không dùng tài liệu tóm tắt hội thoại thay thế file nguồn.
- `PRODUCT_REQUIREMENTS.md`: `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2`
- `USER_WORKFLOW.md`: `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7`
- `BUSINESS_RULES.md`: `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6`
- `ERD_DETAIL.md`: `b4c40ccaf6acfb392b717fe3a48a03f0bc317e17afd38a5246b8db84d6e987a2`
- `SYSTEM_ARCHITECTURE.md`: `0da2b1372776a69d9c1d5381aa94001b7a66b1b51209326883d62067cfa94a5a`
- `UI_UX_DESIGN.md`: `dda48dde7c3366256b3e8e47da9652165fe49b32bdf260f639de8f062bae0c62`
- `INTEGRATION_SPEC.md`: `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387`
- `ROADMAP.md`: `48377d5c0da01124a04a513279adf0f58decc965c8b3db400acecc4a4330165f`
- `TASKS.md`: `2d9d834c8f7742ccd0c0c0bfed9030e8dc91d33e55bac2948f071ebf668d61f5`
- `TASKS_REFERENCE.json`: `5c1934436ea301080c048768716265f10ec0f5b9b9037ef03b9b98297c7ee661`
- `ERD_REFERENCE_SQLITE.sql`: `ec0eeab2fd6bc5f4973693d50c57cf89c22da75d328877a75fcd475f13797126`
- `PROJECT_OS_INTEGRATION_V1.zip`: `9b59e2b4b9c6efe21488b5d52c63091bd48d52e7eb329eaa59fcadd80ab66aa1`

## 2. Test strategy / levels

| Level | Boundary | Method | Gate evidence |
|---|---|---|---|
| Unit | Pure Domain engines/policies | xUnit deterministic, boundary values, property checks | Exact output + reason code; no I/O |
| Application | Commands/queries + approval | Fake ports + real DB for transaction paths | Revision/CAS/receipt/audit, rejected command unchanged |
| Persistence | EF Core SQLite | Actual migrations/temp files, reopen, injected faults | FK, integrity, atomic commit, restore |
| Contract | JSON schemas and typed command allowlists | Valid/invalid fixtures, semantic checks | Shape AND semantic validation; reject unknown |
| Adapter | Git/files/HTTP/AI | Temporary repos, mocked transport, isolated live smoke | No unauthorized writes, bounded retries |
| Desktop | WPF/Windows shell | UI Automation + manual OS tests | UI route, keyboard, actual tray/startup/notification |
| E2E | All 22 user workflows | Installed build + deterministic data | State and evidence across module boundaries |
| Nonfunctional | Security/performance/recovery/cloud | Target platform and sandbox | Thresholds, isolation, fault handling |
| UAT | Personal usage | Owner-controlled real projects, sanitized evidence | G-M1 3 projects; G-M2 dogfood; G-M4 2 repos; G-M6 sign-off |

Critical path tests are risk based; no coverage percentage replaces mandatory vectors. Proposed target from architecture: ≥85% branch coverage for critical rule code, report exclusions. All 169 upstream tests mandatory at applicable release, equivalent test mapping requires explicit review. No automatic pass on merely building, Git commit, schema validation, checkbox or agent report.

## 3. Environments and fixtures

| ID | Setup | Evidence |
|---|---|---|
| E0 / DOMAIN | xUnit, injected clock/IDs/rules, deterministic in-memory domain fixture | Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision. |
| E1 / SQLITE | xUnit + EF Core SQLite temp file (not EF InMemory), foreign_keys ON, real migrations | Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant. |
| E2 / WINDOWS | Windows 11 x64 interactive desktop VM/PC, WPF UI Automation or manual steps | Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone. |
| E3 / GIT | Temporary Git repository on Windows, fake watcher/clock plus real filesystem; read-only adapter | Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes. |
| E4 / HTTP | Mock HTTP/AI transport; live read-only or opt-in smoke separately | Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI. |
| E5 / CLOUD | Isolated Supabase sandbox/local equivalent for automated tests; two users/two device identities for live gate | Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data. |
| E6 / PERF | Windows 11 x64 reference machine, Release build and fixed fixture, no debugger | Record hardware, version, seed, timings, CPU/RAM and sample counts; attach raw sanitized measurements. |

E7 — Owner UAT: real Windows user profile, explicitly selected project/repo; keep screenshots/logs local if private. No write to repository without approved preview. E8 — Package/upgrade: clean Windows 11 x64 VM, standard user and supported prior release DB snapshots, rollback/restore tested. E9 — CI: Windows runner, pinned SDK/packages; no real tokens, cloud or paid AI in standard PR jobs. E5 live gate requires separate sandbox, approved credentials and device identities; missing environment means BLOCKED, not PASS.

### 3.1 Fixture registry

| Fixture | Contents / deterministic setup |
|---|---|
| FX-BASE | Fixed UUIDs (stable lexical ordering), workspace A/B, timezone Asia/Ho_Chi_Minh, UTC storage, fake clock 2026-12-07T02:00:00Z unless overridden. Default v1 rule config as in BUSINESS_RULES. |
| FX-SCOPE | Four leaf tasks A/B/C/D weights 120/180/240/60, A+B accepted with valid AC; parent container nonweighted; C due by as_of, D future; B0 total 600 earned 300; current revision adds E=400 future. |
| FX-DEPS | Two active projects in same workspace; A→B→C finish-to-start; independent D Ready, E blocked; accepted and reopened variants. Explicitly define graph direction prerequisite→dependent. |
| FX-PLAN | 480 minutes availability, fixed buffer 60, workload 600; alternative default 15% only when source explicitly calls default; overlapping commitments union 30; pins, completed slots, 0/null capacity, elapsed time. |
| FX-SESSION | Device A/B, fake monotonic clock + UTC clock independently; 30m active/20m pause/40m active; crash heartbeat 10:30, restart 14:00; overlap 09–10 and 09:30–10:30. |
| FX-REPO | Temp sandbox Git repos, normal/unborn/detached/SHA256 where available, unicode paths and renames; repo root sentinel outside authorized path; harmless canary for execution detection. |
| FX-REPORT | Use integration ZIP examples + controlled valid/invalid variants; matching UUIDs/base revision; repeated report same hash and changed payload, evidence missing/changed, pending checkpoint. |
| FX-CLOUD | Dataset A owner U1, separate U2 owner dataset B; A1/A2 device IDs; base revision 3; two offline due edits, deterministic outbox IDs, gaps and tombstone; use no production. |
| FX-RECOVERY | Valid backup with checksum/version and historical rows; corrupted copy, migration vN−1 to vN, injected disk full and crash; restore on temp DB, validate before replace. |
| FX-PERF | 20 projects × 500 tasks = 10,000 tasks (leaf/container mix documented), representative milestones, AC, dependencies DAG, 90 days history and snapshots; seeded PRNG with recorded seed. Record exact history counts and fixture hash. |
| FX-SECRET | Synthetic sentinel string (not a real API key), path traversal, malformed report, unknown command, cross-tenant ID; inspect logs, HTTP, export, backup, sync. |

Reset isolated fixture per case unless explicitly chained. Disable outbound network in unit/DB/UI core tests. Use fake clock for midnight, workdays, quiet hours, retry, forecast; test OS sleep separately on real Windows. Use IDs and canonical JSON rules from integration pack; timestamps timezone-aware. Set seed and fixture version in every run. No destructive fault test on owner's database.

## 4. Run protocol, oracle and evidence

1. Verify task scope, prerequisite and feature availability. Restore locked packages and build release/debug as appropriate; record commit SHA, app/schema/contract/rule version, OS, runner and fixture seed.
2. Set fixture, capture baseline state (revision, applicable rows, scope hash, accepted AC, cursor or file hash). Execute procedure in case catalogue, including rejected branch where relevant. Use expected output exactly from upstream; rounding only for display, use tolerance ≤1e−6 for fractional score where represented in double; fixed integer minutes/weights exact.
3. Compare expected result AND prohibited side effects: no unapproved mutation, no duplicate task/receipt, no secret, no silent baseline overwrite. Reopen DB or replay where specified. Capture sanitized evidence and cleanup. For UI assert label + navigation + data, for cloud inspect both replicas/server; for external failure inspect outbound requests.
4. Record status PASS/FAIL/BLOCKED/NOT_RUN/DEFERRED. PASS requires actual run on intended environment. BLOCKED = required feature/environment missing; DEFERRED = not in current release slice, with target gate. Skip is not pass. Attach defect and reproduction steps for FAIL. Retest fix and impacted regression; keep original run evidence.

### 4.1 Result record (example format, no fake PASS)

```yaml
run_id: <uuid>
case_id: BR-T01
variant: default-v1
build_commit: <git-sha>
app_version: <version>
schema_version: <version>
rule_version: <version>
fixture: FX-SCOPE
runner: E0
status: NOT_RUN
expected: 'actual 50%; parent weight excluded'
actual: null
evidence_refs: []
defect_id: null
executed_at_utc: null
reviewed_by: null
```

For each task: exact command, exit code, passed/failed/skipped counts, TRX/coverage file or manual evidence; attach expected vs observed, no credentials. Test runs stored outside source-of-truth task ledger, e.g. `artifacts/tests/<run-id>/`; sanitize prior to commit. If no app build, report NOT_RUN honestly.

## 5. Upstream test catalogue (169 cases)

Mỗi dòng dưới đây giữ nguyên Given và Expected từ tài liệu nguồn, thêm procedure có thể thực thi. Setup chung/record/evidence lấy theo §3–4 và environment profile, case-specific fixture được tạo theo Given/Procedure. Candidate task list từ TASKS_REFERENCE.json; một test có thể cần nhiều task và lặp ở nhiều release. Full feature gate là kế hoạch test đề xuất, không hạ gate chính thức trong ROADMAP. T076 rerun toàn bộ; AT-11 và INT-T50 kiểm tra đủ adapter ở M6, không pass toàn bộ chỉ từ mock sớm.

### 5.1 AT — PRODUCT_REQUIREMENTS.md (15 cases)

#### AT-01 — Web demo deadline đã qua, task chưa hoàn tất
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo milestone chưa accepted với current due đã qua; mở Overview; mở Recovery, thử phương án rồi duyệt current revision; so sánh B0.
- **Expected (oracle gốc):** Overdue, baseline giữ nguyên, recovery action
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T016, T017, T035, T036, T056, T057, T062, T063, T076; first candidate M1; full feature verification M5; regression T076. **NOT_RUN.**

#### AT-02 — Quay lại project sau 14 ngày
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Lưu confirmed checkpoint có done/remaining/blocker/next action; tiến clock 14 ngày, tạo pending mới, đổi Git HEAD khi M4; mở Resume và kiểm tra nguồn.
- **Expected (oracle gốc):** Resume card có checkpoint, blocker, next action, freshness
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T022, T023, T026, T027, T076; first candidate M2; full feature verification M4; regression T076. **NOT_RUN.**

#### AT-03 — 8h capacity, buffer 1h, tasks tổng 10h
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Khai báo 480 phút khả dụng và buffer cố định 60 phút, tạo tasks 600 phút đã Ready; generate plan, approve và cộng duration.
- **Expected (oracle gốc):** Plan ≤7h, phần dư unscheduled
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### AT-04 — Task score cao nhưng dependency chưa Done
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo prerequisite A chưa Done và dependent B score cao; thêm C Ready score thấp; generate Today, thử start B, mở Unblock.
- **Expected (oracle gốc):** Không auto schedule execution; đề xuất unblock
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T032, T033, T034, T076; first candidate M1; full feature verification M3; regression T076. **NOT_RUN.**

#### AT-05 — Git commit mới nhưng AC chưa đạt
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Commit file trong repo test liên kết task chưa accepted; scan; đối chiếu activity, status và earned weight trước/sau.
- **Expected (oracle gốc):** Activity cập nhật, task không tự Done
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### AT-06 — Import cùng report hai lần
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Publish một report hợp lệ hai lần (cùng ID/hash); restart giữa hai lần; kiểm tra Inbox, audit, checkpoint count.
- **Expected (oracle gốc):** Một candidate duy nhất, audit có kết quả dedup
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### AT-07 — Task thiếu AC/next action
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo task có mục tiêu nhưng thiếu AC/next action; mở Task Detail và Today; thử chuyển Ready; bổ sung clarity qua draft.
- **Expected (oracle gốc):** Needs Clarification, có clarify action
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T024, T025, T076; first candidate M1; full feature verification M2; regression T076. **NOT_RUN.**

#### AT-08 — Project paused 14 ngày
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Pause project có review due, advance 14 ngày đủ điều kiện; evaluate nhiều lần; kiểm tra review và neglect notifications.
- **Expected (oracle gốc):** Không neglect spam, review due nếu tới lịch
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T035, T036, T051, T052, T076; first candidate M3; full feature verification M4; regression T076. **NOT_RUN.**

#### AT-09 — App crash giữa session
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start session, persist heartbeat, kill process sau heartbeat; restart sau vài giờ; kiểm tra Interrupted, xác nhận correction và pending checkpoint.
- **Expected (oracle gốc):** Interrupted, xác nhận thời gian, checkpoint pending
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T020, T021, T026, T027, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### AT-10 — Hai thiết bị sửa cùng deadline offline
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Hai client từ cùng revision ngắt mạng; sửa due khác nhau; reconnect A rồi B; mở diff, resolve với owner, pull cả hai.
- **Expected (oracle gốc):** Conflict rõ ràng, không silent overwrite
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076, T077, T078; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### AT-11 — AI/remote API mất kết nối
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tắt mạng hoặc inject lỗi remote, AI và cloud lần lượt; mở portfolio, chỉnh task, lưu checkpoint, tạo plan; kiểm tra lỗi và manual fallback.
- **Expected (oracle gốc):** Core vẫn sử dụng, lỗi có retry/manual fallback
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T049, T050, T058, T059, T062, T063, T076, T077, T078; first candidate M4; full feature verification M6; regression T076. **NOT_RUN.**

#### AT-12 — Scope tăng sau baseline
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve B0 600 weight, accept 300; add 400 qua scope revision; mở timeline và snapshot cũ, so sánh hai denominator.
- **Expected (oracle gốc):** Lưu revision; không viết lại snapshot cũ
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### AT-13 — Repo bị xóa hoặc di chuyển
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Di chuyển repo test khi watcher tắt; chạy reconciliation; mở relink preview và chọn root mới đúng identity.
- **Expected (oracle gốc):** Project còn nguyên, Git stale, relink action
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### AT-14 — Milestone 100% task nhưng chưa accepted
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Accept tất cả task lá nhưng không sign-off milestone; mở progress, thử chuyển milestone Done không qua AC; sau đó sign-off hợp lệ.
- **Expected (oracle gốc):** Hiện Pending Acceptance, không tự Done
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### AT-15 — Restore backup trên DB trống
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo project/history/AC/session fixture theo milestone đang test; backup, restore sang DB trống, kiểm tra integrity và dữ liệu; scan credential/export.
- **Expected (oracle gốc):** Project/task/history phục hồi, credentials không xuất hiện
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T007, T008, T018, T019, T076, T077, T078; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**


### 5.2 BR — BUSINESS_RULES.md (64 cases)

#### BR-T01 — Scope leaf weights 120/180/240/60; first two Done
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo parent không tính weight và 4 leaf; accept hai leaf đầu; gọi ProgressEngine tại revision cố định.
- **Expected (oracle gốc):** actual 50%; parent weight excluded
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T02 — Add 400-weight undone leaf to T01 via revision
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Từ BR-T01 approve revision bổ sung leaf 400; evaluate B0/current, đọc snapshot trước revision.
- **Expected (oracle gốc):** current 30%; original 50%; old snapshot unchanged
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T03 — One mandatory weight missing
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Xóa estimate của một mandatory leaf trong current scope; evaluate total và coverage.
- **Expected (oracle gốc):** total Unknown; coverage 3/4; partial clearly labeled
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T04 — Scope empty
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo milestone không có leaf; evaluate và thử sign-off khi thiếu deliverable.
- **Expected (oracle gốc):** actual Unknown, no auto accepted
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T05 — T01 planned due A/B/C at as_of
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Từ BR-T01 đặt planned finish A/B/C trước as_of, D sau; evaluate cùng revision.
- **Expected (oracle gốc):** expected 90%, gap -40pp
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T06 — Add E to T05, E planned future
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Từ BR-T05 thêm E=400 due tương lai; evaluate current và original riêng.
- **Expected (oracle gốc):** current expected 54%, actual 30%, gap -24pp; original -40pp
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T07 — Task Cancelled but not removed by approved scope change
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Cancel một leaf chưa accepted nhưng không approve removal; tính lại progress và reason.
- **Expected (oracle gốc):** denominator unchanged, earned 0, inconsistency warning
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T08 — Split original unaccepted 100-weight leaf into two; only one accepted
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo mapping B0 leaf=100 sang hai current leaf; accept từng leaf, evaluate baseline sau từng bước.
- **Expected (oracle gốc):** baseline earned 0 for leaf; both accepted with approved mapping => 100
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T09 — Milestone due date 05/12/2026 Asia/Ho_Chi_Minh; now 05/12 23:59 local
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set timezone HCM và fake clock đúng 23:59 local ngày due; evaluate health.
- **Expected (oracle gốc):** not Overdue solely by deadline
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T10 — Same fixture at 06/12 00:00 local (05/12 17:00 UTC)
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Advance BR-T09 một phút qua midnight; bỏ schedule, giữ milestone unaccepted; evaluate health.
- **Expected (oracle gốc):** Overdue when unaccepted; even if schedule missing
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T11 — Current due future, B0 past; current gap 0, no other risk
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo current revision due tương lai, B0 quá hạn, gap 0; evaluate current và baseline flag.
- **Expected (oracle gốc):** current On Track, original missed flag retained
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T12 — Actual 100%, milestone sign-off absent
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Accept tất cả leaf nhưng chưa sign-off milestone; evaluate trước/sau due; thử auto transition.
- **Expected (oracle gốc):** Pending Acceptance, not accepted; overdue if due passed
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T13 — Overdue and critical blocker both true
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo due đã qua và blocker critical; evaluate health và reason list.
- **Expected (oracle gốc):** primary Overdue; both reasons
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T14 — No due, no schedule, no known risk
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo milestone chưa có due và schedule; evaluate health khi không có known risk.
- **Expected (oracle gốc):** Health Unknown/Needs Planning, not On Track
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T15 — Clarity 2/7
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Điền đúng 2/7 clarity fields hợp lệ; gọi readiness/clarify candidate builder.
- **Expected (oracle gốc):** 28.6%; Clarify, not Ready
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T011, T012, T013, T024, T025, T076; first candidate M1; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T16 — Clarity 7/7 but prerequisite In Progress
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Điền đủ 7/7 nhưng prerequisite chưa accepted; thử Ready/start, evaluate candidate.
- **Expected (oracle gốc):** not eligible; Unblock/prerequisite action
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T011, T012, T013, T024, T025, T076; first candidate M1; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T17 — A→B→C, add C→A cross-project
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo A→B→C ở hai project; thêm C→A qua command; kiểm tra graph trước/sau.
- **Expected (oracle gốc):** reject atomically and show cycle
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T011, T012, T013, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T18 — Agent says Done, test AC fail
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Import report Done với mandatory test Fail; thử apply và acceptance; xem trạng thái.
- **Expected (oracle gốc):** no Done, owner review/rework
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T024, T025, T044, T045, T046, T076; first candidate M2; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T19 — Priority factors [100,90,100,50,60]
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject 5 factor values đúng thứ tự weight registry; gọi score; assert raw precision và coverage.
- **Expected (oracle gốc):** 86.0, coverage 100%
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T030, T031, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T20 — [80,Unknown,75,50,Unknown]
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject missing Delay/Impact với các factor còn lại; tính weighted normalized score, coverage và auto eligibility.
- **Expected (oracle gốc):** 71.538... coverage 65%; no auto coding
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T030, T031, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T21 — High score task blocked, lower score Ready
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo B blocked score cao, A Ready score thấp; chạy candidate filter/rank/plan.
- **Expected (oracle gốc):** blocked coding excluded regardless of score
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T030, T031, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T22 — Same score/tier/coverage/due/continuity/activity for A/B
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo hai candidate giống mọi tie-break ngoại trừ UUID; đảo input order, chạy lại nhiều lần.
- **Expected (oracle gốc):** stable ID order; repeat deterministic
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T030, T031, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T23 — 480 availability, 60 buffer, no commitments
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set capacity 480, fixed buffer 60, commitments rỗng; generate plan với workload lớn hơn net.
- **Expected (oracle gốc):** net 420; scheduled <=420
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T028, T029, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T24 — 480 availability, 30 union commitment, 60 buffer
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Thêm commitment giao nhau có union 30 phút; tính net với buffer 60; kiểm tra slots không chồng.
- **Expected (oracle gốc):** net 390; overlapping commitment not double counted
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T028, T029, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T25 — Availability 0 or Unknown
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Chạy hai fixture availability explicit 0 và null; generate plan, kiểm tra distinct reason.
- **Expected (oracle gốc):** empty execution for 0; planning action for Unknown
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T028, T029, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T26 — Pinned 240 minutes with only 180 net
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Pin slot 240 trong draft có net 180; thử approve; đọc draft lại.
- **Expected (oracle gốc):** approval blocked, pin not silently removed
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T27 — Task A planned, B depends on A; A not accepted
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo A Ready, B depends A; plan A rồi thử start B trước khi A accepted; accept A và re-evaluate.
- **Expected (oracle gốc):** B conditional candidate only; cannot start B
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T28 — WIP cap 2, 2 In Progress; new Ready C
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo 2 In Progress và C Ready; thử start C rồi resume A; kiểm tra WIP và status.
- **Expected (oracle gốc):** cannot start C; resume existing eligible A allowed
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T030, T031, T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T29 — 60 min completed item + future replan
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve plan, hoàn thành item 60 phút, replan tương lai và carry-over hai lần.
- **Expected (oracle gốc):** history immutable, no duplicate task carry-over
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T30 — Forecast remaining 600, factor 1.25, 180 min/day, acceptance 30
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject 600 phút, factor 1.25, calendar 180/day, acceptance 30; chạy ba scenario theo rule factors.
- **Expected (oracle gốc):** day 5 base, day 4 optimistic, day 6 conservative
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T053, T054, T055, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T31 — Forecast external mandatory blocker release unknown
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo mandatory external blocker không có release date; forecast.
- **Expected (oracle gốc):** Unknown with reason, no date
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T053, T054, T055, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T32 — Forecast calendar confirmed zero through horizon
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set calendar zero trong toàn horizon; forecast.
- **Expected (oracle gốc):** NO_CAPACITY_IN_HORIZON, no date
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T053, T054, T055, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T33 — What-if move 120 min from B to A
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Chụp snapshot A/B; tạo what-if chuyển 120 phút B→A; chạy simulate và so sánh DB trước/sau.
- **Expected (oracle gốc):** scenario only; total capacity conserved, both impacts shown, no mutation
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T056, T057, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T34 — 30m Running, 20m paused, 40m Running
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start, advance 30, pause 20, resume 40, stop bằng fake clock; kiểm tra confirmed segments và task.
- **Expected (oracle gốc):** confirmed 70m; stop not Done
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T020, T021, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T35 — Crash heartbeat at 10:30, restart 14:00
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Persist heartbeat 10:30; simulate crash, restart 14:00; chạy recover, kiểm tra tail.
- **Expected (oracle gốc):** Interrupted, tail uncertain; no 3.5h credit
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T020, T021, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T36 — PC A 09:00–10:00, laptop B 09:30–10:30
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo segment A 09–10, B 09:30–10:30 khác device; aggregate union và unresolved allocation.
- **Expected (oracle gốc):** portfolio union 90m; overlap 30m uncertain; project allocation 30m each before resolution
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### BR-T37 — Confirmed checkpoint old 14 days, newer Pending
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo confirmed cũ 14 ngày và pending mới; mở context; kiểm tra chosen revision và warning.
- **Expected (oracle gốc):** show both, stale; context review before execution
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T022, T023, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T38 — Switch without complete checkpoint
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Switch đang Running mà checkpoint thiếu; chọn Pending; start task mới đủ điều kiện; kiểm tra old/new session.
- **Expected (oracle gốc):** pending recorded, old session closed; new session allowed if eligible
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T026, T027, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T39 — Active project inactivity 3/7 eligible completed days
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo project Active rồi advance 3/7 eligible completed days; repeat Paused; kiểm tra alert severity.
- **Expected (oracle gốc):** Review/Warning respectively; Paused suppress neglect
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T035, T036, T051, T052, T076; first candidate M3; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T40 — Project budget 8h/20h, actual 12h/15h, confirmed
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Seed budget và confirmed actual theo fixture; evaluate share delta, overage và warning.
- **Expected (oracle gốc):** share delta +40pp, overage 4h; alert
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T051, T052, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T41 — Rolling total sample 60m, no other risk
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Seed rolling sample 60 phút; gọi imbalance; kiểm tra không emit.
- **Expected (oracle gốc):** no share imbalance alert (<120m gate)
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T051, T052, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T42 — Same alert reevaluated 10 times within cooldown
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Trigger cùng notification 10 lần trong cooldown; inspect toast adapter và center; thử escalation.
- **Expected (oracle gốc):** one toast, center current; escalation at most once
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T035, T036, T051, T052, T076; first candidate M3; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T43 — Wake after 5 days, multiple overdue alerts
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Simulate sleep 5 ngày qua nhiều deadline; wake, reconcile notification; kiểm tra aggregate.
- **Expected (oracle gốc):** aggregate catch-up, no 5-day replay
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T035, T036, T051, T052, T076; first candidate M3; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T44 — Same report ID and payload imported twice
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Ingest report ID/hash giống nhau hai lần; kiểm tra candidate count và audit.
- **Expected (oracle gốc):** single candidate, idempotent no-op audit
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T45 — Same report ID, changed payload
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Ingest ID cũ payload khác; inspect conflict variants và state trước/sau.
- **Expected (oracle gốc):** conflict, preserve both
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T46 — Repo moved, watcher event missing
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Rename repo, drop watcher event; reconcile; verify stale, then relink correct repo.
- **Expected (oracle gốc):** project/history intact, stale/relink; reconcile finds update
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T47 — AI invalid schema or API offline
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Mock malformed AI output rồi offline; invoke assistant; kiểm tra mutation count và fallback.
- **Expected (oracle gốc):** no mutation; manual fallback
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T058, T059, T060, T061, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T48 — Two devices same deadline edit offline
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Từ cùng base, offline edit due ở A/B, push lần lượt; kiểm tra CAS conflict và original versions.
- **Expected (oracle gốc):** explicit conflict, no last-write-wins
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### BR-T49 — Remote tombstone vs stale local edit
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Delete remote, local offline stale edit; push; check tombstone và conflict.
- **Expected (oracle gốc):** no silent resurrection; conflict retained
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### BR-T50 — Backup checksum invalid
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Corrupt checksum backup fixture; thử restore; hash DB gốc và kiểm tra safe mode.
- **Expected (oracle gốc):** original DB unchanged, restore blocked
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T007, T008, T076, T077, T078; first candidate M0; full feature verification M0; regression T076. **NOT_RUN.**

#### BR-T51 — Account switch while pending outbox
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Queue mutation account A; logout/switch B; attempt sync; inspect network requests/outbox ownership.
- **Expected (oracle gốc):** no upload old dataset to new account without approval
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### BR-T52 — Settings weights sum 105 or negative
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Try activate weights tổng 105 rồi có số âm; verify active version unchanged.
- **Expected (oracle gốc):** reject config; previous valid version active
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T005, T006, T028, T029, T076; first candidate M0; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T53 — Reopen accepted prerequisite with Done dependent
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Accept A và B phụ thuộc A; reopen A; review dependent B/history và new execution eligibility.
- **Expected (oracle gốc):** dependent review-required, no new dependent execution until review; history remains
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T011, T012, T013, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T54 — Two milestones weights points vs minutes, no rollup weights
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo milestone minutes và points không có rollup weights; query aggregate/per-milestone.
- **Expected (oracle gốc):** project aggregate Unknown, per-milestone valid
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T55 — Changed deadline after plan approval
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve plan, đổi current due bằng revision; re-evaluate, check proposed plan vs approved.
- **Expected (oracle gốc):** replan suggestion, existing plan retained, baseline immutable
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T032, T033, T034, T056, T057, T076; first candidate M3; full feature verification M5; regression T076. **NOT_RUN.**

#### BR-T56 — Quiet hours suppress toast, overdue active
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set quiet hours, generate overdue alert; kiểm tra toast suppressed và center entry.
- **Expected (oracle gốc):** notification center still shows risk
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T035, T036, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T57 — Report contains command or path outside authorized root
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Import report có command/path escape; kiểm tra quarantine, no process invocation và no mutation.
- **Expected (oracle gốc):** not executed; quarantine invalid ref, no mutation
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T58 — Restore while cloud enabled
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Restore older DB khi sync enabled; check pause, receipt reconciliation và không replay trước approval.
- **Expected (oracle gốc):** sync paused; reconcile before resume, no stale replay
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### BR-T59 — Git new commit, no task acceptance
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo commit mới trên repo task chưa accepted; reconcile; assert activity and unchanged progress.
- **Expected (oracle gốc):** activity updated, no progress credit
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### BR-T60 — 3 completed eligible days after anchor; calendar includes vacation
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set calendar có vacation; advance qua 3 eligible completed days thực tế; evaluate từng ngày.
- **Expected (oracle gốc):** vacation excluded, no premature neglect
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T035, T036, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T61 — Ready task has no prior session/checkpoint
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo task Ready chưa từng có session/checkpoint; evaluate eligibility/start.
- **Expected (oracle gốc):** eligible if all other gates pass; no artificial context blocker
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T022, T023, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### BR-T62 — Replan after 2h of a 4h availability interval elapsed, no other reservations
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set 4h availability; advance 2h; replan; verify future minutes <=120 trước buffer.
- **Expected (oracle gốc):** max 2h remaining before buffer, no reuse elapsed time
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T032, T033, T034, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### BR-T63 — Original B0 expected 90%, current actual 30% after scope change
- **Setup:** E0 / DOMAIN; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Dùng B0/current khác denominator; query gap; verify pair matching và historical record.
- **Expected (oracle gốc):** do not calculate mixed-denominator gap; display paired revisions
- **Evidence:** Assert raw result, reason codes, input unchanged; for mutation commands inspect before/after revision.
- **Candidate tasks:** T014, T015, T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### BR-T64 — Concurrent repo write changes expected hash after approval
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve writeback expected hash H; external edit tạo H2 trước write; attempt apply, inspect intent/status và preserved bytes.
- **Expected (oracle gốc):** write-back conflict, no mark Applied until reconciled
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**


### 5.3 UX — UI_UX_DESIGN.md (40 cases)

#### UX-T01 — First launch offline
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start app trên profile Windows mới, disable network; hoàn thành onboarding không đăng nhập.
- **Expected (oracle gốc):** Local workspace works without account; optional setup skipped
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T007, T008, T076; first candidate M0; full feature verification M0; regression T076. **NOT_RUN.**

#### UX-T02 — Project lacks estimate
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo task mandatory thiếu estimate; mở project và Overview; kiểm tra placeholder, coverage, action.
- **Expected (oracle gốc):** Unknown progress/coverage per rule; actionable missing inputs
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T016, T017, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T03 — Active + Overdue, Paused + Overdue
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo Active+Overdue và Paused+Overdue; filter theo lifecycle rồi health; kiểm tra cả hai nhãn.
- **Expected (oracle gốc):** Separate lifecycle and health; no misleading healthy state
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T009, T010, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T04 — Open top risk in dashboard
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Từ Overview chọn risk cao nhất; đếm thao tác đến detail và reason.
- **Expected (oracle gốc):** ≤2 interactions to project detail and reason
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T018, T019, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T05 — No daily capacity configured
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Xóa cấu hình availability; mở Today; kiểm tra không có capacity giả và mở cấu hình.
- **Expected (oracle gốc):** No fake 8h; configure/review action
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T028, T029, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T06 — Explicit zero capacity
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Đặt availability 0; generate Today; mở unscheduled reasons.
- **Expected (oracle gốc):** No execution auto-plan; unscheduled reason
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T028, T029, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T07 — Task missing scope/AC
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo task thiếu scope/AC; mở detail; thử nút coding; mở Clarify.
- **Expected (oracle gốc):** Clarify visible; coding start unavailable
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T024, T025, T076; first candidate M1; full feature verification M2; regression T076. **NOT_RUN.**

#### UX-T08 — Dependency incomplete
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo dependency chưa accepted; mở detail, click Unblock/review và target link; thử override.
- **Expected (oracle gốc):** Unblock/review, link target; priority cannot bypass
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T024, T025, T076; first candidate M1; full feature verification M2; regression T076. **NOT_RUN.**

#### UX-T09 — 100% tasks without milestone acceptance
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Accept tất cả leaf nhưng chưa milestone sign-off; mở roadmap/detail; kiểm tra review action.
- **Expected (oracle gốc):** Pending Acceptance and review action
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T011, T012, T013, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T10 — Add scope 600→1000, earned 300
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve B0=600, accept 300, add 400; mở diff và progress pairs.
- **Expected (oracle gốc):** B0 50%, current 30%, diff shown; no rewrite
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T014, T015, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T11 — Git commit observed
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Commit repo test; refresh Git; so sánh status, earned và activity UI.
- **Expected (oracle gốc):** Git activity changes, task remains unaccepted
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### UX-T12 — Approved plan and changed priority
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve Today; đổi priority; mở plan và replan indicator; không approve proposal.
- **Expected (oracle gốc):** Proposal indicator, approved plan unchanged
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T032, T033, T034, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T13 — Replan with pinned/completed item
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Pin item, complete item khác; generate replan đủ/thiếu capacity; inspect preview và protected slots.
- **Expected (oracle gốc):** Protected items remain; conflict if impossible
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T032, T033, T034, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T14 — Resume after 14 days
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set checkpoint cũ 14 ngày + pending mới; mở Resume; kiểm tra nguồn và review route.
- **Expected (oracle gốc):** Context stale, confirmed vs pending report, review action
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T022, T023, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### UX-T15 — Switch project without completed checkpoint
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start A, switch B, bỏ trống checkpoint bắt buộc; chọn Pending; reopen A.
- **Expected (oracle gốc):** Save Pending permitted; old session handled safely
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T026, T027, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### UX-T16 — Sleep/crash during session
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start session; sleep hoặc kill/restart; mở session recovery và correction.
- **Expected (oracle gốc):** Interrupted/pause, no downtime credited; correction review
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T020, T021, T076; first candidate M2; full feature verification M2; regression T076. **NOT_RUN.**

#### UX-T17 — Agent duplicate / invalid / conflicting report
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Import duplicate, malformed và same-ID/different-hash report; xem các entry tương ứng trong Inbox.
- **Expected (oracle gốc):** Dedup/quarantine/conflict respectively, no silent mutation
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### UX-T18 — Source moved
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Rename repo; refresh; click Relink; kiểm tra history trước/sau.
- **Expected (oracle gốc):** Relink action; project and history intact
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### UX-T19 — What-if scenario stale
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Generate what-if rồi đổi source revision; thử approve từ màn hình cũ.
- **Expected (oracle gốc):** Recalculate/compare before approval
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T056, T057, T062, T063, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### UX-T20 — AI quota/offline
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Mock quota/offline AI; mở assistant; chạy request rồi manual fallback.
- **Expected (oracle gốc):** Manual fallback; core works
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T058, T059, T062, T063, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### UX-T21 — Cloud conflicting deadline
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Hai client tạo deadline conflict; mở Inbox diff; chọn local/remote/merge và preview B0.
- **Expected (oracle gốc):** Base/local/remote diff, owner choice, B0 preserved
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T22 — Restore invalid backup
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Chọn backup sai checksum; thử restore; verify error, DB cũ vẫn mở được.
- **Expected (oracle gốc):** Safe error, old DB retained
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T007, T008, T076; first candidate M0; full feature verification M0; regression T076. **NOT_RUN.**

#### UX-T23 — Close to tray then Exit
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Bấm X, verify tray/worker; mở lại; chọn Exit và verify process/worker dừng.
- **Expected (oracle gốc):** Close keeps workers; Exit actually stops
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T003, T004, T073, T074, T075, T076; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T24 — Hotkey collision
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Đăng ký hotkey trùng trước launch; mở app; dùng tray fallback, đổi hotkey.
- **Expected (oracle gốc):** Non-blocking warning and tray fallback
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T003, T004, T073, T074, T075, T076; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T25 — Quiet hours and missed alerts
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Set quiet hours; tạo alert; simulate wake nhiều ngày; mở center và catch-up.
- **Expected (oracle gốc):** In-app history and grouped catch-up, no flood
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T035, T036, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T26 — Change filters then slow response returns
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Đổi filter A→B trong lúc query A delay; trả B rồi A; inspect selected/filter results.
- **Expected (oracle gốc):** No stale result overwrite; selection preserved where possible
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T018, T019, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T27 — Keyboard-only entire Today flow
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Dùng Tab/Shift+Tab/Enter/Esc và shortcuts để approve, start, pause, checkpoint Today không mouse.
- **Expected (oracle gốc):** Navigate, approve, start, pause, checkpoint without mouse
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T026, T027, T037, T038, T076; first candidate M2; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T28 — DPI 100–200%, compact monitor
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Chạy app ở 100/125/150/200% DPI và compact resolution; mở dialog, scroll, verify required actions.
- **Expected (oracle gốc):** No inaccessible modal button or cut-off required text
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T073, T074, T075, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T29 — Dark/light/high contrast
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Đổi dark/light/high contrast; inspect icon+text, focus ring và trạng thái disabled.
- **Expected (oracle gốc):** Status independent of color; focus visible
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T001, T002, T073, T074, T075, T076; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T30 — Screen reader / chart
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Bật Narrator; đi qua chart/table/session timer; kiểm tra UIA labels, alternative summary và announcements.
- **Expected (oracle gốc):** Descriptive labels, table summary, no heartbeat spam
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T073, T074, T075, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T31 — Long Vietnamese title / invalid form
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Nhập tiêu đề tiếng Việt dài, field invalid; submit; verify wrap/full tooltip và focus lỗi đầu tiên.
- **Expected (oracle gốc):** Wrap/full label, inline error, focus first invalid
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T001, T002, T018, T019, T073, T074, T075, T076; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T32 — 20 projects / 10k tasks
- **Setup:** E6 / PERF; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Seed 20 project/10k tasks; đo warm/cold, scroll/filter; inspect virtualization và responsiveness.
- **Expected (oracle gốc):** Paging/virtualization, measured open targets not assumed
- **Evidence:** Record hardware, version, seed, timings, CPU/RAM and sample counts; attach raw sanitized measurements.
- **Candidate tasks:** T073, T074, T075, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T33 — Pending writeback + conflict
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo writeback intent pending và external edit; mở Inbox; verify diff/conflict, không hiện applied.
- **Expected (oracle gốc):** Preview and compare, not false success
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### UX-T34 — Credential input / diagnostics
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Nhập sentinel credential vào protected settings; export diagnostics, log, toast; scan sentinel.
- **Expected (oracle gốc):** No secret echo in logs, export, notifications
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T007, T008, T073, T074, T075, T076; first candidate M0; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T35 — Two devices overlapping sessions
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Sync hai session overlap; mở analytics và resolution; kiểm tra aggregate trước/sau.
- **Expected (oracle gốc):** Flag overlap, corrected aggregate avoids double count
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### UX-T36 — Owner changes rule weights invalid total
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Nhập weights tổng khác 100; Save draft nếu hỗ trợ; thử activate; verify active rule unchanged.
- **Expected (oracle gốc):** Save draft allowed if policy; activation blocked
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T028, T029, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T37 — Archived project deep link
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Archive project rồi mở deep link lịch sử; thử mutation; thử ID đã mất.
- **Expected (oracle gốc):** Valid history/read-only view or safe missing target
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T009, T010, T018, T019, T076; first candidate M1; full feature verification M1; regression T076. **NOT_RUN.**

#### UX-T38 — No forecast data
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo forecast thiếu capacity/estimate; mở recovery; kiểm tra unknown reason và không có ngày giả.
- **Expected (oracle gốc):** Unknown with missing capacity/estimate; no invented date
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T053, T054, T055, T062, T063, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### UX-T39 — Catch-up daily review
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Bỏ qua daily review, advance next day; mở catch-up; carry-over 2 lần, verify task ID.
- **Expected (oracle gốc):** Carry-over preserves original task ID
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T032, T033, T034, T037, T038, T076; first candidate M3; full feature verification M3; regression T076. **NOT_RUN.**

#### UX-T40 — Plan block finished, task not accepted
- **Setup:** E2 / WINDOWS; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Kết thúc plan time block nhưng task chưa AC; mở Today và task detail; kiểm tra hai trạng thái.
- **Expected (oracle gốc):** Plan completion and task status distinct
- **Evidence:** Capture screenshot/route/automation IDs + persisted state where relevant; do not rely on color alone.
- **Candidate tasks:** T026, T027, T032, T033, T034, T037, T038, T076; first candidate M2; full feature verification M3; regression T076. **NOT_RUN.**


### 5.4 INT — INTEGRATION_SPEC.md (50 cases)

#### INT-T01 — Link repo / duplicate path
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Init repo temp, link đúng root, thử link alias/case/path trùng; assert identity/binding count.
- **Expected (oracle gốc):** Correct identity; reject duplicate binding
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T02 — Detached HEAD/unborn/SHA256 repo
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo repo unborn, detached HEAD và SHA-256 nếu Git hỗ trợ; scan từng fixture; nullable metadata đúng.
- **Expected (oracle gốc):** Nullable branch/HEAD correct, no crash
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T03 — Unicode rename and NUL status
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Tạo file unicode, newline và rename; đọc porcelain NUL output; compare path bytes và states.
- **Expected (oracle gốc):** Accurate safe refs, no localized parser
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T04 — Git timeout / malicious config
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject Git timeout, config/hook canary không an toàn; chạy read-only scan; assert cancel, không có canary execution.
- **Expected (oracle gốc):** Bounded cancellation; no unsafe execution
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T05 — Repo moved
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Move repo khi đã có history; scan; relink preview đúng root; confirm project/checkpoint không mất.
- **Expected (oracle gốc):** Retain task/checkpoint, stale, relink preview
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T06 — Watcher event burst/overflow
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Phát burst thay đổi và simulate watcher overflow; đợi debounce qua fake clock; periodic reconcile.
- **Expected (oracle gốc):** Coalesce, periodic reconcile finds changes
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T07 — Partial report write
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Ghi report JSON nửa chừng rồi hoàn tất atomic publish; scan từng thời điểm; verify stable import.
- **Expected (oracle gốc):** Wait stable; no premature candidate
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T08 — Path escape/junction/oversize
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Thử ../, symlink/junction ra ngoài root và oversized payload trong sandbox; scan; verify reject/quarantine.
- **Expected (oracle gốc):** Reject/quarantine metadata
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T09 — Markdown ambiguous date/id
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Import Markdown với date mơ hồ và ID trùng; inspect mapping preview; không approve tự động.
- **Expected (oracle gốc):** Null/issue, no automatic approval
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T042, T043, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T10 — Reimport same plan
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Import và confirm plan, reimport byte-identical; inspect count, revision và duplicate receipts.
- **Expected (oracle gốc):** No duplicate task or scope
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T042, T043, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T11 — Missing row on import
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Xóa một row khỏi input; reimport; kiểm tra explicit removal proposal, giữ dữ liệu gốc.
- **Expected (oracle gốc):** No delete; explicit removal proposal
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T042, T043, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T12 — Manifest cyclic parent/dependency
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Validate manifest có cyclic parent/dependency; attempt import transaction; verify graph unchanged.
- **Expected (oracle gốc):** Reject semantic invalid
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T042, T043, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T13 — Scope change after approved baseline
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve B0; modify manifest scope; preview/approve new revision; compare B0 hash.
- **Expected (oracle gốc):** New revision only; B0 unchanged
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T042, T043, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T14 — Valid report from Codex/Claude
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Publish valid Codex và Claude reports khác ID; ingest; inspect provenance và pending state.
- **Expected (oracle gốc):** PendingReview with provenance
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T15 — Same ID/hash reimport
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Replay identical ID/hash sau restart; compare candidate count, audit và receipt.
- **Expected (oracle gốc):** Idempotent no duplicate
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T16 — Same ID/different hash
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Replay same ID/different content; verify conflict variants, no status change.
- **Expected (oracle gốc):** Conflict, preserve variants
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T17 — Unknown project/task or stale revision
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Ingest unknown project/task và stale base revision; inspect mapping/stale state, no mutation.
- **Expected (oracle gốc):** Mapping/review, no mutation
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T18 — Agent Done and missing AC
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Send status Done với missing AC; review proposal; attempt acceptance; check status/earned.
- **Expected (oracle gốc):** Candidate InReview, no progress
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T19 — Report contains shell/prompt injection
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Send unsupported command field và prompt injection text; assert no process start, no unauthorized write.
- **Expected (oracle gốc):** No execution, reject unsupported field
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T20 — Evidence file missing/hash changed
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Reference file missing rồi changed hash; validate evidence before acceptance; verify stale/unverified.
- **Expected (oracle gốc):** Unverified/stale, acceptance gate
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T21 — Approve then task revision changes
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Load review preview, mutate aggregate via other command, approve stale revision; verify reject.
- **Expected (oracle gốc):** Stale preview; no apply
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T22 — Writeback source hash unchanged
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve writeback unchanged source hash; stage/replace/readback; retry; check one applied intent.
- **Expected (oracle gốc):** Readback reconciles intent once
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T23 — Crash before/after replacement
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Kill at before replace và after replace before DB commit; restart recovery each; compare base/postimage.
- **Expected (oracle gốc):** Retry base or reconcile postimage
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T24 — Concurrent external file edit
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject external edit sau preview/trước replace và sau replace; inspect conflict, preserve actual bytes.
- **Expected (oracle gốc):** Conflict and preserved replaced bytes; no auto rollback
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T25 — Unsupported filesystem / lock
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Simulate file lock/unsupported FS; try writeback; verify manual export and old source untouched.
- **Expected (oracle gốc):** Manual export fallback
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T047, T048, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T26 — Remote page next/PR issue duplicate
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Mock paginated issue/PR/MR responses including duplicate; scan; verify normalized mapping and bounded pages.
- **Expected (oracle gốc):** Bounded paging, correct normalized identity
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T049, T050, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T27 — 401/403/429/5xx
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Return 401,403,429 Retry-After,500 separately; assert backoff/re-auth and cached stale state.
- **Expected (oracle gốc):** Appropriate auth/retry and cached stale data
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T049, T050, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T28 — Remote 404/partial page
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Return 404 and incomplete page; verify existing linked entities not deleted.
- **Expected (oracle gốc):** No implicit deletion
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T049, T050, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T29 — AI unavailable/budget/timeout
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Mock AI timeout, offline và budget exhausted; invoke request; assert no paid retry beyond policy, no mutation.
- **Expected (oracle gốc):** Core unchanged, manual fallback
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T058, T059, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### INT-T30 — AI proposal unsupported op or fabricated source
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Return unsupported AI op và unknown source ref; validate proposal; reject/quarantine.
- **Expected (oracle gốc):** Reject invalid output
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T060, T061, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### INT-T31 — AI input changed during request
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start AI call then mutate source revision; return response; mark stale; attempt apply.
- **Expected (oracle gốc):** Stale review, no mutation
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T060, T061, T076; first candidate M5; full feature verification M5; regression T076. **NOT_RUN.**

#### INT-T32 — Secret fixture in export/report
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Insert canary secret into allowed test input; preview/send/export/log; inspect serialized payload and outputs.
- **Expected (oracle gốc):** No external transmission/log raw secret
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T058, T059, T060, T061, T076; first candidate M5; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T33 — Local offline edit then restart
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Offline create accepted local command; kill/restart; inspect domain state and persistent outbox together.
- **Expected (oracle gốc):** Domain + outbox durable
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T067, T068, T069, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T34 — Push ack lost
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Push once commit server, drop ack; replay same change ID; assert one sequence and same receipt.
- **Expected (oracle gốc):** Same change ID receipt, one sequence
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T067, T068, T069, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T35 — Batch cross-aggregate invariant fails
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Send typed group violating cross-aggregate invariant; assert rollback all in group, dependent deferred.
- **Expected (oracle gốc):** Atomic group rollback, dependent deferred
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T064, T065, T066, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T36 — Pull replay/cursor gap/schema unsupported
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Pull duplicate page, gap sequence, unsupported schema in separate cases; inspect cursor and data.
- **Expected (oracle gốc):** No duplicate, stop at gap, no silent advance
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T067, T068, T069, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T37 — Pull conflict capture then crash
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Inject crash before durable conflict/cursor commit and after commit before ack; restart, replay, ack.
- **Expected (oracle gốc):** Durable conflict/cursor, ack safe
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T067, T068, T069, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T38 — Two devices change deadline
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Two devices same base offline edit deadline, reconnect; verify CAS conflict, preserve both, resolve owner.
- **Expected (oracle gốc):** Three-way review, no last-write-wins
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T39 — Offline sessions overlap
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Create overlapping offline segments on devices; sync; check union, attribution unresolved, resolve.
- **Expected (oracle gốc):** Union portfolio time, attribution review
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T40 — Delete vs offline edit
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Delete on A and stale edit B; sync; verify tombstone and no resurrect.
- **Expected (oracle gốc):** Tombstone visibility, no resurrection
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T41 — Different account/revoked device
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Queue account A data, switch B and try push; revoke device and retry; assert deny and local preserved.
- **Expected (oracle gốc):** Denied; local preserved
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T42 — Cross-user read/write/direct CRUD
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Use two authenticated sandbox users; attempt cross-user GET/push/pull, direct table CRUD incl owner field spoof; verify deny.
- **Expected (oracle gốc):** Deny at server and RLS
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T064, T065, T066, T076, T077, T078; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T43 — Snapshot+concurrent changes
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Start paged snapshot at fixed watermark; write concurrent change; finish bootstrap, pull from watermark; compare all IDs.
- **Expected (oracle gốc):** Pinned watermark, then pull without gap
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T067, T068, T069, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T44 — Restore old DB/cloud binding
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Restore old local backup with cloud enabled; verify pause; compare receipts and explicit rebootstrap/reconcile preview.
- **Expected (oracle gốc):** Pause, receipt check/rebootstrap preview
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076, T077, T078; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T45 — Local backup restore invalid
- **Setup:** E1 / SQLITE; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Try restore damaged backup into active test workspace; verify original DB hash and data unchanged.
- **Expected (oracle gốc):** Original database preserved
- **Evidence:** Assert persisted rows/revisions/audit, reopen DB; integrity_check + foreign_key_check where relevant.
- **Candidate tasks:** T007, T008, T076, T077, T078; first candidate M0; full feature verification M0; regression T076. **NOT_RUN.**

#### INT-T46 — Queue flood / many repos
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Generate large watcher/command queue and many repos, cancel/reconcile; measure queue bound, UI latency and recovery.
- **Expected (oracle gốc):** Bounded memory/time, UI responsive
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T039, T040, T041, T076; first candidate M4; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T47 — Sync command unknown/extra payload
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Push unknown command and extra unallowlisted field; verify UNSUPPORTED_COMMAND, no arbitrary mutation.
- **Expected (oracle gốc):** UNSUPPORTED_COMMAND; no generic mutation
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T064, T065, T066, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T48 — Repo source projection synced to other PC
- **Setup:** E5 / CLOUD; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Sync source projection PC→laptop without local repo; verify binding/path absent, no write until reconcile.
- **Expected (oracle gốc):** No path/source write until actual repo reconciled
- **Evidence:** Capture sanitized server receipts, CAS revision, cursor, RLS result, local/server state; no production data.
- **Candidate tasks:** T070, T071, T072, T076; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

#### INT-T49 — Owner approves subset of report
- **Setup:** E3 / GIT; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Approve only subset of report proposal; inspect exact fields/audit; reject stale second application.
- **Expected (oracle gốc):** Only approved fields commit, audit exact diff
- **Evidence:** Record Git status/HEAD, input hashes, command log, candidate/audit counts; no unsafe process or remote writes.
- **Candidate tasks:** T044, T045, T046, T076; first candidate M4; full feature verification M4; regression T076. **NOT_RUN.**

#### INT-T50 — Disconnect cloud/API provider
- **Setup:** E4 / HTTP; FX-BASE + fixture theo Given; feature và prerequisite đã sẵn sàng.
- **Procedure:** Disconnect cloud, remote and AI individually while local data exists; operate core and inspect local data.
- **Expected (oracle gốc):** Local core unaffected, no data delete
- **Evidence:** Capture sanitized requests, status/retry counts, source revision and DB diff; no secret or paid calls in CI.
- **Candidate tasks:** T070, T071, T072, T076, T077, T078; first candidate M6; full feature verification M6; regression T076. **NOT_RUN.**

## 6. Direct FR acceptance traceability (56 requirements)

Kiểm tra từng AC gốc bằng command/UI thuộc task đã mapping. Đây là obligation riêng: một mã FR xuất hiện trong TASKS không chứng minh đã đạt AC. Với mỗi hàng, dựng dữ liệu hợp lệ và một negative case theo AC, thao tác chức năng mô tả, assert acceptance criteria, audit/DB khi có mutation. Lưu `FR-xxx` evidence link về run IDs tương ứng; bổ sung direct test khi 169 case chưa đủ. Gate chính thức lấy ROADMAP §12. T076 kiểm tra toàn bộ; T078 owner sign-off.

| FR | Primary gate | Acceptance requirement (original AC) | Candidate tasks |
|---|---|---|---|
| FR-001 | G-M1 | Tạo project không repo được; archive không mất lịch sử; khôi phục được | T009, T010 |
| FR-002 | G-M1 | Paused loại khỏi hàng đợi tự động; vẫn xem deadline và ngày review; completed cần xác nhận mục tiêu | T009, T010 |
| FR-003 | G-M1 | Có filter, sort, search; số liệu khớp dữ liệu; Unknown không hiện 0% | T018, T019 |
| FR-004 | G-M1 | Từ dashboard truy cập chi tiết trong tối đa 2 thao tác | T009, T010, T018, T019 |
| FR-005 | G-M1 | Hiện Needs Planning và chỉ rõ trường thiếu, đề xuất hành động làm rõ | T009, T010, T016, T017, T018, T019 |
| FR-006 | G-M3 | Dự án pause có lý do, ngày review; app cảnh báo nếu vượt capacity | T009, T010, T028, T029 |
| FR-010 | G-M1 | Mọi task gắn milestone hoặc backlog chưa lập lịch; không đếm trùng parent/child | T011, T012, T013, T018, T019 |
| FR-011 | G-M1 | Lưu baseline bất biến theo revision; deadline mới có lý do và lịch sử | T011, T012, T013, T014, T015 |
| FR-012 | G-M1 | Có thể lưu draft chưa đầy đủ; task Ready phải vượt readiness gate | T011, T012, T013, T018, T019, T024, T025 |
| FR-013 | G-M1 | Done cần evidence hoặc xác nhận owner; reopen lưu lịch sử; cancelled không tính done | T011, T012, T013, T024, T025 |
| FR-014 | G-M1 | Chặn cycle; task chưa đủ dependency không được auto-plan; chỉ rõ blocker | T011, T012, T013 |
| FR-015 | G-M1 | Milestone chỉ Done khi tiêu chí bắt buộc đạt và owner xác nhận; không tự Done khi task đạt 100% | T011, T012, T013, T014, T015, T018, T019 |
| FR-016 | G-M1 | Có diff, lý do, thời điểm, người/tác nhân thay đổi; giữ baseline cũ | T014, T015 |
| FR-020 | G-M1 | Chỉ tính task lá Done; nếu thiếu weight quan trọng hiển thị Unknown/partial coverage | T016, T017 |
| FR-021 | G-M1 | Hiển thị actual, expected, gap theo điểm %; không giả định có lịch khi chưa nhập | T014, T015, T016, T017 |
| FR-022 | G-M1 | Hiện lý do, dữ liệu nguồn và timestamp; overdue chưa hoàn thành có ưu tiên cảnh báo | T016, T017 |
| FR-023 | G-M1 | Xem lại trạng thái theo ngày; không sửa ngược lịch sử khi đổi plan | T014, T015, T016, T017 |
| FR-024 | G-M5 | Không forecast nếu thiếu capacity hoặc estimate; hiển thị giả định và độ tin cậy; phân biệt baseline/current/forecast | T053, T054, T055, T062, T063 |
| FR-025 | G-M5 | Đề xuất giảm scope, tăng capacity, dời mốc hoặc gỡ blocker; owner duyệt; không tự đổi baseline | T035, T036, T056, T057, T062, T063 |
| FR-030 | G-M2 | Lưu thời gian active, loại pause; switch yêu cầu checkpoint hoặc đánh dấu pending | T020, T021, T026, T027 |
| FR-031 | G-M2 | Lưu draft và lịch sử; không bắt nhập lại thông tin tự thu thập; không lưu secrets | T022, T023, T026, T027 |
| FR-032 | G-M4 | Phân biệt dữ liệu checkpoint với Git mới; cảnh báo stale/conflict; có nút mở IDE/repo/docs | T022, T023, T026, T027, T039, T040, T041 |
| FR-033 | G-M2 | Session bị gián đoạn được gắn Interrupted; người dùng xác nhận giờ kết thúc; không tính toàn bộ downtime | T020, T021, T026, T027 |
| FR-034 | G-M4 | Phân biệt thời gian session, Git activity, idle; correction có lịch sử; không suy đoán giờ làm chỉ từ commit | T020, T021, T051, T052 |
| FR-035 | G-M4 | Report hợp lệ tạo candidate; duplicate không tạo bản ghi mới; owner có thể sửa/xác nhận | T022, T023, T026, T027, T044, T045, T046 |
| FR-040 | G-M3 | Hiện deadline, risk, dự án quên, task dang dở, capacity và đề xuất kế hoạch | T035, T036, T037, T038 |
| FR-041 | G-M3 | Không xếp quá capacity; việc không vừa nằm unscheduled kèm lý do | T028, T029, T037, T038 |
| FR-042 | G-M3 | Mỗi item có project/task, duration, lý do; task blocked chỉ xếp hành động gỡ blocker | T032, T033, T034, T037, T038 |
| FR-043 | G-M3 | Không ghi đè item pinned/completed; thay đổi plan có lịch sử; không tự sinh task giả | T032, T033, T034, T037, T038 |
| FR-044 | G-M3 | Carry-over giữ liên kết task gốc, không nhân bản; đề xuất ngày mai | T032, T033, T034, T037, T038 |
| FR-045 | G-M4 | So sánh plan/actual theo tuần; lưu quyết định pause/resume/replan | T051, T052 |
| FR-050 | G-M3 | Hiển thị từng thành phần, trọng số, tổng và lý do; trọng số có version | T030, T031, T037, T038 |
| FR-051 | G-M3 | Paused/archived/cancelled loại khỏi execution; task blocked chuyển sang unblock; task mơ hồ chuyển clarify | T030, T031, T037, T038 |
| FR-052 | G-M3 | Owner có thể ưu tiên khác; ghi nhận lý do; không tự đổi baseline | T030, T031, T037, T038 |
| FR-053 | G-M4 | Không cam kết lịch bất khả thi; hiển thị trade-off nếu ưu tiên A thay B | T051, T052 |
| FR-060 | G-M4 | Repo mất/di chuyển không mất task; trạng thái stale rõ; read-only mặc định | T039, T040, T041 |
| FR-061 | G-M4 | Bắt thay đổi file/repo và khôi phục event bị lỡ; lỗi sync không làm crash app | T039, T040, T041 |
| FR-062 | G-M4 | Preview diff, validate, stable ID; nội dung Markdown mơ hồ phải review; không tự ghi đè | T042, T043, T047, T048 |
| FR-063 | G-M4 | Schema version, report ID, project/task ID, source/time, evidence; duplicate idempotent; lỗi quarantine | T044, T045, T046, T047, T048 |
| FR-064 | G-M4 | Có cấu hình mapping source, xác thực, pagination/rate limit, offline fallback; không push/delete tự động | T049, T050 |
| FR-065 | G-M4 | Commit chỉ là activity/evidence candidate; không tự đổi Done khi chưa đủ AC | T039, T040, T041, T044, T045, T046, T047, T048, T049, T050 |
| FR-070 | G-M0 | Đóng window không dừng monitoring khi bật tray; Exit thực sự dừng; hotkey conflict có fallback | T001, T002, T003, T004, T073, T074, T075 |
| FR-071 | G-M3 | Có giải thích, open relevant screen, snooze/dismiss, cooldown, quiet hours | T035, T036, T037, T038 |
| FR-072 | G-M4 | Chỉ dùng session đáng tin cậy; không cảnh báo neglect cho paused trừ review due | T051, T052 |
| FR-073 | G-M4 | Không phát hàng loạt cảnh báo cũ; tổng hợp theo project; log có trạng thái | T051, T052 |
| FR-080 | G-M2 | Goal, scope, input/output, dependency, AC, next action, estimate; thiếu mục bắt buộc không Ready | T024, T025 |
| FR-081 | G-M2 | Không sửa nội dung task gốc khi chưa duyệt; link tới task cần làm rõ | T024, T025 |
| FR-082 | G-M5 | Output có schema, source refs, giả định; review diff trước apply; không phát minh trạng thái | T060, T061, T062, T063 |
| FR-083 | G-M5 | Chỉ đọc nguồn được cấp; dữ kiện không chắc được gắn nhãn; không tự thay đổi deadline/status | T060, T061, T062, T063 |
| FR-084 | G-M5 | App core hoạt động khi AI lỗi/offline; không gửi secrets; lưu token ở Windows protected storage | T058, T059, T062, T063 |
| FR-085 | G-M5 | Câu trả lời dẫn tới task/milestone/source và thời điểm; không tự chạy code hay điều phối agent toàn phần | T060, T061, T062, T063 |
| FR-090 | G-M1 | Backup nhất quán; thử restore thành công; export không kèm credential; lỗi không phá DB cũ | T005, T006, T007, T008, T018, T019, T073, T074, T075, T076, T077, T078 |
| FR-091 | G-M6 | Offline tạo dữ liệu; reconnect sync idempotent; dữ liệu user khác không truy cập được | T064, T065, T066, T067, T068, T069, T076, T077, T078 |
| FR-092 | G-M6 | Không silent overwrite plan/status; cho chọn local/remote/merge; delete đồng bộ có khả năng khôi phục theo retention | T064, T065, T066, T070, T071, T072, T076, T077, T078 |
| FR-093 | G-M6 | Cấu hình lưu qua restart; reset có xác nhận; giờ lưu UTC, hiển thị timezone | T001, T002, T003, T004, T005, T006, T007, T008, T028, T029, T073, T074, T075, T076, T077, T078 |
| FR-094 | G-M6 | Disconnect không xóa local data; credential revoke riêng; không đồng bộ source code mặc định | T064, T065, T066, T067, T068, T069, T070, T071, T072, T073, T074, T075, T076, T077, T078 |

## 7. Workflow E2E journeys (22)

Mỗi journey chạy với fixture riêng trên build thật, chụp state trước/sau mỗi bước và restart tại ít nhất một persisted checkpoint nếu phù hợp. Negative branches từ WF chi tiết trong USER_WORKFLOW; không bỏ qua khi happy path pass. WFE-xx là nhãn kế hoạch thực thi, không đổi WF ID. T076 regression tất cả; T077 owner end-to-end trên Windows và cloud khi thích hợp.

| Journey / WF | First release / slices (source) | Steps & assertions |
|---|---|---|
| WFE-01 / WF-01: First launch & onboarding | M0–M1 | New workspace → skip optional setup → timezone → local create → restart; verify preferences and no account requirement. |
| WFE-02 / WF-02: Project registration & plan import | M1, M4 | Register standalone → select repo/import preview → approve mapping → reimport; verify stable ID/no inferred missing fields. |
| WFE-03 / WF-03: Project lifecycle & portfolio review | M1 | Create Draft → Active → Paused → review → resume → complete/archive → restore; verify history, distinct health and eligibility. |
| WFE-04 / WF-04: Roadmap, baseline & scope revision | M1 | Approve initial roadmap → add scope → split task → revise current due → compare old snapshots and approval audit. |
| WFE-05 / WF-05: Task creation, clarity & dependency | M1–M2 | Create ambiguous task → clarify → complete seven criteria → add prerequisite → accept prerequisite → Ready/start; reject cycle. |
| WFE-06 / WF-06: Morning briefing & health dashboard | M1–M3 | Open app on new local day → inspect portfolio, overdue and stale → open top action → refresh; no auto execution. |
| WFE-07 / WF-07: Priority evaluation & override | M3–M4 | Evaluate rankings with missing values and ties → manual override with reason → re-evaluate; never bypass hard gates. |
| WFE-08 / WF-08: Daily planning & replanning | M3–M4 | Set time windows/commitments/buffer → generate draft → pin/approve → change priority → replan; preserve past slots. |
| WFE-09 / WF-09: Start / Pause / Resume / Stop session | M2, M4 | Start → pause → resume → stop → adjust recorded segment → restart; verify active minutes, no auto Done. |
| WFE-10 / WF-10: Checkpoint & project switching | M2, M4 | Start A → pending/confirmed checkpoint → switch B → later resume A with stale/Git diff; restore context without fabrication. |
| WFE-11 / WF-11: Task execution, blocker & acceptance | M1–M2 | Start task → block → unblock → submit review with failed AC → rework → successful evidence → owner accept → reopen. |
| WFE-12 / WF-12: Milestone acceptance & progress | M1 | Accept weighted leaves → see 100% pending milestone → accept deliverable → reopen prerequisite → verify history/risk. |
| WFE-13 / WF-13: Git monitoring & remote adapter | M4 | Link test repo → change branch/commit → watcher overflow → reconcile → remote read-only mapping → move/relink. |
| WFE-14 / WF-14: Agent report ingestion & reconciliation | M4 | Export task context → agent report → validate → duplicate/conflict → owner subset approval → optional writeback with hash check. |
| WFE-15 / WF-15: Background lifecycle & crash recovery | M0–M2 | Startup opt-in → single-instance → close tray → sleep/wake → crash recovery → explicit exit; no monitoring after exit. |
| WFE-16 / WF-16: Focus Guard & notification center | M3–M4 | Seed inactivity/allocation drift → evaluate → snooze/quiet → catch-up → open target → pause project; no neglect spam. |
| WFE-17 / WF-17: Daily review & carry-over | M3 | Approve plan → do partial work → review → carry over → reopen review after restart; no phantom task. |
| WFE-18 / WF-18: Weekly review & allocation | M4 | Seed week planned/actual → review allocation/risk → choose next week goal → approve; preserve prior week. |
| WFE-19 / WF-19: Forecast, what-if & recovery | M5 | Forecast shared capacity → unknown blocker → resolve estimate → compare what-if → reject stale → approve valid recovery; keep B0. |
| WFE-20 / WF-20: AI Project Assistant | M5 | Preview safe AI context → request with consent/budget → validate proposal → review/apply or reject → simulate failure/manual fallback. |
| WFE-21 / WF-21: Backup, restore & settings | M0 | Set preferences → backup/export → restore into isolated workspace → try invalid backup → safe mode → restart; verify no credentials. |
| WFE-22 / WF-22: Cloud sync & conflict resolution | M6 | Two devices same base → offline changes/restart → reconnect/replay → conflict/tombstone → resolve → revoke/disconnect; preserve local data. |

### 7.1 Screen smoke matrix — all 20 routes

Execute on installed Windows build at the first supported slice and again at M6. For each route verify loading/empty/error and supported data state, safe back navigation, keyboard focus, and no mutation without approved command. For a missing/archived ID test safe fallback; future feature flags must not simulate success. This matrix is a supplemental acceptance obligation, not additional upstream UX-T IDs.

| Screen | Primary checks | Related source cases |
|---|---|---|
| UI-01 Onboarding | Create local workspace offline, skip optional account, restart | UX-T01, UX-T31 |
| UI-02 Command Center | Count/filter health, unknown, top risk and next action | UX-T02–04, UX-T32 |
| UI-03 Projects | Create/search/archive/restore; distinct lifecycle and health | UX-T03, UX-T26, UX-T37 |
| UI-04 Project Detail | Milestone/task links, history, repo missing and relink | UX-T04, UX-T18 |
| UI-05 Roadmap | Baseline/current dates, revision diff, pending acceptance | UX-T09–10 |
| UI-06 Tasks | Filter/backlog, stable IDs, dependency indicators | UX-T07–08, UX-T26, UX-T32 |
| UI-07 Task Detail | Clarity, AC, evidence, blocked actions and acceptance | UX-T07–09, UX-T40 |
| UI-08 Today's Plan | Capacity, approve, pins/replan, zero vs unknown | UX-T05–06, UX-T12–13, UX-T27 |
| UI-09 Resume | Stale and confirmed/pending context, valid next action | UX-T14–15, UX-T18 |
| UI-10 Focus Session | Timer, pause/resume/stop, sleep/crash recovery | UX-T15–16, UX-T40 |
| UI-11 Analytics | Actual/expected history, allocation, overlap, chart alternative | UX-T30, UX-T35 |
| UI-12 Recovery | Unknown forecast, scenario compare, stale rejection | UX-T19, UX-T38 |
| UI-13 Reviews | Daily carry-over, weekly allocation decisions and audit | UX-T39, UX-T40 |
| UI-14 Inbox | Pending checkpoint, report dedup/conflict, writeback, cloud conflict | UX-T15, UX-T17, UX-T21, UX-T33 |
| UI-15 Notifications | Quiet hours, grouped catch-up, snooze, target navigation | UX-T25 |
| UI-16 AI Assistant | Consent preview, invalid/stale proposals, quota fallback | UX-T20, INT-T29–32 |
| UI-17 Settings | Rule versions, credential privacy, timezone, theme, sync opt-in | UX-T29, UX-T34, UX-T36 |
| UI-18 Search | Rapid filter change, long Vietnamese labels, stale result prevention | UX-T26, UX-T31, UX-T37 |
| UI-19 Recovery Mode | Invalid restore, migration failure, old DB retained | UX-T22, TX-04, TX-05 |
| UI-20 System Tray | X→tray, exit, hotkey conflict, pause session | UX-T23–24, UX-T16 |

## 8. Database invariants, transaction and migration

Chạy 11 DDL reference checks trên SQL tham chiếu và chạy lại invariant tests trên EF Core migrations thật từng release; không coi reference DDL là production migration. `PRAGMA foreign_keys=ON` trên mọi connection; use real file and multiple connections; `PRAGMA integrity_check` phải `ok`, `PRAGMA foreign_key_check` không trả row. Với negative test, assert expected error và DB không có mutation ngoài audit hợp lệ. Các bảng chưa được triển khai ở milestone hiện tại: DEFERRED tới migration tương ứng. Test DOMAIN-01..08 bổ sung nghiệp vụ xuyên hàng (không phải SQL CHECK).

| ID | Invariant / expected | Procedure / enforcement |
|---|---|---|
| DB-01 | Exactly one subtype per work_node; kind matches subtype; same project | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain transaction + composite FK; node and subtype created together |
| DB-02 | All rows belong to one local workspace; references cannot cross dataset (except dependencies within same workspace) | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; one workspace DB; cloud dataset composite FK and RLS |
| DB-03 | Task parent same project/milestone, no tree cycle; only leaves carry weight and execute | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Composite FK + graph validator; container transition has scope revision |
| DB-04 | Phase belongs to task milestone; task/milestone/goal codes stable | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Composite FK, UNIQUE; code reuse/retirement policy domain |
| DB-05 | Dependency distinct, no cycle, finish-to-start leaf/milestone only; dependent executable leaf; no cancelled satisfaction | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL self/duplicate gate + DAG traversal on all active edges; no partial commit |
| DB-06 | Seven readiness checks current revision, dependencies satisfied, no blocker; WIP <= cap for new start | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; read under writer transaction; existing task resume exception |
| DB-07 | Valid task state transitions; Done needs accepted current AC + no known Fail, remaining 0 | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL enum/remaining check + domain state machine; acceptance + status atomic |
| DB-08 | Acceptance results belong to node's exact AC revision; mandatory set frozen in sign-off; evidence refs exist and validated | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; check criterion → node path; audit snapshot; no free-text ID substitution |
| DB-09 | Baseline/head pointers are approved, same project, correct kind; original B0 never changes once set | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Composite FK + guarded command; reject UPDATE B0; approved plan children immutable |
| DB-10 | Unique leaf per project plan revision across milestones; current leaf task/milestone relationship valid; no parent weight | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain set validation; SQL UNIQUE within each milestone |
| DB-11 | Baseline split/merge mapping references matching baseline leaf and approved current revision, replacement members match current revision | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; mapping of each tracked baseline (original/selected); no invented credit; removed can preserve prior valid acceptance |
| DB-12 | Baseline weights positive and complete; schedule complete when approving baseline; current incomplete allowed with Unknown | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. CHECK + domain; exception planned beyond due requires reason |
| DB-13 | Capacity non-negative; windows union; approved allocation not over budget; slots fit net time and availability, no overlap | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL scalar checks + domain interval sweep (local calendar converted UTC) |
| DB-14 | Exactly one effective approved/closed daily revision per day; replan preserves pinned/completed; same plan slot membership | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL partial unique + domain; supersede old and insert new in same tx |
| DB-15 | Daily item carry-over links original item/target, no duplicate active carry for target/timebox; no phantom task | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; slot item and revision must share daily_plan_id |
| DB-16 | Max one open primary per device (Running/Paused); interrupted requires review; desired online owner lease | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Partial unique + domain + optional server lease, not promised offline |
| DB-17 | Segment interval valid and non-overlap, at most one open segment; active elapsed monotonic, pause never credited | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL checks + unique; domain interval sweep; correction uses effective segment and revalidates |
| DB-18 | Cross-device overlapping time union once for portfolio; exclude overlaps from project allocation/throughput until resolved | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Analytics interval union; session_overlap owner resolution; no progress mutation |
| DB-19 | Checkpoint Confirmed requires explicit summary/remaining/next action and blockers known/none; new Pending doesn't replace latest Confirmed | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. SQL minimal checks + domain semantics; scope/task revision freshness; immutable revision history |
| DB-20 | Approved daily plan, accepted scope, AC, checkpoint history and snapshots not silently overwritten | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain write whitelist; DB access limited to module repository; migration tests |
| DB-21 | Snapshot based on one input revision and rule version; no stale result applied as fresh | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Evaluation run immutable + compare revision before publish; dedup logical target+scope+run in domain |
| DB-22 | Source ownership one technical master; report ID+hash idempotent; same ID different hash conflict | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Partial unique + reconciliation transaction; validate same project and source mapping |
| DB-23 | No credential/raw source in sync/audit/export; sanitize all JSON, URLs, refs; no arbitrary command from input | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Strict DTO allowlist, bounded parser, redaction; secret scanning as defense in depth |
| DB-24 | Sync change CAS by aggregate revision; no silent merge critical edits; cursor advances after durable apply/conflict | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Local transaction + server RPC/transaction; idempotency ledger; no clock winner |
| DB-25 | Tombstone prevents resurrection; no purge before retention and required device ack | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Server+local policy; revoke stale device/full resync only explicit owner action |
| DB-26 | Current acceptance invalidated on reopen; historical acceptance preserved; dependent Done review required | Dựng valid aggregate, thử vi phạm invariant qua command/import/sync và direct SQL ở lớp được chỉ định; kiểm tra rollback/receipt/history. Domain; no destructive history rewrite; block future execution until revalidated |
| DDL-01 | SQLite reference executes, all FK definitions valid and empty foreign_key_check | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-02 | Cross-project milestone assignment rejected by composite FK | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-03 | Duplicate code within same project rejected; same code across project allowed | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-04 | Duplicate active dependency rejected; self-edge rejected | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-05 | Invalid negative weight, bool, status, malformed JSON rejected | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-06 | Second open session same device rejected; other device allowed for reconciliation | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-07 | Two open segments same session rejected | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-08 | Two approved/closed daily revisions same logical day rejected | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-09 | Done with missing/positive remaining rejected | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-10 | Scope addition current plan leaves baseline unchanged; progress calculation example verified | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DDL-11 | Invalid FK referencing nonexistent task/project rejected; FK integrity after seed | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-01 | Cycle including cross-project rejected, transaction rollback (not SQL constraint) | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-02 | Missing mandatory AC, stale readiness, unmet dependency, WIP excess reject Ready/Done/start | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-03 | B0 immutable, approved revision and historical snapshots immutable; mapping split/merge/unknown | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-04 | Replan pins, capacity overlap, carry-over dedup; consistent approval | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-05 | Crash/recovery, sleep, segment overlap, correction, cross-device union | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-06 | Report duplicate/conflicting hash, stale base, repo write-back crash recovery | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-07 | Cloud RLS isolation, CAS, cursor durable, tombstone and stale device full resync | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |
| DOMAIN-08 | Restore temp validation, migration from supported versions, disk full rollback | Execute against actual migration or application path; assert valid case and rejected case where applicable; reopen and verify integrity. |

### 8.1 Fault injection matrix (TX-01..08)

| ID | Trigger point | Assertion | Task |
|---|---|---|---|
| TX-01 | Kill before SQLite commit | No partial task/acceptance/audit/outbox, old state recovered | T005,T013,T076 |
| TX-02 | Commit then kill before receipt delivered | Retry same command ID returns committed receipt; no duplicate mutation | T005,T046,T076 |
| TX-03 | Scope revision exception before head swap | B0/current pointers and children unchanged | T014,T015,T076 |
| TX-04 | Disk full during migration | Fail safe, no unverified migration, original backup restorable | T007,T073,T077 |
| TX-05 | Disk full during backup/restore | Original DB intact; partial backup not valid | T007,T077 |
| TX-06 | Crash before/after file replace before DB acknowledgement | Durable intent recovers base/postimage or conflict; no unsafe automatic rollback | T047,T048,T076 |
| TX-07 | Crash before/after cursor transaction before ack | No advance before durable apply/conflict, idempotent replay | T068,T069,T076 |
| TX-08 | Concurrent writer stale revision and cancellation | One winner per revision; stale receipt/no partial writes; UI responsive | T005,T017,T076 |

Migration matrix: fresh install M0…M6, supported previous release→current, failure injected at each new migration, preserve rows/IDs/revisions/acceptance counts, back up before upgrade, restore verified old DB with compatible old binary if rollback required (no arbitrary downgrade). Check app detects unsupported schema version and opens safe mode without mutating. Do not install all 70 tables at M0.

## 9. Contract / reference validation

Integration pack contains 9 JSON Schema definitions and 9 valid + 16 invalid fixtures. Run `python validate_reference.py` inside extracted pack (install validator dependency per pack README); record stdout and exit code. Then test actual C# parser against same fixtures including unknown/extra field, invalid UUID, unsupported version, negative estimate, malformed payload, stale base revision, semantic cycle/AC, maximum size and path containment. Structural PASS is not semantic PASS. Cloud typed command/control schemas must be finalized at T064; do not use current sync envelope as permission to mutate arbitrary fields. Cross-check app rejects untrusted command/prompt text and no auto execution. Test actual integration contracts in T043–T048, T060–T061, T064–T072, T076.

## 10. Nonfunctional requirements — 10 measurement protocols

| ID | Protocol and release evidence | Gate |
|---|---|---|
| NFR-01 | E2/E8 Win11 x64 standard user; clean profile, startup off by default, opt-in then sign out/in, double-launch activate existing, close tray vs exit, hotkey collision. Capture process count and startup registration. | M0→M6 |
| NFR-02 | E6 FX-PERF. Cold = process absent, launch→interactive dashboard with seeded DB; warm = running tray→interactive fresh/cached labelled dashboard. Use monotonic timestamps at trigger and ready UI, 10 runs each; report median, p95 (nearest rank) and max; proposed conservative acceptance max ≤5s cold and ≤2s warm on recorded reference machine. Test search/filter scroll separately. | M1→M6 |
| NFR-03 | E6 Release build tray idle, no sync/AI, no ongoing session, after 2 min warm-up; sample working set and process CPU once/sec for 10 min, CPU normalized by logical processor count; record mean CPU ≤1%, working-set max ≤150 MB (proposed conservative interpretation), median/max/private bytes for diagnostics. Repeat three times; no forced GC or hiding subprocess usage. | M0→M6 |
| NFR-04 | E1/E8 TX-01..08, migration, checksum, backup restore, process kill; compare committed data, FK/integrity; no loss of committed state. | M0→M6 |
| NFR-05 | Disable network on installed build; run core project/edit/plan/session/review; fail each adapter separately (HTTP timeout, revoked token, cloud unavailable), UI and local commit remain usable. | M0→M6 |
| NFR-06 | E4/E5/E8 synthetic secret, consent denied, protected storage, HTTPS validation, two-user direct and API deny; scan serialized/log/export/diagnostic data; no service role on client. | M0→M6 |
| NFR-07 | Emit normal/fault events; verify structured correlation IDs, audit diffs, health/stale status, configurable rotation, sanitized diagnostics and retention after restart. | M0→M6 |
| NFR-08 | E3 sandbox root, symlink/junction, traversal/oversize, malicious JSON/prompt/hook canaries; no execution or full drive scan, no keylogging capability; inspect process/network calls and permissions. | M4→M6 |
| NFR-09 | E2 keyboard-only Today, focus/order/Narrator, long Vietnamese strings, DPI 100/125/150/200%, dark/light/high contrast, no inaccessible required action; test compact display. | M0→M6 |
| NFR-10 | E9 locked restore/build + xUnit, architecture, DB and adapter tests; installed build E2E/rollback evidence, final traceability and release checklist. | M0→M6 |

NFR target interpretations (max vs median, RAM working set, normalization, reference hardware) are proposed test protocol decisions; owner must approve before baseline measurement. Failure = fix or explicitly revise PRD, not silently waive. Log actual hardware/Windows version/power profile/DB seed and build flags. Report numbers, not just PASS. High-load queue test records bounded backlog and eventual reconciliation, not busy looping. For perf do not use owner personal data.

## 11. Security and privacy checklist

| ID | Threat / test | Required result |
|---|---|---|
| SEC-01 | Attempt reading secrets via export, logs, backup, Git manifest, cloud, AI request | Canary absent; protected Windows store only; no secrets sent without explicit permitted use |
| SEC-02 | Report path traversal, symlink/junction, oversize, malformed UTF/JSON, duplicate keys | Reject/quarantine safely, no out-of-root read/write, bounded memory |
| SEC-03 | Report/Markdown/AI prompt contains commands, unsafe links, shell metacharacters | Treated as data; no automatic process execution or code mutation |
| SEC-04 | Git malicious config, timeout, unsafe arguments | Allowlisted read-only command path, no unsafe hooks/network/push; cancellation bounded |
| SEC-05 | AI consent denied, budget exhausted, stale proposal, fabricated refs | No unauthorized request/mutation; manual fallback |
| SEC-06 | Two users, cross-dataset IDs, owner spoof, direct REST/RPC CRUD | Deny via auth/authorization/RLS; no other tenant data, no service role in desktop |
| SEC-07 | Revoked device/account switch/offline replay | No unauthorized upload, old local dataset preserved, explicit rebind |
| SEC-08 | Invalid backup, schema/installer tamper, secret retention | Checksum/schema failure blocks restore; verified backup, sanitized logs, trusted installer verification |
| SEC-09 | Dependency inventory, package lock, static scan and permissions | No critical/high unresolved vulnerabilities in shipped scope; exception only through formal review, release blockers not waived silently |
| SEC-10 | Concurrent writeback modifies source between preview and commit | Detect conflict, preserve bytes and audit, do not auto rollback over user edit |

Security test fixtures harmless and local; no testing third-party production without approval. T075 hardening and T076 regression; T077 two-user live test. RLS policies must use correct owner check, direct writes restricted, both read and update authorization, server independent invariant enforcement. Cloud disabled until verified.

## 12. CI/CD and automation implementation map

| Stage | Trigger | Required checks |
|---|---|---|
| PR fast | Every task branch | Locked restore, build, architecture tests, domain/application tests, focused regression; static secret scan |
| PR integration | DB/integration changes | Real SQLite/temp repos/mock HTTP, contracts, migration tests, concurrency |
| Nightly or manual | Windows runner | Broader regression, UI smoke where interactive desktop available, fault injection sandbox |
| Gate | Every milestone | All current-scope cases, prior scope regression, install/demo, evidence and owner sign-off |
| Release | M6 | Entire matrix, clean install/upgrade/rollback, benchmark, two-user/device live sandbox, UAT |

Proposed commands after repo exists (verify actual project paths and package versions at T001/T002):

```powershell
dotnet restore ProjectOS.sln --locked-mode
dotnet build ProjectOS.sln -c Release --no-restore
dotnet test ProjectOS.sln -c Release --no-build --logger trx --results-directory artifacts/tests
# For focused task: dotnet test <project> --filter <verified-test-filter>
```

UI automation needs interactive Windows; do not mark headless CI as a substitute for tray, startup, screen reader, DPI or OS sleep. Use explicit tags: Unit, Application, Persistence, Contract, Git, MockHTTP, WindowsUI, Perf, Security, CloudLive, UAT. No default paid API call. Pin CI dependencies, tests must fail build on regression; no random sleep for timing (except actual OS/perf), inject clocks/faults; flaky test remains FAIL/blocked until root cause fixed. Test file placement: `tests/ProjectOS.Domain.Tests`, `.Application.Tests`, `.Persistence.Tests`, `.Integration.Tests`, `.Architecture.Tests`, `.Desktop.Tests`, `tests/fixtures`; use `[Trait]`/test data keys to preserve case IDs. Test adapter assembly names verify in implementation.

## 13. Milestone acceptance gates

| Gate | Must demonstrate | Mandatory extra evidence / exit |
|---|---|---|
| G-M0 | Offline first launch, shell/tray/startup, SQLite transaction, backup/restore, safe mode | Windows build + tests; AT-15 base, UX-T01/22–24/34, INT-T45, NFR initial; no unresolved data/security blocker |
| G-M1 | Three projects including Project OS + two owner projects; baseline, dependency, AC, dashboard | AT-07 minimal, AT-12/14, BR-T01–17/53/54/63, UX-T02–04/07–10/37; actual evidence; no forecast fake |
| G-M2 | Session active minutes, interrupted/sleep recovery, checkpoint/Resume, switch, clarity | AT-02 core/07/09; BR-T15–18/34–38/61 as applicable; UX-T14–16/27 applicable subset/40; 3 actual workdays dogfood, 2 switches, 1 pending checkpoint, 1 restart/resume |
| G-M3 | Capacity plan, priority reasons, approvals/replan, review, alerts | AT-01 basic/03/04/08 basic; BR-T19–29/39/42/43/52/55/56/60/62; UX-T05/06/12/13/25/36/39 |
| G-M4 | Git + report/manifest, conflict/writeback, remote adapters, analytics/focus/review | AT-05/06/08/13, AT-11 remote; BR-T18/39–46/57/59/64; INT-T01–28/46/49; UX-T11/17/18/33; 2 owner-approved repos, one duplicate & conflict demo; live read-only smoke with consent |
| G-M5 | Forecast/recovery shared capacity, AI structured proposals and fallback | AT-01 full, AT-11 AI slice, BR-T30–33/47/55; INT-T29–32; UX-T19/20/38; at least one actual provider opt-in smoke, no background paid calls |
| G-M6 | Full product including optional cloud feature proven, installer and offline local | All 169 case regression + direct FR/NFR/WF evidence + invariants, two accounts/devices, security/perf, restore drill, owner sign-off. No missing required evidence. |

Gate references above mirror ROADMAP §5, some are slice-only (e.g. BR-T36 cross-device full at M6). All WP terminal tasks and preceding milestone tasks accepted; list below derives directly from TASKS_REFERENCE. If missing required environment or failed critical/high defect, do not accept gate. A local RC remains v0.6 if M6 blocked. Dogfood 3 days is calendar observation, not 72 person-hours. Estimates remain 310h base + 62h reserve; if test work exceeds budget, review remaining effort via change control, never cut required scope silently.

- G-M0: T002, T004, T006, T008 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M1: T010, T013, T015, T017, T019 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M2: T021, T023, T025, T027 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M3: T029, T031, T034, T036, T038 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M4: T041, T043, T046, T048, T050, T052 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M5: T055, T057, T059, T061, T063 (terminal tasks; all earlier and same-milestone tasks also required).
- G-M6: T066, T069, T072, T075, T078 (terminal tasks; all earlier and same-milestone tasks also required).

## 14. Full release UAT scenarios and KPI

| UAT | Scenario | Owner evidence |
|---|---|---|
| UAT-01 | Onboard 3 actual projects, inspect Overview and top risk | Time from open to correct project/milestone/next action; target ≤30s |
| UAT-02 | Resume a project after 14 days simulated or real inactivity, distinguish pending vs confirmed | Time to identify accurate next action ≤3min; source freshness and owner confirmation |
| UAT-03 | Use app for 3 workdays at M2, switch and restart, record checkpoints | Session denominator and confirmed checkpoint ratio ≥90% target; record sample size |
| UAT-04 | Daily plan, capacity, overdue, blocker, task clarity, carry-over | ≥90% active tasks with concrete next action; alerts for 100% eligible overdue milestones when app running with valid data |
| UAT-05 | Real repo report from Codex and Claude-compatible format, duplicate replay, source conflict | Review evidence and accepted field diff; time spent manually updating |
| UAT-06 | Week review and what-if, optional AI live smoke | Owner can explain priority, trade-offs, baseline unchanged before approval |
| UAT-07 | PC/laptop offline conflict and account isolation, revoke, restore backup | Both client/server revisions, no unauthorized read/write, correct union time, restore verified |
| UAT-08 | Install upgrade, local offline after disconnect, rollback drill | Windows package/version, saved data, clean uninstaller and documented restore |

KPI baseline capture in first week and review after 4 weeks. Daily management overhead target ≤10 minutes/day (exclude actual development/deep review; record what counted). Report median and sample size, no fake result or claim improvement without baseline. Owner signs acceptance on actual usage; if targets miss, record gaps and decide fix/revision. No real-project data in shared test artifacts unless explicitly approved/redacted.

## 15. Defect triage and release policy

| Severity | Definition | Action |
|---|---|---|
| Critical (S0) | Data loss, cross-user disclosure, credential leak, unauthorized execution, irreversible corruption | Stop affected tests/release; isolate, restore, fix and full impacted regression |
| High (S1) | Core workflow blocked, false Done, baseline overwritten, capacity invariant broken, unsafe sync | Gate blocked; fix and verify before release |
| Medium (S2) | Important degraded UX/function with safe workaround | Owner review, track explicit known issue; mandatory AC cannot be silently waived |
| Low (S3) | Cosmetic/docs issues without material function impact | Track; may defer with owner approval |

Defect record: ID, severity, affected case/task/FR, environment, commit, reproducible steps, expected/actual, sanitized evidence, suspected scope, fix commit, retest and reviewer. Root-cause analysis for repeated failures. Defect resolution never edits expected result solely to match implementation.

### 15.1 Release checklist (T076–T078)

- [ ] 56 FR and 10 NFR reviewed with executed evidence, 169 upstream case IDs mapped to actual passed runs or approved equivalent; direct obligation checks for gaps.
- [ ] 22 workflows, 20 screens, all required current-scope DB invariants/transaction tests; architecture boundaries verified.
- [ ] Clean Windows install, upgrade, rollback and safe restore drill; locked dependencies, release notes, user manual, privacy docs.
- [ ] Two accounts/two device cloud sandbox, replay/conflict/tombstone/revoke, cross-user denial; local offline core works; no production data.
- [ ] Performance measured on agreed reference hardware; keyboard/DPI/localization/accessibility checked; no unresolved Critical/High blocker.
- [ ] Owner signs gate, known issues reviewed; if incomplete full scope remain local RC, not v1.0.

## 16. Task-oriented test handoff

Agent must read task spec and this plan's cases using `candidate_tasks`. Each Txxx has its own AC even if candidate test is broader than current implementation. On partial feature, report exact slice and remaining gate, never mark whole case PASS. Before implementing: confirm dependencies/gate accepted, existing fixtures and expected values. After implementing: run focused test, relevant previous regression, report evidence + failures/NOT_RUN. No auto push/merge/deploy or paid requests. Update task ledger only after owner accepts. T076 resolves all cases to actual automated/manual run IDs; T077 covers live/UAT and restore; T078 publishes signed-off release.

## 17. Validation status and open decisions

This is design and reference catalogue validation, not executed application test evidence. Earlier ERD reported 11/11 reference DDL tests and integration pack reported 9 valid + 16 invalid fixture checks; these historical results do not prove EF migrations, C# parser or live Windows/cloud. No app binary or test runner implementation supplied here. The generated machine-readable catalogue is a static reference; no task/FR/test status is mutated. Proposed choices: case procedures and environments, full feature gate estimates, branch coverage protocol, severity levels, benchmark sampling/metric definitions, release artifact layout. Owner review required. If future capacity insufficient, re-estimate and record change request; do not change scope or deadlines silently.

Design review before T001: confirm 10 docs, stack, source-of-truth, proposed rules, hardware, consent and baseline (date/capacity) in ROADMAP §6.2. All tasks remain Backlog until design approval and prerequisite checks. No start date assumed.


### 17.1 Reference checks executed for this document

- Upstream catalogue: 169 unique IDs = 15 AT + 64 BR + 40 UX + 50 INT; exact candidate ID union matches TASKS_REFERENCE; 78 task IDs, 56 FR mapped, 10 NFR, 22 WF. Base effort 18,600 minutes.
- Source SHA-256 against TASKS_REFERENCE: all 8 match.
- SQLite reference DDL loaded in memory: 70 tables, integrity_check=ok, foreign_key_check=0 rows. This re-run checks schema creation/empty integrity only, not all 11 earlier smoke fixtures.
- Integration reference validator exit code 0; output: `PASS: 9 schema definitions; 9 positive fixtures; 16 negative fixtures. ; Shape validation only; semantic validation, Git, Windows filesystem, HTTP, and cloud execution not tested.`.
- Application tests: 0 executed; all catalogue entries NOT_RUN.

## 18. Design Definition of Done

- [x] Preserve and expand all 169 upstream cases with procedures, environment and oracle.
- [x] Trace to candidate tasks, FR gates and workflow journeys; include database/contract/NFR/security/recovery/release protocols.
- [x] Verify machine-readable catalogue and source mapping.
- [ ] Owner approve design and development baseline; no software acceptance yet.

