using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    /// <summary>성향. 조각으로는 살 수 없고 던전과 대화에서 한 선택으로만 깊어진다. 0 온정, 1 냉철, 2 대담, 3 교활.</summary>
    public static class Lean
    {
        public static readonly string[] Names = { "온정", "냉철", "대담", "교활" }; static readonly int[] Need = { 4, 10, 18, 28, 40 }; public const int Max = 5;
        public static int Level(int points) => Need.Count(n => points >= n);
        public static int Level(HeroGrowth w, int i) => Level(w.Lean[i]);
        /// <summary>다음 단계까지 얼마나 왔는지. 화면에는 숫자가 아니라 막대로만 보여 준다.</summary>
        public static double Part(int points) { int l = Level(points); if (l >= Max) return 1; int a = l == 0 ? 0 : Need[l - 1]; return (points - a) / (double)(Need[l] - a); }
        public static int Of(string tone) => tone == "이치" ? 1 : tone == "위협" ? 2 : tone == "기만" ? 3 : 0;
        /// <summary>흔들리는 매듭이 온전히 엮일 확률.</summary>
        public static double Luck(HeroGrowth w, int i) => .45 + .09 * Level(w, i);
    }

    /// <summary>그물의 마디 하나. X와 Y는 가운데에서 잰 자리고 바깥 둘레가 1이다.</summary>
    public sealed class Node
    {
        public int Ring, Lean = -1, Need, Slot = -1; public int[] Stats = new int[0]; public double X, Y; public readonly List<int> To = new List<int>();
        public bool Knot => Stats.Length > 1 || Slot >= Rules.NodeCount; /// 선택으로만 켜지는 성향 마디
        public bool Free => Need > 0;
    }

    /// <summary>주인공의 그물. 살 여섯 개와 둘레 다섯 겹, 살 사이를 잇는 매듭으로 이루어진다.</summary>
    public static class HeroWeb
    {
        // 능력치 번호: 0 의지, 1 회피, 2 패링, 3 반응, 4 대시, 5 회피 판정, 6 생명, 7 의지력, 8 카리스마, 9 통찰, 10 담력, 11 평정심
        public static readonly string[] Spokes = { "패링", "회피", "몸", "의지", "말", "배짱" };
        static readonly int[][] Spoke = { new[] { 2, 3, 2, 3, 2 }, new[] { 5, 1, 4, 1, 5 }, new[] { 6, 5, 3, 1, 4 }, new[] { 7, 0, 7, 0, 0 }, new[] { 8, 9, 8, 9, 7 }, new[] { 10, 11, 10, 11, 0 } };
        static readonly int[][] Inner = { new[] { 2, 1 }, new[] { 5, 6 }, new[] { 6, 7 }, new[] { 7, 8 }, new[] { 9, 11 }, new[] { 10, 3 } }, Outer = { new[] { 3, 5 }, new[] { 1, 6 }, new[] { 6, 0 }, new[] { 0, 9 }, new[] { 8, 10 }, new[] { 11, 2 } };
        /// <summary>살과 살 사이 여섯 틈이 따르는 성향.</summary>
        public static readonly int[] Gap = { 3, 3, 0, 0, 1, 2 }; static readonly int[] NeedIn = { 2, 3, 3, 2, 2, 2 }, NeedOut = { 4, 5, 5, 4, 4, 4 };
        public static readonly double[] R = { .24, .43, .62, .81, 1 }; static readonly int[] Cost = { 45, 75, 115, 165, 230 };
        public const int S = 6, K = 5, Singles = S * K, N = Singles + S * 4; public static readonly Node[] All = Make();
        public static int At(int spoke, int ring) => (spoke + S) % S * K + ring; public static int Mid(int gap, int k) => Singles + gap * 4 + k; // k: 0 안쪽 매듭, 1 안쪽 성향, 2 바깥 매듭, 3 바깥 성향
        static Node[] Make()
        {
            var a = new Node[N]; void Link(int i, int j) { a[i].To.Add(j); a[j].To.Add(i); } Node Put(double ang, double r, int ring, int[] s) { double t = (ang / S) * 2 * Math.PI - Math.PI / 2; return new Node { Ring = ring, X = Math.Cos(t) * r, Y = Math.Sin(t) * r, Stats = s }; }
            for (int s = 0; s < S; s++) for (int r = 0; r < K; r++) a[At(s, r)] = Put(s, R[r], r, new[] { Spoke[s][r] });
            for (int g = 0; g < S; g++) { a[Mid(g, 0)] = Put(g + .5, R[1], 1, Inner[g]); a[Mid(g, 1)] = Put(g + .5, R[2], 2, new int[0]); a[Mid(g, 2)] = Put(g + .5, R[3], 3, Outer[g]); a[Mid(g, 3)] = Put(g + .5, R[4], 4, new int[0]); a[Mid(g, 1)].Need = NeedIn[g]; a[Mid(g, 3)].Need = NeedOut[g]; for (int k = 0; k < 4; k++) a[Mid(g, k)].Lean = Gap[g]; }
            for (int s = 0; s < S; s++) for (int r = 0; r < K; r++) { if (r > 0) Link(At(s, r - 1), At(s, r)); if (r == 0) Link(At(s, 0), At(s + 1, 0)); else { Link(At(s, r), Mid(s, r - 1)); Link(Mid(s, r - 1), At(s + 1, r)); } }
            return a;
        }
        public static ref int Stat(HeroGrowth w, int s) { if (s < 3) return ref Hub.Skill(w, s); return ref Hub.Train(w, s - 3); }
        public static int Top(int s) => s == 0 ? 6 : s < 3 ? 5 : Rules.TrainMax(Hub.Trains[s - 3]);
        /// <summary>마디가 켜진 정도. 매듭은 절반만 엮였을 때 1, 온전하면 2다.</summary>
        public static bool Lit(HeroGrowth w, int i) => All[i].Free ? Lean.Level(w, All[i].Lean) >= All[i].Need : w.Web[i] > 0;
        public static bool Full(HeroGrowth w, int i) => All[i].Free ? Lit(w, i) : w.Web[i] >= All[i].Stats.Length;
        /// <summary>켜진 마디와 이어진 마디만 켤 수 있다. 가장 안쪽 둘레는 처음부터 열려 있다.</summary>
        public static bool Open(HeroGrowth w, int i) => !All[i].Free && (All[i].Ring == 0 || w.Web[i] > 0 || All[i].To.Any(j => Lit(w, j)));
        public static int Price(HeroGrowth w, int i)
        {
            var n = All[i]; double c = n.Knot ? n.Ring < 2 ? 110 : 210 : Cost[n.Ring]; if (w.Web[i] > 0) c *= .5; if (n.To.Any(j => All[j].Free && Lit(w, j))) c *= .8; return (int)Math.Round(c / 5) * 5;
        }
        // 이웃한 두 살을 세 겹까지 켜고 그 사이 안쪽 매듭을 온전히 엮으면 이음이 생긴다
        public static readonly string[] BondName = { "빈틈없는 몸놀림", "지치지 않는 다리", "꺾이지 않는 몸", "흔들리지 않는 마음", "막힘없는 말", "물러서지 않는 손" },
            BondText = { "회피하는 동안 공격을 흘려보내는 시간이 0.03초 길어진다.", "회피를 다시 쓸 때까지 걸리는 시간이 0.1초 줄어든다.", "램프 불이 하나 늘어난다.", "던전에서 돌아올 때 오르는 잠식이 2 줄어든다.", "악마와 이야기할 때 말이 더 잘 통한다.", "패링 연계 피해가 10% 늘어난다." };
        public static bool Bond(HeroGrowth w, int g) { if (w.Web[Mid(g, 0)] < 2) return false; for (int r = 0; r < 3; r++) if (w.Web[At(g, r)] == 0 || w.Web[At(g + 1, r)] == 0) return false; return true; }

        /// <summary>그물이 생기기 전의 저장을 옮긴다. 능력치만큼 안쪽부터 켜고, 자리를 못 찾은 만큼은 조각으로 돌려준다.</summary>
        public static int Migrate(HeroGrowth w)
        {
            if (w.Web == null || w.Web.Length != N) w.Web = new int[N]; if (w.Lean == null || w.Lean.Length != 4) w.Lean = new int[4]; var left = new int[12]; for (int s = 0; s < 12; s++) left[s] = Stat(w, s);
            for (int i = 0; i < N; i++) for (int k = 0; k < w.Web[i]; k++) left[All[i].Stats[k]]--; if (left.Sum() == 0 && left.All(v => v == 0)) return 0;
            for (int pass = 0; pass < 2; pass++) for (bool go = true; go;) { go = false; foreach (int i in Enumerable.Range(0, N).OrderBy(i => All[i].Ring)) { var n = All[i]; if (n.Free || w.Web[i] > 0 || pass == 0 && !Open(w, i) || n.Stats.Any(s => left[s] < 1)) continue; foreach (int s in n.Stats) left[s]--; w.Web[i] = n.Stats.Length; go = true; } }
            int back = 0; for (int s = 0; s < 12; s++) { Stat(w, s) -= left[s]; back += Math.Max(0, left[s]) * 80; } return back;
        }
    }

    /// <summary>악마의 그물. 일반 노드 일곱 개의 세 단계가 살이 되고 핵심 노드 셋이 길목을 막는다.</summary>
    public static class DemonWeb
    {
        public static readonly int[] Slots = { 0, 1, 3, 4, 5, 7, 8 }, Cores = { 2, 6, 9 }; public const int Threads = 21, N = 28; static readonly int[] Seat = { 0, 1, 3, 4, 5, 7, 8 }, CoreSeat = { 2, 6, 9 }; public static readonly double[] R = { .38, .68, 1 };
        static readonly int[] KnotSeat = { 0, 3, 4, 7 }, KnotLean = { 2, 3, 1, 0 };
        public static readonly string[] KnotName = { "엉킨 힘줄", "겹친 그림자", "벌어진 틈", "이어진 숨" }; public static readonly string[][] KnotText = { new[] { "공격력 +10%", "범위 +10%" }, new[] { "속도 +8%", "확률로 발동하는 공격이 더 자주 나온다" }, new[] { "범위 +10%", "공격력 +10%" }, new[] { "확률로 발동하는 공격이 더 자주 나온다", "속도 +8%" } };
        public static readonly Node[] All = Make();
        static Node[] Make()
        {
            var a = new Node[N]; void Link(int i, int j) { a[i].To.Add(j); a[j].To.Add(i); } Node Put(double seat, double r, int ring, int slot) { double t = (seat + 1) * Math.PI / 5 - Math.PI / 2; return new Node { Ring = ring, Slot = slot, X = Math.Cos(t) * r, Y = Math.Sin(t) * r }; }
            for (int s = 0; s < 7; s++) for (int r = 0; r < 3; r++) { a[s * 3 + r] = Put(Seat[s], R[r], r, Slots[s]); if (r > 0) Link(s * 3 + r - 1, s * 3 + r); }
            for (int s = 0; s < 6; s++) if (Seat[s + 1] == Seat[s] + 1) for (int r = 0; r < 3; r++) Link(s * 3 + r, s * 3 + 3 + r);
            for (int c = 0; c < 3; c++) { a[Threads + c] = Put(CoreSeat[c], .74, 1, Cores[c]); for (int s = 0; s < 7; s++) if ((Seat[s] + 1) % 10 == CoreSeat[c] || (CoreSeat[c] + 1) % 10 == Seat[s]) for (int r = 0; r < 3; r++) Link(Threads + c, s * 3 + r); }
            for (int k = 0; k < 4; k++) { int i = Threads + 3 + k, s = Array.IndexOf(Seat, KnotSeat[k]); a[i] = Put(KnotSeat[k] + .5, .84, 2, Rules.NodeCount + k); a[i].Lean = KnotLean[k]; for (int r = 1; r < 3; r++) { Link(i, s * 3 + r); Link(i, s * 3 + 3 + r); } }
            return a;
        }
        public static bool Lit(SaveData g, int i) => i < Threads ? g.Threads[i] > 0 : g.Nodes[All[i].Slot] > 0;
        public static bool Full(SaveData g, int i) => i < Threads + 3 ? Lit(g, i) : g.Nodes[All[i].Slot] > 1;
        /// <summary>핵심 노드가 길목이다. 첫 번째를 열어야 가운데 셋이, 두 번째를 열어야 권능과 호응이 열린다.</summary>
        public static bool Gate(SaveData g, int slot) => slot < 3 || slot == 6 || slot == 9 || slot == 10 || (slot < 6 || slot == 11 || slot == 12 ? g.Nodes[2] : g.Nodes[6]) > 0;
        public static bool Open(SaveData g, int i)
        {
            var n = All[i]; var v = g.Nodes; if (n.Slot == 6) return v[2] > 0 && (v[3] > 0 ? 1 : 0) + (v[4] > 0 ? 1 : 0) + (v[5] > 0 ? 1 : 0) > 1; if (n.Slot == 9) return v[7] > 0 && v[8] > 0; if (n.Slot == 2) return v[0] > 0 && v[1] > 0;
            return Gate(g, n.Slot) && (i < Threads && n.Ring == 0 || Lit(g, i) || n.To.Any(j => Lit(g, j)));
        }
        public static int Price(SaveData g, int i) { var n = All[i]; return n.Slot >= Rules.NodeCount ? g.Nodes[n.Slot] > 0 ? 70 : 140 : Rules.DemonCost(n.Slot, i < Threads ? n.Ring : 0); }
        /// <summary>단계만 적힌 저장을 그물로 옮긴다.</summary>
        public static void Migrate(SaveData g)
        {
            if (g.Nodes.Length < Rules.NodeLen) Array.Resize(ref g.Nodes, Rules.NodeLen); if (g.Threads == null || g.Threads.Length != Threads) g.Threads = new int[Threads];
            for (int s = 0; s < 7; s++) { int n = 0; for (int r = 0; r < 3; r++) n += g.Threads[s * 3 + r]; if (n != g.Nodes[Slots[s]]) for (int r = 0; r < 3; r++) g.Threads[s * 3 + r] = r < g.Nodes[Slots[s]] ? 1 : 0; }
        }
    }
}
