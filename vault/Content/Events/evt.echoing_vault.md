---
generated: true
type: event
id: echoing_vault
event_type: Choice
min_depth: 5
max_depth: 100
weight: 2
aliases: [An Echoing Vault]
tags: [content/event, event/choice]
---

# An Echoing Vault
_Choice_ · depth 5–100 · weight 2

Every sound comes back twice under this vault.

## Option: Sing into it  (requires Redraw)
- Cost: Redraws -1
- 100%: “The echo stays in one tile for two depths.” → TempAspect(echo_tile) 2

## Option: Walk on
- Cost: free
- 100%: “You leave it be.” → free

Back to [[Events]] · rules in [[RunState]] (event draw/apply, `RunStart.cs`)
