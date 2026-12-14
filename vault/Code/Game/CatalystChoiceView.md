---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/CatalystChoiceView.cs
tags: [code/game, kind/class]
aliases: []
---

# CatalystChoiceView

`public sealed class CatalystChoiceView` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/CatalystChoiceView.cs:24-436`

> Pick one card. After a depth: three catalysts face up and a sealed one, with the six slots held below; with every slot held the card taken replaces one of them, or none. At the start of a run and of depths 3 and 5: three aspects, each showing the tile it would land on.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string OpenHook =` | 33 | The development-build log line once the dealt cards take a click (tools/web/webtest.mjs and descents.mjs click a card after it). Not "[choice] ...": descents.mjs counts that one from GameManager.Descend. |
| property | `public struct CardRow` | 37 | One card's size, the gap between cards and the top of the row (art px), stored in CatalystChoice.prefab. |
| property | `public struct Timing` | 42 | The row of catalysts, and the row of aspects: their rules are longer, so their cards are larger. The chooser's motion in seconds: the shade, a card's flight and the wait between two, the others falling away, the chosen card to the middle, the wait before the sealed card turns and its turn, the new catalyst into its slot, the fade out, and the flash on a pick. |
| property | `public struct Layout` | 45 | The chooser's distances (px) and looks: the shade's alpha, how far below home cards start and fall to, the hover lift and its speed, how small a card gets on its way into a slot, the colour of an aspect's cost, the pick burst. |
| method | `public Label CardName(int i)` | 90 | The name label of card i. |
| method | `public KitCard CardFace(int i)` | 92 | Card i, for what its strip and text say. |
| property | `public KitCardBack SealedBack` | 94 | The sealed card's back. |
| method | `public KitSlot HeldSlot(int i)` | 96 | A held slot: with every slot held, the one the new catalyst goes into. |
| property | `public UiButton Keep` | 98 | Keeps every held catalyst and passes the new one. |
| property | `public UiButton Continue` | 100 | Goes on after ash. |
| method | `public void Bind(FxRefs effects)` | 105 | Hooks the clicks. GameManager calls it once at start; a test calls it after instantiating the prefab. |
| method | `public IEnumerator Choose(RunState run, Action<string, string> done, float autoAfter = -1)` | 150 | The catalyst offer of a cleared depth, or an event's gift when every slot is held. done gets what RunState.ChooseCatalyst takes: the catalyst (null: none) and the held one it replaces. The sealed card is turned over on the run at once. autoAfter >= 0 takes the first card after that many seconds, or keeps what is held when every slot is (scripted play). |
| method | `public IEnumerator Choose(IReadOnlyList<AspectInstance> offer, Action<string> done, float autoAfter = -1)` | 210 | The aspects offered at the start of a run and of depths 3 and 5. |
| method | `public IEnumerator Choose(string title, string line, IReadOnlyList<ChoiceCard> offer, Action<string> done, float autoAfter = -1)` | 224 | Shows up to three cards, nothing held below them, and waits for a pick. autoAfter >= 0 takes the first card after that many seconds (scripted play). |

## Uses
[[Anim]], [[Art]], [[AspectEffects]], [[AspectInstance]], [[Bench]], [[BurstSpec]], [[ChoiceCard]], [[Cue]], [[Dev]], [[Fade]], [[FxRefs]], [[KitCard]], [[KitCardBack]], [[KitSlot]], [[KitTouch]], [[Label]], [[Loc]], [[Motion]], [[Palette]], [[Px]], [[Rarities]], [[RunPhase]], [[RunState]], [[Sfx]], [[Sparks]], [[UiButton]], [[Wording]]

## Used by
[[ChoicePrefabTool]], [[ChoiceShots]], [[FontSwapTool]], [[GameManager]], [[GoldenShots]]

## Tested by
[[ChoiceHookTests]], [[LayoutPinTests]], [[PrefabBakeTests]]
