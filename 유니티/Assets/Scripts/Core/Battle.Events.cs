using System;
using System.Collections.Generic;
using System.Linq;

namespace Pact
{
    // 던전에서 마주치는 선택. 고르는 동안 전투 시간은 멈추고, 고른 말투에 맞는 성향이 자란다
    public sealed partial class Battle
    {
        /// <summary>마주칠 수 있는 일. 비어 있으면 아무 일도 일어나지 않는다.</summary>
        public EventDef[] Deck = new EventDef[0]; readonly HeroGrowth grow; readonly HashSet<int> met = new HashSet<int>();
        public EventDef Event; public EventPick Picked; public bool Fine; public string Gain = ""; /// 이번 판 동안 커진 악마의 공격력
        public double Boost;
        public event Action OnEvent;
        void Meet()
        {
            if (Deck.Length == 0) return; var q = new Rng(RunSeed * 1.7 + Layer * 31.3 + Lane);
            foreach (var f in Room.Fields) if (f.Kind == RoomKind.Event) { var left = Enumerable.Range(0, Deck.Length).Where(i => !met.Contains(i)).ToList(); if (left.Count == 0) { met.Clear(); left = Enumerable.Range(0, Deck.Length).ToList(); } f.Event = left[(int)(q.Next() * left.Count)]; met.Add(f.Event); }
        }
        void Ask(Field f) { if (f.Event < 0) return; Event = Deck[f.Event]; Picked = null; Gain = ""; InputX = InputZ = 0; P.Mx = P.Mz = P.Vx = P.Vz = 0; OnSound?.Invoke("tell", 1); OnEvent?.Invoke(); }
        public void Choose(int i)
        {
            if (Event == null || Picked != null) return; var o = Picked = Event.o[i]; Fine = o.c <= 0 || rnd.Next() < Math.Min(.95, o.c + .08 * Lean.Level(grow, o.l)); Result.Lean[o.l] += 2; var L = new List<string>();
            foreach (var s in (Fine ? o.e : o.f).Split(',')) { if (s == "") continue; int k = s.IndexOfAny(new[] { '+', '-' }), v = int.Parse(s.Substring(k)); var n = s.Substring(0, k); if (Apply(n, ref v)) L.Add((n == "힘" ? "악마의 공격력" : n) + (v > 0 ? " +" : " −") + Math.Abs(v) + (n == "힘" || n == "잠식" ? "%" : "")); }
            Gain = string.Join(" · ", L); OnSound?.Invoke(Fine ? "heal" : "hurt", .8); OnEvent?.Invoke();
        }
        bool Apply(string n, ref int v)
        {
            switch (n)
            {
                case "램프 불": { int a = P.Hp; P.Hp = Math.Max(1, Math.Min(P.Max, P.Hp + v)); v = P.Hp - a; OnLight?.Invoke(Tone.Danger, .8); return v != 0; }
                case "조각": v = v > 0 ? (int)Math.Round(v * Depth.Soul / 100.0) : -Math.Min(Result.Soul, -v); Result.Soul += v; return v != 0;
                case "잠식": Result.Er += v; return true;
                case "의심": Result.Su += v; return true;
                case "회복약": PotionMax += v; Result.Found += v; return true;
                case "힘": Boost += v / 100.0; OnLight?.Invoke(Tone.Demon, .9); return true;
            }
            throw new ArgumentException(n);
        }
        /// <summary>결과를 읽고 다시 걷는다.</summary>
        public void Leave() { if (Picked == null) return; Event = null; Picked = null; OnEvent?.Invoke(); }
    }
}
