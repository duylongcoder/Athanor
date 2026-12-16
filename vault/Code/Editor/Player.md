---
generated: true
type: code
layer: Editor
kind: class
namespace: Athanor.EditorTools
file: Athanor/Assets/Editor/ChoiceShots.cs
tags: [code/editor, kind/class]
aliases: []
---

# Player

`sealed class Player`
- Layer: **Editor** · Source: `Athanor/Assets/Editor/ChoiceShots.cs:234-252` · Nested in [[ChoiceShots]]

> Steps a coroutine, and those it waits for, outside play mode; every tween it starts ends at once.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| ctor | `public Player(IEnumerator first)` | 237 |  |
| method | `public void Step()` | 239 |  |
| method | `public void Until(Func<bool> done)` | 247 |  |

## Used by
[[JournalShots]]
