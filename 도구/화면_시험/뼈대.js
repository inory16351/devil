// 전투 시험판의 뼈대를 그대로 쓴다. 투명한 판에 그린 뒤 맵으로 옮긴다
const RIG=(()=>{const Q=420,U=3,c=document.createElement('canvas');c.width=c.height=Q;const g=c.getContext('webgl',{premultipliedAlpha:true,antialias:true,preserveDrawingBuffer:true});if(!g)return null;
const sh=(t,s)=>{const x=g.createShader(t);g.shaderSource(x,s);g.compileShader(x);return x},p=g.createProgram();g.attachShader(p,sh(g.VERTEX_SHADER,'attribute vec4 a;varying vec2 v;void main(){v=a.zw;gl_Position=vec4(a.x/210.-1.,1.-a.y/210.,0,1);}'));g.attachShader(p,sh(g.FRAGMENT_SHADER,'precision mediump float;varying vec2 v;uniform sampler2D t;void main(){gl_FragColor=texture2D(t,v);}'));g.linkProgram(p);g.useProgram(p);
const vb=g.createBuffer();g.bindBuffer(g.ARRAY_BUFFER,vb);g.enableVertexAttribArray(0);g.bindAttribLocation(p,0,'a');g.linkProgram(p);g.useProgram(p);g.vertexAttribPointer(0,4,g.FLOAT,false,0,0);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);g.pixelStorei(g.UNPACK_PREMULTIPLY_ALPHA_WEBGL,true);
const T={},PT=/*PART*/{},JT=/*JOINT*/{},EJ=/*EJ*/{};
const need=(n,src,w,h)=>{const o=T[n]={w,h,ok:0},m=new Image;m.onload=()=>{o.t=g.createTexture();g.bindTexture(g.TEXTURE_2D,o.t);g.texImage2D(g.TEXTURE_2D,0,g.RGBA,g.RGBA,g.UNSIGNED_BYTE,m);for(const k of[g.TEXTURE_WRAP_S,g.TEXTURE_WRAP_T])g.texParameteri(g.TEXTURE_2D,k,g.CLAMP_TO_EDGE);g.texParameteri(g.TEXTURE_2D,g.TEXTURE_MIN_FILTER,g.LINEAR);if(!w){o.w=m.width;o.h=m.height}o.ok=1};m.src=src;return o};
for(const n in PT)need(n,PT[n][0],PT[n][1],PT[n][2]);
const {sin,cos,min,max,abs,hypot,PI,sign,floor}=Math,cl=(x,a=0,b=1)=>min(b,max(a,x)),mix=(a,b,t)=>a+(b-a)*t,ss=(a,b,x)=>{const t=cl((x-a)/(b-a));return t*t*(3-2*t)};
let mode='c',K=1,shade=[0,0];const proj=()=>[Q/2,Q-60,K],S=1;
function mesh(n,f){const o=T[n];if(!o||!o.ok)return;const nx=14,ny=18,v=[],P=[];for(let j=0;j<=ny;j++)for(let i=0;i<=nx;i++){const q=f([o.w*i/nx,o.h*j/ny]);P.push([q[0],q[1],i/nx,j/ny])}for(let j=0;j<ny;j++)for(let i=0;i<nx;i++){const a=j*(nx+1)+i;for(const k of[a,a+1,a+nx+1,a+1,a+nx+2,a+nx+1])v.push(...P[k])}g.bindTexture(g.TEXTURE_2D,o.t);g.bufferData(g.ARRAY_BUFFER,new Float32Array(v),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,v.length/4)}
/*SHARED*/
const wipe=k=>{K=k;g.viewport(0,0,Q,Q);g.clearColor(0,0,0,0);g.clear(g.COLOR_BUFFER_BIT)},DN={앞오른쪽:'FR',앞왼쪽:'FL',뒤오른쪽:'BR',뒤왼쪽:'BL'};
const HK=104/1500; // 은신처에서 주인공 키 104
const out=(G,x,y)=>G.drawImage(c,x-Q/2/U,y-(Q-60)/U,Q/U,Q/U);
return{HK,pre:(k,im)=>{if(im&&!T[k])need(k,im,0,0)},ready:()=>Object.values(T).every(o=>o.ok),
 // H.w: 걸음 위상, H.v: 0~1 빠르기
 hero(G,H,t){const d=DN[H.dir],m=DIR[d].m,v=H.v,s=Math.asin(.95*sin(H.w))/1.253,q=cos(H.w),b=sin(t*.055),ps={...P0};ps.by=5+b*5;ps.head=.02*sin(t*.055-.7);ps.aw=-.08*b;ps.f=-.05*b;
  ps.l1=.55*v*s;ps.l2=-.55*v*s;/* 디딘 발은 땅에 붙어 뒤로 밀리고, 든 발은 무릎을 굽혀 앞으로 나간다 */ps.k1=.85*v*max(0,-q);ps.k2=.85*v*max(0,q);ps.y=9*v*abs(q);ps.lean=.09*v*(abs(H.vx)>1?1:.3)+(H.al||0)*m;arms(ps,d,v,s);ps.by+=26*v*s*s;ps.head+=.03*v*sin(H.w*2);H.ps=ps;
  wipe(HK*U);rig(d,ps,H.sp,0,0).draw();out(G,H.x,H.y)},
 // 걸음마다 밀린 만큼 머리카락, 치마, 램프가 늦게 따라온다
 follow(H,ax){const s=H.sp;if(H.ps)sway(DN[H.dir],H.ps,s,H.vx/HK*.8,1);const m=DIR[DN[H.dir]].m;s.t++;s.vs+=(-H.vx*13-s.skirt)*.10-s.vs*.17-ax*3;s.skirt=cl(s.skirt+s.vs,-150,150);s.vh+=(-H.vx*.028-s.hair)*.12-s.vh*.16;s.hair=cl(s.hair+s.vh,-.32,.32);s.flare=mix(s.flare,.01+H.v*.05,.2);s.vl+=-.04*sin(s.lamp)-s.vl*.07-ax*.03+.006*H.v*sin(H.w);s.lamp=cl(s.lamp+s.vl,-.8,.8)},
 cv:c,put:(G,x,y,z)=>G.drawImage(c,x-Q/2/z,y-(Q-60)/z,Q/z,Q/z),
 // D.h: 화면에서의 키. 돌려주는 값은 그림 1px에 들어간 화소 수
 beast(D,n,t,im,key){const o0=key==n&&n=='허기'?0:T[key]||need(key,im,0,0);if(o0&&!o0.ok)return 0;const h=D.h,U=min(3,335/h,o0?385*o0.h/(o0.w*h):9),v=D.v,hop=abs(sin(D.w))*(n=='게으름'?.12:n=='탐욕'||n=='원한'?.6:1),land=1-cl(hop*3);wipe(U);
  if(!o0){const V='rab_'+(D.b?'B':'F'),{z,j}=EJ[V],R=j.root,k=h/860*U,q={earA:.05*sin(t*.05)-D.e*1.1,earB:-.04*sin(t*.05)-D.e*1.1,head:.04*sin(t*.045)+D.e*.3+.05*v*sin(D.w*2),armA:.12*sin(t*.05)+.55*v*sin(D.w),armB:-.12*sin(t*.05)-.55*v*sin(D.w)},sq=.03*sin(t*.05)+.13*v*land-.06*v*hop,oy=13*v*hop;
   const base=p=>{const x=(p[0]-R[0])*(1+sq*.8),y=(p[1]-R[1])*(1-sq*.95),r=rot([x,y],[0,0],(.05*v*sin(D.w)-.08*v)*ss(0,-420,y));return[Q/2+r[0]*k*(D.f?1:-1),Q-60+r[1]*k-oy*U]};
   for(const n of z){const a=q[n]||0,c0=j[n],P1=PAR[n],pa=P1?q[P1]||0:0,pc=P1&&j[P1],ear=n[0]=='e';mesh(V+'_'+n,p=>{if(a)p=rot(p,c0,ear?a*(.55+.8*ss(60,420,hypot(p[0]-c0[0],p[1]-c0[1]))):a);if(pa)p=rot(p,pc,pa);return base(p)})}}
  else{const o=o0,k=h/o.h*U,sq=.02*sin(t*.05)+.10*v*land-.05*v*hop;mesh(key,p=>{const u=1-p[1]/o.h,x=(p[0]-o.w/2)*(1+sq),y=(o.h-p[1])*(1-sq),lag=(-D.e*.5*o.h+.05*o.h*v*sin(D.w)+.012*o.h*sin(t*.045))*u*u,st=u<.28?sin(D.w)*v*.05*o.h*(1-u/.28)*sign(x):0;return[Q/2+(x+lag)*k*(D.f?-1:1),Q-60-(y+max(0,st)+8*v*hop/h*o.h)*k]})}
  return U}}})();
