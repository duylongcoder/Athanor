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

# Profile

`public sealed class Profile`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Profile.cs:18-190`

> What the player keeps between runs besides the journal: counters, completed goals and the locked starters and catalysts won from them.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public int RunsStarted, RunsWon, WonNoRedraw, DepthReached, Ignites, ChainLongest, ComboLargest` | 20 |  |
| field | `public long BestIgnite` | 21 |  |
| field | `public int RewardSeed` | 24 |  |
| field | `public string LastLore` | 26 | The id of the last Lore event the player was shown (kept across runs), or null. A run leaves it out of its next draw. |
| ctor | `public Profile(int rewardSeed = 1)` | 33 |  |
| property | `public IReadOnlyCollection<string> Completed` | 35 |  |
| property | `public IReadOnlyCollection<string> UnlockedStarters` | 36 |  |
| property | `public IReadOnlyCollection<string> UnlockedCatalysts` | 37 |  |
| property | `public IReadOnlyList<RewardLogData> Rewards` | 38 |  |
| property | `public IReadOnlyList<string> Planted` | 40 | The WorldSeeds made so far, in the order they were first made. Only WorldSeed ids ever get in. |
| property | `public bool PlantedAny` | 42 | At least one WorldSeed was made: the seed page of the Journal is unlocked. |
| method | `public IReadOnlyList<int> ChaptersOf(string seed)` | 44 | The numbers (1 to 8) of this WorldSeed's ending chapters collected so far, ascending. |
| method | `public int BestPlantDepth(string seed)` | 46 | The deepest this WorldSeed was planted; 0 when it was not (or only before depths were kept). |
| property | `public IReadOnlyList<ChapterDraw> LastChapters` | 48 | What the run that ended last drew, in order, for the ending screen; empty when it planted nothing. Not saved. |
| method | `public bool IsComplete(string goalId)` | 49 |  |
| property | `public int Level` | 51 | The player's level (DECISIONS D08): 1, plus one for each goal completed. Each level up is a goal, and each goal unlocks an item. |
| method | `public bool HasUnlocked(string id)` | 52 |  |
| method | `public string RewardOf(string goalId)` | 54 | The item a completed goal gave, or null. |
| method | `public void RunStarted()` | 58 |  |
| method | `public void EventShown(EventData e)` | 61 | Call when an event is shown. Only Lore events are remembered. |
| method | `public void DepthBegan(int depth)` | 63 |  |
| method | `public void IgniteResolved(IgniteOutcome outcome)` | 65 |  |
| method | `public void RunEnded(RunState run)` | 78 | Call once when a run reaches Won or Lost. |
| method | `public long Stat(string id, ContentDb db, Journal journal)` | 100 |  |
| method | `public long Progress(GoalData goal, ContentDb db, Journal journal)` | 119 | How far a goal is, capped at its target. |
| method | `public List<GoalReward> Evaluate(ContentDb db, Journal journal)` | 126 | Completes every goal whose target has been reached, in the order of the content file, and draws each one's reward from the items still locked in its bucket. |
| method | `public ProfileData ToData()` | 148 |  |
| method | `public static Profile FromData(ProfileData d, ContentDb db = null, int freshSeed = 1)` | 158 | Never throws: anything malformed or no longer in the content is skipped. db may be null (nothing is checked). |

## Uses
[[ChapterDraw]], [[ContentDb]], [[GoalReward]], [[IgniteOutcome]], [[Journal]], [[JournalPages]], [[ProfileData]], [[Rarities]], [[RiskRules]], [[Rng]], [[RunPhase]], [[RunState]], [[StatIds]]

## Used by
[[ChoiceShots]], [[GameManager]], [[GoalsView]], [[GoldenShots]], [[JournalShots]], [[JournalView]], [[ProgressManager]], [[ProgressManagerEditor]], [[RunOverView]], [[Save]], [[Sim]], [[Unlocks]]

## Tested by
[[ContentTests]], [[JournalPagesTests]], [[JournalSeedPageTests]], [[LoreTests]], [[ManagerBootTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RiskRulesTests]], [[RulesTests]], [[RunStateTests]], [[SaveTests]], [[TutorialFlowTests]], [[WeeklyRunTests]]
