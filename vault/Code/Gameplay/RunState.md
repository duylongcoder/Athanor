---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunStart.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# RunState

`public sealed partial class RunState`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunStart.cs:33-424` (+ partial: `Athanor/Assets/Scripts/Gameplay/RunState.cs:23`)

> One run: descending through depths, spending trials, collecting catalysts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public string LastLore` | 48 | The last Lore event seen: this run's latest, or the one the run started with. |
| property | `public IReadOnlyList<AspectInstance> Aspects` | 50 |  |
| property | `public IReadOnlyList<AspectInstance> AspectOffer` | 51 |  |
| property | `public EventData CurrentEvent` | 52 |  |
| property | `public IReadOnlyList<EventOption> EventOptions` | 54 | The options of the current event that can be taken now. |
| property | `public BenchRules Rules` | 55 |  |
| property | `public int RiShift` | 57 | This depth only: how much every material's Reaction Index is shifted, and whether the next first reaction triples. |
| property | `public bool TripleFirst` | 58 |  |
| property | `public int HandDelta` | 60 | This depth only: how many cards more or fewer each hand holds. |
| method | `public void ChooseAspect(string id)` | 154 | Takes one of the offered aspects for the rest of the run and moves on to the event or the bench. |
| method | `public EventResult ChooseEventOption(int index)` | 237 | Takes an option of the current event (an index into EventOptions), applies it and opens the bench. |
| property | `public IReadOnlyList<int> DepthBlocked` | 422 | Tiles shut or warmed by this depth's event, for the screen. |
| property | `public IEnumerable<int> DepthHeated` | 423 |  |
| ctor | `public RunState(ContentDb db, Journal journal, int seed, int startDepth = 1, RunOptions options = null)` | 38 |  |
| property | `public int Seed` | 58 | The seed the run started from. |
| property | `public JournalData StartJournal` | 60 | The journal as the run found it (a save replays the moves on it, so each discovery is a discovery again). |
| property | `public IReadOnlyList<RunAction> Log` | 62 | Every move made so far, in order (RunSave stores them). |
| property | `public IEnumerable<string> OpenIds` | 64 | The ids this run may use (its unlocks), for a save. |
| method | `public void UseJournal(Journal live)` | 67 | From now on discoveries go into this journal (RunSave.Restore hands over the player's own after the replay). |
| property | `public int Depth` | 71 |  |
| property | `public long Potency` | 72 |  |
| property | `public long Target` | 73 |  |
| property | `public int TrialsLeft` | 74 |  |
| property | `public int RedrawsLeft` | 75 |  |
| property | `public int DiscoveriesThisRun` | 76 |  |
| property | `public RunPhase Phase` | 77 |  |
| property | `public string MadeSeed` | 79 | The id of the WorldSeed whose making won the run, or null (not won, or won by a named low-tier ultimate). Callers fall back to ContentDb.Ultimate. |
| property | `public Bench Bench` | 80 |  |
| property | `public IReadOnlyList<string> Hand` | 81 |  |
| property | `public IReadOnlyList<CatalystData> Catalysts` | 82 |  |
| property | `public IReadOnlyList<CatalystData> CatalystOffer` | 83 |  |
| property | `public int HandSize` | 84 |  |
| property | `public bool Diagonals` | 85 |  |
| property | `public bool CanIgnite` | 86 |  |
| property | `public int RedrawsUsed` | 88 | How many times the hand was redrawn this run. |
| property | `public RunOptions Options` | 89 |  |
| method | `public bool IsOpen(string id)` | 90 |  |
| method | `public int Owned(string id)` | 94 | Copies of a material in the hand or on the bench. |
| method | `public bool HasFired(string a, string b)` | 100 |  |
| method | `public bool HasFired(RecipeData recipe)` | 101 |  |
| property | `public int SatchelSize` | 102 |  |
| method | `public bool Cheat(DevCheat cheat)` | 161 | Dev cheats (Settings > Dev mode, F11). Only while the bench is being played; false when refused. They go through the run's own fields, so a cleared depth, a lost run and the offers still follow the normal path. |
| field | `public const int DevCheatAmount = 3` | 174 | How many trials or redraws a cheat adds. |
| method | `public bool Place(int handIndex, int tile)` | 176 |  |
| method | `public bool Unplace(int tile)` | 186 |  |
| method | `public bool Redraw()` | 196 | Throws away the starting materials in hand (not the bench, not discoveries) and draws again. |
| method | `public bool Deal(IReadOnlyList<string> ids)` | 213 | The tutorial: puts the starting materials in hand back and deals exactly these instead. Discoveries on the rack stay. Only while playing, on an empty bench. False, and nothing changed, when an id is not an open starting material or the satchel has too few copies of it. |
| method | `public ScoreContext NewContext()` | 227 | What a reaction's score depends on here and now (also used by the scripted player to plan). |
| method | `public List<ReactionEvent> Preview(string[] tiles)` | 233 | What this layout (9 tiles, null where empty) would do if ignited now. Nothing changes: the journal and the recipes fired this run are copied. The tutorial uses it to show a broken chain beside the real one. |
| method | `public IgniteOutcome Ignite()` | 241 |  |
| method | `public void ChooseCatalyst(string id)` | 328 | Takes one of the offered catalysts (or null when none were left to offer) and descends. |

## Uses
[[AspectEffects]], [[AspectInstance]], [[Bench]], [[BenchRules]], [[ContentDb]], [[DevCheat]], [[Effects]], [[EventNote]], [[EventResult]], [[IgniteOutcome]], [[IgniteResolver]], [[Journal]], [[Kind]], [[LinkPair]], [[Ops]], [[Rarities]], [[ReactionEvent]], [[Rng]], [[RunAction]], [[RunActionKind]], [[RunOptions]], [[RunPhase]], [[Satchel]], [[ScoreContext]], [[Unlocks]]

## Used by
[[AutoPlayer]], [[BalanceReports]], [[BenchView]], [[Checkpoint]], [[EventView]], [[GameManager]], [[GoldenShots]], [[HudView]], [[IgniteSequence]], [[Newcomer]], [[Profile]], [[RunInvariants]], [[RunManager]], [[RunOverView]], [[RunSave]], [[SeedCode]], [[Sim]]

## Tested by
[[CheckpointTests]], [[HandFanTests]], [[HotPathTests]], [[HudTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RarityTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[RunStateTests]], [[SeedCodeTests]], [[TutorialFlowTests]], [[TutorialTests]]
