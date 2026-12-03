using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Athanor.Game;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Athanor.EditorShared
{
    /// <summary>
    /// Bakes the sound library: WAV import settings, then the cue table (tools/sound/cues.json) into the SfxPlayer and the track tables
    /// (tools/sound/tracks.json) into the two LoopPlayers and the SoundDirector (with its AmbienceSpots), all on the GameManager object of Main.unity.
    /// </summary>
    public static class SfxLibraryBuilder
    {
        const string Scene = "Assets/Scenes/Main.unity", SfxDir = "Assets/Audio/Sfx";

        [Serializable] class CueRow { public string id; public int prio; public float minGap, jitter, volume; }
        [Serializable] class CueFile { public CueRow[] cues; }
        [Serializable] class TrackRow { public string id, kind; public bool loop; }
        [Serializable] class TrackFile { public TrackRow[] tracks; }
        const string MusicDir = "Assets/Audio/Music", BedDir = "Assets/Audio/Ambience";

        // Vorbis quality (percent) and sample rate (Hz) per group: set by the WebGL audio size budget, docs/ATHANOR.md § 4 (SFX 250 KB, beds 220 KB, music 520 KB).
        const int SfxQuality = 1, MusicQuality = 1, BedQuality = 1;
        const float SfxRate = 22050f, MusicRate = 16000f, BedRate = 11025f;

        /// <summary>Menu entry and batch method (<c>-executeMethod Athanor.EditorShared.SfxLibraryBuilder.Build</c>). Set ATHANOR_SCENE_BEFORE to a copy of Main.unity to take the camera rects from it.</summary>
        [MenuItem("Athanor/Audio/Build Sound Library")]
        public static void Build()
        {
            AssetDatabase.Refresh();
            string tools = Path.Combine(Path.GetDirectoryName(Application.dataPath), "..", "tools/sound");
            string sceneFile = Path.Combine(Path.GetDirectoryName(Application.dataPath), Scene);
            string before = File.ReadAllText(Environment.GetEnvironmentVariable("ATHANOR_SCENE_BEFORE") ?? sceneFile);
            var rows = JsonUtility.FromJson<CueFile>(File.ReadAllText(Path.Combine(tools, "cues.json"))).cues;
            var table = new List<SfxCueData>();
            foreach (var id in Cue.All)
            {
                var r = rows.Single(x => x.id == id);
                string path = SfxDir + "/" + id + ".wav";
                var clip = Import(path, SfxQuality, SfxRate, false);
                table.Add(new SfxCueData { id = id, clip = clip, volume = r.volume, pitchJitter = r.jitter, minGap = r.minGap, priority = r.prio });
            }
            var scene = EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
            var host = UnityEngine.Object.FindFirstObjectByType<GameManager>(FindObjectsInactive.Include).gameObject;
            var player = Ensure<SfxPlayer>(host);
            SetField(player, "cues", table);

            var music = new List<LoopTrack>(); var bed = new List<LoopTrack>();
            foreach (var r in JsonUtility.FromJson<TrackFile>(File.ReadAllText(Path.Combine(tools, "tracks.json"))).tracks)
            {
                bool isBed = r.kind == "bed";
                var clip = Import((isBed ? BedDir : MusicDir) + "/" + r.id + ".wav", isBed ? BedQuality : MusicQuality, isBed ? BedRate : MusicRate, true);
                (isBed ? bed : music).Add(new LoopTrack { id = r.id, clip = clip, volume = 1f, loop = r.loop });
            }
            var loops = host.GetComponents<LoopPlayer>();
            while (loops.Length < 2) { host.AddComponent<LoopPlayer>(); loops = host.GetComponents<LoopPlayer>(); }
            SetTracks(loops[0], music); SetTracks(loops[1], bed);
            var director = Ensure<SoundDirector>(host);
            var dso = new SerializedObject(director);
            dso.FindProperty("music").objectReferenceValue = loops[0];
            dso.FindProperty("bed").objectReferenceValue = loops[1];
            dso.FindProperty("spots").objectReferenceValue = Ensure<AmbienceSpots>(host);   // its four rules are the component's field defaults
            dso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            KeepCameraRects(sceneFile, before);
            Debug.Log("[audio] " + table.Count + " cues, " + music.Count + " music, " + bed.Count + " bed tracks baked");
        }

        // A batch save rewrites the Pixel Perfect camera's viewport rect for the headless screen; put the rects of the scene as it was back.
        static void KeepCameraRects(string file, string before)
        {
            var rx = new System.Text.RegularExpressions.Regex(@"m_NormalizedViewPortRect:\n    serializedVersion: 2\n    x: .*\n    y: .*\n    width: .*\n    height: .*\n");
            var old = rx.Matches(before);
            string now = File.ReadAllText(file);
            if (rx.Matches(now).Count != old.Count) return;
            int i = 0;
            File.WriteAllText(file, rx.Replace(now, m => old[i++].Value));
        }

        /// <summary>Vorbis, mono; decompress on load up to 100 ms (never when <paramref name="alwaysCompressed"/>), compressed in memory above. <paramref name="rate"/> 0 keeps the file's rate.</summary>
        public static AudioClip Import(string path, int quality, float rate, bool alwaysCompressed)
        {
            var imp = (AudioImporter)AssetImporter.GetAtPath(path);
            if (imp == null) throw new FileNotFoundException(path);
            AssetDatabase.ImportAsset(path);
            float length = AssetDatabase.LoadAssetAtPath<AudioClip>(path).length;
            var s = new AudioImporterSampleSettings
            {
                loadType = !alwaysCompressed && length <= 0.1f ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory,
                compressionFormat = AudioCompressionFormat.Vorbis,
                quality = quality / 100f,
                sampleRateSetting = rate > 0 ? AudioSampleRateSetting.OverrideSampleRate : AudioSampleRateSetting.PreserveSampleRate,
                sampleRateOverride = (uint)rate,
            };
            imp.forceToMono = true;
            imp.loadInBackground = false;
            imp.defaultSampleSettings = s;
            imp.SetOverrideSampleSettings("WebGL", s);
            imp.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }

        static void SetTracks(Component c, List<LoopTrack> list)
        {
            var arr = new SerializedObject(c).FindProperty("tracks");
            arr.arraySize = list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                var e = arr.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("id").stringValue = list[i].id;
                e.FindPropertyRelative("clip").objectReferenceValue = list[i].clip;
                e.FindPropertyRelative("volume").floatValue = list[i].volume;
                e.FindPropertyRelative("loop").boolValue = list[i].loop;
            }
            arr.serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        static T Ensure<T>(GameObject host) where T : Component { if (!host.TryGetComponent(out T c)) c = host.AddComponent<T>(); return c; }

        static void SetField(Component c, string field, List<SfxCueData> table)
        {
            var so = new SerializedObject(c);
            var arr = so.FindProperty(field);
            arr.arraySize = table.Count;
            for (int i = 0; i < table.Count; i++)
            {
                var e = arr.GetArrayElementAtIndex(i);
                e.FindPropertyRelative("id").stringValue = table[i].id;
                e.FindPropertyRelative("clip").objectReferenceValue = table[i].clip;
                e.FindPropertyRelative("volume").floatValue = table[i].volume;
                e.FindPropertyRelative("pitchJitter").floatValue = table[i].pitchJitter;
                e.FindPropertyRelative("minGap").floatValue = table[i].minGap;
                e.FindPropertyRelative("priority").intValue = table[i].priority;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
