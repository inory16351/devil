const JT=/*JOINT*/{},S=.13;
const O={stop:['히트 스톱',1],flash:['플래시',1],soft:['약한 플래시',0],shake:['화면 흔들림',1],zoom:['카메라 줌',1],slow:['슬로 모션',1],fx:['빛 이펙트',1],wave:['충격파와 색 번짐',1],ghost:['잔상',1],anim:['예비 동작과 후속 동작',1],snd:['소리',1]},on=k=>O[k][1];
const {sin,cos,PI,min,max,abs,hypot,exp,floor,atan2,sign}=Math,cl=(x,a=0,b=1)=>min(b,max(a,x)),ss=(a,b,x)=>{x=cl((x-a)/(b-a));return x*x*(3-2*x)},mix=(a,b,t)=>a+(b-a)*t;
let seed=11;const rnd=()=>{seed=(seed*16807)%2147483647;return seed/2147483647},rr=(a,b)=>a+rnd()*(b-a);
const rot=(q,c,r)=>{const x=q[0]-c[0],y=q[1]-c[1],C=cos(r),s=sin(r);return[c[0]+x*C-y*s,c[1]+x*s+y*C]};
const E3={lin:x=>x,out:x=>1-(1-x)**3,in:x=>x*x*x,io:x=>x*x*(3-2*x),snap:x=>1-(1-x)**5};
const GOLD=[1.,.42,.08],HOT=[1.,.58,.20],RED=[1.,.07,.05],CYAN=[.16,.62,1.],VIO=[.55,.22,1.],EMB=[1.,.30,.05];
// ---------- 주인공 뼈대: 네 방향이 각각 다른 그림과 관절을 쓴다 ----------
const DIR={FR:{m:1,w:.42,s:-1.72,f:-2.08,e:-.28,z:['armE','leg2','leg1','head','dress','lamp','armL','cord']},FL:{m:-1,w:-.45,s:.8,f:1.1,e:.25,z:['leg1','leg2','head','lamp','armL','cord','dress','armE']},BR:{m:1,w:.45,s:-.8,f:-1.1,e:-.25,z:['leg2','leg1','lamp','armL','cord','head','dress','armE']},BL:{m:-1,w:-.42,s:1.72,f:2.08,e:.28,z:['armE','leg1','leg2','head','dress','lamp','armL','cord']}};
const P0={x:0,y:0,by:0,lean:0,wl:0,sq:0,head:0,aw:0,f:0,l1:0,l2:0,k1:0,k2:0};let shade=[0,0];
const put=(X,Z,Y,k)=>{const b=proj(X,0,Z);return mode=='s'?(lx,up)=>{const q=proj(X+lx*k+shade[0]*up*k,0,Z+shade[1]*up*k);return[q[0],q[1]]}:(lx,up)=>[b[0]+lx*k*b[2],b[1]-(up*k+Y*.8)*b[2]]};
function rig(d,p,sp,X,Z,Y=0){const D0=DIR[d],J=JT[d],m=D0.m,R=J.root,pt=put(X+p.x*m,Z,Y+p.y,S);
 const world=q=>{const w=ss(R[1]-70,R[1]-430,q[1]);let r=[R[0]+(q[0]-R[0])*(1+p.sq),R[1]+(q[1]+p.by*w-R[1])*(1-p.sq)];r=rot(r,R,(p.lean*m+p.wl)*ss(R[1],R[1]-640,q[1]));return pt(r[0]-R[0],R[1]-r[1])};
 const leg=(j,a,b)=>q=>world(rot(rot(q,j[1],b*ss(j[1][1]-50,j[1][1]+50,q[1])),j[0],a));
 const arm=(j,a,b,al0)=>q=>{const dx=j[2][0]-j[0][0],dy=j[2][1]-j[0][1],n=hypot(dx,dy),al=((q[0]-j[1][0])*dx+(q[1]-j[1][1])*dy)/n;q=rot(q,j[1],b*(al0?1:ss(-70,70,al)));return world(rot(q,j[0],a))};
 const w=p.aw,a=w<0?-w*D0.w:w<=1?w*D0.s:mix(D0.s,D0.f,(w-1)*5),e=w>0?w*D0.e:w*D0.e*.8,H=arm(J.armL,a,e,1),hp=q=>H(J.piv),s0=proj(X,0,Z)[2]*S;
 const hand=[H(J.piv)[0],H(J.piv)[1]],lamp=q=>{if(mode=='s')return H(q);const r=rot([(q[0]-J.piv[0])*s0,(q[1]-J.piv[1])*s0],[0,0],sp.lamp);return[hand[0]+r[0],hand[1]+r[1]]};
 const F={armL:arm(J.armL,a,e),cord:H,armE:arm(J.armE,p.f*m*.8,p.f*m*.3),leg1:leg(J.leg1,p.l1*m,p.k1*m),leg2:leg(J.leg2,p.l2*m,p.k2*m),lamp,
  head:q=>world(rot(rot(q,J.hair,sp.hair*ss(170,420,hypot(q[0]-J.hair[0],q[1]-J.hair[1]))),J.neck,p.head*m)),
  dress:q=>{const k=ss(820,1420,q[1]);return world([q[0]+sp.skirt*k*k*(1+.12*sin(q[0]*.012+sp.t*.09))+(q[0]-R[0])*k*sp.flare,q[1]-abs(sp.skirt)*.1*k*k])}};
 return{hand,lampPos:lamp(J.lampC),draw(){for(const n of D0.z)mesh(d+'_'+n,F[n])}}}
function keys(L,t){let i=0;while(i<L.length-1&&t>=L[i+1][0])i++;const a=L[i],b=L[i+1];if(!b)return{...P0,...a[1]};const k=E3[b[2]||'io']((t-a[0])/(b[0]-a[0])),o={};for(const n in P0)o[n]=mix(a[1][n]||0,b[1][n]||0,k);return o}
const AN={x:-8,by:36,lean:-.08,head:-.05,aw:-1,f:-.3,sq:.04},SW={x:10,by:-6,lean:.14,head:.03,aw:1,f:.7,l1:.22,l2:-.16},FT={x:16,by:8,lean:.18,head:.06,aw:1.2,f:.95,l1:.26,l2:-.2};
const PARRY=[[0,{}],[2,AN,'out'],[5,SW,'in'],[10,FT,'snap'],[17,{...FT,lean:.12,aw:1.05},'io'],[36,{},'io']],PARRY0=[[0,{}],[5,SW,'lin'],[24,{},'lin']];
const DODGE=[[0,{}],[2,{by:60,sq:.06},'out'],[5,{y:22,wl:.30,sq:-.07,aw:-.6,f:-.5,l1:.6,l2:-.5,k1:.3,k2:.3},'out'],[11,{wl:.24,by:20,aw:-.5,f:-.4,l1:.5,l2:-.5},'io'],[15,{by:66,wl:-.10,sq:.06,aw:-.7,f:.3,l1:.3,l2:-.3},'out'],[25,{},'io']],DODGE0=[[0,{}],[4,{wl:.12},'lin'],[14,{wl:.12},'lin'],[20,{},'lin']];
const HURT=[[0,{x:-6,lean:-.2,head:-.14,aw:-1.2,f:-.8,by:20,l1:.25}],[8,{x:-14,lean:-.26,head:.1,aw:-1.4,f:-.9,by:34,l1:.35,l2:-.2},'out'],[28,{},'io']];
// ---------- 상태 ----------
const P={x:0,z:-40,vx:0,vz:0,dir:'FR',fx:1,fz:0,st:'idle',t:0,buf:null,bt:0,cd:0,win:0,flash:0,turn:0,walk:0,y:0,pose:{...P0},sp:{hair:0,skirt:0,lamp:0,flare:0,t:0,vh:0,vs:0,vl:0}};
let foes=[],frame=0,freeze=0,ts=1,slow=0,slowTo=1,trauma=0,kick=[0,0],zoom=0,zc=[0,0],imp=0,des=0,hurt=0,ca=0,fl=0,flc=GOLD,wave=null,bite=null,ghosts=[],pend=null,auto=0,token=70,spawnT=0,N=3,cnt={perfect:0,good:0,just:0,hit:0,kill:0};
const inp={x:0,z:0},held={};const say=t=>log.textContent=t;
const PROPS=[['tree',-520,300,1.05],['tree',560,250,.95],['column',-300,330,.9],['column',290,345,1],['grave1',-90,350,.85],['grave2',95,365,.9],['grave1',480,60,.75],['grave2',-545,40,.85],['fence',-420,345,.95],['fence',430,330,.95],['candle',-215,262,.42],['candle',395,-215,.42],['candle',-470,-170,.42],['grass',-600,180,.5],['grass',210,320,.42],['grass',-330,-250,.45],['grass',560,-130,.5],['thistle',-160,345,.42],['thistle',535,120,.45],['thistle',-560,-90,.45],['thistle',120,-330,.45],['grave2',-640,-230,1],['grave1',650,-210,.95],['grass',-60,-375,.7],['tree',-800,120,1.2],['tree',830,40,1.15],['grass',330,-370,.7],['thistle',-420,-385,.8]].map(([k,x,z,s],i)=>({k,x,z,s,m:i%2?1:-1}));
const CAND=PROPS.filter(p=>p.k=='candle');
// ---------- 소리 ----------
let ac;const wake=()=>{try{ac=ac||new(window.AudioContext||webkitAudioContext)();ac.resume()}catch(e){}};
function tone(fr,d,v,ty='sine',to,dl=0){if(!ac||!on('snd'))return;const t=ac.currentTime+dl,o=ac.createOscillator(),q=ac.createGain();o.type=ty;o.frequency.setValueAtTime(fr,t);if(to)o.frequency.exponentialRampToValueAtTime(to,t+d);q.gain.setValueAtTime(v,t);q.gain.exponentialRampToValueAtTime(.0005,t+d);o.connect(q).connect(ac.destination);o.start(t);o.stop(t+d)}
function noise(d,v,f0,f1,Q=1){if(!ac||!on('snd'))return;const t=ac.currentTime,n=ac.sampleRate*d|0,b=ac.createBuffer(1,n,ac.sampleRate),a=b.getChannelData(0);for(let i=0;i<n;i++)a[i]=(Math.random()*2-1)*(1-i/n)**2;const s=ac.createBufferSource(),f=ac.createBiquadFilter(),q=ac.createGain();s.buffer=b;f.type='bandpass';f.Q.value=Q;f.frequency.setValueAtTime(f0,t);f.frequency.exponentialRampToValueAtTime(f1,t+d);q.gain.value=v;s.connect(f).connect(q).connect(ac.destination);s.start()}
const SND={swing(){noise(.13,.3,700,2400,1.2)},perfect(){for(const[f,v,d]of[[1180,.15,.9],[1873,.11,.7],[2790,.08,.5],[4120,.05,.3]])tone(f,d,v,'triangle');tone(150,.22,.55,'sine',46);noise(.06,.6,5200,2500,.7)},good(){for(const[f,v,d]of[[860,.14,.3],[1390,.09,.22]])tone(f,d,v,'triangle');tone(130,.14,.4,'sine',55);noise(.05,.45,3200,1500,.7)},dodge(){noise(.2,.38,1500,350,.9)},just(){noise(.45,.35,300,1900,2);tone(90,.5,.35,'sine',42);tone(1560,.5,.05,'sine',1500)},tell(){tone(2100,.09,.06,'triangle')},maw(){noise(.35,.4,140,420,1.5);tone(70,.35,.3,'sawtooth',45)},snap(){noise(.12,.8,1800,220,.5);tone(95,.4,.7,'sine',30);tone(420,.1,.2,'square',90)},hurt(){tone(110,.25,.5,'square',40);noise(.14,.5,900,200,.6)}};
// ---------- 이펙트 ----------
let fx=[];const add=o=>{if(on('fx')||o.must)fx.push({t:0,x:0,y:0,z:0,vx:0,vy:0,vz:0,dr:.92,gr:0,a:1,e:0,sd:rr(0,40),...o})};
function sparks(x,y,z,n,ang,spread,sp,cols,sz=1){for(let i=0;i<n;i++){const a=ang+rr(-spread,spread),v=rr(.25,1)*sp;add({k:1,x,y,z,vx:cos(a)*v,vz:sin(a)*v,vy:rr(-.1,.75)*sp*.6,gr:.42,dr:.90,l:rr(12,30),w:rr(16,38)*sz,h:rr(2.2,4.2)*sz,c:cols[i%cols.length],a:rr(1,2.2)})}}
function flames(x,y,z,n,r,c,sz,l=26,up=2){for(let i=0;i<n;i++){const a=rr(0,6.3),d=rr(0,r);add({k:4,x:x+cos(a)*d,y:y+rr(-10,16),z:z+sin(a)*d*.8,vx:cos(a)*rr(.5,3),vz:sin(a)*rr(.5,3),vy:rr(.4,1)*up,l:rr(.6,1.1)*l,w:rr(.5,1.05)*sz,c,a:.5})}}
function embers(x,y,z,n,r,c){for(let i=0;i<n;i++)add({k:0,x:x+rr(-r,r),y:y+rr(-20,40),z:z+rr(-r,r)*.7,vx:rr(-2.4,2.4),vz:rr(-1.6,1.6),vy:rr(.6,3.2),dr:.965,gr:-.02,l:rr(35,80),w:rr(3,7.5),c,a:2.2,tw:1})}
const ring=(x,z,r,l,c,a=1.2,th=.16,dl=0)=>add({k:2,g:1,x,z,y:4,w:r,l,c,a,e:th,t:-dl,must:0}),flare=(x,y,z,w,l,c,a=1)=>{add({k:5,x,y,z,w,l,c,a});add({k:0,x,y,z,w:w*.6,l:l*1.2,c,a:a*.45})},boom=(x,z,s)=>{if(on('wave'))wave={x,z,t:0,s}};
const shake=(t,x,y)=>{if(on('shake')){trauma=max(trauma,t);kick=[x*12,-y*9]}},punch=(v,x,z)=>{if(on('zoom')){zoom=max(zoom,v);zc=[x,z]}};
const beams=(x,y,z,n,c,L,l)=>{for(let i=0;i<n;i++){const a=rr(0,6.28);add({k:1,rad:1,x,y,z,ra:a,w:rr(.5,1)*L,h:rr(3,7),l:rr(.6,1)*l,c,a:rr(.8,1.6)})}};
const slash=(x,z,ang,r,sp,c,l,a=1.3,fp=1,y=62)=>add({k:3,g:1,x,z,y,w:r,ang,fp,l,c,a,e:sp});
// ---------- 판정 ----------
const face=(dx,dz)=>{const n=hypot(dx,dz)||1;P.fx=dx/n;P.fz=dz/n;const r=abs(dx)>n*.18?dx>0:DIR[P.dir].m>0,b=dz>n*.28,d=(b?'B':'F')+(r?'R':'L');if(d!=P.dir){P.dir=d;P.turn=4}};
function contact(f,perfect){cnt[perfect?'perfect':'good']++;const dx=f.x-P.x,dz=f.z-P.z,n=hypot(dx,dz)||1,A=atan2(dz,dx),x=P.x+dx/n*52,z=P.z+dz/n*52,y=78;face(dx,dz);P.t=max(P.t,4.6);P.res=perfect?2:1;P.sp.lamp=0;P.sp.vl=-.2*DIR[P.dir].m;
 freeze=on('stop')?(perfect?11:6):0;if(on('flash')){imp=perfect&&!on('soft')?5:0;fl=perfect?1.7:.8;flc=HOT;f.flash=1}shake(perfect?.85:.45,dx/n,dz/n);punch(perfect?.16:.06,x,z);if(on('slow')&&perfect){slow=18;slowTo=.28}ca=on('wave')?(perfect?.009:.004):0;if(perfect)boom(x,z,1);
 fx=fx.filter(e=>e.k!=3&&!e.tele);slash(P.x,P.z,A,perfect?205:150,4.1,GOLD,perfect?24:17,perfect?1.7:1.2,DIR[P.dir].m);if(perfect)slash(P.x,P.z,A,150,5.2,RED,30,.9,-DIR[P.dir].m,40);
 flare(x,y,z,perfect?330:170,perfect?17:10,HOT,perfect?1.5:1);sparks(x,y,z,perfect?64:22,A,1.0,perfect?26:15,[HOT,GOLD,EMB,[1,.9,.7]],perfect?1.25:.9);if(perfect){sparks(x,y,z,24,A+PI,1.3,12,[HOT,GOLD]);beams(x,y,z,12,GOLD,330,13);flames(x,y-20,z,14,60,EMB,50,18,2.6);embers(x,y,z,34,50,GOLD);ring(x,z,300,26,GOLD,1.6,.2);ring(x,z,190,20,HOT,1.2,.14,4)}else{flames(x,y-20,z,6,22,EMB,42,18);ring(x,z,170,17,GOLD,1.1,.16)}
 f.st='stag';f.t=0;f.len=perfect?74:52;f.vx=dx/n*(perfect?15:10);f.vz=dz/n*(perfect?15:10);f.vq=perfect?-.12:-.07;f.ve=.5*sign(dx||1);f.y=max(f.y,6);f.vy=perfect?6:3.5;P.vx-=dx/n*(perfect?3:7);P.vz-=dz/n*(perfect?3:7);P.sp.vs-=(perfect?26:14)*DIR[P.dir].m;bite={f,t:0,p:perfect?2:1};SND[perfect?'perfect':'good']();say(perfect?'완벽한 패링! 악마가 적을 삼킨다':'패링 성공')}
function maw(f,pw){const x=f.x,z=f.z,A=atan2(z-P.z,x-P.x);f.hp-=pw;const big=pw>1;freeze=on('stop')?(big?9:5):0;if(on('flash')){imp=big&&!on('soft')?3:0;fl=1.5;flc=RED;f.flash=1}shake(big?.95:.5,0,-1);punch(big?.13:.06,x,z);ca=on('wave')?(big?.009:.004):0;boom(x,z,big?1.2:.5);SND.snap();
 flare(x,70,z,big?300:190,13,[1,.25,.12],1.2);sparks(x,70,z,big?70:26,0,3.14,big?24:15,[RED,EMB,HOT],1.2);flames(x,40,z,big?26:10,85,RED,big?70:50,24,3.8);embers(x,50,z,big?44:16,70,EMB);ring(x,z,big?330:200,28,RED,1.7,.22);if(big)beams(x,70,z,14,RED,360,15);
 f.vx=cos(A)*9;f.vz=sin(A)*9;f.vy=7;f.vq=.14;if(f.hp<=0){cnt.kill++;f.st='dead';f.t=0;flames(x,40,z,22,50,VIO,80,44,4);embers(x,40,z,50,60,VIO)}}
function judge(f){const d0=P.st=='dodge'?min(hypot(P.x0-f.tx,P.z0-f.tz),hypot(P.x-f.tx,P.z-f.tz)):hypot(P.x-f.tx,P.z-f.tz);if(d0>104)return 2;
 if(P.st=='parry'&&P.t<=12&&!P.ctr){contact(f,P.t<=6);return 1}
 if(P.st=='dodge'&&P.t<=15){if(P.t<=9){cnt.just++;P.res=3;if(on('slow')){slow=36;slowTo=.2}des=1;punch(.09,P.x,P.z);P.win=75;P.wf=f;SND.just();const x=P.x0,z=P.z0;ring(x,z,330,46,CYAN,1.5,.12);ring(P.x,P.z,150,30,VIO,1.2,.16);embers(P.x,50,P.z,40,120,CYAN);embers(x,50,z,30,90,VIO);if(on('flash')){fl=1;flc=CYAN}ca=on('wave')?.006:0;boom(P.x,P.z,.6);say('정확한 회피! 지금 패링을 누르면 악마가 반격')}else say('회피');return 1}return 0}
function hurtP(f){cnt.hit++;P.st='hurt';P.t=0;const dx=P.x-f.tx||rr(-1,1),dz=P.z-f.tz||-.5,n=hypot(dx,dz);face(-dx,-dz);P.vx=dx/n*10;P.vz=dz/n*10;freeze=on('stop')?8:0;shake(.7,dx/n,dz/n);if(on('flash')){hurt=1;P.flash=1}ca=on('wave')?.006:0;flare(P.x,80,P.z,170,11,RED,1.1);sparks(P.x,80,P.z,26,atan2(dz,dx),.9,17,[RED,[1,.4,.3]]);ring(P.x,P.z,150,16,RED,1.2);SND.hurt();say('맞았다')}
function act(k){if((k=='d'&&P.cd>0)||P.st!='idle'&&!(P.st=='dodge'&&k=='p'&&P.win>0&&P.t>4)&&!(P.st=='parry'&&P.res&&P.t>10)){P.buf=k;P.bt=9;return}P.buf=null;P.t=0;P.res=0;
 if(k=='p'){P.ctr=P.win>0&&P.wf&&P.wf.hp>0?1:0;P.st='parry';P.sw=0;if(P.ctr){slow=0;const f=P.wf;face(f.x-P.x,f.z-P.z)}else{const f=near();if(f&&hypot(f.x-P.x,f.z-P.z)<330)face(f.x-P.x,f.z-P.z)}P.win=0}
 else{P.st='dodge';P.cd=48;let x=inp.x,z=inp.z,n=hypot(x,z);if(n<.2){x=-P.fx;z=-P.fz;n=1}else face(x,z);P.dx=x/n;P.dz=z/n;P.x0=P.x;P.z0=P.z;SND.dodge();const A=atan2(-P.dz,-P.dx);sparks(P.x,24,P.z,14,A,.6,11,[CYAN,VIO],.9);ring(P.x,P.z,110,16,CYAN,1,.18);flames(P.x,14,P.z,7,18,VIO,44,20,1)}
 if(pend){const r=judge(pend.f);if(r==1)pend=null}}
const near=()=>{let b=null,m=1e9;for(const f of foes){if(f.st=='dead'||f.st=='spawn')continue;const d=hypot(f.x-P.x,f.z-P.z)-(f.st=='wind'||f.st=='leap'?1000:0);if(d<m){m=d;b=f}}return b};
function spawn(){const a=foes.length?atan2(foes[0].z-P.z,foes[0].x-P.x)+PI*rr(.6,1.4):rr(-.5,.5),x=cl(P.x+cos(a)*330,-500,500),z=cl(P.z+sin(a)*230,-250,250);foes.push({x,z,y:0,vx:0,vz:0,vy:0,st:'spawn',t:0,hp:3,sq:0,vq:0,ear:0,ve:0,flash:0,hop:rr(0,20),m:x>P.x?-1:1,b:0,ph:rr(0,6.3)});ring(x,z,120,34,VIO,1.3,.2);flames(x,16,z,9,62,VIO,46,30,3.4);embers(x,20,z,22,55,VIO)}
// ---------- 한 프레임 ----------
function fxStep(dt){for(const e of fx){const d=e.k==2||e.k==3||e.k==5||e.k==7||e.rad?max(dt,.75):dt;e.t+=d;if(e.t<0)continue;e.x+=e.vx*d;e.y+=e.vy*d;e.z+=e.vz*d;const q=e.dr**d;e.vx*=q;e.vz*=q;e.vy=e.vy*q-e.gr*d;if(e.y<2&&e.gr>0){e.y=2;e.vy*=-.45}}fx=fx.filter(e=>e.t<e.l);if(wave){wave.t+=max(dt,.5);if(wave.t>22)wave=null}}
function tick(){frame++;trauma=max(0,trauma-.04);kick=kick.map(v=>v*.78);if(imp>0)imp--;ca*=.9;
 if(freeze>0){freeze--;fxStep(.3);return}
 if(slow>0){slow--;ts=slow>7?slowTo:mix(1,slowTo,slow/7)}else ts=1;const dt=ts;zoom*=.93**dt;des=max(0,des-(slow>0?0:.05));hurt*=.93;fl*=.90**dt;P.flash*=.75;if(P.win>0)P.win--;if(P.cd>0)P.cd-=dt;if(P.bt>0&&--P.bt==0)P.buf=null;if(P.buf)act(P.buf);if(P.ac&&P.win>0&&P.win<46&&P.t>4){P.ac=0;act('p')}
 if(!auto){inp.x=(held.KeyD||held.ArrowRight?1:0)-(held.KeyA||held.ArrowLeft?1:0)+(stick.x||0);inp.z=(held.KeyW||held.ArrowUp?1:0)-(held.KeyS||held.ArrowDown?1:0)+(stick.z||0)}else{const th=foes.find(f=>f.st=='wind'||f.st=='leap'),a=frame*.017;inp.x=inp.z=0;if(!th){const dx=cos(a)*210-P.x,dz=sin(a*1.3)*120-P.z,n=hypot(dx,dz);if(n>14){inp.x=dx/n;inp.z=dz/n}}else if(P.dodgeDir){inp.x=P.dodgeDir[0];inp.z=P.dodgeDir[1]}}
 const iN=hypot(inp.x,inp.z);if(iN>1){inp.x/=iN;inp.z/=iN}
 // 적
 if(foes.length<N&&(spawnT-=dt)<=0){spawn();spawnT=40}
 const busy=foes.some(f=>f.st=='wind'||f.st=='leap')||pend||bite;if(!busy)token-=dt;
 for(const f of foes){f.t+=dt;const dx=P.x-f.x,dz=P.z-f.z,n=hypot(dx,dz)||1,px=f.x;f.flash*=.8;
  if(f.st=='spawn'){if(f.t>26){f.st='idle';f.t=0}}
  else if(f.st=='idle'){f.hop+=dt;const T=26,k=(f.hop%T)/T;const want=n>270?1:n<190?-.8:.0,sa=.5*(f.ph>3?1:-1);if(k<.55){f.x+=(dx/n*want-dz/n*sa)*3.1*dt;f.z+=(dz/n*want+dx/n*sa)*2.7*dt;f.y=34*sin(PI*k/.55)}else{if(f.y>0){f.vq=.05;f.y=0}}
   for(const o of foes)if(o!=f){const a=f.x-o.x,b=f.z-o.z,m=hypot(a,b)||1;if(m<150){f.x+=a/m*1.6*dt;f.z+=b/m*1.6*dt}}f.x=cl(f.x,-540,540);f.z=cl(f.z,-290,290);
   if(token<=0&&!busy&&!foes.some(o=>o.st=='wind')&&P.st!='hurt'&&f==near()&&k>.55&&n<420){token=rr(16,42);f.st='wind';f.t=0;f.told=0;f.y=0;f.wind=[30,22,42][floor(rnd()*3)];f.tx=P.x;f.tz=P.z;f.plan=auto?(auto.shift?auto.shift():['p','c','p'][floor(rnd()*3)]):null;add({k:6,g:1,tele:1,must:1,f,x:P.x,z:P.z,y:2,w:98,l:f.wind+13,c:RED,a:.85})}}
  else if(f.st=='wind'){if(f.t<f.wind-6){f.tx=P.x;f.tz=P.z}if(!f.told&&f.t>f.wind-3){f.told=1;add({k:5,x:f.x+f.m*22,y:92,z:f.z-8,w:120,l:12,c:[1,.5,.4],a:1.2,must:1});SND.tell()}if(f.t>=f.wind){f.st='leap';f.t=0;f.sx=f.x;f.sz=f.z;f.vq=-.1;const m=hypot(f.tx-f.x,f.tz-f.z)||1;f.ex=f.tx-(f.tx-f.x)/m*62;f.ez=f.tz-(f.tz-f.z)/m*62;flames(f.x,8,f.z,5,20,RED,38,18,1)}}
  else if(f.st=='leap'){const k=cl(f.t/13);f.x=mix(f.sx,f.ex,k);f.z=mix(f.sz,f.ez,k);f.y=66*sin(PI*k**.85);add({k:0,x:f.x,y:f.y+50,z:f.z,w:40,l:8,c:RED,a:.28});
   if(f.plan){const L=13-f.t,w='dc'.includes(f.plan)?6:f.plan=='q'?11:4;if(L<=w){if(f.plan!='x'){if('dc'.includes(f.plan)){const s=P.x>0?-1:1;P.dodgeDir=[s*.85,P.z>0?-.5:.5];inp.x=P.dodgeDir[0];inp.z=P.dodgeDir[1];act('d');P.ac=f.plan=='c'}else act('p')}f.plan=null}}
   if(f.t>=13){f.y=0;f.vq=.12;ring(f.x,f.z,130,14,RED,.9,.2);const r=judge(f);if(!r)pend={f,t:4};if(f.st=='leap'){f.st='rec';f.t=0;if(r==2||P.st=='dodge')flames(f.tx,10,f.tz,7,40,RED,48,20,1.5)}}}
  else if(f.st=='rec'){if(f.t>42){f.st='idle';f.t=0;f.hop=0}}
  else if(f.st=='stag'||f.st=='dead'){f.x+=f.vx*dt;f.z+=f.vz*dt;const q=.88**dt;f.vx*=q;f.vz*=q;f.y+=f.vy*dt;f.vy-=.75*dt;if(f.y<0){f.y=0;if(f.vy<-3)f.vq=.07;f.vy=0}f.x=cl(f.x,-600,600);f.z=cl(f.z,-320,330);if(f.st=='stag'&&f.t>f.len){f.st='idle';f.t=0;f.hop=12}}
  if(f.st!='stag'&&f.st!='dead'&&f.st!='leap'){f.m=dx>0?1:-1;f.b=dz>90?1:0}
  const goal=f.st=='wind'&&on('anim')?.18*E3.out(cl(f.t/(f.wind*.6)))+.014*sin(f.t*2.6)*ss(f.wind-12,f.wind,f.t):f.st=='leap'&&on('anim')?-.13:0;f.vq+=((goal-f.sq)*.2-f.vq*.26)*dt;f.sq=cl(f.sq+f.vq*dt,-.17,.26);
  const v=f.x-px;if(on('anim'))f.ve+=(v-(f.pv||0))*.02;f.pv=v;f.ve+=(-f.ear*.09-f.ve*.13)*dt;f.ear=cl(f.ear+f.ve*dt,-.5,.5)}
 foes=foes.filter(f=>!(f.st=='dead'&&f.t>16));
 if(pend&&(pend.t-=1)<=0){hurtP(pend.f);pend=null}
 if(bite){const b=bite;b.t+=max(dt,.6);if(b.t>=8&&!b.o){b.o=1;SND.maw();add({k:7,f:b.f,x:b.f.x,y:74,z:b.f.z,w:b.p>1?270:190,l:30,c:RED,a:b.p>1?1.5:1.1,must:1});flames(b.f.x,6,b.f.z,10,60,RED,60,22,2)}if(b.t>=16){maw(b.f,b.p);bite=null}}
 // 주인공
 P.t+=dt;let ps={...P0};const an=on('anim'),px=P.x,pz=P.z;P.turn=max(0,P.turn-dt);
 if(P.st=='idle'){P.dodgeDir=auto&&P.dodgeDir;const sp=5.0;P.mx=mix(P.mx||0,inp.x*sp,.28*dt);P.mz=mix(P.mz||0,inp.z*sp*.86,.28*dt);P.x+=P.mx*dt;P.z+=P.mz*dt;const v=hypot(P.mx,P.mz)/sp,th=near();if(iN>.2)face(inp.x,inp.z);else if(th&&v<.2)face(th.x-P.x,th.z-P.z);
  const b=sin(frame*.055);ps.by=5+b*5;ps.head=.015*sin(frame*.055-.7);ps.aw=-.08*b;ps.f=-.05*b;if(v>.1){const o=P.walk;P.walk+=.34*v*dt;const s=sin(P.walk),c=cos(P.walk);ps.l1=.55*v*s;ps.l2=-.55*v*s;ps.k1=.5*v*max(0,c);ps.k2=.5*v*max(0,-c);ps.y=7*v*abs(s);ps.lean=.09*v*(abs(P.mx)>1?1:.3);ps.f=.35*v*c;ps.aw=-v*(.28+.3*s);ps.by+=8*v*abs(c);if(floor(o/PI)!=floor(P.walk/PI))add({k:0,g:1,x:P.x,z:P.z,y:1,w:26,l:14,c:[.5,.38,.25],a:.35})}}
 else if(P.st=='parry'){ps=keys(an?PARRY:PARRY0,P.t);P.mx=P.mz=0;if(P.ctr&&P.wf){const f=P.wf,dx=f.x-P.x,dz=f.z-P.z,n=hypot(dx,dz);if(n>95&&P.t<6){P.x+=dx/n*min(n-90,34)*dt;P.z+=dz/n*min(n-90,34)*dt;ghost(ps,[1,.45,.12])}}
  if(!P.sw&&P.t>=2.2){P.sw=1;SND.swing();if(!P.res)slash(P.x,P.z,atan2(P.fz,P.fx),P.ctr?210:135,3.9,P.ctr?GOLD:[.9,.55,.25],P.ctr?22:14,P.ctr?1.6:.55,DIR[P.dir].m)}
  if(P.ctr&&!P.res&&P.t>=6){P.res=2;des=0;const f=P.wf,d=atan2(f.z-P.z,f.x-P.x);freeze=on('stop')?8:0;if(on('flash')){fl=1.6;flc=HOT;f.flash=1}shake(.8,cos(d),sin(d));punch(.15,f.x,f.z);flare(f.x,75,f.z,280,14,HOT,1.4);sparks(f.x,75,f.z,50,d,1,25,[HOT,GOLD,EMB],1.2);ring(f.x,f.z,260,24,GOLD,1.5);f.st='stag';f.t=0;f.len=80;f.vx=cos(d)*13;f.vz=sin(d)*13;f.vy=6;f.y=5;bite={f,t:0,p:3};SND.perfect();say('악마의 반격!')}
  if(P.t>=(P.res?25:36)){P.st='idle';P.t=0}}
 else if(P.st=='dodge'){ps=keys(an?DODGE:DODGE0,P.t);ps.wl*=P.dx;const k0=E3.out(cl((P.t-dt-1)/11)),k1=E3.out(cl((P.t-1)/11));P.x+=P.dx*215*(k1-k0);P.z+=P.dz*185*(k1-k0);if(P.t<12){ghost(ps,P.res==3?CYAN:[.32,.36,1.]);for(let i=0;i<2;i++)add({k:1,x:P.x+rr(-18,18),y:rr(12,130),z:P.z+rr(-10,10),vx:-P.dx*rr(2,7),vz:-P.dz*rr(2,7),l:rr(10,20),w:rr(22,60),h:rr(2,4),c:rnd()<.5?CYAN:VIO,a:1.2});add({k:4,x:P.x,y:rr(10,60),z:P.z,vx:-P.dx,vz:-P.dz,vy:1,l:20,w:rr(28,46),c:VIO,a:.8})}if(P.t>=11&&P.t-dt<11)ring(P.x,P.z,95,14,CYAN,.8,.2);if(P.t>=24){P.st='idle';P.t=0;P.dodgeDir=null}}
 else{ps=keys(HURT,P.t);P.mx=P.mz=0;if(P.t>=26){P.st='idle';P.t=0}}
 if(P.turn>0&&an)ps.sq-=.05*P.turn/4;
 P.x=cl(P.x+P.vx*dt,-520,520);P.z=cl(P.z+P.vz*dt,-275,280);P.vx*=.8**dt;P.vz*=.8**dt;P.pose=ps;
 const s=P.sp,v=P.x-px,acc=v-(P.lv||0);P.lv=v;s.t+=dt;if(an){s.vs+=((-v*11-s.skirt)*.10-s.vs*.17)*dt-acc*1.6;s.skirt=cl(s.skirt+s.vs*dt,-150,150);s.vh+=((-v*.022-(ps.lean*DIR[P.dir].m+ps.wl)*.35-s.hair)*.12-s.vh*.16)*dt;s.hair=cl(s.hair+s.vh*dt,-.32,.32);s.flare=mix(s.flare,ps.by*.0022+hypot(v,P.z-pz)*.007,.2);const h=rig(P.dir,ps,s,P.x,P.z).hand;if(P.ph&&!P.turn){const u=[(h[0]-P.ph[0])/max(dt,.2),0],q=u[0]-(P.pu||0);P.pu=u[0];s.vl+=(-.04*sin(s.lamp)-s.vl*.08)*dt+cl(q*cos(s.lamp)*.012,-.12,.12);s.lamp=cl(s.lamp+s.vl*dt,-.9,.9)}P.ph=h}else s.skirt=s.hair=s.lamp=s.flare=0;
 for(const h of ghosts)h.t+=dt;ghosts=ghosts.filter(h=>h.t<18);if(frame%7==0)add({k:0,x:P.x+rr(-560,560),y:rr(5,120),z:P.z+rr(-300,300),vx:rr(-.4,.4),vy:rr(.1,.5),dr:1,l:rr(90,160),w:rr(2,4),c:EMB,a:1.1,tw:1});
 cam.x+=(P.x*.42-cam.x)*.07*dt;cam.z+=(P.z*.35-cam.z)*.07*dt;fxStep(dt)}
function ghost(p,c){if(!on('ghost'))return;const l=ghosts.at(-1);if(l&&hypot(l.x-P.x,l.z-P.z)<30)return;ghosts.push({p:{...p},sp:{...P.sp},d:P.dir,x:P.x,z:P.z,t:0,c})}
// ---------- 화면 ----------
const FL=48,qb=[];function vq(cs,k,t,sd,e,c,a){const uv=[[-1,-1],[1,-1],[-1,1],[1,1]];for(const i of[0,1,2,1,3,2])qb.push(cs[i][0],cs[i][1],uv[i][0],uv[i][1],c[0],c[1],c[2],a,k,t,sd,e)}
function bq(x,y,z,w,h,an,k,t,sd,e,c,a){const q=proj(x,y,z),C=cos(an),s=sin(an),W2=w*q[2],H2=h*q[2];vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>[q[0]+u*W2*C-v*H2*s,q[1]-(u*W2*s+v*H2*C)]),k,t,sd,e,c,a)}
function gq(x,y,z,r,an,fp,k,t,sd,e,c,a){const C=cos(an),s=sin(an);vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>{v*=fp;const q=proj(x+(u*C-v*s)*r,y,z+(u*s+v*C)*r);return q}),k,t,sd,e,c,a)}
function lightAt(x,z,L){let s=0,sx=0,fr=0;for(const l of L){const d=hypot(x-l.x,z-l.z),w=l.w*max(0,1-d/l.r)**1.4;s+=w;sx+=w*cl((l.x-x)/70,-1,1);fr+=w*(l.z<z+25?1:.25)}return[s,s>0?sx/s:0,s>0?fr/s:1]}
function render(){const tr=trauma*trauma,z=1+zoom,cx0=cam.x,cz0=cam.z;cam.zoom=z;const zk=zoom*2.4;cam.x=mix(cx0,zc[0],min(.6,zk));cam.z=mix(cz0,zc[1],min(.6,zk));cam.ox=tr*20*sin(frame*2.1)+kick[0]*.7;cam.oy=tr*15*sin(frame*2.7+1)+kick[1]*.7;
 const fk=.92+.08*sin(frame*.31)*sin(frame*.17),jp=freeze>0&&P.st=='hurt'?sin(frame*2.6)*5:0;mode='c';const R=rig(P.dir,P.pose,P.sp,P.x+jp,P.z,P.y),lz=DIR[P.dir].z.indexOf('lamp')<3?P.z+14:P.z-26,q0=proj(P.x,0,P.z),lx=P.x+(R.lampPos[0]-q0[0])/q0[2];
 const Ls=[{x:lx,z:lz,r:430,w:1.25*fk,c:[1.25,.80,.42]},...CAND.map((p,i)=>({x:p.x,z:p.z-14,r:260,w:.85*(.9+.1*sin(frame*.23+i*2)),c:[1.2,.62,.28]}))];if(fl>.04)Ls.push({x:P.wfx??(bite?bite.f.x:zc[0]),z:bite?bite.f.z:zc[1],r:760,w:fl*1.5,c:flc.map(v=>.25+v)});for(const f of foes)if(f.st=='wind')Ls.push({x:f.x,z:f.z-20,r:170,w:.7*cl(f.t/f.wind),c:[1.2,.12,.08]});Ls.length=min(8,Ls.length);
 // 그림자
 g.disable(g.DEPTH_TEST);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE);bind(Fsh);g.useProgram(PG.p);mode='s';const dirS=(x,zz)=>{const d=hypot(x-lx,zz-lz)||1,k=cl(d/260,.25,1.1);return[(x-lx)/d*k,(zz-lz)/d*k]};
 g.uniform4f(PG.u('col'),.55,0,0,1);for(const p of PROPS){if(hypot(p.x-lx,p.z-lz)>620)continue;shade=dirS(p.x,p.z);prop(p)}for(const f of foes){shade=dirS(f.x,f.z);foe(f)}
 shade=[.35*-sign(lx-P.x),.25];g.uniform4f(PG.u('col'),.4,0,0,1);rig(P.dir,P.pose,P.sp,P.x,P.z).draw();
 // 발밑 그림자
 qb.length=0;for(const o of[P,...foes])gq(o.x,0,o.z,(o==P?44:64)*(1-min(.5,(o.y||0)/160)),0,1,0,0,0,0,[1,0,0],1.1);flushFx();
 // 캐릭터와 소품
 mode='c';bind(Fs);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);g.useProgram(PM.p);const L4=(x,zz,o)=>{const l=o||lightAt(x,zz,Ls);g.uniform4f(PM.u('lit'),cl(l[0]/2),l[1]*.5+.5,l[2],1)},tint=(c,a)=>g.uniform4f(PM.u('tint'),c[0],c[1],c[2],a);
 const list=[...PROPS.map(p=>[p.z,()=>{L4(p.x,p.z);tint([0,0,0],p.z<-350?.8:0);prop(p)}]),...foes.map(f=>[f.z,()=>{L4(f.x,f.z);const dk=f.st=='spawn'?1-f.t/26:0;tint(dk?[.5,.2,.9]:f.st=='dead'?[1,.5,.9]:[1,.9,.75],dk||(f.st=='dead'?cl(f.t/8):f.flash*.9));foe(f)}]),[P.z,()=>{const sl=lightAt(P.x,P.z,Ls.slice(1));L4(0,0,[.92+sl[0]*.4,cl((lx-P.x)/30,-1,1),lz<P.z?1:.72]);tint([1,.9,.8],P.flash*.8);R.draw()}]].sort((a,b)=>b[0]-a[0]);for(const l of list)l[1]();
 // 조명
 g.disable(g.BLEND);bind(Fl,0);g.useProgram(PL.p);unit(PL,{tC:Fs.t[0],tD:Fs.t[1],tS:Fsh.t[0]});g.uniform4f(PL.u('cam'),cam.x,cam.z,cam.zoom,0);g.uniform2f(PL.u('off'),cam.ox,cam.oy);const a=new Float32Array(32),b=new Float32Array(24);Ls.forEach((l,i)=>{a.set([l.x,l.z,l.r,l.w],i*4);b.set(l.c,i*3)});g.uniform4fv(PL.u('L'),a);g.uniform3fv(PL.u('LC'),b);g.uniform1i(PL.u('nL'),Ls.length);g.uniform1f(PL.u('des'),des*.85);g.uniform1f(PL.u('imp'),imp>0?1:0);quad();
 // 빛 이펙트
 g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE);bind(Fg);g.useProgram(PG.p);mode='g';for(const h of ghosts){const k=(1-h.t/18)**1.6*.20;g.uniform4f(PG.u('col'),h.c[0]*k,h.c[1]*k,h.c[2]*k,1);rig(h.d,h.p,h.sp,h.x,h.z).draw()}mode='c';
 qb.length=0;const lp=R.lampPos;{const s=q0[2],w=74*fk*(1+fl*.3);vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>[lp[0]+u*w*s,lp[1]-v*w*s]),0,0,0,0,[1,.55,.2],.55)}
 if(on('fx'))CAND.forEach((p,i)=>{bq(p.x,62,p.z,60,60,0,0,0,0,0,[1,.45,.14],.5*(.85+.15*sin(frame*.27+i)));const m=T.candle,k=p.s*.5,pt=put(p.x,p.z,0,k),s=proj(p.x,0,p.z)[2];for(const[a,b]of[[82,22],[132,101],[35,147]]){const q=pt((a-m.w/2)*m.k*p.m,(m.h-b)*m.k),h=(13+2.5*sin(frame*.31+a)+1.5*sin(frame*.53+b))*s,w=8*s;vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>[q[0]+u*w+(v+1)*sin(frame*.13+a)*1.2,q[1]-v*h]),5,.1,0,0,EMB,.7);vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>[q[0]+u*w*2,q[1]-v*h*1.4]),0,0,0,0,[1,.4,.1],.9)}});
 for(const e of fx){if(e.t<0)continue;const k=cl(e.t/e.l);if(e.tele){if(e.f.st!='wind'&&e.f.st!='leap'){e.t=e.l;continue}e.x=e.f.tx;e.z=e.f.tz;gq(e.x,2,e.z,e.w,0,1,6,k,0,0,e.c,e.a);continue}
  let al=e.a,w=e.w;if(e.k==0){al*=(1-k)**1.3;if(e.tw)al*=.55+.45*sin(e.t*.5+e.sd);if(e.g){gq(e.x,e.y,e.z,w*(1+k),0,1,0,k,e.sd,0,e.c,al);continue}bq(e.x,e.y,e.z,w,w,0,0,k,e.sd,0,e.c,al)}
  else if(e.k==1){if(e.rad){const q=proj(e.x,e.y,e.z),r0=(30+e.w*.7*E3.out(k)),L=e.w*.5*(1-k),C=cos(e.ra),s=sin(e.ra),h=e.h*(1-k);vq([[-1,-1],[1,-1],[-1,1],[1,1]].map(([u,v])=>{const r=r0+u*L;return[q[0]+(C*r-s*v*h)*q[2],q[1]+(s*r+C*v*h)*q[2]]}),1,k,0,0,e.c,al);continue}const A=proj(e.x,e.y,e.z),B=proj(e.x-e.vx,e.y-e.vy,e.z-e.vz),an=atan2(-(A[1]-B[1]),A[0]-B[0]),v=hypot(A[0]-B[0],A[1]-B[1]);bq(e.x,e.y,e.z,max(5,w*min(1,.25+v/14)*(1-k*.5)),e.h*(1-k),an,1,k,0,0,e.c,al*(1-k*k))}
  else if(e.k==2)gq(e.x,e.y,e.z,w*E3.out(k)+8,0,1,2,k,e.sd,mix(e.e,.03,k),e.c,al*(1-k)**1.2);
  else if(e.k==3)gq(e.x,e.y,e.z,w*(.86+.16*E3.out(k)),e.ang,e.fp,3,k,e.sd,e.e,e.c,al);
  else if(e.k==4)bq(e.x,e.y,e.z,w*(.6+.7*k),w*(.7+.8*k),0,4,k,e.sd,0,e.c,al);
  else if(e.k==5){const q=k<.2?E3.out(k/.2):1;bq(e.x,e.y,e.z,w*q,w*q,.12*e.sd%1,5,k,0,0,e.c,al*(1-k)**1.4)}
  else if(e.k==7){e.x=e.f.x;e.z=e.f.z;const o=e.t<8?mix(.62,.30,E3.out(e.t/8))*(e.t<3?1:1):0;bq(e.x,e.y,e.z,w*(e.t<4?.7+.3*e.t/4:1),w*(e.t<4?.7+.3*e.t/4:1),0,7,k,e.sd,e.t<5?mix(.7,.55,e.t/5):mix(.55,.0,E3.in(cl((e.t-5)/3.5))),e.c,al*min(1,e.t/2.5))}}
 flushFx();g.disable(g.BLEND);
 // 번짐
 const blur=(src,F1,F2,bl)=>{g.useProgram(PB.p);g.uniform1f(PB.u('pre'),0);bind(F2,0);unit(PB,{t:src});g.uniform2f(PB.u('d'),bl/F1.w,0);quad();bind(F1,0);unit(PB,{t:F2.t[0]});g.uniform2f(PB.u('d'),0,bl/F1.h);quad()};
 bind(B1,0);g.useProgram(PB.p);unit(PB,{t:Fl.t[0],t2:Fg.t[0]});g.uniform1f(PB.u('pre'),1);quad();blur(B1.t[0],B1,B1b,1);blur(B1.t[0],B1,B1b,1.6);blur(B1.t[0],B2,B2b,1.2);blur(B2.t[0],B2,B2b,2.2);
 bind(null,0);g.useProgram(PZ.p);unit(PZ,{tL:Fl.t[0],tG:Fg.t[0],b1:B1.t[0],b2:B2.t[0]});let w4=[0,0,-999,0];if(wave){const q=proj(wave.x,40,wave.z);w4=[q[0],q[1],wave.t*30,wave.s*(1-wave.t/22)]}g.uniform4fv(PZ.u('wave'),w4);g.uniform1f(PZ.u('ca'),ca);const cc=proj(zc[0],60,zc[1]);g.uniform2f(PZ.u('cc'),cc[0]/W,cc[1]/H);g.uniform1f(PZ.u('hurt'),hurt*.6);g.uniform1f(PZ.u('bl'),1);quad();cam.x=cx0;cam.z=cz0}
function flushFx(){if(!qb.length)return;g.useProgram(PF.p);g.uniform1f(PF.u('time'),frame);g.bindVertexArray(vao[2]);g.bindBuffer(g.ARRAY_BUFFER,buf[2]);g.bufferData(g.ARRAY_BUFFER,new Float32Array(qb),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,qb.length/12)}
function prop(p){const m=T[p.k],w=m.w*m.k,h=m.h*m.k,k=p.s*.5,pt=put(p.x,p.z,0,k),sw=p.k=='grass'||p.k=='thistle'?sin(frame*.03+p.x)*.05+cl((p.x-P.x)/60,-1,1)*exp(-hypot(p.x-P.x,p.z-P.z)/40)*.4:0;mesh(p.k,q=>{const u=h-q[1];return pt((q[0]-w/2)*p.m+u*sw,u)})}
function foe(f){const n=f.b?'HB':'HF',m=T[n],w=m.w*m.k,h=m.h*m.k,k=188/h*(f.st=='spawn'?E3.out(cl(f.t/20)):1)*(f.st=='dead'?1-f.t/40:1),jt=freeze>0&&f.st=='stag'?sin(frame*2.6)*6*freeze/11:0,pt=put(f.x+jt,f.z,f.y,k),ln=(f.st=='wind'?-.08*cl(f.sq/.18):f.st=='leap'?.2:f.st=='stag'?-.18*exp(-f.t*.05)+.05*sin(f.t*.4)*exp(-f.t*.03):0)*f.m;mesh(n,q=>{let x=(w/2-q[0])*f.m,y=q[1]-h;const up=ss(h*.42,0,q[1]);x*=1+f.sq*.9;y*=1-f.sq*1.05+(f.st=='idle'?.012*sin(frame*.07+f.ph):0);let r=rot([x,y],[0,0],ln);if(up>0)r=rot(r,[0,-h*.58*(1-f.sq)],f.ear*up);return pt(r[0],-r[1])})}
// ---------- 조작 ----------
const stick={x:0,z:0};addEventListener('keydown',e=>{const k=e.code;if(/^(Key[WASDJK]|Arrow\w+|Space)$/.test(k)){if(e.target.tagName!='INPUT'||k!='Space')e.preventDefault();if(e.repeat)return;wake();held[k]=1;if(k=='KeyJ')act('p');if(k=='KeyK'||k=='Space')act('d')}});addEventListener('keyup',e=>{held[e.code]=0});addEventListener('blur',()=>{for(const k in held)held[k]=0});
for(const[b,k]of[[pb,'p'],[db,'d']]){b.addEventListener('pointerdown',e=>{e.preventDefault();wake();act(k)});b.addEventListener('click',e=>{if(e.detail==0){wake();act(k)}})}
const mv=e=>{const r=pad.getBoundingClientRect();let x=(e.clientX-r.left-r.width/2)/(r.width*.36),y=(e.clientY-r.top-r.height/2)/(r.height*.36),n=max(1,hypot(x,y));stick.x=x/n;stick.z=-y/n;nub.style.transform=`translate(${stick.x*36}px,${-stick.z*36}px)`};pad.onpointerdown=e=>{wake();pad.setPointerCapture(e.pointerId);mv(e)};pad.onpointermove=e=>{if(pad.hasPointerCapture(e.pointerId))mv(e)};pad.onpointerup=pad.onpointercancel=()=>{stick.x=stick.z=0;nub.style.transform=''};
for(const k in O){const l=document.createElement('label'),i=document.createElement('input');i.type='checkbox';i.checked=!!O[k][1];i.onchange=()=>O[k][1]=+i.checked;O[k].i=i;l.append(i,O[k][0]);tg.append(l)}
if(matchMedia('(prefers-reduced-motion: reduce)').matches)for(const[k,v]of[['shake',0],['zoom',0],['wave',0],['soft',1]]){O[k][1]=v;O[k].i.checked=!!v}
all.onclick=()=>{const off=all.textContent.includes('끄기');for(const k in O)if(k!='soft'&&k!='snd'){O[k][1]=off?0:1;O[k].i.checked=!off}all.textContent=off?'효과 모두 켜기':'효과 모두 끄기'};au.onclick=()=>{auto=auto?0:1;au.textContent=auto?'직접 조작':'자동 시연'};
window.shot=()=>{const c=window._c||(window._c=Object.assign(document.createElement('canvas'),{width:W,height:H}));c.getContext('2d').drawImage(gl,0,0);return c.toDataURL('image/jpeg',.92)};
window.ready=load(IMG).then(()=>{render();if(window.MANUAL)return;let last=performance.now(),acc=0;const loop=t=>{acc=min(acc+t-last,70);last=t;let k=0;while(acc>=16.6){tick();acc-=16.667;k=1}if(k)render();requestAnimationFrame(loop)};requestAnimationFrame(loop)});
