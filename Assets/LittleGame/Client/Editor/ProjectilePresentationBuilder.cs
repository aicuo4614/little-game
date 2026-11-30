using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace LittleGame.Client.Editor
{
    /// <summary>三个基准弹体的可读轮廓；资源内保留原始特效供对照，不挂运行时业务脚本。</summary>
    internal static class ProjectilePresentationBuilder
    {
        private const string Root = "Assets/LittleGame/Art/SkillEffectsGenerated/";
        [MenuItem("Little Game/Combat/Rebuild Readable Projectiles")]
        private static void Rebuild()
        {
            foreach (string id in new[] { "fx_arrow_basic", "fx_lightning_orb", "fx_ice_shard" })
            {
                string path = "Assets/Package_Effect/Low/Base/" + id + ".prefab";
                var prefab = PrefabUtility.LoadPrefabContents(path);
                try { Add(prefab, id); PrefabUtility.SaveAsPrefabAsset(prefab, path); }
                finally { PrefabUtility.UnloadPrefabContents(prefab); }
            }
            AssetDatabase.SaveAssets();
            Debug.Log("三个基准弹体轮廓已生成，使用共享 Timeline 粒子采样。");
        }

        internal static void Add(GameObject root, string id)
        {
            if (id != "fx_arrow_basic" && id != "fx_lightning_orb" && id != "fx_ice_shard") return;
            foreach (Transform child in root.transform)
                if (child.name != "ReadableProjectile") child.gameObject.SetActive(false);
            var previous = root.transform.Find("ReadableProjectile");
            if (previous) Object.DestroyImmediate(previous.gameObject);
            string meshPath = Root + id + "_Core.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
            if (!mesh) { mesh = new Mesh { name = id + "_Core" }; AssetDatabase.CreateAsset(mesh, meshPath); }
            var vertices = new List<Vector3>(); var triangles = new List<int>(); var colors = new List<Color>();
            void Triangle(Vector3 a, Vector3 b, Vector3 c, Color color)
            {
                int n = vertices.Count; vertices.AddRange(new[] { a, b, c });
                triangles.AddRange(new[] { n, n + 1, n + 2 }); colors.AddRange(new[] { color, color, color });
            }
            void Ribbon(Vector3 a, Vector3 b, float width)
            {
                foreach (var axis in new[] { Vector3.right, Vector3.up })
                {
                    var side = axis * width;
                    Triangle(a - side, b - side, b + side, Color.white);
                    Triangle(a - side, b + side, a + side, Color.white);
                }
            }
            if (id == "fx_arrow_basic")
            {
                Ribbon(new Vector3(0, 0, -.18f), new Vector3(0, 0, .08f), .008f);
                foreach (var axis in new[] { Vector3.right, Vector3.up })
                    Triangle(new Vector3(0, 0, .18f), new Vector3(0, 0, .045f) + axis * .04f,
                        new Vector3(0, 0, .045f) - axis * .04f, Color.white);
            }
            else if (id == "fx_ice_shard")
            {
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * Mathf.PI / 2;
                    var a = new Vector3(Mathf.Cos(angle) * .06f, Mathf.Sin(angle) * .06f, -.025f);
                    var b = new Vector3(Mathf.Cos(angle + Mathf.PI / 2) * .06f, Mathf.Sin(angle + Mathf.PI / 2) * .06f, -.025f);
                    Triangle(a, b, Vector3.forward * .20f, i % 2 == 0 ? Color.white : new Color(.55f, .8f, 1));
                    Triangle(b, a, Vector3.back * .20f, new Color(.35f, .65f, 1));
                }
            }
            else
            {
                const int rings = 6, segments = 12;
                Vector3 Sphere(int ring, int segment)
                {
                    float a = ring * Mathf.PI / rings, b = segment * Mathf.PI * 2 / segments;
                    return new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b)) * .072f;
                }
                for (int r = 0; r < rings; r++) for (int s = 0; s < segments; s++)
                {
                    Triangle(Sphere(r,s), Sphere(r+1,s), Sphere(r+1,s+1), Color.white);
                    Triangle(Sphere(r,s), Sphere(r+1,s+1), Sphere(r,s+1), Color.white);
                }
                var points = new[] { new Vector3(0, 0, -.30f), new Vector3(.028f, .015f, -.22f),
                    new Vector3(-.022f, -.012f, -.14f), new Vector3(0, 0, -.04f) };
                for (int i = 0; i < points.Length - 1; i++) Ribbon(points[i], points[i+1], .009f);
            }
            mesh.Clear(); mesh.SetVertices(vertices); mesh.SetTriangles(triangles, 0); mesh.SetColors(colors);
            mesh.RecalculateNormals(); mesh.RecalculateBounds(); EditorUtility.SetDirty(mesh);
            string materialPath = Root + "Materials/ReadableProjectile.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "ReadableProjectile", renderQueue = 3000 };
                material.SetColor("_BaseColor", new Color(1.35f, 1.35f, 1.35f, 1));
                material.SetFloat("_Surface", 1); material.SetFloat("_Blend", 2);
                material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); material.SetFloat("_DstBlend", (float)BlendMode.One);
                material.SetFloat("_ZWrite", 0); material.SetFloat("_Cull", (float)CullMode.Off);
                material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); AssetDatabase.CreateAsset(material, materialPath);
            }
            var visual = new GameObject("ReadableProjectile"); visual.transform.SetParent(root.transform, false);
            var ps = visual.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.duration = 2; main.loop = true; main.startLifetime = 2; main.startSpeed = 0;
            main.startSize = 1; main.maxParticles = 1; main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.startColor = id == "fx_arrow_basic" ? new Color(.8f, 1, .55f) :
                id == "fx_ice_shard" ? new Color(.3f, .85f, 1) : new Color(.18f, .5f, 1);
            var shape = ps.shape; shape.enabled = false;
            var emission = ps.emission; emission.rateOverTime = 0; emission.SetBursts(new[] { new ParticleSystem.Burst(0, 1) });
            var renderer = visual.GetComponent<ParticleSystemRenderer>(); renderer.renderMode = ParticleSystemRenderMode.Mesh;
            renderer.alignment = ParticleSystemRenderSpace.Local; renderer.mesh = mesh; renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off; renderer.receiveShadows = false;
        }
    }
}
