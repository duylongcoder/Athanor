using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>A button with a label: brightens under the pointer, sinks when pressed. Without a <see cref="Skin"/> it is the 120x26 red one.</summary>
    public sealed class UiButton : MonoBehaviour
    {
        public const int W = 120, H = 26;
        [SerializeField] SpriteRenderer body;
        [SerializeField] Label label;
        [SerializeField] bool disabled;
        /// <summary>The button's colours and label offsets, stored in each prefab that holds one.</summary>
        [Serializable]
        public struct Look
        {
            /// <summary>Body tint when disabled and when pointed at; label colour when disabled.</summary>
            public Color disabledTint, overTint, disabledText;
            /// <summary>The label's local y at rest and while pressed.</summary>
            public float labelUp, labelDown;
        }
        [SerializeField] Look look;
        /// <summary>The shared kit's buttons (Prefabs/Parts/Kit): one picture per state instead of a tint, at any size. Empty: button_up and button_down.</summary>
        [Serializable]
        public struct Skin
        {
            public Sprite normal, hover, pressed, disabled;
            public Color text, hoverText;
            /// <summary>The label's local y while pointed at.</summary>
            public float labelHover;
            /// <summary>Shown only while pointed at; may be empty.</summary>
            public GameObject hoverGlow;
        }
        [SerializeField] Skin skin;
        bool over, down;
        int shownLook = -1;     // what Update last wrote: sprite, tint and label height
        /// <summary>The cue a click plays (null or empty: none, when the handler's own action already has one).</summary>
        public string ClickCue { get; set; } = Cue.UiClick;
        /// <summary>Raised on a click while the button is enabled.</summary>
        public event Action Clicked;
        /// <summary>Raised with true when the pointer comes onto the button and false when it leaves, disabled or not (tooltips).</summary>
        public event Action<bool> Hovered;
        /// <summary>The button's label, for text that carries an argument.</summary>
        public Label Text => label;
        /// <summary>A greyed button: no hover, no press, and a click does nothing.</summary>
        public bool Disabled { get => disabled; set { disabled = value; if (value) over = down = false; if (label != null) label.Color = value ? look.disabledText : skin.normal != null ? skin.text : Art.Palette.buttonText; } }

        void Awake() { if (GetComponent<Clickable>() != null) Bind(); }

        /// <summary>Hooks this button's Clickable to it. Safe to call more than once: it assigns, it does not add.</summary>
        public void Bind()
        {
            var c = GetComponent<Clickable>();
            c.onClick = () => { if (disabled) return; if (!string.IsNullOrEmpty(ClickCue)) Sfx.Play(ClickCue); Clicked?.Invoke(); };
            c.onEnter = () => { over = !disabled; Hovered?.Invoke(true); };
            c.onExit = () => { over = false; down = false; Hovered?.Invoke(false); };
            c.onDown = () => down = !disabled;
            c.onUp = () => down = false;
        }

        void OnDisable() { over = down = false; }

        void Update() => Tick(Time.deltaTime);

        /// <summary>One frame of the button: the sprite, tint and label height are written only when the button's look (pressed, disabled, pointed at) changes.</summary>
        public void Tick(float deltaTime)
        {
            int now = (down ? 4 : 0) + (disabled ? 0 : over && !down ? 1 : 2);
            if (now == shownLook) return;
            shownLook = now;
            if (skin.normal != null) { ShowSkin(over && !down && !disabled); return; }
            body.sprite = Art.Lib.Sprite(down ? "button_down" : "button_up");
            body.color = disabled ? look.disabledTint : over && !down ? look.overTint : Color.white;
            label.transform.localPosition = new Vector3(0, down ? look.labelDown : look.labelUp, 0);
        }

        void ShowSkin(bool pointed)
        {
            body.sprite = disabled ? skin.disabled : down ? skin.pressed : pointed ? skin.hover : skin.normal;
            label.Color = disabled ? look.disabledText : pointed ? skin.hoverText : skin.text;
            label.transform.localPosition = new Vector3(0, down ? look.labelDown : pointed ? skin.labelHover : look.labelUp, 0);
            if (skin.hoverGlow != null) skin.hoverGlow.SetActive(pointed);
        }
    }
}
