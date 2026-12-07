---
generated: true
type: index
tags: [index]
---

# Symbol index

Flat tables behind `tools/vault/q.py`. For browsing use the per-type notes in `Code/` and `Content/`.

## Stats
| key | count |
|---|---|
| materials | 83 |
| recipes | 88 |
| catalysts | 34 |
| aspects | 16 |
| events | 27 |
| goals | 22 |
| depths | 100 |

## Types
| name | note | layer | kind | file | line | doc |
|---|---|---|---|---|---|---|
| AutoPlayer | AutoPlayer | Gameplay | class | Athanor/Assets/Scripts/Gameplay/AutoPlayer.cs | 13 |  |
| AutoMove | AutoMove | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/AutoPlayer.cs | 11 |  |
| BenchRules | BenchRules | Gameplay | class | Athanor/Assets/Scripts/Gameplay/BenchRules.cs | 11 | What catalysts, aspects and events change about the bench itself: which tiles touch, how lively a tile counts, which tiles are shut. The planner, the resolver and the scripted player all read this, so |
| ScoreContext | ScoreContext | Gameplay | class | Athanor/Assets/Scripts/Gameplay/BenchRules.cs | 84 | What one reaction's score depends on beyond the recipe and the catalysts. |
| ChainStep | ChainStep | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Chain.cs | 11 | One thing the bench does during an Ignite. A reaction: the hub and the neighbours it consumed (Tiles[0] is the hub, the rest ascending). A sputter: a combo of three or more whose layout was standing r |
| ChainPlan | ChainPlan | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Chain.cs | 20 |  |
| ChainPlanner | ChainPlanner | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Chain.cs | 32 | Works out what a bench does, with no side effects. Each round the liveliest tile (highest Reaction Index, earlier tile on a tie) that has a recipe around it becomes the hub; the largest recipe it can  |
| CheckpointData | CheckpointData | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Checkpoint.cs | 8 | A kept checkpoint: the depth it starts at and the run as it stood when it came down there (a replayable save). |
| Checkpoint | Checkpoint | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Checkpoint.cs | 19 | Release 2 checkpoints (handover D18): a run that comes down to one of rules.checkpointDepths is kept as a save of where that depth begins, and a later run may start there with the same catalysts, aspe |
| AspectDefinition | AspectDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/AspectDefinition.cs | 7 | A run-long bench modifier offered at GameRules.aspectDepths. |
| CatalystDefinition | CatalystDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/CatalystDefinition.cs | 7 | A catalyst card: a run-long scoring effect chosen after a depth. |
| ContentDatabase | ContentDatabase | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/ContentDatabase.cs | 12 | The game's content: every definition asset in the order the rules see it (the order matters: offers, draws and "the order of the file" tie-breaks follow it). ToContentData builds the plain data Conten |
| CatalystEffect | CatalystEffect | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 15 | Effects.All in order. |
| ContentNames | ContentNames | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 47 | Enum values to and from the strings of ContentData. |
| RarityId | RarityId | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 9 |  |
| KindOrNone | KindOrNone | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 12 |  |
| AspectEffect | AspectEffect | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 23 |  |
| AspectScope | AspectScope | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 26 |  |
| AspectGroup | AspectGroup | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 29 |  |
| EventOp | EventOp | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 32 |  |
| EventKind | EventKind | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 35 |  |
| EventNeed | EventNeed | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 38 |  |
| GoalStat | GoalStat | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 41 |  |
| RewardKind | RewardKind | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Content/ContentEnums.cs | 44 |  |
| ContentValidation | ContentValidation | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/ContentValidation.cs | 4 | Runs ContentDb's validation on a database and returns the first problem, or null when the content is valid. |
| EventEffectDef | EventEffectDef | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/EventDefinition.cs | 9 | One effect of an event option's cost or outcome. |
| EventOutcomeDef | EventOutcomeDef | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/EventDefinition.cs | 20 | One weighted outcome of an event option. |
| EventOptionDef | EventOptionDef | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/EventDefinition.cs | 31 | One choice of an event: its requirement, cost and weighted outcomes. |
| EventDefinition | EventDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/EventDefinition.cs | 47 | An event drawn at the start of a depth. |
| RarityFloorRow | RarityFloorRow | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/GameRules.cs | 9 | One row of the recipe rarity floor as the Inspector shows it (RarityFloorData for the rules). |
| GameRules | GameRules | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/GameRules.cs | 27 | The run's tuning numbers (was the "rules" block of the content assets) and the depth table. |
| GoalDefinition | GoalDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/GoalDefinition.cs | 7 | A long-term goal: reach target on a stat, win one random locked item of rewardKind and rewardRarity. |
| MaterialDefinition | MaterialDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/MaterialDefinition.cs | 7 | A material. The asset's file name is its id; the id is what saves store, so never change it after release. |
| RecipeDefinition | RecipeDefinition | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Content/RecipeDefinition.cs | 8 | A combo of 2 to 5 materials (unordered, at most 2 of one) that makes result. |
| RulesData | RulesData | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 41 | The run's tuning numbers, read from the "rules" block of the content assets. Required: ContentDb throws without it. |
| ContentData | ContentData | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 75 |  |
| ProfileData | ProfileData | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 99 |  |
| Rarities | Rarities | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 111 |  |
| Effects | Effects | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 132 | The catalyst effect names used in the content assets. |
| AspectEffects | AspectEffects | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 151 | The aspect effect names used in the content assets. |
| Ops | Ops | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 163 | The event effect names (EffectData.op) and option requirements used in the content assets. |
| StatIds | StatIds | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 181 | The stats a goal can watch. |
| Kind | Kind | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/ContentData.cs | 5 |  |
| ContentDb | ContentDb | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ContentDb.cs | 10 | Validated, indexed view of the game's content. |
| EffectOp | EffectOp | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/EffectOps.cs | 6 |  |
| EventNeedType | EventNeedType | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/EffectOps.cs | 15 |  |
| EventType | EventType | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/EffectOps.cs | 25 |  |
| Bench | Bench | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Ignite.cs | 7 | The 3x3 bench: tile index = row * 3 + column, null where empty. |
| ReactionEvent | ReactionEvent | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Ignite.cs | 21 | One thing that happened during an Ignite, in the order it should be shown. A reaction: Tiles[0] is the hub, where the result now stands; the other tiles were consumed. A sputter: a combo that stood re |
| ResolveResult | ResolveResult | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Ignite.cs | 36 |  |
| IgniteResolver | IgniteResolver | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Ignite.cs | 43 |  |
| Journal | Journal | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Journal.cs | 8 | What the player has learned across runs: recipes that worked, and hints from ones that did not. |
| JournalPage | JournalPage | Gameplay | class | Athanor/Assets/Scripts/Gameplay/JournalPages.cs | 8 | One journal page: a rarity band (or a slice of one) of material ids, in display order. |
| JournalPages | JournalPages | Gameplay | class | Athanor/Assets/Scripts/Gameplay/JournalPages.cs | 28 | The journal's page model: materials grouped by rarity band, ordered tier then id (ordinal), starters first in Common. WorldSeed materials are left out (the Worldseed is never shown before the ending). |
| Lang | Lang | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Lang.cs | 20 | The player-facing text of one language, Unity-free. Lookup order: this language, then the fallback (English), then the text the caller supplies (the content assets' English for content keys), then the |
| Json | Json | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Lang.cs | 212 |  |
| LinkPair | LinkPair | Gameplay | struct | Athanor/Assets/Scripts/Gameplay/LinkPair.cs | 7 | Named pair for bench link coordinates — used as an alternative to value tuples so Unity serialization is reliable. |
| GoalReward | GoalReward | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Profile.cs | 8 | A goal that has just been completed, and the locked item it gave (null when its pool was empty). |
| Profile | Profile | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Profile.cs | 18 | What the player keeps between runs besides the journal: counters, completed goals and the locked starters and catalysts won from them. |
| Unlocks | Unlocks | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Profile.cs | 164 | Which starting materials and catalysts a run may use. |
| RunOptions | RunOptions | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Profile.cs | 226 | Switches for a run. The default is a Phase 2 run: no aspects, no events, and (with no Unlocks) only what the content leaves open. |
| RunInvariants | RunInvariants | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunInvariants.cs | 10 | The hard rules of a run. Catalysts, aspects and events may be mixed freely, in any number; what keeps the game sound is that these hold after every move, whatever was mixed. They are checked here (and |
| RunAction | RunAction | Gameplay | struct | Athanor/Assets/Scripts/Gameplay/RunSave.cs | 13 | One recorded move. a and b are its numbers (hand index and tile, option index, cheat), id its content id or the dealt ids, drop the held catalyst a swap gave up (null: none). |
| RunSaveData | RunSaveData | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunSave.cs | 26 | A run put down to be picked up later: its seed, its options, the journal as the run found it, and every move made. Plain fields only, so the Game layer can store it as JSON. |
| RunSave | RunSave | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunSave.cs | 43 | Puts a run down and picks it up again by replaying its moves on the same seed (hard rule H7: the same seed and the same moves make the same run). Nothing of the run's inner state is stored, so a save  |
| RunActionKind | RunActionKind | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/RunSave.cs | 8 |  |
| AspectInstance | AspectInstance | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunStart.cs | 8 | An aspect as held by a run (or as offered): where it sits and, for an attuned tile, which kind it favours. |
| EventResult | EventResult | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunStart.cs | 18 | What taking an event option did, for the screen. |
| EventNote | EventNote | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunStart.cs | 26 | One thing an event option did, as a lang key (note.*) and its arguments; the Game layer words it. |
| RunState | RunState | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunStart.cs | 35 | One run: descending through depths, spending trials, collecting catalysts. |
| IgniteOutcome | IgniteOutcome | Gameplay | class | Athanor/Assets/Scripts/Gameplay/RunState.cs | 12 |  |
| RunPhase | RunPhase | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/RunState.cs | 7 |  |
| DevCheat | DevCheat | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/RunState.cs | 10 |  |
| Rng | Rng | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Satchel.cs | 7 | Small deterministic RNG so shuffles match between Unity and the dotnet test run. |
| Satchel | Satchel | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Satchel.cs | 20 | The player's deck of starting materials: a draw pile, a discard pile, and the cards currently out. |
| ScoreParts | ScoreParts | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ScoreParts.cs | 7 | One reaction's potency split into the factors the tutorial names: Total = Base x Used x First x Step x Bonus. Bonus is everything else (catalysts, the hub's tile, events); 1 when nothing else applied. |
| ScreenFlow | ScreenFlow | Gameplay | class | Athanor/Assets/Scripts/Gameplay/ScreenFlow.cs | 9 | The screen state machine: which screen is up and which moves are allowed. No Unity types. |
| FlowState | FlowState | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/ScreenFlow.cs | 6 |  |
| SeedCode | SeedCode | Gameplay | class | Athanor/Assets/Scripts/Gameplay/SeedCode.cs | 14 | A run named for anyone to play: its seed and what it may use (the lockable starters and catalysts that were open), written as groups of four characters (Crockford base 32, e.g. "7KQ2-M9XA-0C4T"). The  |
| Settings | Settings | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Settings.cs | 12 | Player settings: volumes, haptics and language. Unity-free; Game stores the JSON (PlayerPrefs, key athanor.settings.v1). Public fields so JsonUtility can read it too; ToJson/FromJson are hand-written  |
| Reader | Reader | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Settings.cs | 68 |  |
| TutorialLay | TutorialLay | Gameplay | struct | Athanor/Assets/Scripts/Gameplay/Tutorial.cs | 11 | One material laid on one tile. This material goes on this tile, not just any lit tile: another arrangement of the same materials can break the chain (trial 3 then scores 40 and does not clear the dept |
| TutorialTrial | TutorialTrial | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Tutorial.cs | 19 | One scripted trial: the hand dealt, where each material goes, and what the Ignite makes, in chain order. |
| TutorialGate | TutorialGate | Gameplay | class | Athanor/Assets/Scripts/Gameplay/Tutorial.cs | 27 | When the first run is the tutorial: only the TutorialDone flag decides, plus the skip question for an old save. |
| TutorialPlan | TutorialPlan | Gameplay | enum | Athanor/Assets/Scripts/Gameplay/Tutorial.cs | 4 |  |
| WeeklyRun | WeeklyRun | Gameplay | class | Athanor/Assets/Scripts/Gameplay/WeeklyRun.cs | 10 | The run of the week, the game's rotating event (DECISIONS D08): every Monday 00:00 UTC a new run, the same for every player, offline (the week comes from the device's clock). It is a run code (SeedCod |
| BenchView | BenchView | Game | class | Athanor/Assets/Scripts/Game/Bench/BenchView.cs | 14 | The main screen: nine tiles, the hand of cards, the rack of discoveries and the HUD. Materials are placed by dragging them onto a tile, or by clicking one and then a tile; clicking a placed one takes  |
| BenchView.Layout | BenchView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Bench/BenchView.cs | 30 | Offsets and a colour of the bench, stored in Bench.prefab. |
| TipKey | TipKey | Game | struct | Athanor/Assets/Scripts/Game/Bench/BenchView.cs | 76 |  |
| From | From | Game | enum | Athanor/Assets/Scripts/Game/Bench/BenchView.cs | 52 |  |
| TipKind | TipKind | Game | enum | Athanor/Assets/Scripts/Game/Bench/BenchView.cs | 75 |  |
| CardView | CardView | Game | class | Athanor/Assets/Scripts/Game/Bench/CardView.cs | 7 | A starting material in the hand, drawn as a parchment card. |
| CardView.Layout | CardView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Bench/CardView.cs | 24 | Offsets and speeds of the card, stored in Card.prefab. |
| Dust | Dust | Game | class | Athanor/Assets/Scripts/Game/Bench/Dust.cs | 9 | Dust drifting down through the moonbeam: a loop, each mote's position a pure function of time, all of them drawn as one SparkMesh (one renderer) at order 8. |
| HudView | HudView | Game | class | Athanor/Assets/Scripts/Game/Bench/HudView.cs | 8 | The panels round the bench: depth and potency, catalysts, trials and redraws, the last-reaction note, journal and Ignite. |
| HudView.Layout | HudView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Bench/HudView.cs | 29 | The HUD's layout numbers (art pixels, y down), stored in Hud.prefab. |
| LinkView | LinkView | Game | class | Athanor/Assets/Scripts/Game/Bench/LinkView.cs | 7 | Motes of light travelling between neighbouring tiles whose reaction is already in the journal. |
| TileView | TileView | Game | class | Athanor/Assets/Scripts/Game/Bench/TileView.cs | 10 | One of the nine bench tiles: its hover highlight and, when occupied, the material standing on it. |
| TileView.Layout | TileView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Bench/TileView.cs | 33 | Colours and offsets of the tile, stored in Bench.prefab. |
| GameManager | GameManager | Game | class | Athanor/Assets/Scripts/Game/Boot/GameManager.cs | 13 | Owns the run and moves the game between its screens. |
| RunTiming | RunTiming | Game | struct | Athanor/Assets/Scripts/Game/Boot/GameManager.cs | 108 | Waits and shake of the descent and the end of a run, in seconds. |
| TitleChoice | TitleChoice | Game | enum | Athanor/Assets/Scripts/Game/Boot/GameManager.cs | 161 |  |
| IgniteSequence | IgniteSequence | Game | class | Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs | 15 | The choreography of one Ignite: the chain of reactions (flash, draw-in, burst, points), the discovery beat and cutscene, the flight of what was made to the rack, the spent tiles and the final potency. |
| IgniteSequence.Timing | IgniteSequence.Timing | Game | struct | Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs | 22 | Paces, waits and durations, in seconds unless the name says otherwise. |
| IgniteSequence.Look | IgniteSequence.Look | Game | struct | Athanor/Assets/Scripts/Game/Boot/IgniteSequence.cs | 57 | Bursts, offsets, sizes and colours. |
| Save | Save | Game | class | Athanor/Assets/Scripts/Game/Boot/Save.cs | 8 | Keeps the journal and the profile between sessions in PlayerPrefs (browser storage in a web build). |
| Cutscene | Cutscene | Game | class | Athanor/Assets/Scripts/Game/Cutscene/Cutscene.cs | 7 | A sequence that plays to its end unless the player clicks to skip ahead. |
| DepthLook | DepthLook | Game | class | Athanor/Assets/Scripts/Game/Cutscene/DepthLook.cs | 9 | What a depth looks like from the bench: the intro line under its name and the view through the window. Pure choices, no scene; the pictures and effects are drawn by WindowView. |
| DescentTimeline | DescentTimeline | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/DescentTimeline.cs | 10 | When each beat of the descent happens, in seconds from its start, worked out from the serialized timing structs of SimpleCutscene (nothing here is a new number except NightFraction). The coroutine and |
| IntroPanels | IntroPanels | Game | class | Athanor/Assets/Scripts/Game/Cutscene/IntroTimeline.cs | 7 | The seven panels of the opening story: the frame sprite (Art library id) and the Lang keys typed under it, in order (docs/ATHANOR.md section 8; the nine lines are word for word). |
| Panel | Panel | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/IntroTimeline.cs | 9 |  |
| IntroTimeline | IntroTimeline | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/IntroTimeline.cs | 32 | When each panel of the intro starts, in seconds from the first fade in, from the serialized SimpleCutscene.IntroPage and the length of each line (typed at typeRate letters a second). Clicks only short |
| ReactionCutscene | ReactionCutscene | Game | class | Athanor/Assets/Scripts/Game/Cutscene/ReactionCutscene.cs | 15 | The full discovery sequence: two materials spiral into the cauldron, the rune circle lights, a flash, and the new material rises on a column of light with its name and potency. Everything is a functio |
| Brew | Brew | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/ReactionCutscene.cs | 49 | The rune circle, the brew and the materials: colours, brightness and how they pulse. |
| Prize | Prize | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/ReactionCutscene.cs | 63 | The result, its pillar, rays and rings once the burst has gone off. |
| ReactionCutscene.Layout | ReactionCutscene.Layout | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/ReactionCutscene.cs | 78 | Where things are (art space, y down) and how the motion between them is shaped. |
| Sparkle | Sparkle | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/ReactionCutscene.cs | 94 | The trail behind a flying material and the sparks off the brew. |
| SimpleCutscene | SimpleCutscene | Game | class | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 14 | The short story beats built from text and a few effects: the intro, the descent between depths, and the ending. A click finishes the line being written, then moves on. |
| IntroPage | IntroPage | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 25 | The opening story: the fades round it and the holds between its lines, in seconds. |
| DescentBanner | DescentBanner | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 43 | Descent beat 1, the win over the bench: "depth cleared" rises into place, with a flash, a shake and a burst. |
| EndingBeat | EndingBeat | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 71 | The ending: the fades round the story, the hold after a line, the final flash and burst, the banner's place. |
| SimpleCutscene.Look | SimpleCutscene.Look | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 81 | What Update draws each frame: the floating prize and its rays, the rune circle and its ring, the colours of the streams. |
| LoopSpec | LoopSpec | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 99 | One looping stream: sort order, particles a second, life, where they are born (art x, y), their speed, gravity and chance to sparkle. |
| Loop | Loop | Game | class | Athanor/Assets/Scripts/Game/Cutscene/SimpleCutscene.cs | 508 | A stream of glowing particles played as a loop instead of emitted: rate x life fixed slots, each reborn every life seconds at a hashed place and speed, so its position is a function of the clock. A sl |
| WindowView | WindowView | Game | class | Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs | 12 | The workshop window shows what the current depth "sees" and plays one tiny looping effect (docs/ATHANOR.md §8): 1 dust motes up a shaft, 2 drips down the glass, 3 a breathing amber glow, 4 roots creep |
| WindowView.Timing | WindowView.Timing | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs | 18 | The periods of the effects, in seconds; Main.unity holds the values (see LayoutPinTests). |
| WindowView.Layout | WindowView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs | 32 | Where the effects sit, as offsets from the pane's centre (art pixels, y up), and the paths they follow. |
| WindowView.Look | WindowView.Look | Game | struct | Athanor/Assets/Scripts/Game/Cutscene/WindowView.cs | 43 | Colours and strengths of the effects. |
| CameraSway | CameraSway | Game | class | Athanor/Assets/Scripts/Game/Depth/CameraSway.cs | 12 | The idle sway and the world-only shake of the HD-2D bench. The sway moves the world camera (x = A sin(2 pi t / 6), y = A / 2 sin(2 pi t / 9), A = 4 art px) and re-aims it so the middle tile row (art y |
| SwayTiming | SwayTiming | Game | struct | Athanor/Assets/Scripts/Game/Depth/CameraSway.cs | 21 | The sway's two periods (seconds) and the world shake's two frequencies (radians per second); held by Main.unity. |
| DepthLayer | DepthLayer | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthLayer.cs | 10 | One flat thing of the bench placed in depth: it is moved to its depth and enlarged by (D - z) / D, so that from the camera at rest it covers exactly the art pixels it covers in the flat game. Sorting  |
| DepthMath | DepthMath | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthMath.cs | 10 | The projection maths of the HD-2D bench (HD-2D mockup SPEC, "Layer stack and projection"; removed in P6-22, see git history). Pure functions, no scene. Depth z follows the SPEC: 0 is the plane where o |
| TableShape | TableShape | Game | struct | Athanor/Assets/Scripts/Game/Depth/DepthMath.cs | 133 | The table's shape as the maths needs it: the distance from the camera of its front and back edge at rest, the art y of its back edge and the number of art rows of the tilted top. DepthTable holds the  |
| DepthMood | DepthMood | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthMood.cs | 13 | The five depth presets of the HD-2D test scene (HD-2D mockup SPEC, "Depth presets", with the URP conversions of "Mapping mockup values to Unity"): ambient light, moonbeam, bloom, vignette, the fog she |
| Preset | Preset | Game | struct | Athanor/Assets/Scripts/Game/Depth/DepthMood.cs | 17 | One depth's look. |
| DepthRig | DepthRig | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthRig.cs | 12 | The camera split of the HD-2D bench. The world camera is a perspective camera at distance D from the art plane; it renders the layers under this object into a RenderTexture of 640K x 360K pixels (K =  |
| DepthStage | DepthStage | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthStage.cs | 10 | The HD-2D bench of the main scene as the game sees it: the rig (world camera, UI camera), the sway, the per-depth moods and the effects switch, all objects of Main.unity. GameManager talks to this and |
| DepthSwitch | DepthSwitch | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthSwitch.cs | 11 | The "all effects off" switch of the depth test scene. Off: the far layers show the original sharp sprites and the fog sheets and the foreground are hidden, so the world at rest is today's bench. On: t |
| SpriteSwap | SpriteSwap | Game | struct | Athanor/Assets/Scripts/Game/Depth/DepthSwitch.cs | 15 | A sprite that has a sharp picture and a pre-blurred one of the same centre. |
| FlameSwap | FlameSwap | Game | struct | Athanor/Assets/Scripts/Game/Depth/DepthSwitch.cs | 23 | A flame whose frames have a sharp set and a pre-blurred set. |
| DepthTable | DepthTable | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthTable.cs | 13 | The table as a floor: one mesh lying on the tilted plane of DepthMath.TableZ (plus the upright front face below the front edge), cut along every art row. A plain tilted quad would foreshorten the art, |
| DepthTiltShiftFeature | DepthTiltShiftFeature | Game | class | Athanor/Assets/Scripts/Game/Depth/DepthTiltShiftFeature.cs | 9 | A full-screen pass of the tilt-shift (one blur direction per feature) that runs only for cameras with an enabled TiltShift, so the HUD camera and the main game's camera are never blurred. |
| FogSheet | FogSheet | Game | class | Athanor/Assets/Scripts/Game/Depth/FogSheet.cs | 10 | A tiling fog sheet (a tiled SpriteRenderer with the "Athanor/Fog Lit" material) that drifts sideways in whole texels: the picture moves left by trunc(t * speed) texels (back sheet +4, front sheet -6 a |
| TiltShift | TiltShift | Game | class | Athanor/Assets/Scripts/Game/Depth/TiltShift.cs | 12 | The tilt-shift of the world camera: sharp from art y 145 to 235, then a blur that rises over 110 rows (smoothstep) to sigma 1.5 art px (owner gate G2 #9, #10). Drawn by DepthTiltShiftFeature before bl |
| BurstSpec | BurstSpec | Game | struct | Athanor/Assets/Scripts/Game/Fx/BurstSpec.cs | 8 | One serialized spark burst: what Sparks.Burst takes besides the position. |
| Flame | Flame | Game | class | Athanor/Assets/Scripts/Game/Fx/Flame.cs | 7 | A flickering flame: cycles its frames and wavers the light and halo that go with it. |
| Flipbook | Flipbook | Game | class | Athanor/Assets/Scripts/Game/Fx/Flipbook.cs | 8 | Plays a FlipbookSheet on a SpriteRenderer. |
| FlipbookSheet | FlipbookSheet | Game | class | Athanor/Assets/Scripts/Game/Fx/FlipbookSheet.cs | 6 | One exported effect: its frames in order and how long each is shown. |
| Fx | Fx | Game | class | Athanor/Assets/Scripts/Game/Fx/Fx.cs | 6 | Spawns exported pixelfx effects by name. |
| FxRefs | FxRefs | Game | class | Athanor/Assets/Scripts/Game/Fx/FxRefs.cs | 6 | The scene's two effect players, handed to every view that flashes, shakes or throws sparks (no statics). |
| ScreenFx | ScreenFx | Game | class | Athanor/Assets/Scripts/Game/Fx/ScreenFx.cs | 8 | Whole-screen effects: a white flash, camera shake, and fading to and from black. |
| ShakeTiming | ShakeTiming | Game | struct | Athanor/Assets/Scripts/Game/Fx/ScreenFx.cs | 17 | The camera shake's two frequencies (radians per second) and how much of the x travel the y axis gets; held by Main.unity. |
| SparkMesh | SparkMesh | Game | class | Athanor/Assets/Scripts/Game/Fx/SparkMesh.cs | 13 | Many 1 px dots and 5x5 sparkles drawn as one mesh at one sorting order: one renderer and at most two draws (one per texture) instead of a SpriteRenderer each. Fill it every frame with Begin, Add, End. |
| SparkParticles | SparkParticles | Game | class | Athanor/Assets/Scripts/Game/Fx/SparkParticles.cs | 13 | Sparks drawn by ParticleSystems (docs/ATHANOR.md §2), only compiled with ATHANOR_SPARK_PARTICLES. Not shipped: it pulls the ParticleSystem engine module into the wasm, which was the thing measured. On |
| Sparks | Sparks | Game | class | Athanor/Assets/Scripts/Game/Fx/Sparks.cs | 13 | Glowing pixel particles: bursts, trails and rising embers. Particles are plain structs integrated here; each sorting order is one lane drawn by one SparkMesh (one renderer, at most two draws), so a bu |
| Particle | Particle | Game | struct | Athanor/Assets/Scripts/Game/Fx/Sparks.cs | 18 |  |
| Lane | Lane | Game | class | Athanor/Assets/Scripts/Game/Fx/Sparks.cs | 23 |  |
| ContentManager | ContentManager | Game | class | Athanor/Assets/Scripts/Game/Managers/ContentManager.cs | 8 | The game's content: the ContentDatabase asset, validated and indexed once at start-up. |
| LocalizationManager | LocalizationManager | Game | class | Athanor/Assets/Scripts/Game/Managers/LocalizationManager.cs | 7 | The two language files; publishes them through Loc and picks the start language from the saved settings. |
| ProgressManager | ProgressManager | Game | class | Athanor/Assets/Scripts/Game/Managers/ProgressManager.cs | 12 | What the player keeps between runs: the journal, the profile (stats, goals done, items won) and what is unlocked. A sandbox (How to play) swaps in a throwaway journal and profile and stores nothing. |
| RunManager | RunManager | Game | class | Athanor/Assets/Scripts/Game/Managers/RunManager.cs | 8 | The run being played, its seed, and the scripted player (F9). Rules stay in RunState; this only owns it. |
| SaveManager | SaveManager | Game | class | Athanor/Assets/Scripts/Game/Managers/SaveManager.cs | 8 | The player's settings and the small saved flags. Storage itself stays in Save (PlayerPrefs; browser storage on the web). |
| Singletons | Singletons | Game | class | Athanor/Assets/Scripts/Game/Managers/Singleton.cs | 11 | Forgets every manager instance when Play starts. Domain reload is off (EditorSettings), so statics survive Stop and Play; without this a second session would find the destroyed managers of the first. |
| Singleton | Singleton | Game | class | Athanor/Assets/Scripts/Game/Managers/Singleton.cs | 30 | A manager that exists once, in Main.unity › Managers. There is no lazy creation and no DontDestroyOnLoad: the scene owns it. Instance throws when the manager is not in the scene, so a missing manager  |
| SpotTimer | SpotTimer | Game | class | Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs | 7 | The random wait before a spot sound: min + u x (max - min), u clamped to 0..1. |
| AmbienceSpots | AmbienceSpots | Game | class | Athanor/Assets/Scripts/Game/Support/AmbienceSpots.cs | 22 | The small one-shot sounds that go with the window picture (a drip, a breath, a creak, a flicker). One timer per rule; a rule runs only while its picture is the one showing and active is true. Time doe |
| Anim | Anim | Game | class | Athanor/Assets/Scripts/Game/Support/Anim.cs | 11 | Beats (Wait), easing curves, and Over for per-frame scripts that are not a move or a fade (the spark trails in GameManager). Moves, fades and scales of objects go through Motion (DOTween, snapped to p |
| Art | Art | Game | class | Athanor/Assets/Scripts/Game/Support/Art.cs | 6 | The art library the running game uses. GameManager sets it from its serialized field; the Game tests set it in GameTestSetup. |
| ArtLibrary | ArtLibrary | Game | class | Athanor/Assets/Scripts/Game/Support/ArtLibrary.cs | 8 | Every sprite, effect sheet, font and material the game looks up by name. Built by Athanor > Refresh Art Library. |
| AudioMute | AudioMute | Game | class | Athanor/Assets/Scripts/Game/Support/AudioMute.cs | 11 | Silences audio while the browser tab is hidden, the app is paused or the window has lost focus. No sound ships in Phase 5, so this is a hook: it sets AudioListener.pause and is audible once sound land |
| AudioMuteHook | AudioMuteHook | Game | class | Athanor/Assets/Scripts/Game/Support/AudioMute.cs | 36 | Feeds the browser's tab visibility and Unity's pause and focus into AudioMute. |
| Clickable | Clickable | Game | class | Athanor/Assets/Scripts/Game/Support/Clickable.cs | 9 | A rectangle around this object that the pointer can hover and click. The highest order under the pointer wins. Holes (world-space rectangles) are cut out of it: the pointer there is not on this object |
| Dev | Dev | Game | class | Athanor/Assets/Scripts/Game/Support/Dev.cs | 9 | Log lines that exist only as the hook of tools/web/webtest.mjs ([tut], [drive], [loc]). The calls, and the strings they build, are compiled out of a release build; a development build and the editor k |
| Fonts | Fonts | Game | class | Athanor/Assets/Scripts/Game/Support/Fonts.cs | 10 | Which font a FontKind uses in the language showing, and the size and line box that go with it. |
| FontKind | FontKind | Game | enum | Athanor/Assets/Scripts/Game/Support/Fonts.cs | 7 |  |
| GameClock | GameClock | Game | class | Athanor/Assets/Scripts/Game/Support/GameClock.cs | 9 | The date the game reads (which week's run the title offers, WeeklyRun). The device's clock, UTC; a test sets a fixed one and calls Reset after. |
| Haptics | Haptics | Game | class | Athanor/Assets/Scripts/Game/Support/Haptics.cs | 11 | Short vibration pulses for rare, meaningful moments (never clicks or Ignite). Only where the browser can vibrate (Android Chrome); Supported is false on desktop, iOS and in the editor, and the Setting |
| KindColors | KindColors | Game | class | Athanor/Assets/Scripts/Game/Support/KindColors.cs | 4 | The label colour for each kind of material. |
| Label | Label | Game | class | Athanor/Assets/Scripts/Game/Support/Label.cs | 11 | A line of pixel text with an optional one-pixel drop shadow. A label bound to a Lang key (Bind) rewrites itself when the language changes; every label swaps its font to the language's. |
| Loc | Loc | Game | class | Athanor/Assets/Scripts/Game/Support/Loc.cs | 12 | The language the game is showing: the loaded Lang (Vietnamese falls back to English), the font set that goes with it and helpers for the words views share. Views never hold text; they ask for a key. E |
| LoopTrack | LoopTrack | Game | struct | Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs | 8 | One music or bed track: the clip, its loudness relative to the others, and whether it loops (the intro and ending do not). |
| LoopPlayer | LoopPlayer | Game | class | Athanor/Assets/Scripts/Game/Support/LoopPlayer.cs | 25 | One loop layer (music or bed) on two sources: the active one fades toward the cue's level, the outgoing one toward 0, so a change is always a crossfade. Fades run on the dt it is given (unscaled time  |
| Motion | Motion | Game | class | Athanor/Assets/Scripts/Game/Support/Motion.cs | 17 | One-shot tweens on DOTween, kept in one place so every move is snapped to whole pixels (Px.Snap). Each call takes its start value explicitly and returns the Tween: group several with Motion.Seq().Grou |
| RarityColors | RarityColors | Game | struct | Athanor/Assets/Scripts/Game/Support/Palette.cs | 8 | One colour per rarity, for code that switches on the rarity. |
| Palette | Palette | Game | class | Athanor/Assets/Scripts/Game/Support/Palette.cs | 18 | The colours two or more files share, by role (Assets/Data/Palette.asset). A colour only one file uses stays on that file's view. GameManager publishes it as Art.Palette. |
| PointerInput | PointerInput | Game | class | Athanor/Assets/Scripts/Game/Support/PointerInput.cs | 8 | Mouse or touch position in world space, press state for this frame, and hover/click dispatch to Clickables. |
| Px | Px | Game | class | Athanor/Assets/Scripts/Game/Support/Px.cs | 9 | The art is laid out on a 640x360 canvas with y running down from the top-left corner. The world uses one unit per pixel with the origin at the screen centre and y up. |
| RarityStars | RarityStars | Game | class | Athanor/Assets/Scripts/Game/Support/RarityStars.cs | 13 | The rarity glyph (SPEC changes 21-24): up to six 7x7 stars on an 8 px pitch, tinted, each with a dark outline made of four offset dark copies. The root sits at the top-left of the row. Built once and  |
| Cue | Cue | Game | class | Athanor/Assets/Scripts/Game/Support/Sfx.cs | 8 | Sound-effect cue ids (the cue table in the sound plan). Call sites name a cue by constant, never a clip. |
| Mix | Mix | Game | class | Athanor/Assets/Scripts/Game/Support/Sfx.cs | 30 | The volume curve shared by sound effects, beds and music. |
| Sfx | Sfx | Game | class | Athanor/Assets/Scripts/Game/Support/Sfx.cs | 44 | Pure sound-effect plan, same shape as Haptics: Play decides, Sink receives. The player subscribes through Sink too, so there is one path and tests read it without playing a clip. |
| VoiceGate | VoiceGate | Game | class | Athanor/Assets/Scripts/Game/Support/Sfx.cs | 79 | Decides which of a fixed number of voices a cue may use: a free one, else the oldest of the lowest priority when that is no higher than the request; the same cue inside its minimum gap is refused. All |
| SfxCueData | SfxCueData | Game | struct | Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs | 9 | One row of the cue table: the clip and its runtime values (baked from tools/sound/cues.json). |
| SfxPlayer | SfxPlayer | Game | class | Athanor/Assets/Scripts/Game/Support/SfxPlayer.cs | 29 | Plays the cues Sfx lets through, on a pool of sources. Not affected by Time.timeScale; AudioMute silences it through AudioListener.pause. A cue asked for before the browser allows sound is simply play |
| SoundDirector | SoundDirector | Game | class | Athanor/Assets/Scripts/Game/Support/SoundDirector.cs | 10 | Feeds the screen state to the two loop layers: asks SoundPlan what each should do and calls Apply only when an input changed. The first pointer-down starts them (browser autoplay). |
| LoopCue | LoopCue | Game | struct | Athanor/Assets/Scripts/Game/Support/SoundPlan.cs | 7 | What one loop layer (music or bed) should do: which track, how loud (before the volume setting), fade length. |
| Track | Track | Game | class | Athanor/Assets/Scripts/Game/Support/SoundPlan.cs | 24 | Music and bed track ids (the files in Audio/Music and Audio/Ambience). |
| SoundPlan | SoundPlan | Game | class | Athanor/Assets/Scripts/Game/Support/SoundPlan.cs | 43 | The music and bed rules (the "Mix rules" table of the sound plan). Pure: state in, LoopCue out. |
| Fade | Fade | Game | class | Athanor/Assets/Scripts/Game/Support/SoundPlan.cs | 101 | The fade step used by both loop layers; runs on unscaled time at the call site. |
| Spawn | Spawn | Game | class | Athanor/Assets/Scripts/Game/Support/Spawn.cs | 13 | Run-time spawners: the objects the game makes while it plays (float numbers, fly-in icons, tutorial rects, link motes, rarity stars). Everything that is on screen from the start is a scene object or a |
| Align | Align | Game | enum | Athanor/Assets/Scripts/Game/Support/Spawn.cs | 7 |  |
| Wording | Wording | Game | class | Athanor/Assets/Scripts/Game/Support/Wording.cs | 8 | The words and colours the Phase 3 screens share: rarities, aspects, event effects and goal rewards. |
| TutorialHole | TutorialHole | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialHole.cs | 10 | One lit window of the tutorial overlay: a SpriteMask that cuts a hole in the dim (the dim draws "visible outside mask"), and the four gold rim pieces round it. TutorialManager keeps a few of these in  |
| TutorialRules | TutorialRules | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialManager.cs | 12 | The decisions around the tutorial that need no scene, so they can be tested. What Begin does is the Core rule TutorialGate.Plan. |
| TutorialManager | TutorialManager | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialManager.cs | 34 | Plays the scripted tutorial over the bench: a dark screen with lit holes and a pulsing gold rim, an arrow, a text box at the top, click locks, and popups held until read. It reads the game's state; it |
| TutorialSequence | TutorialSequence | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialSequence.cs | 15 | The whole tutorial as data: its run settings, the scripted trials, the steps (text and lit areas) and the lesson order. TutorialManager plays it; nothing in the manager names a step id. |
| TutorialStyle | TutorialStyle | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialSettings.cs | 9 | How the tutorial overlay looks and feels: the text box, the popup lines, the rim and arrow, and their timings. |
| TutorialRect | TutorialRect | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 9 | Pure rectangle math for tutorial areas (art pixels, top-left origin). No scene needed, so it is tested alone. |
| TutorialRegion | TutorialRegion | Game | enum | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 39 | A named lit region. Each has its own TutorialHole object under the Tutorial's Holes object (the hole's region field says which). Slot0..Slot8 are the bench tiles (Slot index = tile index); the rect of |
| TutorialAreaDef | TutorialAreaDef | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 48 | What one lit window of a step is: which region, and whether clicks in it reach the game. |
| TutorialStepDef | TutorialStepDef | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 59 | One tutorial line: its text, whether the screen darkens and locks, and what it lights. |
| TutorialActionKind | TutorialActionKind | Game | enum | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 72 | What one entry of the lesson script does. |
| TutorialAction | TutorialAction | Game | struct | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 99 |  |
| TutorialLayDef | TutorialLayDef | Game | struct | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 107 |  |
| TutorialTrialDef | TutorialTrialDef | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 115 | One scripted trial and the lines it plays. |
| CatalystTrialDef | CatalystTrialDef | Game | class | Athanor/Assets/Scripts/Game/Tutorial/TutorialTypes.cs | 129 |  |
| ChoiceCard | ChoiceCard | Game | class | Athanor/Assets/Scripts/Game/Ui/CatalystChoiceView.cs | 11 | What one card of the chooser shows. |
| CatalystChoiceView | CatalystChoiceView | Game | class | Athanor/Assets/Scripts/Game/Ui/CatalystChoiceView.cs | 23 | Three parchment cards, pick one: a catalyst after a depth is cleared, or an aspect at the start of a run and of depths 3 and 5. An aspect's card shows the tile it would land on. |
| Card | Card | Game | class | Athanor/Assets/Scripts/Game/Ui/CatalystChoiceView.cs | 49 |  |
| DevPanel | DevPanel | Game | class | Athanor/Assets/Scripts/Game/Ui/DevPanel.cs | 12 | The dev-mode cheat menu: a small bar under the HUD's Catalyst panel that slides a list of cheats open row by row. Built in code, only when Dev.Available, so the shipped prefabs and a release build do  |
| EventView | EventView | Game | class | Athanor/Assets/Scripts/Game/Ui/EventView.cs | 13 | The event at the start of a depth: what was found, the options that can be taken (each with what it costs and may give), then what came of the one chosen. |
| EventView.Row | EventView.Row | Game | class | Athanor/Assets/Scripts/Game/Ui/EventView.cs | 19 |  |
| GoalRow | GoalRow | Game | class | Athanor/Assets/Scripts/Game/Ui/GoalRow.cs | 6 | One row of the Goals page: the goal and its count, then the reward and its progress bar. |
| GoalToast | GoalToast | Game | class | Athanor/Assets/Scripts/Game/Ui/GoalToast.cs | 11 | A small panel at the top of the screen that says a goal was completed and what it unlocked. Toasts queue; each stays 2.5 seconds or until clicked. It never blocks anything under it but itself. |
| GoalsView | GoalsView | Game | class | Athanor/Assets/Scripts/Game/Ui/GoalsView.cs | 12 | The Goals page: every long-term goal with its progress, grouped by the rarity of what it unlocks. Before a goal is done its reward is named only by kind and rarity; afterwards the item it gave is show |
| JournalCell | JournalCell | Game | class | Athanor/Assets/Scripts/Game/Ui/JournalCell.cs | 8 | One cell of the journal's grid: the material's icon with its click. No star: a starter has no rarity, and the page's title band names it. |
| JournalView | JournalView | Game | class | Athanor/Assets/Scripts/Game/Ui/JournalView.cs | 14 | The journal: every material as an icon (a silhouette until it has been made), and for the selected one the reactions found so far, how many are still unknown, and any hints collected. |
| JournalView.Layout | JournalView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Ui/JournalView.cs | 29 | The numbers of the book that are not its grid (art px, y down), stored in Journal.prefab. |
| JournalView.Row | JournalView.Row | Game | struct | Athanor/Assets/Scripts/Game/Ui/JournalView.cs | 80 | One line of the right-hand page: its text, its ink, and the icons in it (the char index where an icon's slot starts, and the material). |
| PauseMenu | PauseMenu | Game | class | Athanor/Assets/Scripts/Game/Ui/PauseMenu.cs | 13 | The in-run pause, two columns: Resume, How to play (greyed: title only) and Quit to title with a confirm on the left; Sound, Music and Vibration (only where the device can) on the right. Time.timeScal |
| RunOverView | RunOverView | Game | class | Athanor/Assets/Scripts/Game/Ui/RunOverView.cs | 10 | The summary at the end of a run, won or lost. |
| ScrollRows | ScrollRows | Game | class | Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs | 10 | The numbers of a hand-built scroll list (the Settings rows): how far it scrolls, the wheel step, the bar's thumb and how a row is clipped to the viewport. Plain maths on whole art px, no scene, so a t |
| ScrollDrag | ScrollDrag | Game | class | Athanor/Assets/Scripts/Game/Ui/ScrollRows.cs | 43 | One press-and-move on a scroll list: the content follows the pointer 1:1 from where it was pressed, and once the pointer is slop art px away on either axis the press is a drag for good (a release then |
| TitleView | TitleView | Game | class | Athanor/Assets/Scripts/Game/Ui/TitleView.cs | 10 | The title, shown over the candlelit workshop. Runs after PointerInput, so a press and a release are seen in their own frame. |
| TitleView.Layout | TitleView.Layout | Game | struct | Athanor/Assets/Scripts/Game/Ui/TitleView.cs | 64 | The title's positions and colours (art px, y down), stored in Title.prefab. |
| TitleView.Timing | TitleView.Timing | Game | struct | Athanor/Assets/Scripts/Game/Ui/TitleView.cs | 82 | The title's motion: logo fade-in, the sub-title's delay and fade, the glow's colour, base, swing and speed. |
| Tooltip | Tooltip | Game | class | Athanor/Assets/Scripts/Game/Ui/Tooltip.cs | 10 | A small panel with a title and two lines of text that appears beside whatever the pointer rests on. A hand card's tip adds a row under the name with its stars and tier word, and the panel grows by tha |
| Tooltip.Layout | Tooltip.Layout | Game | struct | Athanor/Assets/Scripts/Game/Ui/Tooltip.cs | 21 | The tooltip's inner offsets (px), stored in the Bench prefab. |
| UiButton | UiButton | Game | class | Athanor/Assets/Scripts/Game/Ui/UiButton.cs | 7 | A 120x26 red button with a label: brightens under the pointer, sinks when pressed. |
| UiButton.Look | UiButton.Look | Game | struct | Athanor/Assets/Scripts/Game/Ui/UiButton.cs | 15 | The button's colours and label offsets, stored in each prefab that holds one. |
| ArtLibraryBuilder | ArtLibraryBuilder | Editor | class | Athanor/Assets/Editor/ArtLibraryBuilder.cs | 12 | Collects the sprites, effect sheets, fonts and materials into Assets/Art/ArtLibrary.asset, the one lookup the game uses by name. Run it after new art or effect sheets are imported (the sprite and flip |
| AtlasBuilder | AtlasBuilder | Editor | class | Athanor/Assets/Editor/AtlasBuilder.cs | 27 | Two art steps that run after tools/art/export.mjs, both idempotent: 1. Sprite sheets: the numbered frames of each animation (Background/flame_small_0..7.png ...) are merged into one Multiple-mode shee |
| BalanceReports | BalanceReports | Editor | class | Athanor/Assets/Editor/Balance/BalanceReports.cs | 16 | The balance reports (Athanor > Balance, or BalanceReports.RunBatch). They print numbers and assert nothing. dotnet run --project tools/CoreReports -- balance-matrix \| events \| roles \| newcomer \| balan |
| CheckSprites | CheckSprites | Editor | class | Athanor/Assets/Editor/CheckSprites.cs | 6 |  |
| ContentDatabaseEditor | ContentDatabaseEditor | Editor | class | Athanor/Assets/Editor/Content/ContentInspectors.cs | 9 | ContentDatabase: counts, a Validate button, and a Write Snapshot button. |
| MaterialDefinitionEditor | MaterialDefinitionEditor | Editor | class | Athanor/Assets/Editor/Content/ContentInspectors.cs | 32 | MaterialDefinition: warns when the asset name and the id differ, and when a non-starter has a rarity or a lock. |
| FixCandleImport | FixCandleImport | Editor | class | Athanor/Assets/Editor/FixCandleImport.cs | 4 |  |
| FlipbookImporter | FlipbookImporter | Editor | class | Athanor/Assets/Editor/FlipbookImporter.cs | 14 | Turns each pixelfx or beanfx sheet in Assets/Art/Fx/Sheets (name.png + name.json, exported from pixelfx) into sliced sprites and a FlipbookSheet asset, then adds them to the art library so Fx.Spawn(na |
| FontBuilder | FontBuilder | Editor | class | Athanor/Assets/Editor/FontBuilder.cs | 10 | Bakes the pixel fonts into TextMeshPro bitmap font assets at their native size (crisp, point-filtered). |
| IntroSceneTool | IntroSceneTool | Editor | class | Athanor/Assets/Editor/IntroSceneTool.cs | 15 | Adds the intro's two frame renderers and its three text-band labels to the Story Cutscene of Main.unity and sets the new intro numbers (the scene stays the source of truth; this edits it once). Idempo |
| JournalPrefabTool | JournalPrefabTool | Editor | class | Athanor/Assets/Editor/JournalPrefabTool.cs | 12 | Builds the Journal's title band and page buttons in Journal.prefab (the prefab stays the source of truth; this only edits it, once). The band title copies the "Close" label's look, the starter sub-tit |
| LayoutData | LayoutData | Editor | class | Athanor/Assets/Editor/LayoutData.cs | 11 |  |
| RunManagerEditor | RunManagerEditor | Editor | class | Athanor/Assets/Editor/ManagerInspectors.cs | 10 | RunManager: while playing, the run in progress and a button to pin its seed. |
| ProgressManagerEditor | ProgressManagerEditor | Editor | class | Athanor/Assets/Editor/ManagerInspectors.cs | 35 | ProgressManager: while playing, the journal and profile counts. |
| ManagerSceneMigration | ManagerSceneMigration | Editor | class | Athanor/Assets/Editor/Migration/ManagerSceneMigration.cs | 15 | Creates Main.unity › Managers and its components, and fills their asset fields (database, english, vietnamese) from their asset paths when empty. Idempotent: run it again after a task adds a manager.  |
| RarityStarsTool | RarityStarsTool | Editor | class | Athanor/Assets/Editor/RarityStarsTool.cs | 11 | Gives every stored RarityStars row in the prefabs the slots up to RarityStars.Max (Epic 4, Legendary 5, Mythic 6 stars, owner 2026-11-28). New slots are copies of slot 0 (same sprite, order, scale) se |
| SettingsScrollTool | SettingsScrollTool | Editor | class | Athanor/Assets/Editor/SettingsScrollTool.cs | 15 | Builds the Settings scroll view in Title.prefab and the two-column pause in Pause.prefab (design/ux/settings-scroll.md section 3). The prefabs stay the source of truth; this edits them once and stops  |
| ContentAssets | ContentAssets | Editor | class | Athanor/Assets/Editor/Shared/ContentAssets.cs | 5 | The content assets for Editor tools and tests (no scene, no Resources). |
| ContentSnapshot | ContentSnapshot | Editor | class | Athanor/Assets/Editor/Shared/ContentSnapshot.cs | 9 | Writes the content assets as tools/content/snapshot.json (the shape the content assets had) for the tools that are not Unity: tools/ci/check_repo.py, tools/vault/build_vault.py, tools/art/export.mjs.  |
| EditorGlobals | EditorGlobals | Editor | class | Athanor/Assets/Editor/Shared/EditorGlobals.cs | 10 | Sets the globals GameManager and Sparks would set from their serialized fields at runtime (Art.Lib, Loc.Use, SparkMesh.BaseMaterial), loading the assets through the AssetDatabase. The batch tools (-ex |
| GoldenShots | GoldenShots | Editor | class | Athanor/Assets/Editor/Shared/GoldenShots.cs | 19 | The golden shots: one picture of every view in a fixed, seeded state, in English and Vietnamese. Each view is built the way its prefab test builds it (instantiate, Bind, Show / Open), never through Up |
| JournalShots | JournalShots | Editor | class | Athanor/Assets/Editor/Shared/JournalShots.cs | 13 | Draws the Journal's pages to production/qa/evidence/release1-journal/ for the owner to look at (not the golden files). Batch: -executeMethod JournalShots.Run |
| Reserialize | Reserialize | Editor | class | Athanor/Assets/Editor/Shared/Reserialize.cs | 11 | Rewrites every view prefab and the data assets in the current serializer format, so a field added to a component is stored with its value. Phase 7 uses it after a number moves from code to a prefab. M |
| SfxLibraryBuilder | SfxLibraryBuilder | Editor | class | Athanor/Assets/Editor/Shared/SfxLibraryBuilder.cs | 16 | Bakes the sound library: WAV import settings, then the cue table (tools/sound/cues.json) into the SfxPlayer and the track tables (tools/sound/tracks.json) into the two LoopPlayers and the SoundDirecto |
| StarShots | StarShots | Editor | class | Athanor/Assets/Editor/Shared/StarShots.cs | 12 | Draws one card per rarity, and a Mythic tooltip, to production/qa/evidence/release1-stars/ (camera renders, 2x; not golden files), and logs how far each star row reaches against what sits beside it. B |
| ViewCapture | ViewCapture | Editor | class | Athanor/Assets/Editor/Shared/ViewCapture.cs | 8 | Renders a GameObject alone (in an otherwise empty scene) to a 640x360 image, the way the UI camera draws it. |
| Sim | Sim | Editor | class | Athanor/Assets/Editor/Simulation/Sim.cs | 9 | The simulated players behind the balance tests and the Editor balance reports. |
| Newcomer | Newcomer | Editor | class | Athanor/Assets/Editor/Simulation/Sim.cs | 80 |  |
| Career | Career | Editor | class | Athanor/Assets/Editor/Simulation/Sim.cs | 421 |  |
| RunStats | RunStats | Editor | class | Athanor/Assets/Editor/Simulation/Sim.cs | 531 | What happened over one scripted run, for the balance report. |
| SpriteImportRules | SpriteImportRules | Editor | class | Athanor/Assets/Editor/SpriteImportRules.cs | 10 | Every texture under Assets/Art is pixel art: a point-filtered, uncompressed sprite at 1 pixel per unit. The one exception is Assets/Art/Depth (the HD-2D layers): its pre-blurred pictures (*_far, *_nea |
| TutorialSequenceEditor | TutorialSequenceEditor | Editor | class | Athanor/Assets/Editor/TutorialSequenceEditor.cs | 10 | Select the Tutorial object in Main.unity, pick a step in the Inspector, and the fixed regions it lights are drawn in the Scene view (green: clicks pass, amber: highlight only) with a move handle each. |
| WebBuild | WebBuild | Editor | class | Athanor/Assets/Editor/WebBuild.cs | 10 | Builds the game for the browser into Build/web. Also callable from the command line: unity build Athanor --target WebGL --execute-method WebBuild.Build |
| CatalystSwapTests | CatalystSwapTests | Tests | class | Athanor/Assets/Tests/EditMode/CatalystSwapTests.cs | 12 | Release 0.7.0 (owner 2026-12-04): with every catalyst slot held a cleared depth still offers catalysts; the player takes one and names a held one to drop, or skips. An event's gift with every slot hel |
| ChainTests | ChainTests | Tests | class | Athanor/Assets/Tests/EditMode/ChainTests.cs | 8 | The chain planner on TestContent.Combo(): p 8, q 5, r 2, s 9, t 4, v 1 (Reaction Index). |
| ContentAssetTests | ContentAssetTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentAssetTests.cs | 7 | Rules about the content assets themselves. |
| ContentDatabaseTests | ContentDatabaseTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentDatabaseTests.cs | 9 | ContentDatabase built in memory hands the rules the plain data they read. |
| ContentEnumTests | ContentEnumTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentEnumTests.cs | 9 | The Inspector enums of the content assets spell exactly the names the rules read. |
| ContentSnapshotTests | ContentSnapshotTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentSnapshotTests.cs | 7 | tools/content/snapshot.json is the assets written out; a content change without a new snapshot fails here. |
| ContentTests | ContentTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentTests.cs | 9 |  |
| ContentValidationTests | ContentValidationTests | Tests | class | Athanor/Assets/Tests/EditMode/ContentValidationTests.cs | 6 |  |
| EventCadenceTests | EventCadenceTests | Tests | class | Athanor/Assets/Tests/EditMode/EventCadenceTests.cs | 10 | Release 0.7.0 (owner 2026-12-04): an event comes once every rules.eventEvery depths, and then always one. |
| IgniteTests | IgniteTests | Tests | class | Athanor/Assets/Tests/EditMode/IgniteTests.cs | 8 |  |
| JournalPagesTests | JournalPagesTests | Tests | class | Athanor/Assets/Tests/EditMode/JournalPagesTests.cs | 7 |  |
| TestLang | TestLang | Tests | class | Athanor/Assets/Tests/EditMode/LangTests.cs | 10 | Loads the real language files (Resources/lang/en.json, vi.json), inside Unity. |
| LangTests | LangTests | Tests | class | Athanor/Assets/Tests/EditMode/LangTests.cs | 18 |  |
| LoreTests | LoreTests | Tests | class | Athanor/Assets/Tests/EditMode/LoreTests.cs | 9 | Lore events: the last one seen is not drawn again until another Lore event has been seen. |
| Phase3Tests | Phase3Tests | Tests | class | Athanor/Assets/Tests/EditMode/Phase3Tests.cs | 10 | Phase 3: the profile and its goals, unlocks, the new catalysts, bench rules, aspects, events and the start of a depth. |
| RarityFloorTests | RarityFloorTests | Tests | class | Athanor/Assets/Tests/EditMode/RarityFloorTests.cs | 12 | The recipe rarity floor (owner 2026-12-04, PLAN-R3 § 7), checked by ContentDb from rules.rarityFloor: per result rarity the lowest input rarity, whether a starter may go in, a rarity at least one inpu |
| RarityReportTests | RarityReportTests | Tests | class | Athanor/Assets/Tests/EditMode/RarityReportTests.cs | 17 | Opt-in (Explicit) report: does each rarity pay? Same seeds, the informed bot, but at every catalyst offer it follows one policy: take the first offered catalyst of one rarity (else the bot's pick), a  |
| RarityTests | RarityTests | Tests | class | Athanor/Assets/Tests/EditMode/RarityTests.cs | 9 | Phase 5a-04: catalyst offers and event gifts draw by the optional the content assets "rarityWeights" (Common..WorldSeed). |
| RoleSimTests | RoleSimTests | Tests | class | Athanor/Assets/Tests/EditMode/RoleSimTests.cs | 17 | Two simulated players on the full Phase 3 game (unlocks, aspects, events), each starting from an empty journal and a fresh profile and keeping both from run to run. Admin: knows every recipe and how a |
| RulesTests | RulesTests | Tests | class | Athanor/Assets/Tests/EditMode/RulesTests.cs | 8 |  |
| RunInvariantsTests | RunInvariantsTests | Tests | class | Athanor/Assets/Tests/EditMode/RunInvariantsTests.cs | 13 | The hard rules (RunInvariants) hold whatever is mixed: any stack of catalysts, any tile multipliers, any bench, and whole runs played by a player that picks at random. Every random choice comes from a |
| RunSaveTests | RunSaveTests | Tests | class | Athanor/Assets/Tests/EditMode/RunSaveTests.cs | 12 | A run can be put down at any moment and picked up again: the save is the seed, the options, the journal as the run found it and every move made; picking it up replays the moves. The replayed run must  |
| RunStateTests | RunStateTests | Tests | class | Athanor/Assets/Tests/EditMode/RunStateTests.cs | 9 |  |
| SatchelTests | SatchelTests | Tests | class | Athanor/Assets/Tests/EditMode/SatchelTests.cs | 8 |  |
| JournalTests | JournalTests | Tests | class | Athanor/Assets/Tests/EditMode/SatchelTests.cs | 45 |  |
| ScreenFlowTests | ScreenFlowTests | Tests | class | Athanor/Assets/Tests/EditMode/ScreenFlowTests.cs | 6 |  |
| SeedCodeTests | SeedCodeTests | Tests | class | Athanor/Assets/Tests/EditMode/SeedCodeTests.cs | 13 | A seed code names a run for anyone: the seed and what the run may use. It reads back exactly, refuses any one mistyped character, forgives case, dashes, spaces and look-alike letters, and comes from a |
| SettingsTests | SettingsTests | Tests | class | Athanor/Assets/Tests/EditMode/SettingsTests.cs | 6 |  |
| TestContent | TestContent | Tests | class | Athanor/Assets/Tests/EditMode/TestContent.cs | 6 | The real content, from Assets/Content. |
| TierThresholdTests | TierThresholdTests | Tests | class | Athanor/Assets/Tests/EditMode/TierThresholdTests.cs | 13 | Release 1 re-tiered the 67 made materials from old tiers 1-4 to tiers 1-11. Content written as a tier number (the tier_seeker catalyst, the GiveDiscovery events) must match the same materials it match |
| TimedAspectTests | TimedAspectTests | Tests | class | Athanor/Assets/Tests/EditMode/TimedAspectTests.cs | 13 | Release 0.7.0 (owner 2026-12-04): the event op TempAspect places an aspect (arg) for amount depths, the event's depth included. It is placed like any aspect (a free tile, Cold never on the centre), is |
| TimedCatalystTests | TimedCatalystTests | Tests | class | Athanor/Assets/Tests/EditMode/TimedCatalystTests.cs | 12 | Release 0.7.0 (owner 2026-12-04): a catalyst with depths above 0 lasts that many depths, the one it is taken in included; it holds a slot and frees it at the start of the depth after its last; a shrin |
| WeeklyRunTests | WeeklyRunTests | Tests | class | Athanor/Assets/Tests/EditMode/WeeklyRunTests.cs | 13 | The run of the week rotates every Monday 00:00 UTC; every player gets the same run that week (a run code with the open-by-default unlocks), and is asked about it once a week. The player's level is one |
| AmbienceSpotsTests | AmbienceSpotsTests | Tests | class | Athanor/Assets/Tests/EditModeGame/AmbienceSpotsTests.cs | 8 |  |
| AutoHookTests | AutoHookTests | Tests | class | Athanor/Assets/Tests/EditModeGame/AutoHookTests.cs | 12 | F9 (the scripted player) is a toggle, so tools/web/descents.mjs cannot know its state from its own key presses: a press at the wrong moment left the scripted player off after depth 2 and the run stood |
| ChoiceHookTests | ChoiceHookTests | Tests | class | Athanor/Assets/Tests/EditModeGame/ChoiceHookTests.cs | 14 | The card chooser logs its development hook only once the cards take a click (the deal is over). tools/web/webtest.mjs and descents.mjs click a card after this line; a click before it was lost and the  |
| DepthClickTests | DepthClickTests | Tests | class | Athanor/Assets/Tests/EditModeGame/DepthClickTests.cs | 13 | Clicks on the HD-2D bench: a point of the UI camera's world goes through the world texture and the perspective world camera to the table's tilted top, and the flat point found there is what TileView.C |
| DepthFixture | DepthFixture | Tests | class | Athanor/Assets/Tests/EditModeGame/DepthFixture.cs | 10 | The HD-2D rig of the main scene as test data: the numbers Main.unity holds (LayoutPinTests.Depth_MainScene_KeepsTodaysRigSwayAndTable pins the scene against the same literals). The game code has no co |
| DepthLayerTests | DepthLayerTests | Tests | class | Athanor/Assets/Tests/EditModeGame/DepthLayerTests.cs | 12 | The HD-2D projection maths (HD-2D mockup SPEC, "Layer stack and projection"; removed in P6-22, see git history) and the rules that keep the depth art out of the shipped game. |
| DepthLookTests | DepthLookTests | Tests | class | Athanor/Assets/Tests/EditModeGame/DepthLookTests.cs | 6 |  |
| DescentTimelineTests | DescentTimelineTests | Tests | class | Athanor/Assets/Tests/EditModeGame/DescentTimelineTests.cs | 14 | The descent of Task 6b: the same total time as before, night before the new picture, and nothing left off-screen. The coroutine itself is not run here (EditMode has no frames); its beats are the timel |
| EndingLinesTests | EndingLinesTests | Tests | class | Athanor/Assets/Tests/EditModeGame/EndingLinesTests.cs | 12 | The ending (DECISIONS D09): lines 1 and 3 are shared, line 2 is the made WorldSeed's own, in every language; a seed with no line of its own (a test fixture's ultimate) reads the shared line 2. |
| GameTestSetup | GameTestSetup | Tests | class | Athanor/Assets/Tests/EditModeGame/GameTestSetup.cs | 7 | Once per run of the Game tests: the language files, art library and particle material the game would get from GameManager and Sparks. |
| GoldenShotTests | GoldenShotTests | Tests | class | Athanor/Assets/Tests/EditModeGame/GoldenShotTests.cs | 8 | Every view, in both languages, still looks like the picture recorded in production/qa/evidence/phase7/baseline/golden. |
| HandFanTests | HandFanTests | Tests | class | Athanor/Assets/Tests/EditModeGame/HandFanTests.cs | 11 | B34: in a hand too wide to lay side by side, a card's lettering never leaves its own card for the card before it. |
| HotPathTests | HotPathTests | Tests | class | Athanor/Assets/Tests/EditModeGame/HotPathTests.cs | 12 | Idle frames allocate nothing: a component that has nothing to change this frame builds no string, looks up no sprite and makes no closure. |
| HudTests | HudTests | Tests | class | Athanor/Assets/Tests/EditModeGame/HudTests.cs | 9 | The Redraw button is live only while a redraw is left and the bench is in play. |
| IgniteSequenceTests | IgniteSequenceTests | Tests | class | Athanor/Assets/Tests/EditModeGame/IgniteSequenceTests.cs | 7 | The two pure choices behind the Ignite's bigger look and its "target reached" beat. |
| IntroPanelTests | IntroPanelTests | Tests | class | Athanor/Assets/Tests/EditModeGame/IntroPanelTests.cs | 14 | The intro of Task 7b: seven static frames, each sliding up from below the canvas into the top 240 px, its lines typed in the 120 px text band under it. The coroutine runs only in PlayMode (IntroTests) |
| JournalRecipeIconTests | JournalRecipeIconTests | Tests | class | Athanor/Assets/Tests/EditModeGame/JournalRecipeIconTests.cs | 11 | The journal's recipe lines (Release 1, Task 4c): an icon before every found material's name, one per name, kept with a wrapped name. |
| JournalSeedPageTests | JournalSeedPageTests | Tests | class | Athanor/Assets/Tests/EditModeGame/JournalSeedPageTests.cs | 9 | The seed page of the Journal (Release 1, Task 5b): locked until a WorldSeed is planted, then only the planted seeds; the main journal's total; the ending's seed. |
| JournalViewPagingTests | JournalViewPagingTests | Tests | class | Athanor/Assets/Tests/EditModeGame/JournalViewPagingTests.cs | 10 | The Journal's pager and title bands (Release 1, Task 4): one page per rarity band, Prev and Next with no wrap, no star on a starter. |
| LabelLineBoxTests | LabelLineBoxTests | Tests | class | Athanor/Assets/Tests/EditModeGame/LabelLineBoxTests.cs | 15 | Line-box text (the Descent's depth name, SPEC (f)): the mockup sets it in a CSS line box as tall as the size, so the glyphs sit a half-leading below the box top; TMP puts the baseline one ascender dow |
| LayoutPinTests | LayoutPinTests | Tests | class | Athanor/Assets/Tests/EditModeGame/LayoutPinTests.cs | 11 | Phase 7: numbers that moved from code into Main.unity or a prefab equal the literals the code had. |
| LocTests | LocTests | Tests | class | Athanor/Assets/Tests/EditModeGame/LocTests.cs | 12 | The Game layer's language: Vietnamese draws from SVN-Coder's Crux, every key resolves, and the core's English notes are translated. |
| LoopPlayerTests | LoopPlayerTests | Tests | class | Athanor/Assets/Tests/EditModeGame/LoopPlayerTests.cs | 9 | LoopPlayer crossfades, unscaled-time fades, volume 0, idempotent Resume, and the director's change-only Apply (Review Focus 6, 7, 10). |
| MainDepthTests | MainDepthTests | Tests | class | Athanor/Assets/Tests/EditModeGame/MainDepthTests.cs | 11 | The HD-2D bench in the main scene (5b-07a): layers, the tiles' depth group, clicks through the world ray, the shake. |
| MainDevHookTests | MainDevHookTests | Tests | class | Athanor/Assets/Tests/EditModeGame/MainDevHookTests.cs | 11 | The dev-only hooks tools/web/mainhd2d.mjs drives (5b-07b): F6 mood steps, F10 tile faces in UI units, the bench's place / unplace lines. The key handling is guarded by Application.isEditor \|\| Debug.is |
| MainSceneFixture | MainSceneFixture | Tests | class | Athanor/Assets/Tests/EditModeGame/MainSceneFixture.cs | 14 | Main.unity opened beside the test scene, for the views that are scene objects and not prefabs. Dispose closes it without saving. |
| MotionTests | MotionTests | Tests | class | Athanor/Assets/Tests/EditModeGame/MotionTests.cs | 13 | Motion's helpers make live DOTween tweens that a sequence accepts, and a completed tween lands on whole pixels (the rack flight and the catalyst hop are arcs inside a sequence). |
| NoteTextTests | NoteTextTests | Tests | class | Athanor/Assets/Tests/EditModeGame/NoteTextTests.cs | 8 | An event note (a key and its arguments from the core) reads as the English or Vietnamese sentence the regex-matched wording used to give. |
| PauseTests | PauseTests | Tests | class | Athanor/Assets/Tests/EditModeGame/PauseTests.cs | 10 | The pause menu: time stops and comes back on every exit, Esc toggles, nothing opens in the tutorial, Quit leaves the stored run data alone. |
| PrefabBakeTests | PrefabBakeTests | Tests | class | Athanor/Assets/Tests/EditModeGame/PrefabBakeTests.cs | 13 | The shipped prefabs keep what the views need: a label keeps its key, a button still clicks, the tooltip makes its panel. |
| PrefabFixture | PrefabFixture | Tests | class | Athanor/Assets/Tests/EditModeGame/PrefabFixture.cs | 10 | A copy of a prefab for one test. Dispose calls Destroy automatically. |
| RarityStarsTests | RarityStarsTests | Tests | class | Athanor/Assets/Tests/EditModeGame/RarityStarsTests.cs | 11 | Release 1 (owner 2026-11-28): Common 1, Uncommon 2, Rare 3, Epic 4, Legendary 5, Mythic 6 stars; none for a starter or the WorldSeed. |
| RunOverDepthTests | RunOverDepthTests | Tests | class | Athanor/Assets/Tests/EditModeGame/RunOverDepthTests.cs | 16 | The run-over depth row (owner, phase-5-prep 2026-11-16): a won run says "Planted at depth n" on one line with no value; a lost run says "Depth reached" with "n of 5". The view is reused, so each path  |
| RunSaveStoreTests | RunSaveStoreTests | Tests | class | Athanor/Assets/Tests/EditModeGame/RunSaveStoreTests.cs | 10 | A put-down run survives PlayerPrefs, a damaged one is dropped, and the title asks Continue or New run with the skip dialog. |
| SaveTests | SaveTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SaveTests.cs | 12 | The journal and the profile survive a round trip through PlayerPrefs, and a damaged save never stops the game. |
| SceneBakeTests | SceneBakeTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SceneBakeTests.cs | 12 | The scene objects of Main.unity that are not prefabs (Task 15): their serialized parts are all there, and Bind finishes them. |
| ScrollRowsTests | ScrollRowsTests | Tests | class | Athanor/Assets/Tests/EditModeGame/ScrollRowsTests.cs | 7 | The Settings scroll list's maths (design/ux/settings-scroll.md section 1): range, wheel, drag, bar and clipping. |
| SettingsHapticsTests | SettingsHapticsTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SettingsHapticsTests.cs | 9 | Saved settings (athanor.settings.v1), the haptics plan and the mute-on-hidden-tab hook. |
| SettingsScrollViewTests | SettingsScrollViewTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SettingsScrollViewTests.cs | 10 | The Settings dialog as a scroll view (design/ux/settings-scroll.md): rows in order, placed on the pitch, clipped hits, a drag that never changes a value. |
| SettingsSoundTests | SettingsSoundTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SettingsSoundTests.cs | 9 | The Sound effects and Music rows of the Settings panel: +1 a press, 10 wraps to 0, the click plays at the new level; and one ui.back per player close of the pause menu. |
| SfxBakeTests | SfxBakeTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SfxBakeTests.cs | 8 | The cue table baked into Main.unity by Athanor > Audio > Build Sound Library. |
| SfxPlayerTests | SfxPlayerTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SfxPlayerTests.cs | 8 | SfxPlayer: unknown cues, no output, timeScale 0 and a changed volume (sound plan Review Focus 2 and 5). No clip is heard. |
| SfxTests | SfxTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SfxTests.cs | 8 | The pure sound-effect rules: chain pitch, volume curve, mute, and the voice gate. No clip is played. |
| SoundBakeTests | SoundBakeTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SoundBakeTests.cs | 8 | The loop tables baked into Main.unity by Athanor > Audio > Build Sound Library. |
| SoundPlanTests | SoundPlanTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SoundPlanTests.cs | 8 | The pure music and bed rules (the "Mix rules" table) and the linear fade step. |
| SparksTests | SparksTests | Tests | class | Athanor/Assets/Tests/EditModeGame/SparksTests.cs | 9 | Sparks on batched meshes: same motion and fade as the old SpriteRenderer pool, whole-pixel centres, HDR kept, no garbage. |
| StaticResetTests | StaticResetTests | Tests | class | Athanor/Assets/Tests/EditModeGame/StaticResetTests.cs | 13 | With domain reload off, statics survive Stop and Play. Every allowlisted class has a ResetStatics that [RuntimeInitializeOnLoadMethod(SubsystemRegistration)] runs before the first scene loads; these t |
| TestFx | TestFx | Tests | class | Athanor/Assets/Tests/EditModeGame/TestFx.cs | 10 | Effect players for a test that binds a view: a ScreenFx with its flash and fade sprites, and a Sparks. |
| TierScaleTests | TierScaleTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TierScaleTests.cs | 13 | The tier thresholds written into content follow the 12-tier scale of Release 1: a catalyst's card names the tier its rule uses, in every language, and an event that hands over a discovery always has s |
| TitleWeeklyTests | TitleWeeklyTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TitleWeeklyTests.cs | 8 | The title offers the run of the week with the two-answer dialog, and its progress line names the player's level. |
| TutorialAreaTests | TutorialAreaTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TutorialAreaTests.cs | 7 |  |
| TutorialFlowTests | TutorialFlowTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TutorialFlowTests.cs | 11 | The tutorial's decisions, its sandbox and the scores it shows (the numbers TutorialTests pins in Core). |
| TutorialStepsBakeTests | TutorialStepsBakeTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TutorialStepsBakeTests.cs | 17 | The tutorial steps are scene objects of Main.unity. The baseline (tutorial_lit_baseline.json) is what each step lit when the rects were numbers in TutorialTargets and lists in Drive (art pixels, befor |
| TutorialTests | TutorialTests | Tests | class | Athanor/Assets/Tests/EditModeGame/TutorialTests.cs | 10 | Phase 4: the hooks the tutorial needs, and the tutorial script replayed with every number it shows. |
| AutoplayTraceTests | AutoplayTraceTests | Tests | class | Athanor/Assets/Tests/PlayMode/AutoplayTraceTests.cs | 11 | Main.unity played by the scripted player (F9) on a fixed seed: the gameplay hooks equal the recorded run. |
| CheckpointFlowTests | CheckpointFlowTests | Tests | class | Athanor/Assets/Tests/PlayMode/CheckpointFlowTests.cs | 12 | Release 2 (handover D18): a kept checkpoint is offered on Begin, and "From depth n" starts the run there. |
| DescentTests | DescentTests | Tests | class | Athanor/Assets/Tests/PlayMode/DescentTests.cs | 19 | One real descent of Main.unity (the scripted player clears depth 1): the window goes to night before the new picture, the run reaches the catalyst choice (no soft-lock) and every moved object is back  |
| RenderSampler | RenderSampler | Tests | class | Athanor/Assets/Tests/PlayMode/DescentTests.cs | 54 | What the UI camera and the world picture quad were at when the camera RENDERED (beginCameraRendering runs after LateUpdate, so ScreenFx has had its say), the cutscene root too. The batch runner has no |
| FullSlotsTests | FullSlotsTests | Tests | class | Athanor/Assets/Tests/PlayMode/FullSlotsTests.cs | 18 | Every catalyst slot held (hard rule H9): the offer after a cleared depth and an event's catalyst gift must not stop the run. Main.unity plays a seed whose run meets the case. The seed is found by play |
| ErrorLog | ErrorLog | Tests | class | Athanor/Assets/Tests/PlayMode/FullSlotsTests.cs | 36 | Every error and exception logged while it is alive, but a missing catalyst icon: check_repo ICONS holds the icons, and a card drawn without one must not hide whether the flow went on. Any other error  |
| IntroTests | IntroTests | Tests | class | Athanor/Assets/Tests/PlayMode/IntroTests.cs | 19 | "Watch intro" of Main.unity played from the title to its end: the seven panels come and go, the click on "click to begin" ends it, and the flow is back on the title (no soft-lock). With ATHANOR_SHOTS= |
| ManagerBootTests | ManagerBootTests | Tests | class | Athanor/Assets/Tests/PlayMode/ManagerBootTests.cs | 10 | Main.unity boots with its managers in place and in order. |
| MainScene | MainScene | Tests | class | Athanor/Assets/Tests/PlayMode/PlayModeKit.cs | 16 | Main.unity loaded beside the test runner's scene. |
| PrefsSnapshot | PrefsSnapshot | Tests | class | Athanor/Assets/Tests/PlayMode/PlayModeKit.cs | 37 | Takes the game's PlayerPrefs keys aside and gives the test a known start; Dispose puts the player's keys back. |
| TraceRecorder | TraceRecorder | Tests | class | Athanor/Assets/Tests/PlayMode/PlayModeKit.cs | 72 | The gameplay lines of the dev hooks (Dev.Hook logs them), in order. |
| Baseline | Baseline | Tests | class | Athanor/Assets/Tests/PlayMode/PlayModeKit.cs | 96 | Text baselines under Tests/PlayMode/Baselines. ATHANOR_RECORD=1 writes them instead of comparing. |
| ResumeRunTests | ResumeRunTests | Tests | class | Athanor/Assets/Tests/PlayMode/ResumeRunTests.cs | 15 | Pause at any moment and lose nothing: a run played a little, the page closed (the scene unloaded), the game started again, Begin answered Continue: the same run is on the bench, laid tiles and all. No |
| SfxTraceTests | SfxTraceTests | Tests | class | Athanor/Assets/Tests/PlayMode/SfxTraceTests.cs | 13 | Main.unity played by the scripted player on a fixed seed: which cues the call sites request, and in what order. |
| SingletonTests | SingletonTests | Tests | class | Athanor/Assets/Tests/PlayMode/SingletonTests.cs | 9 |  |
| TutorialTraceTests | TutorialTraceTests | Tests | class | Athanor/Assets/Tests/PlayMode/TutorialTraceTests.cs | 13 | The first-run tutorial auto-driven from Begin to line 5.5: its lines and popup scores equal the recorded run. |
| WeeklyRunFlowTests | WeeklyRunFlowTests | Tests | class | Athanor/Assets/Tests/PlayMode/WeeklyRunFlowTests.cs | 14 | The run of the week: in a week not yet asked, Begin offers it; Play it starts the week's seed with the open-by-default unlocks; the week is then marked asked, so the next Begin goes straight to a fres |
| WinReloadTests | WinReloadTests | Tests | class | Athanor/Assets/Tests/PlayMode/WinReloadTests.cs | 16 | Release 1 sign-off (written after the code): a real run is won by the scripted player through GameManager (Resolve, Profile.RunEnded, Save.StoreProfile), the profile is read back from PlayerPrefs the  |

## Members
| type | kind | name | line | sig |
|---|---|---|---|---|
| AutoPlayer | field | HintValue | 29 | public double HintValue = 0 |
| AutoPlayer | field | RedrawWhenIdle | 31 | public bool RedrawWhenIdle = true |
| AutoPlayer | field | SeekFrontier | 33 | public bool SeekFrontier = false |
| AutoPlayer | field | Wanted | 35 | public Dictionary<string, int> Wanted |
| AutoPlayer | method | CanMake | 37 | public bool CanMake(string id) |
| AutoPlayer | method | CostOf | 39 | public int CostOf(string id) |
| AutoPlayer | property | KnowsTheWay | 40 | public bool KnowsTheWay |
| AutoPlayer | method | Demand | 42 | public int Demand(string id) |
| AutoPlayer | ctor | AutoPlayer | 51 | public AutoPlayer(ContentDb db) |
| AutoPlayer | method | Step | 89 | public void Step(RunState run) |
| AutoPlayer | method | Decide | 95 | public AutoMove Decide(RunState run) |
| AutoPlayer | property | Move | 250 | struct Move |
| AutoMove | value | None | 11 | None |
| AutoMove | value | ChoseCatalyst | 11 | ChoseCatalyst |
| AutoMove | value | Redrew | 11 | Redrew |
| AutoMove | value | ReadyToIgnite | 11 | ReadyToIgnite |
| AutoMove | value | ChoseAspect | 11 | ChoseAspect |
| AutoMove | value | ChoseEvent | 11 | ChoseEvent |
| BenchRules | field | Diagonals | 14 | public bool Diagonals |
| BenchRules | field | HeatPlus | 15 | public int RiShift, HeatPlus |
| BenchRules | field | Pivot | 16 | public int Pivot = -1 |
| BenchRules | field | Blocked | 17 | public readonly bool[] Blocked = new bool[Bench.TileCount] |
| BenchRules | field | RiBonus | 18 | public readonly int[] RiBonus = new int[Bench.TileCount] |
| BenchRules | field | Kiln | 19 | public readonly bool[] Kiln = new bool[Bench.TileCount], Crossroads = new bool[Bench.TileCount] |
| BenchRules | field | Links | 20 | public readonly List<LinkPair> Links = new List<LinkPair>() |
| BenchRules | property | HubMult | 22 | public readonly int[] HubMult = |
| BenchRules | field | Heavy | 23 | public readonly bool[] Heavy = new bool[Bench.TileCount] |
| BenchRules | field | AttunedKind | 24 | public readonly string[] AttunedKind = new string[Bench.TileCount] |
| BenchRules | field | AttunedTiers | 26 | public readonly int[] AttunedTiers = new int[Bench.TileCount] |
| BenchRules | field | SeedBonus | 27 | public readonly int[] SeedBonus = new int[Bench.TileCount] |
| BenchRules | property | None | 30 | public static readonly BenchRules None = new BenchRules(), Diagonal = new BenchRules |
| BenchRules | method | Plain | 31 | public static BenchRules Plain(bool diagonals) |
| BenchRules | method | Around | 36 | public int[] Around(int tile) |
| BenchRules | method | Ri | 73 | public int Ri(ContentDb db, int tile, string id) |
| BenchRules | method | Touch | 80 | public bool Touch(int a, int b) |
| ScoreContext | field | Depth | 86 | public int Depth = 1, EmptyTiles |
| ScoreContext | field | Rules | 87 | public BenchRules Rules = BenchRules.None |
| ScoreContext | field | EmptyAtIgnite | 88 | public bool[] EmptyAtIgnite |
| ScoreContext | field | TripleFirst | 89 | public bool TripleFirst |
| ScoreContext | field | IsStarter | 90 | public Func<string, bool> IsStarter |
| ChainStep | field | Hub | 13 | public int Hub |
| ChainStep | field | Tiles | 14 | public int[] Tiles |
| ChainStep | field | Items | 15 | public string[] Items |
| ChainStep | field | Recipe | 16 | public RecipeData Recipe |
| ChainStep | field | Sputter | 17 | public bool Sputter |
| ChainPlan | field | Steps | 22 | public readonly List<ChainStep> Steps = new List<ChainStep>() |
| ChainPlan | field | Final | 23 | public string[] Final |
| ChainPlan | field | Made | 24 | public bool[] Made |
| ChainPlanner | field | SputterSize | 35 | public const int SputterSize = 3 |
| ChainPlanner | method | Neighbours | 37 | public static IEnumerable<int> Neighbours(int tile, bool diagonals) |
| ChainPlanner | method | Neighbours | 38 | public static int[] Neighbours(int tile, BenchRules rules) |
| ChainPlanner | method | Heat | 45 | public static int Heat(string[] tiles, int hub, ContentDb db, bool diagonals) |
| ChainPlanner | method | Heat | 47 | public static int Heat(string[] tiles, int hub, ContentDb db, BenchRules rules) |
| ChainPlanner | method | MatchAt | 56 | public static ChainStep MatchAt(string[] tiles, int hub, ContentDb db, bool diagonals) |
| ChainPlanner | method | MatchAt | 57 | public static ChainStep MatchAt(string[] tiles, int hub, ContentDb db, BenchRules rules) |
| ChainPlanner | method | ShortAt | 63 | public static RecipeData ShortAt(string[] tiles, int hub, ContentDb db, bool diagonals) |
| ChainPlanner | method | ShortAt | 64 | public static RecipeData ShortAt(string[] tiles, int hub, ContentDb db, BenchRules rules) |
| ChainPlanner | method | Plan | 109 | public static ChainPlan Plan(string[] tiles, ContentDb db, bool diagonals, bool sputters = true) |
| ChainPlanner | method | Plan | 112 | public static ChainPlan Plan(string[] tiles, ContentDb db, BenchRules rules, bool sputters = true) |
| CheckpointData | field | depth | 10 | public int depth |
| CheckpointData | field | run | 11 | public RunSaveData run |
| Checkpoint | method | JustReached | 22 | public static bool JustReached(RunState run, ContentDb db) |
| Checkpoint | method | Replaces | 25 | public static bool Replaces(int depth, int keptDepth) |
| Checkpoint | method | Capture | 28 | public static CheckpointData Capture(RunState run) |
| AspectDefinition | field | displayName | 10 | public string displayName = |
| AspectDefinition | field | effect | 12 | public AspectEffect effect |
| AspectDefinition | field | scope | 13 | public AspectScope scope |
| AspectDefinition | field | group | 14 | public AspectGroup group |
| AspectDefinition | method | ToData | 19 | public AspectData ToData() |
| CatalystDefinition | field | displayName | 10 | public string displayName = |
| CatalystDefinition | field | effect | 12 | public CatalystEffect effect |
| CatalystDefinition | field | amount | 14 | public float amount |
| CatalystDefinition | field | rarity | 15 | public RarityId rarity = RarityId.Common |
| CatalystDefinition | method | ToData | 21 | public CatalystData ToData() |
| ContentDatabase | field | rules | 14 | public GameRules rules |
| ContentDatabase | field | materials | 15 | public List<MaterialDefinition> materials = new List<MaterialDefinition>() |
| ContentDatabase | field | recipes | 16 | public List<RecipeDefinition> recipes = new List<RecipeDefinition>() |
| ContentDatabase | field | catalysts | 17 | public List<CatalystDefinition> catalysts = new List<CatalystDefinition>() |
| ContentDatabase | field | aspects | 18 | public List<AspectDefinition> aspects = new List<AspectDefinition>() |
| ContentDatabase | field | events | 19 | public List<EventDefinition> events = new List<EventDefinition>() |
| ContentDatabase | field | goals | 20 | public List<GoalDefinition> goals = new List<GoalDefinition>() |
| ContentDatabase | method | ToContentData | 23 | public ContentData ToContentData() |
| CatalystEffect | value | KindDouble | 17 | KindDouble |
| CatalystEffect | value | CentreTwice | 17 | CentreTwice |
| CatalystEffect | value | FirstTriple | 17 | FirstTriple |
| CatalystEffect | value | Diagonals | 17 | Diagonals |
| CatalystEffect | value | ExtraTrial | 17 | ExtraTrial |
| CatalystEffect | value | ExtraHand | 17 | ExtraHand |
| CatalystEffect | value | DiscoveryTriple | 17 | DiscoveryTriple |
| CatalystEffect | value | EmptyTileBonus | 17 | EmptyTileBonus |
| CatalystEffect | value | ChainPlus | 17 | ChainPlus |
| CatalystEffect | value | ComboBonus | 18 | ComboBonus |
| CatalystEffect | value | PairBonus | 18 | PairBonus |
| CatalystEffect | value | FlatPerReaction | 18 | FlatPerReaction |
| CatalystEffect | value | TierDouble | 18 | TierDouble |
| CatalystEffect | value | StarterDouble | 18 | StarterDouble |
| CatalystEffect | value | ExtraRedraw | 18 | ExtraRedraw |
| CatalystEffect | value | HeatPlus | 18 | HeatPlus |
| CatalystEffect | value | Salvage | 18 | Salvage |
| CatalystEffect | value | ChainFrom | 18 | ChainFrom |
| CatalystEffect | value | DepthScale | 19 | DepthScale |
| CatalystEffect | value | FreeDiscovery | 19 | FreeDiscovery |
| CatalystEffect | value | AllScale | 19 | AllScale |
| CatalystEffect | value | SecondChance | 19 | SecondChance |
| ContentNames | method | Rarity | 50 | public static string Rarity(RarityId r) |
| ContentNames | method | Kind | 52 | public static string Kind(KindOrNone k) |
| ContentNames | method | Need | 54 | public static string Need(EventNeed n) |
| ContentNames | method | Stat | 56 | public static string Stat(GoalStat s) |
| ContentNames | method | Reward | 58 | public static string Reward(RewardKind k) |
| ContentNames | method | Parse | 61 | public static T Parse<T>(string s, T none) where T : struct, Enum |
| ContentNames | method | ParseStat | 64 | public static GoalStat ParseStat(string s) |
| ContentNames | method | ParseReward | 72 | public static RewardKind ParseReward(string s) |
| RarityId | value | Unset | 9 | Unset |
| RarityId | value | Common | 9 | Common |
| RarityId | value | Uncommon | 9 | Uncommon |
| RarityId | value | Rare | 9 | Rare |
| RarityId | value | Epic | 9 | Epic |
| RarityId | value | Legendary | 9 | Legendary |
| RarityId | value | Mythic | 9 | Mythic |
| RarityId | value | WorldSeed | 9 | WorldSeed |
| KindOrNone | value | None | 12 | None |
| KindOrNone | value | Ore | 12 | Ore |
| KindOrNone | value | Metal | 12 | Metal |
| KindOrNone | value | Crystal | 12 | Crystal |
| KindOrNone | value | Powder | 12 | Powder |
| KindOrNone | value | Potion | 12 | Potion |
| KindOrNone | value | Plant | 12 | Plant |
| KindOrNone | value | Beast | 12 | Beast |
| AspectEffect | value | Doubled | 23 | Doubled |
| AspectEffect | value | Anchor | 23 | Anchor |
| AspectEffect | value | Heated | 23 | Heated |
| AspectEffect | value | Echo | 23 | Echo |
| AspectEffect | value | Attuned | 23 | Attuned |
| AspectEffect | value | Seed | 23 | Seed |
| AspectEffect | value | Fallow | 23 | Fallow |
| AspectEffect | value | Heavy | 23 | Heavy |
| AspectEffect | value | Cold | 23 | Cold |
| AspectEffect | value | Volatile | 23 | Volatile |
| AspectEffect | value | Greedy | 23 | Greedy |
| AspectEffect | value | Bridge | 23 | Bridge |
| AspectEffect | value | OpenBench | 23 | OpenBench |
| AspectEffect | value | Kiln | 23 | Kiln |
| AspectEffect | value | Crossroads | 23 | Crossroads |
| AspectEffect | value | Pivot | 23 | Pivot |
| AspectScope | value | Tile | 26 | Tile |
| AspectScope | value | Link | 26 | Link |
| AspectScope | value | Bench | 26 | Bench |
| AspectGroup | value | Cheap | 29 | Cheap |
| AspectGroup | value | Engine | 29 | Engine |
| EventOp | value | Trials | 32 | Trials |
| EventOp | value | Hand | 32 | Hand |
| EventOp | value | Redraws | 32 | Redraws |
| EventOp | value | RiShift | 32 | RiShift |
| EventOp | value | GiveDiscovery | 32 | GiveDiscovery |
| EventOp | value | LoseRack | 32 | LoseRack |
| EventOp | value | LoseCard | 32 | LoseCard |
| EventOp | value | FirstTriple | 32 | FirstTriple |
| EventOp | value | Hint | 32 | Hint |
| EventOp | value | BlockTile | 32 | BlockTile |
| EventOp | value | HeatTile | 32 | HeatTile |
| EventOp | value | CatalystUpgrade | 32 | CatalystUpgrade |
| EventOp | value | CatalystGift | 32 | CatalystGift |
| EventOp | value | Nothing | 32 | Nothing |
| EventOp | value | TempAspect | 32 | TempAspect |
| EventKind | value | Choice | 35 | Choice |
| EventKind | value | Gamble | 35 | Gamble |
| EventKind | value | Find | 35 | Find |
| EventKind | value | Shrine | 35 | Shrine |
| EventKind | value | Hazard | 35 | Hazard |
| EventKind | value | Boon | 35 | Boon |
| EventKind | value | Lore | 35 | Lore |
| EventNeed | value | None | 38 | None |
| EventNeed | value | Rack | 38 | Rack |
| EventNeed | value | Catalyst | 38 | Catalyst |
| EventNeed | value | Trial | 38 | Trial |
| EventNeed | value | Redraw | 38 | Redraw |
| GoalStat | value | RunsStarted | 41 | RunsStarted |
| GoalStat | value | RunsWon | 41 | RunsWon |
| GoalStat | value | WonNoRedraw | 41 | WonNoRedraw |
| GoalStat | value | DepthReached | 41 | DepthReached |
| GoalStat | value | Ignites | 41 | Ignites |
| GoalStat | value | ChainLongest | 41 | ChainLongest |
| GoalStat | value | ComboLargest | 41 | ComboLargest |
| GoalStat | value | BestIgnite | 41 | BestIgnite |
| GoalStat | value | JournalEntries | 41 | JournalEntries |
| GoalStat | value | JournalComplete | 41 | JournalComplete |
| RewardKind | value | Starter | 44 | Starter |
| RewardKind | value | Catalyst | 44 | Catalyst |
| ContentValidation | method | Check | 6 | public static string Check(ContentDatabase db) |
| EventEffectDef | field | op | 11 | public EventOp op |
| EventEffectDef | field | amount2 | 13 | public int amount, amount2 |
| EventEffectDef | method | ToData | 15 | public EffectData ToData() |
| EventOutcomeDef | field | gain | 24 | public EventEffectDef[] gain = new EventEffectDef[0] |
| EventOutcomeDef | method | ToData | 26 | public EventOutcome ToData() |
| EventOptionDef | field | label | 33 | public string label = |
| EventOptionDef | field | requires | 34 | public EventNeed requires |
| EventOptionDef | field | cost | 35 | public EventEffectDef[] cost = new EventEffectDef[0] |
| EventOptionDef | field | outcomes | 36 | public EventOutcomeDef[] outcomes = new EventOutcomeDef[0] |
| EventOptionDef | method | ToData | 38 | public EventOption ToData() |
| EventDefinition | field | id | 49 | public string id = |
| EventDefinition | field | type | 52 | public EventKind type |
| EventDefinition | field | options | 56 | public EventOptionDef[] options = new EventOptionDef[0] |
| EventDefinition | method | ToData | 59 | public EventData ToData() |
| RarityFloorRow | method | ToData | 18 | public RarityFloorData ToData() |
| GameRules | field | rarityFloor | 50 | public RarityFloorRow[] rarityFloor = new RarityFloorRow[0] |
| GameRules | field | rarityWeights | 59 | public int[] rarityWeights = new int[0] |
| GameRules | method | ToData | 62 | public RulesData ToData() |
| GoalDefinition | field | id | 9 | public string id = |
| GoalDefinition | field | stat | 11 | public GoalStat stat |
| GoalDefinition | field | rewardKind | 13 | public RewardKind rewardKind |
| GoalDefinition | method | ToData | 17 | public GoalData ToData() |
| MaterialDefinition | field | id | 10 | public string id = |
| MaterialDefinition | field | displayName | 12 | public string displayName = |
| MaterialDefinition | field | kind | 13 | public Kind kind |
| MaterialDefinition | field | starter | 17 | public bool starter |
| MaterialDefinition | field | glow | 20 | public Color glow = Color.white |
| MaterialDefinition | field | hasGlow | 22 | public bool hasGlow = true |
| MaterialDefinition | field | rarity | 24 | public RarityId rarity |
| MaterialDefinition | field | locked | 26 | public bool locked |
| MaterialDefinition | method | ToData | 29 | public MaterialData ToData() |
| RecipeDefinition | field | items | 10 | public MaterialDefinition[] items = new MaterialDefinition[0] |
| RecipeDefinition | field | result | 13 | public MaterialDefinition result |
| RecipeDefinition | method | ToData | 16 | public RecipeData ToData() |
| RulesData | field | handBase | 44 | public int handMin, handBase |
| RulesData | field | trialsFinalDepth | 46 | public int trials, trialsFinalDepth |
| RulesData | field | redraws | 48 | public int redraws |
| RulesData | field | starterCopies | 50 | public int starterCopies |
| RulesData | field | offerSize | 52 | public int offerSize |
| RulesData | field | catalystSlots | 54 | public int catalystSlots |
| RulesData | field | rackSize | 56 | public int rackSize |
| RulesData | field | pouchCards | 58 | public int pouchCards |
| RulesData | field | maxRi | 60 | public int maxRi |
| RulesData | field | firstReactionMult | 62 | public int firstReactionMult |
| RulesData | field | aspectDepths | 64 | public int[] aspectDepths |
| RulesData | field | eventEvery | 67 | public int eventEvery |
| RulesData | field | potencyByTier | 69 | public long[] potencyByTier |
| RulesData | field | rarityFloor | 71 | public RarityFloorData[] rarityFloor = new RarityFloorData[0] |
| ContentData | field | rules | 77 | public RulesData rules |
| ContentData | field | materials | 78 | public MaterialData[] materials |
| ContentData | field | recipes | 79 | public RecipeData[] recipes |
| ContentData | field | catalysts | 80 | public CatalystData[] catalysts |
| ContentData | field | depthTargets | 81 | public int[] depthTargets |
| ContentData | field | targetGrowth | 83 | public float targetGrowth |
| ContentData | field | depthNames | 84 | public string[] depthNames |
| ContentData | field | ultimate | 85 | public string ultimate |
| ContentData | field | goals | 86 | public GoalData[] goals |
| ContentData | field | aspects | 87 | public AspectData[] aspects |
| ContentData | field | events | 88 | public EventData[] events |
| ContentData | field | noEventWeight | 89 | public int noEventWeight |
| ContentData | field | rarityWeights | 91 | public int[] rarityWeights |
| ProfileData | field | version | 101 | public int version = 1, rewardSeed |
| ProfileData | field | comboLargest | 102 | public int runsStarted, runsWon, wonNoRedraw, depthReached, ignites, chainLongest, comboLargest |
| ProfileData | field | bestIgnite | 103 | public long bestIgnite |
| ProfileData | field | unlockedCatalysts | 104 | public string[] completed, unlockedStarters, unlockedCatalysts |
| ProfileData | field | rewards | 105 | public RewardLogData[] rewards |
| ProfileData | field | lastLore | 106 | public string lastLore |
| ProfileData | field | planted | 108 | public string[] planted |
| Rarities | field | Common | 113 | public const string Common = "Common", Uncommon = "Uncommon", Rare = "Rare", Epic = "Epic", Legendary = "Legendary", Mythic = "Mythic", WorldSeed = |
| Rarities | property | All | 115 | public static readonly string[] All = |
| Rarities | method | Rank | 116 | public static int Rank(string rarity) |
| Rarities | method | Of | 117 | public static string Of(string rarity) |
| Rarities | field | MaxTier | 120 | public const int MaxTier = 12 |
| Rarities | method | RarityOf | 122 | public static string RarityOf(int tier) |
| Rarities | method | RarityOf | 128 | public static string RarityOf(MaterialData m) |
| Effects | field | KindDouble | 134 | public const string KindDouble = "KindDouble", CentreTwice = "CentreTwice", FirstTriple = "FirstTriple", Diagonals = "Diagonals", ExtraTrial = "ExtraTrial", ExtraHand = "ExtraHand", DiscoveryTriple =  |
| Effects | property | All | 142 | public static readonly string[] All = |
| AspectEffects | field | Doubled | 153 | public const string Doubled = "Doubled", Anchor = "Anchor", Heated = "Heated", Echo = "Echo", Attuned = "Attuned", Seed = "Seed", Fallow = "Fallow", Heavy = "Heavy", Cold = "Cold", Volatile = "Volatil |
| AspectEffects | property | All | 156 | public static readonly string[] All = |
| Ops | field | Trials | 165 | public const string Trials = "Trials", Hand = "Hand", Redraws = "Redraws", RiShift = "RiShift", GiveDiscovery = "GiveDiscovery", LoseRack = "LoseRack", LoseCard = "LoseCard", FirstTriple = "FirstTripl |
| Ops | property | All | 170 | public static readonly string[] All = |
| Ops | field | NeedRack | 175 | public const string NeedRack = "Rack", NeedCatalyst = "Catalyst", NeedTrial = "Trial", NeedRedraw = |
| Ops | property | Needs | 176 | public static readonly string[] Needs = |
| Ops | property | Types | 177 | public static readonly string[] Types = |
| StatIds | field | RunsStarted | 183 | public const string RunsStarted = "runsStarted", RunsWon = "runsWon", WonNoRedraw = "wonNoRedraw", DepthReached = "depthReached", Ignites = "ignites", ChainLongest = "chainLongest", ComboLargest = "co |
| StatIds | property | All | 186 | public static readonly string[] All = |
| Kind | value | Ore | 5 | Ore |
| Kind | value | Metal | 5 | Metal |
| Kind | value | Crystal | 5 | Crystal |
| Kind | value | Powder | 5 | Powder |
| Kind | value | Potion | 5 | Potion |
| Kind | value | Plant | 5 | Plant |
| Kind | value | Beast | 5 | Beast |
| ContentDb | field | MinItems | 19 | public const int MinItems = 2, MaxItems = 5, MaxCopies = 2, MinReactivity = 1, MaxReactivity = 10 |
| ContentDb | ctor | ContentDb | 23 | public ContentDb(ContentData data) |
| ContentDb | method | FloorBreaks | 161 | public List<string> FloorBreaks(IReadOnlyList<RarityFloorData> floor) |
| ContentDb | property | Rules | 200 | public RulesData Rules |
| ContentDb | property | FinalDepth | 203 | public int FinalDepth |
| ContentDb | method | LockedIn | 234 | public List<string> LockedIn(string rewardKind, string rarity) |
| ContentDb | property | Starters | 242 | public IReadOnlyList<MaterialData> Starters |
| ContentDb | property | Materials | 243 | public IReadOnlyList<MaterialData> Materials |
| ContentDb | property | Recipes | 244 | public IReadOnlyList<RecipeData> Recipes |
| ContentDb | property | Catalysts | 245 | public IReadOnlyList<CatalystData> Catalysts |
| ContentDb | property | Goals | 246 | public IReadOnlyList<GoalData> Goals |
| ContentDb | property | Aspects | 247 | public IReadOnlyList<AspectData> Aspects |
| ContentDb | property | Events | 248 | public IReadOnlyList<EventData> Events |
| ContentDb | property | NoEventWeight | 249 | public int NoEventWeight |
| ContentDb | method | RarityWeight | 252 | public int RarityWeight(string rarity) |
| ContentDb | property | UniformRarity | 255 | public bool UniformRarity |
| ContentDb | method | DrawCatalysts | 258 | public List<CatalystData> DrawCatalysts(List<CatalystData> pool, int n, Rng rng) |
| ContentDb | method | PickCatalyst | 267 | public CatalystData PickCatalyst(IList<CatalystData> pool, Rng rng) |
| ContentDb | method | Catalyst | 276 | public CatalystData Catalyst(string id) |
| ContentDb | property | Ultimate | 277 | public string Ultimate |
| ContentDb | method | IsUltimate | 279 | public bool IsUltimate(string id) |
| ContentDb | method | Material | 281 | public MaterialData Material(string id) |
| ContentDb | method | Has | 282 | public bool Has(string id) |
| ContentDb | method | KindOf | 283 | public Kind KindOf(string id) |
| ContentDb | method | PartnersOf | 284 | public IEnumerable<string> PartnersOf(string id) |
| ContentDb | method | Reactivity | 286 | public int Reactivity(string id) |
| ContentDb | method | TotalReactivity | 287 | public int TotalReactivity(RecipeData r) |
| ContentDb | method | KeyOf | 288 | public string KeyOf(RecipeData r) |
| ContentDb | method | Company | 291 | public int Company(RecipeData r) |
| ContentDb | method | RecipesContaining | 294 | public IReadOnlyList<RecipeData> RecipesContaining(string id) |
| ContentDb | method | TryCombo | 297 | public bool TryCombo(IEnumerable<string> items, out RecipeData recipe) |
| ContentDb | method | TryReact | 299 | public bool TryReact(string a, string b, out string result) |
| ContentDb | method | TargetFor | 307 | public long TargetFor(int depth) |
| ContentDb | method | DepthName | 336 | public string DepthName(int depth) |
| ContentDb | method | BasePotency | 343 | public long BasePotency(int tier) |
| ContentDb | method | PairKey | 345 | public static string PairKey(string a, string b) |
| ContentDb | method | ComboKey | 348 | public static string ComboKey(IEnumerable<string> items) |
| EffectOp | value | Trials | 8 | Trials |
| EffectOp | value | Hand | 8 | Hand |
| EffectOp | value | Redraws | 8 | Redraws |
| EffectOp | value | RiShift | 8 | RiShift |
| EffectOp | value | GiveDiscovery | 9 | GiveDiscovery |
| EffectOp | value | LoseRack | 9 | LoseRack |
| EffectOp | value | LoseCard | 9 | LoseCard |
| EffectOp | value | FirstTriple | 9 | FirstTriple |
| EffectOp | value | Hint | 10 | Hint |
| EffectOp | value | BlockTile | 10 | BlockTile |
| EffectOp | value | HeatTile | 10 | HeatTile |
| EffectOp | value | CatalystUpgrade | 10 | CatalystUpgrade |
| EffectOp | value | CatalystGift | 11 | CatalystGift |
| EffectOp | value | Nothing | 11 | Nothing |
| EventNeedType | value | None | 17 | None |
| EventNeedType | value | Rack | 18 | Rack |
| EventNeedType | value | Catalyst | 19 | Catalyst |
| EventNeedType | value | Trial | 20 | Trial |
| EventNeedType | value | Redraw | 21 | Redraw |
| EventType | value | Choice | 27 | Choice |
| EventType | value | Gamble | 27 | Gamble |
| EventType | value | Find | 27 | Find |
| EventType | value | Shrine | 27 | Shrine |
| EventType | value | Hazard | 27 | Hazard |
| EventType | value | Boon | 27 | Boon |
| EventType | value | Lore | 27 | Lore |
| Bench | field | Size | 9 | public const int Size = 3, TileCount = 9, Centre = 4 |
| Bench | field | Tiles | 10 | public readonly string[] Tiles = new string[TileCount] |
| Bench | property | Count | 11 | public int Count |
| Bench | method | Clear | 12 | public void Clear() |
| ReactionEvent | field | Hub | 23 | public int Hub |
| ReactionEvent | field | Tiles | 24 | public int[] Tiles |
| ReactionEvent | field | Items | 25 | public string[] Items |
| ReactionEvent | field | Result | 26 | public string Result |
| ReactionEvent | field | Recipe | 27 | public RecipeData Recipe |
| ReactionEvent | field | Discovery | 28 | public bool Discovery |
| ReactionEvent | field | FirstThisRun | 29 | public bool FirstThisRun |
| ReactionEvent | field | Sputter | 30 | public bool Sputter |
| ReactionEvent | field | Chain | 31 | public int Chain |
| ReactionEvent | field | Potency | 32 | public long Potency |
| ReactionEvent | field | Hint | 33 | public HintData Hint |
| ResolveResult | field | Events | 38 | public List<ReactionEvent> Events = new List<ReactionEvent>() |
| ResolveResult | field | Final | 39 | public string[] Final |
| ResolveResult | field | Made | 40 | public bool[] Made |
| IgniteResolver | field | MaxReactionPotency | 46 | public const long MaxReactionPotency = 1_000_000_000_000_000L |
| IgniteResolver | method | Pairs | 49 | public static List<(int a, int b)> Pairs(Bench bench, bool diagonals) |
| IgniteResolver | method | Pairs | 51 | public static List<(int a, int b)> Pairs(Bench bench, BenchRules rules) |
| IgniteResolver | method | HasAnyPair | 64 | public static bool HasAnyPair(Bench bench, bool diagonals) |
| IgniteResolver | method | HasAnyPair | 65 | public static bool HasAnyPair(Bench bench, BenchRules rules) |
| IgniteResolver | method | Has | 67 | public static bool Has(IReadOnlyList<CatalystData> catalysts, string effect) |
| IgniteResolver | method | Resolve | 74 | public static ResolveResult Resolve(Bench bench, ContentDb db, Journal journal, ISet<string> firedThisRun, IReadOnlyList<CatalystData> catalysts, ScoreContext context = null) |
| IgniteResolver | method | Score | 119 | public static long Score(ContentDb db, RecipeData recipe, int[] tiles, bool firstThisRun, bool discovery, int chain, int emptyTiles, IReadOnlyList<CatalystData> catalysts) |
| IgniteResolver | method | Score | 123 | public static long Score(ContentDb db, RecipeData recipe, int[] tiles, bool firstThisRun, bool discovery, int chain, IReadOnlyList<CatalystData> catalysts, ScoreContext ctx) |
| IgniteResolver | method | Saturate | 166 | public static long Saturate(double p, long bonus) |
| Journal | property | KnownPairs | 13 | public IReadOnlyCollection<string> KnownPairs |
| Journal | property | Hints | 14 | public IReadOnlyList<HintData> Hints |
| Journal | method | IsKnown | 16 | public bool IsKnown(string a, string b) |
| Journal | method | Learn | 17 | public bool Learn(string a, string b) |
| Journal | method | IsKnown | 19 | public bool IsKnown(IEnumerable<string> items) |
| Journal | method | Learn | 20 | public bool Learn(IEnumerable<string> items) |
| Journal | method | IsComplete | 23 | public bool IsComplete(string material, ContentDb db) |
| Journal | method | OpenHints | 27 | public IEnumerable<HintData> OpenHints(string material, ContentDb db) |
| Journal | method | HasHint | 30 | public bool HasHint(string material, Kind partnerKind) |
| Journal | method | AddHint | 33 | public bool AddHint(string material, Kind partnerKind) |
| Journal | method | AddHeatHint | 41 | public bool AddHeatHint(string material, int heat) |
| Journal | method | ToData | 48 | public JournalData ToData() |
| Journal | method | FromData | 51 | public static Journal FromData(JournalData d) |
| JournalPage | field | Rarity | 11 | public string Rarity |
| JournalPage | field | TitleKey | 13 | public string TitleKey |
| JournalPage | field | Part | 15 | public int Part |
| JournalPage | field | Cells | 17 | public string[] Cells |
| JournalPage | field | StarterCount | 19 | public int StarterCount |
| JournalPage | property | StarterKey | 21 | public string StarterKey |
| JournalPages | field | PerPage | 31 | public const int PerPage = 60 |
| JournalPages | field | StarterKey | 32 | public const string StarterKey = |
| JournalPages | method | TitleKeyOf | 34 | public static string TitleKeyOf(string rarity) |
| JournalPages | property | Pages | 36 | public IReadOnlyList<JournalPage> Pages |
| JournalPages | method | Build | 47 | public static JournalPages Build(ContentDb db, int perPage = PerPage) |
| JournalPages | method | SeedIds | 68 | public static string[] SeedIds(ContentDb db) |
| JournalPages | method | RecipeTotal | 72 | public static int RecipeTotal(ContentDb db) |
| JournalPages | method | RecipesFound | 75 | public static int RecipesFound(ContentDb db, Journal journal) |
| JournalPages | method | MakesSeed | 78 | public static bool MakesSeed(ContentDb db, RecipeData r) |
| JournalPages | method | PageOf | 81 | public int PageOf(string materialId) |
| JournalPages | method | IndexInPage | 83 | public int IndexInPage(string materialId) |
| JournalPages | property | Count | 85 | public int Count |
| Lang | field | Name | 22 | public readonly string Language, Name |
| Lang | field | Fallback | 23 | public readonly Lang Fallback |
| Lang | ctor | Lang | 27 | public Lang(LangFile file, Lang fallback = null) |
| Lang | method | FromJson | 40 | public static Lang FromJson(string json, Lang fallback = null) |
| Lang | property | Keys | 42 | public IEnumerable<string> Keys |
| Lang | property | Count | 43 | public int Count |
| Lang | method | Has | 46 | public bool Has(string key) |
| Lang | method | Template | 49 | public string Template(string key) |
| Lang | method | Get | 57 | public string Get(string key, params (string name, object value)[] args) |
| Lang | method | Content | 60 | public string Content(string key, string english, params (string name, object value)[] args) |
| Lang | method | Plural | 64 | public string Plural(string key, long n, params (string name, object value)[] args) |
| Lang | method | Fill | 79 | public static string Fill(string template, params (string name, object value)[] args) |
| Lang | method | Placeholders | 116 | public static List<string> Placeholders(string template) |
| Lang | method | Missing | 133 | public List<string> Missing(IEnumerable<string> englishKeys) |
| Lang | method | Stale | 146 | public List<string> Stale(IDictionary<string, string> english) |
| Lang | method | SourceOf | 155 | public string SourceOf(string key) |
| Lang | method | ContentEnglish | 163 | public static Dictionary<string, string> ContentEnglish(ContentData d) |
| Lang | method | EventKey | 185 | public static string EventKey(string id, string field) |
| Lang | method | OptionKey | 186 | public static string OptionKey(string id, int option) |
| Lang | method | OutcomeKey | 187 | public static string OutcomeKey(string id, int option, int outcome) |
| Lang | method | DepthKey | 188 | public static string DepthKey(int depth) |
| Lang | method | Parse | 193 | public static LangFile Parse(string json) |
| Json | ctor | Json | 215 | public Json(string text) |
| Json | method | Value | 217 | public object Value() |
| LinkPair | field | a | 9 | public int a |
| LinkPair | field | b | 10 | public int b |
| LinkPair | ctor | LinkPair | 12 | public LinkPair(int a, int b) |
| LinkPair | method | Equals | 14 | public bool Equals(LinkPair other) |
| LinkPair | method | Equals | 16 | public override bool Equals(object obj) |
| LinkPair | method | GetHashCode | 18 | public override int GetHashCode() |
| LinkPair | property | operator | 20 | public static bool operator ==(LinkPair left, LinkPair right) |
| LinkPair | property | public static bool operator ! | 21 | public static bool operator !=(LinkPair left, LinkPair right) |
| LinkPair | method | Deconstruct | 24 | public void Deconstruct(out int a, out int b) |
| GoalReward | field | Goal | 10 | public GoalData Goal |
| GoalReward | field | Item | 11 | public string Item |
| Profile | field | ComboLargest | 20 | public int RunsStarted, RunsWon, WonNoRedraw, DepthReached, Ignites, ChainLongest, ComboLargest |
| Profile | field | BestIgnite | 21 | public long BestIgnite |
| Profile | field | RewardSeed | 24 | public int RewardSeed |
| Profile | field | LastLore | 26 | public string LastLore |
| Profile | ctor | Profile | 32 | public Profile(int rewardSeed = 1) |
| Profile | property | Completed | 34 | public IReadOnlyCollection<string> Completed |
| Profile | property | UnlockedStarters | 35 | public IReadOnlyCollection<string> UnlockedStarters |
| Profile | property | UnlockedCatalysts | 36 | public IReadOnlyCollection<string> UnlockedCatalysts |
| Profile | property | Rewards | 37 | public IReadOnlyList<RewardLogData> Rewards |
| Profile | property | Planted | 39 | public IReadOnlyList<string> Planted |
| Profile | property | PlantedAny | 41 | public bool PlantedAny |
| Profile | method | IsComplete | 42 | public bool IsComplete(string goalId) |
| Profile | property | Level | 44 | public int Level |
| Profile | method | HasUnlocked | 45 | public bool HasUnlocked(string id) |
| Profile | method | RewardOf | 47 | public string RewardOf(string goalId) |
| Profile | method | RunStarted | 51 | public void RunStarted() |
| Profile | method | EventShown | 54 | public void EventShown(EventData e) |
| Profile | method | DepthBegan | 56 | public void DepthBegan(int depth) |
| Profile | method | IgniteResolved | 58 | public void IgniteResolved(IgniteOutcome outcome) |
| Profile | method | RunEnded | 71 | public void RunEnded(RunState run) |
| Profile | method | Stat | 82 | public long Stat(string id, ContentDb db, Journal journal) |
| Profile | method | Progress | 101 | public long Progress(GoalData goal, ContentDb db, Journal journal) |
| Profile | method | Evaluate | 108 | public List<GoalReward> Evaluate(ContentDb db, Journal journal) |
| Profile | method | ToData | 130 | public ProfileData ToData() |
| Profile | method | FromData | 139 | public static Profile FromData(ProfileData d, ContentDb db = null, int freshSeed = 1) |
| Unlocks | method | IsOpen | 169 | public bool IsOpen(string id) |
| Unlocks | property | Count | 170 | public int Count |
| Unlocks | property | Ids | 172 | public IEnumerable<string> Ids |
| Unlocks | method | Of | 175 | public static Unlocks Of(IEnumerable<string> ids) |
| Unlocks | method | Fresh | 183 | public static Unlocks Fresh(ContentDb db) |
| Unlocks | method | All | 191 | public static Unlocks All(ContentDb db) |
| Unlocks | method | For | 200 | public static Unlocks For(ContentDb db, Profile profile) |
| Unlocks | method | Half | 210 | public static Unlocks Half(ContentDb db, int seed) |
| RunOptions | field | Unlocks | 228 | public Unlocks Unlocks |
| RunOptions | field | Events | 229 | public bool Aspects, Events |
| RunOptions | field | ForceEvent | 231 | public string ForceEvent |
| RunOptions | field | ForceEventAt | 233 | public int ForceEventAt |
| RunOptions | field | QuietBefore | 235 | public int QuietBefore |
| RunOptions | field | FirstOffer | 237 | public string[] FirstOffer |
| RunOptions | field | LastLore | 239 | public string LastLore |
| RunOptions | field | PouchMode | 241 | public int PouchMode = 2 |
| RunOptions | field | Legacy | 242 | public static readonly RunOptions Legacy = new RunOptions() |
| RunOptions | method | Full | 243 | public static RunOptions Full(Unlocks unlocks) |
| RunInvariants | field | MaxShutTiles | 13 | public const int MaxShutTiles = 3 |
| RunInvariants | method | Check | 16 | public static string Check(RunState run, ContentDb db) |
| RunInvariants | method | CheckTargets | 45 | public static string CheckTargets(ContentDb db) |
| RunInvariants | method | CheckIgnite | 57 | public static string CheckIgnite(IgniteOutcome o, int placed) |
| RunAction | field | kind | 15 | public RunActionKind kind |
| RunAction | field | b | 16 | public int a, b |
| RunAction | field | id | 17 | public string id |
| RunAction | field | drop | 18 | public string drop |
| RunSaveData | field | version | 28 | public int version = RunSave.Version |
| RunSaveData | field | seed | 29 | public int seed |
| RunSaveData | field | events | 30 | public bool aspects, events |
| RunSaveData | field | pouchMode | 31 | public int quietBefore, pouchMode |
| RunSaveData | field | lastLore | 32 | public string lastLore |
| RunSaveData | field | firstOffer | 33 | public string[] firstOffer = new string[0] |
| RunSaveData | field | unlocks | 34 | public string[] unlocks = new string[0] |
| RunSaveData | field | journal | 35 | public JournalData journal |
| RunSaveData | field | actions | 36 | public RunAction[] actions = new RunAction[0] |
| RunSave | field | Version | 46 | public const int Version = 2 |
| RunSave | method | Capture | 48 | public static RunSaveData Capture(RunState run) |
| RunSave | method | Restore | 64 | public static RunState Restore(ContentDb db, RunSaveData save, Journal live, out string why) |
| RunActionKind | value | Place | 8 | Place |
| RunActionKind | value | Unplace | 8 | Unplace |
| RunActionKind | value | Redraw | 8 | Redraw |
| RunActionKind | value | Deal | 8 | Deal |
| RunActionKind | value | Ignite | 8 | Ignite |
| RunActionKind | value | ChooseCatalyst | 8 | ChooseCatalyst |
| RunActionKind | value | ChooseAspect | 8 | ChooseAspect |
| RunActionKind | value | ChooseEvent | 8 | ChooseEvent |
| RunActionKind | value | Cheat | 8 | Cheat |
| AspectInstance | field | Data | 10 | public AspectData Data |
| AspectInstance | field | Tiles | 11 | public int[] Tiles = new int[0] |
| AspectInstance | field | Kind | 12 | public string Kind |
| AspectInstance | field | LastDepth | 14 | public int LastDepth |
| EventResult | field | Text | 20 | public string Text |
| EventResult | field | Notes | 21 | public readonly List<EventNote> Notes = new List<EventNote>() |
| EventNote | field | key | 28 | public string key |
| EventNote | field | n | 29 | public int n |
| EventNote | field | kind | 30 | public string item, other, kind |
| EventNote | field | plural | 31 | public bool plural |
| RunState | property | LastLore | 50 | public string LastLore |
| RunState | property | Aspects | 52 | public IReadOnlyList<AspectInstance> Aspects |
| RunState | method | AspectDepthsLeft | 54 | public int AspectDepthsLeft(AspectInstance a) |
| RunState | property | AspectOffer | 55 | public IReadOnlyList<AspectInstance> AspectOffer |
| RunState | property | CurrentEvent | 56 | public EventData CurrentEvent |
| RunState | property | EventOptions | 58 | public IReadOnlyList<EventOption> EventOptions |
| RunState | property | Rules | 59 | public BenchRules Rules |
| RunState | property | RiShift | 61 | public int RiShift |
| RunState | property | TripleFirst | 62 | public bool TripleFirst |
| RunState | property | HandDelta | 64 | public int HandDelta |
| RunState | method | ChooseAspect | 160 | public void ChooseAspect(string id) |
| RunState | method | ChooseEventOption | 255 | public EventResult ChooseEventOption(int index) |
| RunState | property | DepthBlocked | 466 | public IReadOnlyList<int> DepthBlocked |
| RunState | property | DepthHeated | 467 | public IEnumerable<int> DepthHeated |
| RunState | property | Db | 27 | public ContentDb Db |
| RunState | ctor | RunState | 41 | public RunState(ContentDb db, Journal journal, int seed, int startDepth = 1, RunOptions options = null) |
| RunState | property | Seed | 61 | public int Seed |
| RunState | property | StartJournal | 63 | public JournalData StartJournal |
| RunState | property | Log | 65 | public IReadOnlyList<RunAction> Log |
| RunState | property | OpenIds | 67 | public IEnumerable<string> OpenIds |
| RunState | method | UseJournal | 70 | public void UseJournal(Journal live) |
| RunState | property | Depth | 74 | public int Depth |
| RunState | property | Potency | 75 | public long Potency |
| RunState | property | Target | 76 | public long Target |
| RunState | property | TrialsLeft | 77 | public int TrialsLeft |
| RunState | property | RedrawsLeft | 78 | public int RedrawsLeft |
| RunState | property | DiscoveriesThisRun | 79 | public int DiscoveriesThisRun |
| RunState | property | Phase | 80 | public RunPhase Phase |
| RunState | property | MadeSeed | 82 | public string MadeSeed |
| RunState | property | Bench | 83 | public Bench Bench |
| RunState | property | Hand | 84 | public IReadOnlyList<string> Hand |
| RunState | property | Catalysts | 85 | public IReadOnlyList<CatalystData> Catalysts |
| RunState | property | CatalystOffer | 86 | public IReadOnlyList<CatalystData> CatalystOffer |
| RunState | method | CatalystDepthsLeft | 89 | public int CatalystDepthsLeft(CatalystData c) |
| RunState | property | CatalystSlotsFull | 91 | public bool CatalystSlotsFull |
| RunState | property | HandSize | 92 | public int HandSize |
| RunState | property | Diagonals | 93 | public bool Diagonals |
| RunState | property | CanIgnite | 94 | public bool CanIgnite |
| RunState | property | RedrawsUsed | 96 | public int RedrawsUsed |
| RunState | property | Options | 97 | public RunOptions Options |
| RunState | method | IsOpen | 98 | public bool IsOpen(string id) |
| RunState | method | Owned | 102 | public int Owned(string id) |
| RunState | method | HasFired | 108 | public bool HasFired(string a, string b) |
| RunState | method | HasFired | 109 | public bool HasFired(RecipeData recipe) |
| RunState | property | SatchelSize | 110 | public int SatchelSize |
| RunState | method | Cheat | 189 | public bool Cheat(DevCheat cheat) |
| RunState | field | DevCheatAmount | 202 | public const int DevCheatAmount = 3 |
| RunState | method | Place | 204 | public bool Place(int handIndex, int tile) |
| RunState | method | Unplace | 214 | public bool Unplace(int tile) |
| RunState | method | Redraw | 224 | public bool Redraw() |
| RunState | method | Deal | 241 | public bool Deal(IReadOnlyList<string> ids) |
| RunState | method | NewContext | 255 | public ScoreContext NewContext() |
| RunState | method | Preview | 261 | public List<ReactionEvent> Preview(string[] tiles) |
| RunState | method | Ignite | 269 | public IgniteOutcome Ignite() |
| RunState | method | ChooseCatalyst | 360 | public void ChooseCatalyst(string id, string drop = null) |
| IgniteOutcome | field | Events | 14 | public List<ReactionEvent> Events |
| IgniteOutcome | field | Gained | 15 | public long Gained |
| IgniteOutcome | field | Dropped | 16 | public List<string> Dropped = new List<string>() |
| IgniteOutcome | field | Final | 17 | public string[] Final |
| IgniteOutcome | field | Made | 18 | public bool[] Made |
| IgniteOutcome | field | PhaseAfter | 19 | public RunPhase PhaseAfter |
| RunPhase | value | Playing | 7 | Playing |
| RunPhase | value | DepthCleared | 7 | DepthCleared |
| RunPhase | value | Lost | 7 | Lost |
| RunPhase | value | Won | 7 | Won |
| RunPhase | value | AspectOffer | 7 | AspectOffer |
| RunPhase | value | EventOffer | 7 | EventOffer |
| RunPhase | value | GiftOffer | 7 | GiftOffer |
| DevCheat | value | ClearDepth | 10 | ClearDepth |
| DevCheat | value | AddTrials | 10 | AddTrials |
| DevCheat | value | AddRedraws | 10 | AddRedraws |
| Rng | ctor | Rng | 10 | public Rng(int seed) |
| Rng | method | Next | 11 | public uint Next() |
| Rng | method | Range | 12 | public int Range(int n) |
| Rng | method | Shuffle | 13 | public void Shuffle<T>(IList<T> list) |
| Satchel | ctor | Satchel | 27 | public Satchel(IEnumerable<string> cards, int seed) |
| Satchel | property | Total | 34 | public int Total |
| Satchel | method | Draw | 36 | public List<string> Draw(int n) |
| Satchel | method | Lose | 53 | public void Lose(string id) |
| Satchel | method | Discard | 55 | public void Discard(IEnumerable<string> ids) |
| Satchel | method | Available | 61 | public int Available(string id) |
| Satchel | method | Take | 67 | public bool Take(string id) |
| ScoreParts | field | Total | 9 | public long Base, Total |
| ScoreParts | field | Step | 10 | public int Used, First, Step |
| ScoreParts | field | Bonus | 11 | public double Bonus |
| ScoreParts | method | Of | 14 | public static ScoreParts Of(ContentDb db, ReactionEvent e) |
| ScreenFlow | property | State | 14 | public FlowState State |
| ScreenFlow | property | JournalFrom | 17 | public FlowState JournalFrom |
| ScreenFlow | property | InCutscene | 20 | public bool InCutscene |
| ScreenFlow | property | Sandbox | 23 | public bool Sandbox |
| ScreenFlow | field | Changed | 26 | public event Action<FlowState, FlowState> Changed |
| ScreenFlow | method | Enter | 29 | public void Enter(FlowState state) |
| ScreenFlow | method | OpenJournal | 38 | public bool OpenJournal(bool titleAsking) |
| ScreenFlow | method | CloseJournal | 50 | public bool CloseJournal() |
| ScreenFlow | method | OpenGoals | 58 | public bool OpenGoals(bool titleAsking) |
| ScreenFlow | method | CloseGoals | 70 | public bool CloseGoals() |
| ScreenFlow | method | StartIgnite | 78 | public bool StartIgnite(bool canIgnite) |
| ScreenFlow | method | CanPause | 86 | public bool CanPause(bool benchInput, bool runPlaying) |
| ScreenFlow | method | CanAbandon | 90 | public bool CanAbandon(bool runEnded) |
| ScreenFlow | property | CanResetProgress | 93 | public bool CanResetProgress |
| ScreenFlow | method | BeginSandbox | 96 | public void BeginSandbox() |
| ScreenFlow | method | EndSandbox | 99 | public void EndSandbox() |
| FlowState | value | Boot | 6 | Boot |
| FlowState | value | Title | 6 | Title |
| FlowState | value | Intro | 6 | Intro |
| FlowState | value | Bench | 6 | Bench |
| FlowState | value | Resolving | 6 | Resolving |
| FlowState | value | Journal | 6 | Journal |
| FlowState | value | Descent | 6 | Descent |
| FlowState | value | CatalystChoice | 6 | CatalystChoice |
| FlowState | value | Ending | 6 | Ending |
| FlowState | value | RunOver | 6 | RunOver |
| FlowState | value | AspectChoice | 6 | AspectChoice |
| FlowState | value | Event | 6 | Event |
| FlowState | value | Goals | 6 | Goals |
| SeedCode | field | Alphabet | 17 | public const string Alphabet = |
| SeedCode | method | Lockable | 21 | public static IReadOnlyList<string> Lockable(ContentDb db) |
| SeedCode | method | Length | 27 | public static int Length(ContentDb db) |
| SeedCode | method | Of | 32 | public static string Of(ContentDb db, RunState run) |
| SeedCode | method | Encode | 35 | public static string Encode(ContentDb db, int seed, Unlocks unlocks) |
| SeedCode | method | TryDecode | 54 | public static bool TryDecode(ContentDb db, string code, out int seed, out Unlocks unlocks) |
| SeedCode | method | FromUrl | 84 | public static string FromUrl(string url) |
| Settings | field | MaxVolume | 14 | public const int MaxVolume = 10 |
| Settings | field | version | 17 | public int version = 1 |
| Settings | field | music | 19 | public int music = 7 |
| Settings | field | sfx | 21 | public int sfx = 8 |
| Settings | field | haptics | 22 | public bool haptics = true |
| Settings | field | sway | 24 | public bool sway = true |
| Settings | field | effects | 26 | public bool effects = true |
| Settings | field | devMode | 28 | public bool devMode |
| Settings | field | language | 30 | public string language = |
| Settings | method | Clamp | 33 | public Settings Clamp() |
| Settings | method | ToJson | 42 | public string ToJson() |
| Settings | method | FromJson | 58 | public static Settings FromJson(string json) |
| Reader | ctor | Reader | 71 | public Reader(string text) |
| Reader | method | ReadObject | 76 | public bool ReadObject(Settings s) |
| TutorialLay | field | Id | 13 | public readonly string Id |
| TutorialLay | field | Tile | 14 | public readonly int Tile |
| TutorialLay | ctor | TutorialLay | 15 | public TutorialLay(string id, int tile) |
| TutorialTrial | field | Hand | 21 | public string[] Hand |
| TutorialTrial | field | Lay | 22 | public TutorialLay[] Lay |
| TutorialTrial | field | Makes | 23 | public string[] Makes |
| TutorialGate | method | ShouldRun | 30 | public static bool ShouldRun(bool tutorialDone) |
| TutorialGate | method | Plan | 33 | public static TutorialPlan Plan(bool tutorialDone, int journalEntries) |
| TutorialPlan | value | None | 4 | None |
| TutorialPlan | value | Run | 4 | Run |
| TutorialPlan | value | AskSkip | 4 | AskSkip |
| WeeklyRun | field | Epoch | 13 | public static readonly DateTime Epoch = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) |
| WeeklyRun | method | WeekOf | 16 | public static int WeekOf(DateTime utc) |
| WeeklyRun | method | SeedOf | 19 | public static int SeedOf(int week) |
| WeeklyRun | method | UnlocksOf | 29 | public static Unlocks UnlocksOf(ContentDb db) |
| WeeklyRun | method | CodeOf | 32 | public static string CodeOf(ContentDb db, int week) |
| WeeklyRun | method | ShouldAsk | 35 | public static bool ShouldAsk(int week, int lastAsked) |
| BenchView | field | JournalRequested | 19 | public event Action IgniteRequested, RedrawRequested, JournalRequested |
| BenchView | property | InputEnabled | 20 | public bool InputEnabled |
| BenchView | property | Hud | 21 | public HudView Hud |
| BenchView | property | TileCount | 23 | public int TileCount |
| BenchView | property | Timing | 49 | public struct Timing |
| BenchView | property | Pick | 53 | struct Pick |
| BenchView | method | Bind | 89 | public void Bind(ContentDb content, FxRefs fx) |
| BenchView | method | Bind | 103 | public void Bind(RunState state, Journal book) |
| BenchView | method | TileCentre | 111 | public Vector3 TileCentre(int i) |
| BenchView | method | RackSlot | 113 | public Vector3 RackSlot(int i) |
| BenchView | method | PreviewOnRack | 115 | public void PreviewOnRack(int i, string id) |
| BenchView | method | Tile | 120 | public TileView Tile(int i) |
| BenchView | method | Refresh | 123 | public void Refresh(bool deal = false) |
| BenchView | method | ClearLinks | 204 | public void ClearLinks() |
| BenchView | method | FloatText | 207 | public IEnumerator FloatText(string text, Vector3 from, Color color, float seconds, bool small = false) |
| BenchView | method | PlaceLine | 257 | public static string PlaceLine(int tile) |
| BenchView | method | UnplaceLine | 258 | public static string UnplaceLine(int tile) |
| BenchView | method | Tick | 291 | public void Tick(float deltaTime) |
| BenchView.Layout | field | joinLift | 33 | public Vector3 joinLift |
| BenchView.Layout | field | floatLiftTo | 35 | public Vector3 floatLiftFrom, floatLiftTo |
| BenchView.Layout | field | floatShadow | 37 | public Color floatShadow |
| BenchView.Layout | field | ghostLift | 39 | public float ghostLift |
| BenchView.Layout | field | cardTipLift | 41 | public Vector3 tileTipLift, cardTipLift |
| BenchView.Layout | field | handMaxPitch | 43 | public float handX, handW, cardY, handMaxPitch |
| BenchView.Layout | field | tileHitAbove | 45 | public float slotHit, tileHitHalfWidth, tileHitBelow, tileHitAbove |
| TipKey | field | kind | 78 | public TipKind kind |
| TipKey | method | Equals | 79 | public bool Equals(TipKey o) |
| From | value | None | 52 | None |
| From | value | Hand | 52 | Hand |
| From | value | Tile | 52 | Tile |
| TipKind | value | None | 75 | None |
| TipKind | value | Catalyst | 75 | Catalyst |
| TipKind | value | Aspect | 75 | Aspect |
| TipKind | value | Pause | 75 | Pause |
| TipKind | value | Redraw | 75 | Redraw |
| TipKind | value | Material | 75 | Material |
| TipKind | value | TileNote | 75 | TileNote |
| CardView | field | W | 9 | public const int W = 74, H = 70 |
| CardView | field | TextInset | 11 | public const float TextInset = 2 |
| CardView | field | handIndex | 12 | public int handIndex |
| CardView | field | id | 13 | public string id |
| CardView | field | home | 14 | public Vector3 home |
| CardView | field | Dimmed | 15 | public bool Lifted, Selected, Dimmed |
| CardView | method | Show | 44 | public void Show(MaterialData m, int order) |
| CardView | method | Fan | 67 | public void Fan(float visible, int front) |
| CardView | method | DealIn | 92 | public void DealIn(float wait) |
| CardView | method | Contains | 94 | public bool Contains(Vector2 world) |
| CardView | method | Tick | 103 | public void Tick(float deltaTime) |
| CardView.Layout | field | nameTwoLines | 27 | public float nameOneLine, nameTwoLines |
| CardView.Layout | field | pictureSlideMax | 29 | public float pictureSlideMax |
| CardView.Layout | field | dealDrop | 31 | public float dealDrop |
| CardView.Layout | field | bobSpeed | 33 | public float selectedLift, liftedLift, liftSpeed, bobAmp, bobSpeed |
| Dust | field | count | 11 | public int count = 46 |
| Dust | field | material | 13 | public Material material |
| Dust | field | sprite | 14 | public Sprite sprite |
| Dust | field | tint | 16 | public Color tint |
| Dust | field | alphaSwing | 17 | public float alphaBase, alphaSwing |
| HudView | field | PauseClicked | 10 | public event Action IgniteClicked, JournalClicked, RedrawClicked, PauseClicked |
| HudView | property | HoveredCatalyst | 12 | public int HoveredCatalyst |
| HudView | property | RedrawHovered | 13 | public bool RedrawHovered |
| HudView | property | PauseHovered | 15 | public bool PauseHovered |
| HudView | field | PauseOrder | 17 | public const int PauseOrder = 650 |
| HudView | property | HoveredAspect | 23 | public int HoveredAspect |
| HudView | field | MaxCatalysts | 25 | public const int MaxCatalysts = 6, MaxAspects = 3 |
| HudView | method | SetPauseShown | 99 | public void SetPauseShown(bool shown) |
| HudView | property | PauseShown | 105 | public bool PauseShown |
| HudView | property | PauseAnchor | 106 | public Vector3 PauseAnchor |
| HudView | property | RedrawRect | 109 | public Rect RedrawRect |
| HudView | property | PauseRect | 111 | public Rect PauseRect |
| HudView | property | PotencyPosition | 112 | public Vector3 PotencyPosition |
| HudView | method | CatalystAnchor | 114 | public Vector3 CatalystAnchor(int i) |
| HudView | method | AspectAnchor | 115 | public Vector3 AspectAnchor(int i) |
| HudView | property | RedrawAnchor | 117 | public Vector3 RedrawAnchor |
| HudView | method | CanRedraw | 119 | public static bool CanRedraw(RunState run) |
| HudView | method | Number | 120 | public static string Number(long n) |
| HudView | method | Bind | 125 | public void Bind() |
| HudView | method | Show | 167 | public void Show(RunState run, ContentDb db, Journal journal, bool inputEnabled, bool keepRedraw = false, int atDepth = 0) |
| HudView | method | SetPotency | 221 | public void SetPotency(long value, bool instant = false) |
| HudView | method | Note | 224 | public void Note(ReactionEvent e, ContentDb db) |
| HudView | method | Hint | 248 | public void Hint(HintData h, ContentDb db) |
| HudView | method | HintLine | 255 | public static string HintLine(HintData h, ContentDb db, bool withName = true) |
| HudView | method | Bump | 263 | public void Bump() |
| HudView | method | ClearNote | 265 | public void ClearNote() |
| HudView | method | Tick | 274 | public void Tick(float deltaTime) |
| HudView.Layout | field | rowVi | 32 | public int rowEn, rowVi |
| HudView.Layout | field | noteCharsVi | 34 | public int noteCharsEn, noteCharsVi |
| HudView.Layout | field | redrawRect | 36 | public Rect redrawRect |
| HudView.Layout | field | pauseRect | 38 | public Rect pauseRect |
| HudView.Layout | field | redrawLabelY | 40 | public float redrawLabelY |
| HudView.Layout | field | pressedDy | 42 | public float pressedDy |
| HudView.Layout | field | catalystSpread | 44 | public float catalystPitch, catalystSpread |
| HudView.Layout | field | catalystSideBySide | 45 | public int catalystSideBySide |
| HudView.Layout | field | iconSize | 46 | public Vector2 socketOrigin, socketSize, iconOffset, iconSize |
| HudView.Layout | field | potencyAnchor | 48 | public Vector2 aspectAnchor, potencyAnchor |
| HudView.Layout | field | aspectPitch | 49 | public float aspectPitch |
| HudView.Layout | field | noteTop | 51 | public float noteX, noteTopAspects, noteTop |
| HudView.Layout | field | potencyY | 53 | public float potencyX, potencyTightX, potencyY |
| HudView.Layout | field | barOrigin | 54 | public Vector2 barOrigin |
| HudView.Layout | field | barHeight | 55 | public float barWidth, barHeight |
| HudView.Layout | field | tightTo | 57 | public float tightFrom, tightGap, tightTo |
| HudView.Layout | field | pulseColor | 59 | public Color pulseColor |
| HudView.Layout | field | pulseAlpha | 60 | public Vector2 pulseAlpha |
| HudView.Layout | field | barTipScale | 62 | public Vector3 barTipScale |
| LinkView | field | color | 11 | public Color color |
| LinkView | field | speed | 12 | public float speed = 0.35f, arc = 7, alpha = 0.9f |
| LinkView | field | moteScale | 14 | public Vector2 moteScale |
| LinkView | field | lift | 15 | public float lift |
| LinkView | method | Set | 19 | public void Set(List<(Vector3 a, Vector3 b)> pairs) |
| TileView | field | index | 16 | public int index |
| TileView | method | Bind | 19 | public void Bind(FxRefs effects) |
| TileView | field | centre | 25 | public Vector3 centre |
| TileView | property | Material | 55 | public string Material |
| TileView | property | Hovered | 56 | public bool Hovered |
| TileView | property | Pinged | 58 | public bool Pinged |
| TileView | property | Shut | 60 | public bool Shut |
| TileView | property | Marked | 61 | public bool Marked |
| TileView | property | Icon | 62 | public SpriteRenderer Icon |
| TileView | property | FaceCentre | 65 | public Vector2 FaceCentre |
| TileView | property | FaceSize | 66 | public Vector2 FaceSize |
| TileView | method | Contains | 68 | public bool Contains(Vector2 world) |
| TileView | method | SetState | 72 | public void SetState(Color? marker, bool shut) |
| TileView | method | Show | 82 | public void Show(MaterialData m, bool pop) |
| TileView | method | Clear | 96 | public void Clear() |
| TileView | method | Flash | 104 | public void Flash(Color c) |
| TileView | method | Consume | 107 | public IEnumerator Consume() |
| TileView | method | Tick | 124 | public void Tick(float deltaTime) |
| TileView.Layout | field | shutLid | 36 | public Color shutLid |
| TileView.Layout | field | hoverFace | 38 | public Color hoverFace |
| TileView.Layout | field | consumeLift | 40 | public Vector3 consumeLift |
| TileView.Layout | field | iconLift | 41 | public float iconLift |
| TileView.Layout | field | popRise | 43 | public float popRise |
| TileView.Layout | field | consumeBurst | 45 | public BurstSpec consumeBurst |
| TileView.Layout | field | consumeTint | 46 | public float consumeTint |
| TileView.Layout | field | consumeGrow | 48 | public float consumeSeconds, consumeGrow |
| GameManager | field | library | 16 | public ArtLibrary library |
| GameManager | field | cutsceneRoom | 19 | public GameObject workshop, cutsceneRoom |
| GameManager | field | mainCamera | 20 | public Camera mainCamera |
| GameManager | field | depthStage | 22 | public DepthStage depthStage |
| GameManager | property | Db | 24 | public ContentDb Db |
| GameManager | property | Journal | 25 | public Journal Journal |
| GameManager | property | Profile | 28 | public Profile Profile |
| GameManager | property | Run | 29 | public RunState Run |
| GameManager | property | Bench | 32 | public BenchView Bench |
| GameManager | property | State | 34 | public FlowState State |
| GameManager | property | Flow | 36 | public ScreenFlow Flow |
| GameManager | property | Paused | 38 | public bool Paused |
| GameManager | property | SoundDepth | 40 | public int SoundDepth |
| GameManager | property | SoundInRun | 42 | public bool SoundInRun |
| GameManager | property | IntroScene | 44 | public int IntroScene |
| GameManager | property | WindowPicture | 46 | public int WindowPicture |
| GameManager | property | RunOver | 51 | public RunOverView RunOver |
| GameManager | field | Auto | 53 | public bool Auto |
| GameManager | field | AutoHook | 56 | public const string AutoHook = |
| GameManager | method | ToggleAuto | 59 | public void ToggleAuto() |
| GameManager | method | NextMood | 68 | public static int NextMood(int mood) |
| GameManager | method | MoodLine | 69 | public static string MoodLine(int mood) |
| GameManager | method | EffectsLine | 70 | public static string EffectsLine(bool on) |
| GameManager | property | JournalView | 150 | public JournalView JournalView |
| GameManager | method | OnAwake | 178 | protected override void OnAwake() |
| GameManager | method | RequestJournal | 273 | public void RequestJournal() |
| GameManager | method | OnDestroy | 275 | protected override void OnDestroy() |
| GameManager | method | Ignite | 606 | public void Ignite() |
| RunTiming | field | endingWait | 111 | public float descendWait, endingWait |
| RunTiming | field | lossWait | 113 | public float lossShake, lossShakeSeconds, lossWait |
| RunTiming | field | runFadeOut | 115 | public float titleFadeIn, titleFadeOut, runFadeIn, runFadeOut |
| RunTiming | field | autoPace | 117 | public float autoChoiceWait, autoPace |
| TitleChoice | value | Begin | 161 | Begin |
| TitleChoice | value | HowToPlay | 161 | HowToPlay |
| TitleChoice | value | Intro | 161 | Intro |
| TitleChoice | value | Continue | 161 | Continue |
| TitleChoice | value | Weekly | 161 | Weekly |
| TitleChoice | value | Checkpoint | 161 | Checkpoint |
| IgniteSequence | method | IsBig | 93 | public static bool IsBig(int size, int chain, int bigSize, int bigChain) |
| IgniteSequence | method | CrossedTarget | 96 | public static bool CrossedTarget(long before, long after, long target, bool finalDepth) |
| IgniteSequence | property | Hurry | 110 | public bool Hurry |
| IgniteSequence | method | Bind | 113 | public void Bind(BenchView bench, ReactionCutscene reaction, FxRefs fx, ScreenFlow flow) |
| IgniteSequence | method | Play | 122 | public IEnumerator Play(IgniteOutcome outcome, RunState run, ContentDb db, long potencyBefore, TutorialManager tutorial, bool auto) |
| IgniteSequence.Timing | field | paceDecay | 25 | public float paceHurry, paceFloor, paceDecay |
| IgniteSequence.Timing | field | endPace | 27 | public float endPaceHurry, endPace |
| IgniteSequence.Timing | field | discoverHurryStep | 29 | public float discoverHurryBase, discoverHurryStep |
| IgniteSequence.Timing | field | discoverHurryCap | 30 | public int discoverHurryCap |
| IgniteSequence.Timing | field | discoverBeat | 32 | public float discoverBeat |
| IgniteSequence.Timing | field | fizzleHintText | 34 | public float fizzleHintWait, fizzleWait, fizzleHintText |
| IgniteSequence.Timing | field | sputterText | 36 | public float sputterWait, sputterText |
| IgniteSequence.Timing | field | reactFlash | 38 | public float drawSeconds, drawWait, reactWait, pointsSeconds, reactShake, reactFlash |
| IgniteSequence.Timing | field | comboText | 40 | public float pointsText, pointsTextPace, comboText |
| IgniteSequence.Timing | field | discoverShake | 42 | public float discoverShake |
| IgniteSequence.Timing | field | rackStagger | 44 | public float rackPop, rackFly, rackHold, rackStagger |
| IgniteSequence.Timing | field | rackWaitNone | 46 | public float rackWaitKept, rackWaitNone |
| IgniteSequence.Timing | field | lostText | 48 | public float lostText |
| IgniteSequence.Timing | field | rackTrailChance | 50 | public float rackTrailChance |
| IgniteSequence.Timing | field | bigHold | 52 | public float bigHold |
| IgniteSequence.Look | field | rackLand | 59 | public BurstSpec fizzleBurst, sputterBurst, discoverBurst, reactBurst, pointsLand, rackLand |
| IgniteSequence.Look | field | sputterFlash | 61 | public Color fizzleFlash, sputterFlash |
| IgniteSequence.Look | field | pointsTrailTint | 63 | public Color drawTint, rackTrailTint, pointsTint, pointsTrailTint |
| IgniteSequence.Look | field | defaultGlow | 65 | public Color defaultGlow |
| IgniteSequence.Look | field | lostText | 67 | public Color pointsText, comboText, chainText, hintText, spoiledText, lostText |
| IgniteSequence.Look | field | rackUp | 69 | public Vector3 hubLift, hintTextLift, spoilTileLift, spoilTextLift, drawLift, pointsTextLift, comboTextLift, rackLift, rackUp |
| IgniteSequence.Look | field | lostAt | 71 | public Vector2 lostAt |
| IgniteSequence.Look | field | burstPerExtra | 73 | public int burstPerChain, burstChainCap, burstPerExtra |
| IgniteSequence.Look | field | speedPerChain | 74 | public float speedPerChain |
| IgniteSequence.Look | field | discoverShake | 76 | public float shakeBase, shakePerChain, shakePerExtra, shakeMax, discoverShake |
| IgniteSequence.Look | field | flashSize | 78 | public int flashChain, flashSize |
| IgniteSequence.Look | field | flashMax | 79 | public float flashPerStep, flashMax |
| IgniteSequence.Look | field | rackLife | 81 | public float drawJitter, drawLife, pointsJitter, pointsJitter2, pointsLife, pointsLife2, pointsHump, rackJitter, rackLife |
| IgniteSequence.Look | field | rackTrailOrder | 82 | public int drawOrder, pointsOrder, pointsOrder2, rackTrailOrder |
| IgniteSequence.Look | field | arcHeight | 84 | public float haloSize, haloAlpha, popScale, arcHeight |
| IgniteSequence.Look | field | iconOrder | 85 | public int haloOrder, iconOrder |
| IgniteSequence.Look | field | targetBurst | 87 | public BurstSpec bigBurst, targetBurst |
| IgniteSequence.Look | field | bigChain | 88 | public int bigSize, bigChain |
| IgniteSequence.Look | field | targetFlash | 89 | public float targetFlash |
| Save | field | Key | 10 | public const string Key = "athanor.journal.v1", IntroKey = "athanor.intro.v1", ProfileKey = "athanor.profile.v1", TutorialKey = "athanor.tutorial.v1", SettingsKey = "athanor.settings.v1", RunKey = "at |
| Save | method | LoadJournal | 15 | public static Journal LoadJournal() |
| Save | method | StoreJournal | 25 | public static void StoreJournal(Journal journal) |
| Save | method | LoadProfile | 35 | public static Profile LoadProfile(ContentDb db) |
| Save | method | StoreProfile | 46 | public static void StoreProfile(Profile profile) |
| Save | method | ResetProfile | 53 | public static void ResetProfile() |
| Save | method | LoadSettings | 61 | public static Settings LoadSettings() |
| Save | method | StoreSettings | 66 | public static void StoreSettings(Settings settings) |
| Save | property | HasRun | 79 | public static bool HasRun |
| Save | method | LoadRun | 82 | public static RunSaveData LoadRun() |
| Save | method | StoreRun | 91 | public static void StoreRun(RunSaveData run) |
| Save | method | ClearRun | 98 | public static void ClearRun() |
| Save | method | LoadCheckpoint | 105 | public static CheckpointData LoadCheckpoint() |
| Save | method | StoreCheckpoint | 113 | public static void StoreCheckpoint(CheckpointData checkpoint) |
| Save | method | ClearCheckpoint | 119 | public static void ClearCheckpoint() |
| Save | property | WeekAsked | 126 | public static int WeekAsked |
| Save | property | IntroSeen | 132 | public static bool IntroSeen |
| Save | method | SetIntroSeen | 133 | public static void SetIntroSeen(bool v) |
| Save | property | TutorialDone | 136 | public static bool TutorialDone |
| Save | method | SetTutorialDone | 137 | public static void SetTutorialDone(bool v) |
| Cutscene | property | Skipped | 9 | protected bool Skipped |
| Cutscene | property | Playing | 10 | protected bool Playing |
| Cutscene | method | Play | 12 | public abstract IEnumerator Play() |
| Cutscene | method | RequestSkip | 14 | public void RequestSkip() |
| Cutscene | method | Begin | 17 | protected void Begin() |
| Cutscene | method | ClearSkip | 18 | protected void ClearSkip() |
| Cutscene | method | End | 19 | protected void End() |
| Cutscene | method | OnEnable | 21 | protected virtual void OnEnable() |
| Cutscene | method | OnDisable | 22 | protected virtual void OnDisable() |
| DepthLook | field | Authored | 12 | public const int Authored = 5 |
| DepthLook | method | IntroKey | 15 | public static string IntroKey(int depth) |
| DepthLook | method | View | 18 | public static int View(int depth) |
| DepthLook | method | WindowView | 25 | public static int WindowView(int runSeed, int depth) |
| DepthLook | method | ShowsRunIntro | 39 | public static bool ShowsRunIntro(int depth, bool tutorial, bool sandbox) |
| DepthLook | method | ThemedWindow | 42 | public static bool ThemedWindow(bool inRun, bool tutorial, bool sandbox) |
| DepthLook | method | WindowSprite | 45 | public static string WindowSprite(int depth) |
| DescentTimeline | field | NightFraction | 13 | public const float NightFraction = 0.5f |
| DescentTimeline | field | LeaveStart | 16 | public readonly float LeaveStart |
| DescentTimeline | field | NightAt | 18 | public readonly float NightAt |
| DescentTimeline | field | PictureAt | 20 | public readonly float PictureAt |
| DescentTimeline | field | ArriveStart | 22 | public readonly float ArriveStart |
| DescentTimeline | field | Total | 24 | public readonly float Total |
| DescentTimeline | ctor | DescentTimeline | 26 | public DescentTimeline(SimpleCutscene.DescentBanner banner, SimpleCutscene.DescentLeave leave, SimpleCutscene.DescentName name, SimpleCutscene.DescentArrive arrive, bool hasIntro) |
| IntroPanels | property | All | 16 | public static readonly Panel[] All = |
| Panel | field | Frame | 11 | public readonly string Frame |
| Panel | field | Keys | 12 | public readonly string[] Keys |
| Panel | ctor | Panel | 13 | public Panel(string frame, params string[] keys) |
| IntroTimeline | field | PanelStart | 35 | public readonly float[] PanelStart |
| IntroTimeline | field | PromptAt | 37 | public readonly float PromptAt |
| IntroTimeline | field | Total | 39 | public readonly float Total |
| IntroTimeline | ctor | IntroTimeline | 41 | public IntroTimeline(SimpleCutscene.IntroPage page, float typeRate, Func<string, int> letters) |
| ReactionCutscene | property | Opening | 25 | public struct Opening |
| ReactionCutscene | property | Gathering | 29 | public struct Gathering |
| ReactionCutscene | property | Bursting | 33 | public struct Bursting |
| ReactionCutscene | property | Revealing | 37 | public struct Revealing |
| ReactionCutscene | property | Tallying | 41 | public struct Tallying |
| ReactionCutscene | property | Closing | 45 | public struct Closing |
| ReactionCutscene | method | Bind | 139 | public void Bind(GameObject[] others, FxRefs fx) |
| ReactionCutscene | method | Setup | 154 | public void Setup(ReactionEvent e, ContentDb content, float hurry = 1) |
| ReactionCutscene | method | Play | 180 | public override IEnumerator Play() |
| Brew | field | brewGain | 52 | public Color runeStart, brewStart, brewGain |
| Brew | field | runeLight | 54 | public float runeBright, runePulseBase, runePulseAmplitude, runePulseSpeed, runeLight |
| Brew | field | lightAfter | 56 | public float frameRate, brewBright, alphaBase, alphaAfter, alphaGather, glowBase, glowAfter, glowGain, lightGain, lightBase, lightAfter |
| Brew | field | matGlow | 58 | public float matLight, matGlow |
| Prize | field | pillarPulseSpeed | 66 | public float glowAlpha, lightStrength, pillarBright, pillarAlpha, pillarPulseBase, pillarPulseAmplitude, pillarPulseSpeed |
| Prize | field | bobAmplitude | 68 | public float bobSpeed, bobAmplitude |
| Prize | field | shortRay | 70 | public float raySpin, shortRay |
| Prize | field | rayColor | 71 | public Color rayColor |
| Prize | field | ringAlpha | 73 | public float ringSpeed, ringWidth, ringGrowW, ringHeight, ringGrowH, ringBright, ringAlpha |
| ReactionCutscene.Layout | field | rimY | 81 | public float rimY |
| ReactionCutscene.Layout | field | resultRise | 83 | public float resultLift, resultRise |
| ReactionCutscene.Layout | field | spiralDrop | 85 | public float spiralRadius, spiralPower, spiralMin, spiralSpin, spiralFlat, spiralY, spiralDrop |
| ReactionCutscene.Layout | field | wordSlide | 87 | public float bannerY, titleY, wordSlide |
| ReactionCutscene.Layout | field | plusShift | 89 | public float plusY, plusShift |
| Sparkle | field | trailTwinkle | 97 | public float trailJitter, trailSpeed, trailLife, trailBright, trailTwinkle |
| Sparkle | field | bright | 99 | public float rate, spread, speedX, speedYMin, speedYMax, life, gravity, bright |
| Sparkle | field | white | 100 | public Color white |
| SimpleCutscene | property | DescentLeave | 55 | public struct DescentLeave |
| SimpleCutscene | property | DescentName | 59 | public struct DescentName |
| SimpleCutscene | property | DescentArrive | 63 | public struct DescentArrive |
| SimpleCutscene | property | DepthLine | 67 | public struct DepthLine |
| SimpleCutscene | method | Bind | 136 | public void Bind(FxRefs effects) |
| SimpleCutscene | method | BindRig | 153 | public void BindRig(DepthRig depthRig) |
| SimpleCutscene | method | SetSlide | 162 | public void SetSlide(float pixels) |
| SimpleCutscene | method | RestoreFrame | 176 | public void RestoreFrame() |
| SimpleCutscene | method | HideTiles | 192 | public void HideTiles() |
| SimpleCutscene | method | Play | 211 | public override IEnumerator Play() |
| SimpleCutscene | property | IntroScene | 215 | public int IntroScene |
| SimpleCutscene | method | Close | 234 | public void Close() |
| SimpleCutscene | method | IntroBeats | 247 | public IntroTimeline IntroBeats() |
| SimpleCutscene | method | Intro | 254 | public IEnumerator Intro() |
| SimpleCutscene | method | Descent | 302 | public IEnumerator Descent(int depth, string depthName, Color colour, Action night, Action midway, Action arrive = null) |
| SimpleCutscene | method | Timeline | 366 | public DescentTimeline Timeline(bool hasIntro) |
| SimpleCutscene | method | DepthIntro | 372 | public IEnumerator DepthIntro(string key) |
| SimpleCutscene | method | Ending | 388 | public IEnumerator Ending(MaterialData ultimate) |
| SimpleCutscene | method | SeedLineKey | 416 | public static string SeedLineKey(string seedId) |
| SimpleCutscene | method | EndingLines | 422 | public static string[] EndingLines(string seedId) |
| IntroPage | field | fadeOut | 28 | public float fadeIn, lineFade, fadeOut |
| IntroPage | field | finalHold | 30 | public float hold, lastHold, finalHold |
| IntroPage | field | promptHold | 32 | public float promptHold |
| IntroPage | field | slide | 34 | public float slide |
| IntroPage | field | exitY | 36 | public float restY, fromY, exitY |
| IntroPage | field | backdrop | 38 | public Color backdrop |
| DescentBanner | field | shakeSeconds | 45 | public float flash, flashSeconds, shake, shakeSeconds |
| DescentBanner | field | hold | 47 | public float rise, fromY, toY, hold |
| DescentBanner | field | burst | 49 | public BurstSpec burst |
| DescentBanner | field | burstSquash | 50 | public float burstY, burstSquash |
| EndingBeat | field | promptHold | 73 | public float fadeOut, fadeIn, hold, flash, flashSeconds, promptHold |
| EndingBeat | field | burst | 75 | public BurstSpec burst |
| EndingBeat | field | bannerY | 76 | public float burstY, bannerY |
| SimpleCutscene.Look | field | lightIntensity | 84 | public float prizeY, bobSpeed, bobAmplitude, glowAlpha, lightIntensity |
| SimpleCutscene.Look | field | shortRay | 86 | public float rayStep, raySpin, shortRay |
| SimpleCutscene.Look | field | rayColor | 87 | public Color rayColor |
| SimpleCutscene.Look | field | runeGlow | 89 | public float runeBright, pulseBase, pulseAmplitude, pulseSpeed, runeGlow |
| SimpleCutscene.Look | field | ringAlpha | 91 | public float ringSpeed, ringWidth, ringGrowW, ringHeight, ringGrowH, ringAlpha |
| SimpleCutscene.Look | field | emberColor | 93 | public Color emberColor |
| SimpleCutscene.Look | field | moteBright | 94 | public float streakBright, streakAlpha, moteBright |
| LoopSpec | field | order | 101 | public int order |
| LoopSpec | field | sparkle | 102 | public float rate, life, x0, x1, y0, y1, vx0, vx1, vy0, vy1, gravity, sparkle |
| Loop | ctor | Loop | 515 | public Loop(Transform parent, string name, LoopSpec s) |
| Loop | method | Draw | 525 | public void Draw(float t, float strength, Color color) |
| WindowView | method | Bind | 69 | public void Bind() |
| WindowView | property | Soft | 78 | public bool Soft |
| WindowView | property | Picture | 91 | public int Picture |
| WindowView | method | Show | 94 | public void Show(int picture) |
| WindowView | method | ShowNight | 108 | public void ShowNight() |
| WindowView.Timing | field | dripFall | 21 | public float dustPeriod, dripPeriod, dripFall |
| WindowView.Timing | field | breathePeriod | 23 | public float breathePeriod |
| WindowView.Timing | field | flickerRate | 25 | public float flickerPeriod, flickerDip, flickerRate |
| WindowView.Timing | field | rootStep | 27 | public float rootStep |
| WindowView.Layout | field | dripX | 35 | public Vector2 moteX, moteY, dripX |
| WindowView.Layout | field | dripDrop | 36 | public float dripTop, dripDrop |
| WindowView.Layout | field | pointAt | 38 | public Vector2 glowAt, pointAt |
| WindowView.Look | field | point | 46 | public Color mote, glow, point |
| WindowView.Look | field | glowSwing | 47 | public float glowSwing |
| WindowView.Look | field | dipSwing | 49 | public float dipBase, dipSwing |
| WindowView.Look | field | rootBackground | 51 | public Color rootBackground |
| CameraSway | field | swayOn | 15 | public bool swayOn = true |
| CameraSway | field | amplitude | 17 | public float amplitude |
| CameraSway | field | timing | 26 | public SwayTiming timing |
| CameraSway | field | external | 30 | public Vector2 external |
| CameraSway | method | Shake | 35 | public void Shake(int size, float seconds) |
| CameraSway | method | ShakeOffset | 43 | public static Vector2Int ShakeOffset(float t, int size, float rateX, float rateY) |
| CameraSway | method | Pose | 47 | public void Pose(float t) |
| SwayTiming | field | periodY | 23 | public float periodX, periodY |
| SwayTiming | field | shakeRateY | 24 | public float shakeRateX, shakeRateY |
| DepthLayer | field | z | 13 | public float z |
| DepthLayer | field | rest | 15 | public Vector2 rest |
| DepthLayer | field | restScale | 17 | public Vector3 restScale = Vector3.one |
| DepthLayer | field | pointLight | 20 | public Light2D pointLight |
| DepthLayer | field | restOuter | 22 | public float restInner, restOuter |
| DepthLayer | method | Add | 25 | public static DepthLayer Add(GameObject go, float z) |
| DepthLayer | field | groupLights | 47 | public Light2D[] groupLights = new Light2D[0] |
| DepthLayer | field | groupInner | 48 | public float[] groupInner = new float[0], groupOuter = new float[0] |
| DepthLayer | method | AddGroup | 55 | public static DepthLayer AddGroup(GameObject go, float z) |
| DepthLayer | method | Apply | 67 | public void Apply(float d) |
| DepthMath | method | Scale | 13 | public static float Scale(float z, float d) |
| DepthMath | method | FovDegrees | 16 | public static float FovDegrees(float d, float halfHeight = Px.H / 2f) |
| DepthMath | method | Place | 19 | public static Vector3 Place(Vector2 rest, float z, float d) |
| DepthMath | method | Seen | 26 | public static Vector2 Seen(Vector3 world, float d) |
| DepthMath | method | Project | 34 | public static Vector2 Project(Vector3 world, Vector2 cam, Vector2 shift, float d) |
| DepthMath | method | DrawnFace | 44 | public static Vector2[] DrawnFace(Vector2 faceCentre, Vector2 faceSize, float artY, Vector2 cam, Vector2 shift, float inset, float d, TableShape table) |
| DepthMath | method | TableZ | 61 | public static float TableZ(float artY, float d, TableShape table) |
| DepthMath | method | Parallax | 71 | public static float Parallax(float z, float zAnchor, float d) |
| DepthMath | method | Sway | 75 | public static Vector2 Sway(float t, float amplitude, float periodX, float periodY) |
| DepthMath | method | AnchorShift | 86 | public static Vector2 AnchorShift(Vector2 cam, float zAnchor, float d) |
| DepthMath | method | Projection | 92 | public static Matrix4x4 Projection(float d, Vector2 shift, float near, float far) |
| DepthMath | method | ViewportRay | 104 | public static Ray ViewportRay(Vector2 viewport, Vector2 cam, Vector2 shift, float d) |
| DepthMath | method | HitTable | 114 | public static bool HitTable(Ray ray, out Vector2 flat, float d, TableShape table) |
| TableShape | field | rows | 135 | public readonly float front, back, topY, rows |
| TableShape | ctor | TableShape | 137 | public TableShape(float front, float back, float topY, float rows) |
| DepthMood | field | presets | 36 | public Preset[] presets |
| DepthMood | field | depth | 38 | public int depth |
| DepthMood | field | moon | 39 | public Light2D ambient, moon |
| DepthMood | field | volume | 40 | public Volume volume |
| DepthMood | field | frontFog | 41 | public SpriteRenderer backFog, frontFog |
| DepthMood | field | effects | 43 | public DepthSwitch effects |
| DepthMood | field | windowSwap | 44 | public int windowSwap |
| DepthMood | field | windowNight | 46 | public Sprite windowNight |
| DepthMood | field | window | 48 | public WindowView window |
| DepthMood | field | windowSharp | 49 | public Sprite[] windowSharp = new Sprite[0], windowSoft = new Sprite[0] |
| DepthMood | method | Set | 52 | public void Set(int d) |
| DepthMood | method | Set | 55 | public void Set(int d, bool themedWindow) |
| Preset | field | label | 20 | public string label |
| Preset | field | ambient | 21 | public Color ambient |
| Preset | field | moon | 22 | public float moon |
| Preset | field | accent | 23 | public Color accent |
| Preset | field | bloomIntensity | 25 | public float bloomThreshold, bloomIntensity |
| Preset | field | vignette | 27 | public float vignette |
| Preset | field | fogMix | 29 | public float backFog, frontFog, fogMix |
| Preset | property | FogTint | 32 | public Color FogTint |
| DepthRig | field | UiLayer | 15 | public const int UiLayer = 5 |
| DepthRig | field | WorldLayer | 19 | public const int WorldLayer = 6 |
| DepthRig | field | distance | 23 | public float distance |
| DepthRig | field | worldCamera | 27 | public Camera worldCamera |
| DepthRig | field | uiCamera | 29 | public Camera uiCamera |
| DepthRig | field | worldDisplay | 31 | public MeshRenderer worldDisplay |
| DepthRig | field | autoScale | 33 | public bool autoScale = true |
| DepthRig | field | far | 35 | public float near, far |
| DepthRig | field | table | 37 | public DepthTable table |
| DepthRig | field | anchorY | 39 | public float anchorY |
| DepthRig | property | Flat | 49 | public bool Flat |
| DepthRig | method | ScreenScale | 63 | public static int ScreenScale() |
| DepthRig | property | WorldTexture | 66 | public RenderTexture WorldTexture |
| DepthRig | property | RestPosition | 69 | public Vector3 RestPosition |
| DepthRig | property | CamOffset | 72 | public Vector2 CamOffset |
| DepthRig | property | ImageShift | 74 | public Vector2 ImageShift |
| DepthRig | property | AnchorZ | 76 | public float AnchorZ |
| DepthRig | method | SetView | 82 | public void SetView(Vector2 cam, Vector2 shake) |
| DepthRig | method | ViewportOf | 90 | public static Vector2 ViewportOf(Vector2 ui) |
| DepthRig | method | WorldRay | 97 | public Ray WorldRay(Vector2 ui) |
| DepthRig | method | BenchPoint | 100 | public bool BenchPoint(Vector2 ui, out Vector2 flat) |
| DepthRig | method | Apply | 131 | public void Apply() |
| DepthStage | field | rig | 12 | public DepthRig rig |
| DepthStage | field | sway | 13 | public CameraSway sway |
| DepthStage | field | mood | 14 | public DepthMood mood |
| DepthStage | field | effects | 15 | public DepthSwitch effects |
| DepthStage | field | window | 16 | public WindowView window |
| DepthStage | method | PlaceTiles | 19 | public void PlaceTiles(BenchView bench, int count) |
| DepthStage | method | SetFlat | 31 | public void SetFlat(bool flat) |
| DepthStage | method | ShowMood | 34 | public void ShowMood(int depth, bool themedWindow) |
| DepthStage | method | Look | 40 | public DepthMood.Preset Look(int depth) |
| DepthStage | property | SwayOn | 43 | public bool SwayOn |
| DepthSwitch | field | effectsOn | 30 | public bool effectsOn = true |
| DepthSwitch | field | sprites | 31 | public SpriteSwap[] sprites = new SpriteSwap[0] |
| DepthSwitch | field | flames | 32 | public FlameSwap[] flames = new FlameSwap[0] |
| DepthSwitch | field | window | 34 | public WindowView window |
| DepthSwitch | field | effectObjects | 36 | public GameObject[] effectObjects = new GameObject[0] |
| DepthSwitch | field | effectBehaviours | 38 | public Behaviour[] effectBehaviours = new Behaviour[0] |
| DepthSwitch | method | Set | 41 | public void Set(bool on) |
| SpriteSwap | field | target | 17 | public SpriteRenderer target |
| SpriteSwap | field | soft | 18 | public Sprite sharp, soft |
| FlameSwap | field | flame | 25 | public Flame flame |
| FlameSwap | field | soft | 26 | public Sprite[] sharp, soft |
| DepthTable | field | sprite | 18 | public Sprite sprite |
| DepthTable | field | artY | 20 | public float artX, artY |
| DepthTable | field | distance | 22 | public float distance |
| DepthTable | field | back | 24 | public float front, back |
| DepthTable | field | rows | 26 | public float topY, rows |
| DepthTable | method | RowZ | 40 | public float RowZ(float y) |
| DepthTable | property | Shape | 43 | public TableShape Shape |
| DepthTable | method | Point | 46 | public Vector3 Point(float x, float y) |
| DepthTable | method | Rebuild | 49 | public void Rebuild(float d) |
| DepthTiltShiftFeature | method | AddRenderPasses | 12 | public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) |
| FogSheet | field | speed | 15 | public float speed |
| FogSheet | field | width | 17 | public int width |
| FogSheet | method | Offset | 27 | public static int Offset(float t, float speed, int width) |
| FogSheet | method | Set | 30 | public void Set(float t) |
| FogSheet | method | Tick | 47 | public void Tick(float time) |
| TiltShift | field | material | 18 | public Material material |
| TiltShift | field | bandBottom | 20 | public float bandTop, bandBottom |
| TiltShift | field | feather | 22 | public float feather |
| TiltShift | field | maxSigma | 24 | public float maxSigma |
| TiltShift | method | ResetStatics | 28 | public static void ResetStatics() |
| TiltShift | method | IsOn | 31 | public static bool IsOn(Camera camera) |
| TiltShift | method | Sigma | 34 | public static float Sigma(float artY, float top, float bottom, float feather, float maxSigma) |
| TiltShift | method | Push | 46 | public void Push() |
| BurstSpec | field | count | 10 | public int count |
| BurstSpec | field | color | 11 | public Color color |
| BurstSpec | field | life | 12 | public float speed, life |
| BurstSpec | field | order | 13 | public int order |
| BurstSpec | field | gravity | 14 | public float gravity |
| BurstSpec | ctor | BurstSpec | 16 | public BurstSpec(int count, Color color, float speed, float life, int order, float gravity = 0) |
| BurstSpec | method | Play | 22 | public void Play(Sparks sparks, Vector2 pos) |
| Flame | field | frames | 9 | public Sprite[] frames |
| Flame | field | halo | 10 | public SpriteRenderer body, halo |
| Flame | field | glowLight | 11 | public Light2D glowLight |
| Flame | field | lightIntensity | 12 | public float lightIntensity = 1, haloAlpha = 0.5f, framesPerSecond = 11, phase |
| Flipbook | field | sheet | 10 | public FlipbookSheet sheet |
| Flipbook | field | playOnEnable | 11 | public bool playOnEnable = true, destroyOnEnd |
| Flipbook | field | Finished | 12 | public event Action Finished |
| Flipbook | property | IsPlaying | 17 | public bool IsPlaying |
| Flipbook | method | Play | 22 | public void Play(FlipbookSheet s = null) |
| FlipbookSheet | field | frames | 8 | public Sprite[] frames |
| FlipbookSheet | field | durations | 9 | public float[] durations |
| FlipbookSheet | field | loop | 10 | public bool loop |
| Fx | method | Spawn | 9 | public static Flipbook Spawn(string name, Vector2 pos, Transform parent = null, int sortingOrder = 50) |
| FxRefs | field | Screen | 9 | public readonly ScreenFx Screen |
| FxRefs | field | Sparks | 11 | public readonly Sparks Sparks |
| FxRefs | ctor | FxRefs | 13 | public FxRefs(ScreenFx screen, Sparks sparks) |
| ScreenFx | method | Bind | 31 | public void Bind(Camera camera, CameraSway worldSway = null) |
| ScreenFx | field | Slide | 39 | public Vector2 Slide |
| ScreenFx | method | Flash | 41 | public void Flash(float peak, float seconds) |
| ScreenFx | method | Shake | 42 | public void Shake(float pixels, float seconds) |
| ScreenFx | method | FadeOut | 44 | public IEnumerator FadeOut(float seconds) |
| ScreenFx | method | FadeIn | 45 | public IEnumerator FadeIn(float seconds) |
| ScreenFx | method | SetBlack | 46 | public void SetBlack(float a) |
| ScreenFx | method | Tick | 51 | public void Tick(float deltaTime) |
| ShakeTiming | field | yScale | 19 | public float rateX, rateY, yScale |
| SparkMesh | property | Vert | 15 | struct Vert |
| SparkMesh | property | Quad | 16 | struct Quad |
| SparkMesh | field | DotScale | 19 | public const float DotScale = 0.25f |
| SparkMesh | property | BaseMaterial | 34 | public static Material BaseMaterial |
| SparkMesh | method | ResetStatics | 43 | public static void ResetStatics() |
| SparkMesh | property | Count | 59 | public int Count |
| SparkMesh | method | Create | 62 | public static SparkMesh Create(Transform parent, string name, int order, Sprite dot, Sprite sparkle) |
| SparkMesh | method | MaterialFor | 73 | public static Material MaterialFor(Texture texture) |
| SparkMesh | method | Begin | 108 | public void Begin() |
| SparkMesh | method | Add | 110 | public void Add(Vector2 pos, Color color, bool sparkle) |
| SparkMesh | method | End | 117 | public void End() |
| SparkMesh | property | Mesh | 186 | public Mesh Mesh |
| SparkParticles | field | K | 15 | public const float K = 3 |
| SparkParticles | property | LiveCount | 24 | public int LiveCount |
| SparkParticles | method | Clear | 26 | public void Clear() |
| SparkParticles | method | Emit | 28 | public void Emit(Sparks owner, Vector2 pos, Vector2 vel, Color color, float life, int order, float gravity, bool sparkle, float drag) |
| Sparks | field | TrailRate | 16 | public const float TrailRate = 60 |
| Sparks | property | LiveCount | 40 | public int LiveCount |
| Sparks | property | LaneCount | 55 | public int LaneCount |
| Sparks | method | LaneMesh | 58 | public SparkMesh LaneMesh(int order) |
| Sparks | method | Emit | 61 | public void Emit(Vector2 pos, Vector2 vel, Color color, float life, int order, float gravity = 0, bool sparkle = false, float drag = 0) |
| Sparks | method | Trail | 78 | public void Trail(Vector2 pos, Vector2 vel, Color color, float life, int order, float gravity = 0, bool sparkle = false, float drag = 0) |
| Sparks | method | TrailCount | 90 | public static int TrailCount(float dt, float r) |
| Sparks | method | Burst | 93 | public void Burst(Vector2 pos, int count, Color color, float speed, float life, int order, float gravity = 0, float squash = 1) |
| Sparks | method | Clear | 102 | public void Clear() |
| Sparks | method | Step | 111 | public static bool Step(ref Particle p, float dt) |
| Sparks | method | Shade | 122 | public static Color Shade(in Particle p) |
| Sparks | method | Advance | 139 | public void Advance(float dt) |
| Sparks | method | Draw | 150 | public void Draw() |
| Particle | field | vel | 20 | public Vector2 pos, vel |
| Lane | field | order | 25 | public int order |
| ContentManager | property | Database | 14 | public ContentDatabase Database |
| ContentManager | property | Db | 16 | public ContentDb Db |
| ContentManager | method | OnAwake | 18 | protected override void OnAwake() |
| LocalizationManager | method | OnAwake | 12 | protected override void OnAwake() |
| ProgressManager | property | Journal | 14 | public Journal Journal |
| ProgressManager | property | Profile | 15 | public Profile Profile |
| ProgressManager | property | RunUnlocks | 17 | public Unlocks RunUnlocks |
| ProgressManager | property | Sandbox | 18 | public bool Sandbox |
| ProgressManager | method | OnAwake | 22 | protected override void OnAwake() |
| ProgressManager | method | RefreshUnlocks | 29 | public Unlocks RefreshUnlocks() |
| ProgressManager | method | StoreJournal | 31 | public void StoreJournal() |
| ProgressManager | method | StoreProfile | 32 | public void StoreProfile() |
| ProgressManager | method | EvaluateGoals | 35 | public List<GoalReward> EvaluateGoals() |
| ProgressManager | method | BeginSandbox | 42 | public void BeginSandbox() |
| ProgressManager | method | EndSandbox | 48 | public void EndSandbox() |
| ProgressManager | method | ResetProgress | 55 | public void ResetProgress() |
| ProgressManager | method | ReloadAfterQuit | 63 | public void ReloadAfterQuit() |
| ProgressManager | method | JournalAfterQuit | 70 | public static Journal JournalAfterQuit(bool sandbox, Journal current) |
| ProgressManager | method | ProfileAfterQuit | 71 | public static Profile ProfileAfterQuit(bool sandbox, Profile current, ContentDb db) |
| RunManager | property | SeedOverride | 13 | public int SeedOverride |
| RunManager | property | Run | 15 | public RunState Run |
| RunManager | property | AutoPlayer | 16 | public AutoPlayer AutoPlayer |
| RunManager | property | LastSeed | 18 | public int LastSeed |
| RunManager | method | OnAwake | 21 | protected override void OnAwake() |
| RunManager | method | NextSeed | 24 | public int NextSeed() |
| RunManager | method | TakePageCode | 36 | public bool TakePageCode(out int seed, out Unlocks unlocks) |
| RunManager | method | Begin | 49 | public RunState Begin(RunOptions options, int seed) |
| RunManager | method | Resume | 56 | public RunState Resume(RunSaveData save, out string why) |
| RunManager | method | Settle | 65 | public IgniteOutcome Settle() |
| RunManager | method | SettleIgnite | 68 | public static IgniteOutcome SettleIgnite(RunState run, Journal journal, bool sandbox) |
| SaveManager | property | Settings | 10 | public Settings Settings |
| SaveManager | method | OnAwake | 12 | protected override void OnAwake() |
| SaveManager | method | StoreSettings | 18 | public void StoreSettings() |
| SaveManager | property | IntroSeen | 20 | public bool IntroSeen |
| SaveManager | method | SetIntroSeen | 21 | public void SetIntroSeen(bool seen) |
| SaveManager | property | TutorialDone | 22 | public bool TutorialDone |
| SaveManager | method | SetTutorialDone | 23 | public void SetTutorialDone(bool done) |
| Singletons | method | Track | 15 | internal static void Track(Action clear) |
| Singletons | method | ResetStatics | 18 | public static void ResetStatics() |
| Singleton | property | Instance | 35 | public static T Instance |
| Singleton | property | Exists | 39 | public static bool Exists |
| Singleton | method | Awake | 43 | protected void Awake() |
| Singleton | method | OnAwake | 56 | protected virtual void OnAwake() |
| Singleton | method | OnDestroy | 58 | protected virtual void OnDestroy() |
| SpotTimer | method | Next | 10 | public static float Next(float u, float min, float max) |
| AmbienceSpots | property | Rng | 33 | public Func<float> Rng = () |
| AmbienceSpots | method | Tick | 39 | public void Tick(float dt, int view, bool active) |
| Anim | method | Over | 14 | public static IEnumerator Over(float seconds, Action<float> step) |
| Anim | method | Wait | 21 | public static IEnumerator Wait(float seconds, Func<bool> skip = null) |
| Anim | method | OutCubic | 26 | public static float OutCubic(float t) |
| Anim | method | InCubic | 27 | public static float InCubic(float t) |
| Anim | method | InOut | 28 | public static float InOut(float t) |
| Anim | method | OutBack | 29 | public static float OutBack(float t) |
| Anim | method | Hump | 31 | public static float Hump(float t) |
| Art | field | Lib | 9 | public static ArtLibrary Lib |
| Art | field | Palette | 12 | public static Palette Palette |
| Art | method | ResetStatics | 16 | public static void ResetStatics() |
| ArtLibrary | field | sprites | 10 | public Sprite[] sprites |
| ArtLibrary | field | sheets | 11 | public FlipbookSheet[] sheets |
| ArtLibrary | field | tiny | 12 | public TMP_FontAsset title, body, label, tiny |
| ArtLibrary | field | crux | 14 | public TMP_FontAsset crux |
| ArtLibrary | field | glow | 15 | public Material lit, unlit, glow |
| ArtLibrary | method | Sprite | 20 | public Sprite Sprite(string name) |
| ArtLibrary | method | Sheet | 33 | public FlipbookSheet Sheet(string name) |
| AudioMute | field | Sink | 15 | public static Action<bool> Sink |
| AudioMute | property | Muted | 16 | public static bool Muted |
| AudioMute | method | ShouldMute | 18 | public static bool ShouldMute(bool tabHidden, bool paused, bool hasFocus) |
| AudioMute | method | SetHidden | 20 | public static void SetHidden(bool v) |
| AudioMute | method | SetPaused | 21 | public static void SetPaused(bool v) |
| AudioMute | method | SetFocus | 22 | public static void SetFocus(bool v) |
| AudioMute | method | ResetStatics | 25 | public static void ResetStatics() |
| AudioMute | method | Reset | 26 | public static void Reset() |
| Clickable | field | offset | 11 | public Vector2 size, offset |
| Clickable | field | order | 12 | public int order |
| Clickable | field | holes | 14 | public readonly List<Rect> holes = new List<Rect>() |
| Clickable | field | onUp | 15 | public Action onClick, onEnter, onExit, onDown, onUp |
| Clickable | method | Contains | 17 | public bool Contains(Vector2 world) |
| Dev | property | Available | 12 | public static bool Available |
| Dev | method | Hook | 14 | public static void Hook(string line) |
| Fonts | method | FontFor | 13 | public static TMP_FontAsset FontFor(FontKind kind) |
| Fonts | method | SizeFor | 22 | public static float SizeFor(FontKind kind, int size) |
| Fonts | method | HalfLeading | 29 | public static int HalfLeading(UnityEngine.TextCore.FaceInfo face, float size) |
| FontKind | value | Title | 7 | Title |
| FontKind | value | Body | 7 | Body |
| FontKind | value | Name | 7 | Name |
| FontKind | value | Tiny | 7 | Tiny |
| FontKind | value | Logo | 7 | Logo |
| FontKind | value | Numeral | 7 | Numeral |
| GameClock | field | UtcNow | 14 | public static Func<DateTime> UtcNow = Device |
| GameClock | method | Reset | 17 | public static void Reset() |
| Haptics | field | Discovery | 13 | public const int Discovery = 20, DepthCleared = 40, RunEnded = 60 |
| Haptics | field | Enabled | 16 | public static bool Enabled = true |
| Haptics | field | ForceSupported | 18 | public static bool? ForceSupported |
| Haptics | field | Sink | 20 | public static Action<int> Sink |
| Haptics | method | ResetStatics | 29 | public static void ResetStatics() |
| Haptics | property | Supported | 31 | public static bool Supported |
| Haptics | method | Plan | 45 | public static int Plan(bool enabled, bool supported, int ms) |
| Haptics | method | Pulse | 47 | public static void Pulse(int ms) |
| KindColors | method | Of | 6 | public static string Of(string kind) |
| Label | field | shadow | 13 | public TextMeshPro main, shadow |
| Label | field | kind | 15 | public FontKind kind |
| Label | field | size | 16 | public int size |
| Label | property | Lines | 23 | public int Lines |
| Label | property | LineBox | 32 | public bool LineBox |
| Label | method | ApplyBias | 35 | public void ApplyBias() |
| Label | property | Key | 59 | public string Key |
| Label | method | Bind | 62 | public void Bind(string textKey, params (string name, object value)[] textArgs) |
| Label | method | SetKey | 65 | public void SetKey(string textKey, params (string name, object value)[] textArgs) |
| Label | method | SetSize | 68 | public void SetSize(int points) |
| Label | property | Text | 96 | public string Text |
| Label | property | Color | 102 | public Color Color |
| Label | property | Alpha | 104 | public float Alpha |
| Label | property | Order | 113 | public int Order |
| Label | property | Width | 118 | public float Width |
| Loc | field | English | 14 | public const string English = "en", Vietnamese = |
| Loc | method | ResetStatics | 20 | public static void ResetStatics() |
| Loc | field | Changed | 26 | public static event Action Changed |
| Loc | property | Code | 29 | public static string Code |
| Loc | property | Vi | 30 | public static bool Vi |
| Loc | property | Current | 31 | public static Lang Current |
| Loc | property | NativeName | 33 | public static string NativeName |
| Loc | method | Use | 41 | public static void Use(TextAsset english, TextAsset vietnamese) |
| Loc | method | InitFromPlayer | 66 | public static void InitFromPlayer(string saved) |
| Loc | method | FromUrl | 75 | public static string FromUrl(string url) |
| Loc | method | Set | 84 | public static void Set(string c) |
| Loc | method | T | 97 | public static string T(string key, params (string name, object value)[] args) |
| Loc | method | P | 100 | public static string P(string key, long n, params (string name, object value)[] args) |
| Loc | method | C | 103 | public static string C(string key, string english, params (string name, object value)[] args) |
| Loc | method | Has | 105 | public static bool Has(string key) |
| Loc | method | Kind | 108 | public static string Kind(string kind) |
| Loc | method | Indef | 112 | public static string Indef(string kind) |
| Loc | method | Rarity | 116 | public static string Rarity(string rarity) |
| Loc | method | Upper | 119 | public static string Upper(string s) |
| Loc | method | DepthName | 122 | public static string DepthName(ContentDb db, int depth) |
| Loc | method | Number | 125 | public static string Number(long n) |
| LoopTrack | field | id | 11 | public string id |
| LoopTrack | field | clip | 13 | public AudioClip clip |
| LoopTrack | field | volume | 15 | public float volume |
| LoopTrack | field | loop | 17 | public bool loop |
| LoopPlayer | field | Volume | 30 | public Func<int> Volume |
| LoopPlayer | property | Track | 41 | public string Track |
| LoopPlayer | property | Output | 43 | public float Output |
| LoopPlayer | property | Plays | 45 | public int Plays |
| LoopPlayer | property | Applied | 47 | public int Applied |
| LoopPlayer | method | SetTracks | 50 | public void SetTracks(LoopTrack[] table) |
| LoopPlayer | method | GainOf | 53 | public float GainOf(string trackId) |
| LoopPlayer | method | Apply | 56 | public void Apply(LoopCue cue) |
| LoopPlayer | method | Tick | 77 | public void Tick(float dt) |
| LoopPlayer | method | Resume | 91 | public void Resume() |
| Motion | method | Move | 24 | public static Tween Move(Transform t, Vector3 from, Vector3 to, float seconds, Ease ease = Ease.Linear) |
| Motion | method | MoveLocal | 28 | public static Tween MoveLocal(Transform t, Vector3 from, Vector3 to, float seconds, Ease ease = Ease.Linear) |
| Motion | method | Arc | 35 | public static Tween Arc(Transform t, Vector3 from, Vector3 to, float height, float seconds, Ease ease = Ease.Linear) |
| Motion | method | Scale | 43 | public static Tween Scale(Transform t, float from, float to, float seconds, Ease ease = Ease.Linear) |
| Motion | method | Fade | 47 | public static Tween Fade(SpriteRenderer r, float from, float to, float seconds, Ease ease = Ease.Linear) |
| Motion | method | Fade | 51 | public static Tween Fade(Label l, float from, float to, float seconds, Ease ease = Ease.Linear) |
| Motion | method | Custom | 55 | public static Tween Custom<T>(T target, float from, float to, float seconds, Action<T, float> set, Ease ease = Ease.Linear) where T : class |
| Motion | method | Delay | 59 | public static Tween Delay(float seconds) |
| Motion | method | Seq | 62 | public static Sequence Seq() |
| Motion | method | Group | 65 | public static Sequence Group(this Sequence sequence, Tween tween) |
| Motion | method | StopOn | 71 | public static void StopOn(Component owner) |
| Motion | method | Wait | 81 | public static IEnumerator Wait(Tween tween, Func<bool> hurry = null) |
| Motion | method | ToYieldInstruction | 87 | public static IEnumerator ToYieldInstruction(this Tween tween) |
| RarityColors | field | mythic | 10 | public Color common, uncommon, rare, epic, legendary, mythic |
| Palette | field | rarityText | 22 | public RarityColors rarityText |
| Palette | field | rarityTone | 24 | public RarityColors rarityTone |
| Palette | field | gold | 27 | public Color gold |
| Palette | field | pivot | 28 | public Color anchor, warm, echo, attuned, seed, fallow, heavy, cold, volatileTile, kiln, pivot |
| Palette | field | defaultGlow | 32 | public Color defaultGlow |
| Palette | field | teal | 34 | public Color ink, faded, teal |
| Palette | field | edge | 36 | public Color edge |
| Palette | field | pipOff | 38 | public Color pipOn, pipOff |
| Palette | field | buttonText | 40 | public Color buttonText |
| Palette | field | starOutline | 42 | public Color starOutline |
| PointerInput | property | World | 10 | public static Vector2 World |
| PointerInput | property | Rig | 12 | public static DepthRig Rig |
| PointerInput | property | Bench | 15 | public static Vector2 Bench |
| PointerInput | property | Down | 16 | public static bool Down |
| PointerInput | property | Up | 17 | public static bool Up |
| PointerInput | property | Held | 18 | public static bool Held |
| PointerInput | property | Hover | 19 | public static Clickable Hover |
| PointerInput | field | AnyPress | 21 | public static event Action AnyPress |
| PointerInput | method | Use | 27 | public static void Use(DepthRig rig) |
| PointerInput | method | ResetStatics | 31 | public static void ResetStatics() |
| PointerInput | method | Register | 37 | public static void Register(Clickable c) |
| PointerInput | method | Unregister | 38 | public static void Unregister(Clickable c) |
| PointerInput | method | ScreenToWorld | 41 | public static Vector2 ScreenToWorld(Vector2 screen) |
| PointerInput | method | Resolve | 50 | public static void Resolve(Vector2 world) |
| Px | field | W | 11 | public const int W = 640, H = 360 |
| Px | field | DotSize | 14 | public const float DotSize = 4f |
| Px | method | At | 17 | public static Vector3 At(float x, float y) |
| Px | method | Mid | 24 | public static Vector3 Mid(float x, float y, float w, float h) |
| Px | method | Fit | 27 | public static void Fit(Transform t, float x, float y, float w, float h) |
| Px | method | Snap | 33 | public static Vector3 Snap(Vector3 p) |
| Px | method | Hex | 36 | public static Color Hex(string hex, float a = 1, float k = 1) |
| Px | method | Alpha | 42 | public static Color Alpha(this Color c, float a) |
| Px | method | Times | 43 | public static Color Times(this Color c, float k) |
| RarityStars | field | Size | 15 | public const int Size = 7, Pitch = 8, Max = 6 |
| RarityStars | property | Root | 23 | public Transform Root |
| RarityStars | ctor | RarityStars | 26 | public RarityStars() |
| RarityStars | ctor | RarityStars | 28 | public RarityStars(Transform parent, int order) |
| RarityStars | property | GlyphCached | 48 | public static bool GlyphCached |
| RarityStars | method | ResetStatics | 52 | public static void ResetStatics() |
| RarityStars | method | Count | 75 | public static int Count(string rarity) |
| RarityStars | method | WidthOf | 78 | public static int WidthOf(int n) |
| RarityStars | method | Show | 81 | public void Show(string rarity) |
| RarityStars | method | Show | 84 | public void Show(int n, Color color) |
| RarityStars | method | SetAlpha | 91 | public void SetAlpha(float a) |
| RarityStars | method | SetOrder | 98 | public void SetOrder(int order) |
| RarityStars | method | SetActive | 104 | public void SetActive(bool on) |
| Cue | field | UiClick | 10 | public const string UiClick = "ui.click", UiBack = "ui.back", UiToggle = "ui.toggle", UiOpen = "ui.open", BenchPlace = "bench.place", BenchRemove = "bench.remove", BenchRedraw = "bench.redraw", BenchI |
| Cue | property | All | 20 | public static readonly string[] All = |
| Mix | method | Gain | 33 | public static float Gain(int volume) |
| Sfx | field | Volume | 49 | public static int Volume = 8 |
| Sfx | field | Sink | 51 | public static Action<string, float, float> Sink |
| Sfx | method | ResetStatics | 55 | public static void ResetStatics() |
| Sfx | method | ChainPitch | 58 | public static float ChainPitch(int chain) |
| Sfx | method | Plan | 66 | public static bool Plan(bool muted, int volume) |
| Sfx | method | Play | 69 | public static void Play(string cue, float pitch = 1f) |
| VoiceGate | ctor | VoiceGate | 87 | public VoiceGate(int maxVoices) |
| VoiceGate | method | TryAcquire | 94 | public bool TryAcquire(string cue, int priority, float minGap, float now, out int slot) |
| VoiceGate | method | Release | 114 | public void Release(int slot) |
| SfxCueData | field | id | 12 | public string id |
| SfxCueData | field | clip | 14 | public AudioClip clip |
| SfxCueData | field | volume | 16 | public float volume |
| SfxCueData | field | pitchJitter | 18 | public float pitchJitter |
| SfxCueData | field | minGap | 20 | public float minGap |
| SfxCueData | field | priority | 22 | public int priority |
| SfxPlayer | property | Played | 39 | public int Played |
| SfxPlayer | method | SetCues | 42 | public void SetCues(SfxCueData[] table) |
| SfxPlayer | method | Handle | 48 | public void Handle(string cue, float gain, float pitch) |
| SoundDirector | method | Bind | 20 | public void Bind(LoopPlayer musicLayer, LoopPlayer bedLayer) |
| SoundDirector | method | SetVolumes | 23 | public void SetVolumes(System.Func<int> musicVolume, System.Func<int> bedVolume) |
| SoundDirector | method | Tick | 26 | public void Tick(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0) |
| LoopCue | field | Track | 10 | public readonly string Track |
| LoopCue | field | Level | 12 | public readonly float Level |
| LoopCue | field | Fade | 14 | public readonly float Fade |
| LoopCue | ctor | LoopCue | 17 | public LoopCue(string track, float level, float fade) |
| LoopCue | field | None | 20 | public static readonly LoopCue None = new LoopCue(null, 0f, 0f) |
| Track | field | MusicTitle | 26 | public const string MusicTitle = "music.title", MusicIntro = "music.intro", MusicEnding = |
| Track | method | MusicDepth | 29 | public static string MusicDepth(int v) |
| Track | method | Bed | 32 | public static string Bed(int v) |
| Track | property | All | 35 | public static readonly string[] All = |
| SoundPlan | method | Music | 54 | public static LoopCue Music(FlowState state, int depth, bool inRun, bool paused, bool cutscene, int introScene = 0) |
| SoundPlan | method | Bed | 80 | public static LoopCue Bed(FlowState state, int depth, bool inRun, bool paused, bool cutscene) |
| Fade | method | Step | 104 | public static float Step(float current, float target, float seconds, float dt) |
| Spawn | method | Root | 21 | public static Transform Root(string name, Transform parent = null) |
| Spawn | method | Sprite | 30 | public static SpriteRenderer Sprite(Transform parent, string sprite, Vector3 worldPos, int order, Material material = null) |
| Spawn | method | Rect | 44 | public static SpriteRenderer Rect(Transform parent, float x, float y, float w, float h, Color color, int order) |
| Spawn | method | Glow | 54 | public static SpriteRenderer Glow(Transform parent, Vector3 worldPos, float radius, Color color, int order) |
| Spawn | method | Text | 64 | public static Label Text(Transform parent, string text, float x, float y, FontKind font, int size, Color color, int order, Align align = Align.Left, Color? shadow = null, float width = 0) |
| Spawn | method | Click | 107 | public static Clickable Click(GameObject go, Vector2 size, int order, System.Action onClick = null) |
| Align | value | Left | 7 | Left |
| Align | value | Centre | 7 | Centre |
| Align | value | Right | 7 | Right |
| Wording | method | RarityColor | 10 | public static Color RarityColor(string rarity) |
| Wording | method | RarityTone | 24 | public static Color RarityTone(string rarity) |
| Wording | method | RarityWord | 38 | public static string RarityWord(string rarity) |
| Wording | method | AspectColor | 41 | public static Color AspectColor(string effect) |
| Wording | property | Warm | 61 | public static Color Warm |
| Wording | method | AspectRule | 64 | public static string AspectRule(AspectInstance a, bool cost = true) |
| Wording | method | AspectCost | 86 | public static string AspectCost(AspectInstance a) |
| Wording | method | Effect | 94 | public static string Effect(EffectData fx, ContentDb db, bool brief = false) |
| Wording | method | OptionSummary | 127 | public static string OptionSummary(EventOption o, ContentDb db) |
| Wording | method | GoalText | 146 | public static string GoalText(GoalData g) |
| Wording | method | OptionLabel | 149 | public static string OptionLabel(EventData e, EventOption o) |
| Wording | method | OutcomeText | 153 | public static string OutcomeText(EventData e, EventOption o, string english) |
| Wording | method | NoteText | 161 | public static string NoteText(EventNote note) |
| Wording | method | RewardLine | 168 | public static string RewardLine(GoalData g) |
| Wording | method | ItemName | 172 | public static string ItemName(ContentDb db, string id) |
| Wording | method | ItemSprite | 181 | public static string ItemSprite(ContentDb db, string id) |
| Wording | method | Number | 183 | public static string Number(long n) |
| TutorialHole | property | Region | 22 | public TutorialRegion Region |
| TutorialHole | property | FixedRect | 25 | public Rect FixedRect |
| TutorialHole | method | Open | 28 | public void Open(Rect r, bool showRim) |
| TutorialHole | method | Close | 40 | public void Close() |
| TutorialHole | method | SetRimAlpha | 43 | public void SetRimAlpha(float a) |
| TutorialRules | method | MarkDone | 15 | public static void MarkDone() |
| TutorialRules | method | AnswerSkipQuestion | 21 | public static bool AnswerSkipQuestion(bool playIt) |
| TutorialManager | property | Sequence | 49 | public TutorialSequence Sequence |
| TutorialManager | property | Trial | 60 | public int Trial |
| TutorialManager | property | Finished | 62 | public bool Finished |
| TutorialManager | field | Shown | 64 | public readonly List<long> Shown = new List<long>() |
| TutorialManager | field | AutoDrive | 67 | public bool AutoDrive |
| TutorialManager | method | Bind | 70 | public void Bind(GameManager flow) |
| TutorialManager | method | OnAwake | 72 | protected override void OnAwake() |
| TutorialManager | method | Blocks | 83 | public static bool Blocks(TutorialStepDef step) |
| TutorialManager | method | Union | 86 | public static Rect Union(Rect[] r) |
| TutorialManager | method | Abort | 168 | public void Abort() |
| TutorialManager | method | Step | 175 | public TutorialStepDef Step(string id) |
| TutorialManager | method | HoleOf | 267 | public TutorialHole HoleOf(TutorialRegion region) |
| TutorialManager | method | Holes | 300 | public Rect[] Holes(TutorialStepDef step, int hub = -1) |
| TutorialManager | method | Drive | 312 | public IEnumerator Drive() |
| TutorialManager | method | AfterEvent | 376 | public IEnumerator AfterEvent(ReactionEvent e, int index) |
| TutorialManager | method | AfterIgnite | 394 | public IEnumerator AfterIgnite(IgniteOutcomeView o) |
| TutorialManager | method | AfterChoose | 409 | public void AfterChoose(string catalystId, string name) |
| TutorialManager | method | OnOffer | 418 | public IEnumerator OnOffer() |
| TutorialManager | method | OfferTaken | 439 | public void OfferTaken() |
| TutorialManager | property | IgniteOutcomeView | 449 | public sealed class IgniteOutcomeView |
| TutorialSequence | field | trials | 23 | public TutorialTrialDef[] trials = new TutorialTrialDef[0] |
| TutorialSequence | field | steps | 31 | public List<TutorialStepDef> steps = new List<TutorialStepDef>() |
| TutorialSequence | field | script | 32 | public List<TutorialAction> script = new List<TutorialAction>() |
| TutorialSequence | method | Step | 34 | public TutorialStepDef Step(string id) |
| TutorialSequence | method | Trial | 36 | public TutorialTrial Trial(int i) |
| TutorialSequence | method | CatalystTrial | 39 | public TutorialTrial CatalystTrial(string catalystId) |
| TutorialSequence | method | CatalystTrialDef | 41 | public TutorialTrialDef CatalystTrialDef(string catalystId) |
| TutorialSequence | method | FirstOfferIds | 44 | public string[] FirstOfferIds() |
| TutorialSequence | method | Options | 47 | public RunOptions Options(Unlocks unlocks) |
| TutorialSequence | method | ToTrial | 52 | public static TutorialTrial ToTrial(TutorialTrialDef d) |
| TutorialSequence | method | Layout | 60 | public static string[] Layout(TutorialTrial t) |
| TutorialSequence | method | BrokenLayout | 63 | public static string[] BrokenLayout(TutorialTrial t) |
| TutorialStyle | field | baseOrder | 13 | public int baseOrder |
| TutorialStyle | field | popupOrderOffset | 14 | public int popupOrderOffset |
| TutorialStyle | field | brokenOrderOffset | 15 | public int brokenOrderOffset |
| TutorialStyle | field | boxPos | 19 | public Vector2 boxPos |
| TutorialStyle | field | boxWidth | 20 | public float boxWidth |
| TutorialStyle | field | boxBorder | 22 | public float boxBorder |
| TutorialStyle | field | textInset | 24 | public Vector2 textInset |
| TutorialStyle | field | textWrapWidth | 26 | public float textWrapWidth |
| TutorialStyle | field | boxPadding | 28 | public float boxPadding |
| TutorialStyle | field | readExtra | 29 | public float readExtra |
| TutorialStyle | field | boxMaxHeight | 31 | public float boxMaxHeight |
| TutorialStyle | field | maxLines | 33 | public int linePitch, maxLines |
| TutorialStyle | field | maxLinesVi | 35 | public int linePitchVi, maxLinesVi |
| TutorialStyle | field | popupPos | 39 | public Vector2 popupPos |
| TutorialStyle | field | popupPitch | 40 | public float popupPitch |
| TutorialStyle | field | popupFontSize | 41 | public int popupFontSize |
| TutorialStyle | field | popupColor | 42 | public Color popupColor |
| TutorialStyle | field | popupTotalColor | 44 | public Color popupTotalColor |
| TutorialStyle | field | popupShadow | 45 | public Color popupShadow |
| TutorialStyle | field | brokenGhost | 49 | public Color brokenGhost |
| TutorialStyle | field | tileSize | 57 | public Vector2 tileSize |
| TutorialStyle | field | tileShift | 59 | public Vector2 tileShift |
| TutorialStyle | field | clickGuard | 63 | public float clickGuard |
| TutorialStyle | field | rimSpeed | 68 | public float rimSpeed |
| TutorialStyle | field | bumpDecay | 70 | public float bumpDecay |
| TutorialStyle | field | arrowBelow | 74 | public float arrowAbove, arrowBelow |
| TutorialStyle | field | arrowFlipY | 76 | public float arrowFlipY |
| TutorialStyle | field | arrowBobAmplitude | 77 | public float arrowBobSpeed, arrowBobAmplitude |
| TutorialRect | method | Grow | 14 | public static Rect Grow(Rect r, Vector4 m) |
| TutorialRect | method | SlotOf | 18 | public static int SlotOf(TutorialRegion r) |
| TutorialRect | method | IsFixed | 21 | public static bool IsFixed(TutorialRegion r) |
| TutorialRect | method | ArtRect | 25 | public static Rect ArtRect(Vector2 worldCentre, Vector2 size) |
| TutorialRegion | value | Slot0 | 41 | Slot0 |
| TutorialRegion | value | Slot1 | 41 | Slot1 |
| TutorialRegion | value | Slot2 | 41 | Slot2 |
| TutorialRegion | value | Slot3 | 41 | Slot3 |
| TutorialRegion | value | Slot4 | 41 | Slot4 |
| TutorialRegion | value | Slot5 | 41 | Slot5 |
| TutorialRegion | value | Slot6 | 41 | Slot6 |
| TutorialRegion | value | Slot7 | 41 | Slot7 |
| TutorialRegion | value | Slot8 | 41 | Slot8 |
| TutorialRegion | value | FullBench | 42 | FullBench |
| TutorialRegion | value | Hand | 42 | Hand |
| TutorialRegion | value | Catalyst | 42 | Catalyst |
| TutorialRegion | value | IgniteRow | 42 | IgniteRow |
| TutorialRegion | value | IgniteButton | 42 | IgniteButton |
| TutorialRegion | value | Offer | 43 | Offer |
| TutorialRegion | value | JournalButton | 43 | JournalButton |
| TutorialRegion | value | Redraw | 43 | Redraw |
| TutorialRegion | value | JournalCell | 43 | JournalCell |
| TutorialRegion | value | JournalRecipes | 43 | JournalRecipes |
| TutorialRegion | value | JournalIndex | 43 | JournalIndex |
| TutorialRegion | value | JournalHints | 43 | JournalHints |
| TutorialRegion | value | EventHub | 43 | EventHub |
| TutorialAreaDef | field | name | 50 | public string name = |
| TutorialStepDef | field | boxPos | 67 | public Vector2 boxPos |
| TutorialActionKind | value | WaitBench | 75 | WaitBench |
| TutorialActionKind | value | Say | 77 | Say |
| TutorialActionKind | value | AwaitLay | 79 | AwaitLay |
| TutorialActionKind | value | Ignite | 81 | Ignite |
| TutorialActionKind | value | AwaitJournal | 83 | AwaitJournal |
| TutorialActionKind | value | SayOnJournalPage | 85 | SayOnJournalPage |
| TutorialActionKind | value | HoldWhileJournal | 87 | HoldWhileJournal |
| TutorialActionKind | value | MeasureBrokenChain | 89 | MeasureBrokenChain |
| TutorialActionKind | value | Broken | 91 | Broken |
| TutorialActionKind | value | ChainSummary | 93 | ChainSummary |
| TutorialActionKind | value | WaitResolved | 95 | WaitResolved |
| TutorialAction | field | kind | 101 | public TutorialActionKind kind |
| TutorialLayDef | field | material | 109 | public Athanor.Gameplay.MaterialDefinition material |
| TutorialTrialDef | field | name | 117 | public string name = |
| CatalystTrialDef | field | catalyst | 131 | public Athanor.Gameplay.CatalystDefinition catalyst |
| CatalystTrialDef | field | trial | 132 | public TutorialTrialDef trial = new TutorialTrialDef() |
| ChoiceCard | field | cost | 13 | public string id, sprite, name, text, kicker, cost |
| ChoiceCard | field | rarity | 14 | public string rarity |
| ChoiceCard | field | tiles | 15 | public int[] tiles |
| ChoiceCard | field | dimTiles | 16 | public int[] dimTiles |
| CatalystChoiceView | field | OpenHook | 32 | public const string OpenHook = |
| CatalystChoiceView | property | CardRow | 37 | public struct CardRow |
| CatalystChoiceView | property | Timing | 41 | public struct Timing |
| CatalystChoiceView | property | Layout | 44 | public struct Layout |
| CatalystChoiceView | method | CardName | 71 | public Label CardName(int i) |
| CatalystChoiceView | method | CornerStars | 73 | public RarityStars CornerStars(int i) |
| CatalystChoiceView | method | Bind | 78 | public void Bind(FxRefs effects) |
| CatalystChoiceView | method | Choose | 97 | public IEnumerator Choose(IReadOnlyList<CatalystData> offer, Action<string> done, float autoAfter = -1) |
| CatalystChoiceView | method | Choose | 109 | public IEnumerator Choose(IReadOnlyList<AspectInstance> offer, Action<string> done, float autoAfter = -1) |
| CatalystChoiceView | method | Choose | 123 | public IEnumerator Choose(string title, string line, IReadOnlyList<ChoiceCard> offer, Action<string> done, float autoAfter = -1) |
| Card | field | root | 51 | public Transform root |
| Card | field | click | 52 | public Clickable click |
| Card | field | bench | 53 | public SpriteRenderer[] bench = new SpriteRenderer[Bench.TileCount] |
| DevPanel | field | CanShow | 26 | public Func<bool> CanShow |
| DevPanel | field | Picked | 28 | public event Action<DevCheat> Picked |
| DevPanel | method | Create | 37 | public static DevPanel Create(Transform parent) |
| DevPanel | method | OpenNow | 77 | public void OpenNow() |
| EventView | property | Timing | 29 | public struct Timing |
| EventView | property | Layout | 32 | public struct Layout |
| EventView | method | OptionLabel | 45 | public Label OptionLabel(int i) |
| EventView | property | Outcome | 47 | public Label Outcome |
| EventView | method | Bind | 52 | public void Bind(FxRefs effects) |
| EventView | method | Show | 82 | public IEnumerator Show(RunState run, Action changed) |
| EventView | method | Tick | 127 | public void Tick(float deltaTime) |
| EventView.Row | field | root | 21 | public Transform root |
| GoalRow | field | reward | 8 | public Label text, count, reward |
| GoalRow | field | icon | 9 | public SpriteRenderer track, fill, icon |
| GoalToast | property | Layout | 15 | public struct Layout |
| GoalToast | property | Timing | 19 | public struct Timing |
| GoalToast | property | SlideOutAt | 23 | public float SlideOutAt |
| GoalToast | property | Item | 25 | struct Item |
| GoalToast | property | Title | 35 | public Label Title |
| GoalToast | property | Line | 37 | public Label Line |
| GoalToast | method | Bind | 40 | public void Bind(FxRefs effects) |
| GoalToast | method | Add | 53 | public void Add(IEnumerable<GoalReward> rewards, ContentDb db) |
| GoalToast | method | Clear | 65 | public void Clear() |
| GoalsView | field | Closed | 14 | public event Action Closed |
| GoalsView | property | IsOpen | 15 | public bool IsOpen |
| GoalsView | property | Layout | 19 | public struct Layout |
| GoalsView | property | Grid | 26 | public struct Grid |
| GoalsView | property | CloseClick | 46 | public Clickable CloseClick |
| GoalsView | method | Bind | 52 | public void Bind(ContentDb content) |
| GoalsView | method | Open | 76 | public void Open(Profile profile, Journal journal) |
| GoalsView | method | Close | 120 | public void Close() |
| JournalCell | field | icon | 10 | public SpriteRenderer icon |
| JournalCell | field | click | 11 | public Clickable click |
| JournalView | property | Grid | 20 | public struct Grid |
| JournalView | field | Closed | 45 | public event Action Closed |
| JournalView | property | IsOpen | 46 | public bool IsOpen |
| JournalView | field | PerPage | 49 | public const int PerPage = JournalPages.PerPage |
| JournalView | property | Title | 91 | public Label Title |
| JournalView | property | CloseClick | 93 | public Clickable CloseClick |
| JournalView | property | PrevClick | 95 | public Clickable PrevClick |
| JournalView | property | NextClick | 96 | public Clickable NextClick |
| JournalView | property | Page | 98 | public int Page |
| JournalView | property | PageCount | 99 | public int PageCount |
| JournalView | property | BandTitle | 101 | public Label BandTitle |
| JournalView | property | GroupLabel | 103 | public Label GroupLabel |
| JournalView | property | PageTier | 104 | public Label PageTier |
| JournalView | property | PageLabel | 105 | public Label PageLabel |
| JournalView | method | LineText | 107 | public string LineText(int k) |
| JournalView | property | MaterialsCountText | 109 | public string MaterialsCountText |
| JournalView | method | ? | 110 | public IReadOnlyList<(int line, string id)> LineIcons |
| JournalView | property | SeedsClick | 112 | public Clickable SeedsClick |
| JournalView | property | SeedsTabShown | 113 | public bool SeedsTabShown |
| JournalView | property | SeedPage | 115 | public bool SeedPage |
| JournalView | property | SeedsListed | 116 | public IReadOnlyList<string> SeedsListed |
| JournalView | property | SeedIconsDrawn | 117 | public IEnumerable<string> SeedIconsDrawn |
| JournalView | method | Bind | 123 | public void Bind(ContentDb content) |
| JournalView | method | Open | 215 | public void Open(Journal book, Func<string, bool> openStarters = null, IReadOnlyList<string> planted = null) |
| JournalView | method | Close | 299 | public void Close() |
| JournalView | method | ShowMaterial | 312 | public Rect ShowMaterial(string id) |
| JournalView | method | CellRect | 319 | public Rect CellRect(int i) |
| JournalView | method | CellRect | 321 | public Rect CellRect(string id) |
| JournalView | property | IndexRect | 323 | public Rect IndexRect |
| JournalView | property | RecipesRect | 325 | public Rect RecipesRect |
| JournalView | property | HintsRect | 327 | public Rect HintsRect |
| JournalView.Layout | field | hintsRect | 32 | public Rect indexRect, recipesRect, hintsRect |
| JournalView.Layout | field | titleTopLong | 34 | public float titleTop, titleTopLong |
| JournalView.Layout | field | unknown | 36 | public Color hint, unknown |
| JournalView.Layout | field | bandSizeVi | 38 | public int bandSize, bandSizeVi |
| JournalView.Layout | field | iconSize | 40 | public int iconSize |
| JournalView.Layout | field | btnOff | 41 | public Color[] btnOn, btnOff |
| JournalView.Row | field | text | 82 | public readonly string text |
| JournalView.Row | ctor | Row | 83 | public Row(string text, Color color, List<(int at, string id)> icons = null) |
| PauseMenu | field | QuitConfirmed | 16 | public event Action QuitConfirmed |
| PauseMenu | field | SettingsChanged | 18 | public event Action SettingsChanged |
| PauseMenu | field | Closed | 20 | public event Action Opened, Closed |
| PauseMenu | field | CanOpen | 22 | public Func<bool> CanOpen |
| PauseMenu | field | RunCode | 24 | public Func<string> RunCode |
| PauseMenu | property | IsOpen | 26 | public bool IsOpen |
| PauseMenu | property | Confirming | 27 | public bool Confirming |
| PauseMenu | property | Layout | 32 | public struct Layout |
| PauseMenu | method | Bind | 43 | public void Bind(Settings playerSettings) |
| PauseMenu | method | Open | 89 | public bool Open() |
| PauseMenu | method | Close | 101 | public void Close() |
| PauseMenu | method | Toggle | 115 | public void Toggle() |
| RunOverView | property | Again | 13 | public bool Again |
| RunOverView | field | GoalsClicked | 15 | public event System.Action GoalsClicked |
| RunOverView | property | Timing | 19 | public struct Timing |
| RunOverView | method | Bind | 34 | public void Bind() |
| RunOverView | method | Pick | 64 | public void Pick(bool again) |
| RunOverView | property | DepthName | 67 | public Label DepthName |
| RunOverView | property | DepthValue | 69 | public Label DepthValue |
| RunOverView | method | ShowDepth | 75 | public void ShowDepth(bool won, int depth, int finalDepth) |
| RunOverView | method | ShowCode | 84 | public void ShowCode(string code) |
| RunOverView | method | EndingSeed | 91 | public static string EndingSeed(string madeSeed, ContentDb db) |
| RunOverView | method | ReactionsText | 94 | public static string ReactionsText(Journal journal, ContentDb db) |
| RunOverView | method | Show | 96 | public IEnumerator Show(bool won, RunState run, Journal journal, ContentDb db, System.Collections.Generic.IReadOnlyList<GoalReward> goals) |
| ScrollRows | method | Max | 13 | public static int Max(int rows, int pitch, int pad, int viewH) |
| ScrollRows | method | Clamp | 15 | public static int Clamp(int scroll, int max) |
| ScrollRows | method | Wheel | 18 | public static int Wheel(int scroll, float wheelY, int step, int max) |
| ScrollRows | method | ThumbH | 22 | public static int ThumbH(int track, int viewH, int content, int min) |
| ScrollRows | method | ThumbTop | 25 | public static int ThumbTop(int track, int thumb, int scroll, int max) |
| ScrollRows | method | Clip | 28 | public static bool Clip(float top, float h, float viewTop, float viewH, out float clipTop, out float clipH) |
| ScrollRows | method | Inside | 36 | public static bool Inside(float top, float h, float viewTop, float viewH) |
| ScrollDrag | property | Held | 46 | public bool Held |
| ScrollDrag | property | Dragging | 48 | public bool Dragging |
| ScrollDrag | method | Press | 51 | public void Press(float x, float y, int scroll) |
| ScrollDrag | method | Move | 54 | public int Move(float x, float y, int slop, int max, int current) |
| ScrollDrag | method | Release | 61 | public void Release() |
| TitleView | property | BeginPressed | 13 | public bool BeginPressed |
| TitleView | property | HowToPressed | 15 | public bool HowToPressed |
| TitleView | property | IntroPressed | 16 | public bool IntroPressed |
| TitleView | method | ClearBegin | 18 | public void ClearBegin() |
| TitleView | method | RequestBegin | 20 | public void RequestBegin() |
| TitleView | field | SettingsClosed | 21 | public event Action JournalClicked, GoalsClicked, ResetConfirmed, SettingsClosed |
| TitleView | property | Asking | 23 | public bool Asking |
| TitleView | method | Bind | 99 | public void Bind(Settings playerSettings, FxRefs effects) |
| TitleView | method | AskSkip | 187 | public void AskSkip(Action<bool> answer) |
| TitleView | method | AskWeekly | 195 | public void AskWeekly(string code, Action<bool> answer) |
| TitleView | method | AskResume | 203 | public void AskResume(int depth, Action<bool> answer) |
| TitleView | method | AskCheckpoint | 211 | public void AskCheckpoint(int depth, Action<bool> answer) |
| TitleView | property | PanelBox | 237 | public struct PanelBox |
| TitleView | method | StepSfx | 398 | public void StepSfx() |
| TitleView | method | StepMusic | 407 | public void StepMusic() |
| TitleView | property | Scroll | 419 | public int Scroll |
| TitleView | method | ScrollTo | 422 | public void ScrollTo(int offset) |
| TitleView | method | Open | 458 | public void Open(int known, int total, int goalsDone, int goals, int level = 1) |
| TitleView | method | Progress | 469 | public void Progress(int known, int total, int goalsDone, int goals, int level = 1) |
| TitleView | method | Close | 476 | public void Close() |
| TitleView.Layout | field | outlineSpread | 67 | public float centerX, logoY, logoRise, outlineSpread |
| TitleView.Layout | field | creditYVi | 69 | public float progressY, progressYVi, creditY, creditYVi |
| TitleView.Layout | field | cellOver | 71 | public Color resetRest, resetOver, cellRest, cellOver |
| TitleView.Layout | field | resetY | 73 | public float pitch, firstRow, dividerX, dividerW, dividerH, dividerY, resetY |
| TitleView.Layout | field | fillSize | 75 | public float labelX, labelDy, valueDy, valueDx, boxInset, boxSize, fillInset, fillSize |
| TitleView.Layout | field | pipStep | 78 | public float viewX, viewY, viewW, viewH, barX, barW, barMin, wheelStep, dragSlop, numberDx, pipStep |
| TitleView.Timing | field | glowSpeed | 84 | public float fadeIn, subDelay, subFade, glowBase, glowSwing, glowSpeed |
| TitleView.Timing | field | glow | 85 | public Color glow |
| TitleView.Timing | field | emberFall | 87 | public float emberRate, emberY, emberSize, emberFall |
| Tooltip | property | Size | 14 | public struct Size |
| Tooltip | method | Bind | 40 | public void Bind() |
| Tooltip | method | Show | 51 | public void Show(string heading, string text, Vector2 anchor, float clearance = 20, string rarity = null) |
| Tooltip | method | Hide | 78 | public void Hide() |
| Tooltip.Layout | field | tierDy | 24 | public float pad, titleDy, bodyDy, starsDy, tierDy |
| Tooltip.Layout | field | edgeMargin | 26 | public float tierGap, edgeMargin |
| Tooltip.Layout | field | border | 28 | public float border |
| Tooltip.Layout | field | longText | 30 | public int longText |
| UiButton | field | W | 9 | public const int W = 120, H = 26 |
| UiButton | property | ClickCue | 26 | public string ClickCue |
| UiButton | field | Clicked | 28 | public event Action Clicked |
| UiButton | property | Text | 30 | public Label Text |
| UiButton | property | Disabled | 32 | public bool Disabled |
| UiButton | method | Bind | 37 | public void Bind() |
| UiButton | method | Tick | 52 | public void Tick(float deltaTime) |
| UiButton.Look | field | disabledText | 18 | public Color disabledTint, overTint, disabledText |
| UiButton.Look | field | labelDown | 20 | public float labelUp, labelDown |
| ArtLibraryBuilder | method | Refresh | 19 | public static void Refresh() |
| ArtLibraryBuilder | method | RefreshBatch | 22 | public static void RefreshBatch() |
| ArtLibraryBuilder | method | RefreshLibrary | 25 | public static ArtLibrary RefreshLibrary() |
| AtlasBuilder | field | ArtDir | 29 | public const string ArtDir = "Assets/Art", AtlasDir = "Assets/Art/Atlases", LibraryPath = |
| AtlasBuilder | field | Padding | 30 | public const int Padding = 2, MaxSize = 2048, SheetGap = 2 |
| AtlasBuilder | field | DepthDir | 34 | public const string DepthDir = |
| AtlasBuilder | method | IsDepthArt | 37 | public static bool IsDepthArt(string assetPath) |
| AtlasBuilder | property | Animations | 41 | public static readonly string[] Animations = |
| AtlasBuilder | method | IsSpriteSheet | 44 | public static bool IsSpriteSheet(string assetPath) |
| AtlasBuilder | property | Standalone | 47 | public static readonly Dictionary<string, string> Standalone = new Dictionary<string, string> |
| AtlasBuilder | method | readonly | 56 | public static readonly (string name, string rule, Func<string, string, bool> match)[] Groups = |
| AtlasBuilder | method | BuildAll | 73 | public static string BuildAll() |
| AtlasBuilder | method | BuildBatch | 85 | public static void BuildBatch() |
| AtlasBuilder | method | PackAndReport | 93 | public static string PackAndReport() |
| AtlasBuilder | method | PackBatch | 114 | public static void PackBatch() |
| AtlasBuilder | method | BuildSpriteSheets | 131 | public static string BuildSpriteSheets() |
| AtlasBuilder | method | Assign | 290 | public static Dictionary<string, List<string>> Assign() |
| AtlasBuilder | method | BuildAtlases | 312 | public static string BuildAtlases() |
| BalanceReports | method | Run | 23 | public static int Run(string report, TextWriter output) |
| BalanceReports | method | RunBatch | 46 | public static void RunBatch() |
| CheckSprites | method | Check | 9 | public static void Check() |
| ContentDatabaseEditor | method | OnInspectorGUI | 14 | public override void OnInspectorGUI() |
| MaterialDefinitionEditor | method | OnInspectorGUI | 34 | public override void OnInspectorGUI() |
| FixCandleImport | method | Fix | 7 | public static void Fix() |
| FlipbookImporter | field | Dir | 16 | public const string Dir = |
| FlipbookImporter | method | Import | 27 | public static string Import() |
| FontBuilder | method | BuildBatch | 15 | public static void BuildBatch() |
| FontBuilder | method | Build | 18 | public static string Build() |
| IntroSceneTool | method | Run | 22 | public static void Run() |
| JournalPrefabTool | method | Rewire | 25 | public static void Rewire() |
| JournalPrefabTool | method | AddSeedsButton | 90 | public static void AddSeedsButton() |
| JournalPrefabTool | method | Run | 111 | public static void Run() |
| LayoutData | field | h | 13 | public int w, h |
| LayoutData | field | tiles | 14 | public TileData[] tiles |
| LayoutData | field | placed | 15 | public RectData[] placed |
| LayoutData | field | candles | 16 | public PointData[] candles |
| LayoutData | method | Placed | 19 | public RectData Placed(string name) |
| LayoutData | field | Path | 25 | public const string Path = |
| RunManagerEditor | method | RequiresConstantRepaint | 12 | public override bool RequiresConstantRepaint() |
| RunManagerEditor | method | OnInspectorGUI | 14 | public override void OnInspectorGUI() |
| ProgressManagerEditor | method | RequiresConstantRepaint | 37 | public override bool RequiresConstantRepaint() |
| ProgressManagerEditor | method | OnInspectorGUI | 39 | public override void OnInspectorGUI() |
| ManagerSceneMigration | method | Run | 20 | public static void Run() |
| ManagerSceneMigration | method | RunBatch | 28 | public static void RunBatch() |
| ManagerSceneMigration | method | Apply | 34 | public static void Apply(Scene scene) |
| RarityStarsTool | method | Run | 20 | public static void Run() |
| SettingsScrollTool | method | Run | 20 | public static void Run() |
| SettingsScrollTool | method | Shots | 143 | public static void Shots() |
| ContentAssets | field | Root | 7 | public const string Root = "Assets/Content", DatabasePath = Root + "/ContentDatabase.asset", RulesPath = Root + |
| ContentAssets | method | Database | 10 | public static ContentDatabase Database() |
| ContentAssets | method | Data | 18 | public static ContentData Data() |
| ContentSnapshot | property | FilePath | 12 | public static string FilePath |
| ContentSnapshot | method | Text | 15 | public static string Text() |
| ContentSnapshot | method | Write | 18 | public static void Write() |
| ContentSnapshot | method | RunBatch | 26 | public static void RunBatch() |
| EditorGlobals | method | Inject | 13 | public static void Inject() |
| JournalShots | method | Run | 18 | public static void Run() |
| JournalShots | method | Recipes | 61 | public static void Recipes() |
| JournalShots | method | Seeds | 113 | public static void Seeds() |
| Reserialize | method | All | 14 | public static void All() |
| SfxLibraryBuilder | method | Build | 32 | public static void Build() |
| SfxLibraryBuilder | method | Import | 87 | public static AudioClip Import(string path, int quality, float rate, bool alwaysCompressed) |
| StarShots | method | Run | 24 | public static void Run() |
| ViewCapture | method | Render | 15 | public static Texture2D Render(GameObject root, params string[] keepHidden) |
| ViewCapture | method | RenderAsShown | 64 | public static Texture2D RenderAsShown(GameObject root) |
| ViewCapture | method | Save | 73 | public static void Save(Texture2D tex, string path) |
| ViewCapture | method | Load | 80 | public static Texture2D Load(string path) |
| ViewCapture | method | Differ | 89 | public static float Differ(Texture2D a, Texture2D b) |
| Sim | method | With | 11 | public static Unlocks With(ContentDb db, bool starters, bool catalysts) |
| Sim | method | Autoplay | 21 | public static RunState Autoplay(ContentDb db, int seed, RunOptions options) |
| Sim | method | Line | 30 | public static string Line(ContentDb db, string label, Func<int, RunOptions> options, int seeds) |
| Sim | method | RandomPlay | 44 | public static RunState RandomPlay(ContentDb db, int seed, RunOptions options) |
| Sim | method | Play | 430 | public static Career Play(ContentDb db, bool admin, int player, int runs, bool aspects = true, bool events = true, List<string> log = null, int logFrom = 0, int taughtTier = 0, bool random = false, bo |
| Sim | method | Pct | 495 | public static string Pct(double x) |
| Sim | method | Describe | 497 | public static void Describe(string role, List<Career> careers, int runs, Action<string> w, int finalDepth) |
| Sim | method | Autoplay | 541 | public static RunState Autoplay(ContentDb db, int seed, List<string> log = null, RunStats stats = null) |
| Sim | method | RandomPlay | 599 | public static RunState RandomPlay(ContentDb db, int seed) |
| Sim | method | FullJournal | 621 | public static Journal FullJournal(ContentDb db) |
| Newcomer | ctor | Newcomer | 89 | public Newcomer(ContentDb truth, Journal journal, bool casual = false) |
| Newcomer | method | List | 143 | public readonly List<(string a, string b)> targets = new List<(string, string)>() |
| Newcomer | property | TriedCount | 144 | public int TriedCount |
| Newcomer | property | ColdCount | 145 | public int ColdCount |
| Newcomer | method | Status | 146 | public string Status(string a, string b) |
| Newcomer | method | CanMakeNow | 147 | public bool CanMakeNow(string m) |
| Newcomer | method | Decide | 190 | public bool Decide(RunState run) |
| Newcomer | method | DecideCasual | 219 | public bool DecideCasual(RunState run, Random rng) |
| Newcomer | method | Learn | 405 | public void Learn(IgniteOutcome outcome, BenchRules rules) |
| Career | field | FirstWin | 423 | public int FirstWin = -1 |
| Career | field | Won | 424 | public readonly List<bool> Won = new List<bool>() |
| Career | field | Depth | 425 | public readonly List<int> Depth = new List<int>(), Journal = new List<int>(), Goals = new List<int>(), Unlocked = new List<int>() |
| Career | field | Stuck | 426 | public int Stuck |
| Career | field | Knows | 427 | public string Knows = |
| RunStats | field | BySize | 533 | public readonly int[] BySize = new int[ContentDb.MaxItems + 1] |
| RunStats | field | FirstTrialClears | 534 | public int Ignites, LongestChain, Sputters, FirstTrialClears |
| RunStats | field | UltimateByCombo | 535 | public bool UltimateByCombo |
| RunStats | field | ComboMade | 536 | public readonly HashSet<string> ComboMade = new HashSet<string>() |
| RunStats | field | Combos | 537 | public readonly Dictionary<string, int> Combos = new Dictionary<string, int>() |
| RunStats | field | ClearedIn | 538 | public readonly List<string> ClearedIn = new List<string>() |
| SpriteImportRules | method | GetVersion | 14 | public override uint GetVersion() |
| SpriteImportRules | method | IsSoftDepthArt | 17 | public static bool IsSoftDepthArt(string assetPath) |
| SpriteImportRules | method | IsDepthFog | 25 | public static bool IsDepthFog(string assetPath) |
| TutorialSequenceEditor | method | OnInspectorGUI | 17 | public override void OnInspectorGUI() |
| WebBuild | field | Output | 12 | public const string Output = "Build/web", DevOutput = |
| WebBuild | method | Build | 15 | public static void Build() |
| WebBuild | method | BuildQuick | 19 | public static void BuildQuick() |
| WebBuild | method | BuildDev | 26 | public static void BuildDev() |
| CatalystSwapTests | method | ClearedDepth_EverySlotHeld_StillOffersCatalystsNotHeld | 63 | public void ClearedDepth_EverySlotHeld_StillOffersCatalystsNotHeld() |
| CatalystSwapTests | method | ChooseCatalyst_SwapNamingAHeldOne_PutsTheNewOneInThatSlot | 73 | public void ChooseCatalyst_SwapNamingAHeldOne_PutsTheNewOneInThatSlot() |
| CatalystSwapTests | method | ChooseCatalyst_SkipWithEverySlotHeld_KeepsTheCatalystsAndDescends | 87 | public void ChooseCatalyst_SkipWithEverySlotHeld_KeepsTheCatalystsAndDescends() |
| CatalystSwapTests | method | ChooseCatalyst_EverySlotHeldAndNoDrop_Throws | 100 | public void ChooseCatalyst_EverySlotHeldAndNoDrop_Throws() |
| CatalystSwapTests | method | ChooseCatalyst_DropNotHeld_Throws | 110 | public void ChooseCatalyst_DropNotHeld_Throws() |
| CatalystSwapTests | method | ChooseCatalyst_DropWithASlotFree_Throws | 119 | public void ChooseCatalyst_DropWithASlotFree_Throws() |
| CatalystSwapTests | method | RunSave_ARunWithASwap_ReplaysToTheSameCatalysts | 130 | public void RunSave_ARunWithASwap_ReplaysToTheSameCatalysts() |
| CatalystSwapTests | method | CatalystGift_EverySlotHeld_OffersTheGiftAsASwap | 146 | public void CatalystGift_EverySlotHeld_OffersTheGiftAsASwap() |
| CatalystSwapTests | method | ChooseCatalyst_GiftSwapped_ReplacesTheDroppedOneAndOpensTheBench | 160 | public void ChooseCatalyst_GiftSwapped_ReplacesTheDroppedOneAndOpensTheBench() |
| CatalystSwapTests | method | ChooseCatalyst_GiftDeclined_KeepsTheCatalystsAndOpensTheBench | 177 | public void ChooseCatalyst_GiftDeclined_KeepsTheCatalystsAndOpensTheBench() |
| CatalystSwapTests | method | RunSave_AGiftSwap_ReplaysToTheSameCatalysts | 192 | public void RunSave_AGiftSwap_ReplaysToTheSameCatalysts() |
| ContentAssetTests | method | Definitions_EveryAsset_IsNamedAfterItsId | 10 | public void Definitions_EveryAsset_IsNamedAfterItsId() |
| ContentDatabaseTests | method | ToContentData_TinyDatabase_BuildsAValidContentDb | 37 | public void ToContentData_TinyDatabase_BuildsAValidContentDb() |
| ContentDatabaseTests | method | ToContentData_Material_WritesTheStringsTheRulesRead | 53 | public void ToContentData_Material_WritesTheStringsTheRulesRead() |
| ContentDatabaseTests | method | ToContentData_MaterialWithoutGlow_WritesAnEmptyGlowString | 65 | public void ToContentData_MaterialWithoutGlow_WritesAnEmptyGlowString() |
| ContentDatabaseTests | method | ToContentData_NoRarityWeights_IsNullSoTheDrawStaysUniform | 78 | public void ToContentData_NoRarityWeights_IsNullSoTheDrawStaysUniform() |
| ContentDatabaseTests | method | ToContentData_RecipeWithAMissingItem_IsRejectedByContentDb | 90 | public void ToContentData_RecipeWithAMissingItem_IsRejectedByContentDb() |
| ContentDatabaseTests | method | ToContentData_CalledTwice_ReturnsIndependentCopies | 102 | public void ToContentData_CalledTwice_ReturnsIndependentCopies() |
| ContentEnumTests | method | CatalystEffect_Names_EqualEffectsAll | 14 | public void CatalystEffect_Names_EqualEffectsAll() |
| ContentEnumTests | method | AspectEffect_Names_EqualAspectEffectsAll | 25 | public void AspectEffect_Names_EqualAspectEffectsAll() |
| ContentEnumTests | method | EventOp_Names_EqualOpsAll | 36 | public void EventOp_Names_EqualOpsAll() |
| ContentEnumTests | method | EventKind_Names_EqualOpsTypes | 47 | public void EventKind_Names_EqualOpsTypes() |
| ContentEnumTests | method | EventNeed_NamesAfterNone_EqualOpsNeeds | 58 | public void EventNeed_NamesAfterNone_EqualOpsNeeds() |
| ContentEnumTests | method | RarityId_NamesAfterUnset_EqualRaritiesAll | 69 | public void RarityId_NamesAfterUnset_EqualRaritiesAll() |
| ContentEnumTests | method | KindOrNone_NamesAfterNone_EqualKind | 80 | public void KindOrNone_NamesAfterNone_EqualKind() |
| ContentEnumTests | method | AspectScopeAndGroup_Names_AreTheStringsTheRulesCompare | 91 | public void AspectScopeAndGroup_Names_AreTheStringsTheRulesCompare() |
| ContentEnumTests | method | GoalStat_EveryValue_MapsToItsStatId | 105 | public void GoalStat_EveryValue_MapsToItsStatId() |
| ContentEnumTests | method | ContentNames_NoneValues_WriteEmptyStrings | 117 | public void ContentNames_NoneValues_WriteEmptyStrings() |
| ContentSnapshotTests | method | Snapshot_File_EqualsTheAssets | 10 | public void Snapshot_File_EqualsTheAssets() |
| ContentTests | method | EventTexts_OfEveryEvent_FitTheEventWindow | 341 | public void EventTexts_OfEveryEvent_FitTheEventWindow() |
| ContentTests | method | LoreEvents_DoNothing_AndTellTheStoryInOrder | 353 | public void LoreEvents_DoNothing_AndTellTheStoryInOrder() |
| ContentValidationTests | method | Check_TheGamesContent_IsValid | 9 | public void Check_TheGamesContent_IsValid() |
| ContentValidationTests | method | Check_NoRules_SaysSo | 20 | public void Check_NoRules_SaysSo() |
| EventCadenceTests | method | Clear | 33 | internal static void Clear(RunState r) |
| EventCadenceTests | method | EventEveryFive_HeavyNoEventWeight_EventAtEachFifthDepthOnly | 66 | public void EventEveryFive_HeavyNoEventWeight_EventAtEachFifthDepthOnly() |
| EventCadenceTests | method | EventEveryZeroOrOne_NoEventWeightZero_EventAtEveryDepthAsBefore | 78 | public void EventEveryZeroOrOne_NoEventWeightZero_EventAtEveryDepthAsBefore(int every) |
| EventCadenceTests | method | EventEveryFive_LastLoreDrawnAgain_StillMeetsAnotherEvent | 89 | public void EventEveryFive_LastLoreDrawnAgain_StillMeetsAnotherEvent() |
| EventCadenceTests | method | ForceEvent_EventEveryFive_StillMeetsItAtTheDepthAsked | 101 | public void ForceEvent_EventEveryFive_StillMeetsItAtTheDepthAsked() |
| EventCadenceTests | method | EventEvery_Negative_Throws | 112 | public void EventEvery_Negative_Throws() |
| EventCadenceTests | method | ShippedContent_SameSeedTwice_MeetsTheSameEventsAtFifthDepthsOnly | 121 | public void ShippedContent_SameSeedTwice_MeetsTheSameEventsAtFifthDepthsOnly() |
| TestLang | method | Text | 12 | public static string Text(string code) |
| LoreTests | method | TheLastLoreEvent_WhenRemembered_IsNotDrawn | 51 | public void TheLastLoreEvent_WhenRemembered_IsNotDrawn() |
| LoreTests | method | WithoutALastLore_OverManySeeds_EveryLoreEventCanCome | 64 | public void WithoutALastLore_OverManySeeds_EveryLoreEventCanCome() |
| LoreTests | method | ALastLore_ThatIsNotALoreEvent_ChangesNothing | 73 | public void ALastLore_ThatIsNotALoreEvent_ChangesNothing() |
| LoreTests | method | InARun_ALoreEvent_IsNotShownTwiceInARow | 86 | public void InARun_ALoreEvent_IsNotShownTwiceInARow() |
| LoreTests | method | AnotherLoreEvent_InBetween_LetsTheFirstComeBack | 99 | public void AnotherLoreEvent_InBetween_LetsTheFirstComeBack() |
| LoreTests | method | ANonLoreEvent_InBetween_DoesNotLetItComeBack | 117 | public void ANonLoreEvent_InBetween_DoesNotLetItComeBack() |
| LoreTests | method | SkippingALoreEvent_WhenPlayedWithAndWithoutIt_IsBalanceNeutral | 156 | public void SkippingALoreEvent_WhenPlayedWithAndWithoutIt_IsBalanceNeutral() |
| LoreTests | method | Profile_WhenShownLoreBoonAndNullEvents_RemembersOnlyLoreEvents | 188 | public void Profile_WhenShownLoreBoonAndNullEvents_RemembersOnlyLoreEvents() |
| LoreTests | method | Profile_LastLore_IsSaved_AndDroppedWhenNoLongerALoreEvent | 200 | public void Profile_LastLore_IsSaved_AndDroppedWhenNoLongerALoreEvent() |
| RarityFloorTests | method | Strict_RecipesThatKeepTheFloor_Validate | 46 | public void Strict_RecipesThatKeepTheFloor_Validate() |
| RarityFloorTests | method | Strict_LegendaryFromAnUncommon_Throws | 55 | public void Strict_LegendaryFromAnUncommon_Throws() |
| RarityFloorTests | method | NoStarterRow_LegendaryFromAStarter_Throws | 62 | public void NoStarterRow_LegendaryFromAStarter_Throws() |
| RarityFloorTests | method | Strict_MythicWithoutALegendary_Throws | 71 | public void Strict_MythicWithoutALegendary_Throws() |
| RarityFloorTests | method | Strict_MythicFromARare_Throws | 78 | public void Strict_MythicFromARare_Throws() |
| RarityFloorTests | method | Strict_WorldSeedFromTwoMythics_Throws | 85 | public void Strict_WorldSeedFromTwoMythics_Throws() |
| RarityFloorTests | method | FloorRow_UnknownRarity_Throws | 92 | public void FloorRow_UnknownRarity_Throws() |
| RarityFloorTests | method | FloorBreaks_StrictTableOnPermissiveContent_ListsEachRecipeThatBreaksIt | 99 | public void FloorBreaks_StrictTableOnPermissiveContent_ListsEachRecipeThatBreaksIt() |
| RarityFloorTests | method | Shipped_RarityFloor_HasThePermissiveRowsTheContentPasses | 112 | public void Shipped_RarityFloor_HasThePermissiveRowsTheContentPasses() |
| RarityTests | method | NoField_Equals_AllEqualWeights_Equals_Today | 47 | public void NoField_Equals_AllEqualWeights_Equals_Today() |
| RarityTests | method | Offer_IsDeterministicPerSeed_AndStaysDistinct | 63 | public void Offer_IsDeterministicPerSeed_AndStaysDistinct() |
| RarityTests | method | Offer_HeavierRarityWeight_FavoursThatRarity | 78 | public void Offer_HeavierRarityWeight_FavoursThatRarity() |
| RarityTests | method | Offer_ZeroWeights_ExcludeARarityWhileOthersRemain | 98 | public void Offer_ZeroWeights_ExcludeARarityWhileOthersRemain() |
| RarityTests | method | FirstOffer_AnyWeights_IsUntouched | 113 | public void FirstOffer_AnyWeights_IsUntouched() |
| RarityTests | method | Gift_NoField_Equals_Uniform_Today | 155 | public void Gift_NoField_Equals_Uniform_Today() |
| RarityTests | method | Gift_FollowsTheWeights_AndIsDeterministic | 166 | public void Gift_FollowsTheWeights_AndIsDeterministic() |
| RarityTests | method | Validation_BadWeights_AreRejected | 185 | public void Validation_BadWeights_AreRejected() |
| RarityTests | method | RealContent_RarityWeights_AbsentIsUniformOrPresentIsValid | 203 | public void RealContent_RarityWeights_AbsentIsUniformOrPresentIsValid() |
| RarityTests | method | Rarities_All_HasSevenEntries | 226 | public void Rarities_All_HasSevenEntries() |
| RarityTests | method | RarityOf_Tier_FollowsTheTable | 244 | public void RarityOf_Tier_FollowsTheTable(int tier, string want) |
| RarityTests | method | RarityOf_TierOutsideZeroToTwelve_Throws | 247 | public void RarityOf_TierOutsideZeroToTwelve_Throws(int tier) |
| RarityTests | method | RarityOf_Starter_IsEmptyWhateverTheTier | 250 | public void RarityOf_Starter_IsEmptyWhateverTheTier() |
| RarityTests | method | Constructor_TierZeroMaterials_AreFlaggedAsStarters | 262 | public void Constructor_TierZeroMaterials_AreFlaggedAsStarters() |
| RarityTests | method | Validation_StarterAboveTierZero_IsRejected | 276 | public void Validation_StarterAboveTierZero_IsRejected() |
| RarityTests | method | Validation_UnlockedStarterWithARarity_IsRejected | 286 | public void Validation_UnlockedStarterWithARarity_IsRejected() |
| RarityTests | method | Validation_TierOutsideZeroToTwelve_IsRejected | 296 | public void Validation_TierOutsideZeroToTwelve_IsRejected() |
| RarityTests | method | Validation_WorldSeedTier_OnlyTwelveIsWorldSeed | 308 | public void Validation_WorldSeedTier_OnlyTwelveIsWorldSeed() |
| RarityTests | method | RealContent_TierZeroAndStarterFlag_GoTogether | 322 | public void RealContent_TierZeroAndStarterFlag_GoTogether() |
| RarityTests | method | RealContent_ThreeWorldSeeds_AtTierTwelve_EachMadeByExactlyOneRecipe | 333 | public void RealContent_ThreeWorldSeeds_AtTierTwelve_EachMadeByExactlyOneRecipe() |
| RoleSimTests | method | Expert_Over100Seeds_ReachesDepthTenInTheOwnersBand | 34 | public void Expert_Over100Seeds_ReachesDepthTenInTheOwnersBand(bool fullProfile) |
| RulesTests | method | Rules_ShippedContent_HasTodaysValues | 11 | public void Rules_ShippedContent_HasTodaysValues() |
| RulesTests | method | FinalDepth_ShippedContent_IsOneHundred | 38 | public void FinalDepth_ShippedContent_IsOneHundred() |
| RulesTests | method | Constructor_SeedAspectWithoutAmount_Throws | 65 | public void Constructor_SeedAspectWithoutAmount_Throws() |
| RulesTests | method | Constructor_HeatTileEffectWithoutAmount_Throws | 73 | public void Constructor_HeatTileEffectWithoutAmount_Throws() |
| RulesTests | method | Constructor_AspectDepthOutsideTheRun_Throws | 118 | public void Constructor_AspectDepthOutsideTheRun_Throws() |
| RulesTests | method | Constructor_HandBaseBelowHandMin_Throws | 126 | public void Constructor_HandBaseBelowHandMin_Throws() |
| RulesTests | method | Constructor_DepthTargetsNotOneFewerThanDepths_Throws | 134 | public void Constructor_DepthTargetsNotOneFewerThanDepths_Throws() |
| RulesTests | method | RulesData_RunBasedPlay_HasNoCheckpointDepths | 142 | public void RulesData_RunBasedPlay_HasNoCheckpointDepths() |
| RulesTests | method | Constructor_NoCatalystSlot_Throws | 152 | public void Constructor_NoCatalystSlot_Throws() |
| RulesTests | method | Constructor_ShortTargetsWithGrowthOfOneOrLess_Throws | 160 | public void Constructor_ShortTargetsWithGrowthOfOneOrLess_Throws() |
| RulesTests | method | Constructor_MoreTargetsThanDepthsBeforeTheLast_Throws | 168 | public void Constructor_MoreTargetsThanDepthsBeforeTheLast_Throws() |
| RulesTests | method | TargetFor_PastTheListedTargets_GrowsByTargetGrowthEachDepth | 187 | public void TargetFor_PastTheListedTargets_GrowsByTargetGrowthEachDepth() |
| RulesTests | method | TargetFor_GrowthThatWouldOverflow_SaturatesAndNeverFalls | 200 | public void TargetFor_GrowthThatWouldOverflow_SaturatesAndNeverFalls() |
| RulesTests | method | TrialsLeft_TrialsSix_StartsDepthOneWithSix | 237 | public void TrialsLeft_TrialsSix_StartsDepthOneWithSix() |
| RulesTests | method | BasePotency_TableDoubled_IsDoubled | 250 | public void BasePotency_TableDoubled_IsDoubled() |
| RulesTests | method | Phase_AspectDepthsTwo_OffersAspectsAtDepthTwoOnly | 263 | public void Phase_AspectDepthsTwo_OffersAspectsAtDepthTwoOnly() |
| RunInvariantsTests | method | Score_AnyStackOfCatalystsAndTileMultipliers_StaysInRange | 22 | public void Score_AnyStackOfCatalystsAndTileMultipliers_StaysInRange() |
| RunInvariantsTests | method | Resolve_AnyBenchAndAnyStack_EndsAndMakesNothingFromNothing | 42 | public void Resolve_AnyBenchAndAnyStack_EndsAndMakesNothingFromNothing() |
| RunInvariantsTests | method | Run_RandomPlayerEveryUnlock_KeepsEveryHardRuleAndEnds | 65 | public void Run_RandomPlayerEveryUnlock_KeepsEveryHardRuleAndEnds() |
| RunInvariantsTests | method | Run_RandomPlayerFreshProfile_KeepsEveryHardRuleAndEnds | 81 | public void Run_RandomPlayerFreshProfile_KeepsEveryHardRuleAndEnds() |
| RunInvariantsTests | method | Run_SameSeedAndSameChoices_IsTheSameRun | 95 | public void Run_SameSeedAndSameChoices_IsTheSameRun() |
| RunInvariantsTests | method | Run_SameSeedEmptyOrFullJournal_DrawsTheSameRun | 110 | public void Run_SameSeedEmptyOrFullJournal_DrawsTheSameRun() |
| RunInvariantsTests | method | Run_ScriptedPlayerEveryUnlock_KeepsEveryHardRule | 133 | public void Run_ScriptedPlayerEveryUnlock_KeepsEveryHardRule() |
| RunInvariantsTests | method | Targets_TheShippedContent_RiseEveryDepthAndStayInsideALong | 156 | public void Targets_TheShippedContent_RiseEveryDepthAndStayInsideALong() |
| RunSaveTests | method | Restore_AtEveryMoveOfARandomRun_IsTheSameRun | 24 | public void Restore_AtEveryMoveOfARandomRun_IsTheSameRun() |
| RunSaveTests | method | Restore_ThenPlayOn_GoesExactlyAsTheRunWouldHave | 47 | public void Restore_ThenPlayOn_GoesExactlyAsTheRunWouldHave() |
| RunSaveTests | method | Restore_TheRestoredRun_LearnsIntoTheJournalItIsGiven | 63 | public void Restore_TheRestoredRun_LearnsIntoTheJournalItIsGiven() |
| RunSaveTests | method | Capture_ThroughJson_RestoresTheSameRun | 78 | public void Capture_ThroughJson_RestoresTheSameRun() |
| RunSaveTests | method | Restore_AMoveTheContentNoLongerAllows_ReturnsNullWithAReason | 97 | public void Restore_AMoveTheContentNoLongerAllows_ReturnsNullWithAReason() |
| RunSaveTests | method | Restore_ASaveOfAnotherVersion_ReturnsNull | 112 | public void Restore_ASaveOfAnotherVersion_ReturnsNull() |
| RunStateTests | method | MakingAnyWorldSeed_AtDepthOne_WinsTheRun | 340 | public void MakingAnyWorldSeed_AtDepthOne_WinsTheRun(string first, string second) |
| RunStateTests | method | RunState_MadeSeed_IsTheWorldSeedThatEndedTheRun | 358 | public void RunState_MadeSeed_IsTheWorldSeedThatEndedTheRun(string first, string second, string seed) |
| RunStateTests | method | Profile_FirstWinBySeed_PlantsItOnce_AndUnlocksThePage | 373 | public void Profile_FirstWinBySeed_PlantsItOnce_AndUnlocksThePage(string first, string second, string seed) |
| SeedCodeTests | method | Encode_ThenDecode_GivesTheSeedAndTheUnlocksBack | 26 | public void Encode_ThenDecode_GivesTheSeedAndTheUnlocksBack() |
| SeedCodeTests | method | Encode_AnyRun_IsGroupsOfFourFromTheAlphabet | 46 | public void Encode_AnyRun_IsGroupsOfFourFromTheAlphabet() |
| SeedCodeTests | method | TryDecode_AnyOneCharacterChanged_IsRefused | 59 | public void TryDecode_AnyOneCharacterChanged_IsRefused() |
| SeedCodeTests | method | TryDecode_LowerCaseLookAlikesAndSpaces_IsTheSameCode | 79 | public void TryDecode_LowerCaseLookAlikesAndSpaces_IsTheSameCode() |
| SeedCodeTests | method | TryDecode_NotACode_IsRefused | 96 | public void TryDecode_NotACode_IsRefused() |
| SeedCodeTests | method | TryDecode_ACodeOfOtherContent_IsRefused | 108 | public void TryDecode_ACodeOfOtherContent_IsRefused() |
| SeedCodeTests | method | Of_ARunPlayedAgainFromItsCode_IsTheSameRun | 120 | public void Of_ARunPlayedAgainFromItsCode_IsTheSameRun() |
| SeedCodeTests | method | FromUrl_PageAddress_GivesTheSeedParameter | 172 | public void FromUrl_PageAddress_GivesTheSeedParameter(string url, string expected) |
| SettingsTests | method | New_NoArguments_HasDefaultValues | 9 | public void New_NoArguments_HasDefaultValues() |
| SettingsTests | method | New_NoArguments_SwayIsOn | 20 | public void New_NoArguments_SwayIsOn() |
| SettingsTests | method | ToJson_ThenFromJson_RoundTripsSwayOff | 26 | public void ToJson_ThenFromJson_RoundTripsSwayOff() |
| SettingsTests | method | Effects_OnByDefault_RoundTripsOffAndOldSavesKeepThemOn | 34 | public void Effects_OnByDefault_RoundTripsOffAndOldSavesKeepThemOn() |
| SettingsTests | method | FromJson_EffectsAsNumber_IsUnreadable_GivesDefaults | 49 | public void FromJson_EffectsAsNumber_IsUnreadable_GivesDefaults() |
| SettingsTests | method | DevMode_IsOffByDefault_AndRoundTrips | 59 | public void DevMode_IsOffByDefault_AndRoundTrips() |
| SettingsTests | method | FromJson_DevModeAsNumber_IsUnreadable_GivesDefaults | 67 | public void FromJson_DevModeAsNumber_IsUnreadable_GivesDefaults() |
| SettingsTests | method | FromJson_OldSettingsWithoutSway_KeepsSwayOn | 74 | public void FromJson_OldSettingsWithoutSway_KeepsSwayOn() |
| SettingsTests | method | FromJson_SwayAsNumber_GivesDefaults | 82 | public void FromJson_SwayAsNumber_GivesDefaults() |
| SettingsTests | method | ToJson_ThenFromJson_RoundTripsValues | 88 | public void ToJson_ThenFromJson_RoundTripsValues() |
| SettingsTests | method | FromJson_JsonUtilityAndSystemTextJsonShape_ReadsFields | 100 | public void FromJson_JsonUtilityAndSystemTextJsonShape_ReadsFields() |
| SettingsTests | method | FromJson_BrokenJson_GivesDefaults | 116 | public void FromJson_BrokenJson_GivesDefaults(string json) |
| SettingsTests | method | FromJson_MissingFields_KeepDefaults | 126 | public void FromJson_MissingFields_KeepDefaults() |
| SettingsTests | method | FromJson_OutOfRangeValues_ClampsVolumesAndLanguage | 135 | public void FromJson_OutOfRangeValues_ClampsVolumesAndLanguage() |
| SettingsTests | method | RoundTrip_LanguageWithEscapes_Survives | 150 | public void RoundTrip_LanguageWithEscapes_Survives() |
| TestContent | method | Load | 8 | public static ContentData Load() |
| TestContent | method | Tiny | 11 | public static ContentData Tiny() |
| TestContent | method | Combo | 33 | public static ContentData Combo(int zMin = 15) |
| TestContent | field | Today | 59 | public static readonly RulesData Today = Rules() |
| TestContent | field | FinalDepth | 61 | public const int FinalDepth = 5 |
| TestContent | method | Rules | 64 | public static RulesData Rules() |
| TestContent | method | TakeAny | 72 | public static void TakeAny(RunState run, Rng rng) |
| TestContent | method | Mat | 82 | public static MaterialData Mat(string id, string kind, int tier, int reactivity = 5) |
| TestContent | method | Rec | 84 | public static RecipeData Rec(string a, string b, string r) |
| TestContent | method | Rec | 85 | public static RecipeData Rec(string[] items, int min, string r) |
| TestContent | method | Cat | 86 | public static CatalystData Cat(string effect, string kind = "", float amount = 0) |
| TierThresholdTests | method | GiveDiscoveryEvent_AfterRetier_DrawsFromTheMaterialsOfItsOldTierRange | 56 | public void GiveDiscoveryEvent_AfterRetier_DrawsFromTheMaterialsOfItsOldTierRange(string eventId, int oldLo, int oldHi) |
| TimedAspectTests | method | TempAspect_FromAnEventAtDepthTwo_LastsTwoDepthsCountingThatOne | 47 | public void TempAspect_FromAnEventAtDepthTwo_LastsTwoDepthsCountingThatOne() |
| TimedAspectTests | method | TempAspect_SameAspectAlreadyHeld_PlacesNoCopy | 69 | public void TempAspect_SameAspectAlreadyHeld_PlacesNoCopy() |
| TimedAspectTests | method | TempAspect_Cold_NeverShutsTheCentre | 83 | public void TempAspect_Cold_NeverShutsTheCentre() |
| TimedAspectTests | method | TempAspect_Cold_AddsTheTrialATakenColdTileAdds | 101 | public void TempAspect_Cold_AddsTheTrialATakenColdTileAdds() |
| TimedAspectTests | method | TempAspect_TenTileAspectsAtOnce_PlacesNineOnDistinctTilesAndNoTenth | 113 | public void TempAspect_TenTileAspectsAtOnce_PlacesNineOnDistinctTilesAndNoTenth() |
| TimedAspectTests | method | RunSave_ARunWithATimedAspect_ReplaysToTheSameAspects | 126 | public void RunSave_ARunWithATimedAspect_ReplaysToTheSameAspects() |
| TimedAspectTests | method | TempAspect_UnknownAspect_Throws | 143 | public void TempAspect_UnknownAspect_Throws() |
| TimedAspectTests | method | TempAspect_NoDepths_Throws | 152 | public void TempAspect_NoDepths_Throws() |
| TimedCatalystTests | method | TimedCatalyst_TakenAfterDepthOne_LastsItsDepthsThenIsRemoved | 48 | public void TimedCatalyst_TakenAfterDepthOne_LastsItsDepthsThenIsRemoved() |
| TimedCatalystTests | method | CatalystDepthsLeft_WholeRunCatalyst_IsZero | 67 | public void CatalystDepthsLeft_WholeRunCatalyst_IsZero() |
| TimedCatalystTests | method | TimedCatalyst_Expired_FreesItsSlotForATakeWithoutADrop | 78 | public void TimedCatalyst_Expired_FreesItsSlotForATakeWithoutADrop() |
| TimedCatalystTests | method | TimedGift_FromAnEvent_CountsTheEventDepth | 94 | public void TimedGift_FromAnEvent_CountsTheEventDepth() |
| TimedCatalystTests | method | CatalystUpgrade_TimedCatalystHeld_IsNotOffered | 109 | public void CatalystUpgrade_TimedCatalystHeld_IsNotOffered() |
| TimedCatalystTests | method | CatalystUpgrade_OnlyATimedOneAbove_IsNotOffered | 124 | public void CatalystUpgrade_OnlyATimedOneAbove_IsNotOffered() |
| TimedCatalystTests | method | AutoPlayer_TimedAndWholeRunCardOfOneEffect_TakesTheWholeRunOne | 139 | public void AutoPlayer_TimedAndWholeRunCardOfOneEffect_TakesTheWholeRunOne() |
| TimedCatalystTests | method | Depths_Negative_Throws | 155 | public void Depths_Negative_Throws() |
| TimedCatalystTests | method | RunSave_PastATimedCatalystsEnd_ReplaysToTheSameRun | 164 | public void RunSave_PastATimedCatalystsEnd_ReplaysToTheSameRun() |
| WeeklyRunTests | method | WeekOf_SundayLastSecondThenMondayMidnightUtc_TurnsTheWeek | 18 | public void WeekOf_SundayLastSecondThenMondayMidnightUtc_TurnsTheWeek() |
| WeeklyRunTests | method | WeekOf_LocalTimeOfTheSameInstant_IsTheSameWeek | 31 | public void WeekOf_LocalTimeOfTheSameInstant_IsTheSameWeek() |
| WeeklyRunTests | method | WeekOf_TheEpochAndTheWeekBefore_AreZeroAndMinusOne | 43 | public void WeekOf_TheEpochAndTheWeekBefore_AreZeroAndMinusOne() |
| WeeklyRunTests | method | CodeOf_ThreeYearsOfWeeks_EveryWeekItsOwnRun | 51 | public void CodeOf_ThreeYearsOfWeeks_EveryWeekItsOwnRun() |
| WeeklyRunTests | method | CodeOf_AnyWeek_IsTheWeeksSeedWithTheOpenByDefaultUnlocks | 67 | public void CodeOf_AnyWeek_IsTheWeeksSeedWithTheOpenByDefaultUnlocks() |
| WeeklyRunTests | method | ShouldAsk_ThisWeekAndTheWeekLastAsked_AsksOncePerWeek | 83 | public void ShouldAsk_ThisWeekAndTheWeekLastAsked_AsksOncePerWeek(int week, int lastAsked, bool expected) |
| WeeklyRunTests | method | Level_FreshProfile_IsOne | 92 | public void Level_FreshProfile_IsOne() |
| WeeklyRunTests | method | Level_EachGoalCompleted_IsOneLevelAndOneUnlock | 99 | public void Level_EachGoalCompleted_IsOneLevelAndOneUnlock() |
| AmbienceSpotsTests | method | SetUp | 15 | public void SetUp() |
| AmbienceSpotsTests | method | TearDown | 25 | public void TearDown() |
| AmbienceSpotsTests | method | SpotTimer_Next_InterpolatesAndClamps | 33 | public void SpotTimer_Next_InterpolatesAndClamps() |
| AmbienceSpotsTests | method | Spots_ByView_OnlyTheCurrentViewPlays | 43 | public void Spots_ByView_OnlyTheCurrentViewPlays() |
| AmbienceSpotsTests | method | Spots_SilentWhenNotActive_AndNoBurstOnReturn | 51 | public void Spots_SilentWhenNotActive_AndNoBurstOnReturn() |
| AmbienceSpotsTests | method | Spots_NightOrUnruledView_HaveNone | 60 | public void Spots_NightOrUnruledView_HaveNone() |
| AmbienceSpotsTests | method | Spots_OneBigTick_PlaysAtMostOnce | 68 | public void Spots_OneBigTick_PlaysAtMostOnce() |
| AutoHookTests | method | ToggleAuto_FlipsTheScriptedPlayer_AndLogsTheNewState | 33 | public void ToggleAuto_FlipsTheScriptedPlayer_AndLogsTheNewState() |
| ChoiceHookTests | method | Choose_LogsOpenHook_OnlyAfterTheDeal | 39 | public void Choose_LogsOpenHook_OnlyAfterTheDeal() |
| DepthClickTests | method | SetUp | 23 | public void SetUp() |
| DepthClickTests | method | TearDown | 36 | public void TearDown() |
| DepthClickTests | method | ClickOnTileCentre_AtRestAndUnderMaximumSway_HitsThatTile | 52 | public void ClickOnTileCentre_AtRestAndUnderMaximumSway_HitsThatTile() |
| DepthClickTests | method | ClickWhereTheCameraShowsTheTileCentre_UnderSwayAndShake_FindsThatPoint | 67 | public void ClickWhereTheCameraShowsTheTileCentre_UnderSwayAndShake_FindsThatPoint() |
| DepthClickTests | method | DrawnFace_UnderShakeUpToThreePx_IsHitByTheRayAtCentreAndInsetCorners | 84 | public void DrawnFace_UnderShakeUpToThreePx_IsHitByTheRayAtCentreAndInsetCorners() |
| DepthClickTests | method | WorldRay_UnderSwayAndShake_IsTheWorldCamerasOwnRay | 108 | public void WorldRay_UnderSwayAndShake_IsTheWorldCamerasOwnRay() |
| DepthClickTests | method | Sway_KeepsTheAnchorRowStill_AndMovesTheWallLessThanAnArtPixel | 120 | public void Sway_KeepsTheAnchorRowStill_AndMovesTheWallLessThanAnArtPixel() |
| DepthClickTests | method | SetView_ShakeOnly_MovesEveryDepthByTheSameWholeArtPixels | 141 | public void SetView_ShakeOnly_MovesEveryDepthByTheSameWholeArtPixels() |
| DepthClickTests | method | TiltShiftSigma_IsZeroInTheBand_AndRisesToTheMaximum | 153 | public void TiltShiftSigma_IsZeroInTheBand_AndRisesToTheMaximum() |
| DepthClickTests | method | Show_TileReloadedFromAScene_ShowsTheMaterialAndTakesClicks | 163 | public void Show_TileReloadedFromAScene_ShowsTheMaterialAndTakesClicks() |
| DepthClickTests | method | FogOffset_StepsInWholeTexels_AndWraps | 179 | public void FogOffset_StepsInWholeTexels_AndWraps() |
| DepthFixture | field | D | 12 | public const float D = 600f, Front = 660f, Back = 838.2f, TopY = 132f, Rows = 122f, AnchorY = 188f, Near = 50f, Far = 2000f |
| DepthFixture | property | Table | 14 | public static TableShape Table |
| DepthFixture | method | AddRig | 17 | public static DepthRig AddRig(GameObject root, Camera worldCamera) |
| DepthLayerTests | method | Fov_AtRest_Shows180UnitsAboveAndBelowTheCentre | 35 | public void Fov_AtRest_Shows180UnitsAboveAndBelowTheCentre() |
| DepthLayerTests | method | Scale_SpecDepths_MatchTheSpecTable | 42 | public void Scale_SpecDepths_MatchTheSpecTable() |
| DepthLayerTests | method | Place_AtAnyDepth_IsSeenWhereItWasDrawn | 49 | public void Place_AtAnyDepth_IsSeenWhereItWasDrawn() |
| DepthLayerTests | method | TableZ_MatchesTheSpecRows_AndClampsOutsideTheTop | 64 | public void TableZ_MatchesTheSpecRows_AndClampsOutsideTheTop() |
| DepthLayerTests | method | TableZ_EveryArtRow_LiesOnOnePlane | 73 | public void TableZ_EveryArtRow_LiesOnOnePlane() |
| DepthLayerTests | method | Parallax_MatchesTheSpecTable_AndIsZeroAtTheAnchor | 86 | public void Parallax_MatchesTheSpecTable_AndIsZeroAtTheAnchor() |
| DepthLayerTests | method | TearDown | 96 | public void TearDown() |
| DepthLayerTests | method | DepthLayer_Apply_PlacesAndScalesTheObjectAndItsPointLight | 99 | public void DepthLayer_Apply_PlacesAndScalesTheObjectAndItsPointLight() |
| DepthLayerTests | method | ArtLibrary_MainScene_HasEveryDepthArtSpriteOnce | 119 | public void ArtLibrary_MainScene_HasEveryDepthArtSpriteOnce() |
| DepthLayerTests | method | DepthArt_ImportSettings_KeepTheBlurSmoothAndTheFogTiling | 132 | public void DepthArt_ImportSettings_KeepTheBlurSmoothAndTheFogTiling() |
| DepthLookTests | method | IntroKey_IsTheDepthsKey | 11 | public void IntroKey_IsTheDepthsKey(int depth, string key) |
| DepthLookTests | method | IntroKey_NoneOutsideTheAuthoredDepths | 16 | public void IntroKey_NoneOutsideTheAuthoredDepths(int depth) |
| DepthLookTests | method | View_EachDepthHasItsOwn | 19 | public void View_EachDepthHasItsOwn(int depth, int view) |
| DepthLookTests | method | View_DeeperThanFive_KeepsTheLast | 22 | public void View_DeeperThanFive_KeepsTheLast(int depth) |
| DepthLookTests | method | View_BelowOne_IsTheFirst | 29 | public void View_BelowOne_IsTheFirst(int depth) |
| DepthLookTests | method | WindowSprite_AnyDepth_NamesTheArtSprite | 32 | public void WindowSprite_AnyDepth_NamesTheArtSprite() |
| DepthLookTests | method | ShowsRunIntro_OnlyDepthOneOfANormalRun_IsTrue | 38 | public void ShowsRunIntro_OnlyDepthOneOfANormalRun_IsTrue() |
| DepthLookTests | method | ThemedWindow_OutsideANormalRun_IsFalse | 49 | public void ThemedWindow_OutsideANormalRun_IsFalse() |
| DepthLookTests | method | WindowView_SameSeedAndDepth_SamePicture | 60 | public void WindowView_SameSeedAndDepth_SamePicture() |
| DepthLookTests | method | WindowView_AnyDepthUpTo120_IsOneToFive | 68 | public void WindowView_AnyDepthUpTo120_IsOneToFive() |
| DepthLookTests | method | WindowView_OneDepthAcrossSeeds_ShowsAllFivePictures | 75 | public void WindowView_OneDepthAcrossSeeds_ShowsAllFivePictures() |
| DepthLookTests | method | WindowView_ConsecutiveDepths_MayShowTheSamePicture | 82 | public void WindowView_ConsecutiveDepths_MayShowTheSamePicture() |
| DepthLookTests | method | WindowView_DifferentSeeds_GiveDifferentTenDepthSequences | 88 | public void WindowView_DifferentSeeds_GiveDifferentTenDepthSequences() |
| DepthLookTests | method | WindowView_TutorialAndSandbox_KeepTheNightSky | 96 | public void WindowView_TutorialAndSandbox_KeepTheNightSky() |
| DescentTimelineTests | method | Timeline_TotalDuration_IsTheOldOne | 27 | public void Timeline_TotalDuration_IsTheOldOne() |
| DescentTimelineTests | method | Timeline_NightAndPicture_NightComesFirstWithABeatBetween | 37 | public void Timeline_NightAndPicture_NightComesFirstWithABeatBetween() |
| DescentTimelineTests | method | SlideAndClose_AtTheEnd_LeaveEverythingAtRest | 49 | public void SlideAndClose_AtTheEnd_LeaveEverythingAtRest() |
| EndingLinesTests | method | EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo | 17 | public void EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo() |
| EndingLinesTests | method | EndingLines_ASeedWithNoLineOfItsOwn_ReadsTheSharedLineTwo | 46 | public void EndingLines_ASeedWithNoLineOfItsOwn_ReadsTheSharedLineTwo() |
| GameTestSetup | method | Inject | 10 | public void Inject() |
| GoldenShotTests | method | Render_Shot_MatchesTheGoldenImage | 11 | public void Render_Shot_MatchesTheGoldenImage(string name) |
| GoldenShotTests | method | GoldenDir_RendererHasItsOwnFolder_UsesThatFolder | 24 | public void GoldenDir_RendererHasItsOwnFolder_UsesThatFolder() |
| GoldenShotTests | method | GoldenDir_RendererHasNoFolder_UsesTheSharedFolder | 35 | public void GoldenDir_RendererHasNoFolder_UsesTheSharedFolder() |
| GoldenShotTests | method | RendererKeyOf_VendorWithPunctuation_KeepsLettersAndDigitsOnly | 46 | public void RendererKeyOf_VendorWithPunctuation_KeepsLettersAndDigitsOnly() |
| HandFanTests | method | English | 19 | public void English() |
| HandFanTests | method | Refresh_WideHand_EveryCardsLetteringStartsInsideItsOwnCard | 22 | public void Refresh_WideHand_EveryCardsLetteringStartsInsideItsOwnCard( [Values(6, 7, 8)] int handSize, [Values(Loc.English, Loc.Vietnamese)] string lang) |
| HotPathTests | method | DestroyMade | 19 | public void DestroyMade() |
| HotPathTests | method | Tick_IdleHud_AllocatesNothing | 43 | public void Tick_IdleHud_AllocatesNothing() |
| HotPathTests | method | Tick_PotencyUnchanged_KeepsTheSameText | 52 | public void Tick_PotencyUnchanged_KeepsTheSameText() |
| HotPathTests | method | Tick_PotencyChanged_RewritesText | 64 | public void Tick_PotencyChanged_RewritesText() |
| HotPathTests | method | Tick_PotencyRunsIntoTarget_SwapsTheWordAwayAndBack | 80 | public void Tick_PotencyRunsIntoTarget_SwapsTheWordAwayAndBack() |
| HotPathTests | method | Tick_IdleBench_AllocatesNothing | 119 | public void Tick_IdleBench_AllocatesNothing() |
| HotPathTests | method | Tick_BenchWithTooltipUp_AllocatesNothing | 128 | public void Tick_BenchWithTooltipUp_AllocatesNothing() |
| HotPathTests | method | Tick_TooltipUp_RebuildsAfterRedrawsChange | 142 | public void Tick_TooltipUp_RebuildsAfterRedrawsChange() |
| HotPathTests | method | Tick_TileHoverStartsAndStops_DrawsAndClearsTheFace | 167 | public void Tick_TileHoverStartsAndStops_DrawsAndClearsTheFace() |
| HotPathTests | method | Tick_TileAndTileWithMaterial_AllocateNothing | 184 | public void Tick_TileAndTileWithMaterial_AllocateNothing() |
| HotPathTests | method | Tick_IdleCard_AllocatesNothing | 197 | public void Tick_IdleCard_AllocatesNothing() |
| HotPathTests | method | Tick_IdleEventView_AllocatesNothing | 210 | public void Tick_IdleEventView_AllocatesNothing() |
| HotPathTests | method | Tick_IdleUiButton_AllocatesNothing | 220 | public void Tick_IdleUiButton_AllocatesNothing() |
| HotPathTests | method | Tick_FogSheet_AllocatesNothingWithinATexelAndWhenOneIsCrossed | 229 | public void Tick_FogSheet_AllocatesNothingWithinATexelAndWhenOneIsCrossed() |
| HotPathTests | method | Tick_FogSheet_WritesTheNewTexelOffsetAndOnlyThen | 240 | public void Tick_FogSheet_WritesTheNewTexelOffsetAndOnlyThen() |
| HotPathTests | method | Tick_ScreenFxFlashEnds_ClearsTheFlashSprite | 257 | public void Tick_ScreenFxFlashEnds_ClearsTheFlashSprite() |
| HotPathTests | method | Tick_IdleScreenFx_AllocatesNothing | 274 | public void Tick_IdleScreenFx_AllocatesNothing() |
| HotPathTests | method | IdleBench_TenSecondsOfEveryUpdate_AllocatesZeroBytes | 291 | public void IdleBench_TenSecondsOfEveryUpdate_AllocatesZeroBytes() |
| HotPathTests | method | Continuous_DustSparksAndFlame_AllocateNothingWhileRunning | 326 | public void Continuous_DustSparksAndFlame_AllocateNothingWhileRunning() |
| HudTests | method | MaxCatalysts_ShippedRules_HasASocketForEveryCatalystSlot | 12 | public void MaxCatalysts_ShippedRules_HasASocketForEveryCatalystSlot() |
| HudTests | method | CanRedraw_WhileRedrawsRemain_IsTrueUntilTheLastRedrawIsUsed | 23 | public void CanRedraw_WhileRedrawsRemain_IsTrueUntilTheLastRedrawIsUsed() |
| HudTests | method | CanRedraw_IsFalse_OffTheBench_EvenWithRedrawsLeft | 38 | public void CanRedraw_IsFalse_OffTheBench_EvenWithRedrawsLeft() |
| HudTests | method | CanRedraw_IsFalse_WithNoRun | 49 | public void CanRedraw_IsFalse_WithNoRun() |
| IgniteSequenceTests | method | IsBig_ForThreeTilesOrTheThirdLink | 14 | public void IsBig_ForThreeTilesOrTheThirdLink(int size, int chain, bool expected) |
| IgniteSequenceTests | method | CrossedTarget_OnlyOnTheFirstLandingAtOrOverTheTarget | 23 | public void CrossedTarget_OnlyOnTheFirstLandingAtOrOverTheTarget(long before, long after, long target, bool finalDepth, bool expected) |
| IntroPanelTests | method | IntroPanels_SevenInOrder_EveryFrameIsInTheArtLibrary | 21 | public void IntroPanels_SevenInOrder_EveryFrameIsInTheArtLibrary() |
| IntroPanelTests | method | LinesPerPanel_AreOneToSixAndThreeOnTheLast_WithTheNineApprovedKeys | 29 | public void LinesPerPanel_AreOneToSixAndThreeOnTheLast_WithTheNineApprovedKeys() |
| IntroPanelTests | method | FramePoses_StartBelowTheCanvas_RestInTheTop240_LeaveUpwardAtTheSamePace | 41 | public void FramePoses_StartBelowTheCanvas_RestInTheTop240_LeaveUpwardAtTheSamePace() |
| IntroPanelTests | method | Timeline_IsPinned_AndPanelsRunInOrder | 54 | public void Timeline_IsPinned_AndPanelsRunInOrder() |
| IntroPanelTests | method | BandText_FitsTheBand_InBothLanguages | 66 | public void BandText_FitsTheBand_InBothLanguages(string lang) |
| JournalRecipeIconTests | method | ReactionLine_HasOneIconPerMaterial_InOrder_OnOneLine | 34 | public void ReactionLine_HasOneIconPerMaterial_InOrder_OnOneLine() |
| JournalRecipeIconTests | method | MadeFromLine_EveryIngredient_HasAnIcon | 50 | public void MadeFromLine_EveryIngredient_HasAnIcon() |
| JournalRecipeIconTests | method | LockedStarter_InALine_GetsNoIcon | 64 | public void LockedStarter_InALine_GetsNoIcon() |
| JournalRecipeIconTests | method | MadeFromLine_WorldSeedRecipe_ShowsNeitherNameNorIcon | 79 | public void MadeFromLine_WorldSeedRecipe_ShowsNeitherNameNorIcon() |
| JournalRecipeIconTests | method | WrappedLine_KeepsAnIconPerMaterial_AndEachIconIsBesideItsName | 96 | public void WrappedLine_KeepsAnIconPerMaterial_AndEachIconIsBesideItsName() |
| JournalRecipeIconTests | method | IconPool_ResetsOnANewSelection_AndOnAPageChange | 117 | public void IconPool_ResetsOnANewSelection_AndOnAPageChange() |
| JournalRecipeIconTests | method | Icon_LinePitch_IconFitsIt | 139 | public void Icon_LinePitch_IconFitsIt() |
| JournalSeedPageTests | method | Locked_NoPlantedSeed_HasNoSeedsButton | 28 | public void Locked_NoPlantedSeed_HasNoSeedsButton() |
| JournalSeedPageTests | method | Unlocked_FirstPlanting_ShowsTheButton_AndOpeningPageListsOnlyThatSeed | 40 | public void Unlocked_FirstPlanting_ShowsTheButton_AndOpeningPageListsOnlyThatSeed() |
| JournalSeedPageTests | method | SeedPage_ListsPlantedSeedsInPlantingOrder_EachWithItsRecipeIcons | 60 | public void SeedPage_ListsPlantedSeedsInPlantingOrder_EachWithItsRecipeIcons() |
| JournalSeedPageTests | method | SeedPage_NeverNamesOrDrawsAnUnplantedSeed_AndIgnoresUnknownIds | 79 | public void SeedPage_NeverNamesOrDrawsAnUnplantedSeed_AndIgnoresUnknownIds() |
| JournalSeedPageTests | method | SeedPage_ClosesBackToTheMainJournal_AndAReopenStartsThere | 92 | public void SeedPage_ClosesBackToTheMainJournal_AndAReopenStartsThere() |
| JournalSeedPageTests | method | SeedPage_CountsAndIconsOfTheMainJournal_NeverMentionSeeds | 113 | public void SeedPage_CountsAndIconsOfTheMainJournal_NeverMentionSeeds() |
| JournalSeedPageTests | method | EndingSeed_IsTheMadeSeed_ElseTheContentsUltimate | 130 | public void EndingSeed_IsTheMadeSeed_ElseTheContentsUltimate() |
| JournalViewPagingTests | method | Pager_FirstPage_PrevIsOffAndNextIsOn | 27 | public void Pager_FirstPage_PrevIsOffAndNextIsOn() |
| JournalViewPagingTests | method | Pager_LastPage_NextIsOffAndPrevIsOn_AndNextDoesNotWrap | 38 | public void Pager_LastPage_NextIsOffAndPrevIsOn_AndNextDoesNotWrap() |
| JournalViewPagingTests | method | Pager_ButtonFace_DiffersBetweenOnAndOff_AndKeepsTextReadable | 54 | public void Pager_ButtonFace_DiffersBetweenOnAndOff_AndKeepsTextReadable() |
| JournalViewPagingTests | method | Pager_NextThenPrev_ReturnsToTheSamePage | 67 | public void Pager_NextThenPrev_ReturnsToTheSamePage() |
| JournalViewPagingTests | method | Band_EachPage_NamesItsRarityInItsTone | 82 | public void Band_EachPage_NamesItsRarityInItsTone() |
| JournalViewPagingTests | method | Band_CommonPage_HasTheStarterSubTitle_AndOtherPagesNone | 98 | public void Band_CommonPage_HasTheStarterSubTitle_AndOtherPagesNone() |
| JournalViewPagingTests | method | Starter_Cell_ShowsNoStarAndNoRarityWord | 109 | public void Starter_Cell_ShowsNoStarAndNoRarityWord() |
| JournalViewPagingTests | method | CellRect_ById_IsOnTheMaterialsPage_AndShowMaterialOpensThatPage | 123 | public void CellRect_ById_IsOnTheMaterialsPage_AndShowMaterialOpensThatPage() |
| JournalViewPagingTests | method | Cells_StartersFillWholeRows_AndTheRestOfCommonStartsOnTheNextRow | 140 | public void Cells_StartersFillWholeRows_AndTheRestOfCommonStartsOnTheNextRow() |
| JournalViewPagingTests | method | Cells_OnePerJournalledMaterial_NoWorldSeed | 154 | public void Cells_OnePerJournalledMaterial_NoWorldSeed() |
| LabelLineBoxTests | method | HalfLeading_Crux48_IsElevenPixels | 43 | public void HalfLeading_Crux48_IsElevenPixels() |
| LabelLineBoxTests | method | LineBoxTitle_InVietnamese_MovesFaceAndShadowDownByCruxHalfLeading | 52 | public void LineBoxTitle_InVietnamese_MovesFaceAndShadowDownByCruxHalfLeading() |
| LabelLineBoxTests | method | LineBoxTitle_SizeSwitchTo32_FollowsTheNewSize | 62 | public void LineBoxTitle_SizeSwitchTo32_FollowsTheNewSize() |
| LabelLineBoxTests | method | LineBoxTitle_InEnglish_DoesNotMove | 72 | public void LineBoxTitle_InEnglish_DoesNotMove() |
| LabelLineBoxTests | method | PlainTitle_InVietnamese_DoesNotMove | 81 | public void PlainTitle_InVietnamese_DoesNotMove() |
| LayoutPinTests | method | Palette_Asset_HasTodaysColours | 39 | public void Palette_Asset_HasTodaysColours() |
| LayoutPinTests | method | IgniteSequence_MainScene_KeepsTodaysTiming | 59 | public void IgniteSequence_MainScene_KeepsTodaysTiming() |
| LayoutPinTests | method | IgniteSequence_MainScene_KeepsTodaysLook | 81 | public void IgniteSequence_MainScene_KeepsTodaysLook() |
| LayoutPinTests | method | HudView_Prefab_KeepsTodaysLayout | 125 | public void HudView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | HudView_IgniteLabel_SitsWhereTheCodePutIt | 146 | public void HudView_IgniteLabel_SitsWhereTheCodePutIt() |
| LayoutPinTests | method | BenchParts_Prefabs_KeepTodaysLayout | 154 | public void BenchParts_Prefabs_KeepTodaysLayout() |
| LayoutPinTests | method | JournalView_Prefab_KeepsTodaysLayout | 218 | public void JournalView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | JournalView_Grid_HasTodaysNumbers | 234 | public void JournalView_Grid_HasTodaysNumbers() |
| LayoutPinTests | method | GoalsView_Prefab_KeepsTodaysLayout | 244 | public void GoalsView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | GoalsView_Grid_HasTodaysNumbers | 251 | public void GoalsView_Grid_HasTodaysNumbers() |
| LayoutPinTests | method | CatalystChoiceView_Prefab_KeepsTodaysLayout | 261 | public void CatalystChoiceView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | CatalystChoiceView_CardRow_HasTodaysNumbers | 278 | public void CatalystChoiceView_CardRow_HasTodaysNumbers() |
| LayoutPinTests | method | TitleView_PanelBox_HasTodaysNumbers | 285 | public void TitleView_PanelBox_HasTodaysNumbers() |
| LayoutPinTests | method | RunOverView_GoalLineFits_HasTodaysNumber | 292 | public void RunOverView_GoalLineFits_HasTodaysNumber() |
| LayoutPinTests | method | EventView_Prefab_KeepsTodaysLayout | 299 | public void EventView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | RunOverView_Prefab_KeepsTodaysTiming | 309 | public void RunOverView_Prefab_KeepsTodaysTiming() |
| LayoutPinTests | method | PauseMenu_Prefab_KeepsTodaysLayout | 316 | public void PauseMenu_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | TitleView_Prefab_KeepsTodaysLayout | 327 | public void TitleView_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | GoalToast_Prefab_KeepsTodaysLayout | 355 | public void GoalToast_Prefab_KeepsTodaysLayout() |
| LayoutPinTests | method | Tooltip_BenchPrefab_KeepsTodaysLayout | 364 | public void Tooltip_BenchPrefab_KeepsTodaysLayout() |
| LayoutPinTests | method | Tooltip_Size_HasTodaysNumbers | 376 | public void Tooltip_Size_HasTodaysNumbers() |
| LayoutPinTests | method | UiButton_EveryPrefabInstance_KeepsTodaysLook | 383 | public void UiButton_EveryPrefabInstance_KeepsTodaysLook() |
| LayoutPinTests | method | Palette_Asset_KeepsTheStarOutline | 407 | public void Palette_Asset_KeepsTheStarOutline() |
| LayoutPinTests | method | Dust_MainScene_KeepsTodaysLook | 415 | public void Dust_MainScene_KeepsTodaysLook() |
| LayoutPinTests | method | SimpleCutscene_MainScene_KeepsTodaysBeats | 435 | public void SimpleCutscene_MainScene_KeepsTodaysBeats() |
| LayoutPinTests | method | ReactionCutscene_MainScene_KeepsTodaysBeats | 463 | public void ReactionCutscene_MainScene_KeepsTodaysBeats() |
| LayoutPinTests | method | WindowView_MainScene_KeepsTodaysEffects | 491 | public void WindowView_MainScene_KeepsTodaysEffects() |
| LayoutPinTests | method | Tutorial_MainScene_KeepsTodaysStyle | 509 | public void Tutorial_MainScene_KeepsTodaysStyle() |
| LayoutPinTests | method | Depth_MainScene_KeepsTodaysRigSwayAndTable | 530 | public void Depth_MainScene_KeepsTodaysRigSwayAndTable() |
| LayoutPinTests | method | Effects_MainScene_KeepsTodaysTiltShiftFogAndShake | 550 | public void Effects_MainScene_KeepsTodaysTiltShiftFogAndShake() |
| LocTests | method | Use_WithInjectedFiles_ServesTheirText | 19 | public void Use_WithInjectedFiles_ServesTheirText() |
| LocTests | method | Use_NullFile_Throws | 32 | public void Use_NullFile_Throws() |
| LocTests | method | ViJsonCharacters_AllInCruxAtlas_NoneMissing | 40 | public void ViJsonCharacters_AllInCruxAtlas_NoneMissing() |
| LocTests | method | UppercasedViStrings_AreInTheCruxAtlas_BecauseScreensWriteCapitalsThroughLocUpper | 51 | public void UppercasedViStrings_AreInTheCruxAtlas_BecauseScreensWriteCapitalsThroughLocUpper() |
| LocTests | method | EveryCharacterInEnJson_IsInTheCruxAtlas_SoALanguageSwitchNeverDrawsABlank | 64 | public void EveryCharacterInEnJson_IsInTheCruxAtlas_SoALanguageSwitchNeverDrawsABlank() |
| LocTests | method | EveryUiKey_ResolvesInBothLanguages_NeverToTheKey | 73 | public void EveryUiKey_ResolvesInBothLanguages_NeverToTheKey() |
| LocTests | method | Vietnamese_ChangesTheWords_AndEnglishComesBack | 85 | public void Vietnamese_ChangesTheWords_AndEnglishComesBack() |
| LocTests | method | ItemNames_StayEnglish_InVietnamese | 96 | public void ItemNames_StayEnglish_InVietnamese() |
| LocTests | method | FormatNumber_ByLanguage_UsesLocaleSeparators | 103 | public void FormatNumber_ByLanguage_UsesLocaleSeparators() |
| LocTests | method | ReadLangFromUrl_WithLangParam_ReturnsCode | 111 | public void ReadLangFromUrl_WithLangParam_ReturnsCode() |
| LoopPlayerTests | method | SetUp | 16 | public void SetUp() |
| LoopPlayerTests | method | TearDown | 30 | public void TearDown() |
| MainDepthTests | method | SetUp | 18 | public void SetUp() |
| MainDepthTests | method | TearDown | 36 | public void TearDown() |
| MainDepthTests | method | SpawnChildren_OfAWorldLayerParent_DrawOnTheWorldLayer | 39 | public void SpawnChildren_OfAWorldLayerParent_DrawOnTheWorldLayer() |
| MainDepthTests | method | TileGroup_AtRest_KeepsTheFaceOnItsArtPixels | 52 | public void TileGroup_AtRest_KeepsTheFaceOnItsArtPixels() |
| MainDepthTests | method | TileIcon_MovedByLocalPosition_StaysOnTheTile | 70 | public void TileIcon_MovedByLocalPosition_StaysOnTheTile() |
| MainDepthTests | method | ShakeFromScreenFx_MovesTheWorldPicture_AndFlatModeIgnoresIt | 79 | public void ShakeFromScreenFx_MovesTheWorldPicture_AndFlatModeIgnoresIt() |
| MainDepthTests | method | PointerBench_AllNineTiles_HitAtRestAtSwayExtremesAndUnderShake | 95 | public void PointerBench_AllNineTiles_HitAtRestAtSwayExtremesAndUnderShake() |
| MainDepthTests | method | MainScene_HasTheRigWorldAndUiCameras_AndTheStageIsWired | 121 | public void MainScene_HasTheRigWorldAndUiCameras_AndTheStageIsWired() |
| MainDepthTests | method | DepthMoodPresets_MainScene_MatchTheOldGameFlowLooks | 140 | public void DepthMoodPresets_MainScene_MatchTheOldGameFlowLooks() |
| MainDevHookTests | method | NextMood_StepsOneToFive_AndWraps | 14 | public void NextMood_StepsOneToFive_AndWraps() |
| MainDevHookTests | method | HookLines_ForEachHook_MatchTheScriptPatterns | 23 | public void HookLines_ForEachHook_MatchTheScriptPatterns() |
| MainDevHookTests | method | DrawnFace_AtRestView_IsTheInsetFaceInUiUnits | 33 | public void DrawnFace_AtRestView_IsTheInsetFaceInUiUnits() |
| MainDevHookTests | method | DrawnFace_WithSway_MovesTheFaceButNotAtTheAnchorRow | 42 | public void DrawnFace_WithSway_MovesTheFaceButNotAtTheAnchorRow() |
| MainSceneFixture | field | Flow | 20 | public readonly GameManager Flow |
| MainSceneFixture | ctor | MainSceneFixture | 23 | public MainSceneFixture() |
| MainSceneFixture | method | Field | 35 | public static T Field<T>(object owner, string name) |
| MainSceneFixture | method | FlowField | 43 | public T FlowField<T>(string name) where T : Component |
| MainSceneFixture | method | All | 46 | public T[] All<T>() where T : Component |
| MainSceneFixture | method | Dispose | 49 | public void Dispose() |
| MotionTests | method | Clean | 20 | public void Clean() |
| MotionTests | method | Arc_IsAlive_AndCanJoinASequence | 27 | public void Arc_IsAlive_AndCanJoinASequence() |
| MotionTests | method | Arc_EndsOnItsTarget_OnWholePixels | 36 | public void Arc_EndsOnItsTarget_OnWholePixels() |
| MotionTests | method | EveryHelper_WhenStarted_IsAlive | 45 | public void EveryHelper_WhenStarted_IsAlive() |
| NoteTextTests | method | NoteText_Trials_MatchesTheOldWording | 29 | public void NoteText_Trials_MatchesTheOldWording(string lang, int n, string expected) |
| NoteTextTests | method | NoteText_Hand_MatchesTheOldWording | 38 | public void NoteText_Hand_MatchesTheOldWording(string lang, int n, string expected) |
| NoteTextTests | method | NoteText_Redraws_MatchesTheOldWording | 47 | public void NoteText_Redraws_MatchesTheOldWording(string lang, int n, string expected) |
| NoteTextTests | method | NoteText_RiShift_MatchesTheOldWording | 56 | public void NoteText_RiShift_MatchesTheOldWording(string lang, int n, string expected) |
| NoteTextTests | method | NoteText_HeatTile_MatchesTheOldWording | 61 | public void NoteText_HeatTile_MatchesTheOldWording(string lang, int n, string expected) |
| NoteTextTests | method | NoteText_Found_MatchesTheOldWording | 66 | public void NoteText_Found_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_GaveUp_MatchesTheOldWording | 71 | public void NoteText_GaveUp_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_Lost_MatchesTheOldWording | 77 | public void NoteText_Lost_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_Received_MatchesTheOldWording | 82 | public void NoteText_Received_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_Hint_MatchesTheOldWording | 87 | public void NoteText_Hint_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_Became_MatchesTheOldWording | 92 | public void NoteText_Became_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_FirstTriple_MatchesTheOldWording | 97 | public void NoteText_FirstTriple_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_BlockTile_MatchesTheOldWording | 102 | public void NoteText_BlockTile_MatchesTheOldWording(string lang, string expected) |
| NoteTextTests | method | NoteText_TempAspect_NamesTheAspectAndHowLong | 108 | public void NoteText_TempAspect_NamesTheAspectAndHowLong(string lang, int n, string expected) |
| NoteTextTests | method | OptionSummary_TimedAspect_NamesTheAspectAndHowLong | 112 | public void OptionSummary_TimedAspect_NamesTheAspectAndHowLong() |
| NoteTextTests | method | OptionSummary_GambleOfTimedAspects_NamesThemOnly_SoTheLineFits | 124 | public void OptionSummary_GambleOfTimedAspects_NamesThemOnly_SoTheLineFits() |
| PauseTests | method | Open_StopsTime_AndEveryExitRestoresIt | 39 | public void Open_StopsTime_AndEveryExitRestoresIt() |
| PauseTests | method | Back_PlaysOnAPlayerClose_NotOnDisableOrQuit | 54 | public void Back_PlaysOnAPlayerClose_NotOnDisableOrQuit() |
| PauseTests | method | Quit_RestoresTime_BeforeTheOwnerHearsOfIt | 72 | public void Quit_RestoresTime_BeforeTheOwnerHearsOfIt() |
| PauseTests | method | Esc_Toggles_AndBacksOutOfTheQuitQuestion | 86 | public void Esc_Toggles_AndBacksOutOfTheQuitQuestion() |
| PauseTests | method | Abort_TutorialRun_DoesNotMarkItDone | 97 | public void Abort_TutorialRun_DoesNotMarkItDone() |
| PauseTests | method | Open_NotAllowed_IsRefused | 109 | public void Open_NotAllowed_IsRefused() |
| PauseTests | method | VibrationButton_NoHaptics_IsHidden | 117 | public void VibrationButton_NoHaptics_IsHidden() |
| PauseTests | method | SoundAndMusicButtons_StepAndWrap_AndSayTheLevel | 125 | public void SoundAndMusicButtons_StepAndWrap_AndSayTheLevel() |
| PauseTests | method | TwoColumns_WithoutVibration_SitWhereTheSpecSaysAndNothingMoves | 142 | public void TwoColumns_WithoutVibration_SitWhereTheSpecSaysAndNothingMoves() |
| PauseTests | method | AfterQuit_ProfileAndJournalAreWhatIsStored_AndStorageIsNotWritten | 162 | public void AfterQuit_ProfileAndJournalAreWhatIsStored_AndStorageIsNotWritten() |
| PauseTests | method | Quit_AfterADiscovery_JournalInStorageHasIt | 179 | public void Quit_AfterADiscovery_JournalInStorageHasIt() |
| PauseTests | method | SettleIgnite_Sandbox_StoresNothing | 198 | public void SettleIgnite_Sandbox_StoresNothing() |
| PrefabBakeTests | method | Relabel_KeyedLabelInPrefab_FollowsTheLanguage | 34 | public void Relabel_KeyedLabelInPrefab_FollowsTheLanguage() |
| PrefabBakeTests | method | Relabel_PlainLabelInPrefab_KeepsItsText | 44 | public void Relabel_PlainLabelInPrefab_KeepsItsText() |
| PrefabBakeTests | method | Click_ButtonInPrefab_RaisesClicked | 55 | public void Click_ButtonInPrefab_RaisesClicked() |
| PrefabBakeTests | method | Click_DisabledButtonInPrefab_DoesNothing | 66 | public void Click_DisabledButtonInPrefab_DoesNothing() |
| PrefabBakeTests | method | Text_ButtonInPrefab_HasLabelAndBody | 78 | public void Text_ButtonInPrefab_HasLabelAndBody() |
| PrefabBakeTests | method | Disabled_SetOnAButton_IsKeptInTheSerializedState | 87 | public void Disabled_SetOnAButton_IsKeptInTheSerializedState() |
| PrefabBakeTests | method | ShowDepth_RunOverPrefab_WritesTheDepthRow | 96 | public void ShowDepth_RunOverPrefab_WritesTheDepthRow() |
| PrefabBakeTests | method | Click_RunOverPrefabButton_PicksItsChoice | 112 | public void Click_RunOverPrefabButton_PicksItsChoice(int index, bool again) |
| PrefabBakeTests | method | Bind_EventPrefabWithoutFx_Throws | 146 | public void Bind_EventPrefabWithoutFx_Throws() |
| PrefabBakeTests | method | Show_EventPrefab_ListsTheOptions | 158 | public void Show_EventPrefab_ListsTheOptions() |
| PrefabBakeTests | method | Click_EventPrefabLastOptionThenContinue_ShowsTheOutcomeAndCloses | 176 | public void Click_EventPrefabLastOptionThenContinue_ShowsTheOutcomeAndCloses() |
| PrefabBakeTests | method | Add_GoalToastPrefab_ShowsTheGoalName | 207 | public void Add_GoalToastPrefab_ShowsTheGoalName() |
| PrefabBakeTests | method | Click_ShowingGoalToastPrefab_SkipsToTheSlideOut | 225 | public void Click_ShowingGoalToastPrefab_SkipsToTheSlideOut() |
| PrefabBakeTests | method | Show_CatalystChoicePrefab_FillsThreeCards | 254 | public void Show_CatalystChoicePrefab_FillsThreeCards() |
| PrefabBakeTests | method | Show_CatalystChoicePrefabRareCard_DrawsThreeStars | 272 | public void Show_CatalystChoicePrefabRareCard_DrawsThreeStars() |
| PrefabBakeTests | method | Click_CatalystChoicePrefabCardAfterTheDeal_PicksItsId | 297 | public void Click_CatalystChoicePrefabCardAfterTheDeal_PicksItsId() |
| PrefabBakeTests | method | Open_PausePrefab_ShowsTheMenu | 320 | public void Open_PausePrefab_ShowsTheMenu() |
| PrefabBakeTests | method | Click_PausePrefabResume_ClosesAndRestoresTime | 338 | public void Click_PausePrefabResume_ClosesAndRestoresTime() |
| PrefabBakeTests | method | Click_PausePrefabCancelOnTheQuitQuestion_BacksOutToTheMenu | 356 | public void Click_PausePrefabCancelOnTheQuitQuestion_BacksOutToTheMenu() |
| PrefabBakeTests | method | Click_PausePrefabOutsideTheDialog_Resumes | 376 | public void Click_PausePrefabOutsideTheDialog_Resumes() |
| PrefabBakeTests | method | Bind_GoalsPrefab_MakesOneRowPerGoal | 400 | public void Bind_GoalsPrefab_MakesOneRowPerGoal() |
| PrefabBakeTests | method | Open_GoalsPrefabFreshProfile_WritesEveryGoal | 416 | public void Open_GoalsPrefabFreshProfile_WritesEveryGoal() |
| PrefabBakeTests | method | Click_GoalsPrefabClose_ClosesAndTellsTheOwner | 437 | public void Click_GoalsPrefabClose_ClosesAndTellsTheOwner() |
| PrefabBakeTests | method | Bind_JournalPrefab_MakesOneCellPerMaterial | 459 | public void Bind_JournalPrefab_MakesOneCellPerMaterial() |
| PrefabBakeTests | method | Click_JournalPrefabCell_ShowsThatMaterial | 475 | public void Click_JournalPrefabCell_ShowsThatMaterial() |
| PrefabBakeTests | method | Click_JournalPrefabNext_TurnsTheGridPage | 496 | public void Click_JournalPrefabNext_TurnsTheGridPage() |
| PrefabBakeTests | method | Click_JournalPrefabClose_ClosesAndTellsTheOwner | 518 | public void Click_JournalPrefabClose_ClosesAndTellsTheOwner() |
| PrefabBakeTests | method | Show_TooltipInBenchPrefab_HasItsSlicedPanel | 539 | public void Show_TooltipInBenchPrefab_HasItsSlicedPanel() |
| PrefabBakeTests | method | Bind_TitlePrefab_ShowsTheLogoText | 561 | public void Bind_TitlePrefab_ShowsTheLogoText() |
| PrefabBakeTests | method | Click_TitlePrefabBegin_SetsBeginPressed | 578 | public void Click_TitlePrefabBegin_SetsBeginPressed() |
| PrefabBakeTests | method | Click_TitlePrefabSettingsThenLanguage_SwitchesTheLanguageAndBackCloses | 595 | public void Click_TitlePrefabSettingsThenLanguage_SwitchesTheLanguageAndBackCloses() |
| PrefabBakeTests | method | Click_TitlePrefabEraseLink_AsksThenConfirmingRaisesResetConfirmed | 623 | public void Click_TitlePrefabEraseLink_AsksThenConfirmingRaisesResetConfirmed() |
| PrefabBakeTests | method | AskSkip_TitlePrefab_AnswersPlayFromTheSkipDialog | 646 | public void AskSkip_TitlePrefab_AnswersPlayFromTheSkipDialog() |
| PrefabBakeTests | method | Bind_HudPrefab_ShowsTheDepthNumber | 673 | public void Bind_HudPrefab_ShowsTheDepthNumber() |
| PrefabBakeTests | method | Hover_HudPrefabSocketAndAspect_SetsAndClearsTheHoveredIndex | 692 | public void Hover_HudPrefabSocketAndAspect_SetsAndClearsTheHoveredIndex() |
| PrefabBakeTests | method | Click_HudPrefabRedraw_RaisesRedrawClickedOnlyWhileARedrawIsLeft | 718 | public void Click_HudPrefabRedraw_RaisesRedrawClickedOnlyWhileARedrawIsLeft() |
| PrefabBakeTests | method | Click_HudPrefabPauseJournalAndIgnite_RaiseTheirEvents | 746 | public void Click_HudPrefabPauseJournalAndIgnite_RaiseTheirEvents() |
| PrefabBakeTests | method | Refresh_BenchPrefab_HasNineTiles | 781 | public void Refresh_BenchPrefab_HasNineTiles() |
| PrefabBakeTests | method | Refresh_BenchPrefab_DealsOneCardPerStartingMaterialFromTheCardPrefab | 807 | public void Refresh_BenchPrefab_DealsOneCardPerStartingMaterialFromTheCardPrefab() |
| PrefabBakeTests | method | Show_CardPrefab_OneWordNameHidesTheSecondLine | 833 | public void Show_CardPrefab_OneWordNameHidesTheSecondLine() |
| PrefabFixture | field | Root | 13 | public readonly GameObject Root |
| PrefabFixture | ctor | PrefabFixture | 16 | public PrefabFixture(string prefabPath) |
| PrefabFixture | method | Get | 24 | public T Get<T>() where T : Component |
| PrefabFixture | method | Destroy | 30 | public void Destroy() |
| PrefabFixture | method | Dispose | 38 | public void Dispose() |
| RarityStarsTests | method | Count_ByRarityRank_IsOneToSix_AndNoneForWorldSeed | 23 | public void Count_ByRarityRank_IsOneToSix_AndNoneForWorldSeed() |
| RarityStarsTests | method | Colours_EpicLegendaryMythic_AreInTheirHueFamily_AndApart | 33 | public void Colours_EpicLegendaryMythic_AreInTheirHueFamily_AndApart(bool text) |
| RarityStarsTests | method | BandTitles_OnParchment_KeepThreeToOne | 47 | public void BandTitles_OnParchment_KeepThreeToOne() |
| RarityStarsTests | method | Card_ShowsStarsByRarity_AndNoneForStarterOrWorldSeed | 65 | public void Card_ShowsStarsByRarity_AndNoneForStarterOrWorldSeed() |
| RarityStarsTests | method | EveryStarRow_InThePrefabs_HasASlotForEveryStar | 81 | public void EveryStarRow_InThePrefabs_HasASlotForEveryStar() |
| RunOverDepthTests | method | RunCode_SitsInsideTheFrame_BetweenTheButtonsAndTheEdge | 56 | public void RunCode_SitsInsideTheFrame_BetweenTheButtonsAndTheEdge() |
| RunOverDepthTests | method | Won_ShowsPlantedAtDepth_OnOneLine_WithNoValue | 70 | public void Won_ShowsPlantedAtDepth_OnOneLine_WithNoValue() |
| RunOverDepthTests | method | Lost_ShowsDepthReached_AndNOfFive | 78 | public void Lost_ShowsDepthReached_AndNOfFive() |
| RunOverDepthTests | method | WonThenLost_OnTheSameView_RestoresTheLostRow | 86 | public void WonThenLost_OnTheSameView_RestoresTheLostRow() |
| RunOverDepthTests | method | Relabel_AfterLanguageChange_KeepsEachPathsText | 98 | public void Relabel_AfterLanguageChange_KeepsEachPathsText() |
| RunSaveStoreTests | method | Restore | 17 | public void Restore() |
| RunSaveStoreTests | method | StoreRun_ThenLoadRun_GivesTheSameMoves | 32 | public void StoreRun_ThenLoadRun_GivesTheSameMoves() |
| RunSaveStoreTests | method | LoadRun_NothingSaved_IsNull | 47 | public void LoadRun_NothingSaved_IsNull() |
| RunSaveStoreTests | method | LoadRun_Garbage_IsNullAndForgotten | 55 | public void LoadRun_Garbage_IsNullAndForgotten() |
| RunSaveStoreTests | method | ClearRun_AfterStore_LeavesNoRun | 68 | public void ClearRun_AfterStore_LeavesNoRun() |
| RunSaveStoreTests | method | AskResume_TitlePrefab_ContinueAnswersTrueAndShowsTheDepth | 81 | public void AskResume_TitlePrefab_ContinueAnswersTrueAndShowsTheDepth() |
| RunSaveStoreTests | method | AskSkip_AfterAskResume_ShowsTheSkipWordsAgain | 106 | public void AskSkip_AfterAskResume_ShowsTheSkipWordsAgain() |
| SaveTests | method | Restore | 23 | public void Restore() |
| SaveTests | method | LoadProfile_WithNothingSaved_IsFresh_WithASeedOfItsOwn | 32 | public void LoadProfile_WithNothingSaved_IsFresh_WithASeedOfItsOwn() |
| SaveTests | method | LoadProfile_WithGarbage_IsFresh | 41 | public void LoadProfile_WithGarbage_IsFresh() |
| SaveTests | method | StoreThenLoadProfile_WithStatsAndCompletedGoals_KeepsStatsGoalsAndUnlocks | 52 | public void StoreThenLoadProfile_WithStatsAndCompletedGoals_KeepsStatsGoalsAndUnlocks() |
| SaveTests | method | LoadProfile_FromAnOldSave_WithoutPlanted_HasAnEmptyPlantedSet_AndTheRestUnchanged | 69 | public void LoadProfile_FromAnOldSave_WithoutPlanted_HasAnEmptyPlantedSet_AndTheRestUnchanged() |
| SaveTests | method | StoreThenLoadProfile_WithPlantedSeeds_KeepsThemInOrder_AndDropsWhatIsNoSeed | 80 | public void StoreThenLoadProfile_WithPlantedSeeds_KeepsThemInOrder_AndDropsWhatIsNoSeed() |
| SaveTests | method | LoadProfile_WithIdsTheContentNoLongerHas_DropsThem | 96 | public void LoadProfile_WithIdsTheContentNoLongerHas_DropsThem() |
| SaveTests | method | ResetProfile_ErasesTheProfile_AndKeepsTheJournal | 110 | public void ResetProfile_ErasesTheProfile_AndKeepsTheJournal() |
| SaveTests | method | LoadJournal_WithGarbageString_ReturnsEmpty | 122 | public void LoadJournal_WithGarbageString_ReturnsEmpty() |
| SaveTests | method | LoadJournal_CorruptData_ReturnsEmptyJournalAndWarns | 131 | public void LoadJournal_CorruptData_ReturnsEmptyJournalAndWarns() |
| SaveTests | method | LoadProfile_CorruptData_ReturnsFreshProfileAndWarns | 140 | public void LoadProfile_CorruptData_ReturnsFreshProfileAndWarns() |
| SaveTests | method | LoadJournal_WithOlderShape_ReturnsEmpty | 149 | public void LoadJournal_WithOlderShape_ReturnsEmpty() |
| SaveTests | method | LoadJournal_WithNothingSaved_ReturnsEmpty | 158 | public void LoadJournal_WithNothingSaved_ReturnsEmpty() |
| SaveTests | method | StoreThenLoadJournal_WithAPairAndAHint_KeepsRecipesAndHints | 165 | public void StoreThenLoadJournal_WithAPairAndAHint_KeepsRecipesAndHints() |
| SaveTests | method | StoreThenLoadJournal_WithAThreeItemCombo_KeepsComboRecipes | 177 | public void StoreThenLoadJournal_WithAThreeItemCombo_KeepsComboRecipes() |
| SaveTests | method | LoadJournal_Phase1PairKeys_StillLoad | 186 | public void LoadJournal_Phase1PairKeys_StillLoad() |
| SaveTests | method | TutorialDone_DefaultsToFalse_AndRoundTrips | 193 | public void TutorialDone_DefaultsToFalse_AndRoundTrips() |
| SceneBakeTests | method | TutorialSteps_RedrawAndJournalSteps_MatchTheViews | 22 | public void TutorialSteps_RedrawAndJournalSteps_MatchTheViews() |
| SceneBakeTests | method | GameFlow_Baked_HasSparksField | 40 | public void GameFlow_Baked_HasSparksField() |
| SceneBakeTests | method | ScreenFx_Baked_HasFlashAndFadeSprites | 46 | public void ScreenFx_Baked_HasFlashAndFadeSprites() |
| SceneBakeTests | method | Window_Baked_HasPaneAndEveryEffectSprite_AndShowStartsAnEffect | 66 | public void Window_Baked_HasPaneAndEveryEffectSprite_AndShowStartsAnEffect() |
| SceneBakeTests | method | Tutorial_Baked_HasItsBoxArrowAndCellRoot_ClosedUntilAStepShows | 87 | public void Tutorial_Baked_HasItsBoxArrowAndCellRoot_ClosedUntilAStepShows() |
| SceneBakeTests | method | Reaction_Baked_HasEveryPart_AndBindHidesTheStageAndSwitchesTheOthers | 116 | public void Reaction_Baked_HasEveryPart_AndBindHidesTheStageAndSwitchesTheOthers() |
| SceneBakeTests | method | Story_Baked_HasEveryPart_AndTheRayFacesAreTheRaySprites | 150 | public void Story_Baked_HasEveryPart_AndTheRayFacesAreTheRaySprites() |
| ScrollRowsTests | method | Max_IsTwentyEightPerRowPastThree | 12 | public void Max_IsTwentyEightPerRowPastThree(int rows, int max) |
| ScrollRowsTests | method | Wheel_MovesHalfARow_ByTheSignOnly_AndStopsAtBothEnds | 15 | public void Wheel_MovesHalfARow_ByTheSignOnly_AndStopsAtBothEnds() |
| ScrollRowsTests | method | Thumb_Height_ByRowCount | 28 | public void Thumb_Height_ByRowCount(int rows, int thumb) |
| ScrollRowsTests | method | Thumb_NeverShorterThanTheMinimum_AndTravelsTheTrack | 31 | public void Thumb_NeverShorterThanTheMinimum_AndTravelsTheTrack() |
| ScrollRowsTests | method | Drag_FollowsThePointer_FromThePress_AndClamps | 40 | public void Drag_FollowsThePointer_FromThePress_AndClamps() |
| ScrollRowsTests | method | Drag_StaysADrag_OnceTheSlopIsPassed_EvenWhenThePointerComesBack | 52 | public void Drag_StaysADrag_OnceTheSlopIsPassed_EvenWhenThePointerComesBack() |
| ScrollRowsTests | method | Drag_ThreePx_IsStillATap | 64 | public void Drag_ThreePx_IsStillATap() |
| ScrollRowsTests | method | Clip_IsTheCellInsideTheViewport_AndNothingWhenOutside | 73 | public void Clip_IsTheCellInsideTheViewport_AndNothingWhenOutside() |
| ScrollRowsTests | method | Inside_PartialCell_OnlyForAWholeCell | 84 | public void Inside_PartialCell_OnlyForAWholeCell() |
| SettingsHapticsTests | method | Settings_StoredThenLoaded_RoundTrip | 28 | public void Settings_StoredThenLoaded_RoundTrip() |
| SettingsHapticsTests | method | Settings_NothingOrGarbageSaved_GivesDefaults | 37 | public void Settings_NothingOrGarbageSaved_GivesDefaults() |
| SettingsHapticsTests | method | Haptics_Plan_OnlyWhenEnabledAndSupported | 50 | public void Haptics_Plan_OnlyWhenEnabledAndSupported() |
| SettingsHapticsTests | method | Haptics_Pulse_ReachesTheSinkOnlyWhenAllowed | 60 | public void Haptics_Pulse_ReachesTheSinkOnlyWhenAllowed() |
| SettingsHapticsTests | method | Haptics_InTheEditor_IsNotSupported | 69 | public void Haptics_InTheEditor_IsNotSupported() |
| SettingsHapticsTests | method | AudioMute_TabHiddenThenShown_PausesThenResumes | 72 | public void AudioMute_TabHiddenThenShown_PausesThenResumes() |
| SettingsHapticsTests | method | AudioMute_AnyReason_Mutes | 84 | public void AudioMute_AnyReason_Mutes() |
| SettingsScrollViewTests | method | OnOpen_ScrollIsZero_AndTheFirstThreeRowsSitOnThePitch | 31 | public void OnOpen_ScrollIsZero_AndTheFirstThreeRowsSitOnThePitch() |
| SettingsScrollViewTests | method | ScrollTo_ClampsToTwentyEightPerRowPastThree_AndMovesTheRows | 41 | public void ScrollTo_ClampsToTwentyEightPerRowPastThree_AndMovesTheRows() |
| SettingsScrollViewTests | method | PartlyVisibleRow_Hit_ClippedToTheViewport | 52 | public void PartlyVisibleRow_Hit_ClippedToTheViewport() |
| SettingsScrollViewTests | method | VolumeRow_StepsOnATap_AndShowsNumberAndPips | 60 | public void VolumeRow_StepsOnATap_AndShowsNumberAndPips() |
| SettingsScrollViewTests | method | Drag_OnARow_ChangesNoValue | 72 | public void Drag_OnARow_ChangesNoValue() |
| SettingsScrollViewTests | method | EffectsRow_Tap_TurnsTheEffectsOffAndBackOn_AndSitsUnderCameraSway | 84 | public void EffectsRow_Tap_TurnsTheEffectsOffAndBackOn_AndSitsUnderCameraSway() |
| SettingsScrollViewTests | method | ScrollBar_ShowsOnlyWhenTheRowsOverflow_AndTheThumbFollows | 100 | public void ScrollBar_ShowsOnlyWhenTheRowsOverflow_AndTheThumbFollows() |
| SettingsSoundTests | method | Settings_SfxRow_StepsAndClamps | 17 | public void Settings_SfxRow_StepsAndClamps() |
| SettingsSoundTests | method | Settings_MusicRow_StepsAndClamps | 34 | public void Settings_MusicRow_StepsAndClamps() |
| SfxPlayerTests | method | SetUp | 15 | public void SetUp() |
| SfxPlayerTests | method | TearDown | 25 | public void TearDown() |
| SfxTests | method | ChainPitch_AlongAChain_Climbs | 14 | public void ChainPitch_AlongAChain_Climbs() |
| SfxTests | method | ChainPitch_PastTheCap_IsCapped | 23 | public void ChainPitch_PastTheCap_IsCapped() |
| SfxTests | method | Mix_Gain_Curve | 32 | public void Mix_Gain_Curve() |
| SfxTests | method | Play_WhenMuted_RespectsMute | 42 | public void Play_WhenMuted_RespectsMute() |
| SfxTests | method | Play_AnyCue_PassesGainAndPitch | 56 | public void Play_AnyCue_PassesGainAndPitch() |
| SfxTests | method | Play_VolumeZero_IsSilent | 68 | public void Play_VolumeZero_IsSilent() |
| SfxTests | method | ResetStatics_AfterChanges_RestoresVolumeAndSink | 78 | public void ResetStatics_AfterChanges_RestoresVolumeAndSink() |
| SfxTests | method | Cue_All_IsUnique | 87 | public void Cue_All_IsUnique() |
| SfxTests | method | VoiceGate_WhenFull_CapsAndSteals | 95 | public void VoiceGate_WhenFull_CapsAndSteals() |
| SfxTests | method | VoiceGate_RefusesSameCueInsideMinGap_AndFreesOnRelease | 109 | public void VoiceGate_RefusesSameCueInsideMinGap_AndFreesOnRelease() |
| SoundPlanTests | method | IntroMusic_ByScene_SilentOnlyInScene5 | 20 | public void IntroMusic_ByScene_SilentOnlyInScene5() |
| SoundPlanTests | method | Music_ByState_FollowsTheMixTable | 29 | public void Music_ByState_FollowsTheMixTable() |
| SoundPlanTests | method | Bed_ByState_FollowsTheMixTable | 41 | public void Bed_ByState_FollowsTheMixTable() |
| SoundPlanTests | method | Music_Depth5AndEndless_AreSilent | 50 | public void Music_Depth5AndEndless_AreSilent() |
| SoundPlanTests | method | Journal_InAnyContext_KeepsIt | 60 | public void Journal_InAnyContext_KeepsIt() |
| SoundPlanTests | method | Modifiers_PausedOrCutscene_DuckMusicAndBed | 71 | public void Modifiers_PausedOrCutscene_DuckMusicAndBed() |
| SoundPlanTests | method | Descent_AnyDepth_FadesMusicOutAndCrossfadesBed | 83 | public void Descent_AnyDepth_FadesMusicOutAndCrossfadesBed() |
| SoundPlanTests | method | Fade_AnyStep_NeverOvershoots | 90 | public void Fade_AnyStep_NeverOvershoots() |
| SoundPlanTests | method | Fade_ZeroSeconds_Snaps | 99 | public void Fade_ZeroSeconds_Snaps() |
| SoundPlanTests | method | Track_All_MatchesMixTable | 102 | public void Track_All_MatchesMixTable() |
| SparksTests | method | Step_MatchesTheOldPool_PositionAndFade | 32 | public void Step_MatchesTheOldPool_PositionAndFade() |
| SparksTests | method | Step_Dies_WhenItsLifeIsOver | 49 | public void Step_Dies_WhenItsLifeIsOver() |
| SparksTests | method | Trail_EmitsTheSameDensity_AtAnyFrameRate | 57 | public void Trail_EmitsTheSameDensity_AtAnyFrameRate(int hz) |
| SparksTests | method | Trail_IsOnePerFrame_At60Hz | 65 | public void Trail_IsOnePerFrame_At60Hz() |
| SparksTests | method | SparkMesh_SnapsCentres_ToWholePixels_AndKeepsHdrColours | 71 | public void SparkMesh_SnapsCentres_ToWholePixels_AndKeepsHdrColours() |
| SparksTests | method | Sparks_UsesOneLanePerSortingOrder_AndClearEmptiesThem | 97 | public void Sparks_UsesOneLanePerSortingOrder_AndClearEmptiesThem() |
| SparksTests | method | Sparks_SteadyState_AllocatesNothing | 115 | public void Sparks_SteadyState_AllocatesNothing() |
| StaticResetTests | method | ResetStatics_Loc_DropsChangedHandlersAndGoesBackToEnglish | 21 | public void ResetStatics_Loc_DropsChangedHandlersAndGoesBackToEnglish() |
| StaticResetTests | method | ResetStatics_PointerInput_ClearsRigHoverAndAnyPress | 36 | public void ResetStatics_PointerInput_ClearsRigHoverAndAnyPress() |
| StaticResetTests | method | ResetStatics_Haptics_RestoresEnabledAndClearsSink | 57 | public void ResetStatics_Haptics_RestoresEnabledAndClearsSink() |
| StaticResetTests | method | ResetStatics_Sfx_RestoresVolumeAndClearsSink | 67 | public void ResetStatics_Sfx_RestoresVolumeAndClearsSink() |
| StaticResetTests | method | ResetStatics_AudioMute_RestoresUnmuted | 76 | public void ResetStatics_AudioMute_RestoresUnmuted() |
| StaticResetTests | method | ResetStatics_SparkMesh_EmptiesTheMaterialCache | 91 | public void ResetStatics_SparkMesh_EmptiesTheMaterialCache() |
| StaticResetTests | method | ResetStatics_TiltShift_ForgetsCameras | 109 | public void ResetStatics_TiltShift_ForgetsCameras() |
| StaticResetTests | method | ResetStatics_RarityStars_DropsTheCachedGlyph | 124 | public void ResetStatics_RarityStars_DropsTheCachedGlyph() |
| StaticResetTests | method | ResetStatics_Art_ClearsTheLibrary | 138 | public void ResetStatics_Art_ClearsTheLibrary() |
| TestFx | method | DestroyLeftovers | 16 | public void DestroyLeftovers() |
| TestFx | method | Make | 23 | public static FxRefs Make(Transform parent) |
| TierScaleTests | method | TierDoubleCatalyst_CardInEveryLanguage_NamesTheTierOfItsRule | 18 | public void TierDoubleCatalyst_CardInEveryLanguage_NamesTheTierOfItsRule() |
| TierScaleTests | method | GiveDiscovery_EveryOptionAtEveryDepth_HasSomethingInItsTierRangeForANewPlayer | 43 | public void GiveDiscovery_EveryOptionAtEveryDepth_HasSomethingInItsTierRangeForANewPlayer() |
| TitleWeeklyTests | method | AskWeekly_TitlePrefab_ShowsTheCodeAndPlayItAnswersTrue | 15 | public void AskWeekly_TitlePrefab_ShowsTheCodeAndPlayItAnswersTrue() |
| TitleWeeklyTests | method | AskWeekly_NewRun_AnswersFalse | 40 | public void AskWeekly_NewRun_AnswersFalse() |
| TitleWeeklyTests | method | AskCheckpoint_TitlePrefab_NamesTheDepthAndFromDepthAnswersTrue | 60 | public void AskCheckpoint_TitlePrefab_NamesTheDepthAndFromDepthAnswersTrue() |
| TitleWeeklyTests | method | Open_SomeGoalsDone_TheProgressLineNamesTheLevel | 86 | public void Open_SomeGoalsDone_TheProgressLineNamesTheLevel() |
| TutorialAreaTests | method | Grow_EachMarginSide_AddsSeparately | 10 | public void Grow_EachMarginSide_AddsSeparately() |
| TutorialAreaTests | method | ArtRect_OfWorldCentre_IsTheCentredArtRect | 17 | public void ArtRect_OfWorldCentre_IsTheCentredArtRect() |
| TutorialFlowTests | method | Union_WithNoHoles_IsTheWholeCanvas_SoATextOnlyStepDimsEverythingAndDrawsNoRim | 34 | public void Union_WithNoHoles_IsTheWholeCanvas_SoATextOnlyStepDimsEverythingAndDrawsNoRim() |
| TutorialFlowTests | method | Union_OfHoles_IsTheirBoundingBox | 41 | public void Union_OfHoles_IsTheirBoundingBox() |
| TutorialFlowTests | method | Blocks_ADarkStep_EvenWithoutLockPad_SoTheDimNeverLetsAClickThrough | 48 | public void Blocks_ADarkStep_EvenWithoutLockPad_SoTheDimNeverLetsAClickThrough() |
| TutorialFlowTests | method | Blocks_ForEveryDarkStepOfTheSequence_IsTrue | 56 | public void Blocks_ForEveryDarkStepOfTheSequence_IsTrue() |
| TutorialFlowTests | method | Plan_FreshSave_RunsTheTutorial | 62 | public void Plan_FreshSave_RunsTheTutorial() |
| TutorialFlowTests | method | Plan_JournalWithEntries_AsksOnce | 68 | public void Plan_JournalWithEntries_AsksOnce() |
| TutorialFlowTests | method | MarkDone_AfterSkip_SetsTutorialDone | 76 | public void MarkDone_AfterSkip_SetsTutorialDone() |
| TutorialFlowTests | method | AnswerSkipQuestion_Skip_MarksDoneAndStartsTheRunWithoutAReplay | 85 | public void AnswerSkipQuestion_Skip_MarksDoneAndStartsTheRunWithoutAReplay() |
| TutorialFlowTests | method | AnswerSkipQuestion_PlayIt_ReplaysInTheSandboxAndLeavesTheSaveAlone | 95 | public void AnswerSkipQuestion_PlayIt_ReplaysInTheSandboxAndLeavesTheSaveAlone() |
| TutorialFlowTests | method | ScriptedTrials_Shown_Equal66_0_46_276 | 119 | public void ScriptedTrials_Shown_Equal66_0_46_276() |
| TutorialFlowTests | method | HowToPlay_ThrowawayJournalAndProfile_LeavesStorageByteIdentical | 128 | public void HowToPlay_ThrowawayJournalAndProfile_LeavesStorageByteIdentical() |
| TutorialFlowTests | method | ChooseEventOption_EmptiesEventOptions_SoViewsMustKeepTheChosenOption | 148 | public void ChooseEventOption_EmptiesEventOptions_SoViewsMustKeepTheChosenOption() |
| TutorialStepsBakeTests | field | BaselinePath | 19 | public const string BaselinePath = |
| TutorialStepsBakeTests | property | AllStepIds | 22 | public static readonly string[] AllStepIds = |
| TutorialStepsBakeTests | method | EveryStepId_UsedByTheScript_ExistsInTheSequence | 40 | public void EveryStepId_UsedByTheScript_ExistsInTheSequence() |
| TutorialStepsBakeTests | method | StepsShownWithoutAHub_InTheScript_NeverLightTheEventHub | 57 | public void StepsShownWithoutAHub_InTheScript_NeverLightTheEventHub() |
| TutorialStepsBakeTests | method | EveryStep_TextKey_HasEnglishAndVietnamese | 73 | public void EveryStep_TextKey_HasEnglishAndVietnamese() |
| TutorialStepsBakeTests | method | EveryStep_Areas_HaveAHoleAndEveryFixedRegionHasASize | 86 | public void EveryStep_Areas_HaveAHoleAndEveryFixedRegionHasASize() |
| TutorialStepsBakeTests | method | HoleOf_EveryRegion_IsNamedAfterIt | 97 | public void HoleOf_EveryRegion_IsNamedAfterIt() |
| TutorialStepsBakeTests | method | SlotOf_BenchRegion_IsItsTileIndex | 107 | public void SlotOf_BenchRegion_IsItsTileIndex() |
| TutorialStepsBakeTests | method | EveryStep_Rects_EqualTheBaseline | 114 | public void EveryStep_Rects_EqualTheBaseline() |
| TutorialStepsBakeTests | method | ClickRules_PassFlags_MatchTheOldBehaviour | 132 | public void ClickRules_PassFlags_MatchTheOldBehaviour() |
| TutorialTests | method | Satchel_Take_PullsANamedCard_FromDrawOrDiscard | 19 | public void Satchel_Take_PullsANamedCard_FromDrawOrDiscard() |
| TutorialTests | method | Deal_ReplacesTheStartingHand_AndKeepsTheSatchelWhole | 47 | public void Deal_ReplacesTheStartingHand_AndKeepsTheSatchelWhole() |
| TutorialTests | method | Deal_AfterMakingADiscovery_KeepsTheRack | 57 | public void Deal_AfterMakingADiscovery_KeepsTheRack() |
| TutorialTests | method | Deal_Refuses_TooManyCopies_NonStarters_LockedStarters_AndABusyBench | 67 | public void Deal_Refuses_TooManyCopies_NonStarters_LockedStarters_AndABusyBench() |
| TutorialTests | method | QuietBefore_HoldsAspectsAndEventsBack_UntilThatDepth | 83 | public void QuietBefore_HoldsAspectsAndEventsBack_UntilThatDepth() |
| TutorialTests | method | FirstOffer_IsFixed_ForTheFirstOfferOnly | 111 | public void FirstOffer_IsFixed_ForTheFirstOfferOnly() |
| TutorialTests | method | FirstOffer_WithALockedCatalystNamed_LeavesOutLockedCatalysts | 124 | public void FirstOffer_WithALockedCatalystNamed_LeavesOutLockedCatalysts() |
| TutorialTests | method | Preview_ScoresALayout_AndChangesNothing | 143 | public void Preview_ScoresALayout_AndChangesNothing() |
| TutorialTests | method | ScoreParts_SplitsAScore_IntoItsFactors | 159 | public void ScoreParts_SplitsAScore_IntoItsFactors() |
| TutorialTests | method | Trial1_EmberCoalAndDeepTear_MakeSteamWisp_For66 | 185 | public void Trial1_EmberCoalAndDeepTear_MakeSteamWisp_For66() |
| TutorialTests | method | Trial2_GlowmossAndIronOre_Fizzle_SpendATrial_AndHintPotionOnGlowmoss | 200 | public void Trial2_GlowmossAndIronOre_Fizzle_SpendATrial_AndHintPotionOnGlowmoss() |
| TutorialTests | method | Trial3_Chain_SkyIronThenStarmetalOre_46And276_ClearsDepth1 | 214 | public void Trial3_Chain_SkyIronThenStarmetalOre_46And276_ClearsDepth1() |
| TutorialTests | method | Depth2_CatalystTrial_ShowsTheCatalyst | 235 | public void Depth2_CatalystTrial_ShowsTheCatalyst(string catalyst, long score, double bonus) |
| TutorialTests | method | Script_IsTheSame_WhateverTheSeed | 251 | public void Script_IsTheSame_WhateverTheSeed() |
| TutorialTests | method | CatalystTrial_CoversTheOffer_AndNothingElse | 262 | public void CatalystTrial_CoversTheOffer_AndNothingElse() |
| TutorialTests | method | ShouldRun_TutorialDoneFlag_RunsOnlyUntilDone | 270 | public void ShouldRun_TutorialDoneFlag_RunsOnlyUntilDone(bool done, bool expected) |
| TutorialTests | method | Plan_DoneFlagAndJournal_PicksRunAskSkipOrNone | 278 | public void Plan_DoneFlagAndJournal_PicksRunAskSkipOrNone(bool done, int journalEntries, TutorialPlan expected) |
| TutorialTests | method | Plan_NotDone_RunsExactlyWhenShouldRunAndTheJournalIsEmpty | 282 | public void Plan_NotDone_RunsExactlyWhenShouldRunAndTheJournalIsEmpty(int journalEntries) |
| AutoplayTraceTests | property | Result | 15 | sealed class Result |
| AutoplayTraceTests | method | Autoplay_Seed11_MatchesBaseline | 43 | public IEnumerator Autoplay_Seed11_MatchesBaseline() |
| AutoplayTraceTests | method | Autoplay_Seed22_MatchesBaseline | 55 | public IEnumerator Autoplay_Seed22_MatchesBaseline() |
| AutoplayTraceTests | method | Autoplay_Seed33_MatchesBaseline | 67 | public IEnumerator Autoplay_Seed33_MatchesBaseline() |
| CheckpointFlowTests | method | Begin_ACheckpointKept_OffersItAndFromDepthStartsThere | 47 | public IEnumerator Begin_ACheckpointKept_OffersItAndFromDepthStartsThere() |
| DescentTests | method | UnloadMain | 24 | public IEnumerator UnloadMain() |
| DescentTests | method | Descent_NightBeforeNewPicture_AndEverythingBackAtRest | 72 | public IEnumerator Descent_NightBeforeNewPicture_AndEverythingBackAtRest() |
| RenderSampler | field | Samples | 56 | public readonly List<Vector3[]> Samples = new List<Vector3[]>() |
| RenderSampler | field | Probed | 58 | public readonly List<string> Probed = new List<string>() |
| RenderSampler | field | Paused | 59 | public bool On, Paused |
| RenderSampler | ctor | RenderSampler | 61 | public RenderSampler(Camera c, Camera w, Transform q, Transform r, Func<string> p) |
| RenderSampler | method | Dispose | 68 | public void Dispose() |
| FullSlotsTests | method | UnloadMain | 24 | public IEnumerator UnloadMain() |
| FullSlotsTests | method | Autoplay_OfferAfterADepthWithEverySlotHeld_PassesItAndGoesOn | 95 | public IEnumerator Autoplay_OfferAfterADepthWithEverySlotHeld_PassesItAndGoesOn() |
| FullSlotsTests | method | Player_EventGiftWithEverySlotHeld_OpensTheBench | 163 | public IEnumerator Player_EventGiftWithEverySlotHeld_OpensTheBench() |
| ErrorLog | field | Errors | 38 | public readonly System.Collections.Generic.List<string> Errors = new System.Collections.Generic.List<string>() |
| ErrorLog | ctor | ErrorLog | 39 | public ErrorLog() |
| ErrorLog | method | Dispose | 46 | public void Dispose() |
| IntroTests | method | UnloadMain | 24 | public IEnumerator UnloadMain() |
| ManagerBootTests | method | UnloadMain | 14 | public IEnumerator UnloadMain() |
| ManagerBootTests | method | Load_MainScene_EveryDataManagerIsUp | 17 | public IEnumerator Load_MainScene_EveryDataManagerIsUp() |
| ManagerBootTests | method | Sandbox_BeginThenEnd_RestoresTheRealJournalAndProfile | 36 | public IEnumerator Sandbox_BeginThenEnd_RestoresTheRealJournalAndProfile() |
| ManagerBootTests | method | Load_TwiceInOnePlaySession_ManagersAreTheSecondScenes | 60 | public IEnumerator Load_TwiceInOnePlaySession_ManagersAreTheSecondScenes() |
| ManagerBootTests | method | Load_MainScene_LogsNoErrorAndReachesTheTitle | 82 | public IEnumerator Load_MainScene_LogsNoErrorAndReachesTheTitle() |
| MainScene | field | Name | 18 | public const string Name = |
| MainScene | method | Load | 20 | public static IEnumerator Load() |
| MainScene | method | Unload | 27 | public static IEnumerator Unload() |
| MainScene | method | Find | 33 | public static T Find<T>() where T : Object |
| PrefsSnapshot | field | Today | 45 | public static readonly System.DateTime Today = new System.DateTime(2026, 12, 7, 12, 0, 0, System.DateTimeKind.Utc) |
| PrefsSnapshot | ctor | PrefsSnapshot | 48 | public PrefsSnapshot(bool introSeen, bool tutorialDone, bool weeklyAsked = true) |
| PrefsSnapshot | method | Dispose | 61 | public void Dispose() |
| TraceRecorder | field | Lines | 75 | public readonly List<string> Lines = new List<string>() |
| TraceRecorder | ctor | TraceRecorder | 77 | public TraceRecorder() |
| TraceRecorder | method | Has | 83 | public bool Has(string prefix) |
| TraceRecorder | method | UpTo | 86 | public List<string> UpTo(string prefix) |
| TraceRecorder | method | Dispose | 92 | public void Dispose() |
| Baseline | method | Check | 100 | public static void Check(string file, IReadOnlyList<string> lines) |
| ResumeRunTests | method | CloseThePage_ThenContinue_TheSameRunIsOnTheBench | 30 | public IEnumerator CloseThePage_ThenContinue_TheSameRunIsOnTheBench() |
| SfxTraceTests | property | Result | 17 | sealed class Result |
| SfxTraceTests | method | Chain_OfReactions_EscalatesPitch | 61 | public IEnumerator Chain_OfReactions_EscalatesPitch() |
| SfxTraceTests | method | Fizzle_PlaysFizzle_AndItsHintAfterIt | 73 | public IEnumerator Fizzle_PlaysFizzle_AndItsHintAfterIt() |
| SfxTraceTests | method | RunEnd_OnLoss_PlaysLoseOnce | 84 | public IEnumerator RunEnd_OnLoss_PlaysLoseOnce() |
| SfxTraceTests | method | Discover_StingerOncePerDiscovery | 94 | public IEnumerator Discover_StingerOncePerDiscovery() |
| SfxTraceTests | method | Discover_Skipped_StillOneStinger | 97 | public IEnumerator Discover_Skipped_StillOneStinger() |
| SfxTraceTests | method | Descend_EachDescent_PlaysOneCue | 100 | public IEnumerator Descend_EachDescent_PlaysOneCue() |
| SfxTraceTests | method | DepthCleared_PulsesOncePerDescent_AndNotAtRunStart | 110 | public IEnumerator DepthCleared_PulsesOncePerDescent_AndNotAtRunStart() |
| SingletonTests | property | sealed class Probe : Singleton<Probe> | 11 | sealed class Probe : Singleton<Probe> |
| SingletonTests | method | DestroyLeftoverProbes | 14 | public void DestroyLeftoverProbes() |
| SingletonTests | method | Instance_AfterAwake_IsThatComponent | 20 | public IEnumerator Instance_AfterAwake_IsThatComponent() |
| SingletonTests | method | Awake_SecondInstance_IsRemovedAndTheFirstStays | 35 | public IEnumerator Awake_SecondInstance_IsRemovedAndTheFirstStays() |
| SingletonTests | method | OnDestroy_TheInstance_ClearsIt | 51 | public IEnumerator OnDestroy_TheInstance_ClearsIt() |
| SingletonTests | method | ResetStatics_AfterAStop_ForgetsEveryInstance | 65 | public IEnumerator ResetStatics_AfterAStop_ForgetsEveryInstance() |
| TutorialTraceTests | method | Tutorial_AutoDriven_MatchesBaseline | 18 | public IEnumerator Tutorial_AutoDriven_MatchesBaseline() |
| WeeklyRunFlowTests | method | Begin_AWeekNotYetAsked_OffersTheWeeksRunAndPlaysIt | 25 | public IEnumerator Begin_AWeekNotYetAsked_OffersTheWeeksRunAndPlaysIt() |
| WinReloadTests | method | WinByAWorldSeed_Reload_PlantedHoldsTheSeed_AndTheSeedTabExists | 21 | public IEnumerator WinByAWorldSeed_Reload_PlantedHoldsTheSeed_AndTheSeedTabExists() |

## Materials
| id | name | kind | tier | reactivity |
|---|---|---|---|---|
| ember_coal | Ember Coal | Ore | 0 | 9 |
| deep_tear | Deep Tear | Potion | 0 | 4 |
| glowmoss | Glowmoss | Plant | 0 | 2 |
| moondust | Moondust | Powder | 0 | 7 |
| iron_ore | Iron Ore | Ore | 0 | 3 |
| bone_ash | Bone Ash | Powder | 0 | 5 |
| sunbloom | Sunbloom | Plant | 0 | 6 |
| wyrm_fang | Wyrm Fang | Beast | 0 | 8 |
| steam_wisp | Steam Wisp | Beast | 3 | 8 |
| sky_iron | Sky Iron | Metal | 2 | 3 |
| sulfur | Sulfur | Powder | 3 | 9 |
| frost_salt | Frost Salt | Crystal | 1 | 2 |
| verdant_tonic | Verdant Tonic | Potion | 3 | 5 |
| moonpetal | Moonpetal | Plant | 2 | 4 |
| dusk_cap | Dusk Cap | Plant | 1 | 1 |
| pixie_wing | Pixie Wing | Beast | 2 | 7 |
| dragon_scale | Dragon Scale | Beast | 1 | 2 |
| dragon_blood | Dragon Blood | Potion | 1 | 10 |
| quicksilver | Quicksilver | Metal | 2 | 6 |
| mandrake | Mandrake | Plant | 2 | 3 |
| hearth_glass | Hearth Glass | Crystal | 1 | 6 |
| wyrm_ichor | Wyrm Ichor | Potion | 3 | 4 |
| forge_slag | Forge Slag | Ore | 1 | 1 |
| primal_bloom | Primal Bloom | Plant | 2 | 10 |
| gold_ingot | Gold Ingot | Metal | 4 | 2 |
| cinnabar | Cinnabar | Crystal | 4 | 7 |
| humstone | Humstone | Crystal | 4 | 5 |
| storm_glass | Storm Glass | Crystal | 6 | 9 |
| basilisk_eye | Basilisk Eye | Beast | 4 | 6 |
| unicorn_horn | Unicorn Horn | Beast | 6 | 3 |
| lifewater | Lifewater | Potion | 5 | 1 |
| nightshade_ink | Nightshade Ink | Potion | 5 | 8 |
| starmetal_ore | Starmetal Ore | Ore | 5 | 4 |
| thunder_ingot | Thunder Ingot | Metal | 6 | 10 |
| witch_salve | Witch Salve | Potion | 6 | 3 |
| chimera_hide | Chimera Hide | Beast | 4 | 7 |
| phoenix_feather | Phoenix Feather | Beast | 8 | 10 |
| star_shard | Star Shard | Crystal | 9 | 6 |
| red_tincture | Red Tincture | Potion | 8 | 3 |
| aurora_dust | Aurora Dust | Powder | 7 | 8 |
| seer_s_orb | Seer's Orb | Crystal | 8 | 2 |
| sun_amalgam | Sun Amalgam | Metal | 9 | 5 |
| void_pearl | Void Pearl | Crystal | 9 | 1 |
| titan_alloy | Titan Alloy | Metal | 9 | 9 |
| dream_spore | Dream Spore | Plant | 7 | 7 |
| everflame | Everflame | Potion | 10 | 9 |
| heaven_s_ash | Heaven's Ash | Powder | 10 | 1 |
| living_gold | Living Gold | Metal | 11 | 4 |
| azoth | Azoth | Potion | 10 | 7 |
| philosopher_s_salt | Philosopher's Salt | Powder | 11 | 6 |
| chrysopoeia | Chrysopoeia | Metal | 10 | 2 |
| worldseed_flowing | Flowing Worldseed | Crystal | 12 | 10 |
| worldseed_burning | Burning Worldseed | Crystal | 12 | 10 |
| worldseed_keeping | Keeping Worldseed | Crystal | 12 | 10 |
| salt_crystal | Salt Crystal | Crystal | 0 | 5 |
| copper_filings | Copper Filings | Metal | 0 | 5 |
| grave_beetle | Grave Beetle | Beast | 0 | 4 |
| lightning_sand | Lightning Sand | Powder | 0 | 10 |
| hollow_bone | Hollow Bone | Beast | 0 | 1 |
| brine | Brine | Potion | 1 | 3 |
| verdigris | Verdigris | Powder | 3 | 6 |
| carapace | Carapace | Beast | 1 | 2 |
| static_dust | Static Dust | Powder | 3 | 9 |
| marrow | Marrow | Potion | 2 | 3 |
| spark_quartz | Spark Quartz | Crystal | 3 | 8 |
| bronze | Bronze | Metal | 4 | 4 |
| lye | Lye | Potion | 5 | 7 |
| blue_vitriol | Blue Vitriol | Crystal | 4 | 5 |
| tempest_glass | Tempest Glass | Crystal | 6 | 10 |
| scarab_amulet | Scarab Amulet | Metal | 5 | 3 |
| ossuary_dust | Ossuary Dust | Powder | 5 | 6 |
| thunderstone | Thunderstone | Ore | 6 | 9 |
| quickfire | Quickfire | Potion | 5 | 8 |
| stormcaller_rod | Stormcaller Rod | Metal | 9 | 9 |
| reliquary_bone | Reliquary Bone | Beast | 8 | 3 |
| salt_of_ages | Salt of Ages | Powder | 8 | 5 |
| ball_lightning | Ball Lightning | Potion | 7 | 10 |
| grave_lantern | Grave Lantern | Crystal | 7 | 4 |
| green_bronze | Green Bronze | Metal | 7 | 7 |
| thunder_heart | Thunder Heart | Beast | 11 | 10 |
| ossuary_crown | Ossuary Crown | Metal | 11 | 2 |
| storm_philter | Storm Philter | Potion | 11 | 8 |
| copper_sun | Copper Sun | Crystal | 10 | 6 |

## Recipes
| items | minReactivity | result |
|---|---|---|
| ember_coal, deep_tear | 0 | steam_wisp |
| ember_coal, iron_ore | 0 | sky_iron |
| ember_coal, bone_ash | 0 | sulfur |
| deep_tear, moondust | 0 | frost_salt |
| deep_tear, glowmoss | 0 | verdant_tonic |
| sunbloom, deep_tear | 0 | verdant_tonic |
| glowmoss, moondust | 0 | moonpetal |
| glowmoss, bone_ash | 0 | dusk_cap |
| wyrm_fang, glowmoss | 0 | dusk_cap |
| sunbloom, moondust | 0 | pixie_wing |
| wyrm_fang, iron_ore | 0 | dragon_scale |
| wyrm_fang, deep_tear | 0 | dragon_blood |
| iron_ore, moondust | 0 | quicksilver |
| sunbloom, bone_ash | 0 | mandrake |
| sky_iron, sulfur | 10 | gold_ingot |
| quicksilver, sulfur | 10 | cinnabar |
| frost_salt, moonpetal | 10 | humstone |
| steam_wisp, frost_salt | 10 | storm_glass |
| dragon_blood, dragon_scale | 10 | basilisk_eye |
| pixie_wing, moonpetal | 10 | unicorn_horn |
| mandrake, verdant_tonic | 10 | lifewater |
| dusk_cap, quicksilver | 10 | nightshade_ink |
| sky_iron, moondust | 10 | starmetal_ore |
| quickfire, lifewater | 14 | phoenix_feather |
| starmetal_ore, humstone | 14 | star_shard |
| cinnabar, lifewater | 14 | red_tincture |
| unicorn_horn, storm_glass | 14 | aurora_dust |
| basilisk_eye, nightshade_ink | 14 | seer_s_orb |
| gold_ingot, cinnabar | 14 | sun_amalgam |
| phoenix_feather, red_tincture | 22 | everflame |
| star_shard, aurora_dust | 22 | heaven_s_ash |
| seer_s_orb, sun_amalgam | 22 | living_gold |
| star_shard, red_tincture | 22 | azoth |
| azoth, living_gold, heaven_s_ash | 30 | worldseed_flowing |
| everflame, heaven_s_ash, chrysopoeia | 30 | worldseed_burning |
| ember_coal, moondust, bone_ash | 0 | hearth_glass |
| wyrm_fang, deep_tear, sunbloom | 0 | wyrm_ichor |
| ember_coal, iron_ore, bone_ash, moondust | 0 | forge_slag |
| glowmoss, sunbloom, deep_tear, moondust, bone_ash | 0 | primal_bloom |
| sky_iron, steam_wisp, ember_coal | 10 | thunder_ingot |
| mandrake, dusk_cap, deep_tear, glowmoss | 10 | witch_salve |
| dragon_scale, pixie_wing, wyrm_fang | 10 | chimera_hide |
| storm_glass, humstone | 14 | void_pearl |
| gold_ingot, starmetal_ore, bronze | 14 | titan_alloy |
| lifewater, nightshade_ink, glowmoss, sunbloom, moondust | 14 | dream_spore |
| red_tincture, aurora_dust, salt_of_ages | 22 | philosopher_s_salt |
| sun_amalgam, phoenix_feather | 22 | chrysopoeia |
| void_pearl, unicorn_horn | 22 | azoth |
| phoenix_feather, ball_lightning | 22 | everflame |
| aurora_dust, reliquary_bone | 22 | heaven_s_ash |
| hearth_glass, steam_wisp | 10 | storm_glass |
| thunder_ingot, humstone | 14 | star_shard |
| chimera_hide, gold_ingot | 14 | phoenix_feather |
| void_pearl, titan_alloy | 22 | living_gold |
| philosopher_s_salt, chrysopoeia, living_gold | 30 | worldseed_keeping |
| wyrm_ichor, forge_slag | 10 | cinnabar |
| primal_bloom, verdant_tonic | 10 | lifewater |
| witch_salve, basilisk_eye | 14 | seer_s_orb |
| dream_spore, titan_alloy | 22 | chrysopoeia |
| salt_crystal, deep_tear | 0 | brine |
| copper_filings, bone_ash | 0 | verdigris |
| grave_beetle, iron_ore | 0 | carapace |
| lightning_sand, moondust | 0 | static_dust |
| hollow_bone, sunbloom | 0 | marrow |
| lightning_sand, salt_crystal | 0 | spark_quartz |
| hollow_bone, grave_beetle | 0 | carapace |
| grave_beetle, bone_ash, deep_tear | 0 | marrow |
| copper_filings, sky_iron | 10 | bronze |
| brine, bone_ash | 10 | lye |
| verdigris, brine | 10 | blue_vitriol |
| spark_quartz, static_dust | 10 | tempest_glass |
| carapace, copper_filings | 10 | scarab_amulet |
| marrow, bone_ash, carapace | 10 | ossuary_dust |
| static_dust, forge_slag | 10 | thunderstone |
| spark_quartz, ember_coal | 10 | quickfire |
| salt_crystal, verdigris | 10 | blue_vitriol |
| grave_beetle, moonpetal, hollow_bone | 10 | ossuary_dust |
| tempest_glass, bronze | 14 | stormcaller_rod |
| scarab_amulet, ossuary_dust, lye | 14 | reliquary_bone |
| lye, blue_vitriol | 14 | salt_of_ages |
| quickfire, thunderstone | 14 | ball_lightning |
| ossuary_dust, scarab_amulet, glowmoss | 14 | grave_lantern |
| bronze, primal_bloom | 14 | green_bronze |
| stormcaller_rod, ball_lightning, phoenix_feather | 22 | thunder_heart |
| reliquary_bone, grave_lantern, void_pearl | 22 | ossuary_crown |
| ball_lightning, salt_of_ages, aurora_dust | 22 | storm_philter |
| green_bronze, sun_amalgam | 22 | copper_sun |
| lightning_sand, hearth_glass | 10 | storm_glass |

## Lists
- catalysts: bellows, bestiary, heart_tile, first_spark, crooked_mirror, hourglass, deep_satchel, eureka_lens, resonant_slab, quiet_bench, herbarium, alembic, wide_crucible, quick_hands, grain_of_gold, tier_seeker, hearth_habit, second_wind, warm_bench, salvage, cascade, descent, tinkers_eye, bottomless_satchel, philosophers_fire, last_breath, spark_vial, borrowed_hourglass, spilled_satchel, keepers_loan, lens_of_first_light, rolling_ember, crooked_shard, bright_coal
- aspects: doubled_tile, anchor_tile, heated_tile, echo_tile, attuned_tile, seed_tile, fallow_tile, heavy_tile, cold_tile, volatile_tile, greedy_bench, bridge, open_bench, kiln_tile, crossroads, pivot_tile
- events: cracked_altar, tilted_workbench, old_ledger, hungry_furnace, dripping_well, shifting_bench, smugglers_crate, forgotten_satchel, glinting_seam, sealed_shrine, quiet_shrine, damp_air, falling_grit, cold_draft, warm_stone, quiet_room, names_in_wall, warm_roots, pinned_note, kindled_brazier, echoing_vault, mirror_pool, roots_across_floor, cleared_floor, keepers_mark, cold_snap, heavy_air
- goals: g_depth2, g_runs3, g_ignite25, g_combo4, g_journal20, g_chain3, g_journal10, g_depth3, g_runs10, g_ignite100, g_depth4, g_runs25, g_ignite300, g_chain4, g_combo5, g_journal30, g_big1500, g_win1, g_win5, g_noredraw, g_ignite1000, g_journalfull
