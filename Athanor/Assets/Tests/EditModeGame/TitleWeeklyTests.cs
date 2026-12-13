using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    /// <summary>The run of the week is a note on the title's wall, and the line at the foot names the level and the deepest depth.</summary>
    public class TitleWeeklyTests
    {
        PrefabFixture f; TitleView view;

        [SetUp] public void Open()
        {
            f = new PrefabFixture("Assets/Prefabs/Views/Title.prefab");
            view = f.Get<TitleView>();
            view.Bind(new Settings(), TestFx.Make(f.Root.transform));
            view.Open(0, 0, 0, 0);
        }

        [TearDown] public void Close() { f.Destroy(); Loc.Set(Loc.English); }

        string Foot => f.Root.transform.Find("Footer/Progress").GetComponent<Label>().Text;

        [Test]
        public void WeeklyNote_Play_IsItsOwnAnswer_NotBegin()
        {
            view.ShowWeekly(true);
            f.Root.transform.Find("Weekly Note/Play").GetComponent<Clickable>().onClick();
            Assert.IsTrue(view.WeeklyPressed); Assert.IsFalse(view.BeginPressed);
            view.Open(0, 0, 0, 0);
            Assert.IsFalse(view.WeeklyPressed, "a new title forgets it");
        }

        [Test]
        public void WeeklyNote_NotOffered_IsNotOnTheWall()
        {
            view.ShowWeekly(false);
            Assert.IsFalse(f.Root.transform.Find("Weekly Note").gameObject.activeSelf);
        }

        [Test]
        public void Foot_SaysNothingToANewPlayer_ThenTheLevel_ThenTheDeepestDepthInTodaysLanguage()
        {
            Assert.AreEqual("", Foot);
            view.Progress(12, 80, 4, 22, 5);
            Assert.AreEqual(Loc.T("ui.title.level", ("level", 5)), Foot);
            view.Progress(12, 80, 4, 22, 5, 12, () => Loc.Vi ? "Cửa Tro" : "The Ash Door");
            StringAssert.Contains("The Ash Door", Foot);
            Loc.Set(Loc.Vietnamese);
            Assert.AreEqual(Loc.T("ui.title.progress", ("level", 5), ("n", 12), ("name", "Cửa Tro")), Foot);
        }
    }
}
