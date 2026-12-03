---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalCell.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalCell

`public sealed class JournalCell` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalCell.cs:8-12`

> One cell of the journal's grid: the material's icon with its click. No star: a starter has no rarity, and the page's title band names it.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public SpriteRenderer icon` | 10 |  |
| field | `public Clickable click` | 11 |  |

## Uses
[[Clickable]]

## Used by
[[JournalView]], [[TutorialManager]], [[TutorialRect]], [[TutorialRegion]]

## Tested by
[[JournalSeedPageTests]], [[JournalViewPagingTests]], [[PrefabBakeTests]]
