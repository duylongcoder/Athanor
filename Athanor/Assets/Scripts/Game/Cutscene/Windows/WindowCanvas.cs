using System;
using UnityEngine;

namespace Athanor.Game
{
    /// <summary>
    /// The 80x89 picture of the workshop window and the few brushes its scenes are drawn with. Coordinates are art pixels, y down, rounded the
    /// way the approved mock rounds them (windows.js), so a scene is the same pixels here and there. Colours are 0xRRGGBB. Nothing allocates.
    /// </summary>
    public sealed class WindowCanvas
    {
        public const int W = 80, H = 89;
        const int Lattice = 0x0d0a12;
        /// <summary>The picture, row 0 at the top. Opaque until <see cref="Finish"/> cuts the arch out.</summary>
        public readonly Color32[] Pixels = new Color32[W * H];

        /// <summary>A repeatable 0..1 for an index and a channel.</summary>
        public static double Hash(double i, double n = 0)
        {
            double s = Math.Sin(i * 127.1 + n * 311.7) * 43758.5453;
            return s - Math.Floor(s);
        }

        /// <summary>0..1..0 over an event of d seconds, with k seconds at each end.</summary>
        public static double Swell(double e, double d, double k = 0.6) => Clamp01(Math.Min(e / k, (d - e) / k));

        /// <summary>The y of thing i that climbs h pixels over and over, each at its own speed.</summary>
        public static double Rise(int i, double t, double speed, double h = H) => h - (t * speed * (0.6 + Hash(i, 9)) + Hash(i, 8) * h) % h;

        static double Clamp01(double v) => v < 0 ? 0 : v > 1 ? 1 : v;
        static int Round(double v) => (int)Math.Floor(v + 0.5);

        /// <summary>A filled rectangle (top-left corner and size); add: its light is added to what is there.</summary>
        public void Box(double x, double y, double w, double h, int rgb, double alpha = 1, bool add = false)
        {
            int x0 = Round(x), y0 = Round(y), x1 = Math.Min(W, x0 + Round(w)), y1 = Math.Min(H, y0 + Round(h));
            x0 = Math.Max(0, x0); y0 = Math.Max(0, y0);
            for (int py = y0; py < y1; py++)
                for (int px = x0; px < x1; px++) Put(py * W + px, rgb, alpha, add);
        }

        /// <summary>A filled disc; squash is its height over its width.</summary>
        public void Disc(double x, double y, double r, int rgb, double squash = 1, double alpha = 1)
        {
            if (squash <= 0) return;
            for (double j = -Math.Floor(r * squash); j <= r * squash; j++)
            {
                double q = Math.Sqrt(Math.Max(0, r * r - j / squash * (j / squash)));
                Box(Round(x - q), Round(y + j), Round(q * 2) + 1, 1, rgb, alpha);
            }
        }

        /// <summary>A line of k x k dots.</summary>
        public void Line(double x0, double y0, double x1, double y1, int rgb, double k = 1)
        {
            double n = Math.Max(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)), 1);
            for (int i = 0; i <= n; i++) Box(x0 + (x1 - x0) * i / n, y0 + (y1 - y0) * i / n, k, k, rgb);
        }

        /// <summary>A thin soft ellipse outline, rx wide and rx * squash high.</summary>
        public void Ring(double x, double y, double rx, double squash, int rgb, double alpha)
        {
            for (int py = 0; py < H; py++)
                for (int px = 0; px < W; px++)
                {
                    double dx = px + 0.5 - x, dy = (py + 0.5 - y) / squash, d = Math.Sqrt(dx * dx + dy * dy);
                    if (Math.Abs(d - rx) > 2) continue;
                    double slope = Math.Sqrt(dx * dx + dy * dy / (squash * squash)) / Math.Max(d, 0.001);      // how fast d grows per pixel here
                    double cover = 1 - Math.Abs(d - rx) / Math.Max(slope, 0.001);
                    if (cover > 0) Put(py * W + px, rgb, alpha * cover, false);
                }
        }

        /// <summary>Fills the picture with up to five equal bands, top to bottom.</summary>
        public void Bands(int a, int b, int c = -1, int d = -1, int e = -1)
        {
            int n = c < 0 ? 2 : d < 0 ? 3 : e < 0 ? 4 : 5;
            for (int i = 0; i < n; i++) Box(0, i * H / n, W, Math.Ceiling(H / (double)n) + 1, i == 0 ? a : i == 1 ? b : i == 2 ? c : i == 3 ? d : e);
        }

        /// <summary>Adds a round light that fades to nothing at r (the falloff of the glow sprite).</summary>
        public void Glow(double x, double y, double r, int rgb, double alpha)
        {
            alpha = Clamp01(alpha);
            int x0 = Round(x - r), y0 = Round(y - r), size = Round(r * 2);
            if (alpha <= 0 || size <= 0) return;
            float half = size / 2f, cx = x0 + half - 0.5f, cy = y0 + half - 0.5f;
            for (int py = Math.Max(0, y0); py < Math.Min(H, y0 + size); py++)
                for (int px = Math.Max(0, x0); px < Math.Min(W, x0 + size); px++)
                {
                    float dx = px - cx, dy = py - cy, k = 1 - Mathf.Sqrt(dx * dx + dy * dy) / half;
                    if (k > 0) Put(py * W + px, rgb, alpha * k * k, true);
                }
        }

        void Put(int i, int rgb, double alpha, bool add)
        {
            int r = rgb >> 16, g = rgb >> 8 & 255, b = rgb & 255;
            if (alpha < 1 || add)
            {
                var p = Pixels[i];
                double keep = add ? 1 : 1 - alpha;
                r = Math.Min(255, Round(p.r * keep + r * alpha)); g = Math.Min(255, Round(p.g * keep + g * alpha)); b = Math.Min(255, Round(p.b * keep + b * alpha));
            }
            Pixels[i] = new Color32((byte)r, (byte)g, (byte)b, 255);
        }

        /// <summary>The lattice over the scene, the second colour of depths 26 to 50, and the arch cut out.</summary>
        public void Finish(HueShift hue)
        {
            Box(39, 0, 2, H, Lattice); Box(0, 44, W, 1, Lattice);
            for (int y = 0; y < H; y++)
            {
                int inset = Inset(y);
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    if (x < inset || x >= W - inset) Pixels[i] = default;
                    else if (hue.On) Pixels[i] = hue.Apply(Pixels[i]);
                }
            }
        }

        /// <summary>The texture the pane shows: the picture with a clear border for the blur's edge.</summary>
        public const int Pad = 2, TexW = W + 2 * Pad, TexH = H + 2 * Pad;
        // a gaussian of sigma 0.5 (the blur of the other far layers, tools/art/export-depth.mjs) over 3x3 pixels
        const float Centre = 0.6193f, Side = 0.0838f, Corner = 0.01137f;

        /// <summary>Writes the picture into texture pixels (TexW x TexH, bottom row first), sharp or softened.</summary>
        public void CopyTo(Color32[] texture, bool soft)
        {
            for (int ty = 0; ty < TexH; ty++)
                for (int tx = 0; tx < TexW; tx++)
                {
                    int x = tx - Pad, y = TexH - 1 - ty - Pad;
                    texture[ty * TexW + tx] = soft ? Softened(x, y) : x >= 0 && x < W && y >= 0 && y < H ? Pixels[y * W + x] : default;
                }
        }

        Color32 Softened(int x, int y)
        {
            float r = 0, g = 0, b = 0, a = 0;
            for (int py = Math.Max(0, y - 1); py <= Math.Min(H - 1, y + 1); py++)
                for (int px = Math.Max(0, x - 1); px <= Math.Min(W - 1, x + 1); px++)
                {
                    var p = Pixels[py * W + px];
                    if (p.a == 0) continue;                    // clear pixels never darken the edge
                    float k = px == x ? py == y ? Centre : Side : py == y ? Side : Corner;
                    r += p.r * k; g += p.g * k; b += p.b * k; a += k;
                }
            return a <= 0 ? default : new Color32((byte)(r / a + 0.5f), (byte)(g / a + 0.5f), (byte)(b / a + 0.5f), (byte)Math.Min(255, a * 255 + 0.5f));
        }

        /// <summary>Clear pixels on each side of a row: the half circle on top of the night window's pane (Art/Background/window.png).</summary>
        static int Inset(int y) => y >= 40 ? 0 : Round(40 - Math.Sqrt(1600 - (39.5 - y) * (39.5 - y)));
    }
}
