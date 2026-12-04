---
generated: true
type: event
id: cold_snap
event_type: Hazard
min_depth: 5
max_depth: 100
weight: 1
aliases: [Cold Snap]
tags: [content/event, event/hazard]
---

# Cold Snap
_Hazard_ · depth 5–100 · weight 1

The air turns sharp and the bench frosts over.

## Option: Go on
- Cost: free
- 100%: “A tile goes cold for this depth.” → TempAspect(cold_tile) 1

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
