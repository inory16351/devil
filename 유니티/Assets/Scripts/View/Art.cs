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
            Eyes = new Vector2[m.eye.Length / 2]; for (int i = 0; i < Eyes.Length; i++) Eyes[i] = new Vector2(m.eye[i * 2], m.eye[i * 2 + 1]);
            Body = Resources.Load<Font>("Fonts/NanumMyeongjo"); Title = Resources.Load<Font>("Fonts/NanumMyeongjoBold");
        }
        static Dictionary<string, Vector2[]> Points(Joint[] L)
        { var o = new Dictionary<string, Vector2[]>(); foreach (var j in L) { var a = new Vector2[j.p.Length / 2]; for (int i = 0; i < a.Length; i++) a[i] = new Vector2(j.p[i * 2], j.p[i * 2 + 1]); o[j.n] = a; } return o; }
        public static bool Has(string n) => Images.ContainsKey(n);
    }
}
