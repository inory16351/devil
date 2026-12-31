using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum RoomKind { Fight, Rest, Memory, Altar, Boss }
    public sealed class RoomNode { public RoomKind Kind; public bool Hard; public List<int> To = new List<int>(); public int X; public double Y; }

    /// <summary>한 판의 길. 어느 길로 가도 전투방 10, 쉬는 방이나 기억 방 2, 제단 1, 보스 1이 나온다.</summary>
    public static class RunMap
    {
        const string Order = "전전전쉼전전전제전전쉼전전왕";
        public static List<List<RoomNode>> Make(double seed)
        {
            var R = new Rng(seed); var L = new List<List<RoomNode>>();
            for (int i = 0; i < Order.Length; i++)
            {
                char k = Order[i]; int n = i == 0 || k == '제' || k == '왕' ? 1 : 2 + (R.Next() < .45 ? 1 : 0); var a = new List<RoomNode>();
                for (int j = 0; j < n; j++)
                {
                    bool mem = (j % 2 ^ (i > 6 ? 1 : 0)) == 1;
                    a.Add(new RoomNode { Kind = k == '쉼' ? mem ? RoomKind.Memory : RoomKind.Rest : k == '제' ? RoomKind.Altar : k == '왕' ? RoomKind.Boss : RoomKind.Fight, X = i, Y = n == 1 ? .5 : .14 + .72 * j / (n - 1) + (R.Next() - .5) * .10 });
                }
                if (k == '전' && i > 1 && n > 1) a[(int)(R.Next() * n)].Hard = true;
                L.Add(a);
            }
            // 두 층을 위에서부터 차례로 이어서 길이 엇갈리지 않는다
            for (int i = 0; i < L.Count - 1; i++)
            {
                var A = L[i]; var B = L[i + 1]; int a = 0, b = 0; A[0].To.Add(0);
                while (a < A.Count - 1 || b < B.Count - 1)
                {
                    bool da = a < A.Count - 1, db = b < B.Count - 1; double r = R.Next();
                    if (da && db && r < .55) { a++; b++; } else if (db && (!da || r < .78)) b++; else a++;
                    A[a].To.Add(b);
                }
            }
            return L;
        }
    }

    /// <summary>방 하나의 땅 모양. 뼈대를 놓고 셀룰러 오토마타로 가장자리만 깎는다.</summary>
    public sealed class Room
    {
        public const int GX = 72, GZ = 40, N = GX * GZ; public const double RW = 1440, RD = 760, CX = 2 * RW / GX, CZ = 2 * RD / GZ;
        public readonly bool[] Ground; public readonly double[] D; public readonly List<double[]> Exits = new List<double[]>(); public readonly double[] Entry; public readonly Rng R; public readonly RoomKind Kind;
        static double Wx(int i) => (i % GX + .5) * CX - RW; static double Wz(int i) => (i / GX + .5) * CZ - RD;

        public Room(double seed, int exits, RoomKind kind)
        {
            Kind = kind; R = new Rng(seed); double big = kind == RoomKind.Boss ? 1.18 : kind == RoomKind.Fight ? 1 : .82;
            var el = new List<double[]>(); double c0 = (560 + R.Next() * 120) * big, c1 = (300 + R.Next() * 50) * big; el.Add(new[] { 0, 0, c0, c1 });
            int lob = 2 + (int)(R.Next() * 3); double a0 = R.Next() * 6.283;
            for (int i = 0; i < lob; i++)
            {
                double a = a0 + i * 6.283 / lob + (R.Next() - .5) * .8, x = Math.Cos(a) * (480 + R.Next() * 200) * big, z = Math.Sin(a) * (170 + R.Next() * 90);
                double r = 220 + R.Next() * 190, s = 140 + R.Next() * 90; el.Add(new[] { x, z, r, s });
            }
            for (int i = 0; i < exits; i++) Exits.Add(new[] { exits == 1 ? (R.Next() - .5) * 420 : -560 + 1120.0 * i / (exits - 1) + (R.Next() - .5) * 150, 540 });
            Entry = new[] { (R.Next() - .5) * 500, -520 };
            var way = Exits.Select(e => (new[] { e[0] * .62, 120 }, e, 120.0)).ToList(); way.Add((new[] { Entry[0] * .6, -120 }, Entry, 130.0));
            var hard = new bool[N]; var g = new bool[N];
            for (int i = 0; i < N; i++)
            {
                double x = Wx(i), z = Wz(i), d = 9; foreach (var e in el) d = Math.Min(d, M.Hypot((x - e[0]) / e[2], (z - e[1]) / e[3]));
                foreach (var (p, q, w) in way) if (Segment(x, z, p, q) - w < 0) hard[i] = true;
                if (M.Hypot(x / c0, z / c1) < .93) hard[i] = true;
                bool edge = i % GX < 3 || i % GX > GX - 4 || i < GX * 2 || i >= N - GX * 2;
                g[i] = (hard[i] || !edge && (d < .92 || R.Next() < 1.75 - d * 1.12)) && !edge;
            }
            for (int k = 0; k < 5; k++)
            {
                var h = (bool[])g.Clone();
                for (int i = 0; i < N; i++)
                {
                    int X = i % GX, Y = i / GX; if (X == 0 || Y == 0 || X == GX - 1 || Y == GZ - 1) { h[i] = false; continue; }
                    int c = 0; for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) if (g[i + a + b * GX]) c++;
                    h[i] = hard[i] || c >= 5;
                }
                g = h;
            }
            g = Flood(g, GX * (GZ >> 1) + (GX >> 1), true); var outside = Flood(g, 0, false); for (int i = 0; i < N; i++) g[i] = !outside[i]; Ground = g;
            var B = new List<double[]>();
            for (int i = 0; i < N; i++)
            {
                int right = i % GX < GX - 1 ? i + 1 : i, down = i + GX < N ? i + GX : i;
                if (g[right] != g[i]) B.Add(new[] { Wx(i) + .5 * CX, Wz(i) }); if (g[down] != g[i]) B.Add(new[] { Wx(i), Wz(i) + .5 * CZ });
            }
            var S = new double[N];
            for (int i = 0; i < N; i++) { double x = Wx(i), z = Wz(i), d = 1e9; foreach (var b in B) d = Math.Min(d, (b[0] - x) * (b[0] - x) + (b[1] - z) * (b[1] - z)); S[i] = (float)(Math.Sqrt(d) * (g[i] ? 1 : -1)); }
            for (int k = 0; k < 2; k++)
            {
                var E = (double[])S.Clone();
                for (int i = 0; i < N; i++)
                {
                    int X = i % GX, Y = i / GX; if (X == 0 || Y == 0 || X == GX - 1 || Y == GZ - 1) continue; double c = 0;
                    for (int a = -1; a < 2; a++) for (int b = -1; b < 2; b++) c += S[i + a + b * GX] * (a != 0 && b != 0 ? 1 : a != 0 || b != 0 ? 2 : 4); E[i] = (float)(c / 16);
                }
                S = E;
            }
            D = S;
        }
        static double Segment(double x, double z, double[] a, double[] b)
        { double u = b[0] - a[0], v = b[1] - a[1], t = M.Clamp(((x - a[0]) * u + (z - a[1]) * v) / (u * u + v * v)); return M.Hypot(x - a[0] - u * t, z - a[1] - v * t); }
        static bool[] Flood(bool[] g, int s, bool v)
        {
            var m = new bool[N]; var q = new Stack<int>(); q.Push(s); m[s] = true;
            while (q.Count > 0) { int c = q.Pop(), X = c % GX; foreach (int n in new[] { X > 0 ? c - 1 : -1, X < GX - 1 ? c + 1 : -1, c - GX, c + GX }) if (n >= 0 && n < N && !m[n] && g[n] == v) { m[n] = true; q.Push(n); } }
            return m;
        }
        /// <summary>땅 가장자리까지의 거리. 안쪽은 양수, 바깥은 음수다.</summary>
        public double Edge(double x, double z)
        {
            double u = M.Clamp((x + RW) / CX - .5, 0, GX - 1.001), v = M.Clamp((z + RD) / CZ - .5, 0, GZ - 1.001); int X = (int)u, Y = (int)v, i = X + Y * GX; double a = u - X, b = v - Y;
            return (D[i] * (1 - a) + D[i + 1] * a) * (1 - b) + (D[i + GX] * (1 - a) + D[i + GX + 1] * a) * b;
        }
        /// <summary>땅 밖으로 나가려 하면 가장자리를 따라 미끄러지게 한다.</summary>
        public void Keep(ref double x, ref double z, double m)
        {
            for (int k = 0; k < 4; k++)
            {
                double f = Edge(x, z); if (f >= m) return; const double e = 14; double gx = Edge(x + e, z) - Edge(x - e, z), gz = Edge(x, z + e) - Edge(x, z - e), l = M.Hypot(gx, gz);
                if (l < 1e-3) { x *= .97; z *= .97; continue; }
                x += gx / l * (m - f); z += gz / l * (m - f);
            }
        }
    }
}
