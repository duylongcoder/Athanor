---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Profile.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# Unlocks

`public sealed class Unlocks`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Profile.cs:193-252`

> Which starting materials and catalysts a run may use.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public bool IsOpen(string id)` | 198 |  |
| property | `public int Count` | 199 |  |
| property | `public IEnumerable<string> Ids` | 201 | The open ids, sorted (a run save stores them). |
| method | `public static Unlocks Of(IEnumerable<string> ids)` | 204 | Exactly these ids open (a run save restores them). |
| method | `public static Unlocks Fresh(ContentDb db)` | 212 | Everything that is not locked in the content. |
| method | `public static Unlocks All(ContentDb db)` | 220 |  |
| method | `public static Unlocks For(ContentDb db, Profile profile)` | 229 | What is open by default plus what this profile has won. |
| method | `public static Unlocks Half(ContentDb db, int seed)` | 239 | Fresh, plus the first half (by id, shuffled by seed) of every locked bucket. For balance runs. |

## Uses
[[ContentDb]], [[Profile]], [[Rarities]], [[Rng]]

## Used by
[[BalanceReports]], [[ChoiceShots]], [[GameManager]], [[GoldenShots]], [[MenuShots]], [[ProgressManager]], [[RunManager]], [[RunOptions]], [[RunSave]], [[RunState]], [[SeedCode]], [[Sim]], [[TutorialSequence]], [[WeeklyRun]]

## Tested by
[[EventCadenceTests]], [[HudTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RoleSimTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunSaveTests]], [[SeedCodeTests]], [[TierScaleTests]], [[TutorialFlowTests]], [[TutorialTests]], [[WeeklyRunTests]]
