# Release 2: năm web check trên dev build (2026-12-04)

Dev build `WebBuild.BuildDev` tại `47677fb9` + docs (exit 0), phục vụ bằng `python3 -m http.server 8080 --bind 127.0.0.1 -d Athanor/Build/web-dev`,
Chrome headless. Lệnh giống B32 (`../b32-web/SUMMARY.md`).

| Check | Kết quả | So với B32 |
|---|---|---|
| loadsmoke | exit 0; tải xong 0.6 s; 65 log, 0 lỗi | 0.9 s, 0 lỗi |
| webtest | exit 0; 129 ảnh; 574 log, 0 lỗi; Begin hỏi "chuyến dở" (`[title] ask resume d2`, `d1`) và đi tiếp | 129 ảnh, 565 log, 0 lỗi |
| descents | exit 0; chụp depth 2, 3, 4; 136 log, 0 lỗi; HUD depth 4 hiện "/ 37,500" | như B32 |
| autoplay | exit 0; 40 ảnh; 0 lỗi; nhưng chỉ 1 Ignite (xem dưới) | 22 Ignite, thắng ở depth 4 |
| mainhd2d | **exit 1**: sway 27/27, **shake 15–16/27**, 0 lỗi console (3 lần chạy) | sway 27/27, shake 27/27 |

## autoplay và mainhd2d shake: do máy, không do Release 2 (A/B)

Cả hai check dựa vào việc trang chạy kịp: Chrome headless chỉ vẽ frame khi script xin ảnh. Đêm nay máy tải khoảng 4 (WindowServer và Chrome
của người dùng chiếm CPU), trang chạy chậm:
- **autoplay:** `setAuto` bấm F9 lại khi game chưa xác nhận trong 3 s; xác nhận tới trễ nên lần bấm thứ hai tắt bot (`[auto] on`, `[start] ready`, `[auto] off`), run đứng.
- **shake:** mặt ô đọc bằng F10 ngay trước click đã cũ khi click tới; lệch 2–7 px (biên rung 3 px art), click ra ngoài mặt ô.

A/B: dựng lại dev build của `611d75b5` (commit B32 xanh cả năm check) trong worktree tạm, chạy cùng máy, cùng lúc:
- mainhd2d: sway 27/27, **shake 16/27**, exit 1 (`mainhd2d-ab-611d75b5.log`).
- autoplay: **1 Ignite**, cùng chuỗi `[auto] on / [start] ready / [auto] off` (`autoplay-ab-611d75b5*`).

Bản cũ hỏng y như bản mới, nên hai lỗi này là của môi trường. Không sửa script (nới thời gian chờ là làm yếu check). Owner chạy lại hai check
này khi máy rảnh; nếu shake vẫn đỏ trên máy rảnh thì là lỗi thật, mở lại. Thư mục `mainhd2d-run1`, `mainhd2d-run2-killed` (phiên bị kill
giữa chừng), `autoplay-run1` là các lần chạy trước, giữ lại làm bằng chứng.

## Ảnh trong git

Khoảng 78 MB ảnh giữ trên đĩa; `.gitignore` ở đây chỉ cho các ảnh tiêu biểu vào git (D15). Mọi `console.txt`, `report.json`, log vào git.
