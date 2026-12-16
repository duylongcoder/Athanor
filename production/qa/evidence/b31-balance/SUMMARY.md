# B31: 6 balance report và dung lượng release build (2026-12-03)

Chạy trên nhánh `feature/handover-completion` (HEAD `64df1a7f`, cây làm việc chỉ khác ở docs/vault/webtest).
Lệnh: `unity run Athanor -- -executeMethod BalanceReports.RunBatch -report <r> -out <file>`, cả 6 report exit 0.
Mốc so sánh: `production/qa/evidence/refactor/baseline/` (2026-11-27, trước thang 12 tier, 3 WorldSeed, âm thanh và VFX mới).
Report không khớp byte với mốc, vì content đã đổi từ 2026-11-27 (thang 12 tier, 3 WorldSeed, 87 mục journal, 22 goal).

## Số chính (mới / mốc)

| Report | Dòng | Mới | Mốc 2026-11-27 |
|---|---|---|---|
| balance-matrix | fresh | 141/200 (70%), depth 3.92 | 132/200 (66%), 3.76 |
| balance-matrix | fresh + all catalysts | 167/200 (83%) | 164/200 (82%) |
| balance-matrix | full | 160/200 (80%) | 166/200 (83%) |
| balance-matrix | fresh +aspects+events | 131/200 (65%) | 129/200 (64%) |
| balance-matrix | full +aspects+events | 169/200 (84%) | 166/200 (83%) |
| balance | informed | 141/200 | 132/200 |
| balance | informed, no catalysts | 71/200 | 83/200 |
| balance | uninformed | 0/200 (186 dừng ở depth 1) | 0/200 (190) |
| roles | ADMIN, all runs | win 78%, depth 4.01 | win 78%, 3.98 |
| roles | NEWCOMER, all runs | win 2%, depth 3.22 | win 3%, 2.99 |
| roles | NEWCOMER, Ultimate đầu tiên | median 155, chưa có trong 200 chuyến: 29/40 | median 143, 32/40 |
| events | no event | 137/200 | |
| events | cold_draft (Hazard, mọi depth 3–5) | 77/200 (56%) | |

Đọc nhanh: bot thông thạo thắng tăng nhẹ (66% → 70%) và đi sâu hơn. Người mới vẫn gần như không thắng trong 200 chuyến
nhưng tới depth sâu hơn (2.99 → 3.22). `cold_draft` vẫn là event nặng nhất. Không có chuyến kẹt (`stuck runs 0`).
Không sửa content theo số này (không thuộc phạm vi bàn giao; cân bằng là việc của owner).

## Dung lượng release build

`unity build Athanor --target WebGL --execute-method WebBuild.Build --allow-dirty-build`, exit 0.

| File | 2026-12-01 | 2026-12-03 | Chênh |
|---|---|---|---|
| web.data.unityweb | 6,285,058 | 6,518,498 | +233,440 |
| web.wasm.unityweb | 7,372,028 | 7,376,153 | +4,125 |
| web.framework.js.unityweb | 74,558 | 74,558 | 0 |
| web.loader.js | 48,779 | 48,779 | 0 |
| index.html | 6,561 | 6,561 | 0 |
| **Tổng** | **13,786,984** | **14,024,549** | **+237,565** |

**Vượt trần 14,000,000 B là 24,549 B.** Phần tăng nằm ở data (texture), không ở code (wasm +4 KB cho lưu run, mã chuyến,
chuyến của tuần, công tắc hiệu ứng). Nguồn: commit `b074c95d` (2026-12-01 20:47, "update demo sound and new VFX"), sau lần đo
13,786,984 B: 4 sheet FX vẽ lại (gzip RGBA ước tính 375,583 → 542,296 B, +166,713) và 7 khung intro (`intro_*`, `cellar_stair`,
~357,882 B gzip). Thiết lập import đã gọn (không mip, không readable, không trùng atlas); WebGL ghi đè RGBA32 có chủ đích cho pixel art.
Quyết định: D13 (BLOCKED, chờ owner).

Hai cảnh báo build CS0618 (`FindFirstObjectByType` trong `Editor/IntroSceneTool.cs`, `Editor/Shared/SfxLibraryBuilder.cs`) có từ
`b074c95d`, chỉ trong code Editor, không phải cảnh báo mới của bàn giao.
