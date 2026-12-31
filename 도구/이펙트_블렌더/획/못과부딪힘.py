import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from vfx import *
from mathutils.geometry import tessellate_polygon


# 길이 방향으로 늘인 보로노이 조각
def clip(p, a, b, c):
    out = []
    x, y = p[-1]
    d = x * a + y * b - c
    for u, v in p:
        e = u * a + v * b - c
        if (d > 0) != (e > 0):
            t = d / (d - e)
            out.append((x + t * (u - x), y + t * (v - y)))
        if e <= 0:
            out.append((u, v))
        x, y, d = u, v, e
    return out


def paint(k):
    if k not in mats:
        h = [0.055, 0.43, 0.756, 1, 0.53][k]
        h *= 1 - 0.72 * ease((F - 24) / 11, 1.3)
        if k == 3:
            h -= 0.24 * ease((F - 7) / 6)
        s = Shader("녹")
        uv = s.node("TexCoord").outputs["Object"]
        n = s.node("TexNoise", s.node("Mapping", uv, (0, 0, 0), (0, 0, 0), (2.4, 3, 1)).outputs[0])
        n.inputs["Detail"].default_value = 2
        cut = 0.18 + 0.136 * ease((F - 7) / 7) + 0.075 * ease((F - 16) / 14)
        alpha = s.math("GREATER_THAN", n.outputs[0], cut)
        if k == 4:
            alpha = s.math("MULTIPLY", alpha, 0.33)
        mats[k] = s.finish(h, alpha, 0.62 * h**9 if k == 3 else 0)
    return mats[k]


def piece(origin, angle, length, width, art, seed, delay=0, mode="forward", density=1):
    global Z
    rng = random.Random(seed)
    C, S = cos(angle), sin(angle)
    sites = [(rng.uniform(-0.04, 1.04), rng.uniform(-0.55, 0.55)) for i in range(int(22 * density))]
    triangles = []
    for j, (k, p) in enumerate(art):
        Z += 0.003
        for ids in tessellate_polygon([[Vector((x, y, 0)) for x, y in p]]):
            triangles.append((k, Z, [p[i] for i in ids]))
    for x, y in sites:
        bias = (x if mode == "forward" else 1 - x) * 5
        start = (
            (17 if mode == "tag" else 12)
            + delay
            + bias * (1.35 if mode == "back" else 0.8)
            + rng.uniform(-1, 2)
        )
        if mode == "tag":
            start = max(16, start - 1)
        end = min(35, start + rng.uniform(9, 16) if mode == "tag" else start + rng.uniform(10, 19))
        t = clamp((F - start) / (end - start))
        q = (1 - t**1.25) * (1 - 0.27 * t * t)
        drift = ease(t) * rng.uniform(0.12, 0.53)
        side = ease(t) * rng.uniform(-0.35, 0.35)
        fall = clamp((F - 24) / 11) ** 2 * rng.uniform(0.35, 1.3)
        if mode == "sink":
            fall = 0.45 * fall + t * 0.69
        rot = t * rng.uniform(-0.74, 0.74)
        # 사라진 조각도 난수를 소비해야 남은 조각의 궤적이 고정된다
        if t >= 1:
            continue
        ox = origin[0] + C * (length * x + drift) - S * (width * y + side)
        oy = origin[1] + S * (length * x + drift) + C * (width * y + side) - fall
        A, B = q * cos(angle + rot), q * sin(angle + rot)
        planes = sorted(
            [
                ((u - x) * 5, (v - y), ((u * u - x * x) * 5 + v * v - y * y) / 2)
                for u, v in sites
                if (u, v) != (x, y)
            ],
            key=lambda p: p[0] ** 2 / 5 + p[1] ** 2,
        )
        for k, z, p in triangles:
            for a, b, c in planes:
                p = clip(p, a, b, c)
                if len(p) < 3:
                    break
            if len(p) < 3:
                continue
            vs, fs = batch.setdefault(k, ([], []))
            fs.append(tuple(range(len(vs), len(vs) + len(p))))
            for u, v in p:
                l, w = (u - x) * length, (v - y) * width
                vs.append((ox + A * l - B * w, oy + B * l + A * w, z))


iron = [
    (
        0,
        [
            (0, -0.46),
            (0.09, -0.52),
            (0.13, -0.26),
            (0.49, -0.19),
            (0.52, -0.14),
            (0.55, -0.17),
            (1, 0),
            (0.34, 0.23),
            (0.13, 0.28),
            (0.09, 0.5),
            (0, 0.45),
        ],
    ),
    (1, [(0.08, 0.03), (0.7, -0.08), (1, 0), (0.28, 0.24), (0.09, 0.28)]),
    (2, [(0.1, 0.28), (0.38, 0.18), (0.32, 0.15), (0.67, 0.1), (1, 0), (0.31, 0.12), (0.11, 0.16)]),
    (1, [(0, -0.46), (0.055, -0.5), (0.086, 0.44), (0.025, 0.5)]),
    (2, [(0, -0.46), (0.027, -0.38), (0.045, 0.34), (0.09, 0.5), (0, 0.45)]),
    (3, [(0.02, 0.42), (0.084, 0.49), (0.14, 0.23), (0.53, 0.14), (0.135, 0.18), (0.09, 0.24)]),
    (1, [(0.16, -0.24), (0.2, 0.22), (0.24, 0.2), (0.18, -0.24)]),
    (2, [(0.17, -0.23), (0.21, 0.22), (0.217, 0.21)]),
]


def ray(x, y, a, l, w, k, seed, d=0, mode="back"):
    piece(
        (x, y),
        a,
        l,
        w,
        [(k, [(0, 0), (0.24, 0.5), (0.55, 0.17), (0.44, 0.27), (1, 0), (0.32, -0.5)])],
        seed,
        d,
        mode,
        0.32,
    )


# 충격을 따라 날아가는 붓끝
def flecks(x, y, a, seed):
    rng = random.Random(seed)
    for i in range(7):
        age = (F - 1 - rng.uniform(0, 1.4)) / rng.uniform(9, 12)
        angle = a + (-1) ** i * rng.uniform(0.26, 1.23)
        radius = rng.uniform(0.88, 1.62) * ease(age)
        if 0 < age < 1:
            ray(
                x + radius * cos(angle),
                y + radius * sin(angle),
                angle,
                (0.68 - 0.044 * i) * sin(pi * age) ** 0.65,
                0.125 * sin(pi * age),
                2 if i % 3 else 3,
                200 + i,
                -1,
            )


def draw(f):
    global F, Z, batch, mats
    F, Z, batch, mats = f, 0, {}, {}
    bpy.context.scene.render.threads = 1
    g = ease((f - 3) / 4, 1.6)
    w = 0.074 + 0.16 * ease(f / 4) + 0.766 * g
    if name in ("stab", "nail"):
        tag = name == "nail"
        a = -1.34 if tag else -0.69
        l = (4.8 if tag else 5.85) * (0.76 + 0.24 * ease(f / 6))
        x, y = (-0.85, 2.93) if tag else (-3.03, 2.45)
        x -= 0.36 * (1 - g)
        y += 0.39 * (1 - g)
        if not tag:
            for i, (off, ang, L) in enumerate(
                [(0.52, 0.055, 5.35), (-0.51, -0.047, 4.65), (0.77, 0.01, 2.85)]
            ):
                ray(
                    x + 0.79,
                    y - 0.67 + off,
                    a + ang,
                    L,
                    w * (0.22 if i < 2 else 0.1),
                    4 if i == 2 else 2,
                    52 + i,
                )
            ray(-0.8, 0.65, a, 5.3, w * 0.155, 3, 33)
            flecks(1.68, -1.28, a, 7)
            for i in (-1, 1):
                ray(x + 0.54, y - 0.44 + i * 0.38, a + i * 0.012, 4.1, w * 0.31, 4, 35 + i)
        piece((x, y), a, l, 1.89 * w, iron, 23, 0, "tag" if tag else "forward", 2)
        if tag:
            X, Y = x + 0.54, y - 1.03
            piece(
                (X, Y),
                -0.92 - 0.21 * sin(f * 0.46) * (1 - g),
                2.29,
                1.03 * w,
                [
                    (1, [(0, 0), (0.24, 0.39), (1, 0.4), (0.91, 0.05), (1, -0.45), (0.23, -0.4)]),
                    (
                        2,
                        [
                            (0.17, 0.28),
                            (0.24, 0.39),
                            (1, 0.4),
                            (0.88, 0.24),
                            (0.38, 0.23),
                            (0.96, 0.15),
                            (0.97, -0.32),
                            (0.25, -0.33),
                        ],
                    ),
                    (0, [(0.34, 0), (0.51, 0.18), (0.73, 0), (0.5, -0.2)]),
                    (3, [(0.46, 0), (0.52, 0.12), (0.57, 0), (0.52, -0.12)]),
                    (0, [(0.16, 0), (0.21, 0.1), (0.26, 0), (0.21, -0.11)]),
                    (1, [(0.75, 0.13), (0.81, 0.1), (0.84, -0.22), (0.78, -0.2)]),
                ],
                55,
                0,
                "tag",
            )
            ray(X - 0.77, Y + 0.14, -0.43, 1.21, 0.23 * w, 2, 13, 6, "tag")
    elif name == "spikes":
        flecks(0.1, -1.52, 1.58, 12)
        for i, (a, l) in enumerate(
            [(2.78, 3.26), (0.49, 3.48), (2.19, 4.78), (0.99, 5.12), (1.66, 5.78)]
        ):
            b = ease((f - 2 - i % 3) / max(1, 5 - i % 3))
            ray(0.01, -2.28, a + 0.083, l * 0.87 * (0.3 + 0.7 * b), w * 0.4, 4, 34 + i, -2, "sink")
            piece((0.01, -2.36), a, l * (0.3 + 0.7 * b), w * 1.43, iron, 80 + i, -2 + i * 0.74, "sink")
    else:
        flecks(0, -0.29, 1.45, 31)
        for i, a in enumerate([2.85, 0.24, 2.46, 0.73, 2.06, 1.19, 1.66]):
            ray(0, -0.99, a - 0.077, (3.06 + 0.14 * i) * (0.54 + 0.46 * g), w * 0.46, 4, 17 + i, -3)
            ray(
                0,
                -0.91,
                a,
                (3.28 + 0.16 * i) * (0.54 + 0.46 * g),
                w * (0.65 if i % 2 else 0.39),
                [1, 2, 2, 1, 2, 2, 3][i],
                90 + i,
                -4 + 0.58 * i,
            )
        piece(
            (-3.28, -0.46),
            -0.26,
            3.54,
            3.32 * w,
            [
                (
                    1,
                    [
                        (0, 0.39),
                        (0.18, 0.18),
                        (0.42, 0.09),
                        (0.32, 0.23),
                        (0.3, 0.44),
                        (0.48, 0.24),
                        (0.8, 0.13),
                        (1, -0.04),
                        (0.68, -0.38),
                        (0.41, -0.41),
                        (0.18, -0.34),
                        (0.4, -0.27),
                        (0.15, -0.22),
                        (0.02, -0.09),
                        (0.35, -0.16),
                    ],
                ),
                (
                    2,
                    [
                        (0.05, 0.3),
                        (0.61, -0.03),
                        (0.48, 0.17),
                        (0.91, -0.07),
                        (0.65, -0.3),
                        (0.35, -0.32),
                        (0.54, -0.2),
                        (0.24, -0.09),
                        (0.45, -0.1),
                    ],
                ),
                (
                    3,
                    [
                        (0.43, 0.01),
                        (0.79, -0.13),
                        (0.71, 0),
                        (1, -0.03),
                        (0.67, -0.23),
                        (0.54, -0.22),
                        (0.63, -0.17),
                    ],
                ),
            ],
            63,
        )
        piece(
            (3.23, 0.04),
            -2.68,
            3.68,
            3.5 * w,
            [
                (
                    2,
                    [
                        (0, 0),
                        (0.09, 0.29),
                        (0.23, 0.46),
                        (0.44, 0.56),
                        (0.63, 0.51),
                        (0.81, 0.36),
                        (1, 0),
                        (0.55, 0.19),
                        (0.26, 0.15),
                    ],
                ),
                (
                    0,
                    [
                        (0, 0),
                        (0.12, 0.29),
                        (0.24, 0.42),
                        (0.44, 0.51),
                        (0.5, 0.49),
                        (0.59, 0.4),
                        (0.57, 0.46),
                        (0.78, 0.34),
                        (0.79, 0.26),
                        (0.83, 0.31),
                        (1, 0),
                        (0.66, 0.14),
                        (0.37, 0.21),
                        (0.19, 0.15),
                    ],
                ),
                (1, [(0.12, 0.2), (0.35, 0.36), (0.57, 0.36), (0.37, 0.32)]),
                (1, [(0.65, 0.36), (0.76, 0.28), (0.82, 0.09), (0.74, 0.13)]),
            ],
            72,
        )
        for i in range(4):
            ray(0, -1.36, i * pi / 2, 1.51 * w, 0.64 * w, 3, 110 + i, -1)
    for k, (vs, fs) in batch.items():
        mesh(vs, fs, paint(k))
    if name == "stab":
        impact((-3.6, 2.95, 1), (3.61, -2.99, 1), f - 3)


args = sys.argv[sys.argv.index("--") + 1 :]
name = args[0]
if len(args) == 2:
    sys.argv.append("384")
if len(args) < 4:
    sys.argv.append(",".join(map(str, range(36))))
render({name: draw})
