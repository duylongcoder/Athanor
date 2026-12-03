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
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Boot/Save.cs:8-116`

> Keeps the journal and the profile between sessions in PlayerPrefs (browser storage in a web build).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const string Key = "athanor.journal.v1", IntroKey = "athanor.intro.v1", ProfileKey = "athanor.profile.v1", TutorialKey = "athanor.tutorial.v1",` | 10 |  |
| method | `public static Journal LoadJournal()` | 15 | The saved journal; an empty one when nothing is saved or what is saved cannot be read. |
| method | `public static void StoreJournal(Journal journal)` | 25 |  |
| method | `public static Profile LoadProfile(ContentDb db)` | 35 | The saved profile (stats, goals done, items won); a new one with a reward seed of its own when nothing is saved or what is saved cannot be read. Anything the content no longer has is dropped. |
| method | `public static void StoreProfile(Profile profile)` | 46 |  |
| method | `public static void ResetProfile()` | 53 | Forgets goals, unlocks and stats. The journal is kept. |
| method | `public static Settings LoadSettings()` | 60 | The saved settings; defaults when nothing is saved or what is saved cannot be read (Settings.FromJson never throws). |
| method | `public static void StoreSettings(Settings settings)` | 65 |  |
| property | `public static bool HasRun` | 78 | A run was put down and can be picked up (Continue on the title). |
| method | `public static RunSaveData LoadRun()` | 81 | The run put down last; null when there is none or what is saved cannot be read (it is then forgotten). |
| method | `public static void StoreRun(RunSaveData run)` | 90 | Puts the run down (after every move, so closing the page loses nothing). |
| method | `public static void ClearRun()` | 97 | Forgets the put-down run (it ended, or a new run was started over it). |
| property | `public static int WeekAsked` | 104 | The week (WeeklyRun.WeekOf) the run of the week was last offered; int.MinValue when never. |
| property | `public static bool IntroSeen` | 110 |  |
| method | `public static void SetIntroSeen(bool v)` | 111 |  |
| property | `public static bool TutorialDone` | 114 | The tutorial was played to its end (or skipped). See TutorialGate.ShouldRun. |
| method | `public static void SetTutorialDone(bool v)` | 115 |  |

## Uses
[[ContentDb]], [[Journal]], [[Profile]], [[ProfileData]], [[RunSaveData]], [[Settings]]

## Used by
[[AtlasBuilder]], [[GameManager]], [[GoldenShots]], [[JournalShots]], [[ProgressManager]], [[RunManager]], [[SaveManager]], [[SettingsScrollTool]], [[StarShots]], [[TutorialRules]], [[ViewCapture]]

## Tested by
[[PauseTests]], [[RunSaveStoreTests]], [[SaveTests]], [[SettingsHapticsTests]], [[TutorialFlowTests]]
