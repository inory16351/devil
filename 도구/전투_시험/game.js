const EJ=/*EJ*/{},JT=/*JOINT*/{},S=.13;
const O={stop:['히트 스톱',1],flash:['플래시',1],soft:['약한 플래시',0],shake:['화면 흔들림',1],zoom:['카메라 줌',1],slow:['슬로 모션',1],fx:['빛 이펙트',1],wave:['충격파와 색 번짐',1],ghost:['잔상',1],anim:['예비 동작과 후속 동작',1],txt:['글자 표시',1],snd:['소리',1]},on=k=>O[k][1];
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
// 주인공은 때리지 않는다. 램프를 들어 막고, 밀려나고, 손을 뻗어 사역마를 부린다
const GUARD=[[0,{}],[2,{x:-3,by:22,lean:-.05,aw:.9,f:-.35,sq:.03},'out'],[13,{x:-3,by:16,lean:-.03,aw:.86,f:-.3},'io'],[36,{},'io']],GUARD0=[[0,{}],[5,{aw:.86},'lin'],[13,{aw:.86},'lin'],[24,{},'lin']];
const CMD=[[0,{x:-10,by:34,lean:-.22,head:-.1,aw:.95,f:-.8,l1:.3,l2:-.2,sq:.05}],[6,{x:-14,by:26,lean:-.18,aw:.9,f:-.7,l1:.3,l2:-.2},'out'],[11,{x:6,by:6,lean:.13,head:.05,aw:-.3,f:1.25,l1:.18,l2:-.1},'snap'],[34,{x:4,by:8,lean:.10,head:.04,aw:-.2,f:1.15,l1:.15,l2:-.1},'io'],[46,{},'io']],CMD0=[[0,{aw:.86}],[11,{f:1},'lin'],[34,{f:1},'lin'],[46,{},'lin']];
const DODGE=[[0,{}],[2,{by:60,sq:.06},'out'],[5,{y:22,wl:.30,sq:-.07,aw:-.6,f:-.5,l1:.6,l2:-.5,k1:.3,k2:.3},'out'],[11,{wl:.24,by:20,aw:-.5,f:-.4,l1:.5,l2:-.5},'io'],[15,{by:66,wl:-.10,sq:.06,aw:-.7,f:.3,l1:.3,l2:-.3},'out'],[25,{},'io']],DODGE0=[[0,{}],[4,{wl:.12},'lin'],[14,{wl:.12},'lin'],[20,{},'lin']];
const HURT=[[0,{x:-6,lean:-.2,head:-.14,aw:-1.2,f:-.8,by:20,l1:.25}],[8,{x:-14,lean:-.26,head:.1,aw:-1.4,f:-.9,by:34,l1:.35,l2:-.2},'out'],[28,{},'io']];
// ---------- 상태 ----------
const HP=5,P={x:0,z:-40,vx:0,vz:0,dir:'FR',fx:1,fz:0,st:'idle',t:0,buf:null,bt:0,cd:0,win:0,flash:0,turn:0,walk:0,y:0,hp:HP,pose:{...P0},sp:{hair:0,skirt:0,lamp:0,flare:0,t:0,vh:0,vs:0,vl:0}};
let foes=[],marks=[],shots=[],frame=0,freeze=0,ts=1,slow=0,slowTo=1,trauma=0,kick=[0,0],zoom=0,zc=[0,0],imp=0,des=0,hurt=0,ca=0,fl=0,flc=GOLD,wave=null,G=null,ghosts=[],pend=null,auto=0,token=60,spawnT=0,N=3,nsp=0,reg=0,hudT=0,cnt={perfect:0,good:0,just:0,hit:0,kill:0,bite:0};
const Dm={x:-70,z:20,y:0,st:'follow',t:0,m:1,b:0,sq:0,vq:0,ear:0,ve:0,hop:0,cd:60,flash:0,vis:1,n:'rab',seed:3};
const inp={x:0,z:0},held={};const say=t=>log.textContent=t;
const PROPS=[['tree',-520,300,1.05],['tree',560,250,.95],['column',-300,330,.9],['column',290,345,1],['grave1',-90,350,.85],['grave2',95,365,.9],['grave1',480,60,.75],['grave2',-545,40,.85],['fence',-420,345,.95],['fence',430,330,.95],['candle',-215,262,.42],['candle',395,-215,.42],['candle',-470,-170,.42],['grass',-600,180,.5],['grass',210,320,.42],['grass',-330,-250,.45],['grass',560,-130,.5],['thistle',-160,345,.42],['thistle',535,120,.45],['thistle',-560,-90,.45],['thistle',120,-330,.45],['grave2',-640,-230,1],['grave1',650,-210,.95],['grass',-60,-375,.7],['tree',-800,120,1.2],['tree',830,40,1.15],['grass',330,-370,.7],['thistle',-420,-385,.8]].map(([k,x,z,s],i)=>({k,x,z,s,m:i%2?1:-1}));
const CAND=PROPS.filter(p=>p.k=='candle');
const RG=[{n:'안식',e:['sheep','owl'],a:[.95,1.06,1.3],b:[.8,.9,1.15],s:1},{n:'심판',e:['judge','crow'],a:[1.12,.98,.80],b:[.62,.55,.55],s:0},{n:'수명',e:['tailor','spider'],a:[1.25,1.02,.92],b:[1.35,.95,.85],s:0},{n:'기록',e:['ink','book'],a:[1.2,1.1,.88],b:[.95,.92,.85],s:0}];
const region=i=>{reg=i;foes=[];marks=[];shots=[];G=null;pend=null;Dm.st='follow';nsp=0;spawnT=0;token=70;[...rg.children].forEach((b,j)=>b.setAttribute('aria-pressed',j==i))};
// ---------- 소리 ----------
let ac;const wake=()=>{try{ac=ac||new(window.AudioContext||webkitAudioContext)();ac.resume()}catch(e){}};
function tone(fr,d,v,ty='sine',to,dl=0){if(!ac||!on('snd'))return;const t=ac.currentTime+dl,o=ac.createOscillator(),q=ac.createGain();o.type=ty;o.frequency.setValueAtTime(fr,t);if(to)o.frequency.exponentialRampToValueAtTime(to,t+d);q.gain.setValueAtTime(v,t);q.gain.exponentialRampToValueAtTime(.0005,t+d);o.connect(q).connect(ac.destination);o.start(t);o.stop(t+d)}
function noise(d,v,f0,f1,Q=1){if(!ac||!on('snd'))return;const t=ac.currentTime,n=ac.sampleRate*d|0,b=ac.createBuffer(1,n,ac.sampleRate),a=b.getChannelData(0);for(let i=0;i<n;i++)a[i]=(Math.random()*2-1)*(1-i/n)**2;const s=ac.createBufferSource(),f=ac.createBiquadFilter(),q=ac.createGain();s.buffer=b;f.type='bandpass';f.Q.value=Q;f.frequency.setValueAtTime(f0,t);f.frequency.exponentialRampToValueAtTime(f1,t+d);q.gain.value=v;s.connect(f).connect(q).connect(ac.destination);s.start()}
const SND={swing(){noise(.13,.3,700,2400,1.2)},perfect(){for(const[f,v,d]of[[1180,.15,.9],[1873,.11,.7],[2790,.08,.5],[4120,.05,.3]])tone(f,d,v,'triangle');tone(150,.22,.55,'sine',46);noise(.06,.6,5200,2500,.7)},good(){for(const[f,v,d]of[[860,.14,.3],[1390,.09,.22]])tone(f,d,v,'triangle');tone(130,.14,.4,'sine',55);noise(.05,.45,3200,1500,.7)},dodge(){noise(.2,.38,1500,350,.9)},just(){noise(.45,.35,300,1900,2);tone(90,.5,.35,'sine',42);tone(1560,.5,.05,'sine',1500)},tell(){tone(2100,.09,.06,'triangle')},maw(){noise(.35,.4,140,420,1.5);tone(70,.35,.3,'sawtooth',45)},snap(){noise(.12,.8,1800,220,.5);tone(95,.4,.7,'sine',30);tone(420,.1,.2,'square',90)},hurt(){tone(110,.25,.5,'square',40);noise(.14,.5,900,200,.6)}};
Object.assign(SND,{call(){tone(196,.35,.22,'sawtooth',92);tone(294,.3,.12,'triangle',146)},bolt(){noise(.35,.7,3800,300,.4);tone(70,.5,.6,'sine',32)},slam(){noise(.25,.7,500,90,.6);tone(80,.35,.7,'sine',34)},throw(){noise(.12,.25,2600,900,1.4)},chomp(){noise(.07,.35,1300,300,.8);tone(150,.1,.25,'square',70)},fail(){tone(180,.18,.12,'triangle',110)}});
// ---------- 이펙트 ----------
let fx=[];const add=o=>{if(on('fx')||o.must)fx.push({t:0,x:0,y:0,z:0,vx:0,vy:0,vz:0,dr:.92,gr:0,a:1,e:0,sd:rr(0,40),...o})};
// 불티: 식으면서 색이 바뀌고 바닥에서 튄다
function sparks(x,y,z,n,ang,spread,sp,c,o={}){for(let i=0;i<n;i++){const a=ang+rr(-spread,spread),v=rr(.12,1)**1.4*sp,u=rr(-.25,1);const q=rr(.5,3);add({k:1,x:x+cos(a)*v*q,y:y+u*sp*.5*q,z:z+sin(a)*v*q,vx:cos(a)*v,vz:sin(a)*v,vy:u*sp*(o.up??.55),gr:o.gr??.55,dr:o.dr??.925,l:rr(12,40)*(o.l||1),h:rr(.9,2.3),c,a:rr(1.2,3.2),cool:1,wob:rr(.0,.5)})}}
function motes(x,y,z,n,r,c,o={}){for(let i=0;i<n;i++)add({k:0,x:x+rr(-r,r),y:y+rr(-30,60),z:z+rr(-r,r)*.7,vx:rr(-1.6,1.6),vz:rr(-1.2,1.2),vy:rr(.4,2.4),dr:.965,gr:-.02,l:rr(35,95),w:rr(1.6,5),c,a:rr(1.5,4),tw:1,wob:.25,...o})}
const ring=(x,z,r,l,c,a=1.2,th=.16,dl=0)=>add({k:2,g:1,x,z,y:3,w:r,l,c,a,e:th,t:-dl}),boom=(x,z,s)=>{if(on('wave'))wave={x,z,t:0,s}};
const flare=(x,y,z,w,l,c,a=1)=>add({k:5,x,y,z,w,l,c,a}),scorch=(x,z,w,l,c,a=1)=>add({k:9,g:1,x,z,y:1,w,l,c,a}),bolt=(x,z,h,l,c,a=1.5)=>add({k:14,x,y:h/2,z,w:h*.34,h:h/2,l,c,a});
const slash=(x,z,ang,r,sp,c,l,a=1.3,fp=1,y=62)=>add({k:3,g:1,x,z,y,w:r,ang,fp,l,c,a,e:sp}),word=(i,x,y,z,c,s=1)=>{if(on('txt')){fx=fx.filter(e=>e.k!=12);add({k:12,x,y,z,vy:1.6,dr:.9,w:118*s,l:44,c,a:1.4,e:i,must:1})}};
// 유체로 만드는 덩어리 움직임
const blast=(x,y,z,s,ch,pw=1)=>{const h=[0,0,0,0];h[ch]=(ch?1.5:.95)*pw;stir(x,y,z,120*s,0,0,15*pw,rr(-5,5));pour(x,y,z,50*s,h);for(let i=0;i<7;i++){const a=rr(0,6.28),r=rr(16,58)*s,j=[0,0,0,0];j[ch]=rr(.6,1.6)*pw*(ch?1:.75);stir(x+cos(a)*r,y+sin(a)*r*.6,z,34*s,cos(a)*11*pw,sin(a)*9*pw+2);pour(x+cos(a)*r,y+sin(a)*r*.6,z,rr(12,30)*s,j)}};
const jet=(x,y,z,ang,s,ch,pw=1)=>{for(let i=0;i<6;i++){const d=i*20*s,a=ang+rr(-.28,.28),h=[0,0,0,0];h[ch]=(1.5-i*.18)*pw;stir(x+cos(a)*d,y,z+sin(a)*d,44*s,cos(a)*13*pw,sin(a)*ST*13*pw+1);pour(x+cos(a)*d,y,z+sin(a)*d,(30-i*2.4)*s,h)}};
const dust=(x,z,r,n,pw,am=.55,heat=0)=>{for(let i=0;i<n;i++){const a=i/n*6.283+rr(-.2,.2);stir(x+cos(a)*r,8,z+sin(a)*r,42,cos(a)*pw,sin(a)*ST*pw+.6);pour(x+cos(a)*r,8,z+sin(a)*r,rr(18,34),[heat*.5,0,0,am*rr(.5,1.3)],.7)}};
const shake=(t,x,y)=>{if(on('shake')){trauma=max(trauma,t);kick=[x*12,-y*9]}},punch=(v,x,z)=>{if(on('zoom')){zoom=max(zoom,v);zc=[x,z]}},stopF=n=>{if(on('stop'))freeze=max(freeze,n)},light=(v,c,x,z)=>{if(on('flash')){fl=on('soft')?v*.45:v;flc=c;flp=[x,z]}};let flp=[0,0];
// ---------- 판정 ----------
const face=(dx,dz)=>{const n=hypot(dx,dz)||1;P.fx=dx/n;P.fz=dz/n;const r=abs(dx)>n*.18?dx>0:DIR[P.dir].m>0,b=dz>n*.28,d=(b?'B':'F')+(r?'R':'L');if(d!=P.dir){P.dir=d;P.turn=4}};
function contact(f,x0,z0,perfect,proj_){cnt[perfect?'perfect':'good']++;let dx=x0-P.x,dz=z0-P.z,n=hypot(dx,dz);if(n<8){dx=f.x-P.x;dz=f.z-P.z;n=hypot(dx,dz)||1}dx/=n;dz/=n;const A=atan2(dz,dx),x=P.x+dx*66,z=P.z+dz*60,y=80,L=DIR[P.dir].m;face(f.x-P.x,f.z-P.z);
 P.st='cmd';P.t=0;P.res=perfect?2:1;P.vx=-dx*(perfect?7:10);P.vz=-dz*(perfect?6:8);P.sp.vs-=26*L;P.sp.vl=.12*L;
 stopF(perfect?12:7);imp=perfect&&on('flash')&&!on('soft')?4:0;light(perfect?1:.8,HOT,x,z);shake(perfect?.8:.45,-dx,-dz);punch(perfect?.16:.07,x,z);if(on('slow')&&perfect){slow=16;slowTo=.3}ca=on('wave')?(perfect?.010:.004):0;boom(x,z,perfect?1.15:.5);
 add({k:11,x:P.x+dx*16,y:86,z:P.z+dz*16,w:perfect?125:92,l:perfect?24:15,ra:atan2(dz*ST,dx),c:perfect?GOLD:EMB,a:perfect?1.1:.8});flare(x,y,z,perfect?420:210,perfect?15:9,HOT,perfect?1.6:1);
 sparks(x,y,z,perfect?150:50,A+PI,1.25,perfect?25:15,HOT);sparks(x,y,z,perfect?70:14,A,2.2,perfect?14:8,GOLD,{up:1.1});
 if(perfect){blast(x,y,z,.62,0,.8);jet(x,y,z,A+PI-1.0,1,0,1);jet(x,y,z,A+PI+1.0,1,0,1);dust(P.x,P.z,60,16,11,.8);ring(x,z,330,30,GOLD,1.5,.10);motes(x,y,z,60,60,GOLD);scorch(P.x,P.z,120,110,EMB,1.1)}else{blast(x,y,z,.55,0,.75);dust(P.x,P.z,40,9,6,.5);ring(x,z,170,20,EMB,1,.12);motes(x,y,z,14,34,EMB)}
 word(perfect?0:1,P.x,222,P.z,perfect?HOT:EMB,perfect?1.15:.8);if(!proj_&&f.st!='dead'){f.st='stag';f.t=0;f.len=90;f.x=P.x+dx*max(n,96);f.z=P.z+dz*max(n,80);f.vx=dx*7;f.vz=dz*7;f.vq=-.1;f.flash=1;f.y=max(f.y,4);f.vy=3}else{f.st='stag';f.t=0;f.len=80;f.flash=.6}
 marks=marks.filter(m=>m.f!=f);call(f,perfect?2:1);SND[perfect?'perfect':'good']();say(perfect?'완벽한 패링! 사역마가 적을 통째로 삼킨다':'패링 성공. 사역마가 덮친다')}
// 사역마에게 명령: 끈을 타고 빛이 달려가고, 그림자로 꺼졌다가 거대한 모습으로 튀어나온다
function call(f,pw){if(G&&G.t<14){G.pw=max(G.pw,pw);return}Dm.st='dive';Dm.t=0;G={f,t:-9,pw,x:Dm.x,z:Dm.z,sx:Dm.x,sz:Dm.z,m:f.x<Dm.x?1:-1,rot:0,tr:0};SND.call()}
function chomp(){const f=G.f,b=G.pw,x=f.x,z=f.z,y=70;cnt.bite++;f.hp-=[0,2,4,5][b];f.st='grab';f.t=0;f.y=0;f.hpT=120;const dx=sign(x-G.sx)||1;stopF(b>1?13:8);imp=b>1&&on('flash')&&!on('soft')?3:0;light(b>1?1.9:1.2,RED,x,z);shake(b>1?1:.6,dx,-.6);punch(b>1?.17:.09,x,z);ca=on('wave')?(b>1?.012:.005):0;boom(x,z,b>1?1.3:.7);SND.snap();
 flare(x,y,z,b>1?380:230,13,[1,.22,.1],1.1);sparks(x,y,z,b>1?150:60,dx>0?0:PI,1.9,b>1?26:17,[1,.32,.10]);blast(x,y,z,b>1?.95:.7,1,b>1?1:.8);dust(x,z,70,b>1?20:12,b>1?13:8,.9);ring(x,z,b>1?380:230,30,RED,1.7,.10);scorch(x,z,b>1?170:115,140,RED,1.3);motes(x,y,z,b>1?60:22,70,[1,.22,.08])}
function strike(f,x,z,r,o={}){const d=P.st=='dodge'?min(hypot(P.x0-x,P.z0-z),hypot(P.x-x,P.z-z)):hypot(P.x-x,P.z-z);if(d>r)return 2;
 if(P.st=='parry'&&P.t<=12){contact(f,o.px??x,o.pz??z,P.t<=6,o.shot);return 1}
 if(P.st=='cmd'&&P.t<14||P.st=='hurt')return 1;
 if(P.st=='dodge'&&P.t<=15){if(P.t<=9&&P.res!=3){just(f)}return 1}return 0}
function just(f){cnt.just++;P.res=3;if(on('slow')){slow=40;slowTo=.18}des=1;punch(.11,P.x,P.z);P.win=80;P.wf=f;SND.just();const x=P.x0,z=P.z0;stopF(4);
 stir(x,60,z,190,0,0,5,17);pour(x,60,z,64,[0,0,2.6,0]);for(let i=0;i<10;i++){const a=i*.628;stir(x+cos(a)*70,50+sin(a)*30,z,50,-sin(a)*11,cos(a)*8);pour(x+cos(a)*62,50+sin(a)*34,z,24,[0,0,2,0])}
 ring(P.x,P.z,330,40,CYAN,1.4,.08);motes(x,60,z,90,150,CYAN,{l:110,vy:.5});motes(P.x,50,P.z,40,90,VIO);flare(P.x,90,P.z,300,20,CYAN,1.2);sparks(P.x,70,P.z,60,atan2(-P.dz,-P.dx),.7,20,CYAN,{gr:.1});light(1.3,CYAN,P.x,P.z);ca=on('wave')?.010:0;boom(P.x,P.z,1);word(2,P.x,222,P.z,[.35,.8,1.],1.15);say('완벽한 회피! 시간이 느려진 동안 패링을 누르면 사역마가 반격한다')}
function hurtP(f,x,z){cnt.hit++;P.st='hurt';P.t=0;P.hp--;const dx=P.x-x||rr(-1,1),dz=P.z-z||-.5,n=hypot(dx,dz);face(-dx,-dz);P.vx=dx/n*11;P.vz=dz/n*11;stopF(9);shake(.75,dx/n,dz/n);if(on('flash')){hurt=1;P.flash=1}ca=on('wave')?.008:0;flare(P.x,80,P.z,200,10,RED,1.1);sparks(P.x,80,P.z,50,atan2(dz,dx),.9,17,[1,.2,.1]);blast(P.x,75,P.z,.6,1,.7);SND.hurt();word(6,P.x,222,P.z,RED,.8);hudT=30;say('맞았다. 램프 불이 하나 꺼졌다');if(P.hp<=0){P.hp=HP;say('쓰러졌다가 다시 일어났다. 불을 모두 채웠다')}}
const near=(w=0)=>{let b=null,m=1e9;for(const f of foes){if(f.st=='dead'||f.st=='spawn'||f.st=='grab')continue;const d=hypot(f.x-P.x,f.z-P.z)-(w&&(f.st=='wind'||f.st=='act')?1000:0);if(d<m){m=d;b=f}}return b};
function act(k){if((k=='d'&&P.cd>0)||P.st!='idle'&&!(P.st=='dodge'&&k=='p'&&P.win>0&&P.t>4)&&!(P.st=='cmd'&&P.t>9)){P.buf=k;P.bt=9;return}P.buf=null;P.t=0;P.res=0;
 if(k=='p'){if(P.win>0&&P.wf&&P.wf.hp>0){const f=P.wf;P.win=0;slow=0;des=0;P.st='cmd';P.res=4;P.t=7;face(f.x-P.x,f.z-P.z);f.st='stag';f.t=0;f.len=100;marks=marks.filter(m=>m.f!=f);call(f,3);SND.perfect();word(4,P.x,222,P.z,[1,.3,.15],1.1);light(1.5,RED,P.x,P.z);ring(P.x,P.z,260,24,RED,1.4,.1);say('사역마의 반격!');return}
  P.st='parry';P.win=0;const f=near(1);if(f&&hypot(f.x-P.x,f.z-P.z)<460)face(f.x-P.x,f.z-P.z);SND.swing();add({k:11,x:P.x+P.fx*14,y:84,z:P.z+P.fz*14,w:70,l:12,ra:atan2(P.fz*ST,P.fx),c:[1,.62,.3],a:.55})}
 else{P.st='dodge';P.cd=48;let x=inp.x,z=inp.z,n=hypot(x,z);if(n<.2){x=-P.fx;z=-P.fz;n=1}else face(x,z);P.dx=x/n;P.dz=z/n;P.x0=P.x;P.z0=P.z;SND.dodge();const A=atan2(-P.dz,-P.dx);ghost(DODGE[1][1],[.22,.42,1.]);stir(P.x,50,P.z,90,-P.dx*8,-P.dz*6,7,6*(P.dx>0?-1:1));pour(P.x,55,P.z,46,[0,0,1.7,.1]);dust(P.x,P.z,20,8,6,.45);sparks(P.x,40,P.z,34,A,.55,15,[.3,.6,1.],{gr:.12})}
 if(pend){const p=pend,r=strike(p.f,p.x,p.z,1e9,p.o);if(r==1)pend=null}}
// ---------- 적: k=크기, w=예비 동작, r=적정 거리 ----------
const ET={sheep:{k:.185,hp:6,w:44,rec:46,far:300,sp:2.4,sh:62},owl:{k:.19,hp:5,w:38,rec:60,far:330,sp:2.2,sh:52,fly:26},judge:{k:.235,hp:8,w:50,rec:64,far:210,sp:1.8,sh:60},crow:{k:.225,hp:6,w:32,rec:56,far:350,sp:2.2,sh:52},tailor:{k:.24,hp:6,w:40,rec:52,far:280,sp:2.6,sh:46},spider:{k:.19,hp:5,w:28,rec:54,far:340,sp:3,sh:62},ink:{k:.205,hp:6,w:36,rec:56,far:320,sp:2,sh:52},book:{k:.21,hp:7,w:28,rec:50,far:230,sp:3,sh:58}};
function spawn(){const n=RG[reg].e[nsp++%2],[x,z]=Array.from({length:14},()=>[rr(-470,470),rr(-215,235)]).map(p=>[p,min(hypot(p[0]-P.x,p[1]-P.z)*.9,...foes.map(o=>hypot(o.x-p[0],o.z-p[1])))]).sort((a,b)=>b[1]-a[1])[0][0];foes.push({n,x,z,y:0,vx:0,vz:0,vy:0,st:'spawn',t:0,hp:ET[n].hp,sq:0,vq:0,ear:0,ve:0,flash:0,hop:rr(0,20),m:x>P.x?1:-1,b:0,ph:rr(0,6.3),seed:rr(1,40),sw:0,hpT:0});ring(x,z,170,34,VIO,1.1,.14);stir(x,20,z,80,0,5,3,9);pour(x,20,z,50,[0,0,1.2,.9]);motes(x,20,z,30,50,VIO)}
const mark=(f,x,z,r,l,kind)=>marks.push({f,x,z,r,l,t:0,kind,id:rnd()}),toss=(f,k,x,y,z,vx,vz,o={})=>shots.push({f,k,x,y,z,vx,vz,t:0,sd:rr(0,6),r:30,l:130,...o});
const lead=n=>[cl(P.x+(P.mx||0)*n*.5,-520,520),cl(P.z+(P.mz||0)*n*.5,-275,280)];
const boomAt=(x,z,ch,s,c)=>{blast(x,16,z,.6*s,ch,.8);dust(x,z,46*s,12,9*s,.8);ring(x,z,190*s,22,c,1.2,.12);scorch(x,z,105*s,110,c,1.1);sparks(x,12,z,36*s,0,3.14,14,c,{up:1})};
const ATK={
 sheep:{lock(f){const dx=P.x-f.x,dz=P.z-f.z,n=hypot(dx,dz)||1;f.ax=dx/n;f.az=dz/n;f.sx=f.x;f.sz=f.z;f.len0=max(330,n+150)},line:46,wind(f){if(f.t%9<ts)dust(f.x+f.ax*-20,f.z,14,3,4,.5)},dur:26,act(f,dt){const k=E3.io(cl(f.t/26)),x=f.x,z=f.z;f.x=f.sx+f.ax*f.len0*k;f.z=f.sz+f.az*f.len0*k;f.y=10*abs(sin(f.t*.7));stir(f.x,40,f.z,60,f.ax*9,f.az*7);pour(f.x-f.ax*30,14,f.z-f.az*30,30,[0,0,.12,.55],.8);if(frame%2)puffs(f.x,50,f.z,1);return hypot(P.x-f.x,P.z-f.z)<66?[f.x,f.z,90]:0}},
 owl:{lock(){},wind(f){stir(f.x,60,f.z,80,0,2,0,3)},dur:30,act(f){if(!f.shot){f.shot=1;SND.throw();const a0=atan2(P.z-f.z,P.x-f.x);for(let i=0;i<9;i++){const a=a0+i*.698;toss(f,'feather',f.x+cos(a)*40,56,f.z+sin(a)*40,cos(a)*3.7,sin(a)*3.7,{l:150,sway:1})}ring(f.x,f.z,210,26,[.45,.65,1.],1,.14);stir(f.x,50,f.z,130,0,0,13);dust(f.x,f.z,50,12,9,.5);puffs(f.x,70,f.z,8)}}},
 judge:{lock(f){const n=hypot(P.x-f.x,P.z-f.z)||1;f.sx=f.x;f.sz=f.z;const p=lead(8);f.hx=p[0];f.hz=p[1];f.ax=(p[0]-f.x)/n;f.az=(p[1]-f.z)/n;mark(f,f.hx,f.hz,112,15,'slam')},at:14,wind(){},dur:9,act(f){const k=E3.in(cl(f.t/8)),n=hypot(f.hx-f.sx,f.hz-f.sz),go=max(0,n-95);f.x=f.sx+f.ax*go*k;f.z=f.sz+f.az*go*k;f.y=46*sin(PI*k)}},
 crow:{lock(){},wind(f){if(frame%3==0)sparks(f.x+rr(-70,70),120,f.z,1,rr(0,6),3,4,GOLD)},dur:62,act(f){const i=floor(f.t/28);if(i>(f.shot||0)-1&&i<3){f.shot=i+1;const p=lead(14);mark(f,p[0],p[1],86,30,'bolt');SND.tell()}}},
 tailor:{lock(f){ATK.sheep.lock(f);f.len0=max(360,hypot(P.x-f.x,P.z-f.z)+170)},line:40,wind(){},dur:12,act(f){const k=E3.io(cl(f.t/12));f.x=f.sx+f.ax*f.len0*k;f.z=f.sz+f.az*f.len0*k;stir(f.x,70,f.z,70,f.ax*13,f.az*9);pour(f.x,60,f.z,24,[0,.8,0,.2]);if(!f.shot&&f.t>5){f.shot=1;const A=atan2(f.az,f.ax);for(const s of[-1,1])slash(f.x+f.ax*30,f.z+f.az*30,A+s*.5,190,2.6,[1,.55,.5],15,1.5,s,70);SND.throw()}return hypot(P.x-f.x,P.z-f.z)<78?[f.x,f.z,96]:0}},
 spider:{lock(){},wind(){},dur:42,act(f){const i=floor(f.t/15);if(i>(f.shot||0)-1&&i<3){f.shot=i+1;const p=lead(12),a=atan2(p[1]-f.z,p[0]-f.x);toss(f,'needle',f.x+cos(a)*40,58,f.z+sin(a)*40,cos(a)*10.5,sin(a)*10.5,{l:80,thread:1});f.vq=.12;SND.throw();sparks(f.x+cos(a)*46,58,f.z+sin(a)*46,14,a,.5,11,[1,.6,.5])}}},
 ink:{lock(){},wind(){},dur:26,act(f){if(!f.shot&&f.t>5){f.shot=1;const p=lead(22);mark(f,p[0],p[1],104,38,'ink');toss(f,'blob',f.x,120,f.z,(p[0]-f.x)/38,(p[1]-f.z)/38,{l:38,lob:1});SND.throw()}}},
 book:{lock(f){const p=lead(6);f.sx=f.x;f.sz=f.z;f.hx=p[0];f.hz=p[1];mark(f,p[0],p[1],98,21,'bite')},at:8,wind(){},dur:40,act(f){const i=f.t<13?0:1;if(i&&!f.shot){f.shot=1;const p=lead(8);f.sx=f.x;f.sz=f.z;f.hx=p[0];f.hz=p[1];mark(f,p[0],p[1],98,27,'bite')}const k=i?cl((f.t-27)/13):cl(f.t/13),n=hypot(f.hx-f.sx,f.hz-f.sz)||1,go=max(0,n-58)/n;f.x=f.sx+(f.hx-f.sx)*go*k;f.z=f.sz+(f.hz-f.sz)*go*k;f.y=62*sin(PI*k)}}};
const puffs=(x,y,z,n)=>{for(let i=0;i<n;i++)shots.push({k:'feather',deco:1,x:x+rr(-30,30),y:y+rr(-20,30),z,vx:rr(-3,3),vz:rr(-2,2),vy:rr(1,4),t:0,sd:rr(0,6),l:rr(50,90),s:rr(.25,.45)})};
function markHit(m){const f=m.f,x=m.x,z=m.z;if(m.kind=='slam'){SND.slam();boomAt(x,z,0,1.15,GOLD);bolt(x,z,620,13,[1,.62,.18],1.3);shake(.5,0,-1)}else if(m.kind=='bolt'){SND.bolt();bolt(x,z,680,15,[1,.72,.3],1.8);boomAt(x,z,0,.85,GOLD);shake(.3,0,-1);light(1,HOT,x,z)}else if(m.kind=='ink'){SND.slam();dust(x,z,30,16,11,1.5);stir(x,14,z,90,0,3,12);pour(x,14,z,70,[0,0,0,2.4],.8);sparks(x,12,z,30,0,3.14,12,VIO,{up:1.1});ring(x,z,200,24,VIO,1,.14)}else{SND.chomp();dust(x,z,36,9,7,.6);sparks(x,40,z,20,0,3.14,10,RED);f.vq=.14}
 const r=strike(f,x,z,m.r,{px:(x+f.x)/2,pz:(z+f.z)/2,shot:m.kind=='bolt'||m.kind=='ink'});if(!r)pend={f,x,z,t:4,o:{shot:m.kind=='bolt'||m.kind=='ink'}}}
// 자동 시연이 쓰는 도착 예상 시간
function threats(){const o=[];for(const m of marks)if(hypot(m.x-P.x,m.z-P.z)<m.r)o.push([m.l-m.t,m,m.x,m.z]);for(const f of foes)if((f.n=='sheep'||f.n=='tailor')&&f.lk&&!f.done&&(f.st=='act'||f.st=='wind')){const A=ATK[f.n],n=hypot(P.x-f.x,P.z-f.z);let k=0;const a=f.st=='act'?f.t:0;for(let t=a;t<A.dur;t+=1){const q=E3.io(t/A.dur);if(hypot(P.x-f.sx-f.ax*f.len0*q,P.z-f.sz-f.az*f.len0*q)<70){o.push([t-a+(f.st=='wind'?ET[f.n].w-f.t:0),f,f.x,f.z]);break}}}for(const s of shots)if(!s.deco&&!s.lob&&!s.done){const dx=P.x-s.x,dz=P.z-s.z,v=hypot(s.vx,s.vz),al=(dx*s.vx+dz*s.vz)/v;if(al>0&&abs(dx*s.vz-dz*s.vx)/v<34)o.push([(al-34)/v,s,s.x,s.z])}return o.sort((a,b)=>a[0]-b[0])}
// ---------- 한 프레임 ----------
function fxStep(dt){for(const e of fx){const d=[2,3,5,10,11,12,14].includes(e.k)?max(dt,.7):dt;e.t+=d;if(e.t<0)continue;if(e.wob){e.vx+=sin(e.t*.31+e.sd*7)*e.wob*d;e.vz+=cos(e.t*.27+e.sd*5)*e.wob*d}e.x+=e.vx*d;e.y+=e.vy*d;e.z+=e.vz*d;const q=e.dr**d;e.vx*=q;e.vz*=q;e.vy=e.vy*q-e.gr*d;if(e.y<2&&e.gr>0){e.y=2;e.vy*=-.42;e.vx*=.7}}fx=fx.filter(e=>e.t<e.l);if(wave){wave.t+=max(dt,.5);if(wave.t>22)wave=null}}
function spring(o,goal,dt){o.vq+=((goal-o.sq)*.2-o.vq*.26)*dt;o.sq=cl(o.sq+o.vq*dt,-.2,.28);const v=o.x-(o.px??o.x);o.px=o.x;if(on('anim'))o.ve+=(v-(o.pv||0))*.02;o.pv=v;o.ve+=(-o.ear*.09-o.ve*.13)*dt;o.ear=cl(o.ear+o.ve*dt,-.5,.5)}
function tick(){frame++;trauma=max(0,trauma-.04);kick=kick.map(v=>v*.78);if(imp>0)imp--;ca*=.9;if(hudT>0)hudT--;
 if(freeze>0){freeze--;fxStep(.22);fdt+=.3;return}
 if(slow>0){slow--;ts=slow>7?slowTo:mix(1,slowTo,slow/7)}else ts=1;const dt=ts;fdt+=max(dt,.3);zoom*=.93**dt;des=max(0,des-(slow>0||P.win>30?0:.05));hurt*=.93;fl*=.84**dt;P.flash*=.75;if(P.win>0)P.win--;if(P.cd>0)P.cd-=dt;if(P.bt>0&&--P.bt==0)P.buf=null;if(P.buf)act(P.buf);
 if(!auto){inp.x=(held.KeyD||held.ArrowRight?1:0)-(held.KeyA||held.ArrowLeft?1:0)+(stick.x||0);inp.z=(held.KeyW||held.ArrowUp?1:0)-(held.KeyS||held.ArrowDown?1:0)+(stick.z||0)}
 else{const th=threats(),w=foes.some(f=>f.st=='wind'||f.st=='act'),a=frame*.017;inp.x=inp.z=0;if(P.ac&&P.win>0&&P.win<52&&P.t>4){P.ac=0;act('p')}if(!w&&!th.length&&!shots.some(s=>!s.deco)){const dx=cos(a)*150-P.x,dz=sin(a*1.3)*90-P.z,n=hypot(dx,dz);if(n>14){inp.x=dx/n;inp.z=dz/n}}
  if(th.length){const[e,o,x,z]=th[0];if(!o.plan)o.plan=auto.shift?auto.shift()||'p':['p','c','p','q'][floor(rnd()*4)];const L='dc'.includes(o.plan)?6:o.plan=='q'?10:4;if(o.plan!='x'&&e<=L&&!o.did){o.did=1;if('dc'.includes(o.plan)){const n=hypot(P.x-x,P.z-z)||1,s=P.x>0?-1:1;inp.x=(P.x-x)/n*.3+s*.8;inp.z=P.z>0?-.6:.6;P.ac=o.plan=='c';act('d')}else act('p')}}}
 const iN=hypot(inp.x,inp.z);if(iN>1){inp.x/=iN;inp.z/=iN}
 if(foes.length<N&&(spawnT-=dt)<=0){spawn();spawnT=46}
 const busy=foes.some(f=>f.st=='wind'||f.st=='act')||marks.length||pend||G;if(!busy)token-=dt;
 for(const f of foes){f.t+=dt;const E=ET[f.n],A=ATK[f.n],dx=P.x-f.x,dz=P.z-f.z,n=hypot(dx,dz)||1;f.flash*=.8;if(f.hpT>0)f.hpT-=dt;let goal=0;
  if(f.st=='spawn'){if(f.t>32){f.st='idle';f.t=0}}
  else if(f.st=='idle'){f.hop+=dt;const want=n>E.far+30?1:n<E.far-40?-.8:0,sa=.45*(f.ph>3?1:-1),T=f.n=='book'?24:0,g0=T?((f.hop%T)/T<.55?1.7:0):1;f.mv=mix(f.mv||0,abs(want)+.45,.1);const v=E.sp*g0;f.x+=(dx/n*want-dz/n*sa)*v*dt;f.z+=(dz/n*want+dx/n*sa)*v*.86*dt;if(T)f.y=30*max(0,sin(PI*min(1,(f.hop%T)/T/.55)));
   for(const o of foes)if(o!=f){const a=f.x-o.x,b=f.z-o.z,m=hypot(a,b)||1;if(m<170){f.x+=a/m*1.8*dt;f.z+=b/m*1.8*dt}}f.x=cl(f.x,-540,540);f.z=cl(f.z,-270,270);
   if(token<=0&&!busy&&!foes.some(o=>o.st=='wind'||o.st=='act')&&P.st!='hurt'&&f.t>20&&n<520&&(f==near()||f.t>120)){token=rr(14,38);f.st='wind';f.t=0;f.lk=f.shot=f.done=0;f.plan=f.did=0;f.y=0;if(A.line)A.lock(f)}}
  else if(f.st=='wind'){f.mv=0;goal=on('anim')?.15*E3.out(cl(f.t/(E.w*.6))):0;A.wind(f);if(!f.lk){if(A.line&&f.t<E.w-12)A.lock(f);const at=A.line?12:A.at??0;if(f.t>=E.w-at){if(!A.line)A.lock(f);f.lk=1;SND.tell();add({k:5,x:f.x+f.m*-18,y:110,z:f.z-8,w:150,l:12,c:[1,.4,.3],a:1.2,must:1})}}if(f.t>=E.w){f.st='act';f.t=0;f.vq=-.12;f.shot=0;f.done=0;SND.swing()}}
  else if(f.st=='act'){goal=on('anim')?-.08:0;const h=A.act(f,dt);if(h&&!f.done){f.done=1;const r=strike(f,h[0],h[1],h[2]);if(!r)pend={f,x:h[0],z:h[1],t:4,o:{}}}if(f.st=='act'&&f.t>=A.dur){f.st='rec';f.t=0;f.y=0;f.vq=.1}}
  else if(f.st=='rec'){if(f.t>E.rec){f.st='idle';f.t=0}}
  else if(f.st=='grab'){f.x=G?G.x-G.m*0:f.x;if(!G){f.st='stag';f.t=0;f.len=40}}
  else if(f.st=='stag'||f.st=='dead'){f.x+=f.vx*dt;f.z+=f.vz*dt;const q=.88**dt;f.vx*=q;f.vz*=q;f.y+=f.vy*dt;f.vy-=.75*dt;if(f.y<=0){if(f.vy<-5)dust(f.x,f.z,30,8,6,.5);f.y=0;if(f.vy<-3)f.vq=.09;f.vy=0}f.x=cl(f.x,-560,560);f.z=cl(f.z,-290,300);if(f.st=='stag'&&f.t>f.len){f.st='idle';f.t=0}}
  if(!['stag','dead','act','grab'].includes(f.st)&&!(f.lk&&f.st=='wind')){f.m=dx>0?-1:1;f.b=dz>70?1:0}spring(f,goal,dt)}
 foes=foes.filter(f=>!(f.st=='dead'&&f.t>34));
 for(const m of marks){m.t+=dt;if(m.t>=m.l){m.done=1;markHit(m)}}marks=marks.filter(m=>!m.done&&foes.includes(m.f)&&m.f.st!='dead');
 for(const s of shots){s.t+=dt;s.x+=s.vx*dt;s.z+=s.vz*dt;if(s.deco){s.y+=s.vy*dt;s.vy=s.vy*.94**dt-.05*dt;s.vx*=.96**dt;s.vz*=.96**dt;continue}if(s.lob){const k=s.t/s.l;s.y=110*(1-k)+190*sin(PI*k);pour(s.x,s.y,s.z,16,[0,0,0,.35]);continue}
  if(s.sway){const v=1+.35*sin(s.t*.12);s.x+=s.vx*(v-1)*dt;s.z+=s.vz*(v-1)*dt;s.y=54+8*sin(s.t*.09+s.sd);if(frame%3==0)pour(s.x,s.y,s.z,15,[0,0,.30,0])}else{pour(s.x-s.vx,s.y,s.z-s.vz,11,[0,.7,0,0]);stir(s.x,s.y,s.z,22,s.vx*.5,s.vz*.4)}
  if(!s.done&&hypot(P.x-s.x,P.z-s.z)<s.r+4){const r=strike(s.f,s.x,s.z,60,{shot:1});if(r!=2){s.done=1;if(r==1&&P.st=='dodge'){s.done=0;s.pass=1;if(s.pc)continue;s.pc=1}else{s.t=1e9;puffs(s.x,60,s.z,s.k=='feather'?3:0)}if(!r)pend={f:s.f,x:s.x,z:s.z,t:4,o:{shot:1}}}}}
 shots=shots.filter(s=>s.t<s.l&&abs(s.x)<720&&abs(s.z)<420);
 if(pend&&(pend.t-=1)<=0){const p=pend;pend=null;hurtP(p.f,p.x,p.z)}
 // 사역마
 Dm.t+=dt;Dm.cd-=dt;const tg=near();let dg=0;
 if(Dm.st=='follow'){const sd=-(DIR[P.dir].m),cr=(Dm.x-P.x)*sd<50,gx=P.x+sd*104,gz=P.z+(cr?62:-4),dx=gx-Dm.x,dz=gz-Dm.z,n=hypot(dx,dz),v=min(n*.12,9);if(n>6){Dm.x+=dx/n*v*dt;Dm.z+=dz/n*v*dt}Dm.hop+=dt*(n>26?1:0);const T=18,k=(Dm.hop%T)/T;Dm.y=n>26||k>.05?24*max(0,sin(PI*min(1,k/.7))):0;if(n<=26&&Dm.y>0)Dm.hop+=dt;if(tg){Dm.m=tg.x<Dm.x?1:-1;Dm.b=tg.z-Dm.z>90?1:0}
  // 평소 공격: 가까운 적을 알아서 문다
  if(Dm.cd<=0&&tg&&!G&&hypot(tg.x-Dm.x,tg.z-Dm.z)<330&&tg.st!='stag'){Dm.st='nip';Dm.t=0;Dm.sx=Dm.x;Dm.sz=Dm.z;Dm.f=tg;Dm.o=0}}
 else if(Dm.st=='nip'){const f=Dm.f,k=Dm.t<8?0:cl((Dm.t-8)/9);dg=Dm.t<8?.2:-.1;if(Dm.t<17){const s=f.x>Dm.sx?1:-1;Dm.x=mix(Dm.sx,f.x-s*36,E3.in(k));Dm.z=mix(Dm.sz,f.z-14,E3.in(k));Dm.y=50*sin(PI*k);if(Dm.t>8)pour(Dm.x,Dm.y+40,Dm.z,18,[0,.6,0,.1])}else if(!Dm.o){Dm.o=1;Dm.y=0;Dm.vq=.16;if(foes.includes(f)&&f.st!='dead'){f.hp--;f.hpT=90;f.flash=.7;f.ve+=.1;SND.chomp();sparks(Dm.x+(f.x-Dm.x)*.6,60,f.z-8,26,Dm.x<f.x?0:PI,1.2,12,[1,.35,.12]);blast((Dm.x+f.x)/2,55,f.z,.35,1,.7);stopF(2);if(f.hp<=0)kill(f)}}else if(Dm.t>26){Dm.st='follow';Dm.t=0;Dm.cd=rr(95,140);Dm.hop=1}}
 else if(Dm.st=='dive'){dg=.25;if(Dm.t>=7&&Dm.vis){Dm.vis=0;Dm.y=0}}
 else if(Dm.st=='out'){Dm.vis=1;if(Dm.t>16){Dm.st='follow';Dm.t=0;Dm.cd=80}}
 spring(Dm,on('anim')?dg:0,dt);
 if(G)giant(max(dt,.55));
 // 주인공
 P.t+=dt;let ps={...P0};const an=on('anim'),px=P.x,pz=P.z;P.turn=max(0,P.turn-dt);
 if(P.st=='idle'){const sp=5.0;P.mx=mix(P.mx||0,inp.x*sp,.28*dt);P.mz=mix(P.mz||0,inp.z*sp*.86,.28*dt);P.x+=P.mx*dt;P.z+=P.mz*dt;const v=hypot(P.mx,P.mz)/sp,th=near(1);if(iN>.2)face(inp.x,inp.z);else if(th&&v<.2)face(th.x-P.x,th.z-P.z);
  const b=sin(frame*.055);ps.by=5+b*5;ps.head=.015*sin(frame*.055-.7);ps.aw=-.08*b;ps.f=-.05*b;if(v>.1){const o=P.walk;P.walk+=.34*v*dt;const s=sin(P.walk),c=cos(P.walk);ps.l1=.55*v*s;ps.l2=-.55*v*s;ps.k1=.5*v*max(0,c);ps.k2=.5*v*max(0,-c);ps.y=7*v*abs(s);ps.lean=.09*v*(abs(P.mx)>1?1:.3);ps.f=.35*v*c;ps.aw=-v*(.28+.3*s);ps.by+=8*v*abs(c);if(floor(o/PI)!=floor(P.walk/PI))dust(P.x,P.z,8,3,2.5,.22)}}
 else if(P.st=='parry'){ps=keys(an?GUARD:GUARD0,P.t);P.mx=P.mz=0;if(P.t>=13&&P.t-dt<13){SND.fail();word(5,P.x,222,P.z,[.5,.48,.5],.7);dust(P.x,P.z,20,6,3,.5)}if(P.t>=36){P.st='idle';P.t=0}}
 else if(P.st=='cmd'){ps=keys(an?CMD:CMD0,P.t);P.mx=P.mz=0;if(P.t>=44){P.st='idle';P.t=0}}
 else if(P.st=='dodge'){ps=keys(an?DODGE:DODGE0,P.t);ps.wl*=P.dx;const k0=E3.out(cl((P.t-dt-1)/11)),k1=E3.out(cl((P.t-1)/11));P.x+=P.dx*225*(k1-k0);P.z+=P.dz*195*(k1-k0);if(P.t<13){ghost(ps,P.res==3?CYAN:[.22,.40,1.]);stir(P.x,60,P.z,56,P.dx*9*dt,P.dz*7*dt,0,rr(-5,5));pour(P.x-P.dx*18,rr(20,110),P.z-P.dz*18,rr(18,32),[0,0,1.0*max(dt,.4),.04]);sparks(P.x+rr(-14,14),rr(15,130),P.z,3,atan2(-P.dz,-P.dx),.3,9,[.3,.6,1.],{gr:.05,up:.15})}if(P.t>=11&&P.t-dt<11)dust(P.x,P.z,16,8,5,.5);if(P.t>=24){P.st='idle';P.t=0}}
 else{ps=keys(HURT,P.t);P.mx=P.mz=0;if(P.t>=26){P.st='idle';P.t=0}}
 if(P.turn>0&&an)ps.sq-=.05*P.turn/4;
 P.x=cl(P.x+P.vx*dt,-520,520);P.z=cl(P.z+P.vz*dt,-275,280);if(hypot(P.vx,P.vz)>2.5&&frame%2)dust(P.x,P.z,10,2,3,.5);P.vx*=.8**dt;P.vz*=.8**dt;P.pose=ps;
 const s=P.sp,v=P.x-px,acc=v-(P.lv||0);P.lv=v;s.t+=dt;if(an){s.vs+=((-v*11-s.skirt)*.10-s.vs*.17)*dt-acc*1.6;s.skirt=cl(s.skirt+s.vs*dt,-150,150);s.vh+=((-v*.022-(ps.lean*DIR[P.dir].m+ps.wl)*.35-s.hair)*.12-s.vh*.16)*dt;s.hair=cl(s.hair+s.vh*dt,-.32,.32);s.flare=mix(s.flare,ps.by*.0022+hypot(v,P.z-pz)*.007,.2);const h=rig(P.dir,ps,s,P.x,P.z).hand;if(P.ph&&!P.turn){const u=[(h[0]-P.ph[0])/max(dt,.2),0],q=u[0]-(P.pu||0);P.pu=u[0];s.vl+=(-.04*sin(s.lamp)-s.vl*.08)*dt+cl(q*cos(s.lamp)*.012,-.12,.12);s.lamp=cl(s.lamp+s.vl*dt,-.9,.9)}P.ph=h}else s.skirt=s.hair=s.lamp=s.flare=0;
 for(const h of ghosts)h.t+=dt;ghosts=ghosts.filter(h=>h.t<30);if(frame%6==0)add({k:0,x:P.x+rr(-600,600),y:RG[reg].s?rr(120,260):rr(5,120),z:P.z+rr(-300,300),vx:rr(-.5,.5),vy:RG[reg].s?-rr(.6,1.2):rr(.1,.5),dr:1,l:rr(90,170),w:RG[reg].s?rr(2,4.5):rr(1.5,3.2),c:RG[reg].s?[.6,.75,1.]:EMB,a:.9,tw:RG[reg].s?0:1});
 cam.x+=(P.x*.42-cam.x)*.07*dt;cam.z+=(P.z*.35-cam.z)*.07*dt;fxStep(dt)}
let fdt=0;function ghost(p,c){if(!on('ghost'))return;const l=ghosts.at(-1);if(l&&l.t<20&&hypot(l.x-P.x,l.z-P.z)<44)return;ghosts.push({p:{...p,wl:(p.wl||0)*(P.dx||0)},sp:{...P.sp},d:P.dir,x:P.x,z:P.z,t:0,c,sd:rr(0,30)});for(const k in P0)ghosts.at(-1).p[k]??=0}
function kill(f){cnt.kill++;f.st='dead';f.t=0;blast(f.x,60,f.z,.8,2,.7);motes(f.x,60,f.z,70,60,VIO);stir(f.x,50,f.z,90,0,6,0,10)}
// 거대해진 사역마: 0 솟구침, 1 입을 벌림, 2 달려듦, 3 물기, 4 흔들기, 5 흩어짐
function giant(d){const g=G,f=g.f,o=g.t;g.t+=d;const t=g.t,x1=f.st=='grab'?g.x:f.x,z1=f.st=='grab'?g.z:f.z;
 if(o<0){if(t>=0){pour(g.sx,30,g.sz,60,[0,2.2,0,1]);stir(g.sx,30,g.sz,120,0,14,5,rr(-8,8));dust(g.sx,g.sz,40,14,9,.8);ring(g.sx,g.sz,230,24,RED,1.4,.12);motes(g.sx,30,g.sz,40,50,RED);SND.maw();add({k:10,g:1,x:g.sx,z:g.sz,y:2,w:120,l:46,c:RED,a:1.1,must:1})}g.fr=-1;return}
 const back=g.m*40;if(t<5){g.fr=0;g.x=g.sx+back*t/5;g.z=g.sz;g.y=0}else if(t<11){g.fr=1;g.x=g.sx+back;g.z=g.sz;g.y=16;g.ax=g.x;g.az=g.z}
 else if(t<15){g.fr=2;const k=E3.in(cl((t-10.5)/4.5));g.x=mix(g.sx+back,x1,k);g.z=mix(g.sz,z1-6,k);g.y=20;const n=7;for(let i=0;i<n;i++){const q=k*i/n,x=mix(g.sx+back,x1,q),z=mix(g.sz,z1,q);stir(x,70,z,60,-g.m*14,(z1-g.sz)*.03);pour(x,rr(40,110),z,rr(22,40),[0,.9,0,.25])}}
 else if(t<23){g.fr=3;g.x=x1;g.z=z1-6;g.y=6;if(o<15&&foes.includes(f)){if(f.st=='dead'){}chomp();g.x=f.x;g.z=f.z-6}}
 else if(t<42){g.fr=4;const q=floor((t-23)/6.4);if(q!=g.q){g.q=q;g.tr=1;sparks(g.x,90,g.z,34,rr(0,6),1.4,15,[1,.3,.1]);jet(g.x,80,g.z,q%2?0:PI,.8,1,.8);SND.chomp();shake(.35,q%2?1:-1,0)}g.tr*=.88;g.rot=.32*sin((t-23)*1.0)*(1-(t-23)/24);g.y=26+10*sin((t-23)*.9)}
 else{if(o<42&&f.st=='grab'){f.x=g.x-g.m*20;f.z=g.z+6;f.y=40;if(f.hp<=0)kill(f);else{f.st='stag';f.t=0;f.len=48;f.vx=-g.m*12;f.vz=rr(-3,3);f.vy=9;f.flash=.6;dust(g.x,g.z,40,10,8,.6)}}g.fr=5;g.rot=0;g.y+=1.2*d;if(frame%2)pour(g.x+g.m*rr(0,120),rr(30,120),g.z,34,[0,.7,0,.6]);if(t>62){G=null;Dm.st='out';Dm.t=0;Dm.x=P.x-P.fx*70;Dm.z=P.z-P.fz*50+20;Dm.px=Dm.x;Dm.y=0;pour(Dm.x,24,Dm.z,46,[0,1.5,0,.9]);stir(Dm.x,20,Dm.z,80,0,8,3);motes(Dm.x,30,Dm.z,20,40,RED)}}}
// ---------- 적의 자세 ----------
function pose(f){const w=f.st=='wind'?E3.out(cl(f.t/(ET[f.n].w*.7))):0,a=f.st=='act',t=f.t,rc=f.st=='rec'?1-E3.io(cl(t/22)):0,i=frame*.07+f.ph,s=sin(i),mv=f.st=='idle'?(f.mv||0):0,g=f.hop*.24,h={},fl0=f.st=='stag'||f.st=='dead',e=f.ear*f.m;let ln=0,ox=0,oy=0;const kick=fl0?exp(-t*.05):0,R=(n,v)=>h[n]=(h[n]||0)+v;
 if(!on('anim'))return{h,ln:0,ox:0,oy:0};
 switch(f.n){
 case'sheep':{const q=a?t*.95:g*1.5,m=a?1:mv;R('leg1',.5*m*sin(q));R('leg4',.5*m*sin(q+.5));R('leg2',-.5*m*sin(q));R('leg3',-.5*m*sin(q+.5));R('head',.05*s+e*.7-(w?.16*w:0)+(a?-.30:0)-rc*.2+kick*.5*sin(t*.5));if(w){ox=26*w;R('leg1',.55*max(0,sin(t*.7)));ln=.07*w}if(a)ln=-.10;oy=4*mv*abs(sin(q));break}
 case'owl':{const q=sin(frame*.15+f.ph);R('wingA',a?mix(-.95,.75,E3.snap(cl(t/6)))*(1-cl((t-12)/16)):w?.75*w+.06*sin(t):.34*q);R('wingB',-(h.wingA));h.wingA=-h.wingA;h.wingB=-h.wingB;R('head',.07*s+e*.4+(w?-.12*w:0)+kick*.4*sin(t*.5));oy=(f.st=='dead'||fl0?6:ET.owl.fly)+7*sin(frame*.075+f.ph)+(w?16*w:0)-(a?20*sin(PI*cl(t/16)):0);break}
 case'judge':{const G0=a?mix(-2.45,-4.25,E3.in(cl(t/8))):rc?-4.25*E3.io(rc):w?-2.45*w+.05*sin(t*.8)*w:.10*s+.2*mv*sin(g);R('armA',G0);R('armB',.12*s-.3*w+(a?.6:0)+kick*.8);R('head',.04*s+e*.35-(w?-.10*w:0)-(a?.22:0)-rc*.14+kick*.4*sin(t*.45));R('leg1',.5*mv*sin(g));R('leg2',-.5*mv*sin(g));ln=.05*mv*sin(g)+(w?.10*w:0)+(a?-.2:0)-rc*.10;break}
 case'crow':{const tl=w?.0:a?.30*sin(t*.112):.10*s,q=w?-.55*w:0;R('wingA',tl+(w?.55*w:0)+(a?.2:0));R('wingB',tl+q-(a?.2:0));R('panA',-tl*1.2-e+.12*sin(i*1.3));R('panB',-tl*1.2-e+.12*sin(i*1.3+1));R('head',.06*s+e*.5+(w?.18*w:0)-(a?.12:0)+kick*.4*sin(t*.5));ln=.05*mv*sin(g);oy=5*mv*abs(sin(g))+w*8;break}
 case'tailor':{const cs=a?E3.in(cl(t/8)):rc;R('armA',w?.95*w+.05*sin(t):a||rc?mix(.95,-.75,cs)*(rc||1):.10*s+.12*mv*sin(g));R('armB',w?-.95*w-.05*sin(t):a||rc?mix(-.95,.75,cs)*(rc||1):-.10*s+.12*mv*sin(g));R('head',.12*sin(i*2)+e+kick*.5*sin(t*.6));ln=.10*mv*sin(g)+(w?.12*w:0)+(a?-.30:0);oy=8*mv*abs(sin(g));break}
 case'spider':{const m=mv;for(const[n,p,d]of[['leg1',0,1],['leg2',2,1],['leg3',4,-1],['leg4',1,-1]])R(n,(.22*m*sin(g*1.7+p)+(w?.20*w:0)-(a&&f.shot?.22*exp(-(t%15)*.25):0)+kick*.4)*d);oy=4*m*abs(sin(g*1.7))-(w?8*w:0);ox=a?14*exp(-(t%15)*.2):0;ln=.02*s+kick*.1*sin(t*.4);break}
 case'ink':{R('armA',w?1.05*w:a?mix(1.05,-.75,E3.snap(cl((t-2)/7))):-.75*rc+.07*s);R('armB',-.12*s-.35*w+kick*.7);R('head',.05*s+e*.6+(w?.12*w:0)-(a?.12:0)+kick*.4*sin(t*.5));R('leg1',.45*mv*sin(g));R('leg2',-.45*mv*sin(g));ln=.06*mv*sin(g)+(w?.08*w:0)-(a?.12:0);break}
 case'book':{const op=w?.12*w:a?(marks.some(m=>m.f==f&&m.l-m.t<3)?-.36:t>13&&t<27?.0:.16):-.17+.07*sin(i*1.4)-rc*.1+kick*.3*abs(sin(t*.5));f.op=mix(f.op??0,op,a?.7:.35);R('up',f.op);R('tongue',.16*sin(i*2)+e);R('leg1',(f.y>4?.5:0));R('leg2',(f.y>4?-.4:0));ln=(w?.10*w:0)-(a?.10*sin(f.y*.05):0);break}
 case'rab':{const q=f.st=='nip';R('earA',.05*s-e*1.1);R('earB',-.04*s-e*1.1);R('head',.04*s+e*.3+(q&&t<8?-.2:0));R('armA',.12*s+(f.y>3?.5:0));R('armB',-.12*s-(f.y>3?.5:0));ln=f.y>3?-.06:0;break}}
 if(kick)ln+=.22*kick*sign(f.vx||1)*f.m*-1;return{h,ln,ox,oy}}
const PAR={panA:'wingA',panB:'wingB',earA:'head',earB:'head'};
function foe(f,sc=1){const V=f.n+'_'+(f.b?'B':'F'),{z,j}=EJ[V],E=ET[f.n]||{k:.155},q=pose(f),k=E.k*sc,jt=freeze>0&&f.st=='stag'?sin(frame*2.6)*6:0,pt=put(f.x+jt,f.z,f.y+q.oy,k),R=j.root,m=f.m,sx=1+f.sq*.8,sy=1-f.sq*.95;
 const base=p=>{let x=(p[0]-R[0])*sx+q.ox/k*.4,y=(p[1]-R[1])*sy;const r=rot([x,y],[0,0],q.ln*ss(0,-420,y));return pt(r[0]*m,-r[1])};
 for(const n of z){const a=q.h[n]||0,c=j[n],P1=PAR[n],pa=P1?q.h[P1]||0:0,pc=P1&&j[P1],bend=f.n=='sheep'&&n=='head'||n=='earA'||n=='earB'||n=='tongue';mesh(V+'_'+n,p=>{if(a)p=rot(p,c,bend?a*(.55+.8*ss(60,420,hypot(p[0]-c[0],p[1]-c[1]))):a);if(pa)p=rot(p,pc,pa);return base(p)})}}
const GA=[[154,240],[110,260],[75,275],[110,345],[131,215],[75,275]];
function giantDraw(sc=1){const g=G,i=g.fr;if(i<0)return;const T1=T['G'+i],A=GA[i],t=g.t,pop=i==0?E3.out(cl(t/4)):1,k=[0,.74,.98,1.1][g.pw]*sc*pop,sq=i==3?.16*exp(-(t-15)*.35)*cos((t-15)*1.1):i==1?.05*sin(t):0,j=freeze>0?sin(frame*2.5)*5:0,pt=put(g.x+j,g.z,g.y,1);mesh('G'+i,p=>{let x=(p[0]-40-A[0])*k*(1+sq),y=(p[1]-40-A[1])*k*(1-sq);x+=0;y+=sin(x*.022-t*.55)*8*ss(60,360,x);const r=rot([x,y],[0,0],g.rot);return pt(r[0]*g.m,82*max(.8,k)-r[1])})}
// ---------- 화면 ----------
const FL=48,qb=[];function vq(cs,k,t,sd,e,c,a){const uv=[[-1,-1],[1,-1],[-1,1],[1,1]];for(const i of[0,1,2,1,3,2])qb.push(cs[i][0],cs[i][1],uv[i][0],uv[i][1],c[0],c[1],c[2],a,k,t,sd,e)}
const BX=[[-1,-1],[1,-1],[-1,1],[1,1]];
function bq(x,y,z,w,h,an,k,t,sd,e,c,a){const q=proj(x,y,z),C=cos(an),s=sin(an),W2=w*q[2],H2=h*q[2];vq(BX.map(([u,v])=>[q[0]+u*W2*C-v*H2*s,q[1]-(u*W2*s+v*H2*C)]),k,t,sd,e,c,a)}
function gq(x,y,z,r,an,fp,k,t,sd,e,c,a){const C=cos(an),s=sin(an);vq(BX.map(([u,v])=>{v*=fp;return proj(x+(u*C-v*s)*r,y,z+(u*s+v*C)*r)}),k,t,sd,e,c,a)}
function lq(x,z,ax,az,L,w,t,c,a){vq(BX.map(([u,v])=>proj(x+ax*L*(u+1)/2-az*v*w,2,z+az*L*(u+1)/2+ax*v*w)),15,t,x,0,c,a)}
function lightAt(x,z,L){let s=0,sx=0,fr=0;for(const l of L){const d=hypot(x-l.x,z-l.z),w=l.w*max(0,1-d/l.r)**1.4;s+=w;sx+=w*cl((l.x-x)/70,-1,1);fr+=w*(l.z<z+25?1:.25)}return[s,s>0?sx/s:0,s>0?fr/s:1]}
const dsv=(pr,x,y=0,z=1)=>g.uniform4f(pr.u('ds'),x,y,z,0);
function render(){if(fdt>0){fluid(min(fdt,1.6));fdt=0}
 const tr=trauma*trauma,z=1+zoom,cx0=cam.x,cz0=cam.z;cam.zoom=z;const zk=zoom*2.4;cam.x=mix(cx0,zc[0],min(.6,zk));cam.z=mix(cz0,zc[1],min(.6,zk));cam.ox=tr*20*sin(frame*2.1)+kick[0]*.7;cam.oy=tr*15*sin(frame*2.7+1)+kick[1]*.7;
 const fk=.92+.08*sin(frame*.31)*sin(frame*.17),jp=freeze>0&&P.st=='hurt'?sin(frame*2.6)*5:0;mode='c';const R=rig(P.dir,P.pose,P.sp,P.x+jp,P.z,P.y),lz=DIR[P.dir].z.indexOf('lamp')<3?P.z+14:P.z-26,q0=proj(P.x,0,P.z),lx=P.x+(R.lampPos[0]-q0[0])/q0[2],lb=(P.st=='parry'&&P.t<13?.8:0)+(P.st=='cmd'?.9*exp(-P.t*.1):0);
 const Ls=[{x:lx,z:lz,r:430+lb*130,w:(1.25+lb)*fk*(.7+.3*P.hp/HP),c:[1.25,.80,.42]}];if(fl>.04)Ls.push({x:flp[0],z:flp[1],r:760,w:fl*.75,c:flc.map(v=>.2+v)});if(G&&G.fr>=0)Ls.push({x:G.x,z:G.z-50,r:380,w:1.1,c:[1.3,.22,.12]});for(const f of foes)if(f.st=='wind')Ls.push({x:f.x,z:f.z-20,r:190,w:.7*cl(f.t/ET[f.n].w),c:[1.2,.16,.1]});CAND.forEach((p,i)=>Ls.push({x:p.x,z:p.z-14,r:260,w:.85*(.9+.1*sin(frame*.23+i*2)),c:[1.2,.62,.28]}));Ls.length=min(8,Ls.length);
 // 그림자
 g.disable(g.DEPTH_TEST);g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE);bind(Fsh);g.useProgram(PG.p);dsv(PG,0);mode='s';const dirS=(x,zz)=>{const d=hypot(x-lx,zz-lz)||1,k=cl(d/260,.25,1.1);return[(x-lx)/d*k,(zz-lz)/d*k]};
 g.uniform4f(PG.u('col'),.55,0,0,1);for(const p of PROPS){if(hypot(p.x-lx,p.z-lz)>620)continue;shade=dirS(p.x,p.z);prop(p)}for(const f of foes)if(f.st!='grab'&&f.st!='spawn'&&f.st!='dead'){shade=dirS(f.x,f.z);foe(f)}if(Dm.vis){shade=dirS(Dm.x,Dm.z);foe(Dm)}
 shade=[.35*-sign(lx-P.x),.25];g.uniform4f(PG.u('col'),.4,0,0,1);rig(P.dir,P.pose,P.sp,P.x,P.z).draw();
 qb.length=0;for(const o of[P,...foes.filter(f=>f.st!='grab')])gq(o.x,0,o.z,(o==P?44:ET[o.n].sh)*(1-min(.5,((o.y||0)+(o.n=='owl'?26:0))/160)),0,1,0,0,0,0,[1,0,0],1.1);if(Dm.st!='follow'||Dm.vis)gq(Dm.x,0,Dm.z,Dm.st=='dive'?50+Dm.t*7:46,0,1,0,0,0,0,[1,0,0],Dm.st=='dive'?2.4:1.1);if(G){gq(G.sx,0,G.sz,110*cl(1-(G.t-14)/20),0,1,0,0,0,0,[1,0,0],2.6);if(G.fr>=0)gq(G.x,0,G.z,95,0,1,0,0,0,0,[1,0,0],1.6)}flushFx();
 // 캐릭터와 소품
 mode='c';bind(Fs);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);g.useProgram(PM.p);dsv(PM,0);const L4=(x,zz,o,mn=0)=>{const l=o||lightAt(x,zz,Ls);g.uniform4f(PM.u('lit'),cl(max(l[0],mn)/2),l[1]*.5+.5,cl(l[2])*.488+(o||mn>.1?.512:0),1)},tint=(c,a)=>g.uniform4f(PM.u('tint'),c[0],c[1],c[2],a);
 const list=[...PROPS.map(p=>[p.z,()=>{L4(p.x,p.z);tint([0,0,0],p.z<-350?.8:0);prop(p)}]),...foes.filter(f=>f.st!='grab').map(f=>[f.z,()=>{L4(f.x,f.z,0,.35);tint([1,.85,.7],f.flash*.85);dsv(PM,f.st=='spawn'?1.05-f.t/32:f.st=='dead'?f.t/34*1.1:0,f.seed);foe(f);dsv(PM,0)}]),...shots.map(s=>[s.z,()=>{L4(s.x,s.z,0,.7);tint([1,.3,.2],s.deco?0:.12);shotDraw(s)}]),[P.z,()=>{const sl=lightAt(P.x,P.z,Ls.slice(1));L4(0,0,[.92+min(sl[0]*.18,.3)+lb*.2,cl((lx-P.x)/30,-1,1),lz<P.z?1:.72]);tint(P.st=='dodge'?[.35,.6,1.]:[1,.9,.8],P.st=='dodge'&&P.t<14?.45:P.flash*.8);if(P.st=='dodge'&&on('ghost')&&P.t<11)dsv(PM,.42*sin(PI*P.t/11),7);R.draw();dsv(PM,0)}]];
 if(Dm.vis)list.push([Dm.z,()=>{L4(Dm.x,Dm.z,0,.55);tint([.5,.04,.03],Dm.st=='dive'?.6:.06);dsv(PM,Dm.st=='dive'?Dm.t/7:Dm.st=='out'?1-Dm.t/16:0,Dm.seed);foe(Dm,Dm.st=='dive'?1-.3*Dm.t/7:1);dsv(PM,0)}]);
 if(G&&G.fr>=0)list.push([G.z>P.z-80?max(G.z-8,P.z+3):G.z-8,()=>{L4(G.x,G.z,0,.9);tint([.9,.06,.03],.05);dsv(PM,G.fr==5?(G.t-42)/20:G.fr==0?.5-G.t/8:0,5);giantDraw();dsv(PM,0)}]);
 list.sort((a,b)=>b[0]-a[0]);for(const l of list)l[1]();
 // 조명
 g.disable(g.BLEND);bind(Fl,0);g.useProgram(PL.p);unit(PL,{tC:Fs.t[0],tD:Fs.t[1],tS:Fsh.t[0]});g.uniform4f(PL.u('cam'),cam.x,cam.z,cam.zoom,0);g.uniform2f(PL.u('off'),cam.ox,cam.oy);const a=new Float32Array(32),b=new Float32Array(24);Ls.forEach((l,i)=>{a.set([l.x,l.z,l.r,l.w],i*4);b.set(l.c,i*3)});g.uniform4fv(PL.u('L'),a);g.uniform3fv(PL.u('LC'),b);g.uniform1i(PL.u('nL'),Ls.length);g.uniform1f(PL.u('des'),des*.8);g.uniform1f(PL.u('imp'),imp>0?1:0);const rr0=RG[reg];g.uniform3f(PL.u('gA'),...rr0.a);g.uniform3f(PL.u('gB'),...rr0.b);g.uniform1f(PL.u('snow'),rr0.s);quad();
 // 빛
 g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE);bind(Fg);g.useProgram(PG.p);mode='g';for(const h of ghosts){const k=cl(h.t/30);g.uniform4f(PG.u('col'),h.c[0]*.75,h.c[1]*.75,h.c[2]*.75,1);dsv(PG,.18+k*.95,h.sd,.32*(1-k));rig(h.d,h.p,h.sp,h.x,h.z).draw()}mode='c';
 for(const f of foes)if(f.st=='spawn'||f.st=='dead'){g.uniform4f(PG.u('col'),VIO[0],VIO[1],VIO[2],1);dsv(PG,f.st=='spawn'?1.05-f.t/32:f.t/34*1.1,f.seed,0);foe(f)}if(Dm.vis&&(Dm.st=='dive'||Dm.st=='out')){g.uniform4f(PG.u('col'),1,.12,.05,1);dsv(PG,Dm.st=='dive'?Dm.t/7:1-Dm.t/16,Dm.seed,0);foe(Dm,Dm.st=='dive'?1-.3*Dm.t/7:1)}if(G&&(G.fr==5||G.fr==0)){g.uniform4f(PG.u('col'),1,.12,.05,1);dsv(PG,G.fr==5?(G.t-42)/20:.5-G.t/8,5,0);giantDraw()}dsv(PG,0);
 qb.length=0;const lp=R.lampPos;
 if(on('fx'))CAND.forEach((p,i)=>{bq(p.x,62,p.z,60,60,0,0,0,0,0,[1,.45,.14],.5*(.85+.15*sin(frame*.27+i)));const m=T.candle,k=p.s*.5,pt=put(p.x,p.z,0,k),s=proj(p.x,0,p.z)[2];for(const[a,b]of[[82,22],[132,101],[35,147]]){const q=pt((a-m.w/2)*m.k*p.m,(m.h-b)*m.k),h=17*s,w=11*s;vq(BX.map(([u,v])=>[q[0]+u*w,q[1]-v*h-4]),8,.05,i*7+a,0,EMB,.75)}});
 // 공격 예고
 for(const f of foes)if((f.st=='wind'||f.st=='act')&&ATK[f.n].line&&f.ax!=null){const t=f.st=='wind'?cl(f.t/ET[f.n].w):1;lq(f.sx,f.sz,f.ax,f.az,f.len0+30,ATK[f.n].line,t,RED,f.st=='act'?.9*(1-cl(f.t/ATK[f.n].dur)):.95)}
 for(const m of marks)gq(m.x,2,m.z,m.r,0,1,6,cl(m.t/m.l),m.id*30,0,RED,1);
 for(const f of foes)if(f.hpT>0&&f.st!='dead'&&f.st!='grab')gq(f.x,1,f.z,ET[f.n].sh+22,0,-1,13,cl(f.hp/ET[f.n].hp),0,40,[1,.25,.12],.8*cl(f.hpT/20));
 if(P.win>0)gq(P.x,3,P.z,92,0,-1,13,P.win/80,0,44,CYAN,1.6);else if(P.cd>0&&P.st!='dodge')gq(P.x,1,P.z,46,0,-1,13,1-P.cd/48,0,26,[.3,.5,.9],.4);
// if(G&&G.fr>=0&&G.fr<5){const y=[118,120,112,96,110][G.fr];bq(G.x+G.m*38,y+G.y,G.z,90,60,0,0,0,0,0,[1,.12,.04],.5)}
 for(const e of fx)if(e.g)fxDraw(e);flushFx();
 // 바닥에 깔린 빛은 캐릭터 뒤로 가린다
 g.blendFunc(g.ZERO,g.ONE_MINUS_SRC_ALPHA);vq([[0,H],[W,H],[0,0],[W,0]],17,0,0,0,[0,0,0],1);flushFx(Fs.t[0]);g.blendFunc(g.ONE,g.ONE);
 cord(R);{const s=q0[2],w=(74+lb*70)*fk*(1+fl*.2);vq(BX.map(([u,v])=>[lp[0]+u*w*s,lp[1]-v*w*s]),0,0,0,0,[1,.55,.2],.55+lb*.5)}
 for(const e of fx)if(!e.g&&e.k!=12)fxDraw(e);
 // 남은 체력: 왼쪽 위 램프 불
 for(let i=0;i<HP;i++){const x=48+i*34,y=52,on1=i<P.hp;if(on1||hudT>0&&i==P.hp){const k=on1?1:hudT/30*2;vq(BX.map(([u,v])=>[x+u*13,y-v*24]),8,.05,i*9,0,EMB,.95*k);vq(BX.map(([u,v])=>[x+u*26,y+8-v*26]),0,0,0,0,[1,.45,.12],.5*k)}else vq(BX.map(([u,v])=>[x+u*9,y+12-v*9]),0,0,0,0,[.35,.3,.35],.5)}
 flushFx();g.disable(g.BLEND);
 const blur=(src,F1,F2,bl)=>{g.useProgram(PB.p);g.uniform1f(PB.u('pre'),0);bind(F2,0);unit(PB,{t:src});g.uniform2f(PB.u('d'),bl/F1.w,0);quad();bind(F1,0);unit(PB,{t:F2.t[0]});g.uniform2f(PB.u('d'),0,bl/F1.h);quad()},dy=Df.r.t[0];
 bind(B1,0);g.useProgram(PB.p);unit(PB,{t:Fl.t[0],t2:Fg.t[0],t3:dy});g.uniform1f(PB.u('pre'),1);quad();blur(B1.t[0],B1,B1b,1);blur(B1.t[0],B1,B1b,1.6);blur(B1.t[0],B2,B2b,1.2);blur(B2.t[0],B2,B2b,2.2);
 bind(null,0);g.useProgram(PZ.p);unit(PZ,{tL:Fl.t[0],tG:Fg.t[0],b1:B1.t[0],b2:B2.t[0],dye:dy});let w4=[0,0,-999,0];if(wave){const q=proj(wave.x,40,wave.z);w4=[q[0],q[1],wave.t*30,wave.s*(1-wave.t/22)]}g.uniform4fv(PZ.u('wave'),w4);g.uniform1f(PZ.u('ca'),ca);const cc=proj(zc[0],60,zc[1]);g.uniform2f(PZ.u('cc'),cc[0]/W,cc[1]/H);g.uniform1f(PZ.u('hurt'),hurt*.6);g.uniform1f(PZ.u('bl'),1);quad();g.enable(g.BLEND);g.blendFunc(g.ONE,g.ONE_MINUS_SRC_ALPHA);for(const e of fx)if(e.k==12)fxDraw(e);flushFx();g.disable(g.BLEND);cam.x=cx0;cam.z=cz0}
// 주인공의 손목과 사역마를 잇는 붉은 끈. 명령하면 팽팽해지고 빛이 달린다
function cord(R){const h=R.hand,big=G&&G.fr>=0,t=big?proj(G.x+G.m*[70,90,70,95,60,60][G.fr],60+G.y,G.z):proj(Dm.x,(Dm.vis?62:6)+Dm.y,Dm.z);if(G&&G.t>44)return;const tight=G?1:0;Dm.cs=mix(Dm.cs??1,1-tight,.35);const sag=(34+6*sin(frame*.05))*Dm.cs,n=14,pu=G&&G.t<4?(G.t+9)/11:-1,vb=tight?sin(frame*1.9)*5*exp(-max(0,G.t)*.08):0,pt=i=>{const k=i/n;return[mix(h[0],t[0],k),mix(h[1],t[1],k)+sin(PI*k)*sag+sin(PI*3*k)*vb]};
 for(let i=0;i<n;i++){const A=pt(i),B=pt(i+1),dx=B[0]-A[0],dy=B[1]-A[1],l=hypot(dx,dy)||1,w=tight?7:5,nx=-dy/l*w,ny=dx/l*w,p=pu<0?-9:(pu*1.15*n-i);vq([[A[0]-nx,A[1]-ny],[B[0]-nx,B[1]-ny],[A[0]+nx,A[1]+ny],[B[0]+nx,B[1]+ny]],16,p>-3&&p<4?p:-9,0,0,RED,tight?1.5:.6)}
 if(pu>=0&&pu<1){const q=pt(pu*n);vq(BX.map(([u,v])=>[q[0]+u*44,q[1]-v*44]),0,0,0,0,[1,.3,.1],1.8)}}
function fxDraw(e){if(e.t<0)return;const k=cl(e.t/e.l);let al=e.a,w=e.w,c=e.c;
 if(e.k==0){al*=(1-k)**1.3;if(e.tw)al*=.4+.6*abs(sin(e.t*.23+e.sd));bq(e.x,e.y,e.z,w,w,0,0,k,e.sd,0,c,al)}
 else if(e.k==1){if(e.cool){const m=max(...c);c=c.map((v,i)=>mix(v,[1,.92,.7][i],max(0,.75-k*2.2))*(1-.45*k)+(i==0?.0:0));if(c[2]>.8)c=e.c}const A=proj(e.x,e.y,e.z),s=max(.6,1),B=proj(e.x-e.vx*1.5,e.y-e.vy*1.5,e.z-e.vz*1.5),dx=A[0]-B[0],dy=A[1]-B[1],l=max(hypot(dx,dy),3),ux=dx/l,uy=dy/l,h=e.h*(1-k*.6)*A[2]*1.7;vq(BX.map(([u,v])=>{const r=u>0?h:-l;return[A[0]+ux*r-uy*v*h,A[1]+uy*r+ux*v*h]}),1,k,0,0,c,al*(1-k*k)*(freeze?1.2:1))}
 else if(e.k==2)gq(e.x,e.y,e.z,w*E3.out(k)+10,0,1,2,k,e.sd,e.e,c,al*(1-k)**1.5);
 else if(e.k==3)gq(e.x,e.y,e.z,w*(.86+.16*E3.out(k)),e.ang,e.fp,3,k,e.sd,e.e,c,al);
 else if(e.k==5){const q=k<.15?E3.out(k/.15):1-.4*k;bq(e.x,e.y,e.z,w*q,w*q,0,5,k,e.sd,0,c,al*(1-k)**1.8)}
 else if(e.k==9||e.k==10)gq(e.x,e.y,e.z,w,0,1,e.k,k,e.sd,0,c,al);
 else if(e.k==11)bq(e.x,e.y,e.z,w*(.8+.35*E3.out(k)),w*(.8+.35*E3.out(k)),e.ra,11,k,e.sd,0,c,al);
 else if(e.k==12){const q=k<.12?mix(1.7,1,E3.out(k/.12)):1;bq(e.x,e.y,e.z,w*q,w*q*.25,0,12,k,0,e.e,c,al*(1-cl((k-.6)/.4)))}
 else if(e.k==14)bq(e.x,e.y,e.z,w,e.h,0,14,k,e.sd,0,c,al)}
function flushFx(t=T.words.t){if(!qb.length)return;g.useProgram(PF.p);unit(PF,{tx:t});g.uniform1f(PF.u('time'),frame);g.bindVertexArray(vao[2]);g.bindBuffer(g.ARRAY_BUFFER,buf[2]);g.bufferData(g.ARRAY_BUFFER,new Float32Array(qb),g.STREAM_DRAW);g.drawArrays(g.TRIANGLES,0,qb.length/12);qb.length=0}
function shotDraw(s){const m=T[s.k],A=proj(s.x,s.y,s.z),k=(s.deco?s.s*(1-cl((s.t-s.l+20)/20)):s.k=='needle'?.62:s.k=='blob'?.75:.6)*A[2],B=proj(s.x+s.vx,s.y,s.z+s.vz),an=s.deco?sin(s.t*.1+s.sd)*1.2+s.sd:s.lob?s.t*.2:atan2(B[1]-A[1],B[0]-A[0])+(s.sway?.35*sin(s.t*.12+s.sd):0);mesh(s.k,q=>{const r=rot([(q[0]-m.w/2)*k,(q[1]-m.h/2)*k],[0,0],an);return[A[0]+r[0],A[1]+r[1]]})}
function prop(p){const m=T[p.k],w=m.w*m.k,h=m.h*m.k,k=p.s*.5,pt=put(p.x,p.z,0,k),sw=p.k=='grass'||p.k=='thistle'?sin(frame*.03+p.x)*.05+cl((p.x-P.x)/60,-1,1)*exp(-hypot(p.x-P.x,p.z-P.z)/40)*.4:0;mesh(p.k,q=>{const u=h-q[1];return pt((q[0]-w/2)*p.m+u*sw,u)})}
// ---------- 조작 ----------
const stick={x:0,z:0};addEventListener('keydown',e=>{const k=e.code;if(/^(Key[WASDJK]|Arrow\w+|Space)$/.test(k)){if(e.target.tagName!='INPUT'||k!='Space')e.preventDefault();if(e.repeat)return;wake();held[k]=1;if(k=='KeyJ')act('p');if(k=='KeyK'||k=='Space')act('d')}});addEventListener('keyup',e=>{held[e.code]=0});addEventListener('blur',()=>{for(const k in held)held[k]=0});
for(const[b,k]of[[pb,'p'],[db,'d']]){b.addEventListener('pointerdown',e=>{e.preventDefault();wake();act(k)});b.addEventListener('click',e=>{if(e.detail==0){wake();act(k)}})}
const mv=e=>{const r=pad.getBoundingClientRect();let x=(e.clientX-r.left-r.width/2)/(r.width*.36),y=(e.clientY-r.top-r.height/2)/(r.height*.36),n=max(1,hypot(x,y));stick.x=x/n;stick.z=-y/n;nub.style.transform=`translate(${stick.x*36}px,${-stick.z*36}px)`};pad.onpointerdown=e=>{wake();pad.setPointerCapture(e.pointerId);mv(e)};pad.onpointermove=e=>{if(pad.hasPointerCapture(e.pointerId))mv(e)};pad.onpointerup=pad.onpointercancel=()=>{stick.x=stick.z=0;nub.style.transform=''};
for(const k in O){const l=document.createElement('label'),i=document.createElement('input');i.type='checkbox';i.checked=!!O[k][1];i.onchange=()=>O[k][1]=+i.checked;O[k].i=i;l.append(i,O[k][0]);tg.append(l)}
if(matchMedia('(prefers-reduced-motion: reduce)').matches)for(const[k,v]of[['shake',0],['zoom',0],['wave',0],['soft',1]]){O[k][1]=v;O[k].i.checked=!!v}
for(const[i,r]of RG.entries()){const b=document.createElement('button');b.textContent=(i+1)+'지역 '+r.n;b.onclick=()=>region(i);rg.append(b)}region(0);all.onclick=()=>{const off=all.textContent.includes('끄기');for(const k in O)if(!'soft snd txt'.split(' ').includes(k)){O[k][1]=off?0:1;O[k].i.checked=!off}all.textContent=off?'효과 모두 켜기':'효과 모두 끄기'};au.onclick=()=>{auto=auto?0:1;au.textContent=auto?'직접 조작':'자동 시연'};
window.shot=()=>{const c=window._c||(window._c=Object.assign(document.createElement('canvas'),{width:W,height:H}));c.getContext('2d').drawImage(gl,0,0);return c.toDataURL('image/jpeg',.92)};
window.ready=load(IMG).then(()=>{render();if(window.MANUAL)return;let last=performance.now(),acc=0,sl=0;const loop=t=>{if(!lite){sl=t-last>24?sl+1:max(0,sl-.5);if(sl>90)lite=1}acc=min(acc+t-last,70);last=t;let k=0;while(acc>=16.6){tick();acc-=16.667;k=1}if(k)render();requestAnimationFrame(loop)};requestAnimationFrame(loop)});
