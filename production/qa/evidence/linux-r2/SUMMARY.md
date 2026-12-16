# Test nền 0.6.0 trên Linux (2026-12-04)

Máy: Linux x86_64, Intel UHD 630, Chrome 158, commit `b8efac83` (cây sạch). Chạy bởi qa-engineer; tổng hợp lại từ log trong thư mục này (agent dừng ở giới hạn lượt trước khi viết báo cáo).

| Check | Kết quả | So với bản Mac (r2) |
|---|---|---|
| EditMode | **955/957**: 2 golden lỗi (xem dưới) | Mac 957/957 |
| PlayMode | 26/26 | 26/26 |
| `tools/ci/run.sh all` | xanh (71 unit lint, lint sạch, `check_repo` 0 lỗi, rotate khớp) | xanh |
| loadsmoke | exit 0, tải 1,0 s, 0 lỗi console | như cũ |
| webtest | exit 0, 129 ảnh, 565 log, 0 lỗi | như cũ |
| descents | exit 0, chụp depth 2, 3, 4, 0 lỗi | như cũ |
| mainhd2d | exit 0, **sway 27/27, shake 27/27** | Mac đêm trước: shake 15–16/27 |
| autoplay | exit 0, 40 ảnh, **26 Ignite**, run thua ở depth 3, 0 lỗi | Mac đêm trước: 1 Ignite |
| Release build | **14.032.233 B**, vượt trần 14.000.000 B **32.233 B** | Mac 13.808.834 B |
| Balance report | chưa chạy | |

## Kết luận
- **H06 đóng:** mainhd2d shake và autoplay chạy được trên máy khác (dù tải máy khoảng 9–13 vì build chạy song song), nên lỗi đêm trước là do máy Mac bận. Hai check này không có lỗi thật.
- **Golden trên Linux (`OpenGLCore-Intel`):** `bench.hand8` có ảnh gốc ở thư mục chung (ghi trên Mac) nhưng chưa có trong thư mục Linux. `runover.lost` lệch 0,14% so với ảnh gốc Linux ghi ở `ee86caaf`; nguyên nhân chưa tìm ra (các commit sau đó đổi màn tổng kết hoặc đổi chung). Cần xem ảnh diff rồi ghi lại 2 ảnh gốc Linux. Đây không phải lỗi game.
- **Dung lượng (rủi ro D13 thành thật):** build Linux vượt trần 32.233 B (data 6.524.413, wasm 7.377.920). Job `release-gate` của CI chạy Linux sẽ đỏ. Owner chọn theo D13: đo cổng trên Mac, nâng trần riêng cho Linux kèm lý do, hoặc nén FX.

Log: `editmode-summary.txt`, `playmode-summary.txt`, `ci-all.log`, `*.txt` của từng web check, `build-dev.log`, `build-release.log`. Ảnh: chỉ ảnh tiêu biểu vào git (`.gitignore`, D15).
