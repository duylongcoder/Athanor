---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Tutorial/TutorialManager.cs
tags: [code/game, kind/class]
aliases: []
---

# TutorialManager

`public sealed class TutorialManager` : `Singleton<TutorialManager>`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Tutorial/TutorialManager.cs:34-450`

> Plays the scripted tutorial over the bench: a dark screen with lit holes and a pulsing gold rim, an arrow, a text box at the top, click locks, and popups held until read. It reads the game's state; it decides no rule. The dark screen is one sprite drawn "visible outside mask"; each lit hole is a SpriteMask (the inverse mask), see TutorialHole.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public TutorialSequence Sequence` | 49 | The tutorial as data (Assets/Content/Tutorial/Tutorial.asset). The tutorial as data. |
| property | `public int Trial` | 60 | The trial being taught: 0 reaction, 1 miss, 2 chain, 3 the catalyst trial of depth 2. |
| property | `public bool Finished` | 62 | True from the first line to the last (the real journal is never touched in a replay; see GameManager). |
| field | `public readonly List<long> Shown = new List<long>()` | 64 | The scores the popups showed, in order (checked by the tests against TutorialTests: 40 / 0 / 40 / 240 / ...). |
| field | `public bool AutoDrive` | 67 | Tests and debugging only: read lines advance by themselves and the scripted lays, Ignites and Journal moves are made for the player. |
| method | `public void Bind(GameManager flow)` | 70 | Gives the controller the game it reads; the lessons run in Drive. |
| method | `protected override void OnAwake()` | 72 |  |
| method | `public static bool Blocks(TutorialStepDef step)` | 83 | Whether the step shuts every click outside its lit windows: a dark step always does (the dim is never click-through), a light one only with lockPad. |
| method | `public static Rect Union(Rect[] r)` | 86 | The box round the holes. No holes (a text-only step such as 2.3) is the whole canvas: a full dim, no rim, no arrow. |
| method | `public void Abort()` | 168 | Quit to title in the tutorial: stops the lessons and takes the overlay down. Does not mark the tutorial done. |
| method | `public TutorialStepDef Step(string id)` | 175 | The step with this id in the sequence. |
| method | `public TutorialHole HoleOf(TutorialRegion region)` | 267 | The hole object of a region. |
| method | `public Rect[] Holes(TutorialStepDef step, int hub = -1)` | 300 | The art-pixel rects a step lights right now, before the hole snap. For the tests and the Scene-view preview. |
| method | `public IEnumerator Drive()` | 312 | Runs the sequence's script from the first bench to its last line. The game plays its own Ignite, descents and choice between. |
| method | `public IEnumerator AfterEvent(ReactionEvent e, int index)` | 376 | After a reaction (or fizzle) has played: the held popups of the current trial. |
| method | `public IEnumerator AfterIgnite(IgniteOutcomeView o)` | 394 | After the Ignite has played and its materials are spent: the trial's lines, then the next scripted hand. |
| method | `public void AfterChoose(string catalystId, string name)` | 409 | The catalyst was taken: deal the scripted hand that shows it. |
| method | `public IEnumerator OnOffer()` | 418 | The lines of the catalyst offer; the choice itself is the game's own screen. |
| method | `public void OfferTaken()` | 439 |  |
| property | `public sealed class IgniteOutcomeView` | 449 | The stage the AfterIgnite hook needs from the game: what the Ignite made. |

## Uses
[[Align]], [[Bench]], [[CatalystTrialDef]], [[Clickable]], [[Dev]], [[FlowState]], [[FontKind]], [[GameManager]], [[HudView]], [[Journal]], [[JournalCell]], [[JournalView]], [[Label]], [[Loc]], [[Px]], [[ReactionEvent]], [[RunPhase]], [[ScoreParts]], [[Singleton]], [[Spawn]], [[Tooltip]], [[TutorialAction]], [[TutorialActionKind]], [[TutorialAreaDef]], [[TutorialHole]], [[TutorialRect]], [[TutorialRegion]], [[TutorialRules]], [[TutorialSequence]], [[TutorialStepDef]], [[TutorialStyle]], [[TutorialTrial]], [[TutorialTrialDef]]

## Used by
[[GameManager]], [[HierarchyTool]], [[HudShots]], [[IgniteSequence]], [[TutorialSequenceEditor]]

## Tested by
[[LayoutPinTests]], [[PauseTests]], [[SceneBakeTests]], [[TutorialFlowTests]], [[TutorialStepsBakeTests]]
