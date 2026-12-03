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
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/ContentDb.cs:10-276`

> Validated, indexed view of the game's content.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int MinItems = 2, MaxItems = 5, MaxCopies = 2, MinReactivity = 1, MaxReactivity = 10` | 19 |  |
| ctor | `public ContentDb(ContentData data)` | 23 |  |
| property | `public RulesData Rules` | 155 | The tuning numbers from the content assets. |
| property | `public int FinalDepth` | 158 | The last depth of a run: the number of named depths. |
| method | `public List<string> LockedIn(string rewardKind, string rarity)` | 184 | The locked items of one reward bucket, by id. |
| property | `public IReadOnlyList<MaterialData> Starters` | 192 |  |
| property | `public IReadOnlyList<MaterialData> Materials` | 193 |  |
| property | `public IReadOnlyList<RecipeData> Recipes` | 194 |  |
| property | `public IReadOnlyList<CatalystData> Catalysts` | 195 |  |
| property | `public IReadOnlyList<GoalData> Goals` | 196 |  |
| property | `public IReadOnlyList<AspectData> Aspects` | 197 |  |
| property | `public IReadOnlyList<EventData> Events` | 198 |  |
| property | `public int NoEventWeight` | 199 |  |
| method | `public int RarityWeight(string rarity)` | 202 | The draw weight of a rarity (rarityWeights, or 1 when the field is missing). |
| property | `public bool UniformRarity` | 205 | True when the weights are all equal (or missing): draws then keep the plain uniform shuffle. |
| method | `public List<CatalystData> DrawCatalysts(List<CatalystData> pool, int n, Rng rng)` | 208 | Removes and returns up to n catalysts from pool by rarity weight, without replacement. Uniform weights shuffle exactly as before. |
| method | `public CatalystData PickCatalyst(IList<CatalystData> pool, Rng rng)` | 217 | One catalyst from pool by rarity weight (uniform when the weights are missing or all zero in the pool). |
| method | `public CatalystData Catalyst(string id)` | 226 |  |
| property | `public string Ultimate` | 227 |  |
| method | `public bool IsUltimate(string id)` | 229 | Making this material wins the run: any WorldSeed (by rarity), or the one id the content names (the small test fixtures, whose tiers stop short of a WorldSeed). |
| method | `public MaterialData Material(string id)` | 231 |  |
| method | `public bool Has(string id)` | 232 |  |
| method | `public Kind KindOf(string id)` | 233 |  |
| method | `public IEnumerable<string> PartnersOf(string id)` | 234 |  |
| method | `public int Reactivity(string id)` | 236 |  |
| method | `public int TotalReactivity(RecipeData r)` | 237 |  |
| method | `public string KeyOf(RecipeData r)` | 238 |  |
| method | `public int Company(RecipeData r)` | 241 | How much Reaction Index a recipe needs from materials beside its hub that are not part of it. |
| method | `public IReadOnlyList<RecipeData> RecipesContaining(string id)` | 244 | Recipes this material is an ingredient of: largest first, then highest total reactivity. |
| method | `public bool TryCombo(IEnumerable<string> items, out RecipeData recipe)` | 247 | The recipe for exactly these materials, in any order. Does not look at minReactivity. |
| method | `public bool TryReact(string a, string b, out string result)` | 249 |  |
| method | `public int TargetFor(int depth)` | 257 | Potency needed to clear a depth; 0 where there is none (depth 5). |
| method | `public string DepthName(int depth)` | 263 |  |
| method | `public long BasePotency(int tier)` | 270 | Base potency of a material tier, from rules.potencyByTier; a tier past the table uses its last entry. |
| method | `public static string PairKey(string a, string b)` | 272 |  |
| method | `public static string ComboKey(IEnumerable<string> items)` | 275 | The journal's name for a recipe: its materials sorted and joined with '+'. |

## Uses
[[AspectEffects]], [[ContentData]], [[Effects]], [[Kind]], [[Ops]], [[Rarities]], [[Rng]], [[RulesData]], [[StatIds]]

## Used by
[[AutoPlayer]], [[BalanceReports]], [[BenchRules]], [[BenchView]], [[ChainPlanner]], [[ContentManager]], [[ContentValidation]], [[GameManager]], [[GoalToast]], [[GoalsView]], [[GoldenShots]], [[HudView]], [[IgniteResolver]], [[IgniteSequence]], [[Journal]], [[JournalPages]], [[JournalShots]], [[JournalView]], [[Loc]], [[MaterialDefinition]], [[Newcomer]], [[Profile]], [[ProgressManager]], [[ReactionCutscene]], [[RunInvariants]], [[RunOverView]], [[RunSave]], [[RunState]], [[RunStats]], [[Save]], [[ScoreParts]], [[SeedCode]], [[Sim]], [[StarShots]], [[Unlocks]], [[WeeklyRun]], [[Wording]]

## Tested by
[[ChainTests]], [[ContentDatabaseTests]], [[ContentTests]], [[EndingLinesTests]], [[HotPathTests]], [[HudTests]], [[IgniteTests]], [[JournalPagesTests]], [[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[JournalTests]], [[JournalViewPagingTests]], [[LoreTests]], [[PauseTests]], [[Phase3Tests]], [[PrefabBakeTests]], [[RarityReportTests]], [[RarityStarsTests]], [[RarityTests]], [[RoleSimTests]], [[RulesTests]], [[RunInvariantsTests]], [[RunOverDepthTests]], [[RunSaveStoreTests]], [[RunSaveTests]], [[RunStateTests]], [[SaveTests]], [[SceneBakeTests]], [[SeedCodeTests]], [[TierScaleTests]], [[TutorialFlowTests]], [[TutorialStepsBakeTests]], [[TutorialTests]], [[WeeklyRunTests]]
