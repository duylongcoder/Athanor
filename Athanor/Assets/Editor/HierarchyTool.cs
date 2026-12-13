using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Athanor.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Athanor.EditorTools
{
    /// <summary>
    /// Puts every object of Main.unity into named groups nested by function: Systems, World, Screens, Cutscenes, Tutorial, Effects
    /// (owner, 2026-12-13). Parts a script refers to are found and named by that field, the others by their old path. Nothing is
    /// moved on screen: Run throws, without saving, when a world matrix, layer, active state or sorting order changed. Idempotent.
    /// Batch: -executeMethod Athanor.EditorTools.HierarchyTool.Run, and .Report for the tree and the objects outside a group.
    /// </summary>
    public static class HierarchyTool
    {
        const string ScenePath = "Assets/Scenes/Main.unity";
        static readonly string[] Roots = { "Systems", "World", "Screens", "Cutscenes", "Tutorial", "Effects" };
        static readonly string[] Generic = { "text", "rect", "glow", "light", "dot", "ray" };

        [MenuItem("Athanor/Scene/Group Objects")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var before = All(scene).ToDictionary(t => t, State);
            Apply(scene);
            foreach (var p in before)
                if (!p.Value.Equals(State(p.Key))) throw new InvalidOperationException("HierarchyTool: " + PathOf(p.Key) + " changed: " + p.Value + " -> " + State(p.Key));
            // opening the scene in batch lets PixelPerfectCamera write its own rect (it works it out again in play): keep the committed one
            One<DepthRig>(scene).uiCamera.rect = new Rect(0.28231293f, 0.23099852f, 0.43537414f, 0.5365127f);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Print(scene);
        }

        [MenuItem("Athanor/Scene/Report Groups")]
        public static void Report() => Print(EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single));

        static (Matrix4x4, int, bool, int) State(Transform t) =>
            (t.localToWorldMatrix, t.gameObject.layer, t.gameObject.activeInHierarchy, t.TryGetComponent<Renderer>(out var r) ? r.sortingOrder : 0);

        /// <summary>Groups the open scene in memory; Run saves it.</summary>
        public static void Apply(Scene scene)
        {
            var flow = One<GameManager>(scene);
            var rig = One<DepthRig>(scene); var mood = One<DepthMood>(scene);
            var reaction = One<ReactionCutscene>(scene); var story = One<SimpleCutscene>(scene);
            var tutorial = One<TutorialManager>(scene); var window = One<WindowView>(scene);

            var root = Roots.ToDictionary(n => n, n => n == "Tutorial" ? tutorial.transform : RootGroup(scene, n));

            // the scene's old roots
            Put(One<ContentManager>(scene), root["Systems"], "Managers");
            Put(flow, root["Systems"], "Game");
            Put(rig, root["World"], "Depth Rig");
            Put(mood.ambient, root["World"], "Lighting/Ambient Light");
            Put(mood.volume, root["World"], "Lighting/Post Processing");
            Put(window, root["World"], "Window");
            foreach (var screen in new[] { "title", "bench", "eventView", "choice", "runOver", "pause", "journalView", "goalsView", "toast" })
            {
                var view = Ref(flow, screen);
                Put(view, root["Screens"], view.name);
            }
            Put(flow.cutsceneRoom.transform, root["Cutscenes"], "Cutscene Room");
            Put(reaction, root["Cutscenes"], "Reaction Cutscene");
            Put(story, root["Cutscenes"], "Story Cutscene");
            Put(One<ScreenFx>(scene), root["Effects"], "Screen Fx");
            Assign(One<Sparks>(scene), "group", Group(root["Effects"], "Spawned Effects", 0));

            World(rig, flow.workshop.transform, window);
            Room(flow.cutsceneRoom.transform);
            Reaction(reaction, flow.cutsceneRoom.transform);
            Story(story);
            Tutorial(tutorial);

            for (int i = 0; i < Roots.Length; i++) root[Roots[i]].SetSiblingIndex(i);
        }

        static void World(DepthRig rig, Transform shop, WindowView window)
        {
            Put(rig, "worldCamera", rig.transform, "Cameras/World Camera");
            Put(rig, "uiCamera", rig.transform, "Cameras/Main Camera");
            Put(rig, "worldDisplay", rig.transform, "Cameras/World Display");
            Put(shop.parent, rig.transform, "Scenery");
            var scenery = shop.parent;
            Move(scenery, "Fog Back", "Fog/Fog Back");
            Move(scenery, "Fog Front", "Fog/Fog Front");
            Move(scenery, "Foreground Left", "Foreground/Foreground Left");
            Move(scenery, "Foreground Right", "Foreground/Foreground Right");

            Move(shop, "workshop_wall", "Wall/Wall Centre");
            foreach (var (x, side) in new[] { (-1, " Left"), (0, ""), (1, " Right") })
                foreach (var (y, level) in new[] { (-1, " Bottom"), (0, ""), (1, " Top") })
                    if (x != 0 || y != 0) Move(shop, "wall overscan " + x + "," + y, "Wall/Wall Overscan" + level + side);
            Put(rig, "table", shop, "Table/Table Top");
            Move(shop, "Moonbeam", "Moonlight/Moonbeam");
            Move(shop, "Dust", "Moonlight/Dust");
            var places = new[] { "Table Left", "Table Right", "Table Back", "Wall Left", "Wall Right" };
            for (int i = 0; i < places.Length; i++)
            {
                string candle = "Candles/Candle " + places[i];
                Move(shop, "Candle " + i, candle);
                Move(shop, candle + "/candle", candle + "/Candle Stick");
                Move(shop, candle + "/flame_small_0", candle + "/Candle Flame");
                Move(shop, candle + "/glow", candle + "/Candle Glow");
                Move(shop, candle + "/light", candle + "/Candle Light");
            }
            Put(window, "pane", shop, "Window Pane/Window Picture");
            Move(shop, "WindowFx", "Window Pane/Window Effects");
            var effects = shop.Find("Window Pane/Window Effects");
            Put(window, "motes", effects, "Motes/Dust Mote {0}");
            Put(window, "drips", effects, "Drips/Drip {0}");
            Put(window, "glow", effects, "Lights/Amber Glow");
            Put(window, "point", effects, "Lights/Gold Point");
        }

        static void Room(Transform room)
        {
            Move(room, "cutscene_room", "Backdrop/Room Picture");
            Move(room, "cauldron", "Backdrop/Cauldron");
            Move(room, "logs", "Fire/Hearth/Logs");
            Move(room, "Fire Light", "Fire/Hearth/Fire Light");
            for (int i = 0; i < 7; i++) Move(room, "Fire " + i, "Fire/Flames/Flame " + i);
            for (int i = 0; i < 4; i++) Move(room, "glow", "Fire/Glows/Flame Glow " + i);
        }

        static void Reaction(ReactionCutscene r, Transform room)
        {
            Assign(r, "bursts", Group(room, "Burst Effects", room.gameObject.layer));
            var stage = Ref(r, "stage").transform; var ui = Ref(r, "ui").transform;
            Put(r, "rune", stage, "Rune/Rune Circle");
            Put(r, "runeLight", stage, "Rune/Rune Light");
            Put(r, "rings", stage, "Floor Rings/Floor Ring {0}");
            Put(r, "liquid", stage, "Brew/Brew Surface");
            Put(r, "liquidGlow", stage, "Brew/Brew Glow");
            Put(r, "liquidLight", stage, "Brew/Brew Light");
            Put(r, "mats", stage, "Materials/Material {0}/Material Icon");
            Put(r, "matGlow", stage, "Materials/Material {0}/Material Glow");
            Put(r, "matLight", stage, "Materials/Material {0}/Material Light");
            Put(r, "rays", stage, "Rays/Ray {0}");
            foreach (Transform ray in stage.Find("Rays")) ray.GetChild(0).name = "Ray Sprite";
            Put(r, "pillar", stage, "Result/Light Pillar");
            Put(r, "resultGlow", stage, "Result/Result Glow");
            Put(r, "result", stage, "Result/Result Icon");
            Put(r, "resultLight", stage, "Result/Result Light");

            foreach (var bar in new[] { "Bar Top", "Bar Bottom", "Line Top", "Line Bottom" }) Move(ui, "rect", "Letterbox/" + bar);
            Put(r, "headerLeft", ui, "Header/Experiment Number");
            Put(r, "headerRight", ui, "Header/Material Names");
            Put(r, "banner", ui, "Discovery/Discovery Banner");
            Put(r, "title", ui, "Discovery/Result Name");
            Put(r, "plus", ui, "Points/Base Points");
            Put(r, "times", ui, "Points/Multiplier");
            Put(r, "total", ui, "Points/Total Points");
            Put(r, "skipHint", ui, "Footer/Click Hint");
        }

        static void Story(SimpleCutscene s)
        {
            var root = Ref(s, "root").transform;
            Put(s, "shade", root, "Backdrop/Shade");
            var bars = new[] { "Bar Top", "Bar Bottom", "Line Top", "Line Bottom" };
            for (int i = 0; i < bars.Length; i++) Put(Ref(s, "bars.Array.data[" + i + "]"), root, "Letterbox/" + bars[i]);
            Put(s, "frames", root, "Intro/Frames/Intro Frame {0}");
            Put(s, "bandLines", root, "Intro/Lines/Intro Line {0}");
            Put(s, "glow", root, "Rune/Rune Glow");
            Put(s, "rune", root, "Rune/Rune Circle");
            Put(s, "ring", root, "Rune/Rune Ring");
            Put(s, "rays", root, "Rays/Ray {0}");
            foreach (Transform ray in root.Find("Rays")) ray.GetChild(0).name = "Ray Sprite";
            Put(s, "iconGlow", root, "Prize/Prize Glow");
            Put(s, "icon", root, "Prize/Prize Icon");
            Put(s, "iconLight", root, "Prize/Prize Light");
            Put(s, "lines", root, "Ending/Ending Line {0}");
            Put(s, "small", root, "Depth Title/Depth Number");
            Put(s, "big", root, "Depth Title/Depth Name");
            Put(s, "intro", root, "Depth Title/Depth Line");
            Put(s, "banner", root, "Messages/Banner");
            Put(s, "prompt", root, "Messages/Click Prompt");
            Assign(s, "streams", Group(root, "Streams", root.gameObject.layer));
        }

        static void Tutorial(TutorialManager t)
        {
            t.name = "Tutorial";
            var overlay = Ref(t, "root").transform;
            overlay.name = "Overlay";
            Put(t, "dim", overlay, "Shade/Dim");
            Put(t, "readPad", overlay, "Shade/Read Pad");
            foreach (var hole in t.GetComponentsInChildren<TutorialHole>(true))
            {
                string region = hole.Region.ToString();
                string group = region.StartsWith("Slot") ? "Slots" : region.StartsWith("Journal") ? "Journal"
                    : hole.Region == TutorialRegion.Offer || hole.Region == TutorialRegion.EventHub ? "Choices" : "Bench";
                Put(hole, overlay, "Holes/" + group + "/" + hole.name);
                Put(hole, "mask", hole.transform, "Hole Mask");
                foreach (var side in new[] { "top", "bottom", "left", "right" }) Put(hole, side, hole.transform, "Rim " + char.ToUpperInvariant(side[0]) + side.Substring(1));
            }
            Put(t, "extras", overlay, "Step Extras");
            Put(t, "boxEdge", overlay, "Text Box/Box Edge");
            Put(t, "boxFill", overlay, "Text Box/Box Fill");
            Put(t, "line", overlay, "Text Box/Step Text");
            Put(t, "arrow", overlay, "Pointer/Arrow");
        }

        // ---- moving ---------------------------------------------------------------------------------

        static IEnumerable<Transform> All(Scene scene) => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Transform>(true));

        static T One<T>(Scene scene) where T : Component => scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<T>(true)).Single();

        static Component Ref(Component owner, string field) =>
            new SerializedObject(owner).FindProperty(field)?.objectReferenceValue as Component ?? throw new InvalidOperationException(owner.GetType().Name + "." + field + " is not set");

        static void Assign(Component owner, string field, Transform value)
        {
            var so = new SerializedObject(owner);
            so.FindProperty(field).objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static Transform RootGroup(Scene scene, string name)
        {
            var go = scene.GetRootGameObjects().FirstOrDefault(g => g.name == name && g.GetComponents<Component>().Length == 1);
            if (go != null) return go.transform;
            go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go.transform;
        }

        /// <summary>The group at path under parent; the missing ones are made at the origin of their parent, on the given layer.</summary>
        static Transform Group(Transform parent, string path, int layer)
        {
            foreach (var name in path.Split('/'))
            {
                var t = parent.Find(name);
                if (t == null)
                {
                    t = new GameObject(name) { layer = layer }.transform;
                    t.SetParent(parent, false);
                }
                parent = t;
            }
            return parent;
        }

        /// <summary>Names the object after the last part of path and puts it in the group the rest of path names. Its local values stay as they are.</summary>
        static void Put(Component what, Transform under, string path)
        {
            int cut = path.LastIndexOf('/');
            var t = what.transform;
            var group = cut < 0 ? under : Group(under, path.Substring(0, cut), t.gameObject.layer);
            t.name = path.Substring(cut + 1);
            if (t.parent != group) t.SetParent(group, false);
        }

        /// <summary>The object, or the array of objects ("{0}" is the index), that a script's field refers to.</summary>
        static void Put(Component owner, string field, Transform under, string path)
        {
            var p = new SerializedObject(owner).FindProperty(field);
            if (!p.isArray) { Put(Ref(owner, field), under, path); return; }
            for (int i = 0; i < p.arraySize; i++) Put((Component)p.GetArrayElementAtIndex(i).objectReferenceValue, under, string.Format(path, i));
        }

        /// <summary>An object no script refers to: the first one at the old path, or nothing to do when it is already at the new one.</summary>
        static void Move(Transform under, string from, string to)
        {
            var t = under.Find(from);
            if (t != null) Put(t, under, to);
            else if (under.Find(to) == null) throw new InvalidOperationException("HierarchyTool: neither " + from + " nor " + to + " under " + PathOf(under));
        }

        // ---- the report -----------------------------------------------------------------------------

        static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;

        static bool IsGroup(Transform t) => t.GetComponents<Component>().Length == 1;

        static bool IsDrawn(Transform t) => t.GetComponent<Renderer>() != null || t.GetComponent<Light2D>() != null || t.GetComponent<Label>() != null;

        /// <summary>Loose: a scene root that is not one of the six, something drawn beside groups or straight in a root group, or a name that says what it is made of. Prefab insides are not looked at.</summary>
        static bool IsLoose(Transform t)
        {
            if (t.parent == null) return !Roots.Contains(t.name);
            if (Array.IndexOf(Generic, t.name) >= 0) return true;
            return IsDrawn(t) && (t.parent.parent == null || t.parent.Cast<Transform>().Any(IsGroup));
        }

        static void Print(Scene scene)
        {
            var tree = new StringBuilder("[hierarchy] tree\n"); var loose = new List<string>();
            foreach (var go in scene.GetRootGameObjects()) Walk(go.transform, 0, tree, loose);
            Debug.Log(tree);
            Debug.Log("[hierarchy] outside a group: " + loose.Count + "\n" + string.Join("\n", loose));
        }

        static void Walk(Transform t, int depth, StringBuilder tree, List<string> loose)
        {
            bool prefab = PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject);
            tree.Append(' ', depth * 2).Append(t.name).Append(prefab ? " (prefab)" : t.childCount == 0 && IsGroup(t) ? " (empty group)" : "").Append(t.gameObject.activeSelf ? "\n" : " (off)\n");
            if (IsLoose(t)) loose.Add(PathOf(t));
            if (prefab || t.GetComponent<Label>() != null) return;
            foreach (Transform c in t) Walk(c, depth + 1, tree, loose);
        }
    }
}
