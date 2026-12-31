// ---------- 카메라: 위에서 비스듬히 내려다본다 ----------
const W=1280,H=720,TH=.86,ST=Math.sin(TH),CT=Math.cos(TH),D=1080,CY=392;
const BZ=.54,SS=window.SS||(window.MANUAL?1:1.5),cam={x:0,z:0,zoom:BZ,ox:0,oy:0};gl.width=W*SS;gl.height=H*SS;
const proj=(x,y,z)=>{const dx=x-cam.x,dz=z-cam.z,s=D/(D+dz*CT-y*ST)*cam.zoom;return[640+dx*s+cam.ox,CY-(dz*ST+y*CT)*s+cam.oy,s]};
const g=gl.getContext('webgl2',{alpha:false,antialias:false,preserveDrawingBuffer:true});const HDR=g.getExtension('EXT_color_buffer_float');
const prog=(v,f)=>{const p=g.createProgram();for(const[t,s]of[[g.VERTEX_SHADER,v],[g.FRAGMENT_SHADER,f]]){const x=g.createShader(t);g.shaderSource(x,'#version 300 es\nprecision highp float;\n'+s);g.compileShader(x);if(!g.getShaderParameter(x,g.COMPILE_STATUS))throw Error(g.getShaderInfoLog(x));g.attachShader(p,x)}g.linkProgram(p);if(!g.getProgramParameter(p,g.LINK_STATUS))throw Error(g.getProgramInfoLog(p));const u={};return{p,u:n=>u[n]??(u[n]=g.getUniformLocation(p,n))}};
const NOISE=`float h(vec2 p){p=fract(p*vec2(.1031,.1030));p+=dot(p,p.yx+33.33);return fract((p.x+p.y)*p.x*7.13);}
float n(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+1.),f.x),f.y);}
float fbm(vec2 p){float s=0.,a=.5;for(int i=0;i<3;i++){s+=a*n(p);p=p*2.03+7.;a*=.5;}return s;}`;
const FSV='layout(location=0)in vec2 a;out vec2 v;void main(){v=a*.5+.5;gl_Position=vec4(a,0,1);}';
// 캐릭터와 소품: 색(0)과 조명 정보(1)를 함께 적는다
const VS2=`layout(location=0)in vec4 a;out vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/640.-1.,1.-a.y/360.,0,1);}`;
// ds: x=사라진 정도 y=무늬 z=빛나는 몸의 세기(PG)
const DS=`uniform vec4 ds;float burn(vec2 v,out float e){if(ds.x<=0.){e=0.;return 1.;}float q=fbm(v*7.+ds.y)*1.15;e=smoothstep(ds.x+.13,ds.x+.01,q)*step(ds.x,q);return smoothstep(ds.x-.01,ds.x+.02,q);}`;
const PM=prog(VS2,`in vec2 v;uniform float cy;uniform sampler2D t;uniform vec4 tint;uniform vec4 lit;layout(location=0)out vec4 o;layout(location=1)out vec4 d;layout(location=2)out vec4 m;uniform vec2 pri;
${NOISE}${DS}
void main(){if(cy>0.&&720.-gl_FragCoord.y/${SS.toFixed(2)}>cy+3.*sin(gl_FragCoord.x*.11)+2.*sin(gl_FragCoord.x*.23))discard;vec4 c=texture(t,v);float e,k=burn(v,e);c.a*=k;c.rgb*=1.-.8*e;o=vec4(mix(c.rgb,tint.rgb,tint.a)*c.a,c.a);d=vec4(lit.rgb*c.a,c.a);m=vec4(pri*c.a,0.,c.a);}`);
const PG=prog(VS2,`in vec2 v;uniform sampler2D t;uniform vec4 col;out vec4 o;
${NOISE}${DS}
void main(){float e,k=burn(v,e);o=col*texture(t,v).a*k*(ds.z+e*3.2);}`);
const PL=prog(FSV,`in vec2 v;out vec4 o;uniform sampler2D tC,tD,tS;uniform vec4 cam;uniform vec2 off;uniform vec4 L[8];uniform vec3 LC[8];uniform int nL;uniform float des,imp,time,snow,sd;uniform int rg;uniform vec2 hp;uniform vec3 gA,gB,skA,skB;uniform sampler2D l0,l1,l2,l3;uniform vec3 lp[4];uniform float fa;
vec4 LY(sampler2D t,vec2 px,vec3 p,vec2 s){vec2 u=vec2((px.x-640.)/p.z+p.x,(px.y-p.y)/p.z+s.y)/s;vec4 c=texture(t,u);return c*step(0.,u.y)*step(u.y,1.);}
${NOISE}
vec4 C(vec2 u){vec4 c=texture(tC,u);return vec4(c.rgb/max(c.a,.001),c.a);}
void main(){vec2 r=vec2(1280.,720.),px=vec2(v.x,1.-v.y)*r;
 vec2 q=(px-off-vec2(640.,${CY}.))/cam.z;float b=-q.y/${D}.;float dz=b*${D}./max(.05,${ST}-b*${CT});float dx=q.x/${D}.*(${D}.+dz*${CT});vec2 w=vec2(dx,dz)+cam.xy;
 // 바닥: 깨진 돌판, 흙, 마른 풀
 // 땅은 격자 없이 잡음으로 만든다. sd(씨앗값)가 바뀌면 모양과 무늬가 모두 달라진다. 무늬: 안식 눈결, 심판 갈라진 판, 수명 실 가닥, 기록 번진 잉크
 float len=length(w*vec2(1.,1.35));vec2 s0=w+sd*vec2(311.,173.),wr=s0+150.*(vec2(fbm(s0*.0034),fbm(s0*.0034+7.))-.5);float a1=fbm(wr*.0042),mk=smoothstep(.40,.56,fbm(s0*.0026+20.));
 float dirt=smoothstep(.50,.60,.62*fbm(s0*.0032+3.)+.40*smoothstep(480.,1200.,len));
 vec3 stone=mix(vec3(.268,.246,.250),vec3(.318,.292,.286),.5*smoothstep(.36,.42,a1)+.5*smoothstep(.50,.56,a1));
 if(rg==1){vec2 u=(wr+26.*(vec2(n(s0*.02),n(s0*.02+5.))-.5))/210.,id=floor(u),f=fract(u);float d1=9.,d2=9.,hc=0.;for(int y=-1;y<=1;y++)for(int x=-1;x<=1;x++){vec2 c=vec2(x,y),k=c+vec2(h(id+c),h(id+c+31.7))-f;float d=length(k);if(d<d1){d2=d1;d1=d;hc=h(id+c+9.);}else d2=min(d2,d);}
  stone*=1.+.10*(hc-.5)*mk;stone*=1.-.46*smoothstep(.050,.012,d2-d1)*mk*(.45+.55*smoothstep(.35,.6,n(s0*.014)));}
 if(rg==2){float c=fbm(wr*.0021)*15.,l=abs(fract(c)-.5);stone*=1.-.26*smoothstep(.10,.03,l)*mk*smoothstep(.30,.55,n(s0*.008+3.));stone*=1.+.05*(h(vec2(floor(c-.5),3.))-.5);}
 if(rg==3){float k=fbm(wr*.0050+31.),r2=smoothstep(.585,.60,k);stone*=1.-.40*r2-.12*smoothstep(.55,.585,k)*(1.-r2);}
 vec3 soil=mix(vec3(.205,.163,.137),vec3(.235,.185,.15),smoothstep(.36,.54,fbm(s0*.006)));stone*=gA;soil*=gB;vec3 gr=mix(stone,soil,dirt);
 if(snow>0.){float sn=smoothstep(.16,.34,fbm(s0*.007+11.)),rd=fbm(wr*vec2(.0022,.0062));gr=mix(gr,vec3(.29,.335,.42)*(.93+.05*smoothstep(.40,.46,rd)+.06*smoothstep(.54,.58,rd)),sn*snow);}
 float wx=w.x/1560.,ez=1.-pow(min(1.,abs(wx)),4.);float jag=120.*(n(vec2(w.x*.0035+sd*7.,1.))-.5)*smoothstep(1500.,900.,abs(w.x))+46.*(n(vec2(w.x*.013,3.+sd))-.5)+22.*(n(vec2(w.x*.05,8.))-.5);
 float back=775.*sqrt(sqrt(max(0.,ez)))+jag,fr0=-690.*sqrt(sqrt(max(0.,ez)))-jag;
 float land=(b>=0.70)?0.:smoothstep(back+3.,back-3.,w.y)*smoothstep(fr0-3.,fr0+3.,w.y);
 float lip=smoothstep(34.,0.,min(back-w.y,w.y-fr0));gr*=1.-.45*lip;gr+=.05*smoothstep(9.,0.,back-w.y);
 float fall=smoothstep(900.,1500.,length(w*vec2(1.,1.5)));gr=mix(gr,vec3(.10,.09,.11),fall*.6);
 vec3 li=vec3(.70,.72,.92);for(int i=0;i<nL;i++){float d=distance(w,L[i].xy);li+=LC[i]*L[i].w*pow(max(0.,1.-d/L[i].z),1.7);}
 float lum=dot(li,vec3(.33));vec2 sh=texture(tS,v).rg;li*=1.-.46*smoothstep(.12,.5,sh.r);float hat=smoothstep(.5,.95,sin((w.x+w.y*1.3)*.33+n(w*.02)*8.))*smoothstep(.75,.35,lum);gr*=1.-.0*hat;gr=mix(vec3(dot(gr,vec3(.3,.59,.11))),gr,.86);
 vec3 bg=gr*li;{vec2 dv=(v-hp)*r*vec2(1.,1.5);float ds=length(dv),an=atan(dv.y,dv.x),dry=smoothstep(88.,190.,ds/cam.z);
  // 끝으로 갈수록 물감이 마른 붓처럼 갈라지고, 몇 가닥은 형태 밖까지 끌린다
  float ha=n(vec2(an*26.,ds*.012+3.))*.62+n(vec2(an*61.,ds*.030))*.38;float g2=sh.g;vec2 bk=normalize(dv+.001)*vec2(1.,.667)/r;for(int i=1;i<4;i++)g2=max(g2,texture(tS,v-bk*float(i)*6.*cam.z).g*step(.60+.05*float(i),ha)*dry);
  float ink=smoothstep(.30,.62,g2)*smoothstep(dry*.58-.05,dry*.58+.05,ha);bg=mix(bg,vec3(.018,.010,.022),.90*ink);}   // 악마의 그림자는 따로 받아 또렷하게 칠한다
 // 멀수록 공기 색이 섞인다
 bg=mix(bg,skB*.42,.55*smoothstep(120.,1050.,dz));
 if(land<1.){float hy=lp[2].y;vec3 sk=mix(skB,skA,smoothstep(hy,hy-330.,px.y));sk+=skB*.35*fbm(vec2(px.x*.004+cam.x*.0002+time*.0004,px.y*.012))*smoothstep(hy-260.,hy,px.y);
  vec4 q0=LY(l0,px,lp[0],vec2(2048.,430.));sk=sk*(1.-q0.a)+q0.rgb;sk+=skB*.10*smoothstep(150.,0.,abs(px.y-lp[0].y+20.))*n(vec2(px.x*.006-time*.002,2.));
  vec4 q1=LY(l1,px,lp[1],vec2(2048.,400.));sk=sk*(1.-q1.a)+q1.rgb;sk+=skB*.12*smoothstep(110.,0.,abs(px.y-lp[1].y+14.))*n(vec2(px.x*.008+time*.003,5.));
  vec4 q2=LY(l2,px,lp[2],vec2(2048.,340.));sk=sk*(1.-q2.a)+q2.rgb;
  // 배경 밑동은 안개에 잠기고, 더 아래는 빈 어둠이다
  float ms=smoothstep(lp[1].y-70.,lp[2].y+6.,px.y+26.*(n(vec2(px.x*.007+cam.x*.002+time*.002,px.y*.012))-.5));sk=mix(sk,mix(skB*.34,skA*.45,smoothstep(lp[2].y,lp[2].y+190.,px.y)),ms);sk*=.82;
  // 앞쪽 땅끝 아래는 절벽
  float dn=fr0-w.y;if(b<.70&&dn>0.&&w.y<back){float rk=n(vec2(w.x*.035,dn*.006))*.7+.3*n(vec2(w.x*.11,dn*.02));sk=mix(gA*vec3(.13,.12,.15)*(.4+rk),skA*.35,smoothstep(0.,210.,dn+60.*n(vec2(w.x*.02,1.))));}
  bg=mix(sk,bg,land);}
 // 종이 캐릭터
 vec2 u=v+(vec2(n(px*.05),n(px*.05+9.))-.5)*2.4/r;vec4 c=C(u);vec4 dt=texture(tD,u);dt.rgb/=max(dt.a,.001);float Lm=dt.r*2.,side=dt.g*2.-1.,key=step(.5,dt.b),front=(dt.b-.5*key)*2.05;
 float e=0.,e2=0.;for(int i=0;i<8;i++){float a=float(i)*.7854;vec4 m=C(u+vec2(cos(a),sin(a))*1.25/r);e+=1.-m.a;e2+=step(.09,distance(m.rgb,c.rgb))*m.a;}
 float rim=clamp(c.a-C(u+vec2(side*3.2,1.8)/r).a,0.,1.);float fib=1.;
 vec3 col=c.rgb*fib;float form=Lm*mix(.55,1.,front);float ink=(smoothstep(.45,.9,sin((px.x+px.y*.8)*1.05+n(px*.04)*8.))*.4+smoothstep(.6,.95,sin((px.x-px.y*1.2)*.95+n(px*.04+5.)*8.))*.3)*smoothstep(.62,.2,form);
 ink*=1.-.85*smoothstep(.18,.05,distance(c.rgb,vec3(.98,.90,.82)));col*=mix(vec3(.60,.61,.78),vec3(1.2,1.03,.82),clamp(form,0.,1.15));col*=(1.-ink*.10)*mix(.80,1.06,key);
 col=mix(col,col*.38,clamp(e2/8.,0.,1.)*.5);col=mix(col,vec3(.05,.04,.05),smoothstep(.15,.7,e/8.)*mix(.35,.6,key));col+=vec3(.95,.62,.28)*rim*Lm*.30*smoothstep(.0,.25,dot(c.rgb,vec3(.33))+.1);
 if(distance(c.rgb,vec3(1.,.894,.549))<.09)col=vec3(1.7,1.2,.55);
 vec3 f3=mix(bg,col,c.a);float g1=dot(f3,vec3(.3,.55,.15));f3=mix(f3,g1*vec3(.55,.80,1.25),des*(1.-.55*c.a));
 f3=mix(f3,mix(vec3(.015,.01,.02),c.rgb*vec3(1.1,.75,.4)*.55,c.a),imp);{vec4 q=LY(l3,px,lp[3],vec2(2048.,210.));f3*=1.-q.a*fa;}o=vec4(f3,c.a*mix(.35,1.,key));}`);
// 유화 강도표: 물체마다 정해 둔 [붓의 세밀함, 붓 자국의 세기]를 모은다. 바닥은 싸우는 자리에서 잔잔하고 밖으로 갈수록 거칠어진다
const POM=prog(FSV,`in vec2 v;out vec4 o;uniform sampler2D tM,tL,tS,tG;uniform vec4 cam;uniform vec2 off;
void main(){vec2 q=(vec2(v.x,1.-v.y)*vec2(1280.,720.)-off-vec2(640.,${CY}.))/cam.z;float b=-q.y/${D}.,dz=b*${D}./max(.05,${ST}-b*${CT});vec2 w=vec2(q.x/${D}.*(${D}.+dz*${CT}),dz)+cam.xy;
 float e=b>=.70?1.:smoothstep(520.,1180.,length(w*vec2(1.,1.4)));vec4 m=texture(tM,v);vec2 p=m.rg+vec2(mix(.32,0.,e),mix(.30,1.,e))*(1.-m.a);
 p=mix(p,vec2(.93,.05),smoothstep(.3,.6,texture(tS,v).g)*(1.-m.a));vec3 c=texture(tL,v).rgb,f=texture(tG,v).rgb;
 p=mix(p,vec2(.92,.08),smoothstep(.20,.42,c.r-max(c.g,c.b))*(1.-e)*(1.-m.a));p=mix(p,vec2(.85,.15),smoothstep(.15,.6,max(f.r,max(f.g,f.b))));o=vec4(p,0.,1.);}`);
// 빛 이펙트: 더하기 합성
const PF=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;uniform float time;uniform sampler2D tx;
${NOISE}
vec3 heat(float x,vec3 c){return c*x*1.2+mix(c,vec3(1.,.9,.7),.6)*x*x*.9+vec3(1.)*pow(x,5.)*1.4;}
void main(){int T=int(z.x+.5);float t=z.y,sd=z.z,r=length(v),a=atan(v.y,v.x);vec3 c=vec3(0.);
 if(T==0){c=k.rgb*(exp(-r*r*5.)-.0067)*step(r,1.);}
 // 튀는 불티: 머리는 희게 달아 있고 꼬리는 식는다
 else if(T==1){float x=v.x*.5+.5;float w=pow(x,1.6)*smoothstep(1.,.93,x);float d=abs(v.y)/max(.18+.82*x,.01);c=(k.rgb*exp(-d*d*3.)*(.25+x)+mix(k.rgb,vec3(1.),.75)*exp(-d*d*26.)*2.*x*x)*w*1.5;}
 // 바닥을 훑는 충격파: 선이 아니라 바깥으로 쏠린 먼지와 열
 else if(T==2){float f1=1.-z.w*(.5+.5*t);vec2 dir=v/max(r,.001);float st=n(dir*9.+sd)*n(dir*23.+sd*2.);float fil=pow(fbm(vec2(r*7.-t*3.,0.)+dir*(6.+sd*.1)),1.6)*2.2;float front=f1*(.90+.10*n(dir*4.+sd));float body=smoothstep(front-.42,front,r)*smoothstep(front+.035,front-.01,r);float hot=exp(-pow((r-front)*24.,2.))*smoothstep(.12,.5,st*1.8);c=k.rgb*body*fil*(.35+st*1.7)+mix(k.rgb,vec3(1.),.45)*hot*1.5;c*=smoothstep(1.,.96,r);}
 // 칼날이 지나간 자리
 else if(T==3){float sp=z.w;float hd=clamp(t*3.2,0.,1.),tl=clamp((t-.18)*1.5,0.,1.);float x=(a+sp*.5)/sp;float in1=smoothstep(tl-.02,tl+.4,x)*(1.-smoothstep(hd-.03,hd+.005,x));float wd=.42*sin(3.1416*clamp(x*.9+.06,0.,1.));float rr=(r-(.97-wd))/max(wd,.01);float st=pow(n(vec2(r*46.+sd,a*1.6)),2.)*1.8+.15;c=(k.rgb*smoothstep(0.,1.,rr)*step(rr,1.02)*st*1.5+vec3(1.)*exp(-pow((r-.96)*34.,2.))*1.5)*in1*(1.-t*t);}
 else if(T==4){vec2 p=v;p.y+=.3*t;vec2 w=vec2(fbm(p*2.2+sd),fbm(p*2.2+sd+9.))-.45;float nn=fbm(p*3.4+w*2.2+vec2(sd,-t*2.6));float s=(1.-r)*1.5*(.2+nn*1.2);float x=smoothstep(t*.8+.08,t*.8+.62,s);c=heat(x,k.rgb)*(1.-t);}
 else if(T==5){float s=exp(-abs(v.x)*3.4)*exp(-abs(v.y)*(90.+60.*abs(v.x)))+.55*exp(-abs(v.y)*7.)*exp(-abs(v.x)*110.);float ray=pow(n(vec2(a*7.+sd,sd))*n(vec2(a*17.,sd*3.)),1.6)*exp(-r*4.2)*3.;c=(k.rgb*(s*2.+ray)+vec3(1.)*pow(s,2.)*1.6+k.rgb*exp(-r*r*70.)*1.1+vec3(1.)*exp(-r*r*380.)*3.)*smoothstep(1.,.6,r);}
 // 공격 예고: 달아오르는 바닥
 else if(T==6){float nn=fbm(v*5.+vec2(sd,time*.012));float fi=smoothstep(t+.03,t-.05,r+(nn-.45)*.16);float rim=exp(-pow((r-.95)*44.,2.))*(.75+.5*nn);float ed=exp(-pow((r+(nn-.45)*.16-t)*11.,2.))*step(r,.96);c=k.rgb*(rim*1.5+fi*(.10+.75*nn*nn)*step(r,.95)+ed*.9)+vec3(1.,.5,.25)*ed*nn*.9*t;c+=vec3(1.,.8,.6)*smoothstep(.86,1.,t)*(rim+fi*.35)*step(r,1.);}
 else if(T==8){float y=v.y*.5+.5;float nn=fbm(vec2(v.x*2.4+sd,y*2.-time*.05));float w=(1.-abs(v.x+(nn-.45)*.7*y))*pow(1.-y,.55);float x=smoothstep(.2,.75,w*(.55+nn));c=heat(x,k.rgb)*(1.-t);}
 // 바닥에 남는 그을린 금
 else if(T==9){float cr=1.;for(int i=0;i<2;i++){vec2 q=v*(3.2+float(i)*3.)+sd;cr=min(cr,abs(fbm(q+fbm(q*1.4)*1.3)-.44)*(5.+float(i)*2.));}float g1=exp(-cr*7.)*smoothstep(1.,.15,r+.25*n(v*4.+sd));c=heat(g1*(1.-t)*(1.-t),k.rgb)+k.rgb*exp(-r*r*7.)*.30*pow(1.-t,3.);}
 // 계약 인장: 불이 번지며 새겨진다
 else if(T==10){float an=fract(a/6.2832+.25+sd);float on=smoothstep(an*.8,an*.8+.12,t*2.6);float nn=.45+1.1*fbm(v*9.+vec2(0.,-time*.03));float l=exp(-pow((r-.90)*48.,2.))+.7*exp(-pow((r-.74)*60.,2.));vec2 p=v/.74;float tri=1e3;for(int i=0;i<5;i++){float b=float(i)*2.5133+1.5708;vec2 A=vec2(cos(b),sin(b)),B=vec2(cos(b+2.5133),sin(b+2.5133)),d=B-A;float h1=clamp(dot(p-A,d)/dot(d,d),0.,1.);tri=min(tri,length(p-A-d*h1));}l+=exp(-pow(tri*32.,2.));float gl=exp(-tri*7.)*.10*step(r,.74);float tick=step(.78,r)*step(r,.86)*step(.5,fract(a*7.64))*.7;c=heat(clamp((l+tick)*nn*.8,0.,1.2),k.rgb)*on*(1.-smoothstep(.6,1.,t+.35*(nn-.7)))+k.rgb*gl*on*(1.-t);}
 // 막아 낸 순간의 얇은 막
 else if(T==11){r*=1.+(fbm(v*3.+vec2(sd,t*3.))-.45)*.20;float f1=pow(smoothstep(.2,.98,r),3.)*smoothstep(1.,.965,r);float rp=.5+.5*sin(r*26.-t*22.);float nn=fbm(v*4.+vec2(sd,t*5.));c=(k.rgb*pow(f1,2.2)*(.4+nn*1.7)+k.rgb*rp*exp(-r*2.5)*.10*nn+vec3(1.)*exp(-pow((r-.955)*60.,2.))*.7*nn)*(1.-t)*smoothstep(-.15,.85,v.x)*1.5;}
 else if(T==17){o=vec4(0.,0.,0.,texture(tx,v*.5+.5).a*.86);return;}
 else if(T==12){vec2 u=vec2(v.x*.5+.5,(z.w+.5-v.y*.5)/8.);float m=texture(tx,u).a;float sh=0.;for(int i=0;i<8;i++){float q=float(i)*.785;sh=max(sh,texture(tx,u+vec2(cos(q)*.007,sin(q)*.0045)).a);}c=(k.rgb*.75+vec3(1.,.95,.85)*.35)*m;o=vec4(min(c,1.)*k.a,k.a*max(m,sh*.85));return;}
 else if(T==13){float an=fract(a/6.2832+.75);float w=z.w;c=(k.rgb*exp(-pow((r-.92)*w,2.))*1.6)*(step(an,t)+.13);}
 // 벼락
 else if(T==14){float y=v.y;float p=0.,am=.42,fq=1.6;for(int i=0;i<5;i++){p+=(n(vec2(y*fq+sd*float(i+1),sd+floor(t*7.)))-.5)*am;am*=.55;fq*=2.2;}p*=smoothstep(-1.,-.75,y);float d=abs(v.x-p);float br=0.;for(int i=0;i<3;i++){float y0=.7-.55*float(i)+.2*h(vec2(sd,float(i)));float q=p+(y0-y)*(h(vec2(float(i),sd))-.5)*1.7+(n(vec2(y*9.,sd+float(i)))-.5)*.13;br+=exp(-abs(v.x-q)*95.)*step(y,y0)*smoothstep(y0-.55,y0,y);}c=(k.rgb*(exp(-d*13.)*.7+exp(-d*46.)*1.8+br)+vec3(1.)*exp(-d*120.)*3.)*(1.-t)*(1.-t);}
 // 직선 예고
 else if(T==15){float x=v.x*.5+.5;float nn=fbm(vec2(x*9.-time*.03,v.y*2.+sd));float rim=exp(-pow((abs(v.y)-.9)*12.,2.));float fi=smoothstep(t+.02,t-.06,x);float ar=smoothstep(.55,.95,sin((x*7.-abs(v.y)*.55-time*.03)*6.2832)*.5+.5);c=k.rgb*(rim*.95+fi*(.14+.6*nn*nn)+ar*.25*(1.-abs(v.y)))*smoothstep(1.,.9,abs(v.y)*.98)+vec3(1.,.8,.6)*smoothstep(.86,1.,t)*rim;c*=smoothstep(0.,.05,x)*smoothstep(1.,.93,x);}
 // 계약의 끈
 else if(T==16){float d=abs(v.y);float pu=exp(-pow((v.x*.5+.5-z.y)*9.,2.))*step(0.,z.y);c=k.rgb*(exp(-d*d*26.)*1.1+exp(-d*3.)*.10)+(k.rgb*exp(-d*3.2)*1.6+vec3(1.,.8,.6)*exp(-d*d*14.)*2.2)*pu;}
 o=vec4(c*k.a,1.);}`);
const SQ=`vec3 sq(vec3 g){float m=max(g.r,max(g.g,g.b));if(m<.001)return g;vec3 r=g*(1.-exp(-m*.95))/m*1.25;return mix(r,vec3(1.2,1.12,1.),smoothstep(3.,9.,m)*.55);}`;
const FR=`vec3 rp(float x,vec3 a,vec3 b,vec3 c){return a*smoothstep(.02,.30,x)+b*smoothstep(.16,.62,x)+c*smoothstep(.52,.98,x);}
vec3 flame(vec4 D){vec3 e=1.-exp(-max(D.rgb,0.)*vec3(1.25));return rp(e.r,vec3(.42,.05,.0),vec3(.95,.38,.03),vec3(.75,.85,.62))+rp(e.g,vec3(.26,.0,.015),vec3(.92,.07,.03),vec3(.55,.62,.30))+rp(e.b,vec3(.10,.04,.40),vec3(.05,.34,.95),vec3(.65,.62,.25));}`;
const PB=prog(FSV,`in vec2 v;out vec4 o;${SQ}${FR}
uniform sampler2D t,t2,t3;uniform vec2 d;uniform float pre;void main(){if(pre>.5){vec3 c=texture(t2,v).rgb;vec3 s=texture(t,v).rgb;o=vec4(sq(c)*.8+flame(texture(t3,v))*.38+max(s-.95,0.)*1.1,1.);return;}
 vec3 s=texture(t,v).rgb*.196;s+=(texture(t,v+d*1.41).rgb+texture(t,v-d*1.41).rgb)*.297;s+=(texture(t,v+d*3.29).rgb+texture(t,v-d*3.29).rgb)*.094;s+=(texture(t,v+d*5.2).rgb+texture(t,v-d*5.2).rgb)*.011;o=vec4(s,1.);}`);
const PZ=prog(FSV,`in vec2 v;out vec4 o;uniform sampler2D tL,tG,b1,b2;uniform vec4 wave;uniform float ca,hurt,bl;uniform vec2 cc;uniform sampler2D dye;${NOISE}${SQ}${FR}
void main(){vec2 r=vec2(1280.,720.),u=v;vec2 p=(vec2(v.x,1.-v.y)*r-wave.xy)*vec2(1.,1.3);float d=length(p);float k=exp(-pow((d-wave.z)/38.,2.))*wave.w;vec2 dir=p/max(d,1.);u-=vec2(dir.x,-dir.y)*k*26./r;
 vec4 Dy=texture(dye,v);{vec2 e=vec2(1./320.,1./180.);float hx=dot(texture(dye,v+vec2(e.x,0.)).rgb-texture(dye,v-vec2(e.x,0.)).rgb,vec3(1.)),hy=dot(texture(dye,v+vec2(0.,e.y)).rgb-texture(dye,v-vec2(0.,e.y)).rgb,vec3(1.));u+=clamp(vec2(hx,hy),-1.5,1.5)*3.2/r;}
 vec2 cd=(v-vec2(cc.x,1.-cc.y))*ca;vec3 a=vec3(texture(tL,u+cd).r,texture(tL,u).g,texture(tL,u-cd).b);vec3 gl=vec3(texture(tG,u+cd).r,texture(tG,u).g,texture(tG,u-cd).b);
 float oc=texture(tL,u).a;vec3 bb=texture(b1,v).rgb+texture(b2,v).rgb;float sm=1.-exp(-max(Dy.a,0.)*1.1);a=mix(a,vec3(.09,.085,.10)+bb*.22+a*.35,sm*.8*(1.-.6*oc*oc));vec3 c=a+sq(gl)*(1.-.72*oc*oc)+flame(texture(dye,u))*(1.-.82*oc*oc)+(texture(b1,v).rgb*.36+texture(b2,v).rgb*.46)*(1.-.5*oc*oc)*bl;vec2 q=v-.5;c*=1.-.62*smoothstep(.32,.9,length(q*vec2(1.,1.1)));c=mix(c,vec3(.55,.02,.04)*(.6+c),hurt*smoothstep(.2,.75,length(q)));
 c=mix(c,.72+.28*(1.-exp(-(c-.72)*1.6)),step(.72,c));float mx=max(c.r,max(c.g,c.b));c+=.0*mx;c+=(h(v*r)-.5)*.02;o=vec4(c,1.);}`);
// 블렌더에서 구운 불길, 연기, 돌조각. 한 칸에 R=불의 온도 G=빛 받은 연기 B=불투명도. m: x=칸 번호 y=불 세기 z=연기 양 w=캐릭터 앞(1) 또는 뒤(0)
const PK=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;uniform sampler2D tb,tC,tD;uniform vec2 gr,res;
vec3 fr(float i,float l){vec2 c=vec2(mod(i,gr.x),floor(i/gr.x));vec2 u=clamp(vec2(v.x*.5+.5,.5-v.y*.5),.012,.988);vec2 w=(c+u)/gr;w.y/=3.;return vec3(textureLod(tb,w,l).r,textureLod(tb,w+vec2(0,1./3.),l).r,textureLod(tb,w+vec2(0,2./3.),l).r);}
void main(){float f=min(z.x,gr.x*gr.y-1.),a=floor(f);float N=gr.x*gr.y-1.;vec3 s=mix(fr(a,0.),fr(min(a+1.,N),0.),f-a);vec3 b=fr(a,4.);
 float hi=max(0.,s.r-b.r);float x=max(0.,s.r*s.r*4.-b.r*b.r*.9+hi*hi*1.6)*z.y,al=clamp(s.b*z.z,0.,1.);float w=max(0.,x-.75);vec3 fire=k.rgb*(x*1.05+x*x*.35)+mix(k.rgb,vec3(1.,.86,.62),.6)*w*w*.55;
 vec3 sm=s.g*z.z*(vec3(.17,.165,.20)*k.a+k.rgb*min(b.r*b.r*.7*z.y,.16));
 vec2 u=gl_FragCoord.xy/res;float key=texture(tC,u).a*step(.5,texture(tD,u).b/max(texture(tD,u).a,.001));float m=mix(1.-.86*key,1.,z.w);o=vec4((fire+sm)*m,al*m);}`);
// 참격 스미어와 어둠. m: x=종류 y=시간 z=씨앗 w=모양. 검은 몸통은 가리고 날 끝만 빛난다
const PS=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;uniform sampler2D tC,tD;uniform vec2 res;uniform vec3 hero;uniform float time;
${NOISE}
void main(){int T=int(z.x+.5),S=int(z.w+.5);float t=z.y,sd=z.z;vec2 u=gl_FragCoord.xy/res;vec4 D=texture(tD,u);float key=texture(tC,u).a*step(.5,D.b/max(D.a,.001));vec2 hq=(vec2(u.x,1.-u.y)*vec2(1280.,720.)-hero.xy)/hero.z;float hm=1.-.9*key*smoothstep(1.,.8,length(hq*vec2(1.5,1.)));
 if(T==0){float x=v.x,Y=v.y*.5+.5;float hd=1.-pow(1.-clamp(t/.14,0.,1.),3.),tl=pow(clamp((t-.20)/.80,0.,1.),.8);
  if(x>hd)discard;Y+=(n(vec2(x*6.+sd,Y*3.))-.5)*.10;
  float ed=mix(1.,.94,n(vec2(x*30.+sd,3.)))*smoothstep(-.02,.16,hd-x+(1.-hd)*.02)+smoothstep(.97,1.,hd)*0.;ed=max(ed,smoothstep(.9,1.,hd)*.96);if(S==0){float xx=x*6.+n(vec2(x*4.,sd))*1.3+sd,a=fract(xx),b=h(vec2(floor(xx),sd));ed*=1.-(.38+.42*b)*pow(1.-abs(a*2.-1.),.8)*smoothstep(0.,.10,x)*smoothstep(1.,.9,x);}
  float d=ed-Y;if(d<0.)discard;
  float body,hot,mid;
  if(S==4){float q=1e3;for(int i=0;i<4;i++){float f=float(i);q=min(q,abs(Y-.5-.42*sin(x*(5.+f*1.7)+f*2.1+sd))*(1.+f*.25));}float fr=n(vec2(x*9.+sd,sd));body=smoothstep(.10,.03,q)*smoothstep(tl*1.25-.12,tl*1.25,fr*.5+x*.6);hot=smoothstep(.04,.0,q)*(1.-t)*.42*n(vec2(x*12.,sd));mid=.75*smoothstep(.12,.04,q);}
  else{float fib=n(vec2(Y*(S==2?7.:15.)+sd,x*2.+sd))*.62+.38*n(vec2(Y*46.+sd,x*4.));fib=(fib-.5)*(S==2?1.5:2.3)+.5;float dr=S==2?1.15*pow(n(vec2(x*17.+sd,1.)),2.)*(1.+t):0.;
   float q=fib+.75*(1.-d)+.42*x+dr-mix(S==2?.98:S==0?.72:.98,2.7,tl);body=smoothstep(0.,S==2?.06:.22,q);
   hot=exp(-d*(S==3?9.:20.))*(1.-smoothstep(.12,.62,t));mid=exp(-d*4.2)*(1.-t*.75)*(.55+.9*fib);
   if(S==2){hot*=.55;mid=mid*.9+.5*smoothstep(.10,.0,abs(q-.12))*(1.-t);}
   if(S==3)mid+=.8*step(.86,fract(x*13.))*step(.25,Y)*(1.-t);}
  float hx=smoothstep(hd-.85,hd-.05,x+.12*n(vec2(x*8.,sd)));if(S!=4){hot*=.12+hx;mid*=.35+.65*hx;}vec3 c=vec3(.012,.008,.016)+k.rgb*mid*1.35+mix(k.rgb,vec3(1.),.72)*hot*2.4;float a=body*k.a;o=vec4(c*a,a*.95)*mix(1.,hm,.75);return;}
 // 어둠: 바닥에서 부풀어 적을 덮는 검은 덩어리. t=퍼진 정도
 if(T==1){float r=length(v);vec2 q=v/max(r,.001);float w=n(q*2.2+sd+vec2(0.,time*.03))*.55+n(q*5.+sd-vec2(time*.05,0.))*.30+n(v*7.+vec2(sd,-time*.06))*.15;float sp=pow(n(q*7.+sd+vec2(time*.02,-time*.03)),3.);float R=t*(.42+.38*w+.62*sp);float a=smoothstep(R,R*.55,r)*k.a;a*=smoothstep(-.02,.25,a+.5*fbm(v*6.+vec2(sd,-time*.05))-.12);float rim=smoothstep(R*.55,R*.95,r)*a;float vein=pow(max(0.,1.-abs(fbm(v*3.2+vec2(sd,-time*.035))-.42)*9.),3.);o=vec4((vec3(.010,.007,.015)+k.rgb*(rim*.10+vein*.16*z.w))*a,a*.97)*hm;return;}
 // 금화와 촛농 방울
 {float r=length(v);if(r>1.)discard;float e=smoothstep(.72,.9,r);vec3 c=k.rgb*mix(1.,.45,e)*(.7+.5*step(v.y+v.x*.4,.1));o=vec4(c,1.)*k.a;}}`);
// 악마의 형상. 그림은 화면에 나오지 않는다. 연기가 모일 자리(투명도)와 빛이 새어 나올 자리(밝은 부분)를 알려 주는 틀로만 쓰고, 보이는 것은 전부 여기서 만든다.
// p: x=나타난 정도 y=흩어진 정도 z=번짐 w=씨앗
const PX=prog(`layout(location=0)in vec4 a;out vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/640.-1.,1.-a.y/360.,0,1);}`,`in vec2 v;out vec4 o;uniform sampler2D t,tC,tD;uniform vec4 p;uniform vec3 c,hero;uniform vec2 res;uniform vec4 ey;uniform float time,asp;
${NOISE}
float A(vec2 u){vec2 b=step(vec2(0.),u)*step(u,vec2(1.));return texture(t,clamp(u,0.,1.)).a*b.x*b.y;}
float rg(vec2 q){return pow(max(0.,1.-abs(fbm(q)-.47)*7.),2.);}
void main(){float T=time*.05,sd=p.w,loose=.022+.11*p.y+.07*(1.-p.x);
 // 연기는 꼬리 쪽으로 흘러간다. 머리는 또렷하고 뒤로 갈수록 풀린다
 vec2 w=vec2(fbm(vec2(v.x*4.+T*1.6+sd,v.y*5.)),fbm(vec2(v.x*4.+T*1.3,v.y*5.+sd+7.)))-.47;vec2 u=v+w*loose*(2.-1.1*v.x);
 float d=A(u)*.28;for(int i=0;i<8;i++){float a=float(i)*.785+.3;d+=A(u+vec2(cos(a)*.016,sin(a)*.030)*(i%2==0?1.:1.9))*.09;}
 float str=n(vec2(sd,v.y*38.))*.6+.4*n(vec2(sd+9.,v.y*13.)),tr=0.;for(int i=1;i<=9;i++){float q=float(i)/9.;tr=max(tr,A(u+vec2(q*(p.z*1.5+.015)*(.35+str),0.))*(1.-q)*(.25+.95*str));}
 float e=fbm(vec2(v.x*7.+T*2.2,v.y*11.+sd))*.65+n(vec2(v.x*9.+T*3.,v.y*34.+sd))*.35;
 float grow=smoothstep(0.,.35,e*.5+p.x*1.7-.55-(v.x-.35)*.9*(1.-p.x))*smoothstep(0.,.35,e*.5+v.x*.75-p.y*1.5+.12)*smoothstep(.03,.20,v.x-.16*(e-.4))*smoothstep(.0,.05,v.y)*smoothstep(1.,.96,v.x);
 float D=(max(d,tr*.75)-(e-.42)*(.55+.9*p.y))*grow,m=smoothstep(.16,.62,D);
 // 가장자리에서 타는 빛. 끊어졌다 이어지며 위로 핥는다
 float lick=smoothstep(.34,.66,fbm(vec2(v.x*9.+T*2.,v.y*8.+T*1.2+sd))),edge=exp(-pow((D-.30)*8.5,2.))*lick;
 // 눈, 이빨, 발톱처럼 밝은 자리는 색이 아니라 빛줄기로 바뀐다
 float f=0.;for(int i=0;i<5;i++){vec2 q=u+vec2(float(i)*.011*(.5+p.z*3.),0.);vec4 s=texture(t,clamp(q,0.,1.));f+=smoothstep(.40,.72,dot(s.rgb,vec3(.42,.48,.10)))*s.a*(1.-float(i)*.17);}f=f/3.3*grow;
 float fil=rg(vec2(v.x*5.+T*2.4,v.y*24.+sd)),vein=rg(vec2(v.x*4.+T,v.y*6.+sd))*m*(1.-f);
 vec3 hot=mix(c,vec3(1.,.95,.88),.62);
 vec3 glow=c*(edge*.95*mix(.35,1.,v.x)+f*(.45+.6*fil)+vein*.07+tr*(1.-d)*fil*.22*grow)+hot*(f*f*(.35+.95*fil)+edge*lick*.20*v.x);
 // 눈빛: 달려온 쪽으로 꼬리를 끈다. 발톱: 네 가닥이 휘어지며 허공을 긁는다
 vec2 q=(v-ey.xy)*vec2(asp,1.);float on=grow*(1.-p.y);float tl=.10+p.z*1.6,bk=smoothstep(-tl,0.,q.x)*step(q.x,.012);
 glow+=(hot*2.6*exp(-dot(q*vec2(34.,62.),q*vec2(34.,62.)))+c*1.1*exp(-dot(q*15.,q*15.))+(c*1.3+hot*.7)*exp(-pow(q.y*70.,2.))*bk*bk)*smoothstep(.15,.6,p.x)*(1.-p.y);
 q=(v-ey.zw)*vec2(asp,1.);float cl=.12+p.z*3.2;for(int i=0;i<4;i++){float fi=float(i),x=-q.x-.03*fi,y=q.y+.10-fi*.062+x*x*(.35+.12*fi)*sign(.6-ey.w)-.012*sin(x*9.+sd+fi);float b=smoothstep(cl*(1.-.13*fi),0.,x)*smoothstep(-.03,.02,x);glow+=(c*1.2+hot*b*b*1.5)*b*smoothstep(.013*b+.003,.002*b,abs(y))*smoothstep(.25,.7,p.x)*(1.-p.y);}
 glow*=1.-.65*p.y*p.y;
 vec2 g=gl_FragCoord.xy/res;vec4 Dp=texture(tD,g);float key=texture(tC,g).a*step(.5,Dp.b/max(Dp.a,.001));vec2 hq=(vec2(g.x,1.-g.y)*vec2(1280.,720.)-hero.xy)/hero.z;float hm=1.-.88*key*smoothstep(1.,.8,length(hq*vec2(1.5,1.)));
 o=vec4(vec3(.012,.008,.017)*m+c*.018*m*e+glow,m*.94)*hm;}`);
// 공격 예고: 바닥에 붉은 물감을 붓으로 칠한다. m: x=모양(0 원, 1 줄, 2 남은 체력) y=차오른 정도 z=씨앗 w=길이 비율. k.a=남은 정도(마르며 털 사이부터 벗겨진다)
const PT=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;uniform sampler2D tC;uniform vec2 res;
${NOISE}
// 붓질 하나. x=지나온 길이 y=붓 너비 안의 자리(-1~1) L=끝 위치. 돌려주는 값: 물감의 두께(0이면 빈 곳)
float br(float x,float y,float L,float s,float hf){float hair=n(vec2(y*hf+s*3.,x*.45+s))*.66+n(vec2(y*hf*2.3+s,x*.9))*.34;float w=1.-.10*n(vec2(x*1.7,s))-.16*n(vec2(x*5.+9.,s+sign(y)*3.));float ed=smoothstep(w,w-.16,abs(y)+.10*(hair-.5));
 float tip=smoothstep(0.,.22,L-x-.55*(hair-.35)*(1.-y*y*.4));float dry=smoothstep(.0,.30,hair-.30*smoothstep(1.2,5.5,x)+.06);return ed*tip*dry*(.55+.75*hair)*smoothstep(-.12,.05,x+.1*hair);}
float h2_(vec2 p){return h(p);}
void main(){int S=int(z.x+.5);float t=z.y,sd=z.z,h=0.,wash=0.,edge=0.;
 if(S==0){float r=length(v);if(r>1.16)discard;float a=atan(v.y,v.x)/6.2832+.5,q=fract(a+sd*.13);
  // 테두리는 한 번에 둥글게 두르고, 끝이 처음을 살짝 지나 겹친다
  float R=.90+.045*sin(q*6.2832+sd)+.05*(n(vec2(q*7.,sd))-.5),bw=.075+.075*n(vec2(q*5.+3.,sd)),ln=smoothstep(0.,.20,t)*6.6;for(int i=0;i<2;i++){float x=(q+float(i))*6.2832;edge=max(edge,br(x*.9,(r-R+.07*float(i))/bw,ln*.9,sd,2.5));}
  // 안쪽은 지그재그로 메운다. 마지막 줄이 끝나는 순간이 맞는 순간이다
  float c=cos(sd*2.4),s=sin(sd*2.4);vec2 p=vec2(v.x*c+v.y*s,v.y*c-v.x*s);float N=6.,T=clamp((t-.10)/.86,0.,1.)*N,m=(p.y+.95)/1.9*N;
  for(int i=-1;i<=1;i++){float j=floor(m)+float(i);if(j<0.||j>=N)continue;float yc=(j+.5)/N*1.9-.95,W=sqrt(max(.02,.90-yc*yc)),dr=mod(j,2.)<.5?1.:-1.,x=(p.x*dr+W),y=(m-j-.5)*1.62+.16*sin(p.x*3.+j*2.+sd);h=max(h,br(x*1.6,y,clamp(T-j,0.,1.)*(2.*W+.35)*1.6,sd+j*1.7,5.));}
  h*=smoothstep(.99,.90,r);wash=.34*smoothstep(1.,.93,r)*(.55+.6*n(vec2(p.x*3.,p.y*9.)))*smoothstep(0.,.10,t);
  vec2 g=v*9.+sd,id=floor(g);float d=length(fract(g)-.5-.3*(vec2(h2_(id),h2_(id+7.))-.5));edge=max(edge,step(.80,h2_(id+3.))*smoothstep(.20,.12,d)*step(.96,r)*step(q*.2,t)*.8);}
 else if(S==1){float x=(v.x*.5+.5)*z.w,L=z.w;for(int i=0;i<2;i++){float f=float(i)*2.-1.,y=(v.y-f*.40+.05*sin(x*1.3+sd+f))/.58;h=max(h,br(x*.55,y,clamp(t*1.06-.05*abs(f)-.02*f,0.,1.)*(L*.55+.25),sd+f*2.3,4.));}
  for(int i=0;i<2;i++){float f=float(i)*2.-1.;edge=max(edge,br(x*.5,(v.y-f*(.86+.03*sin(x*2.+sd)))/.10,smoothstep(0.,.22,t)*(L*.5+.2),sd+f+5.,2.));}
  float e=smoothstep(0.,.10,x)*smoothstep(L,L-.18,x);h*=e*smoothstep(.98,.90,abs(v.y));edge*=e;wash=.34*step(abs(v.y),.9)*e*(.55+.6*n(vec2(x*1.5,v.y*6.)))*smoothstep(0.,.10,t);}
 else{float r=length(v),a=fract(atan(v.y,v.x)/6.2832+.75);edge=br(a*5.6,(r-.90)/.085,t*5.6+.15,sd,2.)*step(r,1.1);wash=.22*smoothstep(.07,.03,abs(r-.90));}
 float m=max(h,edge),keep=smoothstep(1.-k.a,1.-k.a+.25,m*.75+.12),a=max(smoothstep(.02,.22,m)*.95,wash)*mix(keep,1.,step(.995,k.a));
 float hot=S==2?0.:smoothstep(.84,1.,t);
 vec3 col=k.rgb*mix(.34,1.,smoothstep(.15,1.05,m))*(1.+.35*edge);col=mix(col,vec3(1.30,.42,.20)*(.35+.85*m*m),hot*.7);
 a*=1.-.96*texture(tC,gl_FragCoord.xy/res).a;o=vec4(col*a,a);}`);
// ---------- 그리는 판 ----------
const tex=(w,h,f)=>{const t=g.createTexture();g.bindTexture(g.TEXTURE_2D,t);if(f)g.texImage2D(g.TEXTURE_2D,0,g.RGBA16F,w,h,0,g.RGBA,g.HALF_FLOAT,null);else g.texImage2D(g.TEXTURE_2D,0,g.RGBA,w,h,0,g.RGBA,g.UNSIGNED_BYTE,null);for(const k of[g.TEXTURE_WRAP_S,g.TEXTURE_WRAP_T])g.texParameteri(g.TEXTURE_2D,k,g.CLAMP_TO_EDGE);for(const k of[g.TEXTURE_MIN_FILTER,g.TEXTURE_MAG_FILTER])g.texParameteri(g.TEXTURE_2D,k,g.LINEAR);return t};
const fbo=(w,h,n=1,f=0)=>{const F=g.createFramebuffer(),t=[];g.bindFramebuffer(g.FRAMEBUFFER,F);for(let i=0;i<n;i++){t.push(tex(w,h,f));g.framebufferTexture2D(g.FRAMEBUFFER,g.COLOR_ATTACHMENT0+i,g.TEXTURE_2D,t[i],0)}g.drawBuffers(t.map((_,i)=>g.COLOR_ATTACHMENT0+i));return{F,t,w,h}};
const hd=HDR?1:0,Fs=fbo(W*SS,H*SS,3),Fsh=fbo(1280,720),Fl=fbo(W*SS,H*SS,1,hd),Fg=fbo(W*SS,H*SS,1,hd),B1=fbo(320,180,1,hd),B1b=fbo(320,180,1,hd),B2=fbo(160,90,1,hd),B2b=fbo(160,90,1,hd);
const bind=(F,clear=1)=>{g.bindFramebuffer(g.FRAMEBUFFER,F?F.F:null);g.viewport(0,0,F?F.w:W*SS,F?F.h:H*SS);if(clear&&F){g.clearColor(0,0,0,0);g.clear(g.COLOR_BUFFER_BIT)}};
const vao=[],buf=[];for(let i=0;i<3;i++){vao[i]=g.createVertexArray();buf[i]=g.createBuffer();g.bindVertexArray(vao[i]);g.bindBuffer(g.ARRAY_BUFFER,buf[i]);if(i==0){g.enableVertexAttribArray(0);g.vertexAttribPointer(0,4,g.FLOAT,false,0,0)}if(i==1){g.bufferData(g.ARRAY_BUFFER,new Float32Array([-1,-1,3,-1,-1,3]),g.STATIC_DRAW);g.enableVertexAttribArray(0);g.vertexAttribPointer(0,2,g.FLOAT,false,0,0)}if(i==2)[[0,2,0],[1,2,8],[2,4,16],[3,4,32]].forEach(([l,n,o])=>{g.enableVertexAttribArray(l);g.vertexAttribPointer(l,n,g.FLOAT,false,48,o)})}
const quad=()=>{g.bindVertexArray(vao[1]);g.drawArrays(g.TRIANGLES,0,3)};const unit=(p,o)=>{let i=0;for(const k in o){g.activeTexture(g.TEXTURE0+i);g.bindTexture(g.TEXTURE_2D,o[k]);g.uniform1i(p.u(k),i++)}g.activeTexture(g.TEXTURE0)};
const T={};async function load(IMG){g.pixelStorei(g.UNPACK_PREMULTIPLY_ALPHA_WEBGL,false);for(const n in IMG){const i=new Image();i.src=IMG[n].src;await i.decode();const w=i.width,h=i.height,k=IMG[n].k,c=document.createElement('canvas');c.width=w;c.height=h;const x=c.getContext('2d',{willReadFrequently:true});x.drawImage(i,0,0);const d=x.getImageData(0,0,w,h).data,st=IMG[n].st||16,cells=[];
 for(let y=0;y<h;y+=st)for(let X=0;X<w;X+=st){let hit=0;for(let b=max(0,y-1);b<min(h,y+st+1)&&!hit;b+=2)for(let a=max(0,X-1);a<min(w,X+st+1);a+=2)if(d[(b*w+a)*4+3]>8){hit=1;break}if(hit)cells.push([X,y,min(w,X+st),min(h,y+st)])}
 const t=tex(1,1);g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,i);g.generateMipmap(g.TEXTURE_2D);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR_MIPMAP_LINEAR);T[n]={t,cells,w,h,k}}}
// mode: 'c' 캐릭터, 's' 그림자, 'g' 빛나는 잔상
let mode='c';function mesh(n,fn){const m=T[n],v=new Float32Array(m.cells.length*24);let i=0;const put=(x,y)=>{const q=fn([x*m.k,y*m.k]);v[i++]=q[0];v[i++]=q[1];v[i++]=x/m.w;v[i++]=y/m.h};for(const[a,b,c,d]of m.cells){put(a,b);put(c,b);put(a,d);put(c,b);put(c,d);put(a,d)}
 g.bindTexture(g.TEXTURE_2D,m.t);g.bindVertexArray(vao[0]);g.bindBuffer(g.ARRAY_BUFFER,buf[0]);g.bufferData(g.ARRAY_BUFFER,v,g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,m.cells.length*6)}
