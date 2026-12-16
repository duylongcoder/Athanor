---
generated: true
type: code
layer: Gameplay
kind: class
namespace: Athanor.Gameplay
file: Athanor/Assets/Scripts/Gameplay/Settings.cs
tags: [code/gameplay, kind/class]
aliases: []
---

# Settings

`public sealed class Settings`
- Layer: **Gameplay** · Source: `Athanor/Assets/Scripts/Gameplay/Settings.cs:12-172`

> Player settings: volumes, haptics and language. Unity-free; Game stores the JSON (PlayerPrefs, key athanor.settings.v1). Public fields so JsonUtility can read it too; ToJson/FromJson are hand-written so Core needs no serializer.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int MaxVolume = 10` | 14 |  |
| field | `public int version = 1` | 17 | For later migrations. |
| field | `public int music = 7` | 19 | 0-10, 0 = off. |
| field | `public int sfx = 8` | 21 | 0-10, 0 = off. |
| field | `public int ambience = 6` | 23 | The room sounds under the music: 0-10, 0 = off. |
| field | `public bool haptics = true` | 24 |  |
| field | `public bool sway = true` | 26 | The idle camera sway of the HD-2D bench (owner gate G2 #5). On by default; the shake is not affected. |
| field | `public bool shake = true` | 28 | The screen shake of big reactions. On by default. |
| field | `public bool lessFlash` | 30 | Softer full-screen flashes. Off by default. |
| field | `public bool effects = true` | 32 | The depth effects (tilt-shift, fog sheets, the pre-blurred far layers and windows). On by default; off is the reduced-effects view. |
| field | `public bool devMode` | 34 | Dev mode: shows the cheat menu on the bench. Off by default; the Settings row exists only in the editor and development builds. |
| field | `public string language =` | 36 | "" (not chosen: use the system language), "en" or "vi". |
| method | `public Settings Clamp()` | 39 | Forces every field into range. Returns this. |
| method | `public string ToJson()` | 49 | Flat JSON object, same shape JsonUtility writes. |
| method | `public static Settings FromJson(string json)` | 68 | Reads settings; null, empty or unreadable text gives defaults. Missing fields keep defaults; values are clamped. |

## Used by
[[GameManager]], [[GoldenShots]], [[LocalizationManager]], [[MenuPrefabTool]], [[MenuShots]], [[PauseMenu]], [[Save]], [[SaveManager]], [[ScreenFx]], [[SettingsView]], [[TitleView]], [[UiKitShots]]

## Tested by
[[ManagerBootTests]], [[PauseTests]], [[PrefabBakeTests]], [[SettingsHapticsTests]], [[SettingsTests]], [[SettingsViewTests]], [[TitleWeeklyTests]]
