# Kiểm tra thay đổi trên Windows x64

Dùng SDK đã pin trong `global.json`. Từ repo root, chạy cùng các bước với workflow `Windows x64 CI`:

```powershell
./tools/Test-SourceSecrets.ps1
dotnet restore ProjectOS.sln --locked-mode -p:Platform=x64
dotnet build ProjectOS.sln -c Release -p:Platform=x64 --no-restore -warnaserror
dotnet test ProjectOS.sln -c Release -p:Platform=x64 --no-build --logger trx --results-directory artifacts/tests
```

Báo cáo TRX nằm trong `artifacts/tests`. Kiểm tra tĩnh dò các mẫu khóa và token phổ biến trong source, tests, CI và cấu hình build. Fixture chỉ dùng dữ liệu tổng hợp.

Mỗi task dùng tên branch đề xuất trong TASKS nếu Owner cấp quyền tạo branch. TASKS đề xuất `feat/T002-wp-m0-01` cho T002. Phân công T002 yêu cầu làm trên `main` hiện tại và giữ Git repo chính ở chế độ chỉ đọc. Quyền Git, giới hạn scope và quy trình nghiệm thu theo `AGENTS.md`.
