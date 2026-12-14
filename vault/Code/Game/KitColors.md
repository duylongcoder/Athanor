---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Palette.cs
tags: [code/game, kind/struct]
aliases: []
---

# KitColors

`public struct KitColors`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Palette.cs:16-42`

> The colours of the shared UI parts (Scripts/Game/Ui/Kit), from the 2026-12 mock: on wood first, then on paper.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Color title, text, muted, caption, line, value` | 19 | On wood: big titles, plain text, quiet text, section captions, the rule under a caption, live numbers. |
| field | `public Color hover, well, shadow` | 21 | The outline and text of something pointed at; the dark hole behind a gauge, an icon or a slot; the drop shadow of text on wood. |
| field | `public Color paperText, paperCaption, paperLine, paperCell` | 23 | On paper: small text, section captions, the rule under a caption, an empty cell. Names use Palette.ink. |
| field | `public RarityColors rarity` | 25 | Card and slot frames, chips and strips by rarity; starter is for a material without one. |
| field | `public Color starter` | 26 |  |
| method | `public Color Rarity(string name)` | 29 | The frame colour of a rarity; starter for null or "". |

## Uses
[[Rarities]], [[RarityColors]]

## Used by
[[ChoicePrefabTool]], [[JournalPrefabTool]], [[JournalView]], [[MenuPrefabTool]], [[Palette]], [[UiKitBuilder]], [[UiKitShots]]
