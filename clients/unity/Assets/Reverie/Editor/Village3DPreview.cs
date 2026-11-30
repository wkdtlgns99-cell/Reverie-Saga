using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    internal sealed class Village3DPreview : IDisposable
    {
        const string Art = "Assets/Reverie/VillageArt/";
        const string Rig = "Assets/Reverie/LocalVillageArt/";
        const string MountainArt = Rig + "MountainVillage/";
        const string MountainSources = Rig + "PlazaTrial/";
        const string MountainTextures = MountainSources + "Textures/";
        [Serializable]
        sealed class MountainPlacement
        {
            public Vector3 market_offset = Vector3.zero, smithy_offset = Vector3.zero;
            public float market_width = 0, smithy_width = 0;

            internal bool Valid =>
                ValidBinding(market_offset, market_width) && ValidBinding(smithy_offset, smithy_width);

            static bool ValidBinding(Vector3 offset, float width) =>
                width > 0 && width <= 4 && offset.sqrMagnitude <= 9;
        }
        internal const string RigInstructions = "3D 모델 준비: LocalVillageArt에 Y Bot 및 검·방패 FBX 3개를 넣어 주세요.";
        const float StrikeSeconds = .54f;
        const float CastSeconds = 1.28f;
        const float CastImpact = .36f;
        const float BodyGap = .035f;
        static readonly Vector3 DungeonOffset = new Vector3(64, 0, 0);
        readonly Scene scene;
        readonly Camera camera;
        readonly RenderTexture target;
        readonly List<Material> materials = new List<Material>();
        readonly Dictionary<string, SpriteRenderer> residents = new();
        readonly List<SpriteRenderer> backgroundResidents = new();
        readonly List<(string name, Vector3 position)> townLabels = new();
        readonly VillageSpriteCast spriteCast;
        readonly GameObject model;
        readonly AnimationClip idle;
        readonly AnimationClip strike;
        readonly GameObject player;
        readonly GameObject playerRig;
        readonly Vector3 rigRestPosition;
        readonly Quaternion rigRestRotation;
        readonly Vector3 rigRestScale;
        readonly Transform hips;
        readonly Transform castArm, castForearm, castHand, rightArm, rightForearm, rightHand;
        readonly Vector3 hipsRest;
        readonly VillageBodyProfile idleBody;
        readonly VillageBodyProfile strikeBody;
        readonly Transform swordTip;
        readonly Dictionary<string, (GameObject model, Transform tip)> weapons = new();
        string heldWeapon = "sword";
        readonly LineRenderer trail;
        readonly GameObject spark;
        readonly Material sparkMaterial;
        readonly DungeonEffects dungeonEffects;
        readonly Material blue;
        GameObject dungeonOpponent;
        Bounds opponentBody;
        Vector3 opponentRestPosition;
        readonly Queue<(float time, Vector3 position)> dungeonTrail = new();
        Vector3 heading = Vector3.forward;
        double hitAt = double.NegativeInfinity;
        bool playerHit;
        string hitSkill = "";
        bool castingSpell;

        internal static bool HasRig =>
            AssetDatabase.LoadAssetAtPath<GameObject>(Rig + "Y Bot.fbx") != null &&
            Clip("Idle") != null && Clip("Attack") != null;

        internal bool HasDungeonRig => player != null;

        static AnimationClip Clip(string action) => AssetDatabase.LoadAllAssetsAtPath(
            Rig + "Y Bot@Sword And Shield " + action + ".fbx").OfType<AnimationClip>()
            .FirstOrDefault(clip => !clip.name.StartsWith("__preview__", StringComparison.Ordinal));

        internal Village3DPreview(string[] rows, VillageLayout layout, string opponentKind = null)
        {
            scene = EditorSceneManager.NewPreviewScene();
            try
            {
                camera = Make("Pixel camera").AddComponent<Camera>();
                camera.scene = scene;
                camera.enabled = false;
                camera.orthographic = true;
                camera.orthographicSize = 2.85f;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.12f, .19f, .24f);
                camera.allowHDR = camera.allowMSAA = false;
                target = new RenderTexture(640, 360, 24)
                    { filterMode = FilterMode.Point, name = "Mulbeodeul 640x360" };
                camera.targetTexture = target;
                Light(new Vector3(47, -30, 0), new Color(1f, .90f, .76f), .87f);
                Light(new Vector3(22, 145, 0), new Color(.68f, .80f, 1f), .33f);
                var town = Material("Standard", new Color(.68f, .73f, .65f));
                town.SetFloat("_Glossiness", 0);
                town.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "colormap.png");
                spriteCast = new VillageSpriteCast(scene);
                BuildTown(rows, layout, town);
                sparkMaterial = Material("Sprites/Default", Color.white);
                sparkMaterial.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "spark_01.png");
                spark = Primitive("Hit spark", PrimitiveType.Quad, Vector3.zero, Vector3.one, sparkMaterial);
                spark.SetActive(false);
                if (opponentKind == null)
                    return;

                model = AssetDatabase.LoadAssetAtPath<GameObject>(Rig + "Y Bot.fbx");
                idle = Clip("Idle");
                strike = Clip("Attack");
                BuildDungeon(layout, opponentKind);
                blue = Material("Standard", new Color(.24f, .62f, 1f));
                player = Actor("Player", blue, out playerRig);
                rigRestPosition = playerRig.transform.localPosition;
                rigRestRotation = playerRig.transform.localRotation;
                rigRestScale = playerRig.transform.localScale;
                var playerBody = playerRig.GetComponentsInChildren<SkinnedMeshRenderer>();
                if (playerBody.Length == 0)
                    throw new InvalidOperationException("Y Bot skinned mesh missing");
                var bones = playerRig.GetComponentsInChildren<Transform>();
                hips = bones.FirstOrDefault(bone => bone.name.EndsWith("Hips", StringComparison.Ordinal));
                var hand = bones.FirstOrDefault(bone => bone.name.EndsWith("RightHand", StringComparison.Ordinal));
                castArm = bones.FirstOrDefault(bone => bone.name.EndsWith("LeftArm", StringComparison.Ordinal));
                castForearm = bones.FirstOrDefault(bone => bone.name.EndsWith("LeftForeArm", StringComparison.Ordinal));
                castHand = bones.FirstOrDefault(bone => bone.name.EndsWith("LeftHand", StringComparison.Ordinal));
                rightArm = bones.FirstOrDefault(bone => bone.name.EndsWith("RightArm", StringComparison.Ordinal));
                rightForearm = bones.FirstOrDefault(bone => bone.name.EndsWith("RightForeArm", StringComparison.Ordinal));
                rightHand = hand;
                if (hips == null || hand == null)
                    throw new InvalidOperationException("Y Bot hips or right hand missing");
                hipsRest = player.transform.InverseTransformPoint(hips.position);
                idleBody = new VillageBodyProfile(player.transform, playerBody, t => SampleDungeonPose(idle, t));
                strikeBody = new VillageBodyProfile(player.transform, playerBody, t => SampleDungeonPose(strike, t));
                var sword = Make("Sword grip");
                sword.transform.SetParent(hand, false);
                sword.transform.localPosition = new Vector3(0, .07f, 0);
                var blade = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "sword.fbx");
                if (blade == null)
                    throw new InvalidOperationException("Sword model missing");
                var steel = Material("Standard", Color.white);
                steel.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "sword-colormap.png");
                var swordModel = Fit(blade, Vector3.zero, .65f, steel, sword.transform);
                swordTip = Make("Sword tip").transform;
                swordTip.SetParent(swordModel.transform, false);
                swordTip.position = sword.transform.TransformPoint(0, .62f, 0);
                weapons.Add("sword", (swordModel, swordTip));
                AddTrainingWeapons(sword.transform);
                trail = Make("Sword trail").AddComponent<LineRenderer>();
                trail.sharedMaterial = Material("Sprites/Default", Color.white);
                trail.startColor = new Color(.46f, .82f, 1f, 0);
                trail.endColor = new Color(.87f, .97f, 1f);
                trail.startWidth = .02f;
                trail.endWidth = .09f;
                trail.numCapVertices = 2;
                trail.enabled = false;
                dungeonEffects = new DungeonEffects(scene);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal static bool KnownWeapon(string id) => id == "sword" || id == "spear" || id == "hammer";

        void AddTrainingWeapons(Transform grip)
        {
            var wood = Material("Standard", new Color(.48f, .26f, .12f));
            var metal = Material("Standard", new Color(.74f, .84f, .90f));
            var dark = Material("Standard", new Color(.34f, .36f, .45f));
            var spear = Make("Spear");
            spear.transform.SetParent(grip, false);
            WeaponPart(spear, "Shaft", PrimitiveType.Cylinder, .21f, new Vector3(.042f, .56f, .042f), wood);
            var point = WeaponPart(spear, "Point", PrimitiveType.Cube, .80f, new Vector3(.11f, .17f, .06f), metal);
            point.transform.localRotation = Quaternion.Euler(0, 0, 34);
            weapons.Add("spear", (spear, point.transform));
            spear.SetActive(false);
            var hammer = Make("Hammer");
            hammer.transform.SetParent(grip, false);
            WeaponPart(hammer, "Handle", PrimitiveType.Cylinder, .12f, new Vector3(.075f, .35f, .075f), wood);
            var head = WeaponPart(hammer, "Head", PrimitiveType.Cube, .49f, new Vector3(.34f, .17f, .21f), dark);
            weapons.Add("hammer", (hammer, head.transform));
            hammer.SetActive(false);
        }

        GameObject WeaponPart(GameObject weapon, string name, PrimitiveType shape, float height,
            Vector3 size, Material material)
        {
            var part = Primitive(name, shape, Vector3.zero, size, material);
            part.transform.SetParent(weapon.transform, false);
            part.transform.localPosition = Vector3.up * height;
            return part;
        }

        void EquipVisual(string weapon)
        {
            if (weapon == heldWeapon) return;
            weapons[heldWeapon].model.SetActive(false);
            weapons[weapon].model.SetActive(true);
            heldWeapon = weapon;
        }

        GameObject Make(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            return go;
        }

        Material Material(string shader, Color color)
        {
            var material = new Material(Shader.Find(shader)) { color = color };
            materials.Add(material);
            return material;
        }

        void Light(Vector3 rotation, Color color, float intensity)
        {
            var light = Make("Lane light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = color;
            light.intensity = intensity;
            light.transform.rotation = Quaternion.Euler(rotation);
        }

        GameObject Primitive(string name, PrimitiveType shape, Vector3 position, Vector3 scale, Material material)
        {
            var go = GameObject.CreatePrimitive(shape);
            go.name = name;
            SceneManager.MoveGameObjectToScene(go, scene);
            go.transform.SetPositionAndRotation(position, Quaternion.identity);
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        GameObject Fit(GameObject asset, Vector3 position, float size, Material material, Transform parent,
            bool horizontal = false)
        {
            var go = Object.Instantiate(asset);
            SceneManager.MoveGameObjectToScene(go, scene);
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
                throw new InvalidOperationException("No mesh: " + asset.name);
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
                if (material != null)
                    renderer.sharedMaterials = renderer.sharedMaterials.Select(_ => material).ToArray();
            }
            float span = horizontal ? Mathf.Max(bounds.size.x, bounds.size.z) : bounds.size.y;
            float scale = size / Mathf.Max(.001f, span);
            go.transform.SetParent(parent, false);
            go.transform.localScale *= scale;
            go.transform.localPosition = position - scale * new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            return go;
        }

        GameObject Actor(string name, Material material, out GameObject rig)
        {
            var actor = Make(name);
            rig = Fit(model, Vector3.zero, 1.14f, material, actor.transform);
            return actor;
        }

        internal static Vector3 Tile(float x, float y) => new Vector3(x, 0, -y);

        void BuildTown(string[] rows, VillageLayout layout, Material material)
        {
            var grass = Material("Standard", new Color(.16f, .29f, .18f));
            var road = Material("Standard", new Color(.64f, .58f, .48f));
            road.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Reverie/EnvironmentArt/lane-texture.png");
            road.SetFloat("_Glossiness", 0);
            var edge = Material("Standard", new Color(.24f, .32f, .22f));
            var setts = Material("Standard", new Color(.47f, .44f, .37f));
            setts.SetFloat("_Glossiness", 0);
            var meadowTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(MountainTextures + "TrialMeadow.png");
            var paving = AssetDatabase.LoadAssetAtPath<Texture2D>(MountainTextures + "TrialPaving.png");
            var shopPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MountainArt + "Shop.prefab");
            var smithyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MountainArt + "Smithy.prefab");
            var placementAsset = AssetDatabase.LoadAssetAtPath<TextAsset>(MountainArt + "Placement.json");
            bool mountainArt = meadowTexture && paving && shopPrefab && smithyPrefab && placementAsset;
            var placement = mountainArt ? JsonUtility.FromJson<MountainPlacement>(placementAsset.text) : null;
            if (mountainArt && (placement == null || !placement.Valid))
                throw new ArgumentException("MOUNTAIN_VILLAGE_PLACEMENT");
            var pavingVariants = new Material[3];
            if (mountainArt)
            {
                grass.mainTexture = meadowTexture;
                grass.color = new Color(.69f, .73f, .65f);
                grass.SetFloat("_Glossiness", 0);
                for (int i = 0; i < pavingVariants.Length; i++)
                {
                    float shade = .79f + .045f * i;
                    var surface = Material("Standard", new Color(shade, shade * .96f, shade * .9f));
                    surface.mainTexture = paving;
                    surface.mainTextureScale = Vector2.one * (1.12f + .13f * i);
                    surface.mainTextureOffset = new Vector2(.23f * i, .37f * i);
                    surface.SetFloat("_Glossiness", 0);
                    pavingVariants[i] = surface;
                }
            }
            var academyStone = Material("Standard", new Color(.58f, .78f, .92f));
            var crystal = Material("Standard", new Color(.22f, .72f, .78f));
            var forgeStone = Material("Standard", new Color(.21f, .20f, .19f));
            var forgeEmber = Material("Standard", new Color(.89f, .32f, .08f));
            forgeEmber.EnableKeyword("_EMISSION");
            forgeEmber.SetColor("_EmissionColor", new Color(.75f, .19f, .035f));
            const string propsPath = "Assets/Reverie/EnvironmentArt/Town/";
            const string buildingsPath = "Assets/Reverie/EnvironmentArt/VillageBuildings/";
            int width = rows[0].Length;
            if (mountainArt)
                grass.mainTextureScale = new Vector2((width + 1.5f) / 2, (rows.Length + 1.5f) / 2);
            Primitive("Valley floor", PrimitiveType.Cube, Tile((width - 1) * .5f, (rows.Length - 1) * .5f)
                + Vector3.down * .17f, mountainArt ? new Vector3(width + 1.5f, .30f, rows.Length + 1.5f)
                : new Vector3(width + 8, .30f, rows.Length + 6), grass);
            var dungeonMaterial = Material("Standard", Color.white);
            dungeonMaterial.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "sword-colormap.png");
            var entryRock = AssetDatabase.LoadAssetAtPath<GameObject>(MountainSources + "Nature/Rock_Medium_1.fbx");
            Material entryStone = null, entryIron = null;
            if (entryRock)
            {
                entryStone = Material("Standard", new Color(.58f, .55f, .50f));
                entryStone.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(MountainTextures + "Rocks_Diffuse.png");
                entryStone.SetFloat("_Glossiness", 0);
                entryIron = Material("Standard", new Color(.23f, .21f, .18f));
                entryIron.SetFloat("_Glossiness", 0);
            }
            var assets = new Dictionary<string, GameObject>();

            void Place(string folder, string name, Vector3 at, float size, float yaw = 0, Material tint = null)
            {
                string path = folder + name + ".fbx";
                if (!assets.TryGetValue(path, out var asset))
                {
                    asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (asset == null)
                        throw new InvalidOperationException("Missing village model: " + name);
                    assets.Add(path, asset);
                }
                var anchor = Make(name);
                anchor.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
                Fit(asset, Vector3.zero, size, tint, anchor.transform, horizontal: true);
            }

            void Prop(string name, Vector3 at, float size, float yaw = 0) =>
                Place(propsPath, name, at, size, yaw, material);
            void Building(string name, Vector3 at, float size, float yaw = 0) =>
                Place(buildingsPath, name, at, size, yaw);

            var market = Landmark(rows, 'M');
            var workshop = Landmark(rows, 'W');
            foreach (var item in layout.village)
            {
                var tile = Tile(item.x, item.y);
                char district = rows[item.y][item.x];
                switch (item.kind)
                {
                    case "road":
                        Primitive("Earth lane", PrimitiveType.Cube, tile + Vector3.down * .038f,
                            new Vector3(1.002f, .075f, 1.002f),
                            mountainArt && (Vector3.Distance(tile, market) <= 2 ||
                                Vector3.Distance(tile, workshop) <= 2.5f)
                                ? pavingVariants[(item.x + 2 * item.y) % pavingVariants.Length]
                                : road);
                        break;
                    case "wall":
                        Primitive("Garden plot", PrimitiveType.Cube, tile + Vector3.down * .012f,
                            new Vector3(.99f, .04f, .99f), edge);
                        Prop(item.x == 4 && item.y == 4 ? "fountain-round" : "hedge", tile, .62f);
                        break;
                    case "house":
                        if (district == 'H')
                        {
                            Building("House_" + (item.variant + 1), tile, .94f, -90 * item.facing);
                            Prop("lantern", tile + new Vector3(.34f, .31f, -.40f), .13f);
                        }
                        break;
                    case "gate":
                        if (entryRock)
                        {
                            Place("Assets/Reverie/EnvironmentArt/Dungeon/", "gate-metal-bars",
                                tile, .93f, 0, entryIron);
                            Place(MountainSources + "Nature/", "Rock_Medium_1",
                                tile + new Vector3(-.58f, -.12f, -.17f), .70f, -18, entryStone);
                            Place(MountainSources + "Nature/", "Rock_Medium_1",
                                tile + new Vector3(.58f, -.12f, -.13f), .75f, 39, entryStone);
                        }
                        else
                            Place(Art, "dungeon-gate", tile, .96f, 180, dungeonMaterial);
                        break;
                    case "tree":
                        if (mountainArt && item.y >= rows.Length - 2)
                            Prop("hedge", tile, .35f, item.x * 41);
                        else
                            Prop(item.variant == 0 ? "tree-crooked" : "tree-high-round", tile, .86f, item.x * 41);
                        break;
                    case "rock":
                        Place(Art, "rock-small", tile, .36f, item.x * 37, material);
                        break;
                }
            }

            var hall = Landmark(rows, 'A');
            var plaza = Tile(4.5f, 4.5f);
            for (int index = 0; index < 10; index++)
            {
                float alongEdge = (index - 4.5f) * .222f;
                float wear = (index % 3 - 1) * .013f;
                Primitive("Courtyard coping", PrimitiveType.Cube, plaza + new Vector3(alongEdge, .002f, .99f),
                    new Vector3(.207f, .035f + wear, .13f), setts);
                Primitive("Courtyard coping", PrimitiveType.Cube, plaza + new Vector3(1.01f, .002f, alongEdge),
                    new Vector3(.13f, .035f - wear, .207f), setts);
            }
            if (mountainArt)
            {
                Fit(shopPrefab, market + placement.market_offset, placement.market_width,
                    null, Make("Market facade").transform, true);
                Fit(smithyPrefab, workshop + placement.smithy_offset, placement.smithy_width,
                    null, Make("Smithy facade").transform, true);
                var rockMaterial = Material("Standard", new Color(.70f, .69f, .66f));
                rockMaterial.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(MountainTextures + "Rocks_Diffuse.png");
                rockMaterial.SetFloat("_Glossiness", 0);
                for (int x = -1; x <= width; x++)
                {
                    Place(MountainSources + "Nature/", "Rock_Medium_" + (Math.Abs(x) % 2 + 1),
                        Tile(x, -.96f - .19f * Mathf.Sin(1.7f * x)) + Vector3.down * .47f, 1.65f, x * 47, rockMaterial);
                    if (Math.Abs(x - layout.gate_x) > 1)
                        Place(MountainSources + "Nature/", "Rock_Medium_" + (Math.Abs(x) % 2 + 1),
                            Tile(x, rows.Length + .12f + .22f * Mathf.Cos(1.4f * x)) + Vector3.down * .48f, 1.55f, x * 39, rockMaterial);
                }
                for (int y = 0; y < rows.Length; y++)
                foreach (int edgeX in new[]{-1, width})
                    Place(MountainSources + "Nature/", "Rock_Medium_" + (y % 2 + 1),
                        Tile(edgeX + .17f * Mathf.Sin(y * 2.3f), y) + Vector3.down * .48f, 1.55f, y * 43, rockMaterial);
            }
            else
            {
                Prop("stall-red", market + new Vector3(-.18f, 0, .25f), 1.36f);
                Building("Blacksmith", workshop + new Vector3(1.37f, 0, -.31f), 2.05f);
            }
            Prop("stall-green", market + new Vector3(1.07f, 0, .61f), 1.28f);
            Prop("stall-bench", market + new Vector3(.44f, 0, -.27f), .50f);
            Prop("cart", market + new Vector3(-1.05f, 0, .61f), .77f, -28);
            Prop("cart-high", workshop + new Vector3(2.29f, 0, -.88f), .52f, 27);
            var apron = workshop + new Vector3(1.40f, 0, -1.31f);
            Primitive("Forge work apron", PrimitiveType.Cube, apron - Vector3.up * .024f,
                new Vector3(1.7f, .058f, .86f), edge);
            if (!mountainArt)
            {
                var anvil = apron + Vector3.left * .13f;
                Primitive("Anvil stand", PrimitiveType.Cube, anvil + Vector3.up * .12f,
                    new Vector3(.19f, .24f, .17f), forgeStone);
                Primitive("Anvil face", PrimitiveType.Cube, anvil + Vector3.up * .26f,
                    new Vector3(.31f, .09f, .17f), forgeStone);
                Primitive("Forge hearth", PrimitiveType.Cube, apron + new Vector3(.58f, .15f, .13f),
                    new Vector3(.31f, .30f, .31f), forgeStone);
                Primitive("Forge embers", PrimitiveType.Cube, apron + new Vector3(.58f, .306f, .13f),
                    new Vector3(.23f, .025f, .23f), forgeEmber);
            }
            Building("Inn", hall + new Vector3(.20f, 0, -.23f), 1.44f);
            Building("Bell_Tower", hall + new Vector3(1.57f, 0, .10f), 1.32f);
            Place(buildingsPath, "House_4", hall + new Vector3(2.06f, 0, -.94f), .82f, 0, academyStone);
            var crest = Primitive("Academy crystal", PrimitiveType.Cube, hall + new Vector3(1.58f, 2.07f, .10f),
                new Vector3(.19f, .28f, .19f), crystal);
            crest.transform.rotation = Quaternion.Euler(18, 36, 34);

            townLabels.Add(("상점", market + new Vector3(-.12f, 1.05f, -.13f)));
            townLabels.Add(("대장간", workshop + new Vector3(1.37f, 1.50f, -.66f)));
            townLabels.Add(("마법 학교", hall + new Vector3(1.56f, 1.93f, -.90f)));
            backgroundResidents.Add(spriteCast.Resident("smith", apron + new Vector3(.19f, .01f, -.27f)));
            backgroundResidents.Add(spriteCast.Resident("neighbor-green", Tile(2.53f, 2.55f)));
            backgroundResidents.Add(spriteCast.Resident("neighbor-plum", Tile(4.72f, 2.6f)));
            backgroundResidents.Add(spriteCast.Resident("neighbor-gold", Tile(10.8f, 3.15f)));
            backgroundResidents.Add(spriteCast.Resident("neighbor", Tile(3.58f, 6.48f)));

            for (int x = 0; x < width; x++)
            {
                if (x % 2 == 0)
                    Prop("tree-high-round", Tile(x - .30f, -.75f), 1.38f, x * 43);
                else
                    Building("House_" + (1 + x % 4), Tile(x, -1.50f), 1.19f, (x % 3 - 1) * 13);
                if (Math.Abs(x - layout.gate_x) > 1)
                {
                    bool tallBorder = !mountainArt && x % 2 == 0 && x < workshop.x - 1;
                    Prop(tallBorder ? "tree-crooked" : "hedge",
                        Tile(x, rows.Length - .4f), tallBorder ? .85f : .40f + .10f * (x % 3), x * 23);
                }
            }
            for (int y = 0; y < rows.Length; y++)
            {
                Prop(y % 2 == 0 ? "tree-high-round" : "tree-crooked", Tile(-.75f, y + .17f), 1.20f, y * 44);
                Prop(y % 2 == 0 ? "tree-crooked" : "tree-high-round", Tile(width - .05f, y), 1.12f, y * 31);
            }
            for (int x = -1; x <= width; x += 2)
            {
                Prop("rock-large", Tile(x, -3.95f - x % 3 * .38f), 3.44f + (x + 1) % 4 * .32f, x * 53);
                Prop("tree-crooked", Tile(x + .68f, -2.53f), 1.51f, x * 77);
            }
        }

        static Vector3 Landmark(string[] rows, char symbol)
        {
            for (int y = 0; y < rows.Length; y++)
            {
                int x = rows[y].IndexOf(symbol);
                if (x >= 0)
                    return Tile(x, y);
            }
            throw new InvalidOperationException("Missing village landmark: " + symbol);
        }

        internal IEnumerable<(string name, Vector3 viewport)> TownLabels()
        {
            foreach (var marker in townLabels)
                yield return (marker.name, camera.WorldToViewportPoint(marker.position));
        }

        void BuildDungeon(VillageLayout layout, string opponentKind)
        {
            var material = Material("Standard", Color.white);
            material.mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "sword-colormap.png");
            var wall = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "dungeon-wall.fbx");
            var orc = AssetDatabase.LoadAssetAtPath<GameObject>(Art + "dungeon-orc.fbx");
            var floors = new[] {
                AssetDatabase.LoadAssetAtPath<GameObject>(Art + "dungeon-floor.fbx"),
                AssetDatabase.LoadAssetAtPath<GameObject>(Art + "dungeon-floor-detail.fbx")
            };
            foreach (var item in layout.dungeon)
            {
                var tile = DungeonOffset + Tile(item.x, item.y);
                if (item.kind == "orc")
                {
                    dungeonOpponent = CreateOpponent(opponentKind, orc, material, tile + Vector3.up * .14f);
                    opponentRestPosition = dungeonOpponent.transform.position;
                    opponentBody = VillageBodyProfile.RestBounds(dungeonOpponent);
                    continue;
                }
                Fit(floors[item.variant], tile, 1f, material, null, horizontal: true);
                if (item.kind == "dungeon-wall")
                {
                    var piece = Fit(wall, tile + Vector3.up * .12f, .85f, material, null);
                    if (item.x == 0 || item.x == VillageLayout.RoomSize - 1)
                        piece.transform.rotation = Quaternion.Euler(0, 90, 0);
                }
            }
        }

        GameObject CreateOpponent(string kind, GameObject orc, Material skin, Vector3 feet)
        {
            if (kind == "orc")
            {
                var foe = Fit(orc, feet, 1.05f, skin, null);
                foe.name = "Dungeon orc";
                return foe;
            }
            if (kind == "guard")
            {
                var guard = Actor("Guard trainee", Material("Standard", new Color(.83f, .52f, .21f)), out var rig);
                var localPosition = rig.transform.localPosition;
                var localRotation = rig.transform.localRotation;
                var localScale = rig.transform.localScale;
                idle.SampleAnimation(rig, 0);
                rig.transform.SetLocalPositionAndRotation(localPosition, localRotation);
                rig.transform.localScale = localScale;
                guard.transform.SetPositionAndRotation(feet, Quaternion.Euler(0, 180, 0));
                return guard;
            }
            var slime = Make("Moss slime");
            var jelly = Material("Standard", new Color(.21f, .71f, .43f));
            var eye = Material("Standard", new Color(.11f, .22f, .13f));
            WeaponPart(slime, "Jelly", PrimitiveType.Sphere, .27f, new Vector3(.80f, .57f, .70f), jelly);
            for (int side = -1; side <= 1; side += 2)
            {
                var bead = WeaponPart(slime, "Eye", PrimitiveType.Sphere, .34f, Vector3.one * .095f, eye);
                bead.transform.localPosition += new Vector3(side * .13f, 0, -.31f);
            }
            slime.transform.position = feet;
            return slime;
        }

        internal void Hit(bool playerAttacked, double now, string skill = "", string weapon = "", bool cast = false)
        {
            hitAt = now;
            playerHit = playerAttacked;
            hitSkill = skill;
            castingSpell = playerAttacked && cast;
            dungeonEffects?.Begin(playerAttacked && weapon == "sword" && skill == "" ? "slash" :
                playerAttacked ? skill : "");
            dungeonTrail.Clear();
        }

        internal bool IsPlaying(double now) => now - hitAt < (castingSpell ? CastSeconds : StrikeSeconds);
        internal bool CastingBeforeImpact(double now) => castingSpell && now - hitAt < CastImpact;
        internal bool NeedsRepaint(double now) => IsPlaying(now) || (dungeonEffects?.IsVisible ?? false);
        internal bool ShowDefeated(double now) => playerHit && IsPlaying(now);

        internal void SetResident(string id, int x, int y, bool merchant)
        {
            if (!residents.TryGetValue(id, out var resident))
            {
                resident = spriteCast.Resident(merchant ? "merchant" : "courier", Vector3.zero);
                residents.Add(id, resident);
            }
            resident.transform.position = Tile(x, y) +
                (merchant ? new Vector3(.29f, 0, -.55f) : new Vector3(0, 0, -.28f));
        }

        void SampleDungeonPose(AnimationClip clip, float normalized)
        {
            clip.SampleAnimation(playerRig, normalized * clip.length);
            playerRig.transform.SetLocalPositionAndRotation(rigRestPosition, rigRestRotation);
            playerRig.transform.localScale = rigRestScale;
            var root = player.transform;
            var motion = root.InverseTransformPoint(hips.position);
            hips.position = root.TransformPoint(hipsRest.x, motion.y, hipsRest.z);
        }

        void SeparateDungeonBodies(Vector3 axis, Vector3 origin, Bounds playerBox)
        {
            float nearOpponent = Vector3.Dot(dungeonOpponent.transform.position + opponentBody.center - origin, axis) -
                VillageBodyProfile.Radius(opponentBody.extents, axis);
            var root = player.transform;
            float nearPlayer = Vector3.Dot(root.TransformPoint(playerBox.center) - origin, axis) +
                VillageBodyProfile.Radius(playerBox.extents, root.InverseTransformDirection(axis));
            player.transform.position -= axis * Mathf.Max(0, nearPlayer - nearOpponent + BodyGap);
        }

        void PoseDungeon(Vector3 feet, Vector3 opponent, bool showOrc, bool swinging,
            float elapsed, float impact, double now)
        {
            dungeonOpponent.SetActive(showOrc);
            dungeonOpponent.transform.position = opponentRestPosition;
            float progress = Mathf.Clamp01(elapsed / StrikeSeconds);
            float idleSeconds = Mathf.Max(.01f, idle.length);
            float pose = swinging ? (hitSkill == "pommel" || heldWeapon == "spear" ?
                .45f * Mathf.Sin(progress * Mathf.PI) : progress) :
                (float)(now % idleSeconds / idleSeconds);
            SampleDungeonPose(swinging ? strike : idle, pose);
            if (castingSpell && elapsed < CastSeconds && castArm != null && castForearm != null && castHand != null)
                PoseCast(elapsed);

            var axis = (opponent - feet).normalized;
            if (showOrc && axis.sqrMagnitude > .01f)
            {
                if (impact >= 0 && impact < .24f)
                {
                    float recoil = Mathf.Sin(Mathf.PI * impact / .24f);
                    if (!castingSpell)
                        player.transform.position -= axis * (recoil * (playerHit ? .045f : .12f));
                    dungeonOpponent.transform.position += axis * (recoil * (playerHit ? .12f : .045f));
                }
                SeparateDungeonBodies(axis, feet, (swinging ? strikeBody : idleBody).At(pose));
            }

            if (swinging && hitSkill != "pommel")
            {
                while (dungeonTrail.Count > 0 && elapsed - dungeonTrail.Peek().time > .15f)
                    dungeonTrail.Dequeue();
                dungeonTrail.Enqueue((elapsed, weapons[heldWeapon].tip.position));
                trail.enabled = elapsed >= .10f && dungeonTrail.Count > 1;
                if (trail.enabled)
                {
                    trail.positionCount = dungeonTrail.Count;
                    int i = 0;
                    foreach (var point in dungeonTrail)
                        trail.SetPosition(i++, point.position);
                }
            }
            else
                trail.enabled = false;
        }

        void PoseCast(float elapsed)
        {
            float raise = CastBlend(elapsed, 0, .25f);
            float release = CastBlend(elapsed, .23f, CastImpact);
            float weight = raise * (1 - CastBlend(elapsed, .49f, .94f));
            var side = Vector3.Cross(Vector3.up, heading);
            switch (hitSkill)
            {
                case "ice":
                    // Draw both elbows in, then push outward from the chest.
                    AimCastArm(castArm, castForearm, castHand,
                        Vector3.Lerp(heading * .35f - Vector3.up, heading - side * .22f, release),
                        heading + side * (.8f * (1 - release)) + Vector3.up * (.6f * (1 - release)), weight);
                    AimCastArm(rightArm, rightForearm, rightHand,
                        Vector3.Lerp(heading * .35f - Vector3.up, heading + side * .22f, release),
                        heading - side * (.8f * (1 - release)) + Vector3.up * (.6f * (1 - release)), weight);
                    break;
                case "fire":
                    // Throw over the shoulder with one arm.
                    AimCastArm(castArm, castForearm, castHand,
                        Vector3.Slerp(Vector3.up - heading * .45f, heading + Vector3.up * .12f, release),
                        Vector3.Slerp(-heading + Vector3.up * .3f, heading, release), weight);
                    break;
                case "wind":
                    // Lead the horizontal sweep with a turn of the torso.
                    hips.rotation = Quaternion.AngleAxis(Mathf.Lerp(-38f, 38f, release) * weight, Vector3.up)
                        * hips.rotation;
                    var sweep = Quaternion.AngleAxis(Mathf.Lerp(-85f, 65f, release), Vector3.up) * heading;
                    AimCastArm(castArm, castForearm, castHand, sweep, sweep + Vector3.up * .12f, weight);
                    break;
                default:
                    var aim = Vector3.Slerp(Vector3.up, heading, release);
                    AimCastArm(castArm, castForearm, castHand, aim, aim + Vector3.up * .28f, weight);
                    break;
            }
        }

        static float CastBlend(float time, float start, float end) =>
            Mathf.SmoothStep(0, 1, Mathf.InverseLerp(start, end, time));

        static void AimCastArm(Transform arm, Transform forearm, Transform hand,
            Vector3 upperDirection, Vector3 lowerDirection, float weight)
        {
            if (arm == null || forearm == null || hand == null)
                return;
            var upper = Quaternion.FromToRotation(forearm.position - arm.position, upperDirection);
            arm.rotation = Quaternion.Slerp(Quaternion.identity, upper, weight) * arm.rotation;
            var lower = Quaternion.FromToRotation(hand.position - forearm.position, lowerDirection);
            forearm.rotation = Quaternion.Slerp(Quaternion.identity, lower, weight) * forearm.rotation;
        }

        internal RenderTexture Render(Vector2 point, Vector2 direction, bool walking,
            bool visible, bool showBandit, Vector2 banditTile, double now, bool dungeon = false, string weapon = "sword")
        {
            var offset = dungeon ? DungeonOffset + Vector3.up * .14f : Vector3.zero;
            var feet = offset + Tile(point.x, point.y);
            var opponent = offset + Tile(banditTile.x, banditTile.y);
            if (direction.sqrMagnitude > .01f)
                heading = Tile(direction.x, direction.y).normalized;
            if (showBandit && (opponent - feet).sqrMagnitude > .01f)
                heading = (opponent - feet).normalized;
            if (HasDungeonRig)
                player.SetActive(visible && dungeon);
            float elapsed = (float)(now - hitAt);
            float impact = elapsed - (castingSpell ? CastImpact :
                playerHit ? (hitSkill == "pommel" || !dungeon ? .17f : .25f) : .06f);
            bool swinging = playerHit && !castingSpell && elapsed < StrikeSeconds;
            if (dungeon)
            {
                EquipVisual(weapon);
                player.transform.SetPositionAndRotation(feet, Quaternion.LookRotation(heading));
                PoseDungeon(feet, opponent, showBandit, swinging, elapsed, impact, now);
            }
            else if (trail != null)
                trail.enabled = false;
            var focus = DungeonOffset + Tile(2, 2);
            if (!dungeon)
            {
                focus = Vector3.Lerp(feet, opponent, showBandit ? .38f : 0);
                focus.x = Mathf.Clamp(focus.x, 3.4f, 9.5f);
                focus.z = Mathf.Clamp(focus.z, -6.2f, -1.8f);
            }
            camera.transform.position = focus + (dungeon ? new Vector3(2.4f, 6.2f, -6.1f) :
                new Vector3(3.9f, 4.95f, -7.75f));
            camera.transform.LookAt(focus + Vector3.up * .2f);
            bool showVillage = visible && !dungeon;
            var rotation = Quaternion.Euler(0, camera.transform.eulerAngles.y, 0);
            var walker = spriteCast.Player;
            walker.enabled = showVillage;
            var banditSprite = spriteCast.Bandit;
            banditSprite.enabled = showVillage && showBandit;
            foreach (var resident in residents.Values.Concat(backgroundResidents))
            {
                resident.enabled = showVillage;
                var toPlayer = feet - resident.transform.position;
                spriteCast.PoseResident(resident,
                    toPlayer.sqrMagnitude <= 9 ? toPlayer : Vector3.back, rotation, now);
            }
            if (showVillage)
            {
                float swing = swinging ? Mathf.Clamp01(elapsed / StrikeSeconds) : -1;
                walker.transform.SetPositionAndRotation(feet + heading *
                    (swinging ? Mathf.Sin(swing * Mathf.PI) * .20f : 0), rotation);
                spriteCast.Pose(walker, heading, now, walking, swing);
                if (showBandit)
                {
                    banditSprite.transform.SetPositionAndRotation(opponent, rotation);
                    spriteCast.Pose(banditSprite, -heading, now, false,
                        !playerHit && elapsed < StrikeSeconds ? Mathf.Clamp01(elapsed / StrikeSeconds) : -1);
                }
            }

            bool usingPrefab = false;
            if (dungeon)
            {
                var strikePoint = Vector3.Lerp(player.transform.position, dungeonOpponent.transform.position, .72f);
                var facing = Quaternion.LookRotation(heading);
                usingPrefab = castingSpell
                    ? dungeonEffects.Show(impact, CastSeconds - CastImpact, opponent, facing)
                    : dungeonEffects.Show(impact, .27f, strikePoint + Vector3.up * .72f, facing);
            }
            spark.SetActive(visible && !usingPrefab && impact >= 0 && impact < .24f);
            if (spark.activeSelf)
            {
                var struck = playerHit ? opponent : feet;
                if (dungeon)
                    struck = Vector3.Lerp(player.transform.position, dungeonOpponent.transform.position,
                        playerHit ? .78f : .22f);
                spark.transform.position = struck + Vector3.up * .78f;
                spark.transform.rotation = camera.transform.rotation;
                spark.transform.localScale = Vector3.one * (.58f + 3 * impact);
                var tint = hitSkill == "thrust" ? new Color(.42f, .90f, 1f) :
                    hitSkill == "crush" ? new Color(1f, .52f, .22f) :
                    hitSkill == "pommel" ? new Color(1f, .93f, .68f) : new Color(1f, .73f, .26f);
                tint.a = 1f - impact / .24f;
                sparkMaterial.color = tint;
            }
            camera.Render();
            return target;
        }

        public void Dispose()
        {
            if (target != null)
            {
                target.Release();
                Object.DestroyImmediate(target);
            }
            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
            dungeonEffects?.Dispose();
            spriteCast?.Dispose();
            foreach (var material in materials)
                Object.DestroyImmediate(material);
        }
    }
}
