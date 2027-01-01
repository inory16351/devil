using System.Linq;
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pact
{
    /// <summary>켜고 끄는 설정. 다음에 켜도 그대로 남는다.</summary>
    public static class Options
    {
        public static readonly string[] Names = { "번쩍임", "화면 흔들림", "의심을 숫자로 보기", "소리" }; static readonly bool[] on = { true, true, false, true };
        public static void Load() { for (int i = 0; i < on.Length; i++) on[i] = PlayerPrefs.GetInt("opt" + i, on[i] ? 1 : 0) == 1; AudioListener.volume = on[3] ? 1 : 0; }
        public static bool Get(int i) => on[i]; public static void Flip(int i) { on[i] = !on[i]; PlayerPrefs.SetInt("opt" + i, on[i] ? 1 : 0); if (i == 3) AudioListener.volume = on[3] ? 1 : 0; }
        public static bool Flash => on[0]; public static bool Shake => on[1]; public static bool Numbers => on[2];
    }

    /// <summary>화면을 만드는 도구. 좌표는 1280x720이고 왼쪽 위가 (0, 0)이다.</summary>
    public static class Ui
    {
        public static readonly Color Ink = Art.Hex("#241a18"), Bone = Art.Hex("#e9dcc6"), Dim = Art.Hex("#a39480"), Brown = Art.Hex("#6b5a48"), Red = Art.Hex("#a81f28"), Green = Art.Hex("#2d5a3c"), Gold = Art.Hex("#f0c674"), Night = Art.Hex("#100c0e");
        public static Canvas Canvas(string n, int order)
        { var g = new GameObject(n); var c = g.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = order; var s = g.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1280, 720); s.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; g.AddComponent<GraphicRaycaster>(); return c; }
        /// <summary>화면 비율이 달라도 가운데 16:9 안에만 그린다.</summary>
        public static RectTransform Stage(Canvas c) { var r = new GameObject("무대").AddComponent<RectTransform>(); r.SetParent(c.transform, false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(.5f, .5f); r.sizeDelta = new Vector2(1280, 720); r.gameObject.AddComponent<RectMask2D>(); return r; }
        public static RectTransform Box(Transform p, float x, float y, float w, float h, string n = "칸") { var r = new GameObject(n).AddComponent<RectTransform>(); r.SetParent(p, false); r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1); r.anchoredPosition = new Vector2(x, -y); r.sizeDelta = new Vector2(w, h); return r; }
        public static Image Fill(Transform p, float x, float y, float w, float h, Color c) { var i = Box(p, x, y, w, h).gameObject.AddComponent<Image>(); i.color = c; i.raycastTarget = false; return i; }
        public static Image Pic(Transform p, string n, float x, float y, float w, float h, Color? c = null) { var i = Fill(p, x, y, w, h, c ?? Color.white); i.sprite = Art.Pic(n); return i; }
        /// <summary>비율을 지키면서 칸을 가득 채운다. 넘치는 부분은 잘린다.</summary>
        public static Image Cover(Transform p, string n, float x, float y, float w, float h, Color? c = null)
        { var b = Box(p, x, y, w, h); b.gameObject.AddComponent<RectMask2D>(); var t = Art.Hub(n); float k = Mathf.Max(w / t.width, h / t.height); return Pic(b, n, (w - t.width * k) / 2, (h - t.height * k) / 2, t.width * k, t.height * k, c); }
        /// <summary>칸 안에 맞춰 바닥에 세운다.</summary>
        public static Image Stand(Transform p, string n, float cx, float bottom, float w, float h, Color? c = null) { var t = Art.Hub(n); float k = Mathf.Min(w / t.width, h / t.height); return Pic(p, n, cx - t.width * k / 2, bottom - t.height * k, t.width * k, t.height * k, c); }
        public static RectTransform Paper(Transform p, float x, float y, float w, float h) { var i = Pic(p, "ui_paper", x, y, w, h); i.name = "종이"; i.sprite = Art.Pic("ui_paper", 95, 95); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 2.8f; i.raycastTarget = true; return i.rectTransform; }
        /// <summary>글의 높이에 맞춰 칸을 만든다.</summary>
        public static Text Text(Transform p, string s, float x, float y, float w, int size, Color c, bool bold = false, TextAnchor a = TextAnchor.UpperLeft, float h = 0)
        {
            var t = Box(p, x, y, w, h > 0 ? h : 10, "글").gameObject.AddComponent<Text>(); t.font = bold ? Art.Title : Art.Body; t.fontSize = size; t.color = c; t.alignment = a; t.lineSpacing = 1.12f; t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.text = Keep(s, w, t); if (h <= 0) t.rectTransform.sizeDelta = new Vector2(w, Mathf.Ceil(t.preferredHeight)); return t;
        }
        public static void Set(Text t, string s) { t.text = Keep(s, t.rectTransform.sizeDelta.x, t); t.rectTransform.sizeDelta = new Vector2(t.rectTransform.sizeDelta.x, Mathf.Ceil(t.preferredHeight)); }
        // 유니티의 글 상자는 한글을 글자 단위로 끊는다. 낱말이 갈라지지 않도록 직접 줄을 나눈다
        static string Keep(string s, float w, Text t)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf(' ') < 0) return s ?? ""; var g = new TextGenerator(); var st = t.GetGenerationSettings(Vector2.zero); st.horizontalOverflow = HorizontalWrapMode.Overflow; st.generateOutOfBounds = true; float k = 1 / Mathf.Max(.01f, st.scaleFactor); float Len(string q) => g.GetPreferredWidth(q, st) * k; var o = new System.Text.StringBuilder();
            foreach (var para in s.Split('\n')) { if (o.Length > 0) o.Append('\n'); string line = ""; foreach (var word in para.Split(' ')) { string q = line == "" ? word : line + " " + word; if (line != "" && Len(q) > w - 1) { o.Append(line).Append('\n'); line = word; } else line = q; } o.Append(line); } return o.ToString();
        }
        public enum Look { Red, Dark, Plain }
        public static Button Button(Transform p, string s, float x, float y, float w, float h, Look look, Action f, bool on = true, int size = 19)
        {
            var r = Box(p, x, y, w, h, "단추"); var i = r.gameObject.AddComponent<Image>(); var b = r.gameObject.AddComponent<Button>(); b.interactable = on; b.onClick.AddListener(() => f());
            if (look == Look.Plain) { i.color = Color.white; var c = b.colors; c.normalColor = new Color(1, 1, 1, 0); c.highlightedColor = c.selectedColor = new Color(1, .8f, .45f, .16f); c.pressedColor = new Color(1, .8f, .45f, .3f); c.disabledColor = new Color(0, 0, 0, 0); c.fadeDuration = 0; b.colors = c; }
            else { Sprite S(string n) => Art.Pic(n, 51, 39); i.sprite = S(!on ? "ui_button_off" : look == Look.Red ? "ui_button" : "ui_button_alt"); i.type = Image.Type.Sliced; i.pixelsPerUnitMultiplier = 2.6f; b.transition = Selectable.Transition.SpriteSwap; b.spriteState = new SpriteState { highlightedSprite = S("ui_button_on"), selectedSprite = S("ui_button_on"), pressedSprite = S("ui_button_on"), disabledSprite = S("ui_button_off") }; }
            if (s != "") Text(r, s, 10, 0, w - 20, size, look == Look.Plain ? Bone : on ? Art.Hex("#fff5e6") : Art.Hex("#d8c9b2"), look != Look.Plain, TextAnchor.MiddleCenter, h); return b;
        }
        public static void Focus(Button b) { if (b != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(b.gameObject); }
    }

    /// <summary>위에서 아래로 글을 쌓는다.</summary>
    public sealed class Column
    {
        public readonly Transform P; public float X, Y, W; public bool Light;
        public Column(Transform p, float x, float y, float w, bool light = false) { P = p; X = x; Y = y; W = w; Light = light; }
        public Text Add(string s, int size = 18, Color? c = null, bool bold = false, float gap = 8, TextAnchor a = TextAnchor.UpperLeft) { var t = Ui.Text(P, s, X, Y, W, size, c ?? (Light ? Ui.Bone : Ui.Ink), bold, a); Y += t.rectTransform.sizeDelta.y + gap; return t; }
        public Text Head(string s, int size = 23, float gap = 8) => Add(s, size, null, true, gap); public Text Small(string s, float gap = 8) => Add(s, 15, Light ? Ui.Dim : Ui.Brown, false, gap);
        public Button Button(string s, Ui.Look k, Action f, bool on = true, float h = 50, float gap = 8, int size = 18) { var b = Ui.Button(P, s, X, Y, W, h, k, f, on, size); Y += h + gap; return b; }
        public void Rule(float gap = 8) { Ui.Fill(P, X, Y, W, 1, Art.Hex("#a2926f")); Y += 1 + gap; }
        public void Knot(float gap = 8) { float w = Mathf.Min(300, W); Ui.Pic(P, "ui_knot", X + (W - w) / 2, Y, w, w * .054f); Y += w * .054f + gap; }
        /// <summary>왼쪽 이름, 가운데 점선, 오른쪽 값.</summary>
        public void Pair(string a, string b, string c = null, Color? col = null, int size = 17, float gap = 6)
        {
            var l = Ui.Text(P, a, X, Y, W, size, Light ? Ui.Bone : Ui.Ink, true); float w1 = l.preferredWidth; var r = Ui.Text(P, c ?? b, X, Y, W, size, col ?? (Light ? Ui.Bone : Ui.Ink), col.HasValue, TextAnchor.UpperRight); float w2 = r.preferredWidth; if (c != null) { var m = Ui.Text(P, b, X, Y, W - w2 - 12, size, Ui.Brown, false, TextAnchor.UpperRight); w2 += m.preferredWidth + 12; }
            float h = l.rectTransform.sizeDelta.y; for (float x = X + w1 + 8; x < X + W - w2 - 8; x += 5) Ui.Fill(P, x, Y + h * .72f, 1.6f, 1.6f, Art.Hex("#8b7758")); Y += h + gap;
        }
    }

    /// <summary>점을 이어 도형을 그리는 바탕.</summary>
    public abstract class Shape : MaskableGraphic
    {
        protected VertexHelper V; protected static Vector2 P(float x, float y) => new Vector2(x, -y); // 화면처럼 아래로 갈수록 y가 커진다
        protected override void OnPopulateMesh(VertexHelper vh) { vh.Clear(); V = vh; Paint(); }
        protected abstract void Paint();
        protected void Poly(Color c, params Vector2[] q) { int o = V.currentVertCount; foreach (var p in q) V.AddVert(p, c, Vector2.zero); for (int i = 1; i < q.Length - 1; i++) V.AddTriangle(o, o + i, o + i + 1); }
        protected void Line(Vector2 a, Vector2 b, float w, Color c) { var d = (b - a).normalized; var n = new Vector2(-d.y, d.x) * w / 2; Poly(c, a + n, b + n, b - n, a - n); }
        protected void Disc(Vector2 o, float r, Color c, int n = 28, Func<int, float> k = null) { var q = new Vector2[n + 1]; q[0] = o; int s = V.currentVertCount; V.AddVert(o, c, Vector2.zero); for (int i = 0; i < n; i++) { float a = i * 6.2832f / n, m = r * (k == null ? 1 : k(i)); V.AddVert(o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * m, c, Vector2.zero); } for (int i = 0; i < n; i++) V.AddTriangle(s, s + 1 + i, s + 1 + (i + 1) % n); }
        protected void Ring(Vector2 o, float r, float w, Color c, int n = 40) { for (int i = 0; i < n; i++) { float a = i * 6.2832f / n, b = (i + 1) * 6.2832f / n; Vector2 A = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), B = new Vector2(Mathf.Cos(b), Mathf.Sin(b)); Poly(c, o + A * (r - w / 2), o + A * (r + w / 2), o + B * (r + w / 2), o + B * (r - w / 2)); } }
        public static T New<T>(Transform p, float x, float y, float w, float h) where T : Shape { var r = Ui.Box(p, x, y, w, h, typeof(T).Name); r.gameObject.AddComponent<CanvasRenderer>(); var s = r.gameObject.AddComponent<T>(); s.raycastTarget = false; return s; }
    }

    /// <summary>스무 칸 룰렛. 칸 0이 위에 오도록 그리고 돌릴 때는 통째로 돌린다.</summary>
    public sealed class Wheel : Shape
    {
        public bool[] Win, Grab; public bool Hungry; public Color Tone = Color.red; public float R = 130, Beat;
        protected override void Paint()
        {
            Disc(Vector2.zero, R + 7, Art.Hex("#120e10"), 60); Ring(Vector2.zero, R + 6, 3, Art.Hex("#6d5b52"), 60); if (Win == null) return;
            for (int i = 0; i < Talk.Slots; i++)
            {
                Color c = i == 0 ? Art.Hex("#e8c37a") : Grab[i] ? Color.Lerp(Color.black, Art.Hex("#7a0c16"), Hungry ? Beat : 0) : Win[i] ? Tone : Art.Hex("#2f2529"); float a0 = (i - .47f) / Talk.Slots * 6.2832f - 1.5708f, a1 = (i + .47f) / Talk.Slots * 6.2832f - 1.5708f;
                for (int k = 0; k < 4; k++) { float a = Mathf.Lerp(a0, a1, k / 4f), b = Mathf.Lerp(a0, a1, (k + 1) / 4f); Vector2 A = P(Mathf.Cos(a), Mathf.Sin(a)), B = P(Mathf.Cos(b), Mathf.Sin(b)); Poly(c, A * R * .58f, A * R, B * R, B * R * .58f); if (Grab[i] && Hungry) Poly(Art.Hex("#ff3040"), A * (R - 2.5f), A * R, B * R, B * (R - 2.5f)); }
            }
        }
    }

    /// <summary>던전의 갈림길 지도와 문 위의 방 표시.</summary>
    public sealed class RunChart : Shape
    {
        public Battle B; public float Alpha; public Func<double, double, double, Vector3> Proj;
        Color A(string h, float a = 1) { var c = Art.Hex(h); c.a = a; return c; }
        static float Rn(float n) { float x = Mathf.Sin(n * 127.1f + 3) * 43758.5453f; return x - Mathf.Floor(x); }
        void Stroke(Vector2 a, Vector2 b, float w, Color c, float sd) { var d = b - a; float l = d.magnitude; var n = new Vector2(-d.y, d.x) / l; float bow = (Rn(sd) - .5f) * l * .1f; for (int i = 0; i < 5; i++) { float o = (i / 4f - .5f) * w, s = .02f + .08f * Rn(sd + i), e = .98f - .1f * Rn(sd + i + 9); var cc = c; cc.a *= .5f + .5f * Rn(sd + i * 3); Vector2 q = Vector2.zero; for (int k = 0; k <= 8; k++) { float t = Mathf.Lerp(s, e, k / 8f); var p = a + d * t + n * (o + bow * 4 * t * (1 - t)); if (k > 0) Line(q, p, w / 3.5f, cc); q = p; } } }
        void Blob(Vector2 o, float r, Color c, float sd) => Disc(o, r, c, 22, i => .9f + .16f * Rn(sd + i * 3));
        void Icon(RoomKind k, bool hard, Vector2 o, float s, Color c)
        {
            Vector2 Q(float x, float y) => o + P(x, y) * s; void L(float a, float b, float x, float y, float w = 3.4f) => Line(Q(a, b), Q(x, y), w * s, c);
            if (k == RoomKind.Fight) { foreach (int m in new[] { -1, 1 }) { L(-9 * m, -10, 9 * m, 10); L(4 * m, 11, 11 * m, 5); if (hard) Poly(c, Q(5 * m, -12), Q(11 * m, -15), Q(11 * m, -23), Q(6 * m, -18), Q(1 * m, -17)); } }
            else if (k == RoomKind.Rest) { for (int i = 0; i < 14; i++) { float a = Mathf.Lerp(.5f, 5.78f, i / 14f), b = Mathf.Lerp(.5f, 5.78f, (i + 1) / 14f); Vector2 U(float t) => Q(Mathf.Cos(t) * 12, Mathf.Sin(t) * 12); Vector2 I(float t) { float e = Mathf.Abs(t - 3.14f) / 2.64f; return Q(Mathf.Cos(t) * 12 + (1 - e * e) * 8, Mathf.Sin(t) * 12 * (1 - .12f * (1 - e))); } Poly(c, U(a), U(b), I(b), I(a)); } }
            else if (k == RoomKind.Memory) { L(-7, -12, 5, -12, 3); L(5, -12, 9, -7, 3); L(9, -7, 9, 12, 3); L(9, 12, -7, 12, 3); L(-7, 12, -7, -12, 3); L(-3, -4, 5, -4, 2.4f); L(-3, 1, 5, 1, 2.4f); L(-3, 6, 3, 6, 2.4f); }
            else if (k == RoomKind.Altar) { Ring(o, 12 * s, 3 * s, c); for (int i = 0; i < 5; i++) { float a = i * 2.513f - 1.571f, b = a + 2.513f; L(Mathf.Cos(a) * 11, Mathf.Sin(a) * 11, Mathf.Cos(b) * 11, Mathf.Sin(b) * 11, 2.2f); } }
            else if (k == RoomKind.Event) { L(0, 13, 0, 1); L(0, 1, -10, -11); L(0, 1, 10, -11); Poly(c, Q(-15, -7), Q(-13, -16), Q(-4, -13)); Poly(c, Q(15, -7), Q(13, -16), Q(4, -13)); } // 갈라지는 길
            else { Poly(c, Q(-14, 9), Q(-15, -9), Q(-7, -1), Q(-5, 9)); Poly(c, Q(-7, 9), Q(-7, -1), Q(0, -13), Q(7, -1), Q(7, 9)); Poly(c, Q(5, 9), Q(7, -1), Q(15, -9), Q(14, 9)); }
        }
        // 스테이지 하나의 필드와 길. 작은 지도와 큰 지도가 함께 쓴다
        void Stage(Vector2 o, float k, float a, float ic)
        {
            var R = B.Room; float sd = (float)(B.RunSeed % 977); double x0 = R.Fields.Min(f => f.X), x1 = R.Fields.Max(f => f.X), z0 = R.Fields.Min(f => f.Z), z1 = R.Fields.Max(f => f.Z), cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; Vector2 At(double x, double z) => o + P((float)(x - cx) * k, (float)(cz - z) * k * .9f);
            void Way(Vector2 p, Vector2 q, bool on, float n) { Color c = A(on ? "#8a7468" : "#4a4048", a); float w = (ic > 1 ? 13 : 9) * ic; Line(p, q, w, c); Disc(q, w / 2, c, 12); }
            for (int i = 0; i < R.Fields.Count; i++) { var f = R.Fields[i]; if (f.From < 0) continue; var g = R.Fields[f.From]; bool on = f.Seen || g.Done; Way(At(g.X, g.Z), At(f.Bend[0], f.Bend[1]), on, sd + i); Way(At(f.Bend[0], f.Bend[1]), At(f.X, f.Z), on, sd + i + 50); }
            var last = R.Fields.Last(f => f.Fight); foreach (var e in R.Exits) { Way(At(last.X, last.Z), At(e[0], e[1] + 120), B.Open > 0, sd + 90); var q = At(e[0], e[1] + 120); Ring(q, 9 * ic, 3.4f * ic, A(B.Open > 0 ? "#f0b04a" : "#5a4d56", a)); }
            for (int i = 0; i < R.Fields.Count; i++)
            {
                var f = R.Fields[i]; bool here = f == B.Spot, known = f.Seen || f.Done || R.Fields.Any(g => g.Done && (f.From == R.Fields.IndexOf(g) || g.From == i)) || !f.Fight && f.From >= 0 && R.Fields[f.From].Done; var q = At(f.X, f.Z); float r = (float)f.A * k * .74f; string c = f.Done && f.Fight ? "#6e1b22" : here ? "#6b5a52" : known ? "#4a3f48" : "#2a242b";
                int n = 26; Vector2 U(int t) { float w = t * 6.2832f / n, m = .9f + .16f * Rn(sd + i * 7 + t % n * 3); return q + P(Mathf.Cos(w) * r * m, Mathf.Sin(w) * r * .6f * m); } for (int t = 0; t < n; t++) Poly(A(c, a), q, U(t), U(t + 1)); if (known || here) Icon(f.Kind, false, q, ic * (f.Kind == RoomKind.Boss ? 1.3f : 1), A(f.Done ? "#c9a49a" : "#ead9b8", a));
            }
            var me = At(B.P.X, B.P.Z); Poly(A("#1a1216", a), me + P(0, -11) * ic, me + P(9, 0) * ic, me + P(0, 11) * ic, me + P(-9, 0) * ic); Poly(A("#ffcf6a", a), me + P(0, -7.5f) * ic, me + P(6, 0) * ic, me + P(0, 7.5f) * ic, me + P(-6, 0) * ic);
        }
        // 몇 번째 웨이브인지 화면 위쪽의 불꽃으로 알린다
        void Waves()
        {
            if (!B.Locked) return; int n = B.Spot.Waves.Length; for (int i = 0; i < n; i++) { var o = P(640 + (i - (n - 1) / 2f) * 34, 40); bool on = i <= B.Spot.Wave; float s = i == B.Spot.Wave ? 1.25f : 1; Poly(A("#120c12", .8f), o + P(0, -15 * s), o + P(11 * s, 0), o + P(0, 15 * s), o + P(-11 * s, 0)); Poly(A(on ? i == B.Spot.Wave ? "#f0b04a" : "#a02a2c" : "#3f363e"), o + P(0, -10 * s), o + P(7 * s, 0), o + P(0, 10 * s), o + P(-7 * s, 0)); }
            var b = B.Boss; if (b == null) return; float w = 210, y = 74, k = Mathf.Clamp01((float)(b.Hp / b.MaxHp)); // 보스의 체력. 글자 없이 막대만 둔다
            Poly(A("#120c12", .85f), P(640 - w - 14, y), P(640 - w, y - 9), P(640 + w, y - 9), P(640 + w + 14, y), P(640 + w, y + 9), P(640 - w, y + 9)); if (k > 0) Poly(A("#b3202a"), P(640 - w * k - 7, y), P(640 - w * k, y - 5), P(640 + w * k, y - 5), P(640 + w * k + 7, y), P(640 + w * k, y + 5), P(640 - w * k, y + 5));
        }
        // 싸움이 없을 때 다음 길을 가리키는 표시. 주인공 둘레에 작은 화살촉으로 뜬다
        void Way()
        {
            if (B.Locked || B.Passing > 0) return; var t = B.Guide(); double dx = t[0] - B.P.X, dz = t[1] - B.P.Z, n = M.Hypot(dx, dz); if (n < 200) return; var p = Proj(B.P.X, 2, B.P.Z); var q = Proj(B.P.X + dx / n * 120, 2, B.P.Z + dz / n * 120); var u = new Vector2(q.x - p.x, q.y - p.y); float l = u.magnitude; if (l < 1) return; u /= l; float bob = 4 * Mathf.Sin(Time.time * 4); var o = P(q.x + u.x * bob, q.y + u.y * bob); var v = P(u.x, u.y); var w = P(-u.y, u.x); Poly(A("#f0b04a", .85f), o + v * 11, o + w * 7 - v * 5, o - v * 1, o - w * 7 - v * 5);
        }
        protected override void Paint()
        {
            if (B == null) return; var g = new Vector2(56, -92); Poly(A("#e9d7b2"), g + new Vector2(0, 10), g + new Vector2(8, 0), g + new Vector2(0, -10), g + new Vector2(-8, 0));
            if (Alpha < 1 && B.Open > 10 && B.Layer < B.Map.Count - 1) for (int i = 0; i < B.Room.Exits.Count && i < B.Node.To.Count; i++) { var e = B.Room.Exits[i]; var n = B.Map[B.Layer + 1][B.Node.To[i]]; var q = Proj(e[0], 330, e[1]); float a = Mathf.Clamp01((float)(B.Open - 10) / 20); var o = P(q.x, Mathf.Max(54, q.y)); Blob(o, 30, A("#120c12", a), i + 3); Icon(n.Kind, n.Hard, o + P(0, n.Hard ? 5 : 0), 1.15f, A(n.Hard ? "#e0452f" : "#ead9b8", a)); }
            if (Alpha < 1 && B.Passing == 0) { Waves(); Way(); { var R = B.Room; float sx = (float)(R.Fields.Max(f => f.X + f.A) - R.Fields.Min(f => f.X - f.A)), sz = (float)(R.Fields.Max(f => f.Z + f.C) - R.Fields.Min(f => f.Z - f.C)), k = Mathf.Min(.04f, 190 / sx, 105 / sz), w = sx * k / 2 + 14, h = sz * k * .45f + 20; var o = P(1256 - w, 22 + h); var q = new Vector2[20]; for (int i = 0; i < 20; i++) { float t = i * 6.2832f / 20, c0 = Mathf.Cos(t), s0 = Mathf.Sin(t); q[i] = o + P(Mathf.Sign(c0) * Mathf.Pow(Mathf.Abs(c0), .5f) * w, Mathf.Sign(s0) * Mathf.Pow(Mathf.Abs(s0), .5f) * h); } Poly(A("#0b080c", .5f), q); Stage(o, k, .95f, .62f); } }
            if (Alpha <= 0) return; Poly(A("#0b080c", Alpha), P(0, 0), P(1280, 0), P(1280, 720), P(0, 720)); var M = B.Map; float sd = (float)(B.RunSeed % 977); Vector2 At(int i, double y) => P(170 + i * (940f / (M.Count - 1)), 50 + (float)y * 190);
            for (int i = 0; i < 16; i++) { float x = Rn(sd + i) * 1100 - 60, y = Rn(sd + i + 40) * 720; Stroke(P(x, y), P(x + 260 + Rn(sd + i + 80) * 300, y + (Rn(sd + i + 120) - .5f) * 50), 70 + Rn(sd + i + 160) * 60, A(new[] { "#110c14", "#130e17", "#0f0b13" }[i % 3], Alpha), sd + i); }
            for (int i = 0; i < M.Count - 1; i++) for (int j = 0; j < M[i].Count; j++) foreach (int t in M[i][j].To) { bool done = i < B.Layer && B.Trail.Count > i + 1 && B.Trail[i] == j && B.Trail[i + 1] == t; Stroke(At(i, M[i][j].Y), At(i + 1, M[i + 1][t].Y), done ? 9 : 5, A(done ? "#b3202a" : i >= B.Layer ? "#5a4d56" : "#2c252c", Alpha), sd + i * 31 + j * 7 + t); }
            for (int i = 0; i < M.Count; i++) for (int j = 0; j < M[i].Count; j++) { var n = M[i][j]; bool here = i == B.Layer && j == B.Lane, was = i < B.Layer && B.Trail.Count > i && B.Trail[i] == j; var o = At(i, n.Y); float r = n.Kind == RoomKind.Boss ? 34 : n.Kind == RoomKind.Altar ? 30 : 25; Blob(o, here ? r + 7 : r, A(here ? "#e9d7b2" : was ? "#7a1c22" : i > B.Layer ? "#3a323a" : "#1f1a20", Alpha), sd + i * 9 + j); Icon(n.Kind, n.Hard, o + P(0, n.Hard ? 4 : 0), here ? 1.15f : n.Kind == RoomKind.Boss ? 1.25f : .95f, A(here ? "#1a1216" : was ? "#ccaaaa" : i > B.Layer ? n.Hard ? "#d8503c" : "#cdbda0" : "#4a424a", Alpha)); }
            Stage(P(640, 490), Mathf.Min(.11f, 330 / (float)(B.Room.Fields.Max(f => f.Z + f.C) - B.Room.Fields.Min(f => f.Z - f.C))), Alpha, 1.35f);
        }
    }
}
