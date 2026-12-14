# Athanor: Bộ test case (DRAFT)

Sinh ngày 2026-12-14 theo `athanor_test_template.md`. Mọi case ở trạng thái `DRAFT`, `NEEDS_HUMAN` hoặc `BLOCKED_DESIGN`. **Chưa có case nào được chạy.**

Cách đọc nguồn: expected lấy từ `docs/ATHANOR.md` (mục ghi trong từng case), không lấy từ code (R3). Vì PO chưa duyệt, mọi case có nguồn là doc đều `ASSUMED`; chỉ TUT_HP_02 (lấy nguyên văn từ template) là `CONFIRMED`; TUT_WR_07 cũng từ template nhưng là `OPEN`. Case mà doc không nói hoặc tự mâu thuẫn là `OPEN` / `BLOCKED_DESIGN` và không có expected.

Thứ tự file theo yêu cầu của PO: **Phần A là các tương tác UI do người chơi kích hoạt** (click, hover, Esc, wheel, double-click, spam), theo từng màn hình. Phần B là luật và hệ thống.

---

## 0. Báo cáo (bước 6 của quy trình)

- Tổng số case: **152** (Phần A: 97, Phần B: 55)
- Theo Mode: AUTO 120, MANUAL 13, BLOCKED_DESIGN 19
- Theo ưu tiên: P0 36, P1 76, P2 40
- Theo trạng thái nguồn: CONFIRMED 1, ASSUMED 132, OPEN 19
- Case `AUTO` cần hook PlayMode để click, đặt thẻ, đọc state. Tôi **chưa kiểm tra** hook nào đã có (việc đó nằm ở bước viết test, sau khi PO duyệt).
- Bối cảnh kết quả test hiện có (14-12-2026): EditMode 1058/1084 pass, PlayMode 21/26 pass; xem báo cáo trong cuộc trò chuyện. Các case trong file này chưa liên quan đến việc sửa chúng.

### Trả lời câu hỏi cho PO

Nhãn: **SỰ THẬT** là điều tôi kiểm chứng trong repo (content, code, doc), cho biết game đang làm gì chứ không nói game nên làm gì. **ĐỀ XUẤT** là quyết định thuộc PO, tôi chỉ gợi ý. **CẦN PO** là việc chỉ PO trả lời được. Theo R3 và R9, tôi **không đổi trạng thái nguồn** của case nào: các case OPEN vẫn OPEN và vẫn BLOCKED_DESIGN, mỗi case có thêm dòng 'Đề xuất' để PO chỉ cần trả lời 'đồng ý Q-xx' thì tôi mới chuyển sang CONFIRMED và viết expected.

- **Q-01. Event có ở mọi depth (§1) hay chỉ ở bội số của 5 (§4)?** [SỰ THẬT + ĐỀ XUẤT]
  - Trả lời: GameRules.asset có eventEvery = 5 và RunStart.EventDue trả true khi depth % 5 == 0. §4 (2026-12-04) đúng với build, câu 'one per depth or none' của §1 đã cũ. Đề xuất: lấy §4 làm luật, sửa §1.
  - Ảnh hưởng: RUN_ED_06
- **Q-02. Begin trên profile mới có chiếu intro trước Tutorial không?** [SỰ THẬT]
  - Trả lời: Có, một lần. GameManager.Main: nếu IntroSeen = false thì chiếu intro 7 cảnh, đặt IntroSeen = true, rồi mới tới Tutorial. TTL_HP_01 đã đổi sang IntroSeen = true; thêm TTL_HP_10 cho lần đầu.
  - Ảnh hưởng: TTL_HP_01, TTL_HP_10
- **Q-03. Ignite khi bench trống?** [ĐỀ XUẤT (PO quyết)]
  - Trả lời: Doc không nói; code không được dùng làm nguồn. Đề xuất: từ chối, không tốn trial, nút Ignite hiện trạng thái disabled. Lý do: với trials = 1, một click nhầm sẽ tự kết thúc run mà người chơi chưa làm gì.
  - Ảnh hưởng: BEN_WR_02, BEN_SL_01
- **Q-04. Đặt thẻ bằng cách nào?** [SỰ THẬT]
  - Trả lời: BenchView mô tả cả hai: kéo thẻ thả lên tile, hoặc click thẻ rồi click tile; click vật liệu đã đặt thì lấy lại. Các bước của BEN_HP_01 viết theo 'đặt' trung tính nên đúng cho cả hai; nên có một case mỗi cách khi viết test. Thêm BEN_HP_05.
  - Ảnh hưởng: BEN_HP_01, BEN_HP_05
- **Q-05. Swap catalyst khi đủ 6 slot đã làm xong chưa?** [SỰ THẬT (một phần)]
  - Trả lời: Tầng luật có: RunState.PickCatalyst nhận tham số slot thay thế, ném lỗi nếu đủ slot mà không nêu catalyst bị thay, cho phép null (skip) và có RunPhase.GiftOffer. Tầng UI chưa thấy: CatalystChoiceView không có tham chiếu swap/replace. Chưa chạy game để xác nhận. Đề xuất: tách CHO_ED_01 thành case luật (AUTO, chạy được ngay) và case UI (MANUAL, chờ có màn swap).
  - Ảnh hưởng: CHO_ED_01, CHO_WR_02, CHO_ED_02
- **Q-06. Dữ liệu recipe cụ thể làm test?** [SỰ THẬT (từ tools/content/snapshot.json)]
  - Trả lời: Pair tier 1, heat 0, tổng RI 7: Glowmoss + Bone Ash -> Dusk Cap. Pair thiếu heat: Frost Salt (RI 2) + Moonpetal (RI 4) -> Humstone cần 10, tổng 6. Combo 5 mục: Glowmoss + Sunbloom + Deep Tear + Moondust + Bone Ash -> Primal Bloom (tier 2), hub ở tile 4. Combo 4 mục từ starter: Ember Coal + Iron Ore + Bone Ash + Moondust -> Forge Slag. Không có chuỗi 2 round chỉ từ starter, nên RUL_HP_01 vẫn cần PO hoặc bot chỉ định một chuỗi dùng material khám phá. Lưu ý: Deep Tear + Moondust (tổng RI 11) vượt heatFloor 10 nên không dùng làm cặp 'sạch' (xem Q-22). Đã sửa BEN_HP_02, SCO_HP_01, SCO_HP_02, RUL_ED_04; bản cũ của BEN_HP_02 của tôi sai.
  - Ảnh hưởng: BEN_HP_02, SCO_*, RUL_ED_04, RUL_HP_01
- **Q-07. Đặt thẻ trong lúc bench resolve?** [SỰ THẬT + ĐỀ XUẤT]
  - Trả lời: GameManager: khi State = Resolving, một click chỉ đặt ignite.Hurry = true (tua nhanh animation); code không cho thấy click đó đặt thẻ. Chưa chạy game để xác nhận. Đề xuất: khóa việc đặt thẻ khi đang resolve, click chỉ tua nhanh.
  - Ảnh hưởng: BEN_LC_01
- **Q-08. Quit 'uncounted' nghĩa là gì với runsStarted?** [SỰ THẬT + CẦN PO]
  - Trả lời: Profile.RunStarted() chạy ngay khi run bắt đầu (GameManager, ngay sau Runs.Begin), nên một run bị Quit đã được tính vào runsStarted. §4 ghi 'Quit to title discards the run uncounted'. Hai điều này khớp nếu 'uncounted' nghĩa là không tính thắng/thua/depthReached. PO cần xác nhận cách hiểu đó. PAU_HP_04 đang assert 'Journal giữ nguyên', không đụng runsStarted.
  - Ảnh hưởng: PAU_HP_04, GLR_HP_02
- **Q-09. Weekly run và seed code?** [SỰ THẬT (từ chú thích code, doc không có)]
  - Trả lời: WeeklyRun: mỗi thứ Hai 00:00 UTC có một run mới, giống nhau cho mọi người chơi, offline (tuần tính từ đồng hồ máy, tuần 0 = 2024-01-01), mở khóa như profile mới, hỏi một lần mỗi tuần. SeedCode: mã Crockford base 32, nhóm 4 ký tự (vd 7KQ2-M9XA-0C4T), ký tự cuối là CRC-5, sai một ký tự bất kỳ là bị từ chối. Chú thích viện dẫn DECISIONS D08 mà tôi không có. Đề xuất: PO ghi luật vào docs/ATHANOR.md, rồi tôi viết case WKL từ đó.
  - Ảnh hưởng: WKL_HP_01, WKL_HP_02
- **Q-10. Esc khi Pause đang mở?** [SỰ THẬT + ĐỀ XUẤT]
  - Trả lời: PauseMenu: Esc 'opens the menu, or goes one step back'; các lối đóng gồm Resume, Esc, click ra ngoài, Leave. Esc đang mở Journal thuộc về Journal. Spam Esc 5 lần cho Pause = mở (số lẻ). Phát hiện kèm theo: click ra ngoài cũng đóng menu, nên PAU_WR_01 đã sửa. Đề xuất chấp nhận hành vi này.
  - Ảnh hưởng: PAU_SP_01, PAU_WR_01
- **Q-11. §1 và §4 mâu thuẫn về hàng âm lượng?** [SỰ THẬT]
  - Trả lời: Cả hai đều cũ. SettingsView hiện có 3 hàng âm lượng (Music, Sfx, Ambience) và 7 công tắc (Shake, Sway, Effects, LessFlash, FullScreen, Vibration, DevMode); §4 nói 2 hàng. Đề xuất: PO cập nhật doc. SET_ED_01 chạy được với hàng Sound effects, không đổi.
  - Ảnh hưởng: SET_ED_01, SET_HP_*
- **Q-12. RunOver có những nút nào?** [SỰ THẬT]
  - Trả lời: RunOverView có 2 nút (again: chơi run mới ngay, toTitle: về Title), một dòng goals bấm được (mở Goals phủ lên RunOver), và một dòng mã run. Đề xuất chấp nhận làm luật, rồi viết 3 case: Again, Title, Goals.
  - Ảnh hưởng: RES_HP_03, RES_SL_01
- **Q-13. Journal: entry chưa discover, trang 2, số sao, nút trong run?** [CHƯA TRẢ LỜI ĐƯỢC]
  - Trả lời: Tôi chưa đọc JournalView/JournalCell đủ để kết luận. Chỉ biết Esc đóng Journal. Đề xuất cho PO: click ô chưa discover không làm gì; các mục còn lại cần PO nêu.
  - Ảnh hưởng: JNL_WR_01, JNL_ED_01, JNL_LC_01, JNL_UI_01
- **Q-14. Click trong intro?** [SỰ THẬT + ĐỀ XUẤT]
  - Trả lời: SimpleCutscene: 'A click finishes the line being written, then moves on'; một click hoàn tất một slide, một dòng hoặc một lúc dừng; click chỉ rút ngắn thời gian chờ. Đề xuất chấp nhận: spam click đi qua từng bước, tới cảnh cuối có 'click to begin'.
  - Ảnh hưởng: CUT_SP_01
- **Q-15. Heated cap và Volatile?** [SỰ THẬT (một phần) + CẦN PO]
  - Trả lời: GameRules.maxRi = 13, và aspect Heated (heated_tile) có amount 3, nên RI 9 + 3 = 12, và trần là 13 chứ không phải 10 (doc §1 ghi RI 1 đến 10). 'Burns a starter' của Volatile: tôi không tìm thấy mô tả, chưa kết luận. Đề xuất: PO xác nhận trần 13 và định nghĩa 'burn'.
  - Ảnh hưởng: ASP_HP_02, ASP_HP_03
- **Q-16. Dung sai BlockTile?** [ĐỀ XUẤT]
  - Trả lời: Đề xuất: 10.000 lần rút, tile 4 = 0 lần, tỉ lệ (số lần của một tile góc) / (số lần của một tile cạnh) trong [1,6 ; 2,4].
  - Ảnh hưởng: EVR_ED_02
- **Q-17. g_journalfull cần bao nhiêu entry?** [SỰ THẬT]
  - Trả lời: Content có 88 recipe, trong đó 3 recipe WorldSeed, nên Journal tính 85. Goal g_journalfull dùng stat dẫn xuất journalComplete với target 1, không phải một con số entry. Số 84 của §4 có trước content 2026-12-05. Đề xuất: sửa case thành 'journalComplete = 1 khi đủ 85 entry không tính seed'.
  - Ảnh hưởng: GLR_ED_01
- **Q-18. Goal đã trả có trả lại không?** [SỰ THẬT + ĐỀ XUẤT]
  - Trả lời: Không. Profile bỏ qua goal đã nằm trong tập completed (continue khi completed.Contains). Đề xuất chấp nhận.
  - Ảnh hưởng: GLR_ED_02
- **Q-19. Reset progress có trong Settings không?** [SỰ THẬT (một phần)]
  - Trả lời: Có: SettingsView có sự kiện EraseConfirmed, TitleView chuyển thành ResetConfirmed. Phạm vi xóa (goals có, Journal giữ) hiện chỉ có trong mô tả của tools/web/webtest.mjs. Đề xuất: PO ghi vào doc.
  - Ảnh hưởng: SAV_HP_02
- **Q-20. Touch trong lần này?** [ĐỀ XUẤT]
  - Trả lời: Đề xuất: lần này chỉ chuột (CLAUDE.md ghi 'touch partial'). Touch là một đợt MANUAL riêng trên thiết bị thật, sau đợt này.
  - Ảnh hưởng: toàn bộ
- **Q-21. Ai duyệt CONFIRMED, nguồn luật chính?** [CẦN PO]
  - Trả lời: Câu này chỉ bạn trả lời được. Ghi nhận: đường dẫn SecondBrain trong CLAUDE.md không tồn tại trên máy này, nên docs/ATHANOR.md là nguồn duy nhất tôi đọc được. Đề xuất: PO là người duy nhất duyệt, nguồn chính = docs/ATHANOR.md §1 và §4.
  - Ảnh hưởng: toàn bộ
- **Q-22. MỚI: luật Overheat, Surge, Explode** [CẦN PO]
  - Trả lời: Phát hiện khi trả lời Q-06: GameRules có khối risk (heatFloor 10, heatOver 8, surgeMult 3, ...). Ignite.cs có Surge (nhân 3) và Exploded ('nothing was made and the whole Ignite scores 0'). docs/ATHANOR.md không nhắc overheat ở chỗ nào, nên mọi expected về điểm và kết quả có thể sai khi heat cao. Đây là rủi ro mất điểm lớn nhất của bộ case này. Đề xuất: PO mô tả luật, tôi viết case P0.
  - Ảnh hưởng: RUL_ED_05, SCO_ED_02, mọi case tính điểm

---

## 1. Coverage theo mục 3 của template

Ô ghi mã case là có; `N/A` kèm lý do; `THIẾU` là chiều chưa có case (bước 5 yêu cầu ghi lại).

| Feature | Happy path | Biên | Sai / không hợp lệ | Lặp / spam | Gián đoạn | Lưu / tải | Softlock | Hiển thị |
|---|---|---|---|---|---|---|---|---|
| UI: Màn Title và nút điều hướng | TTL_HP_01, TTL_HP_02, TTL_HP_03, TTL_HP_04, TTL_HP_05, TTL_HP_06, TTL_HP_07, TTL_HP_08, TTL_HP_09, TTL_HP_10 | **THIẾU** | TTL_WR_01 | TTL_SP_01 | TTL_LC_01 | N/A: Title không ghi dữ liệu; lưu/tải nằm ở nhóm SAV. | TTL_SL_01 | TTL_UI_01 |
| UI: Thẻ chọn Aspect / Catalyst | CHO_HP_01, CHO_HP_02, CHO_HP_03 | CHO_ED_01, CHO_ED_02 | CHO_WR_01, CHO_WR_02 | CHO_SP_01 | CHO_LC_01 | N/A: Không có run lưu giữa chừng (run-based, §1). | CHO_SL_01 | **THIẾU** |
| UI: Bench, đặt thẻ, Ignite, Redraw | BEN_HP_01, BEN_HP_02, BEN_HP_03, BEN_HP_05 | BEN_ED_01 | BEN_WR_01, BEN_WR_02 | BEN_SP_01, BEN_SP_02 | BEN_LC_01, BEN_LC_02 | N/A: Không có run lưu giữa chừng (run-based, §1). | BEN_SL_01 | BEN_UI_01, BEN_UI_02 |
| UI: Pause menu | PAU_HP_01, PAU_HP_02, PAU_HP_03, PAU_HP_04, PAU_HP_05 | **THIẾU** | PAU_WR_01 | PAU_SP_01 | PAU_LC_01 | N/A: Pause không ghi dữ liệu; Quit bỏ run (xem PAU_HP_04). | PAU_SL_01 | **THIẾU** |
| UI: Settings | SET_HP_01, SET_HP_02, SET_HP_03, SET_HP_04 | SET_ED_01 | **THIẾU** | SET_SP_01 | SET_LC_01 | SET_SV_01 | SET_SL_01 | SET_UI_01 |
| UI: Journal | JNL_HP_01, JNL_HP_02 | JNL_ED_01, JNL_ED_02 | JNL_WR_01 | JNL_SP_01 | JNL_LC_01 | **THIẾU** | JNL_SL_01 | JNL_UI_01 |
| UI: Goals và toast | GOL_HP_01, GOL_HP_02 | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | GOL_UI_01 |
| UI: Event panel | EVT_HP_01, EVT_HP_02 | EVT_ED_01 | EVT_WR_01 | EVT_SP_01 | EVT_LC_01 | N/A: Event chỉ sống trong một depth, không lưu. | EVT_SL_01 | **THIẾU** |
| UI: Màn kết thúc run (RunOver) | RES_HP_01, RES_HP_02, RES_HP_03 | **THIẾU** | **THIẾU** | N/A: Chưa có nguồn mô tả nút trên RunOver, xem câu hỏi Q-12. | RES_LC_01 | N/A: Phần lưu kết quả run nằm ở GLR_HP_02. | RES_SL_01 | **THIẾU** |
| UI: Tutorial | TUT_HP_02, TUT_HP_01 | TUT_ED_01, TUT_ED_02 | TUT_WR_07, TUT_WR_01 | TUT_SP_01 | TUT_LC_01 | **THIẾU** | TUT_SL_01 | TUT_UI_01 |
| UI: Intro, Descent, Ending | CUT_HP_01, CUT_HP_02 | CUT_ED_01 | **THIẾU** | CUT_SP_01 | CUT_LC_01 | **THIẾU** | **THIẾU** | **THIẾU** |
| Luật: vòng lặp run và depth | RUN_HP_01, RUN_HP_02, RUN_HP_03 | RUN_ED_01, RUN_ED_02, RUN_ED_03, RUN_ED_04, RUN_ED_05, RUN_ED_06 | RUN_WR_01 | **THIẾU** | **THIẾU** | RUN_SV_01 | **THIẾU** | N/A: Hiển thị HUD nằm ở nhóm BEN. |
| Luật: Ignite, chain, rack | RUL_HP_01, RUL_HP_02, RUL_HP_03, RUL_HP_04 | RUL_ED_05, RUL_ED_01, RUL_ED_02, RUL_ED_03, RUL_ED_04 | **THIẾU** | N/A: Spam Ignite/Redraw nằm ở BEN_SP_*. | **THIẾU** | N/A: Không áp dụng, không lưu giữa chừng. | RUL_SL_01 | **THIẾU** |
| Luật: tính điểm | SCO_HP_01, SCO_HP_02, SCO_HP_03 | SCO_ED_01, SCO_ED_02 | **THIẾU** | N/A: Công thức tính điểm thuần, không có thao tác lặp. | N/A: Công thức tính điểm thuần, không có gián đoạn. | N/A: Công thức tính điểm thuần. | N/A: Công thức tính điểm thuần. | N/A: Số điểm hiển thị nằm ở BEN_UI_*. |
| Luật: Catalyst và Satchel | CAT_HP_01, CAT_HP_02 | CAT_ED_01, CAT_ED_02 | **THIẾU** | **THIẾU** | **THIẾU** | N/A: Catalyst chỉ sống trong run. | **THIẾU** | **THIẾU** |
| Luật: Aspect | ASP_HP_01, ASP_HP_02, ASP_HP_03 | ASP_ED_01, ASP_ED_02 | **THIẾU** | N/A: Chọn aspect lặp nằm ở CHO_SP_01. | **THIẾU** | N/A: Aspect chỉ sống trong run. | **THIẾU** | **THIẾU** |
| Luật: Event (rút và RNG) | EVR_HP_01 | EVR_ED_01, EVR_ED_02 | **THIẾU** | **THIẾU** | **THIẾU** | N/A: Event chỉ sống trong một depth. | **THIẾU** | N/A: Hiển thị event nằm ở nhóm EVT. |
| Luật: Goal và Profile | GLR_HP_01, GLR_HP_02 | GLR_ED_01, GLR_ED_02 | GLR_WR_01 | N/A: Không có thao tác người chơi lặp được, xem GLR_ED_02. | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** |
| Hệ thống: Save và Load | SAV_HP_01, SAV_HP_02 | SAV_ED_01 | SAV_WR_01 | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** |
| Hệ thống: Ngôn ngữ EN/VI | **THIẾU** | LOC_ED_01, LOC_ED_02 | **THIẾU** | **THIẾU** | **THIẾU** | N/A: Ngôn ngữ lưu nằm ở SET_SV_01. | **THIẾU** | **THIẾU** |
| Hệ thống: Âm thanh, rung, hiệu ứng | SND_HP_01, SND_HP_02 | SND_ED_01 | **THIẾU** | **THIẾU** | **THIẾU** | N/A: Giá trị âm lượng lưu nằm ở SET_SV_01. | **THIẾU** | SND_UI_01 |
| Hệ thống: Weekly run và seed code | WKL_HP_01, WKL_HP_02 | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | **THIẾU** | N/A: Chưa có nguồn, xem Q-09. |

Số ô THIẾU: **66**. Ghi nhận thật: tôi chọn đủ các case có nguồn rõ trước, các ô THIẾU sẽ được bổ sung sau khi PO trả lời câu hỏi hoặc chỉ định ưu tiên.

---

# PHẦN A: Tương tác UI do người chơi kích hoạt

## UI: Màn Title và nút điều hướng

### [TTL_HP_01] Begin trên profile mới mở Tutorial

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile mới: TutorialDone = false, Journal rỗng, Settings mặc định, ngôn ngữ EN, IntroSeen = true, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Begin
- **Kết quả mong đợi:** Màn hình = Bench ở depth 1, Tutorial = ACTIVE ở step đầu, số lớp popup lựa chọn aspect = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_01_BeginOnFreshProfileStartsTutorial`
- **Ghi chú:** Doc nói tutorial chạy 'once after the intro on a fresh profile'. Khi IntroSeen = false, Begin chiếu intro 7 cảnh trước (xem Q-02 và TTL_HP_10).

### [TTL_HP_02] Begin khi đã xong Tutorial mở chọn Aspect

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Begin
- **Kết quả mong đợi:** Màn hình = chọn Aspect, số thẻ aspect = 3, 3 id khác nhau, depth = 1, Tutorial = không chạy
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_02_BeginAfterTutorialOffersThreeAspects`
- **Ghi chú:**

### [TTL_HP_03] Begin trên save có Journal: hỏi Skip một lần

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = false, Journal có 1 entry
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Begin
  2. Click Skip
- **Kết quả mong đợi:** Sau bước 1: hiện popup hỏi Skip, số popup = 1. Sau bước 2: run bắt đầu ngay ở depth 1, không có Tutorial
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_03_SkipPromptForSaveWithJournal`
- **Ghi chú:** Nhánh 'Play it' đã nêu trong §4 nhưng chưa có case riêng, xem TTL_HP_04.

### [TTL_HP_04] Begin trên save có Journal: chọn Play it

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = false, Journal có 1 entry
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Begin
  2. Click Play it
- **Kết quả mong đợi:** Tutorial = ACTIVE ở step đầu, depth = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_04_PlayItRunsTutorial`
- **Ghi chú:**

### [TTL_HP_05] Nút Journal mở Journal và đóng về Title

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Other player-facing parts)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Journal
  2. Đóng Journal bằng nút đóng của nó
- **Kết quả mong đợi:** Sau bước 1: Journal mở, trang = 1 (Materials). Sau bước 2: màn hình = Title, 6 nút Title vẫn ở vị trí cũ
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_05_JournalButtonOpensAndClosesToTitle`
- **Ghi chú:**

### [TTL_HP_06] Nút Goals mở Goals và đóng về Title

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Other player-facing parts)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Goals
  2. Đóng Goals
- **Kết quả mong đợi:** Sau bước 1: màn hình Goals mở. Sau bước 2: màn hình = Title
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_06_GoalsButtonOpensAndClosesToTitle`
- **Ghi chú:**

### [TTL_HP_07] How to play dùng journal và profile tạm

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: Journal có 5 entry, goals runsStarted = 3
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click How to play
  2. Chơi Tutorial đến hết
  3. Về Title
- **Kết quả mong đợi:** Journal thật vẫn 5 entry, runsStarted vẫn 3, TutorialDone không đổi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_07_HowToPlayLeavesRealProgressUntouched`
- **Ghi chú:** Phạm vi 'hết' = step cuối của TutorialSequence.

### [TTL_HP_08] Watch intro chiếu 7 cảnh rồi về Title

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Watch intro
  2. Để intro chạy hết, không click
- **Kết quả mong đợi:** Số cảnh đã hiện = 7, màn hình sau cùng = Title
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_08_WatchIntroPlaysSevenScenesThenTitle`
- **Ghi chú:**

### [TTL_HP_09] Nút Settings mở bảng Settings

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Other player-facing parts)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Settings
- **Kết quả mong đợi:** Bảng Settings mở, Begin và Journal vẫn ở vị trí cũ (không dịch chuyển)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_HP_09_SettingsButtonOpensSettings`
- **Ghi chú:**

### [TTL_WR_01] Click vùng trống Title không làm gì

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click tại điểm (0,0) góc trên-trái canvas
- **Kết quả mong đợi:** Màn hình = Title, không có popup, không có thay đổi state
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_WR_01_ClickOnEmptyTitleAreaDoesNothing`
- **Ghi chú:**

### [TTL_SP_01] Double-click Begin chỉ mở một lần

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Begin hai lần trong cùng một frame
- **Kết quả mong đợi:** Số lớp chọn Aspect = 1, số thẻ aspect = 3 (không phải 6)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_SP_01_DoubleClickBeginStartsOneRun`
- **Ghi chú:**

### [TTL_LC_01] Esc ở Title không mở Pause

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (pause menu in a run)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhấn Esc
- **Kết quả mong đợi:** Pause = đóng, màn hình = Title
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_LC_01_EscOnTitleDoesNothing`
- **Ghi chú:** Doc chỉ nói pause 'in a run'.

### [TTL_SL_01] Mọi màn phụ đều có đường về Title

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Lần lượt mở Journal, Goals, Settings, Watch intro
  2. Ở mỗi màn, thoát bằng nút/điều khiển của màn đó
- **Kết quả mong đợi:** Sau mỗi lần thoát: màn hình = Title, không kẹt
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TTL_SL_01_EveryScreenHasWayBackToTitle`
- **Ghi chú:** Case softlock cấp màn hình; cần PO xác nhận danh sách màn phụ.

### [TTL_UI_01] Hover/pressed/disabled của nút

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Rê chuột lên Begin
  2. Nhấn giữ chuột trên Begin
  3. Mở Pause trong run, nhìn nút Redraw khi redraws = 0
- **Kết quả mong đợi:** NEEDS_HUMAN: ghi 3 screenshot (hover, pressed, disabled) vào production/qa/evidence/
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `TTL_UI_01_ButtonStatesLookRight`, screenshot trong `production/qa/evidence/`
- **Ghi chú:** Hướng dẫn: 3 trạng thái phải khác nhau rõ. Lưu ý LayoutPinTests đang FAIL ở disabledTint (0.45 so với 1.0).

## UI: Thẻ chọn Aspect / Catalyst

### [CHO_HP_01] Click thẻ Aspect áp dụng aspect

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Aspects)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run mới sau Tutorial, popup chọn Aspect mở với 3 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click thẻ aspect thứ 2
- **Kết quả mong đợi:** Số aspect đang giữ = 1 và là aspect của thẻ 2, popup đóng, số lớp = 0, màn hình = Bench
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_HP_01_ClickAspectCardAppliesIt`
- **Ghi chú:**

### [CHO_SP_01] Double-click thẻ chỉ chọn một aspect

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run mới sau Tutorial, popup chọn Aspect mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click thẻ aspect 1 hai lần trong cùng frame
- **Kết quả mong đợi:** Số aspect đang giữ = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_SP_01_DoubleClickAspectCardTakesOne`
- **Ghi chú:**

### [CHO_WR_01] Click ngoài thẻ không chọn gì

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Popup chọn Aspect mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click vùng nền ngoài 3 thẻ
- **Kết quả mong đợi:** Popup vẫn mở, số aspect đang giữ = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_WR_01_ClickOutsideCardsKeepsOfferOpen`
- **Ghi chú:** Doc không cho phép bỏ qua chọn aspect đầu run.

### [CHO_HP_02] Click thẻ Catalyst thêm catalyst cho cả run

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Vừa clear depth 1, offer 3 catalyst mở, đang giữ 0 catalyst
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click thẻ catalyst thứ 1
- **Kết quả mong đợi:** Số catalyst giữ = 1, offer đóng, depth = 2, trials = 4
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_HP_02_ClickCatalystCardAddsPermanentCatalyst`
- **Ghi chú:**

### [CHO_HP_03] Hover thẻ hiện tooltip

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** HP
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Popup chọn Aspect mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Rê chuột lên thẻ 1 và giữ yên 1 giây
  2. Rê ra ngoài
- **Kết quả mong đợi:** NEEDS_HUMAN: tooltip hiện khi hover và biến mất khi rời. Chụp 2 screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `CHO_HP_03_HoverCardShowsTooltip`, screenshot trong `production/qa/evidence/`
- **Ghi chú:** Độ trễ tooltip nằm trong BenchView (hit boxes, tooltip delay); chưa có số nguồn nên không assert thời gian.

### [CHO_ED_01] Swap catalyst khi đủ 6 slot

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-04, to be implemented)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đang giữ 6 catalyst, vừa clear một depth, offer 3 catalyst mới mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click catalyst mới số 2
  2. Click catalyst đang giữ số 4 để bỏ
- **Kết quả mong đợi:** Số catalyst giữ = 6, catalyst mới số 2 có trong danh sách, catalyst cũ số 4 không còn
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_ED_01_SwapScreenWhenAllSlotsHeld`
- **Ghi chú:** Tính năng ghi 'to be implemented'; xác nhận đã làm chưa trước khi chạy. Xem Q-05.

### [CHO_WR_02] Không được skip offer khi còn slot trống

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-04 rules wave 1)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đang giữ 2 catalyst (4 slot trống), offer mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Skip nếu có
- **Kết quả mong đợi:** Không có nút Skip hoặc click không có tác dụng: offer vẫn mở, số catalyst giữ = 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_WR_02_SkipOfferNotAllowedWithFreeSlot`
- **Ghi chú:**

### [CHO_ED_02] Skip offer khi đủ 6 slot

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-04 rules wave 1)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đang giữ 6 catalyst, offer mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Skip
- **Kết quả mong đợi:** Offer đóng, số catalyst giữ = 6 và giống danh sách cũ, depth tiếp theo bắt đầu
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_ED_02_SkipOfferAllowedWhenAllSlotsHeld`
- **Ghi chú:**

## UI: Bench, đặt thẻ, Ignite, Redraw

### [BEN_HP_01] Đặt thẻ lên tile trống

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (The bench and Ignite)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1 sau Tutorial, bench 9 tile trống, hand = 5 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đặt thẻ số 1 của hand lên tile 4
- **Kết quả mong đợi:** Tile 4 chứa thẻ đó, hand = 4 thẻ, 8 tile còn lại trống
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_HP_01_PlaceCardOnEmptyTile`
- **Ghi chú:** Cách đặt (click-chọn hay kéo-thả) chưa có nguồn, xem Q-04.

### [BEN_WR_01] Đặt lên tile đã có thẻ bị từ chối

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (places any number on empty tiles)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tile 4 chứa thẻ A, hand = 4 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đặt thẻ B của hand lên tile 4
- **Kết quả mong đợi:** Tile 4 vẫn chứa thẻ A, hand = 4 thẻ và vẫn chứa thẻ B
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_WR_01_PlaceOnOccupiedTileRejected`
- **Ghi chú:**

### [BEN_HP_02] Click Ignite chạy phản ứng, trừ 1 trial

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop, The bench and Ignite)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, trials = 4, tile 3 = Glowmoss (RI 2), tile 4 = Bone Ash (RI 5), 7 tile còn lại trống, hand còn 3 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Ignite
  2. Đợi bench resolve xong
- **Kết quả mong đợi:** Trials = 3, tile 3 trống, tile 4 chứa Dusk Cap (hub = tile có RI cao hơn = Bone Ash), 7 tile còn lại trống
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_HP_02_IgniteResolvesAndSpendsOneTrial`
- **Ghi chú:** Recipe Glowmoss + Bone Ash -> Dusk Cap (tier 1, minReactivity 0) lấy từ content (trả lời Q-06). Đã chọn cặp có tổng RI 7, thấp hơn heatFloor 10, để tránh cơ chế overheat (Q-22). Bản cũ của case này dùng Lightning Sand + Hearth Glass, sai vì cần heat >= 10 và là tier 6.

### [BEN_SP_01] Spam Ignite chỉ resolve một lần

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Như BEN_HP_02, trials = 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Ignite 10 lần liên tiếp, 1 lần mỗi frame, trong lúc bench đang resolve
- **Kết quả mong đợi:** Trials = 3 (chỉ trừ 1), số lần resolve = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_SP_01_SpamIgniteResolvesOnce`
- **Ghi chú:**

### [BEN_WR_02] Ignite khi bench trống

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** WR
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P0
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Depth 1, bench 9 tile trống, trials = 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Ignite
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-03.
  - Nhánh 1: không có gì xảy ra, trials = 4
  - Nhánh 2: mất 1 trial, trials = 3
- **Câu hỏi cho PO:** Ignite khi bench trống có bị từ chối hay tốn 1 trial?
- **Đề xuất (chờ PO duyệt):** Nhánh 1: không có gì xảy ra, trials giữ nguyên. (theo Q-03)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `BEN_WR_02_IgniteOnEmptyBench`
- **Ghi chú:** Nếu Nhánh 2 và trials = 1 thì người chơi tự thua bằng một click.

### [BEN_HP_03] Click Redraw đổi hand, trừ 1 redraw

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, redraws = 2, hand = 5 thẻ, không có thẻ nào trên bench
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Redraw
- **Kết quả mong đợi:** Redraws = 1, hand = 5 thẻ, trials không đổi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_HP_03_RedrawSwapsHandAndSpendsOne`
- **Ghi chú:**

### [BEN_ED_01] Redraw khi hết lượt

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (2 redraws per depth)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** redraws = 0, hand = 5 thẻ H1..H5
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Redraw
- **Kết quả mong đợi:** Hand vẫn là H1..H5 đúng thứ tự, redraws = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_ED_01_RedrawAtZeroDoesNothing`
- **Ghi chú:**

### [BEN_SP_02] Spam Redraw dừng ở 0

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** redraws = 2
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Redraw 5 lần trong 5 frame liên tiếp
- **Kết quả mong đợi:** Redraws = 0, số lần đổi hand = 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_SP_02_SpamRedrawStopsAtZero`
- **Ghi chú:**

### [BEN_LC_01] Đặt thẻ trong lúc bench đang resolve

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** LC
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Bench đang resolve, hand còn 3 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đặt một thẻ lên tile trống
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-07.
  - Nhánh 1: bị từ chối, tile vẫn trống
  - Nhánh 2: được nhận cho trial sau
- **Câu hỏi cho PO:** Trong lúc resolve, input đặt thẻ có bị khóa không?
- **Đề xuất (chờ PO duyệt):** Nhánh 1: bị từ chối, tile vẫn trống; click chỉ tua nhanh. (theo Q-07)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `BEN_LC_01_InputLockedWhileResolving`
- **Ghi chú:**

### [BEN_LC_02] Pause giữa lúc Ignite resolve rồi Resume

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15: timeScale = 0)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Bench đang resolve round 1 của một chuỗi 2 reaction
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Pause
  2. Đợi 5 giây thật
  3. Resume
- **Kết quả mong đợi:** Trong Pause: số reaction đã resolve không đổi. Sau Resume: chuỗi hoàn tất, tổng reaction = 2, điểm như chạy không pause
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_LC_02_PauseDuringResolveThenResume`
- **Ghi chú:** Dùng giờ ảo của test, không chờ thật (UL104).

### [BEN_SL_01] Luôn có thao tác tiếp theo

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, trials = 1, redraws = 0, hand = 5 thẻ, score < target
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Liệt kê các thao tác khả dụng
- **Kết quả mong đợi:** Có ít nhất 1 thao tác (Ignite hoặc Pause); run kết thúc đúng khi trials = 0 và score < target, không đứng yên
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `BEN_SL_01_PlayerAlwaysHasAnAction`
- **Ghi chú:** Phụ thuộc kết quả BEN_WR_02.

### [BEN_UI_01] Bench và HUD khớp state

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 2 sau Tutorial, đặt 3 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhìn bench, HUD (trials, redraws, score, target), hand
- **Kết quả mong đợi:** NEEDS_HUMAN: số trên HUD khớp state, 3 tile có thẻ đúng hình, hand hiển thị 2 thẻ. Chụp 1 screenshot kèm bảng state.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `BEN_UI_01_TileAndHudMatchState`, screenshot trong `production/qa/evidence/`
- **Ghi chú:** Ở 1x có lỗi 'HUD garble' chỉ thấy khi render phần mềm (§7.6): chạy trên GPU thật.

### [BEN_UI_02] Hover nguyên liệu: tên và RI

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Reaction Index)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có 1 nguyên liệu đã discover (D) và hand có cả D và một nguyên liệu chưa discover (U)
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Hover D
  2. Hover U
- **Kết quả mong đợi:** NEEDS_HUMAN: tooltip D có RI, tooltip U không có RI. Chụp 2 screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `BEN_UI_02_HoverMaterialShowsNameAndRiOnlyIfDiscovered`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## UI: Pause menu

### [PAU_HP_01] Nút Pause trên HUD mở menu

- **Feature:** UI: Pause menu
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đang trong run ở bench, Time.timeScale = 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút Pause trên HUD
- **Kết quả mong đợi:** Pause = mở, Time.timeScale = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_HP_01_HudButtonOpensPause`
- **Ghi chú:**

### [PAU_HP_02] Esc mở Pause

- **Feature:** UI: Pause menu
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (pause menu in a run)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đang trong run ở bench
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhấn Esc
- **Kết quả mong đợi:** Pause = mở, Time.timeScale = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_HP_02_EscOpensPause`
- **Ghi chú:**

### [PAU_HP_03] Resume trả đúng state

- **Feature:** UI: Pause menu
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run ở depth 2, trials = 3, tile 4 có 1 thẻ, Pause mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Resume
- **Kết quả mong đợi:** Pause đóng, Time.timeScale = 1, depth = 2, trials = 3, tile 4 vẫn có thẻ đó
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_HP_03_ResumeRestoresState`
- **Ghi chú:**

### [PAU_HP_04] Quit hỏi xác nhận rồi bỏ run

- **Feature:** UI: Pause menu
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15: Quit to title discards the run uncounted)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run ở depth 3, Journal có 4 entry, Pause mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Quit
  2. Click Cancel
  3. Click Quit
  4. Click Confirm
- **Kết quả mong đợi:** Sau bước 2: Pause vẫn mở, run còn. Sau bước 4: màn hình = Title, run = không có, Journal = 4 entry, Time.timeScale = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_HP_04_QuitAsksThenDropsRun`
- **Ghi chú:** 'Uncounted': xem Q-08 về runsStarted.

### [PAU_WR_01] Click ra ngoài Pause không thao tác bench

- **Feature:** UI: Pause menu
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PauseMenu (mô tả: click outside là một lối thoát)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Pause mở, trials = 4, tile 0 trống, hand = 5 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click đúng vị trí nút Ignite, ngoài khung menu
- **Kết quả mong đợi:** Trials = 4 và không có Ignite nào chạy; Pause = đóng hoặc mở đều chấp nhận được, nhưng Time.timeScale khớp trạng thái Pause (đóng = 1, mở = 0)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_WR_01_ClicksBehindPauseAreBlocked`
- **Ghi chú:** Bản cũ giả định Pause chặn hoàn toàn. Mã nguồn ghi 'click outside' là một lối đóng menu (trả lời Q-10); cần PO xác nhận click đó có đóng menu hay bị bỏ qua.

### [PAU_SP_01] Spam Esc

- **Feature:** UI: Pause menu
- **Nhóm:** SP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Run ở bench
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhấn Esc 5 lần trong 5 frame liên tiếp
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-10.
  - Nhánh 1: Esc đóng/mở luân phiên, sau 5 lần Pause = mở
  - Nhánh 2: Esc chỉ mở, Pause = mở, Resume bằng nút
- **Câu hỏi cho PO:** Esc khi Pause đang mở: đóng Pause hay không làm gì?
- **Đề xuất (chờ PO duyệt):** Nhánh 1: Esc đóng/mở luân phiên; sau 5 lần Pause = mở, Time.timeScale = 0. (theo Q-10)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `PAU_SP_01_SpamEscNeverLeavesTimescaleWrong`
- **Ghi chú:** Bất biến chắc chắn: Pause mở thì Time.timeScale = 0, đóng thì = 1; không bao giờ mở mà timeScale = 1.

### [PAU_LC_01] Pause trong Tutorial

- **Feature:** UI: Pause menu
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** tools/web/webtest.mjs (E)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tutorial ACTIVE ở step 3
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Pause
  2. Đợi
  3. Resume
- **Kết quả mong đợi:** Trong Pause: step vẫn = 3. Sau Resume: step = 3 và có thể thực hiện hành động của step 3
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_LC_01_PauseInsideTutorialStopsSteps`
- **Ghi chú:** Nguồn là mô tả check E trong webtest, cần PO xác nhận.

### [PAU_HP_05] Pause có 2 hàng Sound effects và Music

- **Feature:** UI: Pause menu
- **Nhóm:** HP
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run ở bench
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Pause
- **Kết quả mong đợi:** NEEDS_HUMAN: thấy đúng 2 hàng, giá trị khớp Settings. Chụp 1 screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `PAU_HP_05_PauseHasSoundRows`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## UI: Settings

### [SET_HP_01] Đổi ngôn ngữ EN sang VI và nhớ sau reload

- **Feature:** UI: Settings
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** tools/web/webtest.mjs (D) + docs/ATHANOR.md §4
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Settings, click Language để chọn Vietnamese
  2. Đóng Settings
  3. Reload trang
- **Kết quả mong đợi:** Sau bước 2: mọi key hiển thị trên Title lấy từ vi.json. Sau bước 3: ngôn ngữ = Vietnamese, Begin và Journal vẫn ở vị trí cũ
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_HP_01_LanguageSwitchUpdatesAllTextAndPersists`
- **Ghi chú:**

### [SET_SP_01] Spam đổi ngôn ngữ

- **Feature:** UI: Settings
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Language 7 lần liên tiếp
- **Kết quả mong đợi:** Ngôn ngữ cuối = ngôn ngữ của lần click thứ 7, 100% chuỗi trên Title cùng một ngôn ngữ, không còn chuỗi key thô
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_SP_01_SpamLanguageToggleEndsConsistent`
- **Ghi chú:**

### [SET_HP_02] Bật/tắt camera sway

- **Feature:** UI: Settings
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-16 G2)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Settings, tắt Sway
- **Kết quả mong đợi:** Settings.sway = false và độ lệch camera = 0 ở frame bất kỳ
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_HP_02_SwayToggle`
- **Ghi chú:**

### [SET_HP_03] Bật/tắt vibration

- **Feature:** UI: Settings
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title, Haptics.Supported = true
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Tắt Vibration
  2. Hoàn thành một discovery
- **Kết quả mong đợi:** Số lần pulse = 0; bật lại thì discovery tạo 1 pulse 20 ms
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_HP_03_VibrationToggle`
- **Ghi chú:**

### [SET_ED_01] Hàng âm lượng ở 0 và 10

- **Feature:** UI: Settings
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30 D4)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title, Sound effects = 10
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click tăng Sound effects
  2. Kéo/click giảm đến khi không giảm được
- **Kết quả mong đợi:** Sau bước 1: vẫn 10. Sau bước 2: giá trị cuối = 0 và không âm, rồi click giảm thêm vẫn 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_ED_01_VolumeRowsStayInZeroToTen`
- **Ghi chú:** §1 còn ghi 'volume rows hidden until sound exists', mâu thuẫn §4 (sound đã in scope). Xem Q-11.

### [SET_HP_04] Settings cuộn bằng wheel và kéo

- **Feature:** UI: Settings
- **Nhóm:** HP
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Settings
  2. Lăn chuột xuống
  3. Kéo chuột lên
- **Kết quả mong đợi:** NEEDS_HUMAN: hàng cuối (Music) thấy được sau khi cuộn xuống, hàng đầu (Sway) thấy lại sau khi kéo lên, không hàng nào bị cắt. Chụp 2 screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `SET_HP_04_DialogScrollsWithWheelAndDrag`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

### [SET_SV_01] Settings được lưu

- **Feature:** UI: Settings
- **Nhóm:** SV
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title, Sway = tắt, Sound effects = 3, Music = 7, Language = VI
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Reload trang
  2. Mở Settings
- **Kết quả mong đợi:** Sway = tắt, Sound effects = 3, Music = 7, Language = VI
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_SV_01_SettingsSurviveReload`
- **Ghi chú:**

### [SET_UI_01] Tiếng Việt không tràn nút

- **Feature:** UI: Settings
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title, Language = VI
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Title, Settings, Journal, Goals, Pause
- **Kết quả mong đợi:** NEEDS_HUMAN: không chữ nào tràn khung hay bị cắt. Chụp 5 screenshot. Chuỗi quá dài phải chuyển sang chữ thường.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `SET_UI_01_VietnameseTextFitsButtons`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## UI: Journal

### [JNL_HP_01] Mở Journal ở trang Materials

- **Feature:** UI: Journal
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (Journal two pages)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có 3 nguyên liệu đã discover
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Journal từ Title
- **Kết quả mong đợi:** Trang = Materials, số ô đã discover = 3
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_HP_01_OpenFromTitleShowsMaterialsPage`
- **Ghi chú:**

### [JNL_HP_02] Click entry đã discover mở chi tiết

- **Feature:** UI: Journal
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Reaction Index)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có entry Hearth Glass đã discover
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click ô Hearth Glass
- **Kết quả mong đợi:** Màn chi tiết của Hearth Glass mở, hiển thị RI, đóng lại thì về lưới
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_HP_02_ClickDiscoveredEntryOpensDetail`
- **Ghi chú:**

### [JNL_WR_01] Click entry chưa discover

- **Feature:** UI: Journal
- **Nhóm:** WR
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Journal có 1 ô chưa discover
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click ô đó
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-13.
  - Nhánh 1: không mở gì
  - Nhánh 2: mở chi tiết bị che
- **Câu hỏi cho PO:** Click entry chưa discover thì sao?
- **Đề xuất (chờ PO duyệt):** Click ô chưa discover không mở gì. (theo Q-13)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `JNL_WR_01_ClickUndiscoveredEntry`
- **Ghi chú:**

### [JNL_ED_01] Lật trang không vượt biên

- **Feature:** UI: Journal
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (Journal two pages)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal mở ở trang 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Previous
  2. Click Next
  3. Click Next
- **Kết quả mong đợi:** Sau bước 1: trang = 1. Sau bước 2: trang = 2. Sau bước 3: trang = 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_ED_01_PageTurnStaysInRange`
- **Ghi chú:** Doc nói 'Journal in two pages'; chưa nêu tên trang 2 ngoài seed page (§4), xem Q-13.

### [JNL_SP_01] Spam lật trang

- **Feature:** UI: Journal
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal mở ở trang 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Next 20 lần liên tiếp
- **Kết quả mong đợi:** Trang = 2, chỉ số trang không bao giờ ngoài [1,2]
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_SP_01_SpamPageTurn`
- **Ghi chú:**

### [JNL_ED_02] Seed page khóa đến khi làm ra WorldSeed

- **Feature:** UI: Journal
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-27)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile chưa từng làm WorldSeed
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Journal, cố mở seed page
- **Kết quả mong đợi:** Seed page = khóa; làm ra 1 WorldSeed rồi mở lại thì seed page = mở và liệt kê đúng 1 seed
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_ED_02_SeedPageLockedUntilFirstWorldSeed`
- **Ghi chú:**

### [JNL_LC_01] Mở Journal giữa run rồi đóng

- **Feature:** UI: Journal
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial teaches the Journal)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run depth 2, tile 4 có 1 thẻ, hand = 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Journal từ HUD
  2. Đóng
- **Kết quả mong đợi:** Depth = 2, tile 4 vẫn có thẻ đó, hand = 4, trials không đổi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_LC_01_JournalButtonInRunDoesNotLoseBench`
- **Ghi chú:** Nút Journal có trên HUD hay chỉ Title? Doc nói Tutorial dạy Journal, xem Q-13.

### [JNL_UI_01] Số sao theo rarity

- **Feature:** UI: Journal
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-28)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có 1 entry mỗi bậc Epic, Legendary, Mythic và 1 starter
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhìn ô list và ô chi tiết
- **Kết quả mong đợi:** NEEDS_HUMAN: Epic = 4 sao tím, Legendary = 5 sao cam-vàng, Mythic = 6 sao đỏ, starter và WorldSeed = 0 sao. Chụp screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `JNL_UI_01_RarityStars`, screenshot trong `production/qa/evidence/`
- **Ghi chú:** Số sao Common/Uncommon/Rare chưa có trong nguồn ('keep what they show today'), xem Q-13.

## UI: Goals và toast

### [GOL_HP_01] Màn Goals liệt kê tiến độ

- **Feature:** UI: Goals và toast
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile mới
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Goals từ Title
- **Kết quả mong đợi:** Số dòng goal = số goal trong content (22 theo §1), mỗi dòng có tiến độ 0/target
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `GOL_HP_01_GoalsListShowsProgress`
- **Ghi chú:**

### [GOL_HP_02] Hoàn thành goal hiện toast 1 lần

- **Feature:** UI: Goals và toast
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có 9 entry, goal g_journal10 chưa xong
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Discover entry thứ 10
- **Kết quả mong đợi:** Số toast = 1, số vật phẩm còn khóa trong bucket của goal giảm 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `GOL_HP_02_CompletingGoalShowsToastOnce`
- **Ghi chú:**

### [GOL_UI_01] Toast hiển thị đúng

- **Feature:** UI: Goals và toast
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Như GOL_HP_02
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Quan sát toast
- **Kết quả mong đợi:** NEEDS_HUMAN: toast không đè HUD, đọc được ở 1x và 2x. Chụp screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `GOL_UI_01_ToastLooksRight`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## UI: Event panel

### [EVT_HP_01] Click lựa chọn event áp dụng một lần

- **Feature:** UI: Event panel
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Event Choice mở ở depth 5, option A cộng 1 catalyst
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click option A
- **Kết quả mong đợi:** Số catalyst giữ +1, panel event đóng, số lớp = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_HP_01_ClickOptionAppliesOnce`
- **Ghi chú:**

### [EVT_SP_01] Double-click option

- **Feature:** UI: Event panel
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Như EVT_HP_01
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click option A hai lần trong cùng frame
- **Kết quả mong đợi:** Số catalyst giữ +1 (không +2)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_SP_01_DoubleClickOptionAppliesOnce`
- **Ghi chú:**

### [EVT_HP_02] Walk on không đổi gì

- **Feature:** UI: Event panel
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Walk on)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Event không phải Hazard bị ép, state S trước event
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Walk on
- **Kết quả mong đợi:** State sau = S, panel đóng
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_HP_02_WalkOnChangesNothing`
- **Ghi chú:**

### [EVT_WR_01] Option không trả nổi bị ẩn

- **Feature:** UI: Event panel
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Event có option cần 1 catalyst, người chơi giữ 0 catalyst
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở event
- **Kết quả mong đợi:** Option đó không có trong danh sách, các option còn lại vẫn hiện
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_WR_01_UnpayableOptionNotShown`
- **Ghi chú:**

### [EVT_ED_01] Hazard bị ép không có Walk on

- **Feature:** UI: Event panel
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Hazard bị ép mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đếm option
- **Kết quả mong đợi:** Không có option Walk on
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_ED_01_ForcedHazardHasNoWalkOn`
- **Ghi chú:**

### [EVT_LC_01] Event hết hiệu lực khi sang depth mới

- **Feature:** UI: Event panel
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Event của depth 5 đã áp dụng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Clear depth 5, sang depth 6
- **Kết quả mong đợi:** Hiệu ứng event của depth 5 = không còn, event depth 6 = không có
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_LC_01_EventClearedOnNextDepth`
- **Ghi chú:**

## UI: Màn kết thúc run (RunOver)

### [RES_HP_01] Tóm tắt run thua

- **Feature:** UI: Màn kết thúc run (RunOver)
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run depth 3, trials = 1, score < target
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite một lần không đạt target
- **Kết quả mong đợi:** Màn RunOver = mở, kết quả = Lost, depth hiển thị = 3, profile.runsStarted = đã tăng, depthReached >= 3
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RES_HP_01_LostRunSummary`
- **Ghi chú:**

### [RES_HP_02] Tóm tắt run thắng

- **Feature:** UI: Màn kết thúc run (RunOver)
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Other player-facing parts)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run depth 5, trials >= 1, có đủ nguyên liệu làm 1 WorldSeed
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite tạo WorldSeed
- **Kết quả mong đợi:** Màn RunOver = mở, kết quả = Won, chuỗi chứa 'Planted at depth 5'
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RES_HP_02_WinSummaryPlantedAtDepth`
- **Ghi chú:** Doc §1 'win at any depth'; câu hỏi depth 5 ở §7 đã đóng (§7.1).

### [RES_HP_03] Từ RunOver về Title

- **Feature:** UI: Màn kết thúc run (RunOver)
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Màn RunOver mở
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click nút thoát của màn RunOver
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-12 về nút và đích đến.
- **Câu hỏi cho PO:** RunOver có những nút nào, mỗi nút đưa đi đâu?
- **Đề xuất (chờ PO duyệt):** Again: depth 1, chọn Aspect. Title: màn hình = Title. Dòng goals: Goals mở, đóng lại về RunOver. (theo Q-12)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `RES_HP_03_RunOverLeavesToTitle`
- **Ghi chú:**

### [RES_LC_01] Kết quả run lưu trước khi Ending chạy

- **Feature:** UI: Màn kết thúc run (RunOver)
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run sắp thắng ở depth 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite tạo WorldSeed
  2. Reload ngay khi Ending đang chạy
- **Kết quả mong đợi:** Sau reload: runsWon = 1, Journal có entry WorldSeed
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RES_LC_01_RunEndSavedBeforeEndingPlays`
- **Ghi chú:**

### [RES_SL_01] RunOver luôn thoát được

- **Feature:** UI: Màn kết thúc run (RunOver)
- **Nhóm:** SL
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P0
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** RunOver mở sau thua và sau thắng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Thử mọi điều khiển
- **Kết quả mong đợi:** chưa có, phụ thuộc Q-12.
- **Câu hỏi cho PO:** Như RES_HP_03.
- **Đề xuất (chờ PO duyệt):** Again: depth 1, chọn Aspect. Title: màn hình = Title. Dòng goals: Goals mở, đóng lại về RunOver. (theo Q-12)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `RES_SL_01_RunOverAlwaysExitable`
- **Ghi chú:**

## UI: Tutorial

### [TUT_HP_02] Click mask ngoài bật Ignite

- **Feature:** UI: Tutorial
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14 (template mục 4)
- **Trạng thái nguồn:** CONFIRMED
- **Tiền điều kiện:** Step tutorial ACTIVE, A = ReverseMask, B = ReverseMask, Ignite = OFF, không có popup
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click vùng mask ngoài
- **Kết quả mong đợi:** Ignite = ON, Step = ACTIVE
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_HP_02_MaskOutsideEnablesIgnite`
- **Ghi chú:** Lấy nguyên văn từ athanor_test_template.md.

### [TUT_WR_07] Click Material rồi click mask ngoài

- **Feature:** UI: Tutorial
- **Nhóm:** WR
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14 (template mục 4)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Step ACTIVE, Ignite = OFF do vừa click Material A
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click mask ngoài
- **Kết quả mong đợi:** chưa có. Chờ PO chốt OPEN-2.
  - Nhánh CÓ: Ignite = ON
  - Nhánh KHÔNG: Ignite = OFF, step kẹt
- **Câu hỏi cho PO:** Sau khi Material làm Ignite OFF, click mask ngoài có bật Ignite lại không?
- **Đề xuất (chờ PO duyệt):** Không có: đây là câu hỏi OPEN-2 của template, chỉ PO trả lời được.
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `TUT_WR_07_ClickMaterialThenMaskOutside`
- **Ghi chú:** Có thể softlock. Lấy nguyên văn từ athanor_test_template.md.

### [TUT_WR_01] Step tối chặn click ngoài hole

- **Feature:** UI: Tutorial
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-26)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Step có dark = true, một hole ở tile 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Ignite nằm ngoài hole
- **Kết quả mong đợi:** Ignite không chạy, trials không đổi, step không đổi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_WR_01_DarkStepBlocksClicksOutsideHoles`
- **Ghi chú:**

### [TUT_HP_01] Tutorial chạy một lần

- **Feature:** UI: Tutorial
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile mới: TutorialDone = false, Journal rỗng, Settings mặc định, ngôn ngữ EN
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Begin, chơi hết Tutorial, về Title, click Begin lần nữa
- **Kết quả mong đợi:** Sau lần 1: TutorialDone = true. Lần 2: không có Tutorial, màn hình = chọn Aspect
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_HP_01_TutorialRunsOnceThenNever`
- **Ghi chú:**

### [TUT_ED_01] Không aspect/event trước depth 3

- **Feature:** UI: Tutorial
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tutorial đang ở depth 2 (quietBefore = 3)
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Clear tutorial trial của depth 2
- **Kết quả mong đợi:** Số aspect offer ở depth 1 và 2 = 0, số event ở depth 1 và 2 = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_ED_01_NoAspectOrEventBeforeDepthThree`
- **Ghi chú:**

### [TUT_ED_02] Offer đầu tiên cố định

- **Feature:** UI: Tutorial
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tutorial vừa clear depth 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở offer catalyst
- **Kết quả mong đợi:** 3 thẻ = Bellows, Heart Tile, First Spark
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_ED_02_FirstOfferIsBellowsHeartTileFirstSpark`
- **Ghi chú:**

### [TUT_UI_01] Hole sáng đúng vùng

- **Feature:** UI: Tutorial
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-29)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tutorial ACTIVE, đi qua từng step
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Với mỗi step, nhìn vùng sáng, viền vàng và mũi tên
- **Kết quả mong đợi:** NEEDS_HUMAN: vùng sáng khớp vùng được nhắc trong lời hướng dẫn ở mọi step. Chụp 1 screenshot mỗi step.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `TUT_UI_01_HolesAlignWithRegions`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## UI: Intro, Descent, Ending

### [CUT_HP_01] Descent hiện tên và dòng intro

- **Feature:** UI: Intro, Descent, Ending
- **Nhóm:** HP
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Depths)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Vừa clear depth 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Xem cutscene descent
- **Kết quả mong đợi:** NEEDS_HUMAN: thấy tên depth 2 'The Dripping Stair' và một dòng intro, cửa sổ đổi sang một trong window_d1..d5. Chụp 3 frame.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `CUT_HP_01_DescentShowsDepthNameAndIntroLine`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

### [CUT_ED_01] Mỗi dòng intro tối đa 56 ký tự

- **Feature:** UI: Intro, Descent, Ending
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Depths)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** en.json và vi.json
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Duyệt mọi key depth.<n>.intro
- **Kết quả mong đợi:** Số key vượt 56 ký tự = 0 trong cả hai ngôn ngữ
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CUT_ED_01_IntroLineLengthMax56`
- **Ghi chú:**

### [CUT_SP_01] Click nhanh qua panel intro

- **Feature:** UI: Intro, Descent, Ending
- **Nhóm:** SP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P2
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Intro đang chiếu cảnh 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click 10 lần liên tiếp
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-14.
  - Nhánh 1: mỗi click qua 1 cảnh, cảnh 7 rồi về Title
  - Nhánh 2: click chỉ hoàn tất panel hiện tại
- **Câu hỏi cho PO:** Click trong intro: bỏ qua panel hay chỉ hoàn tất animation?
- **Đề xuất (chờ PO duyệt):** Mỗi click hoàn tất bước hiện tại rồi sang bước kế, không bỏ qua cảnh nào. (theo Q-14)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `CUT_SP_01_ClickThroughIntroPanels`
- **Ghi chú:**

### [CUT_HP_02] Dòng 2 của Ending theo seed

- **Feature:** UI: Intro, Descent, Ending
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-03 D10)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run thắng bằng WorldSeed 'Flowing'
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Để Ending chạy
- **Kết quả mong đợi:** Dòng 1 và 3 = story.ending.1 và story.ending.3, dòng 2 = story.ending.2.<id Flowing>; thiếu key đó thì dòng 2 = story.ending.2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CUT_HP_02_EndingLineTwoIsPerSeed`
- **Ghi chú:**

### [CUT_LC_01] Nhạc intro theo chỉ số cảnh

- **Feature:** UI: Intro, Descent, Ending
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Intro đang chiếu, click nhanh tới cảnh 5 rồi 6
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click qua cảnh 5
  2. Click qua cảnh 6
- **Kết quả mong đợi:** Nhạc = tắt khi vào cảnh 5, bật lại khi vào cảnh 6, không phụ thuộc thời gian đã trôi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CUT_LC_01_IntroMusicFollowsSceneIndex`
- **Ghi chú:**

## UI: Thẻ chọn Aspect / Catalyst

### [CHO_LC_01] Pause khi đang chọn Aspect

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run mới, popup chọn Aspect mở với 3 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Pause
  2. Resume
- **Kết quả mong đợi:** Popup chọn Aspect vẫn mở với đúng 3 thẻ ban đầu, số aspect giữ = 0, Time.timeScale = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_LC_01_PauseDuringAspectOfferKeepsOffer`
- **Ghi chú:**

### [CHO_SL_01] Offer luôn chọn được

- **Feature:** UI: Thẻ chọn Aspect / Catalyst
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Popup chọn Aspect mở; sau đó offer Catalyst mở khi giữ 0 catalyst
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đếm thẻ click được trong mỗi offer
- **Kết quả mong đợi:** Mỗi offer có đúng 3 thẻ click được; click bất kỳ thẻ nào đóng offer
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CHO_SL_01_OfferAlwaysHasClickableCards`
- **Ghi chú:**

## UI: Pause menu

### [PAU_SL_01] Pause luôn có đường thoát

- **Feature:** UI: Pause menu
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Pause mở ở bench, ở popup Aspect, và trong Tutorial
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đếm điều khiển click được trong Pause ở cả ba bối cảnh
- **Kết quả mong đợi:** Ở cả ba bối cảnh: có Resume và có Quit, cả hai click được
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `PAU_SL_01_PauseAlwaysHasResumeAndQuit`
- **Ghi chú:**

## UI: Settings

### [SET_SL_01] Đóng được Settings sau khi cuộn

- **Feature:** UI: Settings
- **Nhóm:** SL
- **Mode:** MANUAL
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Settings
  2. Cuộn xuống hàng cuối
  3. Đóng Settings
- **Kết quả mong đợi:** NEEDS_HUMAN: nút đóng luôn thấy được và click được ở đầu và cuối danh sách; chụp 2 screenshot.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `SET_SL_01_CloseReachableAfterScrolling`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

### [SET_LC_01] Reload khi đang mở Settings

- **Feature:** UI: Settings
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title, Language = VI vừa đổi
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Settings
  2. Reload trang
- **Kết quả mong đợi:** Sau reload: màn hình = Title, Settings đóng, Language = VI
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SET_LC_01_ReloadWithSettingsOpen`
- **Ghi chú:**

## UI: Journal

### [JNL_SL_01] Đóng được Journal ở mọi view

- **Feature:** UI: Journal
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal có 1 entry đã discover
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở Journal
  2. Ở trang 1, trang 2, màn chi tiết một entry: tìm điều khiển thoát
- **Kết quả mong đợi:** Ở cả ba view có điều khiển đóng/quay lại click được, và sau khi đóng màn hình = nơi đã mở Journal
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `JNL_SL_01_JournalCloseReachableOnEveryView`
- **Ghi chú:**

## UI: Tutorial

### [TUT_SP_01] Spam click vào đích sáng

- **Feature:** UI: Tutorial
- **Nhóm:** SP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Tutorial ACTIVE ở step yêu cầu click tile 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click tile 4 sáu lần trong sáu frame liên tiếp
- **Kết quả mong đợi:** Step tăng đúng 1 bước, thẻ đặt lên tile 4 = 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_SP_01_SpamClickOnLitTargetAdvancesOnce`
- **Ghi chú:**

### [TUT_LC_01] Reload giữa Tutorial

- **Feature:** UI: Tutorial
- **Nhóm:** LC
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15: ShouldRun relies on TutorialDone)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile mới: TutorialDone = false, Journal rỗng, Settings mặc định, ngôn ngữ EN, Tutorial đang ở step 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Reload trang
  2. Click Begin
- **Kết quả mong đợi:** Sau reload: màn hình = Title, TutorialDone = false. Sau Begin: Tutorial ACTIVE ở step 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_LC_01_ReloadMidTutorialRestartsIt`
- **Ghi chú:**

### [TUT_SL_01] Đi theo hướng dẫn thì tới cuối

- **Feature:** UI: Tutorial
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Tutorial)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile mới: TutorialDone = false, Journal rỗng, Settings mặc định, ngôn ngữ EN
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Làm đúng yêu cầu của từng step, từ step 1 đến hết (depth 1 và trial đầu của depth 2)
- **Kết quả mong đợi:** Mọi step hoàn thành theo thứ tự, TutorialDone = true, không step nào đứng yên quá thời gian của test
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `TUT_SL_01_ScriptedPathReachesTheEnd`
- **Ghi chú:** Cần TUT_WR_07 được PO chốt thì mới biết đường hướng dẫn có kẹt không.

## UI: Event panel

### [EVT_SL_01] Event luôn có lối ra

- **Feature:** UI: Event panel
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Từng event trong 27 event, người chơi giữ 0 catalyst và 0 vật phẩm
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở event, đếm option hiện
- **Kết quả mong đợi:** Mỗi event có ít nhất 1 option hiện, và option đó đóng panel
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVT_SL_01_EventAlwaysHasAWayOut`
- **Ghi chú:**

## UI: Màn Title và nút điều hướng

### [TTL_HP_10] Lần chạy đầu: intro rồi Tutorial

- **Feature:** UI: Màn Title và nút điều hướng
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn doc (hành vi hiện tại của build)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Profile mới: TutorialDone = false, Journal rỗng, Settings mặc định, ngôn ngữ EN, IntroSeen = false
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Begin
  2. Để intro chạy hết
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-02.
- **Câu hỏi cho PO:** Đúng ý: Begin lần đầu phát intro, rồi Tutorial?
- **Đề xuất (chờ PO duyệt):** Lần đầu: intro 7 cảnh rồi Tutorial ACTIVE ở step 1, IntroSeen = true; lần sau Begin không chiếu intro. (theo Q-02)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `TTL_HP_10_FirstLaunchPlaysIntroThenTutorial`
- **Ghi chú:** Hiện build chiếu intro 7 cảnh khi IntroSeen = false rồi vào Tutorial, và chỉ chiếu một lần.

## UI: Bench, đặt thẻ, Ignite, Redraw

### [BEN_HP_05] Click vật liệu đã đặt thì lấy lại

- **Feature:** UI: Bench, đặt thẻ, Ignite, Redraw
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn doc (hành vi hiện tại của build)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Bone Ash đã đặt ở tile 4, hand = 4 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click tile 4
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-04.
- **Câu hỏi cho PO:** Đúng ý: hai cách đặt và click để lấy lại?
- **Đề xuất (chờ PO duyệt):** Chấp nhận mô tả trên làm luật. (theo Q-04)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `BEN_HP_05_ClickPlacedMaterialTakesItBack`
- **Ghi chú:** Mã nguồn BenchView mô tả: đặt bằng kéo-thả hoặc click thẻ rồi click tile; click vật liệu đã đặt thì lấy lại.

---

# PHẦN B: Luật và hệ thống

## Luật: Ignite, chain, rack

### [RUL_ED_05] Overheat, Surge, Explode

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** ED
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P0
- **Nguồn:** chưa có nguồn doc (cơ chế có trong code và GameRules.risk)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Một Ignite có heat vượt ngưỡng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-22.
- **Câu hỏi cho PO:** Luật overheat: ngưỡng, hiệu ứng, cách báo cho người chơi?
- **Đề xuất (chờ PO duyệt):** Chờ PO. (theo Q-22)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `RUL_ED_05_OverheatSurgeExplode`
- **Ghi chú:** Code có Surge (điểm nhân surgeMult = 3) và Exploded ('nothing was made and the whole Ignite scores 0'). docs/ATHANOR.md không nhắc overheat lần nào.

## Luật: vòng lặp run và depth

### [RUN_HP_01] Giá trị khởi đầu của run

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile: TutorialDone = true, Journal rỗng, ngôn ngữ EN, đang ở Title
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Begin, chọn 1 aspect
- **Kết quả mong đợi:** Depth = 1, target = 300, trials = 4, redraws = 2, hand = 5 (+ 1 nếu pouch không rỗng), catalyst giữ = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_HP_01_NewRunStartValues`
- **Ghi chú:**

### [RUN_ED_01] Target depth 1 đến 10

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Content hiện tại
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc target của depth 1..10
- **Kết quả mong đợi:** 300, 495, 816, 1347, 2223, 3446, 5342, 8280, 12834, 19893
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_ED_01_TargetsDepthOneToTen`
- **Ghi chú:**

### [RUN_ED_02] Target sau depth 10 tăng x1.10

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Content hiện tại
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc target depth 11 và depth 49
- **Kết quả mong đợi:** Depth 11 = 21882, depth 49 = 818328
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_ED_02_TargetGrowthAfterTen`
- **Ghi chú:** §1 ghi 'depth 49 asks 818,328'. Cách làm tròn chưa nêu, nhưng 19893 x 1.1 = 21882.3 nên cả làm tròn xuống lẫn gần nhất đều ra 21882.

### [RUN_ED_03] Depth 50: 6 trial, không target

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run ở depth 50
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc trials và target
- **Kết quả mong đợi:** Trials = 6, target = không có, tổng số depth = 50
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_ED_03_DepthFiftyHasSixTrialsNoTarget`
- **Ghi chú:**

### [RUN_HP_02] Clear depth: descent rồi offer

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, score = 290, target = 300, trials = 2
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite tạo +10 điểm trở lên
- **Kết quả mong đợi:** Thứ tự: cutscene descent, rồi offer 3 catalyst, rồi depth 2 (target 495, trials = 4)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_HP_02_ClearDepthDescendsThenOffersCatalysts`
- **Ghi chú:**

### [RUN_ED_04] Điểm bằng đúng target thì clear

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Out of trials below the target)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, score + điểm Ignite sắp tới = 300 chính xác
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Depth 1 = cleared (doc: thua khi 'below the target')
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_ED_04_ExactTargetClears`
- **Ghi chú:**

### [RUN_WR_01] Hết trial dưới target thì thua

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Depth 1, trials = 1, score = 0
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite không đạt 300
- **Kết quả mong đợi:** Run = Lost, màn hình = RunOver
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_WR_01_OutOfTrialsBelowTargetEndsRun`
- **Ghi chú:**

### [RUN_HP_03] Làm WorldSeed là thắng ở mọi depth

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-27)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run depth 2
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite tạo WorldSeed
- **Kết quả mong đợi:** Run = Won ngay, màn hình = Ending rồi RunOver, depth hiển thị = 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_HP_03_WorldSeedWinsAtAnyDepth`
- **Ghi chú:**

### [RUN_SV_01] Không có run lưu

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** SV
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-04 run-based only)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run depth 3 đang chạy
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Reload trang
- **Kết quả mong đợi:** Màn hình = Title, không có nút Continue/Resume, Begin bắt đầu ở depth 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_SV_01_NoRunPersistsAcrossReload`
- **Ghi chú:**

### [RUN_ED_05] Tối đa 6 catalyst

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop) + docs/ATHANOR.md §4
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Giữ 6 catalyst, clear depth
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Quan sát
- **Kết quả mong đợi:** Số catalyst giữ không bao giờ > 6
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUN_ED_05_SixCatalystSlotsMax`
- **Ghi chú:**

### [RUN_ED_06] Event đến mỗi 5 depth

- **Feature:** Luật: vòng lặp run và depth
- **Nhóm:** ED
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 vs docs/ATHANOR.md §4
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Run đi qua depth 1..10
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đếm event ở từng depth
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-01.
  - Nhánh §1: 'một event hoặc không ở mỗi depth'
  - Nhánh §4 (2026-12-04): đúng 1 event ở depth 5 và 10, không có ở các depth khác
- **Câu hỏi cho PO:** Event có ở mọi depth (§1) hay chỉ ở bội số của 5 (§4)?
- **Đề xuất (chờ PO duyệt):** Nhánh §4: đúng 1 event ở depth 5 và 10, không có ở các depth còn lại. (theo Q-01)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `RUN_ED_06_EventEveryFiveDepths`
- **Ghi chú:** Hai đoạn của cùng một doc mâu thuẫn.

## Luật: Ignite, chain, rack

### [RUL_ED_01] Hình học bench 3x3

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (The bench and Ignite)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Bench rỗng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc số lân cận (orthogonal) của tile 0, 1, 4
- **Kết quả mong đợi:** Tile 0 = 2 lân cận, tile 1 = 3, tile 4 = 4; tổng tile = 9, trung tâm = tile 4
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_ED_01_BenchGeometry`
- **Ghi chú:**

### [RUL_ED_02] Hub ở góc tối đa 3 nguyên liệu

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (The bench and Ignite)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Hub ở tile 0, 5 nguyên liệu đặt ở 0,1,3 và đủ cho recipe 5 mục ở nơi khác
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Không có recipe 4 hay 5 mục nào với hub = tile 0; recipe 5 mục chỉ hợp lệ khi hub = tile 4
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_ED_02_CornerHubMaxThreeItems`
- **Ghi chú:**

### [RUL_HP_01] Kết quả tham gia round sau

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Ignite resolves in rounds)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Bench đặt sao cho round 1 tạo kết quả R kề một nguyên liệu mà R cùng nó có recipe
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Số reaction trong một Ignite = 2, kết quả R nằm ở tile hub của round 1 trước khi bị tiêu thụ ở round 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_HP_01_ChainResultReactsNextRound`
- **Ghi chú:** Cần PO nêu 1 chuỗi cụ thể (Q-06).

### [RUL_HP_02] Fizzle cho hint, không nêu tên

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Ignite resolves in rounds)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Hai nguyên liệu kề nhau không có recipe
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Hai tile đều bị tiêu thụ theo luật spent, hint được thêm vào Journal, chuỗi hint không chứa tên bất kỳ nguyên liệu nào
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_HP_02_FizzleGivesHintNeverNamesMaterial`
- **Ghi chú:**

### [RUL_HP_03] Cái gì mất, cái gì về satchel

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (What is spent)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Đặt 1 starter, 1 nguyên liệu tier 1 không phản ứng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Starter quay về satchel, nguyên liệu tier 1 mất khỏi mọi nơi
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_HP_03_SpentRules`
- **Ghi chú:**

### [RUL_ED_03] Rack tối đa 12

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (What is spent)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Rack đã có 12 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite tạo thêm 1 thẻ đứng yên
- **Kết quả mong đợi:** Rack = 12, thẻ yếu nhất bị đẩy ra, nếu bằng nhau thì thẻ cũ nhất
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_ED_03_RackHoldsTwelve`
- **Ghi chú:**

### [RUL_HP_04] Sputter không điểm

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Ignite resolves in rounds)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Hai combo cùng cần 1 nguyên liệu, combo nóng hơn xử lý trước
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Có 1 dòng sputter trong Last Reaction, điểm sputter = 0, discovery sputter = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_HP_04_SputterBeatNoScore`
- **Ghi chú:**

### [RUL_ED_04] Thiếu heat im lặng

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Ignite resolves in rounds)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Hand dựng bằng fixture: Frost Salt (RI 2) tile 3, Moonpetal (RI 4) tile 4; recipe -> Humstone cần minReactivity 10, tổng RI = 6
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Không có reaction, không có Humstone, không có thông báo; hai thẻ vẫn bị tiêu thụ theo luật 'everything laid down is spent'
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_ED_04_HeatShortfallIsSilent`
- **Ghi chú:** Cặp lấy từ content (trả lời Q-06). Dòng 'bị tiêu thụ' là suy ra từ §1 What is spent, cần PO xác nhận cho trường hợp không phản ứng.

### [RUL_SL_01] Không có trạng thái run kẹt

- **Feature:** Luật: Ignite, chain, rack
- **Nhóm:** SL
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** PO mô tả, ngày 2026-12-14
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Chạy 100 seed bằng AutoPlayer
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Chạy hết mỗi run
- **Kết quả mong đợi:** 100/100 run kết thúc ở Won hoặc Lost, 0 run bị treo
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `RUL_SL_01_NoStuckRunStates`
- **Ghi chú:** Có thể dùng RunInvariants sẵn có làm bằng chứng, nhưng expected vẫn lấy từ câu trên.

## Luật: tính điểm

### [SCO_ED_01] Bảng base theo tier

- **Feature:** Luật: tính điểm
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Scoring)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Content hiện tại
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc base của tier 0..12
- **Kết quả mong đợi:** 0, 16, 23, 33, 48, 69, 99, 144, 207, 299, 483, 690, 1500
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SCO_ED_01_TierBaseTable`
- **Ghi chú:**

### [SCO_HP_01] Pair lần đầu trong run x2

- **Feature:** Luật: tính điểm
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Scoring)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Glowmoss tile 3, Bone Ash tile 4, chưa làm Dusk Cap trong run này, không catalyst, không aspect
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Potency của reaction = 16 (base tier 1) x 1 (pair) x 2 (lần đầu) x 1 (round 1) = 32
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SCO_HP_01_FirstTimePairDoubles`
- **Ghi chú:** Dusk Cap là tier 1 (trả lời Q-06). Chưa tính flat bonus vì doc không nêu giá trị.

### [SCO_HP_02] Lần thứ hai trong run không x2

- **Feature:** Luật: tính điểm
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Scoring)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Như SCO_HP_01, đã làm xong Dusk Cap một lần trong run này
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite lại cùng reaction
- **Kết quả mong đợi:** Potency = 16 x 1 x 1 x 1 = 16
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SCO_HP_02_SameReactionAgainNoDouble`
- **Ghi chú:**

### [SCO_ED_02] Combo 5 mục x4

- **Feature:** Luật: tính điểm
- **Nhóm:** ED
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Scoring)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Hub = Moondust ở tile 4; Glowmoss, Sunbloom, Deep Tear, Bone Ash ở tile 1, 3, 5, 7
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** chưa có. Nếu không overheat: 23 (base tier 2 của Primal Bloom) x 4 x 2 (lần đầu) x 1 = 184. Chờ PO chốt Q-22.
- **Câu hỏi cho PO:** Overheat/Surge/Explode ảnh hưởng điểm thế nào?
- **Đề xuất (chờ PO duyệt):** Chờ PO mô tả luật overheat (theo Q-22); 184 chỉ đúng nếu không overheat.
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `SCO_ED_02_FiveItemComboMultiplierFour`
- **Ghi chú:** Tổng RI của năm nguyên liệu = 24, trên heatFloor 10: cơ chế overheat có thể đổi điểm, mà doc không mô tả.

### [SCO_HP_03] Round n nhân n

- **Feature:** Luật: tính điểm
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Scoring)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Chuỗi 3 reaction cùng base 16, pair, đã biết
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite
- **Kết quả mong đợi:** Potency theo thứ tự = 16, 32, 48 (round 1, 2, 3)
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SCO_HP_03_ChainPositionMultiplier`
- **Ghi chú:**

## Luật: Catalyst và Satchel

### [CAT_HP_01] Offer 3 catalyst khác nhau

- **Feature:** Luật: Catalyst và Satchel
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Clear depth 1
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở offer
- **Kết quả mong đợi:** Số thẻ = 3, 3 id khác nhau, không có id nào đang giữ
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CAT_HP_01_OfferHasThreeDistinct`
- **Ghi chú:**

### [CAT_HP_02] Catalyst có hạn

- **Feature:** Luật: Catalyst và Satchel
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-12-04 timed catalysts)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Catalyst có depths = 3 nhặt ở depth 4
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đi qua depth 4, 5, 6, 7
- **Kết quả mong đợi:** Active ở depth 4, 5, 6; slot trống ở đầu depth 7
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CAT_HP_02_TimedCatalystLifecycle`
- **Ghi chú:**

### [CAT_ED_01] Starter có 2 bản

- **Feature:** Luật: Catalyst và Satchel
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (What is spent)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run mới
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đếm bản mỗi starter mở khóa
- **Kết quả mong đợi:** Mỗi starter mở khóa có đúng 2 bản trong satchel
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CAT_ED_01_StartersTwoCopies`
- **Ghi chú:**

### [CAT_ED_02] Pouch cho 1 thẻ mỗi hand

- **Feature:** Luật: Catalyst và Satchel
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (What is spent)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Pouch có 2 thẻ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Mở hand
- **Kết quả mong đợi:** Hand = 6 thẻ (5 + 1 pouch), pouch còn 1
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `CAT_ED_02_PouchCardOnTop`
- **Ghi chú:**

## Luật: Aspect

### [ASP_HP_01] Chỗ xuất hiện offer Aspect

- **Feature:** Luật: Aspect
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Run loop)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run đi qua depth 1..6
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ghi depth có offer aspect
- **Kết quả mong đợi:** Offer ở đầu run, depth 3 và depth 5; không có ở 2, 4, 6
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `ASP_HP_01_AspectOffersAtStartAndDepthsThreeAndFive`
- **Ghi chú:**

### [ASP_ED_01] Cold: khóa 1 tile, +1 trial

- **Feature:** Luật: Aspect
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Aspects)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Chọn Cold ở đầu run
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc trials và tile khả dụng ở depth 1
- **Kết quả mong đợi:** Trials = 5, tile khả dụng = 8
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `ASP_ED_01_ColdGivesExtraTrial`
- **Ghi chú:**

### [ASP_ED_02] Greedy Bench

- **Feature:** Luật: Aspect
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Aspects)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Chọn Greedy Bench
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc redraws và hand ở depth 1
- **Kết quả mong đợi:** Redraws = 1, hand = 6
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `ASP_ED_02_GreedyBenchTradesRedrawForCard`
- **Ghi chú:**

### [ASP_HP_02] Heated +3 RI vượt 10

- **Feature:** Luật: Aspect
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P2
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Chọn Heated, nguyên liệu RI = 9
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc RI hiệu lực
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-15.
  - Nhánh 1: 10 (trần)
  - Nhánh 2: 12
- **Câu hỏi cho PO:** RI có bị chặn ở 10 sau khi cộng không?
- **Đề xuất (chờ PO duyệt):** Heated: RI hiệu lực = min(RI + 3, 13). (theo Q-15)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `ASP_HP_02_HeatedRiCap`
- **Ghi chú:**

### [ASP_HP_03] Volatile 'burns a starter'

- **Feature:** Luật: Aspect
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P2
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Chọn Volatile
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ignite một lần
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-15 về 'burn' (mất 1 bản vĩnh viễn hay chỉ trong hand).
- **Câu hỏi cho PO:** 'Burns a starter' nghĩa chính xác là gì?
- **Đề xuất (chờ PO duyệt):** Chờ PO định nghĩa 'burn' của Volatile (theo Q-15).
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `ASP_HP_03_VolatileBurnsStarter`
- **Ghi chú:**

## Luật: Event (rút và RNG)

### [EVR_ED_01] Lore không lặp liên tiếp

- **Feature:** Luật: Event (rút và RNG)
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Seed làm hai lần rút liên tiếp cùng trúng bảng Lore
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Rút 2 event liên tiếp
- **Kết quả mong đợi:** Hai event khác nhau
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVR_ED_01_LoreNotTwiceInARow`
- **Ghi chú:**

### [EVR_ED_02] BlockTile không bao giờ ở tile 4

- **Feature:** Luật: Event (rút và RNG)
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** 1000 seed
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Rút BlockTile cho từng seed
- **Kết quả mong đợi:** Số lần tile = 4 là 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVR_ED_02_BlockTileNeverCentre`
- **Ghi chú:** 'Góc gấp đôi cạnh' cần dung sai thống kê mà doc không nêu, xem Q-16.

### [EVR_HP_01] Cùng seed cùng event

- **Feature:** Luật: Event (rút và RNG)
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Events)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Seed 11, hai run giống hệt thao tác
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. So chuỗi event
- **Kết quả mong đợi:** Hai chuỗi event bằng nhau
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `EVR_HP_01_SameSeedSameEvents`
- **Ghi chú:**

## Luật: Goal và Profile

### [GLR_HP_01] Goal trả vật phẩm khóa cùng bucket

- **Feature:** Luật: Goal và Profile
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Goal bucket Rare catalyst, còn 3 catalyst Rare khóa
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Hoàn thành goal
- **Kết quả mong đợi:** 1 trong 3 catalyst đó mở khóa, 2 còn khóa
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `GLR_HP_01_GoalPaysRandomLockedFromItsBucket`
- **Ghi chú:**

### [GLR_HP_02] Run thua vẫn tính stat

- **Feature:** Luật: Goal và Profile
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** runsStarted = 0
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Chơi và thua một run ở depth 2
- **Kết quả mong đợi:** runsStarted = 1, depthReached = 2
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `GLR_HP_02_FailedRunCountsToGoals`
- **Ghi chú:**

### [GLR_ED_01] Tổng Journal không tính 3 recipe seed

- **Feature:** Luật: Goal và Profile
- **Nhóm:** ED
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-28)
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Content hiện tại có 88 recipe
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc tổng cho g_journalfull
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-17.
  - Nhánh 1: 85 (88 - 3)
  - Nhánh 2: 84 như ghi trong §4
- **Câu hỏi cho PO:** g_journalfull cần bao nhiêu entry?
- **Đề xuất (chờ PO duyệt):** Nhánh 1: 85. (theo Q-17)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `GLR_ED_01_JournalCountExcludesWorldSeedRecipes`
- **Ghi chú:** §4 ghi 84 nhưng §4 ngày 2026-12-05 nâng lên 88 recipe.

### [GLR_ED_02] Goal không trả hai lần

- **Feature:** Luật: Goal và Profile
- **Nhóm:** ED
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Goal đã hoàn thành và đã trả
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Chơi tiếp, stat vượt target
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-18.
- **Câu hỏi cho PO:** Goal đã trả có trả lại không (rõ ràng là không, nhưng cần xác nhận)?
- **Đề xuất (chờ PO duyệt):** Goal đã hoàn thành không trả thêm vật phẩm, số goal hoàn thành giữ nguyên. (theo Q-18)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `GLR_ED_02_GoalPaysOnlyOnce`
- **Ghi chú:**

### [GLR_WR_01] Content không nạp khi goal nhiều hơn vật phẩm khóa

- **Feature:** Luật: Goal và Profile
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §1 (Goals)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Content giả có 3 goal cùng bucket nhưng 2 vật phẩm khóa
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nạp content
- **Kết quả mong đợi:** Nạp thất bại với lỗi validation, ContentDb = không có
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `GLR_WR_01_ContentRejectedWhenBucketOversubscribed`
- **Ghi chú:**

## Hệ thống: Save và Load

### [SAV_HP_01] Journal và profile qua reload

- **Feature:** Hệ thống: Save và Load
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §1 (Journal persists)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal 5 entry, runsStarted = 3, 1 goal đã xong
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Reload trang
- **Kết quả mong đợi:** Journal = 5 entry, runsStarted = 3, goal đó vẫn xong
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SAV_HP_01_JournalAndProfileSurviveReload`
- **Ghi chú:**

### [SAV_WR_01] Save hỏng

- **Feature:** Hệ thống: Save và Load
- **Nhóm:** WR
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** tools/web/webtest.mjs (C)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal và profile lưu bằng chuỗi hỏng
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Reload
- **Kết quả mong đợi:** Game vào được Title, Journal = rỗng, profile = mới, không exception
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SAV_WR_01_CorruptJournalAndProfileFallBack`
- **Ghi chú:** Nguồn là mô tả check C trong webtest, cần PO xác nhận.

### [SAV_HP_02] Reset progress

- **Feature:** Hệ thống: Save và Load
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** tools/web/webtest.mjs (B)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Journal 5 entry, goal xong 2
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click Reset progress
  2. Click Cancel
  3. Click Reset progress
  4. Click Confirm
- **Kết quả mong đợi:** Sau Cancel: dữ liệu giữ nguyên. Sau Confirm: goal = 0 xong, Journal = 5 entry
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SAV_HP_02_ResetProgressAsksThenErasesGoals`
- **Ghi chú:** Nguồn là mô tả check B trong webtest; doc §1 không nêu Reset progress, xem Q-19.

### [SAV_ED_01] Save cũ thiếu key seed page

- **Feature:** Hệ thống: Save và Load
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P1
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-27)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Profile lưu theo format trước khi có seed page
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nạp save
- **Kết quả mong đợi:** Nạp thành công, seed page = khóa
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SAV_ED_01_OldSaveWithoutSeedKeyLoads`
- **Ghi chú:**

## Hệ thống: Ngôn ngữ EN/VI

### [LOC_ED_01] en.json và vi.json cùng key

- **Feature:** Hệ thống: Ngôn ngữ EN/VI
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P0
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15) + CLAUDE.md Hard rules
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** en.json, vi.json
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. So tập key
- **Kết quả mong đợi:** Tập key bằng nhau, số key chỉ có ở một bên = 0
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `LOC_ED_01_KeyParity`
- **Ghi chú:**

### [LOC_ED_02] Tên vật phẩm giữ tiếng Anh

- **Feature:** Hệ thống: Ngôn ngữ EN/VI
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Language = VI
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Hiển thị tên 'Hearth Glass'
- **Kết quả mong đợi:** Chuỗi hiển thị = 'Hearth Glass'
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `LOC_ED_02_ItemNamesStayEnglishInVi`
- **Ghi chú:**

## Hệ thống: Âm thanh, rung, hiệu ứng

### [SND_HP_01] Tắt tiếng khi tab ẩn

- **Feature:** Hệ thống: Âm thanh, rung, hiệu ứng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Game chạy trong WebGL
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Ẩn tab
  2. Hiện lại
- **Kết quả mong đợi:** AudioMute = true khi ẩn, = false khi hiện
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SND_HP_01_AudioMutesWhenTabHidden`
- **Ghi chú:**

### [SND_ED_01] Không nhạc ở depth 5 và RunOver

- **Feature:** Hệ thống: Âm thanh, rung, hiệu ứng
- **Nhóm:** ED
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30 D7)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Run ở depth 5, rồi RunOver
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Đọc trạng thái nhạc
- **Kết quả mong đợi:** Nhạc = tắt ở cả hai; chỉ Ending có hum
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SND_ED_01_NoMusicAtDepthFiveOrRunOver`
- **Ghi chú:**

### [SND_HP_02] Rung đúng 3 sự kiện

- **Feature:** Hệ thống: Âm thanh, rung, hiệu ứng
- **Nhóm:** HP
- **Mode:** AUTO
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-15, 2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Haptics.Supported = true
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Discovery
  2. Clear depth (Descend)
  3. Run kết thúc
- **Kết quả mong đợi:** Pulse = 20, 40, 60 ms; các thao tác khác = 0 pulse; bắt đầu run = 0 pulse
- **Kết quả thực tế:**
- **Trạng thái chạy:** DRAFT
- **Bằng chứng:** tên test đề xuất `SND_HP_02_HapticsOnlyOnThreeEvents`
- **Ghi chú:**

### [SND_UI_01] Nghe thử cue

- **Feature:** Hệ thống: Âm thanh, rung, hiệu ứng
- **Nhóm:** UI
- **Mode:** MANUAL
- **Ưu tiên:** P2
- **Nguồn:** docs/ATHANOR.md §4 (2026-11-30)
- **Trạng thái nguồn:** ASSUMED
- **Tiền điều kiện:** Build web, Sound effects = 10, Music = 10
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Chơi qua một discovery, descend, thắng, thua
- **Kết quả mong đợi:** NEEDS_HUMAN: mỗi sự kiện có đúng 1 cue, không cue nào cắt méo. Ghi chú nghe thử.
- **Kết quả thực tế:**
- **Trạng thái chạy:** NEEDS_HUMAN
- **Bằng chứng:** tên test đề xuất `SND_UI_01_SoundCuesSoundRight`, screenshot trong `production/qa/evidence/`
- **Ghi chú:**

## Hệ thống: Weekly run và seed code

### [WKL_HP_01] Weekly run

- **Feature:** Hệ thống: Weekly run và seed code
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn trong docs/ATHANOR.md
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Title có mục weekly
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Click mục weekly
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-09.
- **Câu hỏi cho PO:** Weekly run là gì, seed từ đâu, có giới hạn mỗi tuần không?
- **Đề xuất (chờ PO duyệt):** Chấp nhận chú thích trên làm luật, sau khi đưa vào docs/ATHANOR.md. (theo Q-09)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `WKL_HP_01_WeeklyRunRules`
- **Ghi chú:** Repo có WeeklyRun.cs và TitleWeeklyTests nhưng doc không mô tả luật; R3 cấm suy từ code.

### [WKL_HP_02] Seed code

- **Feature:** Hệ thống: Weekly run và seed code
- **Nhóm:** HP
- **Mode:** BLOCKED_DESIGN
- **Ưu tiên:** P1
- **Nguồn:** chưa có nguồn trong docs/ATHANOR.md
- **Trạng thái nguồn:** OPEN
- **Tiền điều kiện:** Một seed code hợp lệ
- **Dữ liệu đầu vào:** không có
- **Các bước:**
  1. Nhập seed code
- **Kết quả mong đợi:** chưa có. Chờ PO chốt Q-09.
- **Câu hỏi cho PO:** Định dạng seed code và hành vi khi nhập sai?
- **Đề xuất (chờ PO duyệt):** Chấp nhận chú thích trên làm luật, sau khi đưa vào docs/ATHANOR.md. (theo Q-09)
- **Kết quả thực tế:**
- **Trạng thái chạy:** BLOCKED_DESIGN
- **Bằng chứng:** tên test đề xuất `WKL_HP_02_SeedCodeRoundTrip`
- **Ghi chú:**

