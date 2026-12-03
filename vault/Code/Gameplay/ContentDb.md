---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/ContentDb.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# ContentDb

`public sealed class ContentDb`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentDb.cs:10-304`

> Validated, indexed view of the game's content.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int MinItems = 2, MaxItems = 5, MaxCopies = 2, MinReactivity = 1, MaxReactivity = 10` | 19 |  |
| ctor | `public ContentDb(ContentData data)` | 23 |  |
| property | `public RulesData Rules` | 155 | The tuning numbers from the content assets. |
| property | `public int FinalDepth` | 158 | The last depth of a run: the number of named depths. |
| method | `public List<string> LockedIn(string rewardKind, string rarity)` | 189 | The locked items of one reward bucket, by id. |
| property | `public IReadOnlyList<MaterialData> Starters` | 197 |  |
| property | `public IReadOnlyList<MaterialData> Materials` | 198 |  |
| property | `public IReadOnlyList<RecipeData> Recipes` | 199 |  |
| property | `public IReadOnlyList<CatalystData> Catalysts` | 200 |  |
| property | `public IReadOnlyList<GoalData> Goals` | 201 |  |
| property | `public IReadOnlyList<AspectData> Aspects` | 202 |  |
| property | `public IReadOnlyList<EventData> Events` | 203 |  |
| property | `public int NoEventWeight` | 204 |  |
| method | `public int RarityWeight(string rarity)` | 207 | The draw weight of a rarity (rarityWeights, or 1 when the field is missing). |
| property | `public bool UniformRarity` | 210 | True when the weights are all equal (or missing): draws then keep the plain uniform shuffle. |
| method | `public List<CatalystData> DrawCatalysts(List<CatalystData> pool, int n, Rng rng)` | 213 | Removes and returns up to n catalysts from pool by rarity weight, without replacement. Uniform weights shuffle exactly as before. |
| method | `public CatalystData PickCatalyst(IList<CatalystData> pool, Rng rng)` | 222 | One catalyst from pool by rarity weight (uniform when the weights are missing or all zero in the pool). |
| method | `public CatalystData Catalyst(string id)` | 231 |  |
| property | `public string Ultimate` | 232 |  |
| method | `public bool IsUltimate(string id)` | 234 | Making this material wins the run: any WorldSeed (by rarity), or the one id the content names (the small test fixtures, whose tiers stop short of a WorldSeed). |
| method | `public MaterialData Material(string id)` | 236 |  |
| method | `public bool Has(string id)` | 237 |  |
| method | `public Kind KindOf(string id)` | 238 |  |
| method | `public IEnumerable<string> PartnersOf(string id)` | 239 |  |
| method | `public int Reactivity(string id)` | 241 |  |
| method | `public int TotalReactivity(RecipeData r)` | 242 |  |
| method | `public string KeyOf(RecipeData r)` | 243 |  |
| method | `public int Company(RecipeData r)` | 246 | How much Reaction Index a recipe needs from materials beside its hub that are not part of it. |
| method | `public IReadOnlyList<RecipeData> RecipesContaining(string id)` | 249 | Recipes this material is an ingredient of: largest first, then highest total reactivity. |
| method | `public bool TryCombo(IEnumerable<string> items, out RecipeData recipe)` | 252 | The recipe for exactly these materials, in any order. Does not look at minReactivity. |
| method | `public bool TryReact(string a, string b, out string result)` | 254 |  |
| method | `public long TargetFor(int depth)` | 262 | Potency needed to clear a depth; 0 where there is none (the final depth, or outside the run). |
| method | `public string DepthName(int depth)` | 291 |  |
| method | `public long BasePotency(int tier)` | 298 | Base potency of a material tier, from rules.potencyByTier; a tier past the table uses its last entry. |
| method | `public static string PairKey(string a, string b)` | 300 |  |
| method | `public static string ComboKey(IEnumerable<string> items)` | 303 | The journal's name for a recipe: its materials sorted and joined with '+'. |

## Uses
[[AspectEffects]], [[ContentData]], [[Effects]], [[Kind]], [[Ops]], [[Rarities]], [[Rng]], [[RulesData]], [[StatIds]]

## Used by
[[AutoPlayer]], [[BalanceReports]], [[BenchRules]], [[BenchView]], [[ChainPlanner]], [[Checkpoint]], [[ContentManager]], [[ContentValidation]], [[GameManager]], [[GoalToast]], [[GoalsView]], [[GoldenShots]], [[HudView]], [[IgniteResolver]], [[IgniteSequence]], [[Journal]], [[JournalPages]], [[JournalShots]], [[JournalView]], [[Loc]], [[MaterialDefinition]], [[Newcomer]], [[Profile]], [[ProgressManager]], [[ReactionCutscene]], [[RunInvariants]], [[RunOverView]], [[RunSave]], [[RunState]], [[RunStats]], [[Save]], [[ScoreParts]], [[SeedCode]], [[Sim]], [[StarShots]], [[Unlocks]], [[WeeklyRun]], [[Wording]]

## Tested by
[[ChainTests]], [[CheckpointTests]], [[ContentDatabaseTests]], [[ContentTests]], [[EndingLinesTests]], [[HandFanTests]], [[HotPathTests]], [[HudTests]], [[IgniteTests]], [[JournalPagesTests]], [[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[JournalTests]], [[JournalViewPagingTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RarityStarsTests]], [[RarityTests]], [[RoleSimTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunOverDepthTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[RunStateTests]], [[SaveTests]], [[SceneBakeTests]], [[SeedCodeTests]], [[TierScaleTests]], [[TutorialFlowTests]], [[TutorialStepsBakeTests]], [[TutorialTests]], [[WeeklyRunTests]]
