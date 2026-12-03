using System.IO;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Draws the Journal's pages to production/qa/evidence/release1-journal/ for the owner to look at (not the golden files).
/// Batch: -executeMethod JournalShots.Run
/// </summary>
public static class JournalShots
{
    static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "production", "qa", "evidence", "release1-journal");

    [MenuItem("Athanor/Journal/Write Evidence Shots")]
    public static void Run()
    {
        EditorGlobals.Inject();
        var db = new ContentDb(ContentAssets.Data());
        var book = new Journal();
        for (int i = 0; i < 12; i++) book.Learn(db.Recipes[i].items);
        Loc.Set(Loc.English);
        Shot("page1-common", db, book, 0);
        Shot("page2-uncommon-middle", db, book, 1);
        Shot("page3-rare", db, book, 2);
        Shot("page6-mythic-last", db, book, 5);
        Shot("page1-common.vi", db, book, 0, Loc.Vietnamese);
        Shot("page6-mythic-last.vi", db, book, 5, Loc.Vietnamese);
        Loc.Set(Loc.English);
    }

    static void Shot(string name, ContentDb db, Journal book, int page, string lang = null)
    {
        if (lang != null) Loc.Set(lang);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/Journal.prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        try
        {
            var view = go.GetComponent<JournalView>();
            view.Bind(db);
            view.Open(book);
            for (int p = 0; p < page; p++) view.NextClick.onClick();
            DOTween.CompleteAll();
            var tex = ViewCapture.RenderAsShown(go);
            ViewCapture.Save(tex, Path.Combine(Dir, name + ".png"));
            // the header strip over the grid (art x 40-330, y 36-76) at 4x, nearest, to check the row element by element
            const int cx = 40, cy = 36, cw = 290, ch = 40, k = 4;
            var zoom = new Texture2D(cw * k, ch * k, TextureFormat.RGBA32, false);
            for (int y = 0; y < ch * k; y++) for (int x = 0; x < cw * k; x++) zoom.SetPixel(x, ch * k - 1 - y, tex.GetPixel(cx + x / k, Px.H - 1 - (cy + y / k)));
            zoom.Apply();
            ViewCapture.Save(zoom, Path.Combine(Dir, name + ".header4x.png"));
            if (name == "page1-common") Debug.Log("parchment " + (Color32)tex.GetPixel(60, Px.H - 1 - 230));
        }
        finally { Object.DestroyImmediate(go); if (lang != null) Loc.Set(Loc.English); }
    }

    /// <summary>The recipe lines with their icons (Task 4c): two lines, a wrapped line, and Vietnamese; into the same evidence folder.</summary>
    [MenuItem("Athanor/Journal/Write Recipe Icon Shots")]
    public static void Recipes()
    {
        EditorGlobals.Inject();
        var db = new ContentDb(ContentAssets.Data());
        var seeds = JournalPages.SeedIds(db);
        var starters = db.Recipes.Where(r => !seeds.Contains(r.result) && r.items.All(i => db.Material(i).tier == 0)).ToList();
        var two = starters.GroupBy(r => r.items[0]).First(g => g.Count() >= 2);
        var longest = starters.OrderByDescending(r => r.items.Concat(new[] { r.result }).Sum(i => db.Material(i).name.Length)).First();
        var a = new Journal(); foreach (var r in two.Take(2)) a.Learn(r.items);
        var b = new Journal(); b.Learn(longest.items); foreach (var r in starters.Where(r => r.items[0] == longest.items[0] && r != longest).Take(1)) b.Learn(r.items);
        Loc.Set(Loc.English);
        RecipeShot("recipes-2lines", db, a, two.Key);
        RecipeShot("recipes-wrapped", db, b, longest.items[0]);
        RecipeShot("recipes.vi", db, b, longest.items[0], Loc.Vietnamese);
        Loc.Set(Loc.English);
    }

    static void RecipeShot(string name, ContentDb db, Journal book, string hub, string lang = null)
    {
        if (lang != null) Loc.Set(lang);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/Journal.prefab"));
        try
        {
            var view = go.GetComponent<JournalView>();
            view.Bind(db);
            view.Open(book);
            view.ShowMaterial(hub);
            DOTween.CompleteAll();
            var lines = new SerializedObject(view).FindProperty("lines");
            var sb = new System.Text.StringBuilder(name + " hub " + hub + "\n");
            for (int k = 0; k < 15; k++)
            {
                var l = (Label)lines.GetArrayElementAtIndex(k).objectReferenceValue;
                if (l.Text != "") sb.AppendLine("  line " + k + " y=" + l.transform.position.y + " [" + l.Text + "]");
            }
            foreach (var r in view.GetComponentsInChildren<SpriteRenderer>().Where(x => x.name == "recipeIcon"))
                sb.AppendLine("  icon " + r.sprite.name + " at " + r.transform.position + " scale " + r.transform.localScale.x);
            Debug.Log(sb.ToString());
            var tex = ViewCapture.RenderAsShown(go);
            ViewCapture.Save(tex, Path.Combine(Dir, name + ".png"));
            // the right-hand page's recipe area (art x 350-600, y 130-260) at 4x, nearest
            const int cx = 350, cy = 130, cw = 250, ch = 130, k4 = 4;
            var zoom = new Texture2D(cw * k4, ch * k4, TextureFormat.RGBA32, false);
            for (int y = 0; y < ch * k4; y++) for (int x = 0; x < cw * k4; x++) zoom.SetPixel(x, ch * k4 - 1 - y, tex.GetPixel(cx + x / k4, Px.H - 1 - (cy + y / k4)));
            zoom.Apply();
            ViewCapture.Save(zoom, Path.Combine(Dir, name + ".recipes4x.png"));
        }
        finally { Object.DestroyImmediate(go); if (lang != null) Loc.Set(Loc.English); }
    }

    /// <summary>The seed page (Task 5b): locked (no button), the main page with the button, one seed, three seeds, Vietnamese; same evidence folder.</summary>
    [MenuItem("Athanor/Journal/Write Seed Page Shots")]
    public static void Seeds()
    {
        EditorGlobals.Inject();
        var db = new ContentDb(ContentAssets.Data());
        var book = new Journal();
        for (int i = 0; i < 12; i++) book.Learn(db.Recipes[i].items);
        string[] s = { "worldseed_burning", "worldseed_keeping", "worldseed_flowing" };
        Loc.Set(Loc.English);
        SeedShot("seed-locked", db, book, new string[0], false);
        SeedShot("seed-tab-main", db, book, s.Take(1).ToArray(), false);
        SeedShot("seed-page-1", db, book, s.Take(1).ToArray(), true);
        SeedShot("seed-page-3", db, book, s, true);
        SeedShot("seed-page.vi", db, book, s, true, Loc.Vietnamese);
        Loc.Set(Loc.English);
    }

    static void SeedShot(string name, ContentDb db, Journal book, string[] planted, bool page, string lang = null)
    {
        if (lang != null) Loc.Set(lang);
        var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/Journal.prefab"));
        try
        {
            var view = go.GetComponent<JournalView>();
            view.Bind(db);
            view.Open(book, null, planted);
            if (page) view.SeedsClick.onClick();
            DOTween.CompleteAll();
            var tex = ViewCapture.RenderAsShown(go);
            ViewCapture.Save(tex, Path.Combine(Dir, name + ".png"));
            // the top bar and the right page's list at 4x, nearest
            foreach (var (tag, cx, cy, cw, ch) in new[] { ("bar4x", 380, 10, 240, 40), ("list4x", 350, 36, 250, 150) })
            {
                const int k = 4;
                var zoom = new Texture2D(cw * k, ch * k, TextureFormat.RGBA32, false);
                for (int y = 0; y < ch * k; y++) for (int x = 0; x < cw * k; x++) zoom.SetPixel(x, ch * k - 1 - y, tex.GetPixel(cx + x / k, Px.H - 1 - (cy + y / k)));
                zoom.Apply();
                ViewCapture.Save(zoom, Path.Combine(Dir, name + "." + tag + ".png"));
            }
            var sb = new System.Text.StringBuilder(name + "\n");
            for (int k = 0; k < 15; k++) if (view.LineText(k) != "") sb.AppendLine("  line " + k + " [" + view.LineText(k) + "]");
            foreach (var (l, id) in view.LineIcons) sb.AppendLine("  icon line " + l + " " + id);
            sb.AppendLine("  seeds drawn: " + string.Join(",", view.SeedIconsDrawn) + " tab " + view.SeedsTabShown);
            Debug.Log(sb.ToString());
        }
        finally { Object.DestroyImmediate(go); if (lang != null) Loc.Set(Loc.English); }
    }
}
