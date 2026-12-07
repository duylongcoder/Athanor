# Mô phỏng cân bằng Athanor

Chạy luật và bot của chính game (`Athanor/Assets/Scripts/Gameplay`, `Editor/Simulation/Sim.cs`) ngoài Unity, trên data
`tools/content/snapshot.json`. Cần .NET 10 SDK và python3. Chạy từ thư mục gốc repo.

```sh
dotnet run -c Release --project tools/sim                # chạy đủ, ghi tools/sim/out/report.html và report.json
dotnet run -c Release --project tools/sim -- serve       # mở http://127.0.0.1:5078 với báo cáo gần nhất; kết quả chạy trên web ghi vào out/web.html
dotnet run -c Release --project tools/sim -- test        # tự kiểm tra
```

Tuỳ chọn: `--players 30 --runs 200 --seed 0 --port 5078 --out file.html --params file.json`
(`file.json` dùng đúng tên trường của form trên web, ví dụ `{"targets":[300,600],"chance":true,"descentCap":20}`).

Sau khi đổi content: `Athanor > Content > Write Snapshot` trong Unity, rồi chạy lại.

## Định nghĩa

| Tên | Nghĩa |
|---|---|
| Ngẫu nhiên | đặt bài và chọn đề nghị ngẫu nhiên; mức sàn |
| Tự do | thấy công thức đã biết thì đặt, còn lại đặt bừa; không thử nghiệm có mục tiêu |
| Hardcore | bot học dần (`Newcomer`): lập kế hoạch theo công thức đã biết, tự thử cặp mới |
| Profile X% | đã xong X% goal theo thứ tự content (thưởng rút ngẫu nhiên), biết X% công thức từ tier thấp lên; 100% mở mọi thứ |
| Đạt depth N | run kết thúc ở depth N trở lên (thắng sớm bằng WorldSeed không tính là đạt depth sâu hơn) |

## Giới hạn

- Bot không phải người chơi: dùng để so sánh giữa các bộ số, không phải dự đoán tỉ lệ thật.
- Xác suất WorldSeed và giới hạn Descent là bản thử của `docs/handover/PLAN-R3.md` § 12, chỉ có trong công cụ này
  (`patch.py` sửa bản sao của luật trong `obj/rules`; luật của game không đổi). Nếu code game đổi ở chỗ chèn, build sẽ báo lỗi.
- Trên web, `players x runs` tối đa 100.000 và mỗi lần chỉ chạy một mô phỏng.
