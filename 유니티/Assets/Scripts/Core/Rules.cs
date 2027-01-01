using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum DemonKind { Hunger, Greed, Sloth, Grudge, Lonely, Fear, Vanity, Sorrow, Envy, Deceit }

    public sealed class DemonDef
    {
        public string Name; public double Interval, Damage, Range, ProcChance, ProcDamage; public int Count = 1; public int[] Every;
    }

    /// <summary>지금 연 노드와 전투 상황으로 계산한 악마의 세기.</summary>
    public sealed class DemonStat
    {
        public int[] F, G; public int Tier, A, B; /// A와 B는 새 악마 다섯의 두 갈래가 열린 정도(0~2)다
        public bool Both;
        public double Often = 1, Dmg, Area, T, Dot, Big, D, R, P, Pd; public int Num, Calls, Gamble, Revenge, Curse; public double Every; public double[] Parry; public bool Show;
    }

    /// <summary>주인공의 수련 단계와 연 기술 수.</summary>
    [Serializable] public sealed class HeroGrowth
    {
        public int Will, Dodge, Parry;                                          // 기술
        public int React, Dash, Evade, Life, Spirit;                            // 수련
        public int Charm, Insight, Nerve, Calm;                                 // 화술. 카리스마, 통찰, 담력, 평정심
        public int Talk;                                                        // 예전 저장에만 있는 값. 불러올 때 화술로 옮긴다
        public void Upgrade() { if (Talk > 0) { Charm = Math.Max(Charm, Talk); Insight = Math.Max(Insight, Talk - 1); Talk = 0; } }
        public int[] Web = new int[HeroWeb.N], Lean = new int[4];                // 그물에서 켠 마디, 성향에 쌓인 선택
        public HeroGrowth Clone() { var w = (HeroGrowth)MemberwiseClone(); w.Web = (int[])Web.Clone(); w.Lean = (int[])Lean.Clone(); return w; }
    }

    /// <summary>시간은 모두 60분의 1초 단위다.</summary>
    public sealed class HeroStat
    {
        public int Hp, Dash, Guard, Gap, Perfect, Safe, Cd, Will; public double Glare, Speed, Slide, Back, Deep, Ease, Warm, Bold = 1, Sly = 1;
        public bool Firm, Breath, Calm, Last, Shade, Opening, Still, Wide, Chain, Relight;
    }

    public sealed class DepthStat { public int D, More, Elite, Hurt, Soul; public double Hp, Wind; public bool Pair; }

    /// <summary>강화.js를 옮긴 성장 규칙.</summary>
    public static class Rules
    {
        public const int NodeCount = 10, NodeLen = 14, Rank = 3, Stages = 5;
        public static readonly DemonDef[] Demons =
        {
            new DemonDef { Name = "허기", Interval = 2.6, Damage = 1.9, Range = 95, ProcChance = .12, ProcDamage = 3, Every = new[] { 12, 10, 8 } },
            new DemonDef { Name = "탐욕", Interval = 2.2, Damage = .6, Range = 80, Count = 3, ProcChance = .10, ProcDamage = 1.6, Every = new[] { 12, 10, 8 } },
            new DemonDef { Name = "게으름", Interval = 4.0, Damage = 1, Range = 120, ProcChance = .15, ProcDamage = 2, Every = new[] { 16, 14, 12 } },
            new DemonDef { Name = "원한", Interval = 1.9, Damage = 1.2, Range = 80, ProcChance = .25, ProcDamage = 1.2, Every = new[] { 12, 10, 8 } },
            new DemonDef { Name = "외로움", Interval = 3.2, Damage = .7, Range = 210, ProcChance = .12, ProcDamage = 1.1, Every = new[] { 16, 14, 12 } },
            new DemonDef { Name = "공포", Interval = 2.7, Damage = 1.7, Range = 100, ProcChance = .15, ProcDamage = 1.4, Every = new[] { 14, 12, 10 } },
            new DemonDef { Name = "허영", Interval = 2.5, Damage = .9, Range = 85, Count = 2, ProcChance = .10, ProcDamage = 1.5, Every = new[] { 12, 10, 8 } },
            new DemonDef { Name = "슬픔", Interval = 3.6, Damage = 1.2, Range = 110, ProcChance = .15, ProcDamage = 1.8, Every = new[] { 16, 14, 12 } },
            new DemonDef { Name = "질투", Interval = 2.3, Damage = 1.5, Range = 80, ProcChance = .14, ProcDamage = 1.6, Every = new[] { 14, 12, 10 } },
            new DemonDef { Name = "거짓", Interval = 3.4, Damage = 1.7, Range = 110, ProcChance = .20, ProcDamage = 1, Every = new[] { 16, 14, 12 } },
        };
        // 노드 칸이 올려 주는 능력: 0 공격력, 1 범위, 2 속도. 핵심 노드는 Core에 번호가 있다
        static readonly int[] Kind = { 0, 1, -1, 0, 2, 1, -1, 0, 2, -1 };
        static readonly double[] Value = { .25, .20, 0, .25, .15, .20, 0, .15, .10, 0 };
        public static readonly int[] Core = { 0, 0, 1, 0, 0, 0, 2, 0, 0, 3 };

        // 일반 노드 2단계와 3단계에 붙는 발동 조건. 시간은 초 단위다
        public static readonly double[] TimeEvery = { 7, 5 }, LuckChance = { .35, .5 }, DodgeWait = { 3, 2 }, CalmEvery = { 8, 6 }; public const double LuckEvery = 3;
        public static int FxLevel(int rank, int slot) => slot > 6 ? rank : rank >= 3 ? 2 : rank > 0 ? 1 : 0;

        public static DemonStat Demon(int i, int[] ranks, int branch, int kills = 0, double lull = 0, int coins = 0, double still = 0, int streak = 0, int lost = 0)
        {
            var def = Demons[i]; var up = new[] { 1.0, 1.0, 1.0 }; int top = 0; var f = new int[NodeCount];
            for (int k = 0; k < NodeCount; k++)
            {
                int r = k < ranks.Length ? ranks[k] : 0; f[k] = FxLevel(r, k); if (r == 0) continue;
                if (Core[k] > 0) top = Math.Max(top, Core[k]); else up[Kind[k]] += Value[k] * (1 + .6 * (r - 1));
            }
            // 흔들리는 매듭 넷. 한 번에 온전히 엮이면 2, 반만 엮이면 1이다
            double often = 1; for (int k = NodeCount; k < ranks.Length && k < NodeLen; k++) for (int h = 0; h < ranks[k]; h++) { int e = new[] { 0, 1, 2, 3, 1, 0, 3, 2 }[(k - NodeCount) * 2 + h]; if (e == 3) often *= 1.25; else up[e] += e == 2 ? .08 : .10; }
            bool both = top > 2 && ranks[2] > 0 && ranks[6] > 0; int core = ranks[2] > 0 ? ranks[6] > 0 ? 2 : 1 : 0;
            int Is(int d, int b) => i == d ? branch == b ? core : both ? 1 : 0 : 0;
            double dmg = up[0], area = up[1], T = def.Interval / up[2], dot = 1, big = 1; int num = def.Count, q;
            if ((q = Is(0, 0)) > 0) area *= 1 + Math.Min(.6, .08 * q * kills);
            if ((q = Is(0, 1)) > 0) T *= 1 - Math.Min(.5, .04 * q * lull);
            if ((q = Is(1, 0)) > 0) dmg *= 1 + .05 * q * coins;
            if ((q = Is(2, 0)) > 0) area *= 1 + Math.Min(.8, .10 * q * still);
            if ((q = Is(2, 1)) > 0) dot = 1 + q;
            if ((q = Is(4, 0)) > 0) num += q;
            if ((q = Is(4, 1)) > 0) { big = 1 + .35 * q; dmg *= 1 + .8 * q; }
            if ((q = Is(6, 0)) > 0) dmg *= 1 + .04 * q * Math.Min(10, streak);
            if ((q = Is(7, 0)) > 0) dmg *= 1 + .12 * q * Math.Min(5, lost);
            if (i == 1) num += core + f[3]; if (i == 6 || i == 9) num += f[3];
            return new DemonStat
            {
                F = f, G = Enumerable.Range(0, NodeCount).Select(k => Core[k] > 0 || k > 6 || k >= ranks.Length ? 0 : Math.Max(0, ranks[k] - 1)).ToArray(), Tier = core, A = Is(i, 0), B = Is(i, 1), Both = both, Dmg = dmg, Area = area, T = T, Num = num, Dot = dot, Big = big, D = def.Damage * dmg, R = def.Range * area,
                Often = often, P = Math.Min(.6, def.ProcChance * often * new[] { 1, 1.7, 2.5 }[core]), Pd = def.ProcDamage * dmg, Every = f[7] > 0 ? def.Every[f[7] - 1] : 0,
                Calls = both ? 2 : 3, Gamble = Is(1, 1), Revenge = 2 * Is(3, 0), Curse = Is(3, 1), Parry = new[] { 0, 1.6, 3.2, 4, 5 }.Select(v => v * dmg).ToArray(), Show = core > 1
            };
        }

        /// <summary>그물에서 켠 마디에 성향과 이음을 더한다.</summary>
        public static HeroStat Hero(HeroGrowth w)
        {
            var s = Body(w); int a = Lean.Level(w, 0), b = Lean.Level(w, 1), c = Lean.Level(w, 2), d = Lean.Level(w, 3); s.Warm = .08 * a; s.Perfect += (b + 1) / 2; s.Gap -= b; s.Bold = 1 + .05 * c; s.Sly = 1 + .12 * d;
            if (HeroWeb.Bond(w, 0)) s.Safe += 2; if (HeroWeb.Bond(w, 1)) s.Cd -= 6; if (HeroWeb.Bond(w, 2)) s.Hp++; if (HeroWeb.Bond(w, 3)) s.Ease += 2; if (HeroWeb.Bond(w, 5)) s.Deep *= 1.1; return s;
        }
        static HeroStat Body(HeroGrowth w) => new HeroStat
        {
            Hp = 5 + w.Life, Firm = w.Will > 0, Breath = w.Will > 1, Glare = w.Will > 2 ? 1.35 : 1, Calm = w.Will > 3, Ease = w.Will > 4 ? 4 : 0, Last = w.Will > 5,
            Speed = w.Dodge > 0 ? 1.1 : 1, Slide = w.Dodge > 1 ? 1.25 : 1, Shade = w.Dodge > 2, Opening = w.Dodge > 3, Still = w.Dodge > 4,
            Safe = 15 + w.Evade, Cd = 48 - 2 * w.Evade, Dash = 1 + w.Dash, Guard = 12 + w.React,
            Gap = new[] { 36, 34, 31, 28, 26, 24 }[w.React], Perfect = new[] { 6, 6, 7, 7, 8, 8 }[w.React],
            Wide = w.Parry > 0, Back = w.Parry > 1 ? 1.6 : 1, Deep = w.Parry > 2 ? 1.25 : 1, Chain = w.Parry > 3, Relight = w.Parry > 4, Will = 4 * w.Spirit
        };

        public static int DepthOf(int region, int stage) => region * 2 + stage;
        public static DepthStat Depth(int d) => new DepthStat
        {
            D = d, Hp = Math.Pow(1.2, d - 1), More = d > 1 ? 1 : 0, Elite = d > 6 ? 2 : d > 2 ? 1 : 0, Wind = Math.Max(.72, 1 - (d > 3 ? .08 + .03 * (d - 4) : 0)),
            Pair = d > 4, Hurt = d > 8 ? 2 : 1, Soul = (int)Math.Floor(100 * (1 + .3 * (d - 1)) + .5)
        };

        static readonly int[] CoreCost = { 80, 200, 360 }, NodeCost = { 50, 110, 220 }, DeepCost = { 90, 170, 280 }, SkillCost = { 50, 70, 100, 140, 190, 250 };
        static readonly int[] Speech = { 40, 70, 110, 160 };
        static readonly Dictionary<string, int[]> Train = new Dictionary<string, int[]>
        {
            ["React"] = new[] { 40, 70, 110, 160, 220 }, ["Dash"] = new[] { 120, 280 }, ["Evade"] = new[] { 40, 70, 110, 160, 220 },
            ["Life"] = new[] { 50, 80, 120, 170, 230 }, ["Spirit"] = new[] { 40, 70, 110, 160, 220 }, ["Charm"] = Speech, ["Insight"] = Speech, ["Nerve"] = Speech, ["Calm"] = Speech
        };
        public static int DemonCost(int slot, int rank) => Core[slot] > 0 ? CoreCost[Core[slot] - 1] : (slot > 6 ? DeepCost : NodeCost)[rank];
        public static int HeroSkillCost(int j) => SkillCost[j];
        public static int TrainCost(string k, int rank) => Train[k][rank];
        public static int TrainMax(string k) => Train[k].Length;

        // ---------- 정신력과 잠식 ----------
        // 정신력은 화면에 숫자로 드러내지 않는 내부 능력치다. 플레이어에게는 문장으로만 암시한다
        static readonly int[] DemonBase = { 8, 9, 8, 10, 10, 12, 13, 11, 13, 14 }, NodeMind = { 3, 3, 7, 3, 4, 3, 9, 5, 4, 12 };
        public const int CutPersuade = 3, CutPromise = 3, CutDeceive = 5, LoseCorruption = 3, ForcedLoseCorruption = 6, LoseGain = 2, RecoverPerDay = 1, MaxPerDay = 25;
        public static int DemonMind(DemonKind d, int[] ranks, int cut = 0)
        {
            int m = DemonBase[(int)d]; for (int k = 0; k < ranks.Length && k < NodeCount; k++) m += ranks[k] * NodeMind[k]; for (int k = NodeCount; k < ranks.Length; k++) m += 2 * ranks[k];
            return Math.Max(0, m - cut);
        }
        public static int HeroMind(HeroGrowth w, int candles = 0) =>
            12 + 2 * candles + 3 * w.Will + 2 * w.Dodge + 2 * w.Parry + 2 * w.React + 3 * w.Dash + 2 * w.Evade + 2 * w.Life + 4 * w.Spirit + w.Charm + w.Insight + w.Nerve + 2 * w.Calm;
        /// <summary>하루가 지날 때 악마가 억지로 말을 걸 확률. gap = 악마의 정신력 - 주인공의 정신력.</summary>
        public static double CallChance(int gap) => gap > 0 ? Math.Min(.9, .2 + .07 * gap) : 0;
        /// <summary>계약이 길수록 커지는 배율. 첫날 1배에서 천천히 늘고 2배를 넘지 않는다.</summary>
        public static double Bond(int days) => 1 + (Math.Max(1, days) - 1.0) / (Math.Max(1, days) + 9);
        /// <summary>던전에 한 번 다녀올 때 변하는 잠식.</summary>
        public static int Erode(int gap, int days, int ease = 0) =>
            gap > 0 ? Math.Max(1, Math.Min(MaxPerDay, (int)Math.Floor(gap * Bond(days) + .5)) - ease) : -Math.Min(5, (int)Math.Ceiling(-gap / 4.0));
    }
}
