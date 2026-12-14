using Athanor.Gameplay;
using NUnit.Framework;

namespace Athanor.Tests
{
    public class SettingsTests
    {
        [Test]
        public void Settings_AmbienceShakeAndLessFlash_SurviveRoundTrip()
        {
            var back = Settings.FromJson(new Settings { ambience = 3, shake = false, lessFlash = true }.ToJson());
            Assert.AreEqual(3, back.ambience); Assert.IsFalse(back.shake); Assert.IsTrue(back.lessFlash);
            var old = Settings.FromJson("{\"version\":1,\"music\":5}");
            Assert.AreEqual(6, old.ambience); Assert.IsTrue(old.shake); Assert.IsFalse(old.lessFlash);
        }

        [Test]
        public void New_NoArguments_HasDefaultValues()
        {
            var s = new Settings();
            Assert.AreEqual(1, s.version);
            Assert.AreEqual(7, s.music);
            Assert.AreEqual(8, s.sfx);
            Assert.IsTrue(s.haptics);
            Assert.AreEqual("", s.language);
        }

        [Test]
        public void New_NoArguments_SwayIsOn()
        {
            Assert.IsTrue(new Settings().sway);
        }

        [Test]
        public void ToJson_ThenFromJson_RoundTripsSwayOff()
        {
            var back = Settings.FromJson(new Settings { sway = false }.ToJson());
            Assert.IsFalse(back.sway);
            Assert.IsTrue(Settings.FromJson(new Settings { sway = true }.ToJson()).sway);
        }

        [Test]
        public void Effects_OnByDefault_RoundTripsOffAndOldSavesKeepThemOn()
        {
            // Arrange
            var off = new Settings { effects = false };
            // Act
            var back = Settings.FromJson(off.ToJson());
            var old = Settings.FromJson("{\"version\":1,\"music\":5,\"sway\":false}");
            // Assert
            Assert.IsTrue(new Settings().effects);
            Assert.IsFalse(back.effects);
            Assert.IsTrue(old.effects, "a save from before the switch keeps the effects on");
            Assert.IsFalse(old.sway);
        }

        [Test]
        public void FromJson_EffectsAsNumber_IsUnreadable_GivesDefaults()
        {
            // Act
            var s = Settings.FromJson("{\"effects\":0,\"music\":3}");
            // Assert
            Assert.IsTrue(s.effects);
            Assert.AreEqual(7, s.music);
        }

        [Test]
        public void DevMode_IsOffByDefault_AndRoundTrips()
        {
            Assert.IsFalse(new Settings().devMode);
            Assert.IsTrue(Settings.FromJson(new Settings { devMode = true }.ToJson()).devMode);
            Assert.IsFalse(Settings.FromJson("{\"version\":1,\"music\":5}").devMode);   // old saves
        }

        [Test]
        public void FromJson_DevModeAsNumber_IsUnreadable_GivesDefaults()
        {
            Assert.IsFalse(Settings.FromJson("{\"devMode\":1,\"music\":3}").devMode);
            Assert.AreEqual(7, Settings.FromJson("{\"devMode\":1,\"music\":3}").music);
        }

        [Test]
        public void FromJson_OldSettingsWithoutSway_KeepsSwayOn()
        {
            var back = Settings.FromJson("{\"version\":1,\"music\":5,\"sfx\":5,\"haptics\":false,\"language\":\"en\"}");
            Assert.IsTrue(back.sway);
            Assert.IsFalse(back.haptics);
        }

        [Test]
        public void FromJson_SwayAsNumber_GivesDefaults()
        {
            Assert.IsTrue(Settings.FromJson("{\"sway\": 0}").sway);
        }

        [Test]
        public void ToJson_ThenFromJson_RoundTripsValues()
        {
            var s = new Settings { music = 3, sfx = 0, haptics = false, language = "vi" };
            var back = Settings.FromJson(s.ToJson());
            Assert.AreEqual(1, back.version);
            Assert.AreEqual(3, back.music);
            Assert.AreEqual(0, back.sfx);
            Assert.IsFalse(back.haptics);
            Assert.AreEqual("vi", back.language);
        }

        [Test]
        public void FromJson_JsonUtilityAndSystemTextJsonShape_ReadsFields()
        {
            var back = Settings.FromJson("{ \"version\": 1, \"music\": 4, \"sfx\": 9,\n \"haptics\": false, \"language\": \"en\" }");
            Assert.AreEqual(4, back.music);
            Assert.AreEqual(9, back.sfx);
            Assert.IsFalse(back.haptics);
            Assert.AreEqual("en", back.language);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("not json")]
        [TestCase("{\"music\": ")]
        [TestCase("[1,2,3]")]
        [TestCase("{\"music\": \"loud\"}")]
        public void FromJson_BrokenJson_GivesDefaults(string json)
        {
            var s = Settings.FromJson(json);
            Assert.AreEqual(7, s.music);
            Assert.AreEqual(8, s.sfx);
            Assert.IsTrue(s.haptics);
            Assert.AreEqual("", s.language);
        }

        [Test]
        public void FromJson_MissingFields_KeepDefaults()
        {
            var s = Settings.FromJson("{\"music\": 2}");
            Assert.AreEqual(2, s.music);
            Assert.AreEqual(8, s.sfx);
            Assert.IsTrue(s.haptics);
        }

        [Test]
        public void FromJson_OutOfRangeValues_ClampsVolumesAndLanguage()
        {
            var s = Settings.FromJson("{\"music\": 99, \"sfx\": -4, \"language\": \"fr\"}");
            Assert.AreEqual(10, s.music);
            Assert.AreEqual(0, s.sfx);
            Assert.AreEqual("", s.language);

            var t = new Settings { music = 50, sfx = -1, language = "xx" };
            t.Clamp();
            Assert.AreEqual(10, t.music);
            Assert.AreEqual(0, t.sfx);
            Assert.AreEqual("", t.language);
        }

        [Test]
        public void RoundTrip_LanguageWithEscapes_Survives()
        {
            var s = Settings.FromJson("{\"language\": \"v\\u0069\"}");
            Assert.AreEqual("vi", s.language);
        }
    }
}
