Shader "Pact/Form" { Properties { _MainTex("t", 2D) = "black" {} }
SubShader { Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha, Zero One Pass {
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  // 악마의 형상. 그림의 색은 쓰지 않고 윤곽을 잡는 틀로만 쓴다.
  // 몸은 뒤로 갈수록 풀려 흐르는 어둠이고, 앞으로 나온 얼굴과 발톱, 몸의 앞날만 빛으로 드러난다.
  sampler2D _MainTex, _TC, _TD; float4 _P, _Ey, _C, _Hero, _Amb; float _Asp, _Up, _Sp, _T;
  // v는 그림 왼쪽 위가 (0,0)이다
  float4 T(float2 u, float l) { return tex2Dlod(_MainTex, float4(saturate(u.x), 1. - saturate(u.y), 0, l)); }
  // 그림은 틀이다(도구/형상_단순하게.py). R=빛날 자리, A=몸
  float B(float2 u) { float2 b = step(0., u) * step(u, 1.); return smoothstep(.35, .62, T(u, 1.).a) * b.x * b.y; }
  float4 frag(V2 i):SV_Target { float2 v = float2(i.v.x, 1. - i.v.y); float4 p = _P; float3 c = _C.rgb / max(.35, max(_C.r, max(_C.g, _C.b))); float sd = p.w; bool U = _Up > .5; float ax = U ? 1. - v.y : 1. - v.x, cr = U ? v.x : v.y; float tm = _T * .055;
   float st = n(float2(cr * (U ? 26. : 34.) + sd, ax * 2.2 + sd)) * .65 + .35 * n(float2(cr * 90. + sd, ax * 5.));
   float in_ = smoothstep(0., .05, p.x * 1.45 - ax - .40 * st * (1. - p.x)), out_ = smoothstep(0., .05, 1. - ax + .42 * st - p.y * 1.50 + .02);
   // 뒤쪽(돌진)이나 아래쪽(솟아오름)일수록 크게 일렁이며 결을 따라 찢긴다
   float back = U ? smoothstep(.45, 1., v.y) : max(smoothstep(.72, .05, v.x), .8 * smoothstep(.72, 1., v.y)), front = U ? smoothstep(.75, .2, v.y) : smoothstep(.30, .74, v.x);
   float2 fl = U ? float2(v.x * 9., v.y * 4. + tm) : float2(v.x * 4. + tm, v.y * 9.); float2 wp = float2(fbm(fl + sd), fbm(fl * 1.3 + sd + 9.)) - .44; float2 q0 = v + wp * float2(.13, .09) * (.10 + back);
   float wisp = fbm(U ? float2(v.x * 24. + sd, v.y * 3. + tm * 1.4) : float2(v.x * 3. + tm * 1.4, v.y * 26. + sd));
   float m0 = B(q0), a = m0 * smoothstep(back * .74 - .30, back * .74 - .04, wisp), sm = 0.;
   for (int j = 1; j <= 9; j++) { float q = j / 9.; sm = max(sm, B(q0 + (U ? float2(0., -q * .07) : float2(q * (p.z * 1.5 + .05), 0.))) * step(q * .9 + .08, st * 1.35) * (1. - q * .6)); }
   float g0 = in_ * out_ * smoothstep(0., .02, 1. - v.y - .15 * n(float2(v.x * 15. + sd, sd)) - .07 * n(float2(v.x * 48., sd + 3.))), body = a * g0, tail = max(0., sm - a) * g0;
   // 날: 나아가는 쪽 가장자리에만 얇고 뜨거운 빛이 선다
   float e = .011; float2 d = U ? float2(e * .4, -e * _Asp) : float2(e, -e * _Asp * .7); float lead = U ? smoothstep(.62, .15, v.y) : smoothstep(.42, .80, v.x), rim = m0 * (1. - B(q0 + d)) * lead, edge = m0 * (1. - B(q0 + d * 2.6)) * lead;
   // 안쪽: 가장자리에서 스며든 빛이 가운데로 갈수록 가라앉는다
   float soft = T(q0, 4.).a, in2 = saturate(1.25 - soft * 1.25); float ac = smoothstep(.25, .7, T(v + wp * .012, .6).r) * m0;
   float2 qe = (q0 - _Ey.xy) * float2(_Asp, 1.); float eye = exp(-dot(qe * 34., qe * 34.)) * g0 * (1. - p.y), slit = exp(-dot(qe * float2(9., 120.), qe * float2(9., 120.))) * g0 * (1. - p.y);
   float3 hot = lerp(c, (float3)1., .55); float fade = (1. - p.y * .5);
   float3 r = (c * .035 + float3(.006, .004, .010)) * body; r += c * in2 * in2 * .26 * body; r += (c * edge * .7 + hot * 1.7 * rim) * g0 * fade; r += lerp(c, hot * 1.45, ac * ac) * ac * g0 * fade;
   r += c * tail * st * st * .5 * fade; r += c * eye * 1.3 + hot * slit * 1.6;
   // 둘레로 번지는 빛. 그림 상자의 끝에서는 사라진다
   float2 bx = smoothstep(0., .09, v) * smoothstep(0., .09, 1. - v); float halo = T(v, 5.).a * (1. - a) * bx.x * bx.y * g0; r += c * halo * .22;
   float al = body * (.96 - .25 * back) + tail * .45;
   if (_Sp > 0.) { float g1 = smoothstep(1., .55, v.y); r = (r + c * body * .05) * g1 * _Sp; al = (body * .82 + tail * .25) * g1 * _Sp; }   // 영체는 안이 비친다
   float2 w = suv(i.px); float4 D = RTX(_TD, w); float key = RTX(_TC, w).a * step(.5, D.b / max(D.a, .001)); float hm = 1. - .90 * key * smoothstep(1., .8, length((i.px - _Hero.xy) / _Hero.z * float2(1.5, 1.))); return float4(r, al) * hm; }
  ENDCG } } }
