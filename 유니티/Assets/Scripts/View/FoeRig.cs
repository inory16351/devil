using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Pact.Draw;

namespace Pact
{
    /// <summary>적 여덟 종의 뼈대와 자세.</summary>
    public sealed class FoeRig
    {
        static readonly string[] Names = { "sheep", "owl", "judge", "crow", "tailor", "spider", "ink", "book" }; float ear, ve, px, pv, op; bool seen; readonly Dictionary<string, float> h = new Dictionary<string, float>(); float ln, ox, oy; int boss = -1; public string Key;
        readonly Dictionary<string, float> ang = new Dictionary<string, float>(), spd = new Dictionary<string, float>(), lag = new Dictionary<string, float>(); int last = -1; float br;
        public int LastHit = -99; float hit, hd = 1, ht; public void Hit(float dir, float power) { hit = Mathf.Max(hit, power); hd = dir < 0 ? -1 : 1; ht = 0; }
        /// <summary>맞은 쪽으로 몸이 젖혀지고 눌렸다가 튕겨 돌아온다. 발은 땅에 붙어 있다.</summary>
        public Vector2 Recoil(float u, float v) { if (hit < .01f) return new Vector2(u, v); float k = hit * Mathf.Exp(-ht * .13f) * Mathf.Cos(ht * .34f); return new Vector2(u * (1 + .16f * k) + hd * v * .34f * k + hd * 7 * k, v * (1 - .15f * k)); }
        public void Step(Foe f, float dt) { ht += dt; if (ht > 40) hit = 0; float x = (float)f.X, v = seen ? x - px : 0; px = x; ve += (v - pv) * .02f; pv = v; seen = true; ve += (-ear * .09f - ve * .13f) * dt; ear = Mathf.Clamp(ear + ve * dt, -.5f, .5f); }
        static float Sin(float x) => Mathf.Sin(x); static float Cl(float x) => Mathf.Clamp01(x);
        public void Pose(Foe f, int frame, Battle B)
        {
            float t = (float)f.T, wd = (float)Battle.Enemies[(int)f.Kind].Wind, w = f.State == FoeState.Wind ? Out(Cl(t / (wd * .7f))) : 0, rc = f.State == FoeState.Recover ? 1 - IO(Cl(t / 22)) : 0, i = frame * .07f + (float)f.Phase, s = Sin(i), mv = f.State == FoeState.Idle ? (float)f.Mv : 0, g = (float)f.Hop * .24f, e = ear * f.M; bool cast = f.Boss && f.Pat > 0 && f.State == FoeState.Act; if (cast) w = .72f + .28f * Mathf.Exp(-(t - (float)f.LastBeat) * .12f); bool a = f.State == FoeState.Act && !cast, fl0 = f.State == FoeState.Stagger || f.State == FoeState.Dead, W = w > 0; float kick = fl0 ? Mathf.Exp(-t * .05f) : 0, ph = (float)f.Phase;
            h.Clear(); ln = ox = oy = 0; void R(string n, float v) { h.TryGetValue(n, out var q); h[n] = q + v; } float A(float v) => a ? v : 0; float WW(float v) => W ? v : 0;
            boss = f.Boss ? B.Region : -1;
            if (boss >= 0) // 보스는 다리가 없다. 옷자락을 끌며 미끄러지고, 팔은 크게 들었다가 내리친다
            {
                float beat = cast ? Mathf.Exp(-(t - (float)f.LastBeat) * .10f) : 0, lift = f.Pat == 1 || f.Pat == 2 ? 1.05f : .75f, c = Snap(Cl((t - 1) / 8));
                R("armA", cast ? -lift + 1.35f * lift * beat : W ? -1.05f * w + .04f * Sin(t * .7f) * w : a ? Draw.Mix(-1.05f, .62f, c) : .62f * rc + .09f * s + .06f * mv * Sin(g));
                R("armB", cast ? .42f - .3f * beat : W ? .45f * w : a ? Draw.Mix(.45f, -.4f, c) : -.4f * rc - .09f * Sin(i + .8f) - .05f * mv * Sin(g)); R("head", .035f * Sin(i * .8f) + e * .3f + .09f * w - A(.14f) - .12f * beat - rc * .08f + kick * .3f * Sin(t * .45f));
                ln = .035f * mv * Sin(g * .6f) + .09f * w - A(.13f) - .05f * beat; oy = 5 * mv * Mathf.Abs(Sin(g * .6f)); f.Back = false;
            }
            else switch (f.Kind)
            {
                case FoeKind.Sheep: { float q = a ? t * .95f : g * 1.5f, m = a ? 1 : mv; R("leg1", .78f * m * Sin(q)); R("leg4", .78f * m * Sin(q + .5f)); R("leg2", -.78f * m * Sin(q)); R("leg3", -.78f * m * Sin(q + .5f)); R("head", .05f * s + e * .7f - .16f * w + A(-.3f) - rc * .2f + kick * .5f * Sin(t * .5f)); if (W) { ox = 26 * w; R("leg1", .55f * Mathf.Max(0, Sin(t * .7f))); ln = .07f * w; } if (a) ln = -.1f; oy = 4 * mv * Mathf.Abs(Sin(q)); break; }
                case FoeKind.Owl: { float q = Sin(frame * .15f + ph), v = a ? Draw.Mix(-.95f, .75f, Snap(Cl(t / 6))) * (1 - Cl((t - 12) / 16)) : W ? .75f * w + .06f * Sin(t) : .52f * q; R("wingA", -v); R("wingB", v); R("head", .07f * s + e * .4f - .12f * w + kick * .4f * Sin(t * .5f)); oy = (fl0 ? 6 : 26) + 7 * Sin(frame * .075f + ph) + 16 * w - A(20 * Sin(Mathf.PI * Cl(t / 16))); break; }
                case FoeKind.Judge: { float c = Cl(t / 8); R("armA", a ? Draw.Mix(-2.45f, -4.25f, c * c * c) : rc > 0 ? -4.25f * IO(rc) : W ? -2.45f * w + .05f * Sin(t * .8f) * w : .16f * s + .42f * mv * Sin(g)); R("armB", .16f * s - .38f * mv * Sin(g) - .45f * w + A(.75f) + kick * .8f); R("head", .04f * s + e * .35f + .1f * w - A(.22f) - rc * .14f + kick * .4f * Sin(t * .45f)); R("leg1", .82f * mv * Sin(g)); R("leg2", -.82f * mv * Sin(g)); ln = .09f * mv * Sin(g) + .1f * w + A(-.2f) - rc * .1f; break; }
                case FoeKind.Crow: { float tl = W ? 0 : a ? .42f * Sin(t * .112f) : .18f * s + .22f * mv * Sin(g), q = -.55f * w; R("wingA", tl + .55f * w + A(.2f)); R("wingB", tl + q - A(.2f)); R("panA", -tl * 1.2f - e + .12f * Sin(i * 1.3f)); R("panB", -tl * 1.2f - e + .12f * Sin(i * 1.3f + 1)); R("head", .06f * s + e * .5f + .18f * w - A(.12f) + kick * .4f * Sin(t * .5f)); ln = .09f * mv * Sin(g); oy = 5 * mv * Mathf.Abs(Sin(g)) + w * 8; break; }
                case FoeKind.Tailor: { float c = Cl(t / 8), cs = a ? c * c * c : rc, k = rc > 0 ? rc : 1; R("armA", W ? .95f * w + .05f * Sin(t) : a || rc > 0 ? Draw.Mix(.95f, -.75f, cs) * k : .16f * s + .36f * mv * Sin(g)); R("armB", W ? -.95f * w - .05f * Sin(t) : a || rc > 0 ? Draw.Mix(-.95f, .75f, cs) * k : -.16f * s + .36f * mv * Sin(g)); R("head", .12f * Sin(i * 2) + e + kick * .5f * Sin(t * .6f)); ln = .1f * mv * Sin(g) + .12f * w + A(-.3f); oy = 8 * mv * Mathf.Abs(Sin(g)); break; }
                case FoeKind.Spider: { void L(string n, float p, float d) => R(n, (.40f * mv * Sin(g * 1.7f + p) + .2f * w - (a && f.Shot > 0 ? .22f * Mathf.Exp(-(t % 15) * .25f) : 0) + kick * .4f) * d); L("leg1", 0, 1); L("leg2", 2, 1); L("leg3", 4, -1); L("leg4", 1, -1); oy = 4 * mv * Mathf.Abs(Sin(g * 1.7f)) - 8 * w; ox = A(14 * Mathf.Exp(-(t % 15) * .2f)); ln = .02f * s + kick * .1f * Sin(t * .4f); break; }
                case FoeKind.Ink: R("armA", W ? 1.05f * w : a ? Draw.Mix(1.05f, -.75f, Snap(Cl((t - 2) / 7))) : -.75f * rc + .14f * s + .4f * mv * Sin(g)); R("armB", -.16f * s - .4f * mv * Sin(g) - .5f * w + kick * .7f); R("head", .05f * s + e * .6f + .12f * w - A(.12f) + kick * .4f * Sin(t * .5f)); R("leg1", .8f * mv * Sin(g)); R("leg2", -.8f * mv * Sin(g)); ln = .10f * mv * Sin(g) + .08f * w - A(.12f); break;
                default: { bool bite = false; foreach (var m in B.Marks) if (m.F == f && m.L - m.T < 3) bite = true; float o = W ? .12f * w : a ? bite ? -.36f : t > 13 && t < 27 ? 0 : .16f : -.17f + .07f * Sin(i * 1.4f) - rc * .1f + kick * .3f * Mathf.Abs(Sin(t * .5f)); op = Draw.Mix(op, o, a ? .7f : .35f); R("up", op); R("tongue", .16f * Sin(i * 2) + e); R("leg1", f.Y > 4 ? .5f : 0); R("leg2", f.Y > 4 ? -.4f : 0); ln = .1f * w - A(.1f * Sin((float)f.Y * .05f)); break; }
            }
            // 걸을 때 몸이 들썩이고, 서 있을 때도 숨을 쉰다
            if (boss < 0 && (f.Kind == FoeKind.Judge || f.Kind == FoeKind.Ink)) oy += 7 * mv * Mathf.Abs(Sin(g)); br = (fl0 ? 0 : .022f * Sin(i * 1.5f)) - .05f * mv * Mathf.Abs(Sin(g)) + (W ? .07f * w : 0) - A(.06f);
            // 관절마다 용수철을 달아서 몸통보다 조금 늦게 따라오고 살짝 지나쳤다가 돌아오게 한다
            if (frame != last) { last = frame; foreach (var n in h.Keys.ToArray()) { ang.TryGetValue(n, out var q); spd.TryGetValue(n, out var u); u = (u + (h[n] - q) * (a ? .55f : .26f)) * (a ? .58f : .70f); ang[n] = q + u; spd[n] = u; } }
            foreach (var n in h.Keys.ToArray()) { ang.TryGetValue(n, out var q); lag[n] = Mathf.Clamp(h[n] - q, -.9f, .9f); h[n] = q; }
            if (kick > 0) ln -= .22f * kick * (f.Vx < 0 ? -1 : 1) * f.M;
        }
        static string Parent(string n) => n == "panA" ? "wingA" : n == "panB" ? "wingB" : null;
        /// <summary>spot은 그림 속 자리(발밑 기준, 위가 양수)를 화면 자리로 바꾼다. 그림자는 다른 spot을 넘겨 바닥에 눕힌다.</summary>
        public void Paint(Foe f, float jitter, Func<float, float, Vector2> spot, HeroRig.Painter paint)
        {
            string V = boss >= 0 ? "boss" + boss : Names[(int)f.Kind] + (f.Back ? "_B" : "_F"); Key = V; var j = Art.Foe[V]; var R = j["root"][0]; float k = boss >= 0 ? .215f * (float)Battle.BossSize : (float)Battle.Enemies[(int)f.Kind].Scale * (f.Elite ? 1.22f : 1), rq = (float)f.Rot, m = (float)f.Turn, sq = (float)f.Squash - br, sx = 1 + sq * .8f, sy = 1 - sq * .95f, l = ln, oxk = ox / k * .4f, lift = (float)f.Y + oy - (float)f.Sink / .8f; if (Mathf.Abs(m) < .16f) m = .16f * (m < 0 ? -1 : 1);
            Vector2 Base(Vector2 p) { float x = (p.x - R.x) * sx + oxk, y = (p.y - R.y) * sy; var r = Rot(new Vector2(x, y), Vector2.zero, l * Ss(0, -420, y)); r.x *= m; if (rq != 0) r = Rot(r, new Vector2(0, -330), rq); return spot(r.x * k + jitter, -r.y * k + lift * .8f); }
            foreach (var n in Art.Order[V])
            {
                h.TryGetValue(n, out float a); var P1 = Parent(n); float pa = 0; if (P1 != null) h.TryGetValue(P1, out pa); Vector2 c = j.TryGetValue(n, out var cj) ? cj[0] : R, pc = P1 != null && j.TryGetValue(P1, out var pj) ? pj[0] : R; bool bend = n == "tongue" || boss < 0 && f.Kind == FoeKind.Sheep && n == "head";
                // 다리는 무릎에서, 팔과 날개는 팔꿈치에서 한 번 더 굽는다
                bool leg = n.StartsWith("leg"), arm = n.StartsWith("arm") || n.StartsWith("wing"); lag.TryGetValue(n, out float la); float len = leg ? Mathf.Abs(R.y - c.y) : 240, el = leg ? (f.Kind == FoeKind.Spider ? .35f * a : .75f * Mathf.Abs(a)) - la * .5f : -la * .9f;
                paint(V + "_" + n, p => { if ((leg || arm) && el != 0) { var dl = p - c; p = Rot(p, c, el * Ss(.3f * len, 1.1f * len, dl.magnitude) * .7f); } if (a != 0) p = Rot(p, c, bend ? a * (.55f + .8f * Ss(60, 420, (p - c).magnitude)) : a); if (pa != 0) p = Rot(p, pc, pa); return Base(p); });
            }
        }
    }
}
