Shader "Pact/Stroke" { Properties { _MainTex("t", 2D) = "black" {} }
SubShader { Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha, Zero One Pass {
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex, _TC, _TD; float4 _Hot, _Hero, _Amb; float _Rows;
  // 가로 6칸. 첫 장면이 왼쪽 위에 있다
  float3 fr(float f, float2 u) { float2 c = float2(fmod(f, 6.), floor(f / 6.)); float2 w = (c + u) / float2(6., _Rows); return tex2Dlod(_MainTex, float4(w.x, 1. - w.y, 0, 0)).rgb * step(f, _Rows * 6. - .5); }
  float4 frag(V2 i):SV_Target { float4 k = i.k, z = i.z; float f = floor(z.x); float2 u = clamp(float2(i.v.x * .5 + .5, .5 - i.v.y * .5), .004, .996); float3 s = lerp(fr(f, u), fr(f + 1., u), frac(z.x));
   float a = smoothstep(.04, .90, s.g), hh = clamp(s.r / max(s.g, .05), 0., 1.); float3 c = lerp(float3(.014, .008, .020), k.rgb, smoothstep(.10, .48, hh)); c = lerp(c, _Hot.rgb, smoothstep(.56, .76, hh)); c = lerp(c, float3(1.9, 1.8, 1.65), smoothstep(.80, .96, hh));
   c *= lerp(_Amb.rgb, (1.).xxx, smoothstep(.45, .85, hh)); float3 g = (k.rgb * s.b * .62 + _Hot.rgb * s.b * s.b * .18) * (1. - a); float2 w = suv(i.px); float4 D = RTX(_TD, w); float ch = RTX(_TC, w).a, key = ch * step(.5, D.b / max(D.a, .001)), m = z.y > .5 ? 1. - .96 * ch : 1. - .82 * key * smoothstep(1., .8, length((i.px - _Hero.xy) / _Hero.z * float2(1.5, 1.))); return float4((c * a + g) * m, a * m) * k.a; }
  ENDCG } } }
