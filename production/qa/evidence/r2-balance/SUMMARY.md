# Release 2: balance report, chọn đường mục tiêu, dung lượng (2026-12-03/04)

Content tại `eaed62ff` (100 tầng, `depthTargets` 300/1500/7500/37500, `targetGrowth` 1.05, 6 catalyst, mốc 10/30/60, event tới depth 100).
Lệnh: `unity run <abs>/Athanor -- -executeMethod BalanceReports.RunBatch -report <tên> -out <file>`. Mốc so sánh: `../b31-balance/`.

## Sáu report so với B31

| Report | B31 | Release 2 |
|---|---|---|
| balance-matrix, fresh | 141/200 (70%) | 140/200 (70%) |
| balance-matrix, fresh + aspects + events | 131/200 (65%) | 131/200 (65%) |
| balance-matrix, full + aspects + events | 169/200 (84%) | 170/200 (85%) |
| events, không event | 137/200 | 136/200 |
| events, hazard gặp một lần, thấp nhất | cold_draft d4 72% | cold_draft d4 73% (luật ≥ 70%) |
| roles, admin cả 60 run | thắng 78%, depth 4.01 | thắng 78%, depth 4.03 |
| roles, newcomer cả 200 run | thắng 2%, depth 3.22 | thắng 2%, depth 3.22 |
| balance, informed | 141/200 | 140/200 |
| trace | — | trùng từng dòng |

Lệch 1–3 seed: depth 5 nay có mục tiêu (39.375) và 4 lượt thay vì 6 lượt không mục tiêu, nên vài run thua ở depth 5 thay vì thắng.

Report `events` ép mỗi hazard/gamble một lần ở từng depth nó có thể ra. Event mở tới depth 100 làm việc tăng khoảng 24 lần (chạy 44 phút chưa xong). Nay report
tính tới depth sâu nhất mà run không event tới được, cộng thêm một depth (tính thật, ra đúng số của run không event, ví dụ d7 136/200), và ghi
"no run reaches them" cho phần còn lại. Dòng theo depth chỉ in tới depth sâu nhất có số khác 0 (`ByDepth`, `Sim` "losses by depth").
Bản `roles.txt`, `balance.txt` ở đây chạy trước khi sửa cách in, nên còn 100 cột số 0; các số không đổi.

## Chọn đường mục tiêu (B20, D18, D20)

Report `depths` (mới). "full" = bot với profile đủ, aspects + events, không có công thức WorldSeed (đo sức build); "thắng" = có công thức seed, profile mới, aspects + events.

| Mục tiêu đầu | g | Seed | full tới 30 / 60 | thắng (fresh+a+e) | Nguồn |
|---|---|---|---|---|---|
| 300, 1500 | 1.02 | 100 | 90% / 80% | — | sweep 3, lượt đầu (file bị lượt sau ghi đè; số từ log phiên) |
| 300, 1500 | 1.04 | 100 | 81% / 47% | — | như trên |
| 300, 1500 | 1.06 | 100 | 69% / 37% | — | như trên |
| 300, 1500 | 1.07 | 100 | 57% / 29% | — | `depths-sweep4.txt` |
| 300, 1500 | 1.08 | 100 | 53% / 15% | 57/60 = 95% (test EditMode) | `depths-sweep4.txt` |
| 300, 1500 | 1.10 | 100 | 40% / 1% | — | `depths-sweep4.txt` |
| 300, 1500, 3000 | 1.04 | 100 | 41% / 30% | — | `depths-sweep3.txt` |
| 300, 1500, 3000 | 1.06 | 100 | 33% / 16% | — | `depths-sweep3.txt` |
| 300, 1500, 3000 | 1.08 | 60 | 23% / 1% | 93% | `depths-sweep5-3.txt` |
| 300, 1500, 3000 | 1.12 | 60 | 5% / 0% | 88% | `depths-sweep5-3.txt` |
| 300, 1500, 7500 | 1.03 | 60 | 5% / 5% | 85% | `depths-sweep5-2.txt` |
| 300, 1500, 7500 | 1.06 | 60 | 0% / 0% | 83% | `depths-sweep5-2.txt` |
| 300, 1500, 7500, 37500 | 1.02 | 60 | 0% / 0% | 71% (không profile 75%) | `depths-sweep5-1.txt` |
| **300, 1500, 7500, 37500** | **1.05** | 200 | 0% / 0% (fresh tới 5: 4%) | **65% (không profile 70%)** | `depths.txt` (bản ship) |

Owner chốt 60–70% thắng cho profile mới; chỉ đường dốc đầu cũ giữ được. Chọn 1.05, xem `docs/handover/DECISIONS.md` D20.

## Dung lượng release build

`unity build <abs>/Athanor --target WebGL --execute-method WebBuild.Build --allow-dirty-build`, exit 0, máy Mac này.

| | B31 (Mac, D13) | Release 2 |
|---|---|---|
| web.data.unityweb | | 6,300,275 |
| web.wasm.unityweb | | 7,378,661 |
| web.framework.js.unityweb | | 74,558 |
| web.loader.js | | 48,779 |
| index.html | | 6,561 |
| **Tổng** | **13,800,621** | **13,808,834** (+8,213; trần 14,000,000, còn 191,166) |

Một cảnh báo build CS0618 cũ (`Editor/IntroSceneTool.cs`), không có cảnh báo mới.
