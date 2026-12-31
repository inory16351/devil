using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    public enum TalkState { Ask, Ready, Next, End, Final, Dead }

    /// <summary>룰렛으로 악마를 설득하거나 속이는 대화. 웹 시험판(설득_시험/틀.html)과 같은 규칙이다.</summary>
    public sealed class Talk
    {
        public const int Slots = 20; static readonly int[] Order = { 0, 10, 5, 15, 2, 12, 7, 17, 4, 14, 9, 18, 1, 11, 6, 16, 3, 13, 8, 19 }; // 칸 0은 대성공, 19는 대실패. 성공 칸은 섞어 놓는다
        public readonly DemonWords D; readonly Words W; readonly Func<double> rnd; readonly List<string> facts, old; readonly int will; readonly bool prep, kept, savedBefore;
        public readonly bool Own, StartedFinal; public bool Final, Odd, Caught, Saved, Dead; public int Turn, Won, Er, Su, Gap, Cut, LieCut; public string Promise, Say = "", Scene = "", Log = "", Next = ""; public int Mood; // 1 물러남, -1 다가옴, -2 덮침
        public readonly Dictionary<string, string> Claims = new Dictionary<string, string>(); public readonly List<string> Lies = new List<string>(), Used = new List<string>();
        public TalkState State; public List<Question> Deck; public List<Answer> Options; public Answer Chosen; public bool[] Win, Grab;

        public Talk(Words w, DemonWords d, SaveData g, List<string> sit, bool own, int gap, Func<double> random)
        {
            W = w; D = d; rnd = random; facts = sit; Own = own; Gap = gap; Er = g.Er; Su = g.Su; prep = g.Prep; kept = g.Kept; savedBefore = g.Saved; Promise = g.Promise; will = Math.Min(3, g.Hero.Will >> 1) + g.Hero.Talk; old = g.Asked.ToList();
            foreach (var c in g.Claims) { int i = c.IndexOf('='); if (i > 0) Claims[c.Substring(0, i)] = c.Substring(i + 1); } StartedFinal = Er >= 100; Open();
        }
        static int Cap(int v) => Math.Max(0, Math.Min(100, v)); string Any(string[] a) => a[(int)(rnd() * a.Length)];
        List<T> Mix<T>(IEnumerable<T> a) => a.Select(v => (rnd(), v)).ToList().OrderBy(p => p.Item1).Select(p => p.v).ToList();
        int Base => 10 + will + (prep ? 3 : 0) + (kept ? 2 : 0) - Su / 25; public int GrabCells => Er >= 100 ? 4 : Er >= 75 ? 3 : Er >= 50 ? 2 : 0;
        int Lim(int v) => Math.Max(2, Math.Min(Slots - Math.Max(2, GrabCells), v)); int Cells(int a) => Lim(Base + (a == 2 ? 5 : a == 1 ? 1 : -6)); public int WinCells => Win.Count(b => b);
        void Wheel(int k) { Win = new bool[Slots]; Grab = new bool[Slots]; for (int i = 0; i < k; i++) Win[Order[i]] = true; for (int i = Slots - Math.Max(1, GrabCells); i < Slots; i++) Grab[Order[i]] = true; }

        // 지금 상황에 맞는 질문을 먼저 묻고, 남는 자리는 평소 질문으로 채운다. 이미 물은 질문은 뒤로 미룬다
        List<Question> Draw()
        {
            var B = Mix(D.ask.Where(x => x.s == "")); if (Final) return B.Take(3).ToList(); var X = D.ask.Where(x => x.s != "").ToList();
            if (Own) { var Y = Mix(X.Where(x => x.s == "유혹")); return Y.Where(x => !old.Contains(x.t)).Concat(Y.Where(x => old.Contains(x.t))).Take(3).ToList(); }
            var A = W.sit.Where(p => p.k != "유혹" && facts.Contains(p.k)).Select(p => X.First(x => x.s == p.k)); var L = A.Where(x => x.s == "약속어김" || !old.Contains(x.Id)).Take(2).Concat(B.Where(x => !old.Contains(x.Id))).ToList();
            foreach (var x in Mix(X.Where(x => x.s != "유혹" && facts.Contains(x.s) && !L.Contains(x))).Concat(B)) if (!L.Contains(x)) L.Add(x); return L.Take(3).ToList();
        }
        void Open()
        {
            Turn = Won = 0; Final = Er >= 100; Deck = Draw(); Log = ""; Ask();
            if (Own && !Final) Log = "악마의 기세를 꺾을 때까지 버텨야 한다. 말로 지면 잠식이 오른다."; if (Final) Log = "몸의 감각이 사라진다. 세 번 안에 두 번 설득해야 살아남는다.";
        }
        void Ask()
        {
            State = TalkState.Ask; Chosen = null; Mood = 0; var q = Deck[Turn]; Used.Add(q.Id); Scene = q.s != "" && !Final ? Words.Of(W.sit, q.s) : ""; Say = Final && Turn == 0 ? D.fin : q.t; Wheel(Lim(Base)); Options = Mix(q.o.Where(o => !(Final && o.pm != ""))); Next = "할 말을 고르세요";
        }
        public void Pick(int i)
        {
            if (State != TalkState.Ask) return; var o = Options[i]; Odd = false; if (o.k == "기만") { Lies.Add(o.t); if (!string.IsNullOrEmpty(o.cl)) { var p = o.cl.Split('='); if (Claims.TryGetValue(p[0], out var v)) Odd = v != p[1]; else Claims[p[0]] = p[1]; } }
            State = TalkState.Ready; Chosen = o; int k = Cells(o.v), e = k - Base; Wheel(k); Log = Odd ? "전에 한 거짓말과 어긋난다. 의심이 두 배로 오른다." : e > 2 ? $"악마가 말을 멈췄다. 성공 칸이 {e}개 늘었다." : e < 0 ? $"악마의 눈빛이 변했다. 성공 칸이 {-e}개 줄었다." : "악마가 가만히 듣고 있다."; Next = "인장 돌리기";
        }
        /// <summary>멈출 칸을 뽑는다. 화면이 다 돌린 뒤에 Land를 부른다.</summary>
        public int Roll() => (int)(rnd() * Slots);
        public void Land(int r)
        {
            bool ok = Win[r], hit = Grab[r], lie = Chosen.k == "기만"; if (Final) { LandFinal(r, ok, hit, lie); return; } int e0 = Er, s0 = Su, a = Chosen.v; bool end = Turn == 2; string m;
            if (hit && GrabCells > 0) { Er = Cap(Er + 10); end = true; m = "잠식 칸에 걸렸다. 악마가 네 입으로 대답했다."; }
            else if (hit) { Er = Cap(Er + 5); if (lie) Su = Cap(Su + (Odd ? 20 : 10)); end = true; m = "대실패. 악마가 대화를 끊었다."; }
            else if (ok) { Won++; int x = r == 0 ? 2 : 1, v = (Chosen.k == "약속" ? Rules.CutPromise : lie ? Rules.CutDeceive : Rules.CutPersuade) * x; Cut += v; Gap -= v; if (lie) LieCut += v; if (!Own) Er = Cap(Er - (lie ? 6 : Chosen.k == "약속" ? 5 : 4) * x); if (lie) Su = Cap(Su + (Odd ? 10 : 5)); if (Chosen.pm != "") Promise = Chosen.pm; m = (r == 0 ? "대성공. 효과가 두 배가 된다." : "성공.") + " 악마의 기세가 꺾였다."; }
            else { Er = Cap(Er + (Own ? Rules.ForcedLoseCorruption : Rules.LoseCorruption) + (a == 0 ? 3 : 0)); if (lie) Su = Cap(Su + (Odd ? 20 : 10)); m = "실패."; }
            if (!ok) { Cut -= Rules.LoseGain; Gap += Rules.LoseGain; m += " 악마가 더 가까이 다가왔다."; } if (ok && Chosen.pm != "") m += $" 약속했다. {Words.Of(W.promise, Chosen.pm)}.";
            if (Own && ok && Gap <= 0) { end = true; m += " 악마가 눈을 피하고 사슬 안으로 물러났다."; } if (!Own && end && Won == 3) { Er = Cap(Er - 3); m += " 세 번 모두 설득해 잠식이 3 더 내려갔다."; }
            Mood = ok ? 1 : -1; Say = Odd && !ok ? D.odd : hit || !ok && a == 0 ? Any(D.bad) : ok ? Any(D.best) : Any(D.mid); string g(string n, int x, int y) => x == y ? "" : $" {n} {(y > x ? "+" : "−")}{Math.Abs(y - x)}"; m += g("잠식", e0, Er) + g("의심", s0, Su);
            if (Su >= 100) { m += " 거짓말이 들켰다. 잠식이 25 오른다. 속여서 꺾은 기세도 모두 되돌아온다."; Er = Cap(Er + 25); Su = 0; Cut -= LieCut; Gap += LieCut; LieCut = 0; Caught = true; end = true; }
            Log = m; bool fell = Er >= 100 && savedBefore; if (fell) { Say = D.over; Mood = -2; Dead = true; } State = fell ? TalkState.Dead : Er >= 100 ? TalkState.Final : end ? TalkState.End : TalkState.Next; Next = fell ? "눈을 감는다" : Er >= 100 ? "잠식 100%. 마지막 대화를 시작한다" : end ? "대화를 마친다" : "계속 듣는다";
        }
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
