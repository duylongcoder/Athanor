using System.Linq;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>Release 1 (owner 2026-11-28): Common 1, Uncommon 2, Rare 3, Epic 4, Legendary 5, Mythic 6 stars; none for a starter or the WorldSeed.</summary>
    public class RarityStarsTests
    {
        const string CardPrefab = "Assets/Prefabs/Parts/Card.prefab";
        static readonly string[] Prefabs =
        {
            CardPrefab, "Assets/Prefabs/Views/Bench.prefab", "Assets/Prefabs/Views/Journal.prefab", "Assets/Prefabs/Views/CatalystChoice.prefab",
        };

        static float Hue(Color c) { Color.RGBToHSV(c, out var h, out _, out _); return h * 360f; }
        static float Sat(Color c) { Color.RGBToHSV(c, out _, out var s, out _); return s; }

        [Test]
        public void Count_ByRarityRank_IsOneToSix_AndNoneForWorldSeed()
        {
            var want = new[] { 1, 2, 3, 4, 5, 6 };
            for (int i = 0; i < want.Length; i++) Assert.AreEqual(want[i], RarityStars.Count(Rarities.All[i]), Rarities.All[i]);
            Assert.AreEqual(0, RarityStars.Count(Rarities.WorldSeed));
            Assert.AreEqual(6, RarityStars.Max);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void Colours_EpicLegendaryMythic_AreInTheirHueFamily_AndApart(bool text)
        {
            Color C(string r) => text ? Wording.RarityColor(r) : Wording.RarityTone(r);
            Color e = C(Rarities.Epic), l = C(Rarities.Legendary), m = C(Rarities.Mythic);
            Assert.That(e.b, Is.GreaterThan(e.r).And.GreaterThan(e.g), "purple: blue leads"); Assert.That(e.r, Is.GreaterThan(e.g), "purple: red above green");
            Assert.That(Hue(e), Is.InRange(255f, 290f));
            Assert.That(Hue(l), Is.InRange(22f, 45f), "gold-orange"); Assert.That(l.r, Is.GreaterThan(l.g).And.GreaterThan(l.b)); Assert.That(l.g, Is.GreaterThan(l.b));
            Assert.That(m.r, Is.GreaterThan(m.g * 2f).And.GreaterThan(m.b * 2f), "red: green and blue low"); Assert.That(Hue(m), Is.LessThan(12f).Or.GreaterThan(348f));
            Assert.That(Sat(m), Is.GreaterThan(0.6f));
            foreach (var (a, b) in new[] { (e, l), (e, m), (l, m), (C(Rarities.Rare), e), (C(Rarities.Uncommon), l) })
                Assert.That(Mathf.Min(Mathf.Abs(Hue(a) - Hue(b)), 360f - Mathf.Abs(Hue(a) - Hue(b))), Is.GreaterThan(25f), "apart in hue");
        }

        [Test]
        public void BandTitles_OnParchment_KeepThreeToOne()
        {
            Color ink = new Color32(200, 172, 116, 255);
            float Lum(Color c) { float F(float v) => v <= 0.03928f ? v / 12.92f : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f); return 0.2126f * F(c.r) + 0.7152f * F(c.g) + 0.0722f * F(c.b); }
            foreach (var r in new[] { Rarities.Epic, Rarities.Legendary, Rarities.Mythic })
            {
                float a = Lum(Wording.RarityTone(r)), b = Lum(ink);
                Assert.That((Mathf.Max(a, b) + 0.05f) / (Mathf.Min(a, b) + 0.05f), Is.GreaterThanOrEqualTo(3f), r);
            }
        }

        static int Lit(CardView card)
        {
            var fill = new SerializedObject(card).FindProperty("stars.fill");
            return Enumerable.Range(0, fill.arraySize).Count(i => ((SpriteRenderer)fill.GetArrayElementAtIndex(i).objectReferenceValue).enabled);
        }

        [Test]
        public void Card_ShowsStarsByRarity_AndNoneForStarterOrWorldSeed()
        {
            var db = new ContentDb(ContentAssets.Data());
            using var f = new PrefabFixture(CardPrefab);
            var card = f.Get<CardView>();
            for (int rank = 0; rank <= 5; rank++)
            {
                var m = db.Materials.First(x => !x.starter && Rarities.RarityOf(x) == Rarities.All[rank]);
                card.Show(m, 0);
                Assert.AreEqual(rank + 1, Lit(card), Rarities.All[rank]);
            }
            card.Show(db.Materials.First(x => x.starter), 0); Assert.AreEqual(0, Lit(card), "starter");
            card.Show(db.Materials.First(x => Rarities.RarityOf(x) == Rarities.WorldSeed), 0); Assert.AreEqual(0, Lit(card), "WorldSeed");
        }

        [Test]
        public void EveryStarRow_InThePrefabs_HasASlotForEveryStar()
        {
            foreach (var path in Prefabs)
            {
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    int rows = 0;
                    foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
                    {
                        if (mb == null) continue;
                        var it = new SerializedObject(mb).GetIterator();
                        while (it.NextVisible(true))
                        {
                            if (it.propertyType != SerializedPropertyType.Generic || it.isArray) continue;
                            var fill = it.FindPropertyRelative("fill"); var edge = it.FindPropertyRelative("edge");
                            if (fill == null || edge == null || it.FindPropertyRelative("root") == null) continue;
                            rows++;
                            Assert.AreEqual(RarityStars.Max, fill.arraySize, path + " " + it.propertyPath + " fill");
                            Assert.AreEqual(RarityStars.Max * 4, edge.arraySize, path + " " + it.propertyPath + " edge");
                            for (int i = 0; i < fill.arraySize; i++) Assert.IsNotNull(fill.GetArrayElementAtIndex(i).objectReferenceValue, it.propertyPath + " fill " + i);
                            for (int i = 0; i < edge.arraySize; i++) Assert.IsNotNull(edge.GetArrayElementAtIndex(i).objectReferenceValue, it.propertyPath + " edge " + i);
                        }
                    }
                    Assert.Greater(rows, 0, path);
                }
                finally { PrefabUtility.UnloadPrefabContents(root); }
            }
        }
    }
}
