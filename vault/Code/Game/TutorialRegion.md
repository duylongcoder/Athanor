---
generated: true
type: code
layer: Game
kind: enum
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs
tags: [code/game, kind/enum]
aliases: []
---

# TutorialRegion

`public enum TutorialRegion`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs:39-44`

> A named lit region. Each has its own TutorialHole object under the Tutorial's Holes object (the hole's region field says which). Slot0..Slot8 are the bench tiles (Slot index = tile index); the rect of Redraw, Journal* and EventHub comes from the view at run time; every other region is a fixed rect stored on its hole.

## Members
`Slot0`, `Slot1`, `Slot2`, `Slot3`, `Slot4`, `Slot5`, `Slot6`, `Slot7`, `Slot8`, `FullBench`, `Hand`, `Catalyst`, `IgniteRow`, `IgniteButton`, `Offer`, `JournalButton`, `Redraw`, `JournalCell`, `JournalRecipes`, `JournalIndex`, `JournalHints`, `EventHub`

## Uses
[[JournalCell]]

## Used by
[[HierarchyTool]], [[HudSceneTool]], [[TutorialAreaDef]], [[TutorialHole]], [[TutorialManager]], [[TutorialRect]]

## Tested by
[[SceneBakeTests]], [[TutorialStepsBakeTests]]
