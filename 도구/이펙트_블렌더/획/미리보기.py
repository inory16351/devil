import sys
from pathlib import Path
import numpy as np
from PIL import Image

FRAMES = (1,2,3,5,8,11,14,17,20)
RAMP = np.array([[0,0,0],[.93,.05,.13],[1,.62,.16],[1,1,1]])


def preview(path):
    r,a,b = np.moveaxis(np.asarray(Image.open(path))/255.,2,0)
    heat = r/np.maximum(a,1/255)
    color = np.stack([np.interp(heat,[0,.5,.75,1],channel) for channel in RAMP.T],2)
    rgb = color*a[...,None]+[.27,.24,.26]*(1-a[...,None])+RAMP[1]*b[...,None]*.8
    return Image.fromarray(np.rint(rgb.clip(0,1)*255).astype('uint8')).resize((200,200),Image.Resampling.LANCZOS)


def sheet(names):
    result = Image.new('RGB',(200*len(FRAMES),200*len(names)))
    for row,name in enumerate(names):
        for col,f in enumerate(FRAMES):
            result.paste(preview(Path('out')/name/f'{f:02}.png'),(200*col,200*row))
    return result


if __name__=='__main__':
    sheet(sys.argv[1:]).save('sheet_base.png')
