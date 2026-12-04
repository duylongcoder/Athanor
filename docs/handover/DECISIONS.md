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

## D07 (2026-12-03): Mã chuyến (seed chia sẻ) mang cả seed lẫn bộ mở khoá
- **Bối cảnh:** định hướng yêu cầu seed chia sẻ được (kiểu Balatro). Một run phụ thuộc 3 thứ ngoài lựa chọn của người chơi: seed, bộ mở khoá (catalyst và starter nào được xuất hiện) và Journal (Hint, Discovery). Nếu mã chỉ chứa seed, người khác với bộ mở khoá khác sẽ nhận một run khác.
- **Phương án:** (a) mã = seed, run theo mã dùng bộ mở khoá của người nhận; (b) mã = seed, run theo mã luôn mở tất cả; (c) mã = seed + mask các món khoá được (22 món hiện tại).
- **Chọn:** (c). Cùng mã cho cùng run với mọi người, và mã của chính run đang chơi tái tạo đúng run đó. Mã gồm 12 ký tự Crockford base32 (`XXXX-XXXX-XXXX`), ký tự cuối là CRC-5 (x^5+x^2+1) trộn dấu vết danh sách món khoá được, nên mọi lỗi gõ sai 1 ký tự đều bị từ chối, và mã của bản nội dung khác gần như luôn bị từ chối. Đọc mã không phân biệt hoa thường, bỏ qua `-` và dấu cách, O đọc là 0, I/L đọc là 1.
- **Journal:** không đưa vào mã. Kiến thức người chơi là một phần lối chơi (giống kỹ năng), nhưng **không lần rút ngẫu nhiên nào được phụ thuộc Journal** (H7 mở rộng, sửa Hint ở commit `4e8734ca`).
- **Tên gọi:** "Run code / Mã chuyến" chứ không phải "Seed", vì trong game "seed" là vật phẩm cuối (World Seed). Tham số URL vẫn là `?seed=`.
- **Hiển thị:** chân hộp thoại pause (căn giữa) và dòng dưới khung màn tổng kết. Không hiện trong tutorial, sandbox và run do tutorial bàn giao (lượt chia đầu theo kịch bản, mã không tái tạo được).
- **Chơi theo mã:** `?seed=<mã>` được dùng một lần mỗi lần tải trang, cho run mới đầu tiên không phải tutorial. Nếu đang có run lưu dở, hộp "Chuyến đi đang dở" vẫn hỏi trước; chọn Chuyến mới mới dùng mã (không ghi đè run đang dở). Mã sai chỉ ghi cảnh báo trong log và chơi run mới bình thường (rủi ro: người chơi không thấy báo lỗi trên màn hình). Run theo mã vẫn tính goal và Journal như run thường.
- **Đảo ngược:** bỏ `RunCode` trong `GameManager`, `PauseMenu.RunCode`, `RunOverView.ShowCode` và `RunManager.TakePageCode`; `SeedCode` có thể giữ lại.

## D08 (2026-12-03): "Mở khoá theo cấp" = cấp từ goal; "event xoay vòng" = Chuyến của tuần
- **Bối cảnh:** định hướng nêu "unlock by level, rotating events" (Balatro, 9 Kings). Dự án đã có 22 goal (thành tích), mỗi goal mở 1 món theo độ hiếm; tài liệu dự án không có thiết kế nào về cấp hay xoay vòng.
- **Cấp, các phương án:** (a) hệ XP mới, lên cấp mở món theo thứ tự cố định; (b) cấp = 1 + số goal đã xong, mỗi lần lên cấp chính là một goal và mở đúng món của goal đó.
- **Chọn (b).** Không phải cân bằng lại từng món (đúng định hướng "luật cứng, không cân bằng từng món"), không đổi save, đảo ngược dễ. `Profile.Level`; dòng tiến độ ở title hiện "LEVEL n / CẤP n".
- **Event xoay vòng, các phương án:** (a) xoay bể event trong run theo tuần (đổi trọng số); (b) mỗi run một "điềm" khác nhau; (c) Chuyến của tuần: mỗi thứ Hai 00:00 UTC có một run mới, giống nhau cho mọi người, chơi offline theo đồng hồ máy.
- **Chọn (c).** (a) làm cùng mã chuyến ra run khác nhau theo tuần (phá D07, phải nhét tuần vào mã và save) và đổi cân bằng event; (b) không thật sự "xoay vòng". (c) không đụng RNG, cân bằng hay save; tái dùng mã chuyến (D07). Run của tuần dùng bộ mở khoá Fresh, để không ai gặp món chưa mở.
- **Cách hỏi:** khi bấm Begin, mỗi tuần hỏi 1 lần (chỉ khi đã qua tutorial và không có run lưu dở), bằng hộp 2 nút sẵn có: [Chuyến mới] (trái) / [Chơi chuyến này] (phải). Tuần đã hỏi được lưu ở PlayerPrefs `athanor.week.v1`. Có hook `[title] ask weekly` / `[title] ask resume` để kiểm tra web nhận ra hộp hỏi.
- **Đồng hồ:** `GameClock.UtcNow` thay được; test cố định ngày (`PrefsSnapshot.Today`), không dùng giờ thật (lint UL104).
- **Rủi ro:** đổi giờ máy là chơi được tuần khác (chấp nhận: game offline, không có bảng xếp hạng).
- **Đảo ngược:** bỏ khối hỏi tuần trong `ShowTitle` và `TitleChoice.Weekly`; `WeeklyRun` có thể giữ. Cấp: bỏ `{level}` khỏi `ui.title.progress`.

## D09 (2026-12-03): Một công tắc "Hiệu ứng" cho mọi hiệu ứng tầng
- **Bối cảnh:** B26 (G3 carry-over) cần công tắc giảm hiệu ứng (tilt-shift, fog). Code đã có `DepthSwitch.Set(on)`: đổi sprite mềm (tilt-shift) sang sắc nét, tắt các object/behaviour hiệu ứng (fog, bụi), làm cửa sổ hết mờ; trước đây chỉ phím dev F8 gọi được, và không lưu.
- **Phương án:** (a) 2 công tắc riêng tilt-shift và fog; (b) 1 công tắc "Hiệu ứng" gọi `DepthSwitch.Set`; (c) thanh mức 0–2.
- **Chọn (b).** Tái dùng đúng đường đã kiểm (không thêm hiệu ứng mới cần cân), một dòng Settings như "Lắc camera", ít chuỗi phải dịch. Mặc định Bật; save cũ không có trường thì giữ Bật. `GameManager.Update` chỉ áp khi giá trị khác (khung đứng yên không làm gì); F8 giờ đổi chính setting.
- **Hiển thị:** dòng "Effects / Hiệu ứng" dưới "Camera sway", tạo lúc chạy bằng bản sao dòng Camera sway (như dòng Dev mode), prefab không đổi. Golden mới `title.settings.end` (cuộn xuống cuối).
- **Đảo ngược:** bỏ `Settings.effects`, dòng `RowFx` trong `TitleView` và khối áp trong `GameManager.Update`; F8 về lại gọi thẳng `DepthSwitch.Set`.

## D10 (2026-12-03): Ending theo từng seed chỉ đổi dòng 2; 4 vật liệu cụt là "đích điểm" có chủ đích
- **Bối cảnh:** ATHANOR.md §7 mục 1 còn treo: dòng ending theo seed, `story.ending.1`/`.3` có dùng chung không, 4 vật liệu cụt (`thunder_heart`, `ossuary_crown`, `storm_philter` tier 11, `copper_sun` tier 10). Đã quyết từ trước (owner 2026-11-27): 3 WorldSeed, thắng ngay ở mọi depth, trang seed trong Journal. Bản đề xuất endings của lore-writer (2026-11-16, `docs/devlogs/phase-5-endings-lore.md`, đã xoá ở `51042948`) khuyến nghị Q3(a) và Q8(a).
- **Dòng ending, phương án:** (a) 3 dòng riêng cho mỗi seed; (b) dòng 1 và 3 dùng chung, dòng 2 riêng; (c) giữ chung cả 3.
- **Chọn (b)**, đúng khuyến nghị Q3(a): mỗi ending ngang giá trị, khác ở màu, icon và dòng 2. Câu tiếng Anh lấy nguyên câu mẫu của lore-writer (không nêu tên chất, không giải thích công thức, ≤ 48 ký tự); tiếng Việt viết theo giọng các dòng hiện có. Key `story.ending.2.<seed id>`; seed không có dòng riêng (ultimate của fixture) dùng `story.ending.2`. `SimpleCutscene.EndingLines`, test `EndingLinesTests`.
- **Vật liệu cụt, phương án:** (a) giữ là đích điểm; (b) ghép thành seed thứ 4, 5; (c) dùng làm bộ điều chỉnh ending (luật ẩn).
- **Chọn (a)**, đúng khuyến nghị Q8(a): vẫn là khám phá và một lần Ignite điểm lớn, không phải đường tới seed; (b) cần content, icon, cân bằng mới (ngoài phạm vi, giữ làm ứng viên); (c) là luật người chơi không thấy, trái "luật cứng, đọc được". `ContentTests.EveryDiscovery_ExceptKnownDeadEnds_IsUsedOrIsAWorldSeed` giữ đúng 4 món này và kiểm mỗi món vẫn có công thức tạo ra.
- **Không làm:** tên riêng cho từng seed trên màn hình (Q9) giữ như hiện có trong content; vết tích sau ending (Q10) không làm.
- **Đảo ngược:** xoá 3 key `story.ending.2.worldseed_*` (en + vi): ending quay lại dòng chung. Vật liệu cụt: thêm công thức dùng chúng, rồi bỏ khỏi danh sách trong `ContentTests`.

## D11 (2026-12-03): G3 khép lại; `LineBox` không mở rộng khi chưa có mock
- **Bối cảnh:** B27 = phần G3 còn treo ở ATHANOR.md §7 mục 3: art intro 7 cảnh, dùng `LineBox` rộng hơn, rà tiếng Việt, công tắc giảm hiệu ứng (đã xong ở B26, D09).
- **Art intro:** đã có đủ 7 khung (`cellar_stair` + 6 `intro_*` ở `Assets/Art/Background`, sinh bởi `tools/art/export-intro.mjs`), `IntroPanels.All` dùng cả 7, có `IntroPanelTests` và `IntroTests`. Không cần làm thêm.
- **Rà tiếng Việt:** quét toàn bộ `vi.json` theo glossary (NFC, không gạch U+2013, thuật ngữ). Chỉ một chỗ lệch: `story.ending.1` "hạt mầm", mà glossary quy định gốc "hạt" ở mọi nơi, và §4 chỉ giữ "hạt mầm" tới khi làm lại ending (đã làm ở D10). Sửa thành "hạt giống". Glossary thêm các thuật ngữ mới: Hiệu ứng, Mã chuyến, Chuyến của tuần, CẤP, Rời đi. Phủ glyph Crux đã có test (`LocTests.ViJsonCharacters_AllInCruxAtlas_NoneMissing`).
- **`LineBox`, phương án:** (a) bật cho mọi banner Crux tiếng Việt cỡ lớn; (b) giữ như hiện có (chỉ tên tầng ở Descent, khớp mock SPEC (f)), để lệch 2–7 px là khoảng hở đã chấp nhận (§7 mục 6).
- **Chọn (b).** `LineBox` canh theo mock; các banner khác không có mock để so, đổi là đoán bằng mắt và làm lệch golden. Việc này nằm trong checklist kiểm tay của owner (xem banner tiếng Việt ở tổng kết, ending, Descent).
- **Đảo ngược:** "hạt mầm" lại ở `story.ending.1`; `LineBox` bật trên label nào cũng chỉ là 1 cờ serialized.

## D12 (2026-12-03): Release 2 (B20–B23) để BLOCKED, kèm đề xuất cho owner
- **Bối cảnh:** owner đã quyết (2026-11-27): thắng bằng WorldSeed ở mọi depth, tới depth 100 mà chưa có seed thì thua, bench 5×5 từ depth 11, camera top-down khi chọn nguyên liệu, tên depth 6–100 do lore-writer viết, checkpoint 10/30/60 thuộc Release 2. Chưa có: đường mục tiêu depth 6–100 (plan Release 1 ghi rõ "100-depth score curve" là ngoài phạm vi), luật checkpoint, cách rải event.
- **Vì sao chặn:**
  - Mục tiêu hiện tại ×5 mỗi depth (300 … 37.500). Kéo dài thì 300·5^(d−1) tràn `long` từ depth 25, nên phải thiết kế đường mới.
  - Đường đó đặt trên đường dược lực và cách rải tier, mà owner đang hỏi ý người khác để chỉnh (ATHANOR.md §4 2026-11-28, §7 mục 13).
  - Tự đặt đường bây giờ là quyết hộ phần owner đã giữ lại, và một lần chỉnh dược lực sau đó sẽ làm nó sai.
  - Luật checkpoint (được gì, mất gì, có lưu không) chưa có ở đâu.
  - Bench 5×5 và camera top-down cần art mới và cần xem trên máy thật (cảm giác).
- **Phương án đã cân:** (a) làm hết bằng giả định; (b) chỉ làm phần luật với đường tạm; (c) BLOCKED, ghi đề xuất.
- **Chọn (c).** (a) và (b) đều cố định cân bằng của chế độ dài trước khi đường dược lực được chốt, và đụng 64 chỗ dùng `TileCount`/`Centre` trong 13 file của bản đã ổn định. Trụ cột "phiên ngắn và dài, dừng bất kỳ lúc nào" đã có đường chạy nhờ lưu run (B11); phiên dài thật sự chờ Release 2.
- **Đề xuất cho owner (để mở khoá nhanh):**
  1. **Đường mục tiêu:** giữ ×5 tới depth 5. Từ depth 6 tăng chậm dần, `target(d) = target(5) · g^(d−5)` với g khoảng 1,15–1,3 trong `GameRules` (không viết trong code). Chọn g bằng `balance-matrix` mở rộng: bot thông thạo tới được depth 30 trong khoảng 50% số seed, depth 60 trong khoảng 15%.
  2. **Checkpoint 10/30/60:** tới đó thì chuyến được ghi mốc (`Profile`); chuyến sau có thể bắt đầu từ mốc cao nhất đã tới, với bộ mở khoá lúc đó. Hộp 2 nút giống Chuyến của tuần: [Từ đầu] / [Từ tầng n]. Run bắt đầu từ mốc không tính goal "thắng ở depth 1".
  3. **Bench 5×5:** đổi `TileCount`/`Centre` thành giá trị theo depth trong `RunState` (test trước), sau đó tới view. Art cần ô 5×5 và khung mới.
  4. **Event:** thêm `minDepth`/`maxDepth` 1–100 cho event; event hiện có tầng 1–5 trải theo tỉ lệ ra 1–100 (tầng 5 thành 60–100); có test "mọi depth có pool hợp lệ".
  5. **Tên depth 6–100:** lore-writer viết pool 95 tên (en), localizer-vi dịch, owner duyệt như 9 dòng intro.
- **Đảo ngược / mở khoá:** owner chốt đường dược lực (§7 mục 13) và trả lời 1–2 ở trên, rồi mở B20 → B23 theo thứ tự phụ thuộc.

## D13 (2026-12-03): release build vượt trần 24,549 B; không nâng trần, không đổi art; B31 BLOCKED phần dung lượng
- **Bối cảnh:** B31 đo release build: Build/ + `index.html` = **14,024,549 B**, trần 14,000,000 B (ATHANOR.md §6). Lần đo trước 13,786,984 B (2026-12-01). Phần tăng +233,440 B ở `web.data` (texture), wasm chỉ +4,125 B. Nguồn là commit `b074c95d` của owner (4 sheet FX vẽ lại, 7 khung intro), sau lần đo kia. Thiết lập import đã gọn (không mip, không readable, không trùng atlas). Chi tiết: `production/qa/evidence/b31-balance/SUMMARY.md`.
- **Phương án:**
  - (a) nâng trần, như owner đã làm cho âm thanh ngày 2026-12-01 (vd. 14,250,000 B);
  - (b) nén 2 sheet FX lớn nhất (`implosion`, `holy-pillar`) cho WebGL, bỏ ghi đè RGBA32: tiết kiệm nhiều nhất, nhưng mất màu trên viền glow pixel art (phải xem bằng mắt);
  - (c) Brotli thay Gzip: nhỏ hơn khoảng 15–20%, nhưng host phải gửi `Content-Encoding: br`, trái lựa chọn "host tĩnh nào cũng chạy" ở §6;
  - (d) cắt nhạc (7 bài × 20 s), mà owner đã chốt giữ.
- **Chọn: không tự làm cách nào.** (a) là nới một check để qua (CLAUDE.md: "never weaken a check"); (b) và (d) đổi cái người chơi thấy/nghe mà owner đã chốt; (c) đổi yêu cầu hosting. Cả 4 là quyết định của owner. Phần balance của B31 đã xong (số ở SUMMARY.md); phần dung lượng để BLOCKED.
- **Khuyến nghị:** (a) với trần mới 14,250,000 B (dư ~225 KB), ghi lý do "VFX và intro 2026-12-01" ở §4; nếu muốn giữ trần, thử (b) trên riêng `implosion` (sheet tăng nhiều nhất, 69 KB → 339 KB PNG) và so ảnh trước/sau.
- **Đảo ngược / mở khoá:** owner chọn; với (a) sửa con số ở ATHANOR.md §6 và §4; với (b) đổi ghi đè WebGL trong `.meta` qua Editor rồi build lại và đo.

## D14 (2026-12-03): bản phát hành đầu tiên có số là 0.5.0
- **Bối cảnh:** B30. `project.yaml` ghi 0.4.0, `bundleVersion` của player là 1.0 (giá trị mặc định của Unity, chưa ai đặt), `CHANGELOG.md` chỉ có mục nháp Phase 5a chưa từng phát hành. ATHANOR.md §6 ghi "owner đặt version"; bàn giao giao B30 cho tôi.
- **Phương án:** (a) 1.0.0, theo `bundleVersion`; (b) 0.5.0, bước tiếp theo sau 0.4.0; (c) giữ 0.4.0 và chỉ đặt `bundleVersion`.
- **Chọn (b).** Release 2 (chế độ dài, B20–B23) chưa làm và build đang vượt trần (D13), nên chưa phải 1.0. 0.4.0 đã là con số của bản trước các tính năng lưu run, mã chuyến, chuyến của tuần. Mục Phase 5a gộp vào 0.5.0 (giữ nguyên nội dung, đổi tiêu đề) vì nó chưa từng phát hành riêng. Dòng dung lượng trong changelog ghi số đo thật (13.4 MiB), đúng cả khi owner chọn nâng trần ở D13. Chưa tạo tag (tag và push là việc của owner).
- **Đảo ngược:** đổi lại `project.yaml` `project.version` và `PlayerSettings.bundleVersion` (qua Editor, Project Settings > Player > Version), đổi tiêu đề mục trong `CHANGELOG.md`.

## D15 (2026-12-03): evidence web của B32 chỉ đưa ảnh tiêu biểu vào git
- **Bối cảnh:** 5 web check của B32 sinh khoảng 65 MB ảnh (webtest 129, autoplay 40, descents và các check khác). Cả thư mục `production/qa/evidence` trong git hiện khoảng 21 MB. Luật bằng chứng: ảnh phải "giữ lại" (còn trên đĩa khi đóng việc).
- **Phương án:** (a) commit hết; (b) commit một bộ chọn lọc, phần còn lại giữ trên đĩa và bỏ qua bằng `.gitignore` riêng của thư mục; (c) không commit ảnh nào.
- **Chọn (b).** (a) làm repo nặng gấp 4 vì ảnh chạy lại được bất cứ lúc nào bằng lệnh trong `SUMMARY.md`; (c) không để lại gì cho người review trên máy khác. 23 ảnh (title, tutorial, settings, pause en/vi, quit, resume, tổng kết trước/sau sửa, descent, HD2D) cùng mọi `console.txt`/`report.json` vào git.
- **Đảo ngược:** xoá `production/qa/evidence/b32-web/.gitignore` rồi `git add` thư mục đó.

---

# Giai đoạn 2 (2026-12-03)

## D16 (2026-12-03): mục 4 của bản bàn giao giai đoạn 2 để trống, nên mọi mục được tự quyết theo mục 2
- **Bối cảnh:** các ô quyết định của owner (D12, D13, B34, D14, kết quả kiểm tay, golden) vẫn là chỗ giữ chỗ `⟦…⟧`. Bản bàn giao quy định: ô trống thì chọn phương án gần định hướng nhất và ghi lại ở đây. D12, D13, D14 vì vậy là **"tự quyết (giai đoạn 2)"**, không phải "owner đã chốt".
- **Điểm xuất phát:** `f7e148f0` không nằm trên `feature/phase7-unity-conversion` mà ở `origin/feature/handover-completion` (đã push, trái với ghi chú "chưa push"). Đã tạo nhánh local theo dõi nhánh đó; cây sạch.
- **Máy:** giai đoạn 2 chạy trên máy Mac của owner (Metal, Apple). Baseline: EditMode 925/934, 9 lỗi đều là golden chung chưa ghi lại sau giai đoạn 1; PlayMode 25/25. Golden chung đã được ghi lại trên máy này (mục 8 của checklist, `caaa04b1`), xem từng ảnh; EditMode 934/934.
- **Đảo ngược:** owner điền mục 4 và chỉ ra quyết định nào cần làm lại.

## D13 (cập nhật, tự quyết giai đoạn 2): không nâng trần; con số vượt trần là do đo khác máy
- **Phát hiện:** release build trên máy owner = **13.800.621 B** (data 6.293.835, wasm 7.376.888, framework 74.558, loader 48.779, index 6.561), dưới trần 14.000.000 B **199.379 B**. Mốc 13.786.984 B (2026-12-01, sound sign-off) cũng đo trên máy này: `b074c95d` chỉ thêm +8.777 B data, không phải +233.440 B. Con số 14.024.549 B của giai đoạn 1 đo trên Linux, và chênh với Mac (+224.663 B data) là khác biệt theo nền tảng build, không phải do thay đổi nội dung. Build report Mac xác nhận texture đã import bản mới (`holy-pillar` 1536×1380, 8,1 MB thô).
- **Đã thử để giảm (giữ nguyên hành vi):** tắt `alphaIsTransparency` trên 245 texture lọc Point (mọi shader nhân alpha, không lấy mẫu lân cận nên không đổi hình). Build ra giống từng byte, không lợi gì, đã hoàn tác. Code đã ở mức tối đa (OptimizeSize, stripping High, DiskSizeLTO). Texture logo splash (2,7 MB thô) là của engine, splash đã tắt.
- **Chọn:** giữ trần 14.000.000 B; đo trên máy tham chiếu (máy owner, nơi trần được đặt và đo các lần trước). B31 DONE.
- **Rủi ro:** job `release-gate` của CI chạy trên Linux có thể đo lớn hơn khoảng 225 KB, tức vượt trần. Nếu job đó đỏ khi gắn tag, owner chọn: đo cổng trên Mac, hoặc nâng trần riêng cho Linux kèm lý do, hoặc nén FX (D13 cũ, phương án b).
- **Đo lại 2026-12-04 với Release 2 (0.6.0):** **13.808.834 B** (data 6.300.275, wasm 7.378.661), +8.213 B so với 13.800.621 B (95 tên tầng, chuỗi checkpoint, code mốc), còn 191.166 B dưới trần.
- **Đảo ngược:** như D13 cũ.

## D17 (tự quyết giai đoạn 2): tay 8 lá, lá sau che chữ của lá trước (B34)
- **Phân tích:** lá đứng sau đã che phần chữ lá trước ở mép phải (thứ tự vẽ đúng). Lỗi thật: chữ của lá được trượt sang trái tới mép lá `−1 px` để vừa phần đang lộ, nên chữ nằm đè lên lá kế bên trái (lá này vẽ trên lá kia). Tái hiện bằng golden mới `bench.hand8`.
- **Phương án:** (a) chữ nhỏ hơn (font pixel chỉ đẹp ở cỡ gốc); (b) xếp 2 hàng (không có chỗ dọc); (c) rút gọn tên (mất thông tin, phải dịch lại); (d) chữ dừng trong viền lá, phần dài hơn bị lá sau che; trỏ hoặc chọn lá thì lá lên trước và hiện đủ (đã có sẵn).
- **Chọn (d):** sửa 1 dòng, không đổi asset hay chuỗi, đúng tiêu chí B34. `CardView.TextInset = 2`. Test `HandFanTests` (tay 6/7/8, en/vi) đỏ 4/6 trước khi sửa.
- **Đảo ngược:** đổi lại `Mathf.Floor(W/2 − TextInset − widest/2)` thành `W/2 + 1 − widest/2` trong `CardView.Fan`.

## D14 (cập nhật, tự quyết giai đoạn 2): 0.6.0 khi Release 2 vào; 1.0.0 khi owner xong H01–H04
- **Chọn:** giữ 0.5.0 trong lúc làm; khi B20–B23 xong thì lên **0.6.0** (thêm tính năng, chưa qua playtest thật). 1.0.0 khi owner đã nghe duyệt âm thanh (H01), playtest trên thiết bị (H02), xem trong Editor (H03) và đăng trang (H04).
- **Đảo ngược:** đổi `project.yaml`, `bundleVersion`, mục `CHANGELOG.md`.

## D18 (tự quyết giai đoạn 2): Release 2, chế độ dài tới depth 100
Theo các đề xuất ở D12 (owner đã quyết từ 2026-11-27: thắng bằng WorldSeed ở mọi depth, depth 100 chưa có seed thì thua, bench 5×5 từ depth 11, camera nhìn thẳng xuống khi chọn nguyên liệu, tên tầng 6–100 do lore-writer viết, checkpoint 10/30/60). Phần chưa có thiết kế được chọn như sau.
1. **Độ sâu và mục tiêu (B20):** `GameRules.depthNames` đủ 100 tên nên `FinalDepth` = 100. `depthTargets` giữ 4 số của 4 tầng đầu (300, 1500, 7500, 37500); từ depth 5 trở đi mỗi tầng ×`GameRules.targetGrowth` = **1.05** (số nguyên, làm tròn xuống, bão hoà trong `long`; hard rule H10: mục tiêu tăng ngặt, nằm trong `long`, tầng cuối là 0). Depth 5 = 39.375, depth 30 ≈ 134 nghìn, depth 60 ≈ 576 nghìn. Depth 100 là tầng cuối: không mục tiêu, `trialsFinalDepth` lượt. Chọn bằng report `depths` (`BalanceReports.RunBatch -report depths`, biến `ATHANOR_TARGETS`, `ATHANOR_GROWTH`, `ATHANOR_SEEDS`), xem D20 vì sao không đạt đề xuất "depth 30 khoảng 50%".
2. **Catalyst tối đa 6 (hard rule H9):** HUD có 6 ô (4 từ qua tầng, 2 từ shrine). `GameRules.catalystSlots` = 6. Giữ đủ 6 thì sau khi qua tầng không mời chọn nữa (đường "offer rỗng" có sẵn), và quà catalyst của event không cho gì (như khi pool rỗng, code sẵn có). Test: `RunStateTests.ChooseCatalyst_AllSlotsHeld_LaterDepthsOfferNoCatalyst`, `Phase3Tests.Event_CatalystGift_WithEverySlotHeld_GivesNothing`, `RunInvariants` H9. Phương án đổi (bỏ món cũ lấy món mới) cần màn mới, để owner quyết sau.
3. **Tên tầng 6–100:** 95 tên (en + vi), mỗi tầng một tên cố định theo số tầng (dễ nhớ, chia sẻ được), viết theo giọng §8. Không có dòng intro riêng (code sẵn: chỉ 5 tầng đầu có).
4. **Event (B23):** event hiện có `maxDepth` 5 được mở tới 100; event chỉ dành cho tầng đầu (`maxDepth` 2–4) giữ nguyên. Test: mọi depth 1–100 có ít nhất 1 event lấy được.
5. **Checkpoint 10/30/60 (B21):** lúc bắt đầu depth 10, 30, 60 (sau chọn catalyst), run được chụp làm mốc: bản `RunSave` (seed + bộ mở khoá + Journal đầu + danh sách nước đi) lưu riêng trong `Save`. Giữ mốc sâu nhất từng tới (bằng nhau thì lấy mới hơn). Bấm Begin khi có mốc (sau các hộp "chuyến dở" và "chuyến của tuần") thì hỏi bằng hộp 2 nút sẵn có: [Từ đầu] / [Từ tầng n]. Chọn mốc thì run phát lại tới đó (cùng catalyst, aspect, event như lúc tới mốc); kiến thức Journal là của người chơi. Không có mốc cho tutorial, sandbox, và run do tutorial bàn giao. Mốc hỏng (content đổi) thì bị bỏ, kèm cảnh báo trong log, như save run.
6. **Bench 5×5 và camera (B22):** làm sau cùng. Luật trước (kích thước bench theo depth trong `Gameplay`, test trước), rồi tới view.
- **Đảo ngược:** `depthNames` về 5 tên và bỏ `targetGrowth` thì run về 5 tầng; bỏ khối mốc trong `ShowTitle`.

## D19 (tự quyết giai đoạn 2): B22 (bench 5×5 và camera nhìn xuống) để BLOCKED; run dài chơi trên 3×3
- **Bối cảnh:** bench là một lưới 3×3 vẽ sẵn trên mặt bàn 3D phối cảnh của sân khấu HD-2D (`Bench.prefab` có 9 `TileView`, minimap aspect 9 ô ở `CatalystChoiceView`, `SimpleCutscene` đặt theo 3×3). Luật dùng `Bench.Size/TileCount/Centre` là hằng số ở khoảng 70 chỗ trong 14 file.
- **Vì sao chặn:** phần luật làm được (bench theo depth, đổi chỉ số ô aspect (r,c) → (r+1,c+1) khi lên 5×5, test trước). Nhưng thiếu view thì luật 25 ô chạy trên view 9 ô sẽ làm hỏng game từ depth 11. Viết luật mà để tắt là code chết. View cần (1) art mặt bàn 5×5 trong sân khấu phối cảnh (pixel-artist, `tools/art`), (2) camera nhìn thẳng xuống khi đang chọn nguyên liệu, quay lại góc nghiêng trước khi Ignite chạy. Cả hai là chuyện cảm giác, owner đã giữ quyền quyết (2026-11-27), CLI không đánh giá được.
- **Chọn:** B22 BLOCKED. Run dài vẫn trọn vẹn trên 3×3 (B20, B21, B23 không phụ thuộc 5×5). Tên tầng 11 "The Wide Bench / Bàn Rộng" giữ lại cho lúc có 5×5.
- **Brief để mở khoá:** (1) pixel-artist: mặt bàn 5×5 cùng phối cảnh, ô nhỏ hơn hoặc mặt bàn rộng hơn, ảnh mock trên `Main`; (2) owner duyệt mock và cảm giác camera; (3) rules-engineer: `Bench` có `Size` theo `RunState` (từ `GameRules.wideBenchDepth` = 11), `BenchRules` cấp mảng theo kích thước, đổi chỉ số aspect, `RunInvariants` dùng kích thước của run, test trước; (4) unity-gameplay-engineer: 25 `TileView`, camera nhìn xuống qua `Motion`, golden mới.

## D20 (tự quyết giai đoạn 2): tỷ lệ thắng 60–70% của owner thắng đề xuất độ sâu của D12; đường cong giữ dốc đầu như cũ
- **Bối cảnh:** D12 đề xuất bot thông thạo (không có công thức WorldSeed) tới depth 30 khoảng 50%, depth 60 khoảng 15%. Owner đã chốt tỷ lệ thắng của profile mới là 60–70% (test `Phase3Tests.InformedPlayer_FreshProfile_WithAspectsAndEvents_WinsSixInTen`, `RunStateTests.InformedPlayer_Over40Seeds_WinsMostSeeds`). Thắng bằng WorldSeed ở mọi depth, nên càng nhiều tầng sống được thì bot càng chắc làm ra seed.
- **Số đo** (report `depths`, 60–100 seed; "full" = profile đủ, aspects + events, không có công thức seed; "thắng" = có công thức seed, profile mới, aspects + events):

  | Mục tiêu đầu | g | full tới 30 / 60 | thắng |
  |---|---|---|---|
  | 300, 1500 | 1.08 | 53% / 15% | 95% (57/60) |
  | 300, 1500, 3000 | 1.08 | 23% / 1% | 93% |
  | 300, 1500, 3000 | 1.12 | 5% / 0% | 88% |
  | 300, 1500, 7500 | 1.03 | 5% / 5% | 85% |
  | 300, 1500, 7500, 37500 | 1.02 hoặc 1.05 | 0% / 0% (fresh tới 5: 5%) | **71%** (không profile 75%) |
- **Chọn:** giữ 4 mục tiêu cũ, `targetGrowth` 1.05 (g không đổi tỷ lệ thắng; 1.05 để tầng sâu vẫn còn thử thách cho người chơi giỏi hơn bot). Không nới test tỷ lệ thắng (luật "không làm yếu check"). Hệ quả: chế độ dài là cho người chơi chọn không trồng seed và build đủ mạnh qua 37.500 ở depth 4; bot thì gần như không qua depth 5 nếu không có seed.
- **Owner cần quyết:** muốn run dài phổ biến hơn thì phải chọn một trong ba: (a) nới mục tiêu thắng 60–70% cho run dài, (b) thêm content cho tầng sâu (công thức/catalyst mạnh dần theo depth) rồi đo lại, (c) khoá công thức WorldSeed tới một depth nào đó. Report `depths` đo được cả ba.
- **Đảo ngược:** đổi `depthTargets`/`targetGrowth` trong `GameRules.asset`, chạy `-report depths` và hai test tỷ lệ thắng.
- **Bằng chứng:** `production/qa/evidence/r2-balance/SUMMARY.md` (bảng đủ, 6 report so với B31, dung lượng 13.808.834 B).

