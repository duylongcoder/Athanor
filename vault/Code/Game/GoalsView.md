---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/GoalsView.cs
tags: [code/game, kind/class]
aliases: []
---

# GoalsView

`public sealed class GoalsView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/GoalsView.cs:13-109`

> The Goals page: every long-term goal with its progress, grouped by the rarity of what it unlocks. Before a goal is done its reward is named only by kind and rarity; afterwards the item it gave is shown.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action Closed` | 15 |  |
| property | `public bool IsOpen` | 16 |  |
| property | `public struct Layout` | 23 | Where the lines stand (art px, y down), stored in Goals.prefab by JournalPrefabTool: each column's left edge, the first caption's top, the heights of a caption and of a line, and the gap before a second caption. |
| property | `public Clickable CloseClick` | 40 | The "Close" link at the top right of the page. |
| method | `public void Bind(ContentDb content)` | 46 | Takes the content and makes one row per goal from the GoalRow part (rows are not baked: a new goal needs its row). Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public void Open(Profile profile, Journal journal)` | 61 |  |
| method | `public void Close()` | 96 |  |

## Uses
[[Art]], [[Clickable]], [[ContentDb]], [[Cue]], [[GoalRow]], [[Journal]], [[KitLink]], [[KitPart]], [[Label]], [[Loc]], [[Palette]], [[Profile]], [[Px]], [[Rarities]], [[Sfx]], [[Wording]]

## Used by
[[GameManager]], [[GoldenShots]], [[JournalPrefabTool]], [[JournalShots]]

## Tested by
[[LayoutPinTests]], [[PrefabBakeTests]]
