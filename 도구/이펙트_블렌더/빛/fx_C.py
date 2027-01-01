import sys, os, random
from math import sin, cos, exp, pi

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk

G = -2.5


def sat(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi * t))


def beam(b, x, y, dx, dy, w, p, bend=0, sk=0.5, phase=0, a=0):
    if w * p > 0:
        b.ribbon(
            lambda t: (x + dx * t + bend * 4 * t * (1 - t), y + dy * t),
            lambda t: w * bell(t) ** 0.82,
            lambda t: p * bell(t) ** 0.6,
            a,
            sk,
            phase=phase - b.f * 0.09,
        )


def heavy(b, f):
    age = max(0, f - 3)
    k = exp(-age * 0.12)
    l = sat((26 - f) / 23)
    rng = random.Random(36)
    if f < 2:
        for i in range(17):
            d = rng.uniform(-1, 1)
            beam(
                b,
                0,
                G,
                d * (0.82 if not f else 0.46),
                [3.7, 6][f] * (1 - 0.52 * abs(d)),
                0.07,
                0.91,
                phase=i,
            )
        beam(b, 0, G, 0, [3.6, 6][f], 0.32, 4)
        return
    for i in range(15):
        d = rng.uniform(-1, 1)
        beam(
            b,
            0,
            G,
            d * 1.36,
            6 * l**0.48 * rng.uniform(0.62, 1),
            0.115 * l,
            1.42 * k**1.45,
            phase=i,
        )
    beam(b, 0, G - 0.38, 0, 6.45 * l**0.45, 1.18 * k**1.5, 6 * k)
    for s in [-1, 1]:
        for j in range(17):
            d, h = [(2.68, 4.85), (1.58, 3.3), (3, 2.25), (0.97, 4.48)][j % 4]
            a = sat((rng.uniform(17, 28) - f) / 17)
            d += rng.uniform(-0.32, 0.32) if j >= 4 else 0
            h *= rng.uniform(0.55, 1) if j >= 4 else 1
            beam(
                b,
                s * 0.12,
                G,
                s * d * (1 - 0.24 * (1 - l)),
                h * a**0.74,
                (0.35 if j < 4 else 0.065) * a,
                (1.96 if j < 4 else 1) * a,
                s * d * (0.23 if j % 2 else 0.1),
                0.2 if s > 0 else 0.8,
                j,
            )
        beam(b, 0, G, s * 2.3 * l, 1.2 * l, 0.52 * l, 2.2 * l, s * 0.52 * l, phase=21)
    m = sat((34 - f) / 28)
    beam(b, -3.56 * m**0.5, G, 7.12 * m**0.5, 0, 0.62 * m**1.45, 6 * m**1.32)
    b.star(0, G, 1.55 * k + 0.45 * m, 11 * m**0.6, aspect=0.54)


def harden(b, f):
    flash = exp(-max(0, f - 3) * 0.42)
    h = [2.5, 5.3, 5.8][f] if f < 3 else 5.65 + 0.2 * flash
    r = [0.22, 0.52, 1][f] if f < 3 else 0.79 + 0.21 * flash
    cut = max(0, f - 16)
    l = sat(1 - cut / 4.6)
    m = sat((34 - f) / 10)
    beam(b, 0, G, 0, min(6, h * 1.14) * m, 0.23 * m, 2.8 * m**0.4 * m)
    b.star(0, G, (0.72 + 0.64 * flash) * m, 6 * m, aspect=0.36)
    if l:
        for j in range(-4, 5):
            d = j * 0.2 * r

            def facet(t):
                return d * min(0.52 + t * 0.87, (1 - t) * 2.42), G + h * t

            b.ribbon(
                facet,
                lambda t: (0.36 if j else 0.59) * l**0.5 * min(1, 5 * (1 - t)),
                lambda t: (1.07 if j else 2.45)
                * l**0.76
                * (1 + 0.72 * flash)
                * (1 - 0.56 * t),
                skew=0.18 if j > 0 else 0.82,
                phase=j - f * 0.06,
            )
        b.star(0, G + h, 1.18 * flash * sat(f - 1), 8 * flash, 0.75, 0.53)
    for s in [-1, 1]:
        for j, (x, y) in enumerate(
            [(1.4, 2.35), (0.93, 3.45), (1.18, 1.36), (0.49, 5.65), (1.53, 0.97)]
        ):
            q = sat((24 + j - f) / 10)
            beam(
                b,
                s * 0.44 * r,
                G,
                s * x * r,
                y * q * h / 6,
                0.155 * q,
                1.75 * q,
                phase=j,
            )
        beam(b, 0, G, s * 0.38 * m, 1.6 * m, 0.15 * m, 2 * m)
    if cut:
        for j, (d, y, size) in enumerate(
            [
                (-1.6, 2, 2.65),
                (0.44, 3.45, 2.0),
                (1.6, 0.45, 2.12),
                (1.97, 2.7, 0.83),
                (-2.1, 3.7, 0.72),
            ]
        ):
            q = sat((12 - cut - j * 0.55) / 7)
            x = d * (1 - exp(-cut * 0.36)) * 1.4
            z = G + y + 0.24 * cut - 0.024 * cut**2
            dx = x * 0.46 * q
            dy = size * q
            for i in [-1, 0, 1]:
                if q:
                    b.ribbon(
                        lambda t: (
                            x
                            + dx * (t - 0.5)
                            + i * 0.17 * q * min(t * 1.6, (1 - t) * 2.67),
                            z + dy * t,
                        ),
                        lambda t: 0.32 * q * bell(t),
                        lambda t: 2.55 * q * sat(cut / 3) * bell(t) ** 0.55,
                        0.13,
                        0.17 if i > 0 else 0.83,
                        phase=j + i - f * 0.11,
                    )


def pool(b, f):
    r = 3.43 - 0.14 * exp(-f * 0.48)
    k = exp(-max(0, f - 3) * 0.32)
    l = sat((32 - f) / 10)

    def point(a):
        return r * cos(a), r * 0.5 * sin(a)

    def arc(a, span, w, p, j):
        if l:
            b.ribbon(
                lambda t: point(a + span * (t - 0.5)),
                lambda t: w * l**0.35 * bell(t) ** 0.4,
                lambda t: p * l**0.77 * bell(t) ** 0.78,
                n=112,
                phase=j - 0.028 * f,
            )

    if f >= 2:
        for j in range(4):
            arc(j * pi / 2 + 0.015 * f, pi, 0.078, 0.78 + 0.34 * k, j)
    arc(
        3.91 + 0.06 * sin(0.12 * f),
        [1, 2.8, 2.25][min(f, 2)] * l,
        0.15,
        (0.82 if not f else 2.38) * (0.72 + 0.28 * k),
        5,
    )
    arc(2.25, 1.3, 0.078, 0.74 if f else 0.36, 6)
    arc(-0.14, 1, 0.074, 0.77, 7)
    for i in range(15):
        a = 3.04 + i * 0.176 + 0.058 * sin(i * 9) + 0.038 * sin(f * 0.13 + i)
        x, y = point(a)
        q = sat((29 + i % 4 - f) / 9) * (0.35 if not f else 1)
        if q:
            b.ribbon(
                lambda t: (
                    x
                    + (1.54 + 0.48 * sin(i * 3))
                    * min(1, (r - x) / 0.2, (r - x) / 2)
                    * t ** (1.85 + 0.76 * sin(a)),
                    y + (1.41 + 0.17 * cos(i)) * (1 - 0.61 * abs(cos(a - 4.7))) * t,
                ),
                lambda t: 0.081 * q * (1 - t),
                lambda t: (1.12 + 0.46 * sin(i * 4)) * q * (1 - t) ** 2,
                phase=i - f * 0.04,
            )
    if l:
        b.ribbon(
            lambda t: (
                3.8 * t - 1.95,
                0.98 * (t - 0.5) + 0.13 * sin(2 * pi * t + f * 0.08),
            ),
            lambda t: 0.06 * l * bell(t),
            lambda t: 0.64 * l * bell(t),
        )
    b.star(*point(0.87 - 0.034 * (f - 3)), 0.76 * k * sat(f - 1), 6 * k, 0.47)
    m = sat((34 - f) / 5) * sat((f - 25) / 4)
    b.star(*point(3.75 + 0.028 * (f - 29)), 0.53 * m, 5 * m, 0.35)


def spline(points, t):
    u = t * (len(points) - 1)
    i = min(int(u), len(points) - 2)
    v = u - i
    return tuple(
        b
        + 0.5
        * v
        * (c - a + v * (2 * a - 5 * b + 4 * c - d + v * (3 * (b - c) + d - a)))
        for a, b, c, d in zip(
            points[max(i - 1, 0)],
            points[i],
            points[i + 1],
            points[min(i + 2, len(points) - 1)],
        )
    )


def hand(b, f):
    drag = 1 - (1 - sat((f - 2) / 10)) ** 1.65
    k = exp(-max(0, f - 3) * 0.17)
    tail = sat((f - 12) / 15)
    shift = [0.13, 0.02][f] if f < 2 else 1.38 * drag
    size = [0.58, 0.85][f] if f < 2 else 1
    height = [0.8, 0.92][f] if f < 2 else 1 - 0.36 * drag - 0.55 * tail

    def pose(x, y):
        return min(
            3.44, -3.32 + (x + 3.32) * size + shift * (1 - 0.82 * sat((x + 1) / 4.2))
        ), G + y * height + (0.82 if not f else 0)

    fingers = [
        [
            (-2.96, 1.53),
            (-1.96, 2.31),
            (-1.24, 3.01),
            (-0.7, 3.18),
            (-0.34, 2.89),
            (0.14, 2.77),
            (0.32, 2.4),
        ],
        [
            (-2.66, 1.67),
            (-1.38, 2.52),
            (-0.63, 2.85),
            (0.37, 2.44),
            (1.26, 2.37),
            (1.88, 2.04),
            (2.18, 1.46),
        ],
        [
            (-2.85, 1.46),
            (-1.71, 2.05),
            (-0.92, 2.13),
            (-0.06, 1.81),
            (1.12, 1.55),
            (2.33, 1.01),
            (3.18, 0),
        ],
        [
            (-2.73, 1.28),
            (-1.95, 1.78),
            (-1.27, 1.55),
            (-0.34, 1.24),
            (0.56, 0.96),
            (1.4, 0.5),
            (1.74, 0),
        ],
        [
            (-3.19, 1.56),
            (-2.43, 1.33),
            (-1.76, 0.92),
            (-1.36, 0.7),
            (-0.63, 0.54),
            (0.02, 0.28),
            (0.31, 0),
        ],
    ]
    l = sat((24 - f) / 12)
    for j in range(12):
        d = j / 11 - 0.5
        beam(
            b,
            *pose(-3.49, 1.67 + d * 0.81),
            2.95 * size,
            (0.38 + 1.46 * d) * height,
            0.87 * l * height,
            (0.42 if j in [0, 11] else 0.267) * l,
            phase=j
        )
    for j in range(12):
        x, y = pose(-1.32 + j * 0.24, 0.36 + 0.64 * (j % 4))
        beam(
            b,
            -3.56 + 0.33 * (j % 3),
            y + height * (1.57 - 0.1 * j),
            x + 3.56 - 0.33 * (j % 3),
            -height * (1.57 - 0.1 * j),
            0.075 * l,
            0.68 * l * l,
            0.31,
            phase=j,
        )
    for j in range(6):
        x, y = pose(-2.89 + j * 0.29, 1.03)
        beam(b, x, y, 1.19 * size, 1.72 * height, 0.46 * l, 0.33 * l, -0.39, phase=j)
    for i, points in enumerate(fingers):
        q = sat((25 - i % 3 - f) / 13)
        if q:
            for j in range(-3, 4):

                def path(t):
                    u = tail**2 + (1 - tail**2) * t
                    x, y = spline(points, u)
                    return pose(
                        x,
                        y
                        + j * 0.063 * bell(u) ** 0.43
                        + 0.058 * sin(15 * u - f * 0.5 + i) * bell(u),
                    )

                b.ribbon(
                    path,
                    lambda t: (0.57 if not j else 0.109) * q**1.2 * bell(t) ** 0.48,
                    lambda t: (0.86 if not j else 0.51)
                    * q
                    * (
                        0.29
                        + 0.36 * k
                        + 2.75 * t**5
                        + 0.32 * cos(12 * t + i - f * 0.24) ** 4
                    )
                    * bell(t) ** 0.29,
                    skew=0.29 if j < 0 else 0.71,
                    phase=i * 7 + j - f * 0.12,
                )
        if i >= 2 and f:
            x, y = pose(*points[-1])
            beam(b, x - 2.92, G, 3.16, 0, 0.17 * q, 3.4 * q, phase=i)
            b.star(x, G, (0.47 + 1.22 * k) * q, 7 * q, 0.1, 0.67 if i == 2 else 0.23)
    for i in range(4):
        x, y = pose(-3.25 + i * 0.41, 1.72 - 0.12 * i)
        beam(
            b,
            x,
            y,
            0,
            -height * (1.04 + 0.27 * sin(i + f * 0.31)),
            0.17 * l,
            1.39 * l,
            0.048,
            phase=i,
        )
    m = sat((34 - f) / 15) * (0.1 if not f else 1)
    beam(b, 2 - 1.96 * m, G, 3.55 * m, 0, 0.14 * m, 2.1 * m)
    b.star(2, G, 0.89 * m, 8 * m**0.65, 0.13, 0.25)


def wick(b, f):
    k = exp(-max(0, f - 3) * 0.29)
    for i in range(-2, 3):
        x = 1.11 * i
        d = abs(i)
        m = sat(((34 if not i else 28 - d) - f) / 8)
        b.star(x, G, (0.91 + 0.15 * k if not i else 0.69) * m, 7 * m, 0.09, 0.91)
        q = 1 - sat((f - 14) / (13 - d)) ** 1.44
        if not f or not q:
            continue
        h = (
            (5.77 - 1.51 * d)
            * (0.94 + 0.056 * k + 0.035 * sin(f * 0.48 + i))
            * (0.85 if f == 1 else 1)
        )
        w = (0.448 - 0.084 * d) * (0.78 + 0.22 * k) * q**1.6 * (0.14 if f == 1 else 1)

        def shape(t):
            return bell(t) ** 0.83 * (1.49 - 1.17 * t)

        for j in range(-4, 5):
            a = sat((q - 0.055 * abs(j)) / 0.78)
            if not a:
                continue

            def flame(t):
                y = t * (0.71 + 0.29 * a)
                sway = (
                    ((0.22 - 0.16 * k) + 0.21 * (1 - q))
                    * y
                    * sin(6.3 * y - f * 0.43 + i * 1.2)
                )
                return (
                    x
                    + sway
                    + j
                    * 0.218
                    * w
                    * shape(t)
                    * (1 + 0.19 * sin(11 * t + i - f * 0.61)),
                    G + h * y,
                )

            b.ribbon(
                flame,
                lambda t: w * (1.39 if not j else 0.51) * shape(t),
                lambda t: (2.69 if not j else 0.91)
                * a**0.65
                * (0.89 + 0.21 * k)
                * bell(t) ** 0.46
                * (1.34 - 0.82 * t),
                skew=0.21 if j > 0 else 0.79,
                phase=11 * i + j - f * 0.15,
            )
        beam(b, x, G, 0, 0.37 * h, 0.23 * q, 3.9 * q, phase=i)
        if f > 14:
            b.ribbon(
                lambda t: (x + 0.38 * t * sin(6.3 * t - f * 0.43 + i * 1.2), G + h * t),
                lambda t: 0.115 * q**0.3 * bell(t),
                lambda t: 2.7
                * bell(q)
                * bell(t)
                * (0.54 + 0.45 * sin(13 * t - 0.74 * f)),
                phase=i - f * 0.13,
            )
        if d and f >= 2:
            for s in [-1, 1]:
                beam(
                    b,
                    x + s * 0.31,
                    G + h * 0.83 + 0.37 * s + 0.53 * (1 - k),
                    s * 0.23,
                    0.84,
                    0.084 * k,
                    3 * k,
                    phase=i + s,
                    a=0.6,
                )


lk.run({"heavy": heavy, "harden": harden, "pool": pool, "hand": hand, "wick": wick})
