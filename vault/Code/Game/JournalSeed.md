---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalSeed.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalSeed

`public sealed class JournalSeed` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalSeed.cs:6-12`

> A WorldSeed's card on the seeds page: its picture, name, deepest planting and eight chapter boxes.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public SpriteRenderer face, well, glow, icon` | 8 |  |
| field | `public Label title, depth` | 9 |  |
| field | `public JournalChapter[] chapters` | 10 |  |
| field | `public Clickable click` | 11 |  |

## Uses
[[Clickable]], [[JournalChapter]], [[Label]]

## Used by
[[JournalPrefabTool]], [[JournalView]]
