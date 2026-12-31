Shader "Pact/Paint" {
SubShader { Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha, Zero One Pass {
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _TC;
  float br(float x, float y, float L, float s, float hf) { float hair = n(float2(y * hf + s * 3., x * .45 + s)) * .66 + n(float2(y * hf * 2.3 + s, x * .9)) * .34; float w = 1. - .10 * n(float2(x * 1.7, s)) - .16 * n(float2(x * 5. + 9., s + sign(y) * 3.)); float ed = smoothstep(w, w - .16, abs(y) + .10 * (hair - .5));
   float tip = smoothstep(0., .22, L - x - .55 * (hair - .35) * (1. - y * y * .4)); float dry = smoothstep(.0, .30, hair - .30 * smoothstep(1.2, 5.5, x) + .06); return ed * tip * dry * (.55 + .75 * hair) * smoothstep(-.12, .05, x + .1 * hair); }
  float4 frag(V2 i):SV_Target { float2 v = i.v; float4 k = i.k, z = i.z; int S = int(z.x + .5); float t = z.y, sd = z.z, hh = 0., wash = 0., edge = 0.;
   if (S == 0) { float r = length(v); if (r > 1.16) discard; float a = atan2(v.y, v.x) / 6.2832 + .5, q = frac(a + sd * .13);
    float R = .90 + .045 * sin(q * 6.2832 + sd) + .05 * (n(float2(q * 7., sd)) - .5), bw = .075 + .075 * n(float2(q * 5. + 3., sd)), ln = smoothstep(0., .20, t) * 6.6; for (int j = 0; j < 2; j++) { float x = (q + j) * 6.2832; edge = max(edge, br(x * .9, (r - R + .07 * j) / bw, ln * .9, sd, 2.5)); }
    float c = cos(sd * 2.4), s = sin(sd * 2.4); float2 p = float2(v.x * c + v.y * s, v.y * c - v.x * s); float N = 6., T = clamp((t - .10) / .86, 0., 1.) * N, m = (p.y + .95) / 1.9 * N;
    for (int l = -1; l <= 1; l++) { float jj = floor(m) + l; if (jj >= 0. && jj < N) { float yc = (jj + .5) / N * 1.9 - .95, W = sqrt(max(.02, .90 - yc * yc)), dr = frac(jj * .5) < .25 ? 1. : -1., x = p.x * dr + W, y = (m - jj - .5) * 1.62 + .16 * sin(p.x * 3. + jj * 2. + sd); hh = max(hh, br(x * 1.6, y, clamp(T - jj, 0., 1.) * (2. * W + .35) * 1.6, sd + jj * 1.7, 5.)); } }
    hh *= smoothstep(.99, .90, r); wash = .34 * smoothstep(1., .93, r) * (.55 + .6 * n(float2(p.x * 3., p.y * 9.))) * smoothstep(0., .10, t);
    float2 g = v * 9. + sd, id = floor(g); float d = length(frac(g) - .5 - .3 * (float2(h(id), h(id + 7.)) - .5)); edge = max(edge, step(.80, h(id + 3.)) * smoothstep(.20, .12, d) * step(.96, r) * step(q * .2, t) * .8); }
   else if (S == 1) { float x = (v.x * .5 + .5) * z.w, L = z.w; for (int j = 0; j < 2; j++) { float f = j * 2. - 1., y = (v.y - f * .40 + .05 * sin(x * 1.3 + sd + f)) / .58; hh = max(hh, br(x * .55, y, clamp(t * 1.06 - .05 * abs(f) - .02 * f, 0., 1.) * (L * .55 + .25), sd + f * 2.3, 4.)); edge = max(edge, br(x * .5, (v.y - f * (.86 + .03 * sin(x * 2. + sd))) / .10, smoothstep(0., .22, t) * (L * .5 + .2), sd + f + 5., 2.)); }
    float e = smoothstep(0., .10, x) * smoothstep(L, L - .18, x); hh *= e * smoothstep(.98, .90, abs(v.y)); edge *= e; wash = .34 * step(abs(v.y), .9) * e * (.55 + .6 * n(float2(x * 1.5, v.y * 6.))) * smoothstep(0., .10, t); }
   else { float r = length(v), a = frac(atan2(v.y, v.x) / 6.2832 + .75); edge = br(a * 5.6, (r - .90) / .085, t * 5.6 + .15, sd, 2.) * step(r, 1.1); wash = .22 * smoothstep(.07, .03, abs(r - .90)); }
   float mm = max(hh, edge), keep = smoothstep(1. - k.a, 1. - k.a + .25, mm * .75 + .12), al = max(smoothstep(.02, .22, mm) * .95, wash) * (k.a > .995 ? 1. : keep), hot = S == 2 ? 0. : smoothstep(.84, 1., t);
   float3 col = k.rgb * lerp(.34, 1., smoothstep(.15, 1.05, mm)) * (1. + .35 * edge); col = lerp(col, float3(1.30, .42, .20) * (.35 + .85 * mm * mm), hot * .7); al *= 1. - .96 * RTX(_TC, suv(i.px)).a; return float4(col * al, al); }
  ENDCG } } }
