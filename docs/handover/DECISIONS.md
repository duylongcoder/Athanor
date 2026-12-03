# DECISIONS: quyết định tự chọn trong đợt bàn giao

Mỗi mục gồm bối cảnh, phương án, lý do và cách đảo ngược. Mới nhất ở cuối.

## D01 (2026-12-03): Theo quy ước thật của repo khi bản bàn giao nói khác
- **Bối cảnh:** bản bàn giao nhắc UniTask và `Assets/_Project/Scripts/`. Repo không có UniTask; code ở `Athanor/Assets/Scripts/`; tween là DOTween qua `Motion`.
- **Phương án:** (a) thêm UniTask và di chuyển thư mục; (b) giữ nguyên cấu trúc.
- **Chọn:** (b). Bản bàn giao cấm tự thêm UPM package và yêu cầu theo pattern sẵn có; ADR-0001 và `ATHANOR.md` là nguồn chân lý về kiến trúc.
- **Đảo ngược:** không có gì để đảo.

## D02 (2026-12-03): Commit local trên nhánh riêng
- **Bối cảnh:** `CLAUDE.md` ghi chủ dự án là người commit; bản bàn giao yêu cầu commit local theo từng task.
- **Chọn:** làm theo bản bàn giao (chỉ thị mới hơn), trên nhánh `feature/handover-completion`, không push.
- **Đảo ngược:** xoá nhánh, hoặc chỉ cherry-pick commit muốn giữ.

## D03 (2026-12-03): Agent không spawn sub-agent
- **Bối cảnh:** `CLAUDE.md` mô tả quy trình chia việc cho agent; phiên này không được yêu cầu dùng sub-agent.
- **Chọn:** làm tuần tự trong một phiên; vẫn giữ ranh giới "luật ở Gameplay, test trước".

## D04 (2026-12-03): Golden shot riêng cho từng renderer, vẫn so khớp 0%
- **Bối cảnh:** 11 golden shot lỗi trên máy này (Linux, OpenGLCore, Intel UHD 630) dù code render như cũ: đưa các file render của commit trước vào thì số lệch y hệt. Khác biệt là lấy mẫu ở mép ô (vd. `journal.fresh` lệch 316 điểm ảnh, mắt thường không thấy).
- **Phương án:** (a) nới ngưỡng so sánh; (b) ghi đè baseline chung bằng ảnh của máy này; (c) mỗi renderer một thư mục baseline riêng, thiếu thì dùng thư mục chung.
- **Chọn:** (c). (a) làm yếu check, bị `CLAUDE.md` cấm. (b) làm đỏ máy của chủ dự án. (c) giữ ngưỡng 0% ở mọi máy.
- **Cách dùng:** `Athanor > Write Golden Shots For This Renderer` (batch `Athanor.EditorShared.GoldenShots.WriteAllForThisRenderer`) tạo `golden/<RendererKey>/`. `Write Golden Shots` ghi vào thư mục mà máy đang so.
- **Hệ quả:** một thay đổi hình ảnh có chủ đích phải ghi lại ở mọi renderer đã có thư mục.
- **Đảo ngược:** xoá `golden/OpenGLCore-Intel/`; máy này lại so với baseline chung.

## D05 (2026-12-03): Trộn tự do được giữ bằng hard rule, không bằng cân bằng từng món
- **Bối cảnh:** định hướng yêu cầu trộn card/module không giới hạn, kiểm soát bằng invariant toàn cục. Code cũ chỉ giới hạn gián tiếp (run giữ tối đa 4 catalyst). Fuzz test với chồng catalyst lặp lại tìm ra 2 lỗi: (1) điểm tràn `long`, ra số âm; (2) aspect Cold có thể đóng ô trung tâm cả run.
- **Phương án:** (a) giới hạn số catalyst/aspect giữ được; (b) cân lại từng hiệu ứng; (c) các hard rule toàn cục kèm test fuzz.
- **Chọn:** (c). `RunInvariants` (Gameplay) định nghĩa H1–H8; `RunInvariantsTests` fuzz bằng seed cố định (chồng tới 120 catalyst, hệ số ô tới 1000, run do người chơi ngẫu nhiên lái).
  - H1: một reaction ghi điểm trong `[0, 10^15]` (bão hoà, không tràn), tổng run cũng bão hoà.
  - H2: một chuỗi tối đa 8 reaction. H3: số nguyên liệu còn trên bench = đã đặt − đã tiêu.
  - H4: trials, redraws ≥ 0; tay ≥ `handMin`; rack ≤ `rackSize`; tối đa 3 ô đóng; ô trung tâm không bao giờ đóng.
  - H5: satchel không xuống dưới một tay + 2. H8: lúc chơi luôn Ignite được. Thêm: run luôn kết thúc; cùng seed + cùng lựa chọn cho ra cùng run. Bổ sung 2026-12-03 (B12): mọi lần rút ngẫu nhiên không phụ thuộc Journal của người chơi. Trước đây event Hint (`old_ledger`) rút số lần theo Journal nên các event sau đó lệch; nay chỉ rút đúng 1 lần (`Run_SameSeedEmptyOrFullJournal_DrawsTheSameRun`).
- **Không đổi cân bằng:** trần 10^15 vượt xa mọi điểm của content hiện tại. Cold chỉ dời sang ô kế khi xúc xắc rơi đúng ô trung tâm, nên mọi lần bốc khác giữ nguyên (trace autoplay seed 11/22/33 không đổi).
- **Đảo ngược:** bỏ `Saturate` và nhánh Cold trong `RunStart.PlaceAspect`; test fuzz sẽ đỏ lại.

## D06 (2026-12-03): Lưu run kiểu replay; "Quit to title" thành "Rời đi" (giữ run)
- **Bối cảnh:** định hướng yêu cầu pause bất kỳ lúc nào và thua không tạo cảm giác mất mát. Trước đây đóng trang hoặc Quit to title là mất run.
- **Phương án lưu:** (a) chụp toàn bộ trạng thái bên trong `RunState` (satchel, RNG, offer…); (b) lưu seed + tuỳ chọn + Journal lúc bắt đầu + danh sách nước đi, rồi replay.
- **Chọn:** (b). Nhỏ gọn, không thể lưu ra trạng thái sai, và dựa vào invariant H7 (cùng seed + cùng nước đi → cùng run) đã có fuzz test. Save có `version`; save hỏng hoặc không replay được thì bị bỏ, kèm cảnh báo trong log.
- **Khi nào lưu:** `GameManager.KeepRunSaved()` lưu mỗi khi số nước đi đổi (so sánh số nguyên trong `Update`, không cấp phát lúc đứng yên). Run kết thúc thì xoá save. Không lưu sandbox và các bước có kịch bản của tutorial (lưu tiếp khi tutorial kết thúc).
- **UI:** không thêm nút mới. Nhấn Begin khi có save thì hộp thoại 2 nút sẵn có (hộp skip tutorial) hỏi "Chuyến đi đang dở" với [Đi tiếp] / [Chuyến mới]. Nút Quit trong pause giữ nguyên chỗ, chữ đổi thành "Rời chuyến này? / Chuyến được lưu…".
- **Hệ quả:** golden `pause.quit` (en, vi) và `title.askskip.vi` đổi, đã ghi lại cho renderer `OpenGLCore-Intel`; golden chung phải ghi lại trên máy chủ dự án (checklist thủ công). Chữ bake trong `Pause.prefab` (4 label `ui.pause.quit_*`) được cập nhật bằng Editor script tạm gọi `Label.Relabel`, không sửa tay YAML.
- **Phát hiện kèm theo:** golden `title.askskip.vi` cũ (cả bản chung) hiện chữ **tiếng Anh**. Ở edit mode, `OnEnable` của label trong hộp thoại ẩn không chạy, nên ảnh golden chỉ chụp chữ bake trong prefab. `AskSkip` giờ gán key rõ ràng, nên ảnh vi mới đúng tiếng Việt. `pause.quit.vi` vẫn hiện chữ bake tiếng Anh vì cùng giới hạn đó của bộ chụp golden (ghi là rủi ro, không ảnh hưởng game thật).
- **Đảo ngược:** bỏ `KeepRunSaved` và nhánh `Save.HasRun` trong `ShowTitle`, rồi khôi phục chữ của 3 key `ui.pause.quit_*`.
