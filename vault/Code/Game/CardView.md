---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Bench/CardView.cs
tags: [code/game, kind/class]
aliases: []
---

# CardView

`public sealed class CardView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Bench/CardView.cs:7-135`

> A starting material in the hand, drawn as a parchment card.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int W = 74, H = 70` | 9 |  |
| field | `public const float TextInset = 2` | 11 | The lettering of a fanned card starts at least this far inside the card's left edge (the frame's border), never over the card before. |
| field | `public int handIndex` | 12 |  |
| field | `public string id` | 13 |  |
| field | `public Vector3 home` | 15 |  |
| field | `public bool Lifted, Selected, Dimmed` | 16 |  |
| method | `public void Show(MaterialData m, int order)` | 45 | The per-material part of a card: its icon and glow, name (one or two lines), kind, rarity stars and sorting order. |
| method | `public void Fan(float visible, int front)` | 75 | In a hand too wide to lay side by side the next card covers this one's right. visible is the width left showing: the name and the icon move to the middle of it. While the card is pointed at or picked it comes to the front (order front) and reads as a whole card again. |
| method | `public void DealIn(float wait)` | 101 | Starts below the screen and slides up after a short stagger. |
| method | `public bool Contains(Vector2 world)` | 103 |  |
| method | `public void Tick(float deltaTime)` | 112 | One frame of the card. A card at rest writes nothing: the position, slide, frame sprite and alpha are written only when they change. |

## Uses
[[Art]], [[Kind]], [[KindColors]], [[Label]], [[Loc]], [[Px]], [[Rarities]], [[RarityStars]]

## Used by
[[BenchView]], [[HudPrefabTool]], [[HudShots]], [[MenuShots]], [[StarShots]]

## Tested by
[[HandFanTests]], [[HotPathTests]], [[LayoutPinTests]], [[PrefabBakeTests]], [[RarityStarsTests]]
