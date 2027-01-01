using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    /// <summary>바닥을 따라 퍼지는 충격파. 고리가 주인공을 지나는 순간에만 맞는다.</summary>
    public sealed class Wave { public Foe F; public double X, Z, R = 30, Max, Speed, Seed; public bool Done; public object Plan; }

    // 지역마다 세 종씩 더한 적의 공격. 먼저 만든 여덟 종과 겹치지 않게 피하는 방법을 하나씩 다르게 했다
    public sealed partial class Battle
    {
        public List<Wave> Waves = new List<Wave>(); Field rosterAt; readonly List<FoeKind> roster = new List<FoeKind>();

        /// <summary>싸움터마다 나올 적을 새로 고른다. 첫 던전의 첫 스테이지에는 기본 두 종만 나온다.</summary>
        FoeKind NextKind()
        {
            if (Only != null) return Only.Value;
            var all = RegionFoes[Region]; if (Depth.D == 1 && Layer == 0) return all[spawned++ % 2];
            if (rosterAt != Spot) { rosterAt = Spot; roster.Clear(); foreach (var k in all.Where(k => !Missing.Contains(k)).OrderBy(_ => rnd.Next()).Take(Layer > 1 ? 4 : 3).ToList()) roster.Add(k); }
            return roster[spawned++ % roster.Count];
        }

        /// <summary>시험용. 이 적만 나오게 한다.</summary>
        public FoeKind? Only; /// <summary>그림이 없어서 내보내지 않는 적</summary>
        public static readonly HashSet<FoeKind> Missing = new HashSet<FoeKind>(); public static int Home(FoeKind k) => Array.FindIndex(RegionFoes, r => r.Contains(k));
        static bool Dashes(Foe f) => f.Kind == FoeKind.Sheep || f.Kind == FoeKind.Tailor || f.Kind == FoeKind.Hound;
        /// <summary>적의 공격 이펙트. 패링할 수 있으면 붉은빛, 없으면 보랏빛이다.</summary>
        FxEvent Foul(Foe f, string name, double x, double y, double z, double size, double life = 26, bool ground = false, double dx = 0, double dz = 0, Foe follow = null, double oy = 0)
        { int p = pri; pri = 3; var e = Fx(name, x, y, z, size, life: life, ground: ground, tone: f != null && f.NoParry ? Tone.Dread : Tone.Danger, dx: dx, dz: dz, follow: follow, oy: oy); pri = p; return e; }

        void LockMore(Foe f, double dx, double dz, double n)
        {
            f.Sx = f.X; f.Sz = f.Z; f.Ax = dx / n; f.Az = dz / n;
            switch (f.Kind)
            {
                case FoeKind.Hound: f.HasLine = true; f.Len0 = M.Clamp(n + 90, 230, 330); break;
                case FoeKind.Thimble: f.HasLine = true; f.Len0 = 440; break;
                case FoeKind.Eraser: { var p = Lead(10); f.Hx = p[0]; f.Hz = p[1]; AddMark(f, p[0], p[1], 118, 34, MarkKind.Slam); break; }
                case FoeKind.Stamp: { var p = Lead(8); f.Hx = p[0]; f.Hz = p[1]; AddMark(f, p[0], p[1], 96, 28, MarkKind.Slam); break; }
            }
        }
        void Throw(Foe f, string kind, double a, double v, double life, double y = 56, double from = 44, bool back = false, double home = 0)
            => Shots.Add(new Shot { F = f, Kind = kind, X = f.X + Math.Cos(a) * from, Y = y, Z = f.Z + Math.Sin(a) * from, Vx = Math.Cos(a) * v, Vz = Math.Sin(a) * v, L = life, Back = back, Home = home, Seed = rnd.Range(0, 6) });
        double Toward(Foe f, double lead = 8) { var p = Lead(lead); return Math.Atan2(p[1] - f.Z, p[0] - f.X); }
        void Leap(Foe f, double k, double high, double stop = 62) { double n = Math.Max(1, M.Hypot(f.Hx - f.Sx, f.Hz - f.Sz)), go = Math.Max(0, n - stop) / n; f.X = f.Sx + (f.Hx - f.Sx) * go * k; f.Z = f.Sz + (f.Hz - f.Sz) * go * k; f.Y = high * Math.Sin(Math.PI * k); }

        double AttackMore(Foe f)
        {
            bool Once(double t, int i) { if (f.T < t || f.Shot != i) return false; f.Shot = i + 1; return true; }
            switch (f.Kind)
            {
                case FoeKind.Cradle: // 크게 흔들다가 바닥을 찧는다. 고리가 발밑을 지날 때 뛰어넘듯 회피하거나 받아친다
                    if (Once(5, 0)) { Waves.Add(new Wave { F = f, X = f.X, Z = f.Z, Max = 470, Speed = 7.6, Seed = rnd.Next() }); f.Vq = .16; OnSound?.Invoke("slam", 1); OnShake?.Invoke(.35, 0, -1); } return 0;
                case FoeKind.Quilt: // 이불만 남기고 꺼졌다가 등 뒤에서 덮친다
                    {
                        if (Once(0, 0)) { Foul(f, "eblink", f.X, 70, f.Z, 32, 20); OnSound?.Invoke("throw", .7); }
                        if (Once(12, 1)) { double a = Math.Atan2(P.Z - f.Sz, P.X - f.Sx) + rnd.Range(-.5, .5), x = P.X + Math.Cos(a) * 118, z = P.Z + Math.Sin(a) * 92; Room.Keep(ref x, ref z, 44); f.X = x; f.Z = z; f.M = P.X > x ? -1 : 1; f.Turn = f.M; f.Back = P.Z - z > 70; Foul(f, "eblink", x, 70, z, 38, 24); AddMark(f, P.X, P.Z, 104, 32, MarkKind.Slam); OnSound?.Invoke("tell", 1); }
                        f.Sink = f.T < 12 ? 180 * M.Clamp(f.T / 11) : 180 * (1 - M.Out(M.Clamp((f.T - 13) / 14))); return 0;
                    }
                case FoeKind.Pillow: // 던진 베개가 끝까지 갔다가 되돌아온다
                    if (Once(5, 0)) { Throw(f, "pillow", Toward(f), 12.5, 130, back: true); Shots[Shots.Count - 1].R = 36; OnSound?.Invoke("throw", 1); } return 0;
                case FoeKind.Guillo: // 칼날이 주인공 쪽으로 한 줄씩 솟으며 다가온다. 옆으로 비켜나면 된다
                    if (Once(2, 0)) { double a = Toward(f, 4); for (int i = 0; i < 6; i++) { double x = f.X + Math.Cos(a) * (96 + i * 98), z = f.Z + Math.Sin(a) * (84 + i * 86); if (Spot.Far(x, z) < 1.05) AddMark(f, x, z, 74, 20 + i * 9, MarkKind.Blade); } f.Vq = .16; OnSound?.Invoke("slam", .8); } return 0;
                case FoeKind.Jury: // 처음에는 십자로, 다음에는 대각선으로 벼락이 떨어진다. 두 번째는 제자리가 안전하다
                    if (Once(2, 0)) { AddMark(f, P.X, P.Z, 80, 38, MarkKind.Bolt); for (int i = 0; i < 4; i++) { double a = i * Math.PI / 2; AddMark(f, P.X + Math.Cos(a) * 186, P.Z + Math.Sin(a) * 168, 80, 38, MarkKind.Bolt); } OnSound?.Invoke("tell", 1); }
                    if (Once(40, 1)) { for (int i = 0; i < 4; i++) { double a = Math.PI / 4 + i * Math.PI / 2; AddMark(f, P.X + Math.Cos(a) * 172, P.Z + Math.Sin(a) * 156, 92, 34, MarkKind.Bolt); } OnSound?.Invoke("tell", 1); } return 0;
                case FoeKind.Hound: { double k = M.Out(M.Clamp(f.T / 13)); f.X = f.Sx + f.Ax * f.Len0 * k; f.Z = f.Sz + f.Az * f.Len0 * k; f.Y = 22 * Math.Sin(Math.PI * k); return M.Hypot(P.X - f.X, P.Z - f.Z) < 62 ? 86 : 0; }
                case FoeKind.Dancer: // 돌면서 두 갈래로 실패를 흩뿌린다. 소용돌이를 따라 걸으면 사이가 열린다
                    { int i = (int)((f.T - 3) / 6); if (f.T >= 3 && i >= f.Shot && i < 9) { f.Shot = i + 1; for (int s = 0; s < 2; s++) Throw(f, "bobbin", f.Phase + i * .46 + s * Math.PI, 4.6, 130); if (i % 3 == 0) OnSound?.Invoke("throw", .7); } return 0; }
                case FoeKind.Thimble: // 긴 바늘로 단번에 꿰뚫는다
                    {
                        double k = M.Out(M.Clamp(f.T / 5)); f.X = f.Sx + f.Ax * 70 * k; f.Z = f.Sz + f.Az * 70 * k; if (!Once(1, 0)) return 0;
                        Foul(f, "ethrust", f.Sx + f.Ax * f.Len0 * .55, 44, f.Sz + f.Az * f.Len0 * .55, f.Len0 / 6.2, 22, dx: f.Ax, dz: f.Az); OnSound?.Invoke("throw", 1);
                        double u = M.Clamp((P.X - f.Sx) * f.Ax + (P.Z - f.Sz) * f.Az, 0, f.Len0 + 30), x = f.Sx + f.Ax * u, z = f.Sz + f.Az * u; var o = new Pending { F = f, X = x, Z = z, T = 4, HasP = true, Px = f.X, Pz = f.Z }; if (Strike(f, x, z, 50, o) == 0) pend = o; return 0;
                    }
                case FoeKind.Hour: // 시계 방향으로 차례차례 터지고 마지막에 가운데가 터진다
                    if (Once(2, 0)) { double a0 = -Math.PI / 2 + rnd.Range(0, 6.28); for (int i = 0; i < 6; i++) { double a = a0 + i * Math.PI / 3; AddMark(f, P.X + Math.Cos(a) * 172, P.Z + Math.Sin(a) * 152, 84, 32 + i * 8, MarkKind.Sand); } AddMark(f, P.X, P.Z, 92, 92, MarkKind.Sand); OnSound?.Invoke("tell", 1); } return 0;
                case FoeKind.Eraser: // 뛰어올라 짓누르고, 떨어진 자리에서 짧은 충격파가 한 번 더 온다
                    Leap(f, M.In(M.Clamp(f.T / 20)), 120); if (Once(20, 0)) { f.Vq = .18; Waves.Add(new Wave { F = f, X = f.X, Z = f.Z, Max = 290, Speed = 6, Seed = rnd.Next() }); } return 0;
                case FoeKind.Type: // 글자 세 개가 천천히 따라온다
                    { int i = (int)((f.T - 3) / 11); if (f.T >= 3 && i >= f.Shot && i < 3) { f.Shot = i + 1; Throw(f, "glyph", Toward(f, 0) + (i - 1) * .55, 5.4, 150, home: .030); OnSound?.Invoke("throw", .9); f.Vq = .1; } return 0; }
                default: // 도장 집사: 쿵, 쿵, 쿵 세 번 찍는다
                    {
                        int i = Math.Min(2, (int)(f.T / 26)); if (i > f.Shot) { f.Shot = i; f.Sx = f.X; f.Sz = f.Z; var p = Lead(10); f.Hx = p[0]; f.Hz = p[1]; AddMark(f, p[0], p[1], 96, 18, MarkKind.Slam); f.Vq = .12; }
                        Leap(f, M.In(M.Clamp((f.T - i * 26) / 18)), 84, 46); return 0;
                    }
            }
        }
        // 족쇄 사냥개는 세 번 이어서 덤빈다
        bool Again(Foe f) { if (f.Kind != FoeKind.Hound || ++f.Beats > 2) return false; f.State = FoeState.Wind; f.T = Def(f).Wind - 24; f.Y = 0; f.Locked = f.Done = f.HasLine = false; f.Plan = null; f.Vq = .12; return true; }

        void TickWaves(double dt)
        {
            foreach (var w in Waves.ToArray())
            {
                double r0 = w.R; w.R += w.Speed * dt; if (w.R >= w.Max) w.Done = true; double dx = P.X - w.X, dz = P.Z - w.Z, n = M.Hypot(dx, dz); if (w.Done || n < r0 - 16 || n > w.R + 14) continue; if (n < 1) n = 1;
                double x = w.X + dx / n * (n - 20), z = w.Z + dz / n * (n - 20); var o = new Pending { F = w.F, X = x, Z = z, T = 4, Shot = true }; int s = Strike(w.F, x, z, 70, o); if (s == 0) pend = o; if (s == 0 || P.State != HeroState.Dodge) w.Done = true;
            }
            Waves.RemoveAll(w => w.Done);
        }
    }
}
