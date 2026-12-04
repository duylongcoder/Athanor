# Bản 0.7.0: plan (nháp, 2026-12-04)

Số liệu đầy đủ từng dòng: `docs/data/` (Google Sheets: [Athanor - Data tables](https://docs.google.com/spreadsheets/d/1IUxSKlFAAS9r9iEIeCChNclE6p3CFYbZr_qV3YTwvBA/edit)).

## 1. Việc và trạng thái

| # | Việc | Quyết định | Trạng thái |
|---|---|---|---|
| 1 | Bỏ mốc 10/30/60 và bỏ lưu/Continue run | owner chốt 2026-12-04 | chờ test nền xong rồi sửa code |
| 2 | Đủ 6 catalyst: màn đổi (3 mới + 6 đang giữ, hoặc bỏ qua) | owner chốt | chờ |
| 3 | Event 1 lần mỗi 5 depth | owner chốt; còn điều chỉnh danh sách (mục 3) | chờ |
| 4 | Đường điểm theo hai kiểu người chơi | owner đồng ý chọn bằng mô phỏng đợt 2; đề xuất ×1,65 tới 5, ×1,55 tới 10 (mục 10) | chờ áp vào content + viết lại test cân bằng |
| 5 | Worldseed ra quá sớm | owner: không khoá theo depth; dùng xác suất (mục 12) | bản thử xong, chờ owner chốt luật |
| 6 | Test nền trên Linux | QA agent | xong: `production/qa/evidence/linux-r2/SUMMARY.md` (H06 đóng; 2 golden Linux; build Linux vượt trần 32.233 B) |
| 7 | Mockup B22 (bench 5×5) | **owner huỷ 2026-12-04**: bench giữ 3×3 cả 100 depth | huỷ; mockup giữ làm tư liệu |
| 8 | Sheet dữ liệu | | v2 xong: 12 tab, CSV ở `docs/data/csv/` (mục lục `docs/data/README.md`) |
| 9 | Siết rarity của công thức (Worldseed ra quá sớm) | owner chốt hướng; chọn mức ở mục 7 | nháp |
| 10 | Catalyst có thời hạn (1–2 depth rồi tự huỷ) | owner chốt hướng; danh sách ở mục 8 | nháp |
| 11 | Event cho aspect có thời hạn (không giới hạn số aspect) | owner chốt hướng; danh sách ở mục 9 | nháp |

## 2. Catalyst hiện có (26)

Giữ tối đa 6 mỗi run. "Mở sẵn" = có từ đầu (9); còn lại (17) là thưởng goal.

| Nhóm tác dụng | Catalyst (độ hiếm, * = mở sẵn) | Tác dụng |
|---|---|---|
| Nhân theo loại | Bellows, Bestiary, Herbarium, Alembic (Common*) | ×2 phản ứng có Quặng / Thú / Thảo mộc / Thuốc |
| Nhân theo hình | Wide Crucible (Uncommon*) | ×1,5 phản ứng từ 3 nguyên liệu |
| | Quick Hands (Uncommon*) | ×1,5 phản ứng 2 nguyên liệu |
| | Heart Tile (Uncommon*) | ×2 phản ứng chạm ô giữa |
| | First Spark (Uncommon*) | ×3 phản ứng đầu mỗi lượt |
| | Hearth Habit (Uncommon) | ×2 khi dùng từ 2 nguyên liệu khởi đầu |
| | Tier Seeker (Uncommon) | ×2 khi kết quả tier ≥ 7 |
| | Cascade (Rare) | ×2 từ phản ứng thứ 3 trong chuỗi |
| Cộng điểm | Grain of Gold (Uncommon*) | +30 mỗi phản ứng |
| | Quiet Bench (Uncommon) | +20 mỗi ô trống |
| Khám phá | Eureka Lens (Uncommon) | phát hiện mới ×3 |
| | Tinker's Eye (Rare) | phát hiện mới đầu tiên mỗi tầng không tốn lượt |
| Luật bàn | Crooked Mirror (Rare) | ô chéo cũng phản ứng |
| | Resonant Slab (Rare) | chuỗi tính cao hơn 1 bậc |
| | Warm Bench (Rare) | +1 chỉ số phản ứng cho nhiệt quanh tâm |
| | Salvage (Rare) | phát hiện còn trên bàn sau chuỗi về giá |
| Tài nguyên | Second Wind (Uncommon) | +1 đổi bài mỗi tầng |
| | Deep Satchel (Rare) | +1 lá mỗi lượt |
| | Hourglass (Legendary) | +1 lượt mỗi tầng |
| | Bottomless Satchel (Legendary) | +2 lá mỗi lượt |
| | Last Breath (Legendary) | một lần mỗi run, tầng thua được thêm 2 lượt |
| Toàn cục | Descent (Rare) | +25% mỗi tầng sâu hơn tầng 1 (ở depth 10 là +225%) |
| | Philosopher's Fire (Legendary) | ×2 mọi phản ứng |

Lưu ý khi run dài hơn: Descent tăng theo độ sâu nên ảnh hưởng mạnh tới đường điểm; 6 ô đầy từ khoảng depth 7, sau đó màn đổi xuất hiện gần như mỗi tầng.

## 3. Event hiện có (19) khi chuyển sang 1 event mỗi 5 depth

Giả định: event ở đầu depth 5, 10, 15, … và đã đến mốc thì chắc chắn có (bỏ trọng số "không có event").

| Event | Loại | Depth cho phép | Trọng số | Làm gì | Với nhịp 5 |
|---|---|---|---|---|---|
| A Keepers' Altar | Choice | 1–4 | 2 | bỏ 1 phát hiện, +1 lượt | **không bao giờ ra** |
| A Forgotten Satchel | Find | 1–3 | 2 | nhận 1 phát hiện tier ≤ 6 | **không bao giờ ra** |
| Names in the Wall | Lore | 1–2 | 1 | không | **không bao giờ ra** |
| Warm Roots | Lore | 3–4 | 1 | không | **không bao giờ ra** |
| A Pinned Note | Lore | 5 | 1 | không | chỉ ở depth 5 |
| An Old Workbench | Choice | 1–100 | 2 | −1 lượt, +2 lá; hoặc +1 đổi bài | giữ |
| A Keeper's Ledger | Choice | 2–100 | 2 | −1 đổi bài, 1 gợi ý | giữ |
| A Keeper's Furnace | Choice | 2–100 | 2 | bỏ 1 phát hiện, phản ứng đầu ×3 | giữ |
| A Dripping Well | Gamble | 1–100 | 2 | 50/50: +1 lượt hoặc mất 1 lá | giữ |
| A Shifting Bench | Gamble | 2–100 | 2 | 50/50: ô nóng hoặc ô bị khoá | giữ |
| A Buried Crate | Gamble | 3–100 | 2 | 70% phát hiện, 30% khoá ô | giữ |
| A Glinting Seam | Find | 3–100 | 2 | nhận phát hiện tier 4–9 | giữ |
| A Sealed Shrine | Shrine | 2–100 | 1 | nâng cấp 1 catalyst | giữ |
| A Quiet Shrine | Shrine | 3–100 | 1 | −2 lượt, thêm 1 catalyst | cần màn đổi khi đủ 6 |
| Damp Air | Hazard | 2–100 | 1 | −1 chỉ số phản ứng | giữ |
| Falling Grit | Hazard | 2–100 | 1 | khoá 1 ô | giữ |
| A Cold Draft | Hazard | 3–100 | 1 | −1 lá | giữ |
| A Warm Stone | Boon | 1–100 | 1 | 1 ô nóng | giữ |
| A Keeper's Room | Lore | 1–100 | 3 | không | trọng số cao nhất, nên giảm |

Phương án điều chỉnh (owner chọn):
1. **Chuyển 4 event chết** (đề xuất): Altar và Satchel thành 5–100; Names in the Wall thành 5, Warm Roots thành 10; Pinned Note giữ ở 5.
2. **Giảm Lore:** event hiếm đi 5 lần, nên mỗi lần ra nên có tác dụng. Đề xuất Keeper's Room trọng số 3 → 1, Lore chỉ ở các depth chẵn chục.
3. **Tăng phần thưởng:** phát hiện từ Seam/Crate nên theo depth (ví dụ depth 20+ cho tier 7–11).

Depth 5 hiện cũng có chọn aspect: người chơi sẽ chọn aspect rồi gặp event liền nhau.

## 4. Hai kiểu người chơi (mục tiêu của owner, 2026-12-04)

| | Chơi tự do | Chơi có tính toán |
|---|---|---|
| Hành vi | ít kế hoạch; tỷ lệ ra material mới thấp trong 3 depth đầu | dùng công thức đã biết, có plan, tận dụng cơ chế |
| Thường tới | không quá depth 5 quá xa | depth 10 đạt 70–80% khi đã thạo |
| Lần đầu chạm depth 10 | hiếm | nhanh ~10 run, chậm 20–30 run |
| Sau depth 10 | | tuỳ số content mở từ thành tựu và số công thức tích luỹ |

Cách đo (đề xuất, bot trên 200 seed hoặc 60 người × 30 run):
- Tự do: % chạm depth 5 và depth 7. Bot "đặt ngẫu nhiên" hiện có yếu hơn người thật, cần thêm một bot nửa ngẫu nhiên.
- Tính toán: % người chạm depth 10 ít nhất 1 lần sau 10 / 20 / 30 run; run đầu tiên (nhanh nhất, trung vị); % mỗi run ở run 21–30.
- Thạo (biết hết công thức): % chạm depth 10 khi không có công thức seed; phân bố depth làm ra Worldseed.

Đề xuất đòn bẩy, theo thứ tự: (1) đường điểm depth 1–10, (2) đường sau depth 10 dốc hơn để content mở khoá quyết định, (3) độ sâu mở Worldseed.

## 5. Mô phỏng đợt 1: Worldseed và depth 10

Harness chạy đúng code luật ngoài Unity; kiểm chéo với báo cáo Unity: trùng (140/200, 131/200). Đường thử: depth 1 = 300, mỗi depth ×g đến depth 10, sau đó ×1,10. Aspect và event theo luật **hiện tại** (chưa phải nhịp 5).

| | hiện tại | g 1,15 | g 1,30 | g 1,50 |
|---|---|---|---|---|
| Mục tiêu depth 10 | 50.253 | 1.055 | 3.181 | 11.533 |
| Thạo, profile mới: làm ra seed trước depth 10 | 66% | 54% | 46% | 50% |
| — đúng depth 10 | 0% | 10% | 10% | 17% |
| — sau depth 10 | 0% | 35% | 42% | 31% |
| Thạo, profile đủ: seed trước / đúng / sau 10 | 85 / 0 / 0% | 61 / 15 / 24% | 67 / 9 / 23% | 69 / 11 / 20% |
| Có tính toán: tỷ lệ run làm ra seed (30 run đầu) | 0% | 50% | 41% | 6% |
| Có tính toán: chạm depth 10 sau 10 run | 0% | 100% | 100% | 98% |
| — run đầu tiên chạm (nhanh nhất / trung vị) | không có | 1 / 2 | 1 / 2 | 2 / 4 |
| — % mỗi run, run 1–10 / 21–30 | 0 / 0% | 90 / 80% | 87 / 76% | 41 / 77% |
| Ngẫu nhiên: chạm depth 5 | 0% | 2% | 3% | 0% |

Đọc kết quả:
- **Worldseed ở depth 10:** với đường cho phép tới depth 10, người chơi thạo làm ra seed **đúng depth 10 khoảng 10–17%**, và **từ depth 10 trở xuống khoảng 55–80%** (g 1,5: profile mới 67%, đủ 80%). Phần lớn thắng trước khi thấy depth 10.
- g 1,5 đạt 77% mỗi run ở run 21–30 (đúng khoảng 70–80% owner muốn), nhưng chạm depth 10 quá sớm (trung vị run 4, owner muốn khoảng run 10 đến 20–30). Cần dốc hơn (g 1,7–2,0): **đợt 2 chưa chạy xong**.

## 6. Mockup B22 (bench 5×5): đã huỷ (owner, 2026-12-04)

`node production/mockups/b22/mockup.mjs`
- `a-same-slab.png`: giữ camera và mặt bàn, chia 25 ô. Rẻ nhất; icon phải thu còn 18 px, mất nét pixel.
- `b-wide-slab.png`: mặt bàn rộng hơn, icon đúng 24 px; giá và tay bài thấp xuống 18 px, thẻ bị cắt phần đáy nên phải thu thẻ hoặc gộp giá.
- `c-top-down.png`: nhìn thẳng khi đang chọn nguyên liệu, ô 40 px, dễ đọc nhất.

Đề xuất: **B khi Ignite + C khi chọn nguyên liệu** (đúng quyết định camera 2026-11-27).

## 7. Siết rarity của công thức (nháp)

Vì sao Worldseed ra sớm: công thức hiện cho đi tắt rất nhiều (tab `Recipe_Rarity_Gaps`):
- 7 công thức **Mythic** và 3 công thức **Legendary** có nguyên liệu khởi đầu;
- Legendary Phoenix Feather chỉ cần Gold Ingot (Rare) + Dragon Blood (Common);
- Burning Worldseed cần ít nhất **19 phản ứng** tính từ nguyên liệu khởi đầu, đủ cho 3–4 depth.

Luật đề xuất ("sàn rarity"): kiểm trong `ContentDb` và giữ bằng test, nên content mới không phá được.

| Kết quả | Mọi input phải từ | Thêm |
|---|---|---|
| Common–Epic | như cũ | |
| Legendary | Rare trở lên | không có nguyên liệu khởi đầu |
| Mythic | Epic trở lên | ít nhất 1 input Legendary |
| Worldseed | Mythic | **3 input** (hiện 2) |

Mức nhẹ hơn (chỉ dòng Mythic và Worldseed) sửa khoảng 10 công thức; mức đủ cả bảng sửa khoảng 20. Ai làm: content-designer, kèm balance report và snapshot mới.
Đo sau khi sửa: % người thạo làm ra seed trước depth 10 (hiện 50–85%), phân bố depth làm ra seed, và tỷ lệ thắng 60–70% (có thể phải đổi test).

## 8. Catalyst có thời hạn (nháp)

Luật: catalyst có thêm trường `depths` (0 = cả run, n = còn n depth kể cả depth nhận). Nó chiếm 1 ô trong 6 ô; khi hết hạn, ô trống lại lúc bắt đầu depth sau.
HUD hiện số depth còn lại trên ô; màn đổi cũng hiện. Mạnh hơn bản cả run vì ngắn.
Có thể ra trong lượt mời sau mỗi depth (tối đa 1 trong 3 lá) và làm quà của event. Mỗi lá dùng lại một tác dụng sẵn có, nên chỉ cần thêm phần đếm hạn.

| Đề xuất | Rarity | Hạn | Tác dụng (dùng lại) |
|---|---|---|---|
| Spark Vial | Common | 1 | mọi phản ứng ×3 (`AllScale` 3) |
| Borrowed Hourglass | Uncommon | 1 | +2 lượt (`ExtraTrial` 2) |
| Spilled Satchel | Uncommon | 2 | +2 lá mỗi lượt (`ExtraHand` 2) |
| Keeper's Loan | Uncommon | 1 | +150 mỗi phản ứng (`FlatPerReaction` 150) |
| Lens of First Light | Rare | 2 | phát hiện mới ×5 (`DiscoveryTriple` mở rộng có `amount`) |
| Rolling Ember | Rare | 1 | chuỗi tính cao hơn 2 bậc (`ChainPlus` có `amount`) |
| Crooked Shard | Rare | 2 | ô chéo phản ứng (`Diagonals`) |
| Bright Coal | Legendary | 1 | mọi phản ứng ×5 (`AllScale` 5) |

Cần owner: catalyst có hạn có chiếm ô không (đề xuất: có), có được nâng cấp ở Sealed Shrine không (đề xuất: không). Icon mới: pixel-artist (`tools/art/icons.mjs`). Chữ: lore-writer + localizer-vi.

## 9. Aspect có thời hạn qua event (nháp)

Hiện tại: aspect chỉ mời ở depth 1, 3, 5 và giữ cả run. Số aspect không bị giới hạn, chỉ bị giới hạn bởi số ô trống.
Luật đề xuất: op mới của event `TempAspect` (`arg` = id aspect, `amount` = số depth, kể cả depth hiện tại). Aspect tạm đặt lên ô trống như aspect thường; HUD hiện số depth còn lại.
Hiện đã có hai hiệu ứng chỉ trong 1 depth (`HeatTile`, `BlockTile`). Op mới dùng chung cách đó cho mọi aspect.
Vì event chỉ ra mỗi 5 depth, hạn nên là **1–2 depth**.

| Event đề xuất | Loại | Lựa chọn | Aspect tạm | Hạn |
|---|---|---|---|---|
| A Kindled Brazier | Boon | Lean in | Kiln Tile | 2 |
| An Echoing Vault | Choice | trả 1 đổi bài | Echo Tile | 2 |
| A Mirror Pool | Gamble | Look in: 60% / 40% | Doubled Tile / Volatile Tile | 1 |
| Roots Across the Floor | Boon | Go on | Bridge | 2 |
| A Cleared Floor | Choice | bỏ 1 phát hiện | Open Bench | 2 |
| A Keeper's Mark | Choice | trả 1 lượt | Attuned Tile | 2 |
| Cold Snap | Hazard | Go on | Cold Tile | 1 |
| Heavy Air | Hazard | Go on | Heavy Tile | 1 |

Cần owner: hạn tính kể cả depth gặp event (đề xuất: có); aspect tạm có được trùng với aspect đã có không (đề xuất: không).

## 10. Mô phỏng đợt 2: chọn đường điểm (sàn rarity, 2026-12-04)

Chạy trên content sau sàn rarity và 8 catalyst có hạn (snapshot hiện tại), luật nhịp 5. Harness: `production/qa/evidence/r3-curve/harness` (cho đúng từng số như báo cáo Unity: 0/200 và 8/200). Số thô: `production/qa/evidence/r3-curve/runs/`.

Ba loại bot:
- **Thạo:** biết hết công thức, 200 seed. "Chạm 10" là còn sống ở depth 10; run làm ra seed trước 10 thì không tính.
- **Học dần:** 60 người × 30 run, bắt đầu không biết công thức nào, học qua gợi ý. Đây là người chơi có tính toán.
- **Ba run đầu của bot học dần:** dùng thay người chơi tự do. Bot đặt ngẫu nhiên không qua nổi depth 1 (trung bình 1,1) nên không dùng được.

| Đường (depth 1 = 300) | Mục tiêu depth 10 | Thạo chạm 10 (mới / đủ) | Thạo ra seed trước 10 | Học dần: lần đầu chạm 10, run (¼ / trung vị / ¾) | Đã chạm 10 sau 10 / 20 / 30 run | Run 1–3: depth TB, ≥ 6 |
|---|---|---|---|---|---|---|
| hiện tại (300/1.500/7.500/37.500, ×1,05) | 50.253 | 0 / 0% | 0 / 4% (báo cáo Unity) | không ai tới | 0% | 3,3 (bot thạo) |
| ×1,5 | 11.533 | 90 / 90% | 8 / 10% | ? / 5 / ? | 98 / 100 / 100% | |
| ×1,6 | 20.615 | 72 / 77% | 24 / 23% | 6 / 9 / 14 | 55 / 92 / 100% | 3,8, 29% |
| ×1,65 | 27.194 | 54 / 62% | 40 / 37% | | | |
| ×1,4 tới 6, ×1,9 tới 10 | 21.026 | 92 / 92% | 7 / 9% | ? / 6 / ? | 92 / 100 / 100% | |
| ×1,8 tới 5, ×1,45 tới 10 | 20.186 | 54 / 67% | 37 / 32% | 10 / 16 / 19 | 30 / 75 / 97% | 3,1, 11% |
| ×1,7 tới 6, ×1,45 tới 10 | 18.829 | 62 / 66% | 30 / 34% | 7 / 11 / 16 | 48 / 92 / 100% | 3,3, 16% |
| ×1,75 tới 4, ×1,55 tới 10 | 22.295 | 58 / 65% | 33 / 35% | 8 / 13 / 16 | 43 / 87 / 100% | 3,4, 17% |
| ×1,7 tới 4, ×1,5 tới 10 | 16.788 | 73 / 75% | 24 / 26% | 7 / 9 / 13 | 65 / 98 / 100% | 3,4, 16% |
| **×1,65 tới 5, ×1,55 tới 10** | **19.893** | **72 / 76%** | **26 / 24%** | **7 / 11 / 15** | **48 / 95 / 100%** | **3,7, 24%** |

Sau depth 10 mọi đường đều ×1,10 mỗi depth. Với đường đề xuất, thạo + profile đủ chạm depth 15 7%, depth 20 2%; thạo + profile mới chạm depth 15 0%. Sâu hơn 10 vì thế phụ thuộc content mở khoá, đúng ý owner. Bot học dần không làm ra seed trong 30 run đầu.

Đọc kết quả:
- **Cái được và cái mất.** Đầu đường dốc thì bot học dần chạm depth 10 muộn hơn (tốt), nhưng bot thạo chết sớm hơn và làm ra seed trước depth 10 nhiều hơn (xấu). Seed ra sớm hơn vì mỗi depth tốn nhiều lượt hơn, nên mỗi depth tạo nhiều material hơn. Đầu đường thoải thì ngược lại.
- **Đường đề xuất: 300, ×1,65 tới depth 5, rồi ×1,55 tới depth 10, rồi ×1,10.** Mục tiêu từng depth: 300 / 495 / 816 / 1.347 / 2.223 / 3.446 / 5.342 / 8.280 / 12.834 / 19.893. Đây là đường duy nhất trong các đường đã thử đạt được cả hai điều:
  - bot thạo chạm depth 10 trong dải 70–80%;
  - trung vị lần đầu bot học dần chạm 10 rơi vào run 10 trở lên, và mọi người chạm trước run 30.
- **Lệch so với mục tiêu:**
  - một phần tư bot học dần chạm 10 trước run 7, nhanh nhất ở run 3, trong khi owner muốn nhanh nhất khoảng run 10;
  - người chơi tự do (ba run đầu) đi trung bình 3,7 depth, nhưng 24% tới depth 6.
- **Worldseed trước depth 10.** Đợt 1, trước sàn rarity: thạo ×1,5 làm ra seed trước 10 ở 50% (profile mới) và 69% (profile đủ). Nay cùng ×1,5 chỉ còn 8–10%, và ở đường đề xuất là 24–26%. Nếu cần thấp hơn nữa, có thể chỉ mở công thức seed từ depth 10 (việc 5): khi đó những run đó không kết thúc sớm, nên tỷ lệ chạm 10 tăng. Việc này owner chọn.

Việc tiếp theo khi áp đường:
- content-designer đổi `GameRules.depthTargets` thành 10 số trên và `targetGrowth` thành 1,10, viết lại snapshot, rồi chạy đủ 5 báo cáo.
- Test cân bằng viết lại theo hai kiểu người chơi (quyết định 2026-12-04):
  - bot thạo chạm depth 10 trong khoảng 65–85%;
  - trung vị lần đầu bot học dần chạm 10 từ run 8 tới run 20;
  - 100% bot học dần chạm 10 trong 30 run;
  - ba run đầu đi trung bình dưới depth 5.

## 11. Thang Potency cho khung 100 depth (2026-12-04, sau khi huỷ B22)

Owner huỷ bench 5×5 và yêu cầu tính lại thang điểm cho mục tiêu depth 100. Lưu ý: bench 5×5 chưa từng có trong code (D19 để BLOCKED), nên Worldseed ra quanh depth 10 trong mô phỏng là trên bench 3×3.

Mô phỏng: depth 1–10 theo đường ở § 10, sau depth 10 mỗi depth ×L. Bot thạo, 200 seed, có aspect và event. Số thô: `production/qa/evidence/r3-curve/runs/late*.txt`.

| L (sau depth 10) | Mục tiêu d30 / d50 / d99 | Có công thức seed: depth ra seed (¼ / trung vị / ¾), profile đủ | Không công thức seed, profile mới: chạm 15 | Không công thức seed, profile đủ: chạm 30 / 50 / 75 / 100 |
|---|---|---|---|---|
| 1,10 | 133.834 / 900.373 / 96 triệu | 10 / 10 / 12 | 1% | 0 / 0 / 0 / 0% |
| 1,06 | 63.801 / 204.620 / 3,6 triệu | 10 / 10 / 12 | 1% | 5 / 0 / 0 / 0% |
| 1,04 | 43.589 / 95.510 / 652.653 | 10 / 10 / 12 | 0% | 14 / 4 / 1 / 0% |
| 1,03 | 35.930 / 64.893 / 276.203 | 10 / 10 / 12 | 1% | 16 / 13 / 5 / 1% |
| 1,02 | 29.560 / 43.926 / 115.912 | 10 / 10 / 12 | 1% | 18 / 18 / 18 / 17% |
| 1,01 | 24.274 / 29.619 / 48.230 | 10 / 10 / 12 | 1% | 17 / 17 / 17 / 17% |

Đọc kết quả:
- **Thang điểm không dời được Worldseed.** Với mọi L, profile đủ làm ra seed ở depth 10–12, và profile mới ra seed 81–82% (64% ngay trong 10 depth đầu). Lý do: seed xuất hiện khi đã tích đủ 3 Mythic, tức theo số lượt Ignite. Mục tiêu điểm chỉ quyết định run có sống tới lúc đó không. Muốn seed ở gần depth 100 thì cần một luật, không phải đường điểm.
- **Profile mới dừng ở depth 10–15 dù L thấp tới 1,01.** Sức ghi điểm của nó chững ở khoảng 20.000 mỗi depth, nên sâu hơn phải nhờ catalyst và starter mở từ goal, đúng như mục tiêu của owner.
- **Descent làm vỡ phần cuối.** Run đi tới depth 30 trở lên luôn giữ Descent (+25% mỗi depth, tăng tuyến tính, ở depth 100 là ×25,75), cùng Philosopher's Fire và hai túi. Khi L ≤ 1,02, những run này không bao giờ thua, nên 17% chạm 100. Khi L ≥ 1,03, mục tiêu tăng nhanh hơn Descent và run có điểm dừng.

Cần owner chọn: Worldseed mở từ depth nào; L sau depth 10; có giới hạn Descent không.

## 12. Xác suất cho phản ứng Worldseed (bản thử, 2026-12-04)

Owner không muốn khoá Worldseed theo depth. Thay vào đó là xác suất: phản ứng ra Worldseed có thể hỏng. Bản thử chỉ nằm trong harness (`production/qa/evidence/r3-chance/harness`, `patch.py` sửa một bản sao của Gameplay; code thật chưa đổi). Số thô ở `production/qa/evidence/r3-chance/runs/`.

Luật thử:
- **Tỷ lệ thành công** p(d) = A + (1 − A) · ((d − 1) / 99)^B. Điểm chọn: A = 2%, B = 3. Khi đó depth 10: 2%, depth 25: 3%, depth 50: 14%, depth 75: 43%, depth 90: 73%, depth 100: 100%.
- **Khi hỏng:** viên seed vỡ, 3 nguyên liệu Mythic đã tiêu hết, run đi tiếp. Muốn thử lại phải làm lại đủ 3 Mythic.
- **Descent** tối đa ×6.

Kết quả. Bot thạo, 200 seed, có aspect và event. "Học dần" là 60 người × 30 run.

| Depth 1–10 | Sau 10 | Seed: profile mới | Seed: profile đủ (trung vị depth; ở depth 61–100) | Thạo chạm 10 (profile mới) | Học dần: lần đầu chạm 10 (¼ / trung vị / ¾), chưa chạm sau 30 run |
|---|---|---|---|---|---|
| không có xác suất (§ 10) | ×1,03 | 82% (64% trước depth 10) | 100% (depth 10; 0%) | 72% | 7 / 11 / 15, 0/60 |
| ×1,65 tới 5, ×1,55 | ×1,02 | 2% | 62% (59; 29%) | 97% | 7 / 11 / 15, 0/60 |
| ×1,65 tới 5, ×1,55 | ×1,03 | 2% | 49% (49; 10%) | 97% | |
| ×1,7 tới 5, ×1,6 | ×1,02 | 3% | 45% (55; 16%) | 88% | 9 / 13 / 18, 2/60 |
| **×1,75 tới 5, ×1,6** | **×1,015** | **2%** | **45% (54; 16%)** | **85%** | **10 / 17 / 22, 3/60** |
| ×1,75 tới 5, ×1,6 | ×1,02 | 2% | 34% (47; 5%) | 85% | 10 / 17 / 22, 3/60 |
| ×1,75 tới 5, ×1,6 | ×1,03 | 2% | 20% (29; 1%) | 85% | |
| ×1,8 tới 5, ×1,6 | ×1,02 | 2% | 27% (49; 3%) | 78% | 12 / 16 / 21, 14/60 |

Đọc kết quả:
- **Xác suất dời được Worldseed vào sâu.** Không có nó, seed ra quanh depth 10. Có nó, profile mới gần như không bao giờ ra seed, còn profile đủ ra ở khoảng depth 50–60. Depth 100 thành mục tiêu thật, và đi sâu phụ thuộc content đã mở, đúng ý owner.
- **Seed sớm không còn kết thúc run**, nên bot thạo chạm depth 10 nhiều hơn (72% lên 97%). Muốn về lại dải 70–80% và đẩy lần đầu chạm depth 10 sang khoảng run 20–30, phần depth 1–10 phải dốc hơn.
- **Đề xuất:**
  - depth 1–10: 300, ×1,75 tới depth 5, rồi ×1,6, nên depth 10 là 29.503;
  - sau depth 10: ×1,015, d50 = 53.519, d99 = 111.007;
  - xác suất seed: A = 2%, B = 3;
  - Descent tối đa ×6.

  Với bộ này:
  - bot học dần lần đầu chạm depth 10 ở trung vị run 17, và 95% đã chạm sau 30 run;
  - profile đủ ra seed 45% (trung vị depth 54);
  - profile mới ra seed 2%.

  Thạo + profile mới chạm 10 là 85%, hơi trên dải 70–80%. ×1,8 về được 78%, nhưng 23% người học dần chưa chạm depth 10 sau 30 run.
- **×1,03 owner đã chọn ở § 11 là trước khi có xác suất.** Với xác suất, ×1,03 làm seed hiếm và vẫn sớm (20%, trung vị depth 29), nên đề xuất ×1,015.

Phần "nội dung hiệu ứng xác suất" để làm sau khi chốt luật (đề xuất):
- catalyst cộng tỷ lệ seed, ví dụ +10%;
- một aspect tạm "Steady Tile": phản ứng trên ô này không thể hỏng, hạn 1 depth;
- một event gamble đổi 1 Mythic lấy +X% tỷ lệ.

Xác suất được gieo từ seed của run, nên luật H7 (cùng seed và nước đi thì chơi lại y hệt) vẫn giữ. UI cần hiện tỷ lệ khi seed sắp phản ứng.
