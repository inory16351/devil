import os, sys
from math import sin, cos, pi, exp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi*t))


def face(b,x,y,s,w,p,gap=0,trim=0,tilt=0):
    for d in (-1,1):
        for side in (-1,1):
            def path(t):
                u = trim*.43+(1-trim*.65)*t
                h = -.62 + .83*u + 1.17*u**4
                arch = (.11+.44*bell(min(1,u*1.22))**1.6)*(1-u**5)
                return x+d*(gap+s*3.22*u), y+s*(h+side*arch+tilt*d*u)
            for j in range(2):
                b.ribbon(path, lambda t:s*w*(1.12 if not j else .21)*(1-t**2)**.85*(1-trim*(1-bell(t))),
                         lambda t:p*(2.8 if not j else 1.9)*(1-.8*t**5)*(1-trim*(1-bell(t))),
                         .035,.5+d*side*.18,n=16 if s<.24 else 40)
        b.ribbon(lambda t:(x+d*(gap+s*.91*t),y+s*(-1.08+.76*t**.65)),
                 lambda t:s*w*1.02*(1-t**2),lambda t:3*p*sat(1-gap*9)*(1-t**3))


def mask(b,f):
    s=[.31,.76,.96][f] if f<3 else 1-.19*(1-exp(-(f-3)/13))
    l=sat((28-f)/24)
    gap=.81*(1-exp(-max(0,f-7)/10))
    face(b,0,0,s,l**1.17, (.55+.45*l)*sat(l*5),gap,sat((f-14)/14),[0,.55,.13][f] if f<3 else 0)
    k=exp(-abs(f-3)*.34)
    b.star(0,-.36,1.42*k,9*k,.08,2)
    for d in (-1,1):
        b.star(d*(gap+s*2),.04*s,1.43*s*k,5*k,.05,.12,d*.24)
        for j in range(3):
            b.ribbon(lambda t:(d*(gap+s*(.36+2.98*t)),s*(-.32+.88*t+1.14*t*t+j*.18)),
                     lambda t:.038*bell(t),lambda t:.78*l**2*bell(t))
        r=sat((34-f)/6)*sat((f-19)/7)
        b.star(d*(gap+.61),-.42,.78*r,6*r,.28,.42,d*.16)


def decoy(b,f):
    s=[.35,.73,.89,.96,1][min(f,4)]
    l=sat((34-f)/10)**1.08
    form=sat((f-2)/5)*sat(l*1.24)
    p=(1+.27*exp(-abs(f-7)*.65))*l
    twist=.37*min(f,7)+.019*f+2.4*(1-l)
    for d in (-1,1):
        def outline(t):
            a=pi*t
            return d*.32*(sin(a)**.82*(1.28-.66*t)), .57+1.13*t
        b.ribbon(outline,lambda t:.45*(.48+bell(t)),2.25*p*form,.08)
        b.ribbon(lambda t:(d*.31*bell(t)**.72,.59+.82*t),
                 lambda t:.16*bell(t),2.5*p*form,.12)
        b.ribbon(lambda t:(d*(.22+.36*t),.93-.23*t+.048*bell(t)),
                 lambda t:.47*bell(t),2*p*form,.07)
        b.ribbon(lambda t:(d*(.58-.13*bell(t)-.09*t),.7-1.65*t),
                 lambda t:.39*(1-.7*t),1.81*p*form,.045)
        b.ribbon(lambda t:(d*.54*t,.56+.12*t),
                 lambda t:.61*bell(t),.84*p*form,.07)
        b.ribbon(lambda t:(d*(.045+.38*t**.57),-2.5+2.98*t),
                 lambda t:.41*bell(t)**.6,1.13*p*form,.08)
    b.ribbon(lambda t:(3.6*(t-.5)*s,-2.53),lambda t:1.28*s*bell(t),lambda t:.88*p*bell(t)**3,.1)
    for j in range(4):
        def braid(t):
            a=twist+pi*j/2+t*(8.4-2*(1-l))
            return s*(.09+.31*bell(t)**.62)*sin(a)*sat(t*9), -2.5+s*(4.16-1.03*form)*t
        b.ribbon(braid,lambda t:s*(.24+.85*bell(t)**.6)*(.81+.19*l),
                 lambda t:p*(.73+.67*cos(t*8.4+pi*j/2+twist))*sat((1-t)*8),.08,.29)
    for j in range(2):
        b.ribbon(lambda t:(2.49*s*cos(2*pi*t),-2.35+1.03*s*sin(2*pi*t)),
                 [.14,.61][j],lambda t:p*[1.48,.22][j]*(1-.52*sin(2*pi*t)),.06,n=112)
    b.star(0,-2.5,s*(.6+.48*l)*sat((34-f)/3),6*sat((34-f)/5),.14,.48)


def feint(b,f):
    s=[.58,.83,.96,1][min(3,f)]
    x=-1.36+2.56*(1-exp(-f/3.6))
    a=sat((15-f)/7)
    if a:
        for j in range(2):
            b.ribbon(lambda t:(x+s*(1.42-(4.24-.69*j)*bell(t)), -2.94*s*cos(pi*t)),
                     lambda t:.136*s*bell(t)**.56*a,lambda t:5.45*a*bell(t)**.32,.72,n=92)
    if f<6:
        return
    s=[.38,.81,1][min(f-6,2)]
    l=sat((34-f)/26)
    x=1.45*exp(-(f-6)/3.5)-.81
    arc=sat((34-f)/17)
    for j in range(3):
        def blade(t):
            u=.5+(t-.5)*arc
            return x+s*(-2.19+(4.32-.21*j*l**2)*bell(u)), -3.16*s*cos(pi*u)
        b.ribbon(blade,lambda t:[1.21,.84,.42][j]*s*l**1.49*bell(t)**.93,
                 lambda t:[3.98,2.32,1.01][j]*l**.42*bell(t)**.51,
                 .025,.34,n=112)
    b.star(x+2.13,0,.89*arc*sat((f-21)/7),9*arc,.18,1.7)


def parade(b,f):
    s=[.27,.62,.9,1][min(f,3)]
    l=sat((29-f)/26)
    def orbit(a):
        return 2.86*cos(a),1.43*sin(a)
    angle=pi/2+.36-2*pi/3*(1-exp(-f/20))/.81
    if l:
        for j in range(2):
            b.ribbon(lambda t:orbit(2*pi*t),[.23,.58][j]*s*l**1.63,[2.33,.42][j]*s*l**1.36,n=144)
        for i in range(5):
            a=angle+i*2*pi/5
            x,y=orbit(a)
            face(b,x,y+.2*s*l**.82,.222*s*l**.82,.92,1.16*l**.56)
            for j in (-1,1):
                b.ribbon(lambda t:orbit(a+.64*t+j*.095*bell(t)),
                         lambda t:.16*l*bell(t)**.62,lambda t:2.1*s*l*(1-t)**2)
    h=sat((f-19)/8)*sat((34-f)/6)
    if h:
        b.ribbon(lambda t:orbit(angle+.72*h*(t-.5)),lambda t:.17*h*bell(t),lambda t:3*h*bell(t))


def tails(b,f):
    s=[.53,.79,.94,1][min(f,3)]
    l=sat((30-f)/26)
    shift=[-.95,-.71,-.47,-.25,0,.19,.36,.5][min(f,7)]+.21*sat((f-7)/16)
    spread=[.39,.65,.84,.95,1,.95,.88,.79][min(f,7)]
    for i in range(-4,5):
        a=shift+spread*(1.46*i/4-.24*(i/4)**3)
        length=s*(.72+.28*l)*sat((30-f+i*.48)/9)**.58
        if not length:
            continue
        def tail(t):
            u=t+.09*bell(t)
            x=3.27*sin(a)*u+.15*sin(2*pi*t)*sin(a*2)-.14*bell(t*1.32)*cos(a+f*.24)
            y=5.73*cos(a)*t+.12*abs(sin(a))*sin(2*pi*t)
            return length*x,-2.5+length*y
        def plume(t):
            return s*l**1.3*(.09+1.27*t**.76)*sat((1-t)*6)**.82
        b.ribbon(tail,plume,lambda t:(.82+2.6*(1-t)**6)*l**.42,.035,.38)
        b.ribbon(tail,lambda t:.19*plume(t),lambda t:.35*l**.5,.05)
        b.ribbon(lambda t:tail(.71+.29*t),lambda t:plume(.71+.29*t)*.61*bell(t),
                 lambda t:2.62*l**.51*bell(t),.34)
    b.star(0,-2.5,.77*sat((34-f)/6),6*sat((34-f)/7),.27,.84)

lk.run(globals())
