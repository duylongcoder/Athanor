---
generated: true
type: code
layer: Game
kind: struct
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Ui/UiButton.cs
tags: [code/game, kind/struct]
aliases: []
---

# Skin

`public struct Skin`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Ui/UiButton.cs:25-33` · Nested in [[UiButton]]

> The shared kit's buttons (Prefabs/Parts/Kit): one picture per state instead of a tint, at any size. Empty: button_up and button_down.

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public Sprite normal, hover, pressed, disabled` | 27 |  |
| field | `public Color text, hoverText` | 28 |  |
| field | `public float labelHover` | 30 | The label's local y while pointed at. |
| field | `public GameObject hoverGlow` | 32 | Shown only while pointed at; may be empty. |
