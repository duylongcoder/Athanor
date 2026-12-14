# Athanor: Yêu cầu và Template cho Test Case

Tài liệu này là chuẩn để viết test case cho mọi tính năng của Athanor. Claude Code dùng nó làm khuôn khi mở rộng test. Mọi case mới phải tuân thủ đúng format và yêu cầu ở đây.

Vai trò:
- **PO (bạn):** xác nhận nguồn của expected result.
- **Claude Code:** viết case theo template, đánh trạng thái DRAFT, rồi chờ PO duyệt.

---

## 1. Yêu cầu khi viết case

- **R1. Một case, một hành vi.** Không gộp nhiều tính năng hoặc nhiều luật vào một case.
- **R2. Expected phải assert được.** Ghi giá trị cụ thể: "Ignite = OFF", "Gold = 120", "Popup đóng, số lớp = 0". Cấm các câu như "hoạt động đúng", "bình thường", "không lỗi" mà không nói rõ là lỗi nào.
- **R3. Expected lấy từ nguồn, không lấy từ code.** Nguồn là GDD, mô tả của PO, hoặc spec đã duyệt. Nếu nguồn không nói, đánh trạng thái `OPEN` và không viết expected. Không đọc code rồi suy ngược ra expected, vì như vậy test chỉ xác nhận code đang làm gì, không kiểm tra code có đúng không.
- **R4. Độc lập.** Mỗi case tự setup tiền điều kiện. Không phụ thuộc thứ tự chạy hoặc kết quả case khác.
- **R5. Tiền điều kiện là state cụ thể.** Không viết "đang ở giữa game". Viết "Save slot 1, 3 nguyên liệu trong túi, Gold = 50".
- **R6. Mode đúng với khả năng đo.**
  - `AUTO`: state đọc được bằng code (PlayMode test).
  - `MANUAL`: cần người nhìn (hiệu ứng, hình ảnh, cảm giác).
  - `BLOCKED_DESIGN`: phụ thuộc quyết định chưa chốt.
- **R7. MANUAL không bao giờ được tự đánh PASS.** Claude Code chỉ ghi hướng dẫn và `NEEDS_HUMAN`.
- **R8. Ưu tiên.** P0 cho softlock, mất dữ liệu, crash. P1 cho luồng chính. P2 cho UI phụ và tinh chỉnh.
- **R9. Không tự thêm luật.** Nếu thấy thiếu luật, ghi vào mục "Câu hỏi cho PO", không tự quyết.
- **R10. Tên test theo ID.** Ví dụ `TUT_HP_02_MaskOutsideEnablesIgnite`.

---

## 2. Template một case

```
### [ID] Tiêu đề ngắn

- **Feature:** tên tính năng (ví dụ: Tutorial / Ignite)
- **Nhóm:** HP | WR | MK | SP | UI | LC | ED | SV | ...
- **Mode:** AUTO | MANUAL | BLOCKED_DESIGN
- **Ưu tiên:** P0 | P1 | P2
- **Nguồn:** đường dẫn GDD hoặc "PO mô tả, ngày ..."
- **Trạng thái nguồn:** CONFIRMED | ASSUMED | OPEN
- **Tiền điều kiện:** state cụ thể (R5)
- **Dữ liệu đầu vào:** save, số lượng, seed, resolution nếu có
- **Các bước:**
  1. Hành động 1
  2. Hành động 2
- **Kết quả mong đợi:** giá trị assert được (R2)
- **Kết quả thực tế:** để trống khi viết, điền khi chạy
- **Trạng thái chạy:** DRAFT | PASS | FAIL | BLOCKED_DESIGN | NEEDS_HUMAN | SKIPPED
- **Bằng chứng:** tên test, log, screenshot
- **Ghi chú:** ...
```

Quy tắc trạng thái nguồn:
- `CONFIRMED`: PO đã xác nhận. Được dùng làm expected.
- `ASSUMED`: giả định của Claude Code hoặc PO chưa xác nhận. Phải nêu trong ghi chú, không được đánh PASS mà không cảnh báo.
- `OPEN`: nguồn không nói. Không có expected. Chỉ ghi câu hỏi.

---

## 3. Coverage tối thiểu cho mỗi tính năng

Mỗi tính năng phải có case ở các chiều sau. Nếu chiều nào không áp dụng, ghi `N/A` kèm lý do, không bỏ trống.

| Chiều | Câu hỏi cần trả lời |
|---|---|
| Happy path | Luồng đúng hoạt động không? |
| Biên | Giá trị 0, 1, tối đa, vượt tối đa có đúng không? |
| Sai / không hợp lệ | Input sai bị từ chối và state không đổi? |
| Lặp / spam | Thao tác lặp nhanh có gây double action không? |
| Gián đoạn | Popup, mất focus, pause, restart có làm hỏng state không? |
| Lưu / tải | Tiến độ có được lưu và tải đúng không? (nếu có) |
| Softlock | Có trạng thái nào người chơi không thoát được không? |
| Hiển thị | Trạng thái trên màn hình khớp với state trong code không? (MANUAL) |

---

## 4. Ví dụ đã áp dụng cho tutorial

### [TUT_HP_02] Click mask ngoài bật Ignite

- **Feature:** Tutorial / Ignite
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả step tutorial, ngày 2026-12-14
- **Trạng thái nguồn:** CONFIRMED
- **Tiền điều kiện:** Step tutorial ACTIVE, A = ReverseMask, B = ReverseMask, Ignite = OFF, không có popup
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click vùng mask ngoài
- **Kết quả mong đợi:** Ignite = ON, Step = ACTIVE
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:**
- **Ghi chú:**

### [TUT_WR_07] Click Material rồi click mask ngoài

- **Feature:** Tutorial / Ignite
- **Nhóm:** WR
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P0 (có thể softlock)
- **Nguồn:** PO mô tả step tutorial, ngày 2026-12-14
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Step ACTIVE, Ignite = OFF do vừa click Material A
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click mask ngoài
- **Kết quả mong đợi:** chưa có. Chờ PO chốt OPEN-2.
  - Nhánh CÓ: Ignite = ON
  - Nhánh KHÔNG: Ignite = OFF, step kẹt
- **Câu hỏi cho PO:** Sau khi Material làm Ignite OFF, click mask ngoài có bật Ignite lại không?
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Ghi chú:**

---

## 5. Quy trình Claude Code khi mở rộng

1. **Đọc** file này và base rules của tutorial.
2. **Kiểm kê** tính năng trong project: scene, script, ScriptableObject, UI. Liệt kê kèm trạng thái có hook test hay chưa. Chưa viết case ở bước này.
3. **Gửi danh sách** cho PO duyệt và gán ưu tiên P0/P1/P2.
4. **Viết case** theo template cho từng tính năng đã duyệt. Mọi case để trạng thái `DRAFT`.
5. **Kiểm tra coverage** theo mục 3. Ghi các chiều còn thiếu.
6. **Gửi báo cáo** gồm: số case, số case theo Mode, số `OPEN`, danh sách câu hỏi cho PO.
7. **Chờ PO duyệt** trước khi chạy. Chỉ chạy case đã `CONFIRMED`, và case `ASSUMED` phải được ghi chú rõ.

---

## 6. Những việc Claude Code không được làm

- Tự đánh PASS cho case MANUAL.
- Tự viết expected từ code.
- Tự quyết luật game khi nguồn không có.
- Sửa logic game để test pass. Chỉ được thêm test helper trong `Tests/`.
- Xóa hoặc sửa case đã `CONFIRMED` mà không có lý do ghi trong báo cáo.
- Chạy case chưa được PO duyệt trong đợt mới.

---

## 7. Câu hỏi cho PO trước khi Claude Code bắt đầu

- Nguồn chính của luật game là gì? GDD, file nào, ở đâu?
- Ai là người duyệt trạng thái `CONFIRMED`? Bạn tự duyệt hay có người khác?
- Có hệ thống save chưa? Nếu có, file save nằm ở đâu?
- Build test có hỗ trợ touch không, hay chỉ chuột?
