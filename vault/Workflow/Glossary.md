# Glossary (EN to VI)

Owner: `localizer-vi`. Full rationale and length checks: `docs/ATHANOR.md` §3 and §4. Item names stay English.
Voice: plain modern Vietnamese, "bạn" for the player, short clauses. Font: SVN-Coder's Crux only (no U+2013; NFC).

| EN | VI | Note |
|---|---|---|
| Trial | lượt | "Hết lượt" |
| Potency | dược lực | verb score = "được điểm" |
| Reaction / Reaction Index | phản ứng / Chỉ số Phản ứng | |
| Chain / Combo | chuỗi / combo | |
| Catalyst | xúc tác | names stay English |
| Aspect | đặc tính | COST = GIÁ |
| Redraw | đổi bài | |
| Card | lá | |
| Journal (UI) / the Book (lore) | Sổ tay / Cuốn Sổ | |
| Keeper | Thủ Hầm | |
| Depth | tầng | |
| Run / descent | chuyến | |
| Title (screen) | trang chủ | used in pause: "Về trang chủ" |
| Settings / How to play | Cài đặt / Cách chơi | |
| Tutorial | hướng dẫn | "Bỏ qua hướng dẫn" |
| Pause / Paused / Resume | Tạm dừng / Tạm dừng / Tiếp tục | |
| Vibration | Rung | |
| Camera sway | Lắc camera | Settings toggle; "Rung" stays Vibration (haptics), so no "rung lắc" |
| Quit | Thoát | |
| Watch intro | Xem mở đầu | |
| Play it (tutorial) | Chơi hướng dẫn | |
| Rarities | Thường, Ít gặp, Hiếm, Huyền thoại | shown with stars + tier word |
| Depth intros | see depth.n.intro | no seed or substance named; "gieo hạt" |
| Rotate your device (portrait phone layer) | Hãy xoay thiết bị / Xoay điện thoại sang ngang để chơi. | ui.rotate.*; shown by the WebGL template, not Lang; web-release-engineer copies the strings |
| Epic / Mythic (journal bands) | Sử thi / Thần thoại | ui.journal.band.*; Legendary stays Huyền thoại; rarity.epic/mythic keys do not exist yet |
| Starters (journal band) | Khởi đầu | |
| Seed / Worldseed (planted) | hạt (giống) | tab HẠT GIỐNG, "Hạt đã gieo", "Gieo hạt"; one root "hạt" everywhere |
| Journal Prev / Next buttons | LÙI / TỚI | 34 px button, 30 px interior; TRƯỚC (32 px) did not fit |
| Sound effects / Music (Settings rows) | Âm thanh / Nhạc | ui.settings.sfx / .music; sfx 8 chars, 48 px of the ~106 px label slot (labelX 188 to cellX 300). Alternative that also fits: "Hiệu ứng âm thanh" (102 px, tight). Keys `.sound`, `.ambience` ("Âm nền") exist but no view uses them |
| Effects (Settings row) | Hiệu ứng | ui.settings.effects (D09); depth effects on/off; sfx stays "Âm thanh", so no clash |
| Run code | Mã chuyến | ui.run.code (D07) |
| Run of the week / Play it (weekly) | Chuyến của tuần / Chơi chuyến này | ui.title.weekly_* (D08) |
| Level (title progress) | CẤP | ui.title.progress (D08) |
| Leave (pause, keeps the run) | Rời đi | ui.pause.* (D06) |
