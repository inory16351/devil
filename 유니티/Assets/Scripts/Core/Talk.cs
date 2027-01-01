using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum TalkState { Ask, Ready, Retry, Next, End, Final, Dead }

    /// <summary>룰렛으로 악마를 설득하거나 속이는 대화. 선택지마다 관여하는 화술 능력치가 둘 이상이고 성공 확률이 따로 있다.</summary>
    public sealed class Talk
    {
        public const int Slots = 20; static readonly int[] Order = { 0, 10, 5, 15, 2, 12, 7, 17, 4, 14, 9, 18, 1, 11, 6, 16, 3, 13, 8, 19 }; // 칸 0은 대성공, 19는 대실패. 성공 칸은 섞어 놓는다
        public readonly DemonWords D; readonly Words W; readonly Func<double> rnd; readonly List<string> facts, old; readonly int will, grown; readonly HeroGrowth hero; readonly List<string> known; int landed; string last = ""; int flow; readonly bool prep, kept, savedBefore;
        public readonly bool Own, StartedFinal; public bool Final, Odd, Caught, Saved, Dead; public int Turn, Won, Er, Su, Gap, Cut, LieCut; public string Promise, Say = "", Scene = "", Log = "", Next = ""; public int Mood; // 1 물러남, -1 다가옴, -2 덮침
        public readonly Dictionary<string, string> Claims = new Dictionary<string, string>(); public readonly List<string> Lies = new List<string>(), Used = new List<string>();
        public TalkState State; public List<Question> Deck; public List<Answer> Options; public Answer Chosen; public bool[] Win, Grab;

        public Talk(Words w, DemonWords d, SaveData g, List<string> sit, bool own, int gap, int evolution, Func<double> random)
        {
            W = w; D = d; rnd = random; facts = sit; Own = own; Gap = gap; Er = g.Er; Su = g.Su; prep = g.Prep; kept = g.Kept; savedBefore = g.Saved; Promise = g.Promise; hero = g.Hero; grown = evolution; known = g.Known.ToList(); will = Math.Min(3, hero.Will >> 1); Focus = hero.Calm > 2 ? 2 : hero.Calm > 0 ? 1 : 0; old = g.Asked.ToList();
            foreach (var c in g.Claims) { int i = c.IndexOf('='); if (i > 0) Claims[c.Substring(0, i)] = c.Substring(i + 1); } StartedFinal = Er >= 100; Open();
        }
        static int Cap(int v) => Math.Max(0, Math.Min(100, v)); string Any(string[] a) => a[(int)(rnd() * a.Length)];
        List<T> Mix<T>(IEnumerable<T> a) => a.Select(v => (rnd(), v)).ToList().OrderBy(p => p.Item1).Select(p => p.v).ToList();
        /// <summary>남은 다시 돌리기 횟수.</summary>
        public int Focus; public readonly int[] Lean = new int[4]; /// 이번 대화에서 쌓인 성향
        public readonly List<string> Learned = new List<string>(); readonly HashSet<Answer> seen = new HashSet<Answer>();
        public static readonly string[] Stats = { "카리스마", "통찰", "담력", "평정심" };
        public int Level(string stat) => stat == "카리스마" ? hero.Charm : stat == "통찰" ? hero.Insight : stat == "담력" ? hero.Nerve : hero.Calm;
        /// <summary>관여하는 능력치의 평균이 성공 칸으로 바뀐다. 모두 4단계면 6칸이다.</summary>
        int Skill(Answer o) => (int)Math.Floor(o.st.Average(Level) * 1.5 + .5);
        /// <summary>성공 칸 수. 화면에는 보여 주지 않고, 플레이어는 관여하는 능력치 아이콘과 악마의 낌새로 짐작한다.</summary>
        public int Chance(Answer o) => Lim(8 + Skill(o) + will + (prep ? 3 : 0) + (kept ? 2 : 0) + (o.k == D.weak ? 2 : o.k == D.tough ? -2 : 0) - (o.k == "위협" ? 1 : 0) - grown
            - (o.k == "기만" ? Su / 12 : Su / 25) + flow - (o.k == last ? 2 : 0) + Pact.Lean.Level(hero, Pact.Lean.Of(o.k)) / 2 + (HeroWeb.Bond(hero, 4) ? 1 : 0) + (o.v == 2 ? 5 : o.v == 1 ? 1 : -6));
        /// <summary>통찰로 읽었거나 전에 해 본 말이면 악마가 어떻게 받아들일지 미리 느낀다.</summary>
        public string Hint(Answer o) => !seen.Contains(o) ? "" : o.v == 2 ? "이 말에는 흔들릴 것 같다." : o.v == 1 ? "이 말은 흘려들을 것 같다." : "이 말을 하면 화를 낼 것 같다.";
        public int GrabCells => Er >= 100 ? 4 : Er >= 75 ? 3 : Er >= 50 ? 2 : 0;
        int Lim(int v) => Math.Max(2, Math.Min(Slots - Math.Max(2, GrabCells), v)); public int WinCells => Win.Count(b => b);
        void Wheel(int k) { Win = new bool[Slots]; Grab = new bool[Slots]; for (int i = 0; i < k; i++) Win[Order[i]] = true; for (int i = Slots - Math.Max(1, GrabCells); i < Slots; i++) Grab[Order[i]] = true; }

        // 지금 상황에 맞는 질문을 먼저 묻고, 남는 자리는 평소 질문으로 채운다. 이미 물은 질문은 뒤로 미룬다
        List<Question> Draw()
        {
            var B = Mix(D.ask.Where(x => x.s == "")); if (Final) return B.Take(3).ToList(); var X = D.ask.Where(x => x.s != "").ToList();
            if (Own) { var Y = Mix(X.Where(x => x.s == "유혹")); return Y.Where(x => !old.Contains(x.t)).Concat(Y.Where(x => old.Contains(x.t))).Take(3).ToList(); }
            var A = W.sit.Where(p => p.k != "유혹" && facts.Contains(p.k)).Select(p => X.FirstOrDefault(x => x.s == p.k)).Where(x => x != null); var L = A.Where(x => x.s == "약속어김" || !old.Contains(x.Id)).Take(2).Concat(B.Where(x => !old.Contains(x.Id))).ToList();
            foreach (var x in Mix(X.Where(x => x.s != "유혹" && facts.Contains(x.s) && !L.Contains(x))).Concat(B)) if (!L.Contains(x)) L.Add(x); return L.Take(3).ToList();
        }
        void Open()
        {
            Turn = Won = flow = 0; last = ""; Final = Er >= 100; Deck = Draw(); Log = ""; Ask();
            if (Own && !Final) Log = "악마의 기세를 꺾을 때까지 버텨야 한다. 말로 지면 잠식이 오른다."; if (Final) Log = "몸의 감각이 사라진다. 세 번 안에 두 번 설득해야 살아남는다.";
        }
        void Ask()
        {
            State = TalkState.Ask; Chosen = null; Mood = 0; var q = Deck[Turn]; Used.Add(q.Id); Scene = q.s != "" && !Final ? Words.Of(W.sit, q.s) : ""; Say = Final && Turn == 0 ? D.fin : q.t; Options = Mix(q.o.Where(o => !(Final && o.pm != ""))); seen.Clear(); foreach (var o in Options) if (known.Contains(o.t)) seen.Add(o);
            foreach (var o in Mix(Options.Where(o => !seen.Contains(o))).Take(new[] { 0, 1, 1, 2, 3 }[hero.Insight])) seen.Add(o); Win = new bool[Slots]; Grab = new bool[Slots]; // 고르기 전에는 룰렛의 칸을 보여 주지 않는다 Next = "할 말을 고르세요";
        }
        public void Pick(int i)
        {
            if (State != TalkState.Ask) return; var o = Options[i]; Odd = false; if (o.k == "기만") { Lies.Add(o.t); if (!string.IsNullOrEmpty(o.cl)) { var p = o.cl.Split('='); if (Claims.TryGetValue(p[0], out var v)) Odd = v != p[1]; else Claims[p[0]] = p[1]; } }
            Chosen = o; Wheel(Chance(o)); State = TalkState.Ready; last = o.k; Lean[Pact.Lean.Of(o.k)]++; if (!known.Contains(o.t)) known.Add(o.t); Learned.Add(o.t);
            Log = Odd ? "전에 한 거짓말과 어긋난다. 의심이 두 배로 오른다." : o.v == 2 ? "악마가 말을 멈췄다." : o.v == 0 ? "악마의 눈빛이 변했다." : "악마가 가만히 듣고 있다."; Next = "인장 돌리기";
        }
        /// <summary>멈출 칸을 뽑는다. 화면이 다 돌린 뒤에 Land를 부른다.</summary>
        public int Roll() => (int)(rnd() * Slots);
        public void Land(int r)
        {
            landed = r; if (!Win[r] && !Grab[r] && Focus > 0) { State = TalkState.Retry; Mood = -1; Log = "실패. 마음을 가라앉히면 한 번 더 돌릴 수 있다."; Next = "다시 돌린다"; return; } Settle(r);
        }
        /// <summary>평정심으로 실패를 무르고 다시 돌린다.</summary>
        public void Retry() { if (State != TalkState.Retry) return; Focus--; State = TalkState.Ready; Mood = 0; Log = "숨을 고르고 다시 말한다."; Next = "인장 돌리기"; }
        public void Accept() { if (State == TalkState.Retry) Settle(landed); }
        void Settle(int r)
        {
            bool ok = Win[r], hit = Grab[r], lie = Chosen.k == "기만"; flow = ok ? Math.Min(2, Math.Max(0, flow) + 1) : -1; if (ok) Lean[Pact.Lean.Of(Chosen.k)]++; if (Final) { LandFinal(r, ok, hit, lie); return; } int e0 = Er, s0 = Su, a = Chosen.v; bool end = Turn == 2; string m;
            if (hit && GrabCells > 0) { Er = Cap(Er + 10); end = true; m = "잠식 칸에 걸렸다. 악마가 네 입으로 대답했다."; }
            else if (hit) { Er = Cap(Er + 5); if (lie) Su = Cap(Su + (Odd ? 20 : 10)); end = true; m = "대실패. 악마가 대화를 끊었다."; }
            else if (ok) { Won++; int x = r == 0 ? 2 : 1, v = (Chosen.k == "약속" ? Rules.CutPromise : lie ? Rules.CutDeceive : Rules.CutPersuade) * x; Cut += v; Gap -= v; if (lie) LieCut += v; if (!Own) Er = Cap(Er - Ease(x)); if (lie) Su = Cap(Su + (Odd ? 10 : 5)); if (Chosen.pm != "") Promise = Chosen.pm; m = (r == 0 ? "대성공. 효과가 두 배가 된다." : "성공.") + " 악마의 기세가 꺾였다."; }
            else { Er = Cap(Er + (Own ? Rules.ForcedLoseCorruption : Rules.LoseCorruption) + (a == 0 ? 3 : 0) + (Chosen.k == "위협" ? 2 : 0) - hero.Nerve / 2); if (lie) Su = Cap(Su + (Odd ? 20 : 10)); m = "실패."; }
            if (!ok) { Cut -= Rules.LoseGain; Gap += Rules.LoseGain; m += " 악마가 더 가까이 다가왔다."; } if (ok && Chosen.pm != "") m += $" 약속했다. {Words.Of(W.promise, Chosen.pm)}.";
            if (Own && ok && Gap <= 0) { end = true; m += " 악마가 눈을 피하고 사슬 안으로 물러났다."; } if (!Own && end && Won == 3) { Er = Cap(Er - 3); m += " 세 번 모두 설득해 잠식이 3 더 내려갔다."; }
            Mood = ok ? 1 : -1; Say = Odd && !ok ? D.odd : hit || !ok && a == 0 ? Any(D.bad) : ok ? Any(D.best) : Any(D.mid); string g(string n, int x, int y) => x == y ? "" : $" {n} {(y > x ? "+" : "−")}{Math.Abs(y - x)}"; m += g("잠식", e0, Er) + g("의심", s0, Su);
            if (Su >= 100) { m += " 거짓말이 들켰다. 잠식이 25 오른다. 속여서 꺾은 기세도 모두 되돌아온다."; Er = Cap(Er + 25); Su = 0; Cut -= LieCut; Gap += LieCut; LieCut = 0; Caught = true; end = true; }
            Log = m; bool fell = Er >= 100 && savedBefore; if (fell) { Say = D.over; Mood = -2; Dead = true; } State = fell ? TalkState.Dead : Er >= 100 ? TalkState.Final : end ? TalkState.End : TalkState.Next; Next = fell ? "눈을 감는다" : Er >= 100 ? "잠식 100%. 마지막 대화를 시작한다" : end ? "대화를 마친다" : "계속 듣는다";
        }
        // 말이 통했을 때 내려가는 잠식
        int Ease(int x) => (Chosen.k == "기만" || Chosen.k == "위협" ? 6 : Chosen.k == "약속" ? 5 : 4) * x + (hero.Charm > 2 && (Chosen.k == "호소" || Chosen.k == "약속") ? 1 : 0);
        void LandFinal(int r, bool ok, bool hit, bool lie)
        {
            if (ok) Won += r == 0 ? 2 : 1; Su = Cap(Su + (lie ? ok ? 5 : 10 : 0)); Mood = ok ? 1 : -1; bool dead = hit || Won + (2 - Turn) * 2 < 2 || Turn == 2 && Won < 2, live = !dead && Won >= 2; string m = hit ? "잠식 칸에 걸렸다." : ok ? $"성공. {Math.Min(Won, 2)} / 2" : $"실패. {Won} / 2";
            if (live) { Saved = true; Er = 80; Final = false; m += " 몸을 되찾았다. 잠식이 80%로 내려갔다."; Say = D.@out; } else if (dead) { m += " 게임 오버. 악마가 몸을 차지했다."; Say = D.over; Mood = -2; Dead = true; } else Say = Any(ok ? D.best : Chosen.v == 0 ? D.bad : D.mid);
            Log = m; State = live ? TalkState.End : dead ? TalkState.Dead : TalkState.Next; Next = live ? "대화를 마친다" : dead ? "눈을 감는다" : "계속 버틴다";
        }
        /// <summary>다음 질문으로 넘어간다. 대화가 끝났으면 false.</summary>
        public bool Advance() { if (State == TalkState.Next) { Turn++; Log = ""; Ask(); return true; } if (State == TalkState.Final) { Open(); return true; } return !(State == TalkState.End || State == TalkState.Dead); }
    }
}
