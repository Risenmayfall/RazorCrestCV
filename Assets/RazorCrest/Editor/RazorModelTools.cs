using System.Collections.Generic;
using UnityEngine;

namespace RazorCrest.Editor
{
    internal static class Model
    {
        static readonly Dictionary<string, Mesh> boxes = new Dictionary<string, Mesh>();
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();

        public static void Reset() { boxes.Clear(); mats.Clear(); }

        public static Material Mat(string name, Color color, float metal = 0, float smooth = .35f, bool lit = true)
        {
            if (mats.TryGetValue(name, out var old)) return old;
            var shader = Shader.Find(lit ? "Standard" : "Unlit/Color");
            var m = new Material(shader) { name = name };
            m.color = color;
            if (lit) { m.SetFloat("_Metallic", metal); m.SetFloat("_Glossiness", smooth); }
            mats.Add(name, m);
            return m;
        }

        public static Transform Group(string name, Transform parent, Vector3 position)
        {
            var g = new GameObject(name).transform;
            g.SetParent(parent, false);
            g.localPosition = position;
            return g;
        }

        public static GameObject MeshObject(string name, Transform parent, Vector3 p, Mesh mesh, Material mat)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = p;
            g.AddComponent<MeshFilter>().sharedMesh = mesh;
            g.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return g;
        }

        public static GameObject Ball(string name, Transform parent, Vector3 p, Vector3 size, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            g.name = name; g.transform.SetParent(parent, false);
            g.transform.localPosition = p; g.transform.localScale = size;
            g.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        static Mesh RoundedMesh(Vector3 size, float radius)
        {
            radius = Mathf.Min(radius, Mathf.Min(size.x, Mathf.Min(size.y, size.z)) * .48f);
            string key = string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0:F3},{1:F3},{2:F3},{3:F3}", size.x, size.y, size.z, radius);
            if (boxes.TryGetValue(key, out var found)) return found;
            var vertices = new List<Vector3>(); var normals = new List<Vector3>(); var triangles = new List<int>(); var uv = new List<Vector2>();
            var half = size * .5f;
            Vector3 inner = half - Vector3.one * radius;
            var axes = new[] { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            float[] Steps(float d) => new[] { -d, -d + radius * .3f, -d + radius, 0, d - radius, d - radius * .3f, d };
            float Extent(Vector3 a) => Mathf.Abs(a.x) * half.x + Mathf.Abs(a.y) * half.y + Mathf.Abs(a.z) * half.z;
            foreach (var n in axes)
            {
                var u = Vector3.Cross(Mathf.Abs(n.y) > .9f ? Vector3.forward : Vector3.up, n).normalized;
                var v = Vector3.Cross(n, u).normalized;
                var us = Steps(Extent(u)); var vs = Steps(Extent(v));
                int start = vertices.Count;
                for (int y = 0; y < 7; y++) for (int x = 0; x < 7; x++)
                {
                    var p = n * Extent(n) + u * us[x] + v * vs[y];
                    var q = new Vector3(Mathf.Clamp(p.x, -inner.x, inner.x), Mathf.Clamp(p.y, -inner.y, inner.y), Mathf.Clamp(p.z, -inner.z, inner.z));
                    var normal = (p - q).normalized;
                    var point = q + normal * radius;
                    vertices.Add(point); normals.Add(normal);
                    uv.Add(Mathf.Abs(n.y) > .9f ? new Vector2(point.x,point.z)*.75f :
                        Mathf.Abs(n.x) > .9f ? new Vector2(point.z,point.y)*.75f : new Vector2(point.x,point.y)*.75f);
                    if (x < 6 && y < 6)
                    {
                        int a = start + y * 7 + x;
                        triangles.AddRange(new[] { a, a + 1, a + 7, a + 1, a + 8, a + 7 });
                    }
                }
            }
            var mesh = new Mesh { name = "Rounded panel " + key };
            mesh.SetVertices(vertices); mesh.SetNormals(normals); mesh.SetUVs(0,uv); mesh.SetTriangles(triangles, 0); mesh.RecalculateBounds();
            boxes.Add(key, mesh); return mesh;
        }

        public static GameObject Box(string name, Transform parent, Vector3 p, Vector3 size, Material mat, float radius = .045f)
        {
            return MeshObject(name, parent, p, RoundedMesh(size, radius), mat);
        }

        public static GameObject Rod(string name, Transform parent, Vector3 a, Vector3 b, float radius, Material mat)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            g.name = name; g.transform.SetParent(parent, false);
            g.transform.localPosition = (a + b) * .5f;
            g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, b - a);
            g.transform.localScale = new Vector3(radius * 2, (b - a).magnitude * .5f, radius * 2);
            g.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(g.GetComponent<Collider>());
            return g;
        }

        public static Mesh Loft(string name, Vector4[] rings, int sides = 32)
        {
            // Each ring stores height, horizontal radius, depth radius and depth offset.
            var verts = new List<Vector3>(); var tris = new List<int>();
            for (int r = 0; r < rings.Length; r++) for (int i = 0; i < sides; i++)
            {
                float a = i * Mathf.PI * 2 / sides; var k = rings[r];
                verts.Add(new Vector3(Mathf.Sin(a) * k.y, k.x, Mathf.Cos(a) * k.z + k.w));
                if (r < rings.Length - 1)
                {
                    int x = r * sides + i, next = r * sides + (i + 1) % sides;
                    tris.AddRange(new[] { x, next, x + sides, next, next + sides, x + sides });
                }
            }
            var mesh = new Mesh { name = name };
            mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return mesh;
        }

        public static GameObject Tube(string name, Transform parent, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float radius, Material mat, float flatten = 1, bool taper = false)
        {
            var verts = new List<Vector3>(); var tris = new List<int>();
            const int steps = 20, sides = 10;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps, s = 1 - t;
                var p = s * s * s * a + 3 * s * s * t * b + 3 * s * t * t * c + t * t * t * d;
                var tangent = (3 * s * s * (b - a) + 6 * s * t * (c - b) + 3 * t * t * (d - c)).normalized;
                var u = Vector3.Cross(tangent, Mathf.Abs(Vector3.Dot(tangent, Vector3.forward)) > .92f ? Vector3.up : Vector3.forward).normalized;
                var v = Vector3.Cross(tangent, u).normalized;
                float rad = radius * (taper ? Mathf.Lerp(.98f, .035f, t * t) : 1);
                for (int j = 0; j < sides; j++)
                {
                    float angle = j * Mathf.PI * 2 / sides;
                    verts.Add(p + rad * (u * Mathf.Cos(angle) + v * Mathf.Sin(angle) * flatten));
                    if (i < steps)
                    {
                        int x = i * sides + j, next = i * sides + (j + 1) % sides;
                        tris.AddRange(new[] { x, next, x + sides, next, next + sides, x + sides });
                    }
                }
            }
            var mesh = new Mesh { name = name + " curve" };
            mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return MeshObject(name, parent, Vector3.zero, mesh, mat);
        }

        public static GameObject Plate(string name, Transform parent, Vector3 p, Vector2[] outline, float bulge, Material mat)
        {
            var verts = new List<Vector3>(); var tris = new List<int>();
            foreach (var v in outline) verts.Add(new Vector3(v.x, v.y, 0));
            foreach (var v in outline) verts.Add(new Vector3(v.x * .82f, v.y * .82f, -bulge * .7f));
            verts.Add(new Vector3(0, 0, -bulge));
            int n = outline.Length;
            void Tri(int a, int b, int c)
            {
                if (Vector3.Cross(verts[b] - verts[a], verts[c] - verts[a]).z > 0) { int t = b; b = c; c = t; }
                tris.AddRange(new[] { a, b, c });
            }
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                Tri(i, j, n + i); Tri(j, n + j, n + i); Tri(n + i, n + j, 2 * n);
            }
            var mesh = new Mesh { name = name + " plate" };
            mesh.SetVertices(verts); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
            return MeshObject(name, parent, p, mesh, mat);
        }
    }
}
