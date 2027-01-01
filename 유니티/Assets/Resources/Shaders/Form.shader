Shader "Pact/Form" { Properties { _MainTex("t", 2D) = "black" {} }
SubShader { Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha, Zero One Pass {
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex, _TC, _TD; float4 _P, _Ey, _C, _Hero, _Amb; float _Asp, _Up, _Sp;
  // v는 그림 왼쪽 위가 (0,0)이다
  float4 T(float2 u) { return tex2Dlod(_MainTex, float4(saturate(u.x), 1. - saturate(u.y), 0, 1)); }
  float A(float2 u) { float2 b = step(0., u) * step(u, 1.); return T(u).a * b.x * b.y; }
  float4 frag(V2 i):SV_Target { float2 v = float2(i.v.x, 1. - i.v.y); float4 p = _P; float3 c = _C.rgb; float sd = p.w; bool U = _Up > .5; float ax = U ? 1. - v.y : 1. - v.x, cr = U ? v.x : v.y; float st = n(float2(cr * (U ? 26. : 34.) + sd, ax * 2.2 + sd)) * .65 + .35 * n(float2(cr * 90. + sd, ax * 5.));
   float in_ = smoothstep(0., .05, p.x * 1.45 - ax - .40 * st * (1. - p.x)), out_ = smoothstep(0., .05, 1. - ax + .42 * st - p.y * 1.50 + .02);
   float4 s = T(v); float a = smoothstep(.35, .65, A(v)), sm = 0.; for (int j = 1; j <= 7; j++) { float q = j / 7.; sm = max(sm, A(v + (U ? float2(0., -q * .05) : float2(q * (p.z * .9 + .02), 0.))) * step(q * .9 + .08, st * 1.35)); }
   float e = .0045, rim = a * (1. - min(A(v + float2(-e, -e * _Asp)), A(v + float2(e * .4, -e * _Asp * 1.4)))); float g0 = in_ * out_ * smoothstep(0., .02, 1. - v.y - .15 * n(float2(v.x * 15. + sd, sd)) - .07 * n(float2(v.x * 48., sd + 3.))), // 아랫단은 어둠으로 찢겨 스며든다
     body = a * g0, tail = max(0., sm - a) * g0;
   float3 col = s.rgb * lerp(.85, 1.22, a); col = lerp(col, col * c * 1.1, .08); col *= lerp((float3)1., _Amb.rgb, .7); col = lerp(col, _Amb.rgb * .42, .08); col = lerp(col, c * 1.05, smoothstep(.3, .8, rim) * (.18 + .62 * smoothstep(.45, .95, U ? 1. - v.y : v.x)));
   float2 qe = (v - _Ey.xy) * float2(_Asp, 1.); float eye = exp(-dot(qe * 30., qe * 30.)) * g0 * (1. - p.y); float3 tc = lerp(float3(.030, .018, .040), c * .8, step(.86, st) * .8); float al = max(body, tail * .92); float3 r = lerp(tc, col, step(.5, body)) * al + c * eye * .9 + float3(1., .8, .7) * eye * eye * .7;
   // 영체: 안이 비치고 가장자리가 밝게 타오르며, 지나온 쪽으로 빛이 길게 끌린다
   if (_Sp > 0.) { float lum = dot(s.rgb, float3(.3, .55, .15)), e2 = .011, wide = a * (1. - min(min(A(v + float2(-e2, 0.)), A(v + float2(e2, 0.))), min(A(v + float2(0., -e2 * _Asp)), A(v + float2(0., e2 * _Asp))))); float3 hot = lerp(c, (float3)1., .45);
     float g1 = body * (.35 + .65 * smoothstep(.97, .50, v.y)); r = (col * .55 + c * (.25 + .9 * lum)) * g1 + hot * (rim * .9 + wide * .55) * g1 + c * tail * (.35 + .5 * st) * smoothstep(.97, .6, v.y) + hot * eye * 1.6; al = (body * .62 + tail * .12) * smoothstep(.97, .55, v.y); r *= _Sp; al *= _Sp; }
   float2 w = suv(i.px); float4 D = RTX(_TD, w); float key = RTX(_TC, w).a * step(.5, D.b / max(D.a, .001)); float hm = 1. - .90 * key * smoothstep(1., .8, length((i.px - _Hero.xy) / _Hero.z * float2(1.5, 1.))); return float4(r, al) * hm; }
  ENDCG } } }
