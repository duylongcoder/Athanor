using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>Bakes the pixel fonts into TextMeshPro bitmap font assets at their native size (crisp, point-filtered).</summary>
public static class FontBuilder
{
    const string Dir = "Assets/Art/Fonts/";

    /// <summary>Batch: unity run Athanor -- -executeMethod FontBuilder.BuildBatch -quit</summary>
    public static void BuildBatch() { Debug.Log(Build()); }

    [MenuItem("Athanor/Build Fonts")]
    public static string Build()
    {
        var log = new StringBuilder();
        var ascii = Enumerable.Range(' ', '~' - ' ' + 1).Select(c => (char)c).ToList();
        var all = TextSet(ascii);
        log.AppendLine(Bake("Alagard", 16, 256, 256, 0, ascii));       // the logo
        log.AppendLine(Bake("ArkPixel10", 10, 256, 256, 12, all));
        log.AppendLine(Bake("ArkPixel12", 12, 512, 256, 14, all));
        AssetDatabase.SaveAssets();
        return log.ToString();
    }

    /// <summary>Printable ASCII, the punctuation the texts use, all 134 Vietnamese letters, and every character of both language files in either case.</summary>
    static SortedSet<char> TextSet(IEnumerable<char> ascii)
    {
        const string letters = "àáâãèéêìíòóôõùúýăđĩũơưạảấầẩẫậắằẳẵặẹẻẽếềểễệỉịọỏốồổỗộớờởỡợụủứừửữựỳỵỷỹ";
        var set = new SortedSet<char>(ascii.Concat("’×…“”‘–—·•«»°" + letters + letters.ToUpperInvariant()));
        foreach (var lang in new[] { "vi", "en" })
        {
            var parsed = Athanor.Gameplay.Lang.Parse(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Resources/lang/" + lang + ".json").text);
            string text = (parsed.name ?? "") + string.Concat(parsed.entries.Select(e => e.text));
            // Screens write many strings in capitals (Loc.Upper), so bake the capitals too: Ộ is not in vi.json until it is uppercased.
            foreach (char c in text + text.ToUpperInvariant()) if (c >= ' ' && c != ' ') set.Add(c);
        }
        return set;
    }

    /// <summary>
    /// Bakes one font at its native size into a static atlas. lineHeight 0 keeps the font's own. An asset that exists is rewritten in
    /// place: the prefabs, the scene and their materials keep pointing at it.
    /// </summary>
    static string Bake(string file, int size, int atlasW, int atlasH, int lineHeight, IEnumerable<char> set)
    {
        var font = AssetDatabase.LoadAssetAtPath<Font>(Dir + file + ".ttf");
        if (font == null) return file + ": font not found";
        var asset = TMP_FontAsset.CreateFontAsset(font, size, 1, GlyphRenderMode.RASTER, atlasW, atlasH, AtlasPopulationMode.Dynamic, false);
        asset.TryAddCharacters(string.Concat(set), out string missing);
        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        if (lineHeight > 0) { var face = asset.faceInfo; face.lineHeight = lineHeight; asset.faceInfo = face; }
        asset.name = file;
        var tex = asset.atlasTextures[0]; var material = asset.material;
        tex.name = file + " Atlas"; tex.filterMode = FilterMode.Point;
        material.name = file + " Material";

        string path = Dir + file + ".asset";
        var old = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (old == null)
        {
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.AddObjectToAsset(tex, asset);
            AssetDatabase.AddObjectToAsset(material, asset);
        }
        else
        {
            var oldTex = old.atlasTextures[0]; var oldMaterial = old.material;
            EditorUtility.CopySerialized(tex, oldTex);
            EditorUtility.CopySerialized(material, oldMaterial);
            EditorUtility.CopySerialized(asset, old);
            oldMaterial.mainTexture = oldTex;
            old.atlasTextures = new[] { oldTex }; old.material = oldMaterial;
            foreach (var o in new Object[] { old, oldTex, oldMaterial }) EditorUtility.SetDirty(o);
        }
        EditorUtility.SetDirty(asset);
        return file + ": " + asset.characterTable.Count + " characters, atlas " + tex.width + "x" + tex.height + ", line height " + asset.faceInfo.lineHeight
            + ", ascent " + asset.faceInfo.ascentLine + ", missing '" + missing + "'";
    }
}
