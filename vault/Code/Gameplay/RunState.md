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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunStart.cs:35-466` (+ partial: `Athanor/Assets/Scripts/Gameplay/RunState.cs:23`)

> One run: descending through depths, spending trials, collecting catalysts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public string LastLore` | 50 | The last Lore event seen: this run's latest, or the one the run started with. |
| property | `public IReadOnlyList<AspectInstance> Aspects` | 52 |  |
| method | `public int AspectDepthsLeft(AspectInstance a)` | 54 | Depths a timed aspect still acts in, this one included (for the HUD); 0 for one held the whole run. |
| property | `public IReadOnlyList<AspectInstance> AspectOffer` | 55 |  |
| property | `public EventData CurrentEvent` | 56 |  |
| property | `public IReadOnlyList<EventOption> EventOptions` | 58 | The options of the current event that can be taken now. |
| property | `public BenchRules Rules` | 59 |  |
| property | `public int RiShift` | 61 | This depth only: how much every material's Reaction Index is shifted, and whether the next first reaction triples. |
| property | `public bool TripleFirst` | 62 |  |
| property | `public int HandDelta` | 64 | This depth only: how many cards more or fewer each hand holds. |
| method | `public void ChooseAspect(string id)` | 160 | Takes one of the offered aspects for the rest of the run and moves on to the event or the bench. |
| method | `public EventResult ChooseEventOption(int index)` | 255 | Takes an option of the current event (an index into EventOptions), applies it and opens the bench. |
| property | `public IReadOnlyList<int> DepthBlocked` | 464 | Tiles shut or warmed by this depth's event, for the screen. |
| property | `public IEnumerable<int> DepthHeated` | 465 |  |
| ctor | `public RunState(ContentDb db, Journal journal, int seed, int startDepth = 1, RunOptions options = null)` | 39 |  |
| property | `public int Seed` | 59 | The seed the run started from. |
| property | `public JournalData StartJournal` | 61 | The journal as the run found it (a save replays the moves on it, so each discovery is a discovery again). |
| property | `public IReadOnlyList<RunAction> Log` | 63 | Every move made so far, in order (RunSave stores them). |
| property | `public IEnumerable<string> OpenIds` | 65 | The ids this run may use (its unlocks), for a save. |
| method | `public void UseJournal(Journal live)` | 68 | From now on discoveries go into this journal (RunSave.Restore hands over the player's own after the replay). |
| property | `public int Depth` | 72 |  |
| property | `public long Potency` | 73 |  |
| property | `public long Target` | 74 |  |
| property | `public int TrialsLeft` | 75 |  |
| property | `public int RedrawsLeft` | 76 |  |
| property | `public int DiscoveriesThisRun` | 77 |  |
| property | `public RunPhase Phase` | 78 |  |
| property | `public string MadeSeed` | 80 | The id of the WorldSeed whose making won the run, or null (not won, or won by a named low-tier ultimate). Callers fall back to ContentDb.Ultimate. |
| property | `public Bench Bench` | 81 |  |
| property | `public IReadOnlyList<string> Hand` | 82 |  |
| property | `public IReadOnlyList<CatalystData> Catalysts` | 83 |  |
| property | `public IReadOnlyList<CatalystData> CatalystOffer` | 84 |  |
| method | `public int CatalystDepthsLeft(CatalystData c)` | 87 | Every catalyst slot is held (hard rule H9): taking an offered catalyst then needs one held named to drop. Depths a timed catalyst held still acts in, this one included (for the HUD); 0 for a whole-run one or one not held. |
| property | `public bool CatalystSlotsFull` | 89 |  |
| property | `public int HandSize` | 90 |  |
| property | `public bool Diagonals` | 91 |  |
| property | `public bool CanIgnite` | 92 |  |
| property | `public int RedrawsUsed` | 94 | How many times the hand was redrawn this run. |
| property | `public RunOptions Options` | 95 |  |
| method | `public bool IsOpen(string id)` | 96 |  |
| method | `public int Owned(string id)` | 100 | Copies of a material in the hand or on the bench. |
| method | `public bool HasFired(string a, string b)` | 106 |  |
| method | `public bool HasFired(RecipeData recipe)` | 107 |  |
| property | `public int SatchelSize` | 108 |  |
| method | `public bool Cheat(DevCheat cheat)` | 187 | Dev cheats (Settings > Dev mode, F11). Only while the bench is being played; false when refused. They go through the run's own fields, so a cleared depth, a lost run and the offers still follow the normal path. |
| field | `public const int DevCheatAmount = 3` | 200 | How many trials or redraws a cheat adds. |
| method | `public bool Place(int handIndex, int tile)` | 202 |  |
| method | `public bool Unplace(int tile)` | 212 |  |
| method | `public bool Redraw()` | 222 | Throws away the starting materials in hand (not the bench, not discoveries) and draws again. |
| method | `public bool Deal(IReadOnlyList<string> ids)` | 239 | The tutorial: puts the starting materials in hand back and deals exactly these instead. Discoveries on the rack stay. Only while playing, on an empty bench. False, and nothing changed, when an id is not an open starting material or the satchel has too few copies of it. |
| method | `public ScoreContext NewContext()` | 253 | What a reaction's score depends on here and now (also used by the scripted player to plan). |
| method | `public List<ReactionEvent> Preview(string[] tiles)` | 259 | What this layout (9 tiles, null where empty) would do if ignited now. Nothing changes: the journal and the recipes fired this run are copied. The tutorial uses it to show a broken chain beside the real one. |
| method | `public IgniteOutcome Ignite()` | 267 |  |
| method | `public void ChooseCatalyst(string id, string drop = null)` | 358 | Takes one of the offered catalysts and descends (DepthCleared), or settles an event's gift and opens the bench (GiftOffer). With every slot held (hard rule H9) the one taken needs , a held catalyst whose slot it takes, and null skips (owner 2026-12-04, the swap). With a slot free, one must be taken (null only when nothing was left to offer) and nothing is dropped. |

## Uses
[[AspectEffects]], [[AspectInstance]], [[Bench]], [[BenchRules]], [[ContentDb]], [[DevCheat]], [[Effects]], [[EventNote]], [[EventResult]], [[IgniteOutcome]], [[IgniteResolver]], [[Journal]], [[Kind]], [[LinkPair]], [[Ops]], [[Rarities]], [[ReactionEvent]], [[Rng]], [[RunAction]], [[RunActionKind]], [[RunOptions]], [[RunPhase]], [[Satchel]], [[ScoreContext]], [[Unlocks]]

## Used by
[[AutoPlayer]], [[BalanceReports]], [[BenchView]], [[Checkpoint]], [[EventView]], [[GameManager]], [[GoldenShots]], [[HudView]], [[IgniteSequence]], [[Newcomer]], [[Profile]], [[RunInvariants]], [[RunManager]], [[RunOverView]], [[RunSave]], [[SeedCode]], [[Sim]]

## Tested by
[[CatalystSwapTests]], [[EventCadenceTests]], [[HandFanTests]], [[HotPathTests]], [[HudTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RarityTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[RunStateTests]], [[SeedCodeTests]], [[TimedAspectTests]], [[TimedCatalystTests]], [[TutorialFlowTests]], [[TutorialTests]]
