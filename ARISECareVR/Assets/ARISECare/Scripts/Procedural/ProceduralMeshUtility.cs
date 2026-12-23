using System.Collections.Generic;
using UnityEngine;

namespace ARISECare.Procedural
{
    public static class ProceduralMeshUtility
    {
        /// <summary>
        /// Generates a cylindrical or ring column mesh.
        /// </summary>
        public static Mesh CreateCylinder(float radius, float height, int segments = 24)
        {
            Mesh mesh = new Mesh { name = "ProceduralCylinder" };
            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();

            float halfHeight = height * 0.5f;

            // Side vertices
            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                float x = Mathf.Cos(angle) * radius;
                float z = Mathf.Sin(angle) * radius;

                // Bottom
                vertices.Add(new Vector3(x, -halfHeight, z));
                normals.Add(new Vector3(x, 0, z).normalized);
                uvs.Add(new Vector2((float)i / segments, 0));

                // Top
                vertices.Add(new Vector3(x, halfHeight, z));
                normals.Add(new Vector3(x, 0, z).normalized);
                uvs.Add(new Vector2((float)i / segments, 1));
            }

            for (int i = 0; i < segments; i++)
            {
                int b1 = i * 2;
                int t1 = i * 2 + 1;
                int b2 = (i + 1) * 2;
                int t2 = (i + 1) * 2 + 1;

                triangles.Add(b1);
                triangles.Add(t1);
                triangles.Add(b2);

                triangles.Add(b2);
                triangles.Add(t1);
                triangles.Add(t2);
            }

            // Top Cap
            int topCenterIdx = vertices.Count;
            vertices.Add(new Vector3(0, halfHeight, 0));
            normals.Add(Vector3.up);
            uvs.Add(new Vector2(0.5f, 0.5f));

            for (int i = 0; i <= segments; i++)
            {
                float angle = (float)i / segments * Mathf.PI * 2f;
                vertices.Add(new Vector3(Mathf.Cos(angle) * radius, halfHeight, Mathf.Sin(angle) * radius));
                normals.Add(Vector3.up);
                uvs.Add(new Vector2(Mathf.Cos(angle) * 0.5f + 0.5f, Mathf.Sin(angle) * 0.5f + 0.5f));
            }

            for (int i = 0; i < segments; i++)
            {
                triangles.Add(topCenterIdx);
                triangles.Add(topCenterIdx + 1 + i);
                triangles.Add(topCenterIdx + 2 + i);
            }

            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>
        /// Generates an arced/curved sofa seating section.
        /// </summary>
        public static Mesh CreateCurvedBench(float innerRadius, float outerRadius, float height, float angleDeg, int segments = 16)
        {
            Mesh mesh = new Mesh { name = "CurvedBenchMesh" };
            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();

            float angleRad = angleDeg * Mathf.Deg2Rad;

            for (int i = 0; i <= segments; i++)
            {
                float a = (float)i / segments * angleRad - (angleRad * 0.5f);
                float cos = Mathf.Cos(a);
                float sin = Mathf.Sin(a);

                // 4 points per segment: InnerBottom, OuterBottom, InnerTop, OuterTop
                vertices.Add(new Vector3(sin * innerRadius, 0, cos * innerRadius));
                vertices.Add(new Vector3(sin * outerRadius, 0, cos * outerRadius));
                vertices.Add(new Vector3(sin * innerRadius, height, cos * innerRadius));
                vertices.Add(new Vector3(sin * outerRadius, height, cos * outerRadius));

                normals.Add(-Vector3.up);
                normals.Add(-Vector3.up);
                normals.Add(Vector3.up);
                normals.Add(Vector3.up);

                float u = (float)i / segments;
                uvs.Add(new Vector2(u, 0));
                uvs.Add(new Vector2(u, 1));
                uvs.Add(new Vector2(u, 0));
                uvs.Add(new Vector2(u, 1));
            }

            for (int i = 0; i < segments; i++)
            {
                int baseIdx = i * 4;
                int nextIdx = (i + 1) * 4;

                // Top face
                triangles.Add(baseIdx + 2);
                triangles.Add(baseIdx + 3);
                triangles.Add(nextIdx + 2);

                triangles.Add(nextIdx + 2);
                triangles.Add(baseIdx + 3);
                triangles.Add(nextIdx + 3);

                // Outer face
                triangles.Add(baseIdx + 1);
                triangles.Add(nextIdx + 1);
                triangles.Add(baseIdx + 3);

                triangles.Add(nextIdx + 1);
                triangles.Add(nextIdx + 3);
                triangles.Add(baseIdx + 3);

                // Inner face
                triangles.Add(baseIdx + 0);
                triangles.Add(baseIdx + 2);
                triangles.Add(nextIdx + 0);

                triangles.Add(nextIdx + 0);
                triangles.Add(baseIdx + 2);
                triangles.Add(nextIdx + 2);
            }

            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            mesh.RecalculateNormals();
            return mesh;
        }

        /// <summary>
        /// Generates an icosphere with smoothed normal for meditation and breathing orbs.
        /// </summary>
        public static Mesh CreateSphere(float radius, int latSegments = 16, int lonSegments = 24)
        {
            Mesh mesh = new Mesh { name = "ProceduralSphere" };
            List<Vector3> vertices = new List<Vector3>();
            List<Vector3> normals = new List<Vector3>();
            List<Vector2> uvs = new List<Vector2>();
            List<int> triangles = new List<int>();

            for (int lat = 0; lat <= latSegments; lat++)
            {
                float theta = lat * Mathf.PI / latSegments;
                float sinTheta = Mathf.Sin(theta);
                float cosTheta = Mathf.Cos(theta);

                for (int lon = 0; lon <= lonSegments; lon++)
                {
                    float phi = lon * 2 * Mathf.PI / lonSegments;
                    float sinPhi = Mathf.Sin(phi);
                    float cosPhi = Mathf.Cos(phi);

                    Vector3 pos = new Vector3(cosPhi * sinTheta, cosTheta, sinPhi * sinTheta) * radius;
                    vertices.Add(pos);
                    normals.Add(pos.normalized);
                    uvs.Add(new Vector2((float)lon / lonSegments, (float)lat / latSegments));
                }
            }

            for (int lat = 0; lat < latSegments; lat++)
            {
                for (int lon = 0; lon < lonSegments; lon++)
                {
                    int first = (lat * (lonSegments + 1)) + lon;
                    int second = first + lonSegments + 1;

                    triangles.Add(first);
                    triangles.Add(second);
                    triangles.Add(first + 1);

                    triangles.Add(second);
                    triangles.Add(second + 1);
                    triangles.Add(first + 1);
                }
            }

            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
