---
generated: true
type: code
layer: Game
kind: class
namespace: Athanor.Game
file: Athanor/Assets/Scripts/Game/Fx/Sparks.cs
tags: [code/game, kind/class]
aliases: []
---

# Sparks

`public sealed class Sparks` : `MonoBehaviour`
- Layer: **Game** · Source: `Athanor/Assets/Scripts/Game/Fx/Sparks.cs:13-194`

> Glowing pixel particles: bursts, trails and rising embers. Particles are plain structs integrated here; each sorting order is one lane drawn by one SparkMesh (one renderer, at most two draws), so a burst of 90 costs one object instead of 90. Allocates only when a lane grows past its most particles so far. Building with ATHANOR_SPARK_PARTICLES draws through ParticleSystems instead (kept to measure the engine module's size; see docs/ATHANOR.md §2).

## Members
| Kind | Signature | Line | Note |
|---|---|---|---|
| field | `public const float TrailRate = 60` | 16 | Trail emitters call Trail once per frame; it emits this many particles per second, whatever the frame rate. |
| property | `public Transform Group` | 36 | Where the lanes and the one-shot effect sheets of the bench are made: Main.unity's Effects/Spawned Effects, else this object. |
| property | `public int LiveCount` | 45 | Particles alive now, over all lanes. |
| property | `public int LaneCount` | 60 | Objects drawing sparks (one per sorting order used so far). |
| method | `public SparkMesh LaneMesh(int order)` | 63 | The mesh drawing one sorting order, or null if nothing was emitted at it yet (for tests). |
| method | `public void Emit(Vector2 pos, Vector2 vel, Color color, float life, int order, float gravity = 0, bool sparkle = false, float drag = 0)` | 66 | One particle. gravity pulls down (negative floats up); sparkle uses the cross-shaped sprite. |
| method | `public void Trail(Vector2 pos, Vector2 vel, Color color, float life, int order, float gravity = 0, bool sparkle = false, float drag = 0)` | 83 | A trail behind something moving, called once per frame: the same density at 30, 60 or 144 Hz (TrailRate per second; exactly one per frame at 60 Hz). Extra particles of a long frame start part-way through their life, so they spread out as if emitted during the frame. |
| method | `public static int TrailCount(float dt, float r)` | 95 | How many trail particles a frame of dt seconds emits; r is uniform in [0, 1). |
| method | `public void Burst(Vector2 pos, int count, Color color, float speed, float life, int order, float gravity = 0, float squash = 1)` | 98 | A ring of particles flying outward. |
| method | `public void Stream(Vector2 pos, Vector2 to, int count, Color color, float speed, float life, int order, float delay = 0)` | 108 | A burst that turns round and flies to a place: each particle arrives as its life ends and starts up to delay seconds late. |
| method | `public void Clear()` | 124 |  |
| method | `public static bool Step(ref Particle p, float dt)` | 133 | Advances one particle by dt; false once it has died. The integrator the SpriteRenderer pool used. |
| method | `public static Color Shade(in Particle p)` | 152 | Its colour this frame: full until half its life is gone, then fading out. One that flies home stays bright, and is clear while it waits. |
| method | `public void Advance(float dt)` | 169 | Moves every particle on by dt and drops the dead (Update calls it; public for tests). |
| method | `public void Draw()` | 180 | Uploads every lane's mesh (LateUpdate calls it; public for tests). |

## Uses
[[Art]], [[SparkMesh]], [[SparkParticles]]

## Used by
[[BurstSpec]], [[CatalystChoiceView]], [[ChoiceShots]], [[FxRefs]], [[GameManager]], [[GoalToast]], [[GoldenShots]], [[HierarchyTool]], [[HudShots]], [[IgniteSequence]], [[MenuShots]], [[ReactionCutscene]], [[SeedChoiceView]], [[SimpleCutscene]], [[SparkParticles]], [[TileView]], [[TitleView]]

## Tested by
[[DescentTimelineTests]], [[HotPathTests]], [[SceneBakeTests]], [[SparksTests]]
