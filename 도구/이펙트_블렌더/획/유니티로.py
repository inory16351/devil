# 구운 36장을 유니티 시트 한 장으로 모은다: python 유니티로.py 이름 폴더
import sys,os
from PIL import Image
n,d=sys.argv[1:3]; H=os.path.dirname(os.path.abspath(__file__)); o=Image.new('RGB',(2304,2304))
for i in range(36): o.paste(Image.open(f'{d}/{i:02d}.png').convert('RGB').resize((384,384)),(i%6*384,i//6*384))
o.save(os.path.join(H,'../../../유니티/Assets/Resources/Fx',n+'.png'))
