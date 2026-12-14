---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Boot/Save.cs
tags: [code/game, kind/class]
aliases: []
---

# Save

`public static class Save`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/Save.cs:8-89`

> Keeps the journal and the profile between sessions in PlayerPrefs (browser storage in a web build).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string Key = "athanor.journal.v1", IntroKey = "athanor.intro.v1", ProfileKey = "athanor.profile.v1", TutorialKey = "athanor.tutorial.v1",` | 10 |  |
| method | `public static Journal LoadJournal()` | 14 | The saved journal; an empty one when nothing is saved or what is saved cannot be read. |
| method | `public static void StoreJournal(Journal journal)` | 24 |  |
| method | `public static Profile LoadProfile(ContentDb db)` | 34 | The saved profile (stats, goals done, items won); a new one with a reward seed of its own when nothing is saved or what is saved cannot be read. Anything the content no longer has is dropped. |
| method | `public static void StoreProfile(Profile profile)` | 45 |  |
| method | `public static void ResetProfile()` | 52 | Forgets goals, unlocks and stats. The journal is kept. |
| method | `public static Settings LoadSettings()` | 59 | The saved settings; defaults when nothing is saved or what is saved cannot be read (Settings.FromJson never throws). |
| method | `public static void StoreSettings(Settings settings)` | 64 |  |
| property | `public static int WeekAsked` | 77 | The week (WeeklyRun.WeekOf) the run of the week was last offered; int.MinValue when never. |
| property | `public static bool IntroSeen` | 83 |  |
| method | `public static void SetIntroSeen(bool v)` | 84 |  |
| property | `public static bool TutorialDone` | 87 | The tutorial was played to its end (or skipped). See TutorialGate.ShouldRun. |
| method | `public static void SetTutorialDone(bool v)` | 88 |  |

## Uses
[[ContentDb]], [[Journal]], [[Profile]], [[ProfileData]], [[Settings]]

## Used by
[[AtlasBuilder]], [[ChoicePrefabTool]], [[ChoiceShots]], [[FxShots]], [[GoldenShots]], [[HudPrefabTool]], [[HudShots]], [[JournalPrefabTool]], [[JournalShots]], [[MenuPrefabTool]], [[MenuShots]], [[ProgressManager]], [[RunManager]], [[SaveManager]], [[Sheet]], [[StarShots]], [[TutorialRules]], [[UiKit]], [[UiKitBuilder]], [[UiKitShots]], [[ViewCapture]]

## Tested by
[[PauseTests]], [[SaveTests]], [[SettingsHapticsTests]], [[TutorialFlowTests]]
