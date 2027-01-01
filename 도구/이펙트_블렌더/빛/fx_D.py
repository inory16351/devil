import os, sys, random
from math import sin, cos, pi, exp

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import lk


def sat(x):
    return min(1, max(0, x))


def bell(t):
    return max(0, sin(pi * t))


def life(f, end=34):
    return sat((end - f) / (end - 3))


def glide(f):
    return 1 - exp(-max(0, f - 3) / 8)


def stab(b, f):
    g = glide(f)
    s = [0.41, 0.84, 0.99][f] if f < 3 else 1
    x = [0.42, 2.55, 3.02][f] if f < 3 else 3.04 + 0.16 * g
    y = -0.72 * x + 0.12
    L = 7.05 * s * (1 - 0.18 * (1 - life(f)) ** 4)

    def pos(u, v):
        return x - 0.811 * u + 0.585 * v, y + 0.585 * u + 0.811 * v

    k = life(f, 24) ** 1.88
    a = life(f)
    w = (0.065 + 0.935 * k) * s**0.65
    b.ribbon(
        lambda t: pos(L * (1 - t), 0),
        lambda t: 1.04 * w * (1 - t) ** 0.75,
        lambda t: 4.1 * a**1.45 * (1 - 0.36 * t),
        phase=-f * 0.1,
    )
    b.ribbon(lambda t: pos(L * (1 - t), 0), 0.064 * a, 2 * a)
    b.ribbon(
        lambda t: pos(L, (2 * t - 1) * 0.76 * s**0.5 * (0.4 + 0.6 * k)),
        lambda t: 0.94 * w * bell(t) ** 0.31,
        lambda t: 6 * k**0.7 * bell(t) ** 0.2,
    )
    rng = random.Random(32)
    for j in range(32):
        d = rng.uniform(-1, 1)
        start = min(8, L * rng.uniform(0.62, 1.35))
        stop = L * rng.uniform(-0.02, 0.62)
        m = life(f, rng.uniform(12, 26))

        def path(t):
            u = start + (stop - start) * t
            return pos(u, d * w * (0.21 + 0.79 * u / L))

        if m:
            b.ribbon(
                path,
                lambda t: 0.079 * bell(t) ** 0.66,
                lambda t: 1.63 * m * bell(t),
                phase=j - f * 0.12,
            )
    b.shard(*pos(1.08, 0), 0.876, -0.632, 0.074, 3 * a**0.55, 0.21)
    h = 0 if f < 2 else life(f, 13) ** 2
    for j in range(9):
        u = rng.uniform(1, 5) - g
        v = (-1) ** j * rng.uniform(0.7, 1.55)
        b.shard(*pos(u + 1, v), 1, -0.72 - 0.23 * v, 0.082, 4 * h, j % 3 == 1)
    b.star(x, y, 1.67 * h, 10 * h, 0.28)
    b.star(x, y, 0.97 * h, 7 * h, 0.19, angle=0.86)


def spikes(b, f):
    rng = random.Random(85)
    g = glide(f)
    h = life(f, 22)
    for i, (x, y) in enumerate(
        [(-2.75, 1), (-2, 2.56), (-0.97, 4.1), (1.08, 5.85), (2.65, 3.15), (3.11, 1.83)]
    ):
        s = (
            0.15
            if not f
            else (0.88 if i == 3 else 0.43) if f == 1 else 0.97 + 0.03 * min(1, f - 2)
        )
        x = x * (0.48 + 0.52 * s) + 0.26 * g
        y = y * s
        a = life(f, 28 if i == 3 else 20 + i % 3 * 2)
        for j in range(9):
            d = rng.uniform(-0.66, 0.66) if j > 1 else [0, 0.24][j]
            length = rng.uniform(0.44, 1.02) if j > 1 else 1
            m = life(f, rng.uniform(11, 24)) if j > 1 else a

            def path(t):
                u = t * length
                return (
                    x * u + d * u - 0.14 * bell(u) * (1 if x > 0 else -1),
                    -2.5 + y * u,
                )

            w = (0.99 if i == 3 else 0.49) if not j else 0.14 if j == 1 else 0.098
            p = [4, 2.1][j] if j < 2 else 1.64
            if m:
                b.ribbon(
                    path,
                    lambda t: w * m**1.7 * (1 - t) ** 0.67,
                    lambda t: p * m**0.8 * (1 - 0.54 * t + 0.41 * t**10),
                    lambda t: sat((t - 0.95) * 22) if not j else 0,
                    0.31,
                    phase=i + j - f * 0.14,
                )
        b.shard(
            x * 0.61 - 0.19,
            -2.5 + y * 0.6,
            x * 0.39 + 0.19,
            y * 0.4,
            0.115,
            3 * a**1.6,
            0,
        )
        b.shard(x * 0.96, -2.5 + y * 0.96, x * 0.058, y * 0.058, 0.052, 3 * a, 1)
        for r in range(3):
            bend = rng.uniform(-0.83, 0.83)
            b.ribbon(
                lambda t: (x * t + bend * bell(t) + 0.29 * t, -2.5 + y * t * 0.8),
                lambda t: 0.071 * bell(t),
                lambda t: 1.42 * h**1.6 * bell(t),
                phase=r - f * 0.13,
            )
    b.shard(-3.4, -2.5, 6.8, 0, 0.154, 3.9 * life(f) ** 0.56, 0)
    b.star(0, -2.5, 0.96 * (0.48 + 0.52 * h) * sat((34 - f) / 7), 12 * life(f) ** 0.45)


def nail(b, f):
    g = glide(f)
    a = sat((34 - f) / 10)
    k = [0.11, 0.72, 1][f] if f < 3 else sat((10 - f) / 7) * (0.91 + 0.09 * sat(4 - f))
    w = (0.29 + 0.71 * k) * a

    def pos(u, v):
        return -0.91 + (1.89 + 0.06 * g) * u + 0.95 * v, -2.5 + 5.79 * u - 0.31 * v

    b.ribbon(
        lambda t: pos(1 - t, 0),
        lambda t: 0.63 * w * (1 - t) ** 0.38,
        (2.95 + 1.35 * k) * a**0.7,
        phase=-f * 0.14,
    )
    b.ribbon(
        lambda t: pos(1, (t - 0.5) * (0.9 + 0.43 * k) * a**0.32),
        lambda t: (0.28 + 0.38 * k) * bell(t) ** 0.57,
        lambda t: 5 * a * bell(t) ** 0.36,
    )
    rng = random.Random(421)
    for j in range(21):
        d = rng.uniform(-0.59, 0.59)
        u = rng.uniform(0.77, 1.08)
        m = rng.uniform(0.01, 0.5)
        r = life(f, rng.uniform(8, 17))
        b.ribbon(
            lambda t: pos(u * (1 - t) + m * t, d * (1 - 0.65 * t)),
            lambda t: 0.105 * bell(t),
            lambda t: 1.08 * r**2 * bell(t) * (0.3 if f == 0 else 1),
            phase=j - f * 0.15,
        )
    h = k if f >= 2 else 0.12
    b.star(-0.91, -2.5, (0.34 + 0.69 * h) * a, 9 * a)
    b.shard(-0.91 - 3 * h, -2.5, 6 * h, 0, 0.21, 5 * h, 0)
    for x, y in [(2.9, 3.65), (2.4, 1.22), (-1.25, 2), (-0.56, 2.75)]:
        b.shard(
            -0.91 + x * (0.18 + 0.47 * g),
            -2.5 + y * (0.18 + 0.47 * g),
            x * 0.61,
            y * 0.61,
            0.097,
            4 * h**2,
            0,
        )


def hammer(b, f):
    g = glide(f)
    rng = random.Random(82)
    a = life(f, 29)
    k = [0, 0.75, 1][f] if f < 3 else 1
    # The lower end of the head sweeps from the raised pose to the spark.
    def sweep(u):
        return -2.91 + 5.84 * u**2.14, -2.46 + 3.22 * (1 - u)**2.05

    if f < 4:
        travel = [0, 0.43, 0.84, 0.87][f]
        x, y = sweep(travel)
        sign = 1 if f < 2 else -1

        def pos(u, v):
            c, s = (0.62, 0.785) if f < 2 else (0.46, 0.888)
            return x + c * (u + 1.48) - s * v, y + s * (u + 1.48) + c * v

        for w, p in [(0.72, 0.55), (0.21, 1.04)]:
            b.ribbon(
                lambda t: pos(0, -sign * (0.61 + (2.25 if f == 1 else 4.18) * t)),
                lambda t: w * (1 - 0.57 * t),
                lambda t: p * (1 - t**14),
            )

        # Recessed red web with a brighter narrow plane along one side.
        for j in range(25):
            v = (j - 12) * 0.052
            length = 1.48 - 0.13 * (abs(v) / 0.624)**8
            b.ribbon(
                lambda t: pos((2 * t - 1) * length, v),
                0.48,
                lambda t: (0.063 + 0.144 * (j / 24)**4 + 0.19 * (1-t)**7),
                phase=j - f * 0.21,
            )

        def edge(u, v, end_u, end_v, w, p):
            b.ribbon(
                lambda t: pos(u + (end_u-u)*t, v + (end_v-v)*t),
                w, lambda t: p * (0.72 + 0.28 * bell(t)), n=16,
            )

        for side in (-1, 1):
            v = side * 0.63
            edge(-1.35, v, 1.35, v, 0.138, 1.26)
            for u in (-1.48, 1.48):
                edge(u, side * 0.5, u * 1.35 / 1.48, v, 0.12, 1.24)
            u = side * 0.91
            edge(u, -0.63, u, 0.49, 0.145, 1.13)
            edge(u, 0.49, u + 0.09, 0.63, 0.1, 0.92)
        edge(-1.41, 0.49, 1.41, 0.49, 0.18, 0.67)
        edge(1.48, -0.5, 1.48, 0.5, 0.13, 1.16)
        edge(-1.48, -0.5, -1.48, 0.5, 0.39, 4.2)
        for j in range(16):
            u = rng.uniform(-1.32, 1.32)
            l = rng.uniform(0.84, 2.18)
            b.ribbon(
                lambda t: pos(u, 0.63 + t * l),
                lambda t: 0.085 * (1 - t),
                lambda t: 1.04 * (1 - t),
            )
    if k:
        rng = random.Random(83)
        for j in range(48):
            d = rng.uniform(-0.69, 1.25)
            start = rng.uniform(0.01, 0.42)
            end = rng.uniform(0.64, 1)
            w = rng.uniform(0.035, 0.141)
            p = rng.uniform(0.19, 0.59)
            m = life(f, rng.uniform(15, 29))
            if j < 4:
                d = [0, 0.115, -0.081, 0.31][j]
                start, end = 0, 1
                w = [1.12, 0.32, 0.15, 0.11][j]
                p = [1.02, 0.59, 0.52, 0.49][j]
                m = a

            def path(t):
                u = start + (end - start) * (t + (1 - t) * 0.54 * (1 - a) ** 2)
                if f == 1:
                    u *= travel
                sx, sy = sweep(u)
                return (
                    sx + d * (1 - u) + 0.27 * g * (1 - u),
                    sy + d * bell(u) * 0.81 - 0.29 * g * bell(u),
                )

            if m:
                b.ribbon(
                    path,
                    lambda t: w * m**1.53 * bell(t) ** 0.74,
                    lambda t: p * k * m**0.81 * bell(t)**0.85 * (1 + 2.1 * t**5),
                    skew=0.18,
                    phase=j - f * 0.13,
                )
    h = [0.14, 0.38, 1][f] if f < 3 else exp(-0.145 * (f - 3))
    b.star(2.93, -2.46, (0.4 + 0.73 * h) * sat((34 - f) / 7), 12 * life(f) ** 0.65)
    b.star(2.93, -2.46, 1.48 * h, 10 * h, 0.32, angle=0.76)
    if f in (2, 3):
        for i in range(14):
            angle = rng.uniform(1.21, 1.56) if i < 5 else rng.uniform(2.83, 3.55)
            r = rng.uniform(1.0, 2.85)
            b.shard(2.93, -2.46, r * cos(angle), r * sin(angle), 0.064, 1.46, i % 4 == 0)


def maiden(b, f):
    g = glide(f)
    h = sat((f - 6) / 24)
    k = life(f, 21)
    rng = random.Random(31)
    for side in (-1, 1):
        for i in range(5):
            a = life(f, 34 - abs(i - 2) * 1.45)
            y = (2 - i) * (0.402 + 0.041 * k) + side * 0.109
            tip = [-1.4, -0.08, 0.4][f] if f < 3 else 0.44 + 0.16 * g - 1.64 * h**1.17
            tip += 0.09 * (1 - abs(i - 2))
            start = [3.03, 3.38, 3.55][f] if f < 3 else 3.55 - 0.41 * g - 0.73 * h
            w = [0.35, 0.7, 0.84][f] if f < 3 else 0.84 * a**1.13
            p = [2.6, 3.51, 4.25][f] if f < 3 else 4.25 * a**0.46

            def path(t):
                return side * (t * (start + tip) - start), y

            b.ribbon(
                path,
                lambda t: w * t**1.19 * (1 - t) ** 0.62,
                lambda t: p * t**1.68 * (1 - 0.83 * t**12),
                phase=i - f * 0.14,
            )
            for j in range(3):
                d = rng.uniform(-0.13, 0.13)
                m = life(f, 14 + i + j)
                b.ribbon(
                    lambda t: (path(t)[0], y + d * (1 - t)),
                    lambda t: 0.048 * bell(t),
                    lambda t: 0.77 * m * bell(t),
                    phase=j - f * 0.14,
                )
    if f >= 2:
        b.shard(0, -2.16, 0, 4.32, 0.098, 2.8 * k**2, 0.79)
    for side in (-1, 1):
        for i in (-1, 1):
            b.shard(
                side * (0.26 + g),
                i * 1.09,
                side * 1.1,
                i * 0.32,
                0.038,
                1.65 * k if f else 0,
                i == side,
            )


lk.run(dict(stab=stab, spikes=spikes, nail=nail, hammer=hammer, maiden=maiden))
