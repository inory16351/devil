using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pact
{
    /// <summary>전투 밖의 화면. 은신처를 걸어 다니다가 물건을 들여다보면 그 화면이 열린다.</summary>
    public sealed class Screens
    {
        const string Key = "devil_pact_1"; public Hub Hub; public HubView View; public string Now = ""; public Action<Battle> Fight; public Action Practice; readonly Canvas canvas; readonly Sound sound; readonly System.Random random; readonly int height; public int ScreenRandom;
        RectTransform root, stage; public RectTransform Root => root; Button first; string back, before = "집", tab = "조각", hint = ""; int node, newDemon; Homecoming home; Text say, near, menuHint; Image nearBox; Button nearButton;
        SaveData G => Hub?.G; Words W => Art.Text; DemonWords D => Hub.D;

        public Screens(Sound s, int h, int seed = 0) { sound = s; height = h; random = seed > 0 ? new System.Random(seed) : new System.Random(); canvas = Ui.Canvas("화면", 5); stage = Ui.Stage(canvas); Load(); }
        public void Start() { if (G != null && G.DiveRegion >= 0) Hub.Return(new RunResult()); Show("타이틀"); } // 던전 도중에 껐다면 쓰러진 것으로 친다
        public bool Visible { get => canvas.gameObject.activeSelf; set => canvas.gameObject.SetActive(value); }
        public RenderTexture World => View != null && (Now == "집" || Now == "악마" || Now == "대화") ? View.Out : null;

        // ---------- 저장 ----------
        void Load() { var s = PlayerPrefs.GetString(Key, ""); if (s == "") return; try { var g = JsonUtility.FromJson<SaveData>(s); g?.Hero?.Upgrade(); if (g != null && g.Nodes != null && g.Nodes.Length == Rules.NodeCount && !g.Dead) Use(g); } catch (ArgumentException) { } }
        public void Save() { if (G == null) return; if (G.Dead) PlayerPrefs.DeleteKey(Key); else PlayerPrefs.SetString(Key, JsonUtility.ToJson(G)); PlayerPrefs.Save(); }
        public void Use(SaveData g) { Hub = new Hub(W, g, () => random.NextDouble()); View?.Dispose(); View = new HubView(Hub, height) { Enter = Show }; talk = null; hint = ""; }

        // ---------- 바꾸기 ----------
        static readonly string[] Home = { "집", "제단", "명상", "공방", "기억", "침실", "출발", "식탁", "악마" };
        public void Show(string n)
        {
            if (G != null && !G.Dead && G.DiveRegion < 0) { if (n == "집" && G.Er >= 100) { OpenTalk(false); return; } if (Home.Contains(n) && Hub.Called()) n = "부름"; }
            if (n == "끝") G.Dead = true; if (n != Now && Home.Contains(n) && n != "제단" && n != "명상" && n != "공방") hint = ""; Now = n; Save(); Visible = true; if (root != null) { root.gameObject.SetActive(false); UnityEngine.Object.Destroy(root.gameObject); } root = Ui.Box(stage, 0, 0, 1280, 720, n); first = null; back = null; say = near = null; nearBox = null; EventSystem.current.SetSelectedGameObject(null);
            if (View != null) { View.Close = n == "악마" || n == "대화"; View.CloseX = n == "대화" ? 280 : 410; View.CloseY = n == "대화" ? 600 : 592; View.Push = 0; }
            switch (n) { case "타이틀": Title(); break; case "집": HomeMap(); break; case "식탁": Table(); break; case "제단": Altar(); break; case "명상": Train(); break; case "공방": Bench(); break; case "기억": Memory(); break; case "침실": Bed(); break; case "출발": Gate(); break; case "악마": Demon(); break; case "부름": Call(); break; case "대화": TalkView(); break; case "새악마": NewDemon(); break; case "귀환": Return(); break; case "끝": Over(); break; case "설정": Settings(); break; }
            if (back != null) Ui.Button(root, "돌아가기", 36, 650, 150, 48, Ui.Look.Dark, Back); if (n != "집" && n != "대화") Ui.Text(root, back != null ? "방향키로 이동 · Enter로 선택 · Esc로 뒤로" : "방향키로 이동 · Enter로 선택", 844, 686, 400, 14, Ui.Dim, false, TextAnchor.UpperRight);
            Ui.Focus(first != null && first.interactable ? first : root.GetComponentsInChildren<Button>().FirstOrDefault(b => b.interactable && n != "집"));
        }
        void Again(string label) { Show(Now); var b = root.GetComponentsInChildren<Button>().FirstOrDefault(q => q.name == label && q.interactable); if (b != null) Ui.Focus(b); }
        public void Back() { if (back != null) Show(back); else if (Now == "집") { before = "집"; Show("설정"); } }
        void Backdrop(string n, Color shade) { Ui.Cover(root, n, 0, 0, 1280, 720); Ui.Fill(root, 0, 0, 1280, 720, shade); }
        void Plain() => Ui.Fill(root, 0, 0, 1280, 720, Ui.Night);
        string Pic(int d = -1) => $"demon_{(d < 0 ? G.Demon : d)}_{(d < 0 || d == G.Demon ? Hub.Evolution : 0)}";
        static Color Black(float a) => new Color(.03f, .02f, .024f, a);
        static string Signed(int v) => v > 0 ? "+" + v : v < 0 ? "−" + -v : "0";
        void Preview(Column c, Action<SaveData> f) { var g = G.Clone(); f(g); int a = Hub.Night(G), b = Hub.Night(g); c.Pair("돌아올 때 잠식", $"{Signed(a)}%", $"{Signed(b)}%", a == b ? (Color?)Ui.Ink : b < a ? Ui.Green : Ui.Red); }
        static string Dots(int n, int m) => new string('●', n) + new string('○', m - n);

        // 위쪽 상태 막대. 잠식은 숫자로 보여 주고, 다음에 돌아올 때 변할 만큼을 옅게 덧그린다
        void Bar()
        {
            for (int i = 0; i < 12; i++) Ui.Fill(root, 0, i * 7, 1280, 7, Black(.92f * (1 - i / 12f))); int e = G.Er, f = Mathf.Clamp(e + Hub.Night(G), 0, 100); Ui.Text(root, $"{G.Day}일째", 36, 16, 100, 24, Ui.Bone, true); Ui.Text(root, $"{D.n}의 악마", 136, 24, 130, 15, Ui.Dim);
            Ui.Text(root, $"잠식 {e}% · {Hub.Stage(e)}", 290, 8, 300, 14, Ui.Dim); Gauge(root, 284, 28, 560, 36, e, f, Art.Hex("#c22630")); Ui.Text(root, "돌아올 때", 866, 25, 80, 15, Ui.Dim); Ui.Text(root, Signed(f - e) + "%", 940, 16, 90, 24, f > e ? Art.Hex("#ff7a6e") : Art.Hex("#8fc49d"), true); Ui.Text(root, "영혼 조각", 1070, 25, 80, 15, Ui.Dim); Ui.Text(root, G.Soul.ToString(), 1144, 16, 100, 24, Ui.Bone, true);
        }
        static void Gauge(Transform p, float x, float y, float w, float h, int v, int next, Color c)
        {
            float x0 = x + w * .055f, w0 = w * .89f, y0 = y + h * .2f, h0 = h * .6f; Ui.Fill(p, x0, y0, w0, h0, Art.Hex("#0d090b")); Ui.Fill(p, x0, y0, w0 * v / 100, h0, c); if (next != v) { float a = Mathf.Min(v, next), b = Mathf.Max(v, next); for (float q = a; q < b; q += 1.2f) Ui.Fill(p, x0 + w0 * q / 100, y0, w0 * Mathf.Min(.7f, b - q) / 100, h0, next > v ? Art.Hex("#ff7a6e") : Art.Hex("#7fb08c")); } foreach (int t in new[] { 25, 50, 75 }) Ui.Fill(p, x0 + w0 * t / 100 - 1, y0, 2, h0, Art.Hex("#6d5b52"));
            // 가운데가 막힌 그림이라 테두리만 네 조각으로 얹는다
            var t2 = Art.Hub("ui_gauge"); float tw = t2.width, th = t2.height; void Part(float a, float b, float c2, float d) { var im = Ui.Fill(p, x + w * a, y + h * b, w * (c2 - a), h * (d - b), Color.white); im.sprite = Sprite.Create(t2, new Rect(tw * a, th * (1 - d), tw * (c2 - a), th * (d - b)), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect); } Part(0, 0, .055f, 1); Part(.945f, 0, 1, 1); Part(.055f, 0, .945f, .2f); Part(.055f, .8f, .945f, 1);
        }

        // ---------- 화면들 ----------
        void Title()
        {
            Backdrop("bg_title", Black(.12f)); for (int i = 0; i < 20; i++) Ui.Fill(root, i * 45, 0, 45, 720, Black(.9f * Mathf.Clamp01(1.25f - i / 16f))); var c = new Column(root, 96, 150, 620, true); c.Small("가제", 2); c.Add("악마 계약 게임", 62, null, true, 14); c.Add("무덤에서 걸어 나온 아이와 그림자 속의 악마", 18, Ui.Dim, false, 40); c.W = 260;
            bool on = G != null && !G.Dead; if (on) first = c.Button("이어하기", Ui.Look.Red, () => Show("집"), true, 54, 8, 22); c.Button("새로 시작", on ? Ui.Look.Dark : Ui.Look.Red, NewGame, true, 54, 8, 22); c.Button("전투 연습", Ui.Look.Dark, () => Practice?.Invoke(), true, 54, 8, 22); c.Button("설정", Ui.Look.Dark, () => { before = "타이틀"; Show("설정"); }, true, 54, 8, 22); c.Button("끝내기", Ui.Look.Dark, Application.Quit, true, 54, 8, 22);
        }
        public void NewGame() { Use(new SaveData()); node = 0; Show("집"); }
        void HomeMap()
        {
            Bar(); say = Ui.Text(root, G.Log != "" ? G.Log : "\"" + D.say[Hub.SayLevel * 2 + G.Day % 2] + "\"", 0, 0, 300, 18, Art.Hex("#eadcc4"), false, TextAnchor.UpperCenter); say.gameObject.AddComponent<Shadow>().effectDistance = new Vector2(1.5f, -1.5f); var hit = Ui.Fill(root, 0, 74, 1280, 580, Color.clear); hit.raycastTarget = true; hit.transform.SetAsFirstSibling(); var tr = hit.gameObject.AddComponent<EventTrigger>(); var en = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick }; en.callback.AddListener(e => { if (RectTransformUtility.ScreenPointToLocalPointInRectangle(root, ((PointerEventData)e).position, null, out var q)) View.Click(q.x, -q.y); }); tr.triggers.Add(en);
            nearButton = Ui.Button(root, "", 0, 0, 170, 36, Ui.Look.Plain, () => View.Use(), true, 18); nearBox = nearButton.GetComponent<Image>(); var cb = nearButton.colors; cb.normalColor = new Color(.05f, .03f, .05f, .86f); cb.highlightedColor = cb.selectedColor = new Color(.2f, .12f, .12f, .95f); nearButton.colors = cb; near = Ui.Text(nearButton.transform, "", 0, 0, 170, 18, Ui.Bone, false, TextAnchor.MiddleCenter, 36);
            float x = 36; void Small(string s, Action f) { var b = Ui.Button(root, s, x, 676, 30 + s.Length * 13, 32, Ui.Look.Plain, f, true, 15); x += 34 + s.Length * 13; } Small("메뉴", () => { before = "집"; Show("설정"); }); foreach (var s in HubView.Spots) { var q = s; Small(s.Name, () => Show(q.Screen)); } foreach (var b in root.GetComponentsInChildren<Button>()) b.navigation = new Navigation { mode = Navigation.Mode.None };
            Ui.Text(root, "WASD나 클릭으로 이동 · E로 들여다보기 · Esc로 메뉴", 844, 684, 400, 14, Ui.Dim, false, TextAnchor.UpperRight);
        }
        void Table()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "빈 식탁", 60, 92, 500, 34, Ui.Bone, true); Ui.Cover(root, "bg_table", 60, 150, 656, 486); var p = Ui.Paper(root, 750, 210, 470, 330); var c = new Column(p, 44, 44, 382); c.Head("미리 해 두기"); c.Add(D.prep + "."); c.Small($"다음에 {D.n}의 악마를 설득할 때 룰렛의 성공 칸이 3개 늘어난다. 던전에 다녀오면 사라진다.", 18); first = c.Button(G.Prep ? "준비해 두었다" : "준비한다", Ui.Look.Red, () => { G.Prep = true; Show("식탁"); }, !G.Prep);
        }
        static readonly Vector2[] At = { new Vector2(56, 310), new Vector2(56, 180), new Vector2(156, 245), new Vector2(266, 120), new Vector2(266, 245), new Vector2(266, 370), new Vector2(374, 245), new Vector2(470, 120), new Vector2(470, 370), new Vector2(500, 245) }; static readonly int[] Links = { 0, 1, 1, 2, 2, 3, 2, 4, 2, 5, 3, 6, 4, 6, 5, 6, 6, 7, 6, 8, 7, 9, 8, 9 };
        void Altar()
        {
            Plain(); Bar(); back = "집"; Ui.Pic(root, "seal_" + G.Demon, 60, 130, 270, 262, new Color(1, 1, 1, .8f)); Ui.Stand(root, Pic(), 195, 620, 262, 400); var l = new Column(root, 60, 88, 280, true); l.Head("계약 제단", 34, 6); if (hint != "") l.Add(hint, 16);
            var p = Ui.Paper(root, 356, 88, 864, 548); float ox = 18, oy = 6; for (int k = 0; k < Links.Length; k += 2) { Vector2 a = At[Links[k]], b = At[Links[k + 1]], d = b - a; var r = Ui.Fill(p, ox + a.x, oy + a.y - 1.5f, d.magnitude, 3, G.Nodes[Links[k + 1]] > 0 ? Ui.Red : Art.Hex("#8b7758")).rectTransform; r.pivot = new Vector2(0, .5f); r.anchoredPosition = new Vector2(ox + a.x, -oy - a.y); r.localEulerAngles = new Vector3(0, 0, -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); }
            string Name(int k) => k == 2 && G.Nodes[2] == 0 ? D.branch[0] + " 또는 " + D.branch[1] : D.Name(k, G.Branch);
            for (int k = 0; k < Rules.NodeCount; k++)
            {
                int q = k; bool core = Hub.IsCore(k), on = G.Nodes[k] > 0; float s = core ? 92 : 70, x = ox + At[k].x, y = oy + At[k].y; if (k == node) Ui.Pic(p, "ui_node", x - s / 2 - 7, y - s / 2 - 7, s + 14, s + 14, new Color(1, .75f, .25f)); var b = Ui.Button(p, "", x - s / 2, y - s / 2, s, s, Ui.Look.Plain, () => { node = q; hint = ""; Again("노드" + q); }); b.name = "노드" + k; if (!on && !(Hub.Open(k) && Hub.Met(k))) Ui.Fill(b.transform, s * .14f, s * .14f, s * .72f, s * .72f, Art.Hex("#a99b7f")).sprite = Circle();
                var im = b.GetComponent<Image>(); im.sprite = Art.Pic(on ? "ui_node_on" : Hub.Open(k) && Hub.Met(k) ? "ui_node" : "ui_node_lock"); var cb = b.colors; cb.normalColor = Color.white; cb.highlightedColor = cb.selectedColor = new Color(1, .86f, .6f); cb.pressedColor = Ui.Gold; b.colors = cb; if (!core) Ui.Text(b.transform, Dots(G.Nodes[k], Rules.Rank), 0, 0, s, 12, on ? Art.Hex("#fff5e6") : Ui.Ink, false, TextAnchor.MiddleCenter, s);
                var lb = Ui.Text(p, Name(k), x - 54, y + s / 2 + 1, 108, 14, Ui.Ink, k == node, TextAnchor.UpperCenter); lb.gameObject.AddComponent<Outline>().effectColor = Art.Hex("#f0dcb8"); if (k == node) first = b;
            }
            Ui.Text(p, "유산: " + (G.Legacy != "" ? G.Legacy : "아직 없다. 악마를 제물로 바치면 스킬 하나가 남는다"), 44, 488, 540, 15, Ui.Brown);
            int i = node, n = G.Nodes[i]; bool full = n >= Hub.MaxRank(i), can = Hub.CanRaise(i); int cost = full ? 0 : Rules.DemonCost(i, n); var c = new Column(p, 590, 34, 236); c.Head(Name(i)); if (i == 2 && n == 0) for (int b = 0; b < 2; b++) c.Add($"{D.branch[b]}: {D.branchText[b]}.", 16, null, false, 4); else c.Add(D.Text(i, n, G.Branch) + ".", 16);
            if (n > 0 && !full && !Hub.IsCore(i)) { var tx = D.Text(i, n + 1, G.Branch); c.Small($"{n + 1}단계: {tx.Substring(tx.IndexOf(". ") + 2)}"); } if (!full) { Preview(c, g => g.Nodes[i]++); if (Hub.Open(i) && Hub.Met(i)) { var o = Hub.Omen(i); if (o != "") c.Small(o); } }
            string why = full ? "끝까지 올렸다" : !Hub.Open(i) ? i == 9 ? "권능과 호응을 먼저 열어야 한다" : i > 6 ? "두 번째 핵심 노드를 먼저 열어야 한다" : "앞의 노드를 먼저 열어야 한다" : !Hub.Met(i) ? $"조건: {D.quest[Rules.Core[i] - 1]} ({Mathf.Min(Hub.Quest, Hub.Need(i))} / {Hub.Need(i)})" : G.Soul < cost ? $"영혼 조각 {cost}개가 필요하다" : ""; if (why != "") c.Small(why);
            if (!full) { if (i == 2) for (int b = 0; b < 2; b++) { int q = b; c.Button($"{D.branch[b]} 열기 · {cost}", Ui.Look.Red, () => Raise(q), can); } else c.Button($"{(n > 0 ? "올리기" : "열기")} · 조각 {cost}", Ui.Look.Red, () => Raise(0), can).name = "올리기"; } if (G.Captive >= 0) { c.Y += 8; c.Button("봉인한 악마 보기", Ui.Look.Dark, () => { newDemon = G.Captive; Show("새악마"); }); }
        }
        void Raise(int branch) { hint = Hub.Raise(node, branch); sound.Play("call", .7f); Again("올리기"); }
        static Sprite circle; static Sprite Circle() { if (circle != null) return circle; var t = new Texture2D(64, 64, TextureFormat.RGBA32, false); for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(31 - new Vector2(x - 31.5f, y - 31.5f).magnitude))); t.Apply(); return circle = Sprite.Create(t, new Rect(0, 0, 64, 64), new Vector2(.5f, .5f)); }
        bool speech; void Train()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "촛불 못", 40, 92, 170, 34, Ui.Bone, true); Ui.Stand(root, "hero", 112, 620, 145, 420); var p = Ui.Paper(root, 206, 86, 1034, 552); var a = new Column(p, 40, 26, 450); a.Head("수련", 23, 4); var tr = W.trains; int b0 = speech ? Hub.BodyTrains : 0, b1 = speech ? tr.Length : Hub.BodyTrains;
            for (int i = 0; i < 2; i++) { bool sp = i == 1; var tb = Ui.Button(p, sp ? "화술" : "몸과 마음", 130 + i * 124, 24, 116, 34, Ui.Look.Plain, () => { speech = sp; Again(sp ? "화술 탭" : "몸 탭"); }, true, 18); tb.GetComponentInChildren<Text>().color = speech == sp ? Ui.Ink : Ui.Brown; tb.name = sp ? "화술 탭" : "몸 탭"; if (speech == sp) Ui.Fill(p, 138 + i * 124, 58, 100, 3, Ui.Red); }
            a.Y += 6; for (int i = b0; i < b1; i++)
            {
                int k = i, r = Hub.Train(G.Hero, i), mx = tr[i].t.Length - 1; bool max = r >= mx; int c = max ? 0 : Rules.TrainCost(Hub.Trains[i], r); float y = a.Y; a.Rule(5); if (speech) Ui.Pic(p, StatPic(tr[i].n[0]), a.X + 74, a.Y - 2, 24, 24, Ui.Brown); Ui.Text(p, tr[i].n[0], a.X, a.Y, 200, 17, Ui.Ink, true); Ui.Text(p, Dots(r, mx), a.X + 170, a.Y, 150, 15, Ui.Red); Ui.Text(p, tr[i].t[r], a.X, a.Y + 24, 334, 14, Ui.Ink); if (!max) Ui.Text(p, "다음: " + tr[i].t[r + 1], a.X, a.Y + 44, 334, 14, Ui.Green, true);
                var b = Ui.Button(p, max ? "완료" : "조각 " + c, a.X + 346, a.Y + 10, 104, 44, Ui.Look.Red, () => { hint = Hub.TrainUp(k); sound.Play("good", .5f); Again("수련" + k); }, !max && G.Soul >= c, 16); b.name = "수련" + i; a.Y = y + (speech ? 100 : 78);
            }
            var s = new Column(p, 530, 26, 464); s.Head("기술", 23, 4); for (int i = 0; i < W.skills.Length; i++)
            {
                int k = i, n = Hub.Skill(G.Hero, i), m = W.skills[i].n.Length; float y = s.Y; s.Rule(4); Ui.Text(p, W.skills[i].k, s.X, s.Y, 80, 18, Ui.Ink, true); Ui.Text(p, $"{n} / {m}", s.X + 44, s.Y + 3, 60, 15, Ui.Brown); float x0 = s.X + 26, dx = (s.W - 60) / (m - 1); for (int j = 0; j < m; j++) { float x = x0 + dx * j; if (j > 0) Ui.Fill(p, x - dx + 17, s.Y + 41, dx - 34, 3, j <= n ? Ui.Red : Art.Hex("#8b7758")); }
                for (int j = 0; j < m; j++) { float x = x0 + dx * j; if (j > n) Ui.Fill(p, x - 13, s.Y + 29, 26, 26, Art.Hex("#a99b7f")).sprite = Circle(); Ui.Pic(p, j < n ? "ui_node_on" : j == n ? "ui_node" : "ui_node_lock", x - 18, s.Y + 24, 36, 36); Ui.Text(p, W.skills[i].n[j], x - dx / 2 + 1, s.Y + 60, dx - 2, 12, Ui.Ink, false, TextAnchor.UpperCenter); }
                if (n < m) { int c = Rules.HeroSkillCost(n); Ui.Text(p, W.skills[i].n[n], s.X, s.Y + 84, 340, 15, Ui.Ink, true); Ui.Text(p, W.skills[i].t[n], s.X, s.Y + 103, 346, 14, Ui.Ink); var b = Ui.Button(p, "조각 " + c, s.X + 360, s.Y + 90, 104, 44, Ui.Look.Red, () => { hint = Hub.Learn(k); sound.Play("good", .5f); Again("기술" + k); }, G.Soul >= c, 16); b.name = "기술" + i; } else Ui.Text(p, "모두 배웠다.", s.X, s.Y + 100, 340, 15, Ui.Ink); s.Y = y + 151;
            }
            s.Rule(3); s.Add(hint != "" ? hint : W.look[Hub.Level], 14, Ui.Brown);
        }
        void Bench()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "공방", 60, 92, 400, 34, Ui.Bone, true); for (int i = 0; i < 3; i++)
            {
                int k = i, have = i == 0 ? G.Seal : i == 1 ? G.Potion : G.Candles, max = i == 0 ? 1 : 3, cost = new[] { 30, 20, 80 }[i]; var p = Ui.Paper(root, 60 + i * 398, 166, 364, 400); var c = new Column(p, 40, 38, 284); c.Head(new[] { "봉인구", "회복약", "촛불 못의 촛불" }[i]); c.Add(new[] { "새로 만난 악마를 은신처로 데려올 때 쓴다. 한 판에 하나만 가져갈 수 있다.", "쓰러질 때 저절로 쓰여 램프 불 두 개를 다시 켠다.", "못을 밝히면 마음이 가라앉는다." }[i]); if (i == 2) { Preview(c, g => g.Candles++); if (hint != "") c.Small(hint); }
                c.Y = 280; c.Add($"{have} / {max}"); c.Button(have >= max ? "더 필요 없다" : "만들기 · 조각 " + cost, Ui.Look.Red, () => { G.Soul -= cost; if (k == 0) G.Seal++; else if (k == 1) G.Potion++; else { G.Candles++; hint = W.heroHint[Hub.Level]; } Again("만들기" + k); }, have < max && G.Soul >= cost).name = "만들기" + i;
            }
        }
        void Memory()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "기억의 나무", 60, 88, 400, 34, Ui.Bone, true); var ts = new[] { "조각", "거짓말", "악마" }; for (int i = 0; i < 3; i++) { string t = ts[i]; var b = Ui.Button(root, new[] { "기억 조각", "내가 한 거짓말", "만난 악마" }[i], 56 + new[] { 0, 130, 300 }[i], 136, new[] { 120, 160, 120 }[i], 38, Ui.Look.Plain, () => { tab = t; Show("기억"); }, true, 20); if (tab == t) { Ui.Fill(root, 62 + new[] { 0, 130, 300 }[i], 174, new[] { 108, 148, 108 }[i], 3, Ui.Red); first = b; } }
            var p = Ui.Paper(root, 60, 188, 1160, 450);
            if (tab == "조각") for (int j = 0; j < 4; j++) { float x = 40 + j * 274; Ui.Text(p, W.regions[j] + "의 신", x, 34, 250, 18, Ui.Ink, true); for (int k = 0; k < 3; k++) { bool on = j * 3 + k < G.Memory; float y = 68 + k * 112; Ui.Fill(p, x, y, 256, 100, on ? Art.Hex("#8b7758") : Art.Hex("#c9b48d")); Ui.Fill(p, x + 2, y + 2, 252, 96, Art.Hex(on ? "#f3e2c0" : "#e6d1a8")); Ui.Text(p, on ? "무덤 앞에 램프를 켠 사람은 누구였을까." : "아직 찾지 못했다", x + 14, y + 12, 228, 15, on ? Ui.Ink : Ui.Brown); } }
            else if (tab == "거짓말") { var c = new Column(p, 44, 36, 1070); if (G.Lies.Count == 0) c.Add("아직 한 거짓말이 없다. 악마를 속이면 여기에 적힌다. 앞서 한 말과 어긋나면 의심이 두 배로 오른다."); foreach (var l in G.Lies.Skip(Math.Max(0, G.Lies.Count - 6))) { var q = l.Split('|'); c.Small($"{q[0]}일째 · {q[1]}", 1); c.Add(q[2], 17, null, false, 5); c.Rule(6); } }
            else for (int k = 0; k < 5; k++) { bool on = k == G.Demon; float x = 150 + k * 215; Ui.Stand(p, $"demon_{k}_{(on ? Hub.Evolution : 0)}", x, 270, 190, 220, on ? Color.white : new Color(.1f, .07f, .06f, .55f)); Ui.Text(p, on ? W.demons[k].n : "만나지 못했다", x - 100, 286, 200, 18, Ui.Ink, true, TextAnchor.UpperCenter); if (on) Ui.Text(p, W.demons[k].hint, x - 95, 316, 190, 15, Ui.Ink, false, TextAnchor.UpperCenter); }
        }
        void Bed()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "무덤 침대", 60, 96, 400, 34, Ui.Bone, true); int to = Mathf.Clamp(G.Er + Hub.Night(G), 0, 100); var p = Ui.Paper(root, 350, 190, 580, 330); var c = new Column(p, 48, 48, 484); c.Head(W.rest[Hub.Level], 23, 14); c.Add($"다음 던전에서 돌아오면 잠식이 {G.Er}%에서 {to}%가 된다."); c.Small(to >= 100 ? "이대로 다녀오면 몸을 빼앗긴다. 돌아오는 순간 마지막 대화가 시작된다." : "던전에 한 번 다녀올 때마다 하루가 지난다. 계약이 길어질수록 악마는 몸속으로 더 빨리 파고든다."); if (Hub.CanTalk) c.Small("구속구에 묶인 악마를 설득하면 잠식을 낮출 수 있다."); if (G.Promise != "") c.Small($"지키기로 한 약속: {Words.Of(W.promise, G.Promise)}.");
        }
        void Gate()
        {
            Plain(); Bar(); back = "집"; Ui.Text(root, "어디로 내려갈까", 60, 92, 500, 34, Ui.Bone, true); for (int i = 0; i < 4; i++)
            {
                int k = i, top = G.Opened[i], s = Mathf.Min(G.Pick[i], Mathf.Max(1, top)); var d = Rules.Depth(Rules.DepthOf(i, s)); float x = 60 + i * 295.5f; var card = Ui.Box(root, x, 148, 273, 490, "지역"); Ui.Cover(card, "region_" + i, 0, 0, 273, 490, top > 0 ? Color.white : new Color(.4f, .4f, .4f)); for (int j = 0; j < 14; j++) Ui.Fill(card, 0, 210 + j * 20, 273, 20, Black(Mathf.Min(.93f, .1f + j * .22f))); var c = new Column(card, 18, 268, 237, true); c.Head(W.regions[i] + "의 신", 23, 8); if (top == 0) { c.Add($"{W.regions[i - 1]}의 신 2단계를 깨면 열린다", 16); continue; }
                for (int j = 1; j <= 5; j++) { int q = j; var b = Ui.Button(card, j.ToString(), 18 + (j - 1) * 44, c.Y, 38, 38, Ui.Look.Plain, () => { G.Pick[k] = q; Again($"단계{k}{q}"); }, j <= top, 17); b.name = $"단계{i}{j}"; var col = j == s ? Ui.Gold : Art.Hex("#6d5b52"); if (j > top) col.a = .35f; Ui.Fill(b.transform, 0, 0, 38, 2, col); Ui.Fill(b.transform, 0, 36, 38, 2, col); Ui.Fill(b.transform, 0, 0, 2, 38, col); Ui.Fill(b.transform, 36, 0, 2, 38, col); if (j > top) b.GetComponentInChildren<Text>().color = new Color(.9f, .86f, .77f, .35f); }
                c.Y += 46; c.Add($"적 체력 {d.Hp:0.0}배 · 조각 {d.Soul}개", 15, null, false, 3); foreach (var r in W.rules[d.D - 1].Split('\n')) c.Add(r, 13, Ui.Dim, false, 1); var go = Ui.Button(card, $"{s}단계로 내려간다", 14, 436, 245, 46, Ui.Look.Red, () => Descend(k), true, 17); if (first == null) first = go;
            }
        }
        void Descend(int i) { Hub.Dive(i); Save(); Now = "던전"; Visible = false; Fight(new Battle((DemonKind)G.Demon, G.Nodes, G.Branch, G.Hero, i, G.DiveStage, random.NextDouble() * 9000 + 1, G.Potion)); }
        /// <summary>던전이 끝나면 불린다.</summary>
        public void Finished(RunResult r) { home = Hub.Return(r); if (home.Altar >= 0) { newDemon = home.Altar; Show("새악마"); } else Show("귀환"); }
        void Demon()
        {
            Bar(); back = "집"; string s = new[] { "작은 모습", "자란 모습", "깨어난 모습", "진짜 모습" }[Hub.Evolution], m = G.Su >= 75 ? "한순간도 눈을 떼지 않는다." : G.Su >= 50 ? "대답하기 전에 오래 쳐다본다." : G.Su >= 25 ? "가끔 내 손을 흘긋 본다." : "사슬에 기대어 편하게 늘어져 있다."; int n = View.ChainCount, bk = View.BrokenChains; string line = G.Log != "" ? G.Log : "\"" + D.say[Hub.SayLevel * 2 + G.Chats % 2] + "\"";
            var p = Ui.Paper(root, 770, 108, 454, 520); var c = new Column(p, 42, 40, 370); c.Head(D.n + "의 악마", 23, 2); c.Small($"{s} · 사슬 {n}개{(bk > 0 ? $" 중 {bk}개가 끊어졌다" : "가 모두 버티고 있다")}", 6); c.Knot(8); c.Add(line, 21, null, false, 8); if (c.Y < 190) c.Y = 190; c.Small($"{W.look[Hub.Level]} {m}{(Options.Numbers ? $" (의심 {G.Su})" : "")}", 12);
            first = c.Button("다른 이야기를 한다", Ui.Look.Dark, () => { G.Log = ""; G.SaidDay = G.Day; G.Chats++; Show("악마"); }); c.Button("설득하거나 속인다", Ui.Look.Red, () => OpenTalk(false), Hub.CanTalk); c.Small(Hub.CanTalk ? $"사흘에 한 번 할 수 있다. 식탁에서 미리 준비해 두면 이야기가 쉽게 풀린다.{(G.Prep ? " 식탁에 준비를 해 두었다." : "")}" : $"{Hub.NextTalkDay}일째부터 다시 할 수 있다."); if (G.Promise != "") c.Add("약속: " + Words.Of(W.promise, G.Promise), 16);
        }
        void Call()
        {
            Ui.Fill(root, 0, 0, 1280, 720, Art.Hex("#070405")); Ui.Pic(root, "seal_" + G.Demon, 430, 30, 420, 410, new Color(.75f, .12f, .14f, .34f)); Ui.Stand(root, Pic(), 640, 440, 460, 370, new Color(.42f, .34f, .35f)); var c = new Column(root, 240, 474, 800, true); c.Add("촛불이 한꺼번에 낮아졌다. 사슬이 저절로 당겨진다.", 18, Ui.Dim, false, 10, TextAnchor.UpperCenter); c.Add(D.call, 34, null, true, 10, TextAnchor.UpperCenter); c.Add("발이 구속구 쪽으로 움직인다. 멈출 수가 없다.", 18, Ui.Dim, false, 16, TextAnchor.UpperCenter); first = Ui.Button(root, "고개를 든다", 540, c.Y, 200, 52, Ui.Look.Red, () => OpenTalk(true));
        }
        void NewDemon()
        {
            var N = W.demons[newDemon]; bool dungeon = G.Captive < 0, full = Hub.AllCores; Backdrop("bg_altar", Black(.64f)); Bar(); var c = new Column(root, 60, 92, 330, true); c.Head(N.n + "의 악마", 34, 6); c.Add(N.hint, 18, Ui.Dim); Ui.Stand(root, $"demon_{newDemon}_0", 220, 630, 310, 420); string and = "허기" == N.n ? "와" : "과";
            for (int i = 0; i < 3; i++)
            {
                int k = i; var p = Ui.Paper(root, 420 + i * 270, 150, 256, 440); var q = new Column(p, 32, 34, 192); q.Head(new[] { "지금 악마를 바친다", "새 악마를 바친다", "봉인한다" }[i], 20); q.Add(i == 0 ? $"{N.n}{and} 새로 계약한다. {D.n}의 스킬 하나가 유산으로 남는다." : i == 1 ? full ? "더 열 핵심 노드가 없다." : $"{D.n}의 핵심 노드 하나를 조건 없이 연다." : dungeon ? "은신처로 데려간다. 다음 던전에서 돌아오기 전까지 정해야 한다." : "이미 봉인해 두었다. 다음 던전에서 돌아오면 달아난다.", 16);
                if (i == 0) Prev(q, g => Hub.Replace(g, newDemon)); if (i == 1 && !full) Prev(q, Hub.Feed); q.Y = 350; var b = q.Button(i < 2 ? "결정한다" : dungeon ? "봉인구 쓰기" : "나중에 정한다", Ui.Look.Red, () => Decide(k, dungeon), !(i == 1 && full || i == 2 && dungeon && G.Seal < 1), 50, 8, 17); if (i == 0) first = b;
            }
        }
        void Prev(Column c, Action<SaveData> f) { var g = G.Clone(); f(g); int a = Hub.Night(G), b = Hub.Night(g); c.Small("돌아올 때 잠식", 0); c.Add($"{Signed(a)}% → {Signed(b)}%", 17, a == b ? Ui.Ink : b < a ? Ui.Green : Ui.Red, true); }
        void Decide(int k, bool dungeon) { if (k == 0) { Hub.Replace(G, newDemon); G.Captive = -1; G.Log = $"{D.n}의 악마가 새 자리를 둘러본다."; node = 0; } else if (k == 1) { Hub.Feed(G); G.Captive = -1; G.Log = ""; } else if (dungeon) { G.Seal--; G.Captive = newDemon; } Show(dungeon ? "귀환" : k == 2 ? "집" : "제단"); }
        void Return()
        {
            Backdrop("bg_back", Black(.48f)); if (home == null) { Show("집"); return; } var p = Ui.Paper(root, 100, 90, 510, 540); var c = new Column(p, 48, 46, 414); c.Small($"{G.Day}일째", 2); c.Head(home.Won ? "돌아왔다" : "쓰러졌다가 눈을 떴다", 32, 6); c.Knot(14); foreach (var r in home.Rows) c.Pair(r[0], r[1], null, null, 19, 5); c.Y += 8; if (home.Message != "") c.Small(home.Message, 12); c.Y = Mathf.Max(c.Y, 440); first = c.Button("은신처로", Ui.Look.Red, () => { View.X = 1000; View.Y = 1180; Show("집"); });
        }
        void Over()
        {
            Backdrop("bg_over", Black(.72f)); Ui.Stand(root, Pic(), 640, 760, 900, 600, new Color(.09f, .05f, .06f, .92f)); var c = new Column(root, 240, 240, 800, true); c.Add("몸을 빼앗겼다", 52, null, true, 12, TextAnchor.UpperCenter); c.Add($"{G.Day}일을 버텼다. {D.n}의 악마가 은신처를 떠난다.", 18, null, false, 28, TextAnchor.UpperCenter); first = Ui.Button(root, "다시 무덤에서 눈을 뜬다", 500, c.Y, 280, 52, Ui.Look.Red, NewGame); Ui.Button(root, "처음 화면으로", 500, c.Y + 62, 280, 48, Ui.Look.Dark, () => Show("타이틀"));
        }
        void Settings()
        {
            Plain(); back = before; Ui.Text(root, "설정", 60, 60, 400, 34, Ui.Bone, true); var p = Ui.Paper(root, 60, 130, 560, 330); var c = new Column(p, 46, 42, 468); c.Head("화면과 소리"); for (int i = 0; i < Options.Names.Length; i++) { int k = i; var b = Ui.Button(p, "", c.X - 8, c.Y, c.W + 16, 42, Ui.Look.Plain, () => { Options.Flip(k); Again("설정" + k); }); b.name = "설정" + i; Ui.Text(b.transform, Options.Names[i], 8, 0, 300, 18, Ui.Ink, false, TextAnchor.MiddleLeft, 42); Ui.Text(b.transform, Options.Get(i) ? "켬" : "끔", 380, 0, 96, 18, Options.Get(i) ? Ui.Red : Ui.Brown, true, TextAnchor.MiddleRight, 42); c.Y += 44; c.Rule(3); if (i == 0) first = b; }
            p = Ui.Paper(root, 660, 130, 560, 400); c = new Column(p, 46, 42, 468); c.Head("조작"); foreach (var r in new[] { new[] { "이동", "WASD · 왼쪽 스틱" }, new[] { "회피", "Space · 오른쪽 클릭 · A" }, new[] { "패링", "J · 왼쪽 클릭 · X" }, new[] { "지도", "Tab · M · Y" }, new[] { "메뉴", "Esc · Start" } }) { Ui.Text(p, r[0], c.X, c.Y, 150, 18, Ui.Ink); Ui.Text(p, r[1], c.X, c.Y, c.W, 18, Ui.Ink, true, TextAnchor.UpperRight); c.Y += 36; c.Rule(8); } if (before == "집") Ui.Button(root, "처음 화면으로", 60, 490, 220, 50, Ui.Look.Dark, () => Show("타이틀"));
        }

        // ---------- 대화 ----------
        Talk talk; Wheel wheel; RectTransform spinner; float spin = -1, from, to, angle; int slot, ticked;
        void OpenTalk(bool called) { talk = Hub.Begin(called); spin = -1; angle = 0; Show("대화"); }
        void TalkView()
        {
            if (talk == null) { Show("집"); return; } bool fin = talk.Final || talk.Dead; if (fin) Ui.Fill(root, 0, 0, 1280, 720, new Color(.28f, .01f, .03f, .20f)); for (int i = 0; i < 12; i++) Ui.Fill(root, 596 + i * 8, 0, i == 11 ? 596 : 8, 720, Black(.9f * (i + 1) / 12)); View.Push = talk.Mood == 1 ? -.6f : talk.Mood == -1 ? 1 : talk.Mood == -2 ? 2.4f : 0;
            Ui.Text(root, "잠식", 60, 24, 60, 16, Ui.Bone, true); Gauge(root, 104, 20, 400, 30, talk.Er, talk.Er, Art.Hex("#c3202c")); Ui.Text(root, talk.Er + "%", 512, 23, 70, 18, Ui.Bone, true); Ui.Text(root, "의심", 640, 24, 60, 16, Ui.Bone, true); Gauge(root, 684, 20, 400, 30, talk.Su, talk.Su, Art.Hex("#b7a36a")); Ui.Text(root, talk.Su.ToString(), 1092, 23, 70, 18, Ui.Bone, true); if (fin) Ui.Text(root, $"설득 {Mathf.Min(2, talk.Won)} / 2", 1140, 23, 110, 17, Ui.Gold, true, TextAnchor.UpperRight);
            spinner = Ui.Box(root, 490, 268, 0, 0, "룰렛"); wheel = Shape.New<Wheel>(spinner, 0, 0, 0, 0); wheel.R = 118; wheel.Win = talk.Win; wheel.Grab = talk.Grab; wheel.Hungry = talk.GrabCells > 0; wheel.Tone = Art.Hex(D.color); spinner.localEulerAngles = new Vector3(0, 0, -angle); var ptr = Shape.New<Pointer>(root, 490, 146, 0, 0); ptr.color = Color.white;
            var c = new Column(root, 660, 78, 560, true); if (talk.Scene != "") c.Small(talk.Scene, 6); Ui.Fill(root, 644, c.Y + 2, 3, 58, Art.Hex(D.color)); c.Add(talk.Say, 23, null, false, 8); c.Y = Mathf.Max(c.Y, 172); bool ask = talk.State == TalkState.Ask;
            Text why = null; void Look(int q) { if (talk == null || talk.State != TalkState.Ask) return; var o = talk.Options[q]; string h = talk.Hint(o); var L = new List<string>(); if (h != "") L.Add(h); if (o.k == "기만") L.Add("거짓말이다. 의심을 산다."); if (o.pm != "" && talk.Promise != "" && talk.Promise != o.pm) L.Add("새로 약속하면 앞선 약속은 사라진다."); Ui.Set(why, L.Count > 0 ? string.Join(" ", L) : " "); }
            float top = c.Y; c.Y += talk.Options.Sum(o => o.pm != "" ? 80 : 64) + 8; if (ask) { why = Ui.Text(root, "가", c.X, c.Y, 560, 16, Art.Hex("#c9b99f")); c.Y += 28; } if (talk.Log != "") c.Add(talk.Log, 16, Art.Hex("#c9b99f"), false, 4); float under = c.Y; c.Y = top;
            if (ask) for (int i = 0; i < 4; i++) { float x = 660 + i * 142; var n = Talk.Stats[i]; Ui.Pic(root, StatPic(n), x, 652, 26, 26, Ui.Gold); Ui.Text(root, n, x + 32, 648, 100, 14, Ui.Bone); Ui.Text(root, Dots(talk.Level(n), 4), x + 32, 666, 100, 12, Ui.Red); }
            for (int i = 0; i < talk.Options.Count; i++)
            {
                int k = i; var o = talk.Options[i]; bool pick = talk.Chosen == o, two = o.pm != "", wide = o.t.Length > 31; float h = two ? 74 : 58; var b = Ui.Button(root, "", 652, c.Y, 576, h, Ui.Look.Dark, () => { talk.Pick(k); sound.Play("tell", 1); Show("대화"); }, ask); var im = b.GetComponent<Image>(); b.spriteState = new SpriteState { highlightedSprite = b.spriteState.highlightedSprite, selectedSprite = b.spriteState.selectedSprite, pressedSprite = b.spriteState.pressedSprite, disabledSprite = Art.Pic(pick ? "ui_button_on" : "ui_button_alt", 51, 39) }; if (!ask && !pick) im.color = new Color(1, 1, 1, .4f); float al = ask || pick ? 1 : .45f; Color B(Color q) { q.a = al; return q; }
                float tw = 528 - 34 * o.st.Length; Ui.Text(b.transform, o.t, 24, two ? wide ? 9 : 12 : 0, tw, wide ? two ? 15 : 16 : 17, B(Ui.Bone), false, two ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft, two ? 24 : h); if (two) Ui.Text(b.transform, "약속: " + Words.Of(W.promise, o.pm), 24, 44, tw, 13, B(Art.Hex("#c9b99f")));
                for (int n = 0; n < o.st.Length; n++) Ui.Pic(b.transform, StatPic(o.st[n]), 550 - 34 * (o.st.Length - n), h / 2 - 14, 28, 28, B(pick ? Ui.Bone : Ui.Gold)); // 이 말에 관여하는 능력치
                if (ask) { var ev = b.gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>(); foreach (var ty in new[] { UnityEngine.EventSystems.EventTriggerType.PointerEnter, UnityEngine.EventSystems.EventTriggerType.Select }) { var en = new UnityEngine.EventSystems.EventTrigger.Entry { eventID = ty }; en.callback.AddListener(_ => Look(k)); ev.triggers.Add(en); } }
                if (i == 0) first = b; c.Y += h + 6;
            }
            if (ask) Look(0); if (ask) return; float by = Mathf.Max(under, 610); if (talk.State == TalkState.Retry) { first = Ui.Button(root, $"마음을 가라앉히고 다시 돌린다 · {talk.Focus}번 남음", 652, by, 372, 58, Ui.Look.Red, () => { talk.Retry(); sound.Play("tell", 1); Show("대화"); }, true, 17); Ui.Button(root, "받아들인다", 1034, by, 194, 58, Ui.Look.Dark, () => { talk.Accept(); sound.Play("hurt", .8f); Show("대화"); }, true, 17); return; }
            first = Ui.Button(root, spin >= 0 ? "인장이 돈다" : talk.Next, 652, by, 576, 58, Ui.Look.Red, Press, spin < 0, 20);
        }
        static string StatPic(string n) => "ui_stat_" + (n == "카리스마" ? "charm" : n == "통찰" ? "insight" : n == "담력" ? "nerve" : "calm");
        void Press()
        {
            if (talk.State == TalkState.Ready) { slot = talk.Roll(); from = angle % 360; to = 1800 - slot * 18 + (float)(random.NextDouble() - .5) * 11; spin = 0; ticked = 0; Show("대화"); return; } bool on = talk.Advance(); if (on) { Show("대화"); return; } var t = talk; talk = null; string next = Hub.Finish(t); if (next == "끝") { Show("끝"); return; } if (G.Er >= 100) { OpenTalk(false); return; } Show(next);
        }
        /// <summary>한 프레임(60분의 1초)마다 불린다.</summary>
        public void Step(float dx, float dy)
        {
            if (!Visible) return; if (World != null) View.Step(Now == "집" ? dx : 0, Now == "집" ? dy : 0); if (Now != "대화" || talk == null) return; if (wheel != null && wheel.Hungry) { wheel.Beat = .5f + .5f * Mathf.Sin(Time.unscaledTime * 5.7f); wheel.SetVerticesDirty(); } if (spin < 0) return;
            spin += 1 / 174f; float u = Mathf.Min(1, spin); angle = from + (to - from) * (1 - Mathf.Pow(1 - u, 3.4f)); spinner.localEulerAngles = new Vector3(0, 0, -angle); int k = (int)(angle / 18); if (k != ticked) { ticked = k; sound.Play("tell", .5f); } if (u >= 1) { spin = -1; talk.Land(slot); sound.Play(talk.Mood > 0 ? "good" : "hurt", .8f); Show("대화"); }
        }
        public void SkipSpin() { if (spin >= 0) spin = 1; }
        /// <summary>맵의 그림이 끝난 뒤 말풍선과 안내를 제자리에 놓는다.</summary>
        public void Render()
        {
            if (!Visible || World == null) return; View.Render(); if (Now != "집" || near == null) return; var n = View.Near; nearButton.gameObject.SetActive(n != null && !View.Growing); if (n != null) { var p = View.HeroAt; near.text = $"<color=#f0c674><b>E</b></color>  {n.Name}"; nearBox.rectTransform.anchoredPosition = new Vector2(Mathf.Clamp(p.x - 85, 8, 1100), -Mathf.Clamp(p.y + 16, 80, 636)); }
            var q = View.DemonHead; float h = say.rectTransform.sizeDelta.y; say.rectTransform.anchoredPosition = new Vector2(Mathf.Clamp(q.x - 150, 16, 964), -Mathf.Clamp(q.y - h + 20, 78, 600)); var c = say.color; c.a = Mathf.MoveTowards(c.a, View.DemonNear < 330 && !View.Growing ? 1 : 0, .06f); say.color = c; say.GetComponent<Shadow>().effectColor = new Color(0, 0, 0, c.a);
        }
        sealed class Pointer : Shape { protected override void Paint() { Poly(Art.Hex("#120e10"), new Vector2(-13, 4), new Vector2(13, 4), new Vector2(0, -26)); Poly(Art.Hex("#e8c37a"), new Vector2(-9, 1), new Vector2(9, 1), new Vector2(0, -20)); } }

        // ---------- 시험 ----------
        /// <summary>글이 화면이나 종이 밖으로 나갔는지 살핀다.</summary>
        public string Check()
        {
            Canvas.ForceUpdateCanvases(); var bad = new List<string>(); var c = new Vector3[4]; Rect Of(RectTransform r) { r.GetWorldCorners(c); Vector2 a = root.InverseTransformPoint(c[0]), b = root.InverseTransformPoint(c[2]); return Rect.MinMaxRect(a.x, -b.y, b.x, -a.y); } if (Now == "집") return "";
            foreach (var t in root.GetComponentsInChildren<Text>()) { if (t.text == "") continue; var r = Of(t.rectTransform); float h = t.preferredHeight; if (h > r.height + 1) { float d = h - r.height; bad.Add($"넘침 {d:0} [{t.text}]"); } var p = t.transform.parent; while (p != null && p.name != "종이" && p != root) p = p.parent; var o = p != null && p != root ? Of((RectTransform)p) : new Rect(0, 0, 1280, 720); if (r.yMax > o.yMax - (p != root ? 12 : 0) || r.xMax > o.xMax + 1 || r.yMin < o.yMin || r.xMin < o.xMin) bad.Add($"밖으로 [{t.text}] {r}"); }
            var bs = root.GetComponentsInChildren<Button>(); for (int i = 0; i < bs.Length; i++) for (int j = i + 1; j < bs.Length; j++) { var a = Of((RectTransform)bs[i].transform); var b = Of((RectTransform)bs[j].transform); a.xMin += 2; a.xMax -= 2; a.yMin += 2; a.yMax -= 2; if (a.Overlaps(b)) bad.Add($"단추 겹침 {bs[i].name} {bs[j].name}"); } var ts = root.GetComponentsInChildren<Text>().Where(t => t.transform.parent.GetComponent<Button>() == null && t.text != "").Select(t => (t, r: Of(t.rectTransform))).ToList(); foreach (var (t, r) in ts) foreach (var b in bs) if (Of((RectTransform)b.transform) is var q && r.yMin + 3 < q.yMax && r.yMax - 3 > q.yMin && Wide(t, r) is var v && v.xMin < q.xMax - 2 && v.xMax > q.xMin + 2) bad.Add($"글과 단추 겹침 [{t.text}] {b.name}"); return bad.Count == 0 ? "" : Now + ": " + string.Join(" / ", bad.Distinct().Take(4));
        }
        static Rect Wide(Text t, Rect r) { float w = Mathf.Min(r.width, t.preferredWidth); int a = (int)t.alignment % 3; float x = a == 0 ? r.xMin : a == 1 ? r.center.x - w / 2 : r.xMax - w; return new Rect(x, r.y, w, r.height); }
        public List<Button> Choices => root.GetComponentsInChildren<Button>().Where(b => b.interactable && b.gameObject.activeInHierarchy).ToList();
    }
}
