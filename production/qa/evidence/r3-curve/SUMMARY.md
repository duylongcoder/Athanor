# Mô phỏng đợt 2: đường điểm (2026-12-04)

Kết quả và cách đọc: `docs/handover/PLAN-R3.md` § 10. Thư mục này giữ harness và số thô.

- `harness/`: console .NET biên dịch `Athanor/Assets/Scripts/Gameplay` (trừ `Content/*.cs`) cùng `Athanor/Assets/Editor/Simulation/Sim.cs`, rồi đọc `tools/content/snapshot.json`. Chạy từ gốc repo:
  - `dotnet run -c Release --project production/qa/evidence/r3-curve/harness -- parity`: phải ra `fresh wins 0/200, avg depth 3.33` và `full +a+e wins 8/200`, trùng `r3-content/balance-matrix.txt`.
  - `... -- one 300 <g> 1.10 [careers]`: depth 1 = 300, mỗi depth ×g tới depth 10, sau đó ×1,10.
  - `... -- two 300 <g1> <K> <g2> 1.10 [careers]`: ×g1 tới depth K, ×g2 tới depth 10, sau đó ×1,10.
- `runs/`: `g*.txt` là các đường một độ dốc, `c*.txt` cùng các đường đó có thêm bot học dần, `t1`–`t8` là các đường hai độ dốc. Đường đề xuất nằm ở `t7.txt`.
