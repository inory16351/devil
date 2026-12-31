import os, sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *


# 면의 두 번째 좌표에 열의 분포와 두께를 담는다
def cloth(f, path, a, heat=1, n=144, m=18, seed=0, smear=0.94):
    verts = []
    uv = []
    light = []
    for i in range(n + 1):
        for j in range(m + 1):
            u, v = i / n, j / m
            x, y, z, h, d = path(u, v)
            verts.append((x, y, z))
            uv.append((u, v))
            light.append((h, d))
    faces = [(i, i + m + 1, i + m + 2, i + 1) for i in range(n * (m + 1)) if i % (m + 1) != m]
    p = Paint()
    u, v, _ = p.n("SeparateXYZ", p.n("TexCoord").outputs["UV"]).outputs
    attr = p.n("UVMap")
    attr.uv_map = "Light"
    h, d, _ = p.n("SeparateXYZ", attr.outputs[0]).outputs

    def noise(freq):
        xyz = p.n("CombineXYZ", p.mad(u, freq / 22, -0.064 * f), p.mul(v, freq), seed).outputs[0]
        return p.n("TexNoise", xyz, None, 1, 1, 0.4).outputs[0]

    g = p.ramp(p.mad(noise(12), 0.7, p.mul(noise(31), 0.3)), 0.425, 0.57)
    dry = smooth(5, 27, f)
    ink = 1 if smear == 0 or f == 1 else p.mad(g, 0.27 + 0.45 * dry, 0.73 - 0.45 * dry)
    hot = p.mul(h, p.mad(g, 0.64, 0.57))
    flash = smear if f == 1 else 0
    hot = p.mad(hot, heat * (1 - flash), flash, True)
    obj = mesh("Fold", verts, faces, p.finish(hot, p.mul(p.mul(d, a), ink)), uv)
    layer = obj.data.uv_layers.new(name="Light")
    layer.data.foreach_set("uv", [x for face in faces for i in face for x in light[i]])


def bell(x):
    return exp(-x * x)


def split(f):
    t, w, a = phase(f)
    L = [0.69, 2.67][f] if f < 2 else 3.54 * (1 - 0.85 * t**1.43)
    H = [0.09, 0.4][f] if f < 2 else (1 - 0.91 * t) * (0.95 + 0.07 * sin(f * 0.55))

    def pos(q, y, z):
        x = L * q + ([-2.51, -0.76][f] if f < 2 else 0.56 * t)
        return (0.91 * x - 0.41 * y, 0.41 * x + 0.91 * y + 0.12 * min(1, L / 2) * sin(4 * q + 3 * t), z)

    knots = [-0.85, -0.68, -0.47, 0.42, 0.61, 0.79, 0.91]
    knots = [b * (1 - 0.85 * smooth(4, 30, f) * (1 - abs(b))) for b in knots]

    def gap(q, s):
        return (
            s
            * H
            * (1 - q * q) ** 0.84
            * (1 + 0.11 * sin(7 * q + s * 2 + 4 * t) - sum(0.21 * bell((q - b) / 0.052) for b in knots))
        )

    cloth(
        f,
        lambda u, v: (*pos(2 * u - 1, (1 - v) * gap(2 * u - 1, -1) + v * gap(2 * u - 1, 1), -0.4), 0, 1),
        a,
        m=3,
        smear=0,
    )
    for s in (-1, 1):

        def lip(u, v):
            q = 2 * u - 1
            r = (
                (1 - q * q) ** 0.57
                * w
                * (0.54 + 0.18 * sin(10 * q + s + 4 * t) + 0.24 * bell((q + 0.25 * s) / 0.3))
            )
            return (
                *pos(q, gap(q, s) + s * r * (1.5 * v - 0.15), r * sin(pi * v)),
                0.09 + 0.83 * bell((v - 0.19) / 0.093) + 0.32 * bell((v - 0.44) / 0.14),
                1 - 0.86 * smooth(0.64, 1, v),
            )

        cloth(f, lip, a, 1 - 0.61 * t, seed=s)
    if f >= 1:
        for i, b in enumerate(knots):

            def thread(u):
                q = b + (0.133 if i % 2 else -0.091) * (1 - 0.75 * t) * (u - 0.5)
                return pos(
                    q,
                    (1 - u) * gap(q, -1)
                    + u * gap(q, 1)
                    + (0.5 - u) * (-w * (0.36 + 0.78 * (1 - abs(b)))),
                    0.86 + 0.24 * sin(pi * u),
                )

            horn(
                thread,
                lambda u: w * (0.05 + 0.032 * sin(pi * u) ** 2),
                20,
                8,
                heat=0.83 - 0.46 * t,
                alpha=a,
                bevel=0,
            )
        sweep(
            f,
            lambda u: pos(0.072 * (u - 0.5), H * (u - 0.5) * 1.73, 0.54),
            lambda u: 0.265 * w * sin(pi * u) ** 1.2,
            flash=0.86,
            heat=1 - 0.39 * t,
            alpha=a,
            wind=0.48,
            fray=0,
        )


def ring(f):
    t, w, a = phase(f)
    R = [0.17, 0.71][f] if f < 2 else 0.98 + 0.095 * (1 - (1 - t) ** 3)

    def wave(u, v):
        b = tau * (0.5 - u) - 0.33
        c, s = cos(b), sin(b)
        front = (1 - s) * 0.5
        surge = bell((b + 1.16 - 0.47 * t) / 0.36) + 0.74 * bell((b + 2.3 - 0.64 * t) / 0.25)
        h = (
            (0.39 + 0.48 * front**2 + 0.36 * surge + 0.066 * sin(7 * b + f * 0.24))
            * w
            * R
            * (1 - 0.63 * t)
        )
        d = h * (1.54 * (1 - v) - 0.18 * sin(pi * v) + 0.27 * front * bell((v - 0.73) / 0.127))
        z = h * (sin(pi * v * 0.86) ** 3 + 0.17 * v)
        return (
            (3.49 * R - d) * c,
            (1.96 * R - d) * s + 0.31 * z,
            z,
            (0.11 + 0.81 * bell((v - 0.71) / 0.068) + 0.61 * bell((v - 0.36) / 0.055))
            * (0.61 + 0.65 * surge + 0.12 * front + 0.37 * bell((b - 1.94 + 0.69 * t) / 0.42)),
            smooth(0, 0.19, v) * (1 - 0.78 * smooth(0.87, 1, v)),
        )

    cloth(f, wave, a, 1 - 0.54 * t, 240, 32)


def dust(f):
    t, w, a = phase(f)
    r = [0.17, 0.79][f] if f < 2 else 1 - 0.48 * t
    x = -3.52 if f < 2 else -3.52 + 3.78 * t**1.1
    h = w * (1 - 0.39 * t) * (0.38 if f == 0 else 1)

    def base(u, v):
        y = (0.24 + 0.92 * u + 0.29 * bell((u - 0.37) / 0.08) + 0.77 * bell((u - 0.68) / 0.19)) * sin(
            pi * u
        ) ** 0.48
        return (
            x + 6.45 * r * u,
            -0.77 + h * y * v,
            0.36 * y * sin(pi * v),
            0.057 + 0.52 * bell((v - 0.84) / 0.055) + 0.34 * bell((v - 0.32) / 0.052),
            1 - 0.74 * smooth(0.87, 1, v),
        )

    cloth(f, base, a, 1 - 0.54 * t, smear=0.65)
    for i, (cx, sz) in enumerate(((0.441, 0.47), (0.632, 0.83), (0.836, 1.03))):

        def roll(u, v):
            b = 3.53 - 7.14 * u - 1.89 * t + 0.27 * i
            radius = sz * (1 - 0.85 * u**4) * (0.06 + 1.02 * v) * (1 + 0.088 * sin(4 * b + 4 * t + i))
            return (
                x + 6.12 * r * cx + r * radius * (1.1 * cos(b) - 0.22 * sin(b) + 0.19 * sin(2 * b)),
                -0.77 + h * sz * 0.84 + h * radius * sin(b),
                0.51 + 0.32 * u + 0.32 * i + 0.13 * sin(pi * v),
                (0.06 + 0.73 * bell((v - 0.78) / 0.067) + 0.31 * bell((v - 0.59) / 0.07))
                * (0.45 + 1.45 * bell((u - 0.57 + 0.22 * t) / 0.12)),
                smooth(0, 0.14, u) * (1 - 0.84 * smooth(0.82, 1, v)),
            )

        cloth(f, roll, a, 1 - 0.5 * t, seed=i + 5, smear=0.84)

    def drag(u, v):
        return (
            x + r * (6.33 * u + 0.16 * sin(pi * v)),
            -0.77 + h * (0.07 + 0.51 * v**2 + 0.12 * sin(9 * u - 6 * t)) * sin(pi * u) ** 0.68,
            1.85 + 0.1 * sin(pi * v),
            0.08 + 0.48 * bell((v - 0.8) / 0.087) + 0.34 * bell((v - 0.53) / 0.12),
            0.94 * (1 - smooth(0.76, 1, v)),
        )

    cloth(f, drag, a, 1 - 0.62 * t, seed=10)


if __name__ == "__main__":
    run(globals())
