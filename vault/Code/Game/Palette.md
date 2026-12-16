---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Palette.cs
tags: [code/game, kind/class]
aliases: []
---

# Palette

`public sealed class Palette` : `ScriptableObject`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Palette.cs:49-76`

> The colours two or more files share, by role (Assets/Data/Palette.asset). A colour only one file uses stays on that file's view. GameManager publishes it as Art.Palette.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public RarityColors rarityText` | 53 | Rarity word and stars on a dark panel. |
| field | `public RarityColors rarityTone` | 55 | Rarity word on parchment, and the catalyst strip. |
| field | `public Color gold` | 58 |  |
| field | `public Color anchor, warm, echo, attuned, seed, fallow, heavy, cold, volatileTile, kiln, pivot` | 59 |  |
| field | `public Color defaultGlow` | 63 | Glow of a material that has none. |
| field | `public Color ink, faded, teal` | 65 | Ink, faded ink and teal of the parchment pages (Journal, Goals, choice cards). |
| field | `public Color edge` | 67 | Resting border of the pause button and the title's cells. |
| field | `public Color pipOn, pipOff` | 69 | Reactivity pips and choice tiles: lit and unlit. |
| field | `public Color buttonText` | 71 | Label of an enabled button. |
| field | `public Color starOutline` | 73 | The dark outline around the rarity stars. |
| field | `public KitColors kit` | 75 | The shared UI parts' colours. |

## Uses
[[KitColors]], [[RarityColors]]

## Used by
[[Art]], [[CatalystChoiceView]], [[ChoicePrefabTool]], [[DevPanel]], [[EditorGlobals]], [[EventView]], [[GameManager]], [[GoalRow]], [[GoalsView]], [[HudPrefabTool]], [[HudView]], [[JournalChapter]], [[JournalPrefabTool]], [[JournalView]], [[KitCard]], [[MenuPrefabTool]], [[PauseMenu]], [[RarityStars]], [[ReactionCutscene]], [[RunOverView]], [[SeedChoiceView]], [[SettingsView]], [[TileView]], [[UiButton]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]], [[Wording]]

## Tested by
[[LayoutPinTests]], [[StaticResetTests]]
