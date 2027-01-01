import os, sys, random
from math import sin, cos, pi, exp, sqrt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi*t))


def ewave(b, f):
    r = 3.3*(f+1)/34
    light = [1, .67, .34, .09][max(0, f-30)]
    # Nested contours avoid folding the inner edge at small radii.
    w = min(.28, .37*r)
    for j in range(2):
        start = len(b.xyz)
        b.ribbon(lambda t: (cos(2*pi*t), sin(2*pi*t)), 0,
                 light*[3.1, 1.2][j], n=192, phase=j*5-f*.065)
        for i in range(start, len(b.xyz)):
            x, y, z = b.xyz[i]
            d = w*([0, .23, 1] if not j else [.09, .47, 1])[(i-start)%3]
            b.xyz[i] = (x*(r-d), y*(r*.5-min(d, .55*d+.05*r)), z)
            b.uv[2*i+1] *= .55
    for i in range(4):
        x, y = cos(i*pi/2)*r, sin(i*pi/2)*r*.5
        length = min(.62, .35*r)
        b.ribbon(lambda t: (x-cos(i*pi/2)*length*t, y-sin(i*pi/2)*length*t),
                 lambda t: w*1.1*(1-t), lambda t: light*3*(1-t)**.7)


def esand(b, f):
    rng = random.Random(27)
    age = max(0, f-4)
    floor = -2.5
    glow = (.39+.61*sat(1-age/15))*sat((34-f)/10)

    def grain(x, y, r, power):
        start = len(b.uv)
        b.ribbon(lambda t: (x+r*.42*(t-.5), y+r*(2*t-1)),
                 lambda t: r*bell(t)**.45, power, n=5, phase=rng.random()*5-f*.08)
        for k in range(start+1, len(b.uv), 2):
            b.uv[k] *= .39

    for j in range(5):
        b.ribbon(lambda t: (4.4*t-2.2, floor+(j-2)*.09*bell(t)**.55*glow),
                 lambda t: .38*bell(t)**.55*sqrt(glow), glow*.72)
    for j in range(94):
        t = rng.random()
        grain(4.2*t-2.1, floor+rng.uniform(-.18,.18)*bell(t)**.5*glow,
              .085*sqrt(glow), 2.2*glow)
    if not f:
        return
    height = [0, 3.55, 5.64, 5.72][min(f,3)]
    spread = .48 if f==1 else 1
    split = sat(age/4.8)
    for lane in range(-2,3):
        life = sat((14+4*(abs(lane)==1)-age)/12)
        if not life:
            continue
        for j in range(38):
            t = (j+rng.random())/38
            u = abs(2*t-1)
            radius = (2.15*u**1.55+.015)*spread
            count = 1+int(radius*1.6)
            for i in range(count):
                q = (lane+(i+rng.random())/count-.5)/2.5
                x = q*radius*(1-split) + split*(lane*(.96-.16*t)+.26*(q*2.5-lane))
                y = floor + height*t*(1-split) + split*(.48+.31*abs(lane)+4.8*t*life)
                r = (.103+.086*u)*(.75+rng.random()*.43)
                p = (3.65-2.5*abs(q))*(.65+.6*rng.random())
                grain(x, y, r*(1+split*(.49-.83*t))*sqrt(life), p*life*(1-split*t**1.05))


lk.run(dict(ewave=ewave, esand=esand))
