from functools import lru_cache
import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from kit import *

def mix(a,b,t): return a+(b-a)*t

def curve(points,u):
    x=sat(u)*(len(points)-1)
    i=int(x)
    q=x-i
    a,b,c,d=[Vector(points[max(0,min(len(points)-1,i+j))]) for j in (-1,0,1,2)]
    return b+.5*q*(c-a+q*(2*a-5*b+4*c-d+q*(3*(b-c)+d-a)))

# 움직이는 결 위에 날과 심지를 따로 올린다
def dye(f,kind,wind):
    p=Paint()
    u,v,_=p.n('SeparateXYZ',p.n('TexCoord').outputs['UV']).outputs
    def noise(freq):
        xyz=p.n('CombineXYZ',p.mad(u,freq/24,-.071*f),p.mul(v,freq),2.7).outputs[0]
        return p.n('TexNoise',xyz,None,1,.6,.4).outputs[0]
    def band(x,c,w):
        return p.ramp(p.op('ABSOLUTE',p.mad(x,1,-c)),w,w*.48)
    def high(*xs):
        h=xs[0]
        for x in xs[1:]: h=p.op('MAXIMUM',h,x)
        return h
    g=p.mad(noise(13),.64,p.mul(noise(34),.36))
    ink=p.ramp(g,.42,.61)
    y=p.mad(noise(5),.12,p.mad(v,1,-.06))
    h=p.mad(p.ramp(g,.49,.63),.44,.018)
    h=high(h,p.mul(band(y,.933,.047),.923),p.mul(band(y,.055,.032),.57),
           p.mul(band(y,.791,.019),.6))
    if kind=='clash':
        rib=p.mad(u,37,p.mad(p.mul(v,v),-3.9,-.07*f))
        ridges=p.ramp(p.op('COSINE',rib),.68,.99)
        h=high(h,p.mul(ridges,p.mad(v,.69,.046)),p.mul(band(u,.025,.086),band(v,.53,.39)))
    if kind=='flow':
        h=high(h,p.mul(band(u,.85,.18),p.ramp(v,.54,.81)))
    if kind=='dash':
        face=p.mad(u,3.05,-2.94)
        distance=p.op('ADD',p.mul(face,face),p.mul(p.mad(v,1,-.45),p.mad(v,1,-.45)))
        h=p.mul(h,p.ramp(distance,.093,.112))
        h=high(h,p.mul(band(distance,.117,.029),.72))
        line=p.mad(p.op('SINE',p.mad(u,8,-.13*f)),.12,.5)
        h=high(h,p.mul(band(p.op('SUBTRACT',v,line),0,.035),p.ramp(u,.96,.9)))
    t,w,a=phase(f)
    dry=smooth(5,27,f)
    alpha=p.mad(ink,.14+.55*dry,.86-.55*dry)
    if wind:
        alpha=p.mul(alpha,p.mul(.32,p.ramp(v,.99,.78)))
        h=p.mul(h,.56)
    flash=.91 if f==1 else 0
    heat=1-.67*smooth(4,26,f)
    return p.finish(p.mad(h,heat*(1-flash),flash),p.mul(alpha,a))


# 타원 단면의 앞뒷면과 잔상
def body(f,kind,point,lo,hi,n=128,m=40):
    for wind in (True,False):
        verts=[]; uv=[]; faces=[]
        for i in range(n+1):
            s=i/n
            for j in range(m):
                theta=tau*j/m
                v=.5-.5*cos(theta)
                u=mix(lo,hi,s)
                x,y,z=point(u,v,sin(theta),1.29 if wind else 1,s)
                if f<2:
                    if kind=="clash":
                        x+=.23*(2*v-1)**2*s**5
                    else:
                        x-=.45*(2*v-1)**2*s**5
                verts.append((x,y,z-1.6*wind))
                uv.append((u,v))
                if i<n:
                    l=i*m+j; r=i*m+(j+1)%m
                    faces.append((l,r,r+m,l+m))
        mesh(kind,verts,faces,dye(f,kind,wind),uv)

def clash(f):
    t,w,a=phase(f)
    release=smooth(4,25,f)
    for sign in (-1,1):
        size=1 if sign==1 else .76
        pts=[(0,0),(-1.72,.03),(-2.31,1.39),(-1.13,2.47),(.85,2.49),(2.33,1.65),(2.63,.36),(1.54,-.12),(.85,1.18)]
        if sign<0:
            pts=[(0,0),(-1.52,.48),(-1.85,2.03),(-.77,3.23),(.71,3.17),(1.49,2.14),(1.11,1.21),(.2,1.11),(-.4,2.18)]
        lo=.59*t**1.4
        @lru_cache(None)
        def path(u):
            x,y=curve(pts,u)
            return Vector((mix(x,-1.8+5*u,release)+(.16*sin((f-3)*.32)-.05)*u,
                           mix(sign*y*size*smooth(lo,lo+.19,u),-.18-1.26*u+.24*(t-.7)+sign*.13*sin(pi*(u-lo))*(1-smooth(17,27,f)),release)-.28*t))
        def point(u,v,b,scale,s):
            c=path(u).copy()
            d=(path(u+.0001)-path(u-.0001)).normalized()
            side=Vector((-d.y,d.x))*sign
            r=size*w*(.95*(1-u)**.61+.024)*(.94+.094*cos(37*u-3.9*v*v-.07*f))
            r*=smooth(0,.10,s)**.38*smooth(1,.87,s)**.4
            c+=side*(2*v-1)*r*scale
            return (*c,b*r*.7+.28*u+sign*.04)
        body(f,'clash',point,lo,[.12,.68][f] if f<2 else 1)

def flow(f):
    t,w,a=phase(f)
    def point(u,v,b,scale,s):
        ridge=sin(22*u-.39*f)
        x=-3.7+7.1*u+.22*t-.17*(1-smooth(1,4,f))*u+.29*(v-.5)*smooth(.68,.88,u)*smooth(1,.91,u)
        r=(.144+.62*u**1.38)*smooth(1,.877,u)**.43*w*(1-.23*t)*smooth(0,.12,s)**.43
        y=-.39-.14*sin(13*u-.72-.27*f)+.33*u+1.27*t*u**4
        y+=r*((2*v-1)*scale+v*v*.42*ridge)
        return (x,y,r*(.58*b+.21*sin(9*u-.24*f+v*4)))
    body(f,'flow',point,.87*t**1.22,[.19,.78][f] if f<2 else 1)

def dash(f):
    t,w,a=phase(f)
    profile=[(-3.61,.35,1.52),(-2.54,.08,1.41),(-1.58,-.35,1.23),(-.5,-.42,.99),(.52,-.09,.70),(1.28,.52,1.03),(1.78,1.06,1.46),(2.54,.86,1.52),(3.01,.52,1.13)]
    def point(u,v,b,scale,s):
        tear=(.5+.5*cos(19*v+1.3*sin(5*v)))**2.23
        q=u+.22*tear*(1-s)**3*(1-t)**2
        x,y,r=curve(profile,q)
        x+=.27*t-.18*(1-smooth(1,5,f))*q
        y+=.19*sin(9*q-.26*f)-2.07*t*q
        r*=w*scale*(smooth(.95,1,s)*(-.9)+1 if f<2 else 1-.91*smooth(15,35,f)*s**4)
        y+=r*(1-.78*smooth(23,35,f))*(2*v-1+.135*sin(8*q+6*v-.22*f))
        x+=smooth(.79,1,q)*((.57*(v-.52))*(1-smooth(15,31,f))-.14*sin(pi*v)+.075*sin(3*pi*v))
        return (x,y,r*(-.29*smooth(.8,1,q)*sin(pi*v)+.37*b+.24*sin(16*v+6*q-.23*f)))
    body(f,'dash',point,.88*t**1.15,[.23,.72][f] if f<2 else 1,m=72)

if __name__=='__main__': run(globals())
