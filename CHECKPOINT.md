# PROJECT OS — Current Checkpoint

**Checkpoint revision:** seed-001 • **State:** Draft handoff, not confirmed runtime checkpoint • **Scope:** D2 / pre-development • **Task:** none assigned

## Done
- 25 design drafts prepared (v1.0, shared, v1.1); reference files packaged without editing design source bytes.
- Owner agreed to keep scope, review, packaging and dogfood model.
- Core agent rules, PM playbook, status ledger and templates prepared.

## Remaining
- D2 full semantic design/compatibility review; close blockers and obtain Owner decisions including CR-C01/02/06 as applicable.
- Freeze approved revision/hash, then environment and T001 assignment.

## Decisions / blockers
- Active implementation v1.0 only; v1.1 locked until future approval.
- DESIGN_APPROVED not accepted; no permission to code yet. No runtime provider, repo path, git branch, HEAD, Windows build, credentials or actual hours verified.
- Existing CR list in `docs/review/D2_REVIEW.md`; no source doc edits yet.

## Next action (one concrete step)
In repository root, Codex reads AGENTS.md, PM_AGENT.md, PROJECT_STATUS.md, this file and START_PROMPT.md; runs D2 review and presents decision bundle. Stop before T001 unless Owner explicitly approves the gate and assignment.

## Evidence
- `docs/review/PACK_VALIDATION.json`, `docs/review/DESIGN_SHA256.json` — structural/source checks only.
- No implementation/test result; NOT_RUN. Remaining effort and branch unknown.

PM replaces this snapshot only after checking actual work and keeping prior handoff evidence. Do not mark confirmed app checkpoint or infer work hours from this file.

## PM handoff — 2026-12-08

- Owner đã chốt nhóm quyết định trước freeze theo NOTE. Bản ghi: `docs/review/D2_OWNER_DISPOSITIONS_2026-12-08.json`. D2-01 còn cần xác nhận nhánh xử lý lịch vì NOTE nêu hai phương án.
- Repo `main` tại `6f333d963c0674cb1c9cbfe569680d23059205f8`, worktree có thay đổi đóng gói từ trước. Danh mục thiết kế kiểm tra SHA-256 khớp 93/93 tệp.
- Cài .NET SDK 10.0.404 x64 trong `%LOCALAPPDATA%\Microsoft\dotnet`. Dùng `dotnet.exe` tại thư mục đó, `--info`, restore và build WPF mẫu Release x64 trong thư mục tạm đều thoát 0; build 0 cảnh báo, 0 lỗi. Build PROJECT OS vẫn NOT_RUN.
- Next action: hoàn tất checklist đối chiếu ngữ nghĩa D2 và lập bản freeze candidate theo disposition đã ghi. `DESIGN_APPROVED` vẫn `NOT_ACCEPTED`; T001 chưa dispatch. Quyền Git và snapshot ký duyệt còn thiếu.

## Owner freeze và bàn giao T001 — 2026-12-08

- Owner duyệt `v1.0-d2-freeze-2026-12-08`. Bản ghi `docs/review/D2_FREEZE_V1_0_2026-12-08.json` là overlay trên snapshot đã kiểm lại 93/93 SHA-256. Ledger ghi `DESIGN_APPROVED = Accepted`.
- D2-01: cho phép khởi công kỹ thuật với lịch và capacity Unknown. Giữ cả hai Unknown đến khi có dữ liệu baseline.
- T001 không có dependency nội bộ. Packet `docs/dev/T001_ASSIGNMENT.md`; base `main` tại `6f333d963c0674cb1c9cbfe569680d23059205f8`; điều kiện SDK đã đạt. Tiếp theo giao chat Coder, kiểm tra restore/build x64 và đồ thị references rồi trình Owner.

## T001 InReview — 2026-12-08

- Chat T001 tạo solution sáu project, cấu hình SDK 10.0.404, nullable, x64 và các lockfile. PM đối chiếu 20 tệp ứng viên từ Git checkout-index trong thư mục tạm. Base và nhánh giữ như trên; source ứng viên chưa commit.
- Locked restore và build Release x64 thoát 0, build 0 warning/0 error, Desktop PE là AMD64. Các cạnh project reference khớp Architecture §4, không vòng. Bằng chứng tại `docs/dev/T001_PM_VERIFICATION.json`.
- Next action: Owner nghiệm thu T001. T002 vẫn Backlog. Actual effort, lịch và capacity vẫn Unknown.

## T001 nghiệm thu — 2026-12-09

- Owner xác nhận “T001 Ok rồi”. Ledger ghi T001 Done và liên kết `docs/dev/decisions/T001_ACCEPTED_2026-12-09.json`.
- Đã xác nhận SHA-256 của 20 tệp T001 tại `main`, HEAD `0912681567097699c56f0b99493a8931c0aaeb62`, trùng với ứng viên PM đã kiểm tra. Dùng bằng chứng locked restore, build Windows x64 và kiểm tra project references trong `docs/dev/T001_PM_VERIFICATION.json`.
- Next action: chờ Owner giao T002 (CI và architecture tests). T002 vẫn Backlog; G-M0 Pending. Actual effort, lịch và capacity vẫn Unknown.

## T002 đã giao — 2026-12-09

- Owner yêu cầu mở chat riêng và bắt đầu T002. Chat đang thực hiện tại `main`, base `0912681567097699c56f0b99493a8931c0aaeb62`; xem `docs/dev/T002_ASSIGNMENT.md`.
- DESIGN_APPROVED Accepted và dependency T001 Done. Ledger ghi T002 InProgress. Next action: PM đối soát diff và evidence CI/architecture sau handoff. G-M0 Pending.

## T002 bàn giao — 2026-12-09

- PM xác minh 10 tệp ứng viên, locked restore và build Windows x64 thành công, 9/9 architecture tests pass. TRX thử âm ghi nhận assertion từ chối Domain → WPF. Secret scan không khớp mẫu cấu hình.
- Ledger ghi T002 Blocked: GitHub-hosted workflow NOT_RUN, thiếu run ID và kết quả Windows x64 ở đúng revision. Ứng viên ở working tree `main`, base `0912681567097699c56f0b99493a8931c0aaeb62`. Xem `docs/dev/T002_PM_VERIFICATION.json`.
- Next action: chờ Owner cấp quyền đưa ứng viên lên GitHub để PM xác nhận job. T003 Backlog.

## T002 đã có CI GitHub — 2026-12-09

- Commit `7aa577f8b9874c23dbcd406452d1e387beab3544` trên `main` và `origin/main` khớp hash của cả 10 tệp ứng viên. GitHub run 48210528309, job 147985278360, qua kiểm tra runner Windows x64, scan tĩnh, locked restore, build và test. Xem `docs/dev/T002_HOSTED_CI_VERIFICATION.json`.
- Ledger chuyển T002 sang InReview. Owner đã yêu cầu tiếp T003. Next action: chờ Owner nghiệm thu T002 trước khi giao T003 sang chat triển khai riêng. T003 vẫn Backlog.

## T002 nghiệm thu — 2026-12-09

- Owner nghiệm thu T002 trên commit `7aa577f`. Ledger ghi Done, quyết định tại `docs/dev/decisions/T002_ACCEPTED_2026-12-09.json`.
- T003 có packet `docs/dev/T003_ASSIGNMENT.md`, base `b57c4b4`; chat triển khai tạo nhánh task và mở draft PR sau kiểm tra.
- Chat T003 đã mở, ledger ghi InProgress. Next action: PM nhận PR và đối soát bằng chứng lifecycle Windows. T004 Backlog.
