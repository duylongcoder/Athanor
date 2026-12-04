---
generated: true
type: event
id: heavy_air
event_type: Hazard
min_depth: 5
max_depth: 100
weight: 1
aliases: [Heavy Air]
tags: [content/event, event/hazard]
---

# Heavy Air
_Hazard_ · depth 5–100 · weight 1

The air is thick here; every move takes effort.

## Option: Go on
- Cost: free
- 100%: “A tile grows heavy for this depth.” → TempAspect(heavy_tile) 1

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
