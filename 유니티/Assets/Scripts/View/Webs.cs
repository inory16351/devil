using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Pact
{
    /// <summary>마디를 잇는 실. 안쪽으로 살짝 처져서 거미줄처럼 보인다.</summary>
    public sealed class Threads : Shape
    {
        public Node[] All; public Func<int, bool> Lit; public float RX, RY; public List<Vector2[]> Cells = new List<Vector2[]>(); public Color On = Color.red;
        static readonly Color Dry = Art.Hex("#b59f78"), Near = Art.Hex("#8b6a4c");
        Vector2 At(Node n) => P((float)n.X * RX, (float)n.Y * RY);
        void Strand(Vector2 a, Vector2 b, float w, Color c, float sag) { var m = (a + b) / 2 * sag; var p = a; for (int i = 1; i <= 8; i++) { float t = i / 8f; var q = a * (1 - t) * (1 - t) + m * 2 * t * (1 - t) + b * t * t; Line(p, q, w, c); p = q; } }
        protected override void Paint()
        {
            if (All == null) return; foreach (var q in Cells) Poly(new Color(On.r, On.g, On.b, .16f), q.Select(v => P(v.x * RX, v.y * RY)).ToArray());
            for (int pass = 0; pass < 2; pass++) for (int i = 0; i < All.Length; i++) { var a = All[i]; if (a.Ring == 0) { bool l = Lit(i); if (l == (pass == 1)) Strand(Vector2.zero, At(a), l ? 3.4f : 1.6f, l ? On : Near, 1); } foreach (int j in a.To) if (j > i) { bool x = Lit(i), y = Lit(j), both = x && y; if (both != (pass == 1)) continue; var b = All[j]; double side = Math.Abs(a.X * b.Y - a.Y * b.X); Strand(At(a), At(b), both ? 3.4f : x || y ? 2 : 1.3f, both ? On : x || y ? Near : Dry, side > .01 ? .9f : 1); } }
        }
    }

    // 그물로 된 두 화면. 계약 제단은 악마를, 촛불 못은 주인공을 키운다
    public sealed partial class Screens
    {
        static readonly string[] StatIcon = { "will", "dodge", "parry", "react", "dash", "evade", "life", "spirit", "charm", "insight", "nerve", "calm" }; static readonly string[] SlotIcon = { "force", "area", "", "force", "haste", "area", "", "force", "haste", "" }; static readonly string[][] KnotIcon = { new[] { "force", "area" }, new[] { "haste", "often" }, new[] { "area", "force" }, new[] { "often", "haste" } };
        static readonly Color Off = Art.Hex("#7d6f5c"), Pale = Art.Hex("#fff0dc"); int thread;
        /// <summary>마디 하나. 봉랍이면 켜진 것, 뼈 고리면 켤 수 있는 것, 쇠고리면 아직 닿지 않은 것이다. 검은 구슬은 성향이 켜 주는 마디다.</summary>
        Button Dot(Transform p, int i, Vector2 o, float s, bool lit, bool full, bool open, bool lean, bool sel, string[] icons, Action pick)
        {
            float x = o.x - s / 2, y = o.y - s / 2; if (sel || i == Hub.Echo) { var g = Ui.Fill(p, x - 6, y - 6, s + 12, s + 12, sel ? Art.Hex("#e0a030") : Art.Hex("#d8582e")); g.sprite = Circle(); }
            var b = Ui.Button(p, "", x, y, s, s, Ui.Look.Plain, () => pick()); b.name = "마디" + i; var im = b.GetComponent<Image>(); var cb = b.colors; cb.normalColor = cb.disabledColor = Color.white; cb.highlightedColor = cb.selectedColor = new Color(1, .86f, .6f); cb.pressedColor = Ui.Gold; b.colors = cb;
            if (lean) { im.sprite = Circle(); im.color = lit ? Art.Hex("#2a1a1c") : Art.Hex("#9c8a6c"); } else { im.sprite = Art.Pic(full ? "ui_node_on" : open ? "ui_node" : "ui_node_lock"); if (!full) Ui.Fill(b.transform, s * .15f, s * .15f, s * .7f, s * .7f, lit ? Art.Hex("#d98c7a") : open ? Art.Hex("#f6e6c6") : Art.Hex("#b3a486")).sprite = Circle(); }
            Color c = lean ? lit ? Ui.Gold : Art.Hex("#d9c8a4") : full ? Pale : lit ? Ui.Red : open ? Ui.Ink : Off; int n = icons.Length; for (int k = 0; k < n; k++) { float w = n > 1 ? s * .36f : s * .5f; Ui.Pic(b.transform, icons[k], s / 2 + (k - n / 2f) * w, s / 2 - w / 2, w, w, full || !lit || k == 0 || lean ? c : Off); } return b;
        }
        Threads Lay(Transform p, Vector2 o, float rx, float ry, Node[] all, Func<int, bool> lit) { var t = Shape.New<Threads>(p, o.x, o.y, 0, 0); t.RX = rx; t.RY = ry; t.All = all; t.Lit = lit; t.On = Ui.Red; return t; }
        /// <summary>성향 넷. 얼마나 쌓였는지는 막대로만 보여 준다.</summary>
        void Leans(Transform p, float x, float y, float w, bool two = false)
        {
            for (int i = 0; i < 4; i++) { float cw = two ? w / 2 - 8 : w, cx = x + (two ? i % 2 * (w / 2 + 8) : 0), cy = y + (two ? i / 2 : i) * 30; int l = Lean.Level(G.Hero, i); Ui.Pic(p, "ui_lean_" + i, cx, cy, 20, 20, l > 0 ? Ui.Red : Off); Ui.Text(p, Lean.Names[i], cx + 27, cy + 1, 40, 15, Ui.Ink, true); float bx = cx + 64, bw = cw - 64; for (int k = 0; k < Lean.Max; k++) { float s = bw / Lean.Max, f = k < l ? 1 : k == l ? (float)Lean.Part(G.Hero.Lean[i]) : 0; Ui.Fill(p, bx + k * s, cy + 7, s - 3, 7, Art.Hex("#cdb88f")); if (f > 0) Ui.Fill(p, bx + k * s, cy + 7, (s - 3) * f, 7, k < l ? Ui.Red : Art.Hex("#b9735c")); } }
        }
        string LuckText(int lean) { int l = Lean.Level(G.Hero, lean); return $"{Lean.Names[lean]} 성향이 깊을수록 두 가닥이 한 번에 엮이기 쉽다. " + (l > 3 ? "지금은 무리 없이 엮일 것 같다." : l > 1 ? "지금은 엮어 볼 만할 것 같다." : "지금은 손끝이 서툴다."); }
        void LeanText(Column c, int lean, int need, bool lit) { c.Head(Lean.Names[lean] + " 마디"); c.Small(lit ? "켜져 있다. 이어진 마디를 열어 주고 필요한 조각을 줄여 준다." : $"{Lean.Names[lean]} 성향이 {need}단계가 되면 저절로 켜진다. 조각으로는 켤 수 없고, 던전과 대화에서 한 선택으로만 성향이 깊어진다.", 10); c.Add(W.lean[lean].t, 15); }

        void Altar()
        {
            Plain(); Bar(); back = "집"; Ui.Pic(root, "seal_" + G.Demon, 50, 130, 250, 243, new Color(1, 1, 1, .8f)); Ui.Stand(root, Pic(), 175, 620, 250, 400); Ui.Text(root, "계약 제단", 50, 88, 260, 34, Ui.Bone, true); var p = Ui.Paper(root, 326, 86, 914, 552); var o = new Vector2(316, 268); float rx = 258, ry = 200; Lay(p, o, rx, ry, DemonWeb.All, i => DemonWeb.Lit(G, i));
            Ui.Pic(p, "seal_" + G.Demon, o.x - 36, o.y - 35, 72, 70); string Name(int k) => k == 2 && G.Nodes[2] == 0 ? D.branch[0] + " 또는 " + D.branch[1] : k >= Rules.NodeCount ? DemonWeb.KnotName[k - Rules.NodeCount] : D.Name(k, G.Branch); int T = DemonWeb.Threads;
            for (int k = 0; k < DemonWeb.N; k++)
            {
                int q = k; var n = DemonWeb.All[k]; bool core = k >= T && k < T + 3, lit = DemonWeb.Lit(G, k), open = Hub.Open(k) && Hub.Met(n.Slot); var at = o + new Vector2((float)n.X * rx, (float)n.Y * ry); float s = core ? 60 : n.Knot ? 42 : 34; var icons = core ? new string[0] : n.Knot ? KnotIcon[n.Slot - Rules.NodeCount].Select(v => "ui_stat_" + v).ToArray() : new[] { "ui_stat_" + SlotIcon[n.Slot] };
                var b = Dot(p, k, at, s, lit, DemonWeb.Full(G, k), open, false, k == node, icons, () => { node = q; hint = ""; Hub.Echo = -1; Again("마디" + q); }); if (k == node) first = b; if (core) Ui.Pic(b.transform, "seal_" + G.Demon, s * .2f, s * .21f, s * .6f, s * .58f, new Color(1, 1, 1, lit ? 1 : open ? .8f : .35f));
                if (core || k < T && n.Ring == 2) { float ty = n.Y < -.6 && !core ? at.y - s / 2 - 19 : at.y + s / 2 + 2; var lb = Ui.Text(p, core && k == T && !lit ? "첫 번째 핵심" : Name(n.Slot), Mathf.Clamp(at.x - 60, 20, 520), ty, 120, 13, Ui.Ink, DemonWeb.All[node].Slot == n.Slot, TextAnchor.UpperCenter); lb.gameObject.AddComponent<Outline>().effectColor = Art.Hex("#f0dcb8"); }
            }
            Ui.Text(p, "유산: " + (G.Legacy != "" ? G.Legacy : "아직 없다"), 40, 508, 260, 14, Ui.Brown); var c = new Column(p, 622, 32, 254); var m = DemonWeb.All[node]; int i = m.Slot, r = G.Nodes[i]; bool full = DemonWeb.Full(G, node), can = Hub.CanRaise(node), knot = i >= Rules.NodeCount; int cost = DemonWeb.Price(G, node); c.Head(Name(i));
            if (knot) { var t = DemonWeb.KnotText[i - Rules.NodeCount]; for (int k = 0; k < 2; k++) c.Add((k < r ? "● " : "○ ") + t[k], 16, k < r ? Ui.Red : Ui.Ink, false, 4); if (!full) c.Small(LuckText(m.Lean)); }
            else if (i == 2 && r == 0) for (int b = 0; b < 2; b++) c.Add($"{D.branch[b]}: {D.branchText[b]}.", 15, null, false, 4);
            else if (Hub.IsCore(i)) c.Add(D.Text(i, 1, G.Branch) + ".", 15);
            else { c.Small($"{r} / {Rules.Rank}단계", 4); if (r > 0) c.Add(D.Text(i, r, G.Branch) + ".", 15); if (!full) { var tx = D.Text(i, r + 1, G.Branch); c.Add((r > 0 ? "다음: " + tx.Substring(tx.IndexOf(". ") + 2) : tx) + ".", 15, r > 0 ? (Color?)Ui.Green : null); } }
            string why = full ? "이미 켜져 있다." : !DemonWeb.Gate(G, i) ? (i > 6 && i < 9 || i == 13 ? "두 번째" : "첫 번째") + " 핵심 노드를 먼저 열어야 한다." : !Hub.Open(node) ? i == 9 ? "권능과 호응을 모두 켜야 한다." : i == 6 ? "가운데 세 갈래 중 둘을 켜야 한다." : i == 2 ? "앞의 두 갈래를 모두 켜야 한다." : "이어진 마디를 먼저 켜야 한다." : !Hub.Met(i) ? $"조건: {D.quest[Rules.Core[i] - 1]} ({Mathf.Min(Hub.Quest, Hub.Need(i))} / {Hub.Need(i)})" : G.Soul < cost ? $"영혼 조각 {cost}개가 필요하다." : "";
            if (!full) { Preview(c, g => g.Nodes[i]++); string om = Hub.Open(node) && Hub.Met(i) ? Hub.Omen(node) : ""; if (om != "" && why == "") c.Small(om); } if (why != "") c.Small(why); if (hint != "") c.Add(hint, 14, Ui.Brown);
            float by = 372; c.Y = Mathf.Max(c.Y, i == 2 && r == 0 ? 302 : 340); if (!full) { if (i == 2) for (int b = 0; b < 2; b++) { int q = b; c.Button($"{D.branch[b]} 열기 · {cost}", Ui.Look.Red, () => Raise(q), can, 44, 4, 17); } else c.Button($"{(knot ? r > 0 ? "마저 엮기" : "엮기" : "켜기")} · 조각 {cost}", Ui.Look.Red, () => Raise(0), can, 46).name = "올리기"; }
            c.Y = Mathf.Max(c.Y, by + 22); c.Rule(8); Leans(p, c.X, c.Y, c.W); if (G.Captive >= 0) Ui.Button(root, "봉인한 악마 보기", 200, 650, 190, 48, Ui.Look.Dark, () => { newDemon = G.Captive; Show("새악마"); });
        }
        void Raise(int branch) { hint = Hub.Raise(node, branch); sound.Play("call", .7f); Again("올리기"); }

        void Train()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "촛불 못", 40, 92, 170, 34, Ui.Bone, true); Ui.Stand(root, "hero", 112, 620, 145, 420); var p = Ui.Paper(root, 206, 86, 1034, 552); var o = new Vector2(338, 274); float rx = 276, ry = 206; var w = G.Hero; var th = Lay(p, o, rx, ry, HeroWeb.All, i => HeroWeb.Lit(w, i));
            Vector2 V(int i) => new Vector2((float)HeroWeb.All[i].X, (float)HeroWeb.All[i].Y); for (int g = 0; g < HeroWeb.S; g++) if (HeroWeb.Bond(w, g)) th.Cells.Add(new[] { Vector2.zero, V(HeroWeb.At(g, 2)), V(HeroWeb.Mid(g, 1)) * .93f, V(HeroWeb.At(g + 1, 2)) }); Ui.Pic(p, "ui_stat_life", o.x - 17, o.y - 17, 34, 34, Ui.Red);
            string Icon(int s) => "ui_stat_" + StatIcon[s];
            for (int k = 0; k < HeroWeb.N; k++) { int q = k; var n = HeroWeb.All[k]; var b = Dot(p, k, o + new Vector2((float)n.X * rx, (float)n.Y * ry), n.Free ? 28 : n.Knot ? 38 : 33, HeroWeb.Lit(w, k), HeroWeb.Full(w, k), HeroWeb.Open(w, k), n.Free, k == thread, n.Free ? new[] { "ui_lean_" + n.Lean } : n.Stats.Select(Icon).ToArray(), () => { thread = q; hint = ""; Hub.Echo = -1; Again("마디" + q); }); if (k == thread) first = b; }
            for (int s = 0; s < HeroWeb.S; s++) { var n = HeroWeb.All[HeroWeb.At(s, 4)]; float x = o.x + (float)n.X * rx, y = o.y + (float)n.Y * ry; Ui.Text(p, HeroWeb.Spokes[s], x - 40, n.Y < 0 ? y - 37 : y + 18, 80, 15, Ui.Ink, true, TextAnchor.UpperCenter); }
            var c = new Column(p, 672, 32, 322); var m = HeroWeb.All[thread]; bool lit = HeroWeb.Lit(w, thread), full = HeroWeb.Full(w, thread);
            void Stat(int s, bool has) // 지금 단계와 다음 단계
            {
                int r = HeroWeb.Stat(w, s), top = HeroWeb.Top(s); string nm = s < 3 ? W.skills[s].k : W.trains[s - 3].n[0]; Ui.Pic(p, Icon(s), c.X, c.Y, 22, 22, has ? Ui.Red : Ui.Brown); Ui.Text(p, nm, c.X + 30, c.Y, 150, 18, Ui.Ink, true); Ui.Text(p, Dots(r, top), c.X + 180, c.Y + 2, c.W - 180, 14, Ui.Red, false, TextAnchor.UpperRight); c.Y += 29;
                if (s < 3) { var sk = W.skills[s]; if (has) { if (r > 0) c.Add($"{sk.n[r - 1]}. {sk.t[r - 1]}", 15, null, false, 8); } else if (r < top) c.Add($"{sk.n[r]}. {sk.t[r]}", 15, Ui.Green, false, 8); } else { var t = W.trains[s - 3].t; c.Add(t[r], 15, null, false, 3); if (!has && r < top) c.Add("다음: " + t[r + 1], 15, Ui.Green, false, 8); else c.Y += 5; }
            }
            if (m.Free) LeanText(c, m.Lean, m.Need, lit);
            else
            {
                for (int k = 0; k < m.Stats.Length; k++) Stat(m.Stats[k], w.Web[thread] > k); if (m.Knot && !full) c.Small(LuckText(m.Lean)); if (m.Knot && m.Ring == 1) { int g = (thread - HeroWeb.Singles) / 4; c.Rule(5); c.Small($"이음 · {HeroWeb.BondName[g]}", 2); c.Add(HeroWeb.BondText[g], 15, HeroWeb.Bond(w, g) ? (Color?)Ui.Red : null, false, 2); if (!HeroWeb.Bond(w, g)) c.Small("양옆 두 갈래를 세 겹까지 켜고 이 매듭을 온전히 엮으면 생긴다."); }
                int cost = HeroWeb.Price(w, thread); bool open = HeroWeb.Open(w, thread); if (full) c.Small("이미 켜져 있다."); else { if (!open) c.Small("이어진 마디를 먼저 켜야 한다."); c.Y = Mathf.Max(c.Y, 300); var b = c.Button($"{(m.Knot ? lit ? "마저 엮기" : "엮기" : "켜기")} · 조각 {cost}", Ui.Look.Red, () => { hint = Hub.Weave(thread); sound.Play("good", .5f); Again("켜기"); }, Hub.CanWeave(thread), 46); b.name = "켜기"; }
            }
            if (hint != "") c.Add(hint, 14, Ui.Brown); c.Y = Mathf.Max(c.Y, 388); c.Rule(8); Leans(p, c.X, c.Y, c.W);
        }
    }
}
