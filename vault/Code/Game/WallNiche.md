---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/WallNiche.cs
tags: [code/game, kind/class]
aliases: []
---

# WallNiche

`public sealed class WallNiche` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/WallNiche.cs:9-75`

> The niche in the workshop wall beside an event, the seed choice and the run summary: one thing on a pedestal in a light of its own. Each of the seven event types has its light (mock 2026-12, screens.js niche). Its origin is its top-left corner.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int W = 150, H = 240, LightX = 75, LightY = 132` | 12 | The niche's size, and where its light stands (art px from its top-left corner, y down). |
| property | `public bool Rays` | 26 | Beams around the thing: a find, a boon, or something won. |
| property | `public float Dim` | 28 | How bright its light is: 1, or less for something spent. |
| property | `public SpriteRenderer Icon` | 30 | The thing on the pedestal. |
| method | `public void Show(string type, Color color, Sprite sprite)` | 33 | The light and the thing in it. type is an event type (Choice, Gamble, Find, Shrine, Hazard, Boon, Lore). |
| method | `public void Tick(float t)` | 48 | The niche at a moment of its idle loop, in seconds. |

## Uses
[[Px]]

## Used by
[[ChoicePrefabTool]], [[EventView]], [[RunOverView]], [[SeedChoiceView]]
