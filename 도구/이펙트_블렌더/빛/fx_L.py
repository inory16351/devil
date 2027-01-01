import sys, os
from math import sin, cos, pi, exp, sqrt
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk

def sat(x):
    return min(1,max(0,x))

def bell(t):
    return max(0,sin(pi*t))

def life(f,end=28,start=3):
    return sat((end-f)/(end-start))

def ring(b,x,y,r,w,p,q=.5,phase=0):
    if p<=0 or r<=0: return
    b.ribbon(lambda t:(x+r*cos(2*pi*t),y+r*q*sin(2*pi*t)),
             lambda t:w*(.75+.25*sin(2*pi*t)**2),
             lambda t:p*(.84-.16*sin(2*pi*t)),skew=.32,n=128,phase=phase)

def curve(b,pts,w,p,l=1,sk=.5,phase=0):
    if l<=0: return
    def path(t):
        u=1-t
        return tuple(a*u**3+3*c*t*u*u+3*d*t*t*u+e*t**3 for a,c,d,e in zip(*pts))
    b.ribbon(path,lambda t:w*(.09+.91*l)*bell(t)**.75,
             lambda t:p*l**.65*(1-t)**.54*(.6+bell(t)),skew=sk,phase=phase)

def tear(b,f):
    if f<3:
        y=[.15,-1.22,-2.5][f]
        h=[2.94,4.35,5.95][f]
        for s in (-1,1):
            for j in range(6):
                r=[.05,.19,.34,.42,.61,.79][j]
                curve(b,[(0,y),(s*r*1.8,y+.49),(0,y+h*.39),(0,y+h)],
                      [.84,.52,.34,.12,.2,.092][j],[4,2,1.4,1,.56,1.8][j],phase=j-f*.12)
        b.star(0,y+.42,.72,5)
        return
    l=life(f)
    g=1-exp((3-f)/9)
    y=-2.5
    ring(b,0,y,1.96+.19*g,.14*life(f,34)**.65,3*life(f,34)**.78,phase=-f*.035)
    for s in (-1,1):
        for j,(r,h,w,p) in enumerate([(3.48,2.55,1.02,3.7),(3.32,2.23,.16,2),(3.2,3.84,.75,1.75),(3,3.45,.12,2),(1,3.65,.34,1)]):
            a=life(f,27-j)
            x=s*r*(1-.1*g)
            z=h*a**1.65
            curve(b,[(0,y),(x*(.52+.2*g),y),(x*.53,y+z*1.14),(x,y+z)],w,p,a,.2 if s>0 else .8,j-f*.08)
        curve(b,[(0,y),(s*.23*l,y+1.6*l**2.5),(0,y+2*l**2),(0,y+6*l**2)],.81,4,l)
    b.star(0,y,(.83+1.64*l)*sat((34-f)/6),11*life(f,34)**.45,.08,.48)
    

def puddle(b,f):
    t=min(12,f)+max(0,f-22)
    r=[.98,2.19,2.61][f] if f<3 else 2.7
    k=life(t,12)**1.4
    a=life(t,24,12)
    phase=-t*.025
    k *= [.15,.53,.84][f] if f<3 else 1
    ring(b,0,0,r,(.165+.1*k)*a**.58,(2.6+1.4*k)*a,phase=phase)
    ring(b,0,0,r-.03,1.14*a,(.25+.19*k)*a,phase=phase+.5)
    for j in range(2):
        l=life(t,20+2*j,12)
        ring(b,0,0,r*(.56+.25*j-.19*life(t,12)),(.084+.015*k)*l,(1.55+k)*l,phase=phase+j)
    b.star(0,0,1.15*life(f,10),7*life(f,10),.12)


def geyser(b,f):
    y=-2.5
    l=life(f,27)
    g=1-exp(-max(0,f-3)/11)
    h=[2.1,4.55,5.5][f] if f<3 else 5.7-1.95*g*g
    z=y+h
    ring(b,0,y,1.95-.59*g,.135*life(f,34)**.65,3*life(f,34),.104,-f*.04)
    for s in (-1,1):
        for j in range(3):
            r=[.025,.44,1.17][j]*s
            bend=.57*life(f,3,1)+.26*g
            curve(b,[(0,y),(r-bend,y+h*.39),(r*.31+bend,z-.6),(0,z)],
                  [.44,.32,.128][j],[4,.84,1.67][j],life(f,26+j),phase=j-f*.11)
        curve(b,[(0,y),(s*.51,y+.48),(s*.35,y+.72),(s*.84,y+h*.43)],.32,2.5,l,phase=-f*.09)
        for j,r in enumerate([3.32,2.08,.89]):
            a=life(f,23+j*2)
            x=s*r*sat((f-1)*.5)*(1-.45*g)
            d=[2.68,3.91,3.24][j]*(1+.32*g)
            if x:
                pts=[(0,z),(x*.59,z),(x*1.12,z-d*.24),(x*.96,z-d)]
                curve(b,pts,.19,3.2,a,phase=j-f*.08)
                curve(b,pts,1.48,.97,a,.91 if s>0 else .09,j-f*.08)
    b.star(0,z,1.34*l*sat(f-1),13*l,.12,.44)
    b.star(0,y,(.91+1.2*l)*sat((34-f)/7),11*life(f,34)**.5,.06,.45)


def wave(b,f):
    y=-1.27
    g=1-exp(-max(0,f-3)/6)
    l=life(f,28)
    h=[.98,1.91,2.52][f] if f<3 else 2.46*l**2.6
    x=[.14,1.12,1.92][f] if f<3 else 2.22+.69*g
    ring(b,0,y,3.26,.092*life(f,34)**.65,1.36*life(f,34),.054,-f*.04)
    for j,(d,w,p) in enumerate([(0,1.08,3.72),(.26,.51,1.87),(-.31,.52,1.53),(-.65,.132,1.91),(-1.08,.69,.87),(-1.23,.14,1.47),(-1.65,.31,.59),(.65,.63,1.74),(.9,.2,1.56),(.48,.75,1.32),(.79,.67,1.34),(.38,.22,1.4)]):
        a=life(f,29-j*.55)*[.48,.74,.95,1][min(f,3)]
        def path(t):
            if t<.76:
                u=t/.76
                v=1-u
                start=-3.49+2.9*g*g+max(0,d)*4.43*a
                return (start*v**3+3*(x-1.27+1.35*d)*v*v*u+3*(x-2.25+1.19*d)*v*u*u+x*u**3,
                        y+h*u*u*(3-2*u)*(1-.085*d))
            u=(t-.76)/.24
            return (x+(1.13-.6*g)*sin(1.92*u),y+h*(1-.085*d*(1-u*u))*(1-.6*u*u))
        if a:
            b.ribbon(path,lambda t:w*(.05+.95*a)*bell(t)**.64,
                     lambda t:p*a**.7*bell(t)**.57*(.24+1.21*t)*sat((1-t)/.29)**1.6,skew=.21,phase=j-f*.095)
    curve(b,[(-3.43,y),(-1,y-.1),(1,y),(2.38,y)],.31,2.8,l)
    b.star(x-.17,y,.94*sat((34-f)/6),7*(1-l)*life(f,34)**.42,.13,.72)


def weep(b,f):
    y=-2.5
    k=life(f,17,4)
    a=life(f,34,5)
    r=[1.26,1.72,1.97][f] if f<3 else 2.1-.22*(1-a)
    ring(b,0,y,r,(.12+.09*k)*a,(2+1.54*k)*a*sat((f+1)/4),phase=-f*.035)
    ring(b,0,y,r-.12,.65*a,.72*k*sat((f+1)/4),phase=-f*.035)
    for j,hit in enumerate([6,2,4,1,7,3,0,5,2,8,3,4]):
        x=(j-5.5)*.32
        z=y+[.13,-.23,.42,-.36,.28,.54,-.54,.22,-.24,.45,-.26,.11][j]
        u=f-hit
        if u < -4: continue
        l=life(f,21+(j*7)%9,5)*sat((u+5)/4)
        h=(5.73-.32*(j*3%5))*life(f,35,7)**.59
        start=z+max(0,-u)*.85
        top=min(3.51,z+h)
        if l and start<top:
            b.ribbon(lambda t:(x,start+(top-start)*t),
                     lambda t:.203*l*(.78+.38*exp(-((f-4)/2.9)**2))*(.19+bell(t)**1.4),
                     lambda t:4*l**.78*bell(t)**.89,phase=j+f*.12)
            if u>=0:
                curve(b,[(x,z),(x,z+.31),(x,z+h*.6),(x,top)],.139,3.3,l,phase=j+f*.07)
                ring(b,x,z,.13+.22*(1-exp(-u/4)),.079*l,3.2*l,.26,j-f*.04)
                b.star(x,z,.47*l,6*l,.07,.79)
    b.star(0,y,.98*sat((34-f)/6),6*a**.5,.08,.61)

lk.run({'tear':tear,'puddle':puddle,'geyser':geyser,'wave':wave,'weep':weep})
