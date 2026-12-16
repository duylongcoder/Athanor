using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// A line of pixel text with an optional one-pixel drop shadow. A label bound to a Lang key (Bind) rewrites itself when
    /// the language changes. Its font and drawn size follow its kind and size (<see cref="Fonts"/>).
    /// </summary>
    public sealed class Label : MonoBehaviour
    {
        public TextMeshPro main, shadow;
        /// <summary>The kind and the size asked for; <see cref="Fonts.SizeFor"/> gives the points drawn.</summary>
        public FontKind kind;
        public int size;
        [SerializeField] string key;
        (string name, object value)[] args;           // arguments are set at run time by SetKey; never baked
        static readonly (string name, object value)[] NoArgs = new (string, object)[0];

        /// <summary>Places the face at the font's vertical bias for its size (<see cref="Fonts.Bias"/>) and the shadow one pixel right of and below it.</summary>
        public void ApplyBias()
        {
            if (main == null) return;
            int bias = Fonts.Bias(kind, size);
            // anchoredPosition is what is stored; localPosition is unreliable on a hidden object of a scene just opened
            main.rectTransform.anchoredPosition = new Vector2(0, -bias);
            if (shadow != null) shadow.rectTransform.anchoredPosition = new Vector2(1, -1 - bias);
        }

        // Subscribe while enabled, and catch up on enabling: a label under a hidden view did not see Loc.Changed when the language was switched.
        void OnEnable()
        {
            Loc.Changed += Relabel;
            if (main != null) Relabel();
        }

        void OnDisable()
        {
            Loc.Changed -= Relabel;
        }

        /// <summary>The lang key this label is bound to (empty: none).</summary>
        public string Key => key;

        /// <summary>Ties the label to a key: the text is rewritten whenever the language changes.</summary>
        public void Bind(string textKey, params (string name, object value)[] textArgs) { key = textKey; args = textArgs; }

        /// <summary>Sets the key and its text together.</summary>
        public void SetKey(string textKey, params (string name, object value)[] textArgs) { Bind(textKey, textArgs); Text = Loc.T(textKey, textArgs); }

        /// <summary>Changes the size asked for, and with it the points drawn and the bias.</summary>
        public void SetSize(int points)
        {
            size = points;
            main.fontSize = Fonts.SizeFor(kind, points);
            if (shadow != null) shadow.fontSize = main.fontSize;
            ApplyBias();
        }

        /// <summary>Gives the label its kind's font when it was stored with another one.</summary>
        void SyncFont()
        {
            var font = Fonts.FontFor(kind);
            if (main.font == font) return;
            main.font = font; if (shadow != null) shadow.font = font;
            SetSize(size);
        }

        void Relabel()
        {
            if (main == null) return;
            SyncFont();
            SetSize(size);
            if (!string.IsNullOrEmpty(key)) Text = Loc.T(key, args ?? NoArgs);
        }

        public string Text
        {
            get => main.text;
            set { if (main.text == value) return; SyncFont(); main.text = value; if (shadow != null) shadow.text = value; }
        }

        public Color Color { get => main.color; set => main.color = value; }

        public float Alpha
        {
            set
            {
                main.color = main.color.Alpha(value);
                if (shadow != null) shadow.color = shadow.color.Alpha(value);
            }
        }

        public int Order
        {
            set { main.sortingOrder = value; if (shadow != null) shadow.sortingOrder = value - 1; }
        }

        public float Width => main.preferredWidth;
    }
}
