using System.Linq;
using System.Reflection;
using Athanor.Gameplay;
using Athanor.Game;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Athanor.Tests
{
    /// <summary>Ark Pixel in both languages: whole multiples of the native size, capitals where the old fonts drew them, no missing glyph.</summary>
    public class FontsTests
    {
        PrefabFixture fixture;

        [SetUp] public void Globals() => EditorGlobals.Inject();

        [TearDown] public void Restore()
        {
            fixture?.Destroy();
            Loc.Set(Loc.English);
        }

        [TestCase(FontKind.Title, 8, 12)]  [TestCase(FontKind.Title, 16, 12)] [TestCase(FontKind.Title, 32, 24)] [TestCase(FontKind.Title, 48, 36)]
        [TestCase(FontKind.Numeral, 32, 24)]
        [TestCase(FontKind.Body, 8, 10)]   [TestCase(FontKind.Body, 16, 10)]  [TestCase(FontKind.Body, 32, 20)]
        [TestCase(FontKind.Name, 16, 10)]  [TestCase(FontKind.Tiny, 8, 10)]   [TestCase(FontKind.Tiny, 16, 10)]
        [TestCase(FontKind.Logo, 16, 16)]  [TestCase(FontKind.Logo, 48, 48)]
        public void SizeFor_IsAWholeMultipleOfTheNativeSize(FontKind kind, int asked, int drawn)
        {
            foreach (var lang in new[] { Loc.English, Loc.Vietnamese }) { Loc.Set(lang); Assert.AreEqual(drawn, Fonts.SizeFor(kind, asked)); }
        }

        [TestCase(FontKind.Title, 16, -2)] [TestCase(FontKind.Title, 48, -6)] [TestCase(FontKind.Body, 16, 0)]
        [TestCase(FontKind.Name, 16, 1)]   [TestCase(FontKind.Tiny, 8, -4)]   [TestCase(FontKind.Logo, 48, 0)]
        public void Bias_KeepsCapitalsWhereTheOldFontsDrewThem(FontKind kind, int asked, int down) => Assert.AreEqual(down, Fonts.Bias(kind, asked));

        [TestCase("ArkPixel10")] [TestCase("ArkPixel12")]
        public void Atlas_HasEveryVietnameseLetterAndEveryCharacterOfBothFiles(string name)
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Fonts/" + name + ".asset");
            Assert.IsNotNull(font, "run Athanor > Build Fonts");
            string text = "àáâãèéêìíòóôõùúýăđĩũơưạảấầẩẫậắằẳẵặẹẻẽếềểễệỉịọỏốồổỗộớờởỡợụủứừửữựỳỵỷỹ";
            foreach (var code in new[] { "en", "vi" })
            {
                var file = Lang.Parse(Resources.Load<TextAsset>("lang/" + code).text);
                text += file.name + string.Concat(file.entries.Select(e => e.text));
            }
            // screens write capitals through Loc.Upper
            var missing = (text + Loc.Upper(text)).Where(c => c != '\n' && !font.HasCharacter(c, false)).Distinct().Select(c => c + " U+" + ((int)c).ToString("X4")).ToList();
            CollectionAssert.IsEmpty(missing, "bake them: Athanor > Build Fonts");
        }

        [Test]
        public void LanguageSwitch_WhileTheLabelIsHidden_ShowsTheNewWordsInTheSameFontAndSize()
        {
            fixture = new PrefabFixture("Assets/Prefabs/Views/RunOver.prefab");
            var label = fixture.Root.GetComponentsInChildren<UiButton>(true)[0].Text;
            label.SetKey("ui.runover.again");
            label.gameObject.SetActive(false);
            Loc.Set(Loc.Vietnamese);
            label.gameObject.SetActive(true);
            typeof(Label).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(label, null);   // Unity does not call it in Edit mode
            Assert.AreEqual("Xuống lần nữa", label.Text);
            Assert.AreSame(Art.Lib.head, label.main.font);
            Assert.AreEqual(12, label.main.fontSize);
            Assert.AreEqual(label.main.text, label.shadow.text);
            Assert.AreSame(label.main.font, label.shadow.font);
            Assert.AreEqual(label.main.fontSize, label.shadow.fontSize);
            typeof(Label).GetMethod("OnDisable", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(label, null);
        }
    }
}
