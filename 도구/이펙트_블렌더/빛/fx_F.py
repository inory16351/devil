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


def crown(b, f):
    s, g, h = motion(f)
    k = flash(f)
    rng = random.Random(7)
    for side in (-1, 1):
        for j in range(26):
            outer = j >= 20
            a = life(f, rng.uniform(14, 28) if j > 2 else 27)
            d = rng.uniform(-0.49, 0.78)
            length = rng.uniform(0.56, 1)
            w, p = rng.uniform(0.035, 0.14), rng.uniform(0.65, 2.15)
            if j in (0, 1, 2, 20):
                d, length, w, p = {
                    0: (0, 1, 0.82, 3.65),
                    1: (0.21, 0.94, 0.24, 2),
                    2: (-0.16, 0.86, 0.15, 1.5),
                    20: (0, 1, 0.24, 2.6),
                }[j]

            def path(t):
                u = length * (t + 0.24 * h * (1 - t))
                x = (
                    2.86 * sin(1.5 * u) ** 0.56
                    if outer
                    else (1.98 - 0.47 * g) * sin(pi * u) ** 0.64
                )
                x += d * sin(2.6 * u) + (2.15 * u**2 if f == 1 and not outer else 0)
                return side * s * x, -2.5 + (
                    [1.05, 5, 5.86][f] if f < 3 else 5.94 + 0.1 * g
                ) * u * (0.4 if outer else 1)

            if a:
                b.ribbon(
                    path,
                    lambda t: w * a**1.5 * bell(t) ** 0.78,
                    lambda t: p
                    * a**0.85
                    * (1 - t) ** 0.48
                    * (0.85 - 0.46 * t + bell(t)),
                    skew=0.5 + 0.22 * side,
                    phase=j - f * 0.1,
                )
    b.shard(-3.56, -2.5, 7.12, 0, 0.094, 3.9 * life(f, 34) ** 0.55, 0)
    b.star(0, -2.5, 1.1 * sat((34 - f) / 6), 14 * life(f, 34) ** 0.5)
    b.star(0, -2.5, 1.55 * k, 5 * k, angle=0.72)


def split(b, f):
    s, g, h = motion(f)
    rng = random.Random(81)
    x = -0.05 + 0.24 * g
    for j in range(14):
        a = life(f, 34 if not j else rng.uniform(14, 29))
        d = rng.uniform(-0.35, 0.38) if j else 0

        def spine(t):
            y = (t - 0.5) * (6.2 + 0.92 * s - 0.52 * g - 1.3 * h)
            return x + 0.24 * y + d * bell(t) * a, y

        if a:
            b.ribbon(
                spine,
                lambda t: (0.87 if not j else 0.095) * a**1.7 * bell(t) ** 1.4,
                lambda t: (5 if not j else 1) * a**0.8 * bell(t) ** 0.7,
                skew=0.22,
                phase=j - f * 0.12,
            )
    for i, y0 in enumerate([-2.62, -1.86, -0.96, 0.29, 0.94, -0.12]):
        side = -1 if i == 5 else 1
        for j in range(9):
            a = life(f, 24 - i * 0.6 if not j else rng.uniform(12, 25))
            length = rng.uniform(0.32, 0.98) if j else 1
            d = rng.uniform(-0.69, 0.62) if j else 0
            y = y0 + 0.4 * g + d * 0.68

            def path(t):
                u = length * (t + 0.52 * h * (1 - t))
                return (
                    x + 0.24 * y + side * s * ([3.64, 3.9, 3.5, 3.3, 2.74, 1.7][i]) * u,
                    y
                    + side
                    * s
                    * ([1.62, 1.1, 2.02, 2.1, 2.33, 2.6][i] + d)
                    * (1 - (1 - u) ** 2.1),
                )

            if a:
                b.ribbon(
                    path,
                    lambda t: (0.45 if not j else 0.1) * a**1.6 * bell(t) ** 0.74,
                    lambda t: ([2.7, 0.7, 1, 3.5, 2.2, 0.52][i] if not j else 1.18)
                    * a
                    * (1 - t) ** 0.8,
                    skew=0.24,
                    phase=i + j * 0.72 - f * 0.09,
                )
    b.star(
        x + 0.07,
        0.29,
        (0.76 + 1.24 * flash(f)) * sat((34 - f) / 6),
        11 * life(f, 34) ** 0.5,
        aspect=0.58,
    )


def ring(b, f):
    r = 3.48 * (1 - 0.65 * sat(1 - f / 8) ** 5)
    rng = random.Random(61)
    for j in range(9):
        a = life(f, 34 if not j else rng.uniform(12, 24))
        if not f:
            a = 0.64
        if not a:
            continue
        offset = rng.uniform(-0.18, 0.18) if j else 0

        def loop(t):
            theta = 2 * pi * t + 0.035 * f + j
            radius = r + offset * (0.67 + 0.33 * sin(6 * theta + j))
            return radius * cos(theta), 0.5 * radius * sin(theta)

        b.ribbon(
            loop,
            (0.32 if not j else 0.08) * a**1.55,
            lambda t: (3.25 if not j else 1.05) * a**1.24 * (1 if not j else bell(t)),
            skew=0.26,
            n=156,
            phase=j - f * 0.055,
        )
    for j in range(132):
        theta = (j + rng.random()) * 2 * pi / 132 + 0.004 * f
        x, y = cos(theta), 0.5 * sin(theta)
        a = life(f, rng.uniform(10, 26))
        start = r * rng.uniform(0.08, 0.66)
        end = min(3.58 / max(abs(x), 0.1), r + rng.uniform(0.24, 2.08))
        w = rng.uniform(0.026, 0.112)
        p = rng.uniform(0.8, 3.1)
        if a:
            b.ribbon(
                lambda t: (
                    (r + (start - r) * (1 - t) ** 2 + (end - r) * t * t) * x,
                    (r + (start - r) * (1 - t) ** 2 + (end - r) * t * t) * y,
                ),
                lambda t: w * a * bell(t),
                lambda t: p * a**1.45 * bell(t) ** 1.48,
                0.6 if j % 9 == 0 else 0.07,
                n=12,
                phase=j - f * 0.1,
            )
    b.star(0, 0, 2.25 * life(f, 11) ** 0.7, 12 * life(f, 13), aspect=0.79)


def burst(b, f):
    s, g, h = motion(f)
    k = flash(f)
    rng = random.Random(33)
    for i in range(7):
        theta = i * 2 * pi / 7 + 0.36 + 0.54 * g - 0.45 * (1 - s)
        for j in range(14):
            d = rng.uniform(-0.38, 0.34)
            length = rng.uniform(0.64, 1)
            a = life(f, rng.uniform(12, 26))
            w, p = rng.uniform(0.028, 0.13), rng.uniform(0.32, 1.16)
            if j < 3:
                d, length, w, p = [
                    (0, 1, 0.72, 2.74),
                    (0.1, 0.92, 0.18, 2),
                    (-0.12, 0.95, 0.13, 1.5),
                ][j]
                a = life(f, 26 - j - i * 0.34)

            def spiral(t):
                u = length * (t + (1 - t) * (0.61 * g * g + 0.27 * h))
                angle = theta + (1 - u) * (1.51 + 0.48 * (1 - s)) + d
                r = 3.58 * s * u
                return r * cos(angle), r * sin(angle) * (0.68 if f == 1 else 1)

            if a:
                b.ribbon(
                    spiral,
                    lambda t: w * a**1.96 * bell(t) ** 0.86,
                    lambda t: p * a * (1 - t) ** 0.85 * (1.04 - 0.79 * t + bell(t)),
                    skew=0.21,
                    phase=i + 2.4 * j - f * 0.12,
                )
    for theta in (0.78, 2.92, 3.86, 5.55):
        r = 2.18 * s + 0.26 * g
        b.shard(
            r * cos(theta),
            r * sin(theta),
            1.34 * s * cos(theta),
            1.34 * s * sin(theta),
            0.105,
            3.4 * k**3,
        )
    b.star(0, 0, (1.11 + 1.15 * k) * sat((34 - f) / 6), 12 * life(f, 34) ** 0.5)
    b.star(0, 0, 2.3 * k, 16 * k, angle=0.81)
    for i in range(5):
        b.star(0, 0, 1.94 * k**0.72, 12 * k**0.7, angle=i * 0.32)


def dust(b, f):
    s, g, h = motion(f)
    x = [0.7, 2.47, 2.86][f] if f < 3 else 2.98 + 0.24 * g
    rng = random.Random(12)
    for j in range(28):
        a = life(f, rng.uniform(12, 27))
        dx = rng.uniform(2.65, 6.34)
        dy = rng.uniform(-0.37, 1.24)
        w, p = rng.uniform(0.023, 0.086), rng.uniform(0.32, 1.16)
        if j < 5:
            dx, dy, w, p = [
                (6.47, 0.04, 0.24, 1.94),
                (5.9, 0.73, 0.19, 2.14),
                (3.47, 1.42, 0.15, 2.2),
                (5, -0.29, 0.12, 1.44),
                (4.66, 0.83, 0.1, 1.24),
            ][j]
            a = life(f, 28 - j)
        if a:

            def trail(t):
                u = s * (1 - t) * (1 - 0.62 * h)
                return x - dx * u, -1 + dy * u * (1 - 0.55 * g)

            b.ribbon(
                trail,
                lambda t: (1.58 if j < 5 else 1.04) * w * a**1.47 * bell(t) ** 0.85,
                lambda t: 1.24 * p * a**0.83 * t**1.03,
                skew=0.29,
                phase=j - f * 0.09,
            )
    for j in range(9):
        dx = rng.uniform(1.65, 5.54)
        dy = rng.uniform(-0.42, 1.55)
        b.shard(
            x - s * dx,
            -1 + s * dy,
            0.45 * s,
            -0.46 * s * dy / dx,
            0.061,
            1.96 * life(f, 17 + j),
        )
    b.shard(x - 6.4 * s, -1, 6.4 * s, 0, 0.062, 1.46 * life(f, 34), 0)
    b.star(x, -1, 0.56 * sat((34 - f) / 8), 9 * life(f, 34) ** 0.55, aspect=1.37)


lk.run(dict(crown=crown, split=split, ring=ring, burst=burst, dust=dust))
