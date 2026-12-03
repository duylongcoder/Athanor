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
