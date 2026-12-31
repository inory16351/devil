using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Pact
{
    /// <summary>은신처. 떠 있는 섬 일곱 개를 걸어 다니고, 한가운데에는 악마가 사슬에 묶여 있다. 웹 시험판의 맵.js와 구속구.js를 옮겼다.</summary>
    public sealed class HubView
    {
        const float MW = 2000, MH = 1340, FAR = 1150, MID = 405, BX = 1000, BY = 600, HeroS = 104f / 195, W = Draw.W, H = Draw.H;
        static readonly float[,] Isles = { { 1000, 655, 365, 205 }, { 1000, 265, 250, 130 }, { 430, 440, 245, 140 }, { 420, 930, 245, 140 }, { 1580, 440, 245, 140 }, { 1575, 930, 240, 140 }, { 1000, 1130, 215, 115 } };
        static readonly float[,] Block = { { 1000, 600, 150, 54 }, { 814, 644, 20, 11 }, { 1186, 644, 20, 11 }, { 828, 556, 20, 11 }, { 1172, 556, 20, 11 }, { 1000, 762, 84, 33 }, { 1000, 228, 45, 18 }, { 420, 408, 146, 50 }, { 410, 874, 102, 26 }, { 1600, 384, 102, 30 }, { 1580, 874, 110, 30 }, { 1000, 1100, 84, 14 } };
        public sealed class Spot { public string Screen, Name; public float X, Y, Gx, Gy; public bool Tall; public Spot(string s, string n, float x, float y, float gx = 0, float gy = 0) { Screen = s; Name = n; X = x; Y = y; Tall = gx > 0; Gx = gx > 0 ? gx : x; Gy = gy > 0 ? gy : y + 48; } }
        public static readonly Spot[] Spots = { new Spot("악마", "묶인 악마", 1000, 632, 898, 674), new Spot("제단", "계약 제단", 1000, 768), new Spot("기억", "기억의 나무", 1000, 235), new Spot("명상", "촛불 못", 420, 420), new Spot("공방", "공방", 410, 890), new Spot("침실", "무덤 침대", 1590, 400), new Spot("식탁", "빈 식탁", 1580, 890), new Spot("출발", "허공의 문", 1000, 1120) };
        sealed class Obj { public string N; public float X, Y, W, Drop, Depth; public Obj(string n, float x, float y, float w, float drop = 0, float depth = 0) { N = n; X = x; Y = y; W = w; Drop = drop; Depth = y + depth; } }
        static readonly Obj[] Props = {
            new Obj("altar", 1000, 768, 165, 21), new Obj("tree", 1000, 232, 315), new Obj("pond", 420, 440, 330, 34, -200), new Obj("bench", 410, 880, 184, 8), new Obj("bed", 1600, 400, 128, 14), new Obj("table", 1580, 890, 212, 8), new Obj("door", 1000, 1108, 186, 6),
            new Obj("candle", 275, 410, 54), new Obj("candle", 565, 410, 54), new Obj("candle", 540, 510, 54), new Obj("candle", 880, 790, 45), new Obj("candle", 1120, 790, 45), new Obj("stone1", 1745, 380, 112), new Obj("stone2", 1450, 370, 90), new Obj("grass", 1160, 300, 90), new Obj("pillar", 700, 590, 93), new Obj("pillar", 1300, 590, 93), new Obj("candle", 1690, 880, 48), new Obj("candle", 280, 880, 51) };
        static readonly float[,] Lamps = { { 1000, 760, 240, 210, 150, 90 }, { 1000, 150, 260, 190, 150, 110 }, { 420, 410, 310, 120, 190, 200 }, { 410, 840, 240, 240, 170, 90 }, { 1600, 360, 230, 200, 160, 120 }, { 1580, 840, 260, 240, 160, 80 }, { 1000, 1030, 290, 110, 160, 240 } };
        static readonly float[] Tall = { 98, 142, 190, 246 }; static readonly int[] Chains = { 4, 4, 6, 8 }, Hook = { 2, 1, 3, 0, 2, 1, 3, 0 }; static readonly Vector2[] Posts = { new Vector2(-172, -44), new Vector2(172, -44), new Vector2(-186, 44), new Vector2(186, 44) };

        public readonly RenderTexture Out; readonly RenderTexture sil; RenderTexture a0, a1; readonly Draw D = new Draw(); readonly HeroRig rig = new HeroRig(); readonly HeroBody body = new HeroBody { Dir = "FL" }; readonly CommandBuffer cb = new CommandBuffer { name = "은신처" }; readonly Material mat, aura; readonly System.Random rnd = new System.Random(7);
        public readonly Hub Hub; public float X = 1520, Y = 500; float vx, vy, walk, speed, lean, camX, camY; int T; List<Vector2> path; string want; public Spot Near; public Action<string> Enter;
        // 악마의 상태
        int shown = -1, grownDemon = -1, ev, wait = 120, auraFor = -1, simmed; float er, tilt, vTilt, pull; readonly Dictionary<string, float[]> edges = new Dictionary<string, float[]>();
        /// <summary>1보다 크면 악마를 가까이에서 비춘다(대화 화면).</summary>
        public bool Close; public float CloseX = 410, CloseY = 592, Push; float push; // Push: 대화에서 악마가 다가온 정도(-1~2)

        public HubView(Hub h, int height)
        {
            Hub = h; Out = new RenderTexture(height * 16 / 9, height, 0, RenderTextureFormat.ARGB32); sil = new RenderTexture(420, 420, 0, RenderTextureFormat.ARGB32); a0 = new RenderTexture(320, 320, 0, RenderTextureFormat.ARGBHalf); a1 = new RenderTexture(320, 320, 0, RenderTextureFormat.ARGBHalf); foreach (var t in new[] { Out, sil, a0, a1 }) { t.wrapMode = TextureWrapMode.Clamp; t.Create(); }
            mat = new Material(Resources.Load<Shader>("Shaders/Hub")); aura = new Material(Resources.Load<Shader>("Shaders/Aura")); camX = X; camY = Y - 20; er = h.G.Er;
            foreach (var n in new[] { "ground", "far0", "far1", "far2", "near", "plate", "post" }) Art.Hub("map_" + n); foreach (var o in Props) Art.Hub("map_" + o.N);
        }
        public void Dispose() { foreach (var t in new[] { Out, sil, a0, a1 }) { t.Release(); UnityEngine.Object.Destroy(t); } cb.Release(); UnityEngine.Object.Destroy(mat); UnityEngine.Object.Destroy(aura); }

        // ---------- 걷기 ----------
        static bool Land(float x, float y, float m = .9f, float pad = 0)
        {
            for (int i = 0; i < Block.GetLength(0); i++) { float a = (x - Block[i, 0]) / (Block[i, 2] + pad), b = (y - Block[i, 1]) / (Block[i, 3] + pad * .7f); if (a * a + b * b < 1) return false; }
            for (int i = 0; i < 7; i++) { float a = (x - Isles[i, 0]) / Isles[i, 2], b = (y - Isles[i, 1]) / Isles[i, 3]; if (a * a + b * b < m * m) return true; }
            for (int i = 1; i < 7; i++) { float a = Isles[0, 0], b = Isles[0, 1], c = Isles[i, 0], d = Isles[i, 1], t = Mathf.Clamp01(((x - a) * (c - a) + (y - b) * (d - b)) / ((c - a) * (c - a) + (d - b) * (d - b))), p = x - a - (c - a) * t, q = (y - b - (d - b) * t) * 1.4f; if (p * p + q * q < (44 - pad) * (44 - pad)) return true; }
            return false;
        }
        const int GW = 100, GH = 67; static bool[] grid; static Vector2 At(int i) => new Vector2(i % GW * 20 + 10, i / GW * 20 + 10);
        static int CellOf(float x, float y) { int k = 0; float m = 1e9f; for (int i = 0; i < grid.Length; i++) if (grid[i]) { float d = (At(i) - new Vector2(x, y)).sqrMagnitude; if (d < m) { m = d; k = i; } } return k; }
        static bool Clear(Vector2 a, Vector2 b) { int n = Mathf.CeilToInt((b - a).magnitude / 6); for (int i = 0; i <= n; i++) { var p = Vector2.Lerp(a, b, n > 0 ? i / (float)n : 0); if (!Land(p.x, p.y, .88f, 7)) return false; } return true; }
        /// <summary>20px 격자에서 가장 가까운 길을 찾고, 곧게 갈 수 있는 구간은 잇는다.</summary>
        void WalkTo(float x, float y, string to)
        {
            if (grid == null) { grid = new bool[GW * GH]; for (int i = 0; i < grid.Length; i++) { var p = At(i); grid[i] = Land(p.x, p.y, .87f, 9); } }
            int s = CellOf(X, Y), e = CellOf(x, y); var from = new int[grid.Length]; var cost = new float[grid.Length]; for (int i = 0; i < cost.Length; i++) { from[i] = -1; cost[i] = 1e9f; } cost[s] = 0; var open = new SortedSet<(float, int)> { (0, s) };
            while (open.Count > 0)
            {
                var top = open.Min; open.Remove(top); int c = top.Item2; if (c == e) break;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) { if (dx == 0 && dy == 0) continue; int n = c + dx + dy * GW; if (n < 0 || n >= grid.Length || !grid[n] || dx != 0 && dy != 0 && !(grid[c + dx] && grid[c + dy * GW])) continue; float d = cost[c] + Mathf.Sqrt(dx * dx + dy * dy * 1.96f); if (d < cost[n] - 1e-4f) { cost[n] = d; from[n] = c; float hx = n % GW - e % GW, hy = (n / GW - e / GW) * 1.4f; open.Add((d + Mathf.Sqrt(hx * hx + hy * hy), n)); } }
            }
            var pts = new List<Vector2>(); for (int c = e; c != -1 && c != s; c = from[c]) pts.Insert(0, At(c)); if (Land(x, y)) pts.Add(new Vector2(x, y)); path = new List<Vector2>(); var at = new Vector2(X, Y); for (int i = 0; i < pts.Count;) { int j = i; for (int k = i + 1; k < pts.Count; k++) if (Clear(at, pts[k])) j = k; at = pts[j]; path.Add(at); i = j + 1; } if (path.Count == 0) path = null; want = to;
        }
        /// <summary>화면(1280x720)의 한 점을 눌렀을 때.</summary>
        public void Click(float sx, float sy)
        { float u = sy - MID, d = -u * FAR / (FAR + u), k = FAR / (FAR + d), x = camX + (sx - 640) / k, y = camY - d; foreach (var s in Spots) if (Mathf.Abs(x - s.X) < 105 && y < s.Y + 30 && y > s.Y - (s.Tall ? 250 : 150)) { WalkTo(s.Gx, s.Gy, s.Screen); return; } if (Land(x, y)) WalkTo(x, y, null); }
        public void Use() { if (Near != null) Go(Near.Screen); }
        public void Goto(string screen) { foreach (var s in Spots) if (s.Screen == screen) { X = s.Gx; Y = s.Gy; path = null; } }
        void Go(string s) { path = null; want = null; vx = vy = 0; Enter?.Invoke(s); }

        public void Step(float dx, float dy)
        {
            T++; if (Close) { StepDemon(BX + 300); push += (Push - push) * .12f; return; }
            float ox = X, oy = Y, ovx = vx; if (dx != 0 || dy != 0) { path = null; want = null; } else if (path != null) { dx = path[0].x - X; dy = (path[0].y - Y) * 1.4f; if (dx * dx + dy * dy < 81) { path.RemoveAt(0); if (path.Count == 0) path = null; dx = dy = 0; } }
            float l = Mathf.Sqrt(dx * dx + dy * dy); if (l < 1 && path == null) l = Mathf.Max(l, 1); if (l == 0) l = 1; vx += (dx / l * 3.1f - vx) * .24f; vy += (dy / l * 3.1f * .72f - vy) * .24f;
            if (vx * vx + vy * vy > .0144f) { if (Land(X + vx, Y)) X += vx; if (Land(X, Y + vy)) Y += vy; if (dx != 0 || dy != 0) body.Dir = (dy < -Mathf.Abs(dx) * .35f ? "B" : "F") + (dx > .1f ? "R" : dx < -.1f ? "L" : body.Dir.Substring(1)); if (path != null && Mathf.Abs(X - ox) + Mathf.Abs(Y - oy) < .05f) path = null; }
            // 걸음은 실제로 움직인 거리만큼만 나아간다. 멈추면 발을 모은다
            float mv = Mathf.Sqrt((X - ox) * (X - ox) + (Y - oy) * (Y - oy)); walk += mv * .084f; speed += (Mathf.Min(1, mv / 2.6f) - speed) * .25f; lean += ((vx - ovx) * .13f - lean) * .2f;
            Near = null; float b = 125; foreach (var s in Spots) { float p = X - s.X, q = (Y - s.Y - 30) * 1.3f, d = Mathf.Sqrt(p * p + q * q); if (d < b) { b = d; Near = s; } } StepDemon(X);
            camX += (Mathf.Clamp(X, 420, MW - 420) - camX) * .12f; camY += (Mathf.Clamp(Y - 20, 330, MH - 200) - camY) * .12f; if (ev > 0) { camX += (BX - camX) * .14f; camY += (BY - 30 - camY) * .14f; }
            body.Mx = 3 * speed * Mathf.Sign(vx) * (Mathf.Abs(vx) > .8f ? 1 : .2f); body.Mz = 3 * speed * (Mathf.Abs(vx) > .8f ? 0 : .98f); body.Walk = walk; body.Lean = lean; float px = (float)body.X; body.X = X / HeroS; body.Z = Y / HeroS; if (Mathf.Abs((float)body.X - px) > 40) px = (float)body.X; D.Map = HeroMap; rig.Step(body, 1, T, 3, D, px, oy / HeroS);
            if (want != null && Near != null && Near.Screen == want && path == null) Go(want);
        }
        void StepDemon(float hx)
        {
            int s = Hub.Evolution, d = Hub.G.Demon; if (grownDemon != d) { grownDemon = d; shown = s; ev = 0; } if (shown != s && ev == 0) ev = 1; if (ev > 0 && ++ev >= 150) { ev = 0; shown = s; } if (ev == 75) { shown = s; vTilt = .12f; pull = 1; }
            er += (Hub.G.Er - er) * .06f; float near = Mathf.Abs(hx - BX) < 330 ? Mathf.Sign(hx - BX) * .05f : 0; if (--wait < 0) { wait = (int)(90 + 240 * rnd.NextDouble() * (1.3 - Hub.G.Er / 100.0)); float k = (.03f + .10f * Hub.G.Er / 100) * (d == 2 ? .4f : 1); vTilt += (near != 0 ? Mathf.Sign(near) : rnd.NextDouble() < .5 ? -1 : 1) * k; pull = .4f + .6f * Hub.G.Er / 100; }
            vTilt += (near - tilt) * .03f - vTilt * .10f; tilt += vTilt; pull *= .96f;
        }
        public bool Growing => ev > 0;

        // ---------- 그리기 ----------
        Vector3 Hp(float x, float y) { if (Close) { float z = Mathf.Min(2.5f, 520 / Mathf.Max(190, Height() + 30)) * (1 + .12f * push); return new Vector3(CloseX + (x - BX) * z, CloseY + (y - BY) * z, z); } float k = FAR / (FAR + camY - y); return new Vector3(640 + (x - camX) * k, MID + (y - camY) * k, k); }
        Vector3 HeroMap(float x, float h, float z) { var p = Hp(x * HeroS, z * HeroS); return new Vector3(p.x, p.y - h * p.z * HeroS, p.z * HeroS); }
        public Vector3 HeroAt => Hp(X, Y); public Vector2 DemonHead { get { var p = Hp(BX, BY); return new Vector2(p.x, p.y - (Height() + 34) * p.z); } } public float DemonNear => Mathf.Sqrt((X - BX) * (X - BX) + (Y - BY) * (Y - BY));
        static float Hs(float n) { float x = Mathf.Sin(n * 127.1f) * 43758.5453f; return x - Mathf.Floor(x); }
        static Color C(float r, float g, float b, float a = 1) => new Color(r / 255, g / 255, b / 255, a);
        static readonly Color Red = C(168, 31, 40), Iron = C(139, 132, 150), Ink = C(13, 10, 18);
        void Flush() => D.Flush(mat, 1);
        void Tex(string n, float x, float y, float w, float h, float a = 1, Color? c = null, float rot = 0, Vector2 pivot = default)
        { Flush(); D.Block.SetTexture("_MainTex", Art.Hub(n)); var q = new[] { new Vector2(x, y + h), new Vector2(x + w, y + h), new Vector2(x, y), new Vector2(x + w, y) }; if (rot != 0) for (int i = 0; i < 4; i++) q[i] = Draw.Rot(q[i], pivot, rot); D.Quad(q[0], q[1], q[2], q[3], c ?? Color.white, a, 1); Flush(); }
        void Glow(float x, float y, float rx, float ry, Color c, float a, float rot = 0) { var p = new Vector2(x, y); Vector2 V(float u, float v) => Draw.Rot(new Vector2(x + u * rx, y - v * ry), p, rot); D.Quad(V(-1, -1), V(1, -1), V(-1, 1), V(1, 1), c, a, -4); }
        void Oval(float x, float y, float rx, float ry, Color c, float a, float soft = .8f, float rot = 0) { var p = new Vector2(x, y); Vector2 V(float u, float v) => Draw.Rot(new Vector2(x + u * rx, y - v * ry), p, rot); D.Quad(V(-1, -1), V(1, -1), V(-1, 1), V(1, 1), c, a, 3, soft); }
        void Ring(float x, float y, float rx, float ry, float sw, Color c, float a, float rot = 0, bool add = false) { var p = new Vector2(x, y); float X2 = rx + sw + 1.5f, Y2 = ry + sw + 1.5f; Vector2 V(float u, float v) => Draw.Rot(new Vector2(x + u * X2, y - v * Y2), p, rot); D.Quad(V(-1, -1), V(1, -1), V(-1, 1), V(1, 1), c, a, add ? -2 : 2, rx, ry, sw); }
        void Line(Vector2 a, Vector2 b, float w, Color c, float al, bool add = false) { var d = b - a; if (d.sqrMagnitude < 1e-4f) return; d.Normalize(); var n = new Vector2(-d.y, d.x) * (w * .5f + .8f); D.Quad(a - n, b - n, a + n, b + n, c, al, add ? -6 : 6); }

        public void Render()
        {
            cb.Clear(); D.Begin(cb); D.Block.Clear(); D.Map = HeroMap; D.OffX = D.OffY = 0; PreDemon(); D.Target(Out, true); D.Block.SetVector("_Tint", Color.white); D.Block.SetVector("_Flat", Color.clear); var tone = Art.Hex(Hub.D.color); if (Close) { RenderClose(tone); Graphics.ExecuteCommandBuffer(cb); return; }
            float ox = 640 - camX, oy = MID - camY; D.Quad(new Vector2(0, H), new Vector2(W, H), Vector2.zero, new Vector2(W, 0), C(8, 5, 14), 1, 5); Layer("far0", .06f, 1); Layer("far1", .16f, .9f); Layer("far2", .38f, 1);
            // 공간 아래에서 올려다보는 악마의 눈. 잠식이 오를수록 떠진다
            float op = Mathf.Min(1, Hub.G.Er / 90f); if (op > .05f) foreach (int s in new[] { -1, 1 }) { var p = Hp(1002 + s * 285, 850); float z = p.z, h = 170 * (.1f + op * .55f); Glow(p.x, p.y, 170 * z, h * z, C(190, 20, 34), .9f * op, s * -.22f); Glow(p.x, p.y, 80 * z, h * .6f * z, C(255, 90, 70), .3f + op * .6f, s * -.22f); Oval(p.x, p.y, 12 * z, h * .7f * z, C(5, 3, 8), 1, .8f, s * -.22f); }
            for (int i = 0; i < 90; i++) { float d = .25f + .7f * Hs(i), x = Mathf.Repeat(Hs(i * 3) * 1500 + ox * d + T * .12f * d, 1400) - 60, y = Mathf.Repeat(Hs(i * 5) * 900 + oy * d - T * .3f * d, 800) - 40, r = 1 + d * 1.8f; Oval(x, y, r, r, i % 5 > 0 ? C(190, 170, 220) : C(255, 190, 120), .12f + .35f * Hs(i + 7), .5f); }
            Flush(); D.Block.SetTexture("_MainTex", Art.Hub("map_ground")); D.Block.SetVector("_Cam", new Vector4(camX, camY, MW, MH)); D.Full(mat, 3);
            for (int j = 1; j < 7; j++) { var A = Hp(Isles[0, 0], Isles[0, 1]); var B = Hp(Isles[j, 0], Isles[j, 1]); Vector2 a = new Vector2(A.x, A.y - 70 * A.z), b = new Vector2(B.x, B.y - 60 * B.z), c = new Vector2((A.x + B.x) / 2, (A.y + B.y) / 2 + 30 + Mathf.Sin(T * .02f + j) * 6), q = a; for (int i = 1; i <= 16; i++) { float t = i / 16f; var p = Vector2.Lerp(Vector2.Lerp(a, c, t), Vector2.Lerp(c, b, t), t); Line(q, p, 1.2f * (A.z + B.z), Red, 1); q = p; } }
            var L = new List<(float, Action)>(); foreach (var o in Props) { var p = Hp(o.X, o.Y); if (p.x > -260 && p.x < W + 260 && p.y > -60 && p.y < H + 420) { var q = o; L.Add((o.Depth, () => Prop(q, tone))); } }
            L.Add((Y, Hero)); bool hid = Y < BY && Y > BY - 190 && Mathf.Abs(X - BX) < 150; L.Add((BY - 60, () => Plate(tone))); L.Add((BY - 44, () => Links(false))); L.Add((BY, () => Beast(tone, hid ? .45f : 1))); L.Add((BY + 44, () => Links(true))); L.Sort((p, q) => p.Item1.CompareTo(q.Item1)); foreach (var l in L) l.Item2(); Flush();
            D.Quad(new Vector2(0, 360), new Vector2(W, 360), new Vector2(0, 0), new Vector2(W, 0), C(38, 28, 72), .5f, 7); Flush();
            // 어둠과 불빛
            var Li = new List<(float x, float y, float r, Color c)>(); for (int i = 0; i < 7; i++) Li.Add((Lamps[i, 0], Lamps[i, 1], Lamps[i, 2], C(Lamps[i, 3], Lamps[i, 4], Lamps[i, 5]))); float dh = Height(); Li.Add((BX, BY - dh * .5f, 250 + dh * .7f + 160 * er / 100 + (ev > 0 ? 160 : 0), tone)); Li.Add((X, Y - 40, 230, C(150, 118, 72)));
            var v4 = new Vector4[14]; for (int i = 0; i < Li.Count; i++) { var p = Hp(Li[i].x, Li[i].y); v4[i] = new Vector4(p.x, p.y, Li[i].r * p.z * (1 + .04f * Mathf.Sin(T * .13f + Li[i].x))); } mat.SetVectorArray("_L", v4); mat.SetInt("_N", Li.Count); D.Full(mat, 2);
            foreach (var l in Li) { var p = Hp(l.x, l.y); Glow(p.x, p.y, l.r * .9f * p.z, l.r * .9f * p.z, l.c, .26f); } Flush(); Layer("near", 1.45f, .96f); Flush(); Graphics.ExecuteCommandBuffer(cb);
        }
        void RenderClose(Color tone)
        {
            D.Quad(new Vector2(0, H), new Vector2(W, H), Vector2.zero, new Vector2(W, 0), C(7, 5, 9), 1, 5); Oval(CloseX, 430, 900, 640, C(42, 32, 54), 1, 0); Glow(CloseX, 380, 420, 420, tone, .10f + .16f * er / 100); Plate(tone); Links(false); Beast(tone, 1); Links(true); Flush();
        }
        void Layer(string n, float d, float a) { float x0 = Mathf.Repeat(-(camX - 1000) * d - 320, 1920) - 1920, y = n == "near" ? -235 + Mathf.Max(0, camY - 760) * .16f : -(camY - 680) * d * .5f - 140; for (float x = x0; x < W; x += 1920) if (x + 1920 > 0) Tex("map_" + n, x, y, 1920, 1000, a); }
        void Hero()
        {
            Flush(); // 잠식이 심해지면 그림자가 악마의 모양이 된다
            float lk = Mathf.Clamp01((Hub.G.Er - 40) / 20f); bool dm = lk >= .5f; string n = dm ? DemonPic(Hub.G.Demon, Hub.Evolution) : "hero"; var t = Art.Hub(n); var p = Hp(X, Y); float h = (dm ? 150 : 104) * p.z, w = h * t.width / t.height, fl = !dm && body.Dir[1] == 'R' ? -1 : 1; Vector2 S(float u, float v) => new Vector2(p.x + u * fl * w / 2 + .55f * v * h, p.y + .42f * v * h);
            D.Block.SetTexture("_MainTex", t); D.Quad(S(-1, 0), S(1, 0), S(-1, 1), S(1, 1), Color.black, .62f + .2f * lk, 1); Flush(); Oval(p.x, p.y, 24 * p.z, 8 * p.z, Color.black, .66f); Flush(); D.Block.SetVector("_Tint", Color.white); D.Block.SetVector("_Flat", Color.clear); D.Map = HeroMap; rig.Build(D, rig.Now, (float)body.X, (float)body.Z, 0, false, (m, fn) => D.Sprite(m, fn, mat, 0));
        }
        void Prop(Obj o, Color tone)
        {
            var p = Hp(o.X, o.Y); float z = p.z; var t = Art.Hub("map_" + o.N); float w = o.W * z, h = w * t.height / t.width; if (o.N != "pond") { float r = Mathf.Min(o.W * .46f, 105) * z; Oval(p.x, p.y, r, r * .26f, Color.black, .6f); }
            bool cover = o.Depth > Y && o.N != "pond" && Y > o.Y - o.W * t.height / t.width - 10 && Mathf.Abs(X - o.X) < o.W / 2 + 16; // 주인공을 가리면 비쳐 보이게 한다
            Tex("map_" + o.N, p.x - w / 2, p.y - h + o.Drop * z, w, h, cover ? .42f : 1);
            if (o.N == "candle") { float f = .8f + .2f * Mathf.Sin(T * .21f + o.X); Glow(p.x, p.y - h * .85f, 34 * z, 34 * z, C(255, 170, 80), .5f * f); }
            if (o.N == "tree") for (int i = 0; i < 12; i++) { float a = o.X - 130 + i * 24, b = o.Y - 215 + 60 * Hs(i + 4) + Mathf.Abs(i - 5.5f) * 9, sw = Mathf.Sin(T * .02f + i) * 4; Vector2 A = Q(a, b - 26, p, o), B = Q(a + sw, b, p, o); Line(A, B, 1.5f * z, Red, 1); float k = 7 * z; Vector2 V(float x, float y) => Draw.Rot(new Vector2(B.x + x * k, B.y + y * k), B, sw * .05f); D.Quad(V(-1, 2.7f), V(1, 2.7f), V(-1, 0), V(1, 0), i < Hub.G.Memory ? C(241, 223, 182) : C(89, 80, 90), 1, 5); }
            if (o.N == "altar") { var q = new Vector2(p.x, p.y - 42 * z); Seal(q, 88 * .7f * z, .43f, T * .003f, tone, .9f, 5, 3 * z, false); Vector2 V(float x, float y) => Draw.Rot(new Vector2(q.x + x * z, q.y + y * z), q, -.06f); D.Quad(V(-21, 15), V(21, 15), V(-21, -22), V(21, -22), C(216, 203, 176), 1, 5); Oval(q.x + 6 * z, q.y + 5 * z, 7 * z, 6 * z, Red, 1); }
        }
        static Vector2 Q(float x, float y, Vector3 p, Obj o) => new Vector2(p.x + (x - o.X) * p.z, p.y + (y - o.Y) * p.z);
        void Seal(Vector2 c, float r, float flat, float rot, Color col, float a, int pts, float w, bool add)
        { Ring(c.x, c.y, r, r * flat, w / 2, col, a, 0, add); r *= .75f; Ring(c.x, c.y, r, r * flat, w / 2, col, a, 0, add); int st = (pts - 1) / 2; Vector2 P(int i) { float t = rot + i * 6.2832f * st / pts; return new Vector2(c.x + Mathf.Cos(t) * r, c.y + Mathf.Sin(t) * r * flat); } for (int i = 0; i < pts; i++) Line(P(i), P(i + 1), w, col, a, add); }

        // ---------- 묶인 악마 ----------
        static string DemonPic(int d, int s) => $"demon_{d}_{s}";
        float Height() { int s = Mathf.Max(0, shown), n = 0; foreach (int v in Hub.G.Nodes) if (v > 0) n++; var t = Art.Hub(DemonPic(Hub.G.Demon, s)); return Mathf.Min(Tall[s] + n * 2, 310f * t.height / t.width); }
        static int ChainsOf(int s) => Chains[s]; static bool Snapped(int i, int n, float er) => i < n - 1 && er >= 45 + i * 50f / (n - 1);
        public int ChainCount => ChainsOf(Hub.Evolution); public int BrokenChains { get { int k = 0, n = ChainCount; for (int i = 0; i < n; i++) if (Snapped(i, n, Hub.G.Er)) k++; return k; } }
        /// <summary>몸 윤곽의 끝을 높이별로 읽는다. 족쇄를 얼굴이 아니라 옆구리와 다리에 채우려고 쓴다.</summary>
        float Edge(string n, float side, float hi)
        {
            if (!edges.TryGetValue(n, out var e))
            {
                var t = Art.Hub(n); int w = 80, h = Mathf.RoundToInt(80f * t.height / t.width); var r = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32); Graphics.Blit(t, r); var old = RenderTexture.active; RenderTexture.active = r; var c = new Texture2D(w, h, TextureFormat.RGBA32, false); c.ReadPixels(new Rect(0, 0, w, h), 0, 0); RenderTexture.active = old; RenderTexture.ReleaseTemporary(r); var px = c.GetPixels32(); UnityEngine.Object.Destroy(c);
                e = new float[h * 2]; for (int j = 0; j < h; j++) { int a = -1, b = -1; for (int i = 0; i < w; i++) if (px[j * w + i].a > 120) { if (a < 0) a = i; b = i; } e[j * 2] = a < 0 ? .2f : Mathf.Abs(a - w / 2f) / h; e[j * 2 + 1] = a < 0 ? .2f : Mathf.Abs(b - w / 2f) / h; } edges[n] = e;
            }
            int k = Mathf.Clamp(Mathf.RoundToInt(hi * (e.Length / 2)), 0, e.Length / 2 - 1); return e[k * 2 + (side > 0 ? 1 : 0)];
        }
        void Plate(Color tone)
        {
            var p = Hp(BX, BY); float z = p.z, e = er / 100; var t = Art.Hub("map_plate"); float w = 330 * z, h = w * t.height / t.width; Tex("map_plate", p.x - w / 2, p.y - h * .36f, w, h); float al = .45f + .5f * e + .12f * Mathf.Sin(T * .05f); Seal(p, 112 * z, .37f, T * .002f, tone, al * .8f, 5 + Mathf.Max(0, shown), (4 + 3 * e) * z, true);
            if (e > .2f) for (int i = 0; i < 11; i++) { float a = i * .571f + .2f, l = (e - .2f) * (90 + 120 * Hs(i + 3)), x = Mathf.Cos(a) * 128, y = Mathf.Sin(a) * 47; for (int j = 1; j <= 4; j++) { float q = a + (Hs(i * 7 + j) - .5f) * 1.3f, nx = x + Mathf.Cos(q) * l / 4, ny = y + Mathf.Sin(q) * l / 4 * .42f; Line(new Vector2(p.x + x * z, p.y + y * z), new Vector2(p.x + nx * z, p.y + ny * z), 3.2f * e * z, tone, .75f * e, true); x = nx; y = ny; } }
        }
        void Chain(Vector2 a, Vector2 b, float sag, float hot, float sh)
        {
            int n = Mathf.Max(5, Mathf.RoundToInt((b - a + new Vector2(0, sag * .6f)).magnitude / 8.5f)); var o = Hp(BX, BY); float z = o.z; Vector2 P(float t) { var q = Vector2.Lerp(a, b, t); q.y += sag * 4 * t * (1 - t) + Mathf.Sin(T * 1.1f + t * 9) * sh * Mathf.Sin(t * 3.14f); return new Vector2(o.x + (q.x - BX) * z, o.y + (q.y - BY) * z); }
            for (int i = 0; i < n; i++) { Vector2 p = P((i + .5f) / n), q = P((i + 1f) / n); float an = Mathf.Atan2(q.y - p.y, q.x - p.x), ry = (i % 2 > 0 ? 1.4f : 3.9f) * z; Ring(p.x, p.y, 6.4f * z, ry, 2.3f * z, Ink, 1, an); Ring(p.x, p.y, 6.4f * z, ry, 1.25f * z, Iron, 1, an); if (hot > .02f) Ring(p.x, p.y, 6.4f * z, ry, .9f * z, C(255, 90, 72), Mathf.Min(1, hot), an); }
        }
        void Post(Vector2 at, float rot, float hot)
        {
            var o = Hp(BX, BY); float z = o.z; var p = new Vector2(o.x + (at.x - BX) * z, o.y + (at.y - BY) * z); Oval(p.x, p.y, 26 * z, 8 * z, Color.black, .6f); var t = Art.Hub("map_post"); float h = 132 * z, w = h * t.width / t.height; Tex("map_post", p.x - w / 2, p.y - h + 4 * z, w, h, 1, null, rot, p); if (hot > .02f) { var q = Draw.Rot(new Vector2(p.x, p.y - 88 * z), p, rot); Glow(q.x, q.y, 34 * z, 34 * z, C(255, 70, 50), hot * .8f); }
        }
        void Links(bool front)
        {
            int s = Mathf.Max(0, shown), n = ChainsOf(s); float h = Height(), bend = tilt * h * .45f; string pic = DemonPic(Hub.G.Demon, s);
            for (int i = 0; i < 4; i++) if (i > 1 == front) { int all = 0, bk = 0; for (int j = 0; j < n; j++) if (Hook[j] == i) { all++; if (Snapped(j, n, er)) bk++; } bool gone = all > 0 && bk == all; Post(new Vector2(BX, BY) + Posts[i], gone ? Mathf.Sign(Posts[i].x) * .10f : 0, gone ? 0 : .25f * pull + .5f * Mathf.Max(0, er - 40) / 60 * (.7f + .3f * Mathf.Sin(T * .08f + i))); }
            for (int j = 0; j < n; j++)
            {
                var q = Posts[Hook[j]]; if (Hook[j] > 1 != front) continue; float sg = Mathf.Sign(q.x), hi = j > 3 ? .50f : .26f; var A = new Vector2(BX + q.x - sg * 6, BY + q.y - 92 + (j > 3 ? 34 : 0)); if (Snapped(j, n, er)) { Chain(A, new Vector2(A.x - sg * (10 + 3 * Mathf.Sin(T * .05f + j)), BY + q.y - 6), 0, 0, 0); continue; }
                float ten = Mathf.Min(1, .25f + er / 130 + pull * .5f); var B = new Vector2(BX + sg * h * Edge(pic, sg, hi) * .80f + bend * hi * 2, BY - h * hi + 6); Chain(A, B, 34 * (1 - ten) + 4, Mathf.Max(0, er - 40) / 75 + pull * .25f, pull * 3); if (front) { var o = Hp(BX, BY); float z = o.z, x = o.x + (B.x - BX) * z, y = o.y + (B.y - BY) * z; Ring(x, y, 9 * z, 6 * z, 3 * z, Ink, 1); Ring(x, y, 9 * z, 6 * z, 1.5f * z, Iron, 1); }
            }
        }
        float Flash => ev > 0 ? ev < 75 ? ev / 75f * (ev / 75f) : Mathf.Exp(-(ev - 75) / 16f) : 0;
        float Grown() { float g = ev > 0 ? ev < 75 ? 1 + .04f * Mathf.Sin(ev * 1.7f) * ev / 75 : 1 + .22f * Mathf.Exp(-(ev - 75) / 14f) * Mathf.Cos((ev - 75) * .22f) : 1; return Height() * g; }
        /// <summary>그림의 점을 발끝을 기준으로 한 자리로 옮긴다. 위로 갈수록 크게 흔들린다.</summary>
        Vector2 Bend(Vector2 p, float w, float h, float k) { float u = 1 - p.y / h, sq = .02f * Mathf.Sin(T * .05f), x = (p.x - w / 2) * (1 + sq), y = (h - p.y) * (1 - sq), lag = (-tilt * .5f * h + .012f * h * Mathf.Sin(T * .045f)) * u * u; return new Vector2((x + lag) * k, -y * k); }
        float silZ;
        void PreDemon()
        {
            int s = Mathf.Max(0, shown), d = Hub.G.Demon; string n = DemonPic(d, s); var t = Art.Hub(n); float h = Grown(); silZ = Mathf.Min(3, 335 / h, 385f * t.height / (t.width * h)); float k = h / t.height * silZ, X1 = 1280f / 420, Y1 = 720f / 420;
            D.Target(sil, true); D.Sprite("hub_" + n, p => { var q = Bend(p, t.width, t.height, k); return new Vector2((210 + q.x) * X1, (360 + q.y) * Y1); }, mat, 4);
            var c = Art.Hex(Hub.D.color); float mx = Mathf.Max(c.r, c.g, c.b), e = Mathf.Min(1, .10f + er / 100 * .9f + (ev > 0 ? .35f * Flash : 0)); int st = auraFor != d ? 70 : Mathf.Clamp(T - simmed, 0, 3); if (auraFor != d) foreach (var r in new[] { a0, a1 }) { cb.SetRenderTarget(r); cb.ClearRenderTarget(false, true, Color.clear); } auraFor = d; simmed = T; D.Block.SetVector("_Col", c / mx * .92f); D.Block.SetVector("_B", new Vector4(h * silZ / 420, 0)); D.Block.SetTexture("_Sil", sil);
            for (int i = st; i > 0; i--) { D.Block.SetVector("_A", new Vector4((T - i) / 60f, e, d, 0)); D.Target(a1, false); D.Block.SetTexture("_Old", a0); D.Full(aura, 0); (a0, a1) = (a1, a0); } D.Block.SetVector("_A", new Vector4(T / 60f, e, d, Flash)); D.Block.SetTexture("_Old", a0);
        }
        void Beast(Color tone, float fade)
        {
            Flush(); var p = Hp(BX, BY); int s = Mathf.Max(0, shown); string n = DemonPic(Hub.G.Demon, s); var t = Art.Hub(n); float h = Grown(), k = h / t.height * p.z, w = 420 / silZ * 1.9f * p.z, fl = Flash, x = p.x - w / 2, y = p.y - w * .8f; Oval(p.x, p.y, h * .34f * p.z, h * .09f * p.z, Color.black, .7f * fade); Flush(); D.Quad(new Vector2(x, y + w), new Vector2(x + w, y + w), new Vector2(x, y), new Vector2(x + w, y), Color.white, fade, 0); D.Flush(aura, 1);
            void Body(Vector2 o, int pass) => D.Sprite("hub_" + n, q => new Vector2(p.x, p.y) + Bend(q, t.width, t.height, k) + o, mat, pass);
            // 악마 색으로 얇은 역광을 두른다. 어두운 몸이 배경에 묻히지 않게 한다
            D.Block.SetVector("_Tint", new Color(tone.r, tone.g, tone.b, (.16f + .22f * er / 100) * fade)); foreach (var o in new[] { new Vector2(-2.2f, -1.6f), new Vector2(2.2f, -1.6f), new Vector2(0, -2.8f) }) Body(o * p.z, 5);
            float dk = Close && push > 0 ? Mathf.Clamp01(push * .35f) : 0; D.Block.SetVector("_Tint", new Color(1, 1, 1, fade)); D.Block.SetVector("_Flat", new Color(.012f, .008f, .02f, Mathf.Max(fl * .95f, dk))); Body(Vector2.zero, 0); D.Block.SetVector("_Tint", Color.white); D.Block.SetVector("_Flat", Color.clear);
            if (ev > 0) { for (int i = 0; i < 3; i++) { float q = (ev - 75 - i * 7) / 42f; if (q > 0 && q < 1) Ring(p.x, p.y, (60 + 300 * q) * p.z, (22 + 110 * q) * p.z, (8 * (1 - q) + .5f) * p.z, tone, (1 - q) * (1 - q), 0, true); } Glow(p.x, p.y - h * .5f * p.z, h * 1.3f * p.z, h * 1.3f * p.z, tone, fl * .8f); Flush(); }
        }
    }
}
