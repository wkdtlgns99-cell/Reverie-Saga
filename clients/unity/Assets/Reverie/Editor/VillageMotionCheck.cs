using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ReverieSaga
{
    // Exercises the same renderer and world bridge as the village window.
    internal static class VillageMotionCheck
    {
        const int FramesPerSecond = 60;

        [Serializable]
        sealed class Map
        {
            public string[] rows;
            public VillageLayout layout;
            public int x, y;
            public long revision;
            public string error;
            public Encounter world_combat;
            public Supply supply;
        }

        [Serializable]
        sealed class Encounter
        {
            public bool active;
            public int bandit_x, bandit_y, bandit_hp, player_hp;
        }

        [Serializable] sealed class Supply { public Resident[] residents; }
        [Serializable] sealed class Resident { public string id; public int x, y; }

        [MenuItem("Reverie/검증/물버들 3D 모션")]
        public static void Run() => RunSamples(null);

        internal static void RunSamples(Action<string, int, GameObject, RenderTexture> capture, bool forgeArt = false,
            int idleFrames = 12)
        {
            if (idleFrames < 12)
                throw new ArgumentOutOfRangeException(nameof(idleFrames));
            Require(VillageMixamoActor.CanLoad(), "ASSETS: Humanoid inputs unavailable or traveling basic sword clip");
            var root = Path.GetFullPath("../..");
            var directory = Path.Combine(root, "tmp", "village-motion-check");
            Directory.CreateDirectory(directory);
            var save = Path.Combine(directory, Guid.NewGuid().ToString("N") + ".sqlite");
            using var connection = new VillageConnection(root, save);
            long request = 0;

            Map Send(string action, string value)
            {
                var json = connection.Send(++request, action, value).GetAwaiter().GetResult();
                var result = JsonUtility.FromJson<Map>(json);
                Require(string.IsNullOrEmpty(result.error), action + ": " + result.error);
                return result;
            }

            var map = Send("inspect", "");
            Require(map.x == 1 && map.y == 7, "unexpected fresh village origin");
            map.layout.Validate(map.rows);
            using var preview = new Village3DPreview(map.rows, map.layout, forgeArt: forgeArt);
            void UpdateResidents(Map state)
            {
                foreach (var resident in state.supply.residents)
                    preview.SetResident(resident.id, resident.x, resident.y, state.rows[resident.y][resident.x] == 'M');
            }
            UpdateResidents(map);
            var hero = preview.FieldPlayer.Root;
            var rig = hero.GetComponentInChildren<Animator>();
            var hand = rig.GetBoneTransform(HumanBodyBones.RightHand);
            var index = rig.GetBoneTransform(HumanBodyBones.RightIndexProximal);
            var little = rig.GetBoneTransform(HumanBodyBones.RightLittleProximal);
            var grip = hand.Find("Player sword palm");
            Require(grip != null, "GRIP: sword mount missing from the right hand");
            var blade = grip.GetComponentInChildren<MeshFilter>();
            Require(blade != null, "GRIP: sword mesh missing");
            var localHilt = blade.transform.InverseTransformPoint(grip.position);
            var swordBounds = blade.sharedMesh.bounds;
            Require(swordBounds.Contains(localHilt) &&
                localHilt.y <= swordBounds.min.y + .30f * swordBounds.size.y,
                "GRIP: palm marker falls outside the bottom 30% of the sword mesh");

            var knee = rig.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            var foot = rig.GetBoneTransform(HumanBodyBones.RightFoot);
            var elbow = rig.GetBoneTransform(HumanBodyBones.RightLowerArm);
            var skins = preview.FieldPlayer.RenderedSkin;
            var spark = hero.scene.GetRootGameObjects().Single(g => g.name == "Hit spark");
            preview.Render(new Vector2(1, 7), Vector2.right, false, true, false, Vector2.zero, 0);
            var neutralKnee = knee.localRotation;
            var neutralElbow = elbow.localRotation;
            var prior = map;
            float kneeDegrees = 0, footFront = float.NegativeInfinity, footBack = float.PositiveInfinity;
            float palmError = 0, axisError = 0, walkFloorError = 0, strikeFloorError = 0;

            void CheckGrip()
            {
                var palm = Vector3.Lerp(hand.position, (index.position + little.position) * .5f, .83f);
                palmError = Mathf.Max(palmError, Vector3.Distance(grip.position, palm));
                axisError = Mathf.Max(axisError, Vector3.Angle(grip.up, index.position - little.position));
            }

            // Walk all eight committed tiles. The first seven exercise the same pace and
            // interpolation as the normal 3D window. The eighth enters the authored fight.
            int walkFrame = 0;
            int framesPerTile = Mathf.RoundToInt((float)Village3DPreview.FieldStepSeconds * FramesPerSecond);
            for (int tile = 2; tile <= 9; tile++)
            {
                map = Send("step", "right");
                Require(map.x == tile && map.y == 7 && map.revision > prior.revision,
                    "WALK: wrong committed tile or revision");
                Require(map.world_combat.active == (tile == 9), "WALK: wrong ambush boundary");
                UpdateResidents(map);
                var enemy = new Vector2(map.world_combat.bandit_x, map.world_combat.bandit_y);
                for (int frame = 1; frame <= framesPerTile; frame++)
                {
                    double now = ++walkFrame / (double)FramesPerSecond;
                    var at = new Vector2(Mathf.Lerp(tile - 1, tile, (float)frame / framesPerTile), 7);
                    var view = preview.Render(at, Vector2.right, frame < framesPerTile || tile < 9,
                        true, map.world_combat.active, enemy, now);
                    Require(Vector3.Distance(hero.transform.position, Village3DPreview.Tile(at.x, at.y)) < .001f,
                        "WALK: animation displaced the visual root");
                    kneeDegrees = Mathf.Max(kneeDegrees, Quaternion.Angle(neutralKnee, knee.localRotation));
                    float relative = hero.transform.InverseTransformPoint(foot.position).z;
                    footFront = Mathf.Max(footFront, relative);
                    footBack = Mathf.Min(footBack, relative);
                    CheckGrip();
                    if (frame % 4 == 0)
                        walkFloorError = Mathf.Max(walkFloorError, FloorError(skins, hero.transform));
                    if (tile >= 4 && tile <= 6)
                        capture?.Invoke("walk", (tile - 4) * framesPerTile + frame - 1, hero, view);
                    if (tile == 8 && frame == framesPerTile)
                        capture?.Invoke("explore", 0, hero, view);
                }
                prior = map;
            }
            Require(kneeDegrees > 20 && footFront - footBack > .30f, "WALK: insufficient knee or stride articulation");
            Require(walkFloorError <= .045f, $"WALK: animated boots miss the ground by {walkFloorError:F3}");

            var turn = Send("world-combat", "advance");
            Require(turn.world_combat.player_hp == 3 && turn.revision > map.revision, "STRIKE: bandit turn did not commit");
            var hit = Send("world-combat", "attack");
            Require(hit.world_combat.bandit_hp == 3 && hit.revision > turn.revision, "STRIKE: attack did not commit");
            var origin = new Vector2(hit.x, hit.y);
            var target = new Vector2(hit.world_combat.bandit_x, hit.world_combat.bandit_y);
            double hitAt = (walkFrame + idleFrames) / (double)FramesPerSecond + .3;
            float elbowDegrees = 0;
            float strikeKneeDegrees = 0, torsoDegrees = 0;
            var pelvis = rig.GetBoneTransform(HumanBodyBones.Hips);
            var spine = rig.GetBoneTransform(HumanBodyBones.Spine);
            Quaternion strikeKnee = knee.localRotation, torso = pelvis.localRotation * spine.localRotation;
            Quaternion lastKnee = strikeKnee, lastTorso = torso, lastElbow = elbow.localRotation;
            float fastestJointStep = 0, gripSkinGap = 0, closestStrike = float.PositiveInfinity;
            int sparkFrames = 0;
            int strikeFrames = Mathf.CeilToInt(VillageReferenceStrike.Duration * FramesPerSecond) + 2 * idleFrames;
            for (int frame = 0; frame < strikeFrames; frame++)
            {
                double now = hitAt + (frame - idleFrames) / (double)FramesPerSecond;
                if (frame == idleFrames)
                {
                    strikeKnee = knee.localRotation;
                    torso = pelvis.localRotation * spine.localRotation;
                    preview.Hit(true, hitAt);
                }
                var view = preview.Render(origin, Vector2.right, false, true, true, target, now);
                Require(Vector3.Distance(hero.transform.position, Village3DPreview.Tile(origin.x, origin.y)) < .001f,
                    "STRIKE: animation displaced the visual root");
                elbowDegrees = Mathf.Max(elbowDegrees, Quaternion.Angle(neutralElbow, elbow.localRotation));
                strikeKneeDegrees = Mathf.Max(strikeKneeDegrees, Quaternion.Angle(strikeKnee, knee.localRotation));
                Quaternion turned = pelvis.localRotation * spine.localRotation;
                torsoDegrees = Mathf.Max(torsoDegrees, Quaternion.Angle(torso, turned));
                if (frame > 0)
                {
                    fastestJointStep = Mathf.Max(fastestJointStep, Quaternion.Angle(lastKnee, knee.localRotation));
                    fastestJointStep = Mathf.Max(fastestJointStep, Quaternion.Angle(lastTorso, turned));
                    fastestJointStep = Mathf.Max(fastestJointStep, Quaternion.Angle(lastElbow, elbow.localRotation));
                }
                lastKnee = knee.localRotation;
                lastTorso = turned;
                lastElbow = elbow.localRotation;
                CheckGrip();
                if (frame % 4 == 0)
                {
                    var skin = MeasureSkin(skins, hero.transform, grip);
                    strikeFloorError = Mathf.Max(strikeFloorError, skin.floorError);
                    gripSkinGap = Mathf.Max(gripSkinGap, skin.gripDistance);
                }
                if (spark.activeSelf)
                {
                    sparkFrames++;
                    var banditBody = preview.FieldOpponent.Root.transform.position + Vector3.up * .70f;
                    var tip = blade.transform.TransformPoint(swordBounds.center.x, swordBounds.max.y, swordBounds.center.z);
                    var edge = tip - grip.position;
                    var progress = Mathf.Clamp(Vector3.Dot(banditBody - grip.position, edge) / edge.sqrMagnitude, .25f, 1);
                    closestStrike = Mathf.Min(closestStrike, Vector3.Distance(banditBody, grip.position + edge * progress));
                }
                capture?.Invoke("strike", frame, hero, view);
            }

            Require(elbowDegrees > 35 && sparkFrames > 0, "STRIKE: missing elbow articulation or committed impact");
            Require(strikeKneeDegrees > 20 && torsoDegrees > 35,
                $"STRIKE: insufficient knee ({strikeKneeDegrees:F1}) or torso movement ({torsoDegrees:F1})");
            Require(fastestJointStep <= 30, $"STRIKE: frame-to-frame joint jerk {fastestJointStep:F1} degrees at 60 Hz");
            Require(gripSkinGap <= .035f, $"GRIP: gap between rendered skin and palm {gripSkinGap:F3}");
            Require(strikeFloorError <= .045f, $"STRIKE: animated boots miss the ground by {strikeFloorError:F3}");
            Require(closestStrike <= .30f, $"STRIKE: blade misses the target body by {closestStrike:F3}");
            Require(palmError <= .018f && axisError <= 18, $"GRIP: palm gap {palmError:F3}, axis error {axisError:F1}");
            Debug.Log($"VILLAGE_MOTION_CHECK PASS: knee {kneeDegrees:F1}°, stride {footFront - footBack:F3}, " +
                $"strike knee {strikeKneeDegrees:F1}°, torso {torsoDegrees:F1}°, elbow {elbowDegrees:F1}°, " +
                $"frame joint step {fastestJointStep:F1}°, grip-to-skin {gripSkinGap:F3}, boot error {walkFloorError:F3}/{strikeFloorError:F3}, " +
                $"grip {palmError:F3}/{axisError:F1}°, blade contact {closestStrike:F3}, attack revision {hit.revision}");
        }

        static float FloorError(MeshFilter[] skins, Transform root) => MeasureSkin(skins, root, null).floorError;

        static (float floorError, float gripDistance) MeasureSkin(MeshFilter[] skins, Transform root, Transform grip)
        {
            float floor = float.PositiveInfinity;
            float gripDistanceSquared = float.PositiveInfinity;
            Vector3 gripPoint = grip == null ? Vector3.zero : root.InverseTransformPoint(grip.position);
            foreach (var skin in skins)
            {
                var toRoot = root.worldToLocalMatrix * skin.transform.localToWorldMatrix;
                foreach (var vertex in skin.sharedMesh.vertices)
                {
                    var point = toRoot.MultiplyPoint3x4(vertex);
                    floor = Mathf.Min(floor, point.y);
                    if (grip != null)
                        gripDistanceSquared = Mathf.Min(gripDistanceSquared, (point - gripPoint).sqrMagnitude);
                }
            }
            return (Mathf.Abs(floor), Mathf.Sqrt(gripDistanceSquared));
        }

        static void Require(bool condition, string message)
        {
            if (!condition)
                throw new InvalidOperationException("VILLAGE_MOTION_CHECK " + message);
        }
    }
}
