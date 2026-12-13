using static System.Math;
using static Athanor.Game.WindowCanvas;

namespace Athanor.Game
{
    // scenes 1 to 12
    public static partial class WindowScenes
    {
        /// <summary>1: grass against the moon; a moth.</summary>
        static void CellarMoon(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1a2140, 0x20294c, 0x273258, 0x2f3c66, 0x384873);
            c.Disc(54, 24, 11, 0xe8ecd0); c.Box(50, 20, 3, 2, 0xc6cdb0); c.Box(57, 27, 2, 2, 0xc6cdb0);
            for (int i = 0; i < 4; i++)
            {
                double x = (Hash(i) * 130 + t * (2 + i)) % 130 - 30;
                c.Box(x, 18 + i * 9, 26, 2, 0x4a5a86); c.Box(x + 5, 16 + i * 9, 14, 2, 0x55669a);
            }
            for (int i = 0; i < 40; i++)
            {
                double h = 10 + Hash(i) * 16, sway = Sin(t * 1.3 + i * 0.5) * 3;
                for (int j = 0; j < h; j++) c.Box(i * 2 + sway * (j / h) * (j / h), 89 - j, 1, 1, j > h - 4 ? 0x31485a : 0x141d30);
            }
            if (e >= 4) return;
            double mx = -6 + e * 23, my = 40 + Sin(e * 5) * 9; int flap = Sin(t * 24) > 0 ? 2 : 0;
            c.Box(mx, my, 2, 3, 0xefe3c0); c.Box(mx - 3, my - flap, 3, 2, 0xcbb98d); c.Box(mx + 2, my - flap, 3, 2, 0xcbb98d);
        }

        /// <summary>2: a waterfall into a lit pool; a fish leaps.</summary>
        static void Waterfall(WindowCanvas c, double t, double e)
        {
            c.Bands(0x071a20, 0x0a252c, 0x0d3038, 0x114048);
            for (int i = 0; i < 9; i++) c.Box(i * 10 + Hash(i) * 4, 0, 5 + Hash(i, 1) * 5, 8 + Hash(i, 2) * 20, 0x05100f);
            for (int x = 30; x < 52; x++)
            {
                c.Box(x, 0, 1, 66, x % 5 < 2 ? 0x2f8d94 : 0x1d6670);
                for (int j = 0; j < 3; j++) c.Box(x, (Hash(x, j) * 66 + t * (60 + Hash(x) * 40)) % 66, 1, 5, 0xa8f2ea);
            }
            c.Box(0, 66, 80, 23, 0x0e4c55);
            for (int i = 0; i < 14; i++)
            {
                double r = (t * 0.6 + Hash(i)) % 1 * 34;
                c.Box(41 - r, 67 + Hash(i, 3) * 20, r * 0.5, 1, 0x3fb0b0); c.Box(41 + r * 0.6, 69 + Hash(i, 4) * 18, r * 0.4, 1, 0x3fb0b0);
            }
            double tick = Floor(t * 9);
            for (int i = 0; i < 10; i++) c.Box(28 + Hash(i, tick) * 28, 62 + Hash(i, tick + 9) * 6, 2, 2, 0xd8fffa);
            if (e >= 1.3) return;
            double p = e / 1.3, fx = 8 + p * 22, fy = 70 - Sin(p * 3.14) * 30;
            c.Box(fx, fy, 7, 3, 0xffcf6a); c.Box(fx - 3, fy - 1 + (Sin(t * 20) > 0 ? 1 : 0), 3, 4, 0xf08a3c); c.Box(fx + 5, fy, 1, 1, 0x3a1a08);
        }

        /// <summary>3: an amber heart beating out rings; it opens as an eye.</summary>
        static void AmberHeart(WindowCanvas c, double t, double e)
        {
            c.Bands(0x150a14, 0x200d16, 0x2c1218, 0x3a1818);
            double beat = 0.5 + 0.5 * Sin(t * 1.9);
            for (int i = 0; i < 4; i++) { double r = (t * 9 + i * 15) % 60; c.Ring(40, 54, r, 0.8, 0xffaa46, 0.5 * (1 - r / 60)); }
            c.Disc(40, 54, 17 + beat * 4, 0x6b2c14); c.Disc(40, 54, 12 + beat * 3, 0xb4561c); c.Disc(40, 54, 7 + beat * 2, 0xf5a63a); c.Disc(40, 54, 3 + beat, 0xfff0b0);
            for (int i = 0; i < 6; i++)
            {
                double x = 6 + i * 14 + Sin(t * 0.7 + i) * 3, y = 12 + Hash(i) * 18 + Sin(t * 0.9 + i * 2) * 3;
                c.Box(x, 0, 1, y, 0x0b0508); c.Box(x - 1, y, 3, 4, 0xffd27a); c.Glow(x + 0.5, y + 2, 8, 0xff9a3c, 0.35);
            }
            if (e >= 3.4) return;
            double open = Sqrt(Max(0, Sin(e / 3.4 * 3.14))), look = Sin(e * 2) * 7;
            c.Disc(40, 54, 24, 0xffe9a8, open * 0.55); c.Disc(40 + look, 54, Min(8, open * 13), 0xc4511a); c.Box(39 + look, 54 - open * 8, 2, open * 16, 0x160808);
        }

        static readonly int[] RootTop = { 4, 24, 46, 68, 76 }, RootFoot = { 30, 14, 50, 60, 40 }, RootThick = { 3, 4, 5, 4, 3 };

        /// <summary>4: roots with light running down; a flower opens.</summary>
        static void Roots(WindowCanvas c, double t, double e)
        {
            c.Bands(0x0b1410, 0x0f1c13, 0x142617, 0x1a301a);
            for (int i = 0; i < RootTop.Length; i++)
                for (int y = 0; y < 89; y++)
                {
                    double p = y / 89.0, x = RootTop[i] + (RootFoot[i] - RootTop[i]) * p + Sin(y * 0.12 + i * 2 + t * 0.25) * 4, z = (t * 0.35 + i * 0.23) % 1 * 1.3 - p;
                    c.Box(x, y, Max(1, RootThick[i] * (1 - p * 0.5)), 1, z > 0 && z < 0.14 ? 0xd6ff9a : z > 0 && z < 0.22 ? 0x7fc04a : 0x4a3320);
                    if (y % 17 == i * 3 % 17) for (int j = 1; j < 9; j++) c.Box(x + (i % 2 == 1 ? j : -j), y + j * 0.5, 1, 1, 0x3a2818);
                }
            for (int i = 0; i < 16; i++) c.Box(Hash(i, 2) * 80 + Sin(t + i) * 3, Rise(i, t, 8), 1, 1, i % 3 != 0 ? 0xb8f07a : 0xf3ffc8);
            if (e >= 5) return;
            const int fx = 56, fy = 66; double open = Swell(e, 5, 1.1);
            c.Box(fx, fy, 1, 23, 0x4f8a3a);
            for (int i = 0; i < 6; i++)
            {
                double a = i * 1.047 + t * 0.2;
                for (int j = 0; j < open * 8; j++) c.Box(fx + Cos(a) * j, fy + Sin(a) * j, 2, 2, j > 5 ? 0xff9ad0 : 0xe05a9c);
            }
            c.Box(fx - 1, fy - 1, 3, 3, 0xffe98a); c.Glow(fx, fy, 16, 0xff8ac8, open * 0.5);
        }

        /// <summary>5: a silent sky under the earth and the seed; a falling star.</summary>
        static void SeedSky(WindowCanvas c, double t, double e)
        {
            c.Box(0, 0, 80, 89, 0x090613);
            for (int i = 0; i < 46; i++) if (Sin(t * (1 + Hash(i, 5) * 2) + i) > -0.4) c.Box(Hash(i) * 80, Hash(i, 1) * 70, 1, 1, i % 6 != 0 ? 0x6f5fa0 : 0xffffff);
            for (int x = 0; x < 80; x++)
                for (int n = 0; n < 2; n++)
                {
                    double y = 20 + n * 14 + Sin(x * 0.07 + t * 0.5 + n * 2) * 8 + Sin(x * 0.17 - t * 0.3) * 3, h = 9 + Sin(x * 0.11 + t + n) * 5;
                    int col = n == 1 ? 0x5adcc8 : 0xaa6eff; double a = n == 1 ? 0.28 : 0.34;
                    c.Box(x, y, 1, h, col, a); c.Box(x, y, 1, 2, col, a);
                }
            c.Box(0, 78, 80, 11, 0x04020a); c.Box(39, 73, 2, 5, 0xe8ffd0); c.Box(38, 71, 4, 3, 0xffffff); c.Glow(40, 73, 20, 0xffe08a, 0.42 + 0.28 * Sin(t * 1.1));
            if (e < 1.1) for (int j = 0; j < 14; j++) c.Box(70 - e * 60 + j * 1.5, 6 + e * 34 - j * 0.8, 1, 1, j < 4 ? 0xffffff : 0xa98cff);
        }

        static readonly int[] ArchStone = { 0x3a2a2c, 0x33242a, 0x2b1e25, 0x241920, 0x1c131a };

        /// <summary>6: arches running away, torches; someone walks past.</summary>
        static void TorchGallery(WindowCanvas c, double t, double e)
        {
            c.Bands(0x140d14, 0x1c1216);
            for (int i = 0; i < 5; i++)
            {
                double k = 1 - i * 0.18, z = 1 - (i + 0.55) * 0.18; int col = ArchStone[i];
                c.Box(40 - 38 * k, 89 - 70 * k, 76 * k, 70 * k, col); c.Disc(40, 89 - 70 * k + 4, 36 * k, col, 0.45);
                c.Disc(40, 89 - 66 * z + 4, 30 * z, 0x120b10, 0.45); c.Box(40 - 30 * z, 89 - 64 * z, 60 * z, 64 * z, 0x120b10);
            }
            for (int i = 0; i < 3; i++)
                for (int s = -1; s <= 1; s += 2)
                {
                    double k = 1 - i * 0.24, x = 40 + s * 33 * k, y = 89 - 40 * k;
                    c.Box(x, y, 2, 4 * k + 1, 0x4a2a18); c.Box(x, y - 3 - (Sin(t * 13 + i * 4 + s) > 0 ? 1 : 0), 2, 3, 0xffb04a); c.Box(x, y - 2, 1, 2, 0xfff0b0);
                    c.Glow(x + 1, y - 2, 16 * k, 0xff8a3c, 0.5 + 0.1 * Sin(t * 9 + i));
                }
            if (e >= 4) return;
            double wx = 12 + e * 14, bob = Abs(Sin(e * 6));
            c.Disc(wx, 60 - bob, 3, 0x07050a); c.Box(wx - 3, 62 - bob, 7, 14, 0x07050a); c.Box(wx - 4, 74 - bob, 9, 4, 0x07050a);
            c.Box(wx + 5, 66 - bob, 2, 3, 0xffd27a); c.Glow(wx + 6, 67, 9, 0xffb04a, 0.6);
        }

        /// <summary>7: moss steps and fireflies; a frog hops down.</summary>
        static void MossSteps(WindowCanvas c, double t, double e)
        {
            c.Bands(0x0a1614, 0x0e201a, 0x123022);
            for (int i = 0; i < 7; i++)
            {
                int y = 26 + i * 10, x = 8 + i * 7;
                c.Box(x, y, 80, 11, i % 2 == 0 ? 0x24382c : 0x203227); c.Box(x, y, 80, 3, 0x4f8f46);
                for (int j = 0; j < 12; j++) c.Box(x + j * 6 + Hash(i, j) * 4, y + 3, 2, 1 + Hash(j, i) * 4, 0x3f7a3c);
            }
            for (int i = 0; i < 5; i++)
            {
                double l = 12 + Hash(i) * 22;
                for (int j = 0; j < l; j++) c.Box(6 + i * 17 + Sin(j * 0.2 + t * 0.8 + i) * 1.5, j, 1, 1, j % 4 != 0 ? 0x2f5a34 : 0x63a04a);
            }
            for (int i = 0; i < 9; i++)
            {
                double x = 40 + Sin(t * 0.4 + i * 2.1) * 34, y = 40 + Cos(t * 0.33 + i * 1.7) * 28, a = 0.5 + 0.5 * Sin(t * 2.4 + i * 1.9);
                if (a > 0.2) { c.Box(x, y, 2, 2, 0xeaff8a); c.Glow(x + 1, y + 1, 8, 0xc8ff5a, a * 0.7); }
            }
            if (e >= 3) return;
            double hop = Floor(e / 0.6), p = e / 0.6 % 1, fx = 14 + hop * 7 + p * 7, fy = 23 + hop * 10 + p * 10 - Sin(p * 3.14) * 10;
            c.Box(fx, fy - 3, 7, 4, 0x8fd04a); c.Box(fx + 5, fy - 5, 2, 2, 0xc8f07a); c.Box(fx + 6, fy - 5, 1, 1, 0x102010); c.Box(fx - 1, fy, 3, 1, 0x5f9a30);
        }

        /// <summary>8: salt crystals that glint; a shine crosses the wall.</summary>
        static void SaltSeam(WindowCanvas c, double t, double e)
        {
            c.Bands(0x231a2c, 0x2d2136, 0x382a42);
            for (int i = 0; i < 15; i++)
            {
                double x = i * 6 - 2 + Hash(i) * 4, h = 20 + Hash(i, 1) * 30, n = 5 + Hash(i, 2) * 5;
                int col = i % 3 == 0 ? 0xe8c4dc : i % 3 == 1 ? 0xd0a4cc : 0xf4dcea;
                for (int j = 0; j < h; j++)
                {
                    double q = n * (1 - j / h); int y = i % 2 == 1 ? 89 - j : j;
                    c.Box(x + (n - q) / 2, y, q * 0.5, 1, col); c.Box(x + (n - q) / 2 + q * 0.5, y, q * 0.5, 1, 0x8a6a98);
                }
            }
            for (int i = 0; i < 14; i++)
            {
                if (Sin(t * 1.7 + i * 2.3) <= 0.75) continue;
                double x = Hash(i, 4) * 78, y = Hash(i, 5) * 86;
                c.Box(x - 2, y, 5, 1, 0xffffff); c.Box(x, y - 2, 1, 5, 0xffffff);
            }
            if (e < 1.6) for (int y = 0; y < 89; y++) c.Box(-4 + e * 75 - y * 0.35, y, 9, 1, 0xffe6fa, 0.5, true);
        }

        /// <summary>9: a cold hearth, snow down the chimney; a blue flame wakes.</summary>
        static void ColdHearth(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1a2430, 0x1e2a38);
            for (int y = 0; y < 89; y += 8) for (int x = y / 8 % 2 * 8 - 8; x < 80; x += 16) c.Box(x, y, 15, 7, Hash(x, y) > 0.5 ? 0x2c3a4a : 0x273444);
            c.Box(14, 30, 52, 59, 0x0a1018); c.Disc(40, 31, 26, 0x0a1018, 0.5); c.Box(10, 26, 60, 4, 0x4a5c70);
            for (int i = 0; i < 5; i++) c.Line(26 + i * 5, 80, 30 + i * 5, 70, 0x31404f, 3);
            c.Box(16, 82, 48, 7, 0xc8dcf0);
            for (int i = 0; i < 10; i++) c.Box(16 + i * 5, 81 - Hash(i) * 3, 5, 3, 0xe6f2ff);
            for (int i = 0; i < 22; i++) c.Box(20 + Hash(i, 3) * 40 + Sin(t + i) * 3, 20 + (t * (8 + Hash(i) * 8) + Hash(i, 1) * 62) % 62, 1, 1, 0xffffff);
            for (int i = 0; i < 6; i++) { double l = 4 + Hash(i, 7) * 8; for (int j = 0; j < l; j++) c.Box(12 + i * 11 + j * 0.1, 30 + j, Max(1, 3 - j * 0.4), 1, 0xbfe0ff); }
            double o = Swell(e, 4.5, 0.8);
            if (o <= 0) return;
            for (int i = 0; i < 7; i++)
            {
                double h = (8 + Hash(i) * 14) * o * (0.8 + 0.2 * Sin(t * 12 + i * 2));
                for (int j = 0; j < h; j++) c.Box(28 + i * 3.6 + Sin(t * 7 + j * 0.4 + i) * 1.4, 78 - j, 3 * (1 - j / h) + 1, 1, j < h * 0.4 ? 0xe8ffff : j < h * 0.7 ? 0x6ad0ff : 0x2a6ae0);
            }
            c.Glow(40, 70, 34, 0x4aa0ff, o * 0.6);
        }

        static readonly int[] TowerX = { 2, 64, 16, 50 }, TowerH = { 60, 70, 34, 40 }, TowerW = { 10, 16, 7, 8 };

        /// <summary>10: a ledge over the deep, lights far below; a lift goes by.</summary>
        static void Landing(WindowCanvas c, double t, double e)
        {
            c.Bands(0x0c0e22, 0x10142e, 0x161c3c, 0x1e2850, 0x283664);
            for (int i = 0; i < 34; i++) { double y = 40 + Hash(i) * 48; if (Sin(t * (1 + Hash(i, 2)) + i) > -0.5) c.Box(Hash(i, 1) * 80, y, 1, 1, y > 66 ? 0xffd27a : 0x9a8a7a); }
            for (int k = 0; k < TowerX.Length; k++)
            {
                int x = TowerX[k], h = TowerH[k];
                c.Box(x, 89 - h, TowerW[k], h, k < 2 ? 0x0b0d1e : 0x141a36);
                for (int i = 0; i < h / 7.0; i++) if (Hash(i, x) > 0.5) c.Box(x + 2 + i % 2 * 3, 92 - h + i * 7, 2, 2, Sin(t * 0.5 + i + x) > -0.6 ? 0xffcf6a : 0x3a3040);
            }
            for (int i = 0; i < 3; i++) { double x = (t * (3 + i) + i * 40) % 110 - 20; c.Box(x, 48 + i * 12, 24, 2, 0x31406e); c.Box(x + 5, 46 + i * 12, 12, 2, 0x31406e); }
            c.Box(0, 78, 80, 3, 0x4a4660); c.Box(0, 81, 80, 8, 0x1a1828);
            for (int i = 0; i < 9; i++) c.Box(i * 10, 68, 2, 10, 0x3a364e);
            c.Box(0, 66, 80, 2, 0x55506e);
            if (e >= 5) return;
            double ly = 88 - e * 20;
            c.Box(40, 0, 1, ly, 0x55506e); c.Box(34, ly, 13, 11, 0x2a2438); c.Box(36, ly + 2, 9, 6, 0xffd88a); c.Glow(40, ly + 5, 14, 0xffb04a, 0.6);
        }

        static readonly int[] FlaskX = { 16, 44, 68 }, FlaskY = { 62, 58, 64 }, FlaskR = { 13, 16, 10 }, FlaskBrew = { 0x2fb89a, 0xc04a9a, 0xd08a2a }, FlaskFoam = { 0x8ff0d0, 0xff9ad8, 0xffd27a };

        /// <summary>11: a giant's bench, great flasks bubbling; one boils over.</summary>
        static void GiantsBench(WindowCanvas c, double t, double e)
        {
            c.Bands(0x121a22, 0x16222a, 0x1b2a32); c.Box(0, 74, 80, 15, 0x4a2e1c); c.Box(0, 74, 80, 2, 0x7a4e2c);
            double boil = Swell(e, 3);
            for (int i = 0; i < FlaskX.Length; i++)
            {
                int x = FlaskX[i], y = FlaskY[i], r = FlaskR[i], brew = FlaskBrew[i], foam = FlaskFoam[i];
                c.Box(x - 3, y - r - 14, 7, 16, 0x3c5560); c.Box(x - 4, y - r - 15, 9, 2, 0x6a8894); c.Disc(x, y, r, 0x3c5560); c.Disc(x, y, r - 1, 0x16262c);
                for (int yy = -2 - (int)Floor((i == 1 ? boil * 3 : 0) + 0.5); yy < r; yy++)
                {
                    double q = Sqrt(Max(0, (r - 1) * (r - 1) - yy * yy));
                    c.Box(x - q, y + yy + (yy < -1 ? Sin(t * 3 + i) : 0), q * 2, 1, yy < 0 ? foam : brew);
                }
                for (int j = 0; j < 5; j++) { double p = (t * (0.5 + Hash(j, i) * 0.5) + Hash(i, j)) % 1; c.Box(x - r * 0.5 + Hash(j, i + 3) * r, y + r - 3 - p * r, 1 + j % 2, 1 + j % 2, foam); }
                c.Box(x - r * 0.6, y - r * 0.5, 2, 4, 0xcfeaf0); c.Glow(x, y + 3, r * 1.9, brew, 0.35);
            }
            if (boil > 0) for (int i = 0; i < 14; i++) { double p = (t * 1.1 + Hash(i)) % 1; c.Disc(44 + Sin(i * 2 + p * 5) * (3 + p * 12), 30 - p * 30, 1 + Hash(i) * 2, 0xff9ad8); }
        }

        /// <summary>12: the ash door, embers at its edge, ash falling; it opens a hand's width.</summary>
        static void AshDoor(WindowCanvas c, double t, double e)
        {
            c.Bands(0x1c1416, 0x241819, 0x2c1c1b);
            c.Box(16, 18, 48, 71, 0x120c0d); c.Disc(40, 19, 24, 0x120c0d, 0.6); c.Box(20, 22, 40, 67, 0x3a2a28); c.Disc(40, 23, 20, 0x3a2a28, 0.6);
            for (int i = 0; i < 5; i++) c.Box(20 + i * 8, 14, 1, 75, 0x241716);
            c.Box(20, 38, 40, 3, 0x594038); c.Box(20, 66, 40, 3, 0x594038);
            double o = Swell(e, 4, 0.9) * 7, heat = 0.6 + 0.4 * Sin(t * 2.3);
            c.Box(39 - o / 2, 12, 2 + o, 77, o > 1 ? 0xfff0b0 : 0xff8a3c);
            if (o > 1) { c.Box(38 - o / 2, 12, 2, 77, 0xff8a3c); c.Box(40 + o / 2, 12, 2, 77, 0xff8a3c); }
            c.Glow(40, 55, 20 + o * 5, 0xff6a2a, 0.4 * heat + o * 0.08); c.Box(32, 52, 4, 4, 0xc89a5a);
            for (int i = 0; i < 30; i++)
                c.Box(Hash(i, 2) * 80 + Sin(t * 0.8 + i) * 4, (t * (6 + Hash(i) * 7) + Hash(i, 1) * 89) % 89, i % 3 == 0 ? 2 : 1, 1, i % 7 != 0 ? 0x8a7a78 : 0xff9a5a);
            for (int x = 0; x < 80; x += 4) c.Box(x, 86 - Hash(x) * 3, 4, 5, 0x6a5a58);
        }
    }
}
