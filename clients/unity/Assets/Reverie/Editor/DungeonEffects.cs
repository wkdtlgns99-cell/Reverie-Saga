using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    internal sealed class DungeonEffects
    {
        const string Root = "Assets/Reverie/LocalVillageArt/DungeonVfx/";
        const string Impact = Root + "VFXPACK_IMPACT_WALLCOEUR_FreeVersion/00_Prefab/";
        const string Zap = Root + "Vefects/Zap VFX/VFX/Zap/Particles/VFX_Zap_02_Blue.prefab";
        readonly Effect slash, pommel, crush, zap, ice, fire, wind;
        readonly Material windMaterial;
        Effect current;

        internal DungeonEffects(Scene scene)
        {
            slash = Load(scene, Root + "Matthew Guz/Slash Effects FREE/Prefab/Basic Slash Blue.prefab", .7f);
            pommel = Load(scene, Impact + "0_Classic/VFX_Classic_01.prefab", .55f);
            crush = Load(scene, Impact + "2_Impact_1.1.0/VFX_ImpactToon_1.1.0.prefab", .82f);
            zap = Load(scene, Zap, .48f);
            ice = Load(scene, Root + "Magic VFX/Magic VFX - Ice (FREE)/Prefabs/Ef_IceMagicGlowFree01.prefab",
                .85f, warmup: .24f);
            fire = Load(scene, Root + "Vefects/Free Fire VFX/Particles/VFX_Fire_01_Medium_Simple.prefab", .9f);
            wind = Load(scene, Root + "Vefects/Wind VFX/VFX/Particles/VFX_Wind_Flows_02_Fast.prefab",
                1f, warmup: .14f);
            if (wind != null)
            {
                windMaterial = new Material(Shader.Find("Legacy Shaders/Particles/Additive"))
                {
                    mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(
                        Root + "Vefects/Wind VFX/VFX/Textures/Masks/T_VFX_Wind_Shape_Mask_03.tga"),
                    color = new Color(.58f, 1f, .72f, .25f)
                };
                FitWind(wind, windMaterial);
            }
        }

        internal bool IsVisible => current != null && current.Root.activeSelf;

        internal void Dispose()
        {
            if (windMaterial != null)
                Object.DestroyImmediate(windMaterial);
        }

        internal void Begin(string skill)
        {
            if (current != null)
                current.Root.SetActive(false);
            current = skill switch
            {
                "slash" => slash,
                "pommel" => pommel,
                "crush" => crush,
                "lightning" => zap,
                "ice" => ice,
                "fire" => fire,
                "wind" => wind,
                _ => null
            };
            if (current != null)
                current.LastTime = -1;
        }

        internal bool Show(float time, float duration, Vector3 position, Quaternion rotation)
        {
            if (current == null)
                return false;
            if (time < 0 || time >= duration)
            {
                current.Root.SetActive(false);
                return true;
            }
            if (!current.Root.activeSelf)
            {
                current.Root.transform.SetPositionAndRotation(position, rotation);
                current.Root.SetActive(true);
            }
            bool restart = current.LastTime < 0 || time < current.LastTime;
            float step = restart ? time + current.Warmup : time - current.LastTime;
            if (step > 0 || restart)
                foreach (var system in current.Systems)
                    system.Simulate(step, withChildren: false, restart: restart, fixedTimeStep: false);
            current.LastTime = time;
            return true;
        }

        static void FitWind(Effect effect, Material material)
        {
            foreach (var system in effect.Systems)
            {
                var renderer = system.GetComponent<ParticleSystemRenderer>();
                if (renderer.renderMode != ParticleSystemRenderMode.Mesh)
                    continue;
                // The source fills an outdoor area. Keep its streak meshes inside the combat tile.
                renderer.enableGPUInstancing = false;
                renderer.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
                {
                    ParticleSystemVertexStream.Position, ParticleSystemVertexStream.Color, ParticleSystemVertexStream.UV
                });
                renderer.sharedMaterial = material;
                var shape = system.shape;
                shape.shapeType = ParticleSystemShapeType.Box;
                shape.position = new Vector3(0, .6f, -.6f);
                shape.scale = new Vector3(.8f, .45f, .1f);
                var main = system.main;
                main.startSpeed = 2.8f;
                main.startLifetime = .65f;
                main.startSize3D = false;
                var meshSize = renderer.mesh.bounds.size;
                main.startSize = 1.15f / Mathf.Max(meshSize.x, meshSize.y, meshSize.z);
                main.startColor = Color.white;
                var tint = system.colorOverLifetime;
                tint.enabled = false;
                var emission = system.emission;
                emission.rateOverTime = 18f;
                emission.rateOverDistance = 0;
            }
        }

        static Effect Load(Scene scene, string path, float scale, float warmup = 0)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
                return null;
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            instance.SetActive(false);
            var systems = instance.GetComponentsInChildren<ParticleSystem>(true);
            if (systems.Length == 0)
            {
                Object.DestroyImmediate(instance);
                throw new InvalidOperationException("No particle systems in " + path);
            }
            instance.transform.localScale *= scale;
            foreach (var system in systems)
            {
                var main = system.main;
                main.playOnAwake = false;
                main.loop = false;
                main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                main.stopAction = ParticleSystemStopAction.None;
                system.useAutoRandomSeed = false;
                system.randomSeed = 1;
            }
            return new Effect(instance, systems, warmup);
        }

        sealed class Effect
        {
            internal readonly GameObject Root;
            internal readonly ParticleSystem[] Systems;
            internal readonly float Warmup;
            internal float LastTime;

            internal Effect(GameObject root, ParticleSystem[] systems, float warmup)
            {
                Root = root;
                Systems = systems;
                Warmup = warmup;
            }
        }
    }
}
