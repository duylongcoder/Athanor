---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/UiKit.cs
tags: [code/editor, kind/class]
aliases: []
---

# UiKit

`public static class UiKit`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/UiKit.cs:14-213`

> Puts parts of the shared UI kit into a prefab from an Editor tool. Every method takes the parent group, the object's name, its place on the 640x360 canvas (whole pixels, y down, top-left corner) and its base sorting order, and returns the part's component. A part uses the orders order .. order + 4; put what stands on it at order + Step. Finish with Save, which keeps what was changed on the parts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Step = KitPart.Layers` | 17 | Orders to leave between a part and what stands on it. |
| method | `public static KitPart WoodPanel(Transform parent, string name, int x, int y, int w, int h, int order)` | 28 | A wooden window. |
| method | `public static KitPart PaperPanel(Transform parent, string name, int x, int y, int w, int h, int order)` | 31 | A sheet of parchment. |
| method | `public static UiButton PrimaryButton(Transform parent, string name, int x, int y, int w, int h, int order, string key, bool big = false)` | 34 | The red button: the one thing to do on a screen. big uses the title size (height 34 or more). |
| method | `public static UiButton SecondaryButton(Transform parent, string name, int x, int y, int w, int h, int order, string key)` | 38 | The wooden button: every other choice. |
| method | `public static KitRow RowButton(Transform parent, string name, int x, int y, int w, int h, int order, string key)` | 42 | A wooden button with its words on the left and a quiet detail on the right (Detail; empty until set). |
| method | `public static KitTab Tab(Transform parent, string name, int x, int y, int w, int h, int order, string key, bool open = false)` | 46 | A tab whose bottom edge stands on a page's top edge. Height 26 in the mock. |
| method | `public static KitPart Header(Transform parent, string name, int x, int y, int w, int order, string key, bool paper = false)` | 54 | A section caption with a rule under it; height 14, the words' baseline is at y + 9. paper: the colours for parchment. |
| method | `public static KitPart Divider(Transform parent, string name, int x, int y, int w, int order, bool paper = false)` | 58 | A one-pixel rule. |
| method | `public static KitGauge Gauge(Transform parent, string name, int x, int y, int w, int h, int order)` | 62 | A bar in a dark track (potency). It turns gold when full. |
| method | `public static KitGauge ThinGauge(Transform parent, string name, int x, int y, int w, int order)` | 65 | The two-pixel bar under a line on parchment (goals); KitGauge.Paint gives it its colour. |
| method | `public static KitSlot Slot(Transform parent, string name, int x, int y, int size, int order)` | 68 | A dark square for one icon; empty until KitSlot.Show. |
| method | `public static KitChip Chip(Transform parent, string name, int x, int y, int order, Align side = Align.Left)` | 71 | A badge, 14 high and as wide as its words (KitChip.Show). side is the edge x names and that stays in place. |
| method | `public static KitLink Link(Transform parent, string name, int x, int baseline, int order, string key, Align side = Align.Left)` | 79 | A text link. x is the text's edge named by side and baseline its baseline, as in Text. |
| method | `public static KitCard CardFace(Transform parent, string name, int x, int y, int w, int h, int order)` | 87 | The face of a choice card (126x178 in the mock); fill it with KitCard.Show. |
| method | `public static KitCardBack CardBack(Transform parent, string name, int x, int y, int w, int h, int order)` | 90 | The sealed card, the same size as a face; fill it with KitCardBack.Show. |
| method | `public static SpriteRenderer Shade(Transform parent, string name, float alpha, int order)` | 93 | Darkens the whole screen under a window and keeps clicks from what is below. Its Clickable is the "click outside". |
| method | `public static Label Text(Transform parent, string name, TextStyle style, int x, int baseline, int order, string key, Color color, Align align = Align.` | 108 | A line of text. x is its left edge, centre or right edge (align), baseline the pixel row the letters stand on (the mock's T). key may be empty for text set at run time. width above 0 wraps, with lineHeight pixels from line to line (0: 12, 16 or 28 by style). shadow: on for wood, off for paper. |
| method | `internal static Label NewLabel(Transform parent, string name, TextStyle style, Align align, Color color, bool shadow, int order, int width, int lineHe` | 117 |  |
| method | `internal static Label NewOrStyled(Transform group, string name, TextStyle style, Align align, Color color, bool shadow, int order, int width, int line` | 127 |  |
| method | `internal static void Style(Label label, TextStyle style, Align align, Color color, bool shadow, int order, int width, int lineHeight)` | 136 | Gives a label the style's font and size again (after a font change), its colour, order, wrap width and line height. |
| method | `public static void Save(GameObject root, string path)` | 159 | Saves the prefab being edited, with everything changed on the kit parts in it (text, size, state). |

## Uses
[[Align]], [[Art]], [[Clickable]], [[EditorGlobals]], [[FontKind]], [[Fonts]], [[KitCard]], [[KitCardBack]], [[KitChip]], [[KitFit]], [[KitGauge]], [[KitLink]], [[KitPart]], [[KitRow]], [[KitSlot]], [[KitTab]], [[Label]], [[Palette]], [[Px]], [[Save]], [[Spawn]], [[UiButton]], [[UiKitBuilder]]

## Used by
[[ChoicePrefabTool]], [[HudPrefabTool]], [[JournalPrefabTool]], [[MenuPrefabTool]], [[Part]], [[UiKitBuilder]], [[UiKitShots]]
