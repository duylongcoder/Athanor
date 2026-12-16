using System;
using System.Runtime.InteropServices;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// Keeps the journal and the profile between sessions in PlayerPrefs; a web build also keeps them in localStorage and reads
    /// that first, because PlayerPrefs' IndexedDB path hashes the page URL and itch.io gives every upload a new one.
    /// </summary>
    public static class Save
    {
        public const string Key = "athanor.journal.v1", IntroKey = "athanor.intro.v1", ProfileKey = "athanor.profile.v1",
            TutorialKey = "athanor.tutorial.v1", SettingsKey = "athanor.settings.v1", WeekKey = "athanor.week.v1";     // a PlayerPrefs name, not a secret (gitleaks generic-api-key false positive) gitleaks:allow

        /// <summary>The saved journal; an empty one when nothing is saved or what is saved cannot be read.</summary>
        public static Journal LoadJournal()
        {
            try
            {
                var text = Get(Key);
                return string.IsNullOrEmpty(text) ? new Journal() : Journal.FromData(JsonUtility.FromJson<JournalData>(text));
            }
            catch (Exception e) { Debug.LogWarning("[save] journal unreadable, starting empty: " + e.Message); return new Journal(); }
        }

        public static void StoreJournal(Journal journal)
        {
            Set(Key, JsonUtility.ToJson(journal.ToData()));
        }

        /// <summary>
        /// The saved profile (stats, goals done, items won); a new one with a reward seed of its own when nothing
        /// is saved or what is saved cannot be read. Anything the content no longer has is dropped.
        /// </summary>
        public static Profile LoadProfile(ContentDb db)
        {
            int seed = FreshSeed();
            try
            {
                var text = Get(ProfileKey);
                return string.IsNullOrEmpty(text) ? new Profile(seed) : Profile.FromData(JsonUtility.FromJson<ProfileData>(text), db, seed);
            }
            catch (Exception e) { Debug.LogWarning("[save] profile unreadable, starting fresh: " + e.Message); return new Profile(seed); }
        }

        public static void StoreProfile(Profile profile)
        {
            Set(ProfileKey, JsonUtility.ToJson(profile.ToData()));
        }

        /// <summary>Forgets goals, unlocks and stats. The journal is kept.</summary>
        public static void ResetProfile()
        {
            Delete(ProfileKey);
        }

        /// <summary>The saved settings; defaults when nothing is saved or what is saved cannot be read (Settings.FromJson never throws).</summary>
        public static Settings LoadSettings()
        {
            return Settings.FromJson(Get(SettingsKey));
        }

        public static void StoreSettings(Settings settings)
        {
            Set(SettingsKey, settings.ToJson());
        }

        /// <summary>Forgets a key in every store (SaveManager's erase).</summary>
        public static void Delete(string key)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            AthanorStoreDelete(key);
#endif
            PlayerPrefs.DeleteKey(key);
            PlayerPrefs.Save();
        }

        static string Get(string key)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            var local = AthanorStoreGet(key);
            if (local != null) return local;
#endif
            return PlayerPrefs.GetString(key, "");     // also picks up a save written before localStorage was used
        }

        static void Set(string key, string value)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            AthanorStoreSet(key, value);
#endif
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
        }

        static int GetInt(string key, int fallback)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (int.TryParse(AthanorStoreGet(key), out int local)) return local;
#endif
            return PlayerPrefs.GetInt(key, fallback);
        }

        static void Set(string key, int value)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            AthanorStoreSet(key, value.ToString());
#endif
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
        }

#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")] static extern string AthanorStoreGet(string key);
        [DllImport("__Internal")] static extern void AthanorStoreSet(string key, string value);
        [DllImport("__Internal")] static extern void AthanorStoreDelete(string key);
#endif

        static int FreshSeed()
        {
            int seed = Environment.TickCount ^ (int)(DateTime.UtcNow.Ticks & 0x7fffffff);
            return seed == 0 ? 1 : seed;
        }

        /// <summary>The week (WeeklyRun.WeekOf) the run of the week was last offered; int.MinValue when never.</summary>
        public static int WeekAsked
        {
            get => GetInt(WeekKey, int.MinValue);
            set => Set(WeekKey, value);
        }

        public static bool IntroSeen => GetInt(IntroKey, 0) == 1;
        public static void SetIntroSeen(bool v) => Set(IntroKey, v ? 1 : 0);

        /// <summary>The tutorial was played to its end (or skipped). See TutorialGate.ShouldRun.</summary>
        public static bool TutorialDone => GetInt(TutorialKey, 0) == 1;
        public static void SetTutorialDone(bool v) => Set(TutorialKey, v ? 1 : 0);
    }
}
