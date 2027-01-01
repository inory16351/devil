using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Pact
{
    /// <summary>화면 좌표(1280x720)로 그림을 그리는 도구. 위에서 비스듬히 내려다보는 카메라 계산도 여기 있다.</summary>
    public sealed class Draw
    {
        public const float W = 1280, H = 720, ST = .7578425f, CT = .6524375f, Dist = 1080, CY = 392, BaseZoom = .47f;
        public float CamX, CamZ, Zoom = BaseZoom, OffX, OffY; public CommandBuffer Cmd; /// 은신처처럼 다른 카메라를 쓸 때 끼운다
        public Func<float, float, float, Vector3> Map;
        readonly List<Mesh> pool = new List<Mesh>(); int used; readonly List<Vector3> pos = new List<Vector3>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<Vector4> col = new List<Vector4>(), par = new List<Vector4>(); readonly List<int> tri = new List<int>();
        readonly List<Vector3> qp = new List<Vector3>(); readonly List<Vector2> qu = new List<Vector2>(); readonly List<Vector4> qc = new List<Vector4>(), qm = new List<Vector4>(); readonly List<int> qi = new List<int>();
        public readonly MaterialPropertyBlock Block = new MaterialPropertyBlock();

        public void Begin(CommandBuffer c) { Cmd = c; used = 0; }
        Mesh Next() { if (used == pool.Count) { var m = new Mesh { name = "그리기" }; m.MarkDynamic(); m.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f); pool.Add(m); } return pool[used++]; }

        /// <summary>땅 위의 점을 화면 좌표로 바꾼다. z는 그 자리의 배율이다.</summary>
        public Vector3 Proj(float x, float y, float z)
        { if (Map != null) return Map(x, y, z); float dx = x - CamX, dz = z - CamZ, s = Dist / (Dist + dz * CT) * Zoom; /* 높이로는 크기를 바꾸지 않는다. 서 있는 그림과 그 위의 빛이 화면 가장자리에서 어긋나기 때문이다 */ return new Vector3(640 + dx * s + OffX, CY - (dz * ST + y * CT) * s + OffY, s); }

        /// <summary>그림을 촘촘한 격자로 나누고 점마다 fn으로 옮겨 그린다.</summary>
        public void Sprite(string name, Func<Vector2, Vector2> fn, Material mat, int pass)
        {
            var m = Art.Images[name]; int nx = Mathf.Max(1, Mathf.CeilToInt(m.w / (float)m.st)), ny = Mathf.Max(1, Mathf.CeilToInt(m.h / (float)m.st)); pos.Clear(); uv.Clear(); tri.Clear();
            for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) { float x = Mathf.Min(m.w, i * m.st), y = Mathf.Min(m.h, j * m.st); var q = fn(new Vector2(x * m.k, y * m.k)); pos.Add(new Vector3(q.x, q.y, 0)); uv.Add(new Vector2(x / m.w, 1 - y / m.h)); }
            for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++) { int a = j * (nx + 1) + i; tri.Add(a); tri.Add(a + 1); tri.Add(a + nx + 1); tri.Add(a + 1); tri.Add(a + nx + 2); tri.Add(a + nx + 1); }
            var me = Next(); me.Clear(); me.SetVertices(pos); me.SetUVs(0, uv); me.SetTriangles(tri, 0, false); Block.SetTexture("_MainTex", m.tex); Cmd.DrawMesh(me, Matrix4x4.identity, mat, 0, pass, Block);
        }
        public void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color rgb, float alpha, float kind, float t = 0, float seed = 0, float e = 0)
        {
            int o = qp.Count; qp.Add(a); qp.Add(b); qp.Add(c); qp.Add(d); qu.Add(new Vector2(-1, -1)); qu.Add(new Vector2(1, -1)); qu.Add(new Vector2(-1, 1)); qu.Add(new Vector2(1, 1));
            var C = new Vector4(rgb.r, rgb.g, rgb.b, alpha); var Q = new Vector4(kind, t, seed, e); for (int i = 0; i < 4; i++) { qc.Add(C); qm.Add(Q); } qi.Add(o); qi.Add(o + 1); qi.Add(o + 2); qi.Add(o + 1); qi.Add(o + 3); qi.Add(o + 2);
        }
        /// <summary>땅에 눕힌 이펙트. 바닥의 원과 똑같은 원근으로 보이도록 잘게 나눠 그린다. 그림 속 타원은 세로가 절반이므로 두 배로 편다.</summary>
        public void Lay(float x, float y, float z, float H, Color rgb, float alpha, float frame, float over)
        {
            const int n = 12; int o = qp.Count; var C = new Vector4(rgb.r, rgb.g, rgb.b, alpha); var Q = new Vector4(frame, over, 0, 0);
            for (int j = 0; j <= n; j++) for (int i = 0; i <= n; i++) { float u = i * 2f / n - 1, v = (j * 2f / n - 1) * .9f; qp.Add(Proj(x + u * H, y, z + v * H * 2)); qu.Add(new Vector2(u, v)); qc.Add(C); qm.Add(Q); }
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int a = o + j * (n + 1) + i; qi.Add(a); qi.Add(a + 1); qi.Add(a + n + 1); qi.Add(a + 1); qi.Add(a + n + 2); qi.Add(a + n + 1); }
        }
        /// <summary>카메라를 바라보는 네모.</summary>
        public void Board(float x, float y, float z, float w, float h, Color c, float a, float kind, float t = 0, float seed = 0, float e = 0) { var q = Proj(x, y, z); Flat(q.x, q.y, w * q.z, h * q.z, c, a, kind, t, seed, e); }
        public void Flat(float x, float y, float w, float h, Color c, float a, float kind, float t = 0, float seed = 0, float e = 0) => Quad(new Vector2(x - w, y + h), new Vector2(x + w, y + h), new Vector2(x - w, y - h), new Vector2(x + w, y - h), c, a, kind, t, seed, e);
        /// <summary>바닥에 눕는 네모.</summary>
        public void Floor(float x, float y, float z, float r, Color c, float a, float kind, float t = 0, float seed = 0, float e = 0, float fp = 1)
        { Vector2 P(float u, float v) => Proj(x + u * r, y, z + v * fp * r); Quad(P(-1, -1), P(1, -1), P(-1, 1), P(1, 1), c, a, kind, t, seed, e); }
        public void FloorLine(float x, float z, float ax, float az, float len, float w, Color c, float a, float kind, float t, float seed, float e)
        { Vector2 P(float u, float v) => Proj(x + ax * len * (u + 1) / 2 - az * v * w, 2, z + az * len * (u + 1) / 2 + ax * v * w); Quad(P(-1, -1), P(1, -1), P(-1, 1), P(1, 1), c, a, kind, t, seed, e); }
/// <summary>바닥에 눕는 큰 고리. 잘게 나눠 그려서 원근에도 모양이 찌그러지지 않는다.</summary>
        public void Ring(float x, float z, float r, float w, Color c, float a)
        {
            const int n = 72; Vector2 P(int i, float q) { float t = i * Mathf.PI * 2 / n; return Proj(x + Mathf.Cos(t) * q, 1, z + Mathf.Sin(t) * q); }
            for (int i = 0; i < n; i++) Quad(P(i, r - w), P(i + 1, r - w), P(i, r + w), P(i + 1, r + w), c, a, 15, 0, 0, -1);
        }
        public void Flush(Material mat, int pass = 0)
        {
            if (qp.Count == 0) return; var me = Next(); me.Clear(); me.SetVertices(qp); me.SetUVs(0, qu); me.SetUVs(1, qc); me.SetUVs(2, qm); me.SetTriangles(qi, 0, false); Cmd.DrawMesh(me, Matrix4x4.identity, mat, 0, pass, Block); qp.Clear(); qu.Clear(); qc.Clear(); qm.Clear(); qi.Clear();
        }
        public void Full(Material mat, int pass = 0) { Quad(new Vector2(0, H), new Vector2(W, H), new Vector2(0, 0), new Vector2(W, 0), Color.white, 1, 0); Flush(mat, pass); }
        static readonly Matrix4x4 Ortho = Matrix4x4.Ortho(0, W, H, 0, -10, 10);
        public void Target(RenderTargetIdentifier t, bool clear) { Cmd.SetRenderTarget(t); After(clear); }
        public void Target(RenderTargetIdentifier[] t, RenderTargetIdentifier depth, bool clear) { Cmd.SetRenderTarget(t, depth); After(clear); }
        void After(bool clear) { if (clear) Cmd.ClearRenderTarget(false, true, Color.clear); Cmd.SetViewProjectionMatrices(Matrix4x4.identity, Ortho); }

        public static float Ss(float a, float b, float x) { x = Mathf.Clamp01((x - a) / (b - a)); return x * x * (3 - 2 * x); }
        public static Vector2 Rot(Vector2 q, Vector2 c, float r) { float x = q.x - c.x, y = q.y - c.y, C = Mathf.Cos(r), s = Mathf.Sin(r); return new Vector2(c.x + x * C - y * s, c.y + x * s + y * C); }
        public static float Mix(float a, float b, float t) => a + (b - a) * t;
        public static float Out(float x) => 1 - (1 - x) * (1 - x) * (1 - x);
        public static float IO(float x) => x * x * (3 - 2 * x);
        public static float Snap(float x) => 1 - Mathf.Pow(1 - x, 5);
    }
}
