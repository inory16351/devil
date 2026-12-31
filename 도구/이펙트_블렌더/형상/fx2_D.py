import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from vfx import *
from math import tau

from mathutils.geometry import tessellate_polygon
import vfx


def poly(c, p, alpha=1):
    global z
    z += 0.001
    verts, faces = batch.setdefault((c, alpha), ([], []))
    k = len(verts)
    pts = [Vector((x, y, z)) for x, y in p]
    faces.extend(tuple(k + j for j in tri) for tri in tessellate_polygon([pts]))
    verts.extend(pts)


def chip(x, y, a, l, w, c=3):
    if min(l, w) < 0.002:
        return

    def P(u, v):
        return x + l * u * cos(a) - w * v * sin(a), y + l * u * sin(a) + w * v * cos(a)

    b, h = P(-0.65, 0), P(0.52, 0.09)
    poly(0, [b, P(0.12, -0.56), h, P(0.2, 0.42)])
    poly(c, [b, P(0.23, 0.45), h])


def life(i, start=4):
    return max(
        0,
        1
        - clamp((f - start) / ((14 + i * 7 % 6 if start >= 15 else 24 + i * 7 % 8)))
        ** 0.78,
    )


def dust():
    for i, a in enumerate([1.31, 2, 2.68, 0.59, 3.27, 0.02, 3.97, 5.69, 4.89]):
        s = [0.7, 0.46, 0.86, 1.04, 0.62, 0.8, 1.1, 1.25, 0.54][i]
        k = life(i) ** 0.86
        if not k:
            continue
        r = reach * (1.99 + 0.36 * sin(i * 4)) + 1.0 * travel
        x, y = r * cos(a), (0.44 * r + 0.57 * travel) * sin(a) - fall * 0.59

        def P(u, v):
            u *= s * k * 1.13
            v *= s * k * 1.16
            return x + 0.89 * v * cos(a) - u * sin(a), y + 0.54 * v * sin(
                a
            ) + 0.56 * u * cos(a)

        hull = [
            (-1, -0.18),
            (-0.83, 0.46),
            (-0.48, 0.44),
            (-0.25, 1.19),
            (0.24, 0.91),
            (0.61, 0.48),
            (0.68, 0.21),
            (1.07, -0.16),
            (0.5, -0.57),
            (-0.32, -0.71),
        ]
        hole = ease((f - 4 - i % 3) / 11)
        poly(
            0,
            [
                P(*p)
                for p in hull[:8]
                + [(0.5, -0.57), (0.14, 1.06 * hole - 0.56), (-0.32, -0.71)]
            ],
        )
        poly(1, [P(*p) for p in hull[:6] + [(0.18, 0.31), (-0.33, 0.22)]])
        poly(2, [P(*p) for p in hull[2:5] + [(-0.19, 0.61)]])
        for j in [-1, 1]:
            X, Y = P(0.69 * j, 0.47 + 0.43 * travel)
            chip(
                X,
                Y,
                a + 0.64 * j,
                (0.71 + 0.39 * sin(i + j)) * k * (1 - 0.47 * travel),
                0.21 * k,
                2,
            )


def ring():
    for i in range(19):
        a = i * tau / 19
        k = life(i) ** 1.18
        if not k:
            continue
        d = 0.5 + 0.5 * sin(i * 13.75)
        b = a + 0.57 * travel * (0.5 + d)
        span = tau / 19 * (1.03 - (0.16 + 0.79 * d) * travel)
        width = (0.57 + 0.36 * d - 0.3 * sin(a)) * k

        def P(u, v):
            t = b + span * u
            return (3.49 * reach + 0.105 * travel - width * v) * cos(t), (
                2 * reach + (1.01 + 0.44 * d) * travel - width * v * 0.79
            ) * sin(t) - fall * 0.44

        def strip(c, u, v, h, j, alpha=1):
            pts = [P(u + (v - u) * m / 10, h) for m in range(11)]
            poly(
                c,
                pts + [P(u + (v - u) * m / 10, j(m / 10)) for m in range(10, -1, -1)],
                alpha,
            )

        if i % 4 in (1, 2):
            strip(3, -0.32, 0.84, 0.92, lambda u: 0.93 + 0.14 * (1 - u))
        strip(1, 0, 1, -0.13, lambda u: 1.2, 0.29)
        strip(0, 0, 1, 0.21, lambda u: 1.26 - 0.66 * u + 0.19 * sin(u * 8 + i))
        strip(2, 0, 1, 0, lambda u: 0.9 - 0.58 * u + 0.14 * sin(11 * u + i))
        strip(4, 0, 1, 0, lambda u: 0.12 + 0.23 * d + 0.08 * sin(6 * u))
        if i % 3 == 0:
            X, Y = P(0.25, -0.09)
            chip(X, Y, a + 1.57, (0.83 + 0.52 * d) * k, 0.13 * k)
        strip(3, 0.16, 0.92, 0.57, lambda u: 0.59 + 0.2 * u)
        poly(
            4 if i % 3 == 0 else 3,
            [P(0.06, 0.42), P(0.42, 0.36), P(0.25, 1.2 + 0.56 * (i % 3 == 0))],
        )


def crown():
    for i, (x, h, bend, w) in enumerate(
        [
            (-1.54, 1.72, -1.8, 0.54),
            (1.56, 2.49, 1.95, 0.63),
            (-1, 3.77, -1.69, 0.75),
            (1, 3.43, 1.77, 0.84),
            (-0.54, 4.75, -0.65, 0.92),
            (0.43, 5.94, 1.45, 1.1),
            (0, 1.89, 0.2, 0.66),
        ]
    ):
        k = life(i)
        if not k:
            continue
        fold = ease((f - 4 - i % 3) / 16)
        side = 1 if bend > 0 else -1
        tuck = clamp((f - 6) / (22 + i % 5))

        def P(t, v):
            t *= 1 - tuck**1.6
            sweep = sin(pi * t) * (0.34 + 0.12 * i % 0.38)
            return (
                x * (1 + 0.28 * fold)
                + bend * t * (1 - 0.24 * fold)
                + side * sweep
                + v * w * (1 - t**1.75) * k
            ) * reach * 0.93, -2.64 + h * t * reach * (
                1 - fold * 0.83
            ) - 0.56 * fall + 0.24 * v * k

        def blade(c, l, r):
            poly(
                c,
                [P(j / 18, l(j / 18)) for j in range(19)]
                + [P(j / 18, r(j / 18)) for j in range(17, -1, -1)],
            )

        blade(0, lambda t: -0.55, lambda t: 0.55)
        blade(2, lambda t: -0.38 + 0.38 * t, lambda t: 0.42)
        blade(4, lambda t: -0.32, lambda t: 0.01 + 0.14 * sin(5 * t))
        for j in range(2):
            u = 0.24 + 0.32 * j
            X, Y = P(u, side * 0.55)
            chip(
                X + side * (0.19 + 0.27 * travel),
                Y + (1.5 + j) * travel - 2 * fall,
                1.57 - side * (0.32 + 0.6 * j),
                (0.63 + 0.39 * sin(i * 5 + j)) * k * (1 - 0.53 * travel),
                0.31 * k,
                2 + j,
            )
    chip(0, -2.63 - 0.6 * fall, 0, 5.35 * life(1) * reach, 0.79 * life(1))


def harden():
    rows = [
        (-2.4, -1.55, -0.26, 1.49),
        (-1.69, -1.09, 0.39, 1.16),
        (-0.31, -0.97, -0.29, 1.24),
        (1.18, -0.84, 0.52, 1.35),
        (2.31, -0.76, -0.08, 1.26),
        (2.71, -0.52, 0.48, 1.07),
    ]

    def pt(j, m):
        y, *xx = rows[j]
        return xx[m], y + (0.28 * sin(7 * j + m * 4) if j else 0)

    for j in range(5):
        for m in range(2):
            i = j * 2 + m
            delay = i % 3
            k = clamp(1 - (max(0, f - 16 - delay) / (16 - delay + i % 4)) ** 1.23)
            if not k:
                continue
            t = ease((f - 16 - delay) / 18)
            p = [pt(j, m), pt(j, m + 1), pt(j + 1, m + 1), pt(j + 1, m)]
            cx, cy = [sum(v) / 4 for v in zip(*p)]
            a = t * (1 if m else -1) * (0.65 + j * 0.51 + 0.55 * sin(i * 4))

            def P(q):
                u, v = q[0] - cx, q[1] - cy
                return (
                    cx + a * 0.78 + k * (u * cos(a * 2) - v * sin(a * 2))
                ) * reach, -2.4 + (
                    cy + 2.4 + k * (u * sin(a * 2) + v * cos(a * 2))
                ) * reach + t * (
                    0.52 + 0.74 * sin(5 * i)
                ) - clamp(
                    (f - 16) / 18
                ) ** 2 * (
                    1 + j * 1.33
                )

            A, B, C, D = map(P, p)
            poly(0 if m else 2, [A, B, C, D])

            def lerp(U, V, s):
                return tuple(u + (v - u) * s for u, v in zip(U, V))

            poly(2 if m else 3, [A, lerp(B, C, 0.85 if m else 0.27), C, D])
            poly(2 if m else 4, [A, lerp(D, C, 0.4), D])
    # 녹은 윗면에서 흘러내리는 밀랍
    for i, (x, h, w) in enumerate(
        [(-0.68, 1.96, 0.28), (-0.19, 0.84, 0.21), (0.76, 1.43, 0.32)]
    ):
        k = 1 - ease((f - 11 - i) / 7)
        if k:
            y = 2.25
            l = h * k * (0.55 + 0.45 * ease((f - 2) / 10))

            def drop(u, v):
                return (x + u * w) * reach, -2.4 + (y + 2.4 - l * v) * reach

            poly(
                3,
                [
                    drop(u, v)
                    for u, v in [
                        (-0.68, 0),
                        (0.83, -0.11),
                        (0.21, 0.57),
                        (0.38, 0.91),
                        (0.12, 1),
                        (-0.32, 0.94),
                        (-0.34, 0.42),
                    ]
                ],
            )
            poly(4, [drop(-0.68, 0), drop(0.51, -0.07), drop(-0.19, 0.76)])
    for i in range(14):
        side = (-1) ** i
        k = life(i)
        t = ease((f - 1) / 16)
        chip(
            side * (1 + (0.52 + 1.77 * sin(i * 4) ** 2) * t),
            -2.34
            + (0.6 + 3.65 * sin(i * 7) ** 2) * t
            - 1.24 * clamp((f - 7) / 18) ** 2,
            1.57 - side * (0.17 + 0.44 * sin(i) ** 2 + 1.31 * t),
            (0.75 + 0.57 * sin(i)) * k * (1 - 0.46 * t),
            0.29 * k,
            3,
        )
    chip(0, -2.41, 0, 5.14 * life(2, 15), 0.59 * life(2, 15))


def draw(frame):
    global f, reach, travel, fall, batch, z
    f = frame
    z = 0
    batch = {}
    reach = [0.24, 0.59, 0.96, 1][min(f, 3)]
    travel = ease((f - 3) / 22, 3)
    fall = clamp((f - 17) / 18) ** 2
    if not f:
        chip(0, -2.4 if name in ("harden", "crown") else 0, 0.14, 2, 0.42, 2)
    elif f == 1 and name in ("crown", "harden"):
        # 한 번에 치솟는 잔상
        floor = -2.64 if name == "crown" else -2.4

        def plume(c, points):
            poly(
                c,
                [
                    (x if name == "crown" else 0.74 * x + 0.09 * y, y + floor)
                    for x, y in points
                ],
            )

        plume(
            0,
            [
                (-2.11, 0),
                (-1.59, 2.8),
                (-0.76, 0.92),
                (0.44, 4.98),
                (0.8, 2.72),
                (2.12, 4.5),
                (1.52, 0.34),
                (0.38, -0.23),
            ],
        )
        plume(
            2,
            [
                (-1.48, 0),
                (-1.38, 2.52),
                (-0.68, 1.22),
                (0.44, 4.98),
                (0.7, 2.31),
                (1.78, 3.64),
                (0.91, 0),
            ],
        )
        plume(
            4,
            [
                (-1.17, 0),
                (-1.26, 1.74),
                (-0.74, 1.05),
                (0.44, 4.98),
                (0.16, 1.86),
                (1.39, 3.27),
                (0.58, 0),
            ],
        )
        chip(0, floor, 0, 5.2, 0.51, 4)
    else:
        globals()[name]()
    if f == 1 and name in ("ring", "dust"):
        chip(
            0.37,
            0,
            0.04,
            5.85,
            0.74 if name == "dust" else 1.05,
            2 if name == "dust" else 4,
        )
    heat = (
        [0.025, 0.26, 0.53, 0.76, 1]
        if name != "dust"
        else [0.074, 0.24, 0.58, 0.65, 0.8]
    )
    if f == 1 and name != "dust":
        heat = [0.09, 0.4, 0.71, 0.89, 0.925]
    if f == 1 and name == "dust":
        heat = [0.085, 0.26, 0.55, 0.9, 1]
    for (c, alpha), (verts, faces) in batch.items():
        if faces:
            mesh(verts, faces, solid(heat[c] * (1 - 0.49 * ease((f - 4) / 20)), alpha))


idx = sys.argv.index("--") + 1
name = sys.argv[idx]
if len(sys.argv) == idx + 2:
    sys.argv.append("384")
if len(sys.argv) == idx + 3:
    sys.argv.append(",".join(map(str, range(36))))


def setup(scene, size):
    scene.render.threads = 1
    scene.cycles.samples = 5 if size >= 384 else 2
    compositor(scene, size)


vfx.compositor = setup
render({name: draw})
