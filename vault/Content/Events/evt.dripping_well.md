---
generated: true
type: event
id: dripping_well
event_type: Gamble
min_depth: 1
max_depth: 100
weight: 2
aliases: [A Dripping Well]
tags: [content/event, event/gamble]
---

# A Dripping Well
_Gamble_ · depth 1–100 · weight 2

Something glints at the bottom of a dripping well.

## Option: Reach in
- Cost: free
- 50%: “Your hand closes on a moment saved.” → Trials 1
- 50%: “Something slips from your satchel into the dark.” → LoseCard 1

## Option: Walk on
- Cost: free
- 100%: “You leave it be.” → free

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
