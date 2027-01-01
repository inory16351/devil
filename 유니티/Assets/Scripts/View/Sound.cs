using System;
using System.Collections.Generic;
using UnityEngine;

namespace Pact
{
    /// <summary>임시 효과음. 시험판과 같은 식으로 소리를 직접 만든다. 나중에 녹음한 소리로 바꾸면 된다.</summary>
    public sealed class Sound
    {
        const int SR = 44100; readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>(); readonly AudioSource src; readonly System.Random rnd = new System.Random(3);
        public Sound(GameObject g)
        {
            src = g.AddComponent<AudioSource>(); src.playOnAwake = false;
            Make("swing", a => Noise(a, .13f, .3f, 700, 2400, 1.2f)); Make("good", a => { Tone(a, 860, .3f, .14f, 't'); Tone(a, 1390, .22f, .09f, 't'); Tone(a, 130, .14f, .4f, 's', 55); Noise(a, .05f, .45f, 3200, 1500, .7f); });
            Make("perfect", a => { Tone(a, 1180, .9f, .15f, 't'); Tone(a, 1873, .7f, .11f, 't'); Tone(a, 2790, .5f, .08f, 't'); Tone(a, 4120, .3f, .05f, 't'); Tone(a, 150, .22f, .55f, 's', 46); Noise(a, .06f, .6f, 5200, 2500, .7f); });
            Make("dodge", a => Noise(a, .2f, .38f, 1500, 350, .9f)); Make("just", a => { Noise(a, .45f, .35f, 300, 1900, 2); Tone(a, 90, .5f, .35f, 's', 42); Tone(a, 1560, .5f, .05f, 's', 1500); }); Make("tell", a => Tone(a, 2100, .09f, .06f, 't'));
            Make("warn", a => { Tone(a, 392, .5f, .10f, 't', 370); Tone(a, 196, .6f, .14f, 's', 185); Tone(a, 554, .35f, .05f, 't'); });
            Make("maw", a => { Noise(a, .35f, .4f, 140, 420, 1.5f); Tone(a, 70, .35f, .3f, 'w', 45); }); Make("snap", a => { Noise(a, .12f, .8f, 1800, 220, .5f); Tone(a, 95, .4f, .7f, 's', 30); Tone(a, 420, .1f, .2f, 'q', 90); }); Make("hurt", a => { Tone(a, 110, .25f, .5f, 'q', 40); Noise(a, .14f, .5f, 900, 200, .6f); });
            Make("call", a => { Tone(a, 196, .35f, .22f, 'w', 92); Tone(a, 294, .3f, .12f, 't', 146); }); Make("thud", a => { Noise(a, .12f, .5f, 420, 80, .7f); Tone(a, 74, .18f, .55f, 's', 34); }); Make("bolt", a => { Noise(a, .35f, .7f, 3800, 300, .4f); Tone(a, 70, .5f, .6f, 's', 32); }); Make("slam", a => { Noise(a, .25f, .7f, 500, 90, .6f); Tone(a, 80, .35f, .7f, 's', 34); });
            Make("throw", a => Noise(a, .12f, .25f, 2600, 900, 1.4f)); Make("chomp", a => { Noise(a, .07f, .35f, 1300, 300, .8f); Tone(a, 150, .1f, .25f, 'q', 70); }); Make("kill", a => { Noise(a, .3f, .35f, 900, 120, .8f); Tone(a, 120, .3f, .3f, 's', 40); }); Make("open", a => { Tone(a, 392, .7f, .08f, 't'); Tone(a, 523, .9f, .07f, 't'); }); Make("heal", a => Tone(a, 660, .6f, .10f, 's', 880));
        }
        public void Play(string n, float v) { if (clips.TryGetValue(n, out var c)) src.PlayOneShot(c, Mathf.Clamp01(v)); }
        void Make(string n, Action<float[]> f) { var a = new float[SR]; f(a); for (int i = 0; i < SR; i++) a[i] = Mathf.Clamp(a[i], -1, 1); var c = AudioClip.Create(n, SR, 1, SR, false); c.SetData(a, 0); clips[n] = c; }
        static void Tone(float[] a, float fr, float d, float v, char ty, float to = 0)
        {
            double ph = 0; int n = Mathf.Min(a.Length, (int)(SR * d)); for (int i = 0; i < n; i++) { float t = i / (float)n, f = to > 0 ? fr * Mathf.Pow(to / fr, t) : fr, g = v * Mathf.Pow(.0005f / v, t); ph += f / SR; float x = (float)(ph % 1), s = ty == 's' ? Mathf.Sin(x * 6.2832f) : ty == 't' ? 4 * Mathf.Abs(x - .5f) - 1 : ty == 'q' ? (x < .5f ? 1 : -1) : 2 * x - 1; a[i] += s * g; }
        }
        void Noise(float[] a, float d, float v, float f0, float f1, float Q)
        {
            int n = Mathf.Min(a.Length, (int)(SR * d)); float x1 = 0, x2 = 0, y1 = 0, y2 = 0; for (int i = 0; i < n; i++) { float t = i / (float)n, w = 6.2832f * f0 * Mathf.Pow(f1 / f0, t) / SR, al = Mathf.Sin(w) / (2 * Q), x = (float)(rnd.NextDouble() * 2 - 1) * (1 - t) * (1 - t), y = (al * x - al * x2 + 2 * Mathf.Cos(w) * y1 - (1 - al) * y2) / (1 + al); x2 = x1; x1 = x; y2 = y1; y1 = y; a[i] += y * v; }
        }
    }
}
