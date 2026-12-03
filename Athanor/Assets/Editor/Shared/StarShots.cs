using System.IO;
using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Draws one card per rarity, and a Mythic tooltip, to production/qa/evidence/release1-stars/ (camera renders, 2x; not golden files),
/// and logs how far each star row reaches against what sits beside it. Batch: -executeMethod StarShots.Run
/// </summary>
public static class StarShots
{
    static string Dir => Path.Combine(Directory.GetParent(Directory.GetParent(Application.dataPath).FullName).FullName, "production", "qa", "evidence", "release1-stars");

    static Texture2D Crop(Texture2D t, int x, int yTop, int w, int h, int k)
    {
        var o = new Texture2D(w * k, h * k, TextureFormat.RGBA32, false);
        for (int y = 0; y < h * k; y++) for (int xx = 0; xx < w * k; xx++) o.SetPixel(xx, h * k - 1 - y, t.GetPixel(x + xx / k, Px.H - 1 - (yTop + y / k)));
        o.Apply(); return o;
    }

    [MenuItem("Athanor/Fix/Write Rarity Star Shots")]
    public static void Run()
    {
        EditorGlobals.Inject();
        var db = new ContentDb(ContentAssets.Data());
        var parent = new GameObject("star shots");
        try
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Parts/Card.prefab");
            var made = new[] { "Common", "Uncommon", "Rare", "Epic", "Legendary", "Mythic" };
            for (int i = 0; i < 6; i++)
            {
                var m = db.Materials.First(x => !x.starter && Rarities.RarityOf(x) == made[i]);
                var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent.transform);
                go.transform.position = new Vector3(-250 + i * 100, 0, 0);
                var card = go.GetComponent<CardView>(); card.Show(m, 100); card.Fan(74, 130); card.home = card.transform.position; card.Tick(0.016f);
                Debug.Log("StarShots card " + made[i] + " = " + m.id + " stars " + RarityStars.Count(made[i]));
            }
            var tex = ViewCapture.RenderAsShown(parent);
            ViewCapture.Save(Crop(tex, 0, 110, 640, 140, 2), Path.Combine(Dir, "cards-6-rarities.2x.png"));
            Debug.Log("StarShots star row is " + RarityStars.WidthOf(6) + " px wide, a card is " + CardView.W + " px");
        }
        finally { Object.DestroyImmediate(parent); }

        var bench = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Views/Bench.prefab"));
        try
        {
            var tip = bench.GetComponentInChildren<Tooltip>(true);
            tip.Bind();
            tip.Show("Heading name", "A line of tooltip text that wraps onto a second line here.", Vector2.zero, 20, "Mythic");
            foreach (var lang in new[] { Loc.English, Loc.Vietnamese })
            {
                Loc.Set(lang);
                tip.Show("Heading name", "A line of tooltip text that wraps onto a second line here.", Vector2.zero, 20, "Mythic");
                var tex = ViewCapture.RenderAsShown(tip.gameObject);
                ViewCapture.Save(Crop(tex, 200, 100, 240, 160, 2), Path.Combine(Dir, "tooltip-mythic." + lang + ".2x.png"));
            }
            Loc.Set(Loc.English);
        }
        finally { Object.DestroyImmediate(bench); }
    }
}
