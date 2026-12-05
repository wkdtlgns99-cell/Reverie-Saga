using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace ReverieSaga
{
    // The shoulder is the pivot of the cut-out arm. The sword's grip is a child of that arm.
    internal sealed class AdventurerSwordPose : IDisposable
    {
        const float PixelsPerUnit = 48;
        readonly Transform root, arm, blade;
        readonly Sprite bodyArt, armArt, swordArt;

        internal AdventurerSwordPose(Transform parent)
        {
            var poses = Texture("adventurer-sword-parts");
            var sword = Texture("sword-icon");
            if (poses.width != 128 || poses.height != 64 || sword.width != 16 || sword.height != 16)
                throw new IOException("Invalid adventurer or sword frame size");

            bodyArt = Sprite.Create(poses, new Rect(0, 0, 64, 64), new Vector2(.5f, 2f / 64), PixelsPerUnit);
            armArt = Sprite.Create(poses, new Rect(64, 0, 64, 64), new Vector2(38f / 64, 32f / 64), PixelsPerUnit);
            swordArt = Sprite.Create(sword, new Rect(0, 0, 16, 16), new Vector2(.5f, .20f), PixelsPerUnit);
            root = Layer("Blond adventurer", parent, bodyArt, 2);
            arm = Layer("Sword arm", root, armArt, 3);
            arm.localPosition = PixelOffset(6, 30);
            blade = Layer("Kenney sword", arm, swordArt, 4);
            blade.localPosition = PixelOffset(6, -13);
            blade.localScale = Vector3.one * 1.65f;
        }

        static Texture2D Texture(string name)
        {
            string path = Dungeon2DPreview.Art + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            var texture = sprite != null ? sprite.texture : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            return texture != null ? texture : throw new IOException("Missing sprite texture: " + path);
        }

        static Transform Layer(string name, Transform parent, Sprite art, int order)
        {
            var layer = new GameObject(name).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(parent, false);
            layer.sprite = art;
            layer.sortingOrder = order;
            return layer.transform;
        }

        static Vector3 PixelOffset(float x, float y) => new Vector3(x, y, 0) / PixelsPerUnit;

        internal void Pose(bool visible, bool swinging, float elapsed, float impact, float duration)
        {
            root.gameObject.SetActive(visible);
            if (!visible)
                return;
            float windup = impact * .55f;
            float wind = swinging ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0, windup, elapsed)) : 0;
            float swing = swinging ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(windup, impact, elapsed)) : 0;
            float recovery = swinging ? Mathf.SmoothStep(0, 1, Mathf.InverseLerp(impact, duration, elapsed)) : 0;
            float turn = 22 + (99 * wind - 91 * swing) * (1 - recovery);
            root.localRotation = Quaternion.Euler(0, 0, (9 * wind - 17 * swing) * (1 - recovery));
            arm.localRotation = Quaternion.Euler(0, 0, turn);
            blade.localRotation = Quaternion.Euler(0, 0, -40 - 58 * swing * (1 - recovery));
        }

        public void Dispose()
        {
            UnityEngine.Object.DestroyImmediate(root.gameObject);
            UnityEngine.Object.DestroyImmediate(bodyArt);
            UnityEngine.Object.DestroyImmediate(armArt);
            UnityEngine.Object.DestroyImmediate(swordArt);
        }
    }
}
