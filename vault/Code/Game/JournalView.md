---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/JournalView.cs
tags: [code/game, kind/class]
aliases: []
---

# JournalView

`public sealed class JournalView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs:14-474`

> The journal: every material as an icon (a silhouette until it has been made), and for the selected one the reactions found so far, how many are still unknown, and any hints collected.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public struct Grid` | 20 | The book's grid and its right-hand page (art px, y down), stored in Journal.prefab; the numbers match JOURNAL in tools/art/ui.mjs. |
| field | `public event Action Closed` | 45 |  |
| property | `public bool IsOpen` | 46 |  |
| field | `public const int PerPage = JournalPages.PerPage` | 49 | Materials on one page of the grid: the page model's number (6 rows of Cols). |
| property | `public Label Title` | 91 | The selected material's name on the right-hand page. |
| property | `public Clickable CloseClick` | 93 | The "Close" click at the top right of the book. |
| property | `public Clickable PrevClick` | 95 | The "previous page" and "next page" clicks beside the page label; each is off (not clickable) at its end. |
| property | `public Clickable NextClick` | 96 |  |
| property | `public int Page` | 98 | The page number now showing (0 based) and the number of pages. |
| property | `public int PageCount` | 99 |  |
| property | `public Label BandTitle` | 101 | The rarity band's title, the group header, the right-hand page's rarity word and the page label. |
| property | `public Label GroupLabel` | 103 | The small header over the grid's first row: "MATERIALS", or "STARTERS" on a page that opens with starters. |
| property | `public Label PageTier` | 104 |  |
| property | `public Label PageLabel` | 105 |  |
| method | `public string LineText(int k)` | 107 | The text of line k of the right-hand page, and the icons now drawn in the recipe lines (line, material id), in reading order. |
| property | `public string MaterialsCountText` | 109 | The "n / total" under the grid. |
| method | `public IReadOnlyList<(int line, string id)> LineIcons` | 110 |  |
| property | `public Clickable SeedsClick` | 112 | The Seeds / Back button of the top bar. Its object is off (nothing drawn, nothing to click) until a seed is planted. |
| property | `public bool SeedsTabShown` | 113 |  |
| property | `public bool SeedPage` | 115 | True while the seed page shows; the seeds it lists (planting order); the seed icons drawn in its grid. |
| property | `public IReadOnlyList<string> SeedsListed` | 116 |  |
| property | `public IEnumerable<string> SeedIconsDrawn` | 117 |  |
| method | `public void Bind(ContentDb content)` | 123 | Takes the content and makes one cell per material from the JournalCell part (cells are not baked: a new material needs its cell). Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public void Open(Journal book, Func<string, bool> openStarters = null, IReadOnlyList<string> planted = null)` | 215 | openStarters: which starting materials the player may use; null means all of them. |
| method | `public void Close()` | 299 |  |
| method | `public Rect ShowMaterial(string id)` | 312 | Opens the page of a material (its cell picked) and returns the rectangle of its cell in the grid. |
| method | `public Rect CellRect(int i)` | 319 | The cell of cell number i in the grid of its page (art space). |
| method | `public Rect CellRect(string id)` | 321 | The cell of a material by id, without opening its page. |
| property | `public Rect IndexRect` | 323 | The page's line "heat/ reactivity" and its pips. |
| property | `public Rect RecipesRect` | 325 | The recipe lines of the page. |
| property | `public Rect HintsRect` | 327 | The latest hints under the grid. |

## Uses
[[Art]], [[Clickable]], [[ContentDb]], [[Cue]], [[HudView]], [[Journal]], [[JournalCell]], [[JournalPage]], [[JournalPages]], [[Kind]], [[Label]], [[Loc]], [[Palette]], [[Px]], [[Rarities]], [[RarityStars]], [[Sfx]], [[Spawn]], [[Wording]]

## Used by
[[GameManager]], [[GoldenShots]], [[JournalPrefabTool]], [[JournalShots]], [[TutorialManager]]

## Tested by
[[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[JournalViewPagingTests]], [[LayoutPinTests]], [[PrefabBakeTests]], [[SceneBakeTests]], [[TutorialStepsBakeTests]]
