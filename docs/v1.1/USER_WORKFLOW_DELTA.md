# PROJECT OS — USER_WORKFLOW_DELTA v1.1

**Document revision:** 1.0 draft · **Date:** 2026-12-08 · **Product target:** v1.1 — Human-in-the-loop AI Agent Orchestration  
**Status:** Future scope, chờ owner review; không cấp quyền triển khai v1.1 hoặc sửa backlog v1.0.  
**Location đề xuất:** `docs/v1.1/USER_WORKFLOW_DELTA.md`  
**Audience:** Product Owner, PM Agent, UI/UX, Coding/Review/Test Agents.

## 1. Purpose and source of truth

Tài liệu mô tả thao tác người dùng, phản hồi app, gate, trạng thái quan sát, recovery và evidence xuyên suốt Agent Workspace. Là delta của `docs/v1.0/USER_WORKFLOW.md`; 22 workflow WF-01–WF-22 vẫn hiệu lực. `PRODUCT_REQUIREMENTS_DELTA.md` xác định yêu cầu, `AGENT_WORKSPACE_SPEC.md` xác định cơ chế. Tài liệu này không thay đổi business rules v1.0, không chốt enum/database/API mới. Những tên trạng thái và command dưới đây là logical names từ AWS, sẽ được chuẩn hóa trong BUSINESS_RULES_DELTA và Integration Extension. Khi có xung đột, ghi CR và chờ owner duyệt, không tự chọn cách bypass.

Owner đã chốt: Manual khi muốn trực tiếp làm với Codex; Semi-auto khi muốn app điều phối; Auto tạm ẩn và không thể kích hoạt. App hỗ trợ cả hai mode trên các task khác nhau. Owner duy nhất nghiệm thu. Global Manual, Task > Project > Global, SingleTask mặc định, một managed run trong pilot, một dispatch device, một writer/mutable root, explicit continuation sau restart là các mặc định thiết kế đề xuất từ shared docs/AWS, chưa phải cấu hình số học đã duyệt.

### 1.1 Interaction contract chung

- Mode, dispatch policy, session strategy và approval là bốn cấu hình khác nhau. Chọn SemiAuto hoặc tạo profile không phải consent chạy. Auto/unknown bị reject hoặc block rõ ràng; không silent fallback. Manual external chat do owner điều khiển; app không có live telemetry hay quyền stop chat ngoài app.
- Mọi màn hình action hiển thị project/task/role, mode hiệu lực và nguồn, current revision, trạng thái và nguồn quan sát, reason nếu blocked, next safe action. Task code chỉ để hiển thị, UUID mới là identity. Run outcome, report validity, assignment outcome và Task acceptance độc lập.
- Preview trước khi gửi dữ liệu hoặc launch: exact packet/prompt, role/provider, root/artifact, permission/tool/network, data destination, expiry/caps, side effects. Owner có thể reject hoặc edit (revision mới). Button disabled là UX; gate phải thực thi tại application/runtime ngay trước side effect.
- Mọi launch/resume cần valid local approval, device/epoch, effective SemiAuto, capability verified, source/current task revision, dependency accepted, readiness, budget và workspace safety. Nếu bất kỳ điều kiện nào không đạt, không gọi adapter. Persist intent/claim trước external call, không hứa exactly-once khi kết quả external call không chắc chắn.
- Pending report hoặc checkpoint là candidate; validated observations có provenance vẫn không phải owner acceptance. Test FAIL/BLOCKED/NOT_RUN không thành PASS. Agent run không tăng earned weight hay human time. Core command v1.0 giữ quyền chuyển task/acceptance và milestone.
- App phải tiếp tục cho owner dùng portfolio, manual, backup/checkpoint khi provider lỗi. Mọi chuyển trạng thái có audit, correlation, timestamp UTC và source/reason; UI timezone theo core. Không đưa secret vào log/report/context. UI IDs, typography, keyboard/DPI và wireframes chốt ở UI_UX_EXTENSION.

## 2. Journey map và điểm vào

```mermaid
flowchart TD
    O[Owner: Today / Project / Task / Resume] --> P[PM candidate và assignment draft]
    P --> C[Build + preview context]
    C --> M{Effective mode}
    M -->|Manual| X[Copy/export; owner làm ngoài app]
    M -->|SemiAuto| A[Approve exact intent hoặc bounded queue]
    M -->|Auto/invalid| B[Block và audit]
    A --> G{Revalidate current gates}
    G -->|Fail| H[Blocked: reason + owner action]
    G -->|Pass| R[Persist intent; launch/observe]
    X --> I[Report inbox]
    R --> I
    I --> V{Artifact / role / evidence valid?}
    V -->|No| W[Rework / clarify / reconcile]
    W --> C
    V -->|Next required role| C
    V -->|All required evidence| E[Owner acceptance v1.0]
    E -->|Reject| W
    E -->|Accept| N[Progress + next candidate]
    N --> P
```

Các nhánh vòng lặp trên không có nghĩa tự launch: Manual luôn external; SingleTask dừng sau một run; AutoPrepareNext chỉ tạo draft; ApprovedTaskQueue chỉ chạy stage/entry đã được duyệt và revalidate. Khi owner acceptance mở dependency, queue entry đã duyệt có thể tiếp tục nếu mọi gate còn hiệu lực. Restart hoặc emergency reset không tự tiếp tục.

| Entry point | Nội dung chính | Action có thể thực hiện | Điều không được ngầm làm |
|---|---|---|---|
| Command Center / Today | Project health, owner review, agent blocker, candidate | Open task, prepare assignment, review | Không tự sửa daily plan hoặc launch |
| Project / Task detail | Effective mode, chain, task status, history | Override mode, build packet, takeover | Không thay approval bằng mode |
| Agent Workspace | Board theo project/role/provider | Draft, inspect, open evidence | Không báo Manual là live Running |
| Profiles / Settings | Provider capability, templates, caps, device | Configure, probe, archive | Không grant runtime từ preset |
| Context Preview | Exact text, source hashes, omissions, token estimate | Edit, export, preview approval | Copy không launch |
| Dispatch / Queue | Scope, authority, stage, gate | Approve & Run, pause, explicit continue | Không mở rộng allowlist |
| Run monitor / Tray | Verified observations, stale, unknown | Inspect, stop request, emergency stop | Không báo stopped từ click |
| Evidence / Resume | Artifact, findings, test, checkpoint | Rework, review, accept core | Không dùng summary làm evidence duy nhất |
| Usage / Review | Known/estimated/unknown, human capacity | Review budget, revise plan | Không tính Agent elapsed là human time |

## 3. Workflow catalogue

24 workflow bổ sung, đánh ID AW-WF-01–AW-WF-24. Không renumber 22 workflow v1.0. Các workflow này là phạm vi v1.1; phase phát hành chi tiết sẽ được phân bổ trong ROADMAP v1.1, không thay mốc M0–M6.

| ID | Workflow | Core workflow references | AWS sections |
|---|---|---|---|
| AW-WF-01 | Upgrade và lần đầu mở Agent Workspace | WF-01, WF-02, WF-21, WF-22 | AWS-04, AWS-05, AWS-17 |
| AW-WF-02 | Thiết lập provider và Agent Profile | WF-01, WF-20, WF-21 | AWS-04, AWS-11, AWS-15 |
| AW-WF-03 | Cấu hình mode, policy và session strategy | WF-05, WF-07, WF-21 | AWS-05, AWS-09, AWS-10, AWS-11 |
| AW-WF-04 | Morning Briefing và phân công đề xuất | WF-03, WF-05, WF-06, WF-07, WF-08, WF-16, WF-20 | AWS-06, AWS-07, AWS-15 |
| AW-WF-05 | Tạo assignment và chọn role chain | WF-05, WF-11, WF-14 | AWS-04, AWS-06, AWS-07 |
| AW-WF-06 | Tạo, kiểm tra và xuất Context Packet | WF-05, WF-10, WF-14, WF-20 | AWS-08, AWS-09, AWS-17 |
| AW-WF-07 | Manual development từ đầu đến nghiệm thu | WF-09, WF-10, WF-11, WF-14 | AWS-05, AWS-06, AWS-08, AWS-13 |
| AW-WF-08 | SemiAuto — Approve & Run một lượt | WF-05, WF-11, WF-14 | AWS-09, AWS-10, AWS-11, AWS-12, AWS-14 |
| AW-WF-09 | Auto Prepare Next — chuẩn bị lượt tiếp | WF-06, WF-07, WF-11, WF-14 | AWS-07, AWS-10, AWS-13 |
| AW-WF-10 | Approved Task Queue — role chain và nhiều task | WF-05, WF-07, WF-11, WF-14 | AWS-09, AWS-10, AWS-12, AWS-13, AWS-14 |
| AW-WF-11 | New Session, Resume và rework session selection | WF-10, WF-11, WF-14 | AWS-08, AWS-09, AWS-11 |
| AW-WF-12 | Run monitor và yêu cầu quyền/input | WF-11, WF-15, WF-16 | AWS-09, AWS-11, AWS-14, AWS-15 |
| AW-WF-13 | Nhận Agent Report và kiểm tra artifact | WF-11, WF-13, WF-14 | AWS-12, AWS-13, AWS-17, AWS-18 |
| AW-WF-14 | Bàn giao Coding → Review → Test và Rework | WF-11, WF-14 | AWS-06, AWS-08, AWS-10, AWS-13 |
| AW-WF-15 | Owner Acceptance và chuyển task tiếp theo | WF-11, WF-12, WF-14 | AWS-06, AWS-10, AWS-13 |
| AW-WF-16 | Chuyển SemiAuto → Manual và Human Takeover | WF-09, WF-10, WF-11, WF-15 | AWS-05, AWS-11, AWS-12 |
| AW-WF-17 | Mixed-mode và chuyển giữa nhiều project | WF-03, WF-08, WF-09, WF-10, WF-16, WF-17 | AWS-05, AWS-07, AWS-12, AWS-14, AWS-15 |
| AW-WF-18 | Pause Queue, Revoke và Emergency Stop | WF-15, WF-16, WF-21 | AWS-05, AWS-09, AWS-10, AWS-11, AWS-14 |
| AW-WF-19 | Crash, restart, sleep và launch uncertainty | WF-09, WF-15, WF-21 | AWS-10, AWS-11, AWS-12, AWS-14 |
| AW-WF-20 | Budget, usage và resource limit | WF-08, WF-09, WF-18, WF-20, WF-21 | AWS-09, AWS-10, AWS-14 |
| AW-WF-21 | AI PM Assistant: đề xuất, tổng hợp và blocker | WF-04, WF-05, WF-07, WF-14, WF-19, WF-20 | AWS-07, AWS-08, AWS-13, AWS-15 |
| AW-WF-22 | Resume Center và Daily/Weekly Review | WF-06, WF-08, WF-10, WF-16, WF-17, WF-18, WF-19 | AWS-07, AWS-13, AWS-14, AWS-15 |
| AW-WF-23 | Đổi máy, sync, backup và restore | WF-15, WF-21, WF-22 | AWS-11, AWS-12, AWS-17 |
| AW-WF-24 | Permission violation, context drift và Manual fallback | WF-05, WF-10, WF-13, WF-14, WF-15, WF-20, WF-21 | AWS-08, AWS-09, AWS-11, AWS-12, AWS-17, AWS-18 |

## 4. Workflow chi tiết

Tất cả flow dưới đây là expected behavior thiết kế, chưa chạy test. Các ID FR/AT/vector là truy vết trực tiếp, không phải kết quả test. Những screen name là logical surfaces.

### AW-WF-01 — Upgrade và lần đầu mở Agent Workspace

**Entry / preconditions:** Agent Workspace chưa được cấu hình; owner mở bản v1.1 trên DB đã migrate hoặc workspace mới.

**Main flow**

1. Hiện thông báo nâng cấp, backup và kết quả migration; nếu dữ liệu cũ thì xác nhận Project/Task UUID, acceptance, baseline giữ nguyên.
2. Hiện Global Manual và trạng thái runtime Disabled/Not verified; không tự tạo grant.
3. Owner chọn project có sẵn hoặc đăng ký qua WF-02, không tạo master mới; chọn có cấu hình provider ngay hay tiếp tục dùng core như v1.0.
4. Nếu có metadata từ máy khác, chỉ hiện lịch sử với nguồn và thời điểm quan sát; không nhập authority.

**Alternative / failure paths**

- Migration lỗi: mở recovery theo WF-21, không chạy agent; client cũ không ghi DB mới.
- Mode Auto hoặc value không hiểu: báo blocked config, yêu cầu owner chọn mode hỗ trợ; không tự đổi thành SemiAuto.

**Postconditions / evidence:** Core hoạt động hoặc recovery an toàn; cấu hình Manual mặc định; audit migration và mode; không phát sinh run.

**Trace:** Core: WF-01, WF-02, WF-21, WF-22. Spec: AWS-04, AWS-05, AWS-17. Requirements: AW-FR-006, AW-FR-007, AW-FR-011, AW-FR-061, AW-FR-062, AW-FR-063. Product acceptance: AW-AT-04, AW-AT-21, AW-AT-22. Decision vectors: AWS-V03, AWS-V16.

### AW-WF-02 — Thiết lập provider và Agent Profile

**Entry / preconditions:** Owner vào Settings → Agent Profiles; có hoặc chưa có CLI/provider; workspace thử nghiệm riêng.

**Main flow**

1. Chọn provider, xem version, auth readiness, capability New/Resume/Cancel, quyền và usage; probe không phải cấp quyền task.
2. Nếu probe cần chạy fixture có chi phí hoặc ghi file, hiển thị tác động và xin consent riêng, không dùng repo thật.
3. Tạo profile, chọn role, model preference, template, permission preset, project scope và caps đề xuất.
4. Lưu revision và tham chiếu credential an toàn; board hiển thị capability đã kiểm chứng và thời gian probe.
5. Owner chọn profile cho assignment; khi archive, giữ lịch sử và chặn phân công mới.

**Alternative / failure paths**

- Không cài hoặc auth lỗi: chỉ cho Manual, hiện hướng xử lý.
- Provider không enforce sandbox/cancel cần thiết: khóa SemiAuto; không coi installed là ready.
- Profile đang chạy: archive không kill run; pin revision cũ, pause lượt mới và cho owner quyết định tiếp tục/dừng.

**Postconditions / evidence:** Profile revision + capability record + audit; không launch task; runtime chưa verified không được dispatch.

**Trace:** Core: WF-01, WF-20, WF-21. Spec: AWS-04, AWS-11, AWS-15. Requirements: AW-FR-001, AW-FR-002, AW-FR-003, AW-FR-004, AW-FR-005, AW-FR-031, AW-FR-037, AW-FR-038, AW-FR-060, AW-FR-063. Product acceptance: AW-AT-24, AW-AT-26. Decision vectors: AWS-V18.

### AW-WF-03 — Cấu hình mode, policy và session strategy

**Entry / preconditions:** Owner mở Global Settings, Project Settings hoặc Task execution panel.

**Main flow**

1. Chọn Global Manual hoặc SemiAuto; Project/Task có Inherit và hai mode hợp lệ.
2. App preview effective mode theo Task > Project > Global, kèm nguồn và danh sách intent bị ảnh hưởng.
3. Chọn Dispatch Policy riêng (SingleTask mặc định, AutoPrepareNext, ApprovedTaskQueue) và Session Strategy riêng (Recommended/New/Resume nếu hợp lệ).
4. Lưu revision; nếu đổi sang Manual, pause affected queue và chặn launch mới; nếu SemiAuto, chỉ tạo draft.
5. Hiện safety caps và permission riêng, không dùng override để nới giới hạn cấp trên.

**Alternative / failure paths**

- Auto/unknown qua import, API hoặc config: reject/audit hoặc block persisted config.
- Có run active: không đổi quyền đã pin, dùng WF-16 cho takeover; nếu race với claim thì reconcile.
- Chỉnh parent không ghi đè task override.

**Postconditions / evidence:** Cấu hình được version hóa, effective source rõ ràng; không tạo approval hay launch do đổi setting.

**Trace:** Core: WF-05, WF-07, WF-21. Spec: AWS-05, AWS-09, AWS-10, AWS-11. Requirements: AW-FR-006, AW-FR-007, AW-FR-008, AW-FR-009, AW-FR-010, AW-FR-011, AW-FR-025, AW-FR-040, AW-FR-041, AW-FR-042. Product acceptance: AW-AT-03, AW-AT-04. Decision vectors: AWS-V01, AWS-V02, AWS-V03.

### AW-WF-04 — Morning Briefing và phân công đề xuất

**Entry / preconditions:** Owner mở Command Center/Today; project graph và snapshot hiện tại có thể thiếu dữ liệu.

**Main flow**

1. Hiện overdue, blocked, task Ready, manual/delegated, pending approval, owner review, stale/unknown run; phân biệt source và observed_at.
2. Reuse readiness/dependency/WIP/priority v1.0; PM Engine xếp candidate hợp lệ; task chưa rõ đưa Clarify/Unblock.
3. AI PM tùy chọn đề xuất role/profile, reasoning và next action với source refs; owner có thể dùng deterministic fallback.
4. Owner chọn candidate, xem scope, mode hiệu lực, human capacity và runtime caps riêng; tạo assignment draft hoặc chọn tự làm.
5. Approved daily plan không tự đổi; đề xuất replan qua WF-08 nếu cần.

**Alternative / failure paths**

- Task điểm cao nhưng prerequisite chưa Accepted: không dispatch coding; giải thích reason.
- AI lỗi hoặc dữ kiện thiếu: không bịa assignment; giữ manual workflow.
- Project Paused/Archived hoặc task Cancelled: không tạo launch intent.

**Postconditions / evidence:** Danh sách ưu tiên và assignment draft; không có launch, không ghi Done, không thay baseline.

**Trace:** Core: WF-03, WF-05, WF-06, WF-07, WF-08, WF-16, WF-20. Spec: AWS-06, AWS-07, AWS-15. Requirements: AW-FR-004, AW-FR-013, AW-FR-014, AW-FR-015, AW-FR-052, AW-FR-053, AW-FR-054, AW-FR-055, AW-FR-056. Product acceptance: AW-AT-11, AW-AT-23, AW-AT-27. Decision vectors: AWS-V05, AWS-V14.

### AW-WF-05 — Tạo assignment và chọn role chain

**Entry / preconditions:** Task UUID tồn tại; owner mở task hoặc chọn candidate; core eligibility có thể chưa đạt.

**Main flow**

1. Chọn Coding-only hoặc Coding → Review → Test; Architecture/Documentation nếu đúng scope; xác định required stages và AC theo task.
2. Chọn profile từng stage; app validate capability, role, workspace, objective và predecessor.
3. Tạo Assignment ID theo task/stage, pin task/profile revision; nếu chưa eligible thì Blocked/draft, không claim.
4. Hiện chi tiết stage, lý do và evidence bắt buộc; owner chỉnh chain trước approval.
5. Nếu đổi profile/role/chain, tạo revision/assignment thay thế, giữ lịch sử cũ và invalidate approval bị ảnh hưởng.

**Alternative / failure paths**

- Review mặc định read-only; muốn sửa source phải tạo role/permission riêng.
- Không tự chèn role hoặc bỏ stage đã duyệt khi test fail.
- Profile archived, task code trùng giữa project: từ chối profile, dùng UUID thay code.

**Postconditions / evidence:** Assignment draft/awaiting approval; chain có thứ tự; không tạo task mới hay tăng scope weight.

**Trace:** Core: WF-05, WF-11, WF-14. Spec: AWS-04, AWS-06, AWS-07. Requirements: AW-FR-001, AW-FR-002, AW-FR-004, AW-FR-005, AW-FR-013, AW-FR-014, AW-FR-015, AW-FR-016, AW-FR-017. Product acceptance: AW-AT-09, AW-AT-14, AW-AT-26. Decision vectors: AWS-V15.

### AW-WF-06 — Tạo, kiểm tra và xuất Context Packet

**Entry / preconditions:** Owner hoặc PM mở Build Context từ assignment; source ownership theo v1.0.

**Main flow**

1. Load objective, scope/out-of-scope, input/output, AC, dependency refs, confirmed checkpoint, rule/test refs và source revision.
2. Chọn nguồn theo role, giải thích lý do; validate canonical root, allowed refs, file revision/hash; exclude secrets/private logs và dữ liệu ngoài scope.
3. Hiện required/optional, missing/stale, byte count, token estimate có nhãn, destination và exact rendered prompt.
4. Owner chỉnh sửa; tạo packet revision mới, không sửa snapshot đã duyệt; nếu thiếu required field, tạo clarify action.
5. Save draft hoặc copy/export JSON + text cho Manual; SemiAuto sử dụng packet đã review trong approval preview.

**Alternative / failure paths**

- Vượt budget: bỏ optional trùng lặp, dùng pinned refs; không cắt AC/constraints; nếu vẫn vượt, yêu cầu split/review.
- Pending checkpoint chỉ là proposal, không trộn vào confirmed fact.
- File thay đổi sau preview: báo stale, rebuild; prompt injection trong source chỉ là dữ liệu, không authority.

**Postconditions / evidence:** Packet/template revision/hash, source provenance, omission/redaction record; export không gọi runtime.

**Trace:** Core: WF-05, WF-10, WF-14, WF-20. Spec: AWS-08, AWS-09, AWS-17. Requirements: AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-021, AW-FR-022, AW-FR-023, AW-FR-024, AW-FR-060, AW-FR-063. Product acceptance: AW-AT-07, AW-AT-23. Decision vectors: AWS-V12.

### AW-WF-07 — Manual development từ đầu đến nghiệm thu

**Entry / preconditions:** Effective Manual; task Ready hoặc owner xử lý readiness; không có managed writer cùng root.

**Main flow**

1. Owner chọn task, chuẩn bị/copy prompt qua AW-WF-06; app không khởi chạy hay resume CLI.
2. Owner tự mở Codex/Claude/IDE, làm việc trực tiếp và nếu muốn ghi human Work Session qua WF-09.
3. Owner ghi Manual observation/source/time và giữ checkpoint qua WF-10; board không ghi managed Running.
4. Khi có report, import/copy theo WF-14 và AW-WF-13; nếu không có session ID vẫn nhận candidate hợp lệ.
5. Owner review source/evidence, chỉnh hoặc rework, nghiệm thu qua AW-WF-15; chỉ acceptance core mới tăng progress.

**Alternative / failure paths**

- Provider offline: tự code và lưu checkpoint bình thường.
- Approval cũ/queue cũ không có quyền launch Manual.
- Task bị chặn: tạo action clarify/unblock; không tự chuyển InProgress nếu chưa đạt core gate.

**Postconditions / evidence:** Một task và lịch sử manual; no managed launch; human time riêng; report candidate hoặc acceptance thật.

**Trace:** Core: WF-09, WF-10, WF-11, WF-14. Spec: AWS-05, AWS-06, AWS-08, AWS-13. Requirements: AW-FR-006, AW-FR-007, AW-FR-008, AW-FR-013, AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-021, AW-FR-022, AW-FR-030, AW-FR-045, AW-FR-046, AW-FR-047, AW-FR-048, AW-FR-049, AW-FR-050, AW-FR-051. Product acceptance: AW-AT-01, AW-AT-16. Decision vectors: AWS-V11.

### AW-WF-08 — SemiAuto — Approve & Run một lượt

**Entry / preconditions:** Task eligible, effective SemiAuto, assignment/packet hiện hành, provider verified, device enabled và workspace an toàn.

**Main flow**

1. Mở Dispatch Preview: exact packet/prompt, role/provider, New/Resume, source/destination, allowed paths/tools/network, workspace, caps, expiry và side effects.
2. Owner sửa/reject hoặc approve single intent; app persist approval và audit trước external call.
3. Owner bấm Approve & Run; coordinator revalidate toàn bộ gate, reserve budget/lease, persist intent/correlation trước launch.
4. Adapter khởi chạy theo approved scope, ghi verified run/session/event và core start qua command hợp lệ; UI phản hồi theo evidence, không chỉ click.
5. Khi terminal, collect report và dừng ở review; SingleTask không launch stage/task thứ hai.

**Alternative / failure paths**

- Replay/double-click: cùng intent, không tạo thêm launch.
- Nếu gate stale, cap hoặc capability không đạt: blocked với reason; nếu launch uncertain: AW-WF-19.
- Nếu provider không enforce yêu cầu: Manual fallback hoặc bounded alternative được phép, không nới quyền âm thầm.

**Postconditions / evidence:** Một launch tối đa theo intent; run/lease/usage trace; không tự Done.

**Trace:** Core: WF-05, WF-11, WF-14. Spec: AWS-09, AWS-10, AWS-11, AWS-12, AWS-14. Requirements: AW-FR-009, AW-FR-025, AW-FR-026, AW-FR-027, AW-FR-028, AW-FR-029, AW-FR-030, AW-FR-031, AW-FR-032, AW-FR-034, AW-FR-039, AW-FR-040, AW-FR-057, AW-FR-058, AW-FR-059, AW-FR-060. Product acceptance: AW-AT-02, AW-AT-10, AW-AT-20. Decision vectors: AWS-V02, AWS-V04, AWS-V12.

### AW-WF-09 — Auto Prepare Next — chuẩn bị lượt tiếp

**Entry / preconditions:** SemiAuto + AutoPrepareNext; report từ lượt trước đã vào inbox, hoặc task đã accepted.

**Main flow**

1. App validate report/artifact và xác định next stage/rework/next task theo role chain và core priority.
2. Tạo draft packet mới theo context confirmed và validated observation có nhãn; không copy toàn history.
3. Nếu task B phụ thuộc A chưa accepted, hiện Waiting for dependency, cho preview draft nhưng không approve launch thay owner.
4. Sau acceptance, re-evaluate task B, source, packet và budget; owner mở preview và duyệt lượt mới.
5. App chỉ launch bằng AW-WF-08/11; nếu owner chọn Manual, export thay launch.

**Alternative / failure paths**

- Report FAIL hoặc missing: tạo rework/clarify proposal, không coi success.
- Dependency reopen, scope drift: draft stale; không dùng grant cũ.
- Owner bỏ qua candidate: không tự tìm task mới để chạy.

**Postconditions / evidence:** Next draft có source refs và reason; không auto dispatch; owner giữ quyền chọn task.

**Trace:** Core: WF-06, WF-07, WF-11, WF-14. Spec: AWS-07, AWS-10, AWS-13. Requirements: AW-FR-014, AW-FR-024, AW-FR-028, AW-FR-030, AW-FR-039, AW-FR-040, AW-FR-041, AW-FR-043, AW-FR-050, AW-FR-052. Product acceptance: AW-AT-11. Decision vectors: AWS-V05.

### AW-WF-10 — Approved Task Queue — role chain và nhiều task

**Entry / preconditions:** Owner có chuỗi explicit task IDs/stages, SemiAuto, provider đã verify, finite caps, workspace độc lập nếu chạy song song.

**Main flow**

1. Preview queue A Coding→Review→Test, B Coding; pin task/revision/profile, exact packet hoặc recipe giới hạn (template, sources, artifact lineage, size, destination), expiry và stop rules.
2. Owner phê duyệt bounded scope; persist entries, thứ tự, approval revision và dispatch epoch; không tự bổ sung task.
3. Claim lượt đủ điều kiện, reserve resources; launch; collect report và validate artifact trước handoff; mỗi stage mới thường New Session.
4. Nếu A kết thúc role chain, pause ở Owner Acceptance; B dependent không chạy dù A exit 0/test PASS.
5. Khi owner Accept A, revalidate approval B, dependency, current source, caps, recipe; B đã duyệt có thể launch không cần bấm duyệt lần nữa.
6. Independent B chỉ được claim nếu không bị stop scope, đúng allowlist và giới hạn concurrency/workspace; queue kết thúc khi entries hoàn tất hoặc owner dừng.

**Alternative / failure paths**

- Future packet khác recipe: pause xin duyệt exact packet; không dùng blanket approval.
- Blocking finding/test FAIL, unknown writer, approval hết hạn: pause affected chain; emergency stop chặn toàn device.
- Startup/restore: pause queue, explicit continuation sau reconcile; không tự chạy do có approval cũ.

**Postconditions / evidence:** Queue audit, stage/intent/run IDs và reason từng entry; owner acceptance bắt buộc từng task; không tự mở rộng scope.

**Trace:** Core: WF-05, WF-07, WF-11, WF-14. Spec: AWS-09, AWS-10, AWS-12, AWS-13, AWS-14. Requirements: AW-FR-016, AW-FR-025, AW-FR-026, AW-FR-027, AW-FR-028, AW-FR-029, AW-FR-030, AW-FR-039, AW-FR-042, AW-FR-043, AW-FR-044, AW-FR-058, AW-FR-059. Product acceptance: AW-AT-09, AW-AT-12, AW-AT-13. Decision vectors: AWS-V06, AWS-V07.

### AW-WF-11 — New Session, Resume và rework session selection

**Entry / preconditions:** Owner/PM mở session selector cho assignment; context và capability đã được kiểm tra.

**Main flow**

1. New mặc định cho task hoặc role mới; show expected workspace/artifact, packet và provider.
2. Resume chỉ khi cùng project/task/role/provider/session binding, owner/device, state và permission hợp lệ; inspect provider capability và latest evidence.
3. Nếu context quá dài hoặc session không hỗ trợ resume, tạo New draft từ confirmed checkpoint và reviewed partial result.
4. Preview thay đổi strategy và approval binding; nếu không còn bao phủ thì xin duyệt lại.
5. Launch/resume qua cùng durable gate như AW-WF-08; pin provider session ID nếu có, correlate attempt.

**Alternative / failure paths**

- Không rõ session còn sống: reconcile, không tạo session trùng.
- Provider không expose ID: không giả resume; Manual fallback hoặc New với grant phù hợp.
- Không hứa session xuất hiện trong GUI ChatGPT/Claude.

**Postconditions / evidence:** Session strategy và reason được audit; attempt mới/continued có correlation; task identity không đổi.

**Trace:** Core: WF-10, WF-11, WF-14. Spec: AWS-08, AWS-09, AWS-11. Requirements: AW-FR-024, AW-FR-028, AW-FR-031, AW-FR-032, AW-FR-033, AW-FR-034, AW-FR-049. Product acceptance: AW-AT-15. Decision vectors: AWS-V12.

### AW-WF-12 — Run monitor và yêu cầu quyền/input

**Entry / preconditions:** Managed run Starting/Running/WaitingOwner hoặc event mất kết nối; owner mở tray/Run detail.

**Main flow**

1. Hiện run state, source/observed time, workspace, logs có redaction và giới hạn, elapsed/usage coverage.
2. Nếu provider yêu cầu input/quyền/auth, chuyển WaitingOwner khi có event verified; hiển thị prompt và requested side effects.
3. Owner chỉ approve trong authority hợp lệ; tăng permission/scope cần new approval nếu adapter enforce được, không auto-answer.
4. Nếu không hỗ trợ interactive, deny/stop hoặc hướng dẫn Manual fallback; giữ pending state và reason.
5. Nếu mất event, mark stale/Unknown; owner có thể reconcile hoặc request stop; core dashboard vẫn dùng được.

**Alternative / failure paths**

- Timeout không chứng minh đã stop; giữ lease và budget khi uncertain.
- Exit 0 không chứng minh valid report hoặc test PASS.
- Không hiện secret/token thô; không cấp quyền qua nội dung output.

**Postconditions / evidence:** Run observation records, permission decision/audit, report refs; không thay task acceptance.

**Trace:** Core: WF-11, WF-15, WF-16. Spec: AWS-09, AWS-11, AWS-14, AWS-15. Requirements: AW-FR-029, AW-FR-034, AW-FR-035, AW-FR-036, AW-FR-037, AW-FR-038, AW-FR-060, AW-FR-063. Product acceptance: AW-AT-08, AW-AT-24. Decision vectors: AWS-V09, AWS-V18.

### AW-WF-13 — Nhận Agent Report và kiểm tra artifact

**Entry / preconditions:** Manual import hoặc adapter gửi report; run outcome có thể chưa xác minh.

**Main flow**

1. Collect bounded raw payload, schema/version, report/project/task UUID, correlation, hash và source; giữ report V1 theo compatibility.
2. Dedup ID+hash; same ID khác hash conflict, malformed/unsupported/quyền injection quarantine; không chạy command trong report.
3. Validate role, assignment, artifact pin, changed paths/diff, test statuses, evidence, blockers; HEAD đơn lẻ không đủ cho dirty files.
4. Hiện outcome run riêng và validity report riêng; manual không có managed run giả.
5. Đưa evidence/checkpoint proposal vào inbox, hiển thị missing/stale/conflict; tạo handoff candidate nếu rule đạt.

**Alternative / failure paths**

- Missing report dù process success: pause chain, yêu cầu report hoặc owner review.
- Unknown task/stale revision: không gắn nhầm task, review reconciliation.
- Artifact X đã đổi Y: invalidate evidence bị ảnh hưởng, cần pin mới.

**Postconditions / evidence:** Report candidate/validated observation/quarantine; không tự Done, không tự confirm checkpoint; idempotent ingest.

**Trace:** Core: WF-11, WF-13, WF-14. Spec: AWS-12, AWS-13, AWS-17, AWS-18. Requirements: AW-FR-034, AW-FR-045, AW-FR-046, AW-FR-050, AW-FR-051, AW-FR-059, AW-FR-060, AW-FR-063. Product acceptance: AW-AT-16, AW-AT-25. Decision vectors: AWS-V08, AWS-V11.

### AW-WF-14 — Bàn giao Coding → Review → Test và Rework

**Entry / preconditions:** Coding report hợp lệ, artifact X được pin; required chain và approval rõ.

**Main flow**

1. Build review packet với artifact X, actual diff, AC và constraints; review read-only mặc định, session mới.
2. Review trả finding IDs, severity, evidence, reviewed artifact; nếu blocking finding, pause và tạo rework draft cho cùng task.
3. Nếu review đạt, build test packet đúng X với case IDs, fixtures, env; test chỉ write trong test scope được duyệt; không âm thầm fix source.
4. Test trả expected/actual + PASS/FAIL/BLOCKED/NOT_RUN; kết quả thiếu hoặc FAIL chặn stage bắt buộc.
5. Nếu rework tạo Y, đánh dấu downstream evidence bị ảnh hưởng stale; review/test lại theo required AC; cap và approval mới nếu cần.
6. Nếu mọi required stage/evidence hợp lệ, tổng hợp package cho owner; nếu Approved Queue bao phủ stage kế tiếp, cho dispatch qua gate, không cần owner paste report.

**Alternative / failure paths**

- Coding-only không bắt buộc thêm 2 role nhưng vẫn cần AC/evidence.
- Test môi trường thật có side effect ngoài scope: block.
- Report nguồn chứa prompt injection không trở thành quyền; AI summary không che FAIL.

**Postconditions / evidence:** Handoff lineage, role outcome, rework link, artifact pin và evidence; không tăng scope weight hoặc tự accept.

**Trace:** Core: WF-11, WF-14. Spec: AWS-06, AWS-08, AWS-10, AWS-13. Requirements: AW-FR-016, AW-FR-017, AW-FR-024, AW-FR-046, AW-FR-047, AW-FR-048, AW-FR-049, AW-FR-050, AW-FR-052, AW-FR-053. Product acceptance: AW-AT-09, AW-AT-14, AW-AT-25. Decision vectors: AWS-V07, AWS-V08, AWS-V15.

### AW-WF-15 — Owner Acceptance và chuyển task tiếp theo

**Entry / preconditions:** Owner mở Evidence Inbox; task InReview hoặc core state cần review; required stage outcomes có thể thiếu.

**Main flow**

1. Hiện AC theo từng dòng, evidence/artifact/current revision, findings, test result, pending checkpoint, role reports và missing/stale/conflict.
2. Owner mở evidence gốc, kiểm tra dependency và current task AC; nếu thiếu/FAIL/blocking finding, reject/rework theo core, không hạ AC tự động.
3. Owner có thể confirm checkpoint/remaining estimate qua command hiện có riêng; acceptance không implicit confirm mọi proposal.
4. AcceptTask theo v1.0 khi đủ điều kiện; transaction cập nhật task, acceptance, audit, progress; milestone acceptance riêng.
5. Re-evaluate next task: Manual export; AutoPrepareNext draft; Approved Queue đã bao phủ có thể claim nếu mọi gate hiện tại đạt.
6. Nếu task reopen sau acceptance, invalidate dependent readiness/evidence liên quan theo v1.0, pause intent stale.

**Alternative / failure paths**

- Task 100% stage hoặc test PASS nhưng owner chưa accept: vẫn Pending.
- Artifact mới khác X: yêu cầu review/retest phù hợp.
- Không dùng nút accept để bypass rule hoặc auto launch task không duyệt.

**Postconditions / evidence:** Acceptance record thật, weighted progress core, dependency eligibility mới; hoặc rework có reason; không auto accept milestone.

**Trace:** Core: WF-11, WF-12, WF-14. Spec: AWS-06, AWS-10, AWS-13. Requirements: AW-FR-014, AW-FR-030, AW-FR-041, AW-FR-042, AW-FR-048, AW-FR-049, AW-FR-050, AW-FR-051, AW-FR-053, AW-FR-056. Product acceptance: AW-AT-09, AW-AT-11, AW-AT-12, AW-AT-14, AW-AT-25, AW-AT-27. Decision vectors: AWS-V05, AWS-V06, AWS-V08, AWS-V14, AWS-V15.

### AW-WF-16 — Chuyển SemiAuto → Manual và Human Takeover

**Entry / preconditions:** Owner muốn tham gia sâu task đang được agent làm; có thể có writer active/unknown.

**Main flow**

1. Chọn Take Over/Manual; pause affected queue, block new dispatch; show run state và writer status.
2. Owner chọn continue old authorized run hoặc request cancel; nếu muốn sửa cùng workspace phải chờ verified terminal và safe release.
3. Collect observed diff/partial artifact, current report nếu có; giữ file nguyên trạng, không reset/stash/clean/rollback.
4. Tạo handover packet với confirmed checkpoint + reviewed partial result/blocker; owner confirm checkpoint qua WF-10.
5. Owner mở IDE/chat thủ công, bắt đầu human session nếu muốn; record manual participation và supersession history.
6. Muốn quay lại SemiAuto: xác minh external writer đã dừng, source state, packet revision và grant; explicit launch.

**Alternative / failure paths**

- Cancel chưa xác minh: Unknown/Cancelling, giữ lease; offer workspace khác được duyệt nếu safe.
- Đổi mode cùng lúc claim: check epoch, reconcile launch uncertain.
- External manual agent không do app stop được; owner attestation + source check, không gắn live telemetry.

**Postconditions / evidence:** Manual tiếp quản an toàn hoặc chờ; không có duplicate writer; task/checkpoint lineage không mất.

**Trace:** Core: WF-09, WF-10, WF-11, WF-15. Spec: AWS-05, AWS-11, AWS-12. Requirements: AW-FR-010, AW-FR-017, AW-FR-024, AW-FR-029, AW-FR-033, AW-FR-035, AW-FR-059. Product acceptance: AW-AT-06, AW-AT-20. Decision vectors: AWS-V09.

### AW-WF-17 — Mixed-mode và chuyển giữa nhiều project

**Entry / preconditions:** Owner làm project A Manual và muốn giao B SemiAuto; workspace và capacity đã biết hoặc cần kiểm tra.

**Main flow**

1. Trong Today's Plan chọn human task A; ghi human session và checkpoint theo core.
2. Mở candidate B; app kiểm tra task WIP, managed run cap, writer root/worktree, owner review capacity và device authority.
3. Nếu độc lập và đã duyệt, dispatch B; dashboard hiển thị human A và agent B riêng, không cộng agent elapsed vào human capacity.
4. Khi chuyển human sang project C, lưu checkpoint A; B tiếp tục chỉ nếu approved scope/limits cho phép.
5. Morning/Daily Review hiện pending approval, blocker và owner review của B; update approved plan chỉ qua replan owner.
6. Owner muốn cùng repo song song: show isolation plan và pin; require approved distinct workspace và artifact integration decision.

**Alternative / failure paths**

- Cùng mutable root/alias, dirty conflict, unknown writer: block second writer.
- Git worktree không phải sandbox; provider permissions vẫn bắt buộc.
- Cap pilot một managed run: second agent queue; human A vẫn có thể làm ở workspace riêng.

**Postconditions / evidence:** Portfolio mixed-mode có trạng thái thật, tách giờ và evidence; không tự đổi deadline hay human plan.

**Trace:** Core: WF-03, WF-08, WF-09, WF-10, WF-16, WF-17. Spec: AWS-05, AWS-07, AWS-12, AWS-14, AWS-15. Requirements: AW-FR-012, AW-FR-044, AW-FR-054, AW-FR-055, AW-FR-056, AW-FR-058, AW-FR-059, AW-FR-064. Product acceptance: AW-AT-05, AW-AT-13, AW-AT-20, AW-AT-27. Decision vectors: AWS-V14.

### AW-WF-18 — Pause Queue, Revoke và Emergency Stop

**Entry / preconditions:** Owner muốn dừng một intent, một chain hoặc mọi managed dispatch trên thiết bị.

**Main flow**

1. Pause Queue chặn claim mới, không giả pause process; Cancel pending intent khi chưa có external effect.
2. Revoke approval hoặc expiry chặn lượt mới và hiển thị affected runs; nếu cần dừng active, request cancellation.
3. Emergency Stop persist local latch trước side effect, chặn launch/resume toàn device, pause queue và request stop active managed runs.
4. Hiện confirmed stopped, cancelling, unknown, terminal; giữ writer/budget khi chưa xác minh; manual external session chỉ có owner action.
5. Giữ source/evidence, không rollback; owner xử lý run chưa dừng.
6. Reset latch explicit, không auto launch; explicit continue + gate/approval hiện hành.

**Alternative / failure paths**

- Adapter cancel unsupported/timeout: không báo stopped, hướng dẫn safe reconcile; không kill arbitrary PID.
- Race stop với claim: serialize epoch, nếu đã có thể launch thì reconcile/cancel.
- Cloud revoke không chứng minh process local/other device dừng.

**Postconditions / evidence:** Latch/revoke audit, queue reason, verified stop outcomes; không tự chạy lại.

**Trace:** Core: WF-15, WF-16, WF-21. Spec: AWS-05, AWS-09, AWS-10, AWS-11, AWS-14. Requirements: AW-FR-029, AW-FR-035, AW-FR-039, AW-FR-043, AW-FR-058, AW-FR-063. Product acceptance: AW-AT-18. Decision vectors: AWS-V09, AWS-V17.

### AW-WF-19 — Crash, restart, sleep và launch uncertainty

**Entry / preconditions:** App/Windows mất kết nối, crash hoặc restart tại bất kỳ bước persist/launch/report/cancel.

**Main flow**

1. Startup load durable intent/run/lease, đặt queue pause/recovery review; không tự launch/resume.
2. Phân loại before claim, claimed/no effect verified, launch uncertain, active, terminal missing report, cancelling; show reason và last observation.
3. Correlate verified process ownership/session/event; chỉ PID không đủ; observe/reattach nếu hỗ trợ, không tạo execution mới.
4. Nếu xác minh terminal, ingest event/report idempotent, xử lý reservation/lease an toàn; nếu unknown giữ lock/cap và yêu cầu owner reconcile.
5. Nếu no external side effect được chứng minh, có thể tạo/requeue intent sau explicit continuation và revalidation; nếu không thì block affected workspace.
6. Resume/New chỉ theo AW-WF-11, authority hiện hành; core human session recovery theo WF-09/15, không cộng downtime.

**Alternative / failure paths**

- App exit: offer stop or cancel exit; detach chỉ nếu verified support + owner explicitly accepts.
- Sleep/mất mạng không chứng minh run pause/stop; agent elapsed khác human work.
- Report thiếu sau terminal: pause chain, owner review.

**Postconditions / evidence:** Recovery log, reconciled run state hoặc Unknown; no blind retry, no duplicate dispatch do restart.

**Trace:** Core: WF-09, WF-15, WF-21. Spec: AWS-10, AWS-11, AWS-12, AWS-14. Requirements: AW-FR-034, AW-FR-035, AW-FR-036, AW-FR-038, AW-FR-039, AW-FR-043, AW-FR-059, AW-FR-061, AW-FR-063. Product acceptance: AW-AT-17, AW-AT-21. Decision vectors: AWS-V09, AWS-V10, AWS-V17.

### AW-WF-20 — Budget, usage và resource limit

**Entry / preconditions:** Owner cấu hình caps hoặc preview run; provider usage có thể Unknown.

**Main flow**

1. Hiện limits run count/time/concurrency/rework, token/cost nếu supported; phân biệt soft estimate vs hard enforceable.
2. Owner chọn finite caps/expiry; nếu hard cap bắt buộc mà adapter chưa enforce được, block hoặc owner-approved bounded alternative nếu policy cho phép.
3. Khi claim, reserve budget atomically; concurrency claim không vượt known cap; Unknown spend giữ reservation hoặc chặn budget-dependent run.
4. Collect usage theo provider semantics/event identity; dedup incremental/aggregate; hiện known subtotal, currency, coverage và unknown count.
5. Khi limit reached, chặn lượt mới, request stop theo time cap; không hứa stop tức thì hoặc chi phí không vượt.
6. Owner review usage analytics theo project/role, tách PM API và coding provider; human time riêng.

**Alternative / failure paths**

- Subscription không chứng minh API miễn phí hay quota còn lại.
- Không cộng currency khác hoặc unknown thành zero; estimate có method/source.
- Không tự nới caps từ profile/AI suggestion.

**Postconditions / evidence:** Usage ledger, cap decision, reservation reconciliation, audit; không ảnh hưởng progress/forecast core.

**Trace:** Core: WF-08, WF-09, WF-18, WF-20, WF-21. Spec: AWS-09, AWS-10, AWS-14. Requirements: AW-FR-025, AW-FR-026, AW-FR-027, AW-FR-044, AW-FR-057, AW-FR-058, AW-FR-064. Product acceptance: AW-AT-19, AW-AT-27. Decision vectors: AWS-V13, AWS-V14.

### AW-WF-21 — AI PM Assistant: đề xuất, tổng hợp và blocker

**Entry / preconditions:** Owner yêu cầu AI PM hỗ trợ task selection, breakdown, blocker hoặc report summary; consent nguồn/AI provider.

**Main flow**

1. Chọn context tối thiểu được cấp, preview destination và redaction; không gửi full repo mặc định.
2. AI trả structured proposal với source refs, assumptions, missing info và next action.
3. Deterministic validation check task UUID/revision, permissions, known facts và current eligibility; owner review đề xuất.
4. Apply only accepted proposal qua core command (nếu sửa scope/priority/plan dùng v1.0 revision flow); runtime dispatch luôn tách approval.
5. Synthesis grouping coding/review/test giữ nguyên findings, FAIL/NOT_RUN và source link; owner mở evidence gốc.
6. Nếu proposal lỗi, dùng deterministic selection, manual context và normal core workflow.

**Alternative / failure paths**

- Prompt injection hoặc malformed response: reject/quarantine, không launch/accept.
- Provider offline/timeout: fallback không block dashboard.
- AI đề xuất forecast agent capacity chưa đo: CR riêng, không sửa model hiện tại.

**Postconditions / evidence:** Proposal history + owner decision; no AI authority, no fabricated evidence/usage.

**Trace:** Core: WF-04, WF-05, WF-07, WF-14, WF-19, WF-20. Spec: AWS-07, AWS-08, AWS-13, AWS-15. Requirements: AW-FR-018, AW-FR-019, AW-FR-020, AW-FR-050, AW-FR-052, AW-FR-053, AW-FR-054, AW-FR-055, AW-FR-056, AW-FR-060. Product acceptance: AW-AT-23, AW-AT-24, AW-AT-25. Decision vectors: AWS-V08, AWS-V18.

### AW-WF-22 — Resume Center và Daily/Weekly Review

**Entry / preconditions:** Owner quay lại sau vài ngày hoặc cuối ngày/tuần; assignments có thể stale.

**Main flow**

1. Show latest confirmed checkpoint + pending proposals riêng, handoff chain, current artifact, run status/source/last observed, owner decision còn thiếu.
2. Owner chọn resume human, review report, prepare new session hoặc reconcile unknown; mở Resume không launch.
3. Daily Review ghi human actual, carry-over và owner workload; agent elapsed/usage/coverage hiện riêng.
4. Weekly Review đánh giá neglect/priority/capacity bằng core rules; đề xuất reallocation/replan có approval owner, không đổi approved plan âm thầm.
5. Nếu forecast late, dùng WF-19 recovery; không suy ra agent throughput từ token/run time.
6. Thông báo dẫn tới action view; không nút notification nào bỏ qua approval.

**Alternative / failure paths**

- Project paused/archived: giữ history, không launch.
- Checkpoint stale hoặc artifact drift: đề nghị review, không xem là current fact.
- Manual observations hết freshness chỉ hiển thị stale/unknown, không fake Running.

**Postconditions / evidence:** Review, carry-over và confirmed checkpoint được lưu qua core; next drafts và pending owner decisions rõ ràng.

**Trace:** Core: WF-06, WF-08, WF-10, WF-16, WF-17, WF-18, WF-19. Spec: AWS-07, AWS-13, AWS-14, AWS-15. Requirements: AW-FR-004, AW-FR-024, AW-FR-051, AW-FR-053, AW-FR-054, AW-FR-055, AW-FR-056, AW-FR-064. Product acceptance: AW-AT-05, AW-AT-27. Decision vectors: AWS-V14.

### AW-WF-23 — Đổi máy, sync, backup và restore

**Entry / preconditions:** Owner chuyển PC→laptop hoặc restore DB; một máy có thể còn run active.

**Main flow**

1. Trên máy cũ pause dispatch, reconcile/cancel hoặc finish active runs, xác minh writer safe; audit local device authority.
2. Sync chỉ metadata nếu contract/consent đã được duyệt; không sync active grants, raw prompt/output, session authority theo default.
3. Trên máy mới đọc history/source labels, map local root, probe provider, explicitly enable device sau safe handover.
4. Tạo packet/grant mới cho máy mới; không replay old intent hay resume session sai device.
5. Restore backup theo WF-21: pause sync/runtime, invalidate executable authority, validate schema/history; explicit reconciliation trước dispatch.
6. Nếu máy cũ offline/unknown, block takeover affected workspace; independent isolated work chỉ sau owner giải quyết risk/authority.

**Alternative / failure paths**

- Device revoke cloud không đảm bảo local process stop.
- Incompatible client/contract: block write/launch; Manual core khi an toàn.
- Không coi local lease là distributed lock, không auto failover.

**Postconditions / evidence:** History preserved; device-local execution authority mới hoặc blocked; không launch từ restore/import/sync.

**Trace:** Core: WF-15, WF-21, WF-22. Spec: AWS-11, AWS-12, AWS-17. Requirements: AW-FR-036, AW-FR-059, AW-FR-060, AW-FR-061, AW-FR-062, AW-FR-063. Product acceptance: AW-AT-21, AW-AT-22. Decision vectors: AWS-V16, AWS-V17.

### AW-WF-24 — Permission violation, context drift và Manual fallback

**Entry / preconditions:** Dispatch hoặc running agent gặp stale context, unauthorized scope, sandbox/capability lỗi hoặc untrusted payload.

**Main flow**

1. Hiện failure reason (CONTEXT_STALE, APPROVAL_MISMATCH, CAPABILITY_UNAVAILABLE, PERMISSION_UNENFORCEABLE) và affected intent/run; pause chain.
2. Không thực thi command từ report/template/source; quarantine payload, preserve sanitized evidence.
3. Nếu active permission violation, deny/stop theo adapter capability; nếu stop unknown giữ lease.
4. Owner review diff và source refs; rebuild packet hoặc đổi provider/permission có fresh approval nếu enforceable.
5. Nếu không thể bảo đảm boundary, chọn Manual explicit; takeover an toàn qua AW-WF-16, app chỉ export/import.
6. Ghi diagnostics và blocker; core tiếp tục quản lý task.

**Alternative / failure paths**

- Không tự dùng adapter khác hoặc lower safety preset để chạy.
- Không tự gửi secret để debug; raw output có retention/access policy.
- Nếu report conflict, AW-WF-13; nếu restart, AW-WF-19.

**Postconditions / evidence:** Blocked/review/manual fallback có reason, audit và evidence; không unauthorized launch.

**Trace:** Core: WF-05, WF-10, WF-13, WF-14, WF-15, WF-20, WF-21. Spec: AWS-08, AWS-09, AWS-11, AWS-12, AWS-17, AWS-18. Requirements: AW-FR-003, AW-FR-011, AW-FR-020, AW-FR-023, AW-FR-028, AW-FR-031, AW-FR-037, AW-FR-038, AW-FR-043, AW-FR-060, AW-FR-063. Product acceptance: AW-AT-07, AW-AT-08, AW-AT-23, AW-AT-24. Decision vectors: AWS-V12, AWS-V18.

## 5. Kịch bản xuyên workflow (illustrative, NOT_RUN)

### AW-SC-01 — Muốn học Backend sâu, nhưng giao việc lặp lại cho AI

Giả sử E-commerce task `T010` ở Manual và SHIKILIB task `T025` ở SemiAuto (mã ví dụ, không phải backlog thực tế). Owner mở morning briefing, chọn task E-commerce đủ Ready, copy role packet và trực tiếp dùng Codex. Sau khi đã bắt đầu human session, chọn SHIKILIB candidate độc lập. App hiển thị workspace B, approval one-run, caps; owner Approve & Run. Nếu provider đã verified, B chạy trong khi owner tiếp tục A. Khi B có report, app đưa vào inbox, không tính elapsed của B thành giờ A. Owner checkpoint A trước khi chuyển sang review B. Nếu B task chưa accepted thì chưa tăng progress. Expected: hai context riêng, một human timer, một managed run pilot, không collision. Links: AW-WF-03,04,07,08,13,15,17,22; AW-AT-05/27.

### AW-SC-02 — Một lần duyệt cho ba role, không phải ba lần paste prompt

Owner chọn task A và Standard chain. Preview queue chỉ bao gồm A Coding, Review, Test và B Coding phụ thuộc A, với exact packets hoặc bounded recipe cho downstream artifact. Coding new session tạo artifact X; review session đọc X; test session kiểm thử X. Report hợp lệ, no blockers, permission/time/budget hợp lệ ở từng gate. Sau Test, queue pause ở owner acceptance A; B chỉ eligible sau AcceptTask(A) và fresh revalidation. Nếu B scope vẫn trong grant, app tự khởi chạy new session B. Nếu không, preview lại. Không tự thêm C hoặc launch B khi A chỉ có test PASS. Links: AW-WF-05,06,08,10,13–15; AW-AT-09/12.

```mermaid
sequenceDiagram
    actor O as Owner
    participant P as PM / Queue
    participant C as Coding session
    participant R as Review session
    participant T as Test session
    participant K as Core Acceptance
    O->>P: Approve bounded chain A + B
    P->>P: Gate + durable intent
    P->>C: New session A (approved packet)
    C-->>P: Report + artifact X
    P->>P: Validate X + recipe + gate
    P->>R: New session review X
    R-->>P: Valid nonblocking findings
    P->>P: Validate X + recipe + gate
    P->>T: New session test X
    T-->>P: Required test evidence
    P-->>O: Evidence package; B waiting
    O->>K: Accept A after review
    K-->>P: Accepted A + current revision
    P->>P: Revalidate B grant/dependencies/caps
    Note over P: B may launch only if all gates pass
```

### AW-SC-03 — Test fail, phải làm lại trên đúng source

Coding tạo X, review PASS nhưng test FAIL. Queue pause; PM đề xuất rework cùng task, nêu failed case, actual/expected, source refs. Owner kiểm tra caps, duyệt rework mới nếu grant không bao phủ. Resume same-task nếu hợp lệ, nếu không new session từ confirmed checkpoint. Coding sửa thành Y; affected review/test X stale; review/test lại Y. Không tạo task copy chỉ để đánh dấu Done, không che FAIL cũ; lịch sử retain. Links: AW-WF-09,11,13–15,20; AW-AT-14/25.

### AW-SC-04 — Đổi ý giữa lúc Agent đang làm

Owner chọn Take Over cho task đang Running. App pause queue và hiển thị writer. Owner request cancel; adapter chưa xác nhận stop thì Cancelling/Unknown và chặn edit qua managed workspace. Khi stop được xác minh, collect diff, giữ file, tạo handover packet; owner chọn Manual và trực tiếp mở IDE. Nếu run vẫn hoạt động, owner có thể đợi hoặc chọn môi trường độc lập đã duyệt, không được báo đã takeover cùng root. Links: AW-WF-03,12,16,18; AW-AT-06/20.

```mermaid
flowchart TD
    A[Take Over] --> P[Pause affected queue; block new launch]
    P --> C{Active or unknown writer?}
    C -->|Yes| R[Continue old run or request stop]
    R --> V{Verified terminal / safe release?}
    V -->|No| H[Hold same root; reconcile]
    H --> V
    V -->|Yes| D[Collect diff and partial context]
    C -->|No| D
    D --> M[Owner manually opens IDE; checkpoint]
    M --> S[Optional return to SemiAuto with fresh gate]
```

### AW-SC-05 — Crash giữa lúc giao việc

Approval và intent đã persist nhưng app crash trước khi lưu session ID. Startup hiển thị launch uncertain; không chạy lại queue. Reconcile bằng correlation/provider/process ownership, không dùng PID đơn lẻ. Nếu không chứng minh terminal hoặc không có side effect, giữ writer/budget. Owner mở core project bình thường và xử lý independent safe work; task bị ảnh hưởng cần recovery. Nếu verified report đã tạo, ingest idempotent. Links: AW-WF-18,19,23; AW-AT-17/21.

### AW-SC-06 — Cấu hình Auto hoặc permission không hỗ trợ

Import chứa Auto hoặc provider policy không enforce path/network đã duyệt. App reject/block, audit reason; không chạy SemiAuto âm thầm. Owner có thể chủ động chọn Manual và tự quản lý external agent, hoặc dùng adapter verified khác với approval mới. Không gửi secret vào prompt để khắc phục auth. Links: AW-WF-01,02,03,24; AW-AT-04/08/24.

## 6. Cross-workflow coordination và các điểm race

| Event / race | UI expected | Application invariant |
|---|---|---|
| Double-click Approve & Run | Một intent, hiện trạng thái hiện có | Dedup key, no duplicate claim |
| Mode → Manual khi intent đang claim | Pause, show launch uncertain nếu cần | Serialize gate/epoch; reconcile trước writer mới |
| Approval expire/revoke giữa preview và launch | Blocked + reason | Check ngay trước external effect |
| Source file/AC đổi sau approval | Stale + diff preview | Exact binding hoặc recipe phải còn hợp lệ |
| Dependency reopened khi queue chờ | Waiting dependency | Recheck actual accepted prerequisite |
| Dependency invalidated khi active | Owner alert, affected chain pause | Không auto accept; handle current run theo authority/stop policy |
| Exit success nhưng report thiếu | Awaiting report/review | Process success ≠ report valid |
| Duplicate report và conflicting hash | Dedup hoặc conflict inbox | Không overwrite evidence |
| Review X xong, coding sửa thành Y | Stale evidence | Validate artifact lineage trước accept |
| Run stop request chưa có event | Cancelling/Unknown | Không release writer/budget sớm |
| Agent usage missing | Unknown/partial | Không giả zero hoặc hard cap |
| Sync/restore mang grant cũ | History only, no launch | Device-bound authority; restore non-executable |
| UI mở Resume/notification | Chỉ điều hướng | Không side effect execution khi mở view |
| Owner bật Emergency Stop | Latch trước, show pending/verified stop | Block new dispatch; no automatic reset/launch |

### 6.1 State ownership và stop scope

| State / resource | Source | Owner action | Không được suy ra |
|---|---|---|---|
| Task status / accepted weight | v1.0 core | Accept/reopen/rework | Run.Succeeded = Done |
| Assignment | Workspace commands, stage outcome | Assign/close/reassign | Closed = accepted task |
| Dispatch intent | Durable local queue | Approve/pause/revoke | Queued = running |
| Managed run | Verified adapter observation | Cancel/reconcile | No event = stopped |
| Manual observation | Owner/explicit report | Record external action | ReportedActive = live telemetry |
| Writer lease | Local cooperative coordinator + verification | Release after safe handover | Manual mode = release |
| Budget reservation | Local guard/verified usage | Reconcile | Unknown usage = zero |
| Execution authority | Device-bound grant + local epoch | Explicit enable/approval | Synced settings = authority |

Stop phạm vi: Single intent có thể cancel trước side effect; chain bị pause nếu blocker/fail/missing report; queue pause không nhất thiết stop active run; revoke/expiry chặn launch mới; Emergency Stop chặn mọi managed dispatch trên thiết bị. Independent queue entry chỉ tiếp tục nếu không thuộc stop scope, đủ authority, isolation/caps. External manual chat nằm ngoài control; app không hứa stop máy khác. Exact transition, priority của stop event và timeout sẽ chốt ở BUSINESS_RULES_DELTA.

## 7. Traceability matrices

Ma trận dưới là coverage tài liệu. Một workflow có thể phục vụ nhiều requirement/test; coverage không chứng minh phần mềm chạy đúng. AW-AT giữ nguyên product scenario. AWS-V giữ nguyên decision vector. NFR mapping là verification themes, chi tiết performance fixtures và test execution ở TEST_PLAN.

### 7.1 Functional requirement → workflow

| Source ID | Extension workflows |
|---|---|
| AW-FR-001 | AW-WF-02, AW-WF-05 |
| AW-FR-002 | AW-WF-02, AW-WF-05 |
| AW-FR-003 | AW-WF-02, AW-WF-24 |
| AW-FR-004 | AW-WF-02, AW-WF-04, AW-WF-05, AW-WF-22 |
| AW-FR-005 | AW-WF-02, AW-WF-05 |
| AW-FR-006 | AW-WF-01, AW-WF-03, AW-WF-07 |
| AW-FR-007 | AW-WF-01, AW-WF-03, AW-WF-07 |
| AW-FR-008 | AW-WF-03, AW-WF-07 |
| AW-FR-009 | AW-WF-03, AW-WF-08 |
| AW-FR-010 | AW-WF-03, AW-WF-16 |
| AW-FR-011 | AW-WF-01, AW-WF-03, AW-WF-24 |
| AW-FR-012 | AW-WF-17 |
| AW-FR-013 | AW-WF-04, AW-WF-05, AW-WF-07 |
| AW-FR-014 | AW-WF-04, AW-WF-05, AW-WF-09, AW-WF-15 |
| AW-FR-015 | AW-WF-04, AW-WF-05 |
| AW-FR-016 | AW-WF-05, AW-WF-10, AW-WF-14 |
| AW-FR-017 | AW-WF-05, AW-WF-14, AW-WF-16 |
| AW-FR-018 | AW-WF-06, AW-WF-07, AW-WF-21 |
| AW-FR-019 | AW-WF-06, AW-WF-07, AW-WF-21 |
| AW-FR-020 | AW-WF-06, AW-WF-07, AW-WF-21, AW-WF-24 |
| AW-FR-021 | AW-WF-06, AW-WF-07 |
| AW-FR-022 | AW-WF-06, AW-WF-07 |
| AW-FR-023 | AW-WF-06, AW-WF-24 |
| AW-FR-024 | AW-WF-06, AW-WF-09, AW-WF-11, AW-WF-14, AW-WF-16, AW-WF-22 |
| AW-FR-025 | AW-WF-03, AW-WF-08, AW-WF-10, AW-WF-20 |
| AW-FR-026 | AW-WF-08, AW-WF-10, AW-WF-20 |
| AW-FR-027 | AW-WF-08, AW-WF-10, AW-WF-20 |
| AW-FR-028 | AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-24 |
| AW-FR-029 | AW-WF-08, AW-WF-10, AW-WF-12, AW-WF-16, AW-WF-18 |
| AW-FR-030 | AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-15 |
| AW-FR-031 | AW-WF-02, AW-WF-08, AW-WF-11, AW-WF-24 |
| AW-FR-032 | AW-WF-08, AW-WF-11 |
| AW-FR-033 | AW-WF-11, AW-WF-16 |
| AW-FR-034 | AW-WF-08, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-19 |
| AW-FR-035 | AW-WF-12, AW-WF-16, AW-WF-18, AW-WF-19 |
| AW-FR-036 | AW-WF-12, AW-WF-19, AW-WF-23 |
| AW-FR-037 | AW-WF-02, AW-WF-12, AW-WF-24 |
| AW-FR-038 | AW-WF-02, AW-WF-12, AW-WF-19, AW-WF-24 |
| AW-FR-039 | AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-18, AW-WF-19 |
| AW-FR-040 | AW-WF-03, AW-WF-08, AW-WF-09 |
| AW-FR-041 | AW-WF-03, AW-WF-09, AW-WF-15 |
| AW-FR-042 | AW-WF-03, AW-WF-10, AW-WF-15 |
| AW-FR-043 | AW-WF-09, AW-WF-10, AW-WF-18, AW-WF-19, AW-WF-24 |
| AW-FR-044 | AW-WF-10, AW-WF-17, AW-WF-20 |
| AW-FR-045 | AW-WF-07, AW-WF-13 |
| AW-FR-046 | AW-WF-07, AW-WF-13, AW-WF-14 |
| AW-FR-047 | AW-WF-07, AW-WF-14 |
| AW-FR-048 | AW-WF-07, AW-WF-14, AW-WF-15 |
| AW-FR-049 | AW-WF-07, AW-WF-11, AW-WF-14, AW-WF-15 |
| AW-FR-050 | AW-WF-07, AW-WF-09, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-21 |
| AW-FR-051 | AW-WF-07, AW-WF-13, AW-WF-15, AW-WF-22 |
| AW-FR-052 | AW-WF-04, AW-WF-09, AW-WF-14, AW-WF-21 |
| AW-FR-053 | AW-WF-04, AW-WF-14, AW-WF-15, AW-WF-21, AW-WF-22 |
| AW-FR-054 | AW-WF-04, AW-WF-17, AW-WF-21, AW-WF-22 |
| AW-FR-055 | AW-WF-04, AW-WF-17, AW-WF-21, AW-WF-22 |
| AW-FR-056 | AW-WF-04, AW-WF-15, AW-WF-17, AW-WF-21, AW-WF-22 |
| AW-FR-057 | AW-WF-08, AW-WF-20 |
| AW-FR-058 | AW-WF-08, AW-WF-10, AW-WF-17, AW-WF-18, AW-WF-20 |
| AW-FR-059 | AW-WF-08, AW-WF-10, AW-WF-13, AW-WF-16, AW-WF-17, AW-WF-19, AW-WF-23 |
| AW-FR-060 | AW-WF-02, AW-WF-06, AW-WF-08, AW-WF-12, AW-WF-13, AW-WF-21, AW-WF-23, AW-WF-24 |
| AW-FR-061 | AW-WF-01, AW-WF-19, AW-WF-23 |
| AW-FR-062 | AW-WF-01, AW-WF-23 |
| AW-FR-063 | AW-WF-01, AW-WF-02, AW-WF-06, AW-WF-12, AW-WF-13, AW-WF-18, AW-WF-19, AW-WF-23, AW-WF-24 |
| AW-FR-064 | AW-WF-17, AW-WF-20, AW-WF-22 |

### 7.2 Acceptance scenario → workflow

| Source ID | Extension workflows |
|---|---|
| AW-AT-01 | AW-WF-07 |
| AW-AT-02 | AW-WF-08 |
| AW-AT-03 | AW-WF-03 |
| AW-AT-04 | AW-WF-01, AW-WF-03 |
| AW-AT-05 | AW-WF-17, AW-WF-22 |
| AW-AT-06 | AW-WF-16 |
| AW-AT-07 | AW-WF-06, AW-WF-24 |
| AW-AT-08 | AW-WF-12, AW-WF-24 |
| AW-AT-09 | AW-WF-05, AW-WF-10, AW-WF-14, AW-WF-15 |
| AW-AT-10 | AW-WF-08 |
| AW-AT-11 | AW-WF-04, AW-WF-09, AW-WF-15 |
| AW-AT-12 | AW-WF-10, AW-WF-15 |
| AW-AT-13 | AW-WF-10, AW-WF-17 |
| AW-AT-14 | AW-WF-05, AW-WF-14, AW-WF-15 |
| AW-AT-15 | AW-WF-11 |
| AW-AT-16 | AW-WF-07, AW-WF-13 |
| AW-AT-17 | AW-WF-19 |
| AW-AT-18 | AW-WF-18 |
| AW-AT-19 | AW-WF-20 |
| AW-AT-20 | AW-WF-08, AW-WF-16, AW-WF-17 |
| AW-AT-21 | AW-WF-01, AW-WF-19, AW-WF-23 |
| AW-AT-22 | AW-WF-01, AW-WF-23 |
| AW-AT-23 | AW-WF-04, AW-WF-06, AW-WF-21, AW-WF-24 |
| AW-AT-24 | AW-WF-02, AW-WF-12, AW-WF-21, AW-WF-24 |
| AW-AT-25 | AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-21 |
| AW-AT-26 | AW-WF-02, AW-WF-05 |
| AW-AT-27 | AW-WF-04, AW-WF-15, AW-WF-17, AW-WF-20, AW-WF-22 |

### 7.3 Decision vector → workflow

| Source ID | Extension workflows |
|---|---|
| AWS-V01 | AW-WF-03 |
| AWS-V02 | AW-WF-03, AW-WF-08 |
| AWS-V03 | AW-WF-01, AW-WF-03 |
| AWS-V04 | AW-WF-08 |
| AWS-V05 | AW-WF-04, AW-WF-09, AW-WF-15 |
| AWS-V06 | AW-WF-10, AW-WF-15 |
| AWS-V07 | AW-WF-10, AW-WF-14 |
| AWS-V08 | AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-21 |
| AWS-V09 | AW-WF-12, AW-WF-16, AW-WF-18, AW-WF-19 |
| AWS-V10 | AW-WF-19 |
| AWS-V11 | AW-WF-07, AW-WF-13 |
| AWS-V12 | AW-WF-06, AW-WF-08, AW-WF-11, AW-WF-24 |
| AWS-V13 | AW-WF-20 |
| AWS-V14 | AW-WF-04, AW-WF-15, AW-WF-17, AW-WF-20, AW-WF-22 |
| AWS-V15 | AW-WF-05, AW-WF-14, AW-WF-15 |
| AWS-V16 | AW-WF-01, AW-WF-23 |
| AWS-V17 | AW-WF-18, AW-WF-19, AW-WF-23 |
| AWS-V18 | AW-WF-02, AW-WF-12, AW-WF-21, AW-WF-24 |

### 7.4 Core workflow → extension

| Source ID | Extension workflows |
|---|---|
| WF-01 | AW-WF-01, AW-WF-02 |
| WF-02 | AW-WF-01 |
| WF-03 | AW-WF-04, AW-WF-17 |
| WF-04 | AW-WF-21 |
| WF-05 | AW-WF-03, AW-WF-04, AW-WF-05, AW-WF-06, AW-WF-08, AW-WF-10, AW-WF-21, AW-WF-24 |
| WF-06 | AW-WF-04, AW-WF-09, AW-WF-22 |
| WF-07 | AW-WF-03, AW-WF-04, AW-WF-09, AW-WF-10, AW-WF-21 |
| WF-08 | AW-WF-04, AW-WF-17, AW-WF-20, AW-WF-22 |
| WF-09 | AW-WF-07, AW-WF-16, AW-WF-17, AW-WF-19, AW-WF-20 |
| WF-10 | AW-WF-06, AW-WF-07, AW-WF-11, AW-WF-16, AW-WF-17, AW-WF-22, AW-WF-24 |
| WF-11 | AW-WF-05, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-12, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-16 |
| WF-12 | AW-WF-15 |
| WF-13 | AW-WF-13, AW-WF-24 |
| WF-14 | AW-WF-05, AW-WF-06, AW-WF-07, AW-WF-08, AW-WF-09, AW-WF-10, AW-WF-11, AW-WF-13, AW-WF-14, AW-WF-15, AW-WF-21, AW-WF-24 |
| WF-15 | AW-WF-12, AW-WF-16, AW-WF-18, AW-WF-19, AW-WF-23, AW-WF-24 |
| WF-16 | AW-WF-04, AW-WF-12, AW-WF-17, AW-WF-18, AW-WF-22 |
| WF-17 | AW-WF-17, AW-WF-22 |
| WF-18 | AW-WF-20, AW-WF-22 |
| WF-19 | AW-WF-21, AW-WF-22 |
| WF-20 | AW-WF-02, AW-WF-04, AW-WF-06, AW-WF-20, AW-WF-21, AW-WF-24 |
| WF-21 | AW-WF-01, AW-WF-02, AW-WF-03, AW-WF-18, AW-WF-19, AW-WF-20, AW-WF-23, AW-WF-24 |
| WF-22 | AW-WF-01, AW-WF-23 |

### 7.5 NFR verification themes

| NFR | Workflows | Kiểm chứng dự kiến |
|---|---|---|
| AW-NFR-01 | AW-WF-01,07,12,19,24 | Core offline/responsive khi provider lỗi; regression performance |
| AW-NFR-02 | AW-WF-06 | Packet preview latency, cancel và UI responsive |
| AW-NFR-03 | AW-WF-08,10,13,18,19 | Fault injection persist/launch/report/stop, dedup |
| AW-NFR-04 | AW-WF-03,08,10,18,19,23 | Zero unauthorized dispatch trong suite negative paths |
| AW-NFR-05 | AW-WF-02,06,08,12,24 | Secret protection, path/network/tools, explicit consent |
| AW-NFR-06 | AW-WF-01,06,13,23 | Versioned contract và populated DB upgrade |
| AW-NFR-07 | AW-WF-03,06,08,16,18 | Keyboard/DPI/screen reader, text+icon, hidden Auto |
| AW-NFR-08 | AW-WF-04,12,13,20,22 | Source/time/reason, stale/manual labels, usage coverage |
| AW-NFR-09 | AW-WF-10,17,18,20 | Concurrency, wall time, queue/output caps, hard-cap verification |
| AW-NFR-10 | AW-WF-01,19,23 | Backup/restore, no executable authority, rollback |
| AW-NFR-11 | AW-WF-02,08,11,12,18,19 | Real provider smoke per adapter on Windows non-production repo |
| AW-NFR-12 | AW-WF-02,06,07,21,24 | Versioned templates, fakes, manual fallback, no GUI automation |

## 8. Handoff sang các tài liệu kế tiếp

- BUSINESS_RULES_DELTA: formalize state transition, precedence, gate reasons, approval consumption/recipe/revocation, queue stop/rework/claim, budget reserve, freshness/unknown, artifact invalidation, mode race, writer lease, cancellation and recovery. Numeric caps phải được review và provider spike, không hardcode tùy ý.
- ERD_EXTENSION: map independent assignment/intent/run, profile/packet/approval/revisions, role evidence, budget and device-local authority; preserve stable core task UUID. Không tạo bảng tương lai trong v1.0 nếu không cần.
- ARCHITECTURE_EXTENSION / INTEGRATION_EXTENSION: boundary transaction/external side effect, capability per provider, OS sandbox/process ownership, contracts, idempotency, verified launch/cancel/resume, event/report limits; không suy ra CLI capability chỉ từ tài liệu workflow.
- UI_UX_EXTENSION: wireframes theo entry points, error/action states, effective mode, prompt exact preview, owner inbox, accessibility, emergency stop. Các action state phải phản ánh business denial thật.
- UPGRADE_PLAN: migration/rollback, old client, device transfer, no authority replay, v1.0 compatibility review. ROADMAP/TASKS/TEST_PLAN: map 24 AW-WF, 64 AW-FR, 12 AW-NFR, 27 AW-AT, 18 AWS-V; actual tests NOT_RUN.

## 9. Design decisions and open issues

Các điểm chốt trong tài liệu này: 24 workflow IDs độc lập; entry point Today/Task/Workspace/Resume; Manual external flow không phụ thuộc provider runtime; queue có điểm chờ owner acceptance; takeover có bước xác minh writer; context revision và provenance hiển thị trước dispatch; reporting status tách execution outcome; no implicit launch from startup, sync, import, mode or reset. Đây là chi tiết hóa owner-approved mode và hai đặc tả trước, không thêm autonomous runtime hay thay scope v1.0.

Open: số phút/token/cost, max entries/attempts, rework cap, expiry, stop grace time, provider-specific session semantics, actual local enforcement Windows và behavior khi adapter/OS crash. Một managed run pilot là đề xuất, không cấm mở rộng sau verification. Không có estimate v1.1 hoặc date baseline. Không có chứng cứ thực thi CLI, API, WPF, sandbox hoặc cloud trong bước soạn tài liệu này. Owner review còn cần trước freeze/implementation.

## 10. Definition of Done — workflow design

- [x] 24 workflow có preconditions, main flow, failure paths, postconditions/evidence và trace refs.
- [x] Giữ 22 core workflows, 64 AW-FR, 27 AW-AT và 18 AWS-V có mapping; 12 AW-NFR có verification themes.
- [x] Manual/SemiAuto, hidden Auto, all three dispatch policies, New/Resume, role chains, acceptance, takeover, mixed portfolio, budget, crash/stop/sync đều có flow.
- [x] Source integrity and reference coverage kiểm tra bằng script; không thay file v1.0.
- [ ] Owner review/approve document and open decisions.
- [ ] Implement and execute app/real-provider tests on Windows (NOT_RUN).

## Appendix A — Source integrity

SHA-256 của file nguồn tại thời điểm soạn. Dùng để phát hiện drift, không phải proof behavior. Location thực tế trong repo sẽ theo shared version strategy.

| Source | SHA-256 |
|---|---|
| USER_WORKFLOW.md | `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7` |
| PRODUCT_REQUIREMENTS.md | `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2` |
| BUSINESS_RULES.md | `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6` |
| projectos_shared_design/PRODUCT_VISION.md | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |
| projectos_shared_design/VERSION_STRATEGY.md | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |
| projectos_shared_design/ARCHITECTURE_EVOLUTION.md | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |
| projectos_v1.1/PRODUCT_REQUIREMENTS_DELTA.md | `aaed325ee25d54bf917a91c8dbb75c16c31689585666616e1a185e10459c19e2` |
| projectos_v1.1/AGENT_WORKSPACE_SPEC.md | `92c21c8cab04e0417ad54a82441d10740c3ed01008b3881a3b7fcccf1da6a927` |

Validation at authoring: source IDs verified against PRD/AWS/core; 10/10 v1.0 design files byte-identical to original ZIP; ZIP integrity passed. Application execution: 0 tests.
