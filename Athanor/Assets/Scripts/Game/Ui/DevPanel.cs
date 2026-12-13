using System;
using Athanor.Gameplay;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The dev-mode cheat menu: a small bar beside the HUD's depth panel that slides a list of cheats open row by row.
    /// Built in code, only when <see cref="Dev.Available"/>, so the shipped prefabs and a release build do not contain it.
    /// It shows while <see cref="CanShow"/> says so (dev mode on, the bench is being played) and reports a pick through <see cref="Picked"/>.
    /// </summary>
    public sealed class DevPanel : MonoBehaviour
    {
        /// <summary>Art px (y down): the bar's corner and size, the menu's top, a row's pitch and height, the menu's width. The bar sits between the depth panel and the window, the menu below it.</summary>
        const float BarX = 180, BarY = 8, BarW = 64, BarH = 16, MenuY = 28, RowPitch = 20, RowH = 18, MenuW = 144;
        /// <summary>Seconds between two rows sliding in or out, and the draw order (under the pause button's 650).</summary>
        const float Step = 0.05f;
        const int Order = 640;
        static readonly Color Back = new Color(0.12f, 0.08f, 0.06f, 1), Lit = new Color(0.30f, 0.20f, 0.12f, 1);
        static readonly (DevCheat cheat, string key)[] Items =
        {
            (DevCheat.ClearDepth, "ui.dev.clear"), (DevCheat.AddTrials, "ui.dev.trials"), (DevCheat.AddRedraws, "ui.dev.redraws"),
        };

        /// <summary>Whether the panel is on screen now. Null means always.</summary>
        public Func<bool> CanShow;
        /// <summary>A cheat row was clicked.</summary>
        public event Action<DevCheat> Picked;

        GameObject body;
        GameObject[] rows;
        bool open;
        int shown;       // rows slid in so far
        float clock;

        /// <summary>Makes the panel under <paramref name="parent"/> (the Hud, so it draws on the Hud's layer).</summary>
        public static DevPanel Create(Transform parent)
        {
            var panel = Spawn.Root("dev panel", parent).gameObject.AddComponent<DevPanel>();
            panel.Build();
            return panel;
        }

        void Build()
        {
            body = Spawn.Root("body", transform).gameObject;
            var bar = Button(body.transform, BarX, BarY, BarW, BarH, "ui.dev.title", Toggle);
            bar.name = "dev bar";
            rows = new GameObject[Items.Length];
            for (int i = 0; i < Items.Length; i++)
            {
                var cheat = Items[i].cheat;
                rows[i] = Button(body.transform, BarX, MenuY + i * RowPitch, MenuW, RowH, Items[i].key, () => Picked?.Invoke(cheat));
                rows[i].name = "dev row " + cheat;
                rows[i].SetActive(false);
            }
            body.SetActive(false);
        }

        /// <summary>A bordered box with a keyed label that tints under the pointer and calls onClick.</summary>
        static GameObject Button(Transform parent, float x, float y, float w, float h, string key, Action onClick)
        {
            var root = Spawn.Root("button", parent);
            Spawn.Rect(root, x, y, w, h, Art.Palette.edge, Order);
            var fill = Spawn.Rect(root, x + 1, y + 1, w - 2, h - 2, Back, Order + 1);
            var label = Spawn.Text(root, "", x + 5, y + (h - 8) / 2f - 1, FontKind.Tiny, 8, Art.Palette.buttonText, Order + 3, Align.Left, Color.black);
            label.SetKey(key);
            var hit = Spawn.Click(fill.gameObject, new Vector2(w, h), Order, onClick);
            hit.onEnter = () => fill.color = Lit;
            hit.onExit = () => fill.color = Back;
            return root.gameObject;
        }

        void Toggle() => open = !open;

        /// <summary>Shows the panel with the menu open and every row out at once (the golden shot; no frame has to pass).</summary>
        public void OpenNow() { open = true; body.SetActive(true); Slide(rows.Length); }

        void Update()
        {
            bool visible = CanShow == null || CanShow();
            if (body.activeSelf != visible) body.SetActive(visible);
            if (!visible) { open = false; Slide(0); return; }
            int want = open ? rows.Length : 0;
            if (shown == want) return;
            clock += Time.unscaledDeltaTime;         // the pause stops scaled time, and the panel hides then anyway
            if (clock < Step) return;
            clock = 0;
            Slide(shown + (shown < want ? 1 : -1));
        }

        void Slide(int count)
        {
            shown = count;
            for (int i = 0; i < rows.Length; i++) rows[i].SetActive(i < shown);
        }
    }
}
