# Bảng dữ liệu Athanor

**Data bản 0.7.0** (content ở commit 87512c7f, 2026-12-04, cộng các sửa ngày 2026-12-05; version game trong Unity vẫn ghi 0.6.0). Tạo bằng `python3 tools/content/export_sheets.py` từ `tools/content/snapshot.json` và `lang/vi.json`; không sửa tay (sửa content asset rồi chạy lại).
Bản Google Sheets: [Athanor - Data tables](https://docs.google.com/spreadsheets/d/1IUxSKlFAAS9r9iEIeCChNclE6p3CFYbZr_qV3YTwvBA/edit) (không tự cập nhật: File > Import > Upload `athanor-data.xlsx` > Replace spreadsheet).

| CSV | Một dòng là | Cột chính |
|---|---|---|
| `Materials.csv` | 1 vật liệu (83) | tier, rarity theo tier, potency gốc, chỉ số phản ứng, khoá/nhóm mở khoá, số công thức tạo/dùng, số phản ứng ít nhất từ nguyên liệu khởi đầu, tạo từ / dùng trong |
| `Recipes.csv` | 1 công thức (87) | kết quả (tier, rarity, potency, điểm không catalyst), chỉ số phản ứng tối thiểu, input yếu nhất, số nguyên liệu khởi đầu, khoảng cách rarity, từng input (id, tên, tier, rarity) |
| `Recipe_Rarity_Gaps.csv` | rarity kết quả × rarity input yếu nhất | số công thức (chỗ "đi tắt") |
| `Potency_by_Tier.csv` | 1 tier (0–12) | rarity, sao, potency gốc, hệ số tăng |
| `Depths.csv` | 1 depth (100) | tên en/vi, mục tiêu, hệ số tăng, lượt, chọn aspect, mốc, số event được ra, xác suất có event, id event |
| `Rules.csv` | 1 luật | giá trị trong `GameRules` |
| `Catalysts.csv` | 1 catalyst (34) | rarity, khoá, nhóm, tác dụng, cách tính điểm, thời hạn, chữ en/vi, goal mở khoá |
| `Aspects.csv` | 1 aspect (16) | nhóm, phạm vi, tác dụng, đánh đổi, depth được mời, thời hạn, chữ en/vi |
| `Events.csv`, `Event_Options.csv` | 1 event (27) / 1 kết quả của 1 lựa chọn (47) | loại, depth cho phép, trọng số; yêu cầu, giá, xác suất, được gì |
| `Goals.csv` | 1 goal (22) | chỉ số, mục tiêu, phần thưởng, các món trong nhóm thưởng |
| `Score_Formula.csv` | 1 bước tính điểm | luật và nơi trong code |
