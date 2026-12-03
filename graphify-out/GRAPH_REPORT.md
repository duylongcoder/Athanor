# Graph Report - Assets  (2026-12-03)

## Corpus Check
- 248 files · ~180,849 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1347 file(s) not represented in the graph (top: .meta 991, .asset 276, .shader 24)
- WARNING: 1347 of 1903 files seen (71%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3674 nodes · 13330 edges · 142 communities (103 shown, 39 thin omitted)
- Extraction: 82% EXTRACTED · 18% INFERRED · 0% AMBIGUOUS · INFERRED: 2414 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `611d75b5`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- IEnumerator
- BenchView
- Phase3Tests
- Athanor.Gameplay
- ContentDb
- GameManager
- PrefabFixture
- unityengine
- Test
- Label
- Profile
- RunState
- system
- IgniteTests
- TitleView
- JournalView
- Journal
- unityeditor
- ContentData
- Rng
- RunState.RunState
- Px.Mid
- TestCase
- RunState.Ignite
- GameObject
- Color
- Loc.T
- AutoPlayer
- ScreenFlow
- LayoutPinTests
- BenchRules
- CardView
- CatalystChoiceView
- SimpleCutscene
- Settings.FromJson
- Sparks
- JournalPages
- PauseMenu
- IgniteSequence
- Action
- Vector2
- ScreenFx
- ChainTests
- LoopPlayer
- ContentDb.Material
- Vector3
- Rect
- TutorialFlowTests
- Loc.Set
- ContentAssets.Data
- RunState.Place
- DepthRig
- TutorialManager
- Transform
- DepthMath
- Singleton
- LangTests
- TutorialRegion
- CatalystEffect
- ManagerInspectors.cs
- SfxPlayer
- TutorialManager.Step
- Px.At
- SoundPlan.Music
- MainSceneFixture
- SfxLibraryBuilder.Build
- SparkMesh
- MenuItem
- DepthTable
- Wording
- DepthMood
- Physics.CreateDOTweenPathTween
- ContentDatabase
- TileView
- Save
- RunOptions.Full
- TutorialSequence
- Lang
- LoreTests
- AspectEffect
- LocTests
- Camera
- Dictionary
- StaticResetTests
- ContentNames
- ContentEnums.cs
- Sprite
- FontKind
- AmbienceSpotsTests
- TutorialManager.Show
- EventOp
- EffectOp
- Satchel
- SfxTests
- EventNeed
- FlowState
- BalanceReports
- Json
- GoalsView
- ContentDatabaseTests
- Loc
- SetUp
- TutorialActionKind
- JournalSeedPageTests.Open
- FlipbookImporter
- PointerInput
- GoalStat
- Lang.Parse
- AudioMuteHook
- CameraSway
- AudioMute
- RunActionKind
- ContentEnumTests
- Flipbook
- KindOrNone
- RarityId
- Light2D
- AutoHookTests
- TipKind
- EndingLinesTests.EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo
- Kind
- EventType
- SpriteImportRules
- Sim
- Haptics
- LayoutData
- AutoMove
- TierThresholdTests
- FontBuilder
- TitleChoice
- EventNeedType
- SceneBakeTests.Reaction_Baked_HasEveryPart_AndBindHidesTheStageAndSwitchesTheOthers
- JournalPrefabTool
- IntroTimeline.cs
- RarityStarsTool.Grow
- GameTestSetup.cs
- TestFx
- TipKey
- Dev.cs
- Pick

## God Nodes (most connected - your core abstractions)
1. `ContentDb` - 325 edges
2. `RunState` - 234 edges
3. `Journal` - 183 edges
4. `Athanor.Game` - 165 edges
5. `Phase3Tests` - 129 edges
6. `Athanor.Gameplay` - 127 edges
7. `GameManager` - 118 edges
8. `TitleView` - 102 edges
9. `JournalView` - 98 edges
10. `Athanor.Tests` - 91 edges

## Surprising Connections (you probably didn't know these)
- `RunState` --defines--> `CanIgnite`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `Newcomer` --references--> `AutoPlayer`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/AutoPlayer.cs
- `Newcomer` --references--> `ContentDb`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/ContentDb.cs
- `Newcomer` --references--> `Journal`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/Journal.cs
- `TutorialSequenceEditor` --references--> `TutorialSequence`  [EXTRACTED]
  Athanor/Assets/Editor/TutorialSequenceEditor.cs → Athanor/Assets/Scripts/Game/Tutorial/TutorialSequence.cs

## Import Cycles
- None detected.

## Communities (142 total, 39 thin omitted)

### Community 0 - "IEnumerator"
Cohesion: 0.07
Nodes (20): GameClock, WeeklyRun, WeeklyRunTests, AutoplayTraceTests, Result, DescentTests, RenderSampler, IntroTests (+12 more)

### Community 1 - "BenchView"
Cohesion: 0.04
Nodes (28): BenchView, Hud, InputEnabled, TileCount, From, Hand, None, Tile (+20 more)

### Community 2 - "Phase3Tests"
Cohesion: 0.08
Nodes (11): ScoreContext, IgniteOutcome, RunPhase, AspectOffer, DepthCleared, EventOffer, Lost, Playing (+3 more)

### Community 3 - "Athanor.Gameplay"
Cohesion: 0.06
Nodes (3): Athanor.Gameplay, Athanor.Tests, Athanor.Game.Tests

### Community 4 - "ContentDb"
Cohesion: 0.06
Nodes (16): Rarities, ContentDb, Aspects, Catalysts, Events, FinalDepth, Goals, Materials (+8 more)

### Community 5 - "GameManager"
Cohesion: 0.05
Nodes (21): GameManager, Bench, Db, Flow, IntroScene, Journal, JournalView, Paused (+13 more)

### Community 6 - "PrefabFixture"
Cohesion: 0.14
Nodes (4): Settings, PrefabBakeTests, PrefabFixture, TitleWeeklyTests

### Community 7 - "unityengine"
Cohesion: 0.07
Nodes (3): DG.Tweening, Athanor.Game, EditorGlobals

### Community 8 - "Test"
Cohesion: 0.07
Nodes (3): RecipeData, ContentTests, RulesTests

### Community 9 - "Label"
Cohesion: 0.06
Nodes (18): SettingsScrollTool, Clickable, Label, Alpha, Color, Key, LineBox, Lines (+10 more)

### Community 10 - "Profile"
Cohesion: 0.07
Nodes (17): ProgressManager, Db, Journal, Profile, RunUnlocks, Sandbox, ProfileData, RewardLogData (+9 more)

### Community 11 - "RunState"
Cohesion: 0.05
Nodes (36): EventOption, EventResult, RunState, AspectOffer, Aspects, CurrentEvent, DepthBlocked, DepthHeated (+28 more)

### Community 13 - "IgniteTests"
Cohesion: 0.10
Nodes (7): CatalystData, Bench, Count, IgniteResolver, ResolveResult, CanIgnite, IgniteTests

### Community 14 - "TitleView"
Cohesion: 0.06
Nodes (15): Layout, PanelBox, Timing, TitleView, Asking, BeginPressed, CellMid, CreditY (+7 more)

### Community 15 - "JournalView"
Cohesion: 0.06
Nodes (31): JournalCell, Grid, JournalView, BandTitle, CloseClick, Faded, GroupLabel, HintsRect (+23 more)

### Community 16 - "Journal"
Cohesion: 0.10
Nodes (6): HintData, JournalData, Journal, Hints, KnownPairs, JournalTests

### Community 17 - "unityeditor"
Cohesion: 0.07
Nodes (3): Athanor.EditorShared, Athanor.EditorTools, IntroSceneTool

### Community 18 - "ContentData"
Cohesion: 0.08
Nodes (11): AspectData, AspectEffects, ContentData, Effects, EventData, GoalData, Ops, RulesData (+3 more)

### Community 19 - "Rng"
Cohesion: 0.12
Nodes (6): Unlocks, Count, Ids, Rng, SeedCode, SeedCodeTests

### Community 20 - "RunState.RunState"
Cohesion: 0.10
Nodes (3): RunOptions, HudTests, TutorialTests

### Community 21 - "Px.Mid"
Cohesion: 0.08
Nodes (11): PauseAnchor, RedrawAnchor, ScrollDrag, Dragging, Held, ScrollRows, MaxScroll, ScrollRowsTests (+3 more)

### Community 22 - "TestCase"
Cohesion: 0.11
Nodes (5): DepthLook, EventNote, DepthLookTests, IgniteSequenceTests, NoteTextTests

### Community 24 - "GameObject"
Cohesion: 0.12
Nodes (5): GoldenShots, RendererKey, SharedDir, ViewCapture, GoldenShotTests

### Community 25 - "Color"
Cohesion: 0.06
Nodes (23): Layout, Look, Brew, Bursting, Closing, Gathering, Layout, Opening (+15 more)

### Community 26 - "Loc.T"
Cohesion: 0.07
Nodes (12): GoalToast, Line, SlideOutAt, Title, Item, Timing, RunOverView, Again (+4 more)

### Community 27 - "AutoPlayer"
Cohesion: 0.10
Nodes (8): RunManager, AutoPlayer, LastSeed, Run, SeedOverride, AutoPlayer, KnowsTheWay, Move

### Community 28 - "ScreenFlow"
Cohesion: 0.12
Nodes (7): ScreenFlow, CanResetProgress, InCutscene, JournalFrom, Sandbox, State, ScreenFlowTests

### Community 30 - "BenchRules"
Cohesion: 0.11
Nodes (5): BenchRules, ChainPlan, ChainPlanner, ChainStep, LinkPair

### Community 31 - "CardView"
Cohesion: 0.09
Nodes (7): CardView, Layout, KindColors, RarityStars, GlyphCached, Root, RarityStarsTests

### Community 32 - "CatalystChoiceView"
Cohesion: 0.07
Nodes (9): FxRefs, Card, CardRow, CatalystChoiceView, Joined, Off, On, ChoiceCard (+1 more)

### Community 33 - "SimpleCutscene"
Cohesion: 0.07
Nodes (12): DescentTimeline, IntroTimeline, DepthLine, DescentArrive, DescentLeave, DescentName, IntroPage, Look (+4 more)

### Community 34 - "Settings.FromJson"
Cohesion: 0.10
Nodes (3): Reader, SettingsTests, SettingsHapticsTests

### Community 35 - "Sparks"
Cohesion: 0.09
Nodes (8): SparkParticles, LiveCount, Lane, Particle, Sparks, LaneCount, LiveCount, SparksTests

### Community 36 - "JournalPages"
Cohesion: 0.12
Nodes (7): JournalPage, StarterKey, JournalPages, Count, Pages, JournalPagesTests, JournalViewPagingTests

### Community 37 - "PauseMenu"
Cohesion: 0.12
Nodes (5): Layout, PauseMenu, Confirming, IsOpen, PauseTests

### Community 38 - "IgniteSequence"
Cohesion: 0.15
Nodes (7): IgniteSequence, Hurry, Timing, Fx, Anim, IgniteOutcomeView, ReactionEvent

### Community 40 - "Vector2"
Cohesion: 0.15
Nodes (4): Timing, Timing, Layout, DepthClickTests

### Community 41 - "ScreenFx"
Cohesion: 0.14
Nodes (5): Cutscene, Playing, Skipped, ScreenFx, ShakeTiming

### Community 43 - "LoopPlayer"
Cohesion: 0.15
Nodes (8): LoopPlayer, Applied, Output, Plays, Track, SoundDirector, LoopCue, LoopPlayerTests

### Community 44 - "ContentDb.Material"
Cohesion: 0.16
Nodes (3): Newcomer, ColdCount, TriedCount

### Community 45 - "Vector3"
Cohesion: 0.14
Nodes (7): Layout, Layout, Look, Timing, WindowView, Picture, Soft

### Community 46 - "Rect"
Cohesion: 0.11
Nodes (8): TutorialSequenceEditor, Seq, Layout, TutorialAreaDef, TutorialRect, Layout, TutorialAreaTests, StepRects

### Community 47 - "TutorialFlowTests"
Cohesion: 0.11
Nodes (7): TutorialRules, TutorialGate, TutorialPlan, AskSkip, None, Run, TutorialFlowTests

### Community 48 - "Loc.Set"
Cohesion: 0.16
Nodes (5): JournalShots, Dir, StarShots, Dir, TierScaleTests

### Community 51 - "DepthRig"
Cohesion: 0.10
Nodes (8): DepthRig, AnchorZ, CamOffset, Flat, ImageShift, RestPosition, WorldTexture, MainDepthTests

### Community 52 - "TutorialManager"
Cohesion: 0.16
Nodes (5): TutorialManager, Finished, Sequence, Trial, ScoreParts

### Community 53 - "Transform"
Cohesion: 0.14
Nodes (10): Align, Centre, Left, Right, Spawn, DevPanel, DevCheat, AddRedraws (+2 more)

### Community 54 - "DepthMath"
Cohesion: 0.13
Nodes (3): DepthMath, DepthLayerTests, MainDevHookTests

### Community 55 - "Singleton"
Cohesion: 0.11
Nodes (11): ManagerSceneMigration, ContentManager, Database, Db, SaveManager, IntroSeen, Settings, TutorialDone (+3 more)

### Community 57 - "TutorialRegion"
Cohesion: 0.09
Nodes (23): TutorialRegion, Catalyst, EventHub, FullBench, Hand, IgniteButton, IgniteRow, JournalButton (+15 more)

### Community 58 - "CatalystEffect"
Cohesion: 0.09
Nodes (23): CatalystEffect, AllScale, CentreTwice, ChainFrom, ChainPlus, ComboBonus, DepthScale, Diagonals (+15 more)

### Community 59 - "ManagerInspectors.cs"
Cohesion: 0.11
Nodes (7): ContentDatabaseEditor, MaterialDefinitionEditor, ProgressManagerEditor, RunManagerEditor, ContentSnapshot, FilePath, ContentSnapshotTests

### Community 60 - "SfxPlayer"
Cohesion: 0.17
Nodes (5): VoiceGate, SfxCueData, SfxPlayer, Played, SfxPlayerTests

### Community 61 - "TutorialManager.Step"
Cohesion: 0.14
Nodes (5): TutorialStepDef, Baseline, TutorialStepsBakeTests, Baseline, Dir

### Community 62 - "Px.At"
Cohesion: 0.19
Nodes (4): Dust, Loop, Quad, Px

### Community 63 - "SoundPlan.Music"
Cohesion: 0.20
Nodes (4): Fade, SoundPlan, Track, SoundPlanTests

### Community 64 - "MainSceneFixture"
Cohesion: 0.22
Nodes (4): IntroPanelTests, MainSceneFixture, SfxBakeTests, SoundBakeTests

### Community 65 - "SfxLibraryBuilder.Build"
Cohesion: 0.15
Nodes (6): CueFile, CueRow, SfxLibraryBuilder, TrackFile, TrackRow, LoopTrack

### Community 66 - "SparkMesh"
Cohesion: 0.14
Nodes (5): SparkMesh, BaseMaterial, Count, Mesh, Vert

### Community 67 - "MenuItem"
Cohesion: 0.15
Nodes (3): FixCandleImport, Reserialize, WebBuild

### Community 68 - "DepthTable"
Cohesion: 0.15
Nodes (6): TableShape, DepthTable, Shape, FogSheet, DepthFixture, Table

### Community 69 - "Wording"
Cohesion: 0.16
Nodes (4): Wording, Marker, Warm, AspectInstance

### Community 70 - "DepthMood"
Cohesion: 0.13
Nodes (8): DepthMood, Preset, FogTint, DepthStage, SwayOn, DepthSwitch, FlameSwap, SpriteSwap

### Community 72 - "ContentDatabase"
Cohesion: 0.18
Nodes (10): ContentAssets, AspectDefinition, ContentDatabase, ContentValidation, GameRules, GoalDefinition, MaterialDefinition, RecipeDefinition (+2 more)

### Community 73 - "TileView"
Cohesion: 0.12
Nodes (10): TileView, FaceCentre, FaceSize, Hovered, Icon, Marked, Material, Pinged (+2 more)

### Community 74 - "Save"
Cohesion: 0.16
Nodes (6): Save, HasRun, IntroSeen, TutorialDone, WeekAsked, RunSaveStoreTests

### Community 75 - "RunOptions.Full"
Cohesion: 0.33
Nodes (4): RunAction, RunSave, RunSaveData, RunSaveTests

### Community 76 - "TutorialSequence"
Cohesion: 0.24
Nodes (8): TutorialSequence, CatalystTrialDef, TutorialAction, TutorialLayDef, TutorialTrialDef, CatalystDefinition, TutorialLay, TutorialTrial

### Community 77 - "Lang"
Cohesion: 0.22
Nodes (3): Lang, Count, Keys

### Community 78 - "LoreTests"
Cohesion: 0.29
Nodes (3): EffectData, EventOutcome, LoreTests

### Community 79 - "AspectEffect"
Cohesion: 0.12
Nodes (17): AspectEffect, Anchor, Attuned, Bridge, Cold, Crossroads, Doubled, Echo (+9 more)

### Community 80 - "LocTests"
Cohesion: 0.17
Nodes (3): LocalizationManager, TestLang, LocTests

### Community 83 - "StaticResetTests"
Cohesion: 0.14
Nodes (3): Singletons, Art, StaticResetTests

### Community 84 - "ContentNames"
Cohesion: 0.20
Nodes (4): ContentNames, RewardKind, Catalyst, Starter

### Community 85 - "ContentEnums.cs"
Cohesion: 0.12
Nodes (15): AspectGroup, Cheap, Engine, AspectScope, Bench, Link, Tile, EventKind (+7 more)

### Community 86 - "Sprite"
Cohesion: 0.21
Nodes (3): ArtLibraryBuilder, CheckSprites, ArtLibrary

### Community 87 - "FontKind"
Cohesion: 0.15
Nodes (9): FontKind, Body, Logo, Name, Numeral, Tiny, Title, Fonts (+1 more)

### Community 88 - "AmbienceSpotsTests"
Cohesion: 0.23
Nodes (4): AmbienceSpots, SpotRule, SpotTimer, AmbienceSpotsTests

### Community 90 - "TutorialManager.Show"
Cohesion: 0.18
Nodes (3): TutorialHole, FixedRect, Region

### Community 91 - "EventOp"
Cohesion: 0.13
Nodes (15): EventOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 92 - "EffectOp"
Cohesion: 0.13
Nodes (15): EffectOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 93 - "Satchel"
Cohesion: 0.31
Nodes (3): Satchel, Total, SatchelTests

### Community 94 - "SfxTests"
Cohesion: 0.15
Nodes (3): Mix, Sfx, SfxTests

### Community 95 - "EventNeed"
Cohesion: 0.20
Nodes (10): EventNeed, Catalyst, None, Rack, Redraw, Trial, EventDefinition, EventEffectDef (+2 more)

### Community 96 - "FlowState"
Cohesion: 0.14
Nodes (14): FlowState, AspectChoice, Bench, Boot, CatalystChoice, Descent, Ending, Event (+6 more)

### Community 99 - "GoalsView"
Cohesion: 0.18
Nodes (9): GoalsView, BarLeft, CloseClick, Faded, Ink, IsOpen, Teal, Grid (+1 more)

### Community 101 - "Loc"
Cohesion: 0.23
Nodes (5): Loc, Code, Current, NativeName, Vi

### Community 103 - "TutorialActionKind"
Cohesion: 0.17
Nodes (12): TutorialActionKind, AwaitJournal, AwaitLay, Broken, ChainSummary, HoldWhileJournal, Ignite, MeasureBrokenChain (+4 more)

### Community 105 - "FlipbookImporter"
Cohesion: 0.18
Nodes (7): Box, FlipbookImporter, Frame, Info, Meta, Use, Sheet

### Community 106 - "PointerInput"
Cohesion: 0.20
Nodes (8): PointerInput, Bench, Down, Held, Hover, Rig, Up, World

### Community 107 - "GoalStat"
Cohesion: 0.18
Nodes (11): GoalStat, BestIgnite, ChainLongest, ComboLargest, DepthReached, Ignites, JournalComplete, JournalEntries (+3 more)

### Community 112 - "RunActionKind"
Cohesion: 0.20
Nodes (10): RunActionKind, Cheat, ChooseAspect, ChooseCatalyst, ChooseEvent, Deal, Ignite, Place (+2 more)

### Community 114 - "Flipbook"
Cohesion: 0.33
Nodes (3): Flipbook, IsPlaying, FlipbookSheet

### Community 115 - "KindOrNone"
Cohesion: 0.22
Nodes (9): KindOrNone, Beast, Crystal, Metal, None, Ore, Plant, Potion (+1 more)

### Community 116 - "RarityId"
Cohesion: 0.22
Nodes (9): RarityId, Common, Epic, Legendary, Mythic, Rare, Uncommon, Unset (+1 more)

### Community 119 - "TipKind"
Cohesion: 0.25
Nodes (8): TipKind, Aspect, Catalyst, Material, None, Pause, Redraw, TileNote

### Community 121 - "Kind"
Cohesion: 0.25
Nodes (8): Kind, Beast, Crystal, Metal, Ore, Plant, Potion, Powder

### Community 122 - "EventType"
Cohesion: 0.25
Nodes (8): EventType, Boon, Choice, Find, Gamble, Hazard, Lore, Shrine

### Community 124 - "Sim"
Cohesion: 0.33
Nodes (3): Career, RunStats, Sim

### Community 126 - "LayoutData"
Cohesion: 0.48
Nodes (4): LayoutData, PointData, RectData, TileData

### Community 127 - "AutoMove"
Cohesion: 0.29
Nodes (7): AutoMove, ChoseAspect, ChoseCatalyst, ChoseEvent, None, ReadyToIgnite, Redrew

### Community 130 - "TitleChoice"
Cohesion: 0.33
Nodes (6): TitleChoice, Begin, Continue, HowToPlay, Intro, Weekly

### Community 131 - "EventNeedType"
Cohesion: 0.33
Nodes (6): EventNeedType, Catalyst, None, Rack, Redraw, Trial

## Knowledge Gaps
- **470 isolated node(s):** `Use`, `FilePath`, `SharedDir`, `Dir`, `Dir` (+465 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 669 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **39 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `GameManager` connect `GameManager` to `IEnumerator`, `BenchView`, `TitleChoice`, `ContentDb`, `SceneBakeTests.Reaction_Baked_HasEveryPart_AndBindHidesTheStageAndSwitchesTheOthers`, `PrefabFixture`, `unityengine`, `Label`, `Profile`, `RunState`, `TitleView`, `JournalView`, `Journal`, `GameObject`, `Color`, `Loc.T`, `AutoPlayer`, `ScreenFlow`, `CatalystChoiceView`, `SimpleCutscene`, `Sparks`, `PauseMenu`, `IgniteSequence`, `ScreenFx`, `LoopPlayer`, `Vector3`, `ContentAssets.Data`, `DepthRig`, `TutorialManager`, `Transform`, `Singleton`, `TutorialManager.Step`, `MainSceneFixture`, `SfxLibraryBuilder.Build`, `DepthMood`, `Save`, `Camera`, `Sprite`, `FlowState`, `GoalsView`, `AutoHookTests`?**
  _High betweenness centrality (0.094) - this node is a cross-community bridge._
- **Are the 153 inferred relationships involving `ContentDb` (e.g. with `BalanceReports.BalanceMatrix()` and `BalanceReports.BalanceReport()`) actually correct?**
  _`ContentDb` has 153 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Use`, `FilePath`, `SharedDir` to the rest of the system?**
  _470 weakly-connected nodes found - possible missing edges._
- **Should `IEnumerator` be split into smaller, more focused modules?**
  _Cohesion score 0.06514851485148515 - nodes in this community are weakly interconnected._
- **Why does `ContentDb` connect `ContentDb` to `IEnumerator`, `BenchView`, `Phase3Tests`, `GameManager`, `PrefabFixture`, `Test`, `Profile`, `RunState`, `system`, `IgniteTests`, `JournalView`, `Journal`, `ContentData`, `Rng`, `RunState.RunState`, `RunState.Ignite`, `GameObject`, `Color`, `Loc.T`, `AutoPlayer`, `BenchRules`, `CardView`, `CatalystChoiceView`, `JournalPages`, `IgniteSequence`, `Action`, `ChainTests`, `ContentDb.Material`, `Loc.Set`, `ContentAssets.Data`, `RunState.Place`, `Singleton`, `TutorialManager.Step`, `MainSceneFixture`, `ContentDatabase`, `TileView`, `RunOptions.Full`, `LoreTests`, `Dictionary`, `BalanceReports`, `GoalsView`, `ContentDatabaseTests`, `JournalSeedPageTests.Open`, `EndingLinesTests.EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo`, `Kind`?**
  _High betweenness centrality (0.091) - this node is a cross-community bridge._
- **Are the 63 inferred relationships involving `RunState` (e.g. with `GoldenShots.BenchCrowded()` and `GoldenShots.BenchTutorial()`) actually correct?**
  _`RunState` has 63 INFERRED edges - model-reasoned connections that need verification._
- **Should `BenchView` be split into smaller, more focused modules?**
  _Cohesion score 0.03950444132772323 - nodes in this community are weakly interconnected._