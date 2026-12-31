// node 강화_점검.js : 노드를 열수록 강해지는지, 갈래가 핵심 노드 뒤에만 켜지는지 확인한다
const{NODES,DEMONS,demonStat,HERO,TRAIN,newHero,moveHero,heroStat,MIND,demonMind,heroMind,bond,erode,heroCost,trainCost,nodeText,demonCost,depthOf,depthStat,STAGES,RANK}=require('./강화.js'),A=require('assert');
const pow=s=>s.d*s.num*s.area*s.dot/s.T*(1+s.p);
for(let i=0;i<5;i++)for(const b of[0,1]){let p=0;for(let n=0;n<=NODES.length;n++){const s=demonStat(i,n,b),v=pow(s);A(v>=p-1e-9,`${DEMONS[i].n} ${n}`);p=v;A.equal(s.core,n>=7?2:n>=3?1:0);A.equal(s.show,n>=7);A.equal(s.both,+(n>=10));A.equal(s.every>0,n>=8);A.equal(s.calls,n>=10?2:3)}
 A.equal(DEMONS[i].br.length,2);DEMONS[i].br.forEach(q=>A(q.d(1)!=q.d(2)))}
const e=(i,b,c)=>[2,3,7].map(n=>[demonStat(i,n,b),demonStat(i,n,b,c)]);
for(const[i,b,c,k]of[[0,0,{kills:3},'area'],[0,1,{lull:8},'T'],[1,0,{coins:6},'dmg'],[2,0,{still:4},'area']]){const[x,y,z]=e(i,b,c);A.equal(x[0][k],x[1][k]);A.notEqual(y[0][k],y[1][k]);A(Math.abs(z[1][k]/z[0][k]-1)>Math.abs(y[1][k]/y[0][k]-1));
 A.equal(demonStat(i,7,1-b,c)[k],demonStat(i,7,1-b)[k]);A.notEqual(demonStat(i,10,1-b,c)[k],demonStat(i,10,1-b)[k])}
A.equal(demonStat(3,2,0).revenge,0);A.equal(demonStat(3,3,0).revenge,2);A.equal(demonStat(3,7,1).curse,2);A.equal(demonStat(3,10,1).revenge,2);A(demonStat(0,7,1,{lull:999}).T>=DEMONS[0].T/1.15*.5-1e-9);
// 노드 단계: 올릴수록 약해지는 값이 없고, 단계마다 설명이 나온다
for(let i=0;i<5;i++)for(const k of[0,1,3,4,5,7,8]){let p=0;for(let r=0;r<=RANK;r++){const R=NODES.map(()=>1);R[k]=r;const s=demonStat(i,R,0);A(pow(s)>=p-1e-9,`${DEMONS[i].n} ${k} ${r}`);p=pow(s)}A(nodeText(i,k,1)!=nodeText(i,k,3),`${DEMONS[i].n} ${k} 설명`);A(!/undefined|NaN/.test([1,2,3].map(r=>nodeText(i,k,r)).join()))}
for(const[k,q]of NODES.entries())if(!q.core)A(demonCost(k,0)<demonCost(k,1)&&demonCost(k,1)<demonCost(k,2));
A(NODES.every(q=>q.mind>=3));A(demonMind(0,[1])<demonMind(0,[2]));A.equal(erode(0,9),-0);for(let c=1;c<300;c++){A(erode(9,c+1)>=erode(9,c)&&bond(c)<2);A(erode(99,c)<=MIND.cap)}A.deepEqual(demonStat(0,[1,1,1,0,0,0,0],0),demonStat(0,[1,1,1],0));
// 주인공: 기술이나 수련을 하나 올릴 때마다 무엇이든 하나는 달라지고 의지력이 오른다
const step=(k,n,cost)=>{for(let j=0;j<n;j++){const a={...newHero(),[k]:j},b={...a,[k]:j+1};A.notDeepEqual(heroStat(a),heroStat(b),`${k} ${j+1}`);A(heroMind(b)>=heroMind(a)+2);A(cost(j)>0&&(!j||cost(j)>cost(j-1)))}};
for(const k in HERO)step(k,HERO[k].length,heroCost);for(const k in TRAIN){step(k,TRAIN[k].max,j=>trainCost(k,j));A.equal(TRAIN[k].cost.length,TRAIN[k].max)}
// 예전 저장을 옮겨도 이미 연 능력이 줄지 않는다
{const m=heroStat(moveHero({의지:8,회피:8,패링:8}));A(m.hp>=7&&m.safe>=19&&m.cd<=40&&m.dash==2&&m.guard>=15&&m.gap<=28&&m.perfect>=8&&m.last&&m.still&&m.relight);A.deepEqual(moveHero({의지:0,회피:0,패링:0}),newHero());const w=newHero();A.equal(moveHero(w),w)}
// 던전: 깊어질수록 적이 단단하고 보상이 많다
A.equal(depthOf(3,STAGES),11);for(let d=2;d<=11;d++){const a=depthStat(d-1),b=depthStat(d);A(b.hp>a.hp&&b.soul>a.soul&&b.rules.length>=a.rules.length)}
console.log('강화 노드 점검 통과');
for(let i=0;i<5;i++)console.log(DEMONS[i].n,[0,3,7,10].map(n=>{const s=demonStat(i,n,0);return`${n}칸 ${s.T.toFixed(1)}초 ×${s.dmg.toFixed(2)} r${s.r.toFixed(0)} ${(s.p*100).toFixed(0)}%`}).join(' | '));
