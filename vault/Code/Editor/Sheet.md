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

# Sheet

`sealed class Sheet`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/UiKitBuilder.cs:38-83` · Nested in [[UiKitBuilder]]

> A picture drawn the way the mock's canvas draws: y down, whole pixels.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public readonly int W, H` | 40 |  |
| ctor | `public Sheet(int w, int h)` | 42 |  |
| method | `public static Sheet Load(string path)` | 44 |  |
| method | `public void Box(int x, int y, int w, int h, string hex)` | 56 |  |
| method | `public void Outline(int x, int y, int w, int h, string hex)` | 63 | A one-pixel outline just inside the rectangle. |
| method | `public void Copy(Sheet from, int sx, int sy, int w, int h, int x, int y)` | 66 |  |
| method | `public void Save(string name, Vector4 border)` | 70 | Writes the PNG when it changed and sets its nine-slice borders (left, bottom, right, top). SpriteImportRules does the rest. |

## Uses
[[Px]], [[Save]]

## Used by
[[ArtLibrary]], [[FlipbookImporter]], [[Fx]]
