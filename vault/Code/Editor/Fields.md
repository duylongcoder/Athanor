---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/MenuPrefabTool.cs
tags: [code/editor, kind/class]
aliases: []
---

# Fields

`sealed class Fields`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/MenuPrefabTool.cs:346-382` · Nested in [[MenuPrefabTool]]

> Writes a view's fields by path; a path that does not exist, or an object field left empty, stops the tool.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| ctor | `public Fields(Object view)` | 349 |  |
| method | `public void Set(string path, Object value)` | 363 |  |
| method | `public void SetAll(string path, List<Object> values)` | 364 |  |
| method | `public void Colors(string prefix, params (string name, string hex)[] values)` | 369 |  |
| method | `public void Colour(string path, Color value)` | 370 |  |
| method | `public void Numbers(string prefix, params (string name, float value)[] values)` | 371 |  |
| method | `public void Whole(string prefix, params (string name, int value)[] values)` | 372 |  |
| method | `public void Vector(string path, float x, float y)` | 373 |  |
| method | `public void Check()` | 375 |  |

## Uses
[[Colors]], [[Px]]
