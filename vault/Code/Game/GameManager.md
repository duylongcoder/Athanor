---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/GameManager.cs
tags: [code/game, kind/class]
aliases: []
---

# GameManager

`public sealed class GameManager` : `Singleton<GameManager>`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/GameManager.cs:13-754`

> Owns the run and moves the game between its screens.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public ArtLibrary library` | 16 | The art library (sprites and effect sheets); GameManager publishes it as Art.Lib. |
| field | `public GameObject workshop, cutsceneRoom` | 19 | The colours files share (Assets/Data/Palette.asset); GameManager publishes it as Art.Palette. |
| field | `public Camera mainCamera` | 20 |  |
| field | `public DepthStage depthStage` | 22 | The HD-2D bench rig (null in a scene without it: the flat game). |
| property | `public ContentDb Db` | 24 |  |
| property | `public Journal Journal` | 25 |  |
| property | `public Profile Profile` | 28 | What the player keeps between runs besides the journal: stats, goals done, items won. |
| property | `public RunState Run` | 29 |  |
| property | `public BenchView Bench` | 32 | The bench (Prefabs/Views/Bench.prefab in Main.unity): tiles, hand, rack and the Hud. |
| property | `public FlowState State` | 34 | The screen now up (read-only; Flow moves it). |
| property | `public ScreenFlow Flow` | 36 | The screen state machine GameManager drives. |
| property | `public bool Paused` | 38 | True while the pause menu is open (the sound ducks). |
| property | `public int SoundDepth` | 40 | The depth the sound follows: on a descent the new depth, which the run only reaches at the catalyst choice. |
| property | `public bool SoundInRun` | 42 | Whether the Journal or Goals screen now up was opened in a run (they keep the depth music) and not from the Title or the run summary. |
| property | `public int IntroScene` | 44 | The intro panel on screen (1..7; 0 before the first and outside the intro): the intro music follows it. |
| property | `public int WindowPicture` | 46 | The window picture now showing (1..5; 0 the night sky): the ambience spots follow it. |
| property | `public RunOverView RunOver` | 51 | The run summary (a prefab in Main.unity). |
| field | `public bool Auto` | 53 | Debug: the scripted player plays and cutscenes skip themselves. F9 toggles it in the editor and in development builds. |
| field | `public const string AutoHook =` | 56 | The development-build log line of the F9 toggle, followed by "on" or "off" (tools/web/descents.mjs reads it). |
| method | `public void ToggleAuto()` | 59 | Turns the scripted player on or off (F9) and logs its new state in development builds. |
| method | `public static int NextMood(int mood)` | 68 | The depth mood after in the F6 cycle 1..5. |
| method | `public static string MoodLine(int mood)` | 69 |  |
| method | `public static string EffectsLine(bool on)` | 70 |  |
| property | `public JournalView JournalView` | 150 | The journal screen, for the tutorial to point at parts of a page. |
| method | `protected override void OnAwake()` | 178 |  |
| method | `public void RequestJournal()` | 271 | Opens the Journal as the bench's Journal button would (the tutorial's auto-drive). |
| method | `protected override void OnDestroy()` | 273 |  |
| method | `public void Ignite()` | 602 | Spends a trial and plays out what happened. Ignored unless the bench is waiting for the player. |

## Uses
[[Anim]], [[Art]], [[ArtLibrary]], [[AudioMuteHook]], [[AutoMove]], [[AutoPlayer]], [[Bench]], [[BenchView]], [[CatalystChoiceView]], [[Checkpoint]], [[ContentDb]], [[ContentManager]], [[Cue]], [[DepthLook]], [[DepthMath]], [[DepthStage]], [[Dev]], [[DevCheat]], [[DevPanel]], [[EventView]], [[FlowState]], [[FxRefs]], [[GameClock]], [[GoalReward]], [[GoalToast]], [[GoalsView]], [[Haptics]], [[IgniteSequence]], [[Journal]], [[JournalPages]], [[JournalView]], [[Loc]], [[Motion]], [[Palette]], [[PauseMenu]], [[PointerInput]], [[Profile]], [[ProgressManager]], [[Px]], [[ReactionCutscene]], [[RunActionKind]], [[RunManager]], [[RunOptions]], [[RunOverView]], [[RunPhase]], [[RunSave]], [[RunState]], [[Save]], [[SaveManager]], [[ScreenFlow]], [[ScreenFx]], [[SeedCode]], [[Settings]], [[Sfx]], [[SimpleCutscene]], [[Singleton]], [[SoundDirector]], [[Sparks]], [[TitleView]], [[TutorialGate]], [[TutorialManager]], [[TutorialPlan]], [[TutorialRules]], [[Unlocks]], [[WeeklyRun]], [[WindowView]]

## Used by
[[SfxLibraryBuilder]], [[SoundDirector]], [[TutorialManager]]

## Tested by
[[AutoHookTests]], [[MainDepthTests]], [[MainDevHookTests]], [[ManagerBootTests]], [[SceneBakeTests]]
