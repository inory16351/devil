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
    for j in range(7):
        angle = pi / 2 + j * 2 * pi / 7
        u = life(f, 17 + j % 4)
        if not u:
            continue
        r = 3.2 * (1 - 0.17 * sat((f - 12) / 13)) if f >= 2 else 3.2 * 0.78
        gap = 0.33 if f == 1 else 0.83 * (1 - u) ** 1.14
        b.ribbon(
            lambda t: (
                r * cos(angle) * (gap + (1 - gap) * t),
                r * 0.5 * sin(angle) * (gap + (1 - gap) * t),
            ),
            lambda t: (0.16 + 0.45 * t) * u**0.7 * (0.32 if f == 1 else 1),
            lambda t: 4 * u**0.6 * sat(t * 5 + (0.0 if f == 1 else u**5)),
            phase=j - f * 0.08,
        )
    if a and f >= 2:
        b.ribbon(
            lambda t: (0, 3.1 * (1 - a) ** 1.8 * 0.5 + 3.1 * t * a**1.35),
            lambda t: 0.64 * a**0.95 * (1 - t) ** 1.3,
            lambda t: 6 * a**0.65 * (1 - t**3),
        )
        b.star(0, 0, 1.54 * a**2, 7 * a)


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
lk.run(dict(eslam=eslam,ebite=ebite))
