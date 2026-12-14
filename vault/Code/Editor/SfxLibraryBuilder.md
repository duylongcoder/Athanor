---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorShared
file: Athanor/Assets/Editor/Shared/SfxLibraryBuilder.cs
tags: [code/editor, kind/class]
aliases: []
---

# SfxLibraryBuilder

`public static class SfxLibraryBuilder`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/Shared/SfxLibraryBuilder.cs:16-143`

> Bakes the sound library: WAV import settings, then the cue table (tools/sound/cues.json) into the SfxPlayer and the track tables (tools/sound/tracks.json) into the two LoopPlayers and the SoundDirector (with its AmbienceSpots), all on the GameManager object of Main.unity.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| method | `public static void Build()` | 32 | Menu entry and batch method (-executeMethod Athanor.EditorShared.SfxLibraryBuilder.Build). Set ATHANOR_SCENE_BEFORE to a copy of Main.unity to take the camera rects from it. |
| method | `public static AudioClip Import(string path, int quality, float rate, bool alwaysCompressed)` | 87 | Vorbis, mono; decompress on load up to 100 ms (never when ), compressed in memory above. 0 keeps the file's rate. |

## Uses
[[AmbienceSpots]], [[Cue]], [[GameManager]], [[LoopPlayer]], [[LoopTrack]], [[Scene]], [[SfxCueData]], [[SfxPlayer]], [[SoundDirector]]
