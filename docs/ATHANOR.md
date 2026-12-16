# Athanor: the project document

The single project document. It describes Athanor **as it is now**; history is in git. If something here disagrees with the
code or the content assets, the code wins: fix this file in the same change.

Not in this file, and kept where they are: every `CLAUDE.md`, `README.md` (game in two sentences plus commands), `CHANGELOG.md`,
`CREDITS.md` (font, effect and library licences), `docs/engine-reference/`, `.claude/` (agents, skills, rules), `vault/` (generated
structure notes plus the hand-written design notes).

Contents: 1 The game · 2 Architecture · 3 Data · 4 Decisions in force · 5 CI and rules · 6 Build, test, release · 7 Carry-overs ·
8 Lore and text voice

---

## 1. The game

**Premise.** A run-based alchemy puzzle for the browser. The player lays fantasy materials on a 3x3 bench, presses Ignite and sees
what reacts. Nothing is labelled: recipes are found by trying, and a failed mix still teaches something (a hint). A hundred depths, each
asking for more potency, end in one substance the game never names in advance (the Worldseed).

**Run loop.**

- A run descends through 50 depths (one name each, `GameRules` `depthNames`; the run is as long as that list). Depths 1 to 49 each
  have a potency target and **4 trials**; depth 50 has no target and **6 trials** (`RunState.BaseTrials`, `FinalTrials`). Targets:
  **300, 495, 816, 1,347, 2,223, 3,446, 5,342, 8,280, 12,834, 19,893** (`GameRules` `depthTargets`), then each depth the one before
  **×1.10** (`targetGrowth`, whole numbers, saturating in a `long`: `ContentDb.TargetFor`; hard rule H10); depth 49 asks 818,328.
- A run holds **6 catalysts at most** (`catalystSlots`, hard rule H9): with all held, a cleared depth offers none and an event gift
  brings nothing.
- **Run-based play only** (owner 2026-12-04, done 2026-12-08): every run starts at depth 1. There are no checkpoints and no saved or
  continued run; quitting from the pause drops the run (the journal and profile are kept).
- A trial: the hand is **5 materials** from the satchel (`BaseHand`), the player places any number on empty tiles, presses **Ignite**,
  the bench resolves, and what is spent is gone. **2 redraws** per depth swap the hand (`BaseRedraws`).
- Clearing a depth: descent cutscene, then pick 1 of 3 catalysts (permanent for the run), then the next depth.
- A run starts by picking 1 of 3 **aspects**, and picks another at depths 3 and 5. At the start of every depth an **event** may be
  drawn (after the aspect).
- Out of trials below the target ends the run. Making the ultimate wins the run **at any depth** (`RunState`, pinned by
  `RunStateTests`); see section 7 for the open question about depth 5 only.
- The Journal persists across runs; so does the profile (goals and unlocks). Nothing else does.

**The bench and Ignite.**

- 3x3 tiles (`Bench.Size = 3`, `TileCount = 9`, centre = tile 4), tiles numbered 0 to 8 in reading order. Neighbours are orthogonal.
  A hub on a corner has 2 neighbours, an edge 3, the centre 4, so a recipe has 2 to 5 items (`MinItems = 2`, `MaxItems = 5`), and a
  5-item recipe needs the hub on the centre tile. A recipe may use the same material up to twice (`MaxCopies = 2`).
- Every material has a **Reaction Index** (RI, 1 to 10), spread across tiers on purpose (a tier-0 starter can outrank a tier-4
  material). The Journal shows a material's RI once it is discovered.
- Ignite resolves in **rounds** on the bench itself. Each round the **hub** is the highest-RI tile that has a matching recipe
  around it (ties: earlier tile). The hub takes the **largest** recipe its neighbours allow; among equal sizes, the one whose
  consumed neighbours have the higher total RI. A recipe also needs its **required total RI** (`minReactivity`, "heat") from its
  items; if short, it behaves as if it did not exist, with no message.
- The reaction consumes its items and the result appears **in the hub's tile**, then takes part in the next round with its own RI.
  This repeats until nothing can react. A combo that stood ready but was spoiled by an earlier, hotter reaction shows a "sputter"
  beat (a line in Last Reaction; no score, no discovery).
- Pairs of neighbours left with no recipe **fizzle** and may give a hint; a hint never names a material.
- **What is spent.** Everything laid down is spent by Ignite. Starters (tier 0) go back to the satchel and return in later hands
  (2 copies of each at the start, `StarterCopies`); a discovery (tier 1+) that is placed is gone whether or not it reacted. Only
  what the chain **made** and left standing goes to the **rack** (12 places, `RackSize`; a full rack pushes out the weakest, then
  the oldest). Starting materials won through goals wait in a **pouch**: each hand draws one pouch card on top of the five
  (`PouchCards = 1`).

**Scoring** (`IgniteResolver.Score`). Potency of one reaction = base of the result's tier (`0, 16, 23, 33, 48, 69, 99, 144, 207, 299, 483, 690, 1500` for tiers 0 to
12; tier 12 is a WorldSeed) x (items used - 1) x 2 if it is the first time this run x its place in the chain (the n-th reaction of one Ignite is multiplied
by n), then catalysts, then the hub tile's aspect multiplier, plus flat bonuses. A pair is x1, a 5-item combo x4. The first-ever
discovery also plays the full reaction cutscene; known reactions play a short one.

**Content kinds** (counts from the content assets, as in `tools/content/snapshot.json`, 2026-12-05): 83 materials (13 starters at tier 0, 8 / 7 / 7 / 7 / 7 / 6 / 5 / 5 / 5 / 5 / 5 at tiers 1 to 11,
the three WorldSeeds at tier 12; 5 locked until won), 7 kinds (Potion, Crystal, Metal, Beast, Powder, Plant, Ore), 88 recipes
(67 pairs, 17 three-item, 2 four-item, 2 five-item), 34 catalysts (5 Common, 13 Uncommon, 11 Rare, 5 Legendary; 17 locked, 17 open on a
fresh profile), 16 aspects, 27 events, 22 goals.

**Aspects** (run-long bench modifiers, `scope` Tile / Link / Bench, `group` Cheap or Engine). Offer: 3 distinct candidates drawn
with the run's aspect RNG (`seed ^ 0x2545F491`); a tile-bound aspect shows its tile on the offer card and keeps it. The 16:
Doubled, Anchor, Heated (+3 RI), Echo, Attuned (a Kind), Seed, Fallow, Heavy, Cold\*, Volatile\*, Greedy Bench\*, Bridge, Open Bench,
Kiln, Crossroads, Pivot (\* = trade-off; Cold shuts a tile for +1 trial per depth, Volatile scores x3 but burns a starter, Greedy
trades a redraw for a card). Rules are in `BenchRules` and read by the one planner that both the game and the scripted player use.

**Events** (one per depth or none; RNG `seed ^ 0x7F4A7C15`, stepped once per depth; `noEventWeight` 3). Types in the event assets:
Choice 4, Lore 4, Gamble 3, Hazard 3, Find 2, Shrine 2, Boon 1. Every event except a forced Hazard has a "Walk on" option. An option
that cannot be paid is not shown. An event lasts that depth only (cleared by `BeginDepth`). Lore events do nothing mechanical and
are not shown twice in a row. `BlockTile` never takes the centre and a corner is twice as likely as an edge.

**Goals** run across all runs and unlock the locked catalysts and starters. A goal is `{id, text, stat, target, rewardKind,
rewardRarity}` and pays a random locked item of its own bucket (kind and rarity), named only by that bucket until earned. Stats
kept: `runsStarted`, `runsWon`, `wonNoRedraw`, `depthReached`, `ignites`, `chainLongest`, `comboLargest`, `bestIgnite`, plus
`journalEntries` and `journalComplete` derived from the Journal. Failed runs count; a run's end is saved with the Ignite that ended
it, before the ending plays. The content does not load when a reward bucket has more goals than locked items.

**Depths.** The Shallow Cellar, The Dripping Stair, The Humming Dark, The Root of Stone, The Quiet Below. Each opens with one intro
line under its name (`depth.<n>.intro`, max 56 chars) and a window view for that layer.

**Tutorial.** The first run itself: depth 1 and the first trial of depth 2, with scripted hands (the `TutorialSequence` asset `Assets/Content/Tutorial/Tutorial.asset`: fixed `seed`, fixed `firstOffer`
Bellows / Heart Tile / First Spark, aspects and events held back until depth 3 by `quietBefore` = 3, which becomes
`RunOptions.QuietBefore`; `TutorialManager` runs it). It teaches reactions, the Journal and catalysts, plays once after the intro on a fresh profile, can
be skipped (asked once) when the save has a non-empty Journal, and "How to play" replays it on a throwaway journal and profile.

**Other player-facing parts.** Title (Begin, Journal, Goals, How to play, Watch intro, Settings), Settings (language, vibration,
camera sway; volume rows hidden until sound exists), pause menu in a run (button on the HUD, Esc), Journal in two pages with rarity
stars (list cell: one star, detail: all stars and the tier word, only for discovered starters), run summary ("Planted at depth N"
on a win), goal toasts. Sound is not included.

---

## 2. Architecture

```
Athanor/Assets/
  Scripts/Gameplay/ rules: plain C# models in the Unity assembly Athanor.Gameplay (no UnityEngine; by review, not lint)
  Scripts/Game/    Managers, Tutorial, Boot, Bench, Ui, Cutscene, Depth, Fx, Support
  Content/         content assets (Materials, Recipes, Catalysts, Aspects, Events, Goals, GameRules, ContentDatabase, Tutorial/Tutorial.asset)
  Scenes/Main.unity           the only scene; hand-edited source of truth
  Prefabs/Views, Prefabs/Parts
  Editor/          ArtLibraryBuilder, AtlasBuilder, FlipbookImporter, FontBuilder, SpriteImportRules, ViewCapture, WebBuild,
                   Balance (BalanceReports), Shared (ContentSnapshot, GoldenShots), Content and manager inspectors, TutorialSequenceEditor
  Resources/       lang/en.json, lang/vi.json
  Tests/EditMode (rules, Athanor.Gameplay.Tests), Tests/EditModeGame (Game, Athanor.Game.Tests), Tests/PlayMode (Athanor.PlayMode.Tests)
```

**Gameplay / Game split and the managers** (ADR-0001: `docs/architecture/adr-0001-unity-managers-and-content-assets.md`).
`Athanor.Gameplay` holds the rules as plain C# models and is deterministic (seeded `Rng`): `ContentDb`, `RunState` (+ `RunStart`,
the second half: aspects, events, start of a depth), `Satchel`, `Bench`/`BenchRules`, `IgniteResolver`/`ChainPlanner`, `Journal`,
`Profile` (+ `Unlocks`, `RunOptions`), `Settings`, `Lang`, `TutorialGate`, `AutoPlayer`, `ScoreParts`, `ScreenFlow` (below), and the
content definitions (`Scripts/Gameplay/Content`). Models call no Unity API, so seeded tests and the balance simulations stay fast; only
review enforces this (UL008 exists but `pure_logic_paths` is empty). `Athanor.Game` holds seven `Singleton<T>` MonoBehaviours (five data managers, `TutorialManager` and `GameManager`) and the
views. A manager is in `Main.unity` once, never created lazily, never `DontDestroyOnLoad`, and cleared at `SubsystemRegistration`
(`Singletons.ResetStatics`, `SingletonTests`); `Instance` throws when it is missing. On the `Managers` object, in `DefaultExecutionOrder`:

- `ContentManager` (-200): holds the `ContentDatabase` asset and builds the validated `ContentDb` once.
- `SaveManager` (-190): `Settings`, the intro and tutorial flags; storage is still `Save` over PlayerPrefs.
- `LocalizationManager` (-180): loads `lang/en.json` and `vi.json` and publishes them through `Loc`.
- `ProgressManager` (-170): `Journal`, `Profile`, `Unlocks`, goal rewards, the sandbox replay and "reset progress".
- `RunManager` (-160): the `RunState`, its seed and the `AutoPlayer`; Ignite settles and stores the journal at once.

`TutorialManager` (-150, on the `Tutorial` object, was `TutorialController`) runs the `TutorialSequence`. `GameManager` (was
`GameFlow`) keeps the screen loop. A view never decides a rule: a new rule means a Gameplay model plus a test first. A model keeps no mutable
`static`; what an event option did is reported as `EventNote` (a `note.*` key plus `n`, `item`, `other`, `kind`, `plural`), and the
Game layer words it through `Loc`, so Gameplay carries no English sentence and no `Regex`.

**Where a number goes (Phase 7).** One owner means a serialized field on that owner; two or more owners means a ScriptableObject; the
game's rules mean a content asset (`GameRules`). There are no code defaults: a field starts with today's value only long enough to be saved into the
prefab or asset, then the initializer is removed and a `LayoutPinTests` case pins the serialized value.

| Kind | Example | Goes to |
|---|---|---|
| Rule tuning | hand size, trials, redraws, potency table | `Assets/Content/GameRules.asset`, read as `ContentDb.Rules` (missing rules: `ContentDb` throws) |
| Shape of the board or data | `Bench.Size = 3`, nine tiles, 2 to 5 combo items | a named `const` in `Scripts/Gameplay` |
| Meaning of an effect | `KindDouble` is x2 | code (the name is the number) |
| Fixed position of a part | the Ignite label | the part's Transform in the prefab; no code line |
| Layout parameter used in a formula | catalyst pitch, bar origin, row pitch | the nested `[Serializable] struct Layout` on that view, values held by the prefab |
| Timing of one sequence | story fade, hold, `IgniteSequence.Timing`, `GameManager.RunTiming` | the nested `Timing` struct (or `SwayTiming`, `ShakeTiming`) on the owner |
| Colour used by one view | Redraw up / over / pressed | a field on that view |
| Colour used by several files | rarity colours, gold, ink | `Assets/Data/Palette.asset` (`Palette`), published as `Art.Palette` |
| Depth look | ambient, moonbeam, bloom, fog | `DepthMood.presets` in `Main.unity` (5 entries); nothing in code |
| Dev hooks the web tools read | `"[auto] "`, `"[dev] mood "` | stays a `const` |
| Plain arithmetic | `/ 2f`, 0, 1, array sizes | stays |

No lint rule checks colours or positions (UL009 and UL010 are no longer in `tools/lint/unity_lint.py` at HEAD: they existed in earlier commits, e.g. a4d33092, and were dropped when the lint script was rewritten; until the owner decides to restore them they are review rules), so "lint is clean"
says nothing about numbers; review and `LayoutPinTests` hold them. The files the Phase 7 final review named were read by hand, the rest were
not. What stays in code is listed in section 7 item 11(e). No `Pacing` asset exists: the timings of the sequences that were split
out (`IgniteSequence`, `GameManager.RunTiming`, the cutscenes, `GoalToast`, `BenchView`) have one owner each. Add a `Pacing` asset only
when a timing gets a second owner.

**Main.unity and prefabs.** `Main.unity` plus the prefabs are the source of truth; there is no scene generator and no code that
builds a view at run time. Edit a screen in the Inspector, not in C#.

- Views as prefabs (`Prefabs/Views`): Bench (nests the HUD prefab), CatalystChoice, Event, Goals, GoalToast, Journal, Pause, RunOver,
  Title. Parts (`Prefabs/Parts`): Card, GoalRow, Hud, JournalCell. Goal rows and Journal cells are data-driven repeats of a part.
- Scene objects (no prefab): Managers (the five managers above, one component each), Screen Fx, Window, Tutorial, Reaction Cutscene, Story Cutscene, the depth stage and rig. The Tutorial object has no step children: the steps and their areas are the `Tutorial.asset` sequence, which `TutorialManager` reads.
- `GameManager` (Boot, a singleton) is the bridge between the managers and the views; it owns the main coroutine loop. The screen state
  machine is Gameplay `ScreenFlow` (`FlowState`: Boot, Title, Intro, Bench, Resolving, Journal, Descent, CatalystChoice, Ending, RunOver,
  AspectChoice, Event, Goals): current state, where Journal and Goals return to, when pause and abandon are allowed (`CanPause`,
  `CanAbandon`), the Ignite gate (`StartIgnite`), the sandbox replay, and a `Changed` event. `GameManager` turns view events into
  `ScreenFlow` calls (`OpenJournal`, `CloseGoals`, ...) and `ScreenFlow` answers with a yes or no; `ScreenFlowTests` cover every
  guarded move, the illegal ones included (`Enter` is unconditional and GameManager drives most plain moves through it; the title choices and the tutorial gate stay in GameManager; `Changed` has no production subscriber yet). Every view is a `[SerializeField]` on `GameManager`; `GameManager.Awake` throws if one is missing.
  It publishes the art library as `Art.Lib` and the shared colours as `Art.Palette`, calls `Loc.Use(en, vi)` first thing, then
  `Bind(...)` once on each view.
- **`IgniteSequence`** (Boot, on the GameManager object) is the choreography of one Ignite: the chain of reactions (flash, draw-in, burst,
  points), the discovery beat and cutscene, the flight to the rack, the spent tiles and the final potency. The Ignite is settled before
  it plays (`GameManager.SettleIgnite`); nothing in it decides a rule. Its paces and waits are the serialized `Timing` and `Look` structs
  in `Main.unity`; `GameManager` keeps its own in `RunTiming`. `Descend` and `EndRun` stay in `GameManager`.
- **`FxRefs`** (Fx) holds the scene's two effect players, `ScreenFx` and `Sparks`; `GameManager` builds it from its `screenFx` and
  `sparks` fields and passes it through `Bind` to every view that flashes, shakes or throws sparks. There is no `ScreenFx.I` or
  `Sparks.I`.
- **`Palette`** (Support, `Assets/Data/Palette.asset`) is the ScriptableObject of colours that two or more files share, by role
  (rarity text and tone, aspect colours, gold, ink / faded / teal, pips, button text, star outline). A colour one view uses stays a
  field on that view.
- **The `Bind` contract.** A view's references are serialized. `Bind(...)` does the one-time wiring that cannot be serialized: it
  hooks clicks (lambdas), takes the `ContentDb` or settings, and makes run-time-only objects (sprites from `Sprite.Create`, render
  textures). A view has no `Build`. Run-time spawns that remain (the tutorial's popup lines, the Journal's corner stars, float text, motes)
  go through `Spawn` (Root, Sprite, Rect, Glow, Text, Click); font choice is `Fonts`.
- The `Build` methods of `TileView`, `CardView`, `BenchView` and the cutscenes were bake sources and are gone with the builders. A
  prefab is re-baked by editing it, not by code.
- Prefab serialization rules that bit: Unity does not serialize `Action`, tuples, dictionaries, queues or plain classes without
  `[Serializable]`; a serialized `string` is `""`; a `Sprite.Create` sprite is never kept by a prefab (clear it before saving, make
  it again in `Bind`); renaming a serialized field needs `[FormerlySerializedAs]` (UL301).

**Support.** `Label` (TextMeshPro wrapper; `Fonts` gives the font, the size and the vertical bias of its role, the same in both languages), `UiButton`, `Loc`
(`Use`, `InitFromPlayer`, `Changed`), `Art`/`ArtLibrary` (fonts, sprites by content id, built by `Athanor > Refresh Art Library`),
`PointerInput`, `Motion` (the tween wrapper over DOTween: one-shot tweens snapped to pixels, `Seq`/`Group`, `Wait`, `StopOn`), `Haptics`, `AudioMute` (a hook; no sound ships), `Dev` (compiled out of release).

**HD-2D rig** (`Scripts/Game/Depth`). The bench is rendered in depth: a perspective **world camera** at distance D from the art
plane renders the layers under `DepthRig` into a RenderTexture of 640K x 360K px (K = whole display scale; never a fractional
stretch); an orthographic **UI camera** with the Pixel Perfect Camera draws that texture on a full-screen quad beneath the HUD, so
the HUD never moves and stays 640x360. `DepthLayer` moves a flat object to its depth and enlarges it by (D - z) / D so at rest it
covers exactly the art pixels it covers in the flat game. `DepthTable` is the table as a tilted floor mesh cut along every art row.
`DepthMood` holds the five per-depth presets (ambient, moonbeam, bloom, vignette, fog sheets, window view); `DepthSwitch` is the
effects-off switch; the tilt-shift is a URP renderer feature (`DepthTiltShiftFeature`, band sharp from art y 145 to 235).
`DepthStage` is the one handle `GameManager` uses (rig, sway, moods, effects, `PlaceTiles`, `SetFlat`). **`CameraSway`**: idle sway
x = A sin(2 pi t / 6), y = A/2 sin(2 pi t / 9), A = 4 art px, re-aimed so the middle tile row (art y 188) stays still; the Settings
toggle turns it off. **Shake moves the world only.** Cutscenes stay flat at z = 0 (`SetFlat`). The depth groups are placed by
`GameManager` at run time (`DepthStage.PlaceTiles`), not baked into the Bench prefab.

**Save** (`Save`, PlayerPrefs; a web build also writes `localStorage` and reads it first, since PlayerPrefs' IndexedDB path hashes the page URL and itch.io changes it on every upload): `athanor.journal.v1`, `athanor.profile.v1`, `athanor.intro.v1`,
`athanor.tutorial.v1`, `athanor.settings.v1`. A damaged journal or profile loads empty / fresh (`SaveTests`). Changing a shape
means bumping the key version and keeping a reader for the old one. "Reset progress" (inside Settings) erases the profile and keeps
the Journal.

**Localization** (`LocalizationManager` and `Loc` over `Gameplay/Lang`). `lang/en.json` and `lang/vi.json` are `{language, name, entries:[{key, text}]}`
(258 and 420 entries). Lookup: chosen language, then English, then the key. Start language: `?lang=` in the page address, else the
saved choice, else the device language (Vietnamese if the system says so, English otherwise). `Loc.Use` must run before any `Label`
exists; the Game tests do it once in `GameTestSetup`. Key prefixes: `ui.*`, `story.*`, `tutorial.*`, `cutscene.*`, `effect.*`,
`note.*`, `kind.*`, `depth.<n>.intro`. Number format: "1,500" in English, "1.500" in Vietnamese (`Wording.Number`).

**Allowed statics.** Presentation code keeps no writable static, except in nine classes: `Loc`, `PointerInput`, `Art`, `Haptics`,
`AudioMute`, `SparkMesh`, `TiltShift`, `RarityStars`, `Singletons` (a review rule: no lint rule or allowlist exists; `StaticResetTests` pin the resets of the other eight, the PlayMode `SingletonTests` that of `Singletons`). Domain
reload is off in the Editor, so statics survive Stop and Play. Each of the nine has a
`[RuntimeInitializeOnLoadMethod(SubsystemRegistration)] ResetStatics()` that restores every static to its declared default, drops event
handlers and destroys what the class created (`StaticResetTests`, except `Singletons`). A tenth class needs a line here, a reset and a test. `Singletons` holds the clear actions of every `Singleton<T>.instance`; its reset forgets all of them (PlayMode `SingletonTests.ResetStatics_AfterAStop_ForgetsEveryInstance`). A component that
starts coroutines or tweens stops them in `OnDestroy` (`StopAllCoroutines()` and `Motion.StopOn(this)`).

**Hot-path rule.** An `Update` (or a `Tick` it calls) returns early when nothing changed: no string building, no sprite lookup, no
`GetComponent`, no closure and no LINQ per frame. Text, sprites and layout are written when their input changes (compare, then
write), and a cached result is dropped by the one place that changes its input. UL002 does not catch a method call that builds a
string, so this is a review rule; `HotPathTests` hold the idle views at 0 B and the positive tests beside them
(`Tick_PotencyChanged_RewritesText`, `Tick_TooltipUp_RebuildsAfterRedrawsChange`, ...) hold that a change is still drawn. A new cache
needs both kinds of test.

**Flat path.** Without a `DepthStage` (no scene builds one without it today) the descent banner accent is white and ambient light and
moonbeam are not set; `Main.unity` always has a stage.

**Platform and threading rules** (review rules; `unity_lint.py` has no rule for them).

- WebGL only, one thread. No `Task.Run`, `new Thread`, `System.Threading.Timer`, `.Result` or `.Wait()` anywhere in `Scripts/`. Time
  is coroutines and the tween library (DOTween by decision, see section 4); Unity's `Awaitable` only with `destroyCancellationToken`.
- A platform `#if` (`UNITY_WEBGL`, `UNITY_STANDALONE*`, `UNITY_ANDROID`, `UNITY_IOS`) and any jslib call live only in the bridge files
  today: `Save`, `Haptics`, `AudioMute`, `GameManager` (frame pacing), `Dev`.
- No NuGet packages. A new package needs a WebGL / IL2CPP check and a line in section 4. Resolution stays 640x360; PC and Steam
  later means platform code only in bridge files (section 4, 2026-11-19).

**Dev hooks and keys** (editor and development builds only; `Dev.Hook` log lines are what `tools/web/*.mjs` read):

| Key | Does |
|---|---|
| F6 | cycle the depth mood 1 to 5 |
| F7 | shake the world |
| F8 | HD-2D effects on / off |
| F9 | hand the bench to the scripted player (`AutoPlayer`); `WebBuild.BuildDev` makes the build that has it |
| F10 | log the nine tile faces as drawn |
| F11 | cheat: potency jumps to the depth target; the next Ignite clears the depth (`RunState.Cheat(DevCheat.ClearDepth)`) |

**Dev mode** (editor and development builds only, `Dev.Available`): Settings has a "Dev mode" row (`Settings.devMode`, saved; hidden on devices with vibration, where four rows do not fit). While it is on and the bench is being played, a `CHEATS` bar under the Catalyst panel (`DevPanel`, built in code, not in a prefab) slides open a list: Fill potency (the next Ignite clears the depth), +3 trials, +3 redraws (`RunState.Cheat`, `DevCheat`). Golden shots: `bench.dev`, `title.settings`.
| Esc | pause menu in a run; closes Journal and Goals |

---

## 3. Data

**Content assets** (ADR-0001). One ScriptableObject per entry under `Athanor/Assets/Content`: `Materials/`, `Recipes/` (reference
material assets), `Catalysts/`, `Aspects/`, `Events/`, `Goals/`, plus `GameRules.asset`, `ContentDatabase.asset` (lists them all) and
`Tutorial/Tutorial.asset`. `ContentManager` builds the validated `ContentDb` from `ContentDatabase.ToContentData()`, which hands the rules
the plain `[Serializable]` shape of `ContentData.cs` (public fields, no properties), so the field tables below are unchanged. Saves keep
string ids. **Edit in the Inspector, then `Athanor > Content > Write Snapshot`**: that writes `tools/content/snapshot.json`, the copy that
`check_repo.py`, `tools/art/export.mjs` and the vault generator read (the game never does); `ContentSnapshotTests` fails when it is stale.
Full field tables, validation and the "where does a change go" table: `vault/Data/Data Design.md`. Summary of the snapshot shape:

| Key | Shape |
|---|---|
| `materials[]` | `{id, name, kind, tier, reactivity 1-10, glow, rarity?, locked?}`; tier 0 = starter |
| `recipes[]` | `{items[2..5], minReactivity, result}`, unordered |
| `catalysts[]` | `{id, name, text, effect, kind, amount, rarity, locked}` |
| `aspects[]` | `{id, name, text, effect, scope, group, amount, tradeOff}` |
| `events[]` | `{id, name, text, type, minDepth, maxDepth, weight, options[{label, requires, cost[], outcomes[{weight, text, gain[]}]}]}` |
| `goals[]` | `{id, text, stat, target, rewardKind, rewardRarity}` |
| `rules` | flat object (`RulesData`): `handMin, handBase, trials, trialsFinalDepth, redraws, starterCopies, offerSize, catalystSlots, rackSize, pouchCards, firstReactionMult, maxRi, aspectDepths[], potencyByTier[]`; required (`ContentDb` throws without it and validates ranges and array lengths; no hidden defaults in code); read as `db.Rules` by Gameplay, the Game views, the tests and `BalanceReports`; held by `GameRules.asset`; table in `vault/Data/Data Design.md`. `amount` must be above 0 on the Heated and Seed aspects and on a HeatTile event effect (no code fallback). The pouch mode is `RunOptions.PouchMode` (default 2, `ATHANOR_POUCH` in the reports) |
| `depthTargets[]`, `targetGrowth`, `depthNames[]`, `ultimate`, `noEventWeight` | 100 names; up to `depthNames.Length - 1` targets listed, the rest grow by `targetGrowth` (above 1 when the list is short); `ultimate` = `worldseed` |

Text limits for events: name 22 characters, text 56, outcome 52. Item names (materials, catalysts, aspects) stay English in Vietnamese;
event and depth names are translated.

**Data sheets** (2026-12-04). `python3 tools/content/export_sheets.py` turns the snapshot and `vi.json` into
`docs/data/athanor-data.xlsx` and one CSV per tab (`docs/data/csv/`): Materials, Recipes, Potency_by_Tier, Depths (target per depth),
Rules, Catalysts, Aspects, Events, Event_Options, Goals, Recipe_Rarity_Gaps, Score_Formula. Google Sheets copy (uploaded 2026-12-04, content of 0.6.0, private to the
owner until shared): [Athanor - Data tables](https://docs.google.com/spreadsheets/d/1IUxSKlFAAS9r9iEIeCChNclE6p3CFYbZr_qV3YTwvBA/edit).
The sheets are a generated view: edit the content assets, never the sheet; the Google copy does not update itself.

**Balance simulator** (2026-12-05). `tools/sim` runs the game's own rules and bots outside Unity (.NET 10) and writes
`tools/sim/out/report.html`; `-- serve` lets the numbers be changed in the browser. Usage: `tools/sim/README.md`.

**`lang/*.json`**: every `en` key exists in `vi`; `{x}` placeholders match (CI check LANG). Player-visible strings are `Lang` keys.
Content texts are localized per the settings rule above.

**Icons.** A new material, catalyst or aspect needs an icon with the same id in `tools/art/icons.mjs` (aspects `asp_<id>`, event
types in `EVENT_ICONS`); CI check ICONS fails otherwise.

**Art pipeline** (`tools/art`: `export.mjs`, `export-window.mjs`, `export-depth.mjs`, `icons.mjs`, `painter.mjs`, `scene.mjs`,
`ui.mjs`, `blur.mjs`, `png.mjs`). Every sprite is generated by code and written into `Athanor/Assets/Art`. `export.mjs` also writes
`Athanor/Assets/Editor/layout.json`, which is read only by editor tooling through `LayoutData`; the game build ships no layout file.
After a sprite change, run `Athanor > Refresh Art Library`. **Drift warning: do not run `node tools/art/export.mjs` as part of
routine work.** The generator's output no longer matches the committed art, so a run rewrites assets. The note that recorded the
details lived in an untracked session file and is gone; before relying on the generator, run it into a scratch copy and diff.

**Atlases and effects.** Sprite atlases (`Assets/Art/Atlases/*.spriteatlasv2`, built by `AtlasBuilder`); no further consolidation.
Effect sheets are committed in `Assets/Art/Fx/Sheets` and imported by `Athanor > Import Effect Sheets`. To re-export them, clone
pixelfx (`github.com/patch-gg/pixelfx`, MIT; the companion `git.patch.gg/patch/pixel-effects`) and use its render tool; the export
scripts and both clones were removed from this repo in Phase 6. Spark particles are `SparkMesh` (ParticleSystem was measured at
about 264 KB of wasm and rejected).

**Fonts and credits.** Ark Pixel 12 (titles, buttons, big numbers), Ark Pixel 10 (everything else), Alagard (the logo only), always at a
whole multiple of the native size; `Athanor > Fix > Swap Fonts` sets every stored label. Attribution lives in `CREDITS.md`; keep the credit line on the title screen. DOTween (free) lives in
`Athanor/Assets/Plugins/Demigiant/DOTween` (DLL, XML docs, readme and the Utils module; no Editor panel): fine while the repo is private, re-decide before any public release (`CREDITS.md`).

---

## 4. Decisions in force

One line each. A decision is written here before it is relied on. Superseded and rejected ones are left out.

**Product and rules**

- 2026-11-11: Unity 6000.6.7f1 Universal 2D, WebGL, 640x360 with integer scaling and point filtering; art generated by code
  (`tools/art`); rules in plain C# with content as data; mouse first, touch partial. Candlelit fantasy workshop look.
- 2026-11-12: Reaction Index is spread across tiers and sets firing order; combos 2 to 5 items; chain in rounds with the result
  appearing in the hub's tile; discoveries placed are used up; hints live on the Journal entry and hide once the material is fully
  known; depth targets 300 / 1,500 / 7,500 / 37,500.
- 2026-11-13: balance targets, measured by the informed bot over 200 seeds: fresh profile 60 to 70%, full 80 to 90%, a random player
  near 0%; a hazard or gamble met once must leave at least 70% of the event-free wins; `InformedPlayer_WinsMostSeeds` bounds 24 to 31
  of 40.
- 2026-11-13: won starters wait in a pouch (one card per hand) instead of joining the satchel; a lost run still counts toward goals;
  the Engine aspects were built, the three trade-offs (Cold, Volatile, Greedy) are the only costly ones.
- 2026-11-13: the tutorial is the first run itself (no training room), no extra first-seen notes for aspects, events, goals or
  redraws, Redraw is its own button, trial 4 of the old draft is cut, the guide's voice is the plain neutral label.
- 2026-11-15: `ShouldRun` relies only on the `TutorialDone` flag, plus a Skip prompt for saves with a non-empty Journal; "Skip" starts
  the run at once; "Play it" (How to play) uses the throwaway sandbox.
- 2026-11-15: rarity is display only (stars, tier word); draw weights stay all 1 (`rarityWeights` absent). Set `[4,3,2,1]` was
  measured at 35 of 40 against the 24 to 31 target and rejected. Revisit only with a new measurement; the target range is not widened.
- 2026-11-15: a Lore event is remembered in the profile so it is not shown twice in a row (so `quiet_room` appears about a quarter as often).
- Win at any depth stays the rule until the owner decides the endings question (section 7).

**Presentation and platform**

- 2026-11-15: sound is out of scope (FMOD dropped for good; music and cue lines in the lore are notes); the hooks stay (`AudioMute`,
  `GameManager` reactions, descent and endings, `ScreenFx`). **Reopened 2026-11-30** for sound effects, ambience and music (next line); FMOD stays dropped.
- 2026-11-30 (owner, chat; plan `docs/superpowers/plans/2026-11-29-athanor-sound-design.md` Task 0): **sound is in scope.** D1 SFX,
  ambience (beds and spots) and music all in. D2 every clip is generated in the repo, no third-party audio: SFX and spot cues with the
  beanfx kit (`sfx.py`, Python, seeded) in the vibe of the owner's six test cues, music and beds with a Node script (`tools/sound`);
  CC0 music stays the fallback if the listening pass fails. D3 audio budget ≤ 1 MiB compressed (SFX ≤ 250 KB, beds ≤ 220 KB,
  music ≤ 520 KB) and the release ceiling rises to **12,873,248 B** (11,824,672 + 1 MiB). D4 Settings shows two rows, Sound effects
  (`Settings.sfx`) and Music (`Settings.music`), 0–10, no new fields. D5 only `discover.stinger`, `run.descend`, `run.win`/`run.lose`
  coincide with a vibration pulse; no new pulses. D6 beds and spots follow the Sound effects slider. D7 no music at depth 5 or on
  RunOver; the Ending is the only place the hum returns. Built-in `AudioSource` only, no AudioMixer.
- 2026-12-01 (owner, chat; measured release build): **D3 revised.** Unity's Vorbis has a quality floor (0.01 and 0.05 give the same
  size), so 1 MiB of audio cannot be reached by import settings: at the floor (SFX 22,050 Hz, music 16,000 Hz, beds 11,025 Hz, all
  quality 0.01; constants at the top of `SfxLibraryBuilder.cs`) audio is SFX 259.7 KiB, music 1,343.1 KiB, beds 703.8 KiB, total
  2,306.6 KiB, build 13,786,984 B. The owner kept all 7 tracks at 20 s and the 5 beds and raised the **release ceiling to
  14,000,000 B**; the audio budget is now SFX ≤ 270 KiB, music ≤ 1,400 KiB, beds ≤ 730 KiB, total ≤ 2.4 MiB, measured in the build
  (Build Report), not estimated from WAV bytes. This replaces the 2026-11-30 WAV-factor line (`tools/sound/check.mjs` factors).
- 2026-11-30 (owner, chat, sound wave C): the **Settings dialog scrolls**: a hand-built scroll view (sprites, `SpriteMask` clip,
  drag and mouse wheel; no uGUI, per the 2026-11-20 line) holds every row (Sway, Vibration, Language, Dev, Sound effects, Music).
  The **pause menu** also gets the Sound effects and Music rows. The **`Haptics.DepthCleared` pulse moves to `Descend()`**
  (between depths, with `run.descend`); a run's start no longer vibrates. The **intro music follows the scene index**, not a clock:
  it drops out on entering scene 5 and returns on scene 6, so a player who clicks ahead keeps it in step.
- 2026-11-30 (owner, chat): the four effect sheets (`implosion`, `collect-burst`, `poof`, `holy-pillar`) are **redrawn with beanfx**
  so each lands on its sound cue; same file names and import path (`Assets/Art/Fx/Sheets`, `Athanor > Import Effect Sheets`).
- 2026-11-15: Vietnamese is written by `localizer-vi` in plain modern Vietnamese, "bạn" for the player; item names stay English; "The
  Keeper" stays unnamed in Vietnamese lines; forced capitals are kept, HUD rows grow to 12 to 13 px, and a string that still
  overflows switches to normal case; SVN-Determination Sans is deleted (no licence). The font part is replaced by the 2026-12-12 decision on Ark Pixel.
- 2026-11-15: Settings is a fourth title button; vibration pulses only on a discovery (20 ms), a cleared depth (40 ms) and a run's end
  (60 ms), only where `Haptics.Supported`; the pause menu is on all platforms with `Time.timeScale = 0`, Quit to title discards the
  run uncounted; audio mutes when the tab is hidden; the rotate-device layer is HTML/CSS in the WebGL template, shown on
  `(orientation: portrait) and (max-width: 639px) and (pointer: coarse)`, in the template's system monospace.
- 2026-11-15: size ceiling for the Phase 5 build: **11,824,672 B** (10,776,096 + 1 MiB), measured on the release web build.
  Raised 2026-11-30 to 12,873,248 B for the audio budget, then 2026-12-01 to **14,000,000 B** (owner, D3 revised above).
- 2026-11-15: the 7-scene intro storyboard (Keepers shown as silhouettes, 3 Keepers, no names under them, the last Keeper looks back
  once, the Worldseed never shown, one cue that drops out in scene 5) is the intended intro; its new art is made later (section 7).
- 2026-11-15: Descent shows one intro line per depth and the window shows a layer-specific view with one effect; bench and slots do
  not change.
- 2026-11-16 (gate G2, 11 SPEC answers as recommended): foreground strip is two corner pieces; front fog over the tiles kept at alpha
  0.14 (0.13 to 0.16 per depth); the 640x360 pixel-mist fog grain kept; sway amplitude 4 art px; sway has a Settings off switch;
  shake moves the world only; the HUD stays 640x360 at whole multiples; the five depth presets are starting values and may be
  widened; window view softened less (far pre-blur radius 1 px at 2x, tilt-shift strength 3 px at 2x); tilt-shift band sharp from
  art y 145 to 235; the world renders at the whole display scale (2x, 3x).
- 2026-11-17: sway is kept (no measurable shimmer); if 3x is too slow the answer is a reduced-effects switch (tilt-shift and fog off),
  not a 2x cap and not the parallax fallback; evidence PNG strips stay in git, shimmer GIFs do not.

**Process and architecture**

- 2026-11-18: **`Main.unity` and prefabs are the source of truth; no scene generator.** Expensive to reverse, so recorded here; the
  owner can ask for an ADR through `/architecture-decision` instead.
- 2026-11-18: `layout.json` moved to `Assets/Editor` rather than deleted (the art exporter writes it and editor tools read it); the
  game never loads it.
- 2026-11-18: `Settings/DepthRenderer2D.asset` is kept (`UniversalRP.asset` lists it as renderer 1 and Main's camera uses index 1);
  the four depth materials live in `Assets/Art/Depth/Materials/`.
- 2026-11-18: the owner commits; agents never commit. A task ends at a checkpoint with a suggested Conventional Commit message
  and `Story: P6-<n>` in the body. The balance reports are a console program (`tools/CoreReports`), not tests.
- 2026-11-19: this file replaces the devlogs, plans, specs, phase sign-offs and the old CI doc.
- 2026-11-19: the tutorial's dark screen is one `Dim` sprite drawn "visible outside mask"; each lit window is a `SpriteMask` in a pooled `TutorialHole` (with its gold rim), and the click lock is one `Clickable` with the holes cut out of it. Nothing is built or destroyed per step except popup lines. Replaces the per-step grid of dim rectangles. The overlay's numbers (text box, popup lines, rim and arrow, timings) are the `TutorialStyle` Inspector fields of `TutorialManager`; the steps, lit areas and scripted hands are the `TutorialSequence` asset (2026-11-24, ADR-0001), pinned by tests and `tutorial_lit_baseline.json`.
- 2026-11-19: Phase 7 (Unity conversion, spec 2026-11-19): rule numbers live in the `GameRules` asset (was content.json "rules"); presentation numbers in the prefab or scene that owns them, shared colours in the Palette asset; GameFlow (now `GameManager`) splits into ScreenFlow, the bridge and IgniteSequence; Game statics only from the lint allowlist, each reset at SubsystemRegistration; Core reports note keys, not sentences. Nothing visible or scored changes (golden shots, byte-identical reports).
- 2026-11-19: resolution stays 640x360 (a 1920x1080 canvas needs every sprite redrawn; dropped); PC / Steam later, platform code only in bridge files.
- 2026-11-20: Phase 7 close. No `Pacing` asset (after the split every timing has one owner; add one only when a timing gets a second owner). `PointerInput.Rig` stays a static of the allowlisted `PointerInput`, set by `PointerInput.Use(rig)` and cleared by its reset. The lint baseline is empty (the UL009 to UL014 rules this line once named are no longer in `unity_lint.py` at HEAD: they existed in earlier commits, e.g. a4d33092, and were dropped when the lint script was rewritten; until the owner restores them they are review rules). The number-placement rule, the allowed statics and the platform and threading rules are in section 2. The Phase 7 spec and plan are not kept: their lasting content is in sections 2 to 7 (their deletion follows the final-review fix wave). Not every presentation number moved: the list that stays in code on purpose is in section 7 item 11(e); the claim "every timing has one owner" holds for the split-out sequences only.
- 2026-11-20: Phase 7 non-goals, so the question "why not X" has an answer: no dependency-injection framework (`Bind`/`FxRefs` pass what a view needs); no uGUI or UI Toolkit (the UI is hand-built sprites on the 640x360 canvas); no Addressables; coroutines are not converted to `async`/`Awaitable`; Unity Timeline is not used for the cutscenes (wasm size, and the look must stay identical).
- 2026-11-20: the one visible text change of Phase 7 (owner ruling 2026-11-19): the English lost-item note reads "Lost Iron Ore for this run", not "Lost a Iron Ore for this run" (key `note.lost`, no article, so no "a"/"an" error). Vietnamese is unchanged; `NoteTextTests` pin it.
- 2026-11-24 (ADR-0001): `Athanor.Core` becomes the Unity assembly `Athanor.Gameplay` (rule models stay plain C#); five Manager
  singletons on `Main.unity › Managers` own content, saves, language, progress and the run; `TutorialManager` (on the Tutorial
  object) and `GameManager` (was `GameFlow`) are singletons too. Narrows "rules in plain C#" (2026-11-11) to the assembly split only;
  the balance reports are an Editor tool (supersedes the 2026-11-18 `tools/CoreReports` clause).
- 2026-11-24 (ADR-0001): content is one ScriptableObject asset per entry under `Assets/Content` (`ContentDatabase`, `GameRules`);
  `content.json` is deleted; `tools/content/snapshot.json` is the generated copy for non-Unity tools. Supersedes "rule numbers
  live in content.json rules" (2026-11-19).
- 2026-11-24 (ADR-0001): dotnet is retired; all tests run in Unity (EditMode + PlayMode); CI job `unity-tests` (game-ci) replaces
  `core-tests` and needs the Unity secrets on every PR. The tutorial is the `TutorialSequence` asset run by `TutorialManager`
  (supersedes the 2026-11-19 `TutorialScript` clause and the 2026-11-20 `TutorialStep` scene-object line; the steps and their lit areas are in `Tutorial.asset`, edited with `TutorialSequenceEditor`).
- 2026-11-27 (owner, planning session; plan `docs/superpowers/plans/2026-11-27-athanor-release1-impl.md`): **rarity follows tier.** Tier 0–1 Common, 2–3 Uncommon, 4–5 Rare, 6–7 Epic, 8–9 Legendary, 10–11 Mythic, 12 WorldSeed. Starters are tier 0 with `starter: true` and no rarity field; they unlock only through achievements and show no star.
- 2026-11-27 (owner): **three world seeds**, Flowing, Burning, Keeping, one material each at tier 12, each fed by one of the recipe paths `033`, `034`, `054`.
- 2026-12-03 (handover D18–D20, self-decided under the phase-2 handover): **Release 2.** 100 depths; targets 300/1,500/7,500/37,500
  then ×1.05 a depth, kept steep at the start because every gentler curve took the fresh-profile win rate from 71% to 83–96%
  (owner target 60–70%; the D12 depth aim gives way, owner to choose how to make long runs common: D20); 6 catalysts at most (H9);
  landings at 10/30/60; the events of depth 5 run to 100. The 5×5 bench (B22) waits for art and the owner's eye (D19).
- 2026-11-27 (owner): **win and end.** Making any WorldSeed wins the run at once, at any depth. Depth 100 without one loses. The checkpoint rules (10/30/60) belong to Release 2.
- 2026-12-03 (handover D10): the **ending** keeps `story.ending.1` and `.3` shared; line 2 is the made seed's own (`story.ending.2.<seed id>`, the lore-writer's sample lines, falls back to `story.ending.2`). The four dead ends (`thunder_heart`, `ossuary_crown`, `storm_philter`, `copper_sun`) stay score ends on purpose.
- 2026-11-27 (owner): the **seed page** of the Journal stays locked until the first WorldSeed is made, then records only WorldSeeds. It uses a new profile key; old saves still load.
- 2026-11-27 (owner): **window backgrounds** reuse `window_d1`…`window_d5`, random per run, consecutive depths may match. The transition's middle frame is `WindowView.ShowNight()`.
- 2026-11-27 (owner): the **depth transition** keeps today's total duration. The UI slides out of the UI camera frame; the window goes night, then the new random picture; the depth name comes in. Tweens go through `Motion`.
- 2026-11-27 (owner): the **intro** is static comic panels that slide up from below the screen edge to show their text; it reuses `SimpleCutscene.Intro`.
- 2026-11-27 (owner, Release 2): the 5×5 bench applies inside the run from the descent to depth 11; the camera goes top-down while a material is being chosen and returns to the angled view before Ignite resolves; depth names 6–100 come from a pool written by lore-writer, not generated.
- 2026-11-28 (owner, review of Release 1): the **journal goals** (`g_journal10`, `g_journal20`, `g_journal30`, `g_journalfull`) count recipes the way the Journal does: the three WorldSeed recipes are not counted, the total is 84. Completing the Journal does not require making a seed.
- 2026-11-28 (owner): the **bench slides back in** at the end of the depth transition together with the rest of the UI (one slide for everything, no separate reveal after the catalyst choice).
- 2026-11-28 (owner): **rarity stars**: Epic 4 stars (purple), Legendary 5 stars (gold-orange), Mythic 6 stars (red); the lower rarities keep what they show today; starters and WorldSeed show none.
- 2026-11-28 (owner): the **newcomer difficulty** after the re-tier (depth-4 losses 16% to 30%, average depth 2.99 to 3.23, `newcomer` report) is kept as it is for now. The owner will consult others and adjust later (section 7, item 13).
- 2026-11-28 (owner, Release 1 tier thresholds): the **`attuned_tile` aspect** ("one tier higher") now adds **three tiers** (one old tier on the 12-tier scale), followed by a balance run; the bot heuristic `score += 2 * tier` in `Sim.cs` stays as it is; the **`tier_seeker` card text** reads "tier 7 or higher" (en and vi) to match the rule; report totals that still read "of 87" / "of 22" are computed from the content in a later pass; `story.ending.1` kept "hạt mầm" until the endings were reworked (now "hạt giống", handover D11).
- 2026-12-05 (owner, chosen from recommendations): fixes to the 0.7.0 content. Lightning Sand gets a third partner through a new
  recipe, Lightning Sand + Hearth Glass -> Storm Glass (Reaction Index 10), 88 recipes in all. `pinned_note` comes at depth 15
  (supersedes its 2026-12-04 default of 5), so the lore keeps its order. The content test for four-item recipes follows the
  rarity-floor content (2 to 4, was 5 to 8). The scripted players' bot takes, of two recipes for a material, the one that needs no
  starter won from a goal (without this the new recipe led a fresh profile's bot down a road it could not walk). The two player
  tiers are now tests (`RoleSimTests`, 100 seeds and 20 learners to fit CI); the informed bot's 60 to 70% WorldSeed test of a fresh
  profile and the seed-one win are gone with them (decision of 2026-12-04). Walking on at an event no longer takes back cards
  carried over the hand size. The PlayMode autoplay baselines (seeds 11, 22, 33) are recorded again: they still held the runs from
  before the 0.7.0 targets and cards. The loss-sound test plays seed 24, which the bot loses (seed 6 wins since 0.7.0).
  An event that lays a timed aspect names it and its depths, under the option and after it (`note.temp_aspect`); a gamble's
  option line names the two aspects only, to fit the panel. Aspect names stay English, as on the aspect cards.
- 2026-12-05 (owner approved in chat): **balance simulator** `tools/sim`. Player types: `random` (random cards and choices, the floor),
  `free` (plays a recipe it already knows when it sees one, drops the rest at random, no experiments), `hardcore` (the learning bot
  `Newcomer`). A profile at X% has done X% of the goals in content order (rewards drawn) and knows X% of the recipes, lowest tier
  first; 100% has every locked item open. Each player plays 200 runs in a row, 30 players a case. The WorldSeed chance and the Descent
  cap of PLAN-R3 § 12 exist only in the tool (off by default); the game's rules are unchanged. The data sheets of this content are
  labelled 0.7.0; the game's version number is not changed.
- 2026-12-04 (owner, implemented 2026-12-08): **run-based play only.** Checkpoints at 10/30/60 and saving/continuing a run are both removed; every run starts at depth 1 and quitting drops it. Supersedes handover B11, B21 and D18 point 5. Gone: `Checkpoint`, `Save.*Run/*Checkpoint`, `GameManager` resume and landing, `TitleView.AskResume/AskCheckpoint`, `Runs.Resume`, and their lang keys. `RunSave` (Gameplay) stays only as the replay check of the rules tests; the game no longer stores it.
- 2026-12-04 (owner, **to be implemented**): with all catalyst slots held, a **swap screen** offers the 3 new catalysts beside the held ones (take one and drop one, or skip), fitting 640x360 with no scroll and nothing cut. Supersedes D18 point 2 for the offer after a depth.
- 2026-12-04 (owner, **to be implemented**): an **event comes once every 5 depths**; the event list is reviewed first (data sheets).
- 2026-12-04 (owner, target, curve **not chosen yet**): two kinds of player. A free player (little planning, few new materials in the first 3 depths) usually does not get far past depth 5. A planning player (uses recipes and the mechanics) reaches depth 10 about 70-80%, for the first time after about 10 runs at the fastest and 20-30 at the slowest. Past 10, depth depends on content unlocked by goals and recipes collected. Whether WorldSeed recipes open only from depth 10 waits on the simulation.
- 2026-12-04 (owner): **the 5×5 bench (B22) is cancelled.** The bench stays 3×3 for all 100 depths; the mockups in `production/mockups/b22/` are kept as a record only. Supersedes D19 and the D18 point 6 plan. The owner also asked for the depth targets to be worked out again for a 100-depth run (`docs/handover/PLAN-R3.md` § 11).
- 2026-12-04 (owner, answers to PLAN-R3 § 11): **no depth gate for WorldSeed recipes.** Instead, an effect of chance (a reaction can succeed or fail) keeps the WorldSeed from coming early and makes depth 100 a real aim; first form simulated in PLAN-R3 § 12, the rule itself waits on the owner. The aim stays: a planning player gets past depth 10 within about 20-30 runs.
- 2026-12-04 (owner, **to be implemented**): **Descent is capped at ×6** (it stops growing after depth 21).
- 2026-12-04 (owner, to be confirmed with the chance numbers of PLAN-R3 § 12): past depth 10 each target is ×1.03 the one before.
- 2026-12-04 (owner): the balance tests that ask the informed bot to win 60-70% are **replaced by the two player tiers above**; the curve is picked by simulation round 2 on the rarity-floor content (`docs/handover/PLAN-R3.md` § 10), then the balance tests are rewritten against the tiers.
- 2026-12-04 (picked by simulation round 2 as the owner agreed, **to be implemented**; `docs/handover/PLAN-R3.md` § 10): **depth targets** 300 / 495 / 816 / 1,347 / 2,223 / 3,446 / 5,342 / 8,280 / 12,834 / 19,893 for depths 1-10 (×1.65 a depth to 5, then ×1.55), then `targetGrowth` 1.10. With the rarity floor, the informed bot reaches depth 10 in 72-76% of runs, and the learning bot first reaches it at run 11 (median; quartiles 7 and 15), all of them by run 30. Supersedes the 300 / 1,500 / 7,500 / 37,500 ×1.05 curve.
- 2026-12-04 (owner, **to be implemented**): **recipe rarity floor**, the full level (`docs/handover/PLAN-R3.md` § 7): a Legendary result takes only Rare or higher inputs and no starter; a Mythic result takes Epic or higher with at least one Legendary; a WorldSeed takes three Mythic inputs. Common to Epic stay as they are. Checked by `ContentDb` from `GameRules` values, so content cannot break it.
- 2026-12-04 (owner, **to be implemented**): **timed catalysts** (`depths` > 0 lasts that many depths, the one it is taken in included) take one of the six slots and free it at the start of the depth after they end; they are not upgraded by a shrine. First set: PLAN-R3 § 8.
- 2026-12-04 (owner, **to be implemented**): **timed aspects from events** (event op `TempAspect`): the count counts the depth of the event; a timed aspect is placed like any aspect and is never a copy of one already held. First set: PLAN-R3 § 9. Aspects have no count limit beyond the free tiles.
- 2026-12-04 (default from PLAN-R3 § 3, owner may change): with an event every 5 depths, the four events that could no longer appear move: `cracked_altar` and `forgotten_satchel` to 5-100, `names_in_wall` to 5, `warm_roots` to 10; `quiet_room` weight 3 to 1.
- 2026-12-04 (rules wave 1, details of the owner's decisions above): with every slot held, an event's catalyst gift is a swap too (`RunPhase.GiftOffer`); skipping an offer is allowed only when every slot is held; a timed catalyst that ends at the coming depth still fills its slot at the offer; the bot values a timed catalyst at its rank x min(1, depths left / 5). `RunSave` stays in Gameplay as the replay harness of hard rule H7 only; the game no longer stores runs. Events come only at depths that are a multiple of `rules.eventEvery` (5), always one there.
- 2026-12-12 (owner): **a run is 50 depths**, not 100 (supersedes the length in Release 2, 2026-12-03). The target curve does not change; depth 50 is "The Planting Floor"; events reach depth 50. A profile that went deeper keeps its record.
- 2026-12-12 (owner): **Ark Pixel draws every language.** Ark Pixel 12 for titles, buttons and big numbers, Ark Pixel 10 for the rest, Alagard for the logo only; every size is a whole multiple of the native size. BitPotion, Pixel Operator and Coder's Crux are deleted.
- 2026-11-26: **the project uses DOTween** for tweens and sequences (owner instruction); migrated 2026-11-27. Every tween goes through `Motion` (`Move`, `MoveLocal`, `Arc`, `Scale`, `Fade`, `Custom`, `Delay`, `Seq`, `Group`, `Wait`, `StopOn`), and each helper sets its own ease and guards a destroyed target. `GameManager` calls `DOTween.Init(false, true, LogBehaviour.ErrorsOnly)` and `SetTweensCapacity(200, 50)`; `Motion.ResetStatics` clears DOTween at `SubsystemRegistration` (domain reload is off). Only the core API is used. Installed: `DOTween.dll` (a plain precompiled reference; the test asmdef lists it in `precompiledReferences`), its XML docs, the readme and `Modules/DOTweenModuleUtils.cs` (DOTween looks it up at `Init` and logs an error without it). Not installed: the Editor panel and the other Modules. `Assets/csc.rsp` defines `DOTWEEN_NOPHYSICS` and `DOTWEEN_NOPHYSICS2D`, so the Utils module compiles no `Rigidbody` code and a 2D game keeps the physics modules out of the WebGL build (size not measured yet). Constraints that carry over: no real-time waits in tests (UL104), WebGL single thread, cutscene look unchanged (golden shots 0 %, traces identical).
- 2026-11-29 (owner): a **tutorial step lights named regions**, not kinds. `TutorialAreaDef` is a region (`TutorialRegion`: `Slot0`-`Slot8` = bench tile 0-8, `FullBench`, `Hand`, `Catalyst`, `IgniteRow` = `Bench/Rack`, `IgniteButton`, plus `Offer`, `JournalButton`, `Redraw`, `Journal*`, `EventHub`), `clicksPass` and a margin. Each region has one `TutorialHole` object under `Tutorial/Holes`; fixed regions keep their rect on that hole (edited in the Scene view). The scripted trials (Reaction, Miss, Chain, Catalyst) are script state only, no longer part of an area. `DepthPotency` is not built (no step lights it).
- 2026-11-26 (`58c5eb4b`, moved from `MEMORY.md` on 2026-12-07): **a dark tutorial step always blocks clicks**: `TutorialManager.Blocks(step)` = `dark || lockPad`, so the dim never lets a click through outside the `TutorialHole` windows; `TutorialFlowTests` pin it.

---

## 5. CI and rules

**If `ci-gate` is not green, the change is not merged.** Branch protection requires it, including for admins
(`APPLY=1 tools/setup/protect-branch.sh <owner>/<repo> main`). Reproduce any failure locally with the command CI runs:
`tools/ci/run.sh` modes `lint`, `repo`, `rotate`, `unity`, `commits <range>`; `all` runs lint + repo + rotate and does not start Unity, so
run `tools/ci/run.sh all` and `tools/ci/run.sh unity` (EditMode + PlayMode, editor closed) before pushing.

Lint rules that exist in `tools/lint/unity_lint.py`: UL000 to UL008, UL100 to UL105, UL200 to UL204, UL300 and UL301. Nothing else is
enforced by lint: colours, positions, mutable statics, threads and platform `#if` are review rules (section 2). `tools/lint/lint.config.json`
carries `exclude`, `pure_logic_paths` (empty), `assertion_regex` and `commit_regex` only.

| Failure in practice | Caught by | Job |
|---|---|---|
| Hard-rule code bugs: `Find*` in `Update`, swallowed `catch`, `?.` on a Unity object, event never unsubscribed, `async void`, hard-coded secret | `unity_lint` UL001-UL007 | lint |
| `UnityEngine` in a rule model | review only: UL008 exists but `pure_logic_paths` is empty (ADR-0001 (b)); `check_repo` CORE-PURITY is retired | none |
| Bad tests: no assertion, `[Ignore]`/`[Explicit]`/`[Retry]`, `Thread.Sleep`, unseeded random or clock, name not `Method_Condition_Result`, GameObject without TearDown | UL100-UL105 | lint |
| Missing or duplicate `.meta`, wrong `ProjectSettings`, missing `.gitignore` entry | UL200-UL203, `check_repo` META | lint, repo-guard |
| Build output staged (`bin`, `obj`, `Athanor/Build`, `test-results.xml`) | `check_repo` BUILD-OUTPUT, UL204 | repo-guard |
| Renamed serialized field loses scene/prefab data | UL301 (`FormerlySerializedAs`) | lint |
| Bad PR title (becomes the squash commit) | UL300 | lint |
| Broken or duplicate ids in the content | CONTENT (reads `tools/content/snapshot.json`) | repo-guard |
| Content assets changed without a fresh `tools/content/snapshot.json` | `ContentSnapshotTests` (EditMode; `Athanor > Content > Write Snapshot` re-writes) | unity-tests |
| Content assets invalid or different from the shape the rules read | `ContentValidationTests`, `ContentAssetTests`, `ContentDatabaseTests` (EditMode) | unity-tests |
| New material, catalyst or aspect without an icon in `tools/art/icons.mjs` | ICONS | repo-guard |
| String missing in `vi.json`, empty text, placeholder that differs between en and vi | LANG | repo-guard |
| Rules or screens regress, or a test is silently dropped (fewer than `MIN_TESTS` = 600 pass) | `unity-tests` (game-ci, EditMode + PlayMode, MIN_TESTS 600) | unity-tests |
| The played game changes: seeded autoplay (seeds 11, 22, 33) and the tutorial run no longer match their recorded traces; a manager is missing or stale after Stop and Play | `AutoplayTraceTests`, `TutorialTraceTests`, `ManagerBootTests`, `SingletonTests` (PlayMode, baselines in `Tests/PlayMode/Baselines`) | unity-tests |
| `vault/` stale after a code or content change | `build_vault.py` then no diff | repo-guard |
| Rotate-device text in the WebGL template drifts from `ui.rotate.title` / `ui.rotate.body` | `tools/web/rotate_sync.mjs` (`run.sh rotate`) | repo-guard |
| Art/web scripts do not parse | `node --check` | repo-guard |
| A presentation number drifts from the value pinned when it moved into a prefab or the scene | `LayoutPinTests` (EditMode) | unity-tests |
| A view or scene object looks different (golden shots, 0 % difference, English and Vietnamese) | `GoldenShotTests` (EditMode; `Athanor > Write Golden Shots` re-records) | unity-tests |
| The tutorial lights different areas | `tutorial_lit_baseline.json` (`Tests/EditModeGame/Baselines`, `TutorialAreaTests`) | unity-tests |
| An allowlisted static is not back at its default after `ResetStatics`, or an idle frame allocates | `StaticResetTests`, `HotPathTests` (EditMode) | unity-tests |
| A job fails, is cancelled or is skipped | `ci-gate` needs every job `success` | ci-gate |
| Release build broken, over its size budget (Build/ + index.html > 14,000,000 B), console error while loading | EditMode, `WebBuild.Build`, byte budget, `loadsmoke.mjs` | release-gate (tags, manual) |
| Game flow broken in the browser, console error in play | `WebBuild.BuildDev` then `webtest.mjs` | release-gate (tags, manual) |

**Rules for everyone.**

- Never weaken a check to get green. Fix the code, or change the rule in `tools/lint/unity_lint.py` or `tools/ci/check_repo.py` with
  a test and a row in the table above.
- **The lint baseline is empty** (`tools/lint/baseline.json` has `entries: []`). Every finding fails CI; do not add entries.
- There is no `DepthTest` scene, builder or evidence tool any more; depth is checked on `Main.unity` (`DepthClickTests`,
  `MainDepthTests`, `tools/web/mainhd2d.mjs`).
- The six balance reports are `unity run Athanor -- -executeMethod BalanceReports.RunBatch -report <name> -out <file>` with `<name>` =
  `balance-matrix`, `events`, `roles`, `newcomer`, `balance`, `trace` (menu `Athanor > Balance`, editor closed for the batch form). They
  print numbers and assert nothing, so they are not tests. After a content or scoring change quote them against
  `production/qa/evidence/refactor/baseline/`.
- `unity-tests` and `release-gate` need the secrets `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`; without them it fails on purpose.
- Hard rules also in `CLAUDE.md`: no game rules in views or managers (they live in the `Athanor.Gameplay` models); new rule means a test first; every
  player-visible string a `Lang` key in both languages; new content needs an icon; build output is never edited or staged.
- Not covered by CI (on a human): visual and UI review (screenshots under `production/qa/evidence/`), balance reading.

---

## 6. Build, test, release

| Name | Command | Pass when |
|---|---|---|
| CI | `tools/ci/run.sh all` (lint, repo, rotate) and `tools/ci/run.sh unity` | exit 0 |
| EditMode | `unity test Athanor --mode EditMode` (editor closed) | 0 failed |
| PlayMode | `unity test Athanor --mode PlayMode` (editor closed) | 0 failed |
| Balance reports | `unity run Athanor -- -executeMethod BalanceReports.RunBatch -report <name> -out <file>` | exit 0; output byte-identical to the baseline unless the change moves balance |
| Content snapshot | menu `Athanor > Content > Write Snapshot` (batch: `-executeMethod ContentSnapshot.RunBatch`) | `ContentSnapshotTests` pass |
| Release build | `unity build Athanor --target WebGL --execute-method WebBuild.Build --allow-dirty-build` | exit 0; writes `Athanor/Build/web` |
| Quick build | same with `WebBuild.BuildQuick` | exit 0 |
| Dev build | same with `WebBuild.BuildDev` | exit 0; writes `Athanor/Build/web-dev`, F9 autoplay |
| Serve | `python3 -m http.server 8080 -d Athanor/Build/web-dev` | |
| WebTest | `node tools/web/webtest.mjs http://localhost:8080/ <outDir>` | exit 0 |
| HD2D | `node tools/web/mainhd2d.mjs http://localhost:8080/ <outDir> 640x360 hud,tiles` | 0 console errors and every non-shake check passes (sway 27/27, rest, hud) |
| Autoplay | `node tools/web/autoplay.mjs http://127.0.0.1:8081/ <outDir> 120 3` | exit 0 |
| Descents | `node tools/web/descents.mjs <url> <outDir> <seconds> en` | exit 0 |
| Load smoke | `node tools/web/loadsmoke.mjs <url> <outDir>` | exit 0 |
| Vault | `python3 tools/vault/build_vault.py` | no diff afterwards |

Unity batch commands need the Editor closed (project lock). Headless checks need `google-chrome` and Node 22+. Shake in HD2D is
recorded, not gated: the harness has click latency (proven by `DepthClickTests` in EditMode) and the count varies run to run on the
same code (20/27, 18/27, 27/27 and 16/27 across four Phase 6 runs). If `unity` says the project is not a Unity project, give it the
path (`./Athanor`).

**Size.** Ceiling **14,000,000 B** for Build/ + `index.html` of the release web build (11,824,672 B until 2026-11-30, 12,873,248 B until 2026-12-01; raised for audio, § 4). Measured 2026-12-01 with sound: **13,786,984 B** (11,434,860 B without the audio stream). Measured 2026-12-03 (B31) at 14,024,549 B on another machine; on this Mac the same tree measures 13,800,621 B (`docs/handover/DECISIONS.md` D13: the gap is the machine, not the build). **Measured 2026-12-04 with Release 2 (0.6.0): 13,808,834 B**, 191,166 B under the ceiling (`production/qa/evidence/r2-balance/SUMMARY.md`). Measured 2026-11-20 at the end of Phase 7
(Task 18): **10,919,503 B** (headroom 905,169 B), 41,766 B under the Phase 6 Task 16 figure of 10,961,269 B (Phase 5 close:
10,917,289 B). `Regex` left `Scripts/` in Phase 7, but the built wasm still carries the `RegularExpressions` strings, so the drop is
not credited to it (no isolated build was made). The build is Gzip-compressed with Unity's built-in fallback, so any static host
works; the page keeps the 640x360 picture at a whole-number scale, centred on black.

**Figures at the end of the handover (2026-12-03, branch `feature/handover-completion`).**

| Check | Result |
|---|---|
| EditMode | 934/934 (`results/final-editmode.xml`) |
| PlayMode | 25/25 (`results/final-playmode.xml`) |
| `tools/ci/run.sh all` | exit 0 |
| Six balance reports | exit 0; fresh 141/200 (70%), informed 141/200, newcomer win 2% over 200 runs (`production/qa/evidence/b31-balance/SUMMARY.md`) |
| Release build (Build/ + `index.html`) | 14,024,549 B, 24,549 B over the ceiling (D13 in `docs/handover/DECISIONS.md`) |
| Web checks (dev build) | webtest, loadsmoke, mainhd2d (54/54), autoplay, descents: exit 0, 0 console errors (`production/qa/evidence/b32-web/SUMMARY.md`) |
| Build warnings | 2 × CS0618 `FindFirstObjectByType` in Editor code (`IntroSceneTool.cs`, `SfxLibraryBuilder.cs`), from `b074c95d`, before the handover |

**Figures at the end of the template refactor (Task 29, 2026-11-26).** Measured on the uncommitted working tree of
`feature/phase7-unity-conversion`. The Phase 7 figures (Core 367, EditMode 641) described the dotnet and `Athanor.Core` build and no longer apply.

| Check | Result |
|---|---|
| EditMode | 683 total, 683 passed, 0 failed (2026-11-27; the 2026-11-26 run had 681 total and 4 failed, fixed since) |
| PlayMode | 12 total, 12 passed |
| Total vs `MIN_TESTS` 600 | 695 |
| `GoldenShotTests` | 16/16, 0% difference |
| Balance reports (balance-matrix, events, roles, newcomer, balance, trace) | byte-identical to `production/qa/evidence/refactor/baseline/` (measured at the end of group 25-27, not rerun; since then only docs, agents, vault and one log line changed) |
| PlayMode traces (autoplay seeds 11/22/33, `tutorial_trace`), `tutorial_lit_baseline.json` | unchanged |
| Release build (Build/ + `index.html`) | 10,998,694 B: +79,191 B vs 10,919,503 B at the end of Phase 7; 825,978 B under the 11,824,672 B ceiling |
| `webtest` | exit 0, 129 screenshots, 0 console errors |
| `autoplay` | exit 0, 40 pictures, 0 errors |

Web evidence: `production/qa/evidence/refactor/` (`web`, `autoplay`, `baseline`). The folders `web` and `autoplay` are empty today, so the 129 screenshots and 40 pictures above are not retained: run `webtest` and `autoplay` again to restore them (section 7 item 11(h)).
The 4 EditMode failures of the 2026-11-26 run were not caused by the refactor and all pass in the 2026-11-27 run (`run.sh all` and `run.sh unity` exit 0). Their causes, for the record:

- `LabelLineBoxTests` x2: `ArtLibrary.asset` has the five font references at fileID 0 (also at HEAD) after the uncommitted `Assets/Art/Art/Fonts` -> `Assets/Art/Fonts` path change. Rebuilding the library fixes them but breaks 11 `GoldenShotTests`, whose goldens were baked with null fonts.
- `DepthLayerTests.ArtLibrary_MainScene_HasEveryDepthArtSpriteOnce`: 284 vs 269 distinct sprite names.
- `HotPathTests.Tick_PotencyRunsIntoTarget_SwapsTheWordAwayAndBack`.

**Idle bench views (Phase 7 Task 17).** GC allocation of the idle bench views (bench, HUD, tiles, cards, links, dust, sparks, flame): **0 B** over 600 frames (10 s at 60 fps). This is not the whole idle game. Measured in EditMode, not in the
Editor Profiler: `HotPathTests.IdleBench_TenSecondsOfEveryUpdate_AllocatesZeroBytes` ticks the Bench prefab's BenchView, HudView, nine
TileViews, the CardViews and the LinkViews 600 times inside one `Is.Not.AllocatingGCMemory()` (Unity's GC.Alloc counter, the one the
Profiler's GC Alloc column reads); `Continuous_DustSparksAndFlame_...` does the same for Dust, Sparks (40 live particles) and Flame.
PointerInput, GameManager, TitleView, DepthRig and the cutscene views were read, not measured (no input device or run in a batch test).
Owner to confirm in the Editor Profiler (Play, reach the bench, idle 10 s: script updates 0 B GC Alloc).

**Release steps.** Version is `project.yaml` `project.version` and the player's `bundleVersion` in ProjectSettings, kept equal (0.6.0 since
Release 2, 2026-12-04, handover D14; 0.5.0 was the first numbered release). Player-facing notes go in `CHANGELOG.md` (entry 0.6.0; entry 0.5.0 folds in Phase 5a). Tag, then `release-gate`
builds, measures and web-tests.

---

## 7. Carry-overs

Undecided or not done. None is decided by being listed.

1. ~~**Endings and the Worldseed frame**~~ closed 2026-12-03 (handover D10): three seeds and a win at any depth (owner 2026-11-27), line 2 of
   the ending per seed, the seed page of the Journal, the four dead ends kept as score ends. Still open as ideas, not tasks: a fourth and
   fifth seed from the dead ends, a visible trace of the planting.
2. **Loops mockup** (dust / ember loops, old 5b-02): the owner's review, keep or revert the shipped loops.
3. **G3 carry-overs** (closed 2026-12-03, handover D09 and D11: the intro art is in, the Vietnamese pass is done, the Effects switch is built; `LineBox` stays on the Descent name only until there is a mock for another banner): the 7-scene intro storyboard assets (6 new, 30 frames; shares `cellar_stair` with the Descent), wider `LineBox`
   use, a Vietnamese text pass, the reduced-effects switch (not built). The owner's laptop frame-time figures were never given to the
   record; the only numbers are the Intel UHD 630 ones (Main 16.7 ms at 2x, 20.5 ms at 3x).
4. ~~**Version string and release notes**~~ closed 2026-12-03 (handover D14): 0.5.0 was the first numbered release; since Release 2 (2026-12-04, D14 update) the version is **0.6.0** in `project.yaml` and `bundleVersion`, `CHANGELOG.md` entry 0.6.0. No tag yet (tagging and pushing are the owner's).
5. **Remote branch** `origin/feature/2.5D_test-phase-4` is merged and can go; only on the owner's command.
6. **Accepted test gaps:** shake click 25/45 in the harness (latency, not a bug); 1x HUD garble seen only in software rendering
   (SwiftShader) and not on release with a GPU; depth 5 descent frames not photographed; Vietnamese half-leading offsets of 2 to 7 px
   on some banners, tight Vietnamese catalyst lines and tall buttons; fog grain judged by eye only; no Legendary material exists so a
   Legendary Journal frame was never shot (do not add one for a screenshot); the lost-run summary is covered by tests only.
7. ~~**Singletons left:** `ScreenFx.I` and `Sparks.I`~~ closed in Phase 7 Task 7: both are passed through `Bind` as an `FxRefs` (GameManager builds it from its `screenFx` and `sparks` fields).
8. ~~**Leftover DepthTest tools**~~ closed 2026-12-03 (handover B28): `depthmatrix.sh`, `depthprobe.mjs`, `depthshimmer.py`, `depthshimmer.sh` deleted.
9. **studio-tests were removed** in Phase 6. The framework skills `skill-test` and `skill-improve` are left in place, but their
   fixtures are gone.
10. ~~**Remaining Phase 6 work:** graphify of `Athanor/` (Task 30); EditMode ends at 0 failed and 0 skipped~~ closed in Phase 7: the graphify map is committed and EditMode ends at 0 failed, 0 skipped (section 6).
11. **Phase 7 open items.** (a) Owner: confirm idle-bench GC allocation in the Editor Profiler (Play, reach the bench, idle 10 s, script
    updates 0 B); only the bench views, Dust, Sparks and Flame were measured, in EditMode (section 6). (b) Owner: watch the intro,
    descent, discovery and ending cutscenes in the Editor once; the web checks and golden shots cover the descents and the title, no
    check plays the reaction cutscene or an ending. (c) `tools/web/webtest.mjs` flake: `waitCards` takes `offerFrom` at step 5_2, but
    the cards can open before that, so the run sometimes stops at `vi_5_3` with "the cards never took a click" (seen in the Task 1 baseline run
    and in a Task 17 run, never with a console error; the rerun passed). Fix: take `offerFrom` at step 5_1. Still open; the fix belongs to the QA
    tooling, not to the game. (d) The Phase 7 spec and plan files are deleted after the final-review fix wave (their lasting content is in
    sections 2 to 7). (e) Presentation numbers that stay in code, on purpose or not yet moved: `Flame` flicker and `Flipbook` 1/30 s,
    font sizes and sort orders, the `Dev` hook strings,
    `CX = 320` / `O = 300` in `ReactionCutscene` and `SimpleCutscene` (half-canvas), the sizes in `WindowView`, and similar sizes of baked art in views the final review did not read line by line, the float-text fade split in `BenchView.FloatText` (0.7 / 0.3 of its own
    length, arithmetic), and the data shapes (`Cols`, `Rows`, `PerPage`, `Slots`, `LineCount`, `HintCount`, `PipCount`).
    Moved to Inspector fields in the template refactor (Tasks 26 and 27, pinned by `LayoutPinTests`): `Tooltip.size`, the page grids of
    `GoalsView` (`grid`), `JournalView` (`grid`), `CatalystChoiceView` (`cardRow`) and the `TitleView` settings panel (`panelBox`),
    and `RunOverView.goalLineFits`; their sort orders (`O`, `P`) stay in code.
    Moved in the final-review wave: `GameManager.RunTiming` fades and autoplay pace, `TileView` consume burst, `BenchView` hand strip,
    hit boxes, deal stagger and tooltip delay, `GoalToast` box and `Timing`, `PauseMenu.dialogTop`.
    (f) Owner: the real second session. In the Editor press Play, then Stop, then Play again, and go Title, Bench, Journal, Title:
    no console error and no doubled handler (a click acts once). `StaticResetTests` check each reset alone, not a second session.
    (g) Owner: step 3 of the template-refactor final gate was never done by hand: play the tutorial once and see that the lines, holes and arrow look as before, then set `trials` 4 → 5 in `GameRules.asset`, press Play, see 5 trials on the HUD, and undo it. (h) done 2026-12-03: `webtest.mjs` and `autoplay.mjs` re-run on the dev build and the pictures kept (handover B32, `production/qa/evidence/b32-web/`). Until (g) is done the two 2026-11-24 template-refactor plans (`docs/superpowers/plans/2026-11-24-unity-template-refactor.md` and its copy `.claude/2026-11-24-unity-template-refactor.md`) stay; they are history and still name PrimeTween on purpose. The six balance reports and the release build size were re-run on 2026-12-03 (B31, `production/qa/evidence/b31-balance/`).
12. Notes, not tasks: endless mode after depth 5 (the owner redesigns it), a currency (no purpose yet), sound (other plan).
13. **Newcomer difficulty after the Release 1 re-tier** (2026-11-28): `newcomer` report depth-4 losses 16% to 30%, average depth 2.99 to 3.23; `balance-matrix` mean +0.75 points, no-catalyst informed profile 83 to 71 wins of 200. Kept as it is by the owner decision of 2026-11-28; the owner will consult others and adjust the potency curve or the tier spread later. Not yet re-checked: `tier_seeker` and the GiveDiscovery events (thresholds written for 5 tiers), the `newcomer` breakdown in `Sim.cs` (tiers 1 to 5). The Release 1 reports are in `.superpowers/sdd/2026-11-27-athanor-release1-impl/` (`task-3-report.md`, `task-8c-report.md`).

---

## 8. Lore and text voice

**The world in five lines.** (1) Under the old workshop is a cellar that **grows**. Nobody dug it. (2) It grows because of the
**Keepers**: each one brewed down to the bottom, made the Worldseed and planted it; each seed added a depth, and the rooms, tools and
shrines on the way down are what earlier Keepers left. (3) The **last Keeper** went down and did not come back up; the player takes
over their bench. (4) The **Book** (the Journal) is the one thing that comes back up every time, which is why discoveries are kept
across runs and nothing else is. (5) A failed run is a climb back up the stair at dawn; a won run plants a seed and the cellar gets a
little deeper.

| Game thing | In the story |
|---|---|
| Run | one descent |
| Journal | the Book, passed from Keeper to Keeper |
| Catalysts | tools of earlier Keepers, found on the way |
| Aspects | the bench settling into the depth: tiles warm, crack, take root |
| Events | rooms and traces of earlier Keepers along the stair |
| Depths | layers grown by earlier seeds, older the deeper you go |
| Worldseed | what each Keeper makes at the bottom and plants |

**Binding rules for any line of text.**

- The world is a stack of dungeons (cellar layers grown by earlier seeds). The ultimate is the Worldseed. There is no true, good or
  bad ending.
- **"The Keeper" is the name of the last Keeper and is never named in depth intros or event lines.** The "first Keeper" in
  `sealed_shrine` is a different person. Keepers are silhouettes; their faces are never shown.
- **The final substance is never named in advance**, and no recipe is ever explained in story text. Line 5's intro says "seeds"
  and "planted" and never names the substance. The Worldseed is never shown before the ending.
- Everything the player reads that is not content is a `Lang` key; item names stay English in Vietnamese; the "Athanor" logo stays in
  Alagard.
- Limits: depth intro 56 characters; event name 22, text 56, outcome 52 (counted by hand; the longest, `pinned_note`, is exactly 56).
  The two "Walk on" outcomes read "You leave it be."
- Tutorial voice is plain and neutral on purpose (a label, not the story's voice). Each step highlights the thing it names and locks
  every other click until it is done; a click on the text box skips to the next line. Lines are one or two short lines and are
  worded so no lone word wraps in the 288 px box.
- Intro text is written out in the top slots (Ark Pixel 10, cream `#f0dcc0` with a dark shadow); the letterbox bars are y 0 to 30
  and 330 to 360. The nine approved intro lines are word for word; the last three sit together in scene 7, as the intro does now.
  Opening line of the world: "Nothing down here is labelled." Closing line: "Plant it, and the cellar will grow a little deeper."

**The depth intro lines** (`depth.<n>.intro`) are canon: 1 "The air smells of cold stone and old candle." · 2 "Water finds its
way down. So do you." · 3 "Something below keeps a slow, warm note." · 4 "The roots here are thicker than the walls." ·
5 "No hum now. Only the place where seeds are planted."

**Window view per depth** (art notes): 1 a pale slice of the workshop floor far above, a shaft of grey light (dust motes drift up);
2 wet black stone and a stair step edge (drips down the glass); 3 deep blue-black with a warm amber glow far off (the glow pulses
like a breath); 4 pale root tips pressing on the glass (roots creep a pixel at a time, then hold); 5 near black with one faint point
of light low in the glass (still; the point flickers once in a long while). Palette stays inside the game palette.

**Lore events** (`quiet_room`, `names_in_wall` depth 5, `warm_roots` depth 10, `pinned_note` depth 15) say the story in
order: the Keepers before you, the cellar is alive, what to do at the bottom (the pinned note reads "Plant it. Do not climb back.").
They have one "Go on" option and no effect.

**The ending lines** (handover D10): `story.ending.1` and `.3` are shared; line 2 is per seed. Flowing "It runs between your
fingers and does not spill." · Burning "It burns without smoke, and does not burn you." · Keeping "It is heavy and cold, as if it
meant to last." A new seed gets its own line 2 in the same voice (no substance named, no recipe explained, 48 characters at most).
