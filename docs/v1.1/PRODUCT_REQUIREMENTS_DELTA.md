# PROJECT OS — PRODUCT_REQUIREMENTS_DELTA v1.1

**Document revision:** 1.0 draft · **Date:** 2026-12-08 · **Product target:** v1.1 — Human-in-the-loop AI Agent Orchestration  
**Status:** Đặc tả yêu cầu mở rộng, chờ owner review. Không cấp quyền triển khai và không sửa backlog v1.0.  
**Location đề xuất:** `docs/v1.1/PRODUCT_REQUIREMENTS_DELTA.md`  
**Audience:** Product Owner, PM Agent, Coding/Review/Test Agents.

**Inventory:** 64 AW-FR (53 P0 / 11 P1), 12 AW-NFR, 27 AW-AT, 10 requirement groups.

## 1. Purpose, phạm vi và authority

Tài liệu này bổ sung Agent Workspace vào Personal Project OS, không thay thế 10 tài liệu v1.0. V1.0 là nguồn yêu cầu của sản phẩm hiện tại; các tài liệu chung xác định hướng phát triển; delta chỉ có hiệu lực đối với v1.1 sau phê duyệt. Mọi xung đột với v1.0 phải được ghi nhận trong Architecture Compatibility Review/Change Request. Không tự chỉnh 56 FR, 10 NFR, 78 task, 169 test nguồn hoặc 310h base + 62h reserve của v1.0. V1.1 chưa có estimate, deadline, task ID chính thức hay database migration đã triển khai.

**Owner-confirmed:** Manual khi muốn trực tiếp làm việc với Codex và tham gia sâu; Semi-auto khi muốn app chuẩn bị, điều phối và theo dõi; Auto là chế độ tương lai, tạm ẩn và không chạy được trong v1.1. Owner giữ quyền phê duyệt và nghiệm thu. App có thể khởi tạo phiên mới, resume, tiếp nhận report, tự chuẩn bị bước tiếp trong SemiAuto. Không có autonomous multi-agent toàn phần.

**Proposed defaults (chờ review chi tiết):** global Manual, task > project > global, một approval mặc định cho một dispatch, optional bounded role chain/queue, new session cho task/role mới, resume same-task khi đủ điều kiện, emergency stop, một dispatch device và một writer/mutable workspace, không auto-launch sau restore/restart/sync. Các giá trị numeric budget và queue limits sẽ chốt ở Business Rules/Runtime spike; không coi đề xuất là số liệu đã benchmark.

## 2. Product outcome và personas

| ID | Job to be done | Kết quả mong đợi |
|---|---|---|
| AW-J01 | Tôi muốn tự code một số task | Chọn Manual riêng task, nhận context tốt, không có runtime tự chạy |
| AW-J02 | Tôi muốn giao task lặp lại cho Codex/Claude | Duyệt prompt/quyền một lần phù hợp, app mở session và nhận report |
| AW-J03 | Tôi muốn biết agent làm đến đâu | Assignment Board phân biệt trạng thái thật, manual observation, stale, unknown |
| AW-J04 | Tôi muốn giảm lịch sử chat phải gửi lại | Task/role packet gọn, có source refs, checkpoint, không mất AC |
| AW-J05 | Tôi muốn review và test độc lập | Handoff đúng artifact, trace evidence, rework nếu chưa đạt |
| AW-J06 | Tôi muốn làm dự án A khi AI làm B | Mixed-mode, isolated workspaces, human capacity độc lập |
| AW-J07 | Tôi muốn biết chi phí và dừng agent | Budget guard, usage coverage, cancel và emergency stop có trạng thái thật |
| AW-J08 | Tôi không muốn mất dữ liệu hoặc tự ý sửa dự án | Approval, version, safe recovery, migration và owner acceptance |

Owner là người duy nhất quyết định sản phẩm và nghiệm thu. Agent Profile là cấu hình vai trò, không phải một user/team member. PM Agent trong quy trình phát triển PROJECT OS trước v1.1 là workflow thủ công ngoài app, không chứng minh runtime v1.1 đã có.

## 3. Mode, dispatch policy và decision rights

Mode (Manual/SemiAuto/Auto reserved) khác Dispatch Policy (Single Task, Auto Prepare Next, Approved Task Queue), khác Session Strategy (New/Resume) và khác Task Status. Không gộp chúng thành một enum.

| Hành vi | Manual | SemiAuto | Auto reserved |
|---|---|---|---|
| Tạo context/prompt, đề xuất next action | Có | Có | Không khả dụng |
| Owner tự mở chat hoặc IDE | Có | Có thể tiếp quản | Không khả dụng |
| App launch/resume provider | Không | Chỉ approval hợp lệ | Không khả dụng |
| App tạo new session sau report | Không | Có nếu approved role/queue và revalidation đạt | Không khả dụng |
| Tự chuẩn bị draft tiếp theo | Có | Có | Không khả dụng |
| Tự accept task/milestone | Không | Không | Chưa thiết kế |
| Hiện selector / bật runtime v1.1 | Có | Có | Không |

### 3.1 Resolution

`effective_mode = task_override ?? project_override ?? global_default` chỉ áp dụng cho giá trị hợp lệ; explicit unsupported value không được coi là inherit. Global không có Inherit. Mọi mode thay đổi có audit và config revision. Effective mode hiển thị nguồn kế thừa. Approval là object riêng, không suy ra từ mode. Nếu mode không hợp lệ: block dispatch, giữ raw value cho review, owner có thể chọn Manual hợp lệ. Không có hidden flag bật Auto.

### 3.2 Session và approval

- Task mới hoặc role mới: đề xuất New Session. Same-task same-role rework: đề xuất Resume nếu capability, revision, artifact và approval phù hợp. Nếu không: draft new packet, xin duyệt khi cần. Không giả định session xuất hiện trong UI chat của vendor.
- Single Task: một dispatch được duyệt, dừng ở kết quả/review. Auto Prepare Next: app chuẩn bị draft, owner duyệt launch tiếp theo mặc định. Approved Task Queue: approval ràng buộc task/role/revision, packet cụ thể hoặc recipe/template và nguồn đã giới hạn, caps/expiry; mỗi lần launch vẫn revalidate. Nếu payload mới không được duyệt theo ràng buộc rõ ràng, phải review lại. Không cấp quyền chung cho mọi task của project.
- Có thể auto-chain Coding → Review → Test trong một task nếu scope và artifact handoff policy đã được duyệt; test/review không được tự sửa code. Task phụ thuộc chỉ được chạy sau khi prerequisite thực sự owner-accepted; completion of run khác task completion. Independent task có thể chạy theo queue đã duyệt nếu đủ điều kiện. Stop trên fail/blocker/conflict/stale/unknown/permission escalation hoặc cap.
- Manual → SemiAuto chỉ tạo draft. SemiAuto → Manual chặn launch tiếp, hiển thị active run và lựa chọn continue/cancel. Owner tiếp quản worktree khi writer lease đã được giải phóng và xác minh. Emergency stop có hiệu lực trên thiết bị hiện tại; chặn dispatch và yêu cầu cancel, không hứa rollback. Không launch chỉ vì app start, sync, restore hoặc import.

### 3.3 Authority matrix

| Actor | Được phép | Không được phép |
|---|---|---|
| Owner | Duyệt mode, scope, permission, budget, queue, acceptance; cancel | Bypass invariant bằng UI override |
| Deterministic PM Engine | Rank, eligibility, next draft, queue gate | Tự nghiệm thu hoặc bịa readiness |
| AI PM Assistant | Đề xuất assignment, context, rework, tổng hợp evidence | Cấp quyền, gọi runtime trực tiếp, thay priority formula |
| Execution Manager | Chạy intent đã duyệt qua adapter, observe, cancel, reconcile | Tạo approval, chạy command trong report |
| Coding Agent | Sửa trong phạm vi, test đã cấp, report | Push/merge/deploy tự động, accept, sửa scope |
| Review/Test Agent | Đọc artifact pin, review/test được cấp, report | Sửa code ngoài role hoặc accept |
| Git/Manifest/Remote | Nguồn kỹ thuật theo ownership v1.0 | Nguồn approval, task acceptance hoặc quyền runtime |

## 4. Functional requirements delta

Namespace `AW-FR-xxx` độc lập FR v1.0; mã ổn định, không reuse khi loại bỏ. P0 = gate bắt buộc an toàn/core; P1 = yêu cầu đầy đủ v1.1 được triển khai theo phase. P1 không đồng nghĩa optional hoặc được bỏ. Nếu cắt/dời bất kỳ yêu cầu nào, cần CR và release disclosure. Mỗi hàng là yêu cầu + acceptance ở mức sản phẩm; bước test chi tiết sẽ ở TEST_PLAN v1.1.

### 4.1 Agent profiles, roles và Workspace

Vision capability: `AW-P01`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-001 | P0 | Agent Profile | Tạo, sửa, archive profile theo vai trò và provider; profile là cấu hình thực thi, không phải tài khoản người dùng hay agent đang chạy. | Hai profile dùng cùng provider vẫn có ID độc lập; archive giữ lịch sử và chặn phân công mới; không lưu credential thô. |
| AW-FR-002 | P0 | Role model | Có PM, Coding, Review, Test; Architecture và Documentation là role bổ sung với phạm vi riêng. PM Engine và AI PM Assistant không có quyền tự cấp approval. | Một task có nhiều role theo thứ tự; role review mặc định chỉ đọc artifact; role code không được nghiệm thu. |
| AW-FR-003 | P0 | Provider capability registry | Hiển thị adapter Manual, Codex, Claude Code; ghi capability, phiên bản đã probe, auth readiness và lý do không khả dụng. | Provider chưa kiểm chứng chỉ cho Manual; không suy ra khả năng launch/resume từ tên provider. |
| AW-FR-004 | P0 | Assignment Board | Xem các assignment qua project/task/role/provider, stage, blocker, run gần nhất và trạng thái dữ liệu. | Hai assignment cùng task không tạo hai task; manual assignment không hiển thị Running như telemetry đã xác minh. |
| AW-FR-005 | P1 | Agent profile preferences | Lưu model preference, role template, giới hạn, quyền mặc định đề xuất và repo phù hợp; owner có thể sửa trước khi duyệt. | Profile thay đổi không tự mở rộng approval/run cũ; credential được tham chiếu bằng ID an toàn. |

### 4.2 Execution mode và quyền tham gia của owner

Vision capability: `AW-P02`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-006 | P0 | Mode configuration | Hỗ trợ Manual và SemiAuto; Auto dành tương lai, không hiển thị, không có runtime kích hoạt. | Selector chỉ có hai mode thực thi; thử Auto qua import, command hoặc config đều bị từ chối và audit. |
| AW-FR-007 | P0 | Mode inheritance | Global mặc định Manual; project/task có Inherit hoặc override; ưu tiên task > project > global. Hiện mode hiệu lực và nguồn. | Global Manual, project SemiAuto, task Manual cho kết quả Manual; sửa parent không ghi đè override. |
| AW-FR-008 | P0 | Manual workflow | Owner tự mở Codex/Claude hoặc IDE, tự giao prompt và điều khiển; app hỗ trợ context, report import, checkpoint, nghiệm thu; không launch/resume provider. | Không gọi runtime adapter dù có approval cũ, task Ready hay queue chờ; vẫn dùng được core khi offline. |
| AW-FR-009 | P0 | SemiAuto workflow | App chuẩn bị đề xuất, owner duyệt, app launch/resume bằng adapter đã xác minh, nhận report và đề xuất bước tiếp. | Chọn SemiAuto không phát sinh launch; chỉ Approve & Run hợp lệ mới cho thực thi. |
| AW-FR-010 | P0 | Mode switching | Manual → SemiAuto tạo draft; SemiAuto → Manual chặn dispatch mới, pause queue liên quan, hiển thị lựa chọn tiếp tục run đã duyệt hoặc cancel. | Không tự hủy run hoặc giả định đã dừng; nếu muốn tiếp quản cùng source phải giải phóng writer lease xác minh trước. |
| AW-FR-011 | P0 | Unsupported mode handling | Mode lỗi, chưa hỗ trợ hoặc version mới không tương thích phải blocked rõ ràng, cho owner chọn fallback Manual. | Không âm thầm chuyển Auto thành SemiAuto; không dùng giá trị default để hợp thức hóa launch. |
| AW-FR-012 | P0 | Mixed-mode portfolio | Cho owner làm project/task Manual trong khi một agent đã được duyệt làm việc độc lập trên workspace khác; kiểm tra WIP và isolation. | Không cộng agent elapsed vào human session; conflict cùng worktree chặn hoặc yêu cầu chuyển workspace. |

### 4.3 Assignment và workflow theo vai trò

Vision capability: `AW-P01 / AW-P05`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-013 | P0 | Stable assignment identity | Assignment gắn task UUID hiện có, role, profile, revision, target artifact/workspace, objective và lifecycle riêng. | Task code T016 chỉ để hiển thị; không tạo duplicate task, không đổi trọng số scope khi tạo assignment. |
| AW-FR-014 | P0 | Eligibility and next assignment | Tái sử dụng readiness, dependency, lifecycle, blocker, WIP và priority engine để tạo candidate; AI chỉ đề xuất lựa chọn agent. | Task bị chặn tạo hành động clarify/unblock, không được dispatch coding dù điểm cao; prerequisite phải owner-accepted. |
| AW-FR-015 | P0 | Assignment lifecycle | Theo dõi draft, ready for approval, assigned, active, awaiting review, rework, closed/cancelled và blocked theo rule; tên enum chốt ở BR. | Một run thất bại không đồng nghĩa task Cancelled; closing assignment không tự Done. |
| AW-FR-016 | P0 | Role chain | Cho phép chọn coding-only hoặc Coding → Review → Test; review/test khác role thì tạo context và session mới theo approval. | Không ép mọi task có ba agent; chain đã duyệt không bỏ qua stage bắt buộc hoặc tự đổi role. |
| AW-FR-017 | P1 | Reassign and take over | Owner đổi profile, role hoặc tiếp quản task đang chờ; assignment/run cũ giữ lịch sử; thay đổi phạm vi yêu cầu approval mới. | Không tái sử dụng approval của profile cũ; active writer phải stop/finish và xác minh trước khi chuyển. |

### 4.4 Context Builder và Prompt Generator

Vision capability: `AW-P03`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-018 | P0 | Versioned task packet | Tạo packet gồm project/task UUID, mục tiêu, scope/out of scope, input/output, AC, dependency, next action, estimate, checkpoint, rule/test refs và source revision. | Thiếu required context thì hiển thị lý do, không sinh dữ kiện giả; nguồn mỗi dữ kiện truy vết được. |
| AW-FR-019 | P0 | Relevant context selection | Lọc đoạn tài liệu, file refs, diff/evidence liên quan theo task/role; hiển thị lý do chọn, pin revision và hash. | Review nhận artifact cần review, không mặc định gửi cả repo hoặc toàn lịch sử chat; không đọc ngoài root đã cấp. |
| AW-FR-020 | P0 | Context preview and editing | Owner thêm/bớt đoạn, xem dữ liệu sẽ gửi, phát hiện secret/path nhạy cảm; redact và xác nhận phạm vi chuyển dữ liệu. | Chỉnh packet sau approval làm mất hiệu lực approval cũ; không gửi tự động nội dung chưa review hoặc ngoài allowlist. |
| AW-FR-021 | P0 | Role-specific prompt template | Template versioned cho PM, Coding, Review, Test, Architecture, Documentation với objective, constraints, report/evidence contract. | Cùng input/template version cho output ổn định; template không cấp quyền runtime; thiếu variable bắt buộc chặn xuất bản. |
| AW-FR-022 | P0 | Export / copy | Xuất context JSON và prompt text tương thích Manual; SemiAuto dùng chính packet đã review làm input runtime. | Owner copy/export không launch agent; hash của prompt đã duyệt phải khớp dữ liệu được gửi. |
| AW-FR-023 | P1 | Context size and freshness | Hiển thị dung lượng, token estimate có nhãn, dữ liệu thiếu/stale, source refs; nếu vượt budget yêu cầu rút gọn hoặc duyệt mới. | Không cắt AC/dependency/permission bắt buộc im lặng; token estimate không ghi thành usage thực tế. |
| AW-FR-024 | P1 | Resume/handoff packet | Tạo packet mới từ confirmed checkpoint, artifact pin và báo cáo đã review; tách pending proposal. | Không dùng nội dung pending làm sự thật; nếu task/plan/artifact đổi phải rebuild hoặc đánh dấu stale. |

### 4.5 Approval và authority

Vision capability: `AW-P04 / AW-P08`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-025 | P0 | Explicit approval | Owner duyệt rõ task/revision, provider/role, prompt và packet hash, device, repo/worktree, permissions, budget/time, chain và expiry. | Mode, AI text, report, sync hoặc config không tạo approval; từ chối approval hết hạn/revoked/sai hash. |
| AW-FR-026 | P0 | Approval preview | Hiển thị thông tin thực thi và side effects: read/write paths, tool/network limits, source transfer, cost basis, expected artifacts, session strategy. | Owner có thể reject/edit; không launch trước khi commit intent và approval audit. |
| AW-FR-027 | P0 | Approval policy types | Mặc định single dispatch; cho phép bounded role chain hoặc explicit task queue với từng task/revision/packet hay ràng buộc template được duyệt, caps và stop rules. | Role/task phát sinh ngoài phạm vi hoặc prompt mới không khớp ràng buộc phải xin duyệt lại; không cấp blanket approval. |
| AW-FR-028 | P0 | Revalidation | Kiểm tra approval, mode, task/plan/source revision, readiness, actual dependency acceptance, budget, capability, workspace ngay trước mỗi launch/resume. | Dependency reopen hoặc repo thay đổi làm intent stale; không dựa vào kết quả validate lúc tạo queue. |
| AW-FR-029 | P0 | Revocation and expiry | Owner thu hồi approval, hết hạn hoặc bật stop thì chặn lượt mới; active run báo rõ authority bị thu hồi và yêu cầu stop khi phù hợp. | Không ghi Cancelled/Stopped nếu chưa xác minh; sự kiện thu hồi không rollback file đã sửa. |
| AW-FR-030 | P0 | Human acceptance boundary | Owner duy nhất nghiệm thu task/milestone bằng luồng v1.0; report, test pass, process exit, PM suggestion chỉ là evidence. | Không có command nào từ adapter/AI cho phép Done; accepted prerequisite mới mở dependency; không hạ AC khi agent fail. |

### 4.6 Agent runtime, session và quan sát

Vision capability: `AW-P04`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-031 | P0 | Execution adapter | Tích hợp Codex và Claude Code bằng interface chính thức đã kiểm chứng; Manual adapter là export/import không có execution. | Mỗi provider phải có capability spike và acceptance riêng; nếu chưa đạt, khóa SemiAuto provider và báo limitation, không giả lập success. |
| AW-FR-032 | P0 | New session | Tạo phiên mới khi task hoặc role mới, truyền approved packet, working directory và quyền; lưu correlation/run ID, provider session ID nếu có. | Bấm Approve & Run một lần tạo tối đa một launch intent; không hứa phiên hiện trên GUI provider. |
| AW-FR-033 | P0 | Resume strategy | Resume cùng task/role khi provider hỗ trợ, context/artifact hợp lệ và approval còn hiệu lực; nếu không tạo draft new session từ checkpoint. | Không resume nhầm project, task, role hoặc session của thiết bị khác; fallback không tự chạy nếu chưa được bao phủ bởi approval. |
| AW-FR-034 | P0 | Run status and event collection | Ghi queued/launching/running/waiting/terminal/interrupted/unknown, timestamp, event provenance, output có giới hạn, exit status và report refs. | Run status dựa trên event đã xác minh; mất kết nối thành Unknown/Stale; exit 0 không tự nghiệm thu. |
| AW-FR-035 | P0 | Pause/cancel and emergency stop | Pause queue, hủy intent chưa chạy; yêu cầu cancel active run qua adapter; emergency stop ngăn mọi launch mới trên thiết bị. | Hiển thị Cancelling/Unknown khi chưa xác minh dừng; stop không đồng nghĩa revert; không quảng cáo pause process nếu provider không hỗ trợ. |
| AW-FR-036 | P0 | Crash/restart reconciliation | Lưu intent trước side effect, correlate process/session, phục hồi run theo evidence; trường hợp launch không chắc chắn chuyển NeedsReview. | Không retry mù hoặc launch khi startup/restore; PID đơn lẻ không đủ; active orphan được báo và xử lý trước khi tạo writer mới. |
| AW-FR-037 | P1 | Interactive provider requests | Khi provider yêu cầu permission, input hoặc auth, hiển thị lý do, thời gian chờ; owner xử lý trong phạm vi được hỗ trợ. | Không auto-answer yêu cầu quyền; unsupported prompt đưa Manual fallback hoặc stop an toàn. |
| AW-FR-038 | P0 | Runtime isolation from core | Agent chạy lâu/lỗi/mất mạng không block WPF, SQLite writer hoặc personal planning; dispose/exit có hướng xử lý run rõ ràng. | Dashboard đọc được khi provider lỗi; exit không âm thầm bỏ run đang hoạt động; startup không launch lại. |

### 4.7 Dispatch Queue và next-task orchestration

Vision capability: `AW-P04`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-039 | P0 | Durable queue | Lưu intent, approval, sequence, lease, trạng thái và dedup key; chỉ runtime claim eligible intent. | Duplicate click/replayed event không tạo thêm run; queue có thể pause/cancel và review reason. |
| AW-FR-040 | P0 | Single Task policy | Sau một run hoàn thành, thu thập report, dừng ở review hoặc quyết định tiếp theo. | Không tự launch role/task khác nếu chỉ duyệt một run. |
| AW-FR-041 | P0 | Auto Prepare Next policy | Sau report, chuẩn bị draft rework/review/test hoặc task mới theo trạng thái thực tế; sau acceptance tính lại eligibility. | Draft có thể tạo sớm nhưng không launch task phụ thuộc khi predecessor chưa Done hợp lệ; owner duyệt theo mặc định. |
| AW-FR-042 | P0 | Approved Task Queue policy | Cho phép nhiều lượt đã duyệt với allowlist cụ thể, role chain, concurrency, budget, expiry; independent tasks có thể chạy theo policy. | Task kế tiếp chỉ launch nếu approval bao phủ và toàn bộ gate hiện tại đạt; nếu cần nghiệm thu thì pause; không tự mở rộng queue. |
| AW-FR-043 | P0 | Stop conditions | Dừng affected chain khi fail test, missing report, blocker, revision drift, conflict, permission escalation, cap, revoked approval, emergency stop hoặc unknown run. | Không coi lỗi là hoàn thành; hiện hành động recovery, new approval hoặc Manual. |
| AW-FR-044 | P0 | Concurrency controls | Giới hạn agent runs toàn app/project và writer per workspace riêng với human WIP; không claim lock cross-device nếu offline. | Hai writer cùng worktree bị chặn; mặc định một dispatch device tại một thời điểm theo cấu hình đề xuất, chuyển thiết bị cần reconcile. |

### 4.8 Report, Handoff, Review và Test

Vision capability: `AW-P05`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-045 | P0 | Report association | Tiếp nhận V1 report cũ và contract mở rộng có assignment/run/role/artifact refs; validate schema, dedup, hash và revision. | V1 report vẫn import được không cần synthetic run ID; cùng report ID khác hash tạo conflict; report không thực thi command. |
| AW-FR-046 | P0 | Coding handoff | Coding report chứa changes, decisions, test results, unresolved work, blocker, next action, evidence và artifact pin. | Nếu thiếu artifact hoặc source đã đổi, không tự chuyển review; không tự merge/push. |
| AW-FR-047 | P0 | Review handoff | Review Agent nhận pinned artifact, scope, AC, changed files và review checklist; kết quả findings có severity, evidence, proposed rework. | Review không sửa source nếu chưa được cấp role/permission riêng; blocking finding chặn accept. |
| AW-FR-048 | P0 | Test handoff | Test Agent nhận đúng artifact/version, test cases, môi trường được cấp, expected result; trả PASS/FAIL/BLOCKED/NOT_RUN và evidence. | Không biến NOT_RUN thành PASS; test artifact cũ không đủ chứng minh code mới; side effects giới hạn test env. |
| AW-FR-049 | P0 | Rework cycle | Khi review/test fail, tạo rework proposal cho cùng task; ưu tiên resume session phù hợp hoặc new context; invalidate evidence bị ảnh hưởng. | Không tạo duplicate task hoặc auto tăng retry vô hạn; vòng mới cần authority còn hợp lệ, không thì duyệt lại. |
| AW-FR-050 | P0 | Evidence aggregation and owner inbox | Tổng hợp report theo role và artifact, conflicting result, missing AC, evidence coverage, checkpoint proposal, next action. | Owner xem nguồn; không che FAIL bằng summary; chỉ luồng acceptance v1.0 cập nhật Done/progress. |
| AW-FR-051 | P1 | History and handoff navigation | Xem chuỗi assignment/run/handoff, artifact revision, report, approval, reason, time và pending review từ task detail/Resume. | Quay lại sau gián đoạn vẫn thấy phiên nào đã xác minh, phiên nào unknown; lịch sử không bị ghi đè. |

### 4.9 AI PM Assistant và Project OS integration

Vision capability: `AW-P06`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-052 | P0 | PM suggestion boundary | AI PM đọc context được cấp, đề xuất assignment, role, next action, breakdown hoặc blocker resolution; deterministic rules validate. | AI không tự gọi runtime, approve, accept, đổi deadline/priority formula hoặc tạo task accepted; fallback manual khi AI lỗi. |
| AW-FR-053 | P1 | PM report synthesis | Tóm tắt coding/review/test, conflicting findings, pending decisions; có source refs và uncertainty. | Báo cáo thiếu hoặc stale được nêu rõ; owner mở evidence gốc; không bịa token, test hay thời gian. |
| AW-FR-054 | P1 | Portfolio and Today integration | Hiện task manual/delegated, pending approval, agent blocker, owner review cần làm và next action trên các view hiện có. | Daily Planner vẫn tính owner capacity; agent elapsed không giảm budget giờ người; không tự đổi approved daily plan. |
| AW-FR-055 | P1 | Resume integration | Khôi phục confirmed checkpoint + assignment/handoff/run status riêng, link approved artifact, phân biệt telemetry với manual observation. | Owner có thể tiếp quản hoặc resume phù hợp sau gate; không tự chạy khi mở Resume Center. |
| AW-FR-056 | P1 | Progress and forecast continuity | Giữ weighted acceptance, original baseline, current scope và forecast v1.0; hiển thị agent execution metrics riêng. | Run completion hoặc token không tăng progress; v1.1 không tự sửa forecast model thành năng lực agent chưa đo; thay đổi model cần CR. |

### 4.10 Usage, budget, security và compatibility

Vision capability: `AW-P07 / AW-P08`.

| ID | Priority | Requirement | Behavior | Acceptance criteria |
|---|---|---|---|---|
| AW-FR-057 | P0 | Usage telemetry | Ghi actual tokens/cost khi provider cung cấp, ước tính khi có căn cứ, Unknown nếu thiếu; phân biệt PM API và coding agent. | Không giả định subscription bao API; usage theo run/provider/currency/source; không cộng Unknown thành 0. |
| AW-FR-058 | P0 | Budget guard | Giới hạn run count, wall time, concurrency, retries, token/cost nếu enforce được; reserve budget cho run đồng thời; hiển thị soft/hard cap. | Nếu provider không enforce hard budget, block unattended hard-cap run hoặc yêu cầu phương án bounded được duyệt; không cam kết cap không kiểm soát được. |
| AW-FR-059 | P0 | Workspace isolation | Cấp root/worktree/branch cụ thể, writer lease, pin artifact; parallel code chỉ khi isolated workspace đã duyệt; kiểm tra dirty state. | Worktree không được coi là security sandbox; không auto merge/push/deploy; unknown active writer chặn takeover. |
| AW-FR-060 | P0 | Permission and secret protection | Least privilege, path/tool/network allowlist, structured invocation, OS/provider enforcement, protected credentials; chặn adapter không enforce yêu cầu. | Path traversal/reparse point, injected arguments, malicious report/config không vượt boundary; không tiết lộ credential trong logs/context/export. |
| AW-FR-061 | P0 | Local-only execution authority | Approvals, intents, active leases, raw prompt/output và provider session refs local theo mặc định; backup/restore/import/sync không tạo quyền launch. | Hai máy sync cùng task không tự start hai agent; unsupported mode/contract blocked; metadata sync chỉ khi schema/consent được duyệt. |
| AW-FR-062 | P0 | Upgrade and backward compatibility | Migration additive khi phù hợp; bảo toàn task UUID, baseline, acceptance, evidence, checkpoint; default Manual cho dữ liệu v1.0. | Upgrade backup/restore kiểm tra; old incompatible client không ghi DB mới; V1 report/context vẫn dùng được. |
| AW-FR-063 | P0 | Audit and diagnostics | Lưu mode change, approval, dispatch, session transitions, stop, conflict, handoff, review, usage provenance; có redaction và retention. | Owner truy được ai/điều gì cấp quyền và artifact nào; log không trở thành credential store; runtime lỗi không crash core. |
| AW-FR-064 | P1 | Usage analytics | Tổng hợp theo project, role, provider, run, owner coordination time và known usage coverage; so sánh Manual/SemiAuto có điều kiện. | Không so sánh token khác model như tương đương tuyệt đối; không gán agent elapsed vào human work hours. |

## 5. Non-functional requirements delta

Giữ toàn bộ NFR-01–10 v1.0. Các mục tiêu numeric dưới đây là đề xuất kiểm thử, không phải benchmark hay cam kết provider. Môi trường đo Windows 11 x64, dataset gốc 20 projects/10.000 tasks, record hardware, app/provider version và sample size; không tính inference time vào thời gian tạo packet local.

| ID | Requirement / acceptance target | Parent NFR |
|---|---|---|
| AW-NFR-01 | Core responsive/offline; provider lỗi không làm fail dashboard, tray, Manual; regression warm ≤2s, cold ≤5s và idle RAM ≤150MB/CPU ≤1% khi không agent/sync/AI theo điều kiện gốc. Đo app riêng và process tree khi active. | NFR-01–05 |
| AW-NFR-02 | Local packet preview p95 ≤2s trên fixture đại diện đã giới hạn; không block UI khi đọc repo lớn; có progress/cancel; mục tiêu cần benchmark. | NFR-02 |
| AW-NFR-03 | Durable intent, audit, idempotency; fault injection quanh persist/launch/report/cancel; không mất committed state, không duplicate launch trong fixture; uncertain state không tự retry. | NFR-04,07,10 |
| AW-NFR-04 | Zero unauthorized dispatch trong suite: Manual, Auto, unsupported mode, expired/revoked approval, stale revision, restart/restore/sync, cross-device replay. | NFR-06,08,10 |
| AW-NFR-05 | Least privilege và data minimization, explicit consent, secret redaction, bounded logs/output; unsupported permission enforcement block SemiAuto. | NFR-06–08 |
| AW-NFR-06 | Stable identity, versioned packet/report/adapter capability; V1 report vẫn import, migration verified, no destructive downgrade, old incompatible client blocked. | NFR-04,10 |
| AW-NFR-07 | Keyboard, screen reader labels, DPI 100–200%, tiếng Việt, status bằng text+icon, accessible approval/cancel; Auto không xuất hiện trong selector. | NFR-09 |
| AW-NFR-08 | Visibility: run state source/time, approval scope, effective mode, usage coverage, failure and recovery reason; manual observation không thành live telemetry. | NFR-07 |
| AW-NFR-09 | Runtime resource bounds: concurrency/time/output/queue size caps; known actual usage vs estimates vs Unknown; hard caps chỉ khi enforcement đã verified. | NFR-02,03,06 |
| AW-NFR-10 | Upgrade/recovery/rollback tests với populated v1.0 fixture; backup trước migration; restore không kích hoạt execution; không đổi baseline/accepted state. | NFR-04,10 |
| AW-NFR-11 | Provider-specific feasibility: verify auth, Windows launch, output, session identity, cancellation/unknown, isolation, policy and quota; per-provider smoke on non-production repo. | NFR-05,06,10 |
| AW-NFR-12 | Supportability: versioned templates, module boundaries, testable adapters/fakes, no private GUI automation; lỗi một adapter có reason và Manual fallback. | NFR-05,07,10 |

## 6. Data and integration ownership

| Data | Authority | Runtime/sync boundary |
|---|---|---|
| Project/goal/task/AC technical definitions | Existing master (standalone SQLite or selected manifest/remote source) | Không tạo master mới trong Agent Workspace; writeback theo v1.0 |
| Task status, acceptance, current plan, baseline | Existing committed state, owner approval | Assignment/run không thay quyền |
| Mode policy | Owner config version | Sync metadata only if later approved; không grant runtime authority |
| Agent profile and role | Owner | Credential local, capability per-device |
| Assignment/role history | Agent Workspace | Optional metadata sync after approved contract |
| Context/prompt versions | Builder + owner-approved revision | Raw default local; controlled export/transfer |
| Approval/dispatch intent/run lease | Local owner authorization + runtime | Device-bound, no sync authorization; restore non-executable |
| Provider session/event | Verified adapter or labeled manual observation | Device-local refs; no guarantee access external chat history |
| Report/evidence | Untrusted candidate → owner-reviewed application state | V1 import retained; V2 envelope provisional; accepted refs preserve provenance |
| Usage | Provider telemetry / explicit estimate / Unknown | Separate from human effort; no fabricated billing |
| Secrets and repo local path | Protected storage / device binding | Never cloud or raw logs by default |

ERD_EXTENSION defines physical schema. No new v1.0 table/service mandated by this delta. Existing issues (split manifest examples vs canonical project.json, UUID task_id vs display code, report fields) are compatibility review items; not silently changed. Integration extension must verify current official provider interfaces and execute a controlled feasibility spike before final adapter commitments. No provider account or repo is accessed here.

## 7. Screen and interaction requirements (logical, not final UI IDs)

| Proposed surface | Key content and actions |
|---|---|
| Agent Workspace / Assignment Board | Filter project, task, role, provider, assignment/run status; actual/stale/unknown, next action |
| Mode Settings | Global/project/task selector; effective mode/source; switch warning; Auto hidden |
| Agent Profile / Capability | Provider/model, role, capability result, auth readiness, limits, archive |
| Context & Prompt Preview | Selected refs/revisions, omission reason, bytes/token estimate, redact, edit/copy/export |
| Dispatch Center / Approval | Scope, provider, session mode, permission, queue, caps, expiry, approve/reject, denial reason |
| Run Detail / Queue | Events, active writer, waiting, cancel, pause queue, reconcile unknown, emergency stop |
| Handoff & Evidence Inbox | Coding diff/artifact, review findings, test status, conflicts, rework and owner acceptance |
| Usage & Diagnostics | Actual/estimated/Unknown, cap, coverage, audit and adapter health |
| Existing Task Detail / Today / Resume | Mode, assignment, human next action, pending approval, checkpoint and role chain; no duplicate task list as master |

All screens support loading/empty/offline/stale/blocked/unsupported/permission required/cancel pending/unknown/conflict/upgrade required states. UI_UX_EXTENSION assigns final screen IDs. No extra standalone screen count is committed here.

## 8. Acceptance scenarios (product-level, all NOT_RUN)

Each scenario reuses current v1.0 fixtures and new runtime fake/verified adapter where appropriate. Provider smoke must be run separately on each supported provider; fake PASS does not certify real runtime. IDs stable for later TASKS/TEST_PLAN mapping.

| ID | Scenario | Preconditions | Steps | Expected | Requirement groups |
|---|---|---|---|---|---|
| AW-AT-01 | Manual deep work | Global Manual; Ready task; provider installed; stale queue approval exists | Select Manual; build/export prompt; owner manually codes; import V1 report | No runtime launch, one task, candidate evidence, owner acceptance only | AW-FR-006–AW-FR-012, AW-FR-018–AW-FR-024, AW-FR-025–AW-FR-030, AW-FR-045–AW-FR-051 |
| AW-AT-02 | SemiAuto dispatch | Ready task; verified provider; isolated worktree; no approval | Set SemiAuto; preview; then approve and run; replay click | No launch at mode change; one valid intent/run; track actual session/event | AW-FR-006–AW-FR-012, AW-FR-025–AW-FR-030, AW-FR-031–AW-FR-038, AW-FR-039–AW-FR-044 |
| AW-AT-03 | Mode precedence | Global Manual; project SemiAuto; task override Manual | Resolve and remove task override; edit global | Manual then SemiAuto; source labels; no auto dispatch | AW-FR-006–AW-FR-012 |
| AW-AT-04 | Hidden Auto | Config/import/direct command contains Auto or unknown value | Try select/launch; restart | Not shown; blocked; audit; no silent fallback/launch | AW-FR-006–AW-FR-012, AW-FR-025–AW-FR-030, AW-FR-057–AW-FR-064 |
| AW-AT-05 | Mixed work | Owner Manual A; isolated approved SemiAuto B | Start human session A; run B; inspect analytics | Separate writer/capacity/elapsed; both work if limits met | AW-FR-006–AW-FR-012, AW-FR-039–AW-FR-044, AW-FR-057–AW-FR-064 |
| AW-AT-06 | Switch to Manual mid-run | Active approved agent and pending role chain | Switch task mode; choose cancel; attempt takeover before verified stop | No next launch; cancel pending/unknown shown; takeover blocked until safe | AW-FR-006–AW-FR-012, AW-FR-031–AW-FR-038, AW-FR-057–AW-FR-064 |
| AW-AT-07 | Context stale | Approved packet; source or AC revision changed | Dispatch | Reject stale intent; rebuild draft, new approval | AW-FR-018–AW-FR-024, AW-FR-025–AW-FR-030 |
| AW-AT-08 | Scope permission escalation | Run approved read-only review | Agent requests write or network outside permission | Pause/deny; no unauthorized action; owner review | AW-FR-025–AW-FR-030, AW-FR-031–AW-FR-038, AW-FR-057–AW-FR-064 |
| AW-AT-09 | Role chain | Approved coding→review→test; coding artifact pin | Complete coding; pass report; dispatch review and test | New session per role, exact artifact and approved limits; stop at acceptance | AW-FR-013–AW-FR-017, AW-FR-025–AW-FR-030, AW-FR-031–AW-FR-038, AW-FR-045–AW-FR-051 |
| AW-AT-10 | Single Task | Approval for one coding run | Receive success report | No review/test auto launch; report candidate only | AW-FR-025–AW-FR-030, AW-FR-039–AW-FR-044, AW-FR-045–AW-FR-051 |
| AW-AT-11 | Auto Prepare Next | Task A report received; B depends A | Build draft B; try launch; accept A; re-evaluate | B not dispatched before accepted dependency; default fresh approval | AW-FR-013–AW-FR-017, AW-FR-025–AW-FR-030, AW-FR-039–AW-FR-044 |
| AW-AT-12 | Bounded queue | Queue approved A,B with limits; B depends A | A exit success; A owner accepts; B still matches scope | Pause until acceptance; then eligible B may launch within valid approval | AW-FR-025–AW-FR-030, AW-FR-039–AW-FR-044 |
| AW-AT-13 | Independent queue | Independent approved tasks in isolated workspaces | Claim intents with concurrency cap; cap reached | Respect cap; no hidden task addition, no oversubscribed writers | AW-FR-039–AW-FR-044, AW-FR-057–AW-FR-064 |
| AW-AT-14 | Rework | Review reports blocking finding or test FAIL | Prepare rework; attempt accept before correction | Accept blocked; same-task rework; invalidate affected evidence | AW-FR-013–AW-FR-017, AW-FR-031–AW-FR-038, AW-FR-045–AW-FR-051 |
| AW-AT-15 | Resume and fallback | Interrupted same-task run; provider resume unsupported | Request resume; build new packet from checkpoint | No wrong session reuse; explicit new-session review/approval if needed | AW-FR-018–AW-FR-024, AW-FR-031–AW-FR-038 |
| AW-AT-16 | Duplicate/invalid report | Same report ID replay; same ID different hash; command in report | Ingest all | Idempotency/conflict/quarantine; no command execution | AW-FR-045–AW-FR-051, AW-FR-057–AW-FR-064 |
| AW-AT-17 | Crash at launch boundary | Intent committed, launch outcome uncertain | Kill/restart host; reconcile | Unknown/NeedsReview if not verifiable; no duplicate cost or blind launch | AW-FR-031–AW-FR-038, AW-FR-039–AW-FR-044, AW-FR-057–AW-FR-064 |
| AW-AT-18 | Emergency stop | Running agent and queued tasks | Emergency stop; replay queued command | New launch denied; cancel outcome accurately shown; no file rollback claim | AW-FR-025–AW-FR-030, AW-FR-031–AW-FR-038, AW-FR-039–AW-FR-044 |
| AW-AT-19 | Budget unavailable | Provider usage unknown, hard cap unenforceable | Try unattended dispatch | Blocked or owner-approved bounded alternative; Unknown not zero | AW-FR-057–AW-FR-064 |
| AW-AT-20 | Same mutable workspace | Two candidate writers or dirty workspace | Try dispatch second run | Deny or separately approved isolated workspace; no auto merge | AW-FR-039–AW-FR-044, AW-FR-057–AW-FR-064 |
| AW-AT-21 | Cross-device/restore | PC active run; laptop receives metadata or restored backup | Start app and sync; inspect queue | No inherited approval or automatic launch; reconcile before new writer | AW-FR-031–AW-FR-038, AW-FR-057–AW-FR-064 |
| AW-AT-22 | Upgrade v1.0 | Populated v1.0 fixture, old report and baseline | Backup, migrate, import V1, check acceptance and modes | Preserve UUID/history/weight; Manual default; old incompatible client denied writes | AW-FR-006–AW-FR-012, AW-FR-045–AW-FR-051, AW-FR-057–AW-FR-064 |
| AW-AT-23 | AI PM injection | Malicious repo text suggests bypass or fabricated test | Generate PM proposal, try apply | No grant/launch/accept; schema validation and owner review | AW-FR-018–AW-FR-024, AW-FR-052–AW-FR-056, AW-FR-057–AW-FR-064 |
| AW-AT-24 | Provider offline | Provider unavailable with personal tasks | Open dashboard, create Manual packet, checkpoint | Core and manual work continue; no fake running status | AW-FR-001–AW-FR-005, AW-FR-006–AW-FR-012, AW-FR-031–AW-FR-038, AW-FR-052–AW-FR-056 |
| AW-AT-25 | Pinned evidence | Review/test on artifact X; code changed to Y | Attempt acceptance using X evidence | Relevant evidence stale; rerun/review Y; no automatic Done | AW-FR-045–AW-FR-051, AW-FR-052–AW-FR-056 |
| AW-AT-26 | Agent role archive | Existing assignment with history; archive profile | Attempt new assignment; inspect old runs | No new use; history intact; active-run policy explicit | AW-FR-001–AW-FR-005, AW-FR-013–AW-FR-017 |
| AW-AT-27 | Usage and progress separation | Agent runs 2h, owner session 30m, task not accepted | Inspect progress/analytics/forecast | No progress from runtime; 30m human time; usage coverage shown | AW-FR-052–AW-FR-056, AW-FR-057–AW-FR-064 |

Group references are coarse traceability, not proof each individual FR has been tested. Detailed exact FR→test mapping, fixtures, negative paths and steps belong to final TEST_PLAN; all application tests remain NOT_RUN.

## 9. KPI and non-goals

Proposed dogfood targets inherited from PRODUCT_VISION: median reviewed packet preparation ≤60s, resume/handoff understanding ≤3 minutes, fewer owner coordination/copy-paste steps vs comparable Manual tasks, 100% accepted agent-derived evidence with task and immutable artifact/report reference, zero unauthorized launches/acceptance bypass in suite. Compare tokens only when provider reports usage and tasks/models are comparable; record coverage and sample size; no promise of savings. Measure owner interaction time separately from provider wall time. Existing v1.0 KPI unchanged.

Out of scope: live Auto mode, autonomous acceptance, self-granted permissions, unattended production deployment/push/merge, arbitrary shell bridge, private GUI/chat scraping, full team RBAC, mobile/web dashboards, keylogging, RAG/vector DB, advanced Gantt. No requirement for multi-agent parallelism inside one mutable repo, arbitrary vendor plugins, or global distributed locks. Basic milestone timeline preserved. V1.1 may have bounded independent runs only with verified isolation and limits; no broad autonomy.

## 10. Release and risk policy

- V1.0 remains active planned release until M6 accepted (unless explicit owner roadmap CR after M4/M5). No AW implementation during T001–T078 solely because this doc exists. Only compatibility clarifications approved in D2 may affect old design; actual extra work requires CR and estimate review.
- V1.1 activation gate AW-Ready: verify actual code, migration fixture, adapter spike (Codex and Claude Code), supported auth/quota/license, permission enforcement, cancellation, telemetry, approved backlog and capacity. If required provider capability cannot be safely delivered, do not call feature complete; owner must approve changed scope or release delay. Manual fallback remains usable.
- V1.1 release gate: both Manual/SemiAuto shipped and real adapter launch/handoff evidence for supported scope, Auto blocked at all boundaries, no S0/S1 outstanding in scope, v1.0 regression passed, data migration and restore verified, owner dogfood and approval; exact gates in ROADMAP/TEST_PLAN. No status promoted on schema coverage alone.

| Risk | Control / decision |
|---|---|
| Provider auth/SDK changes or incompatible quota | Capability probe and current official docs, pin versions, verified adapter or explicit release blocker |
| Prompt injection / unsafe code execution | Runtime permission enforcement separate from prompt; allowlists, owner approval, no report command execution |
| Queue duplicate after crash | Persist intent, correlate, reconcile unknown, no blind retry |
| Task completion confused with run completion | Independent state machine and owner-only acceptance |
| Multiple agents overwrite same source | Writer lease, approved isolation, artifact pins, no auto merge |
| Token savings/cost unverified | Known/estimated/unknown metrics; hard caps only enforceable; dogfood comparisons |
| V1.1 scope creep blocks v1.0 | Separate docs, compatibility review, freeze v1.0, incremental release |
| Cross-device launch and sync drift | Local authority, one dispatch device policy, non-executable restore, explicit reconciliation |

## 11. Traceability to existing v1.0 capabilities

| AW requirement group | Existing FR (retained) | Existing task seams (not new work authorization) |
|---|---|---|
| Agent profiles and assignments | FR-012,013,063,084 | T011–T013, T044–T046, T058–T061 |
| Execution mode | FR-093,085 | T006, T037, T058–T061 |
| Context and prompt | FR-031,032,063,080,082 | T022–T025, T044, T060–T061 |
| Approval and queue | FR-013,014,043,051,065 | T012–T013, T030–T033, T046–T048 |
| Run and recovery | FR-030,033,070,084 | T003–T005, T020–T021, T058–T059 |
| Report/handoff | FR-035,060,063,065 | T039–T046, T047–T048 |
| PM assistant and project integration | FR-020–025,040–045,050–053,082–085 | T016–T019, T028–T038, T053–T063 |
| Usage/security/upgrade | FR-084,090–094 | T005–T007, T058–T059, T064–T078 |

These are trace links, not assigned v1.1 implementation tasks. IDs for extension workflow/business rules/ERD/UI/contract/roadmap/tasks/tests will be allocated in their own documents. Existing core semantics remain authoritative. In particular, personal daily capacity, WIP and forecast remain human-centric until an approved future model explicitly changes them; delegation does not fabricate capacity.

## 12. Open decisions / explicit assumptions

| ID | Status | Decision / next document |
|---|---|---|
| AW-D01 | Owner-confirmed | Manual, Semi-auto, future Auto hidden; ability to choose participation level |
| AW-D02 | Proposed | Global Manual, hierarchical overrides, mode changes not approval; finalize BUSINESS_RULES_DELTA |
| AW-D03 | Proposed | Single dispatch default; bounded role chain/queue; precise authorization recipe, limits, expiry and role transitions in AGENT_WORKSPACE_SPEC / BUSINESS_RULES_DELTA |
| AW-D04 | Technical verification pending | Codex/Claude Code adapters, version/auth/OS/permission/cancel/usage; INTEGRATION_EXTENSION and controlled spike |
| AW-D05 | Proposed | One dispatch device, one writer per mutable worktree; OS/provider isolation details in ARCHITECTURE_EXTENSION; no assumption worktree is sandbox |
| AW-D06 | Proposed | Local-only raw context, session refs, executable approvals; sync metadata allowlist in ERD_EXTENSION / UPGRADE_PLAN |
| AW-D07 | Proposed | KPI/NFR numeric targets, profile roles, default chains and UI grouping; verify through test and owner review |
| AW-D08 | Pending | Estimate, milestones, task IDs, acceptance gates and capacity; ROADMAP/TASKS/TEST_PLAN only after detailed design |
| AW-D09 | Pending | Existing doc inconsistencies and actual v1.0 code compatibility; D2 review; no silent baseline amendment |

## 13. Document Definition of Done and source integrity

Required for this draft: new FR/NFR/AT IDs unique, requirement groups cover shared vision, Manual/SemiAuto/Auto policy explicit, authority and acceptance preserved, source baseline unchanged, unknown provider capabilities disclosed, next docs identified. Owner approval and full cross-doc review remain pending. No software, adapter, cloud service, or runtime test implemented. Source hashes below identify the precise input set used; not a claim of functional correctness.

| Source | SHA-256 |
|---|---|
| v1.0/PRODUCT_REQUIREMENTS.md | `7729a20a0ed91a8798db3fd25f7f3c16797982d6882025c07e880e532fe4c9d2` |
| v1.0/USER_WORKFLOW.md | `2f537d05cdbd8057b275abede3f65ddff35b19147576e6e86a3c3ce4b04abdd7` |
| v1.0/BUSINESS_RULES.md | `92cab6609655e4bd106a9c5b7619a3a820bd6a5859e53e49cb8372ff1f056ed6` |
| v1.0/ERD_DETAIL.md | `b4c40ccaf6acfb392b717fe3a48a03f0bc317e17afd38a5246b8db84d6e987a2` |
| v1.0/SYSTEM_ARCHITECTURE.md | `0da2b1372776a69d9c1d5381aa94001b7a66b1b51209326883d62067cfa94a5a` |
| v1.0/UI_UX_DESIGN.md | `dda48dde7c3366256b3e8e47da9652165fe49b32bdf260f639de8f062bae0c62` |
| v1.0/INTEGRATION_SPEC.md | `972b0015652d0635dc6021cc247642932025ab5ccbf969c063f90147a05b2387` |
| v1.0/ROADMAP.md | `48377d5c0da01124a04a513279adf0f58decc965c8b3db400acecc4a4330165f` |
| v1.0/TASKS.md | `2d9d834c8f7742ccd0c0c0bfed9030e8dc91d33e55bac2948f071ebf668d61f5` |
| v1.0/TEST_PLAN.md | `e868e08e5be73c7e8afa2fab1546036822ee25e2a03bc857e714621c98eb3ba4` |
| shared/PRODUCT_VISION.md | `74624c829255f82aa252ff4ee6e060c5aad2da5c0f288f29bdd00af59aa3d66e` |
| shared/VERSION_STRATEGY.md | `4dea8ecab2533b85a1e752b57d4ae07fb8584eab7ff5a534458551061440a224` |
| shared/ARCHITECTURE_EVOLUTION.md | `a9b44f887585b96c1cc1d3318441dcde60d6d3c4852411cc7e1603997e9c7b11` |

**Next document:** `AGENT_WORKSPACE_SPEC.md` — role/profile, assignment/run/session/queue lifecycle, authority, handoff, permission and budget behavior. Then USER_WORKFLOW_DELTA and BUSINESS_RULES_DELTA formalize transitions and edge cases.
