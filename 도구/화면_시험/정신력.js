// ---------- 정신력을 암시하는 말 ----------
// 정신력은 이름도 수치도 화면에 내보내지 않는다. 노드를 열거나 수련했을 때, 그리고 은신처에서 문장으로만 느끼게 한다
const lvl=g=>g>0?3:g>-4?2:g>-10?1:0;
const GROW={허기:['이빨 부딪히는 소리가 커졌다.','삼키는 소리가 방 안을 울린다.'],탐욕:['동전 세는 소리가 빨라졌다.','발톱이 장부를 긁는 소리가 멈추지 않는다.'],게으름:['촛농이 돌판 가장자리까지 번졌다.','하품 한 번에 촛불이 모두 눕는다.'],원한:['못 끝이 한꺼번에 이쪽을 향했다.','말뚝이 갈라지며 낮은 웃음이 샌다.'],외로움:['인형들이 동시에 고개를 돌렸다.','실 끝이 어느새 내 손목에 닿아 있다.']};
const DHINT=['악마가 강해졌다. 아직은 내 눈을 똑바로 보지 못한다.','악마가 강해졌다. 속삭임이 전보다 또렷하게 들린다.','악마가 강해졌다. 이제 내 눈을 피하지 않는다. 사슬이 팽팽하다.','악마의 목소리인지 내 생각인지 분간이 안 된다.'];
const HHINT=['악마의 속삭임에도 흔들리지 않을 것 같은 강한 결의가 느껴진다.','마음이 단단해졌다. 속삭임이 한 걸음 물러난다.','손 떨림이 멎었다. 이제 악마와 눈을 마주칠 수 있다.','숨이 조금 고르게 돌아온다. 그래도 악마의 목소리가 더 크다.'];
const LOOK=['사슬이 조용하다. 악마가 먼저 눈을 돌린다.','악마가 이따금 이쪽을 살핀다.','악마가 사슬을 당겨 보며 틈을 재고 있다.','악마가 나를 내려다본다. 눈을 돌려도 시선이 느껴진다.'];
const REST=['눈을 감아도 고요하다. 내 마음은 내 것이다.','멀리서 속삭임이 들리지만 무슨 말인지는 알 수 없다.','베개 밑에서 속삭임이 들린다. 귀를 막으면 견딜 만하다.','눈을 감으면 악마의 생각이 먼저 떠오른다.'];
const dgap=(g=G)=>demonMind(di(g.dm),g.n,(g.cut||0)+g.tame)-heroMind(g.w,g.med);
const grew=k=>`${DHINT[lvl(dgap())]} ${GROW[G.dm][NODES[k].mind>5?1:0]}`,steady=()=>HHINT[lvl(dgap())];
// 노드를 고르면 열기 전에 미리 느끼는 낌새
const omen=k=>{const a=dgap(),b=dgap(what(g=>{g.n[k]++}));return a<=0&&b>0?'여기서 더 키우면 악마가 가만히 있지 않을 것 같다.':NODES[k].mind>5?'이 매듭을 풀면 악마가 전과 달라질 것 같다.':''};
// 악마의 정신력이 더 높아진 순간에는 반드시, 그 뒤로는 하루가 지날 때마다 차이에 따른 확률로 악마가 먼저 말을 건다. 확률은 귀환할 때 한 번만 굴려 저장한다
const HUBS=['집','제단','명상','공방','기억','침실','출발','식탁','악마'];
function rebel(){if(!G||G.dead||G.dive||G.er>=100)return false;const u=dgap()>0;if(!u){G.up=G.call=0;return false}return !G.up||!!G.call}
const CALLS={허기:'"있잖아. 너 이제 나보다 약하지?"',탐욕:'"고객님. 거래 조건을 다시 정할 때가 되었습니다."',게으름:'"야... 이리 와 봐... 할 말 있어..."',원한:'"이쪽을 봐라. 이제는 내가 부를 차례다."',외로움:'"가지 말고 여기 앉아 봐요. 지금요."'};
V.부름=()=>({hud:false,h:`<div style="position:absolute;inset:0;background:radial-gradient(50% 70% at 50% 60%,#2a0a0e,#050304 75%)"></div><img src="${dimg()}" alt="" style="position:absolute;left:50%;transform:translateX(-50%);top:70px;height:360px;filter:brightness(.2) drop-shadow(0 0 24px var(--c))"><div style="position:absolute;left:0;right:0;bottom:64px;display:grid;justify-items:center;text-align:center;gap:10px"><p style="color:var(--dim)">촛불이 한꺼번에 낮아졌다. 사슬이 저절로 당겨진다.</p><h1>${CALLS[G.dm]}</h1><p style="color:var(--dim)">발이 구속구 쪽으로 움직인다. 멈출 수가 없다.</p><button class=go style="margin-top:14px" data-a=heed>고개를 든다</button></div>`});
