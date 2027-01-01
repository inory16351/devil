Shader "Pact/World" {
SubShader { Cull Off ZWrite Off ZTest Always Pass {
  CGPROGRAM
  #pragma target 4.0
  #pragma vertex vert
  #pragma fragment frag
  #include "Pact.cginc"
  sampler2D _TC, _TD, _TS, _L0, _L1, _L2, _RM; float4 _Cam, _Off, _RS, _L[8], _LC[8], _GA, _GB, _SkA, _SkB, _LP[3]; int _NL, _Rg; float _Des, _Snow, _Sd, _T, _Dim;
  float RF(float2 w) { float2 u = (w + _RS.xy) / (2. * _RS.xy); return max(abs(u.x - .5), abs(u.y - .5)) > .499 ? -200. : (RTX(_RM, u).r - .5) * 400.; }
  float4 LY(sampler2D t, float2 px, float3 p, float2 s) { float2 u = float2((px.x - 640.) / p.z + p.x, (px.y - p.y) / p.z + s.y) / s; float4 c = RTX(t, float2(u.x, 1. - u.y)); c.rgb *= c.a; return c * step(0., u.y) * step(u.y, 1.); }
  float4 C(float2 u) { float4 c = RTX(_TC, u); return float4(c.rgb / max(c.a, .001), c.a); }
  float4 frag(V2 i):SV_Target { float2 r = float2(1280., 720.), px = i.px, v = suv(px);
   float2 q = (px - _Off.xy - float2(640., 392.)) / _Cam.z; float b = -q.y / 1080.; float dz = b * 1080. / max(.05, ST - b * CT); float dx = q.x / 1080. * (1080. + dz * CT); float2 w = float2(dx, dz) + _Cam.xy;
   float2 s0 = w + _Sd * float2(311., 173.), wr = s0 + 150. * (float2(fbm(s0 * .0034), fbm(s0 * .0034 + 7.)) - .5); float a1 = fbm(wr * .0042), mk = smoothstep(.40, .56, fbm(s0 * .0026 + 20.)); float rf = RF(w);
   float dirt = smoothstep(.545, .56, .62 * fbm(s0 * .0032 + 3.) + .40 * smoothstep(240., 30., rf));
   float3 stone = lerp(float3(.268, .246, .250), float3(.318, .292, .286), .5 * smoothstep(.36, .42, a1) + .5 * smoothstep(.50, .56, a1));
   if (_Rg == 1) { float2 u = (wr + 26. * (float2(n(s0 * .02), n(s0 * .02 + 5.)) - .5)) / 210., id = floor(u), f = frac(u); float d1 = 9., d2 = 9., hc = 0.; for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { float2 c = float2(x, y), k = c + float2(h(id + c), h(id + c + 31.7)) - f; float d = length(k); if (d < d1) { d2 = d1; d1 = d; hc = h(id + c + 9.); } else d2 = min(d2, d); }
    stone *= 1. + .10 * (hc - .5) * mk; stone *= 1. - .46 * smoothstep(.050, .012, d2 - d1) * mk * (.45 + .55 * smoothstep(.35, .6, n(s0 * .014))); }
   if (_Rg == 2) { float c = fbm(wr * .0021) * 15., l = abs(frac(c) - .5); stone *= 1. - .26 * smoothstep(.10, .03, l) * mk * smoothstep(.30, .55, n(s0 * .008 + 3.)); stone *= 1. + .05 * (h(float2(floor(c - .5), 3.)) - .5); }
   if (_Rg == 3) { float k = fbm(wr * .0050 + 31.), r2 = smoothstep(.585, .60, k); stone *= 1. - .40 * r2 - .12 * smoothstep(.55, .585, k) * (1. - r2); }
   float3 soil = lerp(float3(.205, .163, .137), float3(.235, .185, .15), smoothstep(.36, .54, fbm(s0 * .006))); stone *= _GA.rgb; soil *= _GB.rgb; float3 gr = lerp(stone, soil, dirt);
   if (_Snow > 0.) { float sn = smoothstep(.16, .34, fbm(s0 * .007 + 11.)), rd = fbm(wr * float2(.0022, .0062)); gr = lerp(gr, float3(.29, .335, .42) * (.93 + .05 * smoothstep(.40, .46, rd) + .06 * smoothstep(.54, .58, rd)), sn * _Snow); }
   float jag = 34. * (n(w * .017 + _Sd) - .5) + 12. * (n(w * .06 + _Sd) - .5), RL = rf + jag; float land = b >= .70 ? 0. : smoothstep(-2., 2., RL);
   gr *= 1. - .42 * smoothstep(15., 12., RL); gr = lerp(gr, float3(.10, .09, .11), smoothstep(1300., 2300., length((w - _Cam.xy) * float2(1., 1.5))) * .6);
   float3 li = float3(.70, .72, .92); for (int j = 0; j < _NL; j++) { float d = distance(w, _L[j].xy); li += _LC[j].rgb * _L[j].w * pow(max(0., 1. - d / _L[j].z), 1.7); }
   { float m0 = max(li.r, max(li.g, li.b)), st = (m0 - .92) * 1.9, fl = floor(st), qq = (fl + smoothstep(.46, .54, st - fl)) / 1.9 + .92; li *= clamp(qq / m0, .6, 1.5); } float2 sh = RTX(_TS, v).rg; li *= 1. - .40 * smoothstep(.34, .42, sh.r); gr = lerp(dot(gr, float3(.3, .59, .11)).xxx, gr, .86);
   float3 bg = gr * li; bg = lerp(bg, float3(.018, .010, .022), .92 * smoothstep(.42, .58, sh.g)); bg = lerp(bg, _SkB.rgb * .42, .55 * smoothstep(200., 1700., dz));
   if (land < 1.) { float hy = _LP[2].y; float3 sk = lerp(_SkB.rgb, _SkA.rgb, smoothstep(hy, hy - 330., px.y)); sk += _SkB.rgb * .35 * fbm(float2(px.x * .004 + _Cam.x * .0002 + _T * .0004, px.y * .012)) * smoothstep(hy - 260., hy, px.y);
    float4 q0 = LY(_L0, px, _LP[0].xyz, float2(2048., 430.)); sk = sk * (1. - q0.a) + q0.rgb; sk += _SkB.rgb * .10 * smoothstep(150., 0., abs(px.y - _LP[0].y + 20.)) * n(float2(px.x * .006 - _T * .002, 2.));
    float4 q1 = LY(_L1, px, _LP[1].xyz, float2(2048., 400.)); sk = sk * (1. - q1.a) + q1.rgb; sk += _SkB.rgb * .12 * smoothstep(110., 0., abs(px.y - _LP[1].y + 14.)) * n(float2(px.x * .008 + _T * .003, 5.));
    float4 q2 = LY(_L2, px, _LP[2].xyz, float2(2048., 340.)); sk = sk * (1. - q2.a) + q2.rgb;
    float ms = smoothstep(_LP[1].y - 70., _LP[2].y + 6., px.y + 26. * (n(float2(px.x * .007 + _Cam.x * .002 + _T * .002, px.y * .012)) - .5)); sk = lerp(sk, lerp(_SkB.rgb * .34, _SkA.rgb * .45, smoothstep(_LP[2].y, _LP[2].y + 190., px.y)), ms); sk *= .82;
    if (b < .70) { float dn = -1., pf = RL; for (int k = 1; k < 9; k++) { float2 q2w = w + float2(0., k * 24.); float f2 = RF(q2w) + 34. * (n(q2w * .017 + _Sd) - .5); if (f2 > 0. && dn < 0.) dn = (k - f2 / max(f2 - pf, 1.)) * 24.; pf = f2; }
     if (dn >= 0.) { float rk = n(float2(w.x * .030, dn * .008 + _Sd)) * .75 + .25 * n(float2(w.x * .09, dn * .02)); float3 wl = _GB.rgb * float3(.17, .14, .15) * (.62 + .42 * smoothstep(.46, .49, rk) + .55 * smoothstep(15., 11., dn)); sk = lerp(wl, sk * .8, smoothstep(100., 150., dn + 90. * (n(float2(w.x * .02, 1. + _Sd)) - .5))); } }
    bg = lerp(sk, bg, land); }
   float4 c = C(v), dt = RTX(_TD, v); dt.rgb /= max(dt.a, .001); float Lm = dt.r * 2., key = step(.5, dt.b), e = 0.; for (int m = 0; m < 8; m++) { float a = m * .7854; e += 1. - C(v + float2(cos(a), sin(a)) * 1.1 / r).a; }
   float3 col = c.rgb * lerp(float3(.66, .67, .80), float3(1.12, 1.02, .88), clamp(Lm * .8, 0., 1.05)) * lerp(.86, 1.06, key); col = lerp(col, float3(.05, .04, .05), smoothstep(.2, .7, e / 8.) * lerp(.30, .55, key)); if (distance(c.rgb, float3(1., .894, .549)) < .09) col = float3(1.7, 1.2, .55);
   // 적의 구분선: 표시가 있는 몸 바깥으로 3픽셀. 공격을 준비하면 밝게 달아오른다
   float en = 0.; for (int k9 = 0; k9 < 12; k9++) { float a9 = k9 * .5236; float2 o9 = float2(cos(a9), sin(a9)) / r; en = max(en, max(RTX(_TD, v + o9 * 2.9).g, RTX(_TD, v + o9 * 1.5).g)); } float own = RTX(_TD, v).g, ln9 = smoothstep(.22, .46, en) * (1. - smoothstep(.12, .34, own)) * (1. - key * c.a * step(own, .05)); float3 lc9 = lerp(float3(.86, .20, .15), float3(1.9, .62, .30), smoothstep(.6, .95, en)); lc9 = lerp(lc9, float3(.86, .28, 2.2), smoothstep(.64, .70, en) * (1. - smoothstep(.86, .92, en))); // 보라는 패링할 수 없는 공격
   float3 f3 = lerp(bg, col, c.a); f3 = lerp(f3, lc9, ln9 * .92); float g1 = dot(f3, float3(.3, .55, .15)); f3 = lerp(f3, g1 * float3(.55, .80, 1.25), _Des * (1. - .55 * c.a)); return float4(f3, c.a * lerp(.35, 1., key)); }
  ENDCG } } }
