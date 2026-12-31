// 악마의 몸에서 스며 나오는 연기. 0 흘려보내기, 1 보이기. x는 연기의 짙기, y는 악마의 빛
Shader "Pact/Aura" {
CGINCLUDE
  #include "Pact.cginc"
  sampler2D _Sil, _Old; float4 _A, _B, _Col; // _A = 시간, 세기, 악마 번호, 번쩍임  _B = 키, 그릴 너비 비율
  #define T _A.x
  #define E _A.y
  #define K _A.z
  #define F _A.w
  #define HH _B.x
  float hh(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
  float nn(float2 p) { float2 i = floor(p), q = frac(p); q = q * q * (3. - 2. * q); return lerp(lerp(hh(i), hh(i + float2(1, 0)), q.x), lerp(hh(i + float2(0, 1)), hh(i + float2(1, 1)), q.x), q.y); }
  float2 M(float2 p) { return float2((p.x - .5) * 1.9 + .5, (p.y - .80) * 1.9 + .857); }
  float m(float2 q) { float2 b = step(0., q) * step(q, 1.); return RTX(_Sil, float2(q.x, 1. - q.y)).a * b.x * b.y; }
  float2 S(float2 p) { return RTX(_Old, float2(p.x, 1. - p.y)).rg; }
  float ps(float2 p) { return nn(p * 5. + float2(0., T * .35)) * .55 + nn(p * 11. + float2(T * .3, T * .5)) * .25 + nn(p * 21. - T * .4) * .10; }
  float4 sim(V2 i):SV_Target { float2 p = i.px / float2(1280., 720.), r = p - float2(.5, .80 - HH * .26); const float d = .004; float2 cu = float2(ps(p + float2(0., d)) - ps(p - float2(0., d)), ps(p - float2(d, 0.)) - ps(p + float2(d, 0.))) / (2. * d);
   float up = .0042, sw = .0011, dk = .972, pt = 6.; float2 V = 0.;
   if (K < .5) { up = .0052 + .0022 * sin(T * 1.7); V.x = -r.x * .012 * (1. - smoothstep(-.35, 0., r.y)); }  // 허기: 숨 쉴 때마다 치솟아 위에서 모인다
   else if (K < 1.5) { up = .0024; V = float2(-r.y, r.x) * float2(.013, .012) - r * .004; sw = .0009; dk = .982; pt = 5.; }                      // 탐욕: 몸을 휘감고 돈다
   else if (K < 2.5) { float w = smoothstep(.62, .80, p.y); up = lerp(.0014, -.0022, step(.3, p.y)); V.x = sign(r.x) * w * .0045; up *= 1. - w; sw = .0006; dk = .982; pt = 4.; } // 게으름: 가라앉아 바닥으로 번진다
   else if (K < 3.5) { float b = pow(max(0., sin(T * 2.3)), 4.) * (.6 + .4 * sin(T * 3.7 + 1.)), w = nn(float2(atan2(r.y, r.x) * 3. + 9., T * .8)); V = normalize(r + 1e-4) * (.0010 + .0085 * b * w * w * 2.); up = .0014; sw = .0015; dk = .962; pt = 9.; } // 원한: 참다가 한 번씩 터진다
   else { up = .0074; sw = .0007; V.x = .0016 * sin(p.y * 11. + T * 1.1); pt = 11.; dk = .976; }                                                // 외로움: 가는 가닥으로 길게 올라간다
   float2 vel = float2(0., -up * (.55 + .75 * E)) + V * (.5 + .8 * E) + cu * sw * (.6 + .9 * E), q = S(p - vel);
   float N = K > 3.5 ? nn(float2(p.x * 30., p.y * 4. + T * .5)) : nn(p * pt * 2. + float2(0., T * .9)) * .65 + nn(p * pt * 4.5 + float2(T * .7, T * 1.2)) * .35, s = m(M(p)), pa = smoothstep(.50, .78, N);
   float2 Z = M(p); Z = float2(.5, .857) + (Z - float2(.5, .857)) / 1.32; float bg = m(Z) * smoothstep(.55, 1., E);
   float D = q.x * (dk + .012 * E) - .0032 + s * pa * (.05 + .17 * E) + bg * pa * .045; if (K > 2.5 && K < 3.5) D -= .35 * s * pa * (.05 + .17 * E); float L = q.y * (dk - .045) - .0035 + s * smoothstep(.60, .86, N) * (.05 + .26 * E);
   float2 bb = smoothstep(0., .10, p) * smoothstep(0., .10, 1. - p); D *= .6 + .4 * bb.x * bb.y; return float4(saturate(D), saturate(L), 0., 1.); }
  float4 view(V2 i):SV_Target { float2 p = float2(i.v.x, -i.v.y) * .5 + .5; const float d = .007; float2 a = S(p); float s = (a.x * 2. + S(p + float2(d, 0.)).x + S(p - float2(d, 0.)).x + S(p + float2(0., d)).x + S(p - float2(0., d)).x) / 6.;
   float2 G = float2(S(p + float2(d * 1.6, 0.)).x - S(p - float2(d * 1.6, 0.)).x, S(p + float2(0., d * 1.6)).x - S(p - float2(0., d * 1.6)).x), w = normalize(float2(.5, .80 - HH * .26) - p + 1e-4);
   float body = smoothstep(.03, .62, s), li = max(0., -dot(G, w)) * 2.6, fr = length(p - float2(.5, .80 - HH * .26)), near = exp(-fr * fr * (20. - 8. * E)); float3 c = _Col.rgb, dk = lerp(float3(.030, .020, .045), c * .16, .55);
   float3 col = dk + c * (li * (.35 + .65 * E) * (.35 + near) + pow(a.y, 1.35) * (.55 + .85 * E)) + lerp(c, float3(1., .93, .82), .6) * pow(a.y, 3.2) * E * .7;
   float2 eg = smoothstep(0., .08, p) * smoothstep(0., .08, 1. - p); float al = clamp(body * (.42 + .52 * E) + a.y * .35, 0., .96) * eg.x * eg.y; float3 gl = c * near * (.04 + .12 * E) * (1. - body * .6) * eg.x * eg.y; float4 o = float4(col * al + gl, al); o.rgb = lerp(o.rgb, c, F * near); return o * i.k.a; }
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always
 Pass { Blend One Zero
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment sim
  ENDCG }
 Pass { Blend One OneMinusSrcAlpha
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment view
  ENDCG }
} }
