---
generated: true
type: test
file: Athanor/Assets/Tests/EditMode/SettingsTests.cs
tags: [test]
count: 16
---

# SettingsTests
`Athanor/Assets/Tests/EditMode/SettingsTests.cs` — 16 tests

## Covers
[[Settings]]

## Tests
- `Settings_AmbienceShakeAndLessFlash_SurviveRoundTrip`
- `New_NoArguments_HasDefaultValues`
- `New_NoArguments_SwayIsOn`
- `ToJson_ThenFromJson_RoundTripsSwayOff`
- `Effects_OnByDefault_RoundTripsOffAndOldSavesKeepThemOn`
- `FromJson_EffectsAsNumber_IsUnreadable_GivesDefaults`
- `DevMode_IsOffByDefault_AndRoundTrips`
- `FromJson_DevModeAsNumber_IsUnreadable_GivesDefaults`
- `FromJson_OldSettingsWithoutSway_KeepsSwayOn`
- `FromJson_SwayAsNumber_GivesDefaults`
- `ToJson_ThenFromJson_RoundTripsValues`
- `FromJson_JsonUtilityAndSystemTextJsonShape_ReadsFields`
- `FromJson_BrokenJson_GivesDefaults`
- `FromJson_MissingFields_KeepDefaults`
- `FromJson_OutOfRangeValues_ClampsVolumesAndLanguage`
- `RoundTrip_LanguageWithEscapes_Survives`
