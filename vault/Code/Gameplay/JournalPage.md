---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/JournalPages.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# JournalPage

`public sealed class JournalPage`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/JournalPages.cs:8-22`

> One journal page: a rarity band (or a slice of one) of material ids, in display order.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public string Rarity` | 11 | The rarity band: Common to Mythic (never WorldSeed). |
| field | `public string TitleKey` | 13 | Lang key of the page title; a continuation page repeats it. |
| field | `public int Part` | 15 | 0 for the first page of the band, 1.. for continuations. |
| field | `public string[] Cells` | 17 | Material ids in display order. |
| field | `public int StarterCount` | 19 | How many leading cells are starters (the Common band only, else 0); the cells before this index form the starter sub-group. |
| property | `public string StarterKey` | 21 | Lang key of the starter sub-title, or null when the page has no starters. |

## Uses
[[JournalPages]]

## Used by
[[JournalPages]], [[JournalView]]
