// 은신처 맵. 0 그림, 1 도형, 2 어둠, 3 바닥, 4 윤곽만
Shader "Pact/Hub" { Properties { _MainTex("t", 2D) = "white" {} }
CGINCLUDE
  #include "Pact.cginc"
  sampler2D _MainTex; float4 _Tint, _Flat, _Cam; float4 _L[14]; int _N;
  float4 pic(V2 i):SV_Target { float4 c = tex2D(_MainTex, i.v); c.rgb = lerp(c.rgb * _Tint.rgb, _Flat.rgb, _Flat.a); float a = c.a * _Tint.a; return float4(c.rgb * a, a); }
  float4 shape(V2 i):SV_Target { float2 v = i.v; float4 k = i.k, z = i.z; int S = int(abs(z.x) + .5); float r = length(v), a = 1., add = z.x < 0. ? 0. : 1.; float3 c = k.rgb;
   if (S == 1) { float4 t = tex2D(_MainTex, v * .5 + .5); c *= t.rgb; a = t.a; }
   else if (S == 2) { float2 q = v * (z.yz + z.w + 1.5); float A = length(q / z.yz), B = length(q / (z.yz * z.yz)), d = abs(A * (A - 1.) / max(B, 1e-4)); a = smoothstep(z.w + .7, z.w - .7, d); }
   else if (S == 3) a = smoothstep(1., z.y, r);
   else if (S == 4) a = saturate(1. - r);
   else if (S == 5) a = 1.;
   else if (S == 6) a = smoothstep(1., .55, abs(v.y));
   else if (S == 7) a = saturate(.5 + v.y * .5);
   a *= k.a; return float4(c * a, a * add); }
  float4 dark(V2 i):SV_Target { float a = 1.; for (int j = 0; j < _N; j++) a *= 1. - .95 * saturate(1. - length(i.px - _L[j].xy) / _L[j].z); a *= .60; return float4(float3(.027, .016, .063) * a, a); }
  // 화면의 점을 맵 위의 점으로 되돌린다. _Cam = 카메라 x, y, 맵 너비, 높이
  float4 ground(V2 i):SV_Target { float u = i.px.y - 405., d = -u * 1150. / (1150. + u), k = 1150. / (1150. + d); float2 w = float2(_Cam.x + (i.px.x - 640.) / k, _Cam.y - d) / _Cam.zw; if (any(w < 0.) || any(w > 1.)) discard; float2 q = float2(w.x, 1. - w.y); float4 c = tex2D(_MainTex, q); return float4(c.rgb * c.a, c.a); }
  float4 sil(V2 i):SV_Target { return tex2D(_MainTex, i.v).a; }
  float4 rim(V2 i):SV_Target { float a = tex2D(_MainTex, i.v).a * _Tint.a; return float4(_Tint.rgb * a, 0.); }
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always Blend One OneMinusSrcAlpha
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment pic
  ENDCG }
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment shape
  ENDCG }
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment dark
  ENDCG }
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment ground
  ENDCG }
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment sil
  ENDCG }
 Pass { CGPROGRAM
  #pragma target 3.5
  #pragma vertex vert
  #pragma fragment rim
  ENDCG }
} }
