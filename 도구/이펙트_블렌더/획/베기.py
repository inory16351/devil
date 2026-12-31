import sys, os
sys.path.insert(0,os.path.dirname(__file__))
from vfx import *


def slash(f):
    path = arc(2.68,2.85,pi*1.21,-pi*1.33,.72,(0,-.31,0))
    stroke(path,lambda u:.36+.79*ease(u,1.35),f,seed=2,side=-1)
    sparks(path,f,10,17)
    impact((-1.8,1.83,3),(3.93,1.83,3),f)


def claw(f):
    for i in (1,-1,0):
        age = f-abs(i)
        def path(u):
            x = -2.92+5.91*(1-(1-u)**1.72)-.56*u**7
            y = 2.43-2.67*u-2.96*u*u
            return Vector((x*(1-.19*abs(i))+1.04*i,y*(1-.31*abs(i))+.98*i,0))
        if not i:
            wind(path,lambda u:(.45+.68*ease(u)-.45*u**4)*ease((f+.5)/3),f,7)
        stroke(path,lambda u:(.21+.47*ease(u))*(1-.15*abs(i)),age,
               seed=5+i,side=1,breeze=False)
        sparks(path,age,3,31+i)
    impact((-1.85,2.5,2),(3.75,-1.98,2),f)


if __name__=='__main__':
    render({'slash':slash,'claw':claw})
