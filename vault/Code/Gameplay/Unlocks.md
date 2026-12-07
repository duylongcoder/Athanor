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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Profile.cs:164-223`

> Which starting materials and catalysts a run may use.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public bool IsOpen(string id)` | 169 |  |
| property | `public int Count` | 170 |  |
| property | `public IEnumerable<string> Ids` | 172 | The open ids, sorted (a run save stores them). |
| method | `public static Unlocks Of(IEnumerable<string> ids)` | 175 | Exactly these ids open (a run save restores them). |
| method | `public static Unlocks Fresh(ContentDb db)` | 183 | Everything that is not locked in the content. |
| method | `public static Unlocks All(ContentDb db)` | 191 |  |
| method | `public static Unlocks For(ContentDb db, Profile profile)` | 200 | What is open by default plus what this profile has won. |
| method | `public static Unlocks Half(ContentDb db, int seed)` | 210 | Fresh, plus the first half (by id, shuffled by seed) of every locked bucket. For balance runs. |

## Uses
[[ContentDb]], [[Profile]], [[Rarities]], [[Rng]]

## Used by
[[BalanceReports]], [[GameManager]], [[GoldenShots]], [[ProgressManager]], [[RunManager]], [[RunOptions]], [[RunSave]], [[RunState]], [[SeedCode]], [[Sim]], [[TutorialSequence]], [[WeeklyRun]]

## Tested by
[[EventCadenceTests]], [[HudTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RoleSimTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[SeedCodeTests]], [[TierScaleTests]], [[TutorialFlowTests]], [[TutorialTests]], [[WeeklyRunTests]]
