# Graph Report - Assets  (2026-12-01)

## Corpus Check
- 233 files · ~169,904 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1350 file(s) not represented in the graph (top: .meta 989, .asset 281, .shader 24)
- WARNING: 1350 of 1891 files seen (71%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3496 nodes · 12461 edges · 128 communities (88 shown, 40 thin omitted)
- Extraction: 82% EXTRACTED · 18% INFERRED · 0% AMBIGUOUS · INFERRED: 2201 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `1e9263ab`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- ContentDb
- RunState
- Profile
- Phase3Tests
- Athanor.Gameplay
- DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest
- GameManager
- LayoutPinTests
- Label
- Loc.T
- PrefabFixture
- Athanor.Game
- JournalView
- unityengine
- TutorialManager
- CatalystChoiceView
- SpriteRenderer
- Test
- AutoPlayer
- Athanor.Tests
- TitleView
- Color
- CardView
- RunState.Ignite
- Newcomer
- RunManager
- Vector2
- Clickable
- ScreenFlow
- GameObject
- BenchRules
- List
- IgniteTests
- SimpleCutscene.Descent
- HudView
- BenchView
- TutorialRegion
- ScrollDrag
- LoopPlayer
- SparkMesh
- Vector3
- SimpleCutscene
- IEnumerator
- PauseMenu
- ChainTests
- Lang
- TearDown
- TutorialSequence
- JournalViewPagingTests.Open
- Rect
- IgniteSequence
- Sparks
- RarityTests
- ContentAssets.Data
- Loc.Set
- DepthRig
- Settings.FromJson
- EditorGlobals.Inject
- DepthMath
- CatalystEffect
- LangTests
- DepthLookTests
- SfxPlayer
- Px.At
- SoundPlan.Music
- SfxLibraryBuilder.Build
- MenuItem
- ContentDatabase
- DepthMood
- Editor
- AudioMute
- Physics.CreateDOTweenPathTween
- TestCase
- TutorialTests
- Dictionary
- AspectEffect
- Camera
- ContentNames
- ContentEnums.cs
- Sprite
- AmbienceSpotsTests
- Loc
- EventOp
- EffectOp
- Satchel
- DepthTable
- TileView
- FlowState
- GoalsView
- JournalSeedPageTests.Open
- EventNeed
- TutorialGate.Plan
- SettingsScrollTool
- Json
- ContentDatabaseTests
- FlipbookImporter
- GoalStat
- RulesTests
- SettingsHapticsTests
- SettingsScrollViewTests
- Kind
- Bench
- ContentEnumTests
- TextAsset
- Haptics.Pulse
- CameraSway
- KindOrNone
- RarityId
- AutoHookTests
- SparkParticles
- TipKind
- RunOverDepthTests
- EventType
- SpriteImportRules
- LayoutData
- Light2D
- AutoMove
- RunPhase
- TierThresholdTests
- WebBuild
- FontBuilder
- EventNeedType
- IntroTimeline.cs
- IgniteSequenceTests

## God Nodes (most connected - your core abstractions)
1. `ContentDb` - 304 edges
2. `RunState` - 201 edges
3. `Journal` - 166 edges
4. `Athanor.Game` - 158 edges
5. `Phase3Tests` - 129 edges
6. `GameManager` - 114 edges
7. `Athanor.Gameplay` - 113 edges
8. `JournalView` - 98 edges
9. `TitleView` - 92 edges
10. `Athanor.Tests` - 81 edges

## Surprising Connections (you probably didn't know these)
- `RunState` --defines--> `CanIgnite`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `RunState` --defines--> `Target`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `Newcomer` --references--> `AutoPlayer`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/AutoPlayer.cs
- `Newcomer` --references--> `ContentDb`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/ContentDb.cs
- `Newcomer` --references--> `Journal`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/Journal.cs

## Import Cycles
- None detected.

## Communities (128 total, 40 thin omitted)

### Community 0 - "ContentDb"
Cohesion: 0.05
Nodes (19): GoalData, RecipeData, RulesData, ContentDb, Aspects, Catalysts, Events, FinalDepth (+11 more)

### Community 1 - "RunState"
Cohesion: 0.05
Nodes (38): Journal, Hints, KnownPairs, RunOptions, Unlocks, Count, RunState, AspectOffer (+30 more)

### Community 2 - "Profile"
Cohesion: 0.06
Nodes (19): Save, IntroSeen, TutorialDone, ProgressManager, Db, Journal, Profile, RunUnlocks (+11 more)

### Community 3 - "Phase3Tests"
Cohesion: 0.08
Nodes (5): ScoreContext, AspectData, ContentData, Phase3Tests, WalkOn

### Community 4 - "Athanor.Gameplay"
Cohesion: 0.05
Nodes (3): Athanor.Gameplay, Cue, RewardKinds

### Community 5 - "DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest"
Cohesion: 0.08
Nodes (18): Singletons, AutoplayTraceTests, Result, DescentTests, RenderSampler, IntroTests, ManagerBootTests, Baseline (+10 more)

### Community 6 - "GameManager"
Cohesion: 0.04
Nodes (32): GameManager, Bench, Db, Flow, IntroScene, Journal, JournalView, Paused (+24 more)

### Community 7 - "LayoutPinTests"
Cohesion: 0.08
Nodes (7): Palette, RarityColors, LayoutPinTests, MainSceneFixture, SceneBakeTests, SfxBakeTests, SoundBakeTests

### Community 8 - "Label"
Cohesion: 0.05
Nodes (26): IntroSceneTool, JournalPrefabTool, RarityStarsTool, FontKind, Body, Logo, Name, Numeral (+18 more)

### Community 9 - "Loc.T"
Cohesion: 0.06
Nodes (12): IntroTimeline, Wording, Marker, Warm, Item, MaterialData, JournalPage, StarterKey (+4 more)

### Community 10 - "PrefabFixture"
Cohesion: 0.16
Nodes (3): Settings, PrefabBakeTests, PrefabFixture

### Community 12 - "JournalView"
Cohesion: 0.06
Nodes (30): Grid, JournalView, BandTitle, CloseClick, Faded, GroupLabel, HintsRect, IndexRect (+22 more)

### Community 14 - "TutorialManager"
Cohesion: 0.08
Nodes (11): TutorialHole, FixedRect, Region, TutorialManager, Finished, Sequence, Trial, TutorialTrial (+3 more)

### Community 15 - "CatalystChoiceView"
Cohesion: 0.05
Nodes (18): FxRefs, ScreenFx, ShakeTiming, Card, CardRow, CatalystChoiceView, Joined, Off (+10 more)

### Community 16 - "SpriteRenderer"
Cohesion: 0.08
Nodes (9): LinkView, FogSheet, Flame, Flipbook, IsPlaying, GoalRow, JournalCell, HotPathTests (+1 more)

### Community 17 - "Test"
Cohesion: 0.08
Nodes (5): Mix, Rarities, Target, ContentTests, SfxTests

### Community 18 - "AutoPlayer"
Cohesion: 0.09
Nodes (6): Career, RunStats, Sim, AutoPlayer, KnowsTheWay, Move

### Community 20 - "TitleView"
Cohesion: 0.06
Nodes (13): PanelBox, TitleView, Asking, BeginPressed, CellMid, CreditY, HowToPressed, IntroPressed (+5 more)

### Community 21 - "Color"
Cohesion: 0.05
Nodes (29): Layout, Layout, Look, Brew, Bursting, Closing, Gathering, Layout (+21 more)

### Community 22 - "CardView"
Cohesion: 0.08
Nodes (9): StarShots, Dir, CardView, Layout, KindColors, RarityStars, GlyphCached, Root (+1 more)

### Community 24 - "Newcomer"
Cohesion: 0.11
Nodes (6): Newcomer, ColdCount, TriedCount, HintData, JournalData, JournalTests

### Community 25 - "RunManager"
Cohesion: 0.06
Nodes (17): ManagerSceneMigration, ContentManager, Database, Db, RunManager, AutoPlayer, LastSeed, Run (+9 more)

### Community 26 - "Vector2"
Cohesion: 0.10
Nodes (11): PointerInput, Bench, Down, Held, Hover, Rig, Up, World (+3 more)

### Community 27 - "Clickable"
Cohesion: 0.08
Nodes (12): Clickable, EventView, Outcome, RunOverView, Again, DepthName, DepthValue, Timing (+4 more)

### Community 28 - "ScreenFlow"
Cohesion: 0.12
Nodes (7): ScreenFlow, CanResetProgress, InCutscene, JournalFrom, Sandbox, State, ScreenFlowTests

### Community 29 - "GameObject"
Cohesion: 0.15
Nodes (3): GoldenShots, ViewCapture, GoldenShotTests

### Community 30 - "BenchRules"
Cohesion: 0.11
Nodes (5): BenchRules, ChainPlan, ChainPlanner, ChainStep, LinkPair

### Community 31 - "List"
Cohesion: 0.11
Nodes (5): CatalystData, IgniteResolver, ResolveResult, EventResult, Rng

### Community 33 - "SimpleCutscene.Descent"
Cohesion: 0.15
Nodes (3): Motion, ChoiceCard, MotionTests

### Community 34 - "HudView"
Cohesion: 0.06
Nodes (13): HudView, Gold, HoveredAspect, HoveredCatalyst, PauseAnchor, PauseEdgeColor, PauseHovered, PauseRect (+5 more)

### Community 35 - "BenchView"
Cohesion: 0.10
Nodes (12): BenchView, Hud, InputEnabled, TileCount, From, Hand, None, Tile (+4 more)

### Community 36 - "TutorialRegion"
Cohesion: 0.07
Nodes (26): TutorialSequenceEditor, Seq, TutorialRect, TutorialRegion, Catalyst, EventHub, FullBench, Hand (+18 more)

### Community 37 - "ScrollDrag"
Cohesion: 0.12
Nodes (6): ScrollDrag, Dragging, Held, ScrollRows, MaxScroll, ScrollRowsTests

### Community 38 - "LoopPlayer"
Cohesion: 0.15
Nodes (8): LoopPlayer, Applied, Output, Plays, Track, SoundDirector, LoopCue, LoopPlayerTests

### Community 39 - "SparkMesh"
Cohesion: 0.11
Nodes (7): Dust, Quad, SparkMesh, BaseMaterial, Count, Mesh, Vert

### Community 40 - "Vector3"
Cohesion: 0.14
Nodes (6): Slot, Layout, Timing, WindowView, Picture, Soft

### Community 41 - "SimpleCutscene"
Cohesion: 0.10
Nodes (8): DescentTimeline, DescentArrive, DescentLeave, DescentName, LoopSpec, SimpleCutscene, IntroScene, DescentTimelineTests

### Community 42 - "IEnumerator"
Cohesion: 0.18
Nodes (3): Cutscene, Playing, Skipped

### Community 43 - "PauseMenu"
Cohesion: 0.14
Nodes (5): Layout, PauseMenu, Confirming, IsOpen, PauseTests

### Community 45 - "Lang"
Cohesion: 0.14
Nodes (5): Lang, Count, Keys, LangEntry, LangFile

### Community 47 - "TutorialSequence"
Cohesion: 0.11
Nodes (19): TutorialSequence, CatalystTrialDef, TutorialAction, TutorialActionKind, AwaitJournal, AwaitLay, Broken, ChainSummary (+11 more)

### Community 49 - "Rect"
Cohesion: 0.12
Nodes (5): Layout, TutorialAreaDef, TutorialStepDef, TutorialAreaTests, TutorialFlowTests

### Community 50 - "IgniteSequence"
Cohesion: 0.18
Nodes (7): IgniteSequence, Hurry, Timing, Fx, Anim, IgniteOutcomeView, ReactionEvent

### Community 51 - "Sparks"
Cohesion: 0.13
Nodes (6): Lane, Particle, Sparks, LaneCount, LiveCount, SparksTests

### Community 52 - "RarityTests"
Cohesion: 0.15
Nodes (9): AspectEffects, EffectData, Effects, EventData, EventOption, EventOutcome, Ops, StatIds (+1 more)

### Community 53 - "ContentAssets.Data"
Cohesion: 0.22
Nodes (3): JournalShots, Dir, JournalRecipeIconTests

### Community 54 - "Loc.Set"
Cohesion: 0.13
Nodes (3): IntroPanelTests, LabelLineBoxTests, LocTests

### Community 55 - "DepthRig"
Cohesion: 0.11
Nodes (7): DepthRig, CamOffset, Flat, ImageShift, RestPosition, WorldTexture, MainDepthTests

### Community 57 - "EditorGlobals.Inject"
Cohesion: 0.11
Nodes (4): EditorGlobals, Art, GameTestSetup, StaticResetTests

### Community 58 - "DepthMath"
Cohesion: 0.13
Nodes (4): DepthMath, AnchorZ, DepthLayerTests, MainDevHookTests

### Community 59 - "CatalystEffect"
Cohesion: 0.09
Nodes (23): CatalystEffect, AllScale, CentreTwice, ChainFrom, ChainPlus, ComboBonus, DepthScale, Diagonals (+15 more)

### Community 62 - "SfxPlayer"
Cohesion: 0.17
Nodes (5): VoiceGate, SfxCueData, SfxPlayer, Played, SfxPlayerTests

### Community 63 - "Px.At"
Cohesion: 0.17
Nodes (3): PotencyPosition, Loop, Px

### Community 64 - "SoundPlan.Music"
Cohesion: 0.20
Nodes (4): Fade, SoundPlan, Track, SoundPlanTests

### Community 65 - "SfxLibraryBuilder.Build"
Cohesion: 0.15
Nodes (6): CueFile, CueRow, SfxLibraryBuilder, TrackFile, TrackRow, LoopTrack

### Community 66 - "MenuItem"
Cohesion: 0.21
Nodes (3): BalanceReports, FixCandleImport, Reserialize

### Community 67 - "ContentDatabase"
Cohesion: 0.16
Nodes (11): ContentAssets, AspectDefinition, ContentDatabase, ContentValidation, EventDefinition, GameRules, GoalDefinition, MaterialDefinition (+3 more)

### Community 68 - "DepthMood"
Cohesion: 0.13
Nodes (8): DepthMood, Preset, FogTint, DepthStage, SwayOn, DepthSwitch, FlameSwap, SpriteSwap

### Community 69 - "Editor"
Cohesion: 0.12
Nodes (7): ContentDatabaseEditor, MaterialDefinitionEditor, ProgressManagerEditor, RunManagerEditor, ContentSnapshot, FilePath, ContentSnapshotTests

### Community 70 - "AudioMute"
Cohesion: 0.17
Nodes (4): AudioMute, Muted, AudioMuteHook, VisibilityCallback

### Community 75 - "AspectEffect"
Cohesion: 0.12
Nodes (17): AspectEffect, Anchor, Attuned, Bridge, Cold, Crossroads, Doubled, Echo (+9 more)

### Community 77 - "ContentNames"
Cohesion: 0.20
Nodes (4): ContentNames, RewardKind, Catalyst, Starter

### Community 78 - "ContentEnums.cs"
Cohesion: 0.12
Nodes (15): AspectGroup, Cheap, Engine, AspectScope, Bench, Link, Tile, EventKind (+7 more)

### Community 79 - "Sprite"
Cohesion: 0.25
Nodes (4): ArtLibraryBuilder, CheckSprites, FlipbookSheet, ArtLibrary

### Community 80 - "AmbienceSpotsTests"
Cohesion: 0.23
Nodes (4): AmbienceSpots, SpotRule, SpotTimer, AmbienceSpotsTests

### Community 81 - "Loc"
Cohesion: 0.19
Nodes (5): Loc, Code, Current, NativeName, Vi

### Community 82 - "EventOp"
Cohesion: 0.13
Nodes (15): EventOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 83 - "EffectOp"
Cohesion: 0.13
Nodes (15): EffectOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 84 - "Satchel"
Cohesion: 0.31
Nodes (3): Satchel, Total, SatchelTests

### Community 85 - "DepthTable"
Cohesion: 0.22
Nodes (5): TableShape, DepthTable, Shape, DepthFixture, Table

### Community 86 - "TileView"
Cohesion: 0.15
Nodes (9): TileView, FaceCentre, FaceSize, Hovered, Icon, Marked, Material, Pinged (+1 more)

### Community 87 - "FlowState"
Cohesion: 0.14
Nodes (14): FlowState, AspectChoice, Bench, Boot, CatalystChoice, Descent, Ending, Event (+6 more)

### Community 88 - "GoalsView"
Cohesion: 0.17
Nodes (9): GoalsView, BarLeft, CloseClick, Faded, Ink, IsOpen, Teal, Grid (+1 more)

### Community 90 - "EventNeed"
Cohesion: 0.18
Nodes (9): EventNeed, Catalyst, None, Rack, Redraw, Trial, EventEffectDef, EventOptionDef (+1 more)

### Community 91 - "TutorialGate.Plan"
Cohesion: 0.21
Nodes (5): TutorialGate, TutorialPlan, AskSkip, None, Run

### Community 95 - "FlipbookImporter"
Cohesion: 0.18
Nodes (7): Box, FlipbookImporter, Frame, Info, Meta, Use, Sheet

### Community 96 - "GoalStat"
Cohesion: 0.18
Nodes (11): GoalStat, BestIgnite, ChainLongest, ComboLargest, DepthReached, Ignites, JournalComplete, JournalEntries (+3 more)

### Community 99 - "SettingsScrollViewTests"
Cohesion: 0.36
Nodes (3): SettingsScrollViewTests, LangHit, RowCount

### Community 100 - "Kind"
Cohesion: 0.20
Nodes (8): Kind, Beast, Crystal, Metal, Ore, Plant, Potion, Powder

### Community 101 - "Bench"
Cohesion: 0.33
Nodes (3): Bench, Count, CanIgnite

### Community 106 - "KindOrNone"
Cohesion: 0.22
Nodes (9): KindOrNone, Beast, Crystal, Metal, None, Ore, Plant, Potion (+1 more)

### Community 107 - "RarityId"
Cohesion: 0.22
Nodes (9): RarityId, Common, Epic, Legendary, Mythic, Rare, Uncommon, Unset (+1 more)

### Community 111 - "TipKind"
Cohesion: 0.25
Nodes (8): TipKind, Aspect, Catalyst, Material, None, Pause, Redraw, TileNote

### Community 113 - "EventType"
Cohesion: 0.25
Nodes (8): EventType, Boon, Choice, Find, Gamble, Hazard, Lore, Shrine

### Community 115 - "LayoutData"
Cohesion: 0.48
Nodes (4): LayoutData, PointData, RectData, TileData

### Community 117 - "AutoMove"
Cohesion: 0.29
Nodes (7): AutoMove, ChoseAspect, ChoseCatalyst, ChoseEvent, None, ReadyToIgnite, Redrew

### Community 118 - "RunPhase"
Cohesion: 0.29
Nodes (7): RunPhase, AspectOffer, DepthCleared, EventOffer, Lost, Playing, Won

### Community 122 - "EventNeedType"
Cohesion: 0.33
Nodes (6): EventNeedType, Catalyst, None, Rack, Redraw, Trial

## Knowledge Gaps
- **449 isolated node(s):** `Use`, `FilePath`, `Dir`, `Dir`, `TriedCount` (+444 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 647 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **40 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ContentDb` connect `ContentDb` to `RunState`, `Profile`, `Phase3Tests`, `Athanor.Gameplay`, `GameManager`, `LayoutPinTests`, `Label`, `Loc.T`, `PrefabFixture`, `JournalView`, `TutorialManager`, `CatalystChoiceView`, `SpriteRenderer`, `Test`, `AutoPlayer`, `Color`, `CardView`, `RunState.Ignite`, `Newcomer`, `RunManager`, `GameObject`, `BenchRules`, `List`, `IgniteTests`, `HudView`, `BenchView`, `ChainTests`, `JournalViewPagingTests.Open`, `IgniteSequence`, `RarityTests`, `ContentAssets.Data`, `MenuItem`, `ContentDatabase`, `TutorialTests`, `Dictionary`, `GoalsView`, `JournalSeedPageTests.Open`, `ContentDatabaseTests`, `RulesTests`, `Kind`?**
  _High betweenness centrality (0.101) - this node is a cross-community bridge._
- **Are the 151 inferred relationships involving `ContentDb` (e.g. with `BalanceReports.BalanceMatrix()` and `BalanceReports.BalanceReport()`) actually correct?**
  _`ContentDb` has 151 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Use`, `FilePath`, `Dir` to the rest of the system?**
  _449 weakly-connected nodes found - possible missing edges._
- **Should `ContentDb` be split into smaller, more focused modules?**
  _Cohesion score 0.04937400811144419 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `ContentDb`, `RunState`, `Profile`, `DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest`, `LayoutPinTests`, `Label`, `Loc.T`, `PrefabFixture`, `Athanor.Game`, `JournalView`, `TutorialManager`, `CatalystChoiceView`, `TitleView`, `Color`, `RunManager`, `Vector2`, `Clickable`, `ScreenFlow`, `GameObject`, `List`, `BenchView`, `LoopPlayer`, `Vector3`, `SimpleCutscene`, `IEnumerator`, `PauseMenu`, `IgniteSequence`, `Sparks`, `DepthRig`, `SfxLibraryBuilder.Build`, `DepthMood`, `Camera`, `Sprite`, `FlowState`, `GoalsView`, `AutoHookTests`?**
  _High betweenness centrality (0.101) - this node is a cross-community bridge._
- **Are the 52 inferred relationships involving `RunState` (e.g. with `GoldenShots.BenchCrowded()` and `GoldenShots.BenchTutorial()`) actually correct?**
  _`RunState` has 52 INFERRED edges - model-reasoned connections that need verification._
- **Should `RunState` be split into smaller, more focused modules?**
  _Cohesion score 0.054385964912280704 - nodes in this community are weakly interconnected._