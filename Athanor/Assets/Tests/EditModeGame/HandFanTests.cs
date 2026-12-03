using System.Reflection;
using Athanor.EditorShared;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>B34: in a hand too wide to lay side by side, a card's lettering never leaves its own card for the card before it.</summary>
    public class HandFanTests
    {
        const string BenchPrefab = "Assets/Prefabs/Views/Bench.prefab";
        const BindingFlags NonPublic = BindingFlags.Instance | BindingFlags.NonPublic;

        static T Field<T>(object owner, string name) => (T)owner.GetType().GetField(name, NonPublic).GetValue(owner);

        [TearDown]
        public void English() => Loc.Set(Loc.English);

        [Test]
        public void Refresh_WideHand_EveryCardsLetteringStartsInsideItsOwnCard(
            [Values(6, 7, 8)] int handSize, [Values(Loc.English, Loc.Vietnamese)] string lang)
        {
            Loc.Set(lang);
            var f = new PrefabFixture(BenchPrefab);
            try
            {
                var db = new ContentDb(ContentAssets.Data());
                var run = new RunState(db, new Journal(), 5);
                typeof(RunState).GetField("handDelta", NonPublic).SetValue(run, handSize - run.HandSize);
                typeof(RunState).GetMethod("FillHand", NonPublic).Invoke(run, null);
                var view = f.Get<BenchView>();
                view.Bind(db, TestFx.Make(f.Root.transform));
                view.Bind(run, new Journal());

                view.Refresh();

                var cards = f.Root.GetComponentsInChildren<CardView>(true);
                Assert.AreEqual(handSize, cards.Length);
                foreach (var card in cards)
                {
                    float inside = card.home.x - CardView.W / 2f + CardView.TextInset;
                    foreach (var name in new[] { "line1", "line2", "kind" })
                    {
                        var label = Field<Label>(card, name);
                        if (!label.gameObject.activeInHierarchy) continue;
                        label.main.ForceMeshUpdate();
                        float left = label.main.transform.position.x + label.main.textBounds.min.x;
                        Assert.GreaterOrEqual(left, inside - 0.5f, card.id + " " + name + " \"" + label.Text + "\" in a hand of " + handSize + " (" + lang + ")");
                    }
                }
            }
            finally { f.Destroy(); }
        }
    }
}
