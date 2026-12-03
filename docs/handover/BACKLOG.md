# BACKLOG bàn giao: nguồn trạng thái duy nhất

Lập ngày 2026-12-03. Nhánh làm việc: `feature/handover-completion` (tách từ `feature/phase7-unity-conversion` @ `a4517b09`).
Quyết định tự chọn: [DECISIONS.md](DECISIONS.md). Kết quả test: `results/` (XML bị gitignore, giữ ở máy).

Trạng thái: `TODO` · `DOING` · `DONE` · `BLOCKED`. Ưu tiên: **P0** chặn/lỗi → **P1** cốt lõi → **P2** hoàn thiện.

Cách tiếp tục khi mất ngữ cảnh: đọc file này, lấy mục `DOING` hoặc `TODO` đầu tiên theo thứ tự trong bảng.

Chạy test (Editor phải đóng):

```bash
unity test "$PWD/Athanor" --mode EditMode -o "$PWD/results/test-results-editmode.xml"
unity test "$PWD/Athanor" --mode PlayMode -o "$PWD/results/test-results-playmode.xml"
tools/ci/run.sh all
```

Mốc ban đầu (2026-12-03): EditMode 858/870 (lỗi 12), PlayMode 22/23 (lỗi 1), `run.sh all` xanh.

## P0: chặn hoặc lỗi

| ID | Việc | Phụ thuộc | Tiêu chí hoàn thành | Trạng thái |
|---|---|---|---|---|
| B01 | Bước tutorial 1.4 không sáng vùng nào (asset trỏ `EventHub` khi chưa có hub) | | Sáng Hand + ô 4 + ô 5; có test chặn mọi bước script dùng vùng không tồn tại; `TutorialStepsBakeTests`, `TutorialTraceTests` xanh | DONE |
| B02 | 11 golden shot lỗi trên máy này vì baseline ghi trên GPU khác | | Baseline theo từng loại renderer, vẫn so khớp 0%; EditMode xanh | DONE |

## P1: độ ổn định và tính năng cốt lõi

| ID | Việc | Phụ thuộc | Tiêu chí hoàn thành | Trạng thái |
|---|---|---|---|---|
| B03 | BUG-2 còn lại (`MainScene.Unload` ngoài `finally`), đóng BUG-1 và BUG-2 | B01 | Unload luôn chạy; 2 file bug ghi trạng thái đóng | DONE |
| B04 | Flake `tools/web/webtest.mjs` (`offerFrom` lấy muộn) | | Lấy ở bước 5_1; `node --check` xanh | DONE |
| B05 | 6 file `__pycache__` bị git theo dõi, chạy lint là bẩn cây | | Bỏ theo dõi, thêm gitignore | DONE |
| B10 | Hard rules (global invariants) cho trộn tự do: điểm không âm/không tràn, chuỗi luôn dừng, rack/satchel/trials trong giới hạn, cùng seed cho cùng run | | Test fuzz seed cố định trên mọi catalyst + aspect; vi phạm thì sửa ở Gameplay | DONE |
| B11 | Lưu và tiếp tục run ("pause bất kỳ lúc nào", thoát không mất) | B10 | Snapshot `RunState` khứ hồi đúng; Title có "Continue"; thoát từ pause giữ run; test EditMode + PlayMode (`RunSaveTests`, `RunSaveStoreTests`, `ResumeRunTests`; EditMode 892/892, PlayMode 24/24) | DONE |
| B12 | Seed chia sẻ được | B11 | Mã seed 2 chiều; hiện ở pause và run summary; chơi theo mã qua `?seed=`; cùng mã cho cùng run. Xong: `SeedCode` (CRC-5), "Mã chuyến" ở pause và màn tổng kết, `?seed=`; `SeedCodeTests`, `Run_SameSeedEmptyOrFullJournal_DrawsTheSameRun`; EditMode 909/909, PlayMode 24/24; ảnh `production/qa/evidence/b12-run-code/` | DONE |
| B13 | Mở khoá theo cấp và event xoay vòng | | Đối chiếu hệ goals/event hiện có; quyết định ghi ở DECISIONS; có test cho quy tắc xoay vòng. Xong (D08): cấp = 1 + số goal (`Profile.Level`, hiện ở title); "Chuyến của tuần" mỗi thứ Hai 00:00 UTC, hỏi 1 lần/tuần khi bấm Begin (`WeeklyRun`, `GameClock`); `WeeklyRunTests`, `TitleWeeklyTests`, `WeeklyRunFlowTests`; PlayMode 25/25; ảnh `production/qa/evidence/b13-weekly/` | DONE |

## P2: hoàn thiện

| ID | Việc | Phụ thuộc | Tiêu chí hoàn thành | Trạng thái |
|---|---|---|---|---|
| B20 | Release 2: đường mục tiêu tới depth 100 và tên depth 6–100 | B10 | Luật trong Gameplay + content; thua ở depth 100 khi chưa có WorldSeed; balance report | BLOCKED (D12: đường mục tiêu 6–100 và luật checkpoint chưa có, phụ thuộc đường dược lực owner đang chỉnh, §7 mục 13; đề xuất ở D12) |
| B21 | Release 2: checkpoint 10/30/60 | B20, B11 | Luật + màn chọn; test | BLOCKED (D12: đường mục tiêu 6–100 và luật checkpoint chưa có, phụ thuộc đường dược lực owner đang chỉnh, §7 mục 13; đề xuất ở D12) |
| B22 | Release 2: bench 5×5 từ depth 11 và camera top-down khi chọn nguyên liệu | B20 | Luật bench kích thước động + UI; golden shot | BLOCKED (D12: đường mục tiêu 6–100 và luật checkpoint chưa có, phụ thuộc đường dược lực owner đang chỉnh, §7 mục 13; đề xuất ở D12) |
| B23 | Release 2: rải event trên 100 depth | B20 | Mọi depth có pool event hợp lệ; test | BLOCKED (D12: đường mục tiêu 6–100 và luật checkpoint chưa có, phụ thuộc đường dược lực owner đang chỉnh, §7 mục 13; đề xuất ở D12) |
| B24 | Ending và 4 vật liệu tier 4 cụt đường | | Lời ending theo từng seed (en + vi); không còn vật liệu cụt ngoài chủ đích; test. Xong (D10): dòng 2 riêng mỗi seed (`story.ending.2.<seed>`, `SimpleCutscene.EndingLines`), 4 món cụt giữ làm đích điểm có chủ đích; `EndingLinesTests`, `ContentTests`; ATHANOR.md §4, §7.1, §8 cập nhật. Cảnh ending chưa chụp (xem checklist thủ công) | DONE |
| B25 | Kiểm lại `tier_seeker`, event GiveDiscovery, phân tích `newcomer` theo 12 tier | | Ngưỡng đúng thang mới; test; trích số balance. Xong: ngưỡng `tier_seeker` và mọi event GiveDiscovery đã đúng thang 12 tier (không cần sửa content), có test giữ (`TierScaleTests`); `Sim` đã đếm theo dải rarity (thang 12 tier). Số balance: xem B31 | DONE |
| B26 | Công tắc giảm hiệu ứng (tilt-shift, fog) trong Settings | | Setting lưu được; test; chuỗi en + vi. Xong (D09): `Settings.effects` (mặc định Bật, save cũ giữ Bật), dòng "Effects / Hiệu ứng" gọi `DepthSwitch.Set`, F8 đổi chính setting; `SettingsTests`, `SettingsScrollViewTests.EffectsRow_*`; EditMode 933/933; ảnh `production/qa/evidence/b26-effects/` | DONE |
| B27 | G3: art intro, `LineBox`, rà tiếng Việt | | Đối chiếu intro comic hiện tại; sửa phần còn thiếu. Xong (D11): intro đủ 7 khung, có test; rà `vi.json` theo glossary, sửa `story.ending.1` ("hạt giống"), glossary thêm 5 thuật ngữ mới; `LineBox` giữ như cũ (không có mock), banner tiếng Việt vào checklist thủ công | DONE |
| B28 | Xoá 4 file `tools/web/depth*` của prototype đã bỏ | | File không còn; không tham chiếu treo | DONE |
| B29 | `UnassignedReferenceException` TMP font trong build log | | Tìm nguyên nhân; sửa hoặc ghi rõ. Xong: 5 font TMP `Assets/Art/Fonts/TMP/*_Bitmap.asset` (dynamic, `m_AtlasTextures` trống, 0 tham chiếu, thêm nhầm ở `3bcd3c40`) làm `TMP_EditorResourceManager` ném lỗi khi Editor thoát; đã xoá. `Logs/Editor.log` sau batch: 0 `UnassignedReferenceException` (trước: 1 mỗi lần thoát); EditMode 933/933 | DONE |
| B30 | Version và release notes | B11, B12 | `project.yaml`, `bundleVersion`, `CHANGELOG.md` khớp. Xong: cả ba là 0.5.0, mục changelog 0.5.0 gộp Phase 5a, dòng dung lượng là số đo B31 (D14) | DONE |
| B31 | 6 balance report + dung lượng release build sau DOTween/âm thanh | B10–B25 | Số liệu mới trong docs; build ≤ 14.000.000 B. 6 report exit 0, số ở `production/qa/evidence/b31-balance/SUMMARY.md` (fresh 141/200 = 70%, mốc 66%; NEWCOMER win 2%, depth 3.22). Build **14.024.549 B, vượt trần 24.549 B** do VFX và intro mới (`b074c95d`); chờ owner chọn (D13) | BLOCKED |
| B32 | Web checks (`webtest`, `autoplay`, `loadsmoke`, `mainhd2d`, `descents`) và evidence | B31 | Chạy exit 0, ảnh giữ lại. Cập nhật `tools/web/webtest.mjs`: sau B11/B13, Begin có thể hiện hộp hỏi (run đang dở, chuyến của tuần); bấm nút trái (Chuyến mới) khi thấy hook `[title] ask`. Xong: cả 5 check exit 0, 0 lỗi console (`production/qa/evidence/b32-web/SUMMARY.md`); `webtest.mjs` có `begin()` và số tutorial theo baseline 12 tier; mã chuyến ở tổng kết dời khỏi lửa nến (test fail trước); ảnh tiêu biểu trong git (D15) | DONE |
| B33 | Docs: `ATHANOR.md`, `MEMORY.md`, `RULES.md`, vault, graphify, plan cũ | tất cả | Docs khớp code; vault không còn diff | DONE (RULES.md không đổi vì không có luật mới; plan cũ của template refactor giữ tới bước (g) của owner) |
| B34 | (thấy ở B32) Tay 8 lá (đặc tính "+2 lá mỗi tay"): tên và nhóm của lá dưới tràn sang lá kế bên | | Lá sau che chữ của lá trước, hoặc chữ được cắt theo khung lá; golden có tay 8 lá. Ảnh: `production/qa/evidence/b32-web/webtest/e16_pause_menu_vi.png`. Khoảng cách lá thu lại đúng thiết kế (`handMaxPitch`, `BenchView.cs:148`); chọn cách hiện chữ (cắt, chữ nhỏ hơn, hiện khi trỏ) là quyết định về hình, cần ui-ux-designer và mắt owner | BLOCKED |

## Cần con người

| ID | Việc | Lý do | Trạng thái |
|---|---|---|---|
| H01 | Nghe duyệt toàn bộ âm thanh | CLI không nghe được | BLOCKED |
| H02 | Playtest depth 1–5 trên desktop và điện thoại (audio unlock, rung, kéo cuộn) | Cần thiết bị thật | BLOCKED |
| H03 | Đo GC bench đứng yên trong Editor Profiler; xem cutscene; Play/Stop/Play | Cần Editor tương tác (test EditMode đã đo một phần) | BLOCKED |
| H04 | Đăng itch.io (tiêu đề trang, ảnh, tag) | Cần tài khoản; là hành động công bố ra ngoài | BLOCKED |
| H05 | `git push`, mở PR, CI trên GitHub (cần secret Unity), xoá nhánh remote | Không được tự push; máy không có `gh` | BLOCKED |
