import os,sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from kit import *
from fx_A import flow,mix
from fx_C import bez

def clash(f):
    t,w,a=phase(f)
    push=smooth(4,12,f)
    melt=smooth(12,24,f)
    shift=.5*push+3.25*smooth(12,36,f)
    w*=1-.17*push*(1-melt)
    hot=1-smooth(4,10,f)
    scale=[.66,.95][f] if f<2 else 1
    def point(x,y,z):
        return (-1.3+shift+scale*(x+1.3)*(1-.53*melt)-.57*(f==0)-.19*(f==1),
                y*scale*(1-.96*melt)-.63*melt-.34*(f==0),z)
    def stroke(fn,width,h,z,flash=0,opacity=1):
        sweep(f,lambda u:point(*fn(u),z),lambda u:width(u)*scale*w,
              start=-.1,end=1.1,fray=0,n=64,wind=0,cup=.04,
              heat=h*(1-.78*smooth(5,24,f)),flash=flash,
              alpha=a*opacity*(1-smooth(15,23,f)),seed=z)
    if f:
        for side in (1,-1):
            top=side>0
            def spine(u):
                x=bez(u,-2.32,-1.85,1.33 if top else .94,3.3 if top else 2.3)
                y=bez(u,.74,3.74 if top else 3.06,1.52 if top else 1.59,1.2 if top else 1.4)
                return Vector(point(x-.21*push*u,side*y+.35*push*u+.22*u**12,0)).lerp(
                    Vector((-2.4+shift+(6-shift)*u,-.61-.4*u,0)),melt)
            def radius(u):
                return scale*w*(.76 if top else .62)*(1-u)**.78
            def edge(u,v):
                d=spine(u+.0001)-spine(u-.0001)
                return spine(u)+Vector((d.y,-d.x,0)).normalized()*side*v*radius(u)
            sweep(f,spine,lambda u:2*radius(u),heat=.88-.64*t,alpha=a,
                  start=-.1,end=1.1,wind=.14,n=160)
            sweep(f,lambda u:edge(u,.68)+Vector((0,0,.4)),lambda u:.54*radius(u),
                  heat=1-.65*t,flash=1*hot,alpha=a,start=-.1,end=1.1,wind=0)
            for i in range(6):
                def band(v):
                    u=.07+.072*i+.031*sin(pi*v)
                    return edge(u,2*v-1)+Vector((0,0,.52))
                sweep(f,band,lambda v:(.23-.024*i)*w*sin(pi*v)**.45,
                      heat=.79-.48*t,alpha=a*(1-melt),wind=0,n=32)
        for i in range(-3,4):
            stroke(lambda u:(-3.72+.18*(i%3)+1.8*u,.49*i*(1-.56*u)+.14*sin(5*u+i)),
                   lambda u:.97*u**.55,.57,.64+.03*i)
        stroke(lambda u:(-3.32+2.03*u,0),lambda u:2.66*sin(pi*u*.81)**.47,.23,.9)
    for side in (-1,1):
        if f:
            stroke(lambda u:(-3.48+2.14*u,side*(1.09-.59*u+.19*sin(pi*u))),
                   lambda u:1.06*sin(pi*u)**.5,.61,1.1)
        stroke(lambda u:(-3.01+1.7*u,side*(.84-.75*u)),
               lambda u:.65*sin(pi*u)**.45,.46,1.3)
        stroke(lambda u:(-2.65+1.09*u,side*(.77-.48*u-.1*sin(pi*u))),
               lambda u:.24*sin(pi*u)**.68,1,1.5,.96*(1-melt))
    if f:
        stroke(lambda u:(-1.31-.22*(2*u-1)**4,2.12*(u-.5)),
               lambda u:.22*sin(pi*u)**.34,1,1.7,hot)
        if f<10:
            for i in range(-3,4):
                stroke(lambda u:(-1.42+(.51+.18*cos(1.6*i))*u,i*(.23+.044*u)),
                       lambda u:.29*(1-u)**.74,1,1.8,.35,hot*.77)
def fabric(f,wind):
    p=Paint()
    u,v,_=p.n('SeparateXYZ',p.n('TexCoord').outputs['UV']).outputs
    coord=p.n('CombineXYZ',p.mad(u,1.2,-.06*f),p.mul(v,25),4).outputs[0]
    grain=p.n('TexNoise',coord,None,1,.8,.4).outputs[0]
    fold=p.op('SINE',p.mad(v,21,p.mul(u,2)))
    h=p.mad(p.ramp(fold,.1,1),.16,p.mad(p.ramp(grain,.46,.62),.15,.018))
    h=p.op('MAXIMUM',h,p.ramp(v,.953,.979))
    dry=smooth(5,27,f)
    a=p.mad(p.ramp(grain,.39,.6),.07+.6*dry,.93-.6*dry)
    return p.finish(p.mad(h,0 if f==1 else (1-.7*dry)*(.52 if wind else 1),.94 if f==1 else 0),
                    p.mul(a,phase(f)[2]*(.24 if wind else 1)))

def dash(f):
    t,w,a=phase(f)
    if f==0:
        sweep(f,lambda u:(-3.59+1.23*u,.12*sin(4*u),0),lambda u:.52*sin(pi*u)**.68,heat=.55)
        return
    dive=smooth(12,34,f)
    pull=smooth(3,31,f)
    s=[.19,.76][f] if f<2 else 1
    front=-3.55+6.7*s+.32*pull
    def pos(x,y,z):
        return (front+(x-3.15)*s*(1-.32*dive),y*w*(1-.85*dive)-1.25*dive,z)
    n,m=92,100
    faces=[(i,i+m+1,i+m+2,i+1) for i in range(n*(m+1)) if i%(m+1)!=m]
    def cloth(u,v,wind=0):
        index=min(3,int(v*4))
        q=v*4-index
        hem=mix([-2.41,-3.48,-2.91,-3.32,-2.88,-2.95][index],
                [-3.48,-2.91,-3.32,-2.88,-2.95][index],q)
        hem+=1.05*sin(pi*q)**.64
        x=mix(mix(hem,.94,pull),2.69-1.43*v-.29*sin(pi*v),u)
        wave=.39*sin(6.8*u-.115*f+v*1.1)*(1-u)
        y=mix(-1.63+.84*u+.48*u*u,.94+.31*u+.19*sin(6*u),v)+wave
        y+=.039*sin(21*v+2*u)*(1-u)+wind*.52*(v-.6)
        return pos(x,y,.32*sin(21*v+2*u)-wind)
    for wind in (0,1):
        verts=[];uv=[]
        for i in range(n+1):
            u=i/n
            for j in range(m+1):
                v=j/m
                verts.append(cloth(u,v,wind))
                uv.append((u,v))
        mesh('Mantle',verts,faces,fabric(f,wind),uv)
    def light(u):
        q=.075+.675*u
        return Vector(cloth(q,.52+.103*sin(q*9-.14*f)))+Vector((0,0,.14))
    sweep(f,light,lambda u:.098*w*(1-dive)*sin(pi*u)**.47,heat=1-.74*pull,
          flash=.94 if f==1 else .89,wind=.12,alpha=a,fray=0)
    # Hood opening recedes beneath the overhanging peak.
    verts=[];uv=[]
    for i in range(n+1):
        u=i/n
        for j in range(m+1):
            v=j/m
            x=mix(.12,bez(v,2.69,2.33,2.89,3.22),u)
            high=bez(u,1.11,1.28,3.83,1.48)
            low=bez(u,1.11,-.59,-.91,-.31)
            y=mix(low,high,v)
            verts.append(pos(x,y,.57+.32*sin(pi*v)*sin(pi*u)))
            uv.append((u,v))
    paint=Paint()
    u,v,_=paint.n('SeparateXYZ',paint.n('TexCoord').outputs['UV']).outputs
    rim=paint.ramp(v,.925,.978)
    edge=paint.mad(u,1,paint.mul(v,-.17))
    edge=paint.mad(paint.op('SINE',paint.mul(v,pi)),.095,edge)
    def band(x,c,width):
        return paint.ramp(paint.op('ABSOLUTE',paint.mad(x,1,-c)),width,.003)
    h=paint.mul(band(edge,.824,.049),.49)
    h=paint.op('MAXIMUM',h,paint.mul(band(edge,.748,.052),.19))
    h=paint.op('MAXIMUM',h,paint.mul(band(v,.11,.095),.21))
    h=paint.mul(h,paint.ramp(u,.23,.55))
    h=paint.op('MAXIMUM',rim,h)
    mesh('Cowl',verts,faces,paint.finish(paint.mad(h,0 if f==1 else 1-.72*pull,.96 if f==1 else .025),a),uv)
if __name__=='__main__':run(globals())
