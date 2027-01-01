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


def eblink(b, f):
    age = max(0, f-3)
    opening = [0, .36, .94][f] if f<3 else exp(-.047*age-.0058*age**2)
    life = sat((34-f)/16)
    height = (2.72+opening*.68-.029*age)*sqrt(life)
    for side in (-1,1):
        # Opposing highlights wind from the outside lip to the inside.
        for j,(offset,width,power) in enumerate([
                (0, .96, 2.5), (-.26, .75, 1), (.09,.39,1.6),
                (-.54,.41,.87), (.16,.18,.93)]):
            strength = life if not j else sat((16+j-age)/12)
            def path(t):
                twist = side*(2*t-1)
                r = 1.94 + offset + (.36 if j==0 else -.18)*twist
                return side*opening*r*bell(t)**1.53, height*(2*t-1)
            b.ribbon(path, lambda t: (width*opening+.105*life*(1-.42*sat(age/17)))*bell(t)**1.3,
                     lambda t: power*strength*bell(t)**.48*(.46+.54*opening),
                     skew=.21 if side>0 else .79, phase=4*j+side*f*.09)
    for side in (-1,1):
        b.shard(0,side*(height-.45),0,side*.75,.062,2*opening,0)


def eshot(b, f):
    angle = 2*pi*f/36
    # Fixed wedge with swept-back corners and a narrow central spine.
    for j in range(-6,7):
        q = j/6
        length = 1.94+.35*abs(q)**2
        b.ribbon(lambda t: (1.5-length*t, .305*q*length*t),
                 lambda t: .48*t**.83, lambda t: 1.56*(1-.64*t**10),
                 phase=j*3.72)
    for j in range(-7,8):
        q = j/7
        wave = angle*(3+abs(j)%3)+j*2.47
        length = (1.66+.53*sin(wave))*(1-.41*abs(q))
        b.ribbon(lambda t: (-.31-.39*q*q-length*t, q*(.53+.19*t+.08*sin(wave)*t)),
                 lambda t: .38*(1-t)**.74, lambda t: 1.18*(1-t)**1.45,
                 phase=j*5+.28*cos(wave))
    for j in range(2):
        b.ribbon(lambda t: (.6-3.95*t, 0),
                 lambda t: (.32+.42*j)*(1-t)**.88,
                 lambda t: (4-3*j)*(1-t)**1.24,
                 phase=5*j+.23*sin(4*angle))


def ehurt(b, f):
    age = max(0,f-3)
    size = [.32,.73,.98][f] if f<3 else 1
    fade = exp(-.025*age-.0034*age**2)
    drift = 1-exp(-age/8)
    for i,(angle,radius,width) in enumerate([
            (.15,3.55,.49), (1,3.63,.65), (2.46,3.29,.44),
            (3.26,3.62,.43), (4.01,3.68,.68), (5.56,3.38,.4)]):
        c,s = cos(angle),sin(angle)
        root = size*(1.1+.39*drift)
        life = sat((34-f-i*.6)/16)
        length = (radius-1.1)*size*(.27*life+.73*fade)
        spread = size*width*(.105*life+.895*fade)
        # Two swept barbs merge at a kink before the long radial point.
        for j in (-2,-1,0,1,2):
            def path(t):
                x = root+length*(t+.29*(1-abs(j)/2)*(1-t)**3)
                y = spread*(j*.56*(1-t)**2.3+.25*bell(t)*(1-2*t)-.16*bell(t)**2)
                return c*x-s*y, s*x+c*y
            b.ribbon(path, lambda t: spread*(1.64 if not j else 1.14)*bell(t**.55)**1.18,
                     lambda t: (2.7 if not j else 1.55)*bell(t)**.33*
                     (life if not j else sat((20-age-abs(j))/12)),
                     phase=i*4+j*.73-f*.09)


lk.run(dict(ewave=ewave, esand=esand, eblink=eblink, eshot=eshot, ehurt=ehurt),
       loops={'eshot'})
