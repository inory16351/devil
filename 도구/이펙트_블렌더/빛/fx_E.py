import os, sys, random
from math import sin, cos, pi, exp

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(t):
    return max(0, min(1, t))


def wave(t):
    return max(0, sin(pi * t))


def life(f, end=28):
    return sat((end - f) / (end - 3))


def motion(f):
    return (
        ([0.34, 0.72, 1][f] if f < 3 else 1),
        1 - exp(-max(0, f - 3) / 8),
        sat((f - 10) / 23),
    )


def stroke(b, path, w, p, j=0, sk=0.5):
    if p > 0:
        b.ribbon(
            path,
            lambda t: w * wave(t) ** 0.62,
            lambda t: p * wave(t) ** 0.65,
            skew=sk,
            phase=j * 1.71 - b.f * 0.105,
        )


def noose(b, f):
    # Parameterize from loose tail to knot so UV motion runs toward the star.
    s, g, h = motion(f)
    x = [2.84, 3.04, 3.09][f] if f < 3 else 3.1 + 0.14 * g
    rng = random.Random(24)
    for side in [-1, 1]:
        for j in range(18):
            d = rng.uniform(-0.33, 0.32) if j else 0
            a = life(f, rng.uniform(14, 30) if j else 32)
            L = (
                (6.56 if not j else rng.uniform(2, 6.6))
                * (min(1, 0.19 + 1.06 * s))
                * (1 - 0.72 * h * h)
            )
            w, p = (
                (0.62, 3.7)
                if not j
                else (rng.uniform(0.035, 0.14), rng.uniform(0.5, 1.65))
            )

            def path(t):
                u = (1 - t) * (0.52 + 0.48 * L / 6.56)
                return x - L * (1 - t), side * (
                    s**0.5
                    * (1 - 0.4 * h)
                    * (
                        (1.55 + d) * (1 - (1 - u) ** (3 + d))
                        - 0.78 * u**4 * (1 - g)
                        + d * wave(u)
                    )
                )

            stroke(
                b,
                path,
                w * (0.12 + 0.88 * a**1.45) * s,
                p * a * s,
                j,
                0.22 if side > 0 else 0.78,
            )
    k = s * exp(-max(0, f - 3) * 0.21)
    b.star(
        x,
        0,
        (0.55 + 0.79 * k) * sat((34 - f) / 5),
        10 * life(f, 34) ** 0.4,
        0.23,
        1.32,
        -0.19,
    )
    for side in [-1, 1]:
        for j in range(3):
            b.shard(
                x - 0.18 - j * 0.97 - 0.4 * g,
                side * (0.26 + j * 0.52),
                -0.7,
                side * (0.99 - 0.27 * j),
                0.058,
                3 * k**2,
            )
    b.star(x, 0, 0.88 * k, 7 * k, angle=0.56)


def strings(b, f):
    s, g, h = motion(f)
    y = 2.93 + 0.43 * g
    k = s**3 * exp(-max(0, f - 3) * 0.21)
    for i, D in enumerate([4.38, 5.31, 3.65, 6, 4.68, 5, 3.83]):
        x = (i - 3) * [0.55, 0.36, 0.145][min(f, 2)] * (1 - 0.82 * g)
        a = life(f, 19 + 2 * i)
        tip = y - D * ([1, 0.67][f] if f < 2 else 0.32 * sat((9 - f) / 7) ** 1.6)
        if f:
            stroke(
                b,
                lambda t: (x * (1 + 0.12 * t), tip - (D - y + 2.9 + tip) * t),
                0.061,
                1.2 * a * life(f, 15),
                i + 21,
            )
        if f < 9:
            b.ribbon(
                lambda t: (x * (1 if not f else t * (2 - t)), y + (tip - y) * t),
                lambda t: 0.19 * (0.4 + t),
                lambda t: 2.7 * t**0.6,
            )
            for side in [-1, 1]:
                stroke(
                    b,
                    lambda t: (x + side * 0.13 * t, tip + 0.22 * t * t),
                    0.127,
                    4.4,
                    i,
                )
        if f >= 2:
            stroke(
                b,
                lambda t: (
                    x * (1 + 0.2 * t),
                    y - (6.42 - abs(i - 3) * 0.52) * (1 - h) * t,
                ),
                0.126 * a,
                2.4 * s * a,
                i,
            )
    if f >= 2:
        stroke(
            b,
            lambda t: (0, y - 6.46 * (1 - 0.73 * h) * t),
            0.42 * life(f, 33),
            3.6 * life(f, 33),
            12,
        )
        b.star(
            0,
            y,
            (0.74 + 1.6 * k) * sat((34 - f) / 6),
            11 * life(f, 34) ** 0.55,
            0,
            0.65,
        )
        b.star(0, y, 1.1 * k, 8 * k, angle=0.78)
        for side in [-1, 1]:
            for v in [-1, 1]:
                b.shard(
                    side * (0.52 + 0.51 * g),
                    y + v * 0.38,
                    side * 0.53,
                    v * 0.48,
                    0.071,
                    5 * k**1.6,
                )


def hug(b, f):
    # Opposing arms share one reach curve. The palms pass center at frame 3.
    s, g, h = motion(f)
    k = s**3 * exp(-max(0, f - 3) * 0.3)
    rng = random.Random(8)
    reach = (
        [0.215, 0.38, 0.466][f] if f < 3 else 0.544 + 0.425 * (1 - exp(-(f - 3) / 3.7))
    )
    for side in [-1, 1]:

        def arm(u, d=0):
            return side * (
                6.72 * u - 3.36 + max(0, 2 - f) * 0.84 * max(0, 1 - 7 * u) ** 2
            ), (1.88 - 0.74 * g) * (1 - 2 * u) + 1.31 * (1 - 2 * u) ** 2 * (1 - u) - [
                1.98,
                1.22,
                0.42,
                0,
            ][
                min(f, 3)
            ] * min(
                1, u * 5
            ) - 0.62 + g * 0.6 + d * wave(
                u
            )

        for j in range(20):
            d = rng.uniform(-0.86, 0.86) if j else 0
            a = life(f, rng.uniform(12, 27) if j else 32)
            start = rng.uniform(0, 0.25) if j else 0
            w, p = (
                (rng.uniform(0.04, 0.17), rng.uniform(0.5, 1.8)) if j else (1.04, 3.2)
            )
            stroke(
                b,
                lambda t: arm(
                    reach * (start + (1 - start) * t) * (1 - 0.38 * h) + 0.18 * h, d
                ),
                w * (0.11 + 0.89 * s) * a**1.6,
                p * a * (0.49 + 0.51 * s),
                j,
                0.28 if side > 0 else 0.72,
            )
        if f >= 2:
            for j in range(10):
                d = sin(42 * j) * 0.72
                stroke(
                    b,
                    lambda t: (
                        side * (3.28 * t - 0.18),
                        -0.56 + 0.6 * g - t * (1.24 + d) + 0.31 * wave(t),
                    ),
                    0.34 if j == 5 else 0.082,
                    (3 if j == 5 else 1.45) * k,
                    j,
                )
        x, y = arm(reach)
        size = 1.26 * sat((18 - f) / 11)
        if size:

            def hand(t, v):
                return x + side * size * t, y + size * (v - 0.34 * t)

            for j in range(4):
                v = (j - 1.5) * 0.145
                b.ribbon(
                    lambda t: hand(
                        -0.55 + (1.03 - 0.065 * abs(j - 2)) * t, v * (0.67 + 0.33 * t)
                    ),
                    lambda t: 0.34 * size * wave(t) ** 0.28,
                    lambda t: 2.8 * size * wave(t) ** 0.23,
                )
            stroke(
                b,
                lambda t: hand(-0.36 + 0.61 * t, 0.12 + 0.33 * sin(t * 2)),
                0.37 * size,
                3 * size,
                8,
            )
    if f >= 2:
        b.star(
            0,
            -0.62 + 0.6 * g,
            (0.55 + 1.43 * k) * sat((34 - f) / 6),
            9 * life(f, 34) ** 0.53,
            0.75,
            1.48,
        )


def seam(b, f):
    s, g, h = motion(f)
    k = s**3 * exp(-max(0, f - 3) * 0.19)
    a = life(f, 34)

    def line(t):
        return (t - 0.5) * 6.5 + 0.18 * g, (t - 0.5) * 5.24 + 0.28

    stroke(b, line, 0.124 * a, 2.86 * s * a, 1)
    for j in range(15):
        d = 0.51 * sin(j * 47)
        l = life(f, 15 + j)
        stroke(
            b,
            lambda t: (
                line(t)[0],
                line(t)[1]
                - (1.18 + d) * wave(t) * s * (1 - 0.83 * g)
                + 0.24 * sin(j) * t,
            ),
            (1.12 if j == 0 else 0.09) * s * l**1.6,
            (4.15 if not j else 0.97) * s**2.5 * l,
            j,
            0.19,
        )
    for j in range(7):
        x, y = line(0.174 + j * 0.105 + 0.052 * g)
        l = life(f, 13 + j * 1.7)
        r = (0.2 + 0.27 * s) * l
        b.star(x, y, r, 6 * l, angle=0.68)
        stroke(
            b,
            lambda t: (
                x + r * (2 * t - 1),
                y - r * (2 * t - 1) - 0.34 * s * abs(2 * t - 1) ** 2,
            ),
            0.218 * s * l,
            3 * l,
            j,
        )
        if j % 2 == 0:
            stroke(
                b,
                lambda t: (x - 1.48 * t * s, y + 0.6 * t + 0.38 * sin(7 * t + j) * t),
                0.071 * l,
                2 * l * s**2,
                j,
            )
    for i in [-1, 1]:
        x, y = i * (2.58 + 0.83 * g), -i * (1.92 + 0.45 * g)
        r = 0.254 * life(f, 21) * s**3
        if r:
            b.ribbon(
                lambda t: (x + r * cos(2 * pi * t), y + r * sin(2 * pi * t)),
                r * 0.85,
                3.45,
                n=48,
            )
            for j in range(2):
                u = 0.33 + 0.7 * g + j * pi / 2
                b.ribbon(
                    lambda t: (
                        x + r * (2 * t - 1) * cos(u),
                        y + r * (2 * t - 1) * sin(u),
                    ),
                    r * 0.68,
                    3.4,
                )
            for j in range(4):
                stroke(
                    b,
                    lambda t: (
                        x - i * t * 1.77,
                        y + i * (1.22 * t + j * 0.082 * t * t),
                    ),
                    0.086,
                    1.36 * k**1.6,
                    j,
                )
    b.star(*line(0.5), (0.82 + 1.58 * k) * sat((34 - f) / 5), 11 * a**0.5, 0, 1.42)


def curse(b, f):
    # Retract both halves of each chord toward their pins on staggered beats.
    s, g, h = motion(f)
    k = s**2 * exp(-max(0, f - 3) * 0.148 * (0.46 + 0.54 * sat((f - 4) / 15)))
    a = life(f, 34)

    def point(i):
        return 3.03 * cos(pi * i / 4), 1.515 * sin(pi * i / 4)

    b.ribbon(lambda t: point(8 * t), 0.044, 0.46 * a, n=128)
    for i in range(8):
        x, y = point(i)
        X, Y = point(i + 3)
        snap = max(0, f - 4 - (i * 5) % 8)
        q = 1 - exp(-snap * 0.31)
        b.shard(
            0.83 * x - 0.33 * y * q,
            0.83 * y + 0.42 * x * q,
            0.16 * x - 0.13 * y,
            0.16 * y + 0.12 * x,
            0.063,
            2.9 * wave(q),
            0.11,
        )
        for u, v, du, dv in [(x, y, X - x, Y - y), (X, Y, x - X, y - Y)]:
            length = 0.5 * exp(-snap * 0.54)
            b.ribbon(
                lambda t: (u + du * length * t, v + dv * length * t),
                (0.042 + 0.058 * s) * a,
                lambda t: 1.65 * s * a * (1 - 0.6 * min(1, snap) * t),
                phase=i - 0.12 * f,
                n=16,
            )
        L = (0.31 + 0.71 * s) * (1 - 0.74 * g)
        for j in range(5):
            d = 0.14 * sin(j * 11 + i) if j else 0
            stroke(
                b,
                lambda t: (
                    x * (1.14 - L * t) - y * d * wave(t),
                    y * (1.14 - L * t) + x * d * wave(t),
                ),
                (0.251 if not j else 0.061) * a,
                (2.65 if not j else 0.99) * k**1.12,
                j,
            )
        b.star(
            x, y, (0.37 + 0.18 * k) * sat((34 - f) / 6), 9 * a**0.4, angle=i * pi / 4
        )
        stroke(
            b,
            lambda t: (x * (1 - 0.22 * t * a), y * (1 - 0.29 * t * a)),
            0.19,
            3.4 * a * s,
            i,
        )
    b.star(0, 0, (0.52 + 2.92 * k**1.25) * sat((34 - f) / 6), 14 * a**0.42)
    b.star(0, 0, 2.07 * k, 7 * k, angle=0.54)


def lull(b, f):
    # Ease both lids to a shared line between frames 6 and 24.
    s, g, h = motion(f)
    a = life(f, 34)
    k = s**3 * exp(-max(0, f - 3) * 0.19)
    close = sat((f - 6) / 18)
    aperture = 0.88 * (0.5 + 0.5 * cos(pi * close))

    def lid(t, side):
        return (t - 0.5) * 6.92 * (1 - 0.28 * h * h), 0.08 + side * aperture * wave(
            t
        ) ** 1.53

    for side in [-1, 1]:
        stroke(
            b,
            lambda t: lid(t, side),
            0.65 * a**1.61 * s**1.7,
            3.95 * s * a**0.67,
            side,
            0.12 if side > 0 else 0.88,
        )
        for j in range(12):
            l = life(f, 13 + j)
            d = side * (0.32 + 0.39 * sin(31 * j + side))

            def path(t):
                u = t * (0.72 + 0.25 * cos(j)) + 0.02
                x, y = lid(u, side)
                return x, y + d * wave(t) * (1.4 - t) * (0.62 + g)

            stroke(
                b, path, 0.086 * l, 1.59 * s**2.3 * l * (1 - 0.81 * k) * life(f, 20), j
            )
        for j in range(3):
            x, y = lid(0.24 + j * 0.26, side)
            b.shard(x, y, 1.16 * (j - 1) + 0.12, side * 1.05, 0.053, 3 * k**1.75, 0.12)
    for j, t in enumerate([0.26, 0.35, 0.51, 0.69, 0.76]):
        x, y = lid(t, -1)
        l = life(f, 25 + j)
        length = [0.56, 0.92, 1.48, 1, 0.49][j] * l
        b.ribbon(
            lambda u: (
                x + length * ((t - 0.52) * 1.3 * u - 0.45 * u * u),
                y - length * u,
            ),
            lambda u: 0.31 * l * s**0.6 * (1 - u) ** 0.75,
            lambda u: 3.4 * l**0.5 * s * (1 - u) ** 0.45,
            skew=0.24,
        )
    b.star(
        0.11 + 0.03 * g,
        0.08,
        (0.82 + 1.43 * k) * sat((34 - f) / 6),
        10 * a**0.51,
        0,
        1.07,
    )


lk.run(
    {
        "noose": noose,
        "strings": strings,
        "hug": hug,
        "seam": seam,
        "curse": curse,
        "lull": lull,
    }
)
