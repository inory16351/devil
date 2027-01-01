using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using static Pact.Draw;

namespace Pact
{
    /// <summary>전투를 화면에 그린다. 규칙은 Battle이 맡고, 여기서는 보이는 것만 다룬다.</summary>
    public sealed class BattleView
    {
        readonly Battle B; readonly Draw D = new Draw(); readonly Sound snd; readonly HeroRig hero = new HeroRig(); readonly Dictionary<int, FoeRig> foes = new Dictionary<int, FoeRig>(); readonly CommandBuffer cb = new CommandBuffer { name = "전투" }; readonly System.Random rnd = new System.Random(11);
        public RenderTexture Out; RenderTexture tC, tD, tS, tL, tG, b1, b1b, b2, b2b; readonly Material mChar, mWorld, mPaint, mStroke, mForm, mGlow, mPost; Texture2D roomTex;
        sealed class Fx { public bool old; public FxEvent e; public float t, end, x, y, z; public Color c, hot, rim; }
        sealed class Form { public FormEvent e; public float t, seed; }
        sealed class Bit { public int k; public float x, y, z, vx, vy, vz, dr = .92f, gr, a = 1, t, l, w, h, seed; public Color c; public bool snow, cool; }
        sealed class Glow { public float x, z, r, w, t, l; public Color c; }
        sealed class Ghost { public float x, z, t, seed, dx, dz; public string dir; public int f; }
        sealed class Dry { public bool bolt; public float x, z, r, t, l, seed, ax, az, len; }
        sealed class Prop { public float thin; public string k; public float x, z, s, w; public int m; public bool gate; public Field seal; public float up = 1; }
        struct Light { public float x, z, r, w; public Color c; public Light(float x, float z, float r, float w, Color c) { this.x = x; this.z = z; this.r = r; this.w = w; this.c = c; } }
        readonly List<Fx> fx = new List<Fx>(); readonly List<Form> forms = new List<Form>(); readonly List<Bit> bits = new List<Bit>(); readonly List<Glow> glows = new List<Glow>(); readonly List<Ghost> ghosts = new List<Ghost>(); readonly List<Dry> dry = new List<Dry>(); readonly List<Prop> props = new List<Prop>(), seals = new List<Prop>(); List<Prop> candles = new List<Prop>();
        float impact, trauma, kickX, kickY, zoom, zx, zz, flash, flX, flZ, des, hurt, ca, shadowIn = 1, camX, camZ, hudT; Color flC; Vector4 wave = new Vector4(0, 0, -999, 0); float waveT = 99, waveX, waveZ, waveS;

        static Color C(float r, float g, float b) => new Color(r, g, b, 1);
        static readonly Color[] DemonC = { C(1.5f, .1f, .06f), C(1.35f, .82f, .16f), C(.74f, .6f, .47f), C(1.35f, .34f, .14f), C(.52f, .42f, 1.5f), C(.42f, .24f, 1.5f), C(1.5f, .3f, 1.1f), C(.2f, .9f, 1.4f), C(.6f, 1.35f, .24f), C(1.5f, .46f, .14f) }, DemonH = { C(1.4f, .16f, .1f), C(1.2f, .75f, .2f), C(.9f, .74f, .55f), C(1.1f, .4f, .2f), C(.55f, .5f, 1.2f), C(.5f, .34f, 1.25f), C(1.2f, .36f, .9f), C(.28f, .8f, 1.15f), C(.6f, 1.1f, .3f), C(1.2f, .5f, .2f) }, HotC = { C(1.6f, .8f, .2f), C(1.65f, 1.25f, .4f), C(1.12f, 1, .8f), C(1.55f, .8f, .34f), C(.75f, .95f, 1.7f), C(.95f, .8f, 1.7f), C(1.7f, .95f, 1.45f), C(.8f, 1.4f, 1.7f), C(1.15f, 1.6f, .7f), C(1.7f, 1, .5f) };
        // 이펙트 색: 허기, 탐욕, 게으름, 원한, 외로움, 패링, 회피, 적의 공격, 쓰러짐, 흙먼지, 정예 표시, 패링할 수 없는 공격
        static Color X(int h, float k) { float f(int v) => v / 255f * k; return C(f(h >> 16 & 255), f(h >> 8 & 255), f(h & 255)); }
        static readonly Color[] Body = { X(0xff1226, 1), X(0xff9a00, 1), X(0xff8010, 1), X(0xff3a10, 1), X(0x7a30ff, 1.1f), X(0xff1230, 1), X(0x1f5cff, 1.1f), X(0xff5a1a, 1), X(0xe0146a, 1), X(0x5a6c9a, .8f), X(0xc01028, .7f), X(0xa02cff, 1.15f), X(0x5a2cff, 1.1f), X(0xff2ab8, 1), X(0x14a8e0, 1), X(0x5ed018, 1), X(0xff4a14, 1) },
            Tint = { X(0xff8a70, 1), X(0xffe070, 1), X(0xffd080, 1), X(0xffa070, 1), X(0xc0a0ff, 1), X(0xff90a0, 1), X(0x7fd0ff, 1), X(0xffb080, 1), X(0xff90c0, 1), X(0xa8b8dc, .8f), X(0xff6050, .6f), X(0xe0b0ff, 1), X(0xb8a0ff, 1), X(0xffb0e4, 1), X(0xa0ecff, 1), X(0xd0ff90, 1), X(0xffb890, 1) },
            Rim = { X(0xffb040, 1), X(0xff2a7a, 1), X(0xfff0c0, 1), X(0x40e0ff, 1), X(0x50ffd8, 1), X(0xffc850, 1), X(0x9a4dff, 1), X(0xffe0b0, 1), X(0xffc850, 1), X(0xc8d4f0, .8f), X(0xff6050, .6f), X(0xf0d0ff, 1), X(0xff4a7a, 1), X(0xffd870, 1), X(0x8a8cff, 1), X(0xff4a90, 1), X(0xffe060, 1) };
        static readonly Color Ember = C(1, .3f, .05f), Cyan = C(.16f, .62f, 1), Blood = C(.95f, .05f, .1f), Gold = C(1, .42f, .08f), Paint = C(.8f, .085f, .045f), Dread = C(.42f, .07f, .95f); // 보라는 패링할 수 없는 공격
        static Color Warn(Foe f) => f.NoParry ? Dread : Paint; static float Wide(Foe f) => (float)Battle.Enemies[(int)f.Kind].Line * (f.Boss ? 1.5f : 1);
        static readonly Color[] SkyA = { C(.045f, .055f, .12f), C(.035f, .03f, .035f), C(.045f, .028f, .038f), C(.03f, .03f, .042f) }, SkyB = { C(.25f, .31f, .47f), C(.32f, .25f, .13f), C(.24f, .155f, .15f), C(.27f, .23f, .16f) }, GroundA = { C(.95f, 1.06f, 1.3f), C(1.12f, .98f, .8f), C(1.25f, 1.02f, .92f), C(1.2f, 1.1f, .88f) }, GroundB = { C(.8f, .9f, 1.15f), C(.62f, .55f, .55f), C(1.08f, .93f, .88f), C(.95f, .92f, .85f) };
        public bool BodyOut => forms.Any(f => f.e.Rise);
        public bool FormOut => forms.Any(f => f.t > 3 && f.t < 40); public Vector3 FormAt { get { var f = forms.OrderByDescending(o => o.e.Scale).First(); f.e.At(f.t, out _, out _, out double x, out _, out _, out _); return D.Proj((float)x, 60, (float)f.e.Z); } }
        public bool FoulOut => B.Waves.Count > 0 || B.Shots.Count > 0 || fx.Any(e => Foul(e.e) && e.t >= 1 && e.t < 12);
        public bool DemonOut => forms.Count > 0 || fx.Any(e => e.e.Pri > 1 && e.t >= 0); public Vector3 Project(double x, double y, double z) => D.Proj((float)x, (float)y, (float)z);
        const float Tail = 26; int K => (int)B.Kind; float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

        public BattleView(Battle b, Sound s, int height = 1080)
        {
            B = b; snd = s; Material New(string n) => new Material(Resources.Load<Shader>("Shaders/" + n)); mChar = New("Char"); mWorld = New("World"); mPaint = New("Paint"); mStroke = New("Stroke"); mForm = New("Form"); mGlow = New("Glow"); mPost = New("Post");
            int w = height * 16 / 9; RenderTexture RT(int x, int y, RenderTextureFormat f) { var t = new RenderTexture(x, y, 0, f, RenderTextureReadWrite.Linear) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp }; t.Create(); return t; }
            tC = RT(w, height, RenderTextureFormat.ARGB32); tD = RT(w, height, RenderTextureFormat.ARGB32); tS = RT(w, height, RenderTextureFormat.ARGB32); tL = RT(w, height, RenderTextureFormat.ARGBHalf); tG = RT(w, height, RenderTextureFormat.ARGBHalf); Out = RT(w, height, RenderTextureFormat.ARGB32); b1 = RT(320, 180, RenderTextureFormat.ARGBHalf); b1b = RT(320, 180, RenderTextureFormat.ARGBHalf); b2 = RT(160, 90, RenderTextureFormat.ARGBHalf); b2b = RT(160, 90, RenderTextureFormat.ARGBHalf);
            roomTex = new Texture2D(Room.GX, Room.GZ, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            B.OnFx += AddFx; B.OnForm += e => forms.Add(new Form { e = e, seed = R(0, 40) }); B.OnSound += (n, v) => snd.Play(n, (float)v); B.OnShake += (t, x, y) => { if (!Options.Shake) return; trauma = Mathf.Max(trauma, (float)t); kickX = (float)x * 12; kickY = -(float)y * 9; }; B.OnZoom += (v, x, z) => { zoom = Mathf.Max(zoom, (float)v); zx = (float)x; zz = (float)z; };
            B.OnLight += (t, v) => { flash = (float)v * (Options.Flash ? 1 : .3f); flC = ColorOf(t); flX = (float)B.P.X; flZ = (float)B.P.Z; }; B.OnRoom += BuildRoom; B.OnHero += OnHero; B.OnHit += OnHit;
        }
        public void Dispose() { foreach (var t in new[] { Out, tC, tD, tS, tL, tG, b1, b1b, b2, b2b }) { t.Release(); UnityEngine.Object.Destroy(t); } UnityEngine.Object.Destroy(roomTex); cb.Release(); }

        Color ColorOf(Tone t) => t == Tone.Dodge ? Cyan : t == Tone.Danger ? Ember : t == Tone.Dread ? Dread * 1.4f : t == Tone.Elite ? C(1.1f, .1f, .06f) : DemonH[K];
        static bool Foul(FxEvent e) => e.Tone == Tone.Danger || e.Tone == Tone.Dread;
        void AddFx(FxEvent e)
        {
            if (!Art.Fx.ContainsKey(e.Name) && (e.Name == "eink" || e.Name == "ebolt")) { e.Size *= e.Ground ? 1 : .7; e.Name = "ring"; e.Ground = true; }
            if (e.Name == "gaze" && !Art.Fx.ContainsKey("gaze")) e.Name = "gloom"; // 질투의 눈은 아직 시트가 없다
            if (!Art.Fx.ContainsKey(e.Name)) return;
            if (e.Name == "ring" && e.Tone == Tone.Danger && B.P.State == HeroState.Dodge) return;
            bool foul = Foul(e); // 적의 공격은 악마의 이펙트를 밀어내지도, 밀려나지도 않는다 // 피하는 순간에는 회피 이펙트만 남긴다
            // 한자리에서는 이펙트 하나만 또렷하게 보인다. 새로 들어온 공격이 주인공이고 먼저 있던 것은 빨리 물러난다
            if (!foul && !e.Ground && e.Hold <= 0 && e.Name != "crown")
            {
                bool Near(Fx o, float d) => !Foul(o.e) && !o.e.Ground && o.e.Hold <= 0 && o.e.Name != "crown" && M.Hypot(o.x - e.X, (o.z - e.Z) * 1.3) < d;
                if (e.Name == "hit" && fx.Any(o => o.e.Name != "hit" && o.e.Name != "clash" && o.e.Name != "flow" && o.t < 9 && Near(o, 120))) return;
                if (e.Delay <= 0) foreach (var o in fx) if (o.t > 4 && Near(o, e.Name == "flow" ? 60 : 130)) o.old = true;
            }
            var w = Art.Fx[e.Name]; var q = new Fx { e = e, t = -(float)e.Delay, x = (float)e.X, y = (float)e.Y, z = (float)e.Z, end = w.b == 0 ? Mathf.Clamp(e.Pri == 1 && !e.Ground ? (float)e.Life * .8f : (float)e.Life * 1.5f + 6, 24, e.Name == "harden" ? 96 : 62) : (float)e.Life * (w.b / (float)w.f + Tail / 24) };
            switch (e.Tone) { case Tone.Parry: q.c = Blood; q.hot = HotC[K]; break; case Tone.Dodge: q.c = C(.2f, .52f, 1.9f); q.hot = C(.55f, 1, 2); break; case Tone.Danger: q.c = C(1.1f, .3f, .05f) * .85f; q.hot = C(1.6f, 1, .3f); break; case Tone.Elite: q.c = C(1.1f, .1f, .06f); q.hot = C(1.6f, .5f, .2f); break; default: q.c = DemonC[K] * .86f; q.hot = HotC[K]; break; }
            if (w.b == 0) // 시안에서 정한 세 가지 색. 흰 중심은 셰이더가 넣는다
            {
                int i = e.Tone == Tone.Parry ? 5 : e.Tone == Tone.Dodge ? 6 : e.Tone == Tone.Danger || e.Tone == Tone.Elite ? 7 : K > 4 ? K + 7 : K; if (e.Name == "burst") i = 8; if (e.Tone == Tone.Elite) i = 10; if (e.Tone == Tone.Dread) i = 11; if (e.Name == "dust") i = 9; q.c = Body[i]; q.hot = Tint[i]; q.rim = Rim[i]; if (e.Pri == 1) { q.c *= .85f; q.hot *= .7f; q.rim *= .8f; q.c.a = q.hot.a = q.rim.a = 1; } if (e.Hold > 0 || e.Name == "dust") { q.hot = Color.Lerp(q.c, q.hot, e.Name == "nail" ? .8f : .4f); q.rim.a = 2; } if (e.Name == "maw") q.hot = Color.Lerp(q.c, q.hot, .35f); if (e.Name == "pool" || e.Name == "puddle") q.c.a = e.Hold > 0 ? .5f : .8f;
            }
            else if (e.Pri == 1) { q.c *= .84f; q.hot *= .84f; } fx.Add(q); if (!e.Ground && e.Delay <= 0 && e.Name != "nail" && e.Name != "crown") glows.Add(new Glow { x = q.x, z = q.z, r = (float)e.Size * 6.5f, w = .5f, l = 18, c = ColorOf(e.Tone) });
        }
        // 맞은 자리에 불꽃을 튀기고 적을 뒤로 젖힌다. 세게 맞으면 바닥 먼지가 일고, 쓰러지면 조각으로 터진다
        void OnHit(Foe f, double power, string by, bool end)
        {
            bool par0 = by == "parry" || by == "last"; float x = (float)f.X, z = (float)f.Z, p = (float)power, dx = x - (float)B.P.X, dz = z - (float)B.P.Z; var g = B.giant; if (g != null && par0) { dx = g.M; dz = 0; } float n = Mathf.Sqrt(dx * dx + dz * dz); if (n < 1) { dx = 1; n = 1; } dx /= n; dz /= n; bool par = by == "parry" || by == "last"; if (!foes.TryGetValue(f.Id, out var r)) foes[f.Id] = r = new FoeRig(); if (!par && !end && B.Frame - r.LastHit < 5) return; r.LastHit = B.Frame; r.Hit(dx, par ? 1 : .35f + .3f * p);
            void Add(string name, float size, float life, float y, bool ground = false, bool aim = true) { if (Art.Fx.ContainsKey(name)) AddFx(new FxEvent { Name = name, X = x + dx * 12, Y = y, Z = z - 14, Size = size, Life = life, Ground = ground, Tone = Tone.Demon, Flip = dx < 0 ? -1 : 1, Dx = dx, Dz = dz, Aimed = aim, Pri = 3 }); }
            if (by == "last" || !par) Add("hit", par ? 34 : 15 + 5 * p, par ? 26 : 16, 72 + (float)f.Y); // 패링 연계 중에는 악마의 공격만 보이고, 마지막 한 방에 그림자가 뜯겨 나온다 if (par) { Add("dust", 34, 30, 1, true, false); impact = Mathf.Max(impact, .8f); } if (end) { Add("burst", par ? 34 : 24, 32, 56, false, false); if (!par) Add("dust", 22, 26, 1, true, false); }
        }
        void OnHero(string s)
        {
            var P = B.P; float x = (float)P.X, z = (float)P.Z;
            if (s == "perfect" || s == "good") { impact = s == "perfect" ? 1 : .45f; if (Art.Fx.ContainsKey("dust")) AddFx(new FxEvent { Name = "dust", X = x - P.Fx * 12, Y = 1, Z = z, Size = s == "perfect" ? 34 : 24, Life = 30, Ground = true, Tone = Tone.Demon, Pri = 3 }); hero.Kick(P); ca = s == "perfect" ? .01f : .004f; if (s == "perfect") Sparks(x + (float)P.Fx * 60, 74, z + (float)P.Fz * 54, 16, DemonC[K], 12); foreach (var q in dry) q.t = Mathf.Max(q.t, q.l - 1); }
            else if (s == "just") { des = 1; ca = .01f; for (int i = 0; i < 30; i++) bits.Add(new Bit { x = (float)P.X0 + R(-150, 150), y = R(20, 120), z = (float)P.Z0 + R(-105, 105), vy = R(.2f, .8f), dr = .98f, l = 110, w = R(3, 6), c = Cyan, a = .9f, seed = R(0, 40) }); Sparks(x, 70, z, 18, Cyan, 16); glows.Add(new Glow { x = x, z = z, r = 520, w = 1.3f, l = 60, c = C(.25f, .62f, 1.4f) }); }
            else if (s == "hurt") { hurt = 1; ca = .008f; hudT = 30; Sparks(x, 80, z, 34, C(1, .2f, .1f), 15); waveX = x; waveZ = z; waveS = .5f; waveT = 0; }
        }
        void Sparks(float x, float y, float z, int n, Color c, float sp) { for (int i = 0; i < n; i++) { float a = R(0, 6.28f), v = Mathf.Pow(R(.12f, 1), 1.4f) * sp; bits.Add(new Bit { k = 1, x = x, y = y, z = z, vx = Mathf.Cos(a) * v, vz = Mathf.Sin(a) * v * .7f, vy = R(-.25f, 1) * v * .7f, gr = .18f, dr = .93f, l = R(14, 34), h = R(.8f, 1.9f), c = c, a = R(1, 1.8f), cool = true }); } }

        // ---------- 방 꾸미기 ----------
        void BuildRoom()
        {
            var o = B.Room; var px = new Color32[Room.N]; for (int i = 0; i < Room.N; i++) px[i] = new Color32((byte)Mathf.Clamp((float)(.5 + o.D[i] / 400) * 255, 0, 255), 0, 0, 255); roomTex.SetPixels32(px); roomTex.Apply(false);
            props.Clear(); fx.Clear(); forms.Clear(); bits.Clear(); glows.Clear(); ghosts.Clear(); dry.Clear(); foes.Clear(); var G = o.R; string me(int k) => "r" + B.Region + "_" + k; camX = (float)B.P.X; camZ = (float)B.P.Z + 60; seals.Clear();
            void Add(string k, double x, double z, double s, double w, int m = 0, bool gate = false) => props.Add(new Prop { k = k, x = (float)x, z = (float)z, s = (float)s, w = (float)w, m = m != 0 ? m : G.Next() < .5 ? 1 : -1, gate = gate });
            double ox = 0, oz = 0, fa = 1, fc = 1; // 지금 꾸미는 필드의 가운데와 크기
            void Fit(string[] ks, double s, double w, double f0, double f1, Func<double, double, bool> ok = null)
            {
                ks = ks.Where(Art.Has).ToArray(); if (ks.Length == 0) return;
                for (int t = 0; t < 160; t++) { double hw = Art.Images[ks[0]].w * Art.Images[ks[0]].k * s * .25; f0 = Math.Max(f0, 26); double u = (G.Next() - .5) * 2.5 * fa, v = (G.Next() - .5) * 2.6 * fc, x = ox + u, z = oz + v, f = o.Edge(x, z); if (f < f0 || f > Math.Max(f1, 84) || o.Edge(x - hw, z) < 22 || o.Edge(x + hw, z) < 22 || o.Edge(x, z - 24) < 16 || ok != null && !ok(u, v) || o.Path(x, z) < w * .22 && M.Hypot(u / fa, v / fc) > .7 || o.Exits.Any(e => M.Hypot(e[0] - x, (e[1] - z) * .8) < w * .5 + 150) || M.Hypot(o.Entry[0] - x, o.Entry[1] - z) < w * .4 + 130 || props.Any(p => M.Hypot(p.x - x, (p.z - z) * 1.5) < (w + p.w) * .56)) continue; Add(ks[(int)(G.Next() * ks.Length)], x, z, s * (.88 + G.Next() * .24), w); return; }
            }
            foreach (var e in o.Exits) if (Art.Has(me(1))) Add(me(1), e[0], e[1] + 8, 1.36, 240, 1, true);
            double[] sz = { 0, 0, 1.25, 1.05, 0, 1.5, 1.15 }; bool Back(double x, double z) => z > 40;
            foreach (var q in o.Fields)
            {
                ox = q.X; oz = q.Z; fa = q.A; fc = q.C; bool fight = q.Fight;
                if (!fight) { string k = q.Kind == RoomKind.Rest ? "r0_6" : q.Kind == RoomKind.Memory ? "r3_5" : q.Kind == RoomKind.Event && q.Event >= 0 ? B.Deck[q.Event].p : "altar"; if (q.Kind == RoomKind.Event && k != "altar") Add(k, ox, oz, k == "candle" ? .9 : 1.3, 200, 1); else Add(k, ox, oz, q.Kind == RoomKind.Rest ? 1.1 : q.Kind == RoomKind.Memory ? 1.5 : 1, 260, 1); for (int i = 0; i < 5; i++) { double a = Math.PI * (.1 + i * .4); Add("candle", ox + Math.Cos(a) * 250, oz + Math.Sin(a) * 150, .5, 90); } }
                foreach (int k in new[] { 2, 3, 5, 6 }) Fit(new[] { me(k) }, sz[k], 210, 6, 70, Back); if (fight) for (int i = 0; i < 5; i++) Fit(new[] { me(2), me(5), me(6), me(3) }, 1.05, 190, 4, 60, Back);
                for (int i = 0; i < (fight ? 6 : 2); i++) Fit(new[] { "tree", "column", "fence", "grave1", "grave2" }, 1.35, 150, 4, 60, Back); for (int i = 0; i < 5; i++) Fit(new[] { me(4) }, .82, 150, 2, 46); for (int i = 0; i < 3; i++) Fit(new[] { "grave1", "grave2" }, .9, 120, 4, 50);
                for (int i = 0; i < 5; i++) Fit(new[] { "candle" }, .47, 230, 64, 260, (x, z) => M.Hypot(x / fa, z / fc) > .6); for (int i = 0; i < 7; i++) Fit(new[] { "grass", "thistle" }, .52, 90, 4, 50);
                // 싸움이 벌어지면 길목마다 가시덤불이 솟아 길을 막는다
                if (fight) { var mouths = q.Mouths.ToList(); if (q == o.Fields[0]) mouths.Add(new[] { o.Entry[0], q.Z - q.C, 0, 1 }); foreach (var m in mouths) { double l = M.Hypot(m[2], m[3]), nx = -m[3] / l, nz = m[2] / l; for (int i = -6; i <= 6; i++) { double x = m[0] + nx * i * 34 + (G.Next() - .5) * 16, z = m[1] + nz * i * 30 + (G.Next() - .5) * 16; if (o.Edge(x, z) < 24) continue; var p = new Prop { k = "thistle", x = (float)x, z = (float)z, s = (float)(.72 + G.Next() * .22), w = 60, m = G.Next() < .5 ? 1 : -1, seal = q, up = 0 }; props.Add(p); seals.Add(p); } } }
            }
            // 길가에도 풀과 촛불을 드문드문 둔다
            foreach (var q in o.Fields) if (q.Bend != null) { ox = q.Bend[0]; oz = q.Bend[1]; fa = 420; fc = 260; for (int i = 0; i < 4; i++) Fit(new[] { "grass", "thistle", me(4) }, .55, 90, 4, 60); Fit(new[] { "candle" }, .45, 120, 30, 160); }
        }

        // ---------- 한 프레임 진행 ----------
        readonly Dictionary<int, FoeState> was = new Dictionary<int, FoeState>(); readonly List<Mark> marksWas = new List<Mark>();
        public void Step()
        {
            var P = B.P; float x0 = (float)P.X, z0 = (float)P.Z; marksWas.Clear(); marksWas.AddRange(B.Marks); int f0 = B.Frame; var room = B.Room; B.Tick(); if (B.Room != room) { x0 = (float)P.X; z0 = (float)P.Z; }
            bool frozen = B.Freeze > 0; float dt = frozen ? .22f : (float)B.TimeScale; trauma = Mathf.Max(0, trauma - .04f); kickX *= .78f; kickY *= .78f; ca *= .9f; if (hudT > 0) hudT--; foreach (var m in marksWas) if (m.Done) dry.Add(new Dry { bolt = m.Kind == MarkKind.Bolt, x = (float)m.X, z = (float)m.Z, r = (float)m.R, l = 34, seed = (float)m.Seed * 6 });
            if (!frozen)
            {
                zoom *= Mathf.Pow(.93f, dt); impact *= Mathf.Pow(.80f, dt); if (!(B.Slow > 0 || P.Window > 30)) des = Mathf.Max(0, des - .05f); hurt *= .93f; flash *= Mathf.Pow(.84f, dt); shadowIn = Mix(shadowIn, B.giant != null ? 0 : 1, (B.giant != null ? .35f : .09f) * dt); hero.Step(P, dt, B.Frame, 5f * (float)B.Hero.Speed, D, x0, z0);
                foreach (var f in B.Foes)
                {
                    if (!foes.TryGetValue(f.Id, out var r)) foes[f.Id] = r = new FoeRig(); r.Step(f, dt); was.TryGetValue(f.Id, out var w); if (w == FoeState.Wind && f.State == FoeState.Act && f.HasLine) dry.Add(new Dry { x = (float)f.Sx, z = (float)f.Sz, ax = (float)f.Ax, az = (float)f.Az, len = (float)f.Len0 + 30, r = (float)Battle.Enemies[(int)f.Kind].Line, l = 40, seed = (float)f.Phase });
                    if (w != f.State && f.State == FoeState.Dead) Sparks((float)f.X, 60, (float)f.Z, 14, DemonC[K], 9); was[f.Id] = f.State;
                }
                if (P.State == HeroState.Dodge && P.T < 13) { var l = ghosts.Count > 0 ? ghosts[ghosts.Count - 1] : null; if (l == null || l.t >= 20 || Vector2.Distance(new Vector2(l.x, l.z), new Vector2((float)P.X, (float)P.Z)) >= 150) ghosts.Add(new Ghost { x = (float)P.X, z = (float)P.Z, dx = (float)P.Dx, dz = (float)P.Dz, dir = P.Dir, f = Mathf.Max(1, HeroRig.DodgeFrame(P.T)), seed = R(0, 30) }); }
                foreach (var g in ghosts) g.t += dt; ghosts.RemoveAll(g => g.t >= 30); bool sn = B.Region == 0; if (B.Frame % 6 == 0) bits.Add(new Bit { x = (float)P.X + R(-1150, 1150), y = sn ? R(120, 260) : R(5, 120), z = (float)P.Z + R(-560, 560), vx = R(-.5f, .5f), vy = sn ? -R(.6f, 1.2f) : R(.1f, .5f), dr = 1, l = R(90, 170), w = sn ? R(2, 4.5f) : R(1.5f, 3.2f), c = sn ? C(.6f, .75f, 1) : Ember, a = .9f, seed = R(0, 40), snow = sn });
                { // 싸울 때는 필드 가운데를 함께 보고, 걸을 때는 가는 쪽을 조금 더 보여 준다
                    var sp = B.Spot; float hold = B.Locked ? .34f : 0, gx = Mix((float)P.X, (float)sp.X, hold) + (B.Locked ? 0 : (float)P.Mx * 26), gz = Mix((float)P.Z, (float)sp.Z, hold) + (B.Locked ? 0 : 50 + (float)P.Mz * 22); camX += (gx - camX) * .05f * dt; camZ += (gz - camZ) * .05f * dt; }
                foreach (var p in seals) p.up += ((B.Locked && p.seal == B.Spot ? 1 : 0) - p.up) * .16f * dt;
            }
            foreach (var g in glows) g.t += Mathf.Max(dt, .5f); glows.RemoveAll(g => g.t >= g.l); foreach (var g in dry) g.t += Mathf.Max(dt, 1); dry.RemoveAll(g => g.t >= g.l); foreach (var f in forms) f.t = f.e.Time >= 0 ? (float)f.e.Time : f.t + dt; forms.RemoveAll(f => f.t >= (float)f.e.Life); if (waveT < 22) waveT += Mathf.Max(dt, .5f);
            foreach (var e in fx)
            {
                if (Art.Fx[e.e.Name].b > 0) e.t += Mathf.Max(dt, .55f); else e.t += e.t < 0 ? Mathf.Max(dt, .55f) : frozen ? e.t < 2 ? 1 : e.t < 5 ? .05f : .35f : Mathf.Max(dt, .55f) * (e.old ? 2.6f : 1); var f = e.e.Follow; if (e.e.Hold > 0 && f == null) { e.x = (float)e.e.X; e.z = (float)e.e.Z; } // 분신의 고리는 분신을 따라간다. 멈춘 동안에는 가장 센 장면에 머문다
                if (f != null) { if (B.Foes.Contains(f) && f.State != FoeState.Dead) { e.x = (float)(f.X + e.e.Ox); e.y = (float)(f.Y + e.e.Oy); e.z = (float)(f.Z + e.e.Oz); } else e.e.Hold = 0; }
                if (e.e.Hold > 0) e.t = Mathf.Min(e.t, ((float)e.e.Hold + .5f) / 24 * (float)e.e.Life);
            }
            int many = 0; for (int i = fx.Count - 1; i >= 0; i--) if (fx[i].e.Pri == 1 && !fx[i].e.Ground && fx[i].e.Hold <= 0 && ++many > 4) fx[i].old = true; // 저절로 나가는 공격이 겹치면 먼저 나온 것부터 빨리 거둔다
            fx.RemoveAll(e => e.t >= e.end);
            foreach (var b in bits) { b.t += dt; b.x += b.vx * dt; b.y += b.vy * dt; b.z += b.vz * dt; float q = Mathf.Pow(b.dr, dt); b.vx *= q; b.vz *= q; b.vy = b.vy * q - b.gr * dt; if (b.y < 2 && b.gr > 0) { b.y = 2; b.vy *= -.42f; b.vx *= .7f; } } bits.RemoveAll(b => b.t >= b.l);
        }

        // ---------- 그리기 ----------
        static float FrameOf(Fx e) { var w = Art.Fx[e.e.Name]; if (w.b == 0) { float t = Mathf.Max(0, e.t); if (e.e.Name == "flow") return t < 9 ? t * .5f : 4.5f + (t - 9) / (e.end - 9) * 31; if (e.e.Name == "ring" && e.e.Tone != Tone.Demon) return 15 + Mathf.Min(1, t / e.end) * 20; if (t < 5) return t; if (e.e.Name == "harden") { float B = e.e.Life > 60 ? 42 : 15; return t < B ? 5 + (t - 5) / (B - 5) * 11 : 16 + (t - B) / Mathf.Max(1, e.end - B) * 19; } float n = 5 + (t - 5) / (e.end - 5) * 30.5f; return e.e.Hold > 0 && (e.e.Name == "pool" || e.e.Name == "puddle") && t > 20 ? n + 1.5f * Mathf.Sin(e.x + Time.frameCount * .04f) : n; } float f = Mathf.Max(0, e.t / (float)e.e.Life * w.f); if (f <= w.b) return f; float u = Mathf.Min(15.999f, (f - w.b) / (Tail * w.f / 24) * 16); int i = (int)u; return Mix(w.m[i], w.m[i + 1], u - i); }
        (float s, float x, float f) LightAt(float x, float z, List<Light> L, int from = 0)
        { float s = 0, sx = 0, fr = 0; for (int i = from; i < L.Count; i++) { var l = L[i]; float d = Mathf.Sqrt((x - l.x) * (x - l.x) + (z - l.z) * (z - l.z)), w = l.w * Mathf.Pow(Mathf.Max(0, 1 - d / l.r), 1.4f); s += w; sx += w * Mathf.Clamp((l.x - x) / 70, -1, 1); fr += w * (l.z < z + 25 ? 1 : .25f); } return (s, s > 0 ? sx / s : 0, s > 0 ? fr / s : 1); }
        Color Air() { var c = SkyB[B.Region]; float l = Mathf.Max(c.r, Mathf.Max(c.g, c.b)); return C(.35f + .65f * c.r / l, .35f + .65f * c.g / l, .35f + .65f * c.b / l); }
        void PaintProp(Prop p, float shX, float shZ, bool shadow, int pass)
        {
            var m = Art.Images[p.k]; float w = m.w * m.k, h = m.h * m.k, k = p.s * .5f * (p.seal != null ? Draw.Out(Mathf.Clamp01(p.up)) : 1); var b = D.Proj(p.x, 0, p.z); float dx = p.x - (float)B.P.X, sw = p.k == "grass" || p.k == "thistle" ? Mathf.Sin(B.Frame * .03f + p.x) * .05f + Mathf.Clamp(dx / 60, -1, 1) * Mathf.Exp(-(float)M.Hypot(dx, p.z - B.P.Z) / 40) * .4f : 0;
            D.Sprite(p.k, q => { float u = h - q.y, x = ((q.x - w / 2) * p.m + u * sw) * k, y = u * k; if (shadow) { var s = D.Proj(p.x + x + shX * y, 0, p.z + shZ * y); return s; } return new Vector2(b.x + x * b.z, b.y - y * b.z); }, mChar, pass);
        }
        void DodgeSprite(string dir, int f, float x, float z, float lift, float ox, float oy, int pass) { var m = Art.Images["ds_" + dir + "_" + f]; float w = m.w * m.k, h = m.h * m.k; var b = D.Proj(x, 0, z); D.Sprite("ds_" + dir + "_" + f, q => new Vector2(b.x + (q.x - w / 2) * .38f * b.z + ox, b.y - ((h - q.y) * .38f + lift * .8f) * b.z + oy), mChar, pass); }

        public void Render()
        {
            var P = B.P; int frame = B.Frame; float px = (float)P.X, pz = (float)P.Z; int g = B.Region; var G = B.giant; float dim = Mathf.Max(G != null ? (float)G.Dim : 0, impact * (Options.Flash ? .62f : .25f)), T = (float)P.T; float hp = P.Hp / (float)P.Max;
            float tr = trauma * trauma, zk = Mathf.Min(.6f, zoom * 2.4f); D.Zoom = (1 + zoom) * BaseZoom; D.CamX = Mix(camX, zx, zk); D.CamZ = Mix(camZ, zz, zk); D.OffX = tr * 20 * Mathf.Sin(frame * 2.1f) + kickX * .7f; D.OffY = tr * 15 * Mathf.Sin(frame * 2.7f + 1) + kickY * .7f;
            cb.Clear(); D.Begin(cb); D.Block.Clear(); float fk = .92f + .08f * Mathf.Sin(frame * .31f) * Mathf.Sin(frame * .17f), jp = B.Freeze > 0 && P.State == HeroState.Hurt ? Mathf.Sin(frame * 2.6f + B.Freeze * 2.6f) * 5 : 0; var rig = hero.Build(D, hero.Now, px + jp, pz, 0, false, null); float lz = hero.LampBehind ? pz + 14 : pz - 26; var q0 = D.Proj(px, 0, pz); float lx = px + (rig.lamp.x - q0.x) / q0.z, lb = (P.State == HeroState.Parry && T < 13 ? .8f : 0) + (P.State == HeroState.Command ? .9f * Mathf.Exp(-T * .1f) : 0);
            candles = props.Where(p => p.k == "candle").OrderBy(p => Mathf.Abs(p.x - D.CamX) + Mathf.Abs(p.z - D.CamZ - 60) * 1.4f).Take(14).ToList();
            // 빛
            var L = new List<Light> { new Light(lx, lz, 430 + lb * 130, (1.25f + lb) * fk * (.7f + .3f * hp), C(1.25f, .8f, .42f)) }; if (B.Open > 0) foreach (var e in B.Room.Exits) L.Add(new Light((float)e[0], (float)e[1] - 20, 330, 1.1f * Mathf.Clamp01((float)B.Open / 30), C(1.25f, .62f, .26f)));
            foreach (var q in glows.OrderByDescending(q => q.w * Mathf.Pow(1 - q.t / q.l, 1.5f)).Take(3)) L.Add(new Light(q.x, q.z, q.r, q.w * Mathf.Pow(1 - q.t / q.l, 1.5f), q.c)); if (flash > .04f) L.Add(new Light(flX, flZ, 760, flash * .75f, C(.2f + flC.r, .2f + flC.g, .2f + flC.b))); foreach (var f in B.Foes) if (f.State == FoeState.Wind) L.Add(new Light((float)f.X, (float)f.Z - 20, 190, .7f * Mathf.Clamp01((float)(f.T / Battle.Enemies[(int)f.Kind].Wind)), C(1.2f, .16f, .1f)));
            for (int i = 0; i < candles.Count; i++) L.Add(new Light(candles[i].x, candles[i].z - 14, 240, .62f * (.9f + .1f * Mathf.Sin(frame * .23f + i * 2)), C(1.2f, .62f, .28f))); if (L.Count > 8) L.RemoveRange(8, L.Count - 8);

            bool In(Prop p) => Mathf.Abs(p.x - D.CamX) * D.Proj(p.x, 0, p.z).z < 800 && p.z - D.CamZ > -900 && p.z - D.CamZ < 2600 && p.up > .03f; var shown = props.Where(In).ToList();
            // 그림자
            D.Target(tS, true); D.Block.SetVector("_Tint", new Vector4(.55f, 0, 0, 1)); foreach (var p in shown) PaintProp(p, .42f, .24f, true, 1);
            foreach (var f in B.Foes) if (f.State != FoeState.Grab && f.State != FoeState.Spawn && f.State != FoeState.Dead && foes.TryGetValue(f.Id, out var r)) { r.Pose(f, frame, B); float fx0 = (float)f.X, fz0 = (float)f.Z; r.Paint(f, 0, (x, y) => D.Proj(fx0 + x + .42f * y, 0, fz0 + .24f * y), (n, fn) => D.Sprite(n, fn, mChar, 1)); }
            if (shadowIn > .03f) { float m = hero.Mirror, sX = .38f * m, sZ = -.78f; D.Block.SetVector("_Tint", new Vector4(0, 1.1f * shadowIn, 0, 1)); D.Sprite("G1", p => { float y = (p.y - 465) * .66f, x = ((p.x - 293) * .66f + Mathf.Sin(y * .03f + frame * .05f) * 5 * Ss(0, -200, y)) * (sX > 0 ? -1 : 1), u = -y; return D.Proj(px + x + sX * u, 0, pz + sZ * u); }, mChar, 1); }
            foreach (var p in shown) if (!p.gate) { var m = Art.Images[p.k]; D.Floor(p.x, 0, p.z - 2, m.w * m.k * p.s * .25f * 1.15f, C(1.5f, 0, 0), 1, 0, 0, 0, 0, .34f); } // 소품 밑면이 땅에 닿는 그늘
            D.Floor(px, 0, pz, 44, C(1, 0, 0), 1, 0); foreach (var f in B.Foes) { float sh = (float)Battle.Enemies[(int)f.Kind].Shadow * (f.Boss ? (float)Battle.BossSize : 1); if (f.State == FoeState.Spawn || f.State == FoeState.Dead) { float t = (float)f.T, k = f.State == FoeState.Spawn ? Mathf.Clamp01(t / 8) * Mathf.Clamp01((40 - t) / 10) : Mathf.Clamp01((t - 10) / 8) * Mathf.Clamp01((46 - t) / 8); D.Floor((float)f.X, 0, (float)f.Z, sh * 1.7f * k, C(3, 0, 0), 1, 0); } else if (f.State != FoeState.Grab) D.Floor((float)f.X, 0, (float)f.Z, sh * (1 - Mathf.Min(.5f, ((float)f.Y + (f.Kind == FoeKind.Owl ? 26 : 0)) / 160)), C(1.1f, 0, 0), 1, 0); }
            if (G != null && !G.Body) { float t = (float)G.T; if (t >= 0) D.Floor((float)G.X, 0, (float)G.Z, 118 * Mathf.Clamp01(t / 8 + .3f) * Mathf.Clamp01(1 - (t - 34) / 16), C(0, .95f, 0), 1, 0); } // 가는 길은 그림자 물살(flow)이 그린다
            else if (B.Reaching) for (int i = 0; i < 7; i++) { float q = 1 - i * .12f; D.Floor(Mix(px, (float)B.ReachX, q), 0, Mix(pz, (float)B.ReachZ, q) + Mathf.Sin(q * 12) * 12 * (1 - q), 50 - i * 5, C(0, 1.7f, 0), 1, 0); }
            D.Flush(mGlow, 2);

            // 캐릭터와 소품. 뒤에 있는 것부터 그린다
            D.Target(new RenderTargetIdentifier[] { tC, tD }, tC, true); float mark = 0; // 적이라는 표시. 땅을 그릴 때 이 표시가 있는 몸 둘레에 붉은 구분선을 두른다
            void Tint(Color c, float a) => D.Block.SetVector("_Tint", new Vector4(c.r, c.g, c.b, a)); void Lit((float s, float x, float f) l, bool key, float mn = 0) => D.Block.SetVector("_Lit", new Vector4(Mathf.Clamp01(Mathf.Max(l.s, mn) / 2), mark, Mathf.Clamp01(l.f) * .488f + (key ? .512f : 0), 1)); void Ds(float a, float s = 0) => D.Block.SetVector("_Ds", new Vector4(a, s, 1, 0)); Ds(0); D.Block.SetFloat("_Cy", 0);
            void HeroPart(string n, Func<Vector2, Vector2> fn) => D.Sprite(n, fn, mChar, 0); var list = new List<(float z, Action draw)>();
            bool Hides(Prop p) { var m = Art.Images[p.k]; float w = m.w * m.k * p.s * .25f, h = m.h * m.k * p.s * .5f; bool Over(float x, float z) => p.z < z && z - p.z < h + 10 && Mathf.Abs(x - p.x) < w + 14; return Over(px, pz) || B.Foes.Any(f => f.Alive && Over((float)f.X, (float)f.Z)); }
            foreach (var p in shown) { p.thin += ((Hides(p) ? .62f : 0) - p.thin) * .15f; list.Add((p.z, () => { D.Block.SetFloat("_Thin", p.thin); Lit(LightAt(p.x, p.z, L), false); float dp = Mathf.Clamp01((p.z - D.CamZ - 120) / 930); Tint(SkyB[g] * .42f, Mathf.Max(.6f * dp, p.k == "candle" ? .4f : p.k == "thistle" ? .42f : p.gate ? B.Open > 0 ? 0 : .45f : p.k == "altar" ? 0 : p.k == "r0_6" && g > 0 ? .34f : .16f)); PaintProp(p, 0, 0, false, 0); D.Block.SetFloat("_Thin", 0); })); }
            foreach (var f in B.Foes) if (foes.TryGetValue(f.Id, out var r)) list.Add(((float)f.Z, () =>
            {
                float x = (float)f.X, z = (float)f.Z, sk = (float)f.Sink / 180; mark = f.State == FoeState.Grab || sk > .5f || f.State == FoeState.Dead ? 0 : f.State == FoeState.Wind || f.State == FoeState.Act ? f.NoParry ? .78f : 1 : .55f; Lit(LightAt(x, z, L), true, .72f); if (f.State == FoeState.Grab) Tint(C(.02f, .012f, .03f), .38f); else if (sk > .01f) { Tint(C(.012f, .008f, .02f), Mathf.Clamp01(sk * 2.2f)); D.Block.SetFloat("_Cy", D.Proj(x, 0, z).y + 9); } else Tint(C(1, .88f, .74f), Mathf.Max((float)f.Flash * .85f, f.Kind == FoeKind.Ink || f.Kind == FoeKind.Crow || f.Kind == FoeKind.Book ? .27f : .07f));
                float jt = B.Freeze > 0 && f.State == FoeState.Stagger ? Mathf.Sin(B.Freeze * 2.6f) * 6 : 0; r.Pose(f, frame, B); var b = D.Proj(x + jt, 0, z); r.Paint(f, 0, (u, v) => { var q = r.Recoil(u, v); return new Vector2(b.x + q.x * b.z, b.y - q.y * b.z); }, HeroPart); D.Block.SetFloat("_Cy", 0); mark = 0;
            }));
            foreach (var s in B.Shots) list.Add(((float)s.Z, () => { mark = s.F.NoParry ? .78f : 1; Lit(LightAt((float)s.X, (float)s.Z, L), true, .7f); mark = 0; Tint(C(1, .3f, .2f), .12f); var m = Art.Images[s.Kind]; Vector3 A = D.Proj((float)s.X, (float)s.Y, (float)s.Z), E = D.Proj((float)(s.X + s.Vx), (float)s.Y, (float)(s.Z + s.Vz)); float k = (s.Kind == "needle" ? .62f : s.Kind == "blob" ? .75f : s.Kind == "feather" ? .6f : .5f) * A.z, an = s.Lob || s.Kind == "pillow" || s.Kind == "bobbin" ? (float)s.T * .2f : Mathf.Atan2(E.y - A.y, E.x - A.x) + (s.Sway ? .35f * Mathf.Sin((float)(s.T * .12 + s.Seed)) : 0); D.Sprite(s.Kind, q => (Vector2)A + Rot(new Vector2((q.x - m.w / 2f) * k, (q.y - m.h / 2f) * k), Vector2.zero, an), mChar, 0); }));
            foreach (var o in B.Dolls) if (o.T >= 0) list.Add(((float)o.Z, () => { Lit(LightAt((float)o.X, (float)o.Z, L), true, .75f); Tint(C(.5f, .45f, 1), .06f); float t = (float)o.T; string n = o.State == 1 && (int)(t / 7) % 2 == 1 ? "doll_3" : o.State == 1 ? "doll_2" : o.State == 2 ? "doll_4" : "doll_1"; var m = Art.Images[n]; float k = .5f * (float)o.S.Big * (o.State == 3 ? 1 - Mathf.Clamp01(t / 16) : o.State == 0 ? Draw.Out(Mathf.Clamp01(t / 10)) : 1), up = o.State == 1 ? Mathf.Abs(Mathf.Sin(t * .33f + (float)o.Phase)) * 26 : o.State == 2 ? 54 + 6 * Mathf.Sin(t * .9f) : 0, w = m.w * m.k, h = m.h * m.k; var b = D.Proj((float)o.X, 0, (float)o.Z); D.Sprite(n, q => new Vector2(b.x + (q.x - w / 2) * o.M * k * b.z, b.y - ((h - q.y) * k + up * .8f) * b.z), mChar, 0); }));
            foreach (var o in B.Decoys) list.Add(((float)o.Z, () => // 거짓의 분신. 주인공과 똑같이 움직이는 불빛 허깨비로 그린다
            {
                float t = (float)o.T, a = Mathf.Clamp01(t / 10) * (.76f + .08f * Mathf.Sin(t * .21f)); Lit((1.7f, 0, 1), true, 1.7f); D.Block.SetFloat("_Thin", 1 - a); Tint(C(1, .36f, .08f), .8f); if (t < 12) Ds(.2f * (1 - t / 12), 7);
                hero.Build(D, hero.Now, (float)o.X, (float)o.Z, 0, true, HeroPart, (n, fn) => { Tint(C(1, .8f, .42f), 1); foreach (var q in new[] { new Vector2(-1.8f, 0), new Vector2(1.8f, 0), new Vector2(0, 1.8f), new Vector2(0, -1.6f) }) D.Sprite(n, v => fn(v) + q, mChar, 0); Tint(C(1, .36f, .08f), .8f); }); D.Block.SetFloat("_Thin", 0); Ds(0);
            }));
            list.Add((pz, () =>
            {
                var sl = LightAt(px, pz, L, 1); Lit((.92f + Mathf.Min(sl.s * .18f, .3f) + lb * .2f, Mathf.Clamp((lx - px) / 30, -1, 1), lz < pz ? 1 : .72f), true); bool dg = P.State == HeroState.Dodge; Tint(dg ? C(.35f, .6f, 1) : C(1, .9f, .8f), dg && T < 14 ? .1f : (float)P.Flash * .8f); if (dg && T < 11) Ds(.16f * Mathf.Sin(Mathf.PI * T / 11), 7); int df = dg ? HeroRig.DodgeFrame(P.T) : 0;
                if (df > 0) DodgeSprite(P.Dir, df, px, pz, 0, 0, 0, 0);
                else hero.Build(D, hero.Now, px + jp, pz, 0, true, HeroPart, dg || P.Flash > .05 ? (HeroRig.Painter)null : (n, fn) => { Tint(C(.1f, .055f, .06f), .82f); foreach (var o in new[] { new Vector2(-1.5f, 0), new Vector2(1.5f, 0), new Vector2(0, 1.6f), new Vector2(0, -1.2f) }) D.Sprite(n, q => fn(q) + o, mChar, 0); Tint(C(1, .9f, .8f), (float)P.Flash * .8f); });
                Ds(0);
            }));
            list.Sort((a, b) => b.z.CompareTo(a.z)); foreach (var q in list) q.draw();

            // 땅과 빛을 합친다
            cb.SetGlobalTexture("_TC", tC); cb.SetGlobalTexture("_TD", tD); cb.SetGlobalTexture("_TS", tS); cb.SetGlobalTexture("_RM", roomTex); for (int i = 0; i < 3; i++) cb.SetGlobalTexture("_L" + i, Resources.Load<Texture2D>($"Art/bg_{g}_{i}")); cb.SetGlobalFloat("_T", frame);
            var la = new Vector4[8]; var lc = new Vector4[8]; for (int i = 0; i < L.Count; i++) { la[i] = new Vector4(L[i].x, L[i].z, L[i].r, L[i].w * (1 - .72f * dim)); lc[i] = L[i].c; } cb.SetGlobalVectorArray("_L", la); cb.SetGlobalVectorArray("_LC", lc); cb.SetGlobalInt("_NL", L.Count); cb.SetGlobalInt("_Rg", g); cb.SetGlobalVector("_RS", new Vector4((float)Room.RW, (float)Room.RD, 0, 0)); cb.SetGlobalVector("_Cam", new Vector4(D.CamX, D.CamZ, D.Zoom, 0)); cb.SetGlobalVector("_Off", new Vector4(D.OffX, D.OffY, 0, 0));
            cb.SetGlobalVector("_GA", GroundA[g] * (1 - .55f * dim)); cb.SetGlobalVector("_GB", GroundB[g] * (1 - .55f * dim)); cb.SetGlobalVector("_SkA", SkyA[g]); cb.SetGlobalVector("_SkB", SkyB[g]); cb.SetGlobalFloat("_Snow", g == 0 ? 1 : 0); cb.SetGlobalFloat("_Sd", (float)((B.RunSeed + B.Layer * .913 + B.Lane * .371) % 97)); cb.SetGlobalFloat("_Des", des * .8f);
            float ey = D.Proj(D.CamX, 0, D.CamZ + 770).y, zz0 = D.Zoom / BaseZoom; var lp = new Vector4[3]; float[] ld = { .05f, .12f, .24f }, lv = { .25f, .5f, .85f }, lo = { 4, 12, 24 }; for (int i = 0; i < 3; i++) lp[i] = new Vector4(D.CamX * ld[i] + i * 300, 224 + (ey - 224) * lv[i] + lo[i], 1 + (zz0 - 1) * (.4f + .2f * i), 0); cb.SetGlobalVectorArray("_LP", lp);
            D.Target(tL, false); D.Full(mWorld);

            // 바닥의 붓질
            foreach (var e in dry) { float a = .55f * Mathf.Pow(1 - Mathf.Min(1, e.t / e.l), 1.5f); // 끝난 공격의 자국은 이펙트보다 먼저 사라진다
                if (e.len > 0) D.FloorLine(e.x, e.z, e.ax, e.az, e.len, e.r, Paint, a, 1, 1, e.seed, e.len / e.r); else D.Floor(e.x, 2, e.z, e.r, Paint, a, 0, 1, e.seed); }
            foreach (var f in B.Foes) { var E = Battle.Enemies[(int)f.Kind]; if (f.State == FoeState.Wind && f.HasLine) { float len = (float)f.Len0 + 30; D.FloorLine((float)f.Sx, (float)f.Sz, (float)f.Ax, (float)f.Az, len, Wide(f), Warn(f), 1, 1, Mathf.Clamp01((float)(f.T / E.Wind)), (float)f.Phase, len / Wide(f)); } if (!f.Boss && f.HpShow > 0 && f.State != FoeState.Dead && f.State != FoeState.Grab) D.Floor((float)f.X, 1, (float)f.Z, (float)E.Shadow + 22, C(.62f, .1f, .06f), Mathf.Clamp01((float)f.HpShow / 20), 2, Mathf.Clamp01((float)(f.Hp / f.MaxHp)), (float)f.Phase, 0, -1); }
            foreach (var f in B.Foes) if (f.Kind == FoeKind.Cradle && !(f.Boss && f.Pat > 0) && (f.State == FoeState.Wind || f.State == FoeState.Act && f.Shot == 0)) { float u = f.State == FoeState.Wind ? Mathf.Clamp01((float)(f.T / Battle.Enemies[(int)f.Kind].Wind)) : 1; D.Floor((float)f.X, 2, (float)f.Z, 96, Warn(f), 1, 0, u, (float)f.Phase); }
            var boss = B.Boss; if (B.Leash > 0 && boss != null) // 보스와 주인공을 묶은 실. 짧아질수록 진해진다
            {
                float bx = (float)boss.X, bz = (float)boss.Z, dx = px - bx, dz = pz - bz, n = Mathf.Max(1, Mathf.Sqrt(dx * dx + dz * dz)), tight = Mathf.InverseLerp((float)Battle.LeashMax, (float)Battle.LeashMin, (float)B.Leash); for (int i = -1; i < 2; i++) D.FloorLine(bx, bz + i * 9 * (1 - tight), dx / n, dz / n, n, 5 + 3 * tight, C(1.1f, .12f, .2f), .55f + .45f * tight, 1, 1, 3 + i, n / 7);
            }
            if (B.Foes.Count > 0 && B.Gauge > .01) D.Floor(px, 1, pz, 66, DemonC[K] * (B.Gauge > .85 ? .95f : .62f), .9f, 2, (float)B.Gauge, 3.1f, 0, -1); foreach (var m in B.Marks) D.Floor((float)m.X, 2, (float)m.Z, (float)m.R, Warn(m.F), 1, 0, Mathf.Clamp01((float)(m.T / m.L)), (float)m.Seed * 6); D.Flush(mPaint);

            // 이펙트
            var hq = D.Proj(px, 62, pz); cb.SetGlobalVector("_Hero", new Vector4(hq.x, hq.y, 130 * hq.z, 0)); cb.SetGlobalVector("_Amb", Air()); Strokes(true); DrawForms();
            foreach (var c in B.Pile) D.Board((float)c.X, 9, (float)c.Z, 13, 8, DemonC[1] * .62f, Mathf.Clamp01((float)c.T / 6), 2); foreach (var b in B.Bullets) for (int i = 3; i >= 0; i--) D.Board((float)(b.X - b.Vx * i * .9), (float)b.Y, (float)(b.Z - b.Vz * i * .9), (18 - i * 3) * Mathf.Max(.3f, Mathf.Abs(Mathf.Cos((float)b.T * .5f - i * .3f))), 18 - i * 3, DemonC[1] * (1 - i * .16f), 1 - i * .24f, 2); D.Flush(mGlow, 1); Strokes(false);
            // 피해야 할 자리는 이펙트가 덮어도 비쳐 보이게 한 번 더 얇게 그린다
            foreach (var f in B.Foes) if (f.State == FoeState.Wind && f.HasLine) { var E = Battle.Enemies[(int)f.Kind]; float len = (float)f.Len0 + 30; D.FloorLine((float)f.Sx, (float)f.Sz, (float)f.Ax, (float)f.Az, len, Wide(f), Warn(f), .42f, 1, Mathf.Clamp01((float)(f.T / E.Wind)), (float)f.Phase, len / Wide(f)); } foreach (var m in B.Marks) D.Floor((float)m.X, 2, (float)m.Z, (float)m.R, Warn(m.F), .42f, 0, Mathf.Clamp01((float)(m.T / m.L)), (float)m.Seed * 6); D.Flush(mPaint);
            // 회피 잔상: 몸이 지나온 쪽으로 빗긴 빛줄기가 되어 풀린다
            foreach (var h in ghosts)
            {
                if (M.Hypot(h.x - P.X, h.z - P.Z) < 52) continue; float u = Mathf.Clamp01(h.t / 24), b = (1 - u) * (1 - u); var A = D.Proj(h.x, 50, h.z); var Q = D.Proj(h.x + h.dx * 60, 50, h.z + h.dz * 60); var v = new Vector2(Q.x - A.x, Q.y - A.y).normalized; if (v.sqrMagnitude < .1f) v = Vector2.right;
                D.Block.SetVector("_Ds", new Vector4(u, h.seed, v.x, v.y)); for (int i = 0; i < 9; i++) { float w = Mathf.Pow(1 - i / 9f, 1.6f) * b * .42f; Tint(Body[6] * w, .25f * w); float back = i * (7 + 9 * u); DodgeSprite(h.dir, h.f, h.x - h.dx * back, h.z - h.dz * back, 0, 0, 0, 3); }
            }
            Ds(0);

            // 빛 이펙트
            D.Target(tG, true); foreach (var v in B.Waves) D.Ring((float)v.X, (float)v.Z, (float)v.R, 7, v.F.NoParry ? C(.75f, .25f, 1.5f) : C(1.5f, .42f, .12f), 1.1f * Mathf.Clamp01((float)(v.Max - v.R) / 50));
            foreach (var f in B.Foes) if (f.Kind == FoeKind.Cradle && !f.Boss && f.State == FoeState.Wind) D.Ring((float)f.X, (float)f.Z, 470, 2.5f, Warn(f), .35f * Mathf.Clamp01((float)f.T / 20)); for (int i = 0; i < candles.Count; i++) { var p = candles[i]; D.Board(p.x, 62, p.z, 60, 60, C(1, .45f, .14f), .26f * (.85f + .15f * Mathf.Sin(frame * .27f + i)), 0, 0, 0, -1); var m = Art.Images["candle"]; float k = p.s * .5f; var b = D.Proj(p.x, 0, p.z); foreach (var a in new[] { new Vector2(82, 22), new Vector2(132, 101), new Vector2(35, 147) }) D.Flat(b.x + (a.x - m.w / 2f) * m.k * p.m * k * b.z, b.y - (m.h - a.y) * m.k * k * b.z - 4, 11 * b.z, 17 * b.z, Ember, .52f, 8, .05f, i * 7 + a.x); }
            if (B.Leash > 0 && B.Boss is Foe lash) D.Ring((float)lash.X, (float)lash.Z, (float)B.Leash, 9, C(1, .2f, .24f), .3f + .5f * Mathf.InverseLerp((float)Battle.LeashMax, (float)Battle.LeashMin, (float)B.Leash)); // 실이 닿는 곳까지의 둘레
            if (P.Window > 0) D.Floor(px, 3, pz, 92, Cyan, .7f, 13, (float)P.Window / 80, 0, 44, -1); else if (P.Cooldown > 0 && P.State != HeroState.Dodge) D.Floor(px, 1, pz, 46, C(.3f, .5f, .9f), .4f, 13, 1 - (float)P.Cooldown / B.Hero.Cd, 0, 26, -1);
            foreach (var f in B.Foes) if (f.State == FoeState.Wind && f.Locked) { double t = f.T - Battle.Enemies[(int)f.Kind].Wind + 12; if (t >= 0) { float k = (float)t / 12, w = 150 * (k < .15f ? Draw.Out(k / .15f) : 1 - .4f * k); D.Board((float)f.X - f.M * 18, 110, (float)f.Z - 8, w, w, C(1, .4f, .3f), 1.2f * Mathf.Pow(Mathf.Clamp01(1 - k), 1.8f), 5, k); } }
            foreach (var m in B.Marks) if (m.Kind == MarkKind.Bolt && m.L - m.T < 3 && !Art.Fx.ContainsKey("ebolt")) D.Board((float)m.X, 330, (float)m.Z, 180, 340, C(1, .72f, .3f), 1.6f, 14, .1f, (float)m.Seed * 40);
            foreach (var d in dry) if (d.bolt && d.t < 12 && !Art.Fx.ContainsKey("ebolt")) D.Board(d.x, 330, d.z, 180, 340, C(1, .72f, .3f), 1.5f, 14, d.t / 12, d.seed * 7);
            { float s = q0.z, w = (74 + lb * 70) * fk * (1 + flash * .2f); D.Flat(rig.lamp.x, rig.lamp.y, w * s, w * s, C(1, .55f, .2f), .55f + lb * .5f, 0); }
            foreach (var b in bits)
            {
                float k = b.t / b.l; if (b.k == 0) { float a = b.a * Mathf.Pow(1 - k, 1.3f); if (!b.snow) a *= .4f + .6f * Mathf.Abs(Mathf.Sin(b.t * .23f + b.seed)); D.Board(b.x, b.y, b.z, b.w, b.w, b.c, a, 0); continue; }
                Vector2 A = D.Proj(b.x, b.y, b.z), V = D.Proj(b.x - b.vx * 1.5f, b.y - b.vy * 1.5f, b.z - b.vz * 1.5f), d = A - V; float l = Mathf.Max(3, d.magnitude), h = b.h * (1 - k * .6f) * D.Zoom * 1.7f; d = d.sqrMagnitude > 0 ? d.normalized : Vector2.right; var nn = new Vector2(-d.y, d.x) * h; D.Quad(A - d * l - nn, A + d * h - nn, A - d * l + nn, A + d * h + nn, b.c, b.a * (1 - k * k), 1);
            }
            // 남은 체력은 왼쪽 위의 램프 불로 보여 준다
            for (int i = 0; i < P.Max; i++) { float x = 48 + i * 34, y = 52; bool on = i < P.Hp; if (on || hudT > 0 && i == P.Hp) { float k = on ? 1 : hudT / 15; D.Flat(x, y, 13, 24, Ember, .95f * k, 8, .05f, i * 9); D.Flat(x, y + 8, 26, 26, C(1, .45f, .12f), .5f * k, 0); } else D.Flat(x, y + 12, 9, 9, C(.35f, .3f, .35f), .5f, 0); }
            D.Flush(mGlow, 0);

            // 번짐과 합성
            cb.SetGlobalTexture("_TG", tG); void Pass(RenderTexture to, Texture from, int pass, Vector4 dir = default) { D.Target(to, false); D.Block.SetTexture("_MainTex", from); D.Block.SetVector("_Dir", dir); D.Full(mPost, pass); } void Blur(RenderTexture src, RenderTexture a, RenderTexture b, float s) { Pass(b, src, 1, new Vector4(s / a.width, 0)); Pass(a, b, 1, new Vector4(0, s / a.height)); }
            Pass(b1, tL, 0); Blur(b1, b1, b1b, 1); Blur(b1, b1, b1b, 1.6f); Blur(b1, b2, b2b, 1.2f); Blur(b2, b2, b2b, 2.2f); cb.SetGlobalTexture("_B1", b1); cb.SetGlobalTexture("_B2", b2);
            if (waveT < 22) { var q = D.Proj(waveX, 40, waveZ); wave = new Vector4(q.x, q.y, waveT * 30, waveS * (1 - waveT / 22)); } else wave = new Vector4(0, 0, -999, 0); cb.SetGlobalVector("_Wave", wave); var cc = D.Proj(zx, 60, zz); cb.SetGlobalVector("_CC", new Vector4(cc.x / W, cc.y / H)); cb.SetGlobalFloat("_Ca", ca); cb.SetGlobalFloat("_Hurt", Mathf.Max(hurt * .6f, B.Result.Finished && !B.Result.Won ? .6f : 0)); cb.SetGlobalFloat("_Fade", B.Passing > 0 ? B.Passing < 27 ? Mathf.Clamp01((float)B.Passing / 22) : Mathf.Clamp01((104 - (float)B.Passing) / 16) : 0); Pass(Out, tL, 2); Graphics.ExecuteCommandBuffer(cb);
        }
        static bool IsNew(Fx e) => Art.Fx[e.e.Name].b == 0 && e.e.Hold <= 0; // 새로 모델링한 이펙트
        static readonly HashSet<string> Foot = new HashSet<string> { "crown", "spikes", "harden", "heavy", "hand", "wick", "rain", "ebolt", "eblade", "esand", "grasp", "shine", "tear", "geyser", "weep", "coil", "thorns", "tails" }; // 바닥에 발을 딛고 서는 이펙트
        void Strokes(bool ground)
        {
            if (ground && Art.Fx.ContainsKey("ewave")) foreach (var v in B.Waves) // 퍼지는 고리의 장면은 시간이 아니라 반지름에 맞춘다
            {
                int i = v.F.NoParry ? 11 : 7; float H = 4 * (float)v.Max / 3.3f, n = Mathf.Min(33, (float)(v.R / v.Max) * 34 - 1); Shine("ewave", Tint[i], Rim[i]); D.Lay((float)v.X, 1, (float)v.Z, H, Body[i], 1, n, 1); D.Flush(mStroke);
            }
            if (!ground && Art.Fx.ContainsKey("eshot")) foreach (var h in B.Shots) // 날아오는 것마다 붉은 빛꼬리를 달아서 방향이 먼저 보이게 한다
            {
                int i = h.F.NoParry ? 11 : 7; var A = D.Proj((float)h.X, (float)h.Y, (float)h.Z); var E = D.Proj((float)(h.X + h.Vx * 4), (float)h.Y, (float)(h.Z + h.Vz * 4)); var d = ((Vector2)E - (Vector2)A).normalized; if (d.sqrMagnitude < .1f || h.Lob) continue; var w = new Vector2(-d.y, d.x); float H = 4 * ShotSize(h.Kind) * A.z; var c = (Vector2)A - d * H * .18f;
                Shine("eshot", Tint[i], Rim[i]); D.Quad(c - d * H - w * H, c + d * H - w * H, c - d * H + w * H, c + d * H + w * H, Body[i], .9f, (float)(h.T * .9) % 35, 1); D.Flush(mStroke);
            }
            foreach (var e in fx.Where(e => e.e.Ground == ground && e.t >= 0).OrderBy(e => e.e.Pri).ThenByDescending(e => e.z).ToList())
            {
                var im = Art.Images["fw_" + e.e.Name]; var q = D.Proj(e.x, e.y, e.z); float h = 4 * (float)e.e.Size * q.z * (e.e.Pri == 1 && !ground && IsNew(e) ? .82f : 1), a = e.e.Name == "nail" ? -.40f : Foot.Contains(e.e.Name) ? -.625f : 0, an = 0; int m = e.e.Flip; if (e.e.Aimed) { m = e.e.Dx < 0 ? -1 : 1; var b = D.Proj(e.x + (float)e.e.Dx * 120, e.y, e.z + (float)e.e.Dz * 120); an = Mathf.Atan2(q.y - b.y, Mathf.Abs(b.x - q.x) + .01f); }
                float C0 = Mathf.Cos(an), s = Mathf.Sin(an); Vector2 V(float u, float v) { float x = u * h, y = (v - a) * h; return new Vector2(q.x + (x * C0 - y * s) * m, q.y - (x * s + y * C0)); }
                D.Block.SetTexture("_MainTex", im.tex); D.Block.SetVector("_Hot", e.hot); D.Block.SetVector("_Rim", Art.Fx[e.e.Name].b == 0 ? (Vector4)e.rim : Vector4.zero); D.Block.SetFloat("_Rows", Mathf.Floor(im.h / (float)im.w * 6 + .5f)); bool lay = ground && e.e.Name[0] == 'e' && Foul(e.e); // 적의 바닥 공격은 맞는 범위와 겹치도록 땅에 눕혀서 그린다
                if (lay) D.Lay(e.x, e.y, e.z, 4 * (float)e.e.Size, e.c, 1, FrameOf(e), 1); else D.Quad(V(-1, -1), V(1, -1), V(-1, 1), V(1, 1), e.c, e.e.Pri == 1 && B.giant != null && B.giant.T > 0 && !ground ? .45f : e.e.Name == "maw" ? .72f : 1, FrameOf(e), ground ? 1 : 0); D.Flush(mStroke);
            }
        }
        static float ShotSize(string k) => k == "pillow" ? 27 : k == "glyph" ? 22 : k == "bobbin" ? 17 : k == "needle" ? 15 : 18;
        void Shine(string n, Color hot, Color rim) { var im = Art.Images["fw_" + n]; D.Block.SetTexture("_MainTex", im.tex); D.Block.SetVector("_Hot", hot); D.Block.SetVector("_Rim", rim); D.Block.SetFloat("_Rows", Mathf.Floor(im.h / (float)im.w * 6 + .5f)); }
        void DrawForms()
        {
            foreach (var f in forms.OrderByDescending(f => f.e.Z).ToList())
            {
                // 겹친 잔상은 두 마리로 보여 쓰지 않는다. 지나온 자리는 쉐이더의 꼬리가 맡는다
                {
                float ft = f.t;
                D.Block.SetFloat("_T", ft); D.Block.SetFloat("_Sp", f.e.Spirit ? 1 : 0);
                var e = f.e; e.At(ft, out int pose, out int M, out double x, out double since, out bool fast, out double speed); string n = "st_" + K + "_" + pose; if (!Art.Has(n)) continue; bool full = pose == 0; var m = Art.Images[n]; float w = m.w * m.k, h = m.h * m.k; var q = D.Proj((float)x, (float)e.Y, (float)e.Z);
                float z = (float)(full ? Mathf.Min((float)e.Scale, 580 / h) : e.Scale) * q.z, j = full ? 0 : Mathf.Exp(-(float)since / 3.2f), sx = 1 + j * (fast ? .22f : -.07f) + .012f * Mathf.Sin(ft * .22f), sy = 1 - j * (fast ? .10f : -.08f), ax = full ? .62f : .617f, smear = .1f * (pose == 4 ? 1.3f : fast ? .6f : .15f) + Mathf.Min(.05f, (float)speed * .002f);
                D.Block.SetVector("_P", new Vector4(Mathf.Clamp01(ft / (float)e.In), Mathf.Clamp01((ft - (float)e.Out) / (float)(e.Life - e.Out)), smear, f.seed)); D.Block.SetVector("_C", DemonC[K]); D.Block.SetVector("_Ey", full ? new Vector4(9, 9, 0, 0) : (Vector4)Art.Eyes[K * 8 + pose - 1]); D.Block.SetFloat("_Asp", m.w / (float)m.h); D.Block.SetFloat("_Up", e.Rise ? 1 : 0); var im = m.st; m.st = 4096; D.Sprite(n, p => new Vector2(q.x + (p.x - w * ax) * z * sx * M, q.y + (p.y - h) * z * sy), mForm, 0); m.st = im;
                } D.Block.SetFloat("_Sp", 0);
            }
        }
    }
}
