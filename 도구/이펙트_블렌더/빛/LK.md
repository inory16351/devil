# Light kit

Put lk.py next to your Blender script. Run from that directory with
`blender -b --factory-startup -t 1 -P fx_demo.py -- bolt out 256 0 1 3 8 18 29`.
Omit the frame numbers for all 36 frames. Size defaults to 512. Inspect with
`../../ve/bin/python view.py v.png bolt=out/bolt`.

```python
import os,sys,math
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import lk

def bolt(b,f):
    life=max(0,1-max(0,f-3)/30)
    x=3-.8*math.exp(-f/4)
    wave=lambda t: math.sin(math.pi*t)
    b.ribbon(lambda t:(x-6*life*(1-t),.5*wave(t)),
             lambda t:.6*life*wave(t),lambda t:5*life*wave(t),skew=.15)
    b.star(x,0,.55*life)
    b.shard(x-1,.15,.7,.2,.04,2*life)

lk.run({'bolt':bolt})
```

Each callback gets a fresh Batch and integer frame. The kit handles black frames 34–35.
Use deterministic seeds and evaluate motion from f so frames can render independently.
The camera sees ±4 on both axes, +y up. Keep light inside ±3.6.

* `b.ribbon(path,width,power,accent=0,skew=.5,n=56,phase=None)` samples path(t) from 0 to 1. Width, power and accent accept constants or functions of t. Width is the half span in world units including dim falloff. At neutral skew intensity drops to 37% at width/6. Skew .1 makes the right edge crisp along the direction of travel. Taper endpoints yourself. Power is peak linear energy before noise and overlap. Accent mixes from main (0) to accent (1). Phase overrides the animated longitudinal UV offset. Use stable phase offsets when dropping strands.
* `b.star(x,y,r,p=6,accent=0,aspect=1,angle=0)` draws four rays of radius r with vertical multiplier aspect and rotation in radians.
* `b.shard(x,y,dx,dy,w,p,accent=1)` starts at x,y and travels by dx,dy. Width and power peak halfway.
* run batches geometry, renders linear Cycles EXR, builds the main halo and writes square-root RGB PNGs. Use view.py for colour.
