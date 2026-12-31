// 화면 좌표는 가로 1280, 세로 720이고 y는 아래로 커진다
#include "UnityCG.cginc"
#define ST 0.7578425
#define CT 0.6524375
struct A2 { float4 p:POSITION; float2 q:TEXCOORD0; float4 c:TEXCOORD1; float4 m:TEXCOORD2; };
struct V2 { float4 pos:SV_POSITION; float2 v:TEXCOORD0; float4 k:TEXCOORD1; float4 z:TEXCOORD2; float2 px:TEXCOORD3; };
V2 vert(A2 i) { V2 o; o.pos = UnityObjectToClipPos(float4(i.p.xy, 0, 1)); o.v = i.q; o.k = i.c; o.z = i.m; o.px = i.p.xy; return o; }
float2 suv(float2 px) { return float2(px.x / 1280.0, 1.0 - px.y / 720.0); }
#define RTX(t, u) tex2Dlod(t, float4(u, 0, 0))
float h(float2 p) { p = frac(p * float2(.1031, .1030)); p += dot(p, p.yx + 33.33); return frac((p.x + p.y) * p.x * 7.13); }
float n(float2 p) { float2 i = floor(p), f = frac(p); f = f * f * (3. - 2. * f); return lerp(lerp(h(i), h(i + float2(1, 0)), f.x), lerp(h(i + float2(0, 1)), h(i + 1.), f.x), f.y); }
float fbm(float2 p) { float s = 0., a = .5; for (int i = 0; i < 3; i++) { s += a * n(p); p = p * 2.03 + 7.; a *= .5; } return s; }
float burn(float4 ds, float2 v, out float e) { e = 0; if (ds.x <= 0.) return 1.; float q = fbm(v * 7. + ds.y) * 1.15; e = smoothstep(ds.x + .13, ds.x + .01, q) * step(ds.x, q); return smoothstep(ds.x - .01, ds.x + .02, q); }
float3 sq(float3 g) { float m = max(g.r, max(g.g, g.b)); if (m < .001) return g; float3 r = g * (1. - exp(-m * .95)) / m * 1.25; return lerp(r, float3(1.2, 1.12, 1.), smoothstep(3., 9., m) * .55); }
