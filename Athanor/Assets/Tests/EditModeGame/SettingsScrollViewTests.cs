using System.Reflection;
using Athanor.Game;
using Athanor.Gameplay;
using NUnit.Framework;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>The Settings dialog as a scroll view (design/ux/settings-scroll.md): rows in order, placed on the pitch, clipped hits, a drag that never changes a value.</summary>
    public class SettingsScrollViewTests
    {
        PrefabFixture f; TitleView v; Settings s;

        [SetUp] public void Open()
        {
            Sfx.ResetStatics(); Haptics.ForceSupported = false;
            f = new PrefabFixture("Assets/Prefabs/Views/Title.prefab");
            s = new Settings { sfx = 7, music = 5 };
            v = f.Get<TitleView>(); v.Bind(s, TestFx.Make(f.Root.transform));
            f.Root.SetActive(true);
            f.Root.transform.Find("Button ui.title.settings").GetComponent<Clickable>().onClick();
        }

        [TearDown] public void Close() { f.Destroy(); Sfx.ResetStatics(); Haptics.ForceSupported = null; }

        Clickable Hit(string row) => f.Root.transform.Find("Settings/Rows/" + row).GetChild(2).GetComponent<Clickable>();
        Clickable LangHit => Hit("cell language");
        int RowCount => 5 + (Dev.Available ? 1 : 0);                 // Language, Sound effects, Music, Camera sway, Effects (+ Dev mode here in the editor)

        [Test]
        public void OnOpen_ScrollIsZero_AndTheFirstThreeRowsSitOnThePitch()
        {
            Assert.AreEqual(0, v.Scroll);
            Assert.AreEqual(Px.Mid(300, 129, 150, 26), LangHit.transform.position);
            Assert.AreEqual(Px.Mid(300, 157, 150, 26), Hit("cell sfx").transform.position);
            Assert.AreEqual(Px.Mid(300, 185, 150, 26), Hit("cell music").transform.position);
            Assert.IsFalse(Hit("cell sway").enabled, "the fourth row is wholly below the viewport: no hit");
        }

        [Test]
        public void ScrollTo_ClampsToTwentyEightPerRowPastThree_AndMovesTheRows()
        {
            v.ScrollTo(500); Assert.AreEqual(28 * (RowCount - 3), v.Scroll);
            v.ScrollTo(-5); Assert.AreEqual(0, v.Scroll);
            v.ScrollTo(28);
            Assert.AreEqual(Px.Mid(300, 129, 150, 26), Hit("cell sfx").transform.position, "Sound effects is where Language was");
            Assert.IsFalse(LangHit.enabled, "scrolled wholly above");
            Assert.IsTrue(Hit("cell sway").enabled);
        }

        [Test]
        public void PartlyVisibleRow_Hit_ClippedToTheViewport()
        {
            v.ScrollTo(14);                                                    // sway row top 129 + 84 - 14 = 199: 14 px inside the viewport (bottom 213)
            var h = Hit("cell sway");
            Assert.IsTrue(h.enabled); Assert.AreEqual(14f, h.size.y); Assert.AreEqual(Px.Mid(300, 199, 150, 14), h.transform.position);
        }

        [Test]
        public void VolumeRow_StepsOnATap_AndShowsNumberAndPips()
        {
            Hit("cell sfx").onClick();
            Assert.AreEqual(8, s.sfx);
            var pips = f.Root.transform.Find("Settings/Rows");
            int gold = 0;
            foreach (var sr in pips.GetComponentsInChildren<SpriteRenderer>(true)) if (sr.name.StartsWith("pip sfx") && sr.color == Art.Palette.gold) gold++;
            Assert.AreEqual(8, gold, "pips 0..level-1 are gold");
            Assert.AreEqual("8", f.Root.transform.Find("Settings/Rows/text sfx number").GetComponent<Label>().Text);
        }

        [Test]
        public void Drag_OnARow_ChangesNoValue()
        {
            var drag = (ScrollDrag)typeof(TitleView).GetField("drag", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(v);
            string lang = s.language;
            drag.Press(375, 170, 0); drag.Move(375, 165, 4, 56, 0); drag.Release();
            Hit("cell sfx").onClick(); Hit("cell music").onClick(); LangHit.onClick();
            Assert.AreEqual(7, s.sfx); Assert.AreEqual(5, s.music); Assert.AreEqual(lang, s.language);
            drag.Press(375, 170, 0); drag.Move(375, 167, 4, 56, 0);              // 3 px: a tap
            Hit("cell sfx").onClick(); Assert.AreEqual(8, s.sfx);
        }

        [Test]
        public void EffectsRow_Tap_TurnsTheEffectsOffAndBackOn_AndSitsUnderCameraSway()
        {
            // Arrange
            var fx = Hit("cell effects");
            // Act
            fx.onClick();
            bool afterOne = s.effects;
            fx.onClick();
            v.ScrollTo(500);                                                   // the last three rows: Camera sway and Effects both whole
            // Assert
            Assert.IsFalse(afterOne);
            Assert.IsTrue(s.effects);
            Assert.AreEqual(Hit("cell sway").transform.position.y - 28, fx.transform.position.y, 1e-4f, "the row under Camera sway, one pitch down");
        }

        [Test]
        public void ScrollBar_ShowsOnlyWhenTheRowsOverflow_AndTheThumbFollows()
        {
            var thumb = f.Root.transform.Find("Settings/bar thumb");
            Assert.IsTrue(thumb.gameObject.activeSelf);
            int n = RowCount, h = Mathf.Max(8, Mathf.RoundToInt(82f * 86 / (28 * n + 2)));
            Assert.AreEqual(h / 4f, thumb.localScale.y, 1e-4f);
            Assert.AreEqual(Px.Mid(455, 129, 3, h), thumb.position, "at the top of the track");
        }
    }
}
