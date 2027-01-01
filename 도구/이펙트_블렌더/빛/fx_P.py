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


def clash(b, f):
    s, g, h = motion(f)
    l = life(f)
    k = flash(f)
    x = -1.92 + 0.39 * g
    rng = random.Random(44)
    for sign in [-1, 1]:
        for j in range(20):
            d = rng.uniform(-0.65, 0.72)
            length = rng.uniform(0.48, 1)
            a = life(f, rng.uniform(13, 29))
            if j < 3:
                d = [0, -0.13, 0.17][j]
                length = [1, 0.91, 0.96][j]
                a = l

            def path(t):
                u = t * length
                return x + (5.35 + 0.1 * g) * s * u, sign * s * (1 - 0.28 * g) * (
                    2.4 * (1 - (1 - u) ** 2.85) + d * (1 - (1 - u) ** 5)
                ) * (1 - h * 0.52)

            w = [0.82, 0.19, 0.12][j] if j < 3 else rng.uniform(0.025, 0.12)
            p = [4, 1.7, 1.5][j] if j < 3 else rng.uniform(0.35, 1.35)
            if a:
                b.ribbon(
                    path,
                    lambda t: w * (0.06 + 0.94 * a**1.5) * bell(t) ** 0.72,
                    lambda t: p * a**0.75 * (1 - t) ** 1.45 * (0.55 + 1.35 * bell(t)),
                    skew=0.27 if sign > 0 else 0.73,
                    phase=j * 2 - f * 0.09,
                )
    for j in range(12):
        r = rng.uniform(0.6, 3.9) + g
        y = rng.uniform(-0.29, 0.29)
        b.shard(
            x + r * s,
            y * r * s,
            min(3.52 - x - r * s, rng.uniform(0.7, 2.1) * s),
            y * s,
            0.056,
            3.5 * k**1.7,
            j % 3 != 0,
        )
    b.star(x, 0, 1.85 * k, 10 * k, angle=0.81)
    b.star(
        x,
        0,
        (0.95 + 1.36 * k) * sat((34 - f) / 6),
        14 * life(f, 34) ** 0.5,
        0,
        0.9 + 0.52 * k,
    )
    b.shard(x, 0, 4.7 * s, 0, 0.052, 1.9 * life(f, 33), 0)


def dash(b, f):
    s, g, h = motion(f)
    k = flash(f)
    x = [1.04, 2.77, 2.96][f] if f < 3 else 2.98 + 0.16 * g
    rng = random.Random(71)
    for sign in [-1, 1]:
        for j in range(18):
            d = rng.uniform(-0.38, 0.48)
            length = rng.uniform(0.55, 1)
            a = life(f, rng.uniform(13, 29))
            if j < 4:
                a = life(f, 28 - j)
                length = [1, 0.97, 0.82, 1][j]

            def path(t):
                u = (1 - t) * length * (1 - 0.6 * h * h)
                y = (
                    [
                        1.03 * u - (0.66 + 0.18 * sign) * sin(pi * u),
                        0.97 * u + 0.22 * sin(pi * u * 1.6),
                        1.68 * u + 0.14 * sin(pi * u),
                        0.32 * u,
                    ][j]
                    if j < 4
                    else u * (1 + d) + d * sin(5 * u + g)
                )
                return x - 6.5 * s * u, sign * y * s * (1 - 0.44 * g) * (1 - h * 0.86)

            w = [0.53, 0.39, 0.2, 0.22][j] if j < 4 else rng.uniform(0.025, 0.14)
            p = [3.15, 2.35, 2.1, 0.66][j] if j < 4 else rng.uniform(0.3, 1.6)
            if a:
                b.ribbon(
                    path,
                    lambda t: w * a**1.3 * bell(t) ** 0.62,
                    lambda t: p * a**0.63 * t**0.98,
                    lambda t: sat(1.63 - 2.8 * t),
                    0.28 if sign > 0 else 0.72,
                    phase=j - f * 0.11,
                )
        for j in range(4):
            r = rng.uniform(2, 5)
            b.shard(
                x - r * s,
                sign * r * 0.31 * s,
                1.1 * s,
                -sign * 0.33 * s,
                0.046,
                2 * k,
                0.35,
            )
    b.shard(x - 6 * s, 0, 6 * s, 0, 0.048, 1.4 * life(f, 34) ** 0.6, 0.3)
    b.star(
        x,
        0,
        min(3.59 - x, 0.72 + 0.32 * k) * sat((34 - f) / 6),
        15 * life(f, 34) ** 0.5,
        aspect=1.98,
    )


def claw(b, f):
    s, g, h = motion(f)
    k = flash(f)
    rng = random.Random(9)
    for i in range(4):
        for j in range(18):
            a = life(f, rng.uniform(15, 28) - i)
            d = rng.uniform(-0.57, 0.49)
            if j < 3:
                a = life(f, 34 if i == 0 and j == 0 else 27 - i)
                d = [0, 0.13, -0.11][j]

            def path(t):
                u = t + (1 - t) * h * 0.46
                x = -3.46 + i * 0.48 + (6.68 - i * 1.24) * (1.37 * u - 0.37 * u * u)
                y = (
                    3.02
                    - i * 1.24
                    - (4.9 - i * 1.12) * (0.21 * u + 0.79 * u * u)
                    + d * (1 - u**3)
                )
                return s * x + 0.14 * g, s * (y - 0.35) - 0.45 * (1 - s) - 0.46 * g

            w = [1.02, 0.34, 0.25][j] if j < 3 else rng.uniform(0.025, 0.14)
            p = [6.3, 2.5, 1.6][j] if j < 3 else rng.uniform(0.55, 2.2)
            if not j and a:
                b.ribbon(
                    path,
                    lambda t: 1.7 * a**2 * bell(t),
                    lambda t: 0.42 * a**2 * bell(t),
                    0.96,
                    phase=i - f * 0.1,
                )
            if a:
                b.ribbon(
                    path,
                    lambda t: w * (1 - i * 0.15) * a**1.35 * bell(t) ** 1.28,
                    lambda t: p * a**0.95 * t**1.65 * (1 - t) ** 0.35 * 2,
                    lambda t: sat(1.1 - t) * 0.86 if j < 3 else 0.95,
                    0.72,
                    phase=j - f * 0.1,
                )
    b.star(2.46 * s + 0.14 * g, -2.35 * s - 0.46 * g, 1.52 * k, 12 * k)
    if f > 23:
        b.star(3.22 + 0.14 * g, -2.23 - 0.46 * g, 0.4 * bell((f - 23) / 11), 6)


lk.run(dict(clash=clash, dash=dash, claw=claw))
