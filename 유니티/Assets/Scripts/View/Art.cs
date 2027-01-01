using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pact
{
    /// <summary>Resources/Art의 그림과 뼈대 자료. 도구/유니티_내보내기.py가 만든다.</summary>
    public static class Art
    {
        [Serializable] public class Img { public string n; public float k; public int w, h, st; [NonSerialized] public Texture2D tex; }
        [Serializable] public class Joint { public string n; public float[] p; }
        [Serializable] public class HeroRigData { public string d; public Joint[] j; }
        [Serializable] public class FoeRigData { public string d; public string[] z; public Joint[] j; }
        [Serializable] public class Frames { public string n; public int f, b; public float[] m; }
        [Serializable] class Meta { public Img[] img; public HeroRigData[] hero; public FoeRigData[] foe; public Frames[] fw; public float[] eye; }

        public static readonly Dictionary<string, Img> Images = new Dictionary<string, Img>();
        public static readonly Dictionary<string, Dictionary<string, Vector2[]>> Hero = new Dictionary<string, Dictionary<string, Vector2[]>>(), Foe = new Dictionary<string, Dictionary<string, Vector2[]>>();
        public static readonly Dictionary<string, string[]> Order = new Dictionary<string, string[]>();
        public static readonly Dictionary<string, Frames> Fx = new Dictionary<string, Frames>();
        public static Vector2[] Eyes; // 악마 다섯이 여덟 자세에서 눈을 뜬 자리(그림 안의 비율)
        public static Font Body, Title;

        public static void Load()
        {
            if (Images.Count > 0) return; var m = JsonUtility.FromJson<Meta>(Resources.Load<TextAsset>("Art/meta").text);
            foreach (var i in m.img) { i.tex = Resources.Load<Texture2D>("Art/" + i.n); if (i.tex == null) Debug.LogError("그림 없음: " + i.n); Images[i.n] = i; }
            foreach (var q in m.hero) Hero[q.d] = Points(q.j); foreach (var q in m.foe) { Foe[q.d] = Points(q.j); Order[q.d] = q.z; } foreach (var q in m.fw) Fx[q.n] = q;
            foreach (var t in Resources.LoadAll<Texture2D>("Fx")) { Fx[t.name] = new Frames { n = t.name, f = 36, b = 0 }; Images["fw_" + t.name] = new Img { n = "fw_" + t.name, k = 1, w = t.width, h = t.height, tex = t }; } // 아스트라가 새로 모델링한 이펙트
            // 보스 네 명과 새로 더한 적의 부위와 관절. 도구/보스_맞추기.py와 도구/적_맞추기.py가 만든다
            foreach (string d in new[] { "Boss", "Foe" }) foreach (var q in JsonUtility.FromJson<Meta>(Resources.Load<TextAsset>(d + "/meta").text).foe) { Foe[q.d] = Points(q.j); Order[q.d] = q.z; foreach (var n in q.z) { var t = Resources.Load<Texture2D>(d + "/" + q.d + "_" + n); Images[q.d + "_" + n] = new Img { n = q.d + "_" + n, k = 1000f / t.width, w = t.width, h = t.height, st = t.width / 24, tex = t }; } }
            foreach (string n in new[] { "pillow", "bobbin", "glyph" }) { var t = Resources.Load<Texture2D>("Foe/shot_" + n); Images[n] = new Img { n = n, k = 1, w = t.width, h = t.height, st = 24, tex = t }; }
            Battle.Missing.Clear(); for (int i = 0; i < FoeRig.Names.Length; i++) if (!Foe.ContainsKey(FoeRig.Names[i] + "_F")) Battle.Missing.Add((FoeKind)i); // 그림이 아직 없는 적은 나오지 않는다
            Eyes = new Vector2[m.eye.Length / 2]; for (int i = 0; i < Eyes.Length; i++) Eyes[i] = new Vector2(m.eye[i * 2], m.eye[i * 2 + 1]);
            Text = JsonUtility.FromJson<Words>(Resources.Load<TextAsset>("Hub/text").text);
            Body = Resources.Load<Font>("Fonts/NanumMyeongjo"); Title = Resources.Load<Font>("Fonts/NanumMyeongjoBold");
        }
        // ---------- 은신처와 대화 화면 ----------
        public static Words Text; static readonly Dictionary<string, Texture2D> hub = new Dictionary<string, Texture2D>(); static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        public static Texture2D Hub(string n) { if (hub.TryGetValue(n, out var t)) return t; t = Resources.Load<Texture2D>("Hub/" + n); if (t == null) Debug.LogError("그림 없음: Hub/" + n); else Images["hub_" + n] = new Img { n = "hub_" + n, k = 1, w = t.width, h = t.height, st = Mathf.Max(24, t.height / 18), tex = t }; return hub[n] = t; }
        /// <summary>border는 늘어나지 않는 가장자리의 너비(그림 화소)다.</summary>
        public static Sprite Pic(string n, float bx = 0, float by = 0) { string k = n + bx + "," + by; if (sprites.TryGetValue(k, out var s)) return s; var t = Hub(n); return sprites[k] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, new Vector4(bx, by, bx, by)); }
        public static Color Hex(string h) => ColorUtility.TryParseHtmlString(h, out var c) ? c : Color.magenta;
        static Dictionary<string, Vector2[]> Points(Joint[] L)
        { var o = new Dictionary<string, Vector2[]>(); foreach (var j in L) { var a = new Vector2[j.p.Length / 2]; for (int i = 0; i < a.Length; i++) a[i] = new Vector2(j.p[i * 2], j.p[i * 2 + 1]); o[j.n] = a; } return o; }
        public static bool Has(string n) => Images.ContainsKey(n);
    }
}
