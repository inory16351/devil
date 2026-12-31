// ---------- 카메라: 위에서 비스듬히 내려다본다 ----------
const W=1280,H=720,TH=.86,ST=Math.sin(TH),CT=Math.cos(TH),D=1500,CY=400;
const cam={x:0,z:0,zoom:1,ox:0,oy:0};
const proj=(x,y,z)=>{const dx=x-cam.x,dz=z-cam.z,s=D/(D+dz*CT-y*ST)*cam.zoom;return[640+dx*s+cam.ox,CY-(dz*ST+y*CT)*s+cam.oy,s]};
const g=gl.getContext('webgl2',{alpha:false,antialias:false,preserveDrawingBuffer:true});const HDR=g.getExtension('EXT_color_buffer_float');
const prog=(v,f)=>{const p=g.createProgram();for(const[t,s]of[[g.VERTEX_SHADER,v],[g.FRAGMENT_SHADER,f]]){const x=g.createShader(t);g.shaderSource(x,'#version 300 es\nprecision highp float;\n'+s);g.compileShader(x);if(!g.getShaderParameter(x,g.COMPILE_STATUS))throw Error(g.getShaderInfoLog(x));g.attachShader(p,x)}g.linkProgram(p);if(!g.getProgramParameter(p,g.LINK_STATUS))throw Error(g.getProgramInfoLog(p));const u={};return{p,u:n=>u[n]??(u[n]=g.getUniformLocation(p,n))}};
const NOISE=`float h(vec2 p){p=fract(p*vec2(.1031,.1030));p+=dot(p,p.yx+33.33);return fract((p.x+p.y)*p.x*7.13);}
float n(vec2 p){vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);return mix(mix(h(i),h(i+vec2(1,0)),f.x),mix(h(i+vec2(0,1)),h(i+1.),f.x),f.y);}
float fbm(vec2 p){float s=0.,a=.5;for(int i=0;i<3;i++){s+=a*n(p);p=p*2.03+7.;a*=.5;}return s;}`;
const FSV='layout(location=0)in vec2 a;out vec2 v;void main(){v=a*.5+.5;gl_Position=vec4(a,0,1);}';
// 캐릭터와 소품: 색(0)과 조명 정보(1)를 함께 적는다
const PM=prog(`layout(location=0)in vec4 a;out vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/640.-1.,1.-a.y/360.,0,1);}`,`in vec2 v;uniform sampler2D t;uniform vec4 tint;uniform vec4 lit;layout(location=0)out vec4 o;layout(location=1)out vec4 d;
void main(){vec4 c=texture(t,v);o=vec4(mix(c.rgb,tint.rgb,tint.a)*c.a,c.a);d=vec4(lit.rgb*c.a,c.a);}`);
const PG=prog(`layout(location=0)in vec4 a;out vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/640.-1.,1.-a.y/360.,0,1);}`,`in vec2 v;uniform sampler2D t;uniform vec4 col;out vec4 o;void main(){o=col*texture(t,v).a;}`);
const PL=prog(FSV,`in vec2 v;out vec4 o;uniform sampler2D tC,tD,tS;uniform vec4 cam;uniform vec2 off;uniform vec4 L[8];uniform vec3 LC[8];uniform int nL;uniform float des,imp,time;
${NOISE}
vec4 C(vec2 u){vec4 c=texture(tC,u);return vec4(c.rgb/max(c.a,.001),c.a);}
void main(){vec2 r=vec2(1280.,720.),px=vec2(v.x,1.-v.y)*r;
 vec2 q=(px-off-vec2(640.,${CY}.))/cam.z;float b=-q.y/${D}.;float dz=b*${D}./max(.05,${ST}-b*${CT});float dx=q.x/${D}.*(${D}.+dz*${CT});vec2 w=vec2(dx,dz)+cam.xy;
 // 바닥: 깨진 돌판, 흙, 마른 풀
 vec2 sl=w/vec2(118.,96.);sl.x+=.5*mod(floor(sl.y),2.)+.12*n(w*.01);vec2 id=floor(sl),f=fract(sl);float wob=.05*n(w*.07);float edge=min(min(f.x,1.-f.x)*1.2,min(f.y,1.-f.y))-wob;
 float dirt=smoothstep(.42,.60,fbm(w*.0052+3.)+.28*smoothstep(330.,640.,length(w*vec2(1.,1.35))));
 vec3 stone=mix(vec3(.26,.24,.25),vec3(.33,.30,.29),h(id+3.))*(.82+.3*fbm(w*.03));stone*=mix(.42,1.,smoothstep(.0,.035,edge));
 float crack=smoothstep(.018,.0,abs(n(w*.028+id*3.)-.5))*step(.55,h(id));stone*=1.-.5*crack;
 vec3 soil=mix(vec3(.17,.135,.12),vec3(.27,.21,.16),fbm(w*.018));soil*=.85+.35*n(w*vec2(.25,.09));vec3 gr=mix(stone,soil,dirt);
 float fall=smoothstep(560.,1050.,length(w*vec2(1.,1.5)));gr=mix(gr,vec3(.055,.05,.06),fall);
 vec3 li=vec3(.62,.62,.80);for(int i=0;i<nL;i++){float d=distance(w,L[i].xy);li+=LC[i]*L[i].w*pow(max(0.,1.-d/L[i].z),1.7);}
 float lum=dot(li,vec3(.33));float sh=texture(tS,v).r;li*=1.-.62*sh;float hat=smoothstep(.5,.95,sin((w.x+w.y*1.3)*.33+n(w*.02)*8.))*smoothstep(.75,.35,lum);gr*=1.-.22*hat;
 vec3 bg=gr*li;
 // 종이 캐릭터
 vec2 u=v+(vec2(n(px*.05),n(px*.05+9.))-.5)*2.4/r;vec4 c=C(u);vec4 dt=texture(tD,u);dt.rgb/=max(dt.a,.001);float Lm=dt.r*2.,side=dt.g*2.-1.,front=dt.b;
 float e=0.,e2=0.;for(int i=0;i<8;i++){float a=float(i)*.7854;vec4 m=C(u+vec2(cos(a),sin(a))*1.25/r);e+=1.-m.a;e2+=step(.09,distance(m.rgb,c.rgb))*m.a;}
 float rim=clamp(c.a-C(u+vec2(side*3.2,1.8)/r).a,0.,1.);float fib=.86+.28*fbm(vec2(px.x*.06,px.y*.4));
 vec3 col=c.rgb*fib;float form=Lm*mix(.55,1.,front);float ink=(smoothstep(.45,.9,sin((px.x+px.y*.8)*1.05+n(px*.04)*8.))*.4+smoothstep(.6,.95,sin((px.x-px.y*1.2)*.95+n(px*.04+5.)*8.))*.3)*smoothstep(.62,.2,form);
 ink*=1.-.85*smoothstep(.18,.05,distance(c.rgb,vec3(.98,.90,.82)));col*=mix(vec3(.60,.61,.78),vec3(1.2,1.03,.82),clamp(form,0.,1.15));col*=1.-ink*.7;
 col=mix(col,col*.38,clamp(e2/8.,0.,1.)*.5);col=mix(col,vec3(.05,.04,.05),smoothstep(.15,.7,e/8.)*.75);col+=vec3(.95,.62,.28)*rim*Lm*.30*smoothstep(.0,.25,dot(c.rgb,vec3(.33))+.1);
 if(distance(c.rgb,vec3(1.,.894,.549))<.09)col=vec3(1.7,1.2,.55);
 vec3 f3=mix(bg,col,c.a);float g1=dot(f3,vec3(.3,.55,.15));f3=mix(f3,g1*vec3(.55,.80,1.25),des*(1.-.55*c.a));
 f3=mix(f3,mix(vec3(.015,.01,.02),c.rgb*vec3(1.1,.75,.4)*.55,c.a),imp);o=vec4(f3,c.a);}`);
// 빛 이펙트: 더하기 합성
const PF=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;uniform float time;
${NOISE}
vec3 fire(float x,vec3 c){return c*x+vec3(1.,.55,.2)*pow(x,2.)*.7+vec3(1.)*pow(x,4.)*1.6;}
void main(){int T=int(z.x+.5);float t=z.y,sd=z.z,r=length(v),a=atan(v.y,v.x);vec3 c=vec3(0.);
 if(T==0){c=k.rgb*(exp(-r*r*5.)-.0067)*step(r,1.);}
 else if(T==1){float w=(1.-abs(v.x))*(.35+.65*smoothstep(-1.,.8,v.x));float d=abs(v.y)/max(w,.01);c=(k.rgb*exp(-d*d*2.5)+vec3(1.)*exp(-d*d*22.)*1.4)*w;}
 else if(T==2){float th=z.w,nn=.5+.9*n(vec2(a*5.+sd,t*6.))*n(vec2(a*13.,sd));float d=abs(r-(1.-th*1.6));c=(k.rgb*exp(-d*d/(th*th)*1.2)*nn+vec3(1.)*exp(-d*d/(th*th)*16.)*.9)*step(r,1.);}
 else if(T==3){float sp=z.w;float hd=clamp(t*3.2,0.,1.),tl=clamp((t-.22)*1.5,0.,1.);float x=(a+sp*.5)/sp;float in1=smoothstep(tl-.02,tl+.35,x)*(1.-smoothstep(hd-.03,hd+.005,x));
  float ed=.97-.05*n(vec2(a*6.,sd));float wd=.50*sin(3.1416*clamp(x*.9+.06,0.,1.));float rr=(r-(ed-wd))/max(wd,.01);float st=.35+.9*pow(n(vec2(r*22.+sd,a*2.2-t*5.)),1.5)+.5*n(vec2(r*60.,a*3.));
  float body=smoothstep(0.,.9,rr)*step(rr,1.03)*st;float rim=exp(-pow((r-ed)*30.,2.));c=(k.rgb*body*1.5+vec3(1.,.85,.6)*pow(max(rr,0.),6.)*step(rr,1.)*1.2+vec3(1.)*rim*1.8)*in1*(1.-t*t);}
 else if(T==4){vec2 p=v;p.y+=.25*t;float nn=fbm(p*2.6+vec2(sd,sd*1.7+t*2.2));float s=(1.-r)*1.25*(.35+nn);float x=smoothstep(t*.75,t*.75+.38,s);c=fire(x,k.rgb)*(1.-t);}
 else if(T==5){vec2 p=v;float s=exp(-abs(p.x)*4.)*exp(-abs(p.y)*70.)+exp(-abs(p.y)*5.)*exp(-abs(p.x)*70.);p=mat2(.7071,.7071,-.7071,.7071)*v;s+=.45*(exp(-abs(p.x)*8.)*exp(-abs(p.y)*80.)+exp(-abs(p.y)*8.)*exp(-abs(p.x)*80.));c=(k.rgb*s*1.6+vec3(1.)*pow(s,2.)+k.rgb*exp(-r*r*26.)*1.6+vec3(1.)*exp(-r*r*160.)*2.)*smoothstep(1.,.7,r);}
 else if(T==6){float fi=smoothstep(t+.02,t-.02,r);float rg=exp(-pow((r-.95)*38.,2.))+exp(-pow((r-t*.95)*26.,2.));float ha=.5+.5*sin((v.x+v.y)*26.+time*.12);c=k.rgb*(rg*1.2+fi*(.16+.16*ha)*step(r,.95));}
 else if(T==7){float op=z.w;vec2 p=v*vec2(1.5,1.75);for(int i=0;i<2;i++){float s=i==0?1.:-1.;vec2 q=vec2(p.x,p.y*s-op*.9);float ex=clamp(1.-p.x*p.x*1.05,0.,1.);float gum=.10+.20*ex,top=gum+.05+.50*sqrt(ex);float tr=abs(fract(p.x*2.1+(i==0?.5:0.))-.5)*2.;float tip=gum-(.18+.42*ex)*(1.-tr)*step(.02,ex);
  float dT=(tip-q.y)*.42,dO=(q.y-top)*.7;float d=max(max(dT,dO),(abs(p.x)-.97));float m=smoothstep(.015,-.015,d);float teeth=m*smoothstep(.03,-.03,q.y-gum);float nn=fbm(vec2(p.x*4.+sd,q.y*5.-t*7.));
  c+=mix(k.rgb*(.25+1.1*nn),vec3(1.,.78,.52)*(.55+.45*smoothstep(gum-.6,gum,q.y)),teeth)*m*1.1+k.rgb*exp(-max(d,0.)*13.)*.5+vec3(1.,.45,.2)*exp(-abs(d)*55.)*.8;}vec2 eg=smoothstep(1.,.78,abs(v));c*=(1.-smoothstep(.35,.85,t))*eg.x*eg.y;}
 else if(T==8){float y=v.y*.5+.5;float nn=fbm(vec2(v.x*3.+sd,y*2.6-t*5.));float w=(1.-abs(v.x))*pow(1.-y,.6);float x=smoothstep(.22,.62,w*(.45+nn));c=fire(x,k.rgb)*(1.-t);}
 o=vec4(c*k.a,1.);}`);
const SQ=`vec3 sq(vec3 g){float m=max(g.r,max(g.g,g.b));if(m<.001)return g;vec3 r=g*(1.-exp(-m*.95))/m*1.25;return mix(r,vec3(1.2,1.12,1.),smoothstep(3.,9.,m)*.55);}`;
const PB=prog(FSV,`in vec2 v;out vec4 o;${SQ}
uniform sampler2D t,t2;uniform vec2 d;uniform float pre;void main(){if(pre>.5){vec3 c=texture(t2,v).rgb;vec3 s=texture(t,v).rgb;o=vec4(sq(c)*.8+max(s-.95,0.)*1.1,1.);return;}
 vec3 s=texture(t,v).rgb*.196;s+=(texture(t,v+d*1.41).rgb+texture(t,v-d*1.41).rgb)*.297;s+=(texture(t,v+d*3.29).rgb+texture(t,v-d*3.29).rgb)*.094;s+=(texture(t,v+d*5.2).rgb+texture(t,v-d*5.2).rgb)*.011;o=vec4(s,1.);}`);
const PZ=prog(FSV,`in vec2 v;out vec4 o;uniform sampler2D tL,tG,b1,b2;uniform vec4 wave;uniform float ca,hurt,bl;uniform vec2 cc;${NOISE}${SQ}
void main(){vec2 r=vec2(1280.,720.),u=v;vec2 p=(vec2(v.x,1.-v.y)*r-wave.xy)*vec2(1.,1.3);float d=length(p);float k=exp(-pow((d-wave.z)/38.,2.))*wave.w;vec2 dir=p/max(d,1.);u-=vec2(dir.x,-dir.y)*k*26./r;
 vec2 cd=(v-vec2(cc.x,1.-cc.y))*ca;vec3 a=vec3(texture(tL,u+cd).r,texture(tL,u).g,texture(tL,u-cd).b);vec3 gl=vec3(texture(tG,u+cd).r,texture(tG,u).g,texture(tG,u-cd).b);
 float oc=texture(tL,u).a;vec3 c=a+sq(gl)*(1.-.42*oc)+(texture(b1,v).rgb*.42+texture(b2,v).rgb*.55)*bl;vec2 q=v-.5;c*=1.-.62*smoothstep(.32,.9,length(q*vec2(1.,1.1)));c=mix(c,vec3(.55,.02,.04)*(.6+c),hurt*smoothstep(.2,.75,length(q)));
 c=mix(c,.72+.28*(1.-exp(-(c-.72)*1.6)),step(.72,c));float mx=max(c.r,max(c.g,c.b));c+=.0*mx;c+=(h(v*r)-.5)*.02;o=vec4(c,1.);}`);
// ---------- 그리는 판 ----------
const tex=(w,h,f)=>{const t=g.createTexture();g.bindTexture(g.TEXTURE_2D,t);if(f)g.texImage2D(g.TEXTURE_2D,0,g.RGBA16F,w,h,0,g.RGBA,g.HALF_FLOAT,null);else g.texImage2D(g.TEXTURE_2D,0,g.RGBA,w,h,0,g.RGBA,g.UNSIGNED_BYTE,null);for(const k of[g.TEXTURE_WRAP_S,g.TEXTURE_WRAP_T])g.texParameteri(g.TEXTURE_2D,k,g.CLAMP_TO_EDGE);for(const k of[g.TEXTURE_MIN_FILTER,g.TEXTURE_MAG_FILTER])g.texParameteri(g.TEXTURE_2D,k,g.LINEAR);return t};
const fbo=(w,h,n=1,f=0)=>{const F=g.createFramebuffer(),t=[];g.bindFramebuffer(g.FRAMEBUFFER,F);for(let i=0;i<n;i++){t.push(tex(w,h,f));g.framebufferTexture2D(g.FRAMEBUFFER,g.COLOR_ATTACHMENT0+i,g.TEXTURE_2D,t[i],0)}g.drawBuffers(t.map((_,i)=>g.COLOR_ATTACHMENT0+i));return{F,t,w,h}};
const hd=HDR?1:0,Fs=fbo(W,H,2),Fsh=fbo(640,360),Fl=fbo(W,H,1,hd),Fg=fbo(W,H,1,hd),B1=fbo(320,180,1,hd),B1b=fbo(320,180,1,hd),B2=fbo(160,90,1,hd),B2b=fbo(160,90,1,hd);
const bind=(F,clear=1)=>{g.bindFramebuffer(g.FRAMEBUFFER,F?F.F:null);g.viewport(0,0,F?F.w:W,F?F.h:H);if(clear&&F){g.clearColor(0,0,0,0);g.clear(g.COLOR_BUFFER_BIT)}};
const vao=[],buf=[];for(let i=0;i<3;i++){vao[i]=g.createVertexArray();buf[i]=g.createBuffer();g.bindVertexArray(vao[i]);g.bindBuffer(g.ARRAY_BUFFER,buf[i]);if(i==0){g.enableVertexAttribArray(0);g.vertexAttribPointer(0,4,g.FLOAT,false,0,0)}if(i==1){g.bufferData(g.ARRAY_BUFFER,new Float32Array([-1,-1,3,-1,-1,3]),g.STATIC_DRAW);g.enableVertexAttribArray(0);g.vertexAttribPointer(0,2,g.FLOAT,false,0,0)}if(i==2)[[0,2,0],[1,2,8],[2,4,16],[3,4,32]].forEach(([l,n,o])=>{g.enableVertexAttribArray(l);g.vertexAttribPointer(l,n,g.FLOAT,false,48,o)})}
const quad=()=>{g.bindVertexArray(vao[1]);g.drawArrays(g.TRIANGLES,0,3)};const unit=(p,o)=>{let i=0;for(const k in o){g.activeTexture(g.TEXTURE0+i);g.bindTexture(g.TEXTURE_2D,o[k]);g.uniform1i(p.u(k),i++)}g.activeTexture(g.TEXTURE0)};
const T={};async function load(IMG){g.pixelStorei(g.UNPACK_PREMULTIPLY_ALPHA_WEBGL,false);for(const n in IMG){const i=new Image();i.src=IMG[n].src;await i.decode();const w=i.width,h=i.height,k=IMG[n].k,c=document.createElement('canvas');c.width=w;c.height=h;const x=c.getContext('2d',{willReadFrequently:true});x.drawImage(i,0,0);const d=x.getImageData(0,0,w,h).data,st=IMG[n].st||16,cells=[];
 for(let y=0;y<h;y+=st)for(let X=0;X<w;X+=st){let hit=0;for(let b=max(0,y-1);b<min(h,y+st+1)&&!hit;b+=2)for(let a=max(0,X-1);a<min(w,X+st+1);a+=2)if(d[(b*w+a)*4+3]>8){hit=1;break}if(hit)cells.push([X,y,min(w,X+st),min(h,y+st)])}
 const t=tex(1,1);g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,i);g.generateMipmap(g.TEXTURE_2D);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR_MIPMAP_LINEAR);T[n]={t,cells,w,h,k}}}
// mode: 'c' 캐릭터, 's' 그림자, 'g' 빛나는 잔상
let mode='c';function mesh(n,fn){const m=T[n],v=new Float32Array(m.cells.length*24);let i=0;const put=(x,y)=>{const q=fn([x*m.k,y*m.k]);v[i++]=q[0];v[i++]=q[1];v[i++]=x/m.w;v[i++]=y/m.h};for(const[a,b,c,d]of m.cells){put(a,b);put(c,b);put(a,d);put(c,b);put(c,d);put(a,d)}
 g.bindTexture(g.TEXTURE_2D,m.t);g.bindVertexArray(vao[0]);g.bindBuffer(g.ARRAY_BUFFER,buf[0]);g.bufferData(g.ARRAY_BUFFER,v,g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,m.cells.length*6)}
