using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pact
{
    /// <summary>게임의 시작점. 고르는 화면을 띄우고 전투를 1초에 60번 진행한다.</summary>
    public sealed class Game : MonoBehaviour
    {
        static readonly string[] Regions = { "안식", "심판", "수명", "기록" }, Growth = { "계약 직후", "중간", "완성" };
        static readonly int[][] Ranks = { new int[10], new[] { 1, 1, 1, 1, 0, 0, 0, 0, 0, 0 }, new[] { 3, 3, 1, 3, 3, 3, 1, 3, 3, 1 } };
        static HeroGrowth Grown(int g) => g == 0 ? new HeroGrowth() : g == 1 ? new HeroGrowth { Will = 2, Dodge = 2, Parry = 2, React = 2, Dash = 1, Evade = 2, Life = 2, Charm = 3, Insight = 1, Nerve = 2, Calm = 1 } : new HeroGrowth { Will = 6, Dodge = 5, Parry = 5, React = 5, Dash = 2, Evade = 5, Life = 5, Charm = 4, Insight = 4, Nerve = 4, Calm = 4 };
        Battle battle; BattleView view; Sound sound; Screens screens; Canvas menu, pause, chart; RunChart map; EventPanel panel; Text resultText; float acc, endT, mapHold; int demon, region, stage = 1, grown; bool auto, practice; int autoN; string shotDir, tourDir; int shotEvery, monkey; float seedArg = -1; bool shotDemon, shotFoe, shotForm, shotBody; bool Skip => shotDemon && !view.DemonOut || shotFoe && !view.FoulOut || shotForm && !view.FormOut || shotBody && !view.BodyOut; Pilot pilot;

        void Awake()
        {
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 1; Art.Load(); Options.Load(); sound = new Sound(gameObject); Args(); if (EventSystem.current == null) { var e = new GameObject("EventSystem"); e.AddComponent<EventSystem>(); e.AddComponent<StandaloneInputModule>(); }
            if (tourDir != null || monkey > 0) PlayerPrefs.DeleteAll(); chart = Ui.Canvas("지도", 3); map = Shape.New<RunChart>(Ui.Stage(chart), 0, 0, 1280, 720); chart.gameObject.SetActive(false); BuildMenu(); Show(menu, false); screens = new Screens(sound, Mathf.Clamp(Screen.height, 720, 1440), tourDir != null || monkey > 0 ? 5 : 0) { Practice = () => { practice = true; screens.Visible = false; Show(menu, true); } }; screens.Fight = b => { practice = false; Begin(b); };
            if (auto) StartRun(); else { screens.Start(); if (tourDir != null) StartCoroutine(Tour()); else if (monkey > 0) StartCoroutine(Monkey()); }
        }
        // 화면 없이 확인할 때 쓰는 실행 인자: -auto -demon 0 -region 1 -grown 2 -shots 폴더 -every 30 -frames 1800, 적 한 종만 부르기 -foe 번호, 화면 훑기는 -tour 폴더, 단추를 아무거나 누르는 시험은 -monkey 횟수
        void Args()
        {
            var a = Environment.GetCommandLineArgs(); string V(string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; } int N(string k, int d) => int.TryParse(V(k), out var n) ? n : d;
            auto = Array.IndexOf(a, "-auto") >= 0; demon = N("-demon", 0); region = N("-region", 0); stage = N("-stage", 1); grown = N("-grown", 0); shotDir = V("-shots"); shotEvery = N("-every", 30); autoN = N("-frames", 1800); seedArg = N("-seed", -1); shotDemon = Array.IndexOf(a, "-demonshots") >= 0; shotFoe = Array.IndexOf(a, "-foeshots") >= 0; shotForm = Array.IndexOf(a, "-formshots") >= 0; shotBody = Array.IndexOf(a, "-bodyshots") >= 0; tourDir = V("-tour"); monkey = N("-monkey", 0); // demonshots: 악마가 나와 있는 장면만, foeshots: 적의 공격이 보이는 장면만, formshots: 악마의 형상이 나온 장면만, bodyshots: 온몸을 드러낸 장면만 찍는다
        }
        void StartRun() { practice = true; Begin(new Battle((DemonKind)demon, Ranks[grown], 0, Grown(grown), region, stage, seedArg >= 0 ? seedArg : UnityEngine.Random.value * 9000 + 1)); }
        void Begin(Battle b)
        {
            view?.Dispose(); panel?.Dispose(); battle = b; b.Deck = Art.Text.events; panel = new EventPanel(b); view = new BattleView(battle, sound, auto ? 720 : Mathf.Clamp(Screen.height, 720, 1440)); pilot = auto ? new Pilot(7) : null; map.B = battle; map.Proj = view.Project; battle.Begin(); if (auto && Array.IndexOf(Environment.GetCommandLineArgs(), "-boss") >= 0) battle.JumpToBoss(); { int q = Array.IndexOf(Environment.GetCommandLineArgs(), "-foe"); if (auto && q >= 0) battle.Only = (FoeKind)int.Parse(Environment.GetCommandLineArgs()[q + 1]); } Show(menu, false); Show(pause, false); chart.gameObject.SetActive(true); acc = 0; endT = 0;
        }
        void End(string msg) { var r = battle.Result; view.Dispose(); panel.Dispose(); panel = null; view = null; battle = null; map.B = null; chart.gameObject.SetActive(false); Show(pause, false); acc = 0; if (practice) { resultText.text = msg; Show(menu, true); } else screens.Finished(r); }
        void Update()
        {
            bool esc = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7); if (battle == null) { if (tourDir == null && monkey == 0) Outside(esc); return; }
            if (auto) { AutoStep(); return; }
            if (battle.Result.Finished) { endT += Time.unscaledDeltaTime; if (endT > 1.6f) End(battle.Result.Won ? $"보스를 쓰러뜨리고 돌아왔다. 영혼 {battle.Result.Soul}개를 얻었다." : $"쓰러졌다. 영혼 {battle.Result.Soul}개만 건졌다."); return; }
            if (esc) Show(pause, !Paused); if (Paused) return;
            if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton2)) battle.PressParry(); if (Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton0)) battle.PressDodge();
            acc += Mathf.Min(.1f, Time.unscaledDeltaTime) * 60; bool any = false; while (acc >= 1) { acc -= 1; battle.InputX = Input.GetAxisRaw("Horizontal"); battle.InputZ = Input.GetAxisRaw("Vertical"); view.Step(); any = true; if (battle.Result.Finished) break; } if (any) { view.Render(); Chart(Input.GetKey(KeyCode.Tab) || Input.GetKey(KeyCode.M) || Input.GetKey(KeyCode.JoystickButton3)); }
        }
        /// <summary>방을 옮기는 동안, 그리고 지도를 누르고 있는 동안 갈림길을 보여 준다.</summary>
        void Chart(bool hold) { float p = (float)battle.Passing; mapHold = Mathf.MoveTowards(mapHold, hold ? 1 : 0, .15f); map.Alpha = Mathf.Max(mapHold, p > 0 ? Mathf.Clamp01(p < 27 ? p / 18 : (104 - p) / 16) : 0); map.SetVerticesDirty(); }
        /// <summary>전투 밖의 화면을 60분의 1초 단위로 움직인다.</summary>
        void Outside(bool esc)
        {
            if (!screens.Visible) { if (esc) { Show(menu, false); screens.Show("타이틀"); } return; } if (esc || Input.GetKeyDown(KeyCode.JoystickButton1)) { screens.Back(); return; }
            if (screens.Now == "집" && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.JoystickButton0))) { screens.View.Use(); return; } if (screens.Now == "대화" && (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Return))) screens.SkipSpin();
            acc += Mathf.Min(.1f, Time.unscaledDeltaTime) * 60; bool any = false; while (acc >= 1) { acc -= 1; screens.Step(Input.GetAxisRaw("Horizontal"), -Input.GetAxisRaw("Vertical")); any = true; } if (any) screens.Render();
        }
        int autoF; void AutoStep()
        {
            for (int i = 0; i < shotEvery && autoF < autoN; i++, autoF++) { pilot.Drive(battle); view.Step(); }
            Chart(false); if (!Skip) view.Render(); if (shotDir != null && !Skip) { Directory.CreateDirectory(shotDir); var o = RenderTexture.active; RenderTexture.active = view.Out; var t = new Texture2D(view.Out.width, view.Out.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); RenderTexture.active = o; File.WriteAllBytes(Path.Combine(shotDir, shotForm ? $"{autoF:00000}_{view.FormAt.x:0}_{view.FormAt.y:0}.png" : $"{autoF:00000}.png"), t.EncodeToPNG()); Destroy(t); }
            if (autoF >= autoN || battle.Result.Finished) { Debug.Log($"자동 진행 끝: {autoF}프레임, 처치 {battle.Result.Kills}, 맞음 {battle.Result.Hits}, 완벽 {battle.Perfects}, 방 {battle.Layer}, 이김 {battle.Result.Won}"); Application.Quit(); }
        }

        // ---------- 화면 시험 ----------
        static Texture2D Grab() { RenderTexture.active = null; var t = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0); t.Apply(); return t; }
        IEnumerator Shot(string n, int steps = 40, float dx = 0, float dy = 0)
        {
            for (int i = 0; i < steps; i++) screens.Step(dx, dy); screens.Render(); for (int i = 0; i < 20; i++) screens.Render(); yield return new WaitForEndOfFrame(); var bad = screens.Check(); if (bad != "") Debug.LogError("화면 점검 " + n + " " + bad); Directory.CreateDirectory(tourDir); var t = Grab(); File.WriteAllBytes(Path.Combine(tourDir, n + ".png"), t.EncodeToPNG()); Destroy(t); yield return null;
        }
        static HeroGrowth Leaning(HeroGrowth w, params int[] v) { w.Lean = v; return w; }
        SaveData Sample(int lv, int d) => lv == 0 ? new SaveData { Demon = d } : lv == 1 ? new SaveData { Demon = d, Day = 9, ContractDays = 9, Soul = 420, Er = 38, Su = 32, Memory = 5, Progress = 120, Nodes = new[] { 2, 1, 1, 1, 1, 0, 0, 0, 0, 0 }, Hero = Leaning(Grown(1), 12, 3, 6, 1), Opened = new[] { 3, 1, 0, 0 }, Pick = new[] { 3, 1, 1, 1 }, Up = true, Lies = new List<string> { "7|허기|내 손가락에는 독이 있어." } } : new SaveData { Demon = d, Day = 24, ContractDays = 20, Soul = 900, Er = 82, Su = 64, Memory = 11, Progress = 900, Nodes = new[] { 3, 3, 1, 3, 2, 3, 1, 1, 0, 0 }, Hero = Leaning(Grown(1), 5, 30, 19, 44), Opened = new[] { 5, 4, 3, 1 }, Pick = new[] { 5, 4, 3, 1 }, Up = true, HasRun = true, RunHits = 6, RunOk = true, Promise = "사냥", PromiseDue = 25, Legacy = "도박", Prep = true };
        IEnumerator Tour()
        {
            while (!UnityEngine.Rendering.SplashScreen.isFinished) yield return null; yield return null; screens.Show("타이틀"); yield return Shot("00_타이틀"); int k = 1; screens.Use(Sample(0, 0)); screens.Show("집"); yield return Shot("01_집", 90, -1, .5f); foreach (int lv in new[] { 1, 2 }) { int d = lv == 1 ? demon : (demon + 2) % 10; screens.Use(Sample(lv, d)); foreach (var n in new[] { "집", "악마", "제단", "명상", "공방", "기억", "침실", "출발", "식탁", "설정", "부름" }) { if (n == "집") screens.View.Goto(lv == 1 ? "제단" : "명상"); screens.Show(n); yield return Shot($"{++k:00}_{lv}_{n}", 80);  if (n == "명상") foreach (int t in lv == 1 ? new[] { 30, 31, 12 } : new[] { 38 }) { screens.Choices.First(b => b.name == "마디" + t).onClick.Invoke(); yield return Shot($"05_{lv}_마디{t}"); } if (n == "제단") foreach (int t in new[] { 21, 25, 3 }) { screens.Choices.First(b => b.name == "마디" + t).onClick.Invoke(); yield return Shot($"04_{lv}_마디{t}"); } } }
            screens.Use(Sample(2, demon)); screens.Show("악마"); screens.Choices.First(b => b.GetComponentInChildren<Text>()?.text.StartsWith("설득") == true).onClick.Invoke(); yield return Shot("40_대화"); screens.Choices[0].onClick.Invoke(); yield return Shot("41_고름"); screens.Choices.Last().onClick.Invoke(); yield return Shot("42_돌림", 60); yield return Shot("43_결과", 150);
            var g = Sample(2, 3); g.Er = 100; screens.Use(g); screens.Show("집"); yield return Shot("44_마지막"); screens.Use(Sample(1, demon)); screens.Met(); yield return Shot("48_만난악마"); g = Sample(1, demon); screens.Use(g); screens.Hub.Dive(0); screens.Finished(new RunResult { Won = true, Soul = 160, Kills = 48, Hits = 6, Memory = 1, Altar = 1 }); yield return Shot("45_새악마"); screens.Choices[2].onClick.Invoke(); yield return Shot("46_귀환"); g = Sample(2, 4); g.Er = 90; screens.Use(g); screens.Show("끝"); yield return Shot("47_끝");
            screens.Visible = false; Begin(new Battle(DemonKind.Grudge, Ranks[1], 0, Grown(1), 0, 1, 77)); pilot = new Pilot(7); int shot = 0; for (int f = 0; f < 9000 && shot < 4 && !battle.Result.Finished; f++) { pilot.Drive(battle); view.Step(); if (shot == 0 && f == 70 || shot == 1 && battle.Locked && battle.Spot.Wave > 0 || shot == 2 && battle.Open == 40 || shot == 3 && battle.Passing == 55) { view.Render(); for (int i = 0; i < 9; i++) Chart(false); yield return new WaitForEndOfFrame(); var t = Grab(); File.WriteAllBytes(Path.Combine(tourDir, $"5{shot}_지도.png"), t.EncodeToPNG()); shot++; } }
            Begin(new Battle(DemonKind.Hunger, Ranks[1], 0, Grown(1), 2, 1, 5)); battle.JumpToBoss(); pilot = new Pilot(7); for (int f = 0; f < 330; f++) { pilot.Drive(battle); view.Step(); if (f % 110 == 109) { view.Render(); for (int i = 0; i < 9; i++) Chart(false); yield return new WaitForEndOfFrame(); var t = Grab(); File.WriteAllBytes(Path.Combine(tourDir, $"6{f / 110}_보스.png"), t.EncodeToPNG()); } }
            Begin(new Battle(DemonKind.Hunger, Ranks[2], 0, Grown(2), 0, 1, 31)); pilot = new Pilot(7); for (int f = 0; f < 12000 && battle.Event == null && !battle.Result.Finished; f++) { pilot.Drive(battle); view.Step(); } for (int j = 0; j < 2 && battle.Event != null; j++) { if (j == 1) battle.Choose(1); view.Render(); for (int i = 0; i < 9; i++) Chart(false); yield return new WaitForEndOfFrame(); var t = Grab(); File.WriteAllBytes(Path.Combine(tourDir, $"7{j}_만남.png"), t.EncodeToPNG()); }
            Debug.Log("화면 훑기 끝"); Application.Quit();
        }
        /// <summary>누를 수 있는 단추를 아무거나 누르며 막히는 화면, 넘치는 글, 예외를 찾는다. 던전은 결과만 뽑는다.</summary>
        IEnumerator Monkey()
        {
            var r = new System.Random((int)Mathf.Max(1, seedArg)); var seen = new Dictionary<string, int>(); int runs = 0, over = 0, bad = 0; screens.Fight = b => { runs++; bool w = r.NextDouble() < .75; screens.Finished(new RunResult { Won = w, Soul = 60 + r.Next(260), Kills = r.Next(70), Hits = r.Next(12), Memory = r.Next(2), Altar = r.NextDouble() < .4 ? 1 : 0, Progress = r.Next(40), Potions = r.Next(2), Er = r.Next(-6, 7), Su = r.Next(-4, 6), Lean = new[] { r.Next(5), r.Next(5), r.Next(5), r.Next(5) } }); }; screens.Practice = () => { }; screens.NewGame(); if (stage > 1) { screens.Use(Sample(2, demon)); screens.Show("집"); } // -stage 2: 잠식이 높은 상태로 시작한다
            if (grown == 9) { var bt = Ui.Text(Ui.Paper(screens.Root, 20, 20, 200, 60), "일부러 종이 밖으로 넘치게 쓴 아주 긴 글이다. 점검이 이 글을 잡아야 한다.", 20, 40, 100, 20, Color.black); screens.Now = "점검"; Debug.Log("일부러 넘친 글: " + screens.Check()); screens.Show("집"); }
            for (int i = 0; i < monkey; i++)
            {
                if (i % 40 == 0) yield return null; var n = screens.Now; seen[n] = seen.TryGetValue(n, out var v) ? v + 1 : 1; if (n == "끝") over++; if (n == "끝" && stage > 1) { screens.Use(Sample(2, r.Next(10))); screens.Show("집"); continue; } var c = screens.Choices.Where(b => b.GetComponentInChildren<Text>()?.text != "끝내기" && !(b.GetComponentInChildren<Text>()?.text == "처음 화면으로")).ToList(); if (c.Count == 0) { if (n == "대화") { for (int k = 0; k < 200 && screens.Choices.Count == 0; k++) screens.Step(0, 0); if (screens.Choices.Count > 0) continue; } Debug.LogError("막힌 화면 " + n); break; }
                var q = c[r.Next(c.Count)]; if (n == "타이틀") q = c[0]; q.onClick.Invoke(); if (i % 3 == 0) { screens.Step(0, 0); var t = screens.Check(); if (t != "" && bad++ < 12) Debug.LogError("화면 점검 " + t); } if (i % 50 == 0) screens.Render(); var g = screens.Hub.G; if (g.Er < 0 || g.Er > 100 || g.Su < 0 || g.Su > 100 || g.Soul < 0) { Debug.LogError("값이 범위를 벗어남"); break; } if (r.NextDouble() < .02) screens.Hub.G.Soul += 300;
            }
            Debug.Log($"아무 단추 누르기 끝: 던전 {runs}, 게임 오버 {over}, 점검 {bad}, {string.Join(" ", seen.Select(p => p.Key + p.Value))}"); Application.Quit();
        }
        void OnRenderImage(RenderTexture s, RenderTexture d) { Texture t = view != null && battle != null ? view.Out : screens?.World; if (t != null) Graphics.Blit(t, d); else Graphics.Blit(s, d); }
        void OnPreCull() { var c = GetComponent<Camera>(); float a = Screen.width / (float)Screen.height, b = 16f / 9; c.rect = a > b ? new Rect((1 - b / a) / 2, 0, b / a, 1) : new Rect(0, (1 - a / b) / 2, 1, a / b); GL.Clear(true, true, Color.black); }

        // ---------- 고르는 화면 ----------
        static readonly Color Bone = new Color(.91f, .86f, .77f), Dim = new Color(.62f, .56f, .50f), Panel = new Color(.10f, .08f, .09f, .96f), Btn = new Color(.17f, .13f, .15f), On = new Color(.42f, .12f, .09f);
        Canvas NewCanvas(string n, int order) { var g = new GameObject(n); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; var s = g.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1280, 720); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; g.AddComponent<GraphicRaycaster>(); return c; }
        static RectTransform Box(Transform p, float x, float y, float w, float h) { var r = new GameObject("칸").AddComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = r.anchorMax = new Vector2(.5f, .5f); r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); return r; }
        static Text Label(Transform p, string s, float x, float y, float w, float h, int size, Color c, bool bold = false, TextAnchor a = TextAnchor.MiddleCenter) { var t = Box(p, x, y, w, h).gameObject.AddComponent<Text>(); t.font = bold ? Art.Title : Art.Body; t.fontSize = size; t.color = c; t.text = s; t.alignment = a; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; return t; }
        static Button Press(Transform p, string s, float x, float y, float w, float h, Action f, int size = 22)
        {
            var r = Box(p, x, y, w, h); var i = r.gameObject.AddComponent<Image>(); i.color = Color.white; var b = r.gameObject.AddComponent<Button>(); var c = b.colors; c.normalColor = Btn; c.highlightedColor = c.selectedColor = new Color(.30f, .21f, .20f); c.pressedColor = On; c.fadeDuration = .08f; b.colors = c; b.onClick.AddListener(() => f()); Label(r, s, 0, 0, w - 12, h, size, Bone, true); return b;
        }
        void Row(Transform p, string title, float y, string[] names, Func<int> get, Action<int> set)
        {
            Label(p, title, -455, y, 150, 40, 20, Dim, false, TextAnchor.MiddleRight); var bs = new Button[names.Length]; void Mark() { for (int i = 0; i < bs.Length; i++) { var c = bs[i].colors; c.normalColor = i == get() ? On : Btn; bs[i].colors = c; } }
            for (int i = 0; i < names.Length; i++) { int k = i; bs[i] = Press(p, names[i], names.Length > 5 ? -326 + i * 79 : -290 + i * 158, y, names.Length > 5 ? 74 : 146, 48, () => { set(k); Mark(); }); } Mark();
        }
        bool Paused => pause.gameObject.activeSelf;
        /// <summary>꺼진 화면의 버튼이 키 입력을 받지 않도록 통째로 끈다.</summary>
        void Show(Canvas c, bool on) { c.gameObject.SetActive(on); EventSystem.current.SetSelectedGameObject(null); if (on) Focus(c); }
        void Focus(Canvas c) { var b = c.GetComponentInChildren<Button>(); if (b != null) EventSystem.current.SetSelectedGameObject(b.gameObject); }
        void BuildMenu()
        {
            menu = NewCanvas("고르는 화면", 10); var bg = Box(menu.transform, 0, 0, 4000, 3000).gameObject.AddComponent<Image>(); bg.color = new Color(.05f, .04f, .05f); var p = menu.transform; Label(p, "전투 연습", 0, 270, 900, 80, 48, Bone, true); resultText = Label(p, "", 0, 205, 1000, 40, 20, new Color(.86f, .55f, .32f));
            var go = Press(p, "던전으로", 0, -190, 260, 64, StartRun, 28); Row(p, "악마", 130, Array.ConvertAll(Rules.Demons, d => d.Name), () => demon, v => demon = v); Row(p, "지역", 66, Regions, () => region, v => region = v); Row(p, "단계", 2, new[] { "1", "2", "3", "4", "5" }, () => stage - 1, v => stage = v + 1); Row(p, "성장", -62, Growth, () => grown, v => grown = v);
            Label(p, "이동 WASD   패링 J 또는 왼쪽 클릭   회피 Space 또는 오른쪽 클릭   지도 Tab   멈춤 Esc", 0, -265, 1100, 40, 18, Dim); Press(p, "처음 화면으로", 0, -320, 180, 42, () => { Show(menu, false); screens.Show("타이틀"); }, 18); EventSystem.current.SetSelectedGameObject(go.gameObject);
            pause = NewCanvas("멈춤", 20); Box(pause.transform, 0, 0, 4000, 3000).gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .6f); var q = Box(pause.transform, 0, 0, 380, 260); q.gameObject.AddComponent<Image>().color = Panel; Label(q, "멈춤", 0, 85, 300, 50, 30, Bone, true); Press(q, "계속하기", 0, 15, 260, 54, () => Show(pause, false)); Press(q, "포기하고 나가기", 0, -55, 260, 54, () => { if (!practice) battle.Abandon(); End("던전에서 빠져나왔다."); }); Show(pause, false);
        }
    }

    /// <summary>화면을 확인할 때 대신 움직여 주는 자동 조작.</summary>
    public sealed class Pilot
    {
        readonly System.Random r; char next; public Pilot(int s) { r = new System.Random(s); }
        sealed class Plan { public string p; }
        Plan Of(object o) { if (o is Foe f) return (Plan)(f.Plan ?? (f.Plan = New())); if (o is Mark m) return (Plan)(m.Plan ?? (m.Plan = New())); if (o is Wave w) return (Plan)(w.Plan ?? (w.Plan = New())); var s = (Shot)o; return (Plan)(s.Plan ?? (s.Plan = New())); }
        Plan New() => new Plan { p = r.NextDouble() < .9 ? r.NextDouble() < .65 ? "p" : "d" : "x" };
        public void Drive(Battle B)
        {
            if (B.Event != null) { if (B.Picked == null) B.Choose(r.Next(B.Event.o.Length)); B.Leave(); return; }
            var P = B.P; B.InputX = B.InputZ = 0; var th = B.Threats(); double tx = Math.Cos(B.Frame * .017) * 230, tz = Math.Sin(B.Frame * .022) * 130; if (next != '\0' && P.Window > 0 && P.Window < 52 && P.T > 4) { B.PressParry(); next = '\0'; }
            if (th.Count > 0) { var t = th[0]; var q = Of(t.O); var who = t.O as Foe ?? (t.O as Mark)?.F ?? (t.O as Wave)?.F ?? ((Shot)t.O).F; if (who.NoParry && q.p == "p") q.p = "d"; if (q.p != "x" && t.T <= (q.p == "d" ? 6 : 4)) { if (q.p == "d") { B.InputX = P.X > B.Spot.X ? -.8 : .8; B.InputZ = P.Z > B.Spot.Z ? -.6 : .6; B.PressDodge(); next = 'p'; } else B.PressParry(); q.p = "x"; } return; }
            if (B.Locked) { tx += B.Spot.X; tz += B.Spot.Z; } else { var e = B.Guide(B.Frame / 900); tx = e[0]; tz = e[1]; }
            double dx = tx - P.X, dz = tz - P.Z, n = Math.Sqrt(dx * dx + dz * dz); if (n > 14) { B.InputX = dx / n; B.InputZ = dz / n; }
            if (!B.Spot.Fight && B.Spot.Done && Math.Abs(P.X - B.Spot.X) < 150 && Math.Abs(P.Z - B.Spot.Z) < 120) { double a = P.X - B.Spot.X, b = P.Z - B.Spot.Z, c = a * dz - b * dx > 0 ? 1 : -1, l = Math.Sqrt(a * a + b * b) + 1; B.InputX += -b / l * c; B.InputZ += a / l * c; } // 가운데 놓인 것을 돌아간다
        }
    }
}
