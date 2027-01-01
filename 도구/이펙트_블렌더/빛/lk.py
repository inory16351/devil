"""Orthographic additive light flipbook kit."""

import bpy, math, sys, os, tempfile, struct, zlib
import numpy as np
from math import sin, cos, pi


def setup(size):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.render.engine = "CYCLES"
    c = s.cycles
    c.device = "CPU"
    c.samples = 8
    c.use_denoising = False
    c.use_adaptive_sampling = False
    c.max_bounces = 0
    c.transparent_max_bounces = 512
    c.filter_width = 1.2
    s.world = bpy.data.worlds.new("Black")
    s.world.color = (0, 0, 0)
    cam = bpy.data.cameras.new("Top")
    cam.type = "ORTHO"
    cam.ortho_scale = 8
    s.camera = bpy.data.objects.new("Top", cam)
    s.collection.objects.link(s.camera)
    s.camera.location.z = 10
    r = s.render
    r.resolution_x = r.resolution_y = size
    r.resolution_percentage = 100
    r.image_settings.file_format = "OPEN_EXR"
    r.image_settings.color_depth = "32"
    s.view_settings.view_transform = "Raw"
    return s


def material():
    m = bpy.data.materials.new("Light")
    m.use_nodes = True
    t = m.node_tree
    t.nodes.clear()

    def node(name, *args):
        n = t.nodes.new("ShaderNode" + name)
        for i, a in enumerate(args):
            if isinstance(a, bpy.types.NodeSocket):
                t.links.new(a, n.inputs[i])
            else:
                n.inputs[i].default_value = a
        return n

    def op(name, *args):
        n = node("Math", *args)
        n.operation = name
        return n.outputs[0]

    uv = node("TexCoord").outputs["UV"]
    u, v, _ = node("SeparateXYZ", uv).outputs
    profile = op("EXPONENT", op("MULTIPLY", -6.0, op("ABSOLUTE", v)))
    noise = node("TexNoise", node("CombineXYZ", u, op("MULTIPLY", v, 28.0)).outputs[0])
    noise.inputs["Scale"].default_value = 2
    noise.inputs["Detail"].default_value = 1
    strength = op("MULTIPLY", profile, op("MULTIPLY", 2.0, noise.outputs[0]))
    a = node("Attribute")
    a.attribute_name = "energy"
    em = node("Emission", a.outputs[0], strength)
    node(
        "OutputMaterial",
        node("AddShader", em.outputs[0], node("BsdfTransparent").outputs[0]).outputs[0],
    )
    return m


class Batch:
    def __init__(self, frame):
        self.f = frame
        self.xyz = []
        self.uv = []
        self.rgb = []
        self.faces = []

    def ribbon(self, path, width, power, accent=0, skew=0.5, n=56, phase=None):
        def val(a, t):
            return a(t) if callable(a) else a

        if phase is None:
            phase = -self.f * 0.08 + len(self.xyz) * 0.137
        pts = [path(i / n) for i in range(n + 1)]
        z = len(self.xyz) * 0.00001
        for i, (x, y) in enumerate(pts):
            t = i / n
            dx, dy = np.subtract(pts[min(n, i + 1)], pts[max(0, i - 1)])
            w = val(width, t) / max(1e-9, math.hypot(dx, dy))
            a = val(accent, t)
            p = val(power, t)
            k = len(self.xyz)
            for v, d in [(-1, -2 * skew), (0, 0), (1, 2 * (1 - skew))]:
                self.xyz.append((x - dy * w * d, y + dx * w * d, z))
                self.uv.extend((phase + t, v))
                self.rgb.extend((p * (1 - a), p * a, 0))
            if i:
                for j in (k, k + 1):
                    self.faces.append((j - 3, j - 2, j + 1, j))

    def shard(self, x, y, dx, dy, w, p, accent=1):
        self.ribbon(
            lambda t: (x + dx * t, y + dy * t),
            lambda t: w * sin(pi * t),
            lambda t: p * sin(pi * t),
            accent,
            n=10,
        )

    def star(self, x, y, r, p=6, accent=0, aspect=1, angle=0):
        if r <= 0 or p <= 0:
            return
        for i in range(4):
            a = angle + i * pi / 2
            l = r * (aspect if i % 2 else 1)
            self.ribbon(
                lambda t: (x + l * cos(a) * t, y + l * sin(a) * t),
                lambda t: r * (0.14 * (1 - t) ** 6 + 0.045 * (1 - t)),
                lambda t: p * (1 - t) ** 2,
                accent,
                n=24,
            )

    def build(self, s, m):
        mesh = bpy.data.meshes.new("Ribbons")
        mesh.from_pydata(self.xyz, [], self.faces)
        ids = np.empty(len(mesh.loops), np.int32)
        mesh.loops.foreach_get("vertex_index", ids)
        mesh.uv_layers.new().data.foreach_set(
            "uv", np.asarray(self.uv, "f").reshape(-1, 2)[ids].ravel()
        )
        mesh.attributes.new("energy", "FLOAT_VECTOR", "POINT").data.foreach_set(
            "vector", np.asarray(self.rgb, "f")
        )
        mesh.materials.append(m)
        obj = bpy.data.objects.new("Light", mesh)
        s.collection.objects.link(obj)
        return mesh


def post(e, a):
    n = len(e)
    y = np.fft.fftfreq(n)[:, None]
    x = np.fft.rfftfreq(n)
    q = -2 * pi * pi * (x * x + y * y) * (n / 512) ** 2
    h = np.fft.irfft2(
        np.fft.rfft2(e)
        * sum(w * np.exp(q * r * r) for w, r in ((0.5, 6), (0.3, 18), (0.2, 48))),
        s=e.shape,
    )
    d = np.clip((1 - abs((np.arange(n) + 0.5) * 2 / n - 1)) * 10, 0, 1)
    d = d * d * (3 - 2 * d)
    d[0] = d[-1] = 0
    return np.stack((e / 4, a / 4, h), 2) * (d[:, None] * d)[..., None]


def encode(path, data):
    def num(i):
        return struct.pack(">I", i)

    def chunk(tag, b):
        return num(len(b)) + tag + b + num(zlib.crc32(tag + b))

    rgb = np.rint(255 * np.sqrt(np.clip(data, 0, 1))).astype("uint8")
    with open(path, "wb") as f:
        f.write(
            b"\x89PNG\r\n\x1a\n"
            + chunk(b"IHDR", num(len(rgb)) * 2 + bytes([8, 2, 0, 0, 0]))
            + chunk(
                b"IDAT",
                zlib.compress(b"".join(b"\0" + row.tobytes() for row in rgb[::-1])),
            )
            + chunk(b"IEND", b"")
        )


def run(effects, loops=()):
    name, parent, *args = sys.argv[sys.argv.index("--") + 1 :]
    draw = effects[name]
    size = int(args[0]) if args else 512
    out = os.path.join(parent, name)
    os.makedirs(out, exist_ok=True)
    s = setup(size)
    m = material()
    with tempfile.TemporaryDirectory() as tmp:
        s.render.filepath = os.path.join(tmp, "frame.exr")
        for f in map(int, args[1:] or range(36)):
            b = Batch(f)
            if f < 34 or name in loops:
                draw(b, f)
            data = np.zeros((size, size, 3))
            if b.faces:
                mesh = b.build(s, m)
                bpy.ops.render.render(write_still=True)
                im = bpy.data.images.load(s.render.filepath)
                pix = np.empty(size * size * 4, "f")
                im.pixels.foreach_get(pix)
                data = post(*pix.reshape(size, size, 4).transpose(2, 0, 1)[:2])
                bpy.data.images.remove(im)
                bpy.data.objects.remove(
                    next(o for o in s.objects if o.data == mesh), do_unlink=True
                )
                bpy.data.meshes.remove(mesh)
            encode(os.path.join(out, f"{f:02}.png"), data)
