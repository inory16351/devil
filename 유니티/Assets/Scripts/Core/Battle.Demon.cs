using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public sealed class Coin { public double X, Z, T; }
    public sealed class Bullet { public Foe F; public double X, Y, Z, Vx, Vz, T, D; public int Hop; public DemonStat S; public bool Done; }
    public sealed class Pool { public double X, Z, R, T, L = 330; public DemonStat S; public FxEvent E; public bool Done; }
    public sealed class Doll { public Foe F; public double X, Z, T, Phase; public int State, Hits, Jumps, M = 1; public DemonStat S; public bool FromParry, NoPull, Done; }
    public sealed class Giant { public Foe F; public int Power, M; public double T = -13, X, Z, Cx, Cz, Mz, Dim; public DemonStat S; public bool Body; public FormEvent Act; }

    // 악마의 공격. 전부 자동으로 나간다. 평소 공격, 확률 공격, 권능, 호응, 패링 연계, 현신이 있다
    public sealed partial class Battle
    {
        public double Gauge; public List<Coin> Pile = new List<Coin>(); public List<Bullet> Bullets = new List<Bullet>(); public List<Pool> Pools = new List<Pool>(); public List<Doll> Dolls = new List<Doll>();
        public Giant giant; public double ReachX, ReachZ; public bool Reaching; public double Dealt;
        sealed class Later { public double T; public Action Run; } readonly List<Later> later = new List<Later>();
        int kills, full; double lull, still, power, parryMul = 1, reachT, reachHit = 13; Foe reachFoe; bool reached; int reachM = 1;

        void NewField() { kills = 0; lull = 0; }
        void ResetDemon() { ResetTriggers(); foreach (var o in Pools) o.E.Hold = 0; Gauge = 0; kills = full = 0; lull = still = power = 0; Pile.Clear(); Bullets.Clear(); Pools.Clear(); Dolls.Clear(); Decoys.Clear(); later.Clear(); giant = null; Reaching = false; }
        public DemonStat Stat()
        {
            var s = Rules.Demon((int)Kind, Ranks, Branch, kills, lull / 60, Pile.Count, still / 60, Streak, P.Max - P.Hp); double k = Hero.Bold * (1 + Boost); s.Dmg *= k; s.D *= k; s.Pd *= k; s.Often *= Hero.Sly; s.P = Math.Min(.7, s.P * Hero.Sly); for (int i = 0; i < s.Parry.Length; i++) s.Parry[i] *= k; return s;
        }
        void After(double t, Action run) => later.Add(new Later { T = t, Run = run });
        static double Dist(Foe a, Foe b) => M.Hypot(a.X - b.X, a.Z - b.Z);
        List<Foe> InRange(double x, double z, double r) => Foes.Where(f => f.Alive && M.Hypot(f.X - x, (f.Z - z) * 1.15) < r + 20).ToList();
        List<Foe> Others(Foe f, double r = 1e9) => Foes.Where(o => o != f && o.Alive && Dist(o, f) < r).OrderBy(o => Dist(o, f)).ToList();
        static void SlowDown(Foe f, double n) => f.Slow = Math.Max(f.Slow, n);
        bool Here(Foe f) => f != null && f.Alive && Foes.Contains(f);

        void Hurt(Foe f, double d, string by = "auto")
        {
            if (!Here(f)) return; if (by == "parry") d *= parryMul; if (Kind == DemonKind.Grudge) d *= 1 + .08 * Stat().F[0] * f.Nails; if (Newer) d = Weight(f, d, by); f.By = by; Dealt += Math.Min(d, Math.Max(0, f.Hp)); f.Hp -= d; f.HpShow = 90; f.Flash = .9; f.Vq = -.10; bool end = f.Hp <= .01 && f.State != FoeState.Grab; if (Newer) Share(f, d); if (end) Kill(f); OnHit?.Invoke(f, Math.Min(2, d / Math.Max(1, Stat().Dmg) * .6), by, end);
        }
        void Kill(Foe f) { if (f.State == FoeState.Dead) return; Result.Kills++; if (f.Aura != null) f.Aura.Hold = 0; KillNodes(f); f.State = FoeState.Dead; f.T = 0; f.Vq = -.12; OnSound?.Invoke("kill", 1); if (f.By == "parry") Surge(f.X, f.Z, P.X, P.Z, 16); }
        void Burst(double x, double z, double r, double d, string n, string by = "proc", double size = 0, double y = 50, double life = 30)
        {
            Fx(n, x, n == "ring" ? 1 : n == "spikes" ? 3 : y, z - 6, size > 0 ? size : r * .36, life: life, ground: n == "ring"); OnSound?.Invoke("chomp", 1); OnShake?.Invoke(.2, 0, -1); foreach (var q in InRange(x, z, r)) Hurt(q, d, by);
        }

        // ---------- 노드마다 다른 공격 형태 ----------
        // 새 형태는 평소 공격보다 한 단계 앞에 보인다. 피해와 범위는 부른 쪽에서 정하고 여기서는 모습만 낸다
        int swings;
        void Form(string n, double x, double y, double z, double size, double life = 34, bool ground = false, int flip = 1, double dx = 0, double dz = 0, double delay = 0)
        { int was = pri; pri = Math.Max(pri, 2); Fx(n, x, y, z, size, life: life, ground: ground, flip: flip, dx: dx, dz: dz, delay: delay); pri = was; }
        // 악마가 비치는 영체로 나타나 직접 친다. 노드를 키울수록 자주, 크게 나온다. 치는 순간은 12프레임 뒤다
        double shadeT = -999;
        void Shade(Foe f, int m, double k, double delay = 0)
        {
            if (giant != null || Frame - shadeT < 26 && k < .5) return; shadeT = Frame;
            if (delay > 0) After(delay, () => { if (giant == null && Here(f)) Form(Lunge(f.X, m, k * 1.5, new[] { 12 }), 0, f.Z + 8, k, 44).Spirit = true; }); else Form(Lunge(f.X, m, k * 1.5, new[] { 12 }), 0, f.Z + 8, k, 44).Spirit = true;
        }
        // 한 자리에서 다른 자리로 뻗는 형태. 혀와 날개가 쓴다
        void Lash(string n, double x0, double z0, double x1, double z1, double y, double max, double delay = 0)
        { double dx = x1 - x0, dz = z1 - z0, d = Math.Max(1, M.Hypot(dx, dz)); Form(n, (x0 + x1) / 2, y, (z0 + z1) / 2 - 8, Math.Min(max, Math.Max(26, d / 6.6)), 30, dx: dx / d, dz: dz / d, delay: delay); }

        // ---------- 노드 효과 ----------
        bool Counts(Foe f) => Kind == DemonKind.Hunger ? f.By == "parry" : Kind == DemonKind.Sloth ? Pools.Any(o => M.Hypot(f.X - o.X, (f.Z - o.Z) * 1.15) < o.R + 20) : Kind == DemonKind.Grudge && f.HitMe;
        void KillNodes(Foe f)
        {
            kills++; lull = 0; KillTrigger(f); if (Counts(f)) Result.Progress++; var S = Stat(); int n = f.Nails; if (Newer) KillMore(f, S);
            if (Kind == DemonKind.Hunger && S.F[4] > 0) Gauge = Math.Min(1, Gauge + .25 * S.F[4]); if (Kind == DemonKind.Hunger && S.F[5] > 0 && f.Bitten > 0) After(8, () => Burst(f.X, f.Z, 130 * S.Area, S.Dmg * S.F[5], "ribs", size: 36 * S.Area, life: 36));
            foreach (var e in f.NailFx) e.Hold = 0; f.NailFx.Clear(); f.Nails = 0; if (S.Curse > 0 && n > 0) { Form("curse", f.X, 1, f.Z, 34 * S.Area, 40, ground: true); foreach (var o in Others(f).Take(S.Curse)) After(8, () => Nail(o, S, n, 0)); }
        }
        void HurtNodes(Foe f) { calmT = 0; var S = Stat(); HurtMore(S); if (S.Revenge > 0 && Here(f)) After(10, () => { if (Here(f)) Form("stab", f.X, 66, f.Z - 10, 34, 32, flip: f.X < P.X ? -1 : 1); Nail(f, S, S.Revenge, S.Pd, "proc"); }); }
        void ParryNodes(Foe f, bool perfect)
        {
            var S = Stat(); Applaud(); if (Kind == DemonKind.Vanity && S.F[4] > 0) Gauge = Math.Min(1, Gauge + .25 * S.F[4]); if (Kind == DemonKind.Grudge && S.F[5] > 0) After(16, () => Nail(f, S, S.F[5], 0));
            if (Kind == DemonKind.Lonely && perfect) for (int i = 0; i < S.F[5]; i++) Dolls.Add(new Doll { X = P.X, Z = P.Z, F = f, T = -20 - i * 6, S = S, Phase = i * 2 });
        }
        void WindNodes(Foe f) { var S = Stat(); if (f.Shaky > 0) { f.T -= f.Shaky; f.Shaky = 0; } if (Kind == DemonKind.Deceit) Tempt(f); if (Kind == DemonKind.Grudge && rnd.Next() < S.P) Nail(f, S, 1, S.Pd, "proc"); }
        void JustNodes(Foe f)
        {
            var S = Stat(); int v = S.F[8]; double x = P.X0, z = P.Z0;
            if (Newer) { if (v > 0 && f != null) JustMore(f, S, v, x, z); return; } if (v > 0 && f != null) switch (Kind)
            {
                case DemonKind.Hunger: Burst(x, z, S.R * 1.1, 1.2 * S.Dmg * (v > 2 ? 2 : v > 1 ? 1.4 : 1), "maw", "auto", S.R * .33, 12); break;
                case DemonKind.Greed: for (int i = 0; i < 2 * v; i++) Pile.Add(new Coin { X = x + rnd.Range(-60, 60), Z = z + rnd.Range(-40, 40) }); break;
                case DemonKind.Sloth: Puddle(x, z, S.R * (v > 2 ? 1.1 : v > 1 ? .9 : .75), S); break;
                case DemonKind.Grudge: Form("hammer", f.X, 64, f.Z - 10, 32, 32, flip: f.X < P.X ? -1 : 1); Nail(f, S, v, .5 * S.Dmg, "proc"); break;
                default: for (int i = 0; i < v; i++) Dolls.Add(new Doll { X = x + i * 30, Z = z + i * 12, F = f, T = -i * 6, S = S, Phase = i * 2 }); break;
            }
            if (Kind == DemonKind.Greed && S.F[4] > 0) { var take = Pile.Take(4 * S.F[4]).ToList(); Pile.RemoveRange(0, take.Count); if (take.Count > 0 && f != null) Lash("wing", x, z, f.X, f.Z, 56, 52, 4); for (int i = 0; i < take.Count; i++) { var c = take[i]; After(6 + i * 3, () => { var t = Near(); if (t != null) Bullets.Add(new Bullet { X = c.X, Y = 20, Z = c.Z, F = t, D = S.D, S = Plain(S), T = 4, Hop = 9 }); }); } }
        }
        DemonStat Plain(DemonStat s) { var q = Stat(); q.P = 0; q.D = s.D; return q; }
        // 권능: 정해진 시간마다 저절로 나간다
        void Power(DemonStat S, int v, List<Foe> L)
        {
            { var t = Kind == DemonKind.Hunger ? L.OrderBy(o => o.Hp).First() : L.OrderBy(o => M.Hypot(o.X - P.X, o.Z - P.Z)).ElementAt(L.Count >> 1); Shade(t, t.X < P.X ? -1 : 1, .52 + .05 * v); }
            if (Newer) { PowerMore(S, v, L); return; }
            switch (Kind)
            {
                case DemonKind.Hunger:
                    { var f = L.OrderBy(o => o.Hp).First(); bool eat = !f.Boss && f.Hp <= f.MaxHp * new[] { .20, .25, .30 }[v - 1]; Form("maw", f.X, 10, f.Z + 4, S.R * .46, 40, delay: 4); After(12, () => { if (!Here(f)) return; Form("bite", f.X, 60, f.Z - 8, S.R * .46, 30, flip: f.X < P.X ? -1 : 1); Hurt(f, eat ? 1000 : 2.6 * S.Dmg, "proc"); OnSound?.Invoke("snap", 1); Stop(5); OnShake?.Invoke(.4, 0, -1); }); break; }
                case DemonKind.Greed:
                    for (int i = 0; i <= v; i++) Pile.Add(new Coin { X = P.X + rnd.Range(-140, 140), Z = P.Z + rnd.Range(-80, 80) });
                    { int i = 0; foreach (var f in L.OrderBy(o => M.Hypot(o.X - P.X, o.Z - P.Z)).Take(3)) Form("rain", f.X, 3, f.Z - 4, 34 * S.Area, 40, delay: 6 + 6 * i++); }
                    for (int i = 0; i < Pile.Count; i++) { var c = Pile[i]; After(8 + i * 2, () => { var t = L.Where(Here).OrderBy(o => M.Hypot(o.X - c.X, o.Z - c.Z)).FirstOrDefault(); if (t != null) Hurt(t, .35 * S.Dmg, "proc"); }); } break;
                case DemonKind.Sloth: foreach (var f in L) SlowDown(f, 60 * (v + 1)); Form("lull", (P.X + L.Average(f => f.X)) / 2, 1, (P.Z + L.Average(f => f.Z)) / 2, 84, 44, ground: true); OnSound?.Invoke("slam", 1); break;
                case DemonKind.Grudge: { var T = L.Where(f => v > 2 || f.Nails > 0).ToList(); if (T.Count == 0) T = L.Take(1).ToList(); for (int i = 0; i < T.Count; i++) { var f = T[i]; if (i < 3) Form("curse", f.X, 1, f.Z, 30, 40, ground: true, delay: i * 4); After(i * 4, () => Nail(f, S, 1, .7 * S.Dmg, "proc")); } break; }
                default: { var f = L.OrderBy(o => M.Hypot(o.X - P.X, o.Z - P.Z)).ElementAt(L.Count >> 1); Pull(f, S.R * 1.7, S.Pd * (v > 2 ? 2 : 1), true); break; }
            }
        }
        void Puddle(double x, double z, double r, DemonStat S)
        {
            bool sad = Kind == DemonKind.Sorrow; var same = sad ? Pools.Find(o => !o.Done && M.Hypot(o.X - x, o.Z - z) < o.R * .9) : null; if (same != null) { same.T = Math.Min(same.T, 30); return; } // 물이 고인 자리에는 새로 만들지 않고 그 웅덩이가 다시 차오른다
            if (sad && S.B > 0) foreach (var o in Pools.Where(o => !o.Done && M.Hypot(o.X - x, o.Z - z) > 60).OrderBy(o => M.Hypot(o.X - x, o.Z - z)).Take(S.B).Where(o => M.Hypot(o.X - x, o.Z - z) < 620)) Roll(o.X, o.Z, x, z, S.Dmg);
            while (Pools.Count > 7) { Pools[0].E.Hold = 0; Pools.RemoveAt(0); } Pools.Add(new Pool { X = x, Z = z, R = r, S = S, E = Fx(sad ? "puddle" : "pool", x, 1, z, r / 2.7, life: 44, hold: 14, ground: true) });
        }
        void Nail(Foe f, DemonStat S, int n, double d, string by = "auto")
        {
            if (!Here(f)) return;
            for (int i = 0; i < n; i++) { int j = f.Nails; if (j < 5) { f.Nails = j + 1; f.NailFx.Add(Fx("nail", f.X, 36, f.Z - 6, 22 * (1 + .12 * S.Tier), life: 46, delay: i * 3, follow: f, ox: (j - 2) * 17, oy: 30 + j % 2 * 22, oz: -6 - j, hold: 13, flip: j % 2 == 1 ? 1 : -1)); } }
            if (S.F[4] > 0 && f.State == FoeState.Wind && !f.Locked) f.T -= 18 * S.F[4];
            if (S.F[3] > 0 && f.Nails >= 5) { foreach (var e in f.NailFx) e.Hold = 0; f.NailFx.Clear(); f.Nails = 0; After(14, () => { if (Here(f)) Burst(f.X, f.Z, 120 * S.Area, 1.6 * S.Dmg * S.F[3], "maiden", size: 42 * S.Area, y: 60, life: 36); }); }
            if (d > 0) After(4, () => { Hurt(f, d * n, by); OnSound?.Invoke("chomp", 1); OnShake?.Invoke(.14, 0, -1); });
        }
        void Harden(Foe f, DemonStat S, string by = "proc")
        {
            if (!Here(f) || f.State == FoeState.Grab || f.Wax) return; if (f.Boss) { Hurt(f, S.Dmg, "proc"); return; } f.Wax = true; Stagger(f, 74); f.Vx = f.Vz = f.Vy = 0; Marks.RemoveAll(m => m.F == f); Fx("harden", f.X, 2, f.Z - 12, 24 * (1 + .12 * S.Tier), life: 74);
            After(42, () => { f.Wax = false; if (!Here(f)) return; Hurt(f, S.Pd, by); OnSound?.Invoke("snap", 1); OnShake?.Invoke(.35, 0, -1); Stop(3); if (S.F[4] > 0) foreach (var o in Others(f, 150)) Hurt(o, .8 * S.Dmg * S.F[4], by); });
        }
        void Pull(Foe f, double r, double pd, bool all = false)
        {
            if (all) { int i = 0; foreach (var o in InRange(f.X, f.Z, r).Take(4)) Form("strings", o.X, 92, o.Z - 6, o == f ? 40 : 30, 38, delay: 2 * i++); } else Fx("noose", f.X, 60, f.Z - 6, r * .13, life: 38); OnSound?.Invoke("maw", 1);
            foreach (var o in InRange(f.X, f.Z, r)) { if (o != f && o.State != FoeState.Grab) { o.X = M.Mix(o.X, f.X, .1); double n = Dist(f, o); if (n == 0) n = 1; Stagger(o, 46); o.Vx = (f.X - o.X) / n * Math.Min(15, n * .09); o.Vz = (f.Z - o.Z) / n * Math.Min(13, n * .08); Marks.RemoveAll(m => m.F == o && !o.Boss); } After(12, () => Hurt(o, pd, "proc")); }
        }

        // ---------- 평소 공격 ----------
        void Auto(Foe f, DemonStat S)
        {
            if (Newer) { AutoMore(f, S); return; }
            switch (Kind)
            {
                case DemonKind.Hunger:
                    int pulled = 0; if (S.F[1] > 0) foreach (var o in Others(f, S.R * (1.7 + .5 * S.F[1]))) if (o.State == FoeState.Idle || o.State == FoeState.Stagger) { Stagger(o, 26); o.Vx = (f.X - o.X) * .07; o.Vz = (f.Z - o.Z) * .07; if (pulled++ < 2) Lash("tongue", f.X, f.Z, o.X, o.Z, 46, 46); }
                    // 첫 번째 핵심을 열면 세 번에 한 번, 두 번째를 열면 두 번에 한 번 바닥에서 입이 벌어진다
                    bool pit = S.Tier > 0 && ++swings % (S.Tier > 1 ? 2 : 3) == 0;
                    void Bite(double x, double z, double r, double d, string by) { if (by == "auto" ? pit : r > S.R) Form("maw", x, 10, z + 4, r * .34, 34); else Fx("bite", x, 56, z - 8, r * .40, life: 30, flip: reachM); foreach (var o in InRange(x, z, r)) { o.Bitten = 40; if (S.F[0] > 0) { o.Bleed = 180; o.BleedDmg = .3 * S.Dmg * S.F[0]; } Hurt(o, d, by); } OnSound?.Invoke("chomp", 1); OnShake?.Invoke(by == "proc" ? .5 : .24, reachM, 0); Stop(by == "proc" ? 6 : 4); }
                    Bite(f.X, f.Z, S.R, S.D, "auto"); for (int i = 0; i < S.F[3]; i++) After(11 + i * 9, () => Bite(f.X + rnd.Range(-26, 26), f.Z, S.R * .72, S.D * .45, "proc")); if (rnd.Next() < S.P) After(16, () => Bite(f.X, f.Z, S.R * 1.7, S.Pd, "proc")); break;
                case DemonKind.Greed:
                    { var L = Foes.Where(o => o.Alive).OrderBy(o => o == f ? -1 : M.Hypot(o.X - P.X, o.Z - P.Z)).ToList(); if (L.Count == 0) break;
                      for (int i = 0; i < S.Num; i++) { var t = L[i % Math.Min(L.Count, 1 + S.Tier)]; After(i * 5, () => { if (!Here(t)) return; double d = S.D; if (S.Gamble > 0 && Pile.Count > 0) { Pile.RemoveAt(0); double luck = rnd.Next() < .4 ? .5 : rnd.Next() < .67 ? 1.5 : S.Gamble > 1 ? 5 : 3; d *= luck; if (luck > 2) Form("wheel", t.X, 70, t.Z - 10, 26 * S.Area, 44); } double a = rnd.Range(-.7, .7); Bullets.Add(new Bullet { X = P.X, Y = 70, Z = P.Z, F = t, D = d, S = S, Vx = Math.Sin(a) * 5 - (P.X - t.X) * .01, Vz = Math.Cos(a) * 3, Hop = S.F[1] }); OnSound?.Invoke("throw", 1); }); } break; }
                case DemonKind.Sloth:
                    { double r = S.R; void Drop(Foe o, double t) => After(t, () => { Puddle(o.X, o.Z, r, S); if (S.Dot > 1) Form("wick", o.X, 3, o.Z - 2, r * .24 * (1 + .15 * S.Tier), 42, delay: 18); else if (S.Tier > 0) Fx("heavy", o.X, 3, o.Z - 4, r * .26, life: 36); foreach (var q in InRange(o.X, o.Z, r)) Hurt(q, S.D); if (S.F[1] > 0) After(8, () => Burst(o.X, o.Z, r * .9, .7 * S.Dmg * S.F[1], "hand", size: r * .32, y: 3, life: 38)); OnSound?.Invoke("slam", 1); OnShake?.Invoke(.2, 0, -1); });
                      Drop(f, 3); int i = 0; foreach (var o in Others(f).Take(S.F[5])) Drop(o, 12 + i++ * 9); still = 0; break; }
                case DemonKind.Grudge: { if (S.F[0] > 0 && ++swings % (S.Tier > 1 ? 2 : 3) == 0) Form("hammer", f.X, 62, f.Z - 10, 28 * (1 + .12 * S.Tier), 30, flip: reachM); Nail(f, S, 1, S.D); int i = 0; foreach (var o in Others(f, 420 * S.Area).Take(S.F[1])) After(6 + i++ * 5, () => Nail(o, S, 1, S.D * .5)); break; }
                default: { var L = Foes.Where(o => o.Alive).ToList(); for (int i = 0; i < S.Num; i++) { int j = i; After(i * 7, () => Dolls.Add(new Doll { X = P.X, Z = P.Z, F = j > 0 ? L[j % L.Count] : f, S = S, Phase = rnd.Range(0, 6) })); } break; }
            }
        }

        void TickDemon(double dt)
        {
            var S = Stat(); double d5 = Math.Max(dt, .5); foreach (var q in later) q.T -= d5; var ready = later.Where(q => q.T <= 0).ToList(); later.RemoveAll(q => q.T <= 0); foreach (var q in ready) q.Run();
            bool any = Foes.Any(f => f.Alive); if (any) lull += dt; still = P.State == HeroState.Idle && M.Hypot(P.Mx, P.Mz) < .6 ? still + dt : Math.Max(0, still - dt * 2);
            // 기운이 다 차면 나간다. 그때까지 피하고 막으며 버틴다
            if (any && giant == null && !Reaching) Gauge = Math.Min(1, Gauge + dt / 60 / S.T * (P.Hp <= 2 ? Hero.Glare : 1));
            if (any && S.Every > 0 && giant == null && (power += dt / 60) >= S.Every) { power = 0; Power(S, S.F[7], Foes.Where(f => f.Alive).ToList()); }
            TickTriggers(S, dt);
            if (!Reaching) { var tg = Near(); if (Gauge >= 1 && tg != null && giant == null && M.Hypot(tg.X - P.X, tg.Z - P.Z) < 820) { Reaching = true; reachT = 0; reachFoe = tg; reached = false; reachM = tg.X < P.X ? -1 : 1; reachHit = ShowAuto(tg, reachM, S) || Kind != DemonKind.Greed && Kind != DemonKind.Lonely ? 13 : 3; ReachX = P.X; ReachZ = P.Z; Gauge = 0; } }
            else
            {
                reachT += dt; if (!Here(reachFoe) && !reached) reachFoe = Near() ?? reachFoe; double k = Math.Min(1, .24 * dt); ReachX = M.Mix(ReachX, reachFoe.X, k); ReachZ = M.Mix(ReachZ, reachFoe.Z, k);
                if (reachT >= reachHit && !reached) { reached = true; if (Here(reachFoe) && reachFoe.State != FoeState.Grab) Auto(reachFoe, S); } if (reachT > 34) Reaching = false;
            }
            foreach (var f in Foes.ToArray()) { if (f.Bitten > 0) f.Bitten -= dt; if (f.Bleed > 0 && f.Alive) { f.Bleed -= dt; double h = f.BleedDmg * dt / 60; f.Hp -= h; Dealt += h; f.HpShow = Math.Max(f.HpShow, 20); if (f.Hp <= 0 && f.State != FoeState.Grab) Kill(f); } }
            TickBullets(dt); TickPools(dt); TickDolls(dt); if (Newer) TickStates(S, dt);
        }
        void TickBullets(double dt)
        {
            foreach (var b in Bullets.ToArray())
            {
                b.T += dt; var f = b.F; if (!Here(f)) { b.Done = true; Pile.Add(new Coin { X = b.X, Z = b.Z }); continue; }
                double dx = f.X - b.X, dz = f.Z - b.Z, n = M.Hypot(dx, dz), k = Math.Min(1, b.T * .03); if (n == 0) n = 1; b.Vx = M.Mix(b.Vx, dx / n * 15, k); b.Vz = M.Mix(b.Vz, dz / n * 13, k); b.X += b.Vx * dt; b.Z += b.Vz * dt; b.Y = M.Mix(b.Y, 58, .1); if (n >= 34 && b.T <= 90) continue;
                b.Done = true; Hurt(f, b.D); var S = b.S; if (S.F[0] > 0) SlowDown(f, 90 * S.F[0]); OnSound?.Invoke("chomp", .6); OnShake?.Invoke(.10, Math.Sign(dx), 0);
                if (b.Hop > 0 && b.Hop < 9) { var o = Others(f, 520).FirstOrDefault(); if (o != null) After(1, () => Bullets.Add(new Bullet { X = f.X, Y = 60, Z = f.Z, F = o, D = b.D * .7, S = S, Vx = rnd.Range(-5, 5), Vz = 4, Hop = b.Hop - 1 })); }
                if (rnd.Next() < S.P) { Fx("coins", f.X, 64, f.Z - 8, S.R * .42, life: 40); foreach (var o in InRange(f.X, f.Z, S.R * 1.4)) Hurt(o, S.Pd, "proc"); Stop(4); OnShake?.Invoke(.4, 0, -1); for (int i = 0; i < S.F[5]; i++) { int j = i; After(15 + i * 13, () => Burst(f.X + (j > 0 ? -50 : 50), f.Z + 20, S.R * 1.2, S.Pd * .6, "rain", size: S.R * .44, life: 40)); } for (int i = 0; i < 3; i++) Pile.Add(new Coin { X = f.X + rnd.Range(-80, 80), Z = f.Z + rnd.Range(-50, 50) }); }
                else Pile.Add(new Coin { X = f.X + rnd.Range(-40, 40), Z = f.Z - rnd.Range(10, 40) });
            }
            Bullets.RemoveAll(b => b.Done); while (Pile.Count > 16) Pile.RemoveAt(0); foreach (var c in Pile) c.T += dt;
        }
        void TickPools(double dt)
        {
            foreach (var o in Pools.ToArray())
            {
                double t0 = o.T; o.T += dt; if (o.T > o.L) { o.E.Hold = 0; o.Done = true; if (Kind == DemonKind.Sloth && o.S.F[3] > 0) Burst(o.X, o.Z, o.R, o.S.Dmg * o.S.F[3], "heavy", size: o.R * .34, y: 2, life: 40); continue; }
                if (Kind == DemonKind.Sorrow) { SoakPool(o, t0, dt); continue; }
                foreach (var f in InRange(o.X, o.Z, o.R)) { SlowDown(f, o.S.F[0] > 0 ? 120 * o.S.F[0] : 4); double h = o.S.D * o.S.Dot * .8 * dt / 60; f.Hp -= h; Dealt += h; f.HpShow = Math.Max(f.HpShow, 20); if (f.Hp <= 0 && f.State != FoeState.Grab) Kill(f); if (Math.Floor(o.T / 60) != Math.Floor(t0 / 60) && rnd.Next() < o.S.P) Harden(f, o.S); }
            }
            Pools.RemoveAll(o => o.Done);
        }
        void TickDolls(double dt)
        {
            while (Dolls.Count(o => !o.FromParry) > 5) Dolls.Remove(Dolls.Last(o => !o.FromParry)); // 한꺼번에 몰려 화면을 덮지 않게 한다
            foreach (var o in Dolls.ToArray())
            {
                o.T += dt; var f = o.F; if (!Here(f)) { var n = Near(); if (n != null && o.State < 2) { o.F = f = n; if (o.T > 0) o.State = 1; } else if (o.State != 3) { o.State = 3; o.T = 0; } }
                if (o.State == 2 && o.S.F[1] > 0 && Here(f)) { SlowDown(f, 20); if (o.S.F[1] > 1 && f.State == FoeState.Wind && !f.Locked) f.T -= dt * .35; }
                if (o.State == 0 && o.T > 12) { o.State = 1; o.T = 0; }
                else if (o.State == 1) { double dx = f.X - o.X, dz = f.Z - 14 - o.Z, n = M.Hypot(dx, dz); if (n == 0) n = 1; o.M = dx < 0 ? -1 : 1; o.X += dx / n * Math.Min(n, 9 * dt); o.Z += dz / n * Math.Min(n, 7.74 * dt); if (n < 26) { o.State = 2; o.T = 0; if (o.Hits == 0 && !o.FromParry && rnd.Next() < o.S.P) After(4, () => { if (Here(f)) Pull(f, o.S.R, o.S.Pd); }); } }
                else if (o.State == 2)
                {
                    o.X = f.X - o.M * 18; o.Z = f.Z - 12; if (o.T > 14)
                    {
                        o.T = 0; o.Hits++; Hurt(f, o.S.D, o.FromParry ? "parry" : "auto"); OnSound?.Invoke("chomp", .7); if (o.Hits == 3 && (o.S.F[0] > 0 || o.S.Big > 1)) Form("hug", f.X, 58, f.Z - 10, 24 * o.S.Big, 32, flip: o.M);
                        if (o.Hits >= 3 + o.S.F[0]) { if (o.S.F[3] > 0) Burst(f.X, f.Z, 110, .8 * o.S.Dmg * o.S.F[3], "seam", size: 32, y: 56, life: 34); var nx = o.Jumps < o.S.F[4] ? Others(f, 700).FirstOrDefault() : null; if (nx != null) { Surge(f.X, f.Z, nx.X, nx.Z, 0); o.Jumps++; o.F = nx; o.State = 1; o.Hits = 0; o.T = 0; } else { o.State = 3; o.T = 0; } }
                    }
                }
                else if (o.State == 3 && o.T > 16) o.Done = true;
            }
            Dolls.RemoveAll(o => o.Done);
        }

        // ---------- 패링 연계 ----------
        void Call(Foe f, int pw) { if (giant != null && giant.T < 14) { giant.Power = Math.Max(giant.Power, pw); return; } Reaching = false; giant = new Giant { F = f, Power = pw, X = f.X, Z = f.Z + 6, M = f.X < P.X ? -1 : 1 }; OnSound?.Invoke("call", 1); if (pw < 4) Surge(P.X, P.Z, f.X, f.Z, 10); }
        // 그림자 물살이 땅을 타고 한 자리에서 다른 자리로 달려간다. 패링한 힘이 악마의 공격으로, 쓰러진 적의 그림자가 주인공에게로 이어진다
        void Surge(double x0, double z0, double x1, double z1, double delay)
        {
            double dx = x1 - x0, dz = z1 - z0, n = M.Hypot(dx, dz); if (n < 70) return; int was = pri; pri = 2; Fx("flow", (x0 + x1) / 2, 16, (z0 + z1) / 2 - 2, Math.Min(56, n / 7.1), life: 20, dx: dx / n, dz: dz / n, delay: delay); pri = was;
        }
        void Signature(int p, double x, double z, int m, double s)
        {
            int back = p == 1 ? -m : m; pri = 2; if (Newer) { SignatureMore(p, x, z, back, s); pri = 1; return; }
            switch (Kind)
            {
                case DemonKind.Hunger: if (p == 0) Fx("bite", x, 86, z - 10, 44 * s, life: 30, flip: back); else if (p == 1) Fx("tongue", x, 84, z - 10, 50 * s, life: 30, flip: back); else Fx("maw", x, 14, z + 4, 62 * s, life: 40); break;
                case DemonKind.Greed: Fx(new[] { "claw", "wing", "coins" }[p], x, new[] { 88, 92, 82 }[p], z - 10, new[] { 42, 50, 58 }[p] * s, life: new[] { 32, 34, 46 }[p], flip: back); break;
                case DemonKind.Sloth: Fx(new[] { "heavy", "hand", "wick" }[p], x, 3, z - 10, new[] { 46, 50, 50 }[p] * s, life: 46, flip: back); break;
                case DemonKind.Grudge: Fx(new[] { "stab", "hammer", "maiden" }[p], x, new[] { 86, 84, 76 }[p], z - 10, new[] { 44, 48, 54 }[p] * s, life: 36, flip: p == 1 ? -m : m); break;
                default: Fx(new[] { "noose", "hug", "strings" }[p], x, new[] { 86, 76, 110 }[p], z - 10, new[] { 42, 46, 56 }[p] * s, life: 38, flip: back); break;
            }
            pri = 1;
        }
        void Finisher(Foe f, DemonStat S, double x, double z)
        {
            if (Newer) { FinishMore(f, S, x, z); return; }
            switch (Kind)
            {
                case DemonKind.Greed: { int n = Pile.Count; Pile.Clear(); Hurt(f, n * .25 * S.Dmg, "parry"); break; }
                case DemonKind.Sloth: foreach (var o in Pools) { foreach (var q in InRange(o.X, o.Z, o.R)) if (q != f) Harden(q, S, "parry"); o.T = 1e9; } break;
                case DemonKind.Grudge: { int n = f.Nails; foreach (var e in f.NailFx) e.Hold = 0; f.NailFx.Clear(); f.Nails = 0; Hurt(f, n * .6 * S.Dmg, "parry"); break; }
                case DemonKind.Lonely: for (int i = 0; i < 1 + S.Num; i++) { double a = i * 2.4; Dolls.Add(new Doll { X = x + Math.Cos(a) * 110, Z = z + Math.Sin(a) * 80, F = f, S = S, Hits = 1, FromParry = true, Phase = i }); } break;
            }
        }
        // 덮치는 동작. 어둠에서 솟아 웅크렸다가 뻗고, 되돌아오는 공격이 있으면 몸을 돌려 다시 친 뒤 가라앉는다
        static List<ActKey> Lunge(double x, int m, double s, int[] hits)
        {
            var L = new List<ActKey>(); int D = m; double X = x - D * 230 * s, B = 90 * s;
            for (int i = 0; i < hits.Length; i++)
            {
                int h = hits[i]; if (i == 0) { L.Add(new ActKey(0, 1, X, D)); L.Add(new ActKey(3, 2, X, D)); L.Add(new ActKey(6, 3, X, D)); } else { L.Add(new ActKey(h - 8, 7, X, D)); L.Add(new ActKey(h - 5, 3, X, D)); }
                L.Add(new ActKey(h - 3, 4, X - D * 14 * s, D)); L.Add(new ActKey(h, 5, x - D * B, D));
                if (i < hits.Length - 1) { X = x + D * 120 * s; L.Add(new ActKey(h + 3, 6, x - D * B * .6, D)); D = -D; } else { L.Add(new ActKey(h + 9, 6, x - D * B * .8, D)); L.Add(new ActKey(h + 18, 8, x - D * B * .7, D)); }
            }
            return L;
        }
        void TickGiant(double d)
        {
            var q = giant; if (q.Power > 3) { TickShow(d); return; } var f = q.F; double o = q.T; q.T += d * (o >= 0 && o < 11 ? .5 : 1); double t = q.T; bool al = Foes.Contains(f) && f.State != FoeState.Dead; var S = q.S ??= Stat(); int v = S.Tier, m = q.M;
            double s = (q.Power > 1 ? 1 : .78) * new[] { .80, 1, 1.18 }[v], K = s * .74; int F = new[] { 27, 40, 48 }[v]; bool At(double n) => o < n && t >= n;
            if (t < 13 && al) { q.X = M.Mix(q.X, f.X, .4); q.Z = M.Mix(q.Z, f.Z, .4); } double x = q.X, z = q.Z;
            if (At(0)) { OnSound?.Invoke("maw", 1); if (v > 0) Fx("crown", x - m * 100, 0, z + 16, 40 * K); }
            if (At(2)) q.Act = Form(Lunge(x, m, s, v == 0 ? new[] { 12, F - 2 } : new[] { 12, 25, F - 2 }), 0, z + 6, .66 * s, F + 42); if (q.Act != null && t >= 2) q.Act.Time = t < F ? t - 2 : -1;
            if (At(14)) { Signature(0, x, z, m, K); Chomp(S); }
            if (v > 0 && At(27)) { Signature(1, x, z, m, K); Stop(4); OnShake?.Invoke(.35, -m, 0); OnSound?.Invoke("chomp", 1); if (al) Hurt(f, .8 * S.Dmg, "parry"); }
            if (Kind == DemonKind.Sloth && v > 0 && At(F - 19) && al) Fx("harden", x, 2, z - 14, 34 * K, life: 36);
            if (At(F))
            {
                Signature(2, x, z, m, K); if (v > 1) Fx("ring", x, 1, z, 52 * K, ground: true); Stop(7); OnShake?.Invoke(.6, m, 0); OnSound?.Invoke("snap", 1);
                if (al) { Finisher(f, S, x, z); OnHit?.Invoke(f, 2, "last", false); if (f.State == FoeState.Grab) { f.X = x + m * 30; f.Z = z; f.Y = 60; if (f.Hp <= .01) Kill(f); f.Vx = m * 13; f.Vz = rnd.Range(-3, 3); f.Vy = 9; f.Vr = m * .30; if (f.State != FoeState.Dead) { Stagger(f, 66); f.Flash = .8; } } }
            }
            if (t > F + 18) giant = null;
        }
        void Chomp(DemonStat S)
        {
            var f = giant.F; int b = giant.Power; if (!Foes.Contains(f) || f.State == FoeState.Dead) return; double w = S.Parry[b] * parryMul; Dealt += Math.Min(w, Math.Max(0, f.Hp)); f.Hp -= w; f.By = "parry"; f.State = FoeState.Grab; f.T = 0; f.Y = 0; f.HpShow = 120; f.Flash = 1;
            Stop(b > 1 ? 13 : 8); OnLight?.Invoke(Tone.Demon, b > 1 ? .8 : .6); OnShake?.Invoke(b > 1 ? 1 : .6, giant.M, -.6); OnZoom?.Invoke(b > 1 ? .17 : .09, f.X, f.Z); OnSound?.Invoke("snap", 1); OnHit?.Invoke(f, 2, "parry", false);
        }
        // 현신: 방이 어두워지고 악마가 온몸을 드러내 모든 적을 한꺼번에 친다
        void TickShow(double d)
        {
            var q = giant; double o = q.T; var S = q.S ??= Stat(); if (o < -8) { var L = Foes.Where(f => f.Alive && Math.Abs(f.X - P.X) < 620 && Math.Abs(f.Z - P.Z) < 420).ToList(); if (L.Count == 0) L = Foes.Where(f => f.Alive).ToList(); double n = Math.Max(1, L.Count); q.Cx = M.Clamp(L.Sum(f => f.X) / n, P.X - 380, P.X + 380); q.Mz = M.Clamp(L.Sum(f => f.Z) / n, P.Z - 260, P.Z + 260); /* 화면 밖에서 나타나지 않게 한다 */ q.Cz = Math.Min(Math.Max(L.Select(f => f.Z).DefaultIfEmpty(P.Z).Max(), P.Z) + 50, P.Z + 240); q.X = q.Cx; q.Z = q.Cz - 60; }
            q.Body = true; q.T += d; double t = q.T; int m = q.M; bool At(double n) => o < n && t >= n; q.Dim = M.Out(M.Clamp((t + 12) / 16)) * (1 - M.IO(M.Clamp((t - 74) / 18)));
            foreach (var f in Foes) if (f.Alive && t < 60) { if (f.State != FoeState.Grab) { Stagger(f, 90); f.Vx = f.Vz = 0; } f.T = 0; } Marks.Clear();
            if (At(-6)) { OnSound?.Invoke("maw", 1); Fx("crown", q.Cx, 0, q.Cz + 20, 78, life: 44); }
            if (At(4)) Form(new List<ActKey> { new ActKey(0, 0, q.Cx, m) }, 0, q.Cz, .84, 104, 22, 64, true);
            if (At(34))
            {
                Stop(10); OnShake?.Invoke(1, 0, -1); OnZoom?.Invoke(.12, q.Cx, q.Cz - 60); OnLight?.Invoke(Tone.Demon, 1); OnSound?.Invoke("perfect", 1); Fx("split", q.Cx, 60, q.Mz - 20, 80, life: 44, flip: m); int i = 0;
                foreach (var f in Foes.Where(f => f.Alive).ToList()) After(6 + i++ * 4, () => { Signature(2, f.X, f.Z, m, .9); if (Kind == DemonKind.Sloth) Fx("harden", f.X, 2, f.Z - 14, 30, life: 36); Hurt(f, S.Parry[4], "parry"); Finisher(f, S, f.X, f.Z); OnShake?.Invoke(.6, m, 0); if (f.State != FoeState.Dead) { f.Vy = 8; f.Vx = rnd.Range(-8, 8); } });
            }
            if (t > 94) giant = null;
        }
    }
}
