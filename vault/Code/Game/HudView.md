---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Bench/HudView.cs
tags: [code/game, kind/class]
aliases: []
---

# HudView

`public sealed class HudView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Bench/HudView.cs:8-316`

> The panels round the bench: depth and potency, catalysts, trials and redraws, the last-reaction note, journal and Ignite.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public event Action IgniteClicked, JournalClicked, RedrawClicked, PauseClicked` | 10 |  |
| property | `public int HoveredCatalyst` | 12 | Catalyst socket index the pointer is over, or -1. |
| property | `public bool RedrawHovered` | 13 |  |
| property | `public bool PauseHovered` | 15 | The pointer is over the pause button's 44x44 hit box. |
| field | `public const int PauseOrder = 650` | 17 | The pause button's sort order. |
| property | `public int HoveredAspect` | 19 | Index of the held aspect the pointer is over (in the strip under the depth panel), or -1. |
| property | `public bool SeedHovered` | 21 | The pointer is over the seed slot, or over the legend of the Overheat marks. |
| property | `public bool OverheatHovered` | 22 |  |
| field | `public const int MaxCatalysts = 6, MaxAspects = 3` | 24 | The most catalysts the sockets can show: four from clearing depths and two from shrines. |
| method | `public void SetPauseShown(bool shown)` | 75 | Shows or hides the pause button (and its hit box): shown only while the bench is the player's. |
| property | `public bool PauseShown` | 81 |  |
| property | `public Rect RedrawRect` | 92 | The Redraw and the pause button in art space (top-left origin). |
| property | `public Rect PauseRect` | 93 |  |
| property | `public Vector3 PotencyPosition` | 95 | Where light flying to the potency lands: the bar. |
| method | `public Vector3 CatalystAnchor(int i)` | 97 | Where a tooltip points: the middle of what it is about. |
| method | `public Vector3 AspectAnchor(int i)` | 98 |  |
| property | `public Vector3 RedrawAnchor` | 99 |  |
| property | `public Vector3 PauseAnchor` | 100 |  |
| property | `public Vector3 SeedAnchor` | 101 |  |
| property | `public Vector3 OverheatAnchor` | 102 |  |
| method | `public static bool CanRedraw(RunState run)` | 104 | The Redraw button is live: a redraw is left and the bench is being played (not an offer, not a cleared depth). |
| method | `public static string Number(long n)` | 105 |  |
| method | `public static string Multiplier(double x)` | 107 | 1.5 in English, 1,5 in Vietnamese: what a carried seed multiplies the score by. |
| method | `public void Bind()` | 114 | Hooks the buttons and slots to the hover and click handlers. Once per instance. |
| method | `public void Show(RunState run, ContentDb db, Journal journal, bool inputEnabled, bool keepRedraw = false, int atDepth = 0)` | 156 | Everything except the potency number, which is animated separately. keepRedraw leaves the Redraw button and its counter as they are: GameManager.Resolve passes it while an Ignite plays out, so they do not show the outcome early. atDepth names the next depth while the run still stands on the cleared one (the descent shows the bench arrived, before the catalyst is chosen): its number, name and target, no leftovers of the old depth's event, potency 0; the rest is the run's as it is. |
| method | `public void ShowOverheat(int surge)` | 222 | Shows what the Overheat marks mean while a tile is hot (surge: what a Surge multiplies a reaction by), or hides it (0). |
| method | `public void SetPotency(long value, bool instant = false)` | 228 |  |
| method | `public void Note(ReactionEvent e, ContentDb db)` | 231 | Writes one reaction on the note: what went in, what came of it and its potency. |
| method | `public void Hint(HintData h, ContentDb db)` | 247 |  |
| method | `public static string HintLine(HintData h, ContentDb db, bool withName = true)` | 254 | "Ember Coal stirs near a potion.", or for a recipe the bench was too dull for, "Ember Coal needs heat 14." |
| method | `public void Bump()` | 262 | A short kick of the potency number when points land on it. |
| method | `public void ClearNote()` | 264 |  |
| method | `public void Tick(float deltaTime)` | 272 | One frame of the HUD. Idle frames build no string: the potency text is formatted only when the rounded number changes and placed only when a width does. Only the glows (Ignite while it is live, the bar's tip near the target) are written every frame. |

## Uses
[[Art]], [[Clickable]], [[ContentDb]], [[Journal]], [[JournalPages]], [[KitGauge]], [[KitPart]], [[KitSlot]], [[Label]], [[Loc]], [[Palette]], [[Px]], [[ReactionEvent]], [[RunPhase]], [[RunState]], [[UiButton]]

## Used by
[[BenchView]], [[FontSwapTool]], [[GoldenShots]], [[HudPrefabTool]], [[IgniteSequence]], [[JournalView]], [[ReactionCutscene]], [[TutorialManager]]

## Tested by
[[HotPathTests]], [[HudTests]], [[LayoutPinTests]], [[PrefabBakeTests]]
