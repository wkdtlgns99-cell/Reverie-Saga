using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace ReverieSaga
{
    internal sealed class VillageMixamoActor : IDisposable
    {
        internal const string Folder = "Assets/Reverie/LocalVillageArt/Mixamo/";
        const string ReferenceFolder = "Assets/Reverie/LocalVillageArt/";
        internal const string Hero = "Paladin J Nordstrom";
        internal const string HeroGuard = "Y Bot@Sword And Shield Idle";
        internal const string Standing = "Idle";
        internal const string Guard = "Sword And Shield Idle";
        internal const string Walk = "Walking";
        internal const string Attack = "Sword And Shield Slash";
        internal const float WalkCycleDistance = .90f;
        internal static readonly string[] ResidentModels =
        {
            "Ch40_nonPBR", "Erika Archer", "Kachujin G Rosales", "Ganfaul M Aure"
        };
        static readonly string[] FieldClips = { HeroGuard, Guard, Walk, Attack, Standing };

        readonly PlayableGraph graph;
        readonly AnimationMixerPlayable mixer;
        readonly AnimationClipPlayable[] motions;
        readonly float[] lengths;
        readonly Animator animator;
        readonly Vector3 rigRestPosition;
        readonly VillageBodyProfile[] footProfiles;
        readonly VillageReferenceStrike referenceStrike;
        readonly PaladinPreviewSkin previewSkin;
        internal GameObject Root { get; }
        internal Transform Grip => animator.GetBoneTransform(HumanBodyBones.RightHand);
        internal MeshFilter[] RenderedSkin => previewSkin?.Rendered;

        internal static bool IsVillageAsset(string name) =>
            name == Hero || ResidentModels.Contains(name) || FieldClips.Contains(name);

        internal static bool CanLoad() =>
            HasModel(Hero) && ResidentModels.All(HasModel) &&
            FieldClips.All(name => FindClip(name)?.humanMotion == true) && IsAnchoredStrike(FindClip(Attack)) &&
            ReferenceModel() != null && ReferenceClip() != null;

        static GameObject ReferenceModel() => AssetDatabase.LoadAssetAtPath<GameObject>(ReferenceFolder + "Y Bot.fbx");

        static AnimationClip ReferenceClip() => AssetDatabase.LoadAllAssetsAtPath(
            ReferenceFolder + "Y Bot@Sword And Shield Attack.fbx").OfType<AnimationClip>().FirstOrDefault(clip =>
                !clip.name.StartsWith("__preview__", StringComparison.Ordinal) && clip.length > 0 && !clip.humanMotion);

        internal static bool IsAnchoredStrike(AnimationClip clip)
        {
            if (clip == null || !clip.humanMotion)
                return false;
            var speed = clip.averageSpeed;
            // The ordinary sword attack resolves from the committed tile. A traveling move
            // needs a different presentation profile and an authoritative movement result.
            return new Vector2(speed.x, speed.z).magnitude * clip.length <= .20f;
        }

        static bool HasModel(string name)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + name + ".fbx");
            return model != null && IsHumanoid(model.GetComponent<Animator>());
        }

        static bool IsHumanoid(Animator animator) =>
            animator != null && animator.avatar != null && animator.avatar.isValid && animator.avatar.isHuman;

        static AnimationClip FindClip(string name) => AssetDatabase.LoadAllAssetsAtPath(Folder + name + ".fbx")
            .OfType<AnimationClip>().FirstOrDefault(clip =>
                !clip.name.StartsWith("__preview__", StringComparison.Ordinal) && clip.length > 0);

        internal VillageMixamoActor(GameObject root, GameObject model, string[] clips, bool useReferenceStrike)
        {
            Root = root;
            animator = model.GetComponent<Animator>();
            if (!IsHumanoid(animator))
                throw new InvalidOperationException("Invalid Mixamo Humanoid Avatar: " + model.name);
            rigRestPosition = model.transform.localPosition;
            if (useReferenceStrike)
                referenceStrike = new VillageReferenceStrike(model, ReferenceModel(), ReferenceClip());
            var imported = clips.Take(clips.Length - (useReferenceStrike ? 1 : 0)).Select(name => FindClip(name) ??
                throw new InvalidOperationException("Missing Mixamo clip: " + name)).ToArray();
            lengths = imported.Select(clip => clip.length).ToArray();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            graph = PlayableGraph.Create("Mulbeodeul " + root.name);
            graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            try
            {
                mixer = AnimationMixerPlayable.Create(graph, imported.Length);
                motions = new AnimationClipPlayable[imported.Length];
                for (int i = 0; i < imported.Length; i++)
                {
                    motions[i] = AnimationClipPlayable.Create(graph, imported[i]);
                    motions[i].SetSpeed(0);
                    graph.Connect(motions[i], 0, mixer, i);
                }
                AnimationPlayableOutput.Create(graph, "Humanoid pose", animator).SetSourcePlayable(mixer);
                graph.Play();
                var skins = model.GetComponentsInChildren<SkinnedMeshRenderer>();
                if (skins.Length == 0)
                    throw new InvalidOperationException("Mixamo avatar has no skinned mesh: " + model.name);
                if (referenceStrike != null)
                {
                    previewSkin = new PaladinPreviewSkin(skins);
                    Pose(0);
                    return;
                }
                footProfiles = new VillageBodyProfile[clips.Length];
                for (int clip = 0; clip < clips.Length; clip++)
                {
                    for (int input = 0; input < motions.Length; input++)
                        mixer.SetInputWeight(input, input == clip ? 1 : 0);
                    footProfiles[clip] = new VillageBodyProfile(root.transform, skins, normalized =>
                    {
                        motions[clip].SetTime(normalized * lengths[clip]);
                        graph.Evaluate(0);
                    }, clips.Length == 1 ? 12 : 48);
                }
                Pose(0);
            }
            catch
            {
                graph.Destroy();
                previewSkin?.Dispose();
                throw;
            }
        }

        internal void Pose(double now, float walking = 0, float attack = -1, double walkCycles = 0)
        {
            double idleTime = now % lengths[0];
            motions[0].SetTime(idleTime);
            animator.transform.localPosition = rigRestPosition;
            if (motions.Length == 1)
            {
                mixer.SetInputWeight(0, 1);
                graph.Evaluate(0);
                animator.transform.localPosition = rigRestPosition - Vector3.up * footProfiles[0].BottomAt((float)(idleTime / lengths[0]));
                return;
            }
            float swing = attack < 0 ? 0 : referenceStrike != null ? VillageReferenceStrike.Weight(attack) :
                Mathf.SmoothStep(0, 1, Mathf.Min(attack * 9, (1 - attack) * 6));
            float stride = (float)(walkCycles % 1);
            float slash = Mathf.Clamp01(attack);
            motions[1].SetTime(stride * lengths[1]);
            float mixerSwing = referenceStrike == null ? swing : 0;
            mixer.SetInputWeight(0, (1 - walking) * (1 - mixerSwing));
            mixer.SetInputWeight(1, walking * (1 - mixerSwing));
            if (referenceStrike == null)
            {
                motions[2].SetTime(slash * lengths[2]);
                mixer.SetInputWeight(2, mixerSwing);
            }
            graph.Evaluate(0);
            if (referenceStrike != null)
            {
                if (swing > 0)
                    referenceStrike.Apply(slash, swing);
                float currentFloor = previewSkin.Update(Root.transform);
                animator.transform.localPosition = rigRestPosition - Vector3.up * currentFloor;
                return;
            }
            float idleFloor = footProfiles[0].BottomAt((float)(idleTime / lengths[0]));
            float floor = Mathf.Lerp(idleFloor, footProfiles[1].BottomAt(stride), walking);
            floor = Mathf.Lerp(floor, footProfiles[2].BottomAt(slash), swing);
            animator.transform.localPosition = rigRestPosition - Vector3.up * floor;
        }

        internal Transform MakeWeaponGrip(Transform socket)
        {
            var index = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
            var little = animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
            if (Grip == null || index == null || little == null)
                throw new InvalidOperationException("Mixamo right palm joints are missing: " + Root.name);
            var indexBase = Grip.InverseTransformPoint(index.position);
            var littleBase = Grip.InverseTransformPoint(little.position);
            var palm = (indexBase + littleBase) * .5f;
            var blade = (indexBase - littleBase).normalized;
            socket.SetParent(Grip, false);
            socket.SetLocalPositionAndRotation(palm * .83f,
                Quaternion.LookRotation(Vector3.Cross(blade, palm), blade));
            socket.localScale = Vector3.one / Grip.lossyScale.x;
            return socket;
        }

        public void Dispose()
        {
            if (graph.IsValid())
                graph.Destroy();
            previewSkin?.Dispose();
        }
    }

    internal sealed class VillageMixamoImporter : AssetPostprocessor
    {
        public override uint GetVersion() => 4;

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(VillageMixamoActor.Folder, StringComparison.Ordinal) ||
                !VillageMixamoActor.IsVillageAsset(Path.GetFileNameWithoutExtension(assetPath)))
                return;
            var importer = (ModelImporter)assetImporter;
            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            if (Path.GetFileNameWithoutExtension(assetPath) == VillageMixamoActor.Hero ||
                VillageMixamoActor.ResidentModels.Contains(Path.GetFileNameWithoutExtension(assetPath)))
                importer.materialLocation = ModelImporterMaterialLocation.External;
        }
    }
}
