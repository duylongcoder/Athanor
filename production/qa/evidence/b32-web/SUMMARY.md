# B32: web checks trên dev build (2026-12-03)

Dev build `WebBuild.BuildDev` (exit 0), phục vụ bằng `python3 -m http.server 8080 -d Athanor/Build/web-dev`, Chrome headless.

| Check | Lệnh | Kết quả |
|---|---|---|
| webtest | `node tools/web/webtest.mjs http://localhost:8080/ <out>/webtest` | exit 0; 129 ảnh; 565 log, 0 lỗi |
| loadsmoke | `node tools/web/loadsmoke.mjs http://localhost:8080/ <out>/loadsmoke` | exit 0; tải xong 0.9 s; 0 lỗi |
| mainhd2d | `node tools/web/mainhd2d.mjs http://localhost:8080/ <out>/mainhd2d 640x360 hud,tiles` | exit 0; sway 27/27, shake 27/27, 54/54 check; 0 lỗi |
| autoplay | `node tools/web/autoplay.mjs http://localhost:8080/ <out>/autoplay 120 3` | exit 0; 40 ảnh; 0 lỗi; thắng bằng Burning Worldseed ở depth 4 |
| descents | `node tools/web/descents.mjs http://localhost:8080/ <out>/descents 180 en` | exit 0; chụp depth 2, 3, 4 (depth 5 là khoảng hở đã chấp nhận, ATHANOR.md §7 mục 6); 0 lỗi |

## Sửa trong lúc chạy

- **`webtest.mjs`, Begin hỏi:** sau B11/B13, Begin có thể hỏi (chuyến đang dở, chuyến của tuần). Hàm `begin()` bấm Begin, chờ hook
  `[title] ask`, rồi bấm nút trái (Chuyến mới). Lần chạy thấy `[title] ask resume d1` và đi tiếp.
- **`webtest.mjs`, số của tutorial:** check cũ đòi "Base 20 / 40 / 240" (thang cũ). Tutorial bây giờ hiện Base 33, ×2, 66, 46, 276,
  đúng như `Tests/PlayMode/Baselines/tutorial_trace.txt` (owner cập nhật 2026-12-01). Check đổi theo baseline đó, không nới.
- **Mã chuyến trên màn tổng kết đè lên nền:** dưới khung hộp thoại không còn hàng trống. Khi thắng, lửa nến trên bàn hiện qua lớp
  tối ở hàng art 285–289 (`autoplay/q1_end_before_fix.png`: mã ở 288–295, đè lên lửa); khi thua, các lá trên tay hiện từ hàng 291.
  Mã chuyến chuyển vào trong khung, giữa hàng nút (hết ở hàng 270) và mép khung (283): `RunOverView.codeAt` (0, −108) → (0, −93),
  chữ ở hàng 273–280, giống hộp Tạm dừng (mã cũng nằm trong khung). Lần thử đầu dời xuống (0, −118) thì tránh được lửa nhưng đè lên
  lá khi thua, nên bỏ. Test `RunOverDepthTests.RunCode_SitsInsideTheFrame_BetweenTheButtonsAndTheEdge` fail trước (306), pass sau.
  Giá trị được ghi vào `RunOver.prefab` qua `SerializedObject`: prefab chưa từng lưu field này, nên đổi giá trị mặc định trong code
  không tới được prefab. Ảnh sau khi sửa: `autoplay/q1_end.png`; golden `runover.*` (en, vi) ghi lại, chữ có dấu không chạm nút.

## Thấy nhưng không sửa

- Tay 8 lá (đặc tính "+2 lá mỗi tay"): chữ lá dưới tràn sang lá kế bên (`webtest/e16_pause_menu_vi.png`). Ghi ở BACKLOG B34 (BLOCKED, quyết định về hình).

## Ảnh trong git

Toàn bộ ~65 MB ảnh giữ trên đĩa ở thư mục này; `.gitignore` ở đây chỉ cho các ảnh tiêu biểu vào git (DECISIONS D15). Mọi `console.txt` và `report.json` đều vào git.
