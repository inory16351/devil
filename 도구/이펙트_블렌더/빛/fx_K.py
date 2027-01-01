import os
import sys
from math import cos, exp, pi, sin, sqrt

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return min(1, max(0, x))


def life(f, end=34):
    return sat((end - f) / (end - 3))


def motion(f):
    return (
        [0.34, 0.71, 0.94][f] if f < 3 else 1,
        1 - exp(-max(0, f - 3) / 10),
        life(f),
    )


def beam(b, f):
    s, g, l = motion(f)
    a = life(f, 30)
    length = 6.4 * [0.24, 0.79, 1][min(f, 2)]
    for w, p in [(0.51, 1.36), (0.155, 3.35), (0.88, 0.27)]:
        b.ribbon(
            lambda t: (-3.2 + length * t, 0),
            lambda t: w * a**1.35 * s * (1 if f >= 2 else 1 - t),
            lambda t: p * a**0.85 * s * (1 if f >= 2 else 1 - t * t),
        )
    for sign in [-1, 1]:
        b.ribbon(
            lambda t: (-3.2 + 0.49 * sign * t, 0),
            lambda t: 1.05 * a * s * (1 - t) ** 2,
            lambda t: 6 * a * (1 - t) ** 0.6,
        )
    b.star(-3.2, 0, 0.49 * a**0.42, 12 * a, aspect=1.6)
    if f >= 2:
        b.star(3.2, 0, 1.02 * l**0.32, 16 * l**0.65, 0.05, 1.58 - 0.45 * g)
        b.star(3.2, 0, 0.33 * l, 5 * l, angle=pi / 4)


def bell(t):
    return max(0, sin(pi * t))


def mirror(b, f):
    s, g, l = motion(f)
    u = sat((f - 4) / 26)
    turn = [0.065, 0.36, 0.78, 1][min(3, f)] * (1 - u) ** 1.52 + 0.024
    k = l**0.65
    x = 1.55 * turn
    y = 0.48
    # Parallel chords across the glass carry the moving reflection.
    for j in range(-12, 13):
        d = j / 13
        h = sqrt(1 - d * d)
        light = exp(-(((d + 0.75 * (1 - s) - 0.86 * g) / 0.21) ** 2))

        def chord(t):
            v = h * (2 * t - 1)
            return 0.66 * x * (v - d), y + 1.08 * (v + d)

        b.ribbon(
            chord,
            (1.05) * turn / (1 + 0.4 * turn),
            lambda t: (0.12 + 1.18 * light) * k * s * sat(15 * bell(t)),
            0.09,
            n=20,
        )
    crack = [(-0.38, -1.4), (0.12, -0.48), (0.21, -0.13), (0.49, 0.03), (0.8, 0.74)]
    for (a, c), (d, e) in zip(crack, crack[1:]):
        b.ribbon(
            lambda t: (x * (a + t * (d - a)), y + c + t * (e - c)),
            0.052 * k,
            2.6 * k * life(f, 28),
            0.38,
            n=6,
        )
    for j in [-1, 0, 1]:
        b.ribbon(
            lambda t: (
                x * (1 - 0.21 * abs(j)) + (3.44 - x) * t * life(f, 25) ** 0.6,
                y + j * 1.04 + 0.68 * (2 * t - t * t),
            ),
            lambda t: 0.16 * k * bell(t),
            lambda t: 1.65 * life(f, 25) * (1 - t),
            skew=0.19,
        )
    for r, w, p in [(1, 0.21, 4), (0.916, 0.085, 3.5), (1.055, 0.065, 2.5)]:
        b.ribbon(
            lambda t: (x * r * cos(2 * pi * t), y + 1.71 * r * sin(2 * pi * t)),
            w * k * (0.53 + 0.47 * turn),
            p * k,
            n=112,
        )
    for sign in [-1, 1]:

        def scroll(path, w=0.16, p=4):
            b.ribbon(
                lambda t: (sign * turn * path(t)[0], path(t)[1]),
                lambda t: w * k * (0.12 + 0.88 * bell(t) ** 0.65),
                p * k,
                n=32,
            )

        for r in [1, 0.56]:
            scroll(lambda t: (0.34 * r * bell(t) ** 1.6, 2.09 + 1.36 * r * t), 0.21 * r)
        for side in [-1, 1]:
            scroll(
                lambda t: (
                    1.36 * t,
                    y + side * (1.68 + 0.34 * sin(pi * t) - 0.82 * t * t),
                )
            )
            scroll(
                lambda t: (
                    0.95 * t,
                    y + side * (1.7 + 0.48 * sin(pi * t) - 0.32 * t * t),
                ),
                0.09,
            )
        scroll(
            lambda t: (0.08 + 0.26 * exp(-t * 8) + 0.13 * t**5, -1.2 - 1.6 * t), 0.18
        )
        scroll(lambda t: (0.22 * bell(t), -2.48 - 0.94 * t), 0.19)
        b.star(sign * x, y, 1.94 * k * s * (0.37 + 0.63 * turn), 11 * k, 0.05, 0.39)
    b.star(0, 2.61, 0.34 * k, 9 * k, 0.3, 1.6)
    b.star(0, -2.98, 0.21 * k, 12 * k, 0.4, 1.9)
    b.star(0, -1.26, 0.53 * k, 9 * k)


def plane(b, points, powers, accent, phase):
    # Each cut has a bright ridge and a softer, shaded face.
    start = len(b.xyz)
    for (x, y), p, (u, v) in zip(points, powers, [(0, 0), (1, 0), (0.58, 0.24)]):
        b.xyz.append((x, y, start * 0.00001))
        b.uv.extend((phase + u, v))
        b.rgb.extend((p * (1 - accent), p * accent, 0))
    b.faces.append((start, start + 1, start + 2))


def prism(b, f):
    s, g, l = motion(f)
    r = (0.51 + 0.49 * s) * l**0.68
    for side in [1, -1]:
        count = 2 if side == 1 else 1
        for i in range(-count, count + 1):
            a = life(f, 33 - abs(i) * 2 - (side < 0) * 3)
            if not a:
                continue
            length = (3.54 if side == 1 else 3.02 - 0.93 * abs(i)) * s
            slope = i * (0.30 + 0.055 * g if side == 1 else 0.4)

            def path(t):
                d = 0.42 * r * (1 - t) + length * t
                return side * d, d * slope

            for w, p in [(0.78, 1.21), (0.205, 3.4)]:
                b.ribbon(
                    path,
                    lambda t: w * a**1.32 * s * (1 - t**2),
                    lambda t: p * a**0.86 * s * (1 - t**2.3),
                    skew=0.4,
                )
    tips = [
        (r * x, r * y) for x, y in [(0.29, 1.26), (-0.6, 0), (-0.08, -1.21), (0.51, 0)]
    ]
    for j, q in enumerate(tips):
        v = tips[(j + 1) % 4]
        plane(b, [q, (0, 0), v], [2.7 * l, 1.6 * l, 0.81 * l], 0.43, j - f * 0.08)
        b.ribbon(
            lambda t: (q[0] * (1 - t) + v[0] * t, q[1] * (1 - t) + v[1] * t),
            0.135 * r,
            3.3 * l**0.61,
            0.14,
            n=12,
        )
        b.shard(0, 0, *q, 0.16 * r, 3 * l**0.59, 0.18)
    b.star(0, 0, 1.41 * r**0.73, 7 * l**0.45, aspect=2.48)


def shine(b, f):
    s, g, l = motion(f)
    r = s * l**0.52
    y = -2.5
    for i in range(-6, 7):
        u = i / 6
        a = life(f, 33 if i == 0 else 30 - abs(i) * 0.74)
        if not a:
            continue
        foot = 2 * u * r * a**0.5
        h = 6.5 - r * sqrt(1 - u * u)

        def path(t):
            return foot * t, 4 - h * t

        def power(t):
            return s * a**1.43 * (1 - exp(-22 * t * t)) * (1.19 - 0.76 * t)

        b.ribbon(
            path,
            lambda t: (0.055 + 0.94 * t) * r,
            lambda t: 1.05 * power(t),
            phase=0.41 * i - f * 0.095,
        )
        if abs(i) in (0, 4, 6):
            b.ribbon(
                path,
                lambda t: (0.11 + 0.3 * t) * r,
                lambda t: (2.45 if i == 0 else 1.85) * power(t),
                skew=0.27 if i > 0 else 0.73,
            )
    b.ribbon(
        lambda t: (2 * r * cos(2 * pi * t), y + r * sin(2 * pi * t)),
        0.2 * l**0.87,
        3.95 * l**0.63,
        n=144,
    )
    for sign in [-1, 1]:
        b.ribbon(
            lambda t: (r * (1.86 * t - 0.93), y + sign * 0.51 * r * bell(t)),
            lambda t: 0.29 * l * (0.43 + 0.57 * bell(t)),
            4 * l**0.7,
        )
        for side in [-1, 1]:
            for j in range(3):
                d = 1.94 - j * 0.19
                b.ribbon(
                    lambda t: (
                        side * r * (0.93 * (1 - t) + d * t),
                        y + sign * r * (0.25 * bell(t) + sqrt(1 - d * d / 4) * t * t),
                    ),
                    lambda t: 0.125 * l * bell(t) ** 0.42,
                    2.48 * life(f, 31 - j * 3),
                )
    b.star(0, y, 1.03 * l**0.5, 17 * l**0.62, 0.04, 1.47)
    b.star(0, y + r, 1.02 * r, 9 * l, aspect=2.7)


def facet(b, f):
    s, g, l = motion(f)
    for j in range(9):
        angle = 2 * pi * j / 9 + 0.19 + 0.21 * g - 0.22 * (1 - s)
        a = life(f, 31 + j % 4)
        if not a:
            continue
        reach = (3.29 + 0.15 * sin(j * 4) + 0.23 * g) * s * (1 - 0.63 * (1 - a) ** 5)
        width = (0.36 + 0.055 * cos(3 * j)) * s * a**1.56

        def pt(d, w):
            return (
                reach * d * cos(angle) - width * w * sin(angle),
                (reach * d * sin(angle) + width * w * cos(angle))
                * (0.08 + 0.92 * s**1.7),
            )

        root = pt(0.26 * g, 0)
        tip = pt(1, 0)
        ridge = pt(0.63 + 0.09 * g, 0.11)
        left = pt(0.56 + 0.15 * g, 1.15)
        right = pt(0.79 + 0.07 * g, -0.31)
        for i, (q, v) in enumerate(
            [(root, left), (left, tip), (tip, right), (right, root)]
        ):
            plane(
                b,
                [v, ridge, q],
                [
                    p * s * a**0.55
                    for p in ([1.65, 3.4, 0.79] if i % 2 else [0.69, 1.28, 0.42])
                ],
                0.28,
                j + 0.3 * i - f * 0.12,
            )
            b.ribbon(
                lambda t: (q[0] * (1 - t) + v[0] * t, q[1] * (1 - t) + v[1] * t),
                lambda t: 0.19 * a * s * (0.23 + 0.77 * bell(t)),
                (3.25 if i in (1, 3) else 0.95) * a**0.72,
                n=14,
            )
        b.shard(*pt(0, 0), *tip, 0.26 * a * s, 2.75 * a, 0.09)
        b.ribbon(
            lambda t: pt(t, 1.06 * min(t / 0.56, (1 - t) / 0.44)),
            lambda t: 0.46 * s * a * bell(t),
            lambda t: 1.05 * a**2 * bell(t),
            skew=0.18,
        )
    b.star(0, 0, 2.22 * l * s, 14 * l**0.54, 0.05, angle=0.17 * g)
    b.star(0, 0, 1.63 * l**0.45, 10 * l**0.58, angle=0.79)


lk.run(dict(beam=beam, mirror=mirror, prism=prism, shine=shine, facet=facet))
