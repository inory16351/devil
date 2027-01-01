import os,sys
from math import sin,cos,pi,exp
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import lk

def sat(x):
    return min(1,max(0,x))

def bell(t):
    return max(0,sin(pi*t))

def mix(a,b,t):
    return a+(b-a)*t

def curve(a,b,c):
    return lambda t: tuple(mix(mix(x,y,t),mix(y,z,t),t) for x,y,z in zip(a,b,c))

def ring(b,x,y,w,p,cy=0):
    b.ribbon(lambda t:(x*cos(2*pi*t),cy+y*sin(2*pi*t)),w,p,n=160,phase=-b.f*.07)

def remnant(b,f,x,y):
    k=bell(sat((f-23)/11))
    b.star(x,y,.98*k,7*k,.22,.32)

def grasp(b,f):
    rise=[.108,.49,.87][f] if f<3 else 1
    curl=sat((f-3)/2)
    sink=sat((f-9)/15)**1.5
    a=sat((29-f)/23)*rise**.45
    base=-2.5
    ring(b,3.15-.6*sink,.52,.11*a,1.25*a,base)
    for i in range(5):
        j=i-2
        h=[2,3.45,4.65,4,2.8][i]
        def point(x,y,u,v):
            return (mix(x,u,curl),base+mix(y,v,curl)*rise * (1-.74*sink))
        root=point(j*.11,0,j*.32,0)
        joint=point(j*.59,h*.56,j*.62,1.82)
        knuckle=point(j*1.08,h*.81,j*.65,3.57-.19*j*j)
        end=point(j*1.37,h,j*.59-.16,2.22-.09*j*j)
        tip=point(j*1.37+.59+.28*j-(.39 if i==0 else 0),h+1.19-.23*j*j,j*.33,1.15-.06*j*j)
        hook=point(j*1.37+.04+.28*j,h+1.08,j*.59-.21,1.53-.09*j*j)
        if i==0:
            def fold(p,x,y):
                return mix(p[0],x,curl),mix(p[1],base+y*(1-.74*sink),curl)
            knuckle=fold(knuckle,-1.6,1.62)
            end=fold(end,-1.17,1.18)
            hook=fold(hook,-.8,.85)
            tip=fold(tip,-.32,1.36)
        k=a*sat((25-i*.64-f)/12)
        for r,q in zip([root,joint,knuckle],[joint,knuckle,end]):
            for d in [-1,0,1]:
                path=curve(r,((r[0]+q[0])/2,(r[1]+q[1])/2),q)
                b.ribbon(lambda t:(path(t)[0]+d*.181*k*(1-.32*bell(t)),path(t)[1]),
                    lambda t:k*(.62 if not d else .24)*(1-.48*bell(t)),
                    lambda t:k*(1.05 if not d else 1.78)*(1-.57*bell(t)),n=16)
            b.star(*q,.47*k,6*k,.09)
        nail=curve(end,hook,tip)
        b.ribbon(nail,lambda t:k*.78*(.68+bell(t))*(1-t)**.92,5.4*k,.04,.31)
    flash=exp(-max(0,f-3)/3)*rise
    b.star(0,base,2.1*flash,10*flash,0,.48)
    for j in range(-4,5):
        b.ribbon(lambda t:(j*.48*t,base+t*(1.8-.24*abs(j))),lambda t:.49*flash*(1-t),lambda t:3.4*flash*(1-t),n=18)
    remnant(b,f,0,base)


def rake(b,f):
    s=[.18,.5,.91][f] if f<3 else 1
    g=1-exp(-max(0,f-3)/10)
    x,y=-2.17*s-.22*g,2.84*s-.19*g
    for i in range(5):
        k=sat((22+i*1.35-f)/19)*s**.6
        arc=curve((x,y),(x+s*(.65+i*.65),y-s*(2.2-i*.27)),
                  (x+s*(.72+i*.99+.36*g),y-s*(6.08-.17*(i-1)**2)))
        for j in [0,-1,1]:
            a=k if not j else k*k
            def path(t):
                u,v=arc(t*(1-.76*sat((f-11)/17)))
                return u+j*.097*bell(t)*a,v
            b.ribbon(path,lambda t:(.33 if not j else .081)*a*(.36+bell(t))*(1-t)**.77,
                lambda t:(5 if not j else 1.3)*a**.6*(1-t*t),skew=.32,phase=i+j*.32-f*.103)
    k=s*exp(-max(0,f-3)/5)
    b.star(x,y,1.39*k,11*k,.09,.59)
    b.star(x,y,1.11*k,8*k,.12,angle=.78)
    k=bell(sat((f-21)/13))
    b.ribbon(curve((x,y),(x+.61,y-.14),(x+.85,y-1.28)),lambda t:.19*k*bell(t),4*k)


def scream(b,f):
    r=3.43*(1-.7*(1-sat(f/9))**4.6)
    k=min(.43+.19*f,sat((27-f)/24))
    ring(b,r,r/2,.43*k**1.74,4.3*k)
    for side in [-1,1]:
        def sweep(t):
            u=1.78+1.44*t-f*.116
            return side*r*cos(u),side*(r*.5+.27*k*bell(t))*sin(u)
        b.ribbon(sweep,lambda t:.153*k*bell(t),lambda t:2.8*k*k*bell(t),skew=.21)
        for i in range(-5,6):
            theta=i*.242+.044*sin(f*.14)*side
            x,y=r*sin(theta),side*r*.5*cos(theta)
            a=k*sat((28-abs(i)*1.1-f)/12)
            h=(.98 if i%3==0 else .46 if i%2==0 else .29)*r/3.43*a**.45
            tooth=curve((x,y),(x*.946,y-side*h*.43),(x*(1-.18*a**.5),y-side*h))
            b.ribbon(tooth,lambda t:1.29*a*(1-t)**1.54,lambda t:5*a*(1-t**5),n=24)
        b.star(0,side*r*.5,1.04*k**3,7*k,aspect=1.4)
    a=bell(sat((f-19)/15))
    b.ribbon(lambda t:(r*cos(t*.91-.38+f*.013),r*.5*sin(t*.91-.38+f*.013)),
             lambda t:.19*a*bell(t),lambda t:4*a*bell(t))


def stalk(b,f):
    reach=[.17,.61,.93][f] if f<3 else exp(-((f-3)/12)**1.68)
    curl=sat((f-3)/5)
    x=-3.2+4.69*reach
    a=sat((28-f)/24)*reach**.38
    size=reach**.65
    for j in range(-3,4):
        def arm(t):
            return mix(-3.2,x,t),j*size*(.101*t**4+.22*bell(t)*t*t)
        b.ribbon(arm,lambda t:a*(.34+1.02*t**6 if not j else .064+.21*t**7),
                 lambda t:a*(4.1 if not j else .86+1.2*t**6),phase=j-f*.14)
    for i in range(-2,3):
        h=i*size
        wrist=(x-.43*size,0)
        joint=(x+size*(.8-.063*i*i),h*mix(.52,.36,curl))
        tip=(x+size*mix(1.99-.15*i*i,.18,curl),h*mix(.63,.21,curl)-.22*size)
        c=(x+size*mix(1.72-.17*i*i,1.43,curl),h*mix(.83,.41,curl))
        b.ribbon(curve(wrist,(x+.23*size,h*.041),joint),
                 lambda t:a*(.86-.46*t),3.6*a,n=30)
        b.ribbon(curve(joint,c,tip),lambda t:a*.47*(1-t**2),lambda t:4.4*a*(.62+.38*sat(t*6)),skew=.35,n=32)
    k=bell(sat((f-19)/15))
    b.star(-3.16,0,.53*k,7*k,.12,1.26)
    b.ribbon(lambda t:(-3.16+2.34*k*t,0),lambda t:.093*k*(1-t),3*k)


def gloom(b,f):
    r=3.43-1.19*sat(f/5)**.84-.35*(1-exp(-max(0,f-5)/8))
    k=min(.32+.17*f,sat((24-f)/19))
    ring(b,r,r/2,.54*k**1.47,5.1*k)
    for i in range(8):
        u=i*pi/4
        h=k**2
        b.star(r*cos(u),r*.5*sin(u),h*(1.07 if i%2 else 1.34),11*h,.05,.34,u)
    for side in [-1,1]:
        a=sat((f-5)/2)*sat((34-f)/16)
        length=(1.56-.19*sat((f-7)/11))*a**.32
        def eye(t):
            return side*(.212+length*t),-.31+.66*t**1.32*a**.42
        b.ribbon(eye,lambda t:.52*a**1.13*bell(t)**1.49*(1.22-.75*t),
                 lambda t:5.2*a**.72*bell(t)**.29,skew=.5-side*.11)

lk.run(dict(grasp=grasp,rake=rake,scream=scream,stalk=stalk,gloom=gloom))
