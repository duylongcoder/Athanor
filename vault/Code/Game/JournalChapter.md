---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalChapter.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalChapter

`public sealed class JournalChapter` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalChapter.cs:6-26`

> An ending chapter of a seed: a numbered box in its rarity's colour, and in the seeds page's list its first words. Empty until found.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public SpriteRenderer face, shine` | 8 |  |
| field | `public Label number, text` | 9 |  |
| field | `public Clickable click` | 10 |  |
| method | `public void Show(int n, bool found, Color color, string words)` | 14 | Shows chapter n, found or not; words is its line in the list ("…" while it is missing). |
| method | `public void Point(bool on)` | 25 | Darkens the line while the pointer is on it. |

## Uses
[[Art]], [[Clickable]], [[Label]], [[Palette]]

## Used by
[[JournalPrefabTool]], [[JournalSeed]], [[JournalView]]
