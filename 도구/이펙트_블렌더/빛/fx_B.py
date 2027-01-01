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


def coins(b, f):
    s, g, h = motion(f)
    l = life(f, 25)
    l *= 1 + {4: 0.014, 5: 0.04, 6: 0.04, 7: 0.02}.get(f, 0)
    flip = sat((f - 3) / 5)
    flip = flip * flip * (3 - 2 * flip)
    angle = [0, 0.47, 0][f] if f < 3 else flip * pi / 2
    r = [2, 2.65, 3.25][f] if f < 3 else 3.32 - 0.55 * g
    depth = [0.31, 0.22, 1.58][f] if f < 3 else 1.66 * (1 - flip) + 0.045 * flip

    def oval(a, d=0):
        x = r * cos(a)
        y = (depth + d) * sin(a)
        return x * cos(angle) - y * sin(angle), y * cos(angle) + x * sin(angle)

    if l:
        b.ribbon(lambda t: oval(2 * pi * t), 0.23 * l, 3.9 * l**0.6, skew=0.29, n=160)
        for j in range(10):
            a = j * pi + 0.8 * sin(j * 7) - 0.65 * g
            b.ribbon(
                lambda t: oval(a + t * 1.4 - 0.7, (0.06 + 0.05 * j) * (-1) ** j),
                lambda t: 0.19 * l * bell(t),
                lambda t: 3.2 * l * bell(t),
                j % 3 != 0,
                phase=j - f * 0.08,
            )
        for i in (-1, 1):
            b.shard(i * 0.16, -2.6, i * 0.27, 5.6, 0.16, 3 * l * flip, 1)
            b.shard(
                i * 1.3,
                i * 0.79,
                i * 1.98,
                i * 2.61,
                0.18,
                5 * l * (1 - flip) * s**3,
                0,
            )
    rng = random.Random(45)
    for j in range(36):
        a = rng.choice([0.82, 2.22, 3.88, 5.37]) + rng.uniform(-0.36, 0.36)
        x, y = oval(a)
        m = life(f, rng.uniform(10, 21))
        u = rng.uniform(0.25, 0.78) + g * 0.45
        if m:
            dx, dy = cos(a + angle), sin(a + angle)
            dist = min(
                rng.uniform(0.75, 3),
                (3.56 - abs(x * u)) / abs(dx),
                (3.56 - abs(y * u)) / abs(dy),
            )
            b.shard(
                x * u,
                y * u,
                dx * dist,
                dy * dist,
                0.12 * m if j % 6 == 0 else 0.045 * m,
                3 * m * s**2,
                j % 4 == 1,
            )
    k = life(f, 34)
    w = [0.45, 0.68, 3.5][f] if f < 3 else 1 + 2.5 * exp(-0.38 * (f - 3))
    b.star(0, 0, w * k**0.4, 10 * k**0.55, aspect=min(3.58, 3.55 * s) / w)
    b.shard(0, -3.5 * s * k**0.4, 0, 7 * s * k**0.4, 0.39 * l, 4 * l, 0)


def rain(b, f):
    y = -2.5
    for i, lane in enumerate([-0.25, -1.58, 1.08, -0.98, 1.92, 0.38]):
        age = f - i - 1
        bounce = sat(age / 7)
        x = lane + [-0.19, -0.86, 0.29, -0.37, 0.58, 0.07][i] * bounce
        angle = i * 2.4 + age * (0.27 if i % 2 else -0.31)
        tilt = 0.35 + i * 1.23 + age * 0.57
        depth = 0.43 + 0.44 * abs(cos(tilt))
        c, s = cos(angle), sin(angle)
        thick = 0.13 * (1 - depth**2) ** 0.5
        z = y + 0.35 * (s * s + depth**2 * c * c) ** 0.5 + thick * abs(c) / 2
        z += max(0, -age) * 0.87 + (2.1 + 0.45 * (i % 3)) * bounce * (1 - bounce)
        l = sat(1 - max(0, age) / (12 + i))
        if l:
            # Overlapping soft ribbons spread the wake across the disc.
            top = min(3.56, z + 1.8 + f * 2.4) - 2.6 * (1 - l)
            base = z if age < 0 else y
            for j in range(-3, 4):
                b.ribbon(
                    lambda t: (
                        lane + 0.10 * j * (1 - t) ** 0.65,
                        base + (top - base) * t,
                    ),
                    lambda t: 0.51 * l * (1 - t) ** 0.56,
                    lambda t: 0.21
                    * l**1.6
                    * (1 - t) ** 1.2
                    * (1 - 0.055 * j * j)
                    * sat(t * 18),
                    phase=i + j - f * 0.11,
                )

        k = sat((11 + i * 0.6 - age) / 8)
        if k:
            r = 0.35 * k**0.45

            def point(a, u=1, side=0):
                # Interpolate from a pointed eye aperture to the circular rim.
                v = r * cos(a) * (u + 0.61 * (1 - u))
                w = r * depth * sin(a) * (
                    u + 0.27 * (1 - u) * abs(sin(a))
                ) + thick * k * (0.5 - side)
                return x + c * v - s * w, z + s * v + c * w

            def band(start, sweep, rows):
                h = len(b.xyz) * 0.00001
                for j in range(65):
                    a = start + sweep * j / 64
                    for m, (u, d, p) in enumerate(rows):
                        idx = len(b.xyz)
                        b.xyz.append((*point(a, u, d), h))
                        b.uv.extend((i + j / 64 - f * 0.08, 0.09 * u))
                        b.rgb.extend((p * k * (1 + 0.32 * cos(a - tilt)), 0, 0))
                        if j and m:
                            prev = idx - len(rows)
                            b.faces.append((prev - 1, prev, idx, idx - 1))

            band(
                0, 2 * pi, [(0, 0, 0.42), (0.18, 0, 1.02), (0.76, 0, 0.87), (1, 0, 1.5)]
            )
            band(pi, pi, [(1, 0, 1), (1, 0.5, 0.24), (1, 1, 1.7)])
            b.ribbon(
                lambda t: point(t * 2 * pi),
                0.123 * k,
                lambda t: k * (2.25 + 1.5 * cos(4 * pi * t - tilt)),
            )
            b.ribbon(lambda t: point(pi + t * pi, 1, 1), 0.09 * k, 1.8 * k)
            b.star(*point(tilt / 2), 0.32 * k, 5 * k)
        if 0 <= age < 9:
            m = 1 - age / 9
            b.star(lane, y, 0.69 * m, 6 * m)
            for j in range(7):
                a = 0.24 + 0.44 * j + 0.1 * sin(i + j)
                d = (0.66 + 0.29 * sin(7 * i + j * 5)) * (1 + age * 0.13)
                b.shard(lane, y, d * cos(a), d * sin(a), 0.095 * m, 4 * m * m, 0)
    l = life(f, 24)
    rng = random.Random(38)
    if f:
        for j in range(30):
            sign = (-1) ** j
            x = sign * rng.uniform(0.05, 1.6 + 0.25 * (1 - l))
            m = life(f, rng.uniform(12, 27))
            if m:
                b.shard(
                    x,
                    y,
                    sign * rng.uniform(0.25, 1.75),
                    rng.uniform(0.2, 1.75),
                    0.08 * m,
                    3.6 * m**1.6,
                    0,
                )
        b.shard(-3.55, y, 7.1, 0, 0.145 * l, 4 * l, 0)
        b.star(
            0,
            y,
            3.54 * life(f, 34) ** 0.72,
            9 * life(f, 34) ** 0.55,
            aspect=min(0.85, 0.30 / life(f, 34) ** 0.72),
        )


def wheel(b, f):
    s, g, h = motion(f)
    a = [0.38, 0.62, 0.75][f] if f < 3 else 0.78 + 0.21 * g
    step = pi / 6

    def rim(u, r=1):
        return r * (3.19 * cos(u) - 0.32 * sin(u)), r * (0.58 * cos(u) + 1.59 * sin(u))

    for j in range(12):
        u = a + (j - 0.5) * step
        l = life(f, 26 if not j else 19 + j % 5)
        if l:
            x, y = rim(u)
            b.shard(0, 0, x, y, 0.14 * l, 3.7 * l**0.65, 0)
            for k in range(3):
                b.ribbon(
                    lambda t: rim(u + step * t, 1 + k * 0.046 * bell(t)),
                    lambda t: [0.29, 0.09, 0.046][k] * l * bell(t) ** 0.78,
                    lambda t: [4.7, 2.4, 1.6][k] * l * bell(t) ** 0.42,
                    0.85 if k == 2 else 0,
                    0.22,
                    n=20,
                    phase=j + k - f * 0.13,
                )
    for j in range(12):
        l = life(f, 15 + j)
        if l:
            b.ribbon(
                lambda t: rim(j * 2.4 + g * 2 + 2 * t, 1.01 + 0.1 * sin(j * 4 + t * 3)),
                lambda t: 0.094 * l * (2.3 if f == 1 else 1) * bell(t),
                lambda t: 2.7 * l * bell(t),
                j % 3 == 0,
                phase=j - f * 0.13,
            )
    k = life(f, 34)
    for j in range(-5, 6):
        x, y = rim(a + j * step * 0.092 * k)
        b.ribbon(
            lambda t: (x * t, y * t),
            lambda t: 0.22 * t * k**1.45,
            lambda t: 2.3 * t * k**1.2,
            phase=j - f * 0.14,
        )
    x, y = rim(a)
    b.star(0, 0, 1.52 * life(f, 21), 10)
    for j in range(3):
        b.shard(
            x + 0.18,
            y + 0.24,
            min(3.39 - x, 1.08 - j * 0.33),
            0.48 + j * 0.44,
            0.068,
            3 * life(f, 15),
            j == 1,
        )
    b.star(x, y, min(3.57 - x, 1.16 * k**0.47), 11 * k**0.5, aspect=1.35)


def wing(b, f):
    s, g, h = motion(f)
    root = -3.02 - 0.25 * g
    for i, (length, y) in enumerate(
        [
            (6.52, 3.44),
            (6.44, 1.92),
            (5.94, 0.56),
            (5.64, -0.74),
            (4.77, -1.48),
            (3.86, -1.95),
            (3.15, -2.24),
            (2.45, -2.51),
            (1.87, -2.81),
        ]
    ):
        l = life(f, [28, 24, 34, 27, 21, 25, 19, 22, 17][i])
        if not l:
            continue
        for j, d in enumerate([0, 0.115, -0.16, 0.32, -0.28, 0.87, -0.54]):
            m = l if j == 0 else min(l, life(f, 25 - j))
            if not m:
                continue

            def path(t):
                u = t * (1 - 0.018 * j)
                return (
                    root + length * s * u * (1 - 0.23 * h),
                    -0.21
                    + s
                    * (
                        (y + 0.21) * u * (1 - 0.69 * g)
                        + (0.62 - 0.118 * i + d) * bell(u)
                        + 0.13 * g * sin(5 * u)
                    ),
                )

            w = [0.59, 0.16, 0.095, 0.078, 0.062, 0.05, 0.04][j] * (1 - 0.06 * i)
            b.ribbon(
                path,
                lambda t: w * m ** (1.38 if i == 2 else 1.68) * bell(t**1.35) ** 1.18,
                lambda t: [3.35, 1.9, 1.6, 1.2, 1, 0.86, 0.76][j]
                * m**1.08
                * bell(t) ** 0.36,
                lambda t: sat((t - 0.655) * 8),
                0.24,
                phase=i + j * 3 - f * 0.12,
            )
    b.star(
        root, -0.21, 0.56 * life(f, 34) ** 0.19, 11 * life(f, 34) ** 0.5, aspect=1.72
    )


def flow(b, f):
    s, g, h = motion(f)
    x = [1.9, 2.86, 3.01][f] if f < 3 else 3.04 + 0.18 * g
    scale = [0.78, 0.97, 1][f] if f < 3 else 1 - 0.07 * g - 0.55 * h
    height = (0.6 + 0.4 * s) * (1 - 0.47 * g)
    rng = random.Random(32)
    for j in range(23):
        d = rng.uniform(-0.29, 1.24)
        l = life(f, rng.uniform(14, 30))
        length = rng.uniform(0.57, 1)
        if j < 4:
            d = [0, 0.12, -0.12, 0.03][j]
            length = 1
            l = life(f, 33 - j * 3)
        if not l:
            continue

        def path(t):
            u = 1 - length * (1 - t)
            return x + scale * (
                -6.52 + 8.3 * u - 0.75 * u**3 - 2.01 * u**13
            ), height * (
                -0.54
                + 0.15 * sin(8 * u - 2.6 + g)
                - 0.04 * bell(u) ** 2
                + 1.23 * u**8
                + d * (1 - u**3)
            )

        w = [0.74, 0.22, 0.15, 0.11][j] if j < 4 else 0.078
        p = [3.7, 1.7, 1.5, 2][j] if j < 4 else 1.41
        b.ribbon(
            path,
            lambda t: w * l**1.45 * t**1.15 * sat((1 - t) * 10) ** 0.75,
            lambda t: p * l**0.79 * t**1.2 * sat((1 - t) * (9 if j < 4 else 3)),
            skew=0.79,
            n=96,
            phase=j - f * 0.14,
        )
    b.star(
        x + 0.014,
        0.06,
        0.46 * life(f, 34) ** 0.38,
        11 * life(f, 34) ** 0.5,
        aspect=1.87,
    )


# Apply the tighter vertical frame window after the kit builds the halo.
if sys.argv[sys.argv.index("--") + 1] == "flow":
    import numpy as np

    kit_post = lk.post

    def flow_post(e, a):
        y = abs((np.arange(len(e)) + 0.5) * 8 / len(e) - 4)
        u = np.clip((1.3 - y) / 0.31, 0, 1)
        return kit_post(e, a) * (u * u * (3 - 2 * u))[:, None, None]

    lk.post = flow_post

lk.run(dict(coins=coins, rain=rain, wheel=wheel, wing=wing, flow=flow))
