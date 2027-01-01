using System;

namespace Pact
{
    // 화면에 나오는 글. 도구/유니티_글_내보내기.js가 웹 시험판에서 읽어 만든다
    [Serializable] public sealed class Answer { public string t, k, pm, cl; public int v; public string[] st; }          // 말, 말투(호소·이치·위협·기만·약속), 약속 이름, 거짓말 주제=주장, 잘 통하는 정도, 관여하는 능력치(둘 이상)
    [Serializable] public sealed class Question { public string s, t; public Answer[] o; public string Id => s == "유혹" || s == "" ? t : s; }
    [Serializable] public sealed class Pair { public string k, t; }
    [Serializable] public sealed class Topic { public string k; public string[] n, t; }
    [Serializable] public sealed class DemonWords
    {
        public string n, color, prep, weak, tough, hint, call, fin, @out, over, odd; public string[] branch, quest, name, text, branchText, say, grow, best, mid, bad; public int[] need; public Question[] ask;
        public string Name(int node, int branch) => name[branch * Rules.NodeCount + node];
        public string Text(int node, int rank, int branch) => text[(branch * Rules.NodeCount + node) * Rules.Rank + Math.Max(1, rank) - 1];
    }
    /// <summary>던전에서 마주치는 일. l은 성향 번호, c는 성공 확률(0이면 반드시 된다), e와 f는 성공과 실패의 결과, r과 x는 그때 나오는 글이다.</summary>
    [Serializable] public sealed class EventPick { public string t, e, r, f, x; public int l; public double c; }
    [Serializable] public sealed class EventDef { public string n, p, s; public EventPick[] o; }
    [Serializable] public sealed class Words
    {
        public DemonWords[] demons; public string[] nodes, regions, rules, demonHint, heroHint, look, rest; public Topic[] skills, trains; public Pair[] sit, promise, lean; public EventDef[] events;
        public static string Of(Pair[] a, string k) { foreach (var p in a) if (p.k == k) return p.t; return ""; }
    }
}
