---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/Kit/KitPart.cs
tags: [code/game, kind/class]
aliases: []
---

# KitPart

`public class KitPart` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/Kit/KitPart.cs:11-95`

> A part of the shared UI kit (Prefabs/Parts/Kit). Its origin is its top-left corner, so it always stands on whole pixels; Resize lays its pieces out again for a new size without stretching their pixel art.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int Layers = 5` | 14 | Sorting orders one part takes, from its base order up. Something placed on a part starts at base + Layers. |
| property | `public struct Piece` | 21 | One piece and where it goes (art px, y down, from the part's top-left): from and to are shares of the part's size, fromPx and toPx are pixels added to them. A sprite fills the rectangle; text (or a group that holds it) stands with its baseline at the rectangle's top-left. |
| property | `public Vector2Int Size` | 28 | The part's size in pixels. |
| property | `public Label Text` | 30 | The part's main text; null when it has none. |
| method | `protected virtual void OnEnable()` | 32 |  |
| method | `protected virtual void OnDisable()` | 33 |  |
| method | `public void Resize(int w, int h)` | 37 | Gives the part a new size; its top-left corner stays where it is. |
| method | `public virtual void Layout()` | 40 | Puts every piece in its place for the size and the language's font. |
| method | `protected static void Fill(SpriteRenderer r, float x, float y, float w, float h)` | 58 | Covers a rectangle of the part (art px, y down) with a sprite: a nine-slice keeps its corners, the flat "dot" and the soft glow are scaled. |
| method | `protected static void Centre(SpriteRenderer r, Sprite sprite, int x, int y, int scale)` | 66 | Centres an icon on a point of the part at a whole scale, with its edges on whole pixels. A null sprite hides it. |
| method | `protected static void Wrap(Label label, int width)` | 76 | Wraps a label at a width. |
| method | `public static int Ascent(Label label)` | 82 | Pixels from a label's origin down to its first baseline, in the font it has in this language (its vertical bias included). |
| method | `public Tween DropIn()` | 89 | The entrance the screens' panels share: it drops in from 60 px above with a small overshoot, also while the game is paused. |

## Uses
[[Clickable]], [[Fonts]], [[Label]], [[Loc]], [[Motion]]

## Used by
[[ChoiceShots]], [[EventView]], [[GoalsView]], [[HudPrefabTool]], [[HudShots]], [[HudView]], [[JournalShots]], [[JournalView]], [[KitChip]], [[KitFit]], [[KitGauge]], [[KitRow]], [[KitTouch]], [[MenuPrefabTool]], [[MenuShots]], [[Part]], [[PauseMenu]], [[RunOverView]], [[SettingsView]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]]
