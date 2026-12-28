# Tark Market — Status mapping

Snapshot 28/12/2026; Done là đề xuất đồng bộ nghiệm thu lịch sử, không phải trạng thái đã ghi vào DevPilot. T001–T008 theo xác nhận Owner. T010/T013/T015/T034/T037/T038 chỉ Done phạm vi đã nghiệm thu, không đóng gate còn mở. Không tạo ngày hoàn thành giả.

GĐ1: 38/70 Done theo phạm vi triển khai (54,3%). Bổ sung: 13/13 Done. Tổng import: 51/83 đề xuất Done (61,4%). GĐ2/GĐ3 và MFI-05V deferred giữ ngoài import để không làm sai tiến độ scope hiện tại. MFI-01/02 chưa có tên chi tiết; dùng nhãn tạm. Dependency MFI/TH001 chưa xác minh, để trống.

| Mã | Task | Trạng thái đề xuất | Nguồn / giới hạn |
|---|---|---|---|
| T001 | Chuẩn hóa scope V1, decision register và backlog | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T002 | Chuẩn hóa repo, AGENTS, README và PR/task template | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T003 | Scaffold Spring Boot, pin JDK/dependencies và Maven Wrapper | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T004 | Scaffold Next.js, TypeScript, package manager và lockfile | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T005 | Docker local PostgreSQL và cấu hình môi trường | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T006 | Flyway, schema ownership, seed và kiểm tra upgrade nền | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T007 | Module boundaries, exception, money/time conventions | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T008 | API contract và client generation pipeline | Done | Owner xác nhận hồi tố; không có ngày nghiệm thu riêng. |
| T009 | CI PR, branch policy và test harness | Done | PROGRESS.md — mục T009 |
| T010 | Container build, registry, staging deploy và smoke test nền | Done | PROGRESS.md — mục T010; chỉ phần triển khai code, GHCR/staging chưa xác minh. |
| T011 | Wireframe luồng buyer/seller/admin và bộ UI tối thiểu | Done | PROGRESS.md — mục T011 |
| T012 | Thiết kế chi tiết auth, role, profile và migration | Done | PROGRESS.md — mục T012 |
| T013 | Email adapter và verify/reset token nền | Done | PROGRESS.md — mục T013; email thật/staging còn gate. |
| T014 | Đăng ký/đăng nhập/logout và session lifecycle BE | Done | PROGRESS.md — mục T014 |
| T015 | Xác minh email, quên mật khẩu, khóa tài khoản BE | Done | PROGRESS.md — mục T015; email thật/staging còn gate. |
| T016 | UI tài khoản và tích hợp auth | Done | PROGRESS.md — mục T016 |
| T017 | Hồ sơ và sổ địa chỉ buyer end-to-end | Done | PROGRESS.md — mục T017 |
| T018 | Admin bootstrap và route/permission guard | Done | PROGRESS.md — mục T018 |
| T019 | Thiết kế sellers/catalog/inventory M1, DDL và contracts | Done | PROGRESS.md — mục T019 |
| T020 | Object storage, ảnh public và hồ sơ private | Done | PROGRESS.md — mục T020 |
| T021 | Đăng ký shop và nộp hồ sơ BE | Done | PROGRESS.md — mục T021 |
| T022 | UI seller onboarding và admin duyệt shop | Done | PROGRESS.md — mục T022 |
| T023 | Shop membership và staff permissions end-to-end | Done | PROGRESS.md — mục T023 |
| T024 | Commission policy và seller acceptance | Done | PROGRESS.md — mục T024 |
| T025 | Category admin và seed danh mục | Done | PROGRESS.md — mục T025 |
| T026 | Listing/SKU CRUD backend và quy tắc publish | Done | PROGRESS.md — mục T026 |
| T027 | Seller UI sản phẩm, biến thể và ảnh | Done | PROGRESS.md — mục T027 |
| T028 | Điểm xuất hàng, stock và movement BE | Done | PROGRESS.md — mục T028 |
| T029 | Seller UI quản lý tồn kho | Done | PROGRESS.md — mục T029 |
| T030 | Public catalog query, shop page và search cơ bản | Done | PROGRESS.md — mục T030 |
| T031 | Storefront responsive và product detail | Done | PROGRESS.md — mục T031 |
| T032 | Landing page, SEO và social sharing | Done | PROGRESS.md — mục T032 |
| T033 | Demo M1 và integration ownership regression | Done | PROGRESS.md — mục T033; MFI-FINAL xác nhận M1 CLOSED. |
| T034 | Thiết kế order/payment COD/reservation và state transitions | Done | PROGRESS.md — mục T034; nghiệm thu thiết kế, R01–R05 không mặc nhiên PASS. |
| T035 | Cart backend và UI nhiều shop | Done | PROGRESS.md — mục T035 |
| T036 | Shipping zone/rate cấu hình và quote | Done | PROGRESS.md — mục T036 |
| T037 | Reservation APIs và concurrency tests | Done | PROGRESS.md — mục T037; OPEN-FUTURE / OPEN-DEPLOYMENT, writer chưa bật. |
| T038 | Outbox/inbox, worker leases và replay nền | Done | PROGRESS.md — mục T038; OPEN-FUTURE / OPEN-DEPLOYMENT, writer chưa bật. |
| T039 | Checkout orchestration và COD obligations | To Do | Master backlog — chưa có bằng chứng bắt đầu. Next Task đề xuất. |
| T040 | Checkout UI, xác nhận giá và kết quả đặt hàng | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T041 | Buyer order list/detail và quyền truy cập | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T042 | Seller order list/detail, confirm/reject | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T043 | Cancel/expire worker và xử lý quá hạn | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T044 | Email đơn hàng và lịch sử gửi | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T045 | Demo M2 và test E2E đặt hàng | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T046 | Thiết kế fulfillment/aftersales và financial event mapping | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T047 | Shipment và dispatch end-to-end | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T048 | Cập nhật giao hàng, giao thất bại và hàng quay về | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T049 | COD collection, remittance và allocations | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T050 | Admin return case và kiểm hàng end-to-end | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T051 | Refund thủ công và điều chỉnh COD | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T052 | Kiểm thử tích hợp fulfillment/payment/return | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T053 | Thiết kế operational ledger và payout invariants | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T054 | Journal append-only, balance validation và reversal | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T055 | Seller entitlements và eligibility workflow | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T056 | Manual payout batches và chống trả trùng | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T057 | Admin/seller UI đối soát và payout | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T058 | Audit trail, admin tra cứu và tác vụ cần xử lý | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T059 | Định nghĩa KPI, attribution và nhập chi phí marketing | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T060 | Dashboard MVP, report queries và cohort | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T061 | Demo M3 và financial reconciliation tests | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T062 | Security review và kiểm thử quyền toàn hệ thống | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T063 | Performance baseline, indexes và tối ưu có đo | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T064 | Production infra, secrets, TLS và deployment pipeline | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T065 | Metrics, alerts, worker lag và operational runbooks | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T066 | Backup restore drill và rollback rehearsal | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T067 | Content/data launch pack và tài liệu vận hành | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T068 | UAT buyer/seller/admin và sửa lỗi trong scope | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T069 | Release pilot và nghiệm thu go-live | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| T070 | Hypercare, handoff dev và retrospective estimate | To Do | Master backlog — chưa có bằng chứng bắt đầu. |
| MFI-01 | MFI-01 — Phạm vi theo hồ sơ MFI | Done | MFI-FINAL-REPORT.md §4; dependency chi tiết chưa có, không suy diễn. |
| MFI-02 | MFI-02 — Phạm vi theo hồ sơ MFI | Done | MFI-FINAL-REPORT.md §4; dependency chi tiết chưa có, không suy diễn. |
| MFI-03 | Route/component map, feature matrix và implementation plan | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-04 | Design foundation và buyer storefront shell | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-05A | Homepage redesign | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-05B | Catalog redesign | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-05C | Product detail redesign | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-05D | Vendor storefront redesign | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-06 | Feature Registry và Buyer Account | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-07 | Full Integration Regression | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-08 | Owner Demo và M1 Final Acceptance | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| MFI-FINAL | Final Integration và M1 Closure | Done | MFI-FINAL-REPORT.md và PROGRESS.md; dependency chi tiết chưa xác minh. |
| TH001 | Test harness môi trường cô lập | Done | PROGRESS.md — Owner accepted with known limitation. |

## Deferred / roadmap tương lai (không import)
MFI-05V — Visual Demo Fixture: Deferred theo MFI-FINAL.

| ID | Epic | Est giờ base | Phụ thuộc gốc | Đầu ra/phạm vi |
|---|---|---|---|---|
| G2-01 | Discovery app và rà soát tương thích API | 16–28 | M4 | App scope, minimum supported API, security và release policy |
| G2-02 | React Native/Expo nền, navigation, auth và secure storage | 36–60 | G2-01 | Android/iOS app skeleton, session lifecycle, environment build |
| G2-03 | Catalog/search/shop/product detail mobile | 40–64 | G2-02 | Browse và chọn SKU trên thiết bị thật |
| G2-04 | Cart/checkout/order/cancel/return request mobile | 48–80 | G2-03 | Luồng mua và theo dõi đơn, dùng backend hiện có |
| G2-05 | Push notifications và deep links | 20–36 | G2-02 | Đăng ký/thu hồi token, link tới đúng sản phẩm/đơn, không lộ thông tin |
| G2-06 | Online payment: intents, allocations, webhook, refunds | 64–112 | M4 | Một PSP, payment timeout/idempotency/reconciliation; kiểm sandbox và flow phân bổ nhiều shop |
| G2-07 | Tích hợp online payment trên web và mobile | 24–40 | G2-04,G2-06 | Redirect/deep link và retry; server xác minh, không tin callback client |
| G2-08 | Voucher cơ bản và allocation | 40–72 | M4 | Một kiểu voucher mỗi đơn, limit/quota/rollback/hoàn tiền; thêm UI web/app |
| G2-09 | Mobile QA, accessibility và poor-network tests | 32–56 | G2-04,G2-05,G2-07,G2-08 | Ma trận thiết bị, lifecycle/background/offline errors |
| G2-10 | Store release, CI mobile, privacy assets và pilot | 24–40 | G2-09 | Build ký số, nội dung store do khách duyệt, rollout và crash monitoring; thời gian store review tách riêng |
| G3-01 | Discovery theo dữ liệu production, SLO và capacity | 24–48 | G2 | Chọn vấn đề có dữ liệu; không triển khai mọi nhóm cùng lúc |
| G3-02 | Loyalty points và tiers bản đầu | 64–112 | G3-01 | Earn/burn/expiry/reversal và giao diện cơ bản |
| G3-03 | Sponsored listings/quảng cáo nội sàn bản đầu | 80–160 | G3-01 | Campaign/budget/placement/report và chống lặp basic; chưa ad exchange |
| G3-04 | Multi-warehouse, receiving, transfers, picking và fulfillment | 160–280 | G3-01 | Nhiều location, split reservation/shipment, vận hành kho basic; không gồm xây kho vật lý |
| G3-05 | Carrier integration và partial return/refund | 100–180 | G3-04 | Một carrier đầu tiên, webhook/reconciliation, phân bổ tiền và hàng; provider khác est riêng |
| G3-06 | CRM khách hàng, segments và campaign bản đầu | 64–120 | G3-01 | Customer timeline, segmentation và một kênh gửi; không triển khai CRM enterprise |
| G3-07 | Data warehouse và pipeline analytics bản đầu | 100–180 | G3-01 | ETL, data contracts, quality checks, lineage và dashboard cần thiết |
| G3-08 | Search service và catalog projection | 56–100 | G3-01 | Search index, rebuild/backfill, đồng bộ và đo relevance |
| G3-09 | Recommendation baseline | 64–120 | G3-07 | Rule/co-purchase baseline, serving, cold start và đo tác động; chưa custom ML lớn |
| G3-10 | AI pilot có kiểm soát | 48–96 | G3-01 | Một use case: trợ lý nội dung seller; eval, guardrails và cost budget; không gom mọi AI |
| G3-11 | Automatic payout và reconciliation nâng cao | 80–160 | G3-01 | Một provider, approval, unknown outcome, retry/reconcile; phụ thuộc hợp đồng dịch vụ |
| G3-12 | Private label support trong phần mềm | 40–80 | G3-01 | Platform-owned shop/brand và báo cáo; không gồm nguồn hàng/sản xuất/marketing |
| G3-13 | Tách một service khi có bằng chứng cần | 64–128 | G3-01 | Chọn notification/media ít coupling; migration/observability/deploy độc lập; không tính tách toàn bộ Orders/Inventory |
| G3-14 | Integration hardening và release các nhóm đã chọn | 64–120 | Các epic G3 được chọn | Cross-feature regression, load/restore, rollout và runbook; điều chỉnh theo phạm vi thực chọn |

## Đồng bộ
Import JSON qua preview, sau đó dùng workflow Owner Acceptance theo thứ tự dependency. Không ghi SQLite trực tiếp. T039 là Next Task đề xuất, giữ các gate writer/deployment. Nếu baseRevision thay đổi, xuất lại roadmap trước khi import.
