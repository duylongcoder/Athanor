---
generated: true
type: event
id: mirror_pool
event_type: Gamble
min_depth: 5
max_depth: 100
weight: 2
aliases: [A Mirror Pool]
tags: [content/event, event/gamble]
---

# A Mirror Pool
_Gamble_ · depth 5–100 · weight 2

A still pool shows the bench, not quite as it is.

## Option: Look in
- Cost: free
- 60%: “Your reflection doubles a tile for one depth.” → TempAspect(doubled_tile) 1
- 40%: “The reflection breaks. One tile turns wild.” → TempAspect(volatile_tile) 1

## Option: Walk on
- Cost: free
- 100%: “You leave it be.” → free

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
