using System;
using System.Linq;

namespace Pact
{
    // 보스와 패링할 수 없는 공격
    public sealed partial class Battle
    {
        public const double LeashMax = 620, LeashMin = 250, BossSize = 1.9;
        /// <summary>보스와 주인공을 묶은 실의 길이. 0이면 묶여 있지 않다.</summary>
        public double Leash; public Foe Boss => Foes.FirstOrDefault(f => f.Boss && f.State != FoeState.Dead);

        /// <summary>시험용. 보스가 있는 싸움터로 바로 간다.</summary>
        public void JumpToBoss()
        {
            Layer = Map.Count - 1; Lane = 0; Enter(); foreach (var f in Room.Fields) if (f.Kind != RoomKind.Boss) f.Done = true; Spot = Room.Fields.First(f => f.Kind == RoomKind.Boss); Spot.Waves = new[] { 3 }; P.X = Spot.X; P.Z = Spot.Z - 120;
        }

        void MakeBoss(Foe f)
        {
            f.Boss = true; f.Elite = false; f.X = Spot.X; f.Z = Spot.Z + Spot.C * .3; f.Hp = f.MaxHp = 62 * Depth.Hp * (1 + .12 * (Depth.D - 1)); OnShake?.Invoke(.7, 0, -1); OnLight?.Invoke(Tone.Danger, 1); OnSound?.Invoke("maw", 1); OnHero?.Invoke("boss"); Leash = 0;
        }
        // 이번 공격을 패링할 수 없게 할지 정한다. 첫 던전의 첫 스테이지에는 나오지 않는다
        bool Sure(Foe f) => (Depth.D > 1 || Layer > 0) && rnd.Next() < (f.Boss ? .3 : .10 + .02 * Math.Min(5, Depth.D) + (f.Elite ? .2 : 0));

        // 보스는 몸으로 하는 공격과 지역의 공격을 번갈아 쓴다. 1 박자, 2 벼락, 3 바늘
        void BossWind(Foe f)
        {
            f.Turns++; f.Pat = f.Turns % 2 == 0 ? 0 : Region < 3 ? Region + 1 : f.Turns / 2 % 3 + 1; f.NoParry = f.Pat == 2 || f.Pat == 0 && Sure(f);
            f.Beats = (f.Pat == 1 ? 4 : f.Pat == 2 ? 4 : 3) + (f.Hp < f.MaxHp * .5 ? 1 : 0); f.NextBeat = 0; f.Gap = f.Pat == 1 ? 40 : f.Pat == 2 ? 34 : 30;
        }
        double ActLength(Foe f) => f.Boss && f.Pat > 0 ? f.Shot < f.Beats ? 1e9 : f.LastBeat + 50 : Def(f).Duration;
        // 마지막 박자 전까지는 막아도 보스가 물러서지 않는다
        bool Holding(Foe f) => f.Boss && f.Pat > 0 && f.State == FoeState.Act && (f.Shot < f.Beats || Marks.Any(m => m.F == f && !m.Done));

        void BossAttack(Foe f)
        {
            if (f.Shot >= f.Beats || f.T < f.NextBeat) return; f.Shot++; f.LastBeat = f.T; f.NextBeat = f.T + f.Gap; f.Vq = -.08;
            switch (f.Pat)
            {
                case 1: { var p = Lead(8); AddMark(f, p[0], p[1], 132, 42, MarkKind.Slam); f.Gap *= 1.26; OnSound?.Invoke("tell", 1); break; }
                case 2:
                    {
                        var p = Lead(26); AddMark(f, p[0], p[1], 112, 46, MarkKind.Bolt); double side = P.X < f.X ? -1 : 1; OnSound?.Invoke("warn", 1);
                        for (int i = 0; i < 3; i++) { double x = f.X + side * Math.Abs(P.X + rnd.Range(-340, 340) - f.X), z = P.Z + rnd.Range(-230, 230); if (Spot.Far(x, z) < .95) AddMark(f, x, z, 98, 46 + i * 5, MarkKind.Bolt); } break;
                    }
                default:
                    {
                        var p = Lead(10); double a0 = Math.Atan2(p[1] - f.Z, p[0] - f.X); OnSound?.Invoke("throw", 1);
                        for (int i = -2; i <= 2; i++) { double a = a0 + i * .26; Shots.Add(new Shot { F = f, Kind = "needle", X = f.X + Math.Cos(a) * 70, Y = 62, Z = f.Z + Math.Sin(a) * 70, Vx = Math.Cos(a) * 9, Vz = Math.Sin(a) * 9, L = 96, Seed = rnd.Range(0, 6) }); } break;
                    }
            }
        }
        // 실은 시간이 지날수록 짧아진다. 패링하면 끊어졌다가 길게 다시 묶인다
        void TickLeash(double dt)
        {
            var b = Boss; if (Region != 2 || b == null || b.State == FoeState.Spawn) { Leash = 0; return; } if (Leash <= 0) Leash = LeashMax;
            Leash = Math.Max(LeashMin, Leash - .42 * dt); double dx = P.X - b.X, dz = P.Z - b.Z, n = M.Hypot(dx, dz); if (n > Leash) { double k = M.Mix(n, Leash, 1 - Math.Pow(.72, dt)) / n; P.X = b.X + dx * k; P.Z = b.Z + dz * k; }
        }
        void CutLeash() { if (Leash <= 0 || Leash > LeashMax - 40) return; Leash = LeashMax; var b = Boss; if (b != null) Fx("ring", (P.X + b.X) / 2, 1, (P.Z + b.Z) / 2, 46, life: 30, ground: true, tone: Tone.Parry); OnSound?.Invoke("snap", .7); }
    }
}
