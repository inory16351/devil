using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    /// <summary>저장하는 값. 정신력은 여기서 계산만 하고 화면에는 숫자로 드러내지 않는다.</summary>
    [Serializable] public sealed class SaveData
    {
        public int Day = 1, Soul = 100, Er, Su, Demon, ContractDays = 1, Branch, Tame, Cut, Lie, Candles, Seal = 1, Potion = 1, Progress, Memory = 1, Chats, SaidDay, PromiseDue, TalkCycle = -1, RunHits, Captive = -1, DiveRegion = -1, DiveStage;
        public int[] Nodes = new int[Rules.NodeLen], Threads = new int[DemonWeb.Threads], Opened = { 1, 0, 0, 0 }, Pick = { 1, 1, 1, 1 }; public HeroGrowth Hero = new HeroGrowth();
        public bool Prep, Dead, Saved, Up, Call, Kept, Broke, NewMemory, DemonGrew, HeroGrew, HasRun, RunOk; public string Legacy = "", Log = "", Promise = "";
        public List<string> Lies = new List<string>(), Asked = new List<string>(), Claims = new List<string>(), Known = new List<string>(); // Known: 반응을 알아낸 말
        public SaveData Clone()
        {
            var g = (SaveData)MemberwiseClone(); g.Nodes = (int[])Nodes.Clone(); g.Threads = (int[])Threads.Clone(); g.Opened = (int[])Opened.Clone(); g.Pick = (int[])Pick.Clone(); g.Hero = Hero.Clone(); g.Lies = Lies.ToList(); g.Asked = Asked.ToList(); g.Claims = Claims.ToList(); g.Known = Known.ToList(); return g;
        }
    }

    public sealed class Homecoming { public bool Won; public string Message; public List<string[]> Rows = new List<string[]>(); public int Altar = -1; }

    /// <summary>은신처의 규칙. 웹 시험판(화면_시험/틀.html, 정신력.js)과 같은 식을 쓴다.</summary>
    public sealed class Hub
    {
        public SaveData G; public readonly Words W; readonly Func<double> rnd;
        public Hub(Words w, SaveData g, Func<double> random) { W = w; G = g; rnd = random; G.Soul += HeroWeb.Migrate(G.Hero); DemonWeb.Migrate(G); }
        public DemonWords D => W.demons[G.Demon]; public HeroStat Stat => Rules.Hero(G.Hero);
        static int Cap(int v) => Math.Max(0, Math.Min(100, v)); static int Round(double v) => (int)Math.Floor(v + .5);

        // ---------- 정신력과 잠식 ----------
        public static int Gap(SaveData g) => Rules.DemonMind((DemonKind)g.Demon, g.Nodes, g.Cut + g.Tame) - Rules.HeroMind(g.Hero, g.Candles);
        public int Gap() => Gap(G);
        public static int Night(SaveData g) => Rules.Erode(Gap(g), g.ContractDays, (int)Rules.Hero(g.Hero).Ease);
        /// <summary>0 내가 훨씬 강하다 ~ 3 악마가 더 강하다.</summary>
        public int Level { get { int a = Gap(); return a > 0 ? 3 : a > -4 ? 2 : a > -10 ? 1 : 0; } }
        public static string Stage(int e) => e >= 100 ? "강탈" : e >= 75 ? "위태" : e >= 50 ? "침범" : e >= 25 ? "속삭임" : "평온";
        public int SayLevel => G.Er >= 75 ? 3 : G.Er >= 50 ? 2 : G.Er >= 25 ? 1 : 0;
        public int Evolution => G.Nodes[6] > 0 ? 3 : G.Nodes[2] > 0 ? 2 : G.Nodes[0] > 0 ? 1 : 0;
        /// <summary>악마의 정신력이 더 높아진 순간에는 반드시, 그 뒤로는 귀환할 때 굴린 확률에 따라 악마가 먼저 부른다.</summary>
        public bool Called() { if (G.Dead || G.DiveRegion >= 0 || G.Er >= 100) return false; if (Gap() <= 0) { G.Up = G.Call = false; return false; } return !G.Up || G.Call; }
        void Doubt(int v) => G.Su = Cap(G.Su + (v > 0 && Stat.Calm ? Round(v / 2.0) : v));

        // ---------- 제단 ----------
        public static bool IsCore(int k) => k < Rules.NodeCount && Rules.Core[k] > 0;
        // i는 악마 그물의 마디 번호, k는 노드 번호다
        public bool Open(int i) => DemonWeb.Open(G, i); static bool Core(int i) => i >= DemonWeb.Threads && i < DemonWeb.Threads + 3;
        public int Need(int k) => D.need[Rules.Core[k] - 1]; public int Quest => G.Demon == (int)DemonKind.Lonely ? G.ContractDays : G.Progress; public bool Met(int k) => !IsCore(k) || Quest >= Need(k);
        public bool CanRaise(int i) => Open(i) && Met(DemonWeb.All[i].Slot) && !DemonWeb.Full(G, i) && G.Soul >= DemonWeb.Price(G, i);
        public string Raise(int i, int branch = 0)
        {
            if (!CanRaise(i)) return ""; var n = DemonWeb.All[i]; int k = n.Slot; G.Soul -= DemonWeb.Price(G, i); G.DemonGrew = true; Echo = -1; if (k == 2) G.Branch = branch; string s = "";
            if (i < DemonWeb.Threads) { G.Threads[i] = 1; G.Nodes[k]++; } else if (Core(i)) G.Nodes[k] = 1; else s = Tie(ref G.Nodes[k], n.Lean);
            if (n.Ring > 0 && !Core(i) && rnd() < EchoChance) { var q = n.To.Where(j => j < DemonWeb.Threads && !DemonWeb.Lit(G, j) && Open(j)).ToList(); if (q.Count > 0) { Echo = q[(int)(rnd() * q.Count)]; G.Threads[Echo] = 1; G.Nodes[DemonWeb.All[Echo].Slot]++; s += " " + EchoText; } }
            return (W.demonHint[Level] + " " + D.grow[NodeMind(k) > 5 ? 1 : 0] + " " + s).Trim();
        }
        /// <summary>방금 저절로 따라 켜진 마디. 없으면 -1이다.</summary>
        public int Echo = -1; public const double EchoChance = .15; const string EchoText = "떨림이 옆으로 번져 마디 하나가 저절로 켜졌다.";
        // 매듭은 적어도 반은 엮이고, 나머지 반은 성향이 깊을수록 잘 엮인다
        string Tie(ref int v, int lean) { bool half = v > 0, ok = rnd() < Lean.Luck(G.Hero, lean); if (half) { if (!ok) return "이번에도 나머지 실이 미끄러졌다."; v = 2; return "남은 실까지 엮였다."; } v = ok ? 2 : 1; return ok ? "두 가닥이 한 번에 엮였다." : "한 가닥만 엮였다. 나머지 가닥은 다시 손대야 한다."; }
        static int NodeMind(int k) { var a = new int[Rules.NodeLen]; a[k] = 1; return Rules.DemonMind(DemonKind.Hunger, a) - Rules.DemonMind(DemonKind.Hunger, new int[Rules.NodeCount]); }
        /// <summary>노드를 열기 전에 미리 느끼는 낌새.</summary>
        public string Omen(int i) { int k = DemonWeb.All[i].Slot; var g = G.Clone(); g.Nodes[k]++; return Gap() <= 0 && Gap(g) > 0 ? "여기서 더 키우면 악마가 가만히 있지 않을 것 같다." : NodeMind(k) > 5 ? "이 매듭을 풀면 악마가 전과 달라질 것 같다." : ""; }

        // ---------- 수련과 기술 ----------
        public static readonly string[] Trains = { "React", "Dash", "Evade", "Life", "Spirit", "Charm", "Insight", "Nerve", "Calm" }; public const int BodyTrains = 5;
        public static ref int Train(HeroGrowth w, int i) { switch (i) { case 0: return ref w.React; case 1: return ref w.Dash; case 2: return ref w.Evade; case 3: return ref w.Life; case 4: return ref w.Spirit; case 5: return ref w.Charm; case 6: return ref w.Insight; case 7: return ref w.Nerve; default: return ref w.Calm; } }
        public static ref int Skill(HeroGrowth w, int i) { switch (i) { case 0: return ref w.Will; case 1: return ref w.Dodge; default: return ref w.Parry; } }
        public bool CanWeave(int i) => HeroWeb.Open(G.Hero, i) && !HeroWeb.Full(G.Hero, i) && G.Soul >= HeroWeb.Price(G.Hero, i);
        /// <summary>주인공의 그물에서 마디 하나를 켠다. 매듭은 확률에 따라 반만 엮이기도 하고, 바깥쪽 마디는 이따금 옆 마디까지 켠다.</summary>
        public string Weave(int i)
        {
            if (!CanWeave(i)) return ""; var w = G.Hero; var n = HeroWeb.All[i]; G.Soul -= HeroWeb.Price(w, i); G.HeroGrew = true; Echo = -1; string s = ""; int was = w.Web[i]; var b0 = Enumerable.Range(0, HeroWeb.S).Select(g => HeroWeb.Bond(w, g)).ToArray();
            if (n.Knot) s = Tie(ref w.Web[i], n.Lean); else w.Web[i] = 1; for (int k = was; k < w.Web[i]; k++) HeroWeb.Stat(w, n.Stats[k])++;
            if (n.Ring > 1 && rnd() < EchoChance) { var q = n.To.Where(j => !HeroWeb.All[j].Free && !HeroWeb.All[j].Knot && w.Web[j] == 0).ToList(); if (q.Count > 0) { Echo = q[(int)(rnd() * q.Count)]; w.Web[Echo] = 1; HeroWeb.Stat(w, HeroWeb.All[Echo].Stats[0])++; s += " " + EchoText; } }
            for (int g = 0; g < HeroWeb.S; g++) if (!b0[g] && HeroWeb.Bond(w, g)) s += $" 새 이음: {HeroWeb.BondName[g]}."; return s == "" ? W.heroHint[Level] : s.Trim();
        }
        /// <summary>선택이 쌓여 성향이 깊어진다. 단계가 오른 성향을 적어 돌려준다.</summary>
        public string Sink(int[] d) { var L = new List<string>(); for (int i = 0; i < 4; i++) { int a = Lean.Level(G.Hero, i); G.Hero.Lean[i] += d[i]; int b = Lean.Level(G.Hero, i); if (b > a) L.Add($"{Lean.Names[i]} {b}단계"); } return string.Join(", ", L); }

        // ---------- 하루 ----------
        static readonly string[] RunPromise = { "귀환", "무사", "사냥", "조각" };
        string Settle(bool ok) { G.Promise = ""; if (ok) { G.Kept = true; G.Er = Cap(G.Er - 4); return "약속을 지켰다. 잠식이 4 내려갔다."; } G.Broke = true; G.Su = Cap(G.Su + 12); return "약속을 어겼다. 의심이 12 올랐다."; }
        string Pass()
        {
            var L = new List<string>(); int a = G.Er, gap = Gap(), raw = gap + G.Lie + G.Tame; if (G.Promise != "" && !RunPromise.Contains(G.Promise) && G.Day >= G.PromiseDue) L.Add(Settle(G.Promise == "준비" ? G.Prep : G.SaidDay == G.Day)); int x = Night(G);
            if (G.ContractDays <= 5 && gap <= 0) G.Tame = Math.Min(10, G.Tame + 2); if (gap <= 0 && raw > 0) Doubt(Math.Min(8, (int)Math.Ceiling(raw / 2.0))); G.Er = Cap(G.Er + x);
            if (G.Cut > 0) G.Cut = Math.Max(0, G.Cut - Rules.RecoverPerDay); G.Lie = Math.Min(G.Lie, Math.Max(0, G.Cut)); if (G.Su >= 100) { G.Er = Cap(a + 25); G.Su = G.Tame = 0; G.Cut -= G.Lie; G.Lie = 0; L.Add("거짓말이 들켰다. 잠식이 25 올랐다."); }
            if (G.Captive >= 0) { L.Add($"봉인해 둔 {W.demons[G.Captive].n}의 악마가 달아났다."); G.Captive = -1; }
            G.Day++; G.ContractDays++; G.Call = rnd() < Rules.CallChance(Gap()); G.Prep = false; G.Log = ""; if (Stage(a) != Stage(G.Er)) L.Add($"잠식이 {Stage(G.Er)} 단계로 바뀌었다."); return string.Join(" ", L);
        }
        public void Dive(int region) { G.DiveRegion = region; G.DiveStage = Math.Min(G.Pick[region], G.Opened[region]); }
        /// <summary>던전에서 돌아온다. 새 단계와 새 지역은 이겼을 때만 열린다.</summary>
        public Homecoming Return(RunResult d)
        {
            int i = G.DiveRegion, st = G.DiveStage, e0 = G.Er; G.Er = Cap(G.Er + d.Er); if (d.Su != 0) Doubt(d.Su); G.Potion = Math.Min(3, G.Potion + d.Found); string deep = Sink(d.Lean); var o0 = (int[])G.Opened.Clone(); bool ok = d.Won; G.DiveRegion = -1; G.Soul += d.Soul; G.Potion = Math.Max(0, G.Potion - d.Potions); G.Progress = G.Demon == (int)DemonKind.Greed ? Math.Max(G.Progress, G.Soul) : G.Demon == (int)DemonKind.Vanity ? Math.Max(G.Progress, d.Progress) : G.Progress + d.Progress;
            if (ok) { if (st == G.Opened[i] && st < Rules.Stages) G.Opened[i]++; if (st >= 2 && i < 3 && G.Opened[i + 1] == 0) G.Opened[i + 1] = 1; G.Pick[i] = G.Opened[i]; }
            Doubt(ok ? d.Hits > 8 ? 0 : -5 : 5); bool mem = d.Memory > 0 && ok && G.Memory < 12; if (mem) { G.Memory++; G.NewMemory = true; } G.HasRun = true; G.RunOk = ok; G.RunHits = d.Hits; string pl = "";
            if (RunPromise.Contains(G.Promise)) { var k = G.Promise; pl = Settle(k == "귀환" ? ok : k == "무사" ? ok && d.Hits <= 5 : k == "사냥" ? d.Kills >= 40 : d.Soul >= 100); }
            var opened = string.Join(", ", Enumerable.Range(0, 4).Where(k => G.Opened[k] != o0[k]).Select(k => $"{W.regions[k]} {G.Opened[k]}단계")); var h = new Homecoming { Won = ok, Message = Pass() };
            h.Rows.Add(new[] { "잠식", $"{e0}% → {G.Er}%" }); h.Rows.Add(new[] { "영혼 조각", "+" + d.Soul }); h.Rows.Add(new[] { "처치한 적", d.Kills + "마리" }); h.Rows.Add(new[] { "맞은 횟수", d.Hits + "번" }); h.Rows.Add(new[] { "기억 조각", mem ? "새로 찾았다" : "없음" }); h.Rows.Add(new[] { "새로 열린 곳", opened == "" ? "없음" : opened }); if (deep != "") h.Rows.Add(new[] { "성향", deep }); if (pl != "") h.Rows.Add(new[] { "약속", pl.Split('.')[0] });
            if (ok && d.Altar > 0) h.Altar = Enumerable.Range(0, W.demons.Length).Where(k => k != G.Demon).ElementAt(G.Day * 4 % (W.demons.Length - 1)); return h;
        }

        // ---------- 새 악마 ----------
        /// <summary>지금 악마를 바치고 새 악마와 계약한다.</summary>
        public void Replace(SaveData g, int k)
        {
            g.Legacy = g.Branch > 0 || g.Nodes[2] > 0 ? W.demons[g.Demon].branch[g.Branch] : "평소 공격 강화"; g.Demon = k; g.Promise = ""; g.HasRun = g.Kept = g.Broke = g.Saved = g.Up = g.Call = false; g.Asked.Clear(); g.Claims.Clear(); g.ContractDays = 1;
            g.Nodes = new int[Rules.NodeLen]; g.Threads = new int[DemonWeb.Threads]; g.Branch = g.Tame = g.Cut = g.Lie = g.Progress = g.Su = 0;
        }
        public bool AllCores => G.Nodes[2] > 0 && G.Nodes[6] > 0 && G.Nodes[9] > 0;
        /// <summary>새 악마를 바치고 다음 핵심 노드를 조건 없이 연다.</summary>
        public void Feed(SaveData g) { int q = g.Nodes[2] > 0 ? g.Nodes[6] > 0 ? 9 : 6 : 2; g.Nodes[q] = 1; if (q == 2) g.Branch = 0; }

        // ---------- 대화 ----------
        int Cycle => (G.Day - 1) / 3; public bool CanTalk => G.TalkCycle != Cycle; public int NextTalkDay => Cycle * 3 + 4;
        public List<string> Facts()
        {
            var o = new List<string>(); void A(bool c, string s) { if (c) o.Add(s); } bool r = G.HasRun, ok = r && G.RunOk;
            A(G.Broke, "약속어김"); A(r && !ok, "패배"); A(G.Su >= 50, "의심"); A(G.NewMemory, "기억"); A(ok && G.RunHits >= 5, "상처"); A(G.DemonGrew, "악마강화"); A(G.HeroGrew, "주인공강화"); A(ok && G.RunHits < 2, "완승"); A(G.ContractDays >= 8, "오래"); return o;
        }
        /// <summary>called: 악마가 먼저 부른 대화. 잠식이 100%면 언제나 마지막 대화가 된다.</summary>
        public Talk Begin(bool called) => new Talk(W, D, G, Facts(), called && G.Er < 100, Gap(), Evolution, rnd);
        /// <summary>대화 결과를 적는다. 돌려주는 값은 다음 화면이다.</summary>
        public string Finish(Talk t)
        {
            bool last = t.StartedFinal, own = t.Own; G.Er = t.Er; G.Cut += t.Cut; string deep = Sink(t.Lean); if (deep != "") deep = " 성향이 깊어졌다. " + deep + "."; if (t.Caught) { G.Cut -= G.Lie; G.Lie = 0; G.Tame = 0; } else G.Lie += t.LieCut;
            if (t.Saved || last && !t.Dead) { G.Saved = true; G.Up = Gap() > 0; G.Call = false; } if (own) { G.Up = Gap() > 0; G.Call = false; }
            if (t.Promise != "" && t.Promise != G.Promise) { G.Promise = t.Promise; G.PromiseDue = G.Day + 1; } G.Claims = t.Claims.Select(p => p.Key + "=" + p.Value).ToList(); foreach (var k in t.Learned) if (!G.Known.Contains(k)) G.Known.Add(k); G.Asked.AddRange(t.Used); if (G.Asked.Count > 24) G.Asked.RemoveRange(0, G.Asked.Count - 24);
            G.Kept = G.Broke = G.NewMemory = G.DemonGrew = G.HeroGrew = false; G.Su = Stat.Calm && t.Su > G.Su ? Round((G.Su + t.Su) / 2.0) : t.Su; foreach (var l in t.Lies) G.Lies.Add($"{G.Day}|{D.n}|{l}"); if (G.Lies.Count > 40) G.Lies.RemoveRange(0, G.Lies.Count - 40);
            if (t.Dead) { G.Dead = true; return "끝"; }
            if (last) { G.Saved = true; G.Log = "겨우 몸을 되찾았다. 악마가 다시 사슬 안으로 물러났다." + deep; return "집"; }
            if (own) { G.Prep = false; G.Log = Gap() > 0 ? "아직도 머릿속에서 악마의 목소리가 들린다." : "악마가 사슬 안으로 물러났다. 머릿속이 조용해졌다."; G.Log += deep; return "집"; }
            G.TalkCycle = Cycle; G.Prep = false; G.Log = t.Cut > 2 ? "악마가 말없이 고개를 돌린다. 기세가 한풀 꺾였다." : t.Cut < 0 ? "악마가 웃는다. 내 말이 악마를 더 키운 것 같다." : ""; G.Log = (G.Log + deep).Trim(); return "악마";
        }
    }
}
