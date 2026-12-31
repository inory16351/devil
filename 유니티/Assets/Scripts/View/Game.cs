using System;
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
        static HeroGrowth Grown(int g) => g == 0 ? new HeroGrowth() : g == 1 ? new HeroGrowth { Will = 2, Dodge = 2, Parry = 2, React = 2, Dash = 1, Evade = 2, Life = 2 } : new HeroGrowth { Will = 6, Dodge = 5, Parry = 5, React = 5, Dash = 2, Evade = 5, Life = 5 };
        Battle battle; BattleView view; Sound sound; Canvas menu, pause; Text resultText; GameObject firstButton; float acc, endT; int demon, region, stage = 1, grown; bool auto; int autoN; string shotDir; int shotEvery; float seedArg = -1; bool shotDemon; Pilot pilot;

        void Awake()
        {
            Application.targetFrameRate = 120; QualitySettings.vSyncCount = 1; Art.Load(); sound = new Sound(gameObject); Args(); if (EventSystem.current == null) { var e = new GameObject("EventSystem"); e.AddComponent<EventSystem>(); e.AddComponent<StandaloneInputModule>(); }
            BuildMenu(); if (auto) StartRun();
        }
        // 화면 없이 확인할 때 쓰는 실행 인자: -auto -demon 0 -region 1 -grown 2 -shots 폴더 -every 30 -frames 1800
        void Args()
        {
            var a = Environment.GetCommandLineArgs(); string V(string k) { int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; } int N(string k, int d) => int.TryParse(V(k), out var n) ? n : d;
            auto = Array.IndexOf(a, "-auto") >= 0; demon = N("-demon", 0); region = N("-region", 0); stage = N("-stage", 1); grown = N("-grown", 0); shotDir = V("-shots"); shotEvery = N("-every", 30); autoN = N("-frames", 1800); seedArg = N("-seed", -1); shotDemon = Array.IndexOf(a, "-demonshots") >= 0; // 악마가 나와 있는 장면만 찍는다
        }
        void StartRun()
        {
            view?.Dispose(); battle = new Battle((DemonKind)demon, Ranks[grown], 0, Grown(grown), region, stage, seedArg >= 0 ? seedArg : UnityEngine.Random.value * 9000 + 1); view = new BattleView(battle, sound, auto ? 720 : Mathf.Clamp(Screen.height, 720, 1440)); pilot = auto ? new Pilot(7) : null; battle.Begin(); Show(menu, false); acc = 0; endT = 0; Show(pause, false);
        }
        void Update()
        {
            if (battle == null) return;
            if (auto) { AutoStep(); return; }
            if (battle.Result.Finished) { endT += Time.unscaledDeltaTime; if (endT > 1.6f) ToMenu(battle.Result.Won ? $"보스를 쓰러뜨리고 돌아왔다. 영혼 {battle.Result.Soul}개를 얻었다." : $"쓰러졌다. 영혼 {battle.Result.Soul}개만 건졌다."); return; }
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.JoystickButton7)) Show(pause, !Paused); if (Paused) return;
            if (Input.GetKeyDown(KeyCode.J) || Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.JoystickButton2)) battle.PressParry(); if (Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.JoystickButton0)) battle.PressDodge();
            acc += Mathf.Min(.1f, Time.unscaledDeltaTime) * 60; bool any = false; while (acc >= 1) { acc -= 1; battle.InputX = Input.GetAxisRaw("Horizontal"); battle.InputZ = Input.GetAxisRaw("Vertical"); view.Step(); any = true; if (battle.Result.Finished) break; } if (any) view.Render();
        }
        int autoF; void AutoStep()
        {
            for (int i = 0; i < shotEvery && autoF < autoN; i++, autoF++) { pilot.Drive(battle); view.Step(); }
            if (!shotDemon || view.DemonOut) view.Render(); if (shotDir != null && (!shotDemon || view.DemonOut)) { Directory.CreateDirectory(shotDir); var o = RenderTexture.active; RenderTexture.active = view.Out; var t = new Texture2D(view.Out.width, view.Out.height, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); RenderTexture.active = o; File.WriteAllBytes(Path.Combine(shotDir, $"{autoF:00000}.png"), t.EncodeToPNG()); Destroy(t); }
            if (autoF >= autoN || battle.Result.Finished) { Debug.Log($"자동 진행 끝: {autoF}프레임, 처치 {battle.Result.Kills}, 맞음 {battle.Result.Hits}, 완벽 {battle.Perfects}, 방 {battle.Layer}, 이김 {battle.Result.Won}"); Application.Quit(); }
        }
        void OnRenderImage(RenderTexture s, RenderTexture d) { if (view != null && battle != null) Graphics.Blit(view.Out, d); else Graphics.Blit(s, d); }
        void OnPreCull() { var c = GetComponent<Camera>(); float a = Screen.width / (float)Screen.height, b = 16f / 9; c.rect = a > b ? new Rect((1 - b / a) / 2, 0, b / a, 1) : new Rect(0, (1 - a / b) / 2, 1, a / b); GL.Clear(true, true, Color.black); }
        void ToMenu(string msg) { view.Dispose(); view = null; battle = null; Show(pause, false); resultText.text = msg; Show(menu, true); }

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
            for (int i = 0; i < names.Length; i++) { int k = i; bs[i] = Press(p, names[i], -290 + i * 158, y, 146, 48, () => { set(k); Mark(); }); } Mark();
        }
        bool Paused => pause.gameObject.activeSelf;
        /// <summary>꺼진 화면의 버튼이 키 입력을 받지 않도록 통째로 끈다.</summary>
        void Show(Canvas c, bool on) { c.gameObject.SetActive(on); EventSystem.current.SetSelectedGameObject(null); if (on) Focus(c); }
        void Focus(Canvas c) { var b = c.GetComponentInChildren<Button>(); if (b != null) EventSystem.current.SetSelectedGameObject(b.gameObject); }
        void BuildMenu()
        {
            menu = NewCanvas("고르는 화면", 10); var bg = Box(menu.transform, 0, 0, 4000, 3000).gameObject.AddComponent<Image>(); bg.color = new Color(.05f, .04f, .05f); var p = menu.transform; Label(p, "악마 계약 게임", 0, 270, 900, 80, 54, Bone, true); resultText = Label(p, "", 0, 205, 1000, 40, 20, new Color(.86f, .55f, .32f));
            var go = Press(p, "던전으로", 0, -190, 260, 64, StartRun, 28); Row(p, "악마", 130, Array.ConvertAll(Rules.Demons, d => d.Name), () => demon, v => demon = v); Row(p, "지역", 66, Regions, () => region, v => region = v); Row(p, "단계", 2, new[] { "1", "2", "3", "4", "5" }, () => stage - 1, v => stage = v + 1); Row(p, "성장", -62, Growth, () => grown, v => grown = v);
            Label(p, "이동 WASD   패링 J 또는 왼쪽 클릭   회피 Space 또는 오른쪽 클릭   멈춤 Esc", 0, -265, 1100, 40, 18, Dim); Press(p, "끝내기", 0, -320, 140, 42, Application.Quit, 18); EventSystem.current.SetSelectedGameObject(go.gameObject);
            pause = NewCanvas("멈춤", 20); Box(pause.transform, 0, 0, 4000, 3000).gameObject.AddComponent<Image>().color = new Color(0, 0, 0, .6f); var q = Box(pause.transform, 0, 0, 380, 260); q.gameObject.AddComponent<Image>().color = Panel; Label(q, "멈춤", 0, 85, 300, 50, 30, Bone, true); Press(q, "계속하기", 0, 15, 260, 54, () => Show(pause, false)); Press(q, "포기하고 나가기", 0, -55, 260, 54, () => ToMenu("던전에서 빠져나왔다.")); Show(pause, false);
        }
    }

    /// <summary>화면을 확인할 때 대신 움직여 주는 자동 조작.</summary>
    public sealed class Pilot
    {
        readonly System.Random r; char next; public Pilot(int s) { r = new System.Random(s); }
        sealed class Plan { public string p; }
        Plan Of(object o) { if (o is Foe f) return (Plan)(f.Plan ?? (f.Plan = New())); if (o is Mark m) return (Plan)(m.Plan ?? (m.Plan = New())); var s = (Shot)o; return (Plan)(s.Plan ?? (s.Plan = New())); }
        Plan New() => new Plan { p = r.NextDouble() < .9 ? r.NextDouble() < .65 ? "p" : "d" : "x" };
        public void Drive(Battle B)
        {
            var P = B.P; B.InputX = B.InputZ = 0; var th = B.Threats(); double tx = Math.Cos(B.Frame * .017) * 230, tz = Math.Sin(B.Frame * .022) * 130; if (next != '\0' && P.Window > 0 && P.Window < 52 && P.T > 4) { B.PressParry(); next = '\0'; }
            if (th.Count > 0) { var t = th[0]; var q = Of(t.O); if (q.p != "x" && t.T <= (q.p == "d" ? 6 : 4)) { if (q.p == "d") { B.InputX = P.X > 0 ? -.8 : .8; B.InputZ = P.Z > 0 ? -.6 : .6; B.PressDodge(); next = 'p'; } else B.PressParry(); q.p = "x"; } return; }
            if (B.Cleared && B.Room.Exits.Count > 0) { var e = B.Room.Exits[B.Frame / 600 % B.Room.Exits.Count]; tx = e[0]; tz = e[1]; if (B.Node.Kind != RoomKind.Fight && B.Node.Kind != RoomKind.Boss && !B.HubUsed) { tx = 0; tz = 0; } }
            double dx = tx - P.X, dz = tz - P.Z, n = Math.Sqrt(dx * dx + dz * dz); if (n > 14) { B.InputX = dx / n; B.InputZ = dz / n; } if (B.HubUsed && Math.Abs(P.X) < 150 && Math.Abs(P.Z - 40) < 120 && tz > 40) { B.InputX = P.X >= 0 ? 1 : -1; B.InputZ = .4; }
        }
    }
}
