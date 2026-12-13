# Graph Report - Assets  (2026-12-08)

## Corpus Check
- 253 files · ~192,073 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1394 file(s) not represented in the graph (top: .meta 1021, .asset 293, .shader 24)
- WARNING: 1394 of 1963 files seen (71%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3743 nodes · 14156 edges · 139 communities (95 shown, 44 thin omitted)
- Extraction: 80% EXTRACTED · 20% INFERRED · 0% AMBIGUOUS · INFERRED: 2877 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `a4577abe`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- ContentDb
- RunState
- Journal
- unityengine
- Unlocks.Fresh
- Athanor.Gameplay
- LayoutPinTests
- Profile
- Athanor.Tests
- unityeditor
- PrefabFixture
- RunState.Ignite
- BenchView
- Label
- SpriteRenderer
- TitleView
- GameManager
- Test
- SimpleCutscene
- AutoPlayer
- Loc.Set
- Vector3
- IgniteSequence
- HudView
- RunState.RunState
- ScreenFlow
- IgniteTests
- Settings
- Vector2
- Phase3Tests
- JournalView
- CatalystChoiceView
- FontKind
- AudioMute
- DepthRig
- TutorialManager
- Sparks
- PointerInput
- ArtLibrary.Sprite
- Settings.FromJson
- ScrollDrag
- Color
- JournalViewPagingTests.Open
- BenchRules
- ChainTests
- ArgumentException
- IEnumerator
- SparkMesh
- TearDown
- RunOptions
- Lang
- ContentData.cs
- GoalStat
- Singleton
- Transform
- AtlasBuilder
- SfxPlayer
- MenuItem
- GoldenShots
- TutorialRegion
- CatalystEffect
- TutorialManager.Step
- TileView
- CardView
- DepthLookTests
- LangTests
- ContentDatabase
- SoundPlan.Music
- RunOverView
- TestContent.Combo
- LoopPlayer
- Camera
- GameObject
- TutorialFlowTests
- TestCase
- GameManager.ShowTitle
- Physics.CreateDOTweenPathTween
- RunState.ChooseCatalyst
- DepthMood
- MonoBehaviour
- DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest
- TutorialTests
- ArtLibrary
- Px.At
- TutorialSequence
- AspectEffect
- Rect
- ContentEnums.cs
- EventOp
- ContentData
- Action
- Json
- AmbienceSpotsTests
- EffectOp
- Satchel
- RarityTests
- GoldenShots.Write
- DepthLayerTests
- DepthTable
- EventNeed
- FlowState
- UnityTest
- LoopPlayerTests
- SfxLibraryBuilder.Build
- TutorialActionKind
- TutorialGate.Plan
- SettingsScrollTool
- GameManager.PlayRun
- ContentDatabaseTests
- RarityId
- FullSlotsTests.Player_EventGiftWithEverySlotHeld_OpensTheBench
- LinkPair
- Bench
- RunActionKind
- ContentEnumTests
- JournalSeedPageTests.Open
- AutoplayTraceTests.Play
- Dictionary
- AutoHookTests
- TutorialHole
- KindOrNone
- Kind
- EventType
- RunPhase
- Probe
- LayoutData
- AutoMove
- EventNeedType
- FontBuilder
- EndingLinesTests.EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo
- TutorialSequenceEditor
- TitleChoice
- TierScaleTests.Db
- IntroPanels
- SimpleCutscene.IntroBeats

## God Nodes (most connected - your core abstractions)
1. `ContentDb` - 387 edges
2. `RunState` - 271 edges
3. `Journal` - 203 edges
4. `Athanor.Game` - 165 edges
5. `Athanor.Gameplay` - 132 edges
6. `Phase3Tests` - 131 edges
7. `GameManager` - 116 edges
8. `Athanor.Tests` - 96 edges
9. `JournalView` - 96 edges
10. `TitleView` - 96 edges

## Surprising Connections (you probably didn't know these)
- `RunState` --defines--> `CanIgnite`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `RunState` --defines--> `Diagonals`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `RunState` --defines--> `Target`  [EXTRACTED]
  Athanor/Assets/Scripts/Gameplay/RunStart.cs → Athanor/Assets/Scripts/Gameplay/RunState.cs
- `Newcomer` --references--> `AutoPlayer`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/AutoPlayer.cs
- `Newcomer` --references--> `ContentDb`  [EXTRACTED]
  Athanor/Assets/Editor/Simulation/Sim.cs → Athanor/Assets/Scripts/Gameplay/ContentDb.cs

## Import Cycles
- None detected.

## Communities (139 total, 44 thin omitted)

### Community 0 - "ContentDb"
Cohesion: 0.04
Nodes (19): MaterialData, ProfileData, Rarities, RewardLogData, ContentDb, Aspects, Catalysts, Events (+11 more)

### Community 1 - "RunState"
Cohesion: 0.04
Nodes (42): Sim, Career, Newcomer, ColdCount, TriedCount, ResolveResult, EventResult, RunState (+34 more)

### Community 2 - "Journal"
Cohesion: 0.06
Nodes (10): HintData, JournalData, Journal, Hints, KnownPairs, JournalPages, Count, Pages (+2 more)

### Community 3 - "unityengine"
Cohesion: 0.06
Nodes (3): DG.Tweening, Athanor.Game, Cue

### Community 4 - "Unlocks.Fresh"
Cohesion: 0.08
Nodes (14): CatalystData, Unlocks, Count, Ids, RunInvariants, RunAction, RunSave, RunSaveData (+6 more)

### Community 6 - "LayoutPinTests"
Cohesion: 0.07
Nodes (9): DescentTimeline, Palette, RarityColors, DescentTimelineTests, IntroPanelTests, LayoutPinTests, MainSceneFixture, SfxBakeTests (+1 more)

### Community 7 - "Profile"
Cohesion: 0.06
Nodes (21): Save, IntroSeen, TutorialDone, WeekAsked, ProgressManager, Db, Journal, Profile (+13 more)

### Community 8 - "Athanor.Tests"
Cohesion: 0.07
Nodes (3): Athanor.EditorShared, Athanor.Tests, Athanor.Game.Tests

### Community 9 - "unityeditor"
Cohesion: 0.05
Nodes (8): Athanor.EditorTools, ContentDatabaseEditor, MaterialDefinitionEditor, ProgressManagerEditor, RunManagerEditor, ContentSnapshot, FilePath, ContentSnapshotTests

### Community 10 - "PrefabFixture"
Cohesion: 0.15
Nodes (4): JournalCell, PrefabBakeTests, PrefabFixture, TitleWeeklyTests

### Community 12 - "BenchView"
Cohesion: 0.06
Nodes (27): BenchView, From, Hand, None, Tile, Hud, InputEnabled, Pick (+19 more)

### Community 13 - "Label"
Cohesion: 0.06
Nodes (16): IntroSceneTool, JournalPrefabTool, Clickable, Label, Alpha, Color, Key, Order (+8 more)

### Community 14 - "SpriteRenderer"
Cohesion: 0.07
Nodes (10): LinkView, FogSheet, Flame, Flipbook, IsPlaying, Fx, Tooltip, Size (+2 more)

### Community 15 - "TitleView"
Cohesion: 0.06
Nodes (16): Sfx, TitleView, Asking, BeginPressed, CellMid, CreditY, HowToPressed, IntroPressed (+8 more)

### Community 16 - "GameManager"
Cohesion: 0.05
Nodes (21): GameManager, Bench, Db, Flow, IntroScene, Journal, JournalView, Paused (+13 more)

### Community 17 - "Test"
Cohesion: 0.08
Nodes (4): Mix, ContentTests, RulesTests, SfxTests

### Community 18 - "SimpleCutscene"
Cohesion: 0.11
Nodes (10): Cutscene, Playing, Skipped, SimpleCutscene, DescentArrive, DescentLeave, DescentName, IntroScene (+2 more)

### Community 19 - "AutoPlayer"
Cohesion: 0.08
Nodes (6): AutoPlayer, KnowsTheWay, Move, RecipeData, IgniteResolver, Diagonals

### Community 20 - "Loc.Set"
Cohesion: 0.08
Nodes (10): EditorGlobals, LocalizationManager, Loc, Code, Current, NativeName, Vi, TestLang (+2 more)

### Community 21 - "Vector3"
Cohesion: 0.10
Nodes (8): WindowView, Layout, Look, Picture, Soft, Timing, Motion, MotionTests

### Community 22 - "IgniteSequence"
Cohesion: 0.11
Nodes (7): IgniteSequence, Hurry, Timing, Anim, IgniteOutcomeView, ReactionEvent, IgniteSequenceTests

### Community 23 - "HudView"
Cohesion: 0.07
Nodes (16): HudView, Gold, HoveredAspect, HoveredCatalyst, PauseAnchor, PauseEdgeColor, PauseHovered, PauseRect (+8 more)

### Community 24 - "RunState.RunState"
Cohesion: 0.14
Nodes (3): LoreTests, TimedCatalystTests, HudTests

### Community 25 - "ScreenFlow"
Cohesion: 0.12
Nodes (7): ScreenFlow, CanResetProgress, InCutscene, JournalFrom, Sandbox, State, ScreenFlowTests

### Community 27 - "Settings"
Cohesion: 0.12
Nodes (6): PauseMenu, Confirming, IsOpen, Layout, Settings, PauseTests

### Community 28 - "Vector2"
Cohesion: 0.13
Nodes (5): DepthMath, Timing, Timing, Layout, DepthClickTests

### Community 30 - "JournalView"
Cohesion: 0.06
Nodes (29): JournalView, BandTitle, CloseClick, Faded, Grid, GroupLabel, HintsRect, IndexRect (+21 more)

### Community 31 - "CatalystChoiceView"
Cohesion: 0.09
Nodes (15): FxRefs, ScreenFx, ShakeTiming, CatalystChoiceView, CardRow, Joined, Off, On (+7 more)

### Community 32 - "FontKind"
Cohesion: 0.08
Nodes (16): FontKind, Body, Logo, Name, Numeral, Tiny, Title, Fonts (+8 more)

### Community 33 - "AudioMute"
Cohesion: 0.10
Nodes (7): AudioMute, Muted, AudioMuteHook, VisibilityCallback, Haptics, Supported, SettingsHapticsTests

### Community 34 - "DepthRig"
Cohesion: 0.09
Nodes (10): CameraSway, SwayTiming, DepthRig, AnchorZ, CamOffset, Flat, ImageShift, RestPosition (+2 more)

### Community 35 - "TutorialManager"
Cohesion: 0.12
Nodes (6): TutorialManager, Finished, Sequence, Trial, TutorialStyle, ScoreParts

### Community 36 - "Sparks"
Cohesion: 0.10
Nodes (8): SparkParticles, LiveCount, Sparks, Lane, LaneCount, LiveCount, Particle, SparksTests

### Community 37 - "PointerInput"
Cohesion: 0.07
Nodes (10): Art, PointerInput, Bench, Down, Held, Hover, Rig, Up (+2 more)

### Community 38 - "ArtLibrary.Sprite"
Cohesion: 0.12
Nodes (3): KindColors, Row, RarityStarsTests

### Community 40 - "ScrollDrag"
Cohesion: 0.12
Nodes (6): ScrollDrag, Dragging, Held, ScrollRows, MaxScroll, ScrollRowsTests

### Community 41 - "Color"
Cohesion: 0.09
Nodes (24): Layout, Layout, Look, ReactionCutscene, Brew, Bursting, Closing, Gathering (+16 more)

### Community 42 - "JournalViewPagingTests.Open"
Cohesion: 0.13
Nodes (4): JournalPage, StarterKey, JournalPagesTests, JournalViewPagingTests

### Community 43 - "BenchRules"
Cohesion: 0.16
Nodes (4): BenchRules, ChainPlan, ChainPlanner, ChainStep

### Community 46 - "IEnumerator"
Cohesion: 0.21
Nodes (4): IntroTests, ManagerBootTests, PrefsSnapshot, WeeklyRunFlowTests

### Community 47 - "SparkMesh"
Cohesion: 0.13
Nodes (7): Dust, SparkMesh, BaseMaterial, Count, Mesh, Quad, Vert

### Community 49 - "RunOptions"
Cohesion: 0.17
Nodes (3): RunStats, RunOptions, EventCadenceTests

### Community 50 - "Lang"
Cohesion: 0.15
Nodes (5): Lang, Count, Keys, LangEntry, LangFile

### Community 51 - "ContentData.cs"
Cohesion: 0.19
Nodes (10): AspectData, AspectEffects, EffectData, Effects, EventData, EventOption, EventOutcome, Ops (+2 more)

### Community 52 - "GoalStat"
Cohesion: 0.10
Nodes (15): ContentNames, GoalStat, BestIgnite, ChainLongest, ComboLargest, DepthReached, Ignites, JournalComplete (+7 more)

### Community 54 - "Singleton"
Cohesion: 0.10
Nodes (11): ManagerSceneMigration, ContentManager, Database, Db, SaveManager, IntroSeen, Settings, TutorialDone (+3 more)

### Community 55 - "Transform"
Cohesion: 0.17
Nodes (3): Spawn, DevPanel, SceneBakeTests

### Community 57 - "SfxPlayer"
Cohesion: 0.15
Nodes (5): VoiceGate, SfxCueData, SfxPlayer, Played, SfxPlayerTests

### Community 58 - "MenuItem"
Cohesion: 0.15
Nodes (5): BalanceReports, CheckSprites, FixCandleImport, Reserialize, WebBuild

### Community 60 - "TutorialRegion"
Cohesion: 0.09
Nodes (23): TutorialRegion, Catalyst, EventHub, FullBench, Hand, IgniteButton, IgniteRow, JournalButton (+15 more)

### Community 61 - "CatalystEffect"
Cohesion: 0.09
Nodes (23): CatalystEffect, AllScale, CentreTwice, ChainFrom, ChainPlus, ComboBonus, DepthScale, Diagonals (+15 more)

### Community 62 - "TutorialManager.Step"
Cohesion: 0.13
Nodes (5): TutorialRect, TutorialAreaTests, TutorialStepsBakeTests, Baseline, StepRects

### Community 63 - "TileView"
Cohesion: 0.10
Nodes (9): TileView, FaceCentre, FaceSize, Hovered, Icon, Marked, Material, Pinged (+1 more)

### Community 64 - "CardView"
Cohesion: 0.14
Nodes (6): CardView, Layout, RarityStars, GlyphCached, Root, Card

### Community 67 - "ContentDatabase"
Cohesion: 0.15
Nodes (11): ContentAssets, AspectDefinition, ContentDatabase, ContentValidation, EventDefinition, GameRules, GoalDefinition, MaterialDefinition (+3 more)

### Community 68 - "SoundPlan.Music"
Cohesion: 0.20
Nodes (4): Fade, SoundPlan, Track, SoundPlanTests

### Community 69 - "RunOverView"
Cohesion: 0.15
Nodes (6): RunOverView, Again, DepthName, DepthValue, Timing, RunOverDepthTests

### Community 70 - "TestContent.Combo"
Cohesion: 0.20
Nodes (3): ScoreContext, RulesData, TestContent

### Community 71 - "LoopPlayer"
Cohesion: 0.14
Nodes (7): LoopPlayer, Applied, Output, Plays, Track, LoopTrack, SoundDirector

### Community 73 - "GameObject"
Cohesion: 0.19
Nodes (5): JournalShots, Dir, StarShots, Dir, ViewCapture

### Community 76 - "GameManager.ShowTitle"
Cohesion: 0.17
Nodes (3): GameClock, WeeklyRun, WeeklyRunTests

### Community 79 - "DepthMood"
Cohesion: 0.13
Nodes (8): DepthMood, Preset, FogTint, DepthStage, SwayOn, DepthSwitch, FlameSwap, SpriteSwap

### Community 80 - "MonoBehaviour"
Cohesion: 0.13
Nodes (11): RarityStarsTool, GoalRow, GoalsView, BarLeft, CloseClick, Faded, Grid, Ink (+3 more)

### Community 81 - "DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest"
Cohesion: 0.22
Nodes (6): DescentTests, RenderSampler, MainScene, TraceRecorder, TutorialTraceTests, WinReloadTests

### Community 83 - "ArtLibrary"
Cohesion: 0.21
Nodes (10): ArtLibraryBuilder, FlipbookImporter, Box, Frame, Info, Meta, Use, Sheet (+2 more)

### Community 84 - "Px.At"
Cohesion: 0.21
Nodes (3): PotencyPosition, Loop, Px

### Community 85 - "TutorialSequence"
Cohesion: 0.25
Nodes (8): TutorialSequence, CatalystTrialDef, TutorialAction, TutorialLayDef, TutorialTrialDef, CatalystDefinition, TutorialLay, TutorialTrial

### Community 86 - "AspectEffect"
Cohesion: 0.12
Nodes (17): AspectEffect, Anchor, Attuned, Bridge, Cold, Crossroads, Doubled, Echo (+9 more)

### Community 87 - "Rect"
Cohesion: 0.23
Nodes (4): Layout, TutorialAreaDef, TutorialStepDef, Layout

### Community 88 - "ContentEnums.cs"
Cohesion: 0.12
Nodes (15): AspectGroup, Cheap, Engine, AspectScope, Bench, Link, Tile, EventKind (+7 more)

### Community 89 - "EventOp"
Cohesion: 0.12
Nodes (16): EventOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+8 more)

### Community 91 - "Action"
Cohesion: 0.21
Nodes (5): Singletons, Wording, Marker, Warm, AspectInstance

### Community 93 - "AmbienceSpotsTests"
Cohesion: 0.23
Nodes (4): AmbienceSpots, SpotRule, SpotTimer, AmbienceSpotsTests

### Community 94 - "EffectOp"
Cohesion: 0.13
Nodes (15): EffectOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 95 - "Satchel"
Cohesion: 0.31
Nodes (3): Satchel, Total, SatchelTests

### Community 99 - "DepthTable"
Cohesion: 0.22
Nodes (5): TableShape, DepthTable, Shape, DepthFixture, Table

### Community 100 - "EventNeed"
Cohesion: 0.19
Nodes (9): EventNeed, Catalyst, None, Rack, Redraw, Trial, EventEffectDef, EventOptionDef (+1 more)

### Community 101 - "FlowState"
Cohesion: 0.14
Nodes (14): FlowState, AspectChoice, Bench, Boot, CatalystChoice, Descent, Ending, Event (+6 more)

### Community 104 - "SfxLibraryBuilder.Build"
Cohesion: 0.32
Nodes (5): SfxLibraryBuilder, CueFile, CueRow, TrackFile, TrackRow

### Community 105 - "TutorialActionKind"
Cohesion: 0.17
Nodes (12): TutorialActionKind, AwaitJournal, AwaitLay, Broken, ChainSummary, HoldWhileJournal, Ignite, MeasureBrokenChain (+4 more)

### Community 106 - "TutorialGate.Plan"
Cohesion: 0.23
Nodes (5): TutorialGate, TutorialPlan, AskSkip, None, Run

### Community 108 - "GameManager.PlayRun"
Cohesion: 0.22
Nodes (5): RunManager, AutoPlayer, LastSeed, Run, SeedOverride

### Community 110 - "RarityId"
Cohesion: 0.18
Nodes (10): RarityId, Common, Epic, Legendary, Mythic, Rare, Uncommon, Unset (+2 more)

### Community 113 - "Bench"
Cohesion: 0.33
Nodes (3): Bench, Count, CanIgnite

### Community 114 - "RunActionKind"
Cohesion: 0.20
Nodes (10): RunActionKind, Cheat, ChooseAspect, ChooseCatalyst, ChooseEvent, Deal, Ignite, Place (+2 more)

### Community 117 - "AutoplayTraceTests.Play"
Cohesion: 0.40
Nodes (4): AutoplayTraceTests, Result, Baseline, Dir

### Community 120 - "TutorialHole"
Cohesion: 0.25
Nodes (3): TutorialHole, FixedRect, Region

### Community 121 - "KindOrNone"
Cohesion: 0.22
Nodes (9): KindOrNone, Beast, Crystal, Metal, None, Ore, Plant, Potion (+1 more)

### Community 122 - "Kind"
Cohesion: 0.25
Nodes (8): Kind, Beast, Crystal, Metal, Ore, Plant, Potion, Powder

### Community 123 - "EventType"
Cohesion: 0.25
Nodes (8): EventType, Boon, Choice, Find, Gamble, Hazard, Lore, Shrine

### Community 124 - "RunPhase"
Cohesion: 0.25
Nodes (8): RunPhase, AspectOffer, DepthCleared, EventOffer, GiftOffer, Lost, Playing, Won

### Community 126 - "LayoutData"
Cohesion: 0.48
Nodes (4): LayoutData, PointData, RectData, TileData

### Community 127 - "AutoMove"
Cohesion: 0.29
Nodes (7): AutoMove, ChoseAspect, ChoseCatalyst, ChoseEvent, None, ReadyToIgnite, Redrew

### Community 128 - "EventNeedType"
Cohesion: 0.29
Nodes (6): EventNeedType, Catalyst, None, Rack, Redraw, Trial

### Community 132 - "TitleChoice"
Cohesion: 0.40
Nodes (5): TitleChoice, Begin, HowToPlay, Intro, Weekly

## Knowledge Gaps
- **472 isolated node(s):** `Use`, `FilePath`, `SharedDir`, `Dir`, `Dir` (+467 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 626 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **44 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ContentDb` connect `ContentDb` to `RunState`, `Journal`, `Unlocks.Fresh`, `Athanor.Gameplay`, `TierScaleTests.Db`, `Profile`, `LayoutPinTests`, `PrefabFixture`, `RunState.Ignite`, `BenchView`, `SpriteRenderer`, `GameManager`, `Test`, `AutoPlayer`, `IgniteSequence`, `RunState.RunState`, `IgniteTests`, `Phase3Tests`, `JournalView`, `CatalystChoiceView`, `Color`, `JournalViewPagingTests.Open`, `BenchRules`, `ChainTests`, `ArgumentException`, `RunOptions`, `ContentData.cs`, `RunState.ChooseEventOption`, `Singleton`, `GoldenShots`, `CardView`, `ContentDatabase`, `TestContent.Combo`, `GameObject`, `GameManager.ShowTitle`, `RunState.ChooseCatalyst`, `MonoBehaviour`, `TutorialTests`, `ContentData`, `RarityTests`, `ContentDatabaseTests`, `JournalSeedPageTests.Open`, `Dictionary`, `Kind`?**
  _High betweenness centrality (0.103) - this node is a cross-community bridge._
- **Are the 224 inferred relationships involving `ContentDb` (e.g. with `BalanceReports.BalanceMatrix()` and `BalanceReports.BalanceReport()`) actually correct?**
  _`ContentDb` has 224 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Use`, `FilePath`, `SharedDir` to the rest of the system?**
  _472 weakly-connected nodes found - possible missing edges._
- **Should `ContentDb` be split into smaller, more focused modules?**
  _Cohesion score 0.04066785927251044 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `ContentDb`, `RunState`, `Journal`, `unityengine`, `TitleChoice`, `LayoutPinTests`, `Profile`, `BenchView`, `Label`, `TitleView`, `SimpleCutscene`, `Vector3`, `IgniteSequence`, `ScreenFlow`, `Settings`, `JournalView`, `CatalystChoiceView`, `DepthRig`, `TutorialManager`, `Sparks`, `PointerInput`, `Color`, `IEnumerator`, `Singleton`, `Transform`, `RunOverView`, `LoopPlayer`, `Camera`, `GameObject`, `GameManager.ShowTitle`, `DepthMood`, `MonoBehaviour`, `DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest`, `ArtLibrary`, `FlowState`, `UnityTest`, `SfxLibraryBuilder.Build`, `GameManager.PlayRun`, `FullSlotsTests.Player_EventGiftWithEverySlotHeld_OpensTheBench`, `AutoplayTraceTests.Play`, `AutoHookTests`?**
  _High betweenness centrality (0.081) - this node is a cross-community bridge._
- **Are the 96 inferred relationships involving `RunState` (e.g. with `GoldenShots.BenchCrowded()` and `GoldenShots.BenchHand8()`) actually correct?**
  _`RunState` has 96 INFERRED edges - model-reasoned connections that need verification._
- **Should `RunState` be split into smaller, more focused modules?**
  _Cohesion score 0.04184992669598827 - nodes in this community are weakly interconnected._