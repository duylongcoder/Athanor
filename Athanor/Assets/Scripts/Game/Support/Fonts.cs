using TMPro;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>Logo is the "Athanor" lettering (Alagard). Title and Numeral are Ark Pixel 12; Body, Name and Tiny are Ark Pixel 10.</summary>
    public enum FontKind { Title, Body, Name, Tiny, Logo, Numeral }

    /// <summary>Which font a <see cref="FontKind"/> uses, at what size, and how far it is moved; the same in every language.</summary>
    public static class Fonts
    {
        const int HeadSize = 12, TextSize = 10;      // the native sizes of Ark Pixel 12 and 10: only whole multiples are crisp

        /// <summary>The font of a kind.</summary>
        public static TMP_FontAsset FontFor(FontKind kind) =>
            Art.Lib == null ? null : kind == FontKind.Logo ? Art.Lib.title : IsHead(kind) ? Art.Lib.head : Art.Lib.text;

        /// <summary>The point size drawn for a label's size (its step of 16): a whole multiple of the font's native size. The logo keeps its size.</summary>
        public static int SizeFor(FontKind kind, int size) => kind == FontKind.Logo ? size : (IsHead(kind) ? HeadSize : TextSize) * Steps(size);

        /// <summary>
        /// Whole pixels the text moves down (negative: up), so that its capitals stay centred where the fonts before Ark Pixel drew them
        /// and the labels keep the positions they were laid out with.
        /// </summary>
        public static int Bias(FontKind kind, int size) =>
            Steps(size) * (IsHead(kind) ? -2 : kind == FontKind.Name ? 1 : kind == FontKind.Tiny ? -4 : 0);

        static bool IsHead(FontKind kind) => kind == FontKind.Title || kind == FontKind.Numeral;
        static int Steps(int size) => Mathf.Max(1, Mathf.RoundToInt(size / 16f));
    }
}
