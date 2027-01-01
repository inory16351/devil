using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pact
{
    /// <summary>던전에서 마주친 일을 보여 주고 고르게 하는 창. 전투가 벌어지는 동안에는 뜨지 않는다.</summary>
    public sealed class EventPanel
    {
        readonly Canvas canvas; readonly RectTransform stage; RectTransform root; readonly Battle B;
        public EventPanel(Battle b) { B = b; canvas = Ui.Canvas("만남", 5); stage = Ui.Stage(canvas); b.OnEvent += Draw; Draw(); }
        public void Dispose() { B.OnEvent -= Draw; UnityEngine.Object.Destroy(canvas.gameObject); }
        void Draw()
        {
            if (root != null) { root.gameObject.SetActive(false); UnityEngine.Object.Destroy(root.gameObject); root = null; } canvas.gameObject.SetActive(B.Event != null); if (B.Event == null) return; root = Ui.Box(stage, 0, 0, 1280, 720, "만남"); var e = B.Event;
            for (int i = 0; i < 40; i++) Ui.Fill(root, 700 + i * 3, 0, i == 39 ? 463 : 3, 720, new Color(.03f, .02f, .024f, .93f * Mathf.SmoothStep(0, 1, (i + 1) / 40f))); // 대화 화면처럼 오른쪽만 어둡게 덮어 주인공이 보이게 둔다
            var c = new Column(root, 776, 190, 460, true); c.Add(e.n, 32, null, true, 6); Ui.Pic(root, "ui_knot", 776, c.Y, 300, 16); c.Y += 32; c.Add(e.s, 19, null, false, 22); Button first = null;
            if (B.Picked == null) for (int i = 0; i < e.o.Length; i++) { int k = i; var o = e.o[i]; var b = Ui.Button(root, "", 766, c.Y, 482, 58, Ui.Look.Dark, () => B.Choose(k)); Ui.Text(b.transform, o.t, 24, 0, 392, 18, Ui.Bone, false, TextAnchor.MiddleLeft, 58); Ui.Pic(b.transform, "ui_lean_" + o.l, 428, 14, 30, 30, Ui.Gold); c.Y += 66; if (i == 0) first = b; }
            else
            {
                var o = B.Picked; c.Small("「" + o.t + "」", 12); c.Add(B.Fine ? o.r : o.x, 21, null, false, 14); if (B.Gain != "") c.Add(B.Gain, 18, Ui.Gold, true, 14);
                Ui.Pic(root, "ui_lean_" + o.l, 776, c.Y, 24, 24, Ui.Gold); Ui.Text(root, Lean.Names[o.l] + " 성향이 자란다", 808, c.Y + 2, 200, 16, Ui.Dim); c.Y += 52; first = Ui.Button(root, "다시 걷는다", 766, c.Y, 200, 52, Ui.Look.Red, () => B.Leave());
            }
            EventSystem.current?.SetSelectedGameObject(null); Ui.Focus(first);
        }
    }
}
