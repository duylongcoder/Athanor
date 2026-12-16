---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Bench/OverheatMark.cs
tags: [code/game, kind/class]
aliases: []
---

# OverheatMark

`public sealed class OverheatMark` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Bench/OverheatMark.cs:10-39`

> What Overheat says about one tile before an Ignite: a hot glow with the Surge chance left of the material and the Blast chance right of it, and under any material what a Blast would do to it. Drawn by the UI camera over the tile, so the numbers stay sharp.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public void Show(HeatMark mark, bool endangered, int tier)` | 24 | Shows the tile's mark. Chances the player cannot know are "?", the same whether or not the pair reacts. endangered: some tile may Blast, which takes everything on the bench with it; tier is that of the material here, -1 for none. |
| method | `public static bool MayBlast(HeatMark mark)` | 36 | A tile may Blast: it says so, or it is hot and the chance is not known. |

## Uses
[[HeatMark]], [[Label]]

## Used by
[[BenchView]], [[HudPrefabTool]]

## Tested by
[[OverheatMarkTests]]
