// ---------- 악마의 공격 ----------
// 공격은 전부 자동으로 나간다. 일정 시간마다 나가는 평소 공격, 확률로 터지는 공격, 패링이 부르는 연계가 있다.
// 세기는 강화.js 가 연 노드로 계산하고, 여기서는 움직임과 피해와 이펙트만 다룬다.
let nd=RUNQ?RUNQ.ranks:window.NDN??[0,3,10][lv],br=RUNQ?RUNQ.br:window.BRN||0;if(RUNQ)dm=RUNQ.dm;
// 블렌더에서 구운 획 이펙트. a=발밑 기준점, w=그림 한 변의 칸 수
const FXS={slash:{},claw:{},bite:{},heavy:{},stab:{},noose:{},clash:{},dash:{},ring:{},split:{},crown:{a:-.66},coins:{},pool:{},harden:{a:-.60},nail:{a:-.40},spikes:{a:-.68}};
// u=한 칸의 크기, hold=멈춰 있을 장면, gd=바닥에 깔기
// 절정까지는 구운 속도 그대로, 그 뒤는 TAIL 장면만큼 늘려 천천히 부서지게 한다
const FW=/*FW*/{},TAIL=26,frameOf=e=>{const w=FW[e.n],f=max(0,e.t/e.l*w.n);if(f<=w.b)return f;const u=min(15.999,(f-w.b)/(TAIL*w.n/24)*16),i=floor(u);return mix(w.m[i],w.m[i+1],u-i)};
const fxs=(n,x,y,z,u,o={})=>{const e={k:34,n,x,y,z,u,l:34,t:0,c:DC().c.map(v=>v*.86),hot:HOTC(),fl:1,ro:0,ang:null,up:1,a:1,vx:0,vy:0,vz:0,dr:1,gr:0,sd:0,...o};{const w=FW[n];e.end=w?e.l*(w.b/w.n+TAIL/24):e.l}if(on('fx'))fx.push(e);return e};
function strokes(gd){const L=fx.filter(e=>e.k==34&&e.t>=0&&!!e.gd==gd).sort((a,b)=>b.z-a.z);if(!L.length)return;g.enable(g.BLEND);g.blendFuncSeparate(g.ONE,g.ONE_MINUS_SRC_ALPHA,g.ZERO,g.ONE);g.useProgram(PW.p);g.uniform2f(PW.u('res'),W*SS,H*SS);{const q=proj(P.x,62,P.z);g.uniform3f(PW.u('hero'),q[0],q[1],130*q[2])}
 for(const e of L){const tx=T['fw_'+e.n];if(!tx)continue;const q=proj(e.x,e.y,e.z),h=4*e.u*q[2],a=FXS[e.n].a||0;let an=e.ro,m=e.fl;if(e.ang){const[dx,dz]=e.ang;m=dx<0?-1:1;const B=proj(e.x+dx*120,e.y,e.z+dz*120);an=atan2(q[1]-B[1],abs(B[0]-q[0])+.01)}const C=cos(an),s=sin(an);
  qb.length=0;vq(BX.map(([u,v])=>{const x=u*h,y=(v*e.up-a)*h,X=x*C-y*s,Y=x*s+y*C;return[q[0]+X*m,q[1]-Y]}),0,0,0,0,e.c,e.a);for(let i=0;i<72;i+=12){qb[i+8]=frameOf(e);qb[i+9]=gd?1:0}
  g.uniform3f(PW.u('amb'),...AMB());unit(PW,{tb:tx.t,tC:Fs.t[0],tD:Fs.t[1]});g.uniform3f(PW.u('hot'),...e.hot);g.bindVertexArray(vao[2]);g.bindBuffer(g.ARRAY_BUFFER,buf[2]);g.bufferData(g.ARRAY_BUFFER,new Float32Array(qb),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,6);qb.length=0}g.disable(g.BLEND)}
// 전투 상황. gauge 다음 공격까지 찬 정도(0~1), full 완벽한 패링 횟수
let AU={},bul=[],pile=[],pools=[],dolls=[],todo=[];
function auReset(){for(const o of pools)o.e.hold=0;AU={gauge:0,kills:0,lull:0,still:0,full:0,pw:0};bul=[];pile=[];pools=[];dolls=[];todo=[]}auReset();
const STAT=()=>demonStat(dm,nd,br,{kills:AU.kills,lull:AU.lull/60,coins:pile.length,still:AU.still/60}),later=(t,fn)=>todo.push({t,fn}),alive=f=>foes.includes(f)&&f.st!='dead'&&f.st!='spawn';
const dealt={auto:0,proc:0,parry:0};
function hurtF(f,d,by='auto'){if(!alive(f))return;if(by=='parry')d*=PMUL;if(dm==3)d*=1+.08*STAT().f[0]*(f.nails||0);f.by=by;dealt[by]+=min(d,max(0,f.hp));f.hp-=d;f.hpT=90;f.flash=.9;f.ve+=.14;f.vq=-.10;if(f.hp<=.01&&f.st!='grab')kill(f)}
const inR=(x,z,r)=>foes.filter(f=>alive(f)&&hypot(f.x-x,(f.z-z)*1.15)<r+20);
// 적이 죽을 때마다 부른다
const slow4=(f,n)=>{f.slowT=max(f.slowT||0,n)},others=(f,r=1e9)=>foes.filter(o=>o!=f&&alive(o)&&hypot(o.x-f.x,o.z-f.z)<r).sort((a,b)=>hypot(a.x-f.x,a.z-f.z)-hypot(b.x-f.x,b.z-f.z));
// 좁은 범위로 터지는 곁다리 공격. 획 이펙트 하나와 짧은 빛만 쓴다
function burst(x,z,r,d,n,by='proc',o={}){fxs(n,x,n=='ring'?1:n=='spikes'?3:50,z-6,r*.36,{l:30,gd:n=='ring'?1:0,...o});glow(x,z,r*2.6,.6,DC().h,16);SND.chomp();shake(.2,0,-1);for(const q of inR(x,z,r))hurtF(q,d,by)}
// 핵심 노드 조건에 들어가는 처치 수를 악마마다 다르게 센다
const counts=f=>dm==0?f.by=='parry':dm==2?pools.some(o=>hypot(f.x-o.x,(f.z-o.z)*1.15)<o.r+20):dm==3?f.hitMe:0;
function onKill(f){AU.kills++;AU.lull=0;if(counts(f))RS.prog++;const S=STAT(),n=f.nails||0;
 if(dm==0&&S.f[4])AU.gauge=min(1,AU.gauge+.25*S.f[4]);if(dm==0&&S.f[5]&&f.bit>0)later(8,()=>burst(f.x,f.z,130*S.area,S.dmg*S.f[5],'split','proc',{u:33*S.area,l:36}));for(const e of f.ne||[])e.hold=0;f.nails=0;if(S.curse&&n)for(const o of foes.filter(o=>o!=f&&alive(o)).sort((a,b)=>hypot(a.x-f.x,a.z-f.z)-hypot(b.x-f.x,b.z-f.z)).slice(0,S.curse))later(8,()=>nailIn(o,S,n,0))}
function onHurt(f){const S=STAT();if(S.revenge&&f&&alive(f))later(10,()=>nailIn(f,S,S.revenge,S.pd,'proc'))}
// 패링과 아슬아슬한 회피에 붙는 노드 효과
function onParry(f,perfect){const S=STAT();if(dm==3&&S.f[5])later(16,()=>nailIn(f,S,S.f[5],0));if(dm==4&&perfect&&S.f[5])for(let i=0;i<S.f[5];i++)dolls.push({x:P.x,z:P.z,f,t:-20-i*6,st:0,S,n:0,ph:i*2})}
function onJust(f){const S=STAT();if(S.f[8]&&f)CALL[dm](f,S,S.f[8],P.x0,P.z0);if(dm==1&&S.f[4])for(const[i,c]of pile.splice(0,4*S.f[4]).entries())later(6+i*3,()=>{const t=near();if(t)bul.push({x:c.x,y:20,z:c.z,f:t,d:S.d,S:{...S,p:0},t:4,vx:0,vz:0,hop:9});SND.throw()})}
// 호응: 아슬아슬한 회피에 악마가 답한다. 피한 자리에 악마의 흔적이 남는다
const CALL=[
 (f,S,v,x,z)=>burst(x,z,S.r*1.1,1.2*S.dmg*(v>2?2:v>1?1.4:1),'bite','auto',{y:50,u:S.r*.40}),
 (f,S,v,x,z)=>{for(let i=0;i<2*v;i++)pile.push({x:x+rr(-60,60),z:z+rr(-40,40),t:0});SND.throw()},
 (f,S,v,x,z)=>puddle(x,z,S.r*(v>2?1.1:v>1?.9:.75),S),
 (f,S,v)=>nailIn(f,S,v,.5*S.dmg,'proc'),
 (f,S,v,x,z)=>{for(let i=0;i<v;i++)dolls.push({x:x+i*30,z:z+i*12,f,t:-i*6,st:0,S,n:0,ph:i*2})}];
// 권능: 정해진 시간마다 저절로 나간다. 적이 있을 때만 시간이 흐른다
const POWER=[
 (S,v,L)=>{const f=L.sort((a,b)=>a.hp-b.hp)[0],eat=f.hp<=ET[f.n].hp*DP.hp*(f.el?2.2:1)*[.20,.25,.30][v-1];fxs('crown',f.x,0,f.z+10,26,{l:34});later(12,()=>{if(!alive(f))return;fxs('bite',f.x,56,f.z-8,S.r*.52,{l:34,fl:f.x<P.x?-1:1});hurtF(f,eat?1e3:2.6*S.dmg,'proc');SND.snap();stopF(5);shake(.4,0,-1);glow(f.x,f.z,S.r*3,.9,DC().h,20)})},
 (S,v,L)=>{for(let i=0;i<=v;i++)pile.push({x:P.x+rr(-140,140),z:P.z+rr(-80,80),t:0});for(const[i,c]of pile.entries())later(8+i*2,()=>{const t=L.filter(alive).sort((a,b)=>hypot(a.x-c.x,a.z-c.z)-hypot(b.x-c.x,b.z-c.z))[0];if(!t)return;sparks(c.x,16,c.z,3,atan2(c.z-t.z,t.x-c.x),.2,14,DC().c);hurtF(t,.35*S.dmg,'proc')});SND.throw()},
 (S,v,L)=>{for(const f of L)slow4(f,60*(v+1));fxs('ring',P.x,1,P.z,90,{l:44,gd:1});for(const f of L.slice(0,4))fxs('pool',f.x,1,f.z,20,{l:44,gd:1});SND.slam()},
 (S,v,L)=>{const T=L.filter(f=>v>2||f.nails>0);for(const[i,f]of(T.length?T:L.slice(0,1)).entries())later(i*4,()=>nailIn(f,S,1,.7*S.dmg,'proc'))},
 (S,v,L)=>{const f=L.sort((a,b)=>hypot(a.x-P.x,a.z-P.z)-hypot(b.x-P.x,b.z-P.z))[L.length>>1];pull(f,{...S,r:S.r*1.7,pd:S.pd*(v>2?2:1)})}];
function puddle(x,z,r,S){pools.push({x,z,r,t:0,l:330,S,e:fxs('pool',x,1,z,r/2.7,{l:44,hold:14,gd:1})})}
function onWind(f){const S=STAT();if(dm==3&&rnd()<S.p)nailIn(f,S,1,S.pd,'proc')}
// 못은 적에게 박힌 채로 따라다닌다
function nailIn(f,S,n,d,by='auto'){if(!alive(f))return;f.ne??=[];for(let i=0;i<n;i++){const j=f.nails||0;if(j<5){f.nails=j+1;f.ne.push(fxs('nail',f.x,36,f.z-6,22*(1+.12*S.tier),{l:46,t:-i*3,f,ox:(j-2)*17,oy:30+(j%2)*22,oz:-6-j,hold:13,fl:j%2?1:-1}))}}if(S.f[4]&&f.st=='wind'&&!f.lk)f.t-=18*S.f[4];if(S.f[3]&&f.nails>=5){for(const e of f.ne)e.hold=0;f.ne=[];f.nails=0;later(14,()=>alive(f)&&burst(f.x,f.z,120*S.area,1.6*S.dmg*S.f[3],'spikes','proc'))}if(d){later(4,()=>{hurtF(f,d*n,by);SND.chomp();shake(.14,0,-1)})}}
function harden(f,S,by='proc'){if(!alive(f)||f.st=='grab'||f.wax)return;f.wax=1;f.st='stag';f.t=0;f.len=74;f.vx=f.vz=f.vy=0;marks=marks.filter(m=>m.f!=f);fxs('harden',f.x,2,f.z-12,24*(1+.12*S.tier),{l:74});later(42,()=>{f.wax=0;if(!alive(f))return;hurtF(f,S.pd,by);SND.snap();shake(.35,0,-1);stopF(3);glow(f.x,f.z,300,.9,DC().h,18);if(S.f[4]){sparks(f.x,60,f.z,16,0,3.14,14,DC().c,{up:1});for(const o of others(f,150))hurtF(o,.8*S.dmg*S.f[4],by)}})}
// 평소 공격. 그림자가 적의 발밑에 닿는 순간에 부른다
const AUTO=[
 (f,S)=>{if(S.f[1])for(const o of others(f,S.r*(1.7+.5*S.f[1])))if(o.st=='idle'||o.st=='stag'){const n=hypot(f.x-o.x,f.z-o.z)||1;o.st='stag';o.t=0;o.len=26;o.vx=(f.x-o.x)/n*n*.07;o.vz=(f.z-o.z)/n*n*.07}const bite=(x,z,r,d,by)=>{fxs('bite',x,56,z-8,r*.40,{l:30,fl:Dm.m});for(const o of inR(x,z,r)){o.bit=40;if(S.f[0]){o.bleed=180;o.bd=.3*S.dmg*S.f[0]}hurtF(o,d,by)}SND.chomp();shake(by=='proc'?.5:.24,Dm.m,0);stopF(by=='proc'?6:4);glow(x,z,r*3,.8,DC().h,18)};bite(f.x,f.z,S.r,S.d,'auto');for(let i=0;i<S.f[3];i++)later(11+i*9,()=>bite(f.x+rr(-26,26),f.z,S.r*.72,S.d*.45,'proc'));if(rnd()<S.p)later(16,()=>bite(f.x,f.z,S.r*1.7,S.pd,'proc'))},
 (f,S)=>{const L=foes.filter(alive).sort((a,b)=>(a==f?-1:hypot(a.x-P.x,a.z-P.z))-(b==f?-1:hypot(b.x-P.x,b.z-P.z)));for(let i=0;i<S.num;i++){const t=L[i%min(L.length,1+S.tier)];later(i*5,()=>{if(!alive(t))return;let d=S.d;if(S.gamble&&pile.length){pile.shift();d*=[.5,1.5,S.gamble>1?5:3][rnd()<.4?0:rnd()<.67?1:2]}const a=rr(-.7,.7);bul.push({x:P.x,y:70,z:P.z,f:t,d,S,t:0,vx:sin(a)*5-(P.x-t.x)*.01,vz:cos(a)*3,hop:S.f[1]});SND.throw()})}},
 (f,S)=>{const r=S.r,drop=(f,d)=>later(d,()=>{puddle(f.x,f.z,r,S);for(const o of inR(f.x,f.z,r))hurtF(o,S.d);if(S.f[1])later(8,()=>{burst(f.x,f.z,r*.9,.7*S.dmg*S.f[1],'heavy','proc',{l:34,fl:Dm.m,u:r*.20,y:26,a:.85})});SND.slam();shake(.2,0,-1)});drop(f,3);others(f).slice(0,S.f[5]).forEach((o,i)=>drop(o,12+i*9));AU.still=0},
 (f,S)=>{nailIn(f,S,1,S.d);others(f,420*S.area).slice(0,S.f[1]).forEach((o,i)=>later(6+i*5,()=>nailIn(o,S,1,S.d*.5)))},
 (f,S)=>{const L=foes.filter(alive);for(let i=0;i<S.num;i++)later(i*7,()=>dolls.push({x:P.x,z:P.z,f:i?L[i%L.length]:f,t:0,st:0,S,n:0,ph:rr(0,6)}))}];
function pull(f,S){fxs('noose',f.x,60,f.z-6,S.r*.13,{l:38});SND.maw();for(const o of inR(f.x,f.z,S.r)){if(o!=f&&o.st!='grab'){o.x=mix(o.x,f.x,.1);const n=hypot(f.x-o.x,f.z-o.z)||1;o.st='stag';o.t=0;o.len=46;o.vx=(f.x-o.x)/n*min(15,n*.09);o.vz=(f.z-o.z)/n*min(13,n*.08);marks=marks.filter(m=>m.f!=o)}later(12,()=>hurtF(o,S.pd,'proc'))}}
function demonTick(dt){const S=STAT(),d5=max(dt,.5);for(const q of todo)q.t-=d5;{const R=todo.filter(q=>q.t<=0);todo=todo.filter(q=>q.t>0);for(const q of R)q.fn()}
 const any=foes.some(alive);if(any)AU.lull+=dt;AU.still=P.st=='idle'&&hypot(P.mx||0,P.mz||0)<.6?AU.still+dt:AU.still>0?max(0,AU.still-dt*2):0;
 // 기운이 다 차면 나간다. 그때까지 피하고 막으며 버틴다
 if(any&&!G&&Dm.st=='lurk')AU.gauge=min(1,AU.gauge+dt/60/S.T*(P.hp<=2?HS.glare:1));
 if(any&&S.every&&!G&&(AU.pw+=dt/60)>=S.every){AU.pw=0;POWER[dm](S,S.f[7],foes.filter(alive))}
 const tg=near();if(Dm.st=='lurk'){if(AU.gauge>=1&&tg&&!G&&hypot(tg.x-P.x,tg.z-P.z)<820){Dm.st='nip';Dm.t=0;Dm.f=tg;Dm.o=0;Dm.m=tg.x<P.x?-1:1;Dm.ax=P.x;Dm.az=P.z;AU.gauge=0}}
 else if(Dm.st=='nip'){let f=Dm.f;if(!alive(f)&&!Dm.o){f=Dm.f=near()||f}const k=.24*dt;Dm.ax=mix(Dm.ax,f.x,min(1,k));Dm.az=mix(Dm.az,f.z,min(1,k));if(Dm.t>=(dm==1||dm==4?3:13)&&!Dm.o){Dm.o=1;if(alive(f)&&f.st!='grab')AUTO[dm](f,S)}if(Dm.t>34){Dm.st='lurk';Dm.t=0}}
 for(const f of foes){if(f.bit>0)f.bit-=dt;if(f.bleed>0&&alive(f)){f.bleed-=dt;const h=f.bd*dt/60;f.hp-=h;dealt.proc+=h;f.hpT=max(f.hpT,20);if(frame%7==0)add({k:1,x:f.x+rr(-20,20),y:rr(40,80),z:f.z-10,vy:-1.5,gr:.12,dr:.98,l:26,h:1.5,c:[.9,.05,.05],a:1});if(f.hp<=0&&f.st!='grab')kill(f)}}
 for(const b of bul){b.t+=dt;const f=b.f;if(!alive(f)){b.done=1;pile.push({x:b.x,z:b.z,t:0});continue}const dx=f.x-b.x,dz=f.z-b.z,n=hypot(dx,dz)||1,k=min(1,b.t*.03);b.vx=mix(b.vx,dx/n*15,k);b.vz=mix(b.vz,dz/n*13,k);b.x+=b.vx*dt;b.z+=b.vz*dt;b.y=mix(b.y,58,.1);if(n<34||b.t>90){b.done=1;hurtF(f,b.d);if(b.S.f[0])slow4(f,90*b.S.f[0]);SND.chomp();shake(.10,sign(dx),0);if(b.hop>0&&b.hop<9){const o=others(f,520)[0];if(o)later(1,()=>bul.push({x:f.x,y:60,z:f.z,f:o,d:b.d*.7,S:b.S,t:0,vx:rr(-5,5),vz:4,hop:b.hop-1}))}sparks(b.x,58,b.z-6,5,atan2(-dz,-dx),.8,11,DC().c);
   if(rnd()<b.S.p){fxs('coins',f.x,64,f.z-8,b.S.r*.42,{l:40});for(const o of inR(f.x,f.z,b.S.r*1.4))hurtF(o,b.S.pd,'proc');stopF(4);shake(.4,0,-1);glow(f.x,f.z,340,1,DC().h,22);for(let i=0;i<b.S.f[5];i++)later(15+i*13,()=>burst(f.x+(i?-50:50),f.z+20,b.S.r*1.2,b.S.pd*.6,'coins','proc',{l:40}));for(let i=0;i<3;i++)pile.push({x:f.x+rr(-80,80),z:f.z+rr(-50,50),t:0})}else pile.push({x:f.x+rr(-40,40),z:f.z-rr(10,40),t:0})}}bul=bul.filter(b=>!b.done);while(pile.length>16)pile.shift();for(const c of pile)c.t+=dt;
 for(const o of pools){o.t+=dt;if(o.t>o.l){o.e.hold=0;o.done=1;if(o.S.f[3])burst(o.x,o.z,o.r,o.S.dmg*o.S.f[3],'harden','proc',{y:2,l:40});continue}for(const f of inR(o.x,o.z,o.r)){slow4(f,o.S.f[0]?120*o.S.f[0]:4);const h=o.S.d*o.S.dot*.8*dt/60;f.hp-=h;dealt.auto+=h;f.hpT=max(f.hpT,20);if(f.hp<=0&&f.st!='grab')kill(f);if(floor(o.t/60)!=floor((o.t-dt)/60)&&rnd()<o.S.p)harden(f,o.S)}if(o.S.dot>1&&frame%5==0){const a=rr(0,6.3),q=rr(.2,.85)*o.r;add({k:1,x:o.x+cos(a)*q,y:6,z:o.z+sin(a)*q*.7,vy:rr(1,2.4),dr:.97,l:rr(20,36),h:rr(.8,1.5),c:[1.5,.5,.12],a:1.6,cool:1,wob:.3})}}pools=pools.filter(o=>!o.done);
 for(const o of dolls){o.t+=dt;const f=o.f;if(!alive(f)){const n=near();if(n&&o.st<2){o.f=n;o.st=1}else{o.st=3;o.t=max(o.t,1000)}}if(o.st==2&&o.S.f[1]&&alive(f)){slow4(f,20);if(o.S.f[1]>1&&f.st=='wind'&&!f.lk)f.t-=dt*.35}if(o.st==0&&o.t>12){o.st=1;o.t=0}else if(o.st==1){const dx=f.x+o.S.big*0-o.x,dz=f.z-14-o.z,n=hypot(dx,dz)||1,v=9;o.m=sign(dx)||1;o.x+=dx/n*min(n,v*dt);o.z+=dz/n*min(n,v*.86*dt);if(n<26){o.st=2;o.t=0;if(o.n==0&&!o.q&&rnd()<o.S.p)later(4,()=>pull(f,o.S))}}
  else if(o.st==2){o.x=f.x-o.m*18;o.z=f.z-12;if(o.t>14){o.t=0;o.n++;hurtF(f,o.S.d,o.q?'parry':'auto');SND.chomp();sparks(f.x,70,f.z-10,5,rr(0,6),1,9,DC().c);if(o.n>=3+o.S.f[0]){if(o.S.f[3])burst(f.x,f.z,110,.8*o.S.dmg*o.S.f[3],'ring');const nx=(o.jp||0)<o.S.f[4]&&others(f,700)[0];if(nx){o.jp=(o.jp||0)+1;o.f=nx;o.st=1;o.n=0;o.t=0}else{o.st=3;o.t=0}}}}else if(o.st==3&&o.t>16)o.done=1}dolls=dolls.filter(o=>!o.done)}
const dollY=o=>o.st==1?abs(sin(o.t*.33+o.ph))*26:o.st==2?54+6*sin(o.t*.9):0;
function dollDraw(o){const m=T['doll_'+[1,2,4,1][o.st]]||T.doll_1,k=.50*o.S.big*(o.st==3?1-cl(o.t/16):o.st==0?E3.out(cl(o.t/10)):1),pt=put(o.x,o.z,dollY(o),k),w=m.w*m.k,h=m.h*m.k;mesh(o.st==1&&floor(o.t/7)%2?'doll_3':'doll_'+[1,2,4,1][o.st],q=>pt((q[0]-w/2)*(o.m||1),h-q[1]))}
// 바닥의 금화와 날아가는 금화, 다음 공격까지 남은 기운
function trinkets(){if(on('fx')){for(const c of pile)bq(c.x,9,c.z,13,8,0,2,0,0,0,DMS[1].c.map(v=>v*.62),min(1,c.t/6));for(const b of bul)for(let i=3;i>=0;i--)bq(b.x-b.vx*i*.9,b.y,b.z-b.vz*i*.9,(18-i*3)*max(.3,abs(cos(b.t*.5-i*.3))),18-i*3,0,2,0,0,0,DMS[1].c.map(v=>v*(1-i*.16)),1-i*.24)}}
const gaugeRing=()=>{if(foes.length&&AU.gauge>.01)gq(P.x,1,P.z,66,0,-1,2,AU.gauge,3.1,0,DC().c.map(v=>v*(AU.gauge>.85?.95:.62)),.9)};
// ---------- 패링 연계 ----------
// 악마마다 처음 덮치는 모양, 되돌아오는 모양, 마무리가 다르다
const SIG=[
 (p,x,z,m,s,S)=>fxs('bite',x,66,z-10,[44,50,66][p]*s,{l:[30,28,38][p],fl:p==1?-m:m}),
 (p,x,z,m,s,S)=>{p<2?fxs('claw',x,70,z-10,[42,46][p]*s,{l:32,fl:p?-m:m}):fxs('coins',x,60,z-10,62*s,{l:46})},
 (p,x,z,m,s,S)=>{p<2?fxs('heavy',x,64,z-10,[44,48][p]*s,{l:46,fl:p?-m:m}):0},
 (p,x,z,m,s,S)=>{if(p==1)for(let i=0;i<3;i++)fxs('nail',x+(i-1)*46*s,20,z-10-i,30*s,{l:36,t:-i*3,fl:i%2?1:-1});else fxs(p?'spikes':'stab',x,p?3:66,z-10,[44,0,46][p]*s,{l:[36,0,34][p],fl:m})},
 (p,x,z,m,s,S)=>fxs('noose',x,66,z-10,[42,46,60][p]*s,{l:[36,34,40][p],fl:p==1?-m:m})];
// 마무리에 얹히는 악마의 능력
function finish(f,S,x,z){if(dm==1){const n=pile.length;pile=[];hurtF(f,n*.25*S.dmg,'parry');S.n=n}
 if(dm==2){for(const o of pools){for(const q of inR(o.x,o.z,o.r))if(q!=f)harden(q,S,'parry');o.t=1e9}}
 if(dm==3){const n=f.nails||0;for(const e of f.ne||[])e.hold=0;f.ne=[];f.nails=0;hurtF(f,n*.6*S.dmg,'parry')}
 if(dm==4){for(let i=0;i<1+S.num;i++){const a=i*2.4;dolls.push({x:x+cos(a)*110,z:z+sin(a)*80,f,t:0,st:0,S,n:1,q:1,ph:i})}}}
const FIN=[27,40,48];
function giant(d){const q=G,f=q.f,o=q.t;if(q.pw>3)return showTick(d);q.t+=d*(o>=0&&o<11?.5:1);const t=q.t,al=foes.includes(f)&&f.st!='dead',S=q.S??=STAT(),v=S.tier,s=(q.pw>1?1:.78)*[.80,1,1.18][v],K=s*FXK,m=q.m,F=FIN[v],at=n=>o<n&&t>=n;if(t<13&&al){q.sx=mix(q.sx,f.x,.4);q.sz=mix(q.sz,f.z,.4)}q.x=q.sx;q.z=q.sz;const x=q.sx,z=q.sz;
 if(at(0)){SND.maw();if(v)fxs('crown',x-m*100,0,z+16,40*K,{l:34})}
 if(at(2)){const hit=v?[12,25,F-2]:[12,F-2],ks=[],B=90*s;let D=m,X=x-D*230*s;hit.forEach((h,i)=>{ks.push(...(i?[[h-8,7,X,D],[h-5,3,X,D]]:[[0,1,X,D],[3,2,X,D],[6,3,X,D]]),[h-3,4,X-D*14*s,D],[h,5,x-D*B,D]);if(i<hit.length-1){X=x+D*120*s;ks.push([h+3,6,x-D*B*.6,D]);D=-D}else ks.push([h+9,6,x-D*B*.8,D],[h+18,8,x-D*B*.7,D])});q.act=form(ks,0,z+6,BODY*s,F+42,{sm:.10})}
 if(q.act&&t>=2&&t<F)q.act.t=t-2;
 if(at(14)){SIG[dm](0,x,z,m,K,S);chomp(S)}
 if(v&&at(27)){SIG[dm](1,x,z,m,K,S);stopF(4);shake(.35,-m,0);SND.chomp();glow(x,z,280,.7,DC().h,16);if(al)hurtF(f,.8*S.dmg,'parry')}
 if(dm==2&&v&&at(F-19)&&al)fxs('harden',x,2,z-14,34*K,{l:36});if(dm==1&&at(F-9))for(const c of pile)bul.length<40&&sparks(c.x,10,c.z,2,atan2(z-c.z,x-c.x),.1,24,DC().c);
 if(at(F)){SIG[dm](2,x,z,m,K,S);if(v>1)fxs('ring',x,1,z,52*K,{l:34,gd:1});stopF(7);shake(.6,m,0);SND.snap();glow(x,z,440,1.3,DC().h,26);if(al){finish(f,S,x,z);if(f.st=='grab'){f.x=x+m*30;f.z=z;f.y=60;if(f.hp<=.01)kill(f);f.vx=m*13;f.vz=rr(-3,3);f.vy=9;f.vr=m*.30;if(f.st!='dead'){f.st='stag';f.t=0;f.len=66;f.flash=.8}}}}
 if(t>F+18){G=null;Dm.st='lurk';Dm.t=0}}
function chomp(S){const f=G.f,b=G.pw,x=f.x,z=f.z;cnt.bite++;const w=S.parry[b]*PMUL,d=min(w,max(0,f.hp));dealt.parry+=d;f.hp-=w;f.by='parry';f.st='grab';f.t=0;f.y=0;f.hpT=120;f.flash=1;stopF(b>1?13:8);imp=b>1&&on('flash')&&!on('soft')?3:0;light(b>1?.8:.6,DC().h,x,z);shake(b>1?1:.6,G.m,-.6);punch(b>1?.17:.09,x,z);ca=on('wave')?(b>1?.010:.004):0;boom(x,z,b>1?1.2:.6);SND.snap();glow(x,z,b>1?400:290,b>1?.9:.65,DC().h,32);drag(x,z,b>1?74:50,.8,320);scraps(f,x,60,z,b>1?5:3)}
// 현신: 방이 어두워지고 악마가 온몸을 드러내 모든 적을 한꺼번에 친다. 두 번째 핵심 노드를 열면 완벽한 패링 세 번마다 나온다
function showTick(d){const q=G,o=q.t,S=q.S??=STAT();if(o<-8){const L=foes.filter(alive);q.cx=L.reduce((a,f)=>a+f.x,0)/(L.length||1);q.cz=min(max(...L.map(f=>f.z),P.z)+50,cam.z+190);q.mz=L.reduce((a,f)=>a+f.z,0)/(L.length||1);q.sx=q.cx;q.sz=q.cz-60}q.body=1;q.t+=d;const t=q.t,at=n=>o<n&&t>=n,m=q.m;q.x=q.sx;q.z=q.sz;q.dim=E3.out(cl((t+12)/16))*(1-E3.io(cl((t-74)/18)));
 for(const f of foes)if(alive(f)&&t<60){if(f.st!='grab'){f.st='stag';f.vx=f.vz=0;f.len=90}f.t=0}marks=[];
 if(at(-6)){SND.maw();fxs('crown',q.cx,0,q.cz+20,78,{l:44})}
 if(at(4)){const M=T['st_'+dm+'_0'];M&&form([[0,0,q.cx,m]],0,q.cz,min(.84,580/(M.h*M.k)),104,{i:22,o:64,rise:1})}
 if(at(34)){stopF(10);shake(1,0,-1);punch(.12,q.cx,q.cz-60);light(1,DC().h,q.cx,q.cz-60);SND.perfect();fxs('split',q.cx,60,q.mz-20,80,{l:44,fl:m});for(const[i,f]of foes.filter(alive).entries())later(6+i*4,()=>{SIG[dm](2,f.x,f.z,m,.9,S);if(dm==2)fxs('harden',f.x,2,f.z-14,30,{l:36,t:16});hurtF(f,S.parry[4],'parry');finish(f,S,f.x,f.z);SND.chomp();shake(.6,m,0);if(f.st!='dead'){f.vy=8;f.vx=rr(-8,8)}})}
 if(t>94){G=null;Dm.st='lurk';Dm.t=0}}
// ---------- 성장 고르기 (시험판) ----------
// 악마 노드는 누를 때마다 한 단계씩 오르고 셋을 넘으면 닫힌다. 주인공 노드는 앞에서부터 차례로 열린다
const nr=document.getElementById('nr'),ns=document.getElementById('ns'),hr=document.getElementById('hr'),sr=document.getElementById('sr'),btn=(p,t,on,fn,ti)=>{const b=document.createElement('button');b.textContent=t;b.setAttribute('aria-pressed',!!on);if(ti)b.title=ti;b.onclick=fn;p.append(b)};
function nodesUI(){nr.textContent='';const D=DEMONS[dm],R=ranksOf(nd);NODES.forEach((q,i)=>btn(nr,nodeName(dm,i,br)+(q.core?'':' '+'●'.repeat(R[i])+'○'.repeat(RANK-R[i])),R[i],()=>{const A=[...R];A[i]=(R[i]+1)%(q.core?2:RANK+1);setNodes(A)},nodeText(dm,i,max(1,R[i]),br)));D.br.forEach((q,i)=>btn(nr,`갈래: ${q.n}`,i==br,()=>{br=i;setNodes(nd)}));
 const S=demonStat(dm,nd,br);ns.textContent=`${D.auto} ${S.T.toFixed(1)}초마다 · 피해 ${S.dmg.toFixed(2)}배 · 범위 ${S.area.toFixed(1)}배 · ${D.proc} ${Math.round(S.p*100)}%`+NODES.map((q,i)=>R[i]&&(!q.core||i==2||S.core>1)?` · ${nodeText(dm,i,R[i],br).split('. ').slice(q.core?0:1).join('. ')}`:'').join('')}
function setNodes(n){nd=n;const v=demonStat(dm,n,br).tier;lv=v;G=null;for(const f of foes)if(f.st=='grab'){f.st='stag';f.t=0;f.len=40}[...lr.children].forEach((b,j)=>b.setAttribute('aria-pressed',[0,3,10][j]==n));nodesUI()}
function setHero(w){HERO_W=w={...newHero(),...w};HS=heroStat(w);const k=P.hp/P.max;P.max=HS.hp;P.hp=max(1,Math.round(k*P.max))}
function growUI(){if(RUNQ)return;hr.textContent=sr.textContent='';for(const k in TRAIN){const r=HERO_W[k],q=TRAIN[k];btn(hr,q.n+' '+'●'.repeat(r)+'○'.repeat(q.max-r),r,()=>{setHero({...HERO_W,[k]:(r+1)%(q.max+1)});growUI()},q.t(HS))}for(const k in HERO)HERO[k].forEach(([n,t],j)=>btn(hr,n,j<HERO_W[k],()=>{setHero({...HERO_W,[k]:j+1==HERO_W[k]?j:j+1});growUI()},`${k}: ${t}`));for(let i=1;i<=STAGES;i++)btn(sr,`${RG[reg].n} ${i}단계`,i==stg,()=>{stg=i;setDepth();newRun(reg);growUI()},depthStat(depthOf(reg,i)).rules.join(', '))}
