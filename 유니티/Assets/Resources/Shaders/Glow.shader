Shader "Pact/Glow" {
CGINCLUDE
  #include "Pact.cginc"
  sampler2D _TC, _TD; float _T;
  float3 heat(float x, float3 c) { return c * x * 1.2 + lerp(c, float3(1., .9, .7), .6) * x * x * .9 + pow(max(x, 0.), 5.) * 1.4; }
  float4 glow(V2 i):SV_Target { float2 v = i.v; float4 k = i.k, z = i.z; int S = int(z.x + .5); float t = z.y, sd = z.z, r = length(v), a = atan2(v.y, v.x); float3 c = 0.;
   if (S == 0) c = k.rgb * (exp(-r * r * 5.) - .0067) * step(r, 1.);
   else if (S == 1) { float x = v.x * .5 + .5, w = pow(max(x, 0.), 1.6) * smoothstep(1., .93, x), d = abs(v.y) / max(.18 + .82 * x, .01); c = (k.rgb * exp(-d * d * 3.) * (.25 + x) + lerp(k.rgb, (1.).xxx, .75) * exp(-d * d * 26.) * 2. * x * x) * w * 1.5; }
   else if (S == 5) { float s = exp(-abs(v.x) * 3.4) * exp(-abs(v.y) * (90. + 60. * abs(v.x))) + .55 * exp(-abs(v.y) * 7.) * exp(-abs(v.x) * 110.); c = (k.rgb * s * 2. + s * s * 1.6 + k.rgb * exp(-r * r * 70.) * 1.1 + exp(-r * r * 380.) * 3.) * smoothstep(1., .6, r); }
   else if (S == 8) { float y = v.y * .5 + .5, nn = fbm(float2(v.x * 2.4 + sd, y * 2. - _T * .05)), w = (1. - abs(v.x + (nn - .45) * .7 * y)) * pow(max(1. - y, 0.), .55); c = heat(smoothstep(.2, .75, w * (.55 + nn)), k.rgb) * (1. - t); }
   else if (S == 13) { float an = frac(a / 6.2832 + .75); c = k.rgb * exp(-pow((r - .92) * z.w, 2.)) * 1.6 * (step(an, t) + .13); }
   else if (S == 15) c = k.rgb * max(0., exp(-v.y * v.y * 6.) - .0025) * 1.5; // 잘게 나눈 고리의 한 마디
   else if (S == 14) { float y = v.y, p = 0., am = .42, fq = 1.6; for (int j = 0; j < 5; j++) { p += (n(float2(y * fq + sd * (j + 1.), sd + floor(t * 7.))) - .5) * am; am *= .55; fq *= 2.2; } p *= smoothstep(-1., -.75, y); float d = abs(v.x - p); c = (k.rgb * (exp(-d * 13.) * .7 + exp(-d * 46.) * 1.8) + exp(-d * 120.) * 3.) * (1. - t) * (1. - t); }
   float hide = z.w < 0. ? 1. - RTX(_TC, suv(i.px)).a * .86 : 1.; return float4(c * k.a * hide, 1.); }
  // 납작한 금화와 발밑 어둠
  float4 disc(V2 i):SV_Target { float r = length(i.v); int S = int(i.z.x + .5); if (S == 1) { float a = (1. - smoothstep(.35, 1., r + .3 * (fbm(i.v * 3. + i.z.z + _T * .01) - .4))) * i.k.a * i.z.y; return float4(float3(.014, .008, .020) * a, a); }
   float a = smoothstep(1., .92, r); float3 c = i.k.rgb * (smoothstep(.62, .70, r) * .55 + .55 + .5 * smoothstep(.3, -.6, i.v.x - i.v.y)); return float4(c * a, a) * i.k.a; }
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always
 Pass { Blend One One
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment glow
  ENDCG }
 Pass { Blend One OneMinusSrcAlpha, Zero One
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment disc
  ENDCG }
 // 발밑 그림자 원. 그림자 판에 가장 짙은 값만 남긴다
 Pass { Blend One One BlendOp Max
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  float4 frag(V2 i):SV_Target { float r = length(i.v); return i.k * max(0., exp(-r * r * 5.) - .0067); }
  ENDCG }
} }
