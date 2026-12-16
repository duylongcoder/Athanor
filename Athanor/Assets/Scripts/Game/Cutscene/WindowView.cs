using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace Athanor.Game
{
    /// <summary>
    /// The workshop window: the moving scene of the current depth (<see cref="WindowScenes"/>), drawn in code into one texture, and the glow it
    /// throws around itself. The clock is the game's, so the scene stands still while the game is paused. Nothing allocates per frame.
    /// </summary>
    public sealed class WindowView : MonoBehaviour
    {
        /// <summary>Frames a second. The mock draws one per screen frame; 24 shows its fastest beat (a moth's wings) and costs less.</summary>
        const int Fps = 24;
        /// <summary>Seconds between two rare events: the least, and the random part on top.</summary>
        const float EventWait = 9, EventSpread = 8;
        /// <summary>The glow: its reach in art pixels and its strength, each with what the last depth adds.</summary>
        const float GlowReach = 120, GlowReachDeep = 20, GlowAlpha = 0.16f, GlowAlphaDeep = 0.1f, GlowSprite = 64;

        // the pane is the workshop's window sprite, the glow an additive sprite on the wall behind it (both in Main.unity)
        [SerializeField] SpriteRenderer pane, glow;
        int depth, scene;
        bool soft;
        Sprite night;         // the night-sky window of the title and of the descent
        Vector3 centre;       // the pane's centre in the flat game: the glow is placed in flat coordinates, below a group at the pane's depth
        WindowCanvas canvas; Color32[] pixels; Texture2D texture; Sprite picture;
        HueShift hue;
        double eventStart, nextEvent;
        long drawn;

        /// <summary>Remembers the night sky and the pane's flat centre (no pane: the view does nothing).</summary>
        public void Bind()
        {
            if (pane == null) return;
            night = pane.sprite;
            var layer = pane.GetComponent<DepthLayer>();
            centre = layer != null ? (Vector3)layer.rest : pane.transform.position;
        }

        /// <summary>The softened picture (depth effects on) instead of the sharp one (off).</summary>
        public bool Soft
        {
            get => soft;
            set
            {
                if (soft == value) return;
                soft = value;
                if (scene > 0) Draw();
            }
        }

        /// <summary>The scene now showing (1..25), or 0 for the night sky.</summary>
        public int Picture => scene;

        /// <summary>Shows the scene of a depth.</summary>
        public void Show(int depth)
        {
            if (pane == null) return;
            if (texture == null) Build();
            this.depth = depth;
            scene = DepthLook.Scene(depth);
            hue = DepthLook.Hue(depth);
            eventStart = double.NegativeInfinity; nextEvent = Wait(Time.timeAsDouble);
            Draw();
            picture.name = "window scene " + scene;
            pane.sprite = picture;
            ShowGlow();
        }

        /// <summary>Back to the night sky (the title and the middle of a descent).</summary>
        public void ShowNight()
        {
            if (pane == null) return;
            scene = 0;
            if (glow != null) glow.enabled = false;
            if (night != null) pane.sprite = night;
        }

        /// <summary>Starts the scene's rare event now.</summary>
        public void PlayEvent() { eventStart = Time.timeAsDouble; nextEvent = Wait(eventStart); }

        static double Wait(double now) => now + EventWait + EventSpread * WindowCanvas.Hash(Math.Floor(now));

        void Build()
        {
            canvas = new WindowCanvas();
            pixels = new Color32[WindowCanvas.TexW * WindowCanvas.TexH];
            texture = new Texture2D(WindowCanvas.TexW, WindowCanvas.TexH, TextureFormat.RGBA32, false) { name = "window", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            picture = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f, 1, 0, SpriteMeshType.FullRect);
            picture.hideFlags = HideFlags.HideAndDontSave;
        }

        void Update()
        {
            if (scene == 0 || !pane.isVisible) return;
            double now = Time.timeAsDouble;
            if (now >= nextEvent) PlayEvent();
            if ((long)(now * Fps) != drawn) Draw();
        }

        void Draw()
        {
            drawn = (long)(Time.timeAsDouble * Fps);
            double t = drawn / (double)Fps;
            WindowScenes.All[scene - 1].Draw(canvas, t, Math.Max(0, t - eventStart));
            canvas.Finish(hue);
            canvas.CopyTo(pixels, soft);
            texture.filterMode = soft ? FilterMode.Bilinear : FilterMode.Point;      // like the other pre-blurred far layers
            texture.SetPixels32(pixels); texture.Apply(false);
        }

        void ShowGlow()
        {
            if (glow == null) return;
            float deep = DepthLook.Deep(depth);
            glow.enabled = true;
            glow.transform.localPosition = centre;
            glow.transform.localScale = Vector3.one * (2 * (GlowReach + GlowReachDeep * deep) / GlowSprite);
            glow.color = DepthLook.Light(depth).Alpha(GlowAlpha + GlowAlphaDeep * deep);
        }

        void OnDestroy() { CoreUtils.Destroy(picture); CoreUtils.Destroy(texture); }
    }
}
