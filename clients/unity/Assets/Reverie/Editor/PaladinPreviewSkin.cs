using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    // Editor-only. Use the final authored joint matrices for the mesh shown by Camera.Render.
    internal sealed class PaladinPreviewSkin : IDisposable
    {
        readonly Surface[] surfaces;
        internal MeshFilter[] Rendered { get; }

        internal PaladinPreviewSkin(SkinnedMeshRenderer[] skins)
        {
            surfaces = new Surface[skins.Length];
            Rendered = new MeshFilter[skins.Length];
            try
            {
                for (int i = 0; i < skins.Length; i++)
                {
                    surfaces[i] = new Surface(skins[i]);
                    Rendered[i] = surfaces[i].Filter;
                }
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal float Update(Transform root)
        {
            float floor = float.PositiveInfinity;
            foreach (var surface in surfaces)
                floor = Mathf.Min(floor, surface.Update(root.worldToLocalMatrix));
            return floor;
        }

        public void Dispose()
        {
            foreach (var surface in surfaces)
                surface?.Dispose();
        }

        sealed class Surface : IDisposable
        {
            readonly Mesh mesh;
            readonly Vector3[] vertices, normals, movedVertices, movedNormals;
            readonly BoneWeight[] weights;
            readonly Transform[] bones;
            readonly Matrix4x4[] inverseBind, shifts;
            internal MeshFilter Filter { get; }

            internal Surface(SkinnedMeshRenderer skin)
            {
                var source = skin.sharedMesh;
                vertices = source.vertices;
                normals = source.normals;
                weights = source.boneWeights;
                bones = skin.bones;
                inverseBind = source.bindposes;
                if (vertices.Length != weights.Length || normals.Length != vertices.Length ||
                    bones.Length != inverseBind.Length)
                    throw new InvalidOperationException("Invalid preview weights: " + skin.name);
                movedVertices = new Vector3[vertices.Length];
                movedNormals = new Vector3[normals.Length];
                shifts = new Matrix4x4[bones.Length];
                mesh = Object.Instantiate(source);
                mesh.MarkDynamic();
                var go = new GameObject(skin.name + " posed surface");
                go.transform.SetParent(skin.transform, false);
                Filter = go.AddComponent<MeshFilter>();
                Filter.sharedMesh = mesh;
                go.AddComponent<MeshRenderer>().sharedMaterials = skin.sharedMaterials;
                skin.enabled = false;
            }

            internal float Update(Matrix4x4 worldToRoot)
            {
                var transform = Filter.transform;
                var worldToMesh = transform.worldToLocalMatrix;
                var toRoot = worldToRoot * transform.localToWorldMatrix;
                for (int i = 0; i < bones.Length; i++)
                    if (bones[i] != null)
                        shifts[i] = worldToMesh * bones[i].localToWorldMatrix * inverseBind[i];

                float floor = float.PositiveInfinity;
                for (int i = 0; i < vertices.Length; i++)
                {
                    var weight = weights[i];
                    var v = vertices[i];
                    var n = normals[i];
                    var position = shifts[weight.boneIndex0].MultiplyPoint3x4(v) * weight.weight0;
                    var normal = shifts[weight.boneIndex0].MultiplyVector(n) * weight.weight0;
                    Add(ref position, ref normal, v, n, weight.boneIndex1, weight.weight1);
                    Add(ref position, ref normal, v, n, weight.boneIndex2, weight.weight2);
                    Add(ref position, ref normal, v, n, weight.boneIndex3, weight.weight3);
                    movedVertices[i] = position;
                    movedNormals[i] = normal.normalized;
                    floor = Mathf.Min(floor, toRoot.MultiplyPoint3x4(position).y);
                }
                mesh.SetVertices(movedVertices);
                mesh.SetNormals(movedNormals);
                mesh.RecalculateBounds();
                return floor;
            }

            void Add(ref Vector3 position, ref Vector3 normal, Vector3 vertex, Vector3 direction, int bone, float weight)
            {
                if (weight == 0)
                    return;
                position += shifts[bone].MultiplyPoint3x4(vertex) * weight;
                normal += shifts[bone].MultiplyVector(direction) * weight;
            }

            public void Dispose() => Object.DestroyImmediate(mesh);
        }
    }
}
