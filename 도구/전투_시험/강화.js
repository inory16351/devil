// 악마 강화 노드. 연 노드 수와 고른 갈래에 따라 공격이 어떻게 달라지는지 계산한다.
// 전투 시험판과 은신처의 계약 제단이 같은 파일을 쓴다. 화면이나 게임 상태는 건드리지 않는다.
const NODES=[
 {n:'공격력 +25%',k:'dmg',v:.25},{n:'범위 +20%',k:'area',v:.20},{n:'첫 번째 핵심',core:1},
 {n:'공격력 +25%',k:'dmg',v:.25},{n:'속도 +15%',k:'rate',v:.15},{n:'범위 +20%',k:'area',v:.20},{n:'두 번째 핵심',core:2}];
// T=평소 공격 간격(초) d=피해 r=범위 p=확률 공격이 터질 확률 pd=확률 공격의 피해
const DEMONS=[
 {n:'허기',T:2.6,d:1.9,r:95,p:.12,pd:3,auto:'깨물기',autoD:'가까운 적의 발밑에서 턱이 솟아 문다',proc:'통째로 삼키기',procD:'깨물 때 확률로 두 배 큰 입이 한 번 더 문다',par:'먹어 치우기',
  br:[{n:'포식',d:b=>`이 방에서 적을 처치할 때마다 범위가 ${8*b}% 늘어난다`},{n:'굶주림',d:b=>`처치하지 못한 1초마다 공격 간격이 ${4*b}% 짧아진다`}]},
 {n:'탐욕',T:2.2,d:.6,r:80,n0:3,p:.10,pd:1.6,auto:'금화 쏘기',autoD:'금화를 날린다. 맞힌 금화는 바닥에 남는다',proc:'횡재',procD:'금화가 맞을 때 확률로 금화 더미가 터진다',par:'빚 거두기',
  br:[{n:'축재',d:b=>`바닥에 남은 금화 하나마다 피해가 ${5*b}% 늘어난다`},{n:'도박',d:b=>`바닥의 금화를 하나 쓰고 피해를 다시 뽑는다. ${b>1?'0.5배에서 5배':'0.5배에서 3배'} 사이다`}]},
 {n:'게으름',T:4.0,d:1,r:120,p:.15,pd:2,auto:'촛농 웅덩이',autoD:'적의 발밑에 촛농이 떨어져 발을 붙잡는다',proc:'굳기',procD:'촛농을 밟은 적이 1초마다 확률로 굳었다가 깨진다',par:'굳혀 깨기',
  br:[{n:'늦잠',d:b=>`가만히 서 있던 1초마다 다음 웅덩이가 ${10*b}% 넓어진다`},{n:'심지',d:b=>`촛농에 불이 붙어 지속 피해가 ${100*b}% 늘어난다`}]},
 {n:'원한',T:1.9,d:1.2,r:80,p:.25,pd:1.2,auto:'못 박기',autoD:'적에게 못을 내리꽂는다. 못은 다섯 개까지 쌓인다',proc:'되갚기',procD:'적이 공격을 시작하면 확률로 못이 먼저 박힌다',par:'못 터뜨리기',
  br:[{n:'앙갚음',d:b=>`주인공이 맞으면 때린 적에게 못이 ${2*b}개 박힌다`},{n:'저주',d:b=>`못 박힌 적이 죽으면 못이 가까운 적 ${b}명에게 옮겨 간다`}]},
 {n:'외로움',T:3.2,d:.7,r:210,n0:1,p:.12,pd:1.1,auto:'인형 보내기',autoD:'인형이 달려가 매달린 채 세 번 때린다',proc:'실 조이기',procD:'인형이 매달릴 때 확률로 주변 적을 한데 끌어모은다',par:'인형 떼',
  br:[{n:'친구들',d:b=>`인형이 ${b}개 늘어난다`},{n:'단짝',d:b=>`인형 하나가 크게 자란다. 피해가 ${80*b}% 늘어난다`}]}];
// n=연 노드 수(0~7) br=고른 갈래(0, 1) c=전투 상황. kills 이 방 처치 수, lull 처치 없이 지난 초, coins 바닥의 금화, still 서 있던 초
function demonStat(i,n,br,c={}){
 const D=DEMONS[i],s={dmg:1,area:1,rate:1};let core=0;
 for(const q of NODES.slice(0,n))q.core?core=q.core:s[q.k]+=q.v;
 const {kills=0,lull=0,coins=0,still=0}=c,is=(d,b)=>core&&i==d&&br==b;
 let area=s.area,dmg=s.dmg,T=D.T/s.rate,num=D.n0||1,dot=1,big=1;
 if(is(0,0))area*=1+Math.min(.6,.08*core*kills);
 if(is(0,1))T*=1-Math.min(.5,.04*core*lull);
 if(is(1,0))dmg*=1+.05*core*coins;
 if(is(2,0))area*=1+Math.min(.8,.10*core*still);
 if(is(2,1))dot=1+core;
 if(is(4,0))num+=core;
 if(is(4,1)){big=1+.35*core;dmg*=1+.8*core}
 if(i==1)num+=core;
 return{core,tier:core,dmg,area,T,num,dot,big,d:D.d*dmg,r:D.r*area,p:Math.min(.6,D.p*[1,1.7,2.5][core]),pd:D.pd*dmg,
  gamble:is(1,1)?core:0,revenge:is(3,0)?2*core:0,curse:is(3,1)?core:0,parry:[0,1.6,3.2,4,5].map(v=>v*dmg),show:core>1}}
if(typeof module!='undefined')module.exports={NODES,DEMONS,demonStat};
