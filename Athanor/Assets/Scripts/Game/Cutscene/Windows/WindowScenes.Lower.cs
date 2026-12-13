using static System.Math;
using static Athanor.Game.WindowCanvas;

namespace Athanor.Game
{
    // scenes 13 to 25
    public static partial class WindowScenes
    {
        /// <summary>13: lights climbing a shaft; a great one passes.</summary>
        static void LanternWell(WindowCanvas c, double t, double e)
        {
            c.Bands(0x0e1024, 0x121530, 0x181a3a, 0x1e1e42);
            for (int i = 0; i < 12; i++) { c.Box(0, i * 8, 8 + Hash(i) * 4, 7, 0x262848); c.Box(72 - Hash(i, 1) * 4, i * 8, 14, 7, 0x262848); }
            for (int i = 0; i < 13; i++)
            {
                double k = 0.4 + Hash(i) * 0.6, y = Rise(i, t, 7 * k, 100) - 6, x = 14 + Hash(i, 2) * 52 + Sin(t * 0.7 + i) * 3, s = Floor(2.5 + k * 3);
                c.Box(x, y, s, s + 1, 0xff9a4a); c.Box(x + 1, y + 1, s - 2, s - 1, 0xfff0b0); c.Box(x, y - 1, s, 1, 0x6a3018); c.Glow(x + s / 2, y + s / 2, 5 + k * 9, 0xff9a3c, 0.5 * k);
            }
            if (e >= 5) return;
            double ly = 100 - e * 26, lx = 32 + Sin(e * 1.4) * 5;
            c.Disc(lx + 8, ly + 8, 11, 0xe0602a, 1.1); c.Disc(lx + 8, ly + 9, 7, 0xffb04a, 1.1); c.Disc(lx + 8, ly + 10, 4, 0xfff0b0);
            c.Box(lx + 3, ly + 20, 11, 3, 0x5a2814); c.Glow(lx + 8, ly + 9, 30, 0xff8a3c, 0.7);
        }

        static readonly int[] JarGlow = { 0x6ee6c8, 0xc486f4, 0xffa63a, 0x7cc0f8, 0xf06a8a };

        /// <summary>14: shelves of glowing jars; something behind them blinks.</summary>
        static void HollowShelf(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1a1218, 0x20161e);
            for (int r = 0; r < 4; r++)
            {
                int y = 20 + r * 21;
                c.Box(0, y, 80, 3, 0x5a3a24); c.Box(0, y + 3, 80, 1, 0x2c1a10);
                for (int i = 0; i < 6; i++)
                {
                    int k = r * 6 + i, col = JarGlow[k % 5];
                    if (Hash(k, 3) < 0.2) continue;
                    double x = 3 + i * 13 + Hash(k) * 3, h = 8 + Hash(k, 1) * 6, a = 0.5 + 0.5 * Sin(t * (1 + Hash(k, 2)) + k);
                    c.Box(x, y - h, 8, h, 0x3a3444); c.Box(x + 1, y - h * 0.75, 6, h * 0.75, col); c.Box(x + 1, y - h * 0.75, 2, h * 0.75, 0xffffff, 0.35);
                    c.Box(x + 2, y - h - 2, 4, 2, 0x8a6038); c.Glow(x + 4, y - h / 2, 11, col, 0.15 + 0.3 * a);
                    c.Box(x + 3 + Hash(k, 5) * 2, y - 2 - (t * 5 + k) % (h * 0.6), 1, 1, 0xffffff);
                }
            }
            if (e >= 3.6) return;
            double open = Abs(e - 1.8) < 0.12 ? 0 : Swell(e, 3.6, 0.3);
            for (int x = 33; x <= 43; x += 10) { c.Disc(x, 33, 3, 0xffe98a, open); c.Box(x + Sin(e * 3), 33 - 2 * open, 1, 4 * open, 0x180c10); }
        }

        /// <summary>15: one thread of water on a black lake; a drop of gold.</summary>
        static void BlackLake(WindowCanvas c, double t, double e)
        {
            c.Bands(0x070d18, 0x0a1422, 0x0d1a2c); c.Box(0, 58, 80, 31, 0x0a1c34);
            bool gold = e < 3; double run = Floor(t * 70);
            for (int y = 0; y < 62; y++) { double k = (y * 3 - run) % 17; c.Box(40 + Sin(y * 0.15 + t * 2) * 0.8, y, 1, 1, k < 5 && k >= 0 ? 0xffffff : gold ? 0xffd35a : 0xbfe4ff); }
            for (int i = 0; i < 5; i++)
            {
                double r = (t * 10 + i * 9) % 45;
                for (double a = 0; a < 6.28; a += 0.07) c.Box(40 + Cos(a) * r, 66 + Sin(a) * r * 0.32, 1, 1, gold ? 0xffd35a : 0x5aa0e0, 1 - r / 45);
            }
            c.Box(39, 62, 3, 3, 0xffffff); c.Glow(40, 64, gold ? 30 : 15, gold ? 0xffc84a : 0x7cc0f8, 0.6);
            for (int i = 0; i < 7; i++) c.Box(4 + i * 12, 0, 3, 6 + Hash(i) * 16, 0x121c2c);
        }

        /// <summary>16: the old kiln roaring; it throws a fountain of sparks.</summary>
        static void OldKiln(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1e1110, 0x281614, 0x341c17);
            for (int y = 0; y < 89; y += 7) for (int x = y / 7 % 2 * 7 - 7; x < 80; x += 14) c.Box(x, y, 13, 6, Hash(x, y) > 0.6 ? 0x6a3626 : 0x572c20);
            c.Disc(40, 58, 27, 0x2a120c); c.Box(13, 58, 55, 31, 0x2a120c); c.Disc(40, 60, 22, 0x140806); c.Box(18, 60, 45, 29, 0x140806);
            for (int i = 0; i < 15; i++)
            {
                double h = (16 + Hash(i) * 22) * (0.75 + 0.25 * Sin(t * 9 + i * 1.7));
                for (int j = 0; j < h; j++) c.Box(20 + i * 2.7 + Sin(t * 6 + j * 0.25 + i) * 1.6, 88 - j, 4 * (1 - j / h) + 1, 1, j < h * 0.35 ? 0xfff0a0 : j < h * 0.65 ? 0xffa63a : 0xe0481a);
            }
            c.Glow(40, 74, 44, 0xff6a1e, 0.55 + 0.1 * Sin(t * 8));
            bool burst = e < 2.4;
            for (int i = 0; i < (burst ? 40 : 8); i++)
            {
                double p = (t * (0.5 + Hash(i) * 0.5) + Hash(i, 1)) % 1;
                c.Box(40 + (Hash(i, 2) - 0.5) * (burst ? 76 : 30) * p, 64 - p * (burst ? 64 : 40) + p * p * (burst ? 22 : 0), burst && i % 3 == 0 ? 2 : 1, 1, p < 0.5 ? 0xffe08a : 0xff8a3c);
            }
        }

        /// <summary>17: ribs of something vast; its eyes light.</summary>
        static void BoneStair(WindowCanvas c, double t, double e)
        {
            c.Bands(0x14111f, 0x1a1628, 0x211c32);
            for (int i = 0; i < 7; i++)
            {
                double k = 1 - i * 0.11; int y = 20 + i * 9;
                for (int s = -1; s <= 1; s += 2) for (double a = 0; a < 1.5; a += 0.03) c.Box(40 + s * Sin(a) * 38 * k, y - 8 + Cos(a) * -8 + a * 22 * k, 2, 2, i % 2 == 1 ? 0xb8ac9a : 0xd8ccb6);
            }
            for (int y = 10; y < 89; y += 6) { c.Box(37, y, 7, 4, 0xe8dcc4); c.Box(39, y + 4, 3, 2, 0xa89a86); }
            c.Disc(40, 12, 9, 0xe8dcc4); c.Box(35, 17, 11, 6, 0xd8ccb6);
            for (int i = 0; i < 4; i++) c.Box(36 + i * 3, 21, 1, 3, 0x4a4050);
            double lit = Swell(e, 4);
            for (int x = 36; x <= 44; x += 8) { c.Disc(x, 12, 2.4, 0x14111f); if (lit > 0) { c.Box(x - 1, 11, 2, 2, 0x8affc8); c.Glow(x, 12, 12 * lit, 0x5affb0, 0.8 * lit); } }
            for (int i = 0; i < 6; i++) c.Box((t * (2 + i * 0.6) + i * 21) % 110 - 20, 70 + i * 3, 30, 2, 0xa08cbe, 0.25);
        }

        static readonly int[] HouseX = { 0, 22, 44, 58, 8, 40 }, HouseY = { 50, 40, 54, 44, 66, 70 }, HouseW = { 26, 24, 20, 24, 30, 40 },
            HouseClay = { 0x8a4a34, 0xa05a3c, 0x7c4030, 0x96523a, 0xb86a46, 0xa85e40 };

        /// <summary>18: a little town in terracotta; a window lights, smoke.</summary>
        static void ClayRooms(WindowCanvas c, double t, double e)
        {
            c.Bands(0x3a2030, 0x5a2e38, 0x7e4240, 0xa05c48); c.Disc(62, 20, 7, 0xffd8a0);
            for (int i = 0; i < HouseX.Length; i++)
            {
                int x = HouseX[i], y = HouseY[i], n = HouseW[i];
                c.Box(x, y, n, 89 - y, HouseClay[i]); c.Box(x - 1, y - 2, n + 2, 3, 0xd08a60); c.Disc(x + n / 2, y - 2, n * 0.3, HouseClay[i], 0.7);
                for (int j = 0; j < 3; j++)
                {
                    bool on = i == 4 && j == 1 ? e < 5 : Hash(i, j) > 0.45;
                    c.Box(x + 4 + j * 8, y + 7, 4, 5, on ? 0xffe08a : 0x4a2420);
                    if (on) c.Glow(x + 6 + j * 8, y + 9, 8, 0xffb04a, 0.4);
                }
            }
            for (int i = 0; i < 12; i++)
            {
                double p = (t * 0.22 + i / 12.0) % 1;
                if (e < 5 || i % 2 == 1) c.Disc(34 + Sin(p * 6 + i) * 3 + p * 9, 38 - p * 36, 1 + p * 3, 0xe6c8be, 1, 0.35 * (1 - p));
            }
            for (int i = 0; i < 3; i++) c.Box((t * 6 + i * 34) % 100 - 10, 10 + i * 7 + Sin(t * 2 + i) * 2, 3, 1, 0x3a2030);
        }

        static readonly int[] TreeX = { 14, 40, 66 }, TreeY = { 30, 24, 32 }, TreeR = { 12, 15, 12 };

        /// <summary>19: lit fruit on black trees; one falls.</summary>
        static void DimOrchard(WindowCanvas c, double t, double e)
        {
            c.Bands(0x10201e, 0x162c26, 0x1e3a2e, 0x284a36);
            for (int i = 0; i < 5; i++) c.Box((t * 3 + i * 27) % 120 - 30, 60 + i * 5, 34, 3, 0xaad2aa, 0.18);
            for (int i = 0; i < TreeX.Length; i++)
            {
                int x = TreeX[i], y = TreeY[i], r = TreeR[i]; double s = Sin(t * 0.8 + i);
                c.Box(x - 1, y, 3, 60, 0x0a1210); c.Line(x, y + 20, x - 9, y + 6, 0x0a1210, 2); c.Line(x, y + 16, x + 9, y + 4, 0x0a1210, 2);
                c.Disc(x + s, y, r, 0x122a1c, 0.8); c.Disc(x - 5 + s, y - 4, r * 0.6, 0x1b3c26, 0.8);
                for (int j = 0; j < 5; j++)
                {
                    if (i == 1 && j == 2 && e < 3) continue;        // the one that falls
                    double fx = x + (Hash(i, j) - 0.5) * r * 1.6 + s, fy = y + (Hash(j, i) - 0.4) * r;
                    c.Box(fx, fy, 3, 3, 0xffd35a); c.Box(fx, fy, 1, 1, 0xffffff); c.Glow(fx + 1, fy + 1, 9, 0xffb83a, 0.4 + 0.15 * Sin(t * 2 + j));
                }
            }
            for (int x = 0; x < 80; x += 2) c.Box(x, 84 - Hash(x) * 4, 2, 9, 0x0a1210);
            if (e >= 3) return;
            double drop = Min(82, 26 + e * e * 90);
            c.Box(43, drop, 3, 3, 0xffd35a); c.Glow(44, drop + 1, drop > 80 ? 9 + e * 6 : 10, 0xffb83a, 0.8 * (1 - e / 3));
        }

        /// <summary>20: copper in the rock, pulsing; a mine cart rattles through.</summary>
        static void CopperVein(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1a1520, 0x201a26, 0x281f2c);
            for (int i = 0; i < 26; i++) c.Disc(Hash(i) * 80, Hash(i, 1) * 89, 4 + Hash(i, 2) * 7, i % 2 == 1 ? 0x2c2431 : 0x221b28);
            for (int k = 0; k < 4; k++)
            {
                double x = k * 24 - 4, y = 0;
                for (int i = 0; i < 60; i++)
                {
                    double nx = x + (Hash(i, k) - 0.42) * 3, p = (t * 0.5 + k * 0.3) % 1 * 80 - i;
                    c.Line(x, y, nx, y + 1.6, p > 0 && p < 9 ? 0xfff0c0 : i % 5 != 0 ? 0xd0703a : 0xff9a5a, 2); x = nx; y += 1.6;
                }
            }
            c.Glow(40, 44, 50, 0xff7a3a, 0.18 + 0.1 * Sin(t * 2)); c.Box(0, 74, 80, 2, 0x6a5a58);
            for (int i = 0; i < 10; i++) c.Box(i * 9, 76, 4, 3, 0x4a3428);
            if (e >= 3.2) return;
            double cx = -24 + e * 38; int jolt = Sin(e * 40) > 0 ? 1 : 0;
            c.Box(cx, 62 + jolt, 20, 9, 0x4a4450); c.Box(cx + 1, 62 + jolt, 18, 2, 0x8a8494);
            for (int i = 0; i < 6; i++) c.Disc(cx + 3 + i * 3, 61 + jolt - Hash(i) * 2, 2, 0xff9a5a);
            c.Disc(cx + 5, 73, 2.5, 0x1a1520); c.Disc(cx + 16, 73, 2.5, 0x1a1520); c.Glow(cx + 10, 60, 16, 0xff8a3c, 0.6);
        }

        /// <summary>21: the sleeping bellows breathes; three rings of breath.</summary>
        static void SleepingBellows(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1c1512, 0x251b16, 0x2e211a);
            double full = 0.5 + 0.5 * Sin(t * 1.1), h = 14 + full * 20;
            c.Box(10, 70, 60, 5, 0x7a4a28); c.Box(10, 70, 60, 1, 0xb07a44);
            for (int i = 0; i < 5; i++)
            {
                double y = 70 - h * (i + 1) / 5, q = 24 - Abs(2 - i) * 1.5;
                c.Box(40 - q, y, q * 2, h / 5, i % 2 == 1 ? 0x8a3a2c : 0x6e2c24); c.Box(40 - q, y, q * 2, 1, 0xb8584a);
            }
            c.Box(14, 66 - h, 52, 5, 0x7a4a28); c.Box(14, 66 - h, 52, 1, 0xb07a44);
            for (int i = 0; i < 5; i++) c.Box(18 + i * 11, 68 - h, 2, 2, 0xffcf6a);
            c.Box(68, 70, 9, 4, 0x9a9090); c.Box(34, 57 - h, 12, 9, 0x5a3820); c.Box(8, 75, 4, 14, 0x4a2e1c); c.Box(68, 75, 4, 14, 0x4a2e1c);
            if (full > 0.9 || Cos(t * 1.1) < 0) for (int i = 0; i < 6; i++) c.Box(76 + Hash(i, Floor(t * 8)) * 4, 68 + Hash(i, 3) * 8, 1, 1, 0xffe0b0);
            for (int i = 0; i < (e < 4 ? 3 : 0); i++)
            {
                double p = e * 0.5 - i * 0.35;
                if (p <= 0 || p >= 1) continue;
                for (double a = 0; a < 6.28; a += 0.15) c.Box(66 - p * 30 + Cos(a) * (3 + p * 7), 52 - p * 44 + Sin(a) * (2 + p * 5), 1, 1, 0xfff0d8, 1 - p);
            }
            for (int i = 0; i < 10; i++) c.Box(Hash(i) * 80, Rise(i, t, 4), 1, 1, 0xa08060);
        }

        /// <summary>22: mushrooms breathing light; a long worm of light.</summary>
        static void GreenDark(WindowCanvas c, double t, double e)
        {
            c.Bands(0x03100e, 0x051815, 0x07211c, 0x0a2c24);
            for (int i = 0; i < 8; i++)
            {
                double x = 4 + i * 10.5, h = 14 + Hash(i) * 34, y = 89 - h, r = 5 + Hash(i, 1) * 6, a = 0.5 + 0.5 * Sin(t * 1.2 + i * 1.3);
                c.Box(x - 1, y, 3, h, 0x2a6a5a); c.Disc(x, y, r, 0x1f9a7a, 0.6); c.Box(x - r, y + 1, r * 2 + 1, r * 0.6, 0x07211c); c.Box(x - r, y, r * 2 + 1, 1, 0x8affd8);
                for (int j = 0; j < 3; j++) c.Box(x - r * 0.5 + j * r * 0.5, y - r * 0.3, 2, 1, 0xd0fff0);
                c.Glow(x, y, r * 2.4, 0x3affb0, 0.15 + 0.4 * a);
            }
            for (int i = 0; i < 14; i++) c.Box(Hash(i, 4) * 80 + Sin(t * 0.8 + i) * 3, Rise(i, t, 6), 1, 1, 0x8affc8);
            if (e >= 5) return;
            for (int i = 0; i < 18; i++)
            {
                double p = e * 20 - i * 2.4, y = 30 + Sin(p * 0.16) * 10;
                c.Box(p - 6, y, 3, 3, i == 0 ? 0xffffff : i % 2 == 1 ? 0xd0ff6a : 0x8ad03a);
                if (i < 3) c.Glow(p - 5, y + 1, 9, 0xc8ff5a, 0.5);
            }
        }

        static readonly int[] WallStone = { 0x444456, 0x3c3c4e, 0x4c4c60 };

        /// <summary>23: gold in the cracks of a mended wall; a new seam runs.</summary>
        static void MendedWall(WindowCanvas c, double t, double e)
        {
            c.Bands(0x2a2a36, 0x2e2e3c);
            for (int y = 0; y < 89; y += 11) for (int x = y / 11 % 2 * 10 - 10; x < 80; x += 20) c.Box(x, y, 19, 10, WallStone[(int)(Hash(x, y) * 3)]);
            Seam(c, t, 8, 0, 2.2, 3.4, 26, 1); Seam(c, t, 80, 14, -2.8, 2, 30, 2); Seam(c, t, 30, 89, 1, -3, 16, 3);
            c.Glow(44, 44, 40, 0xffc84a, 0.14 + 0.07 * Sin(t * 1.6));
            if (e >= 3.5) return;
            var (tipX, tipY) = Seam(c, t, 0, 40, 3.4, -0.6, Min(24, (int)(e * 12)), 7);
            c.Glow(tipX, tipY, 14, 0xffe08a, 0.9 * (1 - e / 3.5));
        }

        /// <summary>A crack of gold from x, y, length steps of about dx, dy each; returns its tip.</summary>
        static (double, double) Seam(WindowCanvas c, double t, double x, double y, double dx, double dy, int length, int k)
        {
            for (int i = 0; i < length; i++)
            {
                double nx = x + dx + (Hash(i, k) - 0.5) * 5, ny = y + dy + (Hash(k, i) - 0.5) * 4, p = (t * 14 + k * 11) % 70 - i;
                c.Line(x, y, nx, ny, p > 0 && p < 5 ? 0xfffbe0 : 0xe0a83a, 2);
                if (i % 4 == 2) c.Line(nx, ny, nx + (Hash(i) - 0.5) * 14, ny + 6, 0xb8822a);
                x = nx; y = ny;
            }
            return (x, y);
        }

        /// <summary>24: shoals and jellyfish in the cistern; a huge shadow.</summary>
        static void GlassCistern(WindowCanvas c, double t, double e)
        {
            c.Bands(0x2a86b0, 0x1e6a98, 0x15507e, 0x0e3a64, 0x0a2a4c);
            for (int i = 0; i < 5; i++) { double x = 8 + i * 17 + Sin(t * 0.4 + i) * 5; for (int y = 0; y < 60; y++) c.Box(x - y * 0.25, y, 4, 1, 0xbef0ff, 0.16 * (1 - y / 60.0)); }
            if (e < 6)
            {
                double x = -60 + e * 26;
                c.Disc(x + 20, 50, 18, 0x08203c, 0.42); c.Disc(x + 2, 50, 9, 0x08203c, 0.5); c.Line(x - 10, 42, x - 4, 50, 0x08203c, 3); c.Line(x - 10, 58, x - 4, 50, 0x08203c, 3);
                c.Box(x + 31, 47, 2, 2, 0xbfe8ff);
            }
            for (int i = 0; i < 11; i++)
            {
                double x = (t * (9 + i % 3 * 3) + Hash(i) * 100) % 100 - 10, y = 18 + Hash(i, 1) * 44 + Sin(t * 2 + i) * 2; int col = i % 3 != 0 ? 0xffd27a : 0xff8a6a;
                c.Box(x, y, 4, 2, col); c.Box(x - 2, y - (Sin(t * 14 + i) > 0 ? 1 : 0), 2, 3, col);
            }
            for (int i = 0; i < 2; i++)
            {
                double x = 22 + i * 36, y = 40 + Sin(t * 0.8 + i * 2) * 10;
                c.Disc(x, y, 6 * (1 + Sin(t * 2.4 + i) * 0.15), 0xd8a8ff, 0.7);
                for (int j = 0; j < 4; j++) for (int k = 0; k < 10; k++) c.Box(x - 4 + j * 3 + Sin(t * 3 + k * 0.5 + j) * 1.2, y + 3 + k, 1, 1, 0xb88ae8);
                c.Glow(x, y, 13, 0xc48aff, 0.35);
            }
            for (int i = 0; i < 12; i++) c.Box(Hash(i, 5) * 80 + Sin(t * 2 + i) * 2, Rise(i, t, 18), 1 + i % 2, 1 + i % 2, 0xd8f6ff);
            for (int i = 0; i < 9; i++) for (int j = 0; j < 14 + Hash(i) * 12; j++) c.Box(2 + i * 9 + Sin(j * 0.2 + t + i) * 2, 89 - j, 2, 1, 0x1f8a6a);
        }

        /// <summary>25: hanging tools over turning gears; a wheel grinds sparks.</summary>
        static void HangingTools(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1c1a20, 0x242128, 0x2c2830);
            Gear(c, 18, 66, 15, t * 0.5, 0x8a6a3a); Gear(c, 46, 74, 11, t * -0.7, 0xa8844a); Gear(c, 68, 60, 13, t * 0.6, 0x6e5634);
            for (int i = 0; i < 5; i++)
            {
                double a = Sin(t * 1.1 + i * 1.4) * 0.16, l = 14 + Hash(i) * 16, top = 8 + i * 16, x = top + Sin(a) * l, y = Cos(a) * l;
                for (int j = 0; j < l; j += 2) c.Box(top + Sin(a) * j, j, 1, 1, 0x8a8490);
                if (i % 3 == 0) { c.Line(x, y, x + Sin(a) * 12, y + 12, 0x7a4a28, 2); c.Box(x - 4 + Sin(a) * 12, y + 11, 10, 5, 0xa8a4b0); }
                else if (i % 3 == 1) { c.Line(x, y, x - 3, y + 13, 0xa8a4b0, 2); c.Line(x, y, x + 4, y + 13, 0xa8a4b0, 2); }
                else { c.Box(x - 1, y, 3, 8, 0x7a4a28); c.Box(x - 2, y + 8, 5, 7, 0xc0bcc8); }
            }
            if (e >= 2.6) return;
            for (int i = 0; i < 26; i++)
            {
                double p = (t * 1.8 + Hash(i)) % 1;
                c.Box(57 + p * (Hash(i, 1) - 0.2) * 34, 66 - p * 26 * Hash(i, 2) + p * p * 34, i % 3 != 0 ? 1 : 2, 1, p < 0.4 ? 0xfff8d0 : 0xffa63a);
            }
        }

        static void Gear(WindowCanvas c, double x, double y, double r, double turn, int rgb)
        {
            c.Disc(x, y, r, rgb);
            for (int i = 0; i < 8; i++) { double a = i * 0.785 + turn; c.Box(x + Cos(a) * (r + 1) - 2, y + Sin(a) * (r + 1) - 2, 4, 4, rgb); }
            c.Disc(x, y, r * 0.45, 0x1c1a20);
            for (int i = 0; i < 4; i++) { double a = i * 1.57 + turn; c.Line(x, y, x + Cos(a) * r * 0.8, y + Sin(a) * r * 0.8, 0x1c1a20); }
        }
    }
}
