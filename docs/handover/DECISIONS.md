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
  - H5: satchel không xuống dưới một tay + 2. H8: lúc chơi luôn Ignite được. Thêm: run luôn kết thúc; cùng seed + cùng lựa chọn cho ra cùng run.
- **Không đổi cân bằng:** trần 10^15 vượt xa mọi điểm của content hiện tại. Cold chỉ dời sang ô kế khi xúc xắc rơi đúng ô trung tâm, nên mọi lần bốc khác giữ nguyên (trace autoplay seed 11/22/33 không đổi).
- **Đảo ngược:** bỏ `Saturate` và nhánh Cold trong `RunStart.PlaceAspect`; test fuzz sẽ đỏ lại.
