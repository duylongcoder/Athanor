# Graph Report - Assets  (2026-12-03)

## Corpus Check
- 252 files · ~185,168 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 3722 nodes · 13585 edges · 138 communities (103 shown, 35 thin omitted)
- Extraction: 82% EXTRACTED · 18% INFERRED · 0% AMBIGUOUS · INFERRED: 2485 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- ContentDb
- Journal
- LayoutPinTests
- unityengine
- Athanor.Gameplay
- Phase3Tests
- PrefabFixture
- TestCase
- RunState
- SpriteRenderer
- IEnumerator
- Loc.T()
- GameObject
- Color
- Lang
- IgniteTests
- Athanor.Tests
- ContentTests
- Profile
- Unlocks.Fresh()
- TitleView
- GameManager
- Vector2
- ContentData
- Label
- RunState.Ignite()
- Transform
- ScreenFlow
- TearDown
- unityeditor
- SimpleCutscene
- List
- system
- Test
- RunState.RunState()
- BenchView
- AutoPlayer
- RunState.Place()
- IgniteSequence
- JournalView
- JournalPages
- Sprite
- Loc.Set()
- RarityStars
- TestContent.Combo()
- PrefsSnapshot
- BenchRules
- HudView
- PauseMenu
- Clickable
- Px.At()
- GameManager.ShowTitle()
- LoopPlayer
- TutorialRegion
- TutorialManager
- GoalStat
- Settings.FromJson()
- Vector3
- SparkMesh
- DepthRig
- CatalystEffect
- ManagerInspectors.cs
- SfxPlayer
- TutorialTests
- SoundPlan.Music()
- TutorialSequence
- Rect
- EventView
- UnityTest
- MenuItem
- SfxLibraryBuilder.Build()
- Camera
- AudioMute
- RulesTests
- Physics.CreateDOTweenPathTween()
- SaveManager
- ContentDatabase
- Action
- CatalystChoiceView
- RunState.Deal()
- WindowView
- AspectEffect
- AtlasBuilder
- PointerInput
- ContentEnums.cs
- DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest()
- EventOp
- EffectOp
- WeeklyRunTests
- DepthTable
- AmbienceSpotsTests
- EventNeed
- FlowState
- CameraSway
- GoalsView
- Json
- TutorialGate.Plan()
- TextAsset
- TutorialActionKind
- SettingsScrollViewTests
- ContentDatabaseTests
- TutorialStepsBakeTests
- FlipbookImporter
- StaticResetTests
- LabelLineBoxTests
- ContentValidation.Check()
- Save.SetTutorialDone()
- Singleton
- LinkPair
- RunActionKind
- ContentEnumTests
- IntroTests.AssertIntroPlaysToTheTitle()
- Haptics
- DevPanel
- KindOrNone
- SingletonTests
- TipKind
- TutorialHole
- Kind
- EventType
- RunPhase
- Dictionary
- AutoHookTests
- SpriteImportRules
- LayoutData
- ManagerSceneMigration.Apply()
- TitleChoice
- SparkParticles
- RunManager
- AutoMove
- FontBuilder
- WebBuild
- HudTests.CanRedraw_IsFalse_OffTheBench_EvenWithRedrawsLeft()
- EventNeedType
- TutorialSequenceEditor
- Dev.cs
- TestFx
- TierScaleTests.Db()

## God Nodes (most connected - your core abstractions)
1. `ContentDb` - 337 edges
2. `RunState` - 243 edges
3. `Journal` - 189 edges
4. `Athanor.Game` - 167 edges
5. `Athanor.Gameplay` - 131 edges
6. `Phase3Tests` - 130 edges
7. `GameManager` - 119 edges
8. `TitleView` - 105 edges
9. `JournalView` - 98 edges
10. `Athanor.Tests` - 94 edges

## Surprising Connections (you probably didn't know these)
- `RunState` --defines--> `Target`  [EXTRACTED]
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

## Communities (138 total, 35 thin omitted)

### Community 0 - "ContentDb"
Cohesion: 0.05
Nodes (17): ProfileData, RewardLogData, ContentDb, Aspects, Catalysts, Events, FinalDepth, Goals (+9 more)

### Community 1 - "Journal"
Cohesion: 0.08
Nodes (9): HintData, JournalData, Journal, Hints, KnownPairs, JournalTests, JournalRecipeIconTests, JournalSeedPageTests (+1 more)

### Community 2 - "LayoutPinTests"
Cohesion: 0.07
Nodes (10): DescentTimeline, Palette, RarityColors, DescentTimelineTests, IntroPanelTests, LayoutPinTests, MainSceneFixture, SceneBakeTests (+2 more)

### Community 3 - "unityengine"
Cohesion: 0.07
Nodes (3): KindColors, DG.Tweening, Athanor.Game

### Community 6 - "PrefabFixture"
Cohesion: 0.13
Nodes (5): JournalCell, Settings, PrefabBakeTests, PrefabFixture, TitleWeeklyTests

### Community 7 - "TestCase"
Cohesion: 0.06
Nodes (11): DepthLook, ScrollDrag, Dragging, Held, ScrollRows, MaxScroll, EventNote, DepthLookTests (+3 more)

### Community 8 - "RunState"
Cohesion: 0.05
Nodes (35): RunState, AspectOffer, Aspects, CurrentEvent, DepthBlocked, DepthHeated, EventOptions, HandDelta (+27 more)

### Community 9 - "SpriteRenderer"
Cohesion: 0.06
Nodes (12): RarityStarsTool, CardView, Layout, FogSheet, Flame, Flipbook, IsPlaying, GoalRow (+4 more)

### Community 10 - "IEnumerator"
Cohesion: 0.09
Nodes (3): Sfx, ChoiceCard, GoalReward

### Community 11 - "Loc.T()"
Cohesion: 0.08
Nodes (11): Loc, NativeName, Vi, Wording, Marker, Warm, Item, Row (+3 more)

### Community 12 - "GameObject"
Cohesion: 0.08
Nodes (9): GoldenShots, RendererKey, SharedDir, Lane, Sparks, LaneCount, LiveCount, GoldenShotTests (+1 more)

### Community 13 - "Color"
Cohesion: 0.05
Nodes (30): Layout, TileView, FaceCentre, FaceSize, Hovered, Icon, Marked, Material (+22 more)

### Community 14 - "Lang"
Cohesion: 0.07
Nodes (8): Code, Current, Lang, Count, Keys, LangEntry, LangFile, LangTests

### Community 15 - "IgniteTests"
Cohesion: 0.11
Nodes (5): Bench, Count, IgniteResolver, ResolveResult, IgniteTests

### Community 16 - "Athanor.Tests"
Cohesion: 0.07
Nodes (4): GameTestSetup, Athanor.EditorShared, Athanor.Tests, Athanor.Game.Tests

### Community 17 - "ContentTests"
Cohesion: 0.07
Nodes (3): RulesData, ContentTests, TestContent

### Community 18 - "Profile"
Cohesion: 0.08
Nodes (15): ProgressManager, Db, Journal, Profile, RunUnlocks, Sandbox, Profile, Completed (+7 more)

### Community 19 - "Unlocks.Fresh()"
Cohesion: 0.11
Nodes (6): Unlocks, Count, Ids, Rng, SeedCode, SeedCodeTests

### Community 20 - "TitleView"
Cohesion: 0.06
Nodes (15): Layout, PanelBox, Timing, TitleView, Asking, BeginPressed, CellMid, CreditY (+7 more)

### Community 21 - "GameManager"
Cohesion: 0.05
Nodes (21): GameManager, Bench, Db, Flow, IntroScene, Journal, JournalView, Paused (+13 more)

### Community 22 - "Vector2"
Cohesion: 0.10
Nodes (8): DepthMath, AnchorZ, TutorialStyle, Timing, Timing, Layout, DepthClickTests, DepthLayerTests

### Community 23 - "ContentData"
Cohesion: 0.08
Nodes (11): AspectData, AspectEffects, ContentData, EffectData, Effects, EventOutcome, GoalData, Ops (+3 more)

### Community 24 - "Label"
Cohesion: 0.08
Nodes (18): JournalPrefabTool, SettingsScrollTool, FontKind, Body, Logo, Name, Numeral, Tiny (+10 more)

### Community 26 - "Transform"
Cohesion: 0.07
Nodes (10): FxRefs, ScreenFx, ShakeTiming, Card, Row, GoalToast, Line, SlideOutAt (+2 more)

### Community 27 - "ScreenFlow"
Cohesion: 0.10
Nodes (7): ScreenFlow, CanResetProgress, InCutscene, JournalFrom, Sandbox, State, ScreenFlowTests

### Community 28 - "TearDown"
Cohesion: 0.06
Nodes (4): Mix, MotionTests, SettingsSoundTests, SfxTests

### Community 30 - "SimpleCutscene"
Cohesion: 0.06
Nodes (14): Cutscene, Playing, Skipped, IntroTimeline, DepthLine, DescentArrive, DescentLeave, DescentName (+6 more)

### Community 31 - "List"
Cohesion: 0.11
Nodes (7): Career, Newcomer, ColdCount, TriedCount, RunStats, Sim, EventResult

### Community 32 - "system"
Cohesion: 0.05
Nodes (3): IntroPanels, Panel, Cue

### Community 34 - "RunState.RunState()"
Cohesion: 0.16
Nodes (5): RunOptions, RunAction, RunSave, RunSaveData, RunSaveTests

### Community 35 - "BenchView"
Cohesion: 0.09
Nodes (14): BenchView, Hud, InputEnabled, TileCount, From, Hand, None, Tile (+6 more)

### Community 36 - "AutoPlayer"
Cohesion: 0.13
Nodes (4): AutoPlayer, KnowsTheWay, Move, RarityReportTests

### Community 37 - "RunState.Place()"
Cohesion: 0.16
Nodes (3): RunInvariants, CheckpointTests, RunInvariantsTests

### Community 38 - "IgniteSequence"
Cohesion: 0.14
Nodes (9): IgniteSequence, Hurry, Timing, Fx, Anim, IgniteOutcomeView, MaterialData, ReactionEvent (+1 more)

### Community 39 - "JournalView"
Cohesion: 0.06
Nodes (30): Grid, JournalView, BandTitle, CloseClick, Faded, GroupLabel, HintsRect, IndexRect (+22 more)

### Community 40 - "JournalPages"
Cohesion: 0.12
Nodes (7): JournalPage, StarterKey, JournalPages, Count, Pages, JournalPagesTests, JournalViewPagingTests

### Community 41 - "Sprite"
Cohesion: 0.09
Nodes (11): ArtLibraryBuilder, DepthMood, Preset, FogTint, DepthStage, SwayOn, DepthSwitch, FlameSwap (+3 more)

### Community 42 - "Loc.Set()"
Cohesion: 0.13
Nodes (6): EditorGlobals, JournalShots, Dir, StarShots, Dir, ViewCapture

### Community 43 - "RarityStars"
Cohesion: 0.09
Nodes (5): Singletons, RarityStars, GlyphCached, Root, RarityStarsTests

### Community 44 - "TestContent.Combo()"
Cohesion: 0.14
Nodes (3): ScoreContext, CatalystData, RecipeData

### Community 45 - "PrefsSnapshot"
Cohesion: 0.18
Nodes (8): GameClock, CheckpointFlowTests, ManagerBootTests, MainScene, PrefsSnapshot, ResumeRunTests, TutorialTraceTests, WeeklyRunFlowTests

### Community 46 - "BenchRules"
Cohesion: 0.15
Nodes (4): BenchRules, ChainPlan, ChainPlanner, ChainStep

### Community 47 - "HudView"
Cohesion: 0.07
Nodes (11): HudView, Gold, HoveredAspect, HoveredCatalyst, PauseEdgeColor, PauseHovered, PauseRect, PauseShown (+3 more)

### Community 48 - "PauseMenu"
Cohesion: 0.13
Nodes (5): Layout, PauseMenu, Confirming, IsOpen, PauseTests

### Community 49 - "Clickable"
Cohesion: 0.11
Nodes (7): Clickable, RunOverView, Again, DepthName, DepthValue, Timing, RunOverDepthTests

### Community 50 - "Px.At()"
Cohesion: 0.12
Nodes (6): PauseAnchor, PotencyPosition, RedrawAnchor, Loop, Quad, Px

### Community 51 - "GameManager.ShowTitle()"
Cohesion: 0.11
Nodes (8): Save, HasRun, IntroSeen, TutorialDone, WeekAsked, Checkpoint, CheckpointData, RunSaveStoreTests

### Community 52 - "LoopPlayer"
Cohesion: 0.15
Nodes (8): LoopPlayer, Applied, Output, Plays, Track, SoundDirector, LoopCue, LoopPlayerTests

### Community 53 - "TutorialRegion"
Cohesion: 0.07
Nodes (23): TutorialRegion, Catalyst, EventHub, FullBench, Hand, IgniteButton, IgniteRow, JournalButton (+15 more)

### Community 54 - "TutorialManager"
Cohesion: 0.18
Nodes (4): TutorialManager, Finished, Sequence, Trial

### Community 55 - "GoalStat"
Cohesion: 0.10
Nodes (15): ContentNames, GoalStat, BestIgnite, ChainLongest, ComboLargest, DepthReached, Ignites, JournalComplete (+7 more)

### Community 57 - "Vector3"
Cohesion: 0.17
Nodes (3): Layout, LinkView, Motion

### Community 58 - "SparkMesh"
Cohesion: 0.12
Nodes (6): Dust, SparkMesh, BaseMaterial, Count, Mesh, Vert

### Community 59 - "DepthRig"
Cohesion: 0.12
Nodes (7): DepthLayer, DepthRig, CamOffset, Flat, ImageShift, RestPosition, WorldTexture

### Community 60 - "CatalystEffect"
Cohesion: 0.09
Nodes (23): CatalystEffect, AllScale, CentreTwice, ChainFrom, ChainPlus, ComboBonus, DepthScale, Diagonals (+15 more)

### Community 61 - "ManagerInspectors.cs"
Cohesion: 0.11
Nodes (7): ContentDatabaseEditor, MaterialDefinitionEditor, ProgressManagerEditor, RunManagerEditor, ContentSnapshot, FilePath, ContentSnapshotTests

### Community 62 - "SfxPlayer"
Cohesion: 0.17
Nodes (5): VoiceGate, SfxCueData, SfxPlayer, Played, SfxPlayerTests

### Community 64 - "SoundPlan.Music()"
Cohesion: 0.20
Nodes (4): Fade, SoundPlan, Track, SoundPlanTests

### Community 65 - "TutorialSequence"
Cohesion: 0.19
Nodes (8): TutorialSequence, CatalystTrialDef, TutorialAction, TutorialLayDef, TutorialStepDef, TutorialTrialDef, TutorialLay, TutorialTrial

### Community 66 - "Rect"
Cohesion: 0.16
Nodes (3): TutorialAreaDef, TutorialRect, TutorialAreaTests

### Community 67 - "EventView"
Cohesion: 0.15
Nodes (6): EventView, Outcome, UiButton, ClickCue, Disabled, Text

### Community 68 - "UnityTest"
Cohesion: 0.28
Nodes (4): AutoplayTraceTests, Result, Result, SfxTraceTests

### Community 69 - "MenuItem"
Cohesion: 0.17
Nodes (4): BalanceReports, CheckSprites, FixCandleImport, Reserialize

### Community 70 - "SfxLibraryBuilder.Build()"
Cohesion: 0.15
Nodes (6): CueFile, CueRow, SfxLibraryBuilder, TrackFile, TrackRow, LoopTrack

### Community 72 - "AudioMute"
Cohesion: 0.16
Nodes (4): AudioMute, Muted, AudioMuteHook, VisibilityCallback

### Community 75 - "SaveManager"
Cohesion: 0.12
Nodes (5): SaveManager, IntroSeen, Settings, TutorialDone, SettingsHapticsTests

### Community 76 - "ContentDatabase"
Cohesion: 0.16
Nodes (16): AspectDefinition, CatalystDefinition, ContentDatabase, RarityId, Common, Epic, Legendary, Mythic (+8 more)

### Community 77 - "Action"
Cohesion: 0.18
Nodes (5): Align, Centre, Left, Right, Spawn

### Community 78 - "CatalystChoiceView"
Cohesion: 0.18
Nodes (6): CardRow, CatalystChoiceView, Joined, Off, On, ChoiceHookTests

### Community 79 - "RunState.Deal()"
Cohesion: 0.25
Nodes (3): Satchel, Total, SatchelTests

### Community 80 - "WindowView"
Cohesion: 0.21
Nodes (6): Layout, Look, Timing, WindowView, Picture, Soft

### Community 81 - "AspectEffect"
Cohesion: 0.12
Nodes (17): AspectEffect, Anchor, Attuned, Bridge, Cold, Crossroads, Doubled, Echo (+9 more)

### Community 83 - "PointerInput"
Cohesion: 0.15
Nodes (8): PointerInput, Bench, Down, Held, Hover, Rig, Up, World

### Community 84 - "ContentEnums.cs"
Cohesion: 0.12
Nodes (15): AspectGroup, Cheap, Engine, AspectScope, Bench, Link, Tile, EventKind (+7 more)

### Community 85 - "DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest()"
Cohesion: 0.26
Nodes (4): DescentTests, RenderSampler, TraceRecorder, WinReloadTests

### Community 86 - "EventOp"
Cohesion: 0.13
Nodes (15): EventOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 87 - "EffectOp"
Cohesion: 0.13
Nodes (15): EffectOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 89 - "DepthTable"
Cohesion: 0.22
Nodes (5): TableShape, DepthTable, Shape, DepthFixture, Table

### Community 90 - "AmbienceSpotsTests"
Cohesion: 0.25
Nodes (4): AmbienceSpots, SpotRule, SpotTimer, AmbienceSpotsTests

### Community 91 - "EventNeed"
Cohesion: 0.20
Nodes (10): EventNeed, Catalyst, None, Rack, Redraw, Trial, EventDefinition, EventEffectDef (+2 more)

### Community 92 - "FlowState"
Cohesion: 0.14
Nodes (14): FlowState, AspectChoice, Bench, Boot, CatalystChoice, Descent, Ending, Event (+6 more)

### Community 93 - "CameraSway"
Cohesion: 0.19
Nodes (3): CameraSway, SwayTiming, MainDepthTests

### Community 94 - "GoalsView"
Cohesion: 0.17
Nodes (9): GoalsView, BarLeft, CloseClick, Faded, Ink, IsOpen, Teal, Grid (+1 more)

### Community 96 - "TutorialGate.Plan()"
Cohesion: 0.21
Nodes (5): TutorialGate, TutorialPlan, AskSkip, None, Run

### Community 98 - "TutorialActionKind"
Cohesion: 0.17
Nodes (12): TutorialActionKind, AwaitJournal, AwaitLay, Broken, ChainSummary, HoldWhileJournal, Ignite, MeasureBrokenChain (+4 more)

### Community 99 - "SettingsScrollViewTests"
Cohesion: 0.30
Nodes (3): SettingsScrollViewTests, LangHit, RowCount

### Community 101 - "TutorialStepsBakeTests"
Cohesion: 0.17
Nodes (5): Baseline, StepRects, TutorialStepsBakeTests, Baseline, Dir

### Community 102 - "FlipbookImporter"
Cohesion: 0.18
Nodes (7): Box, FlipbookImporter, Frame, Info, Meta, Use, Sheet

### Community 105 - "ContentValidation.Check()"
Cohesion: 0.22
Nodes (4): ContentAssets, ContentValidation, ContentAssetTests, ContentValidationTests

### Community 107 - "Singleton"
Cohesion: 0.22
Nodes (6): ContentManager, Database, Db, Singleton, Exists, Instance

### Community 109 - "RunActionKind"
Cohesion: 0.20
Nodes (10): RunActionKind, Cheat, ChooseAspect, ChooseCatalyst, ChooseEvent, Deal, Ignite, Place (+2 more)

### Community 113 - "DevPanel"
Cohesion: 0.28
Nodes (5): DevPanel, DevCheat, AddRedraws, AddTrials, ClearDepth

### Community 114 - "KindOrNone"
Cohesion: 0.22
Nodes (9): KindOrNone, Beast, Crystal, Metal, None, Ore, Plant, Potion (+1 more)

### Community 116 - "TipKind"
Cohesion: 0.25
Nodes (8): TipKind, Aspect, Catalyst, Material, None, Pause, Redraw, TileNote

### Community 117 - "TutorialHole"
Cohesion: 0.29
Nodes (3): TutorialHole, FixedRect, Region

### Community 118 - "Kind"
Cohesion: 0.25
Nodes (8): Kind, Beast, Crystal, Metal, Ore, Plant, Potion, Powder

### Community 119 - "EventType"
Cohesion: 0.25
Nodes (8): EventType, Boon, Choice, Find, Gamble, Hazard, Lore, Shrine

### Community 120 - "RunPhase"
Cohesion: 0.25
Nodes (7): RunPhase, AspectOffer, DepthCleared, EventOffer, Lost, Playing, Won

### Community 124 - "LayoutData"
Cohesion: 0.48
Nodes (4): LayoutData, PointData, RectData, TileData

### Community 126 - "TitleChoice"
Cohesion: 0.29
Nodes (7): TitleChoice, Begin, Checkpoint, Continue, HowToPlay, Intro, Weekly

### Community 128 - "RunManager"
Cohesion: 0.29
Nodes (5): RunManager, AutoPlayer, LastSeed, Run, SeedOverride

### Community 129 - "AutoMove"
Cohesion: 0.29
Nodes (7): AutoMove, ChoseAspect, ChoseCatalyst, ChoseEvent, None, ReadyToIgnite, Redrew

### Community 133 - "EventNeedType"
Cohesion: 0.33
Nodes (6): EventNeedType, Catalyst, None, Rack, Redraw, Trial

## Knowledge Gaps
- **471 isolated node(s):** `Use`, `FilePath`, `SharedDir`, `Dir`, `Dir` (+466 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 669 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **35 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ContentDb` connect `ContentDb` to `Journal`, `LayoutPinTests`, `Athanor.Gameplay`, `Phase3Tests`, `PrefabFixture`, `HudTests.CanRedraw_IsFalse_OffTheBench_EvenWithRedrawsLeft()`, `RunState`, `SpriteRenderer`, `IEnumerator`, `Loc.T()`, `GameObject`, `Color`, `TierScaleTests.Db()`, `IgniteTests`, `ContentTests`, `Profile`, `Unlocks.Fresh()`, `GameManager`, `ContentData`, `RunState.Ignite()`, `Transform`, `SimpleCutscene`, `List`, `Test`, `RunState.RunState()`, `BenchView`, `AutoPlayer`, `RunState.Place()`, `IgniteSequence`, `JournalView`, `JournalPages`, `Loc.Set()`, `RarityStars`, `TestContent.Combo()`, `BenchRules`, `HudView`, `GameManager.ShowTitle()`, `TutorialTests`, `EventView`, `RulesTests`, `WeeklyRunTests`, `GoalsView`, `ContentDatabaseTests`, `ContentValidation.Check()`, `Singleton`, `Kind`, `Dictionary`?**
  _High betweenness centrality (0.092) - this node is a cross-community bridge._
- **Are the 158 inferred relationships involving `ContentDb` (e.g. with `BalanceReports.BalanceMatrix()` and `BalanceReports.BalanceReport()`) actually correct?**
  _`ContentDb` has 158 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Use`, `FilePath`, `SharedDir` to the rest of the system?**
  _471 weakly-connected nodes found - possible missing edges._
- **Should `ContentDb` be split into smaller, more focused modules?**
  _Cohesion score 0.054982817869415807 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `RunManager`, `Journal`, `LayoutPinTests`, `unityengine`, `ContentDb`, `PrefabFixture`, `RunState`, `IEnumerator`, `GameObject`, `Color`, `Profile`, `TitleView`, `Transform`, `ScreenFlow`, `SimpleCutscene`, `List`, `BenchView`, `IgniteSequence`, `JournalView`, `Sprite`, `PrefsSnapshot`, `PauseMenu`, `Clickable`, `GameManager.ShowTitle()`, `LoopPlayer`, `TutorialManager`, `EventView`, `UnityTest`, `SfxLibraryBuilder.Build()`, `Camera`, `CatalystChoiceView`, `WindowView`, `PointerInput`, `DescentTests.Descent_NightBeforeNewPicture_AndEverythingBackAtRest()`, `FlowState`, `CameraSway`, `GoalsView`, `Singleton`, `IntroTests.AssertIntroPlaysToTheTitle()`, `DevPanel`, `AutoHookTests`, `TitleChoice`?**
  _High betweenness centrality (0.084) - this node is a cross-community bridge._
- **Are the 68 inferred relationships involving `RunState` (e.g. with `GoldenShots.BenchCrowded()` and `GoldenShots.BenchHand8()`) actually correct?**
  _`RunState` has 68 INFERRED edges - model-reasoned connections that need verification._
- **Should `Journal` be split into smaller, more focused modules?**
  _Cohesion score 0.07728474875110197 - nodes in this community are weakly interconnected._