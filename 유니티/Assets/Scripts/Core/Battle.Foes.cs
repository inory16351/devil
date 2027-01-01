using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    // 적의 움직임과 공격
    public sealed partial class Battle
    {
        static readonly FoeKind[][] RegionFoes = { new[] { FoeKind.Sheep, FoeKind.Owl, FoeKind.Cradle, FoeKind.Quilt, FoeKind.Pillow }, new[] { FoeKind.Judge, FoeKind.Crow, FoeKind.Guillo, FoeKind.Jury, FoeKind.Hound }, new[] { FoeKind.Tailor, FoeKind.Spider, FoeKind.Dancer, FoeKind.Thimble, FoeKind.Hour }, new[] { FoeKind.Ink, FoeKind.Book, FoeKind.Eraser, FoeKind.Type, FoeKind.Stamp } };
        static EnemyDef Def(Foe f) => Enemies[(int)f.Kind];
        // 보스는 패링과 반격에만 비틀거린다
        static void Stagger(Foe f, double len, bool force = false) { if (f.Boss && !force && f.State != FoeState.Grab && f.State != FoeState.Stagger) return; f.State = FoeState.Stagger; f.T = 0; f.Len = len; }

        void Spawn()
        {
            bool boss = Spot.Kind == RoomKind.Boss && Spot.Wave == Spot.Waves.Length - 1 && left == Spot.Waves[Spot.Wave]; var kind = boss ? RegionFoes[Region][rnd.Next() < .5 ? 0 : 1] : NextKind(); double bx = 0, bz = 0, best = -1e9;
            for (int i = 0; i < 14; i++)
            {
                double ang = rnd.Range(0, 6.283), rad = Math.Sqrt(rnd.Next()) * .84, x = Spot.X + Math.Cos(ang) * rad * Spot.A, z = Spot.Z + Math.Sin(ang) * rad * Spot.C, s = Math.Min(Room.Edge(x, z) * 4, M.Hypot(x - P.X, z - P.Z) * .9); foreach (var o in Foes) s = Math.Min(s, M.Hypot(o.X - x, o.Z - z)); if (s > best) { best = s; bx = x; bz = z; }
            }
            bool el = elites > 0 && Spot.Wave == Spot.Waves.Length - 1; if (el) elites--; var E = Enemies[(int)kind];
            var f = new Foe { Id = nextId++, Kind = kind, X = bx, Z = bz, Elite = el, Hop = rnd.Range(0, 20), M = bx > P.X ? 1 : -1, Phase = rnd.Range(0, 6.3) }; f.Shaky = 0; f.Hp = f.MaxHp = E.Hp * Depth.Hp * (el ? 2.2 : 1); f.Turn = f.M; Foes.Add(f);
            if (boss) { MakeBoss(f); return; }
            if (el) f.Aura = Fx("ring", bx, 1, bz, 38, life: 60, hold: 6, ground: true, follow: f, oy: 1, tone: Tone.Elite);
        }
        void StartWind(Foe f) { token = rnd.Range(14, 38); f.State = FoeState.Wind; f.T = 0; f.Locked = f.Done = false; f.Shot = 0; f.Planned = false; f.Plan = null; f.Y = 0; f.HasLine = false; f.Beats = 0; if (f.Boss) BossWind(f); else f.NoParry = Sure(f); if (f.NoParry) OnSound?.Invoke("warn", 1); WindNodes(f); if (Def(f).Line > 0) AsSeen(f, () => Lock(f)); }
        double[] Lead(double n) => new[] { M.Clamp(P.X + P.Mx * n * .5, Spot.X - Spot.A, Spot.X + Spot.A), M.Clamp(P.Z + P.Mz * n * .5, Spot.Z - Spot.C, Spot.Z + Spot.C) };
        void AddMark(Foe f, double x, double z, double r, double l, MarkKind k) => Marks.Add(new Mark { F = f, X = x, Z = z, R = f.Boss && f.Pat == 0 ? r * 1.35 : r, L = l, Kind = k, Seed = rnd.Next() });

        void Lock(Foe f)
        {
            if (f.Boss && f.Pat > 0) return; double dx = P.X - f.X, dz = P.Z - f.Z, n = M.Hypot(dx, dz); if (n == 0) n = 1;
            switch (f.Kind)
            {
                case FoeKind.Sheep: case FoeKind.Tailor: f.Ax = dx / n; f.Az = dz / n; f.Sx = f.X; f.Sz = f.Z; f.HasLine = true; f.Len0 = f.Kind == FoeKind.Sheep ? Math.Max(330, n + 150) : Math.Max(360, n + 170); break;
                case FoeKind.Judge: { var p = Lead(8); f.Sx = f.X; f.Sz = f.Z; f.Hx = p[0]; f.Hz = p[1]; f.Ax = (p[0] - f.X) / n; f.Az = (p[1] - f.Z) / n; AddMark(f, p[0], p[1], 112, 15, MarkKind.Slam); break; }
                case FoeKind.Book: { var p = Lead(6); f.Sx = f.X; f.Sz = f.Z; f.Hx = p[0]; f.Hz = p[1]; AddMark(f, p[0], p[1], 98, 21, MarkKind.Bite); break; }
                default: LockMore(f, dx, dz, n); break;
            }
        }
        // 몸으로 때리는 공격이면 닿는 거리를 돌려주고, 아니면 0을 돌려준다
        double Attack(Foe f)
        {
            if (f.Boss && f.Pat > 0) { BossAttack(f); return 0; } double wide = f.Boss ? 1.45 : 1;
            if (f.Kind >= FoeKind.Cradle) return AttackMore(f);
            switch (f.Kind)
            {
                case FoeKind.Sheep: { double k = M.IO(M.Clamp(f.T / 26)); f.X = f.Sx + f.Ax * f.Len0 * k; f.Z = f.Sz + f.Az * f.Len0 * k; f.Y = 10 * Math.Abs(Math.Sin(f.T * .7)); return M.Hypot(P.X - f.X, P.Z - f.Z) < 66 * wide ? 90 * wide : 0; }
                case FoeKind.Tailor: { double k = M.IO(M.Clamp(f.T / 12)); f.X = f.Sx + f.Ax * f.Len0 * k; f.Z = f.Sz + f.Az * f.Len0 * k; if (f.Shot == 0 && f.T > 5) { f.Shot = 1; OnSound?.Invoke("throw", 1); } return M.Hypot(P.X - f.X, P.Z - f.Z) < 78 * wide ? 96 * wide : 0; }
                case FoeKind.Owl:
                    if (f.Shot == 0) { f.Shot = 1; OnSound?.Invoke("throw", 1); double a0 = Math.Atan2(P.Z - f.Z, P.X - f.X); for (int i = 0; i < 9; i++) { double a = a0 + i * .698; Shots.Add(new Shot { F = f, Kind = "feather", X = f.X + Math.Cos(a) * 40, Y = 56, Z = f.Z + Math.Sin(a) * 40, Vx = Math.Cos(a) * 3.7, Vz = Math.Sin(a) * 3.7, L = 150, Sway = true, Seed = rnd.Range(0, 6) }); } } return 0;
                case FoeKind.Judge: { double k = M.In(M.Clamp(f.T / 8)), go = Math.Max(0, M.Hypot(f.Hx - f.Sx, f.Hz - f.Sz) - 95); f.X = f.Sx + f.Ax * go * k; f.Z = f.Sz + f.Az * go * k; f.Y = 46 * Math.Sin(Math.PI * k); return 0; }
                case FoeKind.Crow: { int i = (int)(f.T / 28); if (i > f.Shot - 1 && i < 3) { f.Shot = i + 1; var p = Lead(14); AddMark(f, p[0], p[1], 86, 30, MarkKind.Bolt); OnSound?.Invoke("tell", 1); } return 0; }
                case FoeKind.Spider: { int i = (int)(f.T / 15); if (i > f.Shot - 1 && i < 3) { f.Shot = i + 1; var p = Lead(12); double a = Math.Atan2(p[1] - f.Z, p[0] - f.X); Shots.Add(new Shot { F = f, Kind = "needle", X = f.X + Math.Cos(a) * 40, Y = 58, Z = f.Z + Math.Sin(a) * 40, Vx = Math.Cos(a) * 10.5, Vz = Math.Sin(a) * 10.5, L = 80, Seed = rnd.Range(0, 6) }); f.Vq = .12; OnSound?.Invoke("throw", 1); } return 0; }
                case FoeKind.Ink: if (f.Shot == 0 && f.T > 5) { f.Shot = 1; var p = Lead(22); AddMark(f, p[0], p[1], 104, 38, MarkKind.Ink); Shots.Add(new Shot { F = f, Kind = "blob", X = f.X, Y = 120, Z = f.Z, Vx = (p[0] - f.X) / 38, Vz = (p[1] - f.Z) / 38, L = 38, Lob = true }); OnSound?.Invoke("throw", 1); } return 0;
                default:
                    {
                        bool second = f.T >= 13; if (second && f.Shot == 0) { f.Shot = 1; var p = Lead(8); f.Sx = f.X; f.Sz = f.Z; f.Hx = p[0]; f.Hz = p[1]; AddMark(f, p[0], p[1], 98, 27, MarkKind.Bite); }
                        double k = second ? M.Clamp((f.T - 27) / 13) : M.Clamp(f.T / 13), n = M.Hypot(f.Hx - f.Sx, f.Hz - f.Sz); if (n == 0) n = 1; double go = Math.Max(0, n - 58) / n; f.X = f.Sx + (f.Hx - f.Sx) * go * k; f.Z = f.Sz + (f.Hz - f.Sz) * go * k; f.Y = 62 * Math.Sin(Math.PI * k); return 0;
                    }
            }
        }

        void TickFoes(double dt)
        {
            bool Winding(Foe f) => f.State == FoeState.Wind || f.State == FoeState.Act; bool busy = Foes.Any(Winding) || Marks.Count > 0 || pend != null || giant != null; if (!busy) token -= dt;
            if (pairT > 0 && (pairT -= dt) <= 0) { var q = Foes.FirstOrDefault(o => o.State == FoeState.Idle && !o.Away && o.T > 10 && M.Hypot(o.X - P.X, o.Z - P.Z) < 760); if (q != null && P.State != HeroState.Hurt) StartWind(q); }
            foreach (var f in Foes.ToArray())
            {
                var E = Def(f); f.T += dt * (f.State == FoeState.Wind && !f.Locked ? 1 / Depth.Wind : f.State == FoeState.Recover && f.Elite ? 1.5 : 1); double dx = P.X - f.X, dz = P.Z - f.Z, n = M.Hypot(dx, dz), goal = 0; if (n == 0) n = 1; f.Flash *= .8; if (f.HpShow > 0) f.HpShow -= dt;
                switch (f.State)
                {
                    case FoeState.Spawn: { double k = M.Clamp((f.T - 7) / 19); f.Sink = (1 - M.Out(k)) * 175; if (k < 1) { f.Squash = -.24 * Math.Sin(Math.PI * Math.Min(1, k * 1.25)); f.Vq = 0; } else if (!f.Landed) { f.Landed = true; f.Vq = .10; } if (f.T > 38) { f.State = FoeState.Idle; f.T = 0; f.Sink = 0; } break; }
                    case FoeState.Idle:
                        {
                            if (Newer && Lost(f, dt)) break; f.Hop += dt; double want = n > E.Far + 30 ? 1 : n < E.Far - 40 ? -.8 : 0, sa = .45 * (f.Phase > 3 ? 1 : -1); bool hop = f.Kind == FoeKind.Book; double g0 = hop ? f.Hop % 24 / 24 < .55 ? 1.7 : 0 : 1; f.Mv = M.Mix(f.Mv, Math.Abs(want) + .45, .1);
                            double v = E.Speed * g0 * (f.Slow > 0 ? .45 : 1), k = hop ? .3 : .075; f.Slow = Math.Max(0, f.Slow - dt); f.Mx = M.Mix(f.Mx, (dx / n * want - dz / n * sa) * v, k * dt); f.Mz = M.Mix(f.Mz, (dz / n * want + dx / n * sa) * v * .86, k * dt); f.X += f.Mx * dt; f.Z += f.Mz * dt; if (hop) f.Y = 30 * Math.Max(0, Math.Sin(Math.PI * Math.Min(1, f.Hop % 24 / 24 / .55)));
                            foreach (var o in Foes) if (o != f) { double a = f.X - o.X, b = f.Z - o.Z, m = M.Hypot(a, b); if (m == 0) m = 1; if (m < 170) { f.X += a / m * 1.8 * dt; f.Z += b / m * 1.8 * dt; } }
                            Room.Keep(ref f.X, ref f.Z, 44);
                            if (token <= 0 && !busy && !f.Away && !Foes.Any(Winding) && P.State != HeroState.Hurt && f.T > 20 && n < 760 && (f == Near() || f.T > 120)) { StartWind(f); if (Depth.Pair) pairT = 46; } break;
                        }
                    case FoeState.Wind:
                        f.Mv = 0; goal = .15 * M.Out(M.Clamp(f.T / (E.Wind * .6)));
                        if (!f.Locked) { if (E.Line > 0 && f.T < E.Wind - 12) AsSeen(f, () => Lock(f)); double at = E.Line > 0 ? 12 : E.LockAt; if (f.T >= E.Wind - at) { if (E.Line == 0) AsSeen(f, () => Lock(f)); f.Locked = true; OnSound?.Invoke("tell", 1); } }
                        if (f.T >= E.Wind) { f.State = FoeState.Act; f.T = 0; f.Vq = -.12; f.Shot = 0; f.Done = false; OnSound?.Invoke("swing", 1); if (Dashes(f) && !(f.Boss && f.Pat > 0)) Foul(f, f.Kind == FoeKind.Tailor ? "ecut" : "edash", f.X, 46, f.Z, f.Boss ? 44 : 30, 24, dx: f.Ax, dz: f.Az, follow: f, oy: 46); } break;
                    case FoeState.Act:
                        {
                            goal = -.08; double r = 0; AsSeen(f, () => r = Attack(f)); if (r > 0 && !f.Done && f.Lure != null) { Fooled(f); if (n > r * .7) { f.Done = true; r = 0; } } if (r > 0 && !f.Done) { f.Done = true; var o = new Pending { F = f, X = f.X, Z = f.Z, T = 4 }; if (Strike(f, f.X, f.Z, r, o) == 0) pend = o; }
                            if (f.State == FoeState.Act && f.T >= ActLength(f) && !Again(f)) { f.State = FoeState.Recover; f.T = 0; f.Y = 0; f.Vq = .13; double k = f.Kind == FoeKind.Sheep ? 7 : f.Kind == FoeKind.Tailor ? 11 : f.Kind == FoeKind.Hound ? 6 : f.Kind == FoeKind.Judge ? 3 : 0; f.Vx = f.Ax * k; f.Vz = f.Az * k * .86; } break;
                        }
                    case FoeState.Recover: { f.X += f.Vx * dt; f.Z += f.Vz * dt; double q = Math.Pow(.87, dt); f.Vx *= q; f.Vz *= q; if (f.T > E.Recover) { f.State = FoeState.Idle; f.T = 0; } break; }
                    case FoeState.Grab: if (giant == null) Stagger(f, 40); break;
                    default:
                        {
                            if (f.Boss && f.State == FoeState.Stagger) { f.Vr = 0; f.Rot = 0; f.Vy = Math.Min(f.Vy, 2.5); double b = Math.Pow(.8, dt); f.Vx *= b; f.Vz *= b; }
                            f.X += f.Vx * dt; f.Z += f.Vz * dt; double q = Math.Pow(.88, dt); f.Vx *= q; f.Vz *= q; f.Y += f.Vy * dt; f.Vy -= .75 * dt; f.Rot += f.Vr * dt;
                            if (f.Y <= 0) { double h = -f.Vy; f.Y = 0; if (h > 3.2) { f.Vy = h * .42; f.Vq = M.Clamp(h * .018, .05, .2); f.Vr *= .55; f.Vx *= .7; f.Vz *= .7; OnSound?.Invoke("thud", M.Clamp(h / 12)); } else { f.Vy = 0; f.Vr = 0; f.Rot = M.Wrap(f.Rot) * Math.Pow(f.T > 22 ? .86 : .985, dt); } }
                            f.X = M.Clamp(f.X, Spot.X - Spot.A, Spot.X + Spot.A); f.Z = M.Clamp(f.Z, Spot.Z - Spot.C, Spot.Z + Spot.C); if (f.State == FoeState.Stagger && f.T > f.Len) { f.State = FoeState.Idle; f.T = 0; } break;
                        }
                }
                bool loose = f.State == FoeState.Stagger || f.State == FoeState.Dead || f.State == FoeState.Grab; if (!loose) { f.Rot = M.Wrap(f.Rot) * Math.Pow(.8, dt); f.Vr = 0; }
                f.Turn = M.Mix(f.Turn, f.M, 1 - Math.Pow(.68, dt)); if (!loose && f.State != FoeState.Act && !(f.Locked && f.State == FoeState.Wind)) { f.M = dx > 0 ? -1 : 1; f.Back = dz > 70; }
                f.Vq += ((goal - f.Squash) * .2 - f.Vq * .26) * dt; f.Squash = M.Clamp(f.Squash + f.Vq * dt, -.2, .28);
                if (f.State == FoeState.Dead) { double k = M.Clamp((f.T - 16) / 22); f.Sink = 190 * k * k; f.Squash = M.Mix(f.Squash, -.3 * k, .3); }
            }
            Foes.RemoveAll(f => f.State == FoeState.Dead && f.T > 46);
        }
        // 터진 자리의 이펙트. 밝은 테두리가 맞는 범위와 정확히 겹친다
        void Impact(Mark m)
        {
            switch (m.Kind)
            {
                case MarkKind.Bolt: Foul(m.F, "ebolt", m.X, 1, m.Z, m.R / 2.2, 22); break; case MarkKind.Blade: Foul(m.F, "eblade", m.X, 1, m.Z, m.R / 2.2, 22); break; case MarkKind.Sand: Foul(m.F, "esand", m.X, 1, m.Z, m.R / 2.2, 26); break;
                default: Foul(m.F, m.Kind == MarkKind.Slam ? "eslam" : m.Kind == MarkKind.Bite ? "ebite" : "eink", m.X, 2, m.Z, m.R / 3.2, 26, ground: true); break;
            }
        }
        void TickMarks(double dt)
        {
            foreach (var m in Marks.ToArray())
            {
                m.T += dt; if (m.T < m.L || !Marks.Contains(m)) continue; m.Done = true; OnSound?.Invoke(m.Kind == MarkKind.Bolt ? "bolt" : m.Kind == MarkKind.Bite ? "chomp" : "slam", 1); OnShake?.Invoke(m.Kind == MarkKind.Slam ? .5 : .3, 0, -1);
                Impact(m); if (m.F.Lure != null && M.Hypot(m.F.Lure.X - m.X, m.F.Lure.Z - m.Z) < m.R) Fooled(m.F); bool shot = m.Kind != MarkKind.Slam && m.Kind != MarkKind.Bite;
                var o = new Pending { F = m.F, X = m.X, Z = m.Z, T = 4, HasP = true, Px = (m.X + m.F.X) / 2, Pz = (m.Z + m.F.Z) / 2, Shot = shot }; if (Strike(m.F, m.X, m.Z, m.R, o) == 0) { o.HasP = false; pend = o; }
            }
            Marks.RemoveAll(m => m.Done || !Foes.Contains(m.F) || m.F.State == FoeState.Dead);
        }
        void TickShots(double dt)
        {
            foreach (var s in Shots)
            {
                s.T += dt; s.X += s.Vx * dt; s.Z += s.Vz * dt; if (s.Lob) { double k = s.T / s.L; s.Y = 110 * (1 - k) + 190 * Math.Sin(Math.PI * k); continue; }
                if (s.Back) { s.Spent += dt; if (s.F.State == FoeState.Dead) s.Back = false; else { double v = 12.5 - .30 * s.Spent, a = v > 0 ? 0 : 1; if (a == 0) { double n = Math.Max(.1, M.Hypot(s.Vx, s.Vz)); s.Vx = s.Vx / n * Math.Max(.2, v); s.Vz = s.Vz / n * Math.Max(.2, v); } else { double bx = s.F.X - s.X, bz = s.F.Z - s.Z, n = Math.Max(1, M.Hypot(bx, bz)), u = Math.Min(13, -v); s.Vx = bx / n * u; s.Vz = bz / n * u; if (n < 36) s.T = 1e9; } } }
                if (s.Home > 0 && s.T < 70) { double a = Math.Atan2(s.Vz, s.Vx), w = Math.Atan2(P.Z - s.Z, P.X - s.X), v = M.Hypot(s.Vx, s.Vz); a += M.Clamp(M.Wrap(w - a), -s.Home * dt, s.Home * dt); s.Vx = Math.Cos(a) * v; s.Vz = Math.Sin(a) * v; }
                if (s.Sway) { double v = .35 * Math.Sin(s.T * .12); s.X += s.Vx * v * dt; s.Z += s.Vz * v * dt; s.Y = 54 + 8 * Math.Sin(s.T * .09 + s.Seed); }
                if (!s.Done && s.F.Lure != null && !s.F.Lure.Done && M.Hypot(s.F.Lure.X - s.X, s.F.Lure.Z - s.Z) < s.R + 12) { Fooled(s.F); s.Done = true; s.T = 1e9; continue; }
                if (s.Done || M.Hypot(P.X - s.X, P.Z - s.Z) >= s.R + 4) continue; var o = new Pending { F = s.F, X = s.X, Z = s.Z, T = 4, Shot = true }; int r = Strike(s.F, s.X, s.Z, 60, o); if (r == 2) continue;
                if (r == 1 && P.State == HeroState.Dodge) s.Passed = true; else { s.Done = true; s.T = 1e9; }
                if (r == 0) pend = o;
            }
            Shots.RemoveAll(s => s.T >= s.L || Math.Abs(s.X - Spot.X) >= 1320 || Math.Abs(s.Z - Spot.Z) >= 760);
        }

        /// <summary>곧 닿을 공격 목록. 자동 시험이 쓴다. (남은 시간, 공격, 닿는 자리)</summary>
        public List<(double T, object O, double X, double Z)> Threats()
        {
            var o = new List<(double, object, double, double)>(); foreach (var m in Marks) if (M.Hypot(m.X - P.X, m.Z - P.Z) < m.R) o.Add((m.L - m.T, m, m.X, m.Z));
            foreach (var w in Waves) { double n = M.Hypot(P.X - w.X, P.Z - w.Z); if (n > w.R && n < w.Max) o.Add(((n - 14 - w.R) / w.Speed, w, w.X, w.Z)); }
            foreach (var f in Foes) if (f.Kind == FoeKind.Thimble && f.HasLine && f.Locked && f.State == FoeState.Wind) { double u = M.Clamp((P.X - f.Sx) * f.Ax + (P.Z - f.Sz) * f.Az, 0, f.Len0); if (M.Hypot(P.X - f.Sx - f.Ax * u, P.Z - f.Sz - f.Az * u) < 50) o.Add((Def(f).Wind - f.T + 1, f, f.X, f.Z)); }
            foreach (var f in Foes) if (Dashes(f) && f.HasLine && f.Locked && !f.Done && (f.State == FoeState.Act || f.State == FoeState.Wind))
                { double D = Def(f).Duration, a = f.State == FoeState.Act ? f.T : 0; for (double t = a; t < D; t++) { double q = M.IO(t / D); if (M.Hypot(P.X - f.Sx - f.Ax * f.Len0 * q, P.Z - f.Sz - f.Az * f.Len0 * q) < (f.Boss ? 98 : 70)) { o.Add((t - a + (f.State == FoeState.Wind ? Def(f).Wind - f.T : 0), f, f.X, f.Z)); break; } } }
            foreach (var s in Shots) if (!s.Lob && !s.Done) { double dx = P.X - s.X, dz = P.Z - s.Z, v = M.Hypot(s.Vx, s.Vz), al = (dx * s.Vx + dz * s.Vz) / v; if (al > 0 && Math.Abs(dx * s.Vz - dz * s.Vx) / v < 34) o.Add(((al - 34) / v, s, s.X, s.Z)); }
            return o.OrderBy(q => q.Item1).ToList();
        }
    }
}
