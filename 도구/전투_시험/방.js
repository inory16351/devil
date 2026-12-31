// 던전 맵 생성. 같은 씨앗값이면 언제나 같은 맵이 나온다.
const RNG=s=>{let q=(Math.floor(s*7919)%2147483646+2147483646)%2147483646+1;const f=()=>{q=q*16807%2147483647;return (q-1)/2147483646};for(let i=0;i<5;i++)f();return f};
// ---------- 한 판의 길 ----------
// 방의 종류와 순서는 고정하고 갈림길만 만든다. 어느 길로 가도 전투방 10, 쉬는 방이나 기억 방 2, 제단 1, 보스 1이 나온다
const RUN='전전전쉼전전전제전전쉼전전왕';
function genRun(seed){const R=RNG(seed),L=[...RUN].map((k,i)=>{const n=i==0||k=='제'||k=='왕'?1:2+(R()<.45),a=[];for(let j=0;j<n;j++)a.push({k:k=='쉼'?(j%2^(i>6)?'기':'쉼'):k,hard:false,to:[],x:i,y:n==1?.5:.14+.72*j/(n-1)+(R()-.5)*.10});if(k=='전'&&i>1&&n>1)a[Math.floor(R()*n)].hard=true;return a});
 // 두 층을 위에서부터 차례로 잇는다. 번호가 줄어드는 일이 없어서 길이 서로 엇갈리지 않고, 외딴 방도 생기지 않는다
 for(let i=0;i<L.length-1;i++){const A=L[i],B=L[i+1];let a=0,b=0;A[0].to.push(0);while(a<A.length-1||b<B.length-1){const da=a<A.length-1,db=b<B.length-1,r=R();if(da&&db&&r<.55){a++;b++}else if(db&&(!da||r<.78))b++;else a++;A[a].to.push(b)}}
 return L}
// ---------- 방 모양 ----------
// 이어진 뼈대(한가운데 싸움터, 옆으로 붙은 덩어리, 입구와 출구로 가는 길)를 먼저 놓고 셀룰러 오토마타로 가장자리만 깎는다
const GX=72,GZ=40,RW=1440,RD=760,CXW=2*RW/GX,CZW=2*RD/GZ;
function genRoom(seed,nExit=1,kind='전'){const R=RNG(seed),N=GX*GZ,wx=i=>(i%GX+.5)*CXW-RW,wz=i=>((i/GX|0)+.5)*CZW-RD,el=[],big=kind=='왕'?1.18:kind=='전'?1:.82;
 const core=[(560+R()*120)*big,(300+R()*50)*big];el.push([0,0,...core]);const lob=2+Math.floor(R()*3),a0=R()*6.283;for(let i=0;i<lob;i++){const a=a0+i*6.283/lob+(R()-.5)*.8;el.push([Math.cos(a)*(480+R()*200)*big,Math.sin(a)*(170+R()*90),220+R()*190,140+R()*90])}
 const ex=[];for(let i=0;i<nExit;i++){const x=nExit==1?(R()-.5)*420:-560+1120*i/(nExit-1)+(R()-.5)*150;ex.push([x,540])}const ent=[(R()-.5)*500,-520];
 const seg=(x,z,a,b,w)=>{const u=b[0]-a[0],v=b[1]-a[1],t=Math.max(0,Math.min(1,((x-a[0])*u+(z-a[1])*v)/(u*u+v*v)));return Math.hypot(x-a[0]-u*t,z-a[1]-v*t)-w};
 const way=[...ex.map(e=>[[e[0]*.62,120],e,120]),[[ent[0]*.6,-120],ent,130]],hard=new Uint8Array(N);let g=new Uint8Array(N);
 for(let i=0;i<N;i++){const x=wx(i),z=wz(i);let d=9;for(const[a,b,r,s]of el)d=Math.min(d,Math.hypot((x-a)/r,(z-b)/s));for(const[a,b,w]of way)if(seg(x,z,a,b,w)<0)hard[i]=1;if(Math.hypot(x/core[0],z/core[1])<.93)hard[i]=1;const edge=i%GX<3||i%GX>GX-4||i<GX*2||i>=N-GX*2;g[i]=hard[i]||!edge&&(d<.92||R()<1.75-d*1.12)?1:0;if(edge)g[i]=0}
 for(let k=0;k<5;k++){const h=g.slice();for(let i=0;i<N;i++){const X=i%GX,Y=i/GX|0;if(!X||!Y||X==GX-1||Y==GZ-1){h[i]=0;continue}let c=0;for(let a=-1;a<2;a++)for(let b=-1;b<2;b++)c+=g[i+a+b*GX];h[i]=hard[i]||c>=5?1:0}g=h}
 // 싸움터에서 걸어갈 수 없는 땅은 지우고, 안쪽에 뚫린 구멍은 메운다
 const flood=(s,v)=>{const m=new Uint8Array(N),q=[s];m[s]=1;while(q.length){const c=q.pop(),X=c%GX;for(const n of[X?c-1:-1,X<GX-1?c+1:-1,c-GX,c+GX])if(n>=0&&n<N&&!m[n]&&g[n]==v){m[n]=1;q.push(n)}}return m};
 const mid=GX*(GZ>>1)+(GX>>1);g=flood(mid,1);const out=flood(0,0);for(let i=0;i<N;i++)g[i]=out[i]?0:1;
 // 가장자리까지의 거리. 안쪽은 양수, 바깥은 음수
 const D=new Float32Array(N),B=[];for(let i=0;i<N;i++){const X=i%GX;for(const[n,x,z]of[[X<GX-1?i+1:i,.5,0],[i+GX<N?i+GX:i,0,.5]])if(g[n]!=g[i])B.push([wx(i)+x*CXW,wz(i)+z*CZW])}
 for(let i=0;i<N;i++){const x=wx(i),z=wz(i);let d=1e9;for(const b of B)d=Math.min(d,(b[0]-x)**2+(b[1]-z)**2);D[i]=Math.sqrt(d)*(g[i]?1:-1)}
 let S=D;for(let k=0;k<2;k++){const E=S.slice();for(let i=0;i<N;i++){const X=i%GX,Y=i/GX|0;if(!X||!Y||X==GX-1||Y==GZ-1)continue;let c=0;for(let a=-1;a<2;a++)for(let b=-1;b<2;b++)c+=S[i+a+b*GX]*(a&&b?1:a||b?2:4);E[i]=c/16}S=E}
 const F=(x,z)=>{const u=Math.max(0,Math.min(GX-1.001,(x+RW)/CXW-.5)),v=Math.max(0,Math.min(GZ-1.001,(z+RD)/CZW-.5)),X=u|0,Y=v|0,a=u-X,b=v-Y,i=X+Y*GX;return(S[i]*(1-a)+S[i+1]*a)*(1-b)+(S[i+GX]*(1-a)+S[i+GX+1]*a)*b};
 return{seed,kind,g,D:S,F,exits:ex,ent,R}}
// 땅 밖으로 나가려 하면 가장자리를 따라 미끄러지게 한다
function keepIn(room,o,m){for(let k=0;k<4;k++){const f=room.F(o.x,o.z);if(f>=m)return;const e=14,gx=room.F(o.x+e,o.z)-room.F(o.x-e,o.z),gz=room.F(o.x,o.z+e)-room.F(o.x,o.z-e),l=Math.hypot(gx,gz);if(l<1e-3){o.x*=.97;o.z*=.97;continue}o.x+=gx/l*(m-f);o.z+=gz/l*(m-f)}}
if(typeof module!='undefined')module.exports={genRun,genRoom,keepIn,GX,GZ,RW,RD};
