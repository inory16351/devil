import sys, os, random
from math import sin, cos, pi, exp

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi * t))


def motion(f):
    age = max(0, f - 3)
    return (
        ([0.4, 0.77, 0.99][f] if f < 3 else 1),
        1 - exp(-age / 9),
        max(0, f - 11) / 22,
    )


def life(f, end=27):
    return [0.32, 0.68, 1][f] if f < 3 else sat((end - f) / (end - 3))


def flash(f):
    return [0.25, 0.45, 1][f] if f < 3 else exp(-0.18 * (f - 3))


def blade(b,path,w,p,a,phase,sk=.28):
    if a>0:
        b.ribbon(path,lambda t:w*a**1.12*bell(t)**.78,
                 lambda t:p*a**.69*bell(t)**.67,skew=sk,phase=phase-b.f*.105)

def fang(b,path,width,a,phase,power=1):
    # Parallel filaments converge at the point, with one hotter cutting edge.
    if a<=0:
        return
    for j in range(-3,4):
        def line(t):
            return path(t,j*width*.123*(1-t)**.93*a)
        b.ribbon(line,lambda t:width*a*(1-t)**.93*(.52 if j else .68),
                 lambda t:(1.88 if not j else .64)*power*a**.63*sat(t*9)**.45*sat((1-t)*12)**.32,
                 phase=phase+.31*j-b.f*.11,n=32)


def bite(b,f):
    _,g,h=motion(f)
    gap=[2.67,1.66,1.06][f] if f<3 else 1.04+.37*g
    rng=random.Random(52)
    for s in [-1,1]:
        def jaw(u):
            return gap*bell(u)**.86*(1+.27*sin(pi*(u-.5)))+.22*(2*u-1)**4
        for j in range(12):
            d=[0,.11,-.07][j] if j<3 else rng.uniform(.18,.69)
            start=0 if j<3 else rng.uniform(0,.42)
            end=1 if j<3 else rng.uniform(.63,1)
            def path(t):
                u=start+(end-start)*t*(1-.51*g)
                return -3.51+7*u,s*(jaw(u)+d*bell(t))
            blade(b,path,[.65,.16,.11][j] if j<3 else .092,
                  [2.53,1.12,.86][j] if j<3 else .85,life(max(1,f),29-j),j,.5-.23*s)
        for i,(u,length,w) in enumerate([
                (.19,.44,.47),(.31,.83,.68),(.44,.61,.6),(.55,1.32,.79),
                (.685,1.66,.87),(.818,1.52,.76),(.915,.49,.39)]):
            u=(u+.033*s)*(1-.45*g)
            x=-3.51+7*u
            y=jaw(u)+.025
            length*=1-.48*g
            def tooth(t,d):
                return (x+length*(.135*bell(t)-(.17+.45*g)*t)+d,
                        s*(y-length*t+(jaw(u+d/7)-jaw(u))*(1-t)**3))
            fang(b,tooth,w*1.12,life(max(2,f),26-1.65*i),i)
    k=0 if f<2 else flash(f)
    b.star(.23*g,0,3*k,2*k,angle=.68)
    b.star(.23*g,0,(1.42+1.02*k)*sat((34-f)/6),5*life(f,34)**.48 if f>=2 else 0,aspect=1.1)


def maw(b,f):
    _,g,h=motion(f)
    k=flash(f) if f>=2 else 0
    # Keep the rim independent of the closing teeth.
    for j in range(18):
        ang=j*pi/9+.32*g
        def rim(t):
            a=ang+(t-.5)*(.68-.24*h)
            return 3.42*cos(a),1.71*sin(a)
        blade(b,rim,.29,1.32+.6*cos(ang*5),life(max(1,f),34),j)
    for i in range(14):
        ang=(i+.5)*pi/7+.052*g
        x,y=3.41*cos(ang),1.705*sin(ang)
        size=[.33,.63,.77,1.06,.82,.59,.29,.44,.47,.88,1.03,.76,.55,.32][i]
        reach=[.12,.53,1][f] if f<3 else 1.03-.98*(1-exp(-(max(0,f-4)/8.5)**1.8))
        a=life(f,23+3*sin(ang*5))
        def tooth(t,d):
            u=t*reach*size
            v=ang+d/3.41
            return (3.41*cos(v)*(1-u)+.21*bell(t)*reach*sin(ang),
                    1.705*sin(v)*(1-u**1.24))
        fang(b,tooth,1.16,a*.92,i,.74)
        if y>.5:
            def flame(t):
                return x+.16*t-.13*bell(t),y+.76*t*size*(1-g)
            blade(b,flame,.72,1.83,a**1.5,i)
    b.star(0,0,3.54*k,9*k,angle=.77)
    b.star(0,0,2.2*k,7*k,angle=-.37)


def tongue(b,f):
    rng=random.Random(71)
    age=max(0,f-4)
    pull=1-exp(-(age/11.5)**1.65)
    reach=[.38,.96,1][f] if f<3 else 1-.74*pull
    curl=[.91,.07,.9][f] if f<3 else exp(-(age/5)**2)
    amp=reach*(1-pull)*(1.4 if f==0 else 1)
    x=-3.42
    for j in range(24):
        d=[0,.1,-.12][j] if j<3 else rng.uniform(-.62,.61)
        a=life(f,30 if not j else rng.uniform(15,27))
        def sweep(t):
            u=min(1,t/.78)
            v=max(0,(t-.78)/.22)
            y=-.72*sin(1.51*pi*u)*(.42+.95*u)
            if v:
                y=.72*1.37*cos(.01*pi)-.05*v-.99*curl*(1-cos(pi*v))*.58
            return (x+reach*(5.46*u+v*1.42+curl*(.79*sin(pi*v)-1.28*v)),
                    amp*(y+d*bell(t)*(1+.27*sin(9*t+j))))
        if a:
            w=[1.02,.24,.19][j] if j<3 else rng.uniform(.035,.165)
            p=[2.85,1.13,1.03][j] if j<3 else rng.uniform(.12,.66)
            b.ribbon(sweep,lambda t:w*a**.86*(1-.73*t)*sat(t*10)**.48*sat((1-t)*9)**.65,
                     lambda t:p*a**.68*(1-.42*t)*sat((1-t)*10),skew=.34,n=92,phase=j-f*.12)
    tx,ty=sweep(1)
    k=flash(f)*curl if f>=2 else 0
    b.star(tx,ty,.83*k,9*k)
    b.shard(tx,ty,-1.36*k,-.78*k,.074,4*k,.31)
    b.star(x,0,.55*life(f,34)**.24,10*life(f,34)**.5,aspect=.68)
    b.shard(x,0,4.4*reach,0,.103,2*life(f,34)**.5,0)


def ribs(b,f):
    s,g,h=motion(f)
    k=flash(f)
    span=[.17,.69,.96][f] if f<3 else 1
    for i,radius in enumerate([2.67,3.41,3.22,2.91,2.23]):
        y=(2-i)*(.55+.59*s)+.31*s
        a=life(f,26-i*.82)
        b.star(0,y,.58*a,5*a,aspect=.48)
        b.ribbon(lambda t: (0,y+.34*(t-.5)),lambda t:.47*a*bell(t),
                 lambda t:2.8*a*bell(t),n=12,phase=i-f*.1)
        for side in [-1,1]:
            length=radius*span+.12*g
            for j,d in enumerate([0,.073,-.095,.18,-.21]):
                fade=life(f,26-i*.82-1.8*j)*(1-.39*g**1.7)
                if fade<=0:
                    continue
                def path(t):
                    u=t+(1-t)*(.046*g+.54*h)
                    theta=u*pi/1.18
                    if u<.59:
                        x=length*sin(theta)
                        drop=.47*(1-cos(theta))
                    else:
                        theta=(u-.59)*6.48
                        x=length-.69*span*(1-cos(theta))
                        drop=.47+.42*sin(theta)
                    drop*=s
                    return side*x,y-drop+d*bell(t)
                w=[1.12,.132,.11,.087,.062][j]
                p=[2.03,.62,.51,.32,.31][j]
                b.ribbon(path,lambda t:w*fade*(1-t)**.68*sat(t*11)**.4,
                         lambda t:p*fade**.81*sat(t*13)**.6*sat((1-t)*4)**.62,
                         skew=.5-side*.22,phase=i*7+j-f*.12)
    a=life(f,30)
    def spine(t):
        return 0,.25*s+(t-.5)*(4.9+1.65*k)
    b.ribbon(spine,lambda t:.33*a*bell(t)**.65*(1+.25*cos(6*pi*(t-.5)*2)),
             lambda t:4.5*a*bell(t),phase=-f*.09)
    b.star(0,0,1.17*k,10*k)
    if f>=22:
        b.star(0,0,.8*bell((f-22)/12),7)


def hit(b,f):
    _,g,h=motion(f)
    rng=random.Random(16)
    k=flash(f)
    x=-2.46+.17*g
    scale=[.2,.68,.96][f] if f<3 else 1
    for i in range(4):
        y=[0,2.64,-2.35,.86][i]
        length=[6,5.62,5.38,4.45][i]*scale
        for j in range(11):
            d=[0,.12,-.15][j] if j<3 else rng.uniform(-.51,.49)
            a=life(f,31-i if not j else rng.uniform(14,26))
            end=1 if not j else rng.uniform(.56,.99)
            def ray(t):
                u=end*t*(1-.29*h)
                return (x+length*u,scale*(y*u*(1-.24*g)+(.045*y+d)*bell(u)))
            if a:
                w=[.91,.29,.2][j] if j<3 else rng.uniform(.034,.12)
                p=[5.25,1.51,1.16][j] if j<3 else rng.uniform(.33,1.15)
                b.ribbon(ray,lambda t:w*a**1.48*bell(t)**.75*(1-.43*t)*(1-.14*i),
                         lambda t:p*a**.79*(1-t)**.83,skew=.32,phase=i*11+j-.1*f)
    for i in range(15):
        r=rng.uniform(1.1,4.8)+.58*g
        slope=rng.uniform(-.44,.49)
        size=min(5.93-r,rng.uniform(.6,1.62))
        b.shard(x+r*scale,r*slope*scale,size*scale,size*slope*scale,.061,3.15*life(f,27-i*.63),.19)
    b.star(x,0,1.12*k,24*k,angle=.42)
    b.star(x,0,1.67*k,14*k,angle=.79)
    b.star(x,0,(.82+.28*k)*sat((34-f)/6),16*life(f,34)**.6,aspect=1.22+1.04*k)

lk.run(dict(bite=bite,maw=maw,tongue=tongue,ribs=ribs,hit=hit))
