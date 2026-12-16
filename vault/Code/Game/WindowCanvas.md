---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowCanvas.cs
tags: [code/game, kind/class]
aliases: []
---

# WindowCanvas

`public sealed class WindowCanvas`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Cutscene/Windows/WindowCanvas.cs:10-156`

> The 80x89 picture of the workshop window and the few brushes its scenes are drawn with. Coordinates are art pixels, y down, rounded the way the approved mock rounds them (windows.js), so a scene is the same pixels here and there. Colours are 0xRRGGBB. Nothing allocates.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const int W = 80, H = 89` | 12 |  |
| field | `public readonly Color32[] Pixels = new Color32[W * H]` | 15 | The picture, row 0 at the top. Opaque until Finish cuts the arch out. |
| method | `public static double Hash(double i, double n = 0)` | 18 | A repeatable 0..1 for an index and a channel. |
| method | `public static double Swell(double e, double d, double k = 0.6)` | 25 | 0..1..0 over an event of d seconds, with k seconds at each end. |
| method | `public static double Rise(int i, double t, double speed, double h = H)` | 28 | The y of thing i that climbs h pixels over and over, each at its own speed. |
| method | `public void Box(double x, double y, double w, double h, int rgb, double alpha = 1, bool add = false)` | 34 | A filled rectangle (top-left corner and size); add: its light is added to what is there. |
| method | `public void Disc(double x, double y, double r, int rgb, double squash = 1, double alpha = 1)` | 43 | A filled disc; squash is its height over its width. |
| method | `public void Line(double x0, double y0, double x1, double y1, int rgb, double k = 1)` | 54 | A line of k x k dots. |
| method | `public void Ring(double x, double y, double rx, double squash, int rgb, double alpha)` | 61 | A thin soft ellipse outline, rx wide and rx * squash high. |
| method | `public void Bands(int a, int b, int c = -1, int d = -1, int e = -1)` | 75 | Fills the picture with up to five equal bands, top to bottom. |
| method | `public void Glow(double x, double y, double r, int rgb, double alpha)` | 82 | Adds a round light that fades to nothing at r (the falloff of the glow sprite). |
| method | `public void Finish(HueShift hue)` | 109 | The lattice over the scene, the second colour of depths 26 to 50, and the arch cut out. |
| field | `public const int Pad = 2, TexW = W + 2 * Pad, TexH = H + 2 * Pad` | 125 | The texture the pane shows: the picture with a clear border for the blur's edge. |
| method | `public void CopyTo(Color32[] texture, bool soft)` | 130 | Writes the picture into texture pixels (TexW x TexH, bottom row first), sharp or softened. |

## Uses
[[HueShift]]

## Used by
[[WindowScenes]], [[WindowView]]

## Tested by
[[WindowScenesTests]]
