import os, sys
from math import sin, cos, exp, pi

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def clamp(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi*t))


def life(f, end=23):
    return [.48, .78, 1][f] if f < 3 else clamp((end-f)/(end-3))


def edash(b, f):
    s = [.35, .72, .99][f] if f < 3 else 1
    a = life(f, 26)
    g = 1-exp(-max(0, f-3)/8)
    x = 1.6*s + .17*g
    r = s*(1-.17*g)*life(f, 34)**.55
    for w, p in [(1.75, 4.3), (.43, 1.6)]:
        b.ribbon(lambda t: (x-3.55*r*(1-cos(3.02*(t-.5))),
                            3.23*r*sin(3.02*(t-.5))),
                 lambda t: w*a**1.45*bell(t)**1.75,
                 lambda t: p*a**.6*bell(t)**.7, skew=.18, n=96)
    for i in (0, -1, 1):
        l = life(f, 34 if not i else 24)
        length = (5.13-abs(i)*.85)*s*(1-.55*g**3)
        for w, p in [(2.15, 4.1), (.35, 1.7)]:
            b.ribbon(lambda t: (x-length*(1-t)-abs(i)*.26*r,
                                i*r*(1.08-.32*t**4)),
                     lambda t: w*(.55 if i else 1)*l**2.1*t**1.3*clamp((1-t)*5),
                     lambda t: p*l**.75*clamp(5*t)*clamp(10-10*t))
    b.star(x, 0, .52*life(f, 34)**.6, 6*life(f, 34)**.55)


def ethrust(b, f):
    s = [.43, .84, 1][f] if f < 3 else 1
    x = 3.2*s
    l = life(f, 34)
    g = clamp((f-8)/25)
    length = 6.4*s*(1-.75*g*g)
    for w, p in [(1.15, 3.5), (.42, 1.7)]:
        b.ribbon(lambda t: (x-length*(1-t), 0),
                 lambda t: w*l**2.94*(1-.87*clamp((t-.83)/.17)),
                 lambda t: p*l**.7*clamp(t*11))
    for sign in (-1, 1):
        a = life(f, 21)
        b.ribbon(lambda t: (x-length*(1-t), sign*.88*s*(1-.62*t+.035*sin(pi*t))*(1-.55*g)),
                 lambda t: .21*a**1.45*bell(t)**.65,
                 lambda t: 3.6*a**.75*clamp(5*t))
    b.ribbon(lambda t: (x, (2*t-1)*1.03*l), lambda t: .58*l**1.6*bell(t)**6,
             lambda t: 4.8*l*bell(t)**2, .06)
    b.star(x, 0, .62*l**.75, 14*l**.55, .08, aspect=2.55)


def ecut(b, f):
    g = 1-exp(-max(0, f-3)/7)
    x = .115*g
    for delay, sign in [(0, 1), (2, -1)]:
        age = f-delay
        if age < 0:
            continue
        s = [.56, .99, 1][age] if age < 3 else 1
        a = life(age, 23) if age != 1 else .96
        tail = clamp((age-9)/16)
        def path(t):
            u = 2*t-1 + .85*tail**2*(1-t)
            return (x+s*((3.17+.11*g)*u+.22*u*u),
                    sign*s*((2.78-.84*g)*u-.49*u*u))

        for w, p in [(1.85, 4.45), (.35, 1.55)]:
            b.ribbon(path, lambda t: w*a**1.56*bell(t)**1.14*(1-.56*bell(t)**8),
                     lambda t: p*a**.75*bell(t)**.53,
                     skew=.24 if sign > 0 else .76, n=84)
    if f >= 2:
        l = life(f, 34)
        b.star(x, 0, 2.42*l**2, 12*l, .07)
        b.star(x, 0, .59*l**.48, 8*l**.58)


def eblade(b, f):
    s = [.3, .7, 1][f] if f < 3 else 1
    sink = clamp((f-9)/18)
    height = s*(1-sink)**1.32

    floor = -2.5
    for i, (base, dx, dy, width) in enumerate([
            (-1, 3.41, 5.78, 1.49), (.12, 2.57, 3.37, .78), (.62, 2.13, 1.76, .53)]):
        l = life(f, 26-3*i)
        def taper(t):
            return clamp((1-t)/.29)

        for d in ([-.42, 0, .42] if not i else [0]):
            b.ribbon(lambda t: (base+dx*t*height+d*l**1.95*taper(t)*s, floor+dy*t*height),
                     lambda t: width*l**1.54*taper(t)*clamp(t*16)*s,
                     lambda t: 3.55*l**.83*clamp(8*(1-t)),
                     skew=.39)
    r = 2.2*(.5+.5*s)*(1-.7*sink)
    b.ribbon(lambda t: (r*(2*t-1), floor),
             lambda t: .65*life(f, 34)**2.3*bell(t)**1.3,
             lambda t: 5.2*life(f, 34)*bell(t), skew=.21)


lk.run(dict(edash=edash, ethrust=ethrust, ecut=ecut, eblade=eblade))
