using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    /// <summary>거짓의 악마가 세우는 가짜 주인공. 속은 적은 진짜 대신 이쪽을 친다.</summary>
    public sealed class Decoy { public double X, Z, T, L = 250; public Foe F; public DemonStat S; public FxEvent E; public bool Done; }

    // 공포, 허영, 슬픔, 질투, 거짓. 피해만 주지 않고 적의 움직임을 바꾼다
    // 공포는 쫓아내고, 허영은 꿰뚫고, 슬픔은 적시고, 질투는 묶고, 거짓은 속인다
    public sealed partial class Battle
    {
        public List<Decoy> Decoys = new List<Decoy>(); public int Streak; bool sharing; Foe luring;
        bool Newer => Kind > DemonKind.Lonely; int Side(Foe f) => f.X < P.X ? -1 : 1;
        List<Foe> Ready(double x, double z) => Foes.Where(f => f.Alive && f.State != FoeState.Grab).OrderBy(f => M.Hypot(f.X - x, f.Z - z)).ToList();
        List<Foe> Along(double x0, double z0, double x1, double z1, double w)
        { double a = x1 - x0, b = z1 - z0, q = Math.Max(1, a * a + b * b); return Foes.Where(f => { if (!f.Alive) return false; double u = M.Clamp(((f.X - x0) * a + (f.Z - z0) * b) / q); return M.Hypot(f.X - x0 - a * u, f.Z - z0 - b * u) < w; }).ToList(); }
        void Beat(string sound, double shake, int stop, double dx = 0) { OnSound?.Invoke(sound, 1); OnShake?.Invoke(shake, dx, dx == 0 ? -1 : 0); if (stop > 0) Stop(stop); }
        // 공격을 준비하던 적을 멈춘다. 이미 내지른 공격과 보스는 막지 못한다
        bool Break(Foe f) { if (f.Boss || f.State == FoeState.Act || f.State == FoeState.Grab || f.State == FoeState.Wind && f.Locked) return false; if (f.State == FoeState.Wind) { f.State = FoeState.Idle; f.T = 0; f.HasLine = false; Marks.RemoveAll(m => m.F == f); } return true; }

        // ---------- 적에게 거는 상태 ----------
        // 겁먹은 적은 등을 보이고 달아난다. 한 번 겁먹은 적은 잠시 동안 다시 겁먹지 않는다
        void Scare(Foe f, DemonStat S, double n, bool spread = true)
        {
            if (!Here(f) || f.Nerve > 0) return; if (f.Boss) { f.Fear = Math.Max(f.Fear, n * .6); f.Nerve = n + 120; return; } if (!Break(f)) return;
            n *= 1 + .5 * S.B; f.Fear = Math.Max(f.Fear, n); f.Nerve = n + 150; f.Shaky = 18 * S.F[0]; if (S.B > 0) { Stagger(f, n); f.Vx = f.Vz = 0; } f.Vq = -.12;
            if (spread) foreach (var o in Others(f, 190).Where(o => o.Nerve <= 0).Take(S.F[1])) After(8, () => Scare(o, S, n * .7, false));
        }
        // 덩굴에 감긴 적끼리는 피해를 나눠 받는다
        void Bind(Foe f, DemonStat S, double n = 300)
        {
            if (!Here(f)) return; f.Bound = Math.Max(f.Bound, n * (1 + .25 * S.B)); if (f.Coil == null || f.Coil.Hold <= 0) f.Coil = Fx("coil", f.X, 3, f.Z - 6, 25 * (1 + .1 * S.Tier), life: 50, hold: 11, follow: f, oy: 3, oz: -6);
        }
        void Loose(Foe f) { f.Bound = 0; if (f.Coil != null) f.Coil.Hold = 0; f.Coil = null; }
        // 혼란에 빠진 적은 가까운 적을 주인공으로 착각한다
        void Confuse(Foe f, DemonStat S, double n = 150)
        {
            if (!Here(f)) return; Form("mask", f.X, 96, f.Z - 12, 22 * (1 + .1 * S.Tier), 34, flip: Side(f)); if (f.Boss || f.Nerve > 0 || !Break(f)) { After(4, () => Hurt(f, .8 * S.Dmg, "proc")); return; }
            n *= 1 + .5 * S.B; f.Confuse = n; f.Nerve = n + 120; f.Bump = 20;
        }
        static void Dazzle(Foe f, double n) => f.Dazzle = Math.Max(f.Dazzle, n);

        double Weight(Foe f, double d, string by)
        {
            var S = Stat(); switch (Kind)
            {
                case DemonKind.Fear: return f.Fear > 0 ? d * (1 + .4 * S.A) : d;
                case DemonKind.Sorrow: return f.Wet > 0 ? d * (1 + .1 * S.F[0]) : d;
                default: return d;
            }
        }
        void Share(Foe f, double d)
        {
            if (sharing || Kind != DemonKind.Envy || f.Bound <= 0) return; sharing = true; double k = .3 + .15 * Stat().F[3]; foreach (var o in Foes.Where(o => o != f && o.Alive && o.Bound > 0).ToList()) Hurt(o, d * k, "link"); sharing = false;
        }
        /// <summary>상태에 걸린 적의 움직임. 참이면 평소처럼 움직이지 않는다.</summary>
        bool Lost(Foe f, double dt)
        {
            if (f.Fear > 0 && !f.Boss)
            {
                double dx = f.X - P.X, dz = f.Z - P.Z, n = Math.Max(1, M.Hypot(dx, dz)), v = Def(f).Speed * 1.9 * (f.Slow > 0 ? .5 : 1); f.Mv = M.Mix(f.Mv, 1.3, .2); f.Mx = M.Mix(f.Mx, dx / n * v, .12 * dt); f.Mz = M.Mix(f.Mz, dz / n * v * .86, .12 * dt); f.X += f.Mx * dt; f.Z += f.Mz * dt; Room.Keep(ref f.X, ref f.Z, 44); f.Hop += dt;
                int k = Stat().F[5]; if (k > 0 && f.Bump <= 0) { var o = Others(f, 84).FirstOrDefault(); if (o != null) { f.Bump = o.Bump = 50; double d = .7 * Stat().Dmg * k; Fx("hit", (f.X + o.X) / 2, 56, (f.Z + o.Z) / 2 - 10, 30, life: 26); Hurt(f, d, "proc"); Hurt(o, d, "proc"); Beat("thud", .25, 2); } }
                return true;
            }
            if (f.Confuse > 0 && !f.Boss)
            {
                var o = Others(f).FirstOrDefault(); double tx = o?.X ?? f.X + Math.Cos(f.Hop * .05) * 40, tz = o?.Z ?? f.Z, dx = tx - f.X, dz = tz - f.Z, n = Math.Max(1, M.Hypot(dx, dz)), v = Def(f).Speed * 1.7; f.Mv = 1; if (n > 84) { f.X += dx / n * v * dt; f.Z += dz / n * v * .86 * dt; } f.Hop += dt; f.M = dx > 0 ? -1 : 1;
                if (f.Bump <= 0 && (n < 110 || o == null)) { f.Bump = 44; var t = o ?? f; f.Vq = -.16; double d = (o == null ? .5 : .9) * Stat().Dmg; After(5, () => { if (!Here(t)) return; Fx("hit", t.X, 58, t.Z - 10, 28, life: 24, flip: dx < 0 ? -1 : 1); if (!t.Boss && t.State == FoeState.Idle) { t.Vq = -.12; t.X += dx / n * 14; t.Z += dz / n * 10; } Hurt(t, d, "proc"); Beat("chomp", .2, 2, Math.Sign(dx)); }); }
                return true;
            }
            return false;
        }
        void TickStates(DemonStat S, double dt)
        {
            foreach (var f in Foes.ToArray())
            {
                if (!f.Alive) { if (f.Coil != null) Loose(f); continue; } if (f.Nerve > 0) f.Nerve -= dt; if (f.Fear > 0) f.Fear -= dt; if (f.Wet > 0) f.Wet -= dt; if (f.Dazzle > 0) f.Dazzle -= dt; if (f.Bump > 0) f.Bump -= dt;
                if (f.Confuse > 0 && (f.Confuse -= dt) <= 0 && S.F[5] > 0) { Form("mask", f.X, 70, f.Z - 10, 30, 34); After(6, () => Hurt(f, .9 * S.Dmg * S.F[5], "proc")); }
                if (f.Bound > 0) { if ((f.Bound -= dt) <= 0) Loose(f); else if (S.F[0] > 0) { double h = .3 * S.Dmg * S.F[0] * dt / 60; f.Hp -= h; Dealt += h; f.HpShow = Math.Max(f.HpShow, 20); if (f.Hp <= 0 && f.State != FoeState.Grab) Kill(f); } }
            }
            TickDecoys(dt);
        }

        // ---------- 공포 ----------
        void Rake(double x, double z, double r, double d, DemonStat S, string by, bool low)
        {
            if (low) Form("grasp", x, 3, z + 2, r * .36, 36); else Fx("rake", x, 62, z - 8, r * .38, life: 32, flip: reachM); foreach (var o in InRange(x, z, r)) Hurt(o, d, by); Beat("chomp", .26, 4, reachM);
        }
        void Scream(double x, double z, double r, double d, DemonStat S) { Form("scream", x, 1, z, r * .34, 36, ground: true); Beat("maw", .4, 4); foreach (var o in InRange(x, z, r)) { Hurt(o, d, "proc"); Scare(o, S, 120); } }

        // ---------- 허영 ----------
        // 빛줄기는 그 자리에서 끝까지 뻗는다. 지나는 길의 적이 모두 맞는다
        void Beam(double x0, double z0, Foe f, DemonStat S, double d, int hop, string by = "auto", double size = 1)
        {
            if (!Here(f)) return; double dx = f.X - x0, dz = f.Z - z0, n = Math.Max(1, M.Hypot(dx, dz)), len = n + 130, x1 = x0 + dx / n * len, z1 = z0 + dz / n * len; dx /= n; dz /= n;
            Fx("beam", (x0 + x1) / 2, 58, (z0 + z1) / 2 - 6, M.Clamp(len / 6.4, 34, 96) * size, life: 30, dx: dx, dz: dz); OnSound?.Invoke("throw", 1); OnShake?.Invoke(.14, dx, dz);
            After(2, () =>
            {
                foreach (var o in Along(x0, z0, x1, z1, 46 * size)) { Hurt(o, d, by); if (S.F[0] > 0) Dazzle(o, 30 + 30 * S.F[0]); } OnSound?.Invoke("chomp", .7);
                if (Here(f) && by == "auto" && rnd.Next() < S.P) After(4, () => { Form("prism", f.X, 62, f.Z - 10, S.R * .46, 36); foreach (var o in InRange(f.X, f.Z, S.R * 1.6)) Hurt(o, S.Pd, "proc"); Beat("snap", .4, 4); });
                if (S.F[5] > 0) After(22, () => { Fx("beam", (x0 + x1) / 2, 58, (z0 + z1) / 2 - 6, M.Clamp(len / 6.4, 34, 96) * .7 * size, life: 24, dx: dx, dz: dz); foreach (var o in Along(x0, z0, x1, z1, 46)) Hurt(o, d * .5 * S.F[5], "proc"); });
                if (hop > 0) { double fx = f.X, fz = f.Z; var o = Others(f, 560).FirstOrDefault(); if (o != null) After(5, () => Beam(fx, fz, o, S, d * .75, hop - 1, by == "auto" ? "proc" : by, size)); }
            });
        }
        void Spotlight(Foe f, double d, double size) { Form("shine", f.X, 3, f.Z - 2, size, 40); After(7, () => { foreach (var o in InRange(f.X, f.Z, 74)) Hurt(o, d, "proc"); Beat("slam", .3, 3); }); }

        // ---------- 슬픔 ----------
        void Tear(double x, double z, double r, double d, DemonStat S, bool pool = true)
        {
            Fx("tear", x, 3, z - 2, r * .30, life: 36); After(5, () =>
            {
                foreach (var o in InRange(x, z, r)) { o.Wet = 180; Hurt(o, d); } OnSound?.Invoke("slam", .8); OnShake?.Invoke(.2, 0, -1); if (pool) Puddle(x, z, r, S);
                if (S.F[3] > 0) { Fx("ring", x, 1, z, r * .62, life: 34, ground: true); var near = InRange(x, z, r); foreach (var o in InRange(x, z, r * 1.9)) if (!near.Contains(o)) After(6, () => Hurt(o, .6 * S.Dmg * S.F[3], "proc")); }
            });
        }
        void Geyser(double x, double z, double r, double d, string by = "proc", bool big = false) { if (big) Form("geyser", x, 3, z - 2, r * .44, 38); else Fx("geyser", x, 3, z - 2, r * .38, life: 36); After(4, () => { foreach (var o in InRange(x, z, r)) { Hurt(o, d, by); if (Here(o) && !o.Boss && Break(o)) { Stagger(o, 26); o.Vy = 5; } } Beat("slam", .3, 3); }); }
        void Roll(double x0, double z0, double x1, double z1, double d, double push = 7)
        {
            double dx = x1 - x0, dz = z1 - z0, n = Math.Max(1, M.Hypot(dx, dz)); dx /= n; dz /= n; Form("wave", (x0 + x1) / 2, 30, (z0 + z1) / 2 - 4, M.Clamp(n / 6.2, 34, 66), 36, dx: dx, dz: dz); OnSound?.Invoke("slam", 1);
            foreach (var o in Along(x0, z0, x1, z1, 76)) { double u = (o.X - x0) * dx + (o.Z - z0) * dz; After(4 + M.Clamp(u / n) * 8, () => { if (!Here(o)) return; o.Wet = 180; Hurt(o, d, "proc"); if (Here(o) && !o.Boss && Break(o)) { Stagger(o, 24); o.Vx = dx * push; o.Vz = dz * push; } OnShake?.Invoke(.2, dx, 0); }); }
        }
        void SoakPool(Pool o, double t0, double dt)
        {
            foreach (var f in InRange(o.X, o.Z, o.R))
            {
                SlowDown(f, 4); f.Wet = 180; double h = o.S.D * .45 * dt / 60; f.Hp -= h; Dealt += h; f.HpShow = Math.Max(f.HpShow, 20); if (f.Hp <= 0 && f.State != FoeState.Grab) { Kill(f); continue; }
                if (o.S.F[1] > 0 && f.State == FoeState.Idle && !f.Boss) { f.X = M.Mix(f.X, o.X, .012 * o.S.F[1] * dt); f.Z = M.Mix(f.Z, o.Z, .012 * o.S.F[1] * dt); }
                if (Math.Floor(o.T / 60) != Math.Floor(t0 / 60) && rnd.Next() < o.S.P) Geyser(f.X, f.Z, 84 * o.S.Area, o.S.Pd);
            }
        }

        // ---------- 질투 ----------
        void Whip(Foe a, Foe b, double d) { Lash("vine", a.X, a.Z, b.X, b.Z, 46, 62); After(5, () => { foreach (var o in Along(a.X, a.Z, b.X, b.Z, 50)) Hurt(o, d, "proc"); Beat("snap", .25, 2, Math.Sign(b.X - a.X)); }); }

        // ---------- 거짓 ----------
        void Stand(double x, double z, DemonStat S, double delay = 0)
        {
            After(delay, () => { double a = x, b = z; Room.Keep(ref a, ref b, 44); while (Decoys.Count > 4) { Decoys[0].E.Hold = 0; Decoys.RemoveAt(0); } var F = Ready(a, b).FirstOrDefault(); Decoys.Add(new Decoy { X = a, Z = b, S = S, F = F, E = Fx("puddle", a, 1, b, 15 * (1 + .1 * S.Tier), life: 50, hold: 12, ground: true) }); OnSound?.Invoke("call", .7); });
        }
        void Pop(Decoy q, Foe by)
        {
            if (q.Done) return; q.Done = true; q.E.Hold = 0; var S = q.S; double x = q.X, z = q.Z; Fx("mask", x, 62, z - 8, S.R * .36, life: 34, flip: by != null && by.X < x ? -1 : 1); var L = InRange(x, z, S.R); foreach (var o in L) Hurt(o, S.D, "auto"); Beat("chomp", .3, 4);
            var t = by ?? L.FirstOrDefault(); if (S.F[0] > 0 && Here(t)) After(11, () => { if (!Here(t)) return; Form("feint", t.X, 60, t.Z - 10, 30 * S.Area, 34, flip: t.X < x ? 1 : -1); After(8, () => { Hurt(t, .8 * S.Dmg * S.F[0], "proc"); Beat("snap", .25, 3); }); });
            if (Here(t) && rnd.Next() < S.P) Confuse(t, S); if (by == null) return; Result.Progress++; if (S.F[4] > 0) Gauge = Math.Min(1, Gauge + .2 * S.F[4]);
            if (S.A > 0 && Here(by)) { Fx("clash", (x + by.X) / 2, 66, (z + by.Z) / 2 - 6, 28, life: 24); if (by.State != FoeState.Act || !by.Boss) Stagger(by, 46); by.Vx = Math.Sign(by.X - x) * 7; After(6, () => Hurt(by, 1.5 * S.Dmg * S.A, "proc")); OnSound?.Invoke("good", .8); }
        }
        void TickDecoys(double dt)
        {
            foreach (var q in Decoys.ToArray())
            {
                q.T += dt; if (!Here(q.F)) q.F = Ready(q.X, q.Z).FirstOrDefault(); if (q.F != null) { double dx = q.F.X - q.X, dz = q.F.Z - q.Z, n = Math.Max(1, M.Hypot(dx, dz)); if (n > 76) { q.X += dx / n * 2.3 * dt; q.Z += dz / n * 2 * dt; } }
                void Apart(double x, double z, double w) { double a = q.X - x, b = q.Z - z, d = Math.Max(1, M.Hypot(a, b)); if (d < w) { q.X += a / d * 1.6 * dt; q.Z += b / d * 1.2 * dt; } } // 서로 겹치면 누가 가짜인지 알아보기 어렵다
                Apart(P.X, P.Z, 84); foreach (var o in Decoys) if (o != q) Apart(o.X, o.Z + .5, 78); Room.Keep(ref q.X, ref q.Z, 44); q.E.X = q.X; q.E.Z = q.Z;
                if (q.T > q.L) Pop(q, null);
            }
            Decoys.RemoveAll(q => q.Done);
        }
        void Fooled(Foe f) { var q = f.Lure; if (q != null && !q.Done) Pop(q, f); }
        void Tempt(Foe f)
        {
            f.Lure = null; if (Decoys.Count == 0) return; var S = Stat(); var q = Decoys.OrderBy(o => M.Hypot(o.X - f.X, o.Z - f.Z)).First(); if (rnd.Next() >= .5 + .15 * S.F[1]) return;
            if (f.Boss) { f.T -= 24; Pop(q, f); return; } f.Lure = q; // 보스는 속지 않지만 한순간 망설인다
        }
        // 속은 적이 공격을 겨누는 동안에는 주인공의 자리에 가짜가 서 있는 셈 친다
        void AsSeen(Foe f, Action run)
        {
            if (f.Lure == null) { run(); return; } double x = P.X, z = P.Z, a = P.Mx, b = P.Mz; P.X = f.Lure.X; P.Z = f.Lure.Z; P.Mx = P.Mz = 0; luring = f; run(); luring = null; P.X = x; P.Z = z; P.Mx = a; P.Mz = b;
        }

        // ---------- 평소 공격 ----------
        void AutoMore(Foe f, DemonStat S)
        {
            switch (Kind)
            {
                case DemonKind.Fear:
                    bool low = S.Tier > 0 && ++swings % (S.Tier > 1 ? 2 : 3) == 0; Rake(f.X, f.Z, S.R, S.D, S, "auto", low); for (int i = 0; i < S.F[3]; i++) { int j = i; After(10 + i * 9, () => { reachM = -reachM; Rake(f.X + (j > 0 ? 24 : -24), f.Z, S.R * .8, S.D * .5, S, "proc", false); }); }
                    if (rnd.Next() < S.P) After(14, () => Scream(f.X, f.Z, S.R * 1.7, S.Pd, S)); break;
                case DemonKind.Vanity:
                    { var L = Ready(P.X, P.Z); if (S.Tier > 0 && ++swings % 2 == 0) Fx("mirror", P.X - reachM * 44, 104, P.Z - 6, 20, life: 30, flip: reachM); for (int i = 0; i < S.Num && L.Count > 0; i++) { var t = i == 0 && Here(f) ? f : L[i % L.Count]; After(i * 7, () => Beam(P.X, P.Z, t, S, S.D, S.F[1])); } break; }
                case DemonKind.Sorrow:
                    { Tear(f.X, f.Z, S.R, S.D, S); for (int i = 0; i < S.F[4]; i++) { var o = Others(f).Skip(i).FirstOrDefault(); double x = o?.X ?? f.X + rnd.Range(-150, 150), z = o?.Z ?? f.Z + rnd.Range(-100, 100); After(9 + i * 8, () => Tear(x, z, S.R * .7, S.D * .6, S, false)); } break; }
                case DemonKind.Envy:
                    {
                        f = Ready(P.X, P.Z).OrderByDescending(o => o.Boss ? 1e9 : o.Hp).FirstOrDefault() ?? f; foreach (var o in Foes) if (o != f) o.Fix = 0; double d = S.D * (1 + .12 * S.A * f.Fix); f.Fix = Math.Min(5, f.Fix + 1); Bind(f, S); Hurt(f, d); Beat("chomp", .22, 3, reachM); foreach (var o in Others(f, 380 * S.Area).Take(S.F[1] + S.B)) { Bind(o, S); Hurt(o, S.D * .5); }
                        if (S.F[4] > 0) { var b = Others(f).FirstOrDefault(o => o.Bound > 0) ?? Others(f, 420).FirstOrDefault(); if (b != null) After(9, () => { if (Here(f) && Here(b)) Whip(f, b, .6 * S.Dmg * S.F[4]); }); }
                        if (rnd.Next() < S.P) After(13, () => { Form("thorns", f.X, 3, f.Z, S.R * .5, 36); After(3, () => { foreach (var o in InRange(f.X, f.Z, S.R * 1.6)) Hurt(o, S.Pd, "proc"); Beat("snap", .4, 4); }); }); break;
                    }
                default: for (int i = 0; i < S.Num; i++) { double a = Math.Atan2(f.Z - P.Z, f.X - P.X) + (i == 0 ? 0 : (i % 2 == 0 ? .9 : -.9)), r = Math.Min(190, .55 * M.Hypot(f.X - P.X, f.Z - P.Z)); Stand(P.X + Math.Cos(a) * r, P.Z + Math.Sin(a) * r * .8, S, i * 8); } break;
            }
        }
        // ---------- 권능, 호응, 처치, 피격, 패링 ----------
        void PowerMore(DemonStat S, int v, List<Foe> L)
        {
            L = L.OrderBy(o => M.Hypot(o.X - P.X, o.Z - P.Z)).ToList(); double cx = (P.X + L.Average(f => f.X)) / 2, cz = (P.Z + L.Average(f => f.Z)) / 2;
            switch (Kind)
            {
                case DemonKind.Fear: Form("gloom", cx, 1, cz, 84, 46, ground: true); Beat("maw", .3, 0); foreach (var f in L) After(14, () => { Hurt(f, .8 * S.Dmg, "proc"); Scare(f, S, 60 + 30 * v, false); }); break;
                case DemonKind.Vanity: { int i = 0; foreach (var f in L.Take(v + 1)) After(6 * i++, () => { if (Here(f)) Spotlight(f, 2 * S.Dmg, 44); }); break; }
                case DemonKind.Sorrow: { int i = 0; foreach (var f in L) { if (i < 4) Form("weep", f.X, 3, f.Z - 2, 38, 42, delay: 4 * i); i++; After(9, () => { if (!Here(f)) return; f.Wet = 240; Hurt(f, .5 * (v + 1) * S.Dmg, "proc"); }); } foreach (var o in Pools) After(22, () => Geyser(o.X, o.Z, o.R, 1.2 * S.Dmg, "proc", true)); OnSound?.Invoke("slam", 1); break; }
                case DemonKind.Envy: Form("gaze", cx, 1, cz, 72, 44, ground: true); Beat("maw", .3, 0); foreach (var f in L.Take(2 + v)) After(12, () => { Bind(f, S); Hurt(f, .8 * S.Dmg, "proc"); }); break;
                default: Form("parade", cx, 1, cz, 72, 44, ground: true); Beat("call", .3, 0); { int i = 0; foreach (var f in L.Take(1 + v)) After(10 + 4 * i++, () => Confuse(f, S)); } break;
            }
        }
        void JustMore(Foe f, DemonStat S, int v, double x, double z)
        {
            double k = v > 2 ? 2 : v > 1 ? 1.4 : 1; switch (Kind)
            {
                case DemonKind.Fear: Form("grasp", x, 3, z + 2, S.R * .40, 38); After(4, () => { foreach (var o in InRange(x, z, S.R * 1.2)) { Hurt(o, 1.2 * S.Dmg * k, "auto"); if (Here(o) && Break(o)) Stagger(o, 44); } Beat("chomp", .4, 3); }); break;
                case DemonKind.Vanity: Form("mirror", x, 66, z - 6, 34, 36, flip: P.Dx < 0 ? -1 : 1); { var L = Ready(x, z); for (int i = 0; i < v && L.Count > 0; i++) { var t = L[i % L.Count]; After(7 + i * 6, () => Beam(x, z, t, S, 1.3 * S.Dmg, 0, "proc")); } } break;
                case DemonKind.Sorrow: Puddle(x, z, S.R * (v > 2 ? 1.1 : v > 1 ? .9 : .75), S); Roll(x, z, f.X + (f.X - x) * .4, f.Z + (f.Z - z) * .4, .8 * S.Dmg * k); break;
                case DemonKind.Envy: Lash("vine", P.X, P.Z, f.X, f.Z, 50, 62); After(6, () => { Bind(f, S); Hurt(f, .8 * S.Dmg * v, "proc"); Beat("snap", .3, 3); }); break;
                default: for (int i = 0; i < v; i++) Stand(x + i * 60 * (i % 2 == 0 ? 1 : -1), z + i * 24, S, i * 5); break;
            }
        }
        void KillMore(Foe f, DemonStat S)
        {
            bool bound = f.Bound > 0, wet = f.Wet > 0; Loose(f); f.Lure = null; double x = f.X, z = f.Z; if (Kind == DemonKind.Envy && bound || Kind == DemonKind.Sorrow && P.Hp < P.Max) Result.Progress++;
            if (Kind == DemonKind.Fear && S.F[4] > 0) After(6, () => { Form("scream", x, 1, z, 50 + 12 * S.F[4], 34, ground: true); foreach (var o in InRange(x, z, 150 + 50 * S.F[4])) Scare(o, S, 90, false); });
            if (Kind == DemonKind.Sorrow && S.F[5] > 0 && wet) After(10, () => Puddle(x, z, S.R * (S.F[5] > 1 ? .9 : .65), S));
            if (Kind == DemonKind.Envy && S.F[5] > 0 && bound) After(6, () => Burst(x, z, 140 * S.Area, S.Dmg * S.F[5], "rose", size: 38 * S.Area, y: 56, life: 36));
        }
        void HurtMore(DemonStat S)
        {
            Streak = 0; if (Kind == DemonKind.Vanity && S.B > 0) After(8, () => { Form("facet", P.X, 60, P.Z - 6, 46, 36); foreach (var o in InRange(P.X, P.Z, 230)) Hurt(o, 1.5 * S.Dmg * S.B, "proc"); Beat("snap", .5, 3); });
        }
        /// <summary>패링이나 아슬아슬한 회피를 맞지 않고 이어 간 횟수. 허영의 악마가 박수를 친다.</summary>
        void Applaud() { Streak++; if (Kind != DemonKind.Vanity) return; Result.Progress = Math.Max(Result.Progress, Streak); }
        void SignatureMore(int p, double x, double z, int back, double s)
        {
            string n = new[] { new[] { "rake", "stalk", "grasp" }, new[] { "facet", "prism", "shine" }, new[] { "tear", "wave", "geyser" }, new[] { "vine", "coil", "rose" }, new[] { "feint", "tails", "mask" } }[(int)Kind - 5][p]; bool foot = n == "grasp" || n == "shine" || n == "tear" || n == "geyser" || n == "coil" || n == "tails"; double size = new[] { 46, 50, 58 }[p] * s * (n == "shine" || n == "geyser" ? 1.12 : n == "coil" ? .8 : 1);
            Fx(n, x, foot ? 3 : n == "wave" ? 34 : 82, z + (foot ? -2 : -10), size, life: foot ? 42 : 36, flip: back);
        }
        void FinishMore(Foe f, DemonStat S, double x, double z)
        {
            switch (Kind)
            {
                case DemonKind.Fear: foreach (var o in Others(f, 300)) { Hurt(o, .7 * S.Dmg, "parry"); Scare(o, S, 130, false); } break;
                case DemonKind.Vanity: if (giant == null || !giant.Body) Beam(P.X, P.Z, f, S, 1.2 * S.Dmg, 2 + S.Tier + S.F[1], "parry", 1.15); break;
                case DemonKind.Sorrow: if (Pools.Count == 0) Geyser(x, z, S.R, .8 * S.Dmg, "parry", true); else foreach (var o in Pools) { Geyser(o.X, o.Z, o.R, 1.2 * S.Dmg, "parry", true); o.T = Math.Max(o.T, o.L - 40); } break;
                case DemonKind.Envy: Bind(f, S); foreach (var o in Others(f, 320).Take(2)) Bind(o, S); foreach (var o in Foes.Where(o => o.Alive && o.Bound > 0).ToList()) { sharing = true; Hurt(o, .9 * S.Dmg, "parry"); sharing = false; } break;
                case DemonKind.Deceit: foreach (var q in Decoys.ToArray()) Pop(q, null); { int i = 0; foreach (var o in Others(f, 380).Take(2 + S.Tier)) After(4 * i++, () => Confuse(o, S)); } break;
            }
        }
    }
}
