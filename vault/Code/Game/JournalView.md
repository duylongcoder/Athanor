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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/JournalView.cs:13-394`

> The journal. Materials page: every material in one grid (a silhouette until it has been made), and for the selected one its reactions found so far as pictures, how many are still to be found, and its hints. Seeds page: the three WorldSeeds with their ending chapters.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action Closed` | 45 |  |
| property | `public bool IsOpen` | 46 |  |
| property | `public Label Title` | 98 | The selected material's name. |
| property | `public Clickable CloseClick` | 100 | The "Close" link at the top right of the book. |
| property | `public KitLink Pager` | 102 | The "1/2 >" link over the recipe lines; off while they fit on one page. |
| property | `public KitTab MaterialsTab` | 103 |  |
| property | `public KitTab SeedsTab` | 104 |  |
| property | `public IReadOnlyList<JournalRow> Rows` | 106 | The recipe and hint lines of the selected material's page, the seeds' cards and the lines of the open seed's chapter list. |
| property | `public IReadOnlyList<JournalSeed> Seeds` | 107 |  |
| property | `public IReadOnlyList<JournalChapter> ChapterRows` | 108 |  |
| property | `public string OpenChapterText` | 110 | The text of the open chapter; null while the list shows. |
| property | `public int UnknownCells` | 112 | How many "?" cells the selected material's page shows, and the words beside them. |
| property | `public string UnknownText` | 113 |  |
| property | `public string FoundText` | 115 | "Found n/total reactions". |
| method | `public void Bind(ContentDb content)` | 121 | Takes the content and makes one cell per material from the JournalCell part (cells are not baked: a new material needs its cell). Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public void Open(Journal book, Func<string, bool> openStarters = null, Profile seedLog = null)` | 180 | openStarters: which starting materials the player may use (null: all of them); seedLog: whose planted seeds and chapters to show (null: none). |
| method | `public void Close()` | 210 |  |
| method | `public Rect ShowMaterial(string id)` | 231 | Opens the page of a material and returns the rectangle of its cell in the grid. A WorldSeed opens its card on the seeds page. |
| method | `public Rect CellRect(string id)` | 240 | The cell of a material, without opening its page. |
| property | `public Rect IndexRect` | 246 | The page's reactivity line and its pips. |
| property | `public Rect RecipesRect` | 248 | The recipe lines of the page. |
| property | `public Rect HintsRect` | 250 | The latest hints under the grid. |

## Uses
[[Art]], [[Clickable]], [[ContentDb]], [[Cue]], [[HudView]], [[Journal]], [[JournalCell]], [[JournalChapter]], [[JournalPages]], [[JournalRow]], [[JournalSeed]], [[Kind]], [[KitChip]], [[KitColors]], [[KitLink]], [[KitPart]], [[KitTab]], [[KitTouch]], [[Label]], [[Loc]], [[Palette]], [[Profile]], [[Px]], [[Rarities]], [[RiskData]], [[RiskRules]], [[Sfx]], [[Wording]]

## Used by
[[GameManager]], [[GoldenShots]], [[JournalPrefabTool]], [[JournalShots]], [[TutorialManager]]

## Tested by
[[JournalGridTests]], [[JournalRecipeIconTests]], [[JournalSeedPageTests]], [[LayoutPinTests]], [[PrefabBakeTests]], [[SceneBakeTests]], [[TutorialStepsBakeTests]]
