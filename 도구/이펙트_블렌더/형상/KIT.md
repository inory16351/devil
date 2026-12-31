# Blender 4.0.2 effect kit

Place the effect script beside kit.py. Run from this directory.

```sh
blender -b --factory-startup -t 1 -P fx_P.py -- slash preview 192 0,1,2,3,5,8,12,16,20,24,28,32
blender -b --factory-startup -t 1 -P fx_P.py -- slash out
../ve/bin/python check.py slash out/slash
```

The output argument is the parent folder. Default output is 36 RGB PNG files at 384 square, numbered 00 through 35 inside the effect folder. Run `bash bake.sh out` for all three P effects, then `../ve/bin/python sheet.py out` for final.png. Any other folder argument to bake.sh selects the 192 preview subset.

## One callback per effect

```python
import os, sys, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kit as k

def hit(f):
    t, w, a = k.phase(f)
    def spine(u):
        return (-2 + 5*u + .4*t, .32*math.sin(4*u), .2*u)
    k.sweep(f, spine, lambda u: w*(.15 + 1.2*math.sin(math.pi*u)),
            twist=lambda u: .65*u, cup=.21, start=.87*t**1.2,
            end=[.23,.77][f] if f<2 else 1, alpha=a,
            heat=1-.55*k.smooth(4,25,f), focus=.8)

if __name__ == '__main__':
    k.run({'hit': hit})
```

Each callback builds a fresh scene of meshes for frame f at 60 fps. Camera looks along −Z. Positive Z comes forward. The view spans ±4 in XY. Keep the shell inside ±3.8. The hit is at the origin and travel goes right. Use f directly for scrolling. phase returns normalized recovery time t from frame 3 to 35, width multiplier w and final opacity a. Adjust travel and reveal per silhouette and verify with check.py. smooth(lo,hi,x) is clamped smoothstep.

## Sweep controls

* spine(u) supplies XY or XYZ. Give it a nonzero XY tangent throughout. Sample at roughly equal distances for even grain. Width is full span in world units. Width, twist in radians and cup as a fraction of width accept numbers or functions of u. The surface rises by cup × width in the middle. Set n and k for longitudinal and transverse subdivisions, default 180 and 14.
* U runs from 0 to 1 along the spine. V increases to the left of travel. A clockwise arc puts the hot blade outside. The dark side is V near zero. wind sets opacity of a wider recessed copy, default .32. Zero disables it. sweep returns the main object. Put shared transforms into the spine so the shell follows.
* start and end are UV limits. Increase start to retrieve the tail. For two arms move both toward .5. fade controls tail softness, fray varies the head by grain, bias slants the head. For closed loops use start=-.1, end=1.1, fray=0 to avoid end fades. Procedural noise is not periodic at the seam.
* heat scales temperature, alpha scales coverage, flash lifts the cold tones toward white and focus concentrates extra heat at a chosen U. Change seed between strokes. The two noise scales scroll down U with a 25-fold stretch in UV space. Avoid animating seed.
* Raw Cycles emission stores heat × coverage in red and coverage in green. Transparent transmission attenuates layers behind each surface. The compositor replaces blue with two Gaussian blurs of the hot mask. Decode heat as R/max(G,epsilon) before applying the palette. Add the bloom separately.

## Solid forms

Use these inside a callback. Dimensions are local half-extents before XYZ Euler rotation. The cone tip points up local Z. Assemble a nail with a cylinder cap. Wax is an ellipsoid. All use world normal shading, with bevel width in scene units. Pass alpha and heat explicitly for animation.

```python
from math import pi
rot = (0, pi/2, 0)
k.solid('nail', (0,0,0), (.19,.19,1.5), rot, bevel=.02)
k.solid('coin', (-1.5,0,0), (.38,.38,.10), rot)
k.solid('coin', (1,1,.4), (.65,.65,.11), (.6,.3,0))
k.solid('wax', (0,-1,0), (1.1,.4,.3), bevel=0, heat=.6)
k.horn(lambda u: (-1+u*u, 2*u, .2*u), lambda u: .36*(1-u), bevel=.012)
```

Horn uses closed circular sections along an XYZ curve with nonzero XY tangent. For an existing unpainted mesh object use k.shade(obj, heat=.85, alpha=1, bevel=.03). Apply nonuniform scale first. Use k.solid('block', loc, scale) for a bevelled box.
