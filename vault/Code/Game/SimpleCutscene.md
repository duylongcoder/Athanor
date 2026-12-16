---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs
tags: [code/game, kind/class]
aliases: []
---

# SimpleCutscene

`public sealed class SimpleCutscene` : `Cutscene`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs:14-559`

> The short story beats built from text and a few effects: the intro, the descent between depths, and the ending. A click finishes the line being written, then moves on.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| property | `public struct DescentLeave` | 55 | Descent beat 2, down the stair: the banner fades while the UI leaves the frame upward by scroll pixels; the window stays and goes to night halfway. |
| property | `public struct DescentName` | 59 | Descent beat 3, the name of the place: fades in while the name rises from art y fromY to toY, then the line under it, then a hold. |
| property | `public struct DescentArrive` | 63 | Descent beat 4, arriving: the texts and the rune fade; streaks is the motes' strength meanwhile. |
| property | `public struct DepthLine` | 67 | The depth's line at the start of a run: fade in, hold, fade out; the bench is dimmed by shade. |
| method | `public void Bind(FxRefs effects)` | 138 | Takes the effect players. GameManager calls it once at start. |
| method | `public void BindRig(DepthRig depthRig)` | 155 | Takes the camera rig the descent slides the UI with and remembers where its parts rest. The UI camera draws every UI view (they place themselves in world coordinates, so moving them one by one would be undone each frame); the world picture and this cutscene's own objects are moved the same way so that they stay in the frame. Null: the slide is skipped. |
| method | `public void SetSlide(float pixels)` | 164 | Shifts the UI camera, the world picture and this cutscene's root down by this many whole pixels (the UI then seems to go up); 0 is rest. |
| method | `public void RestoreFrame()` | 178 | Everything the slide and the bench-hiding touched back at rest (also when a descent is cut off). |
| method | `public void HideTiles()` | 194 |  |
| method | `public override IEnumerator Play()` | 213 |  |
| property | `public int IntroScene` | 217 | The intro panel being shown (1..7); 0 before the first panel and once the intro is closed. The intro music follows it. |
| method | `public void Close()` | 236 | Puts the workshop back and hides everything this cutscene drew. |
| method | `public IntroTimeline IntroBeats()` | 249 | The beats of Intro as seconds, from the serialized timings and the lines of the language now in use. |
| method | `public IEnumerator Intro()` | 256 | The opening story: seven static frames (IntroPanels). Each slides up from below the canvas into the top 240 px (the one before leaves upward at the same pace), then its line or lines are typed in the band under it, then a hold. A click finishes a slide, a line or a hold. Starts and ends on a black screen. |
| method | `public IEnumerator Descent(int depth, string depthName, Color colour, Action night, Action midway, Action arrive = null)` | 304 | "Depth cleared" over the bench; the UI slides up out of the frame while the window stays, goes to night halfway () and, when the UI is out, shows the new picture (, which the flow uses to change the lighting and the picture); the next depth is named over it; then the frame is whole again. Times: DescentTimeline. sets the HUD to the next depth just before the UI slides back in (tiles included); the bench is whole when it returns. |
| method | `public DescentTimeline Timeline(bool hasIntro)` | 368 | The beats of Descent as seconds, from the serialized timings (the depth has a line under its name or not). |
| method | `public IEnumerator DepthIntro(string key)` | 374 | The depth's line over the bench at the start of a run (depth 1 has no descent): fades in, holds, fades out, about 2.2 s at most; a click shortens the hold. Leaves the bench as it was; the caller keeps its input off meanwhile. |
| method | `public IEnumerator Ending(MaterialData ultimate)` | 390 | The ultimate substance over the cauldron. Stays on screen afterwards (the summary goes on top) until Close. |
| method | `public static string SeedLineKey(string seedId)` | 418 | The key of a WorldSeed's own second ending line (DECISIONS D09). |
| method | `public static string[] EndingLines(string seedId)` | 424 | The three ending lines for the seed a win made (DECISIONS D09): lines 1 and 3 are shared, line 2 is the seed's own, else the shared line 2 (a fixture's ultimate). |

## Uses
[[Anim]], [[Art]], [[Bench]], [[BenchView]], [[BurstSpec]], [[Cutscene]], [[DepthLook]], [[DepthRig]], [[DescentTimeline]], [[Fade]], [[FxRefs]], [[IntroPanels]], [[IntroTimeline]], [[Label]], [[Loc]], [[Motion]], [[Px]], [[SparkMesh]], [[Sparks]]

## Used by
[[DescentTimeline]], [[GameManager]], [[HierarchyTool]], [[HudShots]], [[IntroSceneTool]], [[IntroTimeline]]

## Tested by
[[DescentTimelineTests]], [[EndingLinesTests]], [[IntroPanelTests]], [[LayoutPinTests]], [[SceneBakeTests]]
