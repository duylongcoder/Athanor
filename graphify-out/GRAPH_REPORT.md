# Graph Report - Assets  (2026-12-05)

## Corpus Check
- 257 files · ~194,403 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 1398 file(s) not represented in the graph (top: .meta 1025, .asset 293, .shader 24)
- WARNING: 1398 of 1971 files seen (71%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 3782 nodes · 14372 edges · 130 communities (92 shown, 38 thin omitted)
- Extraction: 80% EXTRACTED · 20% INFERRED · 0% AMBIGUOUS · INFERRED: 2929 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `87512c7f`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Athanor.Gameplay
- IgniteTests
- JournalView
- ContentDb
- unityengine
- LayoutPinTests
- TitleView
- Phase3Tests
- SpriteRenderer
- Test
- IEnumerator
- PrefabFixture
- TestCase
- RunState
- Label
- unityeditor
- Vector2
- GameManager
- Profile
- TutorialTests
- Rarities.RarityOf
- List
- Journal
- Clickable
- ArgumentException
- DepthRig
- HudView
- BenchView
- SimpleCutscene.Descent
- AutoPlayer
- Unlocks.Fresh
- CardView
- GameManager.PlayRun
- ScreenFlow
- RunState.Ignite
- Color
- Rng
- ContentAssets.Data
- SparkMesh
- BenchRules
- WindowView
- Sparks
- TutorialRegion
- TutorialFlowTests
- RunState.RunState
- ChainTests
- LoopPlayer
- IgniteSequence
- PauseMenu
- MenuItem
- TutorialManager
- Settings.FromJson
- GameObject
- SimpleCutscene
- RarityId
- CatalystEffect
- GoalStat
- StarShots.Run
- TileView
- Vector3
- SoundPlan.Music
- SfxPlayer
- LangTests
- TutorialSequence
- FullSlotsTests.Player_EventGiftWithEverySlotHeld_OpensTheBench
- LocTests
- CatalystChoiceView
- DepthTable
- Physics.CreateDOTweenPathTween
- ContentDatabase
- RunState.ChooseCatalyst
- SaveManager
- ArtLibrary
- TearDown
- AudioMute
- Rect
- SetUp
- system_reflection
- TestContent.Combo
- AspectEffect
- SfxLibraryBuilder.Build
- AtlasBuilder
- ContentEnums.cs
- EventNeed
- EventOp
- TimedAspectTests.Content
- Lang
- WeeklyRunTests
- StaticResetTests
- ProgressManager
- AmbienceSpotsTests
- EffectOp
- FlowState
- Json
- TutorialManager.Step
- Singleton
- TutorialManager.Show
- TutorialActionKind
- GoldenShots.Write
- SfxTests
- Haptics.Pulse
- ContentValidation.Check
- Lang.Parse
- ContentEnumTests
- FlipbookImporter
- AutoHookTests
- DevPanel
- Dictionary
- TipKind
- EndingLinesTests.EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo
- AutoMove
- EventType
- RunPhase
- Probe
- SpriteImportRules
- LayoutData
- ManagerSceneMigration.Apply
- TitleChoice
- EventNeedType
- IntroTests.AssertIntroPlaysToTheTitle
- FontBuilder
- TutorialSequenceEditor
- RarityStarsTool.Grow
- Dev.cs
- IntroPanels
- KindColors.cs
- Baseline

## God Nodes (most connected - your core abstractions)
1. `ContentDb` - 390 edges
2. `RunState` - 277 edges
3. `Journal` - 206 edges
4. `Athanor.Game` - 168 edges
5. `Athanor.Gameplay` - 136 edges
6. `Phase3Tests` - 131 edges
7. `GameManager` - 119 edges
8. `TitleView` - 103 edges
9. `Athanor.Tests` - 99 edges
10. `JournalView` - 96 edges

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

## Communities (130 total, 38 thin omitted)

### Community 0 - "Athanor.Gameplay"
Cohesion: 0.05
Nodes (4): Athanor.Gameplay, Athanor.Tests, Athanor.Game.Tests, RewardKinds

### Community 1 - "IgniteTests"
Cohesion: 0.05
Nodes (19): CatalystData, HintData, JournalData, Kind, Beast, Crystal, Metal, Ore (+11 more)

### Community 2 - "JournalView"
Cohesion: 0.04
Nodes (40): Loc, Code, Current, NativeName, Vi, Wording, Marker, Warm (+32 more)

### Community 3 - "ContentDb"
Cohesion: 0.05
Nodes (14): ContentDb, Aspects, Catalysts, Events, FinalDepth, Goals, Materials, NoEventWeight (+6 more)

### Community 4 - "unityengine"
Cohesion: 0.06
Nodes (3): DG.Tweening, Athanor.Game, Cue

### Community 5 - "LayoutPinTests"
Cohesion: 0.07
Nodes (8): DescentTimeline, DescentTimelineTests, IntroPanelTests, LayoutPinTests, MainSceneFixture, SceneBakeTests, SfxBakeTests, SoundBakeTests

### Community 6 - "TitleView"
Cohesion: 0.05
Nodes (19): PauseAnchor, RedrawAnchor, Sfx, TitleView, Asking, BeginPressed, CellMid, CreditY (+11 more)

### Community 7 - "Phase3Tests"
Cohesion: 0.10
Nodes (4): ContentData, GoalData, Phase3Tests, WalkOn

### Community 8 - "SpriteRenderer"
Cohesion: 0.05
Nodes (20): Slot, Flame, FxRefs, ScreenFx, ShakeTiming, Align, Centre, Left (+12 more)

### Community 9 - "Test"
Cohesion: 0.06
Nodes (3): RecipeData, ContentTests, RulesTests

### Community 10 - "IEnumerator"
Cohesion: 0.11
Nodes (15): AutoplayTraceTests, Result, CheckpointFlowTests, DescentTests, RenderSampler, ManagerBootTests, MainScene, PrefsSnapshot (+7 more)

### Community 11 - "PrefabFixture"
Cohesion: 0.13
Nodes (4): Settings, PrefabBakeTests, PrefabFixture, TitleWeeklyTests

### Community 12 - "TestCase"
Cohesion: 0.06
Nodes (11): DepthLook, ScrollDrag, Dragging, Held, ScrollRows, MaxScroll, EventNote, DepthLookTests (+3 more)

### Community 13 - "RunState"
Cohesion: 0.04
Nodes (37): RunState, AspectOffer, Aspects, CurrentEvent, DepthBlocked, DepthHeated, EventOptions, HandDelta (+29 more)

### Community 14 - "Label"
Cohesion: 0.06
Nodes (19): SettingsScrollTool, FontKind, Body, Logo, Name, Numeral, Tiny, Title (+11 more)

### Community 15 - "unityeditor"
Cohesion: 0.05
Nodes (9): Athanor.EditorTools, ContentDatabaseEditor, MaterialDefinitionEditor, IntroSceneTool, ProgressManagerEditor, RunManagerEditor, ContentSnapshot, FilePath (+1 more)

### Community 16 - "Vector2"
Cohesion: 0.07
Nodes (15): Layout, DepthMath, PointerInput, Bench, Down, Held, Hover, Rig (+7 more)

### Community 17 - "GameManager"
Cohesion: 0.05
Nodes (22): GameManager, Bench, Db, Flow, IntroScene, Journal, JournalView, Paused (+14 more)

### Community 18 - "Profile"
Cohesion: 0.09
Nodes (11): ProfileData, RewardLogData, Profile, Completed, Level, Planted, PlantedAny, Rewards (+3 more)

### Community 19 - "TutorialTests"
Cohesion: 0.08
Nodes (10): RunManager, AutoPlayer, LastSeed, Run, SeedOverride, IgniteOutcome, Satchel, Total (+2 more)

### Community 20 - "Rarities.RarityOf"
Cohesion: 0.07
Nodes (13): AspectEffects, Effects, MaterialData, Ops, Rarities, StatIds, JournalPage, StarterKey (+5 more)

### Community 21 - "List"
Cohesion: 0.10
Nodes (7): Sim, Career, Newcomer, ColdCount, TriedCount, RunStats, EventResult

### Community 22 - "Journal"
Cohesion: 0.12
Nodes (11): EffectData, EventData, EventOption, EventOutcome, Journal, Hints, KnownPairs, RunOptions (+3 more)

### Community 23 - "Clickable"
Cohesion: 0.06
Nodes (22): Clickable, GoalRow, GoalsView, BarLeft, CloseClick, Faded, Grid, Ink (+14 more)

### Community 24 - "ArgumentException"
Cohesion: 0.10
Nodes (5): RarityFloorData, RulesData, RarityFloorTests, RarityTests, TestContent

### Community 25 - "DepthRig"
Cohesion: 0.06
Nodes (12): CameraSway, SwayTiming, DepthRig, AnchorZ, CamOffset, Flat, ImageShift, RestPosition (+4 more)

### Community 26 - "HudView"
Cohesion: 0.06
Nodes (14): HudView, Gold, HoveredAspect, HoveredCatalyst, PauseEdgeColor, PauseHovered, PauseRect, PauseShown (+6 more)

### Community 27 - "BenchView"
Cohesion: 0.08
Nodes (15): BenchView, From, Hand, None, Tile, Hud, InputEnabled, Pick (+7 more)

### Community 28 - "SimpleCutscene.Descent"
Cohesion: 0.12
Nodes (5): Cutscene, Playing, Skipped, Motion, MotionTests

### Community 29 - "AutoPlayer"
Cohesion: 0.11
Nodes (3): AutoPlayer, KnowsTheWay, Move

### Community 30 - "Unlocks.Fresh"
Cohesion: 0.11
Nodes (6): Unlocks, Count, Ids, SeedCode, RarityReportTests, SeedCodeTests

### Community 31 - "CardView"
Cohesion: 0.09
Nodes (7): CardView, Layout, RarityStars, GlyphCached, Root, Card, RarityStarsTests

### Community 32 - "GameManager.PlayRun"
Cohesion: 0.09
Nodes (8): Save, HasRun, IntroSeen, TutorialDone, WeekAsked, Checkpoint, CheckpointData, RunSaveStoreTests

### Community 33 - "ScreenFlow"
Cohesion: 0.12
Nodes (7): ScreenFlow, CanResetProgress, InCutscene, JournalFrom, Sandbox, State, ScreenFlowTests

### Community 35 - "Color"
Cohesion: 0.08
Nodes (27): JournalPrefabTool, Layout, Look, ReactionCutscene, Brew, Bursting, Closing, Gathering (+19 more)

### Community 36 - "Rng"
Cohesion: 0.15
Nodes (3): RunInvariants, Rng, RunInvariantsTests

### Community 37 - "ContentAssets.Data"
Cohesion: 0.15
Nodes (3): JournalRecipeIconTests, JournalSeedPageTests, TierScaleTests

### Community 38 - "SparkMesh"
Cohesion: 0.11
Nodes (8): Dust, Loop, SparkMesh, BaseMaterial, Count, Mesh, Quad, Vert

### Community 39 - "BenchRules"
Cohesion: 0.14
Nodes (4): BenchRules, ChainPlan, ChainPlanner, ChainStep

### Community 40 - "WindowView"
Cohesion: 0.10
Nodes (12): WindowView, Picture, Soft, Timing, DepthMood, Preset, FogTint, DepthStage (+4 more)

### Community 41 - "Sparks"
Cohesion: 0.11
Nodes (8): SparkParticles, LiveCount, Sparks, Lane, LaneCount, LiveCount, Particle, SparksTests

### Community 42 - "TutorialRegion"
Cohesion: 0.07
Nodes (25): TutorialRect, TutorialRegion, Catalyst, EventHub, FullBench, Hand, IgniteButton, IgniteRow (+17 more)

### Community 43 - "TutorialFlowTests"
Cohesion: 0.10
Nodes (7): TutorialRules, TutorialGate, TutorialPlan, AskSkip, None, Run, TutorialFlowTests

### Community 44 - "RunState.RunState"
Cohesion: 0.20
Nodes (4): RunAction, RunSave, RunSaveData, RunSaveTests

### Community 46 - "LoopPlayer"
Cohesion: 0.15
Nodes (8): LoopPlayer, Applied, Output, Plays, Track, SoundDirector, LoopCue, LoopPlayerTests

### Community 47 - "IgniteSequence"
Cohesion: 0.19
Nodes (5): IgniteSequence, Hurry, Timing, Anim, ReactionEvent

### Community 48 - "PauseMenu"
Cohesion: 0.15
Nodes (5): PauseMenu, Confirming, IsOpen, Layout, PauseTests

### Community 49 - "MenuItem"
Cohesion: 0.14
Nodes (5): BalanceReports, CheckSprites, FixCandleImport, Reserialize, WebBuild

### Community 50 - "TutorialManager"
Cohesion: 0.16
Nodes (6): TutorialManager, Finished, IgniteOutcomeView, Sequence, Trial, ScoreParts

### Community 53 - "SimpleCutscene"
Cohesion: 0.12
Nodes (10): IntroTimeline, SimpleCutscene, DepthLine, DescentArrive, DescentLeave, DescentName, IntroPage, IntroScene (+2 more)

### Community 54 - "RarityId"
Cohesion: 0.09
Nodes (19): KindOrNone, Beast, Crystal, Metal, None, Ore, Plant, Potion (+11 more)

### Community 55 - "CatalystEffect"
Cohesion: 0.09
Nodes (23): CatalystEffect, AllScale, CentreTwice, ChainFrom, ChainPlus, ComboBonus, DepthScale, Diagonals (+15 more)

### Community 56 - "GoalStat"
Cohesion: 0.11
Nodes (15): ContentNames, GoalStat, BestIgnite, ChainLongest, ComboLargest, DepthReached, Ignites, JournalComplete (+7 more)

### Community 57 - "StarShots.Run"
Cohesion: 0.16
Nodes (5): JournalShots, Dir, StarShots, Dir, ViewCapture

### Community 58 - "TileView"
Cohesion: 0.12
Nodes (10): TileView, FaceCentre, FaceSize, Hovered, Icon, Marked, Material, Pinged (+2 more)

### Community 59 - "Vector3"
Cohesion: 0.16
Nodes (3): Layout, Layout, Px

### Community 60 - "SoundPlan.Music"
Cohesion: 0.19
Nodes (4): Fade, SoundPlan, Track, SoundPlanTests

### Community 61 - "SfxPlayer"
Cohesion: 0.17
Nodes (5): VoiceGate, SfxCueData, SfxPlayer, Played, SfxPlayerTests

### Community 63 - "TutorialSequence"
Cohesion: 0.19
Nodes (8): TutorialSequence, CatalystTrialDef, TutorialAction, TutorialLayDef, TutorialTrialDef, CatalystDefinition, TutorialLay, TutorialTrial

### Community 64 - "FullSlotsTests.Player_EventGiftWithEverySlotHeld_OpensTheBench"
Cohesion: 0.16
Nodes (12): RunActionKind, Cheat, ChooseAspect, ChooseCatalyst, ChooseEvent, Deal, Ignite, Place (+4 more)

### Community 65 - "LocTests"
Cohesion: 0.14
Nodes (3): LocalizationManager, TestLang, LocTests

### Community 66 - "CatalystChoiceView"
Cohesion: 0.20
Nodes (7): CatalystChoiceView, CardRow, Joined, Off, On, ChoiceCard, ChoiceHookTests

### Community 67 - "DepthTable"
Cohesion: 0.16
Nodes (6): TableShape, DepthTable, Shape, FogSheet, DepthFixture, Table

### Community 69 - "ContentDatabase"
Cohesion: 0.23
Nodes (7): AspectDefinition, ContentDatabase, GameRules, GoalDefinition, MaterialDefinition, RecipeDefinition, ContentDatabaseTests

### Community 71 - "SaveManager"
Cohesion: 0.13
Nodes (5): SaveManager, IntroSeen, Settings, TutorialDone, SettingsHapticsTests

### Community 72 - "ArtLibrary"
Cohesion: 0.18
Nodes (6): ArtLibraryBuilder, Flipbook, IsPlaying, FlipbookSheet, Fx, ArtLibrary

### Community 74 - "AudioMute"
Cohesion: 0.19
Nodes (4): AudioMute, Muted, AudioMuteHook, VisibilityCallback

### Community 80 - "AspectEffect"
Cohesion: 0.12
Nodes (17): AspectEffect, Anchor, Attuned, Bridge, Cold, Crossroads, Doubled, Echo (+9 more)

### Community 81 - "SfxLibraryBuilder.Build"
Cohesion: 0.23
Nodes (6): SfxLibraryBuilder, CueFile, CueRow, TrackFile, TrackRow, LoopTrack

### Community 83 - "ContentEnums.cs"
Cohesion: 0.12
Nodes (15): AspectGroup, Cheap, Engine, AspectScope, Bench, Link, Tile, EventKind (+7 more)

### Community 84 - "EventNeed"
Cohesion: 0.17
Nodes (10): EventNeed, Catalyst, None, Rack, Redraw, Trial, EventDefinition, EventEffectDef (+2 more)

### Community 85 - "EventOp"
Cohesion: 0.12
Nodes (16): EventOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+8 more)

### Community 87 - "Lang"
Cohesion: 0.25
Nodes (3): Lang, Count, Keys

### Community 88 - "WeeklyRunTests"
Cohesion: 0.21
Nodes (3): GameClock, WeeklyRun, WeeklyRunTests

### Community 90 - "ProgressManager"
Cohesion: 0.16
Nodes (6): ProgressManager, Db, Journal, Profile, RunUnlocks, Sandbox

### Community 91 - "AmbienceSpotsTests"
Cohesion: 0.23
Nodes (4): AmbienceSpots, SpotRule, SpotTimer, AmbienceSpotsTests

### Community 92 - "EffectOp"
Cohesion: 0.13
Nodes (15): EffectOp, BlockTile, CatalystGift, CatalystUpgrade, FirstTriple, GiveDiscovery, Hand, HeatTile (+7 more)

### Community 93 - "FlowState"
Cohesion: 0.14
Nodes (14): FlowState, AspectChoice, Bench, Boot, CatalystChoice, Descent, Ending, Event (+6 more)

### Community 95 - "TutorialManager.Step"
Cohesion: 0.26
Nodes (3): TutorialStepsBakeTests, Baseline, StepRects

### Community 96 - "Singleton"
Cohesion: 0.18
Nodes (7): ContentManager, Database, Db, Singleton, Exists, Instance, Singletons

### Community 97 - "TutorialManager.Show"
Cohesion: 0.23
Nodes (3): TutorialHole, FixedRect, Region

### Community 98 - "TutorialActionKind"
Cohesion: 0.17
Nodes (12): TutorialActionKind, AwaitJournal, AwaitLay, Broken, ChainSummary, HoldWhileJournal, Ignite, MeasureBrokenChain (+4 more)

### Community 103 - "ContentValidation.Check"
Cohesion: 0.22
Nodes (4): ContentAssets, ContentValidation, ContentAssetTests, ContentValidationTests

### Community 106 - "FlipbookImporter"
Cohesion: 0.36
Nodes (7): FlipbookImporter, Box, Frame, Info, Meta, Use, Sheet

### Community 108 - "DevPanel"
Cohesion: 0.28
Nodes (5): DevPanel, DevCheat, AddRedraws, AddTrials, ClearDepth

### Community 110 - "TipKind"
Cohesion: 0.25
Nodes (8): TipKind, Aspect, Catalyst, Material, None, Pause, Redraw, TileNote

### Community 112 - "AutoMove"
Cohesion: 0.25
Nodes (7): AutoMove, ChoseAspect, ChoseCatalyst, ChoseEvent, None, ReadyToIgnite, Redrew

### Community 113 - "EventType"
Cohesion: 0.25
Nodes (8): EventType, Boon, Choice, Find, Gamble, Hazard, Lore, Shrine

### Community 114 - "RunPhase"
Cohesion: 0.25
Nodes (8): RunPhase, AspectOffer, DepthCleared, EventOffer, GiftOffer, Lost, Playing, Won

### Community 117 - "LayoutData"
Cohesion: 0.48
Nodes (4): LayoutData, PointData, RectData, TileData

### Community 119 - "TitleChoice"
Cohesion: 0.29
Nodes (7): TitleChoice, Begin, Checkpoint, Continue, HowToPlay, Intro, Weekly

### Community 120 - "EventNeedType"
Cohesion: 0.29
Nodes (6): EventNeedType, Catalyst, None, Rack, Redraw, Trial

## Knowledge Gaps
- **475 isolated node(s):** `Use`, `FilePath`, `SharedDir`, `Dir`, `Dir` (+470 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 628 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **38 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ContentDb` connect `ContentDb` to `Athanor.Gameplay`, `IgniteTests`, `JournalView`, `LayoutPinTests`, `Phase3Tests`, `SpriteRenderer`, `Test`, `PrefabFixture`, `RunState`, `GameManager`, `Profile`, `TutorialTests`, `Rarities.RarityOf`, `List`, `Journal`, `Clickable`, `ArgumentException`, `BenchView`, `SimpleCutscene.Descent`, `AutoPlayer`, `Unlocks.Fresh`, `CardView`, `GameManager.PlayRun`, `RunState.Ignite`, `Color`, `Rng`, `ContentAssets.Data`, `BenchRules`, `RunState.RunState`, `ChainTests`, `IgniteSequence`, `MenuItem`, `GameObject`, `StarShots.Run`, `ContentDatabase`, `RunState.ChooseCatalyst`, `Rect`, `TestContent.Combo`, `TimedAspectTests.Content`, `WeeklyRunTests`, `ProgressManager`, `Singleton`, `ContentValidation.Check`, `Dictionary`, `EndingLinesTests.EndingLines_EveryWorldSeedInEveryLanguage_SharesLinesOneAndThreeAndHasItsOwnLineTwo`?**
  _High betweenness centrality (0.120) - this node is a cross-community bridge._
- **Are the 225 inferred relationships involving `ContentDb` (e.g. with `BalanceReports.BalanceMatrix()` and `BalanceReports.BalanceReport()`) actually correct?**
  _`ContentDb` has 225 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Use`, `FilePath`, `SharedDir` to the rest of the system?**
  _475 weakly-connected nodes found - possible missing edges._
- **Should `Athanor.Gameplay` be split into smaller, more focused modules?**
  _Cohesion score 0.05433159073935773 - nodes in this community are weakly interconnected._
- **Why does `GameManager` connect `GameManager` to `JournalView`, `ContentDb`, `unityengine`, `LayoutPinTests`, `TitleView`, `SpriteRenderer`, `IEnumerator`, `PrefabFixture`, `RunState`, `Vector2`, `Profile`, `TutorialTests`, `List`, `Journal`, `Clickable`, `DepthRig`, `BenchView`, `GameManager.PlayRun`, `ScreenFlow`, `Color`, `WindowView`, `Sparks`, `LoopPlayer`, `IgniteSequence`, `PauseMenu`, `TutorialManager`, `GameObject`, `SimpleCutscene`, `FullSlotsTests.Player_EventGiftWithEverySlotHeld_OpensTheBench`, `CatalystChoiceView`, `ArtLibrary`, `Rect`, `SfxLibraryBuilder.Build`, `ProgressManager`, `FlowState`, `Singleton`, `AutoHookTests`, `DevPanel`, `TitleChoice`, `IntroTests.AssertIntroPlaysToTheTitle`?**
  _High betweenness centrality (0.079) - this node is a cross-community bridge._
- **Are the 98 inferred relationships involving `RunState` (e.g. with `GoldenShots.BenchCrowded()` and `GoldenShots.BenchHand8()`) actually correct?**
  _`RunState` has 98 INFERRED edges - model-reasoned connections that need verification._
- **Should `IgniteTests` be split into smaller, more focused modules?**
  _Cohesion score 0.05195968645016797 - nodes in this community are weakly interconnected._