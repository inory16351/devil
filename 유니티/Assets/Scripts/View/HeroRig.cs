using System;
using System.Collections.Generic;
using UnityEngine;
using static Pact.Draw;

namespace Pact
{
    public struct Pose
    {
        public float x, y, by, lean, wl, sq, head, aw, f, l1, l2, k1, k2, el, eb, wr;
        public static Pose Mix(in Pose a, in Pose b, float t)
        {
            float m(float p, float q) => p + (q - p) * t;
            return new Pose { x = m(a.x, b.x), y = m(a.y, b.y), by = m(a.by, b.by), lean = m(a.lean, b.lean), wl = m(a.wl, b.wl), sq = m(a.sq, b.sq), head = m(a.head, b.head), aw = m(a.aw, b.aw), f = m(a.f, b.f), l1 = m(a.l1, b.l1), l2 = m(a.l2, b.l2), k1 = m(a.k1, b.k1), k2 = m(a.k2, b.k2), el = m(a.el, b.el), eb = m(a.eb, b.eb), wr = m(a.wr, b.wr) };
        }
    }

    /// <summary>주인공의 뼈대. 팔은 세 관절, 치마는 일곱 가닥으로 움직인다.</summary>
    public sealed class HeroRig
    {
        const float S = .13f; const int CN = 7, CM = 4; const float CY0 = 820, CH = 150;
        sealed class DirDef { public float m, w, s, f, e, fb, eb; public string[] z; public float[] dx; }
        static readonly Dictionary<string, DirDef> Dirs = new Dictionary<string, DirDef>
        {
            ["FR"] = new DirDef { m = 1, w = .42f, s = -1.72f, f = -2.08f, e = -.28f, fb = .52f, eb = -.10f, z = new[] { "armE", "leg2", "leg1", "head", "dress", "lamp", "armL", "cord" }, dx = new float[] { 328, 606, 188, 728 } },
            ["FL"] = new DirDef { m = -1, w = .30f, s = .8f, f = 1.1f, e = .25f, fb = -.12f, eb = .30f, z = new[] { "leg1", "leg2", "head", "lamp", "armL", "cord", "dress", "armE" }, dx = new float[] { 353, 619, 190, 742 } },
            ["BR"] = new DirDef { m = 1, w = -.30f, s = -.8f, f = -1.1f, e = -.25f, fb = -.22f, eb = .26f, z = new[] { "leg2", "leg1", "lamp", "armL", "cord", "head", "dress", "armE" }, dx = new float[] { 288, 584, 82, 668 } },
            ["BL"] = new DirDef { m = -1, w = -.42f, s = 1.72f, f = 2.08f, e = .28f, fb = .80f, eb = -.22f, z = new[] { "armE", "leg1", "leg2", "head", "dress", "lamp", "armL", "cord" }, dx = new float[] { 318, 560, 160, 692 } }
        };
        // 늦게 따라오는 부위의 상태
        float t, skirt, vs, hair, vh, flare, lamp, vl, lv, ovx, ob, oy, pu, eL, eLv, eE, eEv, wL, wLv, wE, wEv; string last; float[] A0; readonly float[] c = new float[CN * CM * 4]; bool hasHand; float handX;
        public Pose Now; public Vector2 LampAt; public string Dir = "FR"; public float Mirror => Dirs[Dir].m; public bool LampBehind => Array.IndexOf(Dirs[Dir].z, "lamp") < 3;

        struct Key { public float t; public Pose p; public char e; public Key(float t, Pose p, char e = 'i') { this.t = t; this.p = p; this.e = e; } }
        static readonly Key[] Guard = { new Key(0, default), new Key(2, new Pose { x = -6, by = 40, lean = .05f, aw = .9f, f = -.55f, l1 = .34f, l2 = -.36f, k2 = .2f, sq = .03f }, 'o'), new Key(13, new Pose { x = -5, by = 34, lean = .03f, aw = .86f, f = -.5f, l1 = .3f, l2 = -.32f, k2 = .15f }), new Key(36, default) };
        static readonly Key[] Command = {
            new Key(0, new Pose { x = -12, by = 52, lean = -.26f, head = -.16f, aw = 1.05f, f = .6f, l1 = .5f, l2 = -.42f, k2 = .3f, sq = .06f }), new Key(5, new Pose { x = -16, by = 62, lean = -.3f, head = .08f, aw = 1, f = .66f, l1 = .56f, l2 = -.46f, k2 = .4f, sq = .04f }, 'o'),
            new Key(13, new Pose { x = -10, by = 44, lean = -.12f, aw = .7f, f = .54f, l1 = .44f, l2 = -.36f, k2 = .25f }), new Key(18, new Pose { x = 10, by = 10, lean = .17f, head = .07f, aw = -.35f, f = -1.35f, l1 = .26f, l2 = -.18f }, 's'),
            new Key(22, new Pose { x = 6, by = 8, lean = .11f, head = .03f, aw = -.2f, f = -1.18f, l1 = .2f, l2 = -.14f }), new Key(40, new Pose { x = 4, by = 8, lean = .09f, head = .03f, aw = -.2f, f = -1.12f, l1 = .16f, l2 = -.1f }), new Key(54, default) };
        static readonly Key[] Dodge = {
            new Key(0, default), new Key(2, new Pose { by = 78, wl = .12f, sq = .08f, l1 = .4f, l2 = -.3f, k2 = .5f }, 'o'), new Key(5, new Pose { y = 12, wl = .62f, by = 26, sq = -.1f, aw = -1, f = -1, head = -.12f, l1 = .75f, l2 = -.6f, k1 = .25f, k2 = .5f }, 'o'),
            new Key(11, new Pose { y = 3, wl = .5f, by = 52, aw = -.9f, f = -.8f, head = -.08f, l1 = .6f, l2 = -.6f, k1 = .4f, k2 = .4f }), new Key(15, new Pose { by = 92, wl = -.24f, sq = .08f, aw = -.5f, f = .5f, head = .1f, l1 = .62f, l2 = -.5f, k1 = .35f, k2 = .5f }, 'o'),
            new Key(21, new Pose { by = 44, wl = -.1f, aw = -.2f, f = .25f, l1 = .35f, l2 = -.28f, k2 = .2f }), new Key(32, default) };
        static readonly Key[] Hurt = { new Key(0, new Pose { x = -6, lean = -.2f, head = -.14f, aw = -1.2f, f = -.8f, by = 20, l1 = .25f }), new Key(8, new Pose { x = -14, lean = -.26f, head = .1f, aw = -1.4f, f = -.9f, by = 34, l1 = .35f, l2 = -.2f }, 'o'), new Key(28, default) };
        static Pose At(Key[] L, float t)
        { int i = 0; while (i < L.Length - 1 && t >= L[i + 1].t) i++; if (i == L.Length - 1) return L[i].p; var b = L[i + 1]; float k = (t - L[i].t) / (b.t - L[i].t); return Pose.Mix(L[i].p, b.p, b.e == 'o' ? Out(k) : b.e == 's' ? Snap(k) : IO(k)); }

        /// <summary>전투 상태를 보고 이번 프레임의 자세를 정한다.</summary>
        public void Step(HeroBody P, float dt, int frame, float speed, Draw d, float px, float pz)
        {
            Dir = P.Dir; var D = Dirs[Dir]; Pose p; float T = (float)P.T;
            switch (P.State)
            {
                case HeroState.Parry: p = At(Guard, T); break;
                case HeroState.Command: p = At(Command, T); break;
                case HeroState.Dodge: p = At(Dodge, T); p.wl *= (float)P.Dx; break;
                case HeroState.Hurt: p = At(Hurt, T); break;
                default:
                    {
                        float v = (float)M.Hypot(P.Mx, P.Mz) / speed, b = Mathf.Sin(frame * .055f), w = (float)P.Walk, s = Mathf.Asin(.95f * Mathf.Sin(w)) / 1.253f, cw = Mathf.Cos(w); p = new Pose { by = 5 + b * 5, head = .015f * Mathf.Sin(frame * .055f - .7f), aw = -.08f * b, f = -.05f * b };
                        if (v > .1f) { p.l1 = .55f * v * s; p.l2 = -.55f * v * s; p.k1 = .85f * v * Mathf.Max(0, -cw); p.k2 = .85f * v * Mathf.Max(0, cw); p.y = 7 * v * Mathf.Abs(cw); p.lean = .09f * v * (Math.Abs(P.Mx) > 1 ? 1 : .3f); p.by += 24 * v * s * s; }
                        v = Mathf.Min(1, v); float q = s * (Dir[0] == 'F' ? 1 : -1), h = .45f + .55f * v; p.f += D.fb * h + .5f * v * q; p.eb = D.eb * h - .26f * v * q; p.wr = .08f * v; p.aw -= v * (.26f - .18f * q); p.el = v * (.14f + .1f * q); p.lean += Mathf.Clamp((float)P.Lean, -.2f, .2f); break;
                    }
            }
            if (P.Turn > 0) p.sq -= .05f * (float)P.Turn / 4; Now = p;
            float vx = (float)P.X - px, acc = vx - lv; lv = vx; t += dt; vs += ((-vx * 11 - skirt) * .1f - vs * .17f) * dt - acc * 1.6f; skirt = Mathf.Clamp(skirt + vs * dt, -150, 150); vh += ((-vx * .022f - (p.lean * D.m + p.wl) * .35f - hair) * .12f - vh * .16f) * dt; hair = Mathf.Clamp(hair + vh * dt, -.32f, .32f);
            flare = Draw.Mix(flare, p.by * .0022f + (float)M.Hypot(vx, P.Z - pz) * .007f, .2f); Sway(p, vx / Mathf.Max(dt, .2f) / S, Mathf.Max(dt, .25f));
            var r = Build(d, p, (float)P.X, (float)P.Z, 0, false, default); float hx = r.hand.x; if (hasHand && P.Turn <= 0) { float u = (hx - handX) / Mathf.Max(dt, .2f), q = u - pu; pu = u; vl += (-.04f * Mathf.Sin(lamp) - vl * .08f) * dt + Mathf.Clamp(q * Mathf.Cos(lamp) * .012f, -.12f, .12f); lamp = Mathf.Clamp(lamp + vl * dt, -.9f, .9f); }
            handX = hx; hasHand = true;
        }
        public void Kick(HeroBody P) { vs -= 26 * Mirror; vl = .12f * Mirror; }

        float[] ArmAngles(DirDef D, in Pose p) { float w = p.aw; return new[] { w < 0 ? -w * D.w : w <= 1 ? w * D.s : Draw.Mix(D.s, D.f, (w - 1) * 5), (w > 0 ? w * D.e : w * D.e * .8f) - D.m * p.el, p.f * D.m * .8f, p.f * D.m * .3f - D.m * p.eb }; }
        static Vector2 Dirv(Vector2 a, Vector2 b) { var v = b - a; return v.sqrMagnitude > 0 ? v.normalized : Vector2.right; }
        static float LegX(Vector2[] j, float a, float b, float y) { var K = Rot(j[1], j[0], a); var F = Rot(Rot(j[2], j[1], b), j[0], a); var p = y < K.y ? j[0] : K; var q = y < K.y ? K : F; float dy = q.y - p.y; if (dy == 0) dy = 1; return p.x + (q.x - p.x) * Mathf.Clamp((y - p.y) / dy, 0, 1.25f); }
        void Lag(ref float s, ref float v, float g, float k, float z, float dt) { v = (v + -s * k * dt - g * .5f) * (1 - z * dt); s = Mathf.Clamp(s + v * dt, -.55f, .55f); }
        void Sway(in Pose p, float vx, float dt)
        {
            dt = Mathf.Min(1, dt); var J = Art.Hero[Dir]; var D = Dirs[Dir]; float m = D.m; var A = ArmAngles(D, p); if (last != Dir) { last = Dir; A0 = null; }
            if (A0 != null)
            {
                float da = Mathf.Clamp(A[0] - A0[0], -.22f, .22f), de = Mathf.Clamp(A[1] - A0[1], -.22f, .22f); Lag(ref eL, ref eLv, da * .42f, .075f, .24f, dt); Lag(ref wL, ref wLv, (da + de) * .62f, .11f, .2f, dt);
                da = Mathf.Clamp(A[2] - A0[2], -.22f, .22f); de = Mathf.Clamp(A[3] - A0[3], -.22f, .22f); Lag(ref eE, ref eEv, da * .42f, .075f, .24f, dt); Lag(ref wE, ref wEv, (da + de) * .62f, .11f, .2f, dt);
            }
            A0 = A; vx = Mathf.Clamp(vx, -80, 80); float ax = Mathf.Clamp(vx - ovx, -14, 14), up = Mathf.Clamp(p.by - ob - (p.y - oy) * 4, -26, 26); ovx = vx; ob = p.by; oy = p.y;
            for (int j = 0; j < CM; j++)
            {
                float y = CY0 + CH * (j + 1), w = Mathf.Pow((j + 1f) / CM, 1.5f), a0 = LegX(J["leg1"], 0, 0, y), a1 = LegX(J["leg1"], p.l1 * m, p.k1 * m, y), b0 = LegX(J["leg2"], 0, 0, y), b1 = LegX(J["leg2"], p.l2 * m, p.k2 * m, y), fr = Mathf.Max(a1, b1) - Mathf.Max(a0, b0), bk = Mathf.Min(a1, b1) - Mathf.Min(a0, b0), nr = y > 1060 ? 1 : .55f; fr *= fr < 0 ? .35f : nr; bk *= bk > 0 ? .35f : nr;
                for (int i = 0; i < CN; i++)
                {
                    int n = (j * CN + i) * 4, P = j > 0 ? n - CN * 4 : -1; float u = i / (CN - 1f) * 2 - 1, push = (u > 0 ? fr : bk) * Mathf.Pow(Mathf.Abs(u), .8f) * .78f, k = j == 0 ? .16f : j == 1 ? .12f : j == 2 ? .095f : .075f;
                    float tx = push - vx * .95f * w * (1 + .25f * Mathf.Sin(i * 2.1f)) + Mathf.Sin(t * .13f + i * 1.35f - j * .8f) * (1.5f + Mathf.Abs(vx) * .16f) * w, ty = -Mathf.Abs(push) * .22f - Mathf.Abs(vx) * .1f * w + Mathf.Sin(t * .16f + i * 1.9f - j * .9f) * Mathf.Abs(vx) * .09f * w;
                    for (int a = 0; a < 2; a++) { float x = c[n + a], nb = ((i > 0 ? c[n - 4 + a] : x) + (i < CN - 1 ? c[n + 4 + a] : x)) / 2, pr = P < 0 ? 0 : c[P + a], f = ((a == 1 ? ty : tx) - x) * k + (nb - x) * .1f + (pr * 1.12f - x) * .05f, v = (c[n + 2 + a] + f * dt) * (1 - .21f * dt); if (a == 1) v -= up * .16f * w; else v -= ax * .62f * w; c[n + 2 + a] = v; c[n + a] = Mathf.Clamp(x + v * dt, -190, 190); }
                }
            }
        }
        Vector2 Drape(float[] B, Vector2 q)
        {
            if (q.y <= CY0) return Vector2.zero; float t = Mathf.Min(CM, (q.y - CY0) / CH), hh = Mathf.Clamp01((q.y - CY0) / 440), l = Draw.Mix(B[0], B[2], hh), r = Draw.Mix(B[1], B[3], hh), u = Mathf.Clamp01((q.x - l) / (r - l)) * (CN - 1); int i = Mathf.Min(CN - 2, (int)u), j = Mathf.Min(CM - 1, (int)t); float a = u - i, b = t - j; var o = Vector2.zero;
            for (int k = 0; k < 2; k++) { float G(int x, int y) => y > 0 ? c[((y - 1) * CN + x) * 4 + k] : 0; o[k] = Draw.Mix(Draw.Mix(G(i, j), G(i + 1, j), a), Draw.Mix(G(i, j + 1), G(i + 1, j + 1), a), b); } return o;
        }
        public delegate void Painter(string name, Func<Vector2, Vector2> fn);
        /// <summary>뼈대를 세우고, paint가 있으면 부위를 뒤에서 앞 순서로 그린다.</summary>
        public (Vector2 hand, Vector2 lamp) Build(Draw dr, Pose p, float X, float Z, float Y, bool outline, Painter paint, Painter edge = null)
        {
            var D = Dirs[Dir]; var J = Art.Hero[Dir]; float m = D.m; var R = J["root"][0]; var bs = dr.Proj(X + p.x * m, 0, Z); float yy = (Y + p.y) * .8f; float hr = hair, fl = flare, lm = lamp;
            Vector2 World(Vector2 q) { float w = Ss(R.y - 70, R.y - 430, q.y); var r = new Vector2(R.x + (q.x - R.x) * (1 + p.sq), R.y + (q.y + p.by * w - R.y) * (1 - p.sq)); r = Rot(r, R, (p.lean * m + p.wl) * Ss(R.y, R.y - 640, q.y)); return new Vector2(bs.x + (r.x - R.x) * S * bs.z, bs.y - ((R.y - r.y) * S + yy) * bs.z); }
            Func<Vector2, Vector2> Leg(Vector2[] j, float a, float b) => q => World(Rot(Rot(q, j[1], b * Ss(j[1].y - 50, j[1].y + 50, q.y)), j[0], a));
            Func<Vector2, Vector2> Arm(Vector2[] j, float a, float b, float cc, bool full)
            {
                var E = Vector2.Lerp(j[0], j[1], .7f); var Wr = Vector2.Lerp(j[1], j[2], .6f); Vector2 u = Dirv(E, Wr), h = Dirv(Wr, j[2]);
                return q => { float x = Vector2.Dot(q - Wr, h), y = Vector2.Dot(q - E, u); q = Rot(q, Wr, cc * (full ? 1 : Ss(-26, 22, x))); q = Rot(q, E, b * (full ? 1 : Ss(-62, 58, y))); return World(Rot(q, j[0], a)); };
            }
            var A = ArmAngles(D, p); float bL = A[1] + eL, bE = A[3] + eE, cL = wL, cE = wE - p.wr * m; var H = Arm(J["armL"], A[0], bL, cL, true); var piv = J["piv"][0]; var hand = H(piv); float s0 = dr.Proj(X, 0, Z).z * S;
            Vector2 Lamp(Vector2 q) => hand + Rot((q - piv) * s0, Vector2.zero, lm);
            if (paint != null)
            {
                bool on = false;
                foreach (var n in D.z)
                {
                    Func<Vector2, Vector2> F;
                    switch (n)
                    {
                        case "armL": F = Arm(J["armL"], A[0], bL, cL, false); break;
                        case "armE": F = Arm(J["armE"], A[2], bE, cE, false); break;
                        case "cord": F = H; break;
                        case "leg1": F = Leg(J["leg1"], p.l1 * m, p.k1 * m); break;
                        case "leg2": F = Leg(J["leg2"], p.l2 * m, p.k2 * m); break;
                        case "lamp": F = Lamp; break;
                        case "head": { var ha = J["hair"][0]; var ne = J["neck"][0]; F = q => World(Rot(Rot(q, ha, hr * Ss(170, 420, (q - ha).magnitude)), ne, p.head * m)); break; }
                        default: F = q => { float k = Ss(820, 1420, q.y); var o = Drape(D.dx, q); return World(new Vector2(q.x + o.x + (q.x - R.x) * k * fl, q.y + o.y)); }; on = true; break;
                    }
                    if (on && n[0] == 'a' && edge != null) edge(Dir + "_" + n, F); paint(Dir + "_" + n, F);
                }
            }
            return (hand, Lamp(J["lampC"][0]));
        }
        static readonly float[] DF = { 2.2f, 5.5f, 11.5f, 17, 23 };
        /// <summary>회피는 통그림 다섯 장으로 잇는다. 0이면 뼈대로 그린다.</summary>
        public static int DodgeFrame(double t) { if (t < .6) return 0; for (int i = 0; i < 5; i++) if (t < DF[i]) return i + 1; return 0; }
    }
}
