---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/SeedChoiceView.cs
tags: [code/game, kind/class]
aliases: []
---

# SeedChoiceView

`public sealed class SeedChoiceView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/SeedChoiceView.cs:13-122`

> Plant or carry: what planting the WorldSeed here gives, what carrying it down gives and risks, and, when it is carried past a crack roll, how the roll fell.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public struct Timing` | 17 | How the dialog comes in and goes (as in EventView), how long the seed shakes before the roll falls and how hard, how long what fell stays up, and the flash of a crack. |
| property | `public UiButton Plant` | 31 | Plants the seed. |
| property | `public UiButton Carry` | 33 | Carries it on; greyed when there is no way on. |
| method | `public void Bind(FxRefs effects)` | 36 | Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public IEnumerator Show(RunState run, Action settled)` | 56 | Asks at the run's open seed choice and plays the answer on the run. settled is called at once, before anything is shown of it, so closing the page during the ending cannot lose a win. |

## Uses
[[Anim]], [[Art]], [[BurstSpec]], [[Cue]], [[Dev]], [[Fade]], [[FxRefs]], [[KitChip]], [[Label]], [[Loc]], [[Motion]], [[Palette]], [[Px]], [[Rarities]], [[RiskRules]], [[RunState]], [[Sfx]], [[Sparks]], [[UiButton]], [[WallNiche]]

## Used by
[[ChoicePrefabTool]], [[ChoiceShots]], [[GameManager]], [[SeedChoiceSetupTool]]
