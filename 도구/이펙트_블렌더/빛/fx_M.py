import sys, os
from math import sin, cos, pi, exp
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk

def sat(x):
    return min(1,max(0,x))

def bell(t):
    return max(0,sin(pi*t))

def life(f,end=29):
    return [.42,.73,.95][f] if f<3 else sat((end-f)/(end-3))

def hook(b,x,y,r,sign,a):
    for j in range(3):
        def path(t):
            return x+r*(.22*t-.79*t**3+(j-1)*.18*bell(t)),y+sign*r*t
        b.ribbon(path,lambda t:r*[.24,.66,.16][j]*a*(1-t)**.79,
                 lambda t:[1,2.1,1.5][j]*a**.6*(1-t**5),skew=.27,n=24)

def vine(b,f):
    s=[.43,.79,.96][f] if f<3 else 1
    g=1-exp(-max(0,f-3)/7)
    l=life(f,31)
    def curve(t,d=0):
        u=2*pi*t
        return (-3.18*s*sin(u)+.1*g, s*(1.83-3.66*t+.17*sin(2*u)+d*sin(u))-.27*g)
    for j,d in enumerate([0,.07,-.08,.14,-.17,.22,-.25,.31,-.33]):
        a=life(f,31-j*1.7)
        if a:
            b.ribbon(lambda t:curve(t,d),lambda t:(.46 if not j else .12)*a**1.45*bell(t)**.7,
                     lambda t:(3.7 if not j else .76)*a*bell(t)**.58,skew=.31,n=150)
    for t,sign in [(.041,1),(.51,1),(.51,-1),(.94,-1)]:
        hook(b,*curve(t),s*1.02,sign,l)
    k=exp(-abs(f-3)*.29)
    x,y=curve(.75)
    b.star(x,y,.51*k+.39*sat((34-f)/6),14*life(f,34)**.36,aspect=2.4)
    b.star(x,y,1.04*k,8*k,.11,angle=.77)


def leaf(b,x,y,dx,dy,w,a):
    for side in [-1,1]:
        def path(t):
            return x+dx*t,y+dy*t+w*(side+.55)*bell(t)
        b.ribbon(path,lambda t:3*w*bell(t)**.8,lambda t:1.47*a*bell(t)**.46,
                 skew=.89 if side>0 else .11,n=22)

def coil(b,f):
    s=[.19,.49,.83][f] if f<3 else 1
    h=sat((f-24)/9)**1.5
    a=(1-.22*sat((f-3)/6))*(1-h)**.78
    r=(2.79-.29*sat((f-3)/6))*(1-.74*h)
    def helix(t,d=0):
        u=t*s
        q=6*pi*u+.15*sin(.3*f)
        return (r+d)*sin(q),-2.3+3.7*u-.028*sin(2*q)+d*.68
    for d in [0,.062,-.065,.12]:
        b.ribbon(lambda t:helix(t,d),lambda t:(.37 if not d else .075)*a*sat((1-t)*12)*(.35+.65*abs(cos(6*pi*t*s))),
                 lambda t:(2.5 if not d else .72)*a*sat((1-t)*10)*(.63+.37*cos(6*pi*t*s)),n=260)
    for i in range(15):
        u=(i+.58+.28*sin(i*2.3))/15
        if u<s:
            hook(b,*helix(u/s),.49*sat((s-u)*10)*(1-h),(-1)**i,a)
    for side in [-1,1]:
        for i in range(3):
            leaf(b,0,-2.5,side*(1.3-.42*i)*(1-h),(-.17+.36*i)*(1-h),.15*(1-h),a)
    b.star(0,-2.49,.61*sat((34-f)/5),8*life(f,34)**.33)


def rose(b,f):
    s=[.37,.64,.88,.98][f] if f<4 else 1
    g=1-exp(-max(f-4,0)/7)
    for j,(count,radius) in enumerate([(8,3.31),(7,2.27),(5,1.32)]):
        for i in range(count):
            a=life(f,31-5*j-i*.35)
            if not a:
                continue
            theta=2*pi*i/count+1.57+j*.46-.51*g+.15*(1-s)
            r=s*radius*(1+.05*g)
            for side in [-1,1]:
                def path(t):
                    u=t+(.25-.22*g)*(1-t)
                    angle=theta+.52*(1-t)+.17*g*sin(2*pi*t)+side*(.39+.07*j)*bell(t)**1.45*(1-.98*g)
                    return r*u*cos(angle),r*u*sin(angle)
                b.ribbon(path,lambda t:r*.225*a**1.6*bell(t)**.77,
                         lambda t:1.92*a**.84*bell(t)**.48*(.62+.79*t),
                         skew=.91 if side>0 else .09,n=36)
            side=0
            b.ribbon(path,lambda t:r*.143*a*bell(t),lambda t:.68*a*bell(t),skew=.27,n=30)
    for i in range(7):
        q=2*pi*i/7+g
        b.shard(0,0,s*cos(q),s*sin(q),.62*life(f,20),2.4*life(f,20),0)
    b.star(0,0,1.56*life(f,34)**.68,14*life(f,34)**.5)
    b.star(0,0,1.19*life(f,24),9*life(f,24),.08,angle=.79)


def thorns(b,f):
    s=[.17,.51,.86][f] if f<3 else 1
    g=1-exp(-max(f-3,0)/7)
    r=2.38*(.63+.37*s)+.14*g
    a=life(f,34)
    def root(q):
        return r*cos(q),-1.13+.63*sin(q)
    b.ribbon(lambda t:root(2*pi*t),.22*a**.9,lambda t:(1.98-.5*sin(2*pi*t))*a**.67,n=144)
    for i in range(9):
        front=i>=5
        q=pi*((i-5+.5)/4+1 if front else (i+.5)/5)
        x,y=root(q)
        l=life(f,26+i%4)
        if not l:
            continue
        for j,d in enumerate([0,-.076,.085,.15]):
            def path(t):
                if front:
                    return x+s*((.78*cos(q)+.14*cos(q)/abs(cos(q)))*(2*t-t*t)+d*bell(t)),y-s*(1.27+.34*sin(q))*t**1.55
                return (x+s*(.82*cos(q)*t+(.82-.22*cos(q)-.31*abs(cos(q)))*t**4-(.39+.21*g)*bell(t)+d*bell(t)),
                        y+s*(2.24+1.37*sin(q)+.29*g)*(1.38*t-.38*t*t))
            b.ribbon(path,lambda t:((.41 if front else .63) if not j else .13)*l**1.6*(1-t**2.4)*(.71+.38*bell(t)),
                     lambda t:(3.3 if not j else 1.2)*l**.88*(1-t**3),skew=.29,n=44)
        b.star(x,y,.39*l,6*l)

lk.run(dict(vine=vine, coil=coil, rose=rose, thorns=thorns))
