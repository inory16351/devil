// ---------- 유체: 불길, 연기, 회피 안개는 그리지 않고 실제로 흘려보낸다 ----------
// dye: r=금색 불(패링) g=붉은 불(사역마와 적) b=푸른 기운(회피) a=연기와 먼지
const VW=256,VH=144,DW=640,DH=360,ff=(w,h)=>{const a=fbo(w,h,1,1),b=fbo(w,h,1,1);return{get r(){return this.i?b:a},get w(){return this.i?a:b},i:0,sw(){this.i^=1}}};
const Vf=ff(VW,VH),Pf=ff(VW,VH),Df=ff(DW,DH),Cf=fbo(VW,VH,1,1),Gf=fbo(VW,VH,1,1);
for(const F of[Vf.r,Vf.w,Df.r,Df.w,Pf.r,Pf.w]){bind(F)}
const FH='in vec2 v;out vec4 o;uniform sampler2D u,q;uniform vec2 px,mv;uniform vec4 k;';
const FA=prog(FSV,FH+`void main(){vec2 c=v-k.x*texture(u,v).xy*px+mv;vec4 s=texture(q,c);
 // 불은 식으면서 연기로 바뀐다
 if(k.y>.5){vec3 h=s.rgb;h=max(h*vec3(k.z)-vec3(.0035)*k.x,0.);h*=1.-.05*k.x*smoothstep(1.2,.0,h);s.a=s.a*k.w+dot(s.rgb-h,vec3(.10,.10,.03));s.rgb=h;}else s*=k.z;
 float e=smoothstep(0.,.02,min(min(v.x,1.-v.x),min(v.y,1.-v.y)));o=s*mix(.9,1.,e);}`);
const FC=prog(FSV,FH+`void main(){float l=texture(u,v-vec2(px.x,0)).y,r=texture(u,v+vec2(px.x,0)).y,b=texture(u,v-vec2(0,px.y)).x,t=texture(u,v+vec2(0,px.y)).x;o=vec4(.5*(r-l-t+b),0,0,1);}`);
const FV=prog(FSV,FH+`uniform sampler2D d;uniform float tm;${NOISE}void main(){float l=abs(texture(q,v-vec2(px.x,0)).r),r=abs(texture(q,v+vec2(px.x,0)).r),b=abs(texture(q,v-vec2(0,px.y)).r),t=abs(texture(q,v+vec2(0,px.y)).r),c=texture(q,v).r;vec2 f=.5*vec2(t-b,l-r);f/=length(f)+1e-4;vec2 w=texture(u,v).xy+f*c*k.y*k.x;vec4 D=texture(d,v);float h=min(D.r+D.g*.9+D.b*.45,3.);w.y+=k.z*h*k.x;
 w+=(vec2(n(v*34.+vec2(tm,0.)),n(v*34.+vec2(9.,-tm)))-.5)*h*.55*k.x;w-=w*.0;o=vec4(clamp(w,-22.,22.),0,1);}`);
const FD=prog(FSV,FH+`void main(){float l=texture(u,v-vec2(px.x,0)).x,r=texture(u,v+vec2(px.x,0)).x,b=texture(u,v-vec2(0,px.y)).y,t=texture(u,v+vec2(0,px.y)).y;o=vec4(.5*(r-l+t-b),0,0,1);}`);
const FP=prog(FSV,FH+`void main(){float l=texture(u,v-vec2(px.x,0)).x,r=texture(u,v+vec2(px.x,0)).x,b=texture(u,v-vec2(0,px.y)).x,t=texture(u,v+vec2(0,px.y)).x;o=vec4((l+r+b+t-texture(q,v).x)*.25,0,0,1);}`);
const FG=prog(FSV,FH+`void main(){float l=texture(q,v-vec2(px.x,0)).x,r=texture(q,v+vec2(px.x,0)).x,b=texture(q,v-vec2(0,px.y)).x,t=texture(q,v+vec2(0,px.y)).x;o=vec4(texture(u,v).xy-.5*vec2(r-l,t-b),0,1);}`);
// 뿌리기: m.x 0=속도 1=물감. 속도는 c.xy=방향, c.z=바깥으로 퍼지는 세기, c.w=소용돌이
const FS=prog(`layout(location=0)in vec2 p;layout(location=1)in vec2 q;layout(location=2)in vec4 c;layout(location=3)in vec4 m;out vec2 v;out vec4 k;out vec4 z;void main(){v=q;k=c;z=m;gl_Position=vec4(p.x/640.-1.,1.-p.y/360.,0,1);}`,`in vec2 v;in vec4 k,z;out vec4 o;${NOISE}void main(){float r2=dot(v,v);if(r2>1.)discard;float g=(exp(-r2*4.)-.018);if(z.x<.5){vec2 d=v*vec2(1.,z.w);o=vec4((k.xy+(d*k.z*2.2+vec2(-d.y,d.x)*k.w*2.2)*(.55+.9*n(v*5.+z.z)))*g,0,1);}else{float w=.25+1.5*pow(fbm(v*3.2+z.z),1.2)*1.3;o=k*g*w;}}`);
const vS=[],dS=[];const sp=(L,x,y,rx,ry,c,sd,sq)=>{if(L.length>12000)return;for(const i of[0,1,2,1,3,2]){const u=i&1?1:-1,v=i&2?1:-1;L.push(x+u*rx,y-v*ry,u,v,c[0],c[1],c[2],c[3],L==vS?0:1,0,sd,sq)}};
// 바닥 좌표에서 뿌린다. h: [금,적,청,연기]
const stir=(x,y,z,r,vx,vy,out=0,curl=0,flat=1)=>{if(!on('fx'))return;const q=proj(x,y,z);sp(vS,q[0],q[1],r*q[2],r*q[2]*flat,[vx,vy,out,curl],rnd()*50,flat)};
const pour=(x,y,z,r,h,flat=1)=>{if(!on('fx'))return;const q=proj(x,y,z);sp(dS,q[0],q[1],r*q[2],r*q[2]*flat,h,rnd()*50,flat)};
let lite=0,flT=0,lastC=null;
function fluid(dt){const st=(P,F,un,k,mv=[0,0])=>{bind(F,0);g.useProgram(P.p);unit(P,un);g.uniform2f(P.u('px'),1/VW,1/VH);g.uniform2f(P.u('mv'),mv[0],mv[1]);g.uniform4f(P.u('k'),...(k||[0,0,0,0]));quad()};
 const splat=(L,F)=>{if(!L.length)return;g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE);bind(F,0);g.useProgram(FS.p);g.bindVertexArray(vao[2]);g.bindBuffer(g.ARRAY_BUFFER,buf[2]);g.bufferData(g.ARRAY_BUFFER,new Float32Array(L),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,L.length/12);g.disable(g.BLEND);L.length=0};
 g.disable(g.BLEND);splat(vS,Vf.r);splat(dS,Df.r);flT+=dt*.07;
 // 카메라가 움직이면 유체도 바닥에 붙어 따라 움직인다
 const o=proj(0,0,0),mv=lastC?[-(o[0]-lastC[0])/W,(o[1]-lastC[1])/H]:[0,0];lastC=o;
 st(FC,Cf,{u:Vf.r.t[0]});g.useProgram(FV.p);g.uniform1f(FV.u('tm'),flT);st(FV,Vf.w,{u:Vf.r.t[0],q:Cf.t[0],d:Df.r.t[0]},[dt,.55,.16,0]);Vf.sw();
 st(FD,Gf,{u:Vf.r.t[0]});for(let i=0;i<(lite?5:12);i++){st(FP,Pf.w,{u:Pf.r.t[0],q:Gf.t[0]});Pf.sw()}
 st(FG,Vf.w,{u:Vf.r.t[0],q:Pf.r.t[0]});Vf.sw();
 st(FA,Df.w,{u:Vf.r.t[0],q:Df.r.t[0]},[dt,1,.945**dt,.955**dt],mv);Df.sw();
 st(FA,Vf.w,{u:Vf.r.t[0],q:Vf.r.t[0]},[dt,0,.965**dt,1],mv);Vf.sw()}
