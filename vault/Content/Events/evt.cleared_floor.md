---
generated: true
type: event
id: cleared_floor
event_type: Choice
min_depth: 5
max_depth: 100
weight: 2
aliases: [A Cleared Floor]
tags: [content/event, event/choice]
---

# A Cleared Floor
_Choice_ · depth 5–100 · weight 2

Someone swept this floor bare. Room to work, at a price.

## Option: Clear a space  (requires Rack)
- Cost: LoseRack 1
- 100%: “The bench opens up for two depths.” → TempAspect(open_bench) 2

## Option: Walk on
- Cost: free
- 100%: “You leave it be.” → free

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
