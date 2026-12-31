// node 강화_점검.js : 노드를 열수록 강해지는지, 갈래가 핵심 노드 뒤에만 켜지는지 확인한다
const{NODES,DEMONS,demonStat}=require('./강화.js'),A=require('assert');
for(let i=0;i<5;i++)for(const b of[0,1]){let p=0;for(let n=0;n<=NODES.length;n++){const s=demonStat(i,n,b),v=s.d*s.num*s.area*s.dot/s.T*(1+s.p);A(v>p||n==3,`${DEMONS[i].n} ${n}`);A(v>=p);p=v;A.equal(s.core,n>=7?2:n>=3?1:0);A.equal(s.show,n==7)}
 A.equal(DEMONS[i].br.length,2);DEMONS[i].br.forEach(q=>A(q.d(1)!=q.d(2)))}
const e=(i,b,c)=>[2,3,7].map(n=>[demonStat(i,n,b),demonStat(i,n,b,c)]);
for(const[i,b,c,k]of[[0,0,{kills:3},'area'],[0,1,{lull:8},'T'],[1,0,{coins:6},'dmg'],[2,0,{still:4},'area']]){const[x,y,z]=e(i,b,c);A.equal(x[0][k],x[1][k]);A.notEqual(y[0][k],y[1][k]);A(Math.abs(z[1][k]/z[0][k]-1)>Math.abs(y[1][k]/y[0][k]-1))}
A.equal(demonStat(3,2,0).revenge,0);A.equal(demonStat(3,3,0).revenge,2);A.equal(demonStat(3,7,1).curse,2);A(demonStat(0,7,1,{lull:999}).T>=DEMONS[0].T/1.15*.5-1e-9);
console.log('강화 노드 점검 통과');
for(let i=0;i<5;i++)console.log(DEMONS[i].n,[0,2,3,5,7].map(n=>{const s=demonStat(i,n,0);return`${n}칸 ${s.T.toFixed(1)}초 ×${s.dmg.toFixed(2)} r${s.r.toFixed(0)} ${(s.p*100).toFixed(0)}%`}).join(' | '));
