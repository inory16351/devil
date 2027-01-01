Shader "Pact/Char" { Properties { _MainTex("t", 2D) = "white" {} }
SubShader { Cull Off ZWrite Off ZTest Always
 Pass { Name "Color" Blend One OneMinusSrcAlpha
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex; float4 _Tint, _Lit, _Ds; float _Cy, _Thin;
  struct O { float4 c:SV_Target0; float4 d:SV_Target1; };
  O frag(V2 i) { if (_Cy > 0. && i.px.y > _Cy + 3. * sin(i.px.x * .22) + 2. * sin(i.px.x * .46)) discard;
   float4 c = tex2D(_MainTex, i.v); float e, k = burn(_Ds, i.v, e); c.a *= k * (1. - _Thin); c.rgb *= 1. - .8 * e; O o; o.c = float4(lerp(c.rgb, _Tint.rgb, _Tint.a) * c.a, c.a); o.d = float4(_Lit.rgb * c.a, c.a); return o; }
  ENDCG }
 Pass { Name "Shadow" Blend One One BlendOp Max
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex; float4 _Tint;
  float4 frag(V2 i):SV_Target { return _Tint * tex2D(_MainTex, i.v).a; }
  ENDCG }
 Pass { Name "Ghost" Blend One OneMinusSrcAlpha
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex; float4 _Tint, _Ds;
  float4 frag(V2 i):SV_Target { float e, k = burn(_Ds, i.v, e); float a = tex2D(_MainTex, i.v).a * k; return float4(_Tint.rgb * a * (1. + e * 3.2), a * _Tint.a); }
  ENDCG }
  // 회피 잔상: 몸이 진행 방향으로 빗긴 빛줄기가 되어 풀린다. _Ds = 진행도, 씨앗, 화면 방향
 Pass { Name "Light" Blend One One, Zero One
  CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _MainTex; float4 _Tint, _Ds;
  float4 frag(V2 i):SV_Target { float2 d = _Ds.zw, q = float2(dot(i.px, d), dot(i.px, float2(-d.y, d.x))); float s = n(float2(q.x * .010 + _Ds.y, q.y * .34)) * .6 + n(float2(q.x * .022 - _Ds.y, q.y * .9)) * .4;
   float k = smoothstep(_Ds.x * .75, _Ds.x * .75 + .3, s + .12), a = tex2D(_MainTex, i.v).a * k * (.35 + 1.5 * s * s); return float4(_Tint.rgb * a + _Tint.a * a * a, 0.); }
  ENDCG }
} }
