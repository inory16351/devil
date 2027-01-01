import os, sys
from math import sin, cos, pi, exp

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return max(0, min(1, x))


def life(f, end=19):
    return sat((end - f) / (end - 3))


def rim(b, f, r=3.2, y=0, w=0.19):
    a = life(f, 23)
    if not a:
        return
    r *= [0.32, 0.78][f] if f < 2 else 1 - 0.17 * sat((f - 12) / 13)
    path = lambda t: (r * cos(2 * pi * t), y + r * 0.5 * sin(2 * pi * t))
    for i, (width, p) in enumerate(((w, 4.4), (w * 2.6, 0.45))):
        b.ribbon(
            path,
            width * ([0.43, 0.68][f] if f < 2 else 0.32 + 0.68 * a),
            p * ([0.52, 0.78][f] if f < 2 else a**1.35),
            skew=0.35,
            n=224,
            phase=i * 8 - 0.04 * f,
        )


def glint(b, f, y=0, aspect=1):
    a = sat((f - 21) / 7) * sat((34 - f) / 5)
    b.star(0, y, 0.84 * a, 6 * a, 0.09, aspect)


def eslam(b, f):
    rim(b, f)
    if f == 0:
        b.star(0, 0, 0.75)
    glint(b, f)
    if not f:
        return
    a = life(f)
    # Each fault splits at its second bend.
    faults = [
        [(-.65,.19),(-.98,.51),(-1.45,.48),(-2.27,.76),(-.94,.92),(-1.29,1.16)],
        [(-.61,-.31),(-1.32,-.29),(-1.53,-.48),(-2.8,-.28),(-1.9,-.08),(-2.25,-.12)],
        [(-.24,-.43),(-.78,-.66),(-.69,-.85),(-1.31,-1.13),(-1.12,-.69),(-1.62,-.94)],
        [(.58,-.25),(.83,-.72),(1.32,-.8),(1.62,-1.11),(.62,-.93),(.69,-1.24)],
        [(.86,.09),(1.38,-.15),(1.83,.03),(2.88,.11),(1.93,-.2),(2.34,-.46)],
        [(.25,.48),(.85,.63),(.97,.93),(1.62,1.1), (1.39,.56),(1.93,.71)],
    ]
    for j, fault in enumerate(faults):
        for branch in (False, True):
            u = life(f, 18 + j%3 - 4*branch)
            if not u:
                continue
            points = fault[1:2]+fault[4:] if branch else [(0,0)]+fault[:4]
            def path(t):
                v = (t + .48*(1-u)**1.65*(1-t))*(len(points)-1)
                i = min(int(v), len(points)-2)
                scale = .76 if f == 1 else 1 + .08*(1-u)
                return tuple(scale*(x+(y-x)*(v-i)) for x,y in zip(points[i],points[i+1]))
            b.ribbon(path, lambda t: (.24 if branch else .59)*(1-t)**.83*u**.8*(.36 if f==1 else 1),
                     lambda t: 4*u**.7*(1-t**5), n=32, phase=j+branch*.4-f*.08)
    if a and f >= 2:
        b.ribbon(
            lambda t: (0, 3.1 * (1 - a) ** 1.8 * 0.5 + 3.1 * t * a**1.35),
            lambda t: 0.64 * a**0.95 * (1 - t) ** 1.3,
            lambda t: 6 * a**0.65 * (1 - t**3),
        )
        b.star(0, 0, 1.12 * a**2, 7 * a)


def ebite(b,f):
    rim(b,f,w=.155)
    glint(b,f,aspect=.53)
    s=[.32,.78][f] if f<2 else 1-.17*sat((f-12)/13)
    for j in (-1,0,1):
        a=life(f,21-abs(j))
        if not a:continue
        gap=[1.12,.52][f] if f<2 else 1.44*(1-a**1.55)
        length=(3.06-.33*abs(j)-gap)*s
        for side in (-1,1):
            for i in range(-1,2):
                def path(t):
                    return side*(gap*s+t*length),s*(j*(.59+.29*t)+i*.16*a*(.32+t))
                b.ribbon(path,lambda t:s*a**.7*(.14+.59*t),
                    lambda t:2.28*a**.67*sat((1-t)*2.14)**1.7,
                    phase=j*8+i*2-f*.12)
    if 2<=f<9:
        a=life(f,9)
        for d in (-1,1):
            b.ribbon(lambda t:(0,d*1.65*t*a**.4),lambda t:.39*(1-t**2)*a,lambda t:5*a*(1-t**3))


def eink(b, f):
    rim(b, f, w=.17)
    glint(b, f, aspect=.7)
    if f < 2:
        y = 1.28 if not f else .38
        for j in range(-f*2, f*2+1):
            h = (2.88 - abs(j)*.48) if f else 1.38
            b.ribbon(lambda t: (j*.18*t, y+h*t),
                     lambda t: (.65+.18*f)*sat(9*t)**.5*(1-t)**1.7,
                     lambda t: 5*(1-t**2), phase=j+f*.2)
        return

    age = 3 + 17*sat((f-3)/17)**1.32
    a = life(age, 20)
    if not a:
        return
    # The splash spreads along the surface as the crown settles.
    span = 2.43 + .28*(1-a)
    b.ribbon(lambda t: (span*(2*t-1), -.26*a*sin(pi*t)),
             lambda t: 3.3*a**.85*sin(pi*t)**.52,
             lambda t: 3.6*a**1.25*sat(6*min(t,1-t)), phase=-f*.09)
    for j in range(-4,5):
        u = life(age, 19-abs(j))
        if not u:
            continue
        x = j*span*.212
        height = (3.3-.42*abs(j))*u**1.95
        b.ribbon(lambda t: (x+j*.32*t*u, height*t-.37*u*(1-t)*(1-(j/4)**2)),
                 lambda t: 1.62*u**.55*(1-t)**1.25,
                 lambda t: 3.85*u**.58*(1-t**5), phase=j*3-f*.11)




def ebolt(b, f):
    ground = -2.5
    glint(b, f, ground, 1.55)
    a = life(f, 23)
    if not a:
        return
    for i, (w, p) in enumerate(((.23, 4.5), (.68, .52))):
        b.ribbon(lambda t: (2.2*cos(2*pi*t), ground+.34*sin(2*pi*t)),
                 w*(.26+.74*a)*([.38,.62][f] if f<2 else 1),
                 p*a**1.45*([.4,.72][f] if f<2 else 1),
                 n=160, phase=4*i-.08*f)

    u = 1 - sat((f-3)/18)**1.18
    if not u:
        return
    s = [.47,.74][f] if f<2 else .64+.36*u
    width = [.14,.4][f] if f<2 else u**1.65

    def spine(t):
        return .08*t - .22*s*max(0, 1-abs(t-.66)*3.5), ground+6.65*s*t

    for i in (-1,0,1):
        b.ribbon(lambda t: (spine(t)[0]+i*.145*width*sin(pi*t), spine(t)[1]),
                 lambda t: width*(.78+.41*sin(pi*t))*sat((1-t)*3),
                 lambda t: 1.98*u**.72*(1-t**9), phase=i*4+f*.12)
    for side, start in ((1,.26),(-1,.53)):
        v = life(f, 17+side)
        if not v:
            continue
        x, y = spine(start)
        b.ribbon(lambda t: (x+side*s*(2.06*t-.14*max(0,1-abs(t-.31)*3.2))*v**.27,
                            y+1.71*s*t*v**.27),
                 lambda t: 1.09*width**.76*(1-t)**.85,
                 lambda t: 5*v**.7*(1-t**5), phase=side+f*.12)
    b.star(0, ground, .94*width, 6*u)


lk.run(dict(eslam=eslam, ebite=ebite, eink=eink, ebolt=ebolt))
