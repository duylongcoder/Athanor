---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Support/Label.cs
tags: [code/game, kind/class]
aliases: []
---

# Label

`public sealed class Label` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Support/Label.cs:11-101`

> A line of pixel text with an optional one-pixel drop shadow. A label bound to a Lang key (Bind) rewrites itself when the language changes. Its font and drawn size follow its kind and size (Fonts).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public TextMeshPro main, shadow` | 13 |  |
| field | `public FontKind kind` | 15 | The kind and the size asked for; Fonts.SizeFor gives the points drawn. |
| field | `public int size` | 16 |  |
| method | `public void ApplyBias()` | 22 | Places the face at the font's vertical bias for its size (Fonts.Bias) and the shadow one pixel right of and below it. |
| property | `public string Key` | 44 | The lang key this label is bound to (empty: none). |
| method | `public void Bind(string textKey, params (string name, object value)[] textArgs)` | 47 | Ties the label to a key: the text is rewritten whenever the language changes. |
| method | `public void SetKey(string textKey, params (string name, object value)[] textArgs)` | 50 | Sets the key and its text together. |
| method | `public void SetSize(int points)` | 53 | Changes the size asked for, and with it the points drawn and the bias. |
| property | `public string Text` | 78 |  |
| property | `public Color Color` | 84 |  |
| property | `public float Alpha` | 86 |  |
| property | `public int Order` | 95 |  |
| property | `public float Width` | 100 |  |

## Uses
[[FontKind]], [[Fonts]], [[Loc]]

## Used by
[[CardView]], [[CatalystChoiceView]], [[ChoiceShots]], [[EventView]], [[FontSwapTool]], [[GoalRow]], [[GoalToast]], [[GoalsView]], [[HierarchyTool]], [[HudPrefabTool]], [[HudShots]], [[HudView]], [[IntroSceneTool]], [[JournalChapter]], [[JournalPrefabTool]], [[JournalRow]], [[JournalSeed]], [[JournalShots]], [[JournalView]], [[KitCard]], [[KitCardBack]], [[KitPart]], [[KitRow]], [[MenuPrefabTool]], [[MenuShots]], [[Motion]], [[OverheatMark]], [[Part]], [[PauseMenu]], [[ReactionCutscene]], [[RunOverView]], [[SeedChoiceView]], [[SettingsView]], [[SimpleCutscene]], [[Spawn]], [[TitleView]], [[Tooltip]], [[TutorialManager]], [[TutorialSequenceEditor]], [[UiButton]], [[UiKit]], [[UiKitBuilder]]

## Tested by
[[FontsTests]], [[HandFanTests]], [[HotPathTests]], [[IntroPanelTests]], [[PauseTests]], [[PrefabBakeTests]], [[RunOverDepthTests]], [[SceneBakeTests]], [[SettingsViewTests]], [[TitleWeeklyTests]]
