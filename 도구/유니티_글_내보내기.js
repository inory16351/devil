// 화면에 나오는 글을 웹 시험판에서 읽어 유니티가 쓰는 자료 하나로 모은다. 글은 웹 쪽에서만 고친다
const fs=require('fs'),P=__dirname,R=f=>fs.readFileSync(P+'/'+f,'utf8'),A=require('./전투_시험/강화.js'),TRIG=require('./발동_조건.js'),TALK=require('./화술.js'),RUN=require('./던전_선택.js'),NEW=require('./새_악마.js');
const H=R('화면_시험/틀.html'),M=R('화면_시험/정신력.js'),T=R('../악마_설득_시험.html');
const cut=(s,a,b)=>{const i=s.indexOf(a);if(i<0)throw Error(a);return s.slice(i+a.length,s.indexOf(b,i))},ev=s=>eval('('+s+')');
const DM=ev(cut(H,',DM=',';\nconst DN=')),RG=ev(cut(H,'const RG=',';\n')),SAY=JSON.parse(R('화면_시험/악마_말.json')),SIT=JSON.parse(R('설득_시험/상황_설명.json'));
const Q=JSON.parse(cut(T,'const D=',',IM=')),K=n=>ev(cut(M,`const ${n}=`,';\n')),GROW=K('GROW'),CALLS=K('CALLS'),pct=[1,2,3];
A.DEMONS.push(...NEW.DEMONS);Object.assign(DM,NEW.DM);Object.assign(TALK.taste,NEW.TASTE);Object.assign(GROW,NEW.GROW);Object.assign(CALLS,NEW.CALLS); // 새 악마 다섯은 유니티판에만 있다
const kv=o=>Object.keys(o).map(k=>({k,t:o[k]})),out={demons:A.DEMONS.map((d,i)=>{const m=DM[d.n],q=NEW.TALK[d.n]||Q.find(x=>x.n==d.n),trig=NEW.TALK[d.n]?NEW.trig:TRIG,n0=A.NODES.map((_,k)=>k);
 return{n:d.n,color:m.c,branch:[m.nx,m.ny],need:m.nq,quest:m.nq.map(m.q),prep:m.prep,weak:TALK.taste[d.n][0],tough:TALK.taste[d.n][1],hint:m.hint,name:[0,1].flatMap(b=>n0.map(k=>A.nodeName(i,k,b))),text:[0,1].flatMap(b=>n0.flatMap(k=>pct.map(r=>A.nodeText(i,k,r,b)+trig(d.n,k,r)))),
  branchText:d.br.map(b=>b.d(1)),say:(NEW.SAY[d.n]||SAY[d.n].flat()),grow:GROW[d.n],call:CALLS[d.n],fin:q.fin,out:q.out,over:q.over,odd:q.odd,best:q.best,mid:q.mid,bad:q.bad,
  ask:NEW.TALK[d.n]?NEW.ask(d.n):[...q.q,...q.x].map(x=>({s:x.s||'',t:x.t,o:x.o.map(o=>({t:o[0],k:TALK.kind(o[1],o[0]),v:o[2],pm:o[3]||'',cl:o[4]||'',st:TALK.stats(TALK.kind(o[1],o[0]),o[0])}))}))}}),
 nodes:A.NODES.map(n=>n.n),regions:RG.map(r=>r[0]),rules:[1,2,3,4,5,6,7,8,9,10,11].map(d=>A.depthStat(d).rules.slice(-3).join('\n')||'아직 특별한 규칙이 없다'),
 skills:Object.keys(A.HERO).map(k=>({k,n:A.HERO[k].map(x=>x[0]),t:A.HERO[k].map(x=>x[1]+'.')})),
 trains:Object.keys(A.TRAIN).filter(k=>k!='설득').map(k=>({k,n:[A.TRAIN[k].n],t:Array.from({length:A.TRAIN[k].max+1},(_,v)=>A.TRAIN[k].t(A.heroStat({[k]:v})))})).concat(TALK.trains),
 sit:kv(SIT.상황),promise:kv(SIT.약속),demonHint:K('DHINT'),heroHint:K('HHINT'),look:K('LOOK'),rest:K('REST'),lean:RUN.lean,events:RUN.events};
// 유니티판은 방 대신 넓은 싸움터를 쓴다. 웹 시험판과 같이 쓰는 글이라 내보낼 때 바꾼다
for(const d of out.demons)d.text=d.text.map(t=>t.replace(/이 방에서/g,'이 싸움터에서').replace(/방 전체/g,'싸움터 전체').replace(/방 안의/g,'싸움터 안의'));
for(const k of out.skills)k.t=k.t.map(t=>t.replace('방 안의','싸움터 안의'));
// 유니티의 JsonUtility는 배열 안의 배열을 읽지 못한다
(function chk(o){if(Array.isArray(o)){o.forEach(x=>{if(Array.isArray(x))throw Error('배열 안의 배열')});o.forEach(chk)}else if(o&&typeof o=='object')Object.values(o).forEach(chk);else if(o===undefined||typeof o=='string'&&/undefined|NaN/.test(o))throw Error('빈 글 '+o)})(out);
fs.writeFileSync(P+'/../유니티/Assets/Resources/Hub/text.json',JSON.stringify(out,null,1));console.log('글',JSON.stringify(out).length);
