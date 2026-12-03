---
generated: true
type: test
file: Athanor/Assets/Tests/EditModeGame/SfxTests.cs
tags: [test]
count: 10
---

# SfxTests
`Athanor/Assets/Tests/EditModeGame/SfxTests.cs` — 10 tests

## Covers
[[AudioMute]], [[Cue]], [[Mix]], [[Sfx]], [[VoiceGate]]

## Tests
- `ChainPitch_AlongAChain_Climbs`
- `ChainPitch_PastTheCap_IsCapped`
- `Mix_Gain_Curve`
- `Play_WhenMuted_RespectsMute`
- `Play_AnyCue_PassesGainAndPitch`
- `Play_VolumeZero_IsSilent`
- `ResetStatics_AfterChanges_RestoresVolumeAndSink`
- `Cue_All_IsUnique`
- `VoiceGate_WhenFull_CapsAndSteals`
- `VoiceGate_RefusesSameCueInsideMinGap_AndFreesOnRelease`
