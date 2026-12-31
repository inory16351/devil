Shader "Pact/Post" { Properties { _MainTex("t", 2D) = "black" {} }
CGINCLUDE
  #include "Pact.cginc"
  sampler2D _MainTex, _TG, _B1, _B2; float4 _Dir, _Wave, _CC; float _Ca, _Hurt, _Fade;
  float4 pre(V2 i):SV_Target { float2 v = suv(i.px); return float4(sq(RTX(_TG, v).rgb) * .8 + max(RTX(_MainTex, v).rgb - .95, 0.) * 1.1, 1.); }
  float4 blur(V2 i):SV_Target { float2 v = suv(i.px), d = _Dir.xy; float3 s = RTX(_MainTex, v).rgb * .196; s += (RTX(_MainTex, v + d * 1.41).rgb + RTX(_MainTex, v - d * 1.41).rgb) * .297; s += (RTX(_MainTex, v + d * 3.29).rgb + RTX(_MainTex, v - d * 3.29).rgb) * .094; s += (RTX(_MainTex, v + d * 5.2).rgb + RTX(_MainTex, v - d * 5.2).rgb) * .011; return float4(s, 1.); }
  float4 fin(V2 i):SV_Target { float2 r = float2(1280., 720.), v = suv(i.px), u = v, p = (i.px - _Wave.xy) * float2(1., 1.3); float d = length(p), k = exp(-pow((d - _Wave.z) / 38., 2.)) * _Wave.w; float2 dir = p / max(d, 1.); u -= float2(dir.x, -dir.y) * k * 26. / r;
   float2 cd = (v - float2(_CC.x, 1. - _CC.y)) * _Ca; float4 m0 = RTX(_MainTex, u); float3 a = float3(RTX(_MainTex, u + cd).r, m0.g, RTX(_MainTex, u - cd).b), gl = float3(RTX(_TG, u + cd).r, RTX(_TG, u).g, RTX(_TG, u - cd).b); float oc = m0.a;
   float3 c = a + sq(gl) * (1. - .72 * oc * oc) + (RTX(_B1, v).rgb * .36 + RTX(_B2, v).rgb * .46) * (1. - .5 * oc * oc); float2 q = v - .5; c *= 1. - .62 * smoothstep(.32, .9, length(q * float2(1., 1.1))); c = lerp(c, float3(.55, .02, .04) * (.6 + c), _Hurt * smoothstep(.2, .75, length(q)));
   c = lerp(c, .72 + .28 * (1. - exp(-(c - .72) * 1.6)), step(.72, c)); return float4(c * (1. - _Fade), 1.); }
ENDCG
SubShader { Cull Off ZWrite Off ZTest Always
 Pass { CGPROGRAM
  #pragma vertex vert
  #pragma fragment pre
  ENDCG }
 Pass { CGPROGRAM
  #pragma vertex vert
  #pragma fragment blur
  ENDCG }
 Pass { CGPROGRAM
  #pragma vertex vert
  #pragma fragment fin
  ENDCG }
} }
