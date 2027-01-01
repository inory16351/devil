using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum HeroState { Idle, Parry, Command, Dodge, Hurt }
    public enum FoeState { Spawn, Idle, Wind, Act, Recover, Stagger, Grab, Dead }
    public enum FoeKind { Sheep, Owl, Judge, Crow, Tailor, Spider, Ink, Book, Cradle, Quilt, Pillow, Guillo, Jury, Hound, Dancer, Thimble, Hour, Eraser, Type, Stamp }
    public enum MarkKind { Slam, Bolt, Ink, Bite, Blade, Sand }
    public enum Tone { Demon, Parry, Dodge, Danger, Elite, Dread }

    public sealed class HeroBody
    {
        public double X, Z = -40, Vx, Vz, Mx, Mz, T, Buffer, Cooldown, Window, Walk, Lean; public int Hp, Max, Used, Chain, Relit, Result; public string Dir = "FR";
        public HeroState State; public char Queued; public double Fx = 1, Fz, Dx, Dz, X0, Z0, Flash, LastParry = -999, Turn; public Foe WindowFoe;
        public bool Mirror => Dir[1] == 'L';
    }

    public sealed class Foe
    {
        public int Id; public FoeKind Kind; public FoeState State; public double X, Y, Z, Vx, Vy, Vz, T, Hp, MaxHp, Len, Rot, Vr, Hop, Phase, Mv, Mx, Mz, Slow, Flash, HpShow, Sink, Squash, Vq, Turn = 1;
        public bool Elite, Locked, Done, HitMe, Back, Landed; public int M = 1, Shot; public double Ax, Az, Sx, Sz, Hx, Hz, Len0; public bool HasLine;
        public int Nails; public List<FxEvent> NailFx = new List<FxEvent>(); public FxEvent Aura; public double Bleed, BleedDmg, Bitten, Fear, Nerve, Shaky, Wet, Dazzle, Bound, Confuse, Bump; public int Fix; public FxEvent Coil; public Decoy Lure; public bool Wax; public string By = "auto";
        public object Plan; public bool Planned; public bool Boss, NoParry; public int Pat, Turns, Beats; public double NextBeat, LastBeat, Gap; // 보스의 공격 순서
        public bool Away => Fear > 0 || Confuse > 0 || Dazzle > 0; // 공격할 정신이 없다
        public bool Alive => State != FoeState.Dead && State != FoeState.Spawn;
    }

    public sealed class Mark { public Foe F; public double X, Z, R, L, T; public MarkKind Kind; public double Seed; public bool Done; public object Plan; public bool Planned; }
    public sealed class Shot { public Foe F; public string Kind; public double X, Y, Z, Vx, Vz, T, L = 130, R = 30, Seed; public bool Sway, Lob, Done, Passed, Back; public double Home, Spent; public object Plan; public bool Planned; }

    /// <summary>화면이 그릴 이펙트 하나. 시트 이름과 자리만 정하고 그리는 일은 View가 맡는다.</summary>
    public sealed class FxEvent
    {
        public int Pri = 1;
        public string Name; public double X, Y, Z, Size, Life = 34, Delay, Hold, Dx, Dz, Ox, Oy, Oz; public int Flip = 1; public bool Ground, Aimed; public Tone Tone; public Foe Follow;
    }
    /// <summary>악마의 형상. 자세 1 솟음, 2 돌진, 3 지나감, 4 덮침, 5 온몸.</summary>
    public struct ActKey { public double T, X; public int Pose, M; public ActKey(double t, int pose, double x, int m) { T = t; Pose = pose; X = x; M = m; } }
    // 어둠에서 나온 악마. 한 마리가 Keys를 따라 자세를 이어 가며 움직인다. Time이 0 이상이면 그 시각에 맞춘다(전투가 멈추면 같이 멈춘다)
    public sealed class FormEvent
    {
        public List<ActKey> Keys; public double Y, Z, Scale, Life, In = 6, Out, Time = -1; public bool Rise, Spirit;
        public void At(double t, out int pose, out int m, out double x, out double since, out bool fast, out double speed)
        {
            int i = 0; while (i < Keys.Count - 1 && t >= Keys[i + 1].T) i++; var a = Keys[i]; var b = i < Keys.Count - 1 ? Keys[i + 1] : a; double w = b.T - a.T, u = w > 0 ? M.Clamp((t - a.T) / w) : 1;
            pose = a.Pose; m = a.M; since = t - a.T; fast = pose == 4 || pose == 5; x = M.Mix(a.X, b.M == a.M ? b.X : a.X, fast ? M.Out(u) : M.IO(u)); speed = Math.Abs(b.X - a.X) / Math.Max(1, w);
        }
    }

    public sealed class EnemyDef { public double Scale, Hp, Wind, Recover, Far, Speed, Shadow, Fly, Duration, Line, LockAt; }

    public sealed class RunResult { public int Soul, Kills, Hits, Memory, Altar, Progress, Potions, Found, Er, Su; public int[] Lean = new int[4]; public bool Last, Finished, Won; }

    /// <summary>전투 규칙. 1초에 60번 Tick을 부른다. 화면과 소리는 이벤트로만 알린다.</summary>
    public sealed partial class Battle
    {
        public readonly HeroBody P = new HeroBody(); public List<Foe> Foes = new List<Foe>(); public List<Mark> Marks = new List<Mark>(); public List<Shot> Shots = new List<Shot>();
        public readonly HeroStat Hero; public readonly DepthStat Depth; public readonly DemonKind Kind; public readonly int[] Ranks; public readonly int Branch, Region; public int PotionMax;
        public Room Room; public List<List<RoomNode>> Map; public int Layer, Lane; public double RunSeed; public RoomNode Node => Map[Layer][Lane]; public RunResult Result = new RunResult();
        public double InputX, InputZ; public int Frame, Freeze; public double Slow, SlowTo = 1, TimeScale = 1; public double Open, Passing; /// 지금 서 있거나 마지막으로 싸운 필드
        public Field Spot; /// 길목이 막혀 있는 동안 참이다
        public bool Locked; int left; double calm; public readonly List<int> Trail = new List<int> { 0 }; // 지나온 길

        // 화면에 알리는 이벤트
        public event Action<FxEvent> OnFx; public event Action<FormEvent> OnForm; public event Action<string, double> OnSound; public event Action<double, double, double> OnShake; public event Action<double, double, double> OnZoom;
        public event Action<Tone, double> OnLight; public event Action OnRoom; public event Action<string> OnHero;

        public static readonly EnemyDef[] Enemies =
        {
            new EnemyDef { Scale = .185, Hp = 6, Wind = 44, Recover = 46, Far = 300, Speed = 2.4, Shadow = 62, Duration = 26, Line = 46 },
            new EnemyDef { Scale = .19, Hp = 5, Wind = 38, Recover = 60, Far = 330, Speed = 2.2, Shadow = 52, Fly = 26, Duration = 30 },
            new EnemyDef { Scale = .235, Hp = 8, Wind = 50, Recover = 64, Far = 210, Speed = 1.8, Shadow = 60, Duration = 9, LockAt = 14 },
            new EnemyDef { Scale = .225, Hp = 6, Wind = 32, Recover = 56, Far = 350, Speed = 2.2, Shadow = 52, Duration = 62 },
            new EnemyDef { Scale = .24, Hp = 6, Wind = 40, Recover = 52, Far = 280, Speed = 2.6, Shadow = 46, Duration = 12, Line = 40 },
            new EnemyDef { Scale = .19, Hp = 5, Wind = 28, Recover = 54, Far = 340, Speed = 3, Shadow = 62, Duration = 42 },
            new EnemyDef { Scale = .205, Hp = 6, Wind = 36, Recover = 56, Far = 320, Speed = 2, Shadow = 52, Duration = 26 },
            new EnemyDef { Scale = .21, Hp = 7, Wind = 28, Recover = 50, Far = 230, Speed = 3, Shadow = 58, Duration = 40, LockAt = 8 },
            new EnemyDef { Scale = .20, Hp = 7, Wind = 52, Recover = 62, Far = 240, Speed = 1.5, Shadow = 66, Duration = 46 },
            new EnemyDef { Scale = .20, Hp = 5, Wind = 30, Recover = 62, Far = 320, Speed = 2.1, Shadow = 46, Fly = 22, Duration = 50 },
            new EnemyDef { Scale = .185, Hp = 5, Wind = 36, Recover = 70, Far = 330, Speed = 2.2, Shadow = 48, Duration = 24 },
            new EnemyDef { Scale = .225, Hp = 9, Wind = 46, Recover = 60, Far = 300, Speed = 1.6, Shadow = 56, Duration = 70 },
            new EnemyDef { Scale = .225, Hp = 7, Wind = 40, Recover = 62, Far = 360, Speed = 1.3, Shadow = 54, Duration = 80 },
            new EnemyDef { Scale = .19, Hp = 6, Wind = 38, Recover = 66, Far = 270, Speed = 3.2, Shadow = 60, Duration = 14, Line = 40 },
            new EnemyDef { Scale = .205, Hp = 5, Wind = 38, Recover = 64, Far = 300, Speed = 2.4, Shadow = 50, Duration = 64 },
            new EnemyDef { Scale = .20, Hp = 8, Wind = 42, Recover = 58, Far = 250, Speed = 2, Shadow = 50, Duration = 22, Line = 30 },
            new EnemyDef { Scale = .205, Hp = 6, Wind = 44, Recover = 66, Far = 350, Speed = 1.5, Shadow = 50, Duration = 98 },
            new EnemyDef { Scale = .225, Hp = 10, Wind = 48, Recover = 66, Far = 240, Speed = 1.5, Shadow = 70, Duration = 50, LockAt = 14 },
            new EnemyDef { Scale = .195, Hp = 5, Wind = 34, Recover = 62, Far = 350, Speed = 2.1, Shadow = 48, Duration = 44 },
            new EnemyDef { Scale = .215, Hp = 7, Wind = 36, Recover = 58, Far = 250, Speed = 2.6, Shadow = 50, Duration = 78, LockAt = 10 },
        };

        readonly Rng rnd; double token = 60, spawnT, pairT; int spawned, elites, nextId, roomHits, nextLane; bool over;
        sealed class Pending { public Foe F; public double X, Z, T, Px, Pz; public bool HasP, Shot; } Pending pend;

        public Battle(DemonKind kind, int[] ranks, int branch, HeroGrowth hero, int region, int stage, double seed, int potions = 0)
        {
            Kind = kind; Ranks = ranks; Branch = branch; Hero = Rules.Hero(hero); grow = hero; Region = region; PotionMax = potions; Depth = Rules.Depth(Rules.DepthOf(region, stage));
            rnd = new Rng(seed + 11); RunSeed = seed; Map = RunMap.Make(seed); P.Hp = P.Max = Hero.Hp;
        }
        public void Begin() => Enter();

        // ---------- 방의 진행 ----------
        void Enter()
        {
            var n = Node; Foes.Clear(); Marks.Clear(); Shots.Clear(); Waves.Clear(); pend = null; ResetDemon(); token = 70; spawned = left = 0; Open = 0; Locked = false; roomHits = 0; spawnT = 50; pairT = 0;
            Room = new Room(RunSeed + Layer * .913 + Lane * .371, Math.Max(1, n.To.Count), n.Kind, Layer, n.Hard, Depth.More); Spot = Room.Fields[0]; Meet();
            P.X = Room.Entry[0]; P.Z = Room.Entry[1] + 50; P.Mx = P.Mz = P.Vx = P.Vz = 0; Set(HeroState.Idle); OnRoom?.Invoke();
        }
        /// <summary>싸워야 할 필드를 모두 끝냈는지.</summary>
        public bool Cleared => Room.Fields.All(f => !f.Fight || f.Done);
        public const double HubR = 105;
        // 필드에 들어서면 길목이 막히고 웨이브가 차례로 온다. 마지막 웨이브를 끝내면 길이 다시 열린다
        void Fields(double dt)
        {
            if (!Locked)
            {
                var f = Room.Fields.OrderBy(q => q.Far(P.X, P.Z)).First(); if (f.Far(P.X, P.Z) < 1.1) { Spot = f; f.Seen = true; }
                if (f.Fight && !f.Done && f.Far(P.X, P.Z) < .74)
                {
                    Locked = true; f.Wave = 0; left = f.Waves[0]; spawnT = 34; calm = 0; token = 70; roomHits = 0; NewField(); elites = Depth.Elite + (f.Kind == RoomKind.Boss ? 1 : 0); OnSound?.Invoke("tell", 1); OnHero?.Invoke("lock");
                }
            }
            else if (left > 0) { if ((spawnT -= dt) <= 0) { Spawn(); left--; spawnT = 26; } }
            else if (Foes.Count == 0)
            {
                if (Spot.Wave + 1 < Spot.Waves.Length) { if ((calm += dt) > 46) { calm = 0; Spot.Wave++; left = Spot.Waves[Spot.Wave]; spawnT = 0; OnSound?.Invoke("tell", 1); OnHero?.Invoke("wave"); } }
                else { Locked = false; Spot.Done = true; if (Kind == DemonKind.Fear && roomHits == 0) Result.Progress++; Result.Soul += (int)Math.Floor(Depth.Soul * (Spot.Kind == RoomKind.Boss ? .45 : Node.Hard ? .07 : .045) + .5); if (Hero.Breath && roomHits == 0) Heal(1); if (Hero.Warm > 0 && rnd.Next() < Hero.Warm) Heal(1); OnSound?.Invoke("open", 1); OnHero?.Invoke("free"); }
            }
            if (Locked) { double k = Spot.Far(P.X, P.Z); if (k > .97) { P.X = Spot.X + (P.X - Spot.X) / k * .97; P.Z = Spot.Z + (P.Z - Spot.Z) / k * .97; } }
        }
        /// <summary>다음에 가야 할 곳. 끝내지 않은 필드로 이어진 길을 따라간다. 모두 끝났으면 문을 가리킨다.</summary>
        public double[] Guide(int exit = 0)
        {
            int at = Room.Fields.IndexOf(Spot), n = Room.Fields.Count; var prev = Enumerable.Repeat(-2, n).ToArray(); var q = new Queue<int>(); q.Enqueue(at); prev[at] = -1; int goal = -1; int last = Room.Fields.FindLastIndex(f => f.Fight); var order = new List<int>();
            while (q.Count > 0) { int c = q.Dequeue(); order.Add(c); for (int i = 0; i < n; i++) if (prev[i] == -2 && (Room.Fields[i].From == c || Room.Fields[c].From == i)) { prev[i] = c; q.Enqueue(i); } }
            goal = order.FindIndex(i => !Room.Fields[i].Done); goal = goal >= 0 ? order[goal] : last; if (goal == at) { if (!Spot.Done) return new[] { Spot.X, Spot.Z }; return Room.Exits[exit % Room.Exits.Count]; }
            while (prev[goal] != at) goal = prev[goal]; var t = Room.Fields[goal]; var m = (Room.Fields[at].From == goal ? Spot : t).Bend; double d = M.Hypot(P.X - m[0], P.Z - m[1]);
            double Off(double ax, double az, double bx, double bz) { double ux = bx - ax, uz = bz - az, k = M.Clamp(((P.X - ax) * ux + (P.Z - az) * uz) / Math.Max(1, ux * ux + uz * uz)); return M.Hypot(P.X - ax - ux * k, P.Z - az - uz * k); }
            if (Spot.Far(P.X, P.Z) >= 1 && Math.Min(Off(Spot.X, Spot.Z, m[0], m[1]), Off(m[0], m[1], t.X, t.Z)) > 260) return new[] { Spot.X, Spot.Z }; // 다른 길로 들어섰으면 먼저 필드로 돌아온다
            if (Spot.Far(P.X, P.Z) < 1 && d > 130 || d > 130 && M.Hypot(P.X - Spot.X, P.Z - Spot.Z) < M.Hypot(m[0] - Spot.X, m[1] - Spot.Z)) return m; return new[] { t.X, t.Z };
        }
        void Flow()
        {
            if (!Spot.Fight)
            {
                double a = P.X - Spot.X, b = (P.Z - Spot.Z) * 1.5, m = M.Hypot(a, b); if (m == 0) m = 1;
                if (!Spot.Done && m < HubR + 45)
                {
                    Spot.Done = true; if (Spot.Kind == RoomKind.Event) { Face(-a, -b); Ask(Spot); } else if (Spot.Kind == RoomKind.Rest) Heal(2); else { if (Spot.Kind == RoomKind.Memory) Result.Memory = 1; else Result.Altar = 1; OnLight?.Invoke(Tone.Demon, .9); OnSound?.Invoke("tell", 1); }
                }
                if (m < HubR) { P.X = Spot.X + a / m * HubR; P.Z = Spot.Z + b / m * HubR / 1.5; }
            }
            if (Cleared && !Locked) Open++;
            if (Open > 20 && giant == null) for (int i = 0; i < Room.Exits.Count; i++) if (M.Hypot(P.X - Room.Exits[i][0], (P.Z - Room.Exits[i][1]) * 1.1) < 92) { nextLane = i; Passing = 1; return; }
        }
        void Pass()
        {
            Passing++;
            if (Passing == 26) { if (Layer == Map.Count - 1) { Finish(true); return; } Lane = Node.To[Math.Min(nextLane, Node.To.Count - 1)]; Layer++; Trail.Add(Lane); Enter(); }
            if (Passing > 104) Passing = 0;
        }
        /// <summary>던전을 포기한다. 모은 조각과 기록을 모두 잃는다.</summary>
        public void Abandon() { over = true; Result = new RunResult { Finished = true }; }
        void Finish(bool won) { if (over) return; over = true; if (!won) Result.Soul /= 2; Result.Won = won; Result.Finished = true; }
        void Heal(int n) { if (P.Hp >= P.Max) return; P.Hp = Math.Min(P.Max, P.Hp + n); OnLight?.Invoke(Tone.Danger, .8); OnSound?.Invoke("heal", 1); }
        void Fallen()
        {
            if (Result.Potions < PotionMax) { Result.Potions++; P.Hp = 0; Heal(2); return; }
            if (Hero.Last && !Result.Last) { Result.Last = true; P.Hp = 2; OnLight?.Invoke(Tone.Danger, 1.2); return; }
            P.Hp = 0; Finish(false);
        }

        // ---------- 주인공 ----------
        void Set(HeroState s) { P.State = s; P.T = 0; }
        void Face(double dx, double dz)
        {
            double n = M.Hypot(dx, dz); if (n == 0) n = 1; P.Fx = dx / n; P.Fz = dz / n; bool r = Math.Abs(dx) > n * .18 ? dx > 0 : !P.Mirror, b = dz > n * .28; string d = (b ? "B" : "F") + (r ? "R" : "L"); if (d != P.Dir) { P.Dir = d; P.Turn = 4; }
        }
        Foe Near(bool busyFirst = false)
        {
            Foe b = null; double m = 1e9;
            foreach (var f in Foes) { if (f.State == FoeState.Dead || f.State == FoeState.Spawn || f.State == FoeState.Grab) continue; double d = M.Hypot(f.X - P.X, f.Z - P.Z) - (busyFirst && (f.State == FoeState.Wind || f.State == FoeState.Act) ? 1000 : 0); if (d < m) { m = d; b = f; } }
            return b;
        }
        public void PressParry() => Act('p'); public void PressDodge() => Act('d');
        void Act(char k)
        {
            if (over || Event != null || Passing > 0) return; bool again = k == 'd' && P.Used > 0 && P.Used < Hero.Dash;
            if (k == 'd' && P.Used >= Hero.Dash || P.State != HeroState.Idle && !(again && P.State == HeroState.Dodge && P.T > 13) && !(P.State == HeroState.Dodge && k == 'p' && P.Window > 0 && P.T > 4) && !(P.State == HeroState.Command && P.T > 9)) { P.Queued = k; P.Buffer = 9; return; }
            P.Queued = '\0'; P.T = 0; P.Result = 0;
            if (k == 'p')
            {
                if (P.Window > 0 && P.WindowFoe != null && P.WindowFoe.Hp > 0)
                { var w = P.WindowFoe; P.Window = 0; Slow = 0; P.State = HeroState.Command; P.Result = 4; P.T = 7; Face(w.X - P.X, w.Z - P.Z); Stagger(w, 100, !Holding(w)); CutLeash(); Marks.RemoveAll(m => m.F == w); Call(w, 3); OnSound?.Invoke("perfect", 1); OnLight?.Invoke(Tone.Parry, 1.5); OnHero?.Invoke("counter"); return; }
                P.State = HeroState.Parry; P.Window = 0; var f = Near(true); if (f != null && M.Hypot(f.X - P.X, f.Z - P.Z) < 460) Face(f.X - P.X, f.Z - P.Z); OnSound?.Invoke("swing", 1);
            }
            else
            {
                P.State = HeroState.Dodge; dodged = true; P.Used++; if (P.Cooldown <= 0) P.Cooldown = Hero.Cd;
                if (Hero.Shade) { Fx("ring", P.X, 1, P.Z, 40, life: 30, ground: true, tone: Tone.Dodge); foreach (var f in InRange(P.X, P.Z, 150)) { f.Slow = Math.Max(f.Slow, 90); Hurt(f, .5 * Stat().Dmg, "proc"); } }
                double x = InputX, z = InputZ, n = M.Hypot(x, z); if (n < .2) { x = -P.Fx; z = -P.Fz; n = 1; } else Face(x, z);
                P.Dx = x / n; P.Dz = z / n; P.X0 = P.X; P.Z0 = P.Z; Fx("dash", P.X + P.Dx * 90, 56, P.Z + P.Dz * 76, 34, life: 26, tone: Tone.Dodge, dx: P.Dx, dz: P.Dz); OnSound?.Invoke("dodge", 1); OnHero?.Invoke("dodge");
            }
            if (pend != null) { var p = pend; if (Strike(p.F, p.X, p.Z, 1e9, p) == 1) pend = null; }
        }
        // 0 맞았다, 1 막거나 피했다, 2 닿지 않았다
        int Strike(Foe f, double x, double z, double r, Pending o)
        {
            if (luring != null) { Fooled(luring); return 1; } double d = P.State == HeroState.Dodge ? Math.Min(M.Hypot(P.X0 - x, P.Z0 - z), M.Hypot(P.X - x, P.Z - z)) : M.Hypot(P.X - x, P.Z - z); if (d > r) return 2;
            if (P.State == HeroState.Parry && P.T <= Hero.Guard && !f.NoParry) { Contact(f, o != null && o.HasP ? o.Px : x, o != null && o.HasP ? o.Pz : z, P.T <= Hero.Perfect, o != null && o.Shot); return 1; }
            if (P.State == HeroState.Command && P.T < 14 || P.State == HeroState.Hurt) return 1;
            if (P.State == HeroState.Dodge && P.T <= Hero.Safe) { if (P.T <= 9 && P.Result != 3) Just(f); return 1; }
            return 0;
        }
        public int Perfects, Goods, Justs; bool dodged;
        void Contact(Foe f, double x0, double z0, bool perfect, bool shot)
        {
            if (perfect) Perfects++; else Goods++;
            double dx = x0 - P.X, dz = z0 - P.Z, n = M.Hypot(dx, dz); if (n < 8) { dx = f.X - P.X; dz = f.Z - P.Z; n = M.Hypot(dx, dz); if (n == 0) n = 1; } dx /= n; dz /= n;
            double x = P.X + dx * 66, z = P.Z + dz * 60; Face(f.X - P.X, f.Z - P.Z); Set(HeroState.Command); P.Result = perfect ? 2 : 1; P.Vx = -dx * (perfect ? 13 : 11); P.Vz = -dz * (perfect ? 10 : 9);
            Stop(perfect ? 12 : 7); OnLight?.Invoke(perfect ? Tone.Parry : Tone.Demon, perfect ? .45 : .35); OnShake?.Invoke(perfect ? .8 : .45, -dx, -dz); OnZoom?.Invoke(perfect ? .16 : .07, x, z); if (perfect) { Slow = 16; SlowTo = .3; }
            var S = Stat();
            Fx("clash", x + dx * 34, 74, z + dz * 28 - 4, perfect ? new[] { 36, 39, 42 }[S.Tier] : 25, life: perfect ? 28 : 22, tone: perfect ? Tone.Parry : Tone.Demon, dx: dx, dz: dz);
            Gauge = Math.Min(1, Gauge + (perfect ? .5 : .25)); if (perfect) { full++; if (Hero.Relight && ++P.Relit % 5 == 0) Heal(1); }
            P.Chain = Hero.Chain && Frame - P.LastParry < 130 ? Math.Min(3, P.Chain + 1) : 0; P.LastParry = Frame; parryMul = Hero.Deep * (1 + .2 * P.Chain) * (perfect ? 1 : Hero.Back); CutLeash();
            if (Holding(f)) { Hurt(f, .8 * S.Dmg, "parry"); OnSound?.Invoke(perfect ? "perfect" : "good", 1); OnHero?.Invoke(perfect ? "perfect" : "good"); return; }
            if (Hero.Wide) foreach (var o in Foes) if (o != f && o.Alive && o.State != FoeState.Grab && M.Hypot(o.X - P.X, o.Z - P.Z) < 230) { double a = o.X - P.X, b = o.Z - P.Z, m = M.Hypot(a, b); if (m == 0) m = 1; Stagger(o, 50); o.Vx = a / m * 11; o.Vz = b / m * 9; Marks.RemoveAll(q => q.F == o); }
            ParryNodes(f, perfect);
            if (!shot && f.State != FoeState.Dead) { Stagger(f, 90, true); f.X = P.X + dx * Math.Max(n, 96); f.Z = P.Z + dz * Math.Max(n, 80); f.Vx = dx * (perfect ? 10 : 7); f.Vz = dz * (perfect ? 8 : 6); f.Vq = -.14; f.Flash = 1; f.Y = Math.Max(f.Y, 4); f.Vy = perfect ? 6.5 : 4.5; f.Vr = (dx > 0 ? 1 : -1) * (perfect ? .10 : .06); }
            else { if (f.State != FoeState.Dead) Stagger(f, 80, true); f.Flash = .6; }
            Marks.RemoveAll(m => m.F == f); Waves.RemoveAll(w => w.F == f); int power = perfect ? 2 : 1; if (perfect && S.Show && full >= S.Calls) { full = 0; power = 4; } Call(f, power); OnSound?.Invoke(perfect ? "perfect" : "good", 1); OnHero?.Invoke(perfect ? "perfect" : "good");
        }
        void Just(Foe f)
        {
            Justs++; Applaud(); P.Result = 3; Slow = 40; SlowTo = .18; OnZoom?.Invoke(.11, P.X, P.Z); P.Window = 80; P.WindowFoe = f; OnSound?.Invoke("just", 1); Stop(4); Gauge = Hero.Opening ? 1 : Math.Min(1, Gauge + .35);
            if (Hero.Still) foreach (var o in Foes) o.Slow = Math.Max(o.Slow, 120); JustNodes(f); Fx("dash", P.X0 + P.Dx * 70, 58, P.Z0 + P.Dz * 60, 46, life: 46, tone: Tone.Dodge, dx: P.Dx, dz: P.Dz); Fx("ring", P.X0, 1, P.Z0, 52, life: 46, ground: true, tone: Tone.Dodge); OnLight?.Invoke(Tone.Dodge, .8); OnHero?.Invoke("just");
        }
        void HurtHero(Foe f, double x, double z)
        {
            Foul(f, "ehurt", P.X, 58, P.Z - 6, 27, 22); HurtNodes(f); Set(HeroState.Hurt); P.Hp -= Depth.Hurt; Result.Hits++; roomHits++; if (f != null) f.HitMe = true; double dx = P.X - x, dz = P.Z - z; if (dx == 0) dx = rnd.Range(-1, 1); if (dz == 0) dz = -.5; double n = M.Hypot(dx, dz); Face(-dx, -dz); double v = Hero.Firm ? 5 : 11; P.Vx = dx / n * v; P.Vz = dz / n * v;
            Stop(9); OnShake?.Invoke(.75, dx / n, dz / n); P.Flash = 1; OnSound?.Invoke("hurt", 1); OnHero?.Invoke("hurt"); if (P.Hp <= 0) Fallen();
        }
        void Stop(int n) => Freeze = Math.Max(Freeze, n);

        // ---------- 한 프레임 ----------
        public void Tick()
        {
            if (over || Event != null) return; if (Passing > 0) { Pass(); if (Passing < 27) return; }
            Frame++; if (Freeze > 0) { Freeze--; return; }
            if (Slow > 0) { Slow--; TimeScale = Slow > 7 ? SlowTo : M.Mix(1, SlowTo, Slow / 7); } else TimeScale = 1; double dt = TimeScale; P.Flash *= .75; if (P.Window > 0) P.Window--;
            if (P.Cooldown > 0 && (P.Cooldown -= dt) <= 0) { P.Used = Math.Max(0, P.Used - 1); if (P.Used > 0) P.Cooldown += Hero.Cd; }
            if (P.Buffer > 0 && --P.Buffer == 0) P.Queued = '\0'; if (P.Queued != '\0') Act(P.Queued);
            double iN = M.Hypot(InputX, InputZ); if (iN > 1) { InputX /= iN; InputZ /= iN; iN = 1; }
            Fields(dt);
            TickFoes(dt); TickMarks(dt); TickShots(dt); TickWaves(dt);
            if (pend != null && (pend.T -= 1) <= 0) { var p = pend; pend = null; HurtHero(p.F, p.X, p.Z); if (over) return; }
            if (dodged) { dodged = false; DodgeTrigger(); } TickDemon(dt); if (giant != null) TickGiant(Math.Max(dt, .55)); TickHero(dt, iN); TickLeash(dt);
            foreach (var f in Foes) if (f.State != FoeState.Grab) Room.Keep(ref f.X, ref f.Z, 30);
        }
        void TickHero(double dt, double iN)
        {
            P.T += dt; P.Turn = Math.Max(0, P.Turn - dt);
            switch (P.State)
            {
                case HeroState.Idle:
                    double sp = 5 * Hero.Speed * (Locked ? 1 : 1.35), ak = (iN > .2 ? .17 : .13) * dt, ox = P.Mx; P.Mx = M.Mix(ox, InputX * sp, ak); P.Mz = M.Mix(P.Mz, InputZ * sp * .86, ak); P.Lean = M.Mix(P.Lean, (P.Mx - ox) * .22 * (P.Mirror ? -1 : 1), .2); P.X += P.Mx * dt; P.Z += P.Mz * dt;
                    double v = M.Hypot(P.Mx, P.Mz) / sp; var th = Near(true); if (iN > .2) Face(InputX, InputZ); else if (th != null && v < .2) Face(th.X - P.X, th.Z - P.Z); if (v > .1) P.Walk += .046 * M.Hypot(P.Mx, P.Mz) * dt; break;
                case HeroState.Parry: P.Mx = P.Mz = 0; if (P.T >= Hero.Guard + (Hero.Gap - 12)) Set(HeroState.Idle); break;
                case HeroState.Command: P.Mx = P.Mz = 0; if (P.T >= 50) Set(HeroState.Idle); break;
                case HeroState.Dodge:
                    double k0 = M.Out(M.Clamp((P.T - dt - 1) / 11)), k1 = M.Out(M.Clamp((P.T - 1) / 11)); P.X += P.Dx * 300 * Hero.Slide * (k1 - k0); P.Z += P.Dz * 255 * Hero.Slide * (k1 - k0);
                    if (P.T >= 30 || P.T >= 22 && iN > .2) { Set(HeroState.Idle); P.Mx = InputX * 3; P.Mz = InputZ * 2.6; } break;
                default: P.Mx = P.Mz = 0; if (P.T >= (Hero.Firm ? 13 : 26)) Set(HeroState.Idle); break;
            }
            P.X += P.Vx * dt; P.Z += P.Vz * dt; Room.Keep(ref P.X, ref P.Z, 34); Flow(); double q = Math.Pow(.865, dt); P.Vx *= q; P.Vz *= q;
        }

        // ---------- 알림 ----------
        /// <summary>이펙트의 우선순위. 1 저절로 나가는 공격, 2 패링 연계, 4 패링과 회피</summary>
        int pri = 1; /// 적이 맞을 때마다 불린다: 적, 세기(0~2), 어떤 공격인지, 쓰러졌는지
        public event Action<Foe, double, string, bool> OnHit;
        FxEvent Fx(string name, double x, double y, double z, double size, double life = 34, bool ground = false, Tone tone = Tone.Demon, int flip = 1, double dx = 0, double dz = 0, double delay = 0, double hold = 0, Foe follow = null, double ox = 0, double oy = 0, double oz = 0)
        {
            var e = new FxEvent { Name = name, X = x, Y = y, Z = z, Size = size, Life = life, Ground = ground, Tone = tone, Flip = flip, Dx = dx, Dz = dz, Aimed = dx != 0 || dz != 0, Delay = delay, Hold = hold, Follow = follow, Ox = ox, Oy = oy, Oz = oz };
            e.Pri = tone == Tone.Parry || tone == Tone.Dodge || name == "clash" ? 4 : pri; OnFx?.Invoke(e); return e;
        }
        FormEvent Form(List<ActKey> keys, double y, double z, double scale, double life, double fadeIn = 6, double fadeOut = -1, bool rise = false)
        {
            var e = new FormEvent { Keys = keys, Y = y, Z = z, Scale = scale, Life = life, In = fadeIn, Out = fadeOut < 0 ? life - 22 : fadeOut, Rise = rise }; OnForm?.Invoke(e); return e;
        }
    }
}
