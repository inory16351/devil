using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum RoomKind { Fight, Rest, Memory, Altar, Boss, Event }
    /// <summary>지도에 찍히는 스테이지 하나. Kind는 그 스테이지에 숨은 특별한 필드를 뜻한다.</summary>
    public sealed class RoomNode { public RoomKind Kind; public bool Hard; public List<int> To = new List<int>(); public int X; public double Y; }

    /// <summary>한 판의 길. 스테이지 다섯 개를 차례로 깬다. 어느 길로 가도 쉼터나 기억 2, 제단 1, 보스 1을 만난다.</summary>
    public static class RunMap
    {
        const string Order = "전쉼제쉼왕";
        public static List<List<RoomNode>> Make(double seed)
        {
            var R = new Rng(seed); var L = new List<List<RoomNode>>();
            for (int i = 0; i < Order.Length; i++)
            {
                char k = Order[i]; int n = i == 0 || k == '왕' ? 1 : 2 + (R.Next() < .45 ? 1 : 0); var a = new List<RoomNode>();
                for (int j = 0; j < n; j++)
                {
                    bool mem = (j % 2 ^ (i > 2 ? 1 : 0)) == 1;
                    a.Add(new RoomNode { Kind = k == '쉼' ? mem ? RoomKind.Memory : RoomKind.Rest : k == '제' ? RoomKind.Altar : k == '왕' ? RoomKind.Boss : RoomKind.Fight, X = i, Y = n == 1 ? .5 : .14 + .72 * j / (n - 1) + (R.Next() - .5) * .10 });
                }
                if (n > 1) a[(int)(R.Next() * n)].Hard = true;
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

    /// <summary>스테이지 안의 싸움터나 쉼터 하나.</summary>
    public sealed class Field
    {
        public RoomKind Kind; public double X, Z, A, C; public int GridX, GridZ, From = -1, Wave, Event = -1; public int[] Waves = new int[0]; public double[] Bend; public bool Seen, Done; public readonly List<double[]> Mouths = new List<double[]>();
        public bool Fight => Kind == RoomKind.Fight || Kind == RoomKind.Boss;
        /// <summary>가운데는 0, 길목은 1이다.</summary>
        public double Far(double x, double z) => M.Hypot((x - X) / A, (z - Z) / C);
    }

    /// <summary>스테이지 하나의 땅. 필드를 격자 위에서 걸어가며 놓고 길로 이은 다음, 셀룰러 오토마타로 가장자리를 깎는다.</summary>
    public sealed class Room
    {
        public const int GX = 204, GZ = 140, N = GX * GZ; public const double CX = 40, CZ = 38, RW = GX * CX / 2, RD = GZ * CZ / 2, StepX = 2600, StepZ = 1640; public const int MaxWaves = 3;
        public readonly bool[] Ground; public readonly double[] D; public readonly List<double[]> Exits = new List<double[]>(); public readonly double[] Entry; public readonly Rng R; public readonly RoomKind Kind; public readonly List<Field> Fields = new List<Field>();
        readonly List<(double[] a, double[] b, double w)> way = new List<(double[], double[], double)>();
        static double Wx(int i) => (i % GX + .5) * CX - RW; static double Wz(int i) => (i / GX + .5) * CZ - RD;

        public Room(double seed, int exits, RoomKind kind, int layer = 0, bool hard0 = false, int more = 0)
        {
            Kind = kind; R = new Rng(seed); Lay(layer, hard0, more); var first = Fields[0]; var last = Fields.Last(f => f.Fight);
            // 땅 모양: 필드마다 타원 하나에 덩어리를 몇 개 붙인다
            var el = new List<double[]>(); var core = new List<double[]>();
            foreach (var f in Fields)
            {
                el.Add(new[] { f.X, f.Z, f.A * .86, f.C * .86 }); core.Add(new[] { f.X, f.Z, f.A * .78, f.C * .78 }); int lob = 2 + (int)(R.Next() * 3); double a0 = R.Next() * 6.283;
                for (int i = 0; i < lob; i++) { double a = a0 + i * 6.283 / lob + (R.Next() - .5) * .8, r = f.A * (.30 + R.Next() * .2), s = f.C * (.34 + R.Next() * .2); el.Add(new[] { f.X + Math.Cos(a) * f.A * (.52 + R.Next() * .2), f.Z + Math.Sin(a) * f.C * (.48 + R.Next() * .2), r, s }); }
            }
            Entry = new[] { first.X + (R.Next() - .5) * 300, first.Z - first.C - 70 }; way.Add((new[] { first.X, first.Z }, Entry, 165));
            for (int i = 0; i < exits; i++) { double x = last.X + (exits == 1 ? (R.Next() - .5) * 300 : (-.62 + 1.24 * i / (exits - 1)) * last.A + (R.Next() - .5) * 90); Exits.Add(new[] { x, last.Z + last.C + 80 }); way.Add((new[] { last.X + (x - last.X) * .6, last.Z }, Exits[i], 165)); }
            foreach (var f in Fields) if (f.From >= 0)
                {
                    // 길은 가운데에서 한 번 휘어진다. 길이 필드를 벗어나는 자리가 길목이다
                    var g0 = Fields[f.From]; double[] p = { g0.X, g0.Z }, q = { f.X, f.Z }; double dx = f.X - g0.X, dz = f.Z - g0.Z, l = M.Hypot(dx, dz), k = (R.Next() - .5) * 300; double[] m = { (p[0] + q[0]) / 2 - dz / l * k, (p[1] + q[1]) / 2 + dx / l * k }; double w = 155 + R.Next() * 45;
                    way.Add((p, m, w)); way.Add((m, q, w)); if (R.Next() < .6) el.Add(new[] { m[0], m[1], 270 + R.Next() * 120, 210 + R.Next() * 80 }); f.Bend = m; g0.Mouths.Add(Mouth(g0, m)); f.Mouths.Add(Mouth(f, m));
                }
            var hard = new bool[N]; var g = new bool[N];
            for (int i = 0; i < N; i++)
            {
                double x = Wx(i), z = Wz(i), d = 9; foreach (var e in el) d = Math.Min(d, M.Hypot((x - e[0]) / e[2], (z - e[1]) / e[3])); foreach (var e in core) if (M.Hypot((x - e[0]) / e[2], (z - e[1]) / e[3]) < 1) hard[i] = true;
                foreach (var (a, b, w) in way) if (Segment(x, z, a, b) < w) hard[i] = true;
                bool edge = i % GX < 3 || i % GX > GX - 4 || i < GX * 3 || i >= N - GX * 3; if (edge) hard[i] = false; g[i] = !edge && (hard[i] || d < .94 || d < 1.5 && R.Next() < 1.9 - d * 1.3);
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
            g = Flood(g, Cell(first.X, first.Z), true); var outside = Flood(g, 0, false); for (int i = 0; i < N; i++) g[i] = !outside[i]; Ground = g; D = Distance(g);
        }
        public static int Cell(double x, double z) => (int)M.Clamp((x + RW) / CX, 0, GX - 1) + (int)M.Clamp((z + RD) / CZ, 0, GZ - 1) * GX;
        static double[] Mouth(Field f, double[] m) { double dx = m[0] - f.X, dz = m[1] - f.Z, k = 1 / M.Hypot(dx / f.A, dz / f.C); return new[] { f.X + dx * k, f.Z + dz * k, dx, dz }; }
        /// <summary>길 한가운데까지의 거리. 소품이 길을 막지 않게 할 때 쓴다.</summary>
        public double Path(double x, double z) => way.Min(w => Segment(x, z, w.a, w.b) - w.w);

        // 필드 배치: 시작 필드에서 빈 칸으로 걸어가며 싸움터를 놓고, 중간에서 갈라진 곁길 끝에 쉼터를 둔다
        void Lay(int layer, bool hard, int more)
        {
            int fights = Kind == RoomKind.Boss ? 2 : layer == 0 ? 2 : 3; var used = new HashSet<(int, int)>(); var no = new HashSet<(int, int)> { (0, -1) }; int x = 0, z = 0; // 들어오는 길과 나가는 문 앞은 비워 둔다
            Field Put(RoomKind k, int gx, int gz, int from)
            {
                used.Add((gx, gz)); double big = k == RoomKind.Boss ? 1.1 : k == RoomKind.Fight ? 1 : .6;
                var f = new Field { Kind = k, GridX = gx, GridZ = gz, From = from, A = (1000 + R.Next() * 150) * big, C = (590 + R.Next() * 70) * (k == RoomKind.Fight || k == RoomKind.Boss ? big : .82) }; Fields.Add(f); return f;
            }
            (int, int)? Free(int gx, int gz, bool any) { var o = new List<(int, int)>(); foreach (var (a, b) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { int u = gx + a, v = gz + b; if (used.Contains((u, v)) || no.Contains((u, v))) continue; int c0 = Math.Min(u, used.Min(q => q.Item1)), c1 = Math.Max(u, used.Max(q => q.Item1)), d0 = Math.Min(v, used.Min(q => q.Item2)), d1 = Math.Max(v, used.Max(q => q.Item2)); if (c1 - c0 > 2 || d1 - d0 > 2) continue; if (!any && v < gz) continue; o.Add((u, v)); } return o.Count == 0 ? ((int, int)?)null : o[(int)(R.Next() * o.Count)]; }
            for (int i = 0; i < fights; i++)
            {
                if (i > 0) { var n = Free(x, z, false) ?? Free(x, z, true); (x, z) = n.Value; }
                var f = Put(Kind == RoomKind.Boss && i == fights - 1 ? RoomKind.Boss : RoomKind.Fight, x, z, i - 1); bool boss = f.Kind == RoomKind.Boss;
                int waves = boss ? 3 : Math.Min(MaxWaves, 1 + (layer + i + (R.Next() < .4 ? 1 : 0)) / 2), size = boss || layer > 2 ? 3 : 2; f.Waves = new int[waves];
                for (int k = 0; k < waves; k++) f.Waves[k] = boss ? k < 2 ? 2 : 3 : size + (k == waves - 1 && (hard || boss) ? 1 : 0) + (k == 0 && more > 0 && i == fights - 1 ? 1 : 0);
            }
            no.Add((x, z + 1));
            // 곁길 끝의 특별한 자리. 첫 스테이지에는 늘, 그 뒤로는 이따금 선택을 묻는 만남이 하나 더 있다
            void Side(RoomKind kind)
            {
                var from = Enumerable.Range(0, fights).OrderBy(_ => R.Next()).ToList(); foreach (int i in from) { var n = Free(Fields[i].GridX, Fields[i].GridZ, true); if (n == null) continue; Put(kind, n.Value.Item1, n.Value.Item2, i); break; }
            }
            if (Kind != RoomKind.Fight && Kind != RoomKind.Boss) Side(Kind); if (Kind != RoomKind.Boss && (layer == 0 || R.Next() < .6)) Side(RoomKind.Event);
            double ox = (Fields.Min(f => f.GridX) + Fields.Max(f => f.GridX)) / 2.0, oz = (Fields.Min(f => f.GridZ) + Fields.Max(f => f.GridZ)) / 2.0;
            foreach (var f in Fields) { f.X = (f.GridX - ox) * StepX + (R.Next() - .5) * 260; f.Z = (f.GridZ - oz) * StepZ + (R.Next() - .5) * 120; }
        }

        // 땅 가장자리까지의 거리. 가장 가까운 가장자리 점을 이웃끼리 물려주며 네 방향으로 훑는다
        static double[] Distance(bool[] g)
        {
            var nx = new double[N]; var nz = new double[N]; var S = new double[N]; for (int i = 0; i < N; i++) nx[i] = 1e9;
            double Sq(int i, double x, double z) { double a = Wx(i) - x, b = Wz(i) - z; return a * a + b * b; }
            void Try(int i, double x, double z) { if (x > 1e8) return; if (nx[i] > 1e8 || Sq(i, x, z) < Sq(i, nx[i], nz[i])) { nx[i] = x; nz[i] = z; } }
            for (int i = 0; i < N; i++)
            {
                if (i % GX < GX - 1 && g[i + 1] != g[i]) { double x = Wx(i) + .5 * CX, z = Wz(i); Try(i, x, z); Try(i + 1, x, z); }
                if (i + GX < N && g[i + GX] != g[i]) { double x = Wx(i), z = Wz(i) + .5 * CZ; Try(i, x, z); Try(i + GX, x, z); }
            }
            for (int pass = 0; pass < 2; pass++)
            {
                for (int y = 0; y < GZ; y++) { for (int x = 0; x < GX; x++) { int i = x + y * GX; for (int a = -1; a < 2; a++) if (y > 0 && x + a >= 0 && x + a < GX) Try(i, nx[i - GX + a], nz[i - GX + a]); if (x > 0) Try(i, nx[i - 1], nz[i - 1]); } for (int x = GX - 2; x >= 0; x--) { int i = x + y * GX; Try(i, nx[i + 1], nz[i + 1]); } }
                for (int y = GZ - 1; y >= 0; y--) { for (int x = GX - 1; x >= 0; x--) { int i = x + y * GX; for (int a = -1; a < 2; a++) if (y < GZ - 1 && x + a >= 0 && x + a < GX) Try(i, nx[i + GX + a], nz[i + GX + a]); if (x < GX - 1) Try(i, nx[i + 1], nz[i + 1]); } for (int x = 1; x < GX; x++) { int i = x + y * GX; Try(i, nx[i - 1], nz[i - 1]); } }
            }
            for (int i = 0; i < N; i++) S[i] = (float)(Math.Sqrt(Sq(i, nx[i], nz[i])) * (g[i] ? 1 : -1));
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
            return S;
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
                if (l < 1e-3) { x += e; continue; }
                x += gx / l * (m - f); z += gz / l * (m - f);
            }
        }
    }
}
