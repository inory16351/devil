using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    // 일반 노드를 두 단계 이상 올리면 붙는 발동 효과. 패링하지 않아도 악마가 싸운다.
    // 칸마다 조건이 다르다: 일정 시간, 시간마다 확률, 회피하는 순간, 처치하는 순간, 맞지 않고 버틴 시간
    // 3단계가 되면 더 자주, 더 세게 나가고 악마가 직접 나와서 친다
    public sealed partial class Battle
    {
        double timeT, luckT, calmT, dodgeCd, killCd; public readonly int[] Fired = new int[Rules.NodeCount];
        void ResetTriggers() { timeT = luckT = calmT = dodgeCd = killCd = 0; }
        void TickTriggers(DemonStat S, double dt)
        {
            dodgeCd -= dt; killCd -= dt; if (giant != null || !Foes.Any(f => f.Alive)) return; int v;
            if ((v = S.G[0]) > 0 && (timeT += dt) >= Rules.TimeEvery[v - 1] * 60) { timeT = 0; Fire(0, v, S, P.X, P.Z); }
            if ((v = S.G[1]) > 0 && (luckT += dt) >= Rules.LuckEvery * 60) { luckT = 0; if (rnd.Next() < Math.Min(.85, Rules.LuckChance[v - 1] * S.Often)) Fire(1, v, S, P.X, P.Z); }
            if ((v = S.G[5]) > 0 && (calmT += dt) >= Rules.CalmEvery[v - 1] * 60) { calmT = 0; Fire(5, v, S, P.X, P.Z); }
        }
        void DodgeTrigger() { var S = Stat(); int v = S.G[3]; if (v > 0 && dodgeCd <= 0 && Foes.Any(f => f.Alive)) { dodgeCd = Rules.DodgeWait[v - 1] * 60; Fire(3, v, S, P.X0, P.Z0); } }
        void KillTrigger(Foe f) { var S = Stat(); int v = S.G[4]; if (v > 0 && killCd <= 0) { killCd = 40; Fire(4, v, S, f.X, f.Z); } }

        void Fire(int slot, int v, DemonStat S, double x, double z)
        {
            Fired[slot]++; double w = S.Dmg * (v > 1 ? 1.5 : 1), a = S.Area; bool show = v > 1; double hit = show ? 12 : 5;
            List<Foe> L() => Foes.Where(f => f.Alive && f.State != FoeState.Grab).OrderBy(f => M.Hypot(f.X - P.X, f.Z - P.Z)).ToList(); Foe Any() { var l = L(); return l.Count == 0 ? null : l[(int)(rnd.Next() * l.Count)]; }
            
            // 적 하나를 친다. 악마가 나오면 덮치는 순간에 맞춘다
            void One(Foe f, string n, double y, double size, double d, Action<Foe> also = null, double wait = 0)
            {
                if (f == null) return; if (show && wait == 0) Shade(f, Side(f), .40 + .05 * S.Tier);
                After(hit + wait, () => { if (!Here(f)) return; Form(n, f.X, y, f.Z - 8, size, 34, flip: Side(f)); After(3, () => { if (!Here(f)) return; also?.Invoke(f); Hurt(f, d, "proc"); OnSound?.Invoke("chomp", 1); OnShake?.Invoke(.2, Side(f), 0); Stop(2); }); });
            }
            void Spot(string n, double r, double d, double size, double y = 50, double life = 34, Action<Foe> also = null)
            {
                var t = InRange(x, z, r).FirstOrDefault(); if (show && t != null) Shade(t, t.X < x ? -1 : 1, .40 + .05 * S.Tier);
                After(hit, () => { Form(n, x, y, z + (y < 20 ? 2 : -6), size, life, ground: n == "parade"); After(3, () => { foreach (var q in InRange(x, z, r)) { also?.Invoke(q); Hurt(q, d, "proc"); } OnSound?.Invoke("chomp", 1); OnShake?.Invoke(.2, 0, -1); }); });
            }
            void Three(string n, double y, double size, double d, Action<Foe> also = null) { int i = 0; foreach (var f in L().Take(3)) One(f, n, y, size, d, also, 5 * i++); }
            void Hold(Foe f) { Stagger(f, 40); Marks.RemoveAll(m => m.F == f); }
            switch ((int)Kind * 10 + slot)
            {
                // 허기
                case 0: One(L().OrderByDescending(f => f.Bleed > 0 ? 1 : 0).FirstOrDefault(), "bite", 56, 40 * a, 1.1 * w, f => { f.Bleed = 180; f.BleedDmg = .3 * S.Dmg; }); break;
                case 1: { var f = L().LastOrDefault(); if (f == null) break; if (show) Shade(f, Side(f), .42); Lash("tongue", P.X, P.Z, f.X, f.Z, 50, 54, hit - 4); After(hit, () => { if (!Here(f)) return; Hold(f); f.Vx = (P.X - f.X) * .05; f.Vz = (P.Z - f.Z) * .05; Hurt(f, .9 * w, "proc"); OnSound?.Invoke("snap", 1); }); break; }
                case 3: Spot("bite", 120 * a, w, 42 * a); break;
                case 4: Spot("maw", 130 * a, .8 * w, 40 * a, 10); break;
                case 5: Spot("ribs", 190 * a, 1.2 * w, 50 * a, 40, 38); break;
                // 탐욕
                case 10: { int i = 0; var l = L(); for (; i < 2 * v && l.Count > 0; i++) { var t = l[i % l.Count]; double b = rnd.Range(-5, 5); After(i * 4, () => { if (Here(t)) Bullets.Add(new Bullet { X = P.X, Y = 70, Z = P.Z, F = t, D = .6 * S.Dmg, S = Plain(S), Vx = b, Vz = 3 }); }); } if (show && l.Count > 0) Shade(l[0], Side(l[0]), .40); OnSound?.Invoke("throw", 1); break; }
                case 11: One(Any(), "wheel", 70, 32 * a, w * (rnd.Next() < .4 ? .6 : rnd.Next() < .7 ? 1.5 : 3)); break;
                case 13: One(L().FirstOrDefault(), "claw", 66, 36 * a, .9 * w, f => Pile.Add(new Coin { X = f.X, Z = f.Z - 20 })); break;
                case 14: Spot("rain", 130 * a, .8 * w, 42 * a, 3, 40); for (int i = 0; i < 2 * v; i++) Pile.Add(new Coin { X = x + rnd.Range(-60, 60), Z = z + rnd.Range(-40, 40) }); break;
                case 15: Three("rain", 3, 36 * a, .9 * w); break;
                // 게으름
                case 20: One(L().FirstOrDefault(), "heavy", 3, 40 * a, w, f => SlowDown(f, 90)); break;
                case 21: { var f = Any(); if (f == null) break; if (show) Shade(f, Side(f), .42); After(hit, () => Harden(f, S)); break; }
                case 23: Spot("hand", 140 * a, .7 * w, 46 * a, 3, 38, f => SlowDown(f, 120)); break;
                case 24: Puddle(x, z, S.R * (v > 1 ? .9 : .65), S); break;
                case 25: Three("wick", 3, 36 * a, .9 * w, f => SlowDown(f, 60)); break;
                // 원한
                case 30: { var f = L().OrderByDescending(o => o.Nails).FirstOrDefault(); if (f != null) One(f, "stab", 64, 36 * a, w * (.7 + .2 * f.Nails)); break; }
                case 31: One(Any(), "hammer", 64, 36 * a, .9 * w, f => { if (f.State == FoeState.Wind && !f.Locked) f.T -= 30; }); break;
                case 33: Spot("spikes", 130 * a, .8 * w, 42 * a, 3, 36); break;
                case 34: After(6, () => { foreach (var f in L().OrderBy(o => M.Hypot(o.X - x, o.Z - z)).Take(2 * v)) { Surge(x, z, f.X, f.Z, 0); Nail(f, S, 1, .5 * S.Dmg, "proc"); } }); break;
                case 35: One(L().FirstOrDefault(), "maiden", 62, 42 * a, 1.5 * w); break;
                // 외로움
                case 40: One(L().FirstOrDefault(), "noose", 60, 34 * a, .9 * w, f => SlowDown(f, 90)); break;
                case 41: for (int i = 0; i < v; i++) { var f = Any(); if (f != null) Dolls.Add(new Doll { X = P.X, Z = P.Z, F = f, S = S, T = -i * 8, Phase = i * 2 }); } break;
                case 43: One(L().FirstOrDefault(), "hug", 58, 34 * a, .8 * w, Hold); break;
                case 44: for (int i = 0; i < v; i++) { var f = L().OrderBy(o => M.Hypot(o.X - x, o.Z - z)).Skip(i).FirstOrDefault(); if (f != null) Dolls.Add(new Doll { X = x, Z = z, F = f, S = S, T = -10 - i * 8, Phase = i * 2 }); } break;
                case 45: Three("strings", 92, 36 * a, .8 * w, Hold); break;
                // 공포
                case 50: One(L().FirstOrDefault(), "rake", 62, 38 * a, 1.1 * w); break;
                case 51: { var f = L().LastOrDefault(); if (f == null) break; if (show) Shade(f, Side(f), .42); Lash("stalk", P.X, P.Z, f.X, f.Z, 20, 60, hit - 4); After(hit, () => { if (!Here(f)) return; Hold(f); Hurt(f, .9 * w, "proc"); Beat("snap", .2, 2, Side(f)); }); break; }
                case 53: Spot("grasp", 130 * a, .8 * w, 42 * a, 3, 36, f => Scare(f, S, 90, false)); break;
                case 54: After(6, () => Scream(x, z, 170 * a, .8 * w, S)); break;
                case 55: Form("gloom", P.X, 1, P.Z, 46 * a, 42, ground: true); foreach (var f in L().Take(3)) After(12, () => { Hurt(f, .9 * w, "proc"); Scare(f, S, 90, false); }); break;
                // 허영
                case 60: { var f = L().FirstOrDefault(); if (f == null) break; if (show) Shade(f, Side(f), .40); After(hit, () => Beam(P.X, P.Z, f, S, 1.1 * w, 0, "proc")); break; }
                case 61: One(Any(), "facet", 62, 38 * a, 1.2 * w); break;
                case 63: Spot("mirror", 140 * a, .8 * w, 34 * a, 64, 36, f => Dazzle(f, 90)); break;
                case 64: Spot("prism", 150 * a, .9 * w, 42 * a, 60, 36); break;
                case 65: { int i = 0; foreach (var f in L().Take(3)) After(hit + 5 * i++, () => { if (Here(f)) Spotlight(f, .9 * w, 36 * a); }); if (show && i > 0) Shade(L()[0], Side(L()[0]), .42); break; }
                // 슬픔
                case 70: { var f = L().FirstOrDefault(); if (f == null) break; if (show) Shade(f, Side(f), .40); After(hit, () => { if (Here(f)) Tear(f.X, f.Z, 90 * a, w, S, false); }); break; }
                case 71: { var f = Any(); if (f == null) break; if (show) Shade(f, Side(f), .42); After(hit, () => { if (Here(f)) Geyser(f.X, f.Z, 90 * a, 1.1 * w, "proc", true); }); break; }
                case 73: { var f = L().FirstOrDefault(); if (f == null) break; double q = Math.Max(1, M.Hypot(f.X - x, f.Z - z)), u = Math.Min(420, q + 120) / q; if (show) Shade(f, Side(f), .42); After(hit, () => Roll(x, z, x + (f.X - x) * u, z + (f.Z - z) * u, .8 * w, 11)); break; }
                case 74: Puddle(x, z, S.R * (v > 1 ? .9 : .65), S); break;
                case 75: Three("weep", 3, 36 * a, .9 * w, f => f.Wet = 240); break;
                // 질투
                case 80: { var f = L().OrderByDescending(o => o.Hp).FirstOrDefault(); if (f == null) break; if (show) Shade(f, Side(f), .42); After(hit, () => { Bind(f, S); Hurt(f, w, "proc"); Beat("snap", .2, 2); }); break; }
                case 81: { var f = L().FirstOrDefault(); if (f == null) break; var o = Others(f, 520).FirstOrDefault(); if (show) Shade(f, Side(f), .42); After(hit, () => { if (!Here(f)) return; if (Here(o)) Whip(f, o, w); else { Lash("vine", P.X, P.Z, f.X, f.Z, 46, 60); Hurt(f, w, "proc"); } }); break; }
                case 83: Spot("thorns", 130 * a, .9 * w, 42 * a, 3, 36); break;
                case 84: Spot("rose", 150 * a, .9 * w, 40 * a, 56, 36); break;
                case 85: if (show && L().Count > 0) Shade(L()[0], Side(L()[0]), .42); foreach (var f in L().Take(3)) After(hit, () => { Bind(f, S); Hurt(f, .6 * w, "proc"); }); break;
                // 거짓
                case 90: Spot("tails", 150 * a, .9 * w, 44 * a, 3, 36); break;
                case 91: { var f = Any(); if (f == null) break; if (show) Shade(f, Side(f), .42); After(hit, () => { Confuse(f, S); Hurt(f, .5 * w, "proc"); }); break; }
                case 93: { var f = L().FirstOrDefault(); if (f == null) break; if (show) Shade(f, -Side(f), .42); After(hit, () => { if (!Here(f)) return; Form("feint", f.X, 62, f.Z - 10, 38 * a, 36, flip: Side(f)); After(8, () => { Hurt(f, 1.3 * w, "proc"); Beat("snap", .25, 3, -Side(f)); }); }); break; }
                case 94: { int i = 0; foreach (var f in L().OrderBy(o => M.Hypot(o.X - x, o.Z - z)).Take(v)) After(6 + 5 * i++, () => { Surge(x, z, f.X, f.Z, 0); Confuse(f, S); }); break; }
                case 95: Spot("parade", 190 * a, 1.1 * w, 58 * a, 1, 40); break;
            }
        }
        // 성장에 따라 악마가 모습을 드러내는 정도. 갓 계약한 악마는 그림자 속에만 있고, 핵심 노드를 열수록 자주 나온다
        int autos;
        bool ShowAuto(Foe f, int m, DemonStat S)
        {
            if (S.Tier == 0 || ++autos % (S.Both ? 1 : S.Tier > 1 ? 2 : 3) != 0) return false;
            Shade(f, m, .34 + .05 * S.Tier); if (S.Both && giant == null) { var e = Form(Lunge(f.X, -m, .6, new[] { 18 }), 0, f.Z - 14, .40, 50); e.Spirit = true; }
            return true;
        }
    }
}
