---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/RunRisk.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# RunState

`public sealed partial class RunState`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/RunRisk.cs:9-174` (+ partial: `Athanor/Assets/Scripts/Gameplay/RunStart.cs:35`, `Athanor/Assets/Scripts/Gameplay/RunState.cs:25`)

> One run: descending through depths, spending trials, collecting catalysts.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public RiskData Risk` | 18 | The risk rules of this run; null for one begun without them (an old save, or content that has none). |
| property | `public OverheatMode Overheat` | 22 |  |
| method | `public void SetOverheat(OverheatMode mode)` | 25 | Changes how Overheat plays from here on (the tutorial's steps). It is kept in the save like a move. |
| method | `public HeatMark[] HeatPreview(string[] tiles = null)` | 36 | What each of the nine tiles says before an Ignite, for this layout (the bench as it stands when null). Only what the player knows goes in: the heat, and the reactions in the journal. So a pair not found yet says the same whether or not it reacts. |
| property | `public string SeedHeld` | 59 | The WorldSeed in the seed slot (it never goes on the rack), or null. A second one made meanwhile scores but is not kept. |
| property | `public int SeedDepth` | 61 | The depth the held seed was made at; 0 when none was made. |
| property | `public int PlantDepth` | 63 | The depth the seed was planted at, which won the run; 0 when it was not. |
| property | `public bool Cracked` | 65 | The seed cracked, which lost the run. MadeSeed still names it. |
| property | `public int CrackRolls` | 67 | Crack rolls taken so far. |
| property | `public double CarryMult` | 70 | What every reaction's score is multiplied by for carrying the seed; 1 with none. |
| property | `public bool SeedChoiceDescends` | 73 | At a seed choice: the depth is cleared, so carrying on leads down. False: the seed was made mid-depth and this depth goes on. |
| property | `public bool CanCarry` | 76 | At a seed choice: there is a way on. False when the seed came with the last trial of a depth not cleared: only planting is left. |
| property | `public int NextCrackDepth` | 79 | The depth after which the held seed is next rolled for; 0 when no roll is left before the last depth, or no seed is held. |
| property | `public int NextCrack` | 90 | The chance in percent that the next roll cracks the seed; 0 when none is left. |
| property | `public bool CrackRollsNow` | 92 | At a seed choice: carrying on rolls NextCrack at once. |
| method | `public void PlantSeed()` | 95 | The seed choice: plants the seed, which wins the run. |
| method | `public bool CarrySeed()` | 106 | The seed choice: carries the seed on. After a cleared depth that is a multiple of crackEvery it is rolled for first; a crack loses the run and gives false. Carried into the last depth, it is planted there. |
| property | `public bool HasSealed` | 129 | A fourth card lies face down beside this catalyst offer. FlipSealed takes it instead of the open ones. |
| method | `public List<(CatalystData card, double share)> SealedOdds()` | 145 | What may be under the seal and how likely, ash (Risk.ash percent) left out: the shares add up to 1. Never says which card it is. |
| method | `public CatalystData FlipSealed()` | 165 | Turns the sealed card over in place of the open ones: it is then the whole offer, to settle with ChooseCatalyst as ever, or null for ash: nothing is on offer and ChooseCatalyst(null) goes on. |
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
| property | `public IReadOnlyList<int> DepthBlocked` | 466 | Tiles shut or warmed by this depth's event, for the screen. |
| property | `public IEnumerable<int> DepthHeated` | 467 |  |
| property | `public ContentDb Db` | 29 | The content this run plays on. |
| ctor | `public RunState(ContentDb db, Journal journal, int seed, int startDepth = 1, RunOptions options = null)` | 43 |  |
| property | `public int Seed` | 66 | The seed the run started from. |
| property | `public JournalData StartJournal` | 68 | The journal as the run found it (a save replays the moves on it, so each discovery is a discovery again). |
| property | `public IReadOnlyList<RunAction> Log` | 70 | Every move made so far, in order (RunSave stores them). |
| property | `public IEnumerable<string> OpenIds` | 72 | The ids this run may use (its unlocks), for a save. |
| method | `public void UseJournal(Journal live)` | 75 | From now on discoveries go into this journal (RunSave.Restore hands over the player's own after the replay). |
| property | `public int Depth` | 79 |  |
| property | `public long Potency` | 80 |  |
| property | `public long Target` | 81 |  |
| property | `public int TrialsLeft` | 82 |  |
| property | `public int RedrawsLeft` | 83 |  |
| property | `public int DiscoveriesThisRun` | 84 |  |
| property | `public RunPhase Phase` | 85 |  |
| property | `public string MadeSeed` | 87 | The id of the first WorldSeed made this run, or null (none, or a named low-tier ultimate). Callers fall back to ContentDb.Ultimate. |
| property | `public Bench Bench` | 88 |  |
| property | `public IReadOnlyList<string> Hand` | 89 |  |
| property | `public IReadOnlyList<CatalystData> Catalysts` | 90 |  |
| property | `public IReadOnlyList<CatalystData> CatalystOffer` | 91 |  |
| method | `public int CatalystDepthsLeft(CatalystData c)` | 94 | Every catalyst slot is held (hard rule H9): taking an offered catalyst then needs one held named to drop. Depths a timed catalyst held still acts in, this one included (for the HUD); 0 for a whole-run one or one not held. |
| property | `public bool CatalystSlotsFull` | 96 |  |
| property | `public int HandSize` | 97 |  |
| property | `public bool Diagonals` | 98 |  |
| property | `public bool CanIgnite` | 99 |  |
| property | `public int RedrawsUsed` | 101 | How many times the hand was redrawn this run. |
| property | `public RunOptions Options` | 102 |  |
| method | `public bool IsOpen(string id)` | 103 |  |
| method | `public int Owned(string id)` | 107 | Copies of a material in the hand or on the bench. |
| method | `public bool HasFired(string a, string b)` | 113 |  |
| method | `public bool HasFired(RecipeData recipe)` | 114 |  |
| property | `public int SatchelSize` | 115 |  |
| method | `public bool Cheat(DevCheat cheat)` | 194 | Dev cheats (Settings > Dev mode, F11). Only while the bench is being played; false when refused. They go through the run's own fields, so a cleared depth, a lost run and the offers still follow the normal path. |
| field | `public const int DevCheatAmount = 3` | 207 | How many trials or redraws a cheat adds. |
| method | `public bool Place(int handIndex, int tile)` | 209 |  |
| method | `public bool Unplace(int tile)` | 219 |  |
| method | `public bool Redraw()` | 229 | Throws away the starting materials in hand (not the bench, not discoveries) and draws again. |
| method | `public bool Deal(IReadOnlyList<string> ids)` | 246 | The tutorial: puts the starting materials in hand back and deals exactly these instead. Discoveries on the rack stay. Only while playing, on an empty bench. False, and nothing changed, when an id is not an open starting material or the satchel has too few copies of it. |
| method | `public ScoreContext NewContext()` | 260 | What a reaction's score depends on here and now (also used by the scripted player to plan). |
| method | `public List<ReactionEvent> Preview(string[] tiles)` | 267 | What this layout (9 tiles, null where empty) would do if ignited now. Nothing changes: the journal and the recipes fired this run are copied. The tutorial uses it to show a broken chain beside the real one. |
| method | `public IgniteOutcome Ignite()` | 275 |  |
| method | `public void ChooseCatalyst(string id, string drop = null)` | 387 | Takes one of the offered catalysts and descends (DepthCleared), or settles an event's gift and opens the bench (GiftOffer). With every slot held (hard rule H9) the one taken needs , a held catalyst whose slot it takes, and null skips (owner 2026-12-04, the swap). With a slot free, one must be taken (null only when nothing was left to offer) and nothing is dropped. |

## Uses
[[AspectEffects]], [[AspectInstance]], [[Bench]], [[BenchRules]], [[ChainPlanner]], [[ContentDb]], [[DevCheat]], [[Effects]], [[EventNote]], [[EventResult]], [[HeatMark]], [[IgniteOutcome]], [[IgniteResolver]], [[Journal]], [[Kind]], [[LinkPair]], [[Ops]], [[OverheatMode]], [[Rarities]], [[ReactionEvent]], [[RiskData]], [[RiskRules]], [[Rng]], [[RunAction]], [[RunActionKind]], [[RunOptions]], [[RunPhase]], [[Satchel]], [[ScoreContext]], [[Unlocks]]

## Used by
[[AutoPlayer]], [[BalanceReports]], [[BenchView]], [[CatalystChoiceView]], [[ChoiceShots]], [[EventView]], [[FxShots]], [[GameManager]], [[GoldenShots]], [[HudShots]], [[HudView]], [[IgniteSequence]], [[MenuShots]], [[Newcomer]], [[PauseMenu]], [[Profile]], [[RunInvariants]], [[RunManager]], [[RunOverView]], [[RunSave]], [[SeedChoiceView]], [[SeedCode]], [[Sim]]

## Tested by
[[CatalystSwapTests]], [[EventCadenceTests]], [[HandFanTests]], [[HotPathTests]], [[HudTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RarityTests]], [[RiskRulesTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunSaveTests]], [[RunStateTests]], [[SeedCodeTests]], [[TimedAspectTests]], [[TimedCatalystTests]], [[TutorialFlowTests]], [[TutorialTests]]
