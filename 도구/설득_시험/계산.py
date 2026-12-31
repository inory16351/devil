"""설득 이벤트 한 번의 결과를 계산한다. 여러 날의 흐름은 정신력_계산.js로 본다. python3 계산.py"""
import random
CELL={2:5,1:1,0:-6}
def grab(er): return 4 if er>=100 else 3 if er>=75 else 2 if er>=50 else 0   # 잠식 칸
TALK=0  # 설득 확률 수련 단계(0~4)
def cells(a,prep,will,sus,er=0): return max(2,min(20-max(2,grab(er)),10+CELL[a]+3*prep+min(3,will)+TALK-int(sus//25)))
def last(sus,pick,prep,will):
    """잠식 100%에서 하는 마지막 대화. 세 번 안에 두 번 성공해야 살아남는다."""
    got=0
    for _ in range(3):
        a,lie=pick(); r=random.randrange(20)
        if r>=16: return False
        if r<cells(a,prep,will,sus,100): got+=2 if r==0 else 1; sus+=5 if lie else 0
        else: sus+=10 if lie else 0
        if got>=2: return True
    return False
def event(er,sus,pick,prep,will):
    won=0
    for _ in range(3):
        a,lie=pick(); g=grab(er); c=cells(a,prep,will,sus,er); r=random.randrange(20)
        if g and r>=20-g: er+=10; break      # 잠식 칸
        if not g and r==19: er+=5; sus+=10 if lie else 0; break      # 대실패: 바로 끝난다
        if r<c:
            won+=1; er-=(6 if lie else 4)*(2 if r==0 else 1); sus+=5 if lie else 0
        else: er+=3+(3 if a==0 else 0); sus+=10 if lie else 0
    if won==3: er-=3
    return max(0,er),sus
def rnd(): return random.choice([(2,0),(2,1),(1,0),(1,1),(1,1),(1,0),(0,0),(0,0)])
def good(): return (2,random.random()<.35)
if __name__=='__main__':
    random.seed(1)
    for TALK in (0,2,4):
      print('설득 수련',TALK,'단계')
      for pn,p,pr in [('아무거나',rnd,0),('약점 공략',good,0),('약점+준비',good,1)]:
          print(pn,'마지막 대화 생존',round(sum(last(50,p,pr,0) for _ in range(20000))/200),'% | 잠식 80에서 이벤트 평균',round(sum(event(80,0,p,pr,0)[0]-80 for _ in range(20000))/20000,1))
          D=[event(40,0,p,pr,0)[0]-40 for _ in range(20000)]; print(pn,'한 번 평균 잠식 변화',round(sum(D)/len(D),1),'최소/최대',min(D),max(D))
