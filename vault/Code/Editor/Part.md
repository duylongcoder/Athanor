---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/UiKitBuilder.cs
tags: [code/editor, kind/class]
aliases: []
---

# Part

`sealed class Part`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/UiKitBuilder.cs:179-245` · Nested in [[UiKitBuilder]]

> A part being built: finds or makes its groups, sprites and labels by name, and collects the pieces KitPart lays out.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| ctor | `public Part(GameObject root)` | 183 |  |
| method | `public T Add<T>() where T : Component` | 185 |  |
| method | `public Transform Group(string path)` | 188 | A named group under the root, or under the group before the slash. |
| method | `public SpriteRenderer Cover(string path, Sprite sprite, int order, Color color, Vector2 from, Vector2 to, Vector2Int fromPx, Vector2Int toPx, SpriteDr` | 196 | A sprite that covers a rectangle of the part: from and to are shares of its size, then pixels. |
| method | `public SpriteRenderer Cover(string path, Sprite sprite, int order, Color color, int grow = 0, SpriteDrawMode mode = SpriteDrawMode.Simple)` | 205 | Cover for the whole part, grown by some pixels on each side. |
| method | `public SpriteRenderer Picture(string path, Sprite sprite, int order, Color color, Material material = null)` | 209 | A sprite the component places itself. |
| method | `public Label Text(string path, UiKit.TextStyle style, Align align, Color color, bool shadow, int order, Vector2 at, int dx, int baseline, int width = ` | 218 | A label in its own group; the group's place is the text's baseline. |
| method | `public void Finish(int w, int h)` | 229 |  |

## Uses
[[Align]], [[Art]], [[KitPart]], [[Label]], [[Spawn]], [[TextStyle]], [[UiKit]]

## Used by
[[HudPrefabTool]], [[MenuShots]]

## Tested by
[[LayoutPinTests]]
