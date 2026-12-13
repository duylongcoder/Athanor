using System;
using System.IO;
using System.Linq;
using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Draws the Journal, the Goals page and the goal toast in English and Vietnamese to results/shots for a look by eye (not golden files), and
/// logs every text that leaves its place. Batch: -executeMethod JournalShots.Run
/// </summary>
public static class JournalShots
{
    static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "results", "shots");
    static ContentDb db;

    [MenuItem("Athanor/Journal/Write Shots")]
    public static void Run()
    {
        EditorGlobals.Inject();
        db = new ContentDb(ContentAssets.Data());
        var half = Book(0.5f); var full = Book(1);
        string[] seeds = JournalPages.SeedIds(db);
        string busiest = JournalPages.Materials(db).OrderByDescending(id => JournalPages.ReactionsOf(db, id).Length).First();
        string widest = db.Recipes.First(r => r.items.Length == 5).result;
        var some = Player(0.4f, (seeds[1], 31, new[] { 1, 3, 5 }), (seeds[0], 14, new[] { 2 }));
        var all = Player(1, seeds.Select((s, i) => (s, 50 - i, Enumerable.Range(1, 8).ToArray())).ToArray());
        try
        {
            foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
            {
                Loc.Set(lang);
                Journal("empty", new Journal(), null, v => { });
                Journal("locked", new Journal(), null, v => v.ShowMaterial(db.Materials.First(m => m.tier == 0 && m.locked).id), id => !db.Material(id).locked);
                Journal("unknown", new Journal(), null, v => v.ShowMaterial(JournalPages.Materials(db).Last()));
                Journal("half", half, some, v => v.ShowMaterial(db.Starters[0].id));
                Journal("full", full, all, v => v.ShowMaterial("philosopher_s_salt"));
                Journal("many", full, all, v => v.ShowMaterial(busiest));
                Journal("many-2", full, all, v => { v.ShowMaterial(busiest); v.Pager.GetComponent<Clickable>().onClick(); });
                Journal("wide-recipe", full, all, v => v.ShowMaterial(widest));
                Journal("seeds-empty", new Journal(), null, v => Press(v.SeedsTab));
                Journal("seeds-partial", half, some, v => { Press(v.SeedsTab); v.Seeds[1].click.onClick(); });
                Journal("seeds-full", full, all, v => Press(v.SeedsTab));
                Journal("chapter", full, all, v => { Press(v.SeedsTab); v.Seeds[1].click.onClick(); v.ChapterRows[4].click.onClick(); });
                Goals("fresh", new Profile(), new Journal());
                Goals("half", some, half);
                Goals("full", all, full);
                Toast();
                CheckFit(full, all);
            }
        }
        finally { Loc.Set(Loc.English); }
        Debug.Log("JournalShots: wrote " + Dir);
    }

    /// <summary>A journal that knows the first part of the recipes; until it knows them all it also holds hints of both sorts.</summary>
    static Journal Book(float part)
    {
        var book = new Journal();
        foreach (var r in db.Recipes.Take(Mathf.RoundToInt(db.Recipes.Count * part))) book.Learn(r.items);
        if (part >= 1) return book;
        book.AddHint(db.Starters[0].id, Kind.Beast); book.AddHeatHint(db.Starters[0].id, 22); book.AddHint(db.Starters[1].id, Kind.Crystal);
        return book;
    }

    /// <summary>A profile with the first part of the goals done, each with its longest possible reward, and these seeds planted.</summary>
    static Profile Player(float part, params (string seed, int depth, int[] chapters)[] planted)
    {
        var done = db.Goals.Where((g, i) => i < db.Goals.Count * part).ToArray();
        return Profile.FromData(new ProfileData
        {
            rewardSeed = 1, runsStarted = 7, depthReached = 3, ignites = 88, chainLongest = 3, comboLargest = 3, bestIgnite = 132,
            completed = done.Select(g => g.id).ToArray(),
            rewards = done.Select(g => new RewardLogData { goal = g.id, item = Longest(g) }).ToArray(),
            planted = planted.Select(p => p.seed).ToArray(),
            seeds = planted.Select(p => new SeedLogData { seed = p.seed, bestDepth = p.depth, chapters = p.chapters }).ToArray(),
        }, db);
    }

    static string Longest(GoalData g) => g.rewardKind == RewardKinds.Starter
        ? db.Materials.Where(m => m.tier == 0 && m.locked).OrderByDescending(m => m.name.Length).First().id
        : db.Catalysts.Where(c => c.rarity == g.rewardRarity).OrderByDescending(c => c.name.Length).First().id;

    static void Press(KitTouch part) => part.GetComponent<Clickable>().onClick();

    static T Make<T>(string prefab) where T : Component =>
        ((GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/" + prefab + ".prefab"))).GetComponent<T>();

    static void Journal(string name, Journal book, Profile profile, Action<JournalView> act, Func<string, bool> open = null)
    {
        var view = Make<JournalView>("Journal");
        view.Bind(db); view.Open(book, open, profile);
        act(view);
        Shoot(view.gameObject, "journal-" + name);
    }

    static void Goals(string name, Profile profile, Journal book)
    {
        var view = Make<GoalsView>("Goals");
        view.Bind(db); view.Open(profile, book);
        Shoot(view.gameObject, "goals-" + name);
    }

    static void Toast()
    {
        var toast = Make<GoalToast>("GoalToast");
        var goal = db.Goals.OrderByDescending(g => Wording.GoalText(g).Length).First();
        toast.Add(new[] { new GoalReward { Goal = goal, Item = Longest(goal) } }, db);
        var update = typeof(GoalToast).GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
        update.Invoke(toast, null);                                                                       // takes the goal off the queue
        typeof(GoalToast).GetField("age", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(toast, 1f);
        update.Invoke(toast, null);                                                                       // fully down
        Shoot(toast.gameObject, "goal-toast");
    }

    static void Shoot(GameObject go, string name)
    {
        try
        {
            foreach (var l in go.GetComponentsInChildren<Label>()) if (!string.IsNullOrEmpty(l.Key)) l.SetKey(l.Key);       // OnEnable's work: edit mode has none
            foreach (var p in go.GetComponentsInChildren<KitPart>()) p.Layout();
            foreach (var f in go.GetComponentsInChildren<KitFit>()) f.Fit();       // LateUpdate's work
            DOTween.CompleteAll();
            ViewCapture.Save(ViewCapture.RenderAsShown(go), Path.Combine(Dir, name + "." + Loc.Code + ".png"));
        }
        finally { Object.DestroyImmediate(go); }
    }

    /// <summary>Every chapter in its list and open, every material's page and every goal with each reward it can give: logs what runs out of its place.</summary>
    static void CheckFit(Journal book, Profile profile)
    {
        var view = Make<JournalView>("Journal");
        view.Bind(db); view.Open(book, null, profile);
        int right = 594;
        void Check(Label l, int limit, string what)
        {
            if (l.Text == "" || !l.gameObject.activeInHierarchy) return;
            float end = l.transform.position.x + Px.W / 2f + l.Width;
            if (end > limit) Debug.LogWarning("JournalShots [" + Loc.Code + "] too long by " + (end - limit) + ": " + what + " '" + l.Text + "'");
        }
        foreach (var id in JournalPages.Materials(db))
        {
            view.ShowMaterial(id);
            Check(view.Title, right, id);
            foreach (var row in view.Rows.Where(r => r.gameObject.activeSelf)) { Check(row.result, right, id); Check(row.heat, right, id); if (row.result.Text == "" && row.hint.Text == "") Debug.Log("JournalShots: no room for the name, page " + id + ", " + string.Join("+", row.cells.Where(c => c.gameObject.activeSelf).Select(c => c.icon.name))); }
        }
        Object.DestroyImmediate(view.gameObject);

        var goals = Make<GoalsView>("Goals");
        goals.Bind(db);
        foreach (bool done in new[] { false, true })
        {
            goals.Open(done ? profile : new Profile(), book);
            foreach (var row in goals.GetComponentsInChildren<GoalRow>())
            {
                float end = row.text.transform.position.x + row.text.Width;
                float next = done ? row.reward.transform.position.x - row.reward.Width : row.GetComponentInChildren<KitChip>().transform.position.x;
                if (end + 2 > next) Debug.LogWarning("JournalShots [" + Loc.Code + "] goal line overlaps by " + (end + 2 - next) + ": " + row.text.Text + " | " + row.reward.Text);
            }
        }
        Object.DestroyImmediate(goals.gameObject);
    }
}
