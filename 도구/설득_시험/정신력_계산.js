// 투자 방식마다 악마가 먼저 말을 거는 날이 얼마나 되는지, 언제 몸을 빼앗기는지 계산한다. node 정신력_계산.js
const R=require('../전투_시험/강화.js'),Z=R.NODES.map(()=>0),M=R.MIND;
const rr=n=>Math.floor(Math.random()*n),CELL=[-6,1,5],grab=e=>e>=100?4:e>=75?3:e>=50?2:0,cl=v=>Math.max(0,Math.min(100,v));
const cells=(g,a)=>Math.max(2,Math.min(20-Math.max(2,grab(g.er)),10+CELL[a]+Math.min(3,g.w.의지>>1)+g.w.설득-Math.floor(g.su/25)));
// t: 0 아무 말, 1 약점에 맞는 말. 결과는 [효과, 종류]
const pick=t=>t?[2,Math.random()<.3?'기만':'설득']:[[2,'설득'],[2,'기만'],[1,'설득'],[1,'기만'],[1,'약속'],[1,'설득'],[0,'설득'],[0,'기만']][rr(8)];
const dm=g=>R.demonMind(0,g.n,g.cut+g.tame),hm=g=>R.heroMind(g.w);
function caught(g){if(g.su<100)return;g.er=cl(g.er+25);g.su=0;g.cut-=g.lie;g.lie=g.tame=0}
function talk(g,t,own){let won=0;for(let i=0;i<3;i++){const[a,k]=pick(t),lie=k=='기만',G=grab(g.er),c=cells(g,a),r=rr(20);
 if(G&&r>=20-G){g.er=cl(g.er+10);g.cut-=M.gain;break}if(!G&&r==19){g.er=cl(g.er+5);g.cut-=M.gain;if(lie)g.su+=10;break}
 if(r<c){won++;const x=r?1:2,v=Math.min(M.cut[k]*x,dm(g));g.cut+=v;if(lie){g.lie+=v;g.su+=5}if(!own)g.er=cl(g.er-(lie?6:k=='약속'?5:4)*x);else if(dm(g)<=hm(g))break}
 else{g.er=cl(g.er+(own?M.fail:M.lose)+(a?0:3));g.cut-=M.gain;if(lie)g.su+=10}caught(g);if(g.er>=100)break}if(!own&&won==3)g.er=cl(g.er-3);caught(g)}
function last(g,t){let got=0;for(let i=0;i<3;i++){const[a]=pick(t),r=rr(20);if(r>=16)return false;if(r<cells(g,a))got+=r?1:2;if(got>=2)return true}return false}
function sim(pol,t,N=60){const g={n:[...Z],w:R.newHero(),soul:100,er:0,su:0,cd:1,cut:0,lie:0,tame:0};let own=0,above=false,on=0;
 const over=()=>{if(g.er<100)return false;if(g.used||!last(g,t))return true;g.used=1;g.er=80;return false};
 const look=fresh=>{const u=dm(g)>hm(g);if(u&&(!above||fresh&&Math.random()<R.callP(dm(g)-hm(g)))){own++;g.first=g.first||g.day;on=g.day;talk(g,t,true);above=dm(g)>hm(g);return over()}above=u;return false};
 for(let d=1;d<=N;d++){g.day=d;if(d>1&&look(1))return[d,own,g.first];const dep=Math.min(11,1+Math.floor((d-1)/2));g.soul+=R.depthStat(dep).soul;
  for(let k=0;k<30;k++){const w=pol(d,k);let q,go;
   if(w=='악마'){const day=[0,0,3,0,0,0,9,0,0,16],op=i=>i==0||i==1&&g.n[0]||i==2&&g.n[1]||i>2&&i<6&&g.n[2]||i==6&&!!g.n[3]+!!g.n[4]+!!g.n[5]>=2||(i==7||i==8)&&g.n[6]||i==9&&g.n[7]&&g.n[8];
    const c=Z.map((_,i)=>i).filter(i=>op(i)&&g.n[i]<(R.NODES[i].core?1:3)&&d>=day[i]).sort((a,b)=>!!R.NODES[b].core-!!R.NODES[a].core||R.demonCost(a,g.n[a])-R.demonCost(b,g.n[b]))[0];if(c==null)break;q=R.demonCost(c,g.n[c]);go=()=>g.n[c]++}
   else{const cost=k=>R.TRAIN[k]?R.trainCost(k,g.w[k]):R.heroCost(g.w[k]),c=(w=='고루'?[...Object.keys(R.TRAIN),...Object.keys(R.HERO)]:w).filter(k=>g.w[k]<(R.TRAIN[k]?R.TRAIN[k].max:R.HERO[k].length)).sort((a,b)=>cost(a)-cost(b))[0];if(!c)break;q=cost(c);go=()=>g.w[c]++}
   if(g.soul<q)break;g.soul-=q;go();if(look())return[d,own,g.first]}
  if(d%3==0){talk(g,t,false);if(over())return[d,own,g.first]}
  const gap=dm(g)-hm(g),raw=gap+g.lie+g.tame;if(g.cd<=5&&gap<=0)g.tame=Math.min(M.tameMax,g.tame+M.tame);
  const e0=g.er;g.er=cl(g.er+R.erode(gap,g.cd,R.heroStat(g.w).ease));if(gap<=0&&raw>0)g.su=cl(g.su+Math.min(8,Math.ceil(raw/2)));g.su=cl(g.su+(rr(3)?-5:5));if(g.su>=100)g.er=Math.max(0,e0);caught(g);if(g.cut>0)g.cut=Math.max(0,g.cut-M.back);g.lie=Math.min(g.lie,Math.max(0,g.cut));g.cd++;if(over())return[d,own,g.first]}
 return[99,own,g.first]}
const W=['기력','의지'],P=[['모두 악마',()=>'악마'],['악마와 의지 번갈아',(d,k)=>(d+k)%2?W:'악마'],['악마와 고루 번갈아',(d,k)=>(d+k)%2?'고루':'악마'],['악마 1, 고루 2',(d,k)=>(d+k)%3?'고루':'악마'],['악마, 의지, 고루',(d,k)=>['악마',W,'고루'][(d+k)%3]],['모두 주인공',()=>'고루']];
const med=a=>a.sort((x,y)=>x-y)[a.length>>1];
for(const[n,p]of P)for(const t of[0,1]){const L=Array.from({length:600},()=>sim(p,t)),d=med(L.map(x=>x[0]));console.log(n,'|',t?'약점':'아무 말','| 빼앗기는 날',d==99?'60일 넘음':d,'| 60일 생존',Math.round(L.filter(x=>x[0]==99).length/6)+'%','| 악마가 먼저 건 대화',med(L.map(x=>x[1])),'번, 첫날',med(L.map(x=>x[2]||99)))}
