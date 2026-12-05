using System;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    // The original Generic take animates the Mixamo bones directly. Capture it before
    // retargeting so the authored torso turn is preserved instead of extracted as root yaw.
    internal sealed class VillageReferenceStrike
    {
        internal const float Duration = 1.22f;
        const float Fade = .10f;

        readonly Transform[] joints;
        readonly Quaternion[,] rotations;
        readonly Transform hips;
        readonly float[] hipHeights;

        internal VillageReferenceStrike(GameObject target, GameObject sourcePrefab, AnimationClip clip)
        {
            var source = Object.Instantiate(sourcePrefab);
            try
            {
                SceneManager.MoveGameObjectToScene(source, target.scene);
                var sourceBones = source.GetComponentsInChildren<Transform>(true)
                    .Where(bone => bone.name.StartsWith("mixamorig", StringComparison.Ordinal))
                    .ToDictionary(bone => bone.name);
                joints = target.GetComponentsInChildren<Transform>(true)
                    .Where(bone => sourceBones.ContainsKey(bone.name)).ToArray();
                var animator = target.GetComponent<Animator>();
                hips = animator.GetBoneTransform(HumanBodyBones.Hips);
                if (hips == null || !joints.Contains(hips) || joints.Length < 24)
                    throw new InvalidOperationException("The reference strike could not bind the Mixamo skeleton.");
                var sourceJoints = joints.Select(joint => sourceBones[joint.name]).ToArray();
                var sourceHips = sourceBones[hips.name];
                var before = new Quaternion[joints.Length];
                var after = new Quaternion[joints.Length];
                for (int joint = 0; joint < joints.Length; joint++)
                {
                    var sourceBone = sourceJoints[joint];
                    var targetBone = joints[joint];
                    var sourceInTarget = target.transform.rotation * Quaternion.Inverse(source.transform.rotation);
                    before[joint] = Quaternion.Inverse(targetBone.parent.rotation) * sourceInTarget * sourceBone.parent.rotation;
                    after[joint] = Quaternion.Inverse(sourceInTarget * sourceBone.rotation) * targetBone.rotation;
                }

                int intervals = Mathf.CeilToInt(clip.length * 60);
                float sourceRestY = sourceHips.localPosition.y;
                float targetRestY = hips.localPosition.y;
                float heightRatio = targetRestY / sourceRestY;
                if (!float.IsFinite(heightRatio) || heightRatio <= 0)
                    throw new InvalidOperationException("The reference and target hip scales are incompatible.");
                rotations = new Quaternion[intervals + 1, joints.Length];
                hipHeights = new float[intervals + 1];
                for (int frame = 0; frame <= intervals; frame++)
                {
                    clip.SampleAnimation(source, frame * clip.length / intervals);
                    for (int joint = 0; joint < joints.Length; joint++)
                        rotations[frame, joint] = before[joint] * sourceJoints[joint].localRotation * after[joint];
                    hipHeights[frame] = targetRestY + (sourceHips.localPosition.y - sourceRestY) * heightRatio;
                }
            }
            finally
            {
                Object.DestroyImmediate(source);
            }
        }

        internal static float Weight(float normalized) =>
            Mathf.Clamp01(normalized * Duration / Fade) * Mathf.Clamp01((1 - normalized) * Duration / Fade);

        internal void Apply(float normalized, float weight)
        {
            float sample = Mathf.Clamp01(normalized) * (hipHeights.Length - 1);
            int first = Mathf.Min((int)sample, hipHeights.Length - 2);
            float fraction = sample - first;
            for (int joint = 0; joint < joints.Length; joint++)
            {
                var rotation = Quaternion.Slerp(rotations[first, joint], rotations[first + 1, joint], fraction);
                joints[joint].localRotation = Quaternion.Slerp(joints[joint].localRotation, rotation, weight);
            }
            // Preserve pelvis lift and turn while gameplay owns planar movement.
            var position = hips.localPosition;
            float authoredHeight = Mathf.Lerp(hipHeights[first], hipHeights[first + 1], fraction);
            position.y = Mathf.Lerp(position.y, authoredHeight, weight);
            hips.localPosition = position;
        }
    }
}
