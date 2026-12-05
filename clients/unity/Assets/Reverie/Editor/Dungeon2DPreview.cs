using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    internal sealed class Dungeon2DPreview : IDisposable
    {
        internal const string Art = "Assets/Reverie/Dungeon2DArt/";
        const float PixelsPerUnit = 48;
        const float Impact = .54f;
        const float Duration = 1.12f;
        const float EffectDuration = .27f;
        const float HeroX = -1.34f;
        const float EnemyX = 1.10f;
        const float RaisedFloor = .36f;
        const float StairStart = -.34f;
        const float StairEnd = .34f;
        const string StageArt = "Assets/Reverie/EnvironmentArt/Dungeon/";

        readonly Scene scene;
        readonly Camera camera;
        readonly RenderTexture target;
        readonly DungeonEffects effects;
        readonly SpriteRenderer hero, enemy, heroShadow, enemyShadow;
        readonly Character heroArt, enemyArt;
        readonly Sprite pixelLab;
        readonly Material stone, bedrock, paving, mortar, iron, flame, wallBrick;
        readonly Texture2D shadowTexture;
        readonly Sprite shadow;
        AdventurerSwordPose adventurer;
        double started = double.NegativeInfinity;
        bool playerAttack, stationaryCast;
        int oldPlayerHp, oldEnemyHp;

        internal Dungeon2DPreview()
        {
            scene = EditorSceneManager.NewPreviewScene();
            try
            {
                camera = Make("Stone room camera").AddComponent<Camera>();
                camera.scene = scene;
                camera.enabled = false;
                camera.orthographic = true;
                camera.orthographicSize = 2.25f;
                camera.transform.position = new Vector3(-1.8f, 3.35f, -8);
                camera.transform.LookAt(new Vector3(0, .64f, .03f));
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color(.045f, .055f, .079f);
                camera.allowHDR = camera.allowMSAA = false;
                target = new RenderTexture(384, 216, 24) { filterMode = FilterMode.Point };
                camera.targetTexture = target;

                stone = new Material(Shader.Find("Standard"))
                {
                    mainTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(StageArt + "colormap.png"),
                    color = new Color(.38f, .43f, .52f)
                };
                stone.SetFloat("_Glossiness", 0);
                bedrock = Surface(new Color(.13f, .15f, .18f));
                paving = Surface(new Color(.31f, .33f, .35f));
                mortar = Surface(new Color(.24f, .26f, .28f));
                wallBrick = Surface(new Color(.24f, .26f, .33f));
                iron = Surface(new Color(.13f, .11f, .095f));
                flame = Surface(new Color(.98f, .58f, .18f));
                flame.EnableKeyword("_EMISSION");
                flame.SetColor("_EmissionColor", new Color(1, .46f, .08f) * .73f);
                BuildStage();
                heroArt = new Character("hero");
                enemyArt = new Character("guard");
                if (AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "pixellab-guard.png"))
                    pixelLab = FullSprite("pixellab-guard", new Vector2(.5f, 1f / 64));
                hero = Layer("Torpil player", 2);
                enemy = Layer("Guard", 2);
                hero.transform.rotation = enemy.transform.rotation = camera.transform.rotation;
                enemy.flipX = true;
                shadowTexture = new Texture2D(48, 12, TextureFormat.RGBA32, false)
                    { filterMode = FilterMode.Point };
                for (int y = 0; y < shadowTexture.height; y++)
                    for (int x = 0; x < shadowTexture.width; x++)
                    {
                        float dx = (x - 23.5f) / 24, dy = (y - 5.5f) / 6;
                        float strength = Mathf.Max(0, 1 - dx * dx - dy * dy);
                        shadowTexture.SetPixel(x, y, new Color(.035f, .038f, .065f, .65f * strength));
                    }
                shadowTexture.Apply();
                shadow = Sprite.Create(shadowTexture, new Rect(0, 0, 48, 12),
                    new Vector2(.5f, .5f), PixelsPerUnit);
                heroShadow = Layer("Player ground shadow", 1);
                enemyShadow = Layer("Enemy ground shadow", 1);
                heroShadow.sprite = enemyShadow.sprite = shadow;
                heroShadow.transform.rotation = enemyShadow.transform.rotation = Quaternion.Euler(90, 0, 0);
                heroShadow.transform.localScale = enemyShadow.transform.localScale = new Vector3(1, 2.8f, 1);
                effects = new DungeonEffects(scene);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal bool IsPlaying(double now) => now < started + Duration;
        internal bool BeforeImpact(double now) => now < started + Impact;
        internal bool SlashVisible => effects.IsVisible;
        internal int PlayerHp(double now, int committed) => BeforeImpact(now) ? oldPlayerHp : committed;
        internal int EnemyHp(double now, int committed) => BeforeImpact(now) ? oldEnemyHp : committed;

        internal void Hit(double now, bool byPlayer, bool slash, int playerHp, int enemyHp)
            => PlayAction(now, byPlayer, slash ? "slash" : "", false, playerHp, enemyHp);

        internal void PlayAction(double now, bool byPlayer, string effect, bool cast, int playerHp, int enemyHp)
        {
            started = now;
            playerAttack = byPlayer;
            stationaryCast = cast;
            oldPlayerHp = playerHp;
            oldEnemyHp = enemyHp;
            effects.Begin(effect);
        }

        internal RenderTexture Render(double now, int playerHp, int enemyHp, bool pixelLabGuard,
            bool showAdventurer = false)
        {
            float elapsed = (float)(now - started);
            bool playing = IsPlaying(now);
            float travel = playing && !stationaryCast ? Mathf.Clamp01(elapsed / Impact) *
                (1 - Mathf.InverseLerp(Impact, Duration, elapsed)) : 0;
            float recoil = playing ? Mathf.Sin(Mathf.PI * Mathf.Clamp01((elapsed - Impact) / .25f)) * .24f : 0;
            float playerX = HeroX + (playerAttack ? travel * 1.62f : -recoil);
            float enemyX = EnemyX + (playerAttack ? recoil : -travel * 1.36f);
            hero.transform.position = AtFloor(playerX);
            enemy.transform.position = AtFloor(enemyX);
            heroShadow.transform.position = hero.transform.position + Vector3.up * .012f;
            enemyShadow.transform.position = enemy.transform.position + Vector3.up * .012f;
            hero.sprite = heroArt.Pose(now, elapsed, playing, playerAttack, playerHp == 0);
            pixelLabGuard = pixelLabGuard && pixelLab != null;
            showAdventurer = showAdventurer && (adventurer != null ||
                AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "adventurer-sword-parts.png") != null);
            enemy.sprite = pixelLabGuard ? pixelLab :
                enemyArt.Pose(now, elapsed, playing, !playerAttack, enemyHp == 0);
            enemy.flipX = !pixelLabGuard;
            enemy.color = pixelLabGuard && playing && playerAttack && recoil > 0
                ? new Color(1, .57f, .59f) : Color.white;
            bool showHero = playerHp > 0 || playing;
            hero.enabled = showHero && !showAdventurer;
            if (showAdventurer && adventurer == null)
                adventurer = new AdventurerSwordPose(hero.transform);
            adventurer?.Pose(showAdventurer && showHero, playing && playerAttack, elapsed, Impact, Duration);
            enemy.enabled = enemyHp > 0 || playing;
            heroShadow.enabled = showHero;
            enemyShadow.enabled = enemy.enabled;
            effects.Show(elapsed - Impact, EffectDuration,
                (stationaryCast ? enemy.transform.position :
                    Vector3.Lerp(hero.transform.position, enemy.transform.position, .72f)) + Vector3.up * .69f,
                Quaternion.LookRotation(playerAttack ? Vector3.right : Vector3.left));
            camera.Render();
            return target;
        }

        static Vector3 AtFloor(float x)
        {
            x = Mathf.Round(x * PixelsPerUnit) / PixelsPerUnit;
            return new Vector3(x, RaisedFloor * Mathf.InverseLerp(StairStart, StairEnd, x), 0);
        }

        void BuildStage()
        {
            Block("Low stone paving bed", new Vector3(-2.86f, -.095f, -.48f),
                new Vector3(5.04f, .19f, 4.97f), mortar);
            Block("Upper stone paving bed", new Vector3(2.86f, RaisedFloor / 2 - .095f, -.48f),
                new Vector3(5.04f, RaisedFloor + .19f, 4.97f), mortar);
            Block("Chamber foundation", new Vector3(0, -.42f, -.48f),
                new Vector3(10.8f, .48f, 4.97f), bedrock);
            var key = Make("Stone room key").AddComponent<Light>();
            key.type = LightType.Directional;
            key.color = new Color(1f, .86f, .69f);
            key.intensity = .72f;
            key.transform.rotation = Quaternion.Euler(52, -32, 0);
            var fill = Make("Stone room fill").AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(.67f, .79f, 1);
            fill.intensity = .31f;
            fill.transform.rotation = Quaternion.Euler(35, 142, 0);

            for (int row = -3; row <= 2; row++)
            {
                const float span = .84f;
                for (int col = 0; col < 6; col++)
                {
                    float offset = span * (col + .5f);
                    var tile = (col + row + 3) % 4 == 0 ? mortar : paving;
                    var size = new Vector3(span - .024f, .065f, span - .027f);
                    Block("Lower flagstone", new Vector3(StairStart - offset, -.032f, row * span), size, tile);
                    Block("Upper flagstone", new Vector3(StairEnd + offset, RaisedFloor - .032f, row * span),
                        size, tile);
                }
                Piece("stairs-wide", new Vector3(0, 0, row * span),
                    new Vector3(StairEnd - StairStart, RaisedFloor, span), 90);
            }
            for (int col = -4; col <= 4; col++)
                Piece(col == 1 ? "template-wall-detail-a" : "template-wall",
                    new Vector3(col * 1.27f, col > 0 ? RaisedFloor : 0, 2.08f),
                    new Vector3(1.28f, 2.70f, .42f));
            for (int course = 0; course < 4; course++)
                for (int col = -7; col <= 7; col++)
                {
                    float x = (col + (course % 2) * .5f) * .68f;
                    if (x > .43f && x < 2.62f)
                        continue; // Keep the arch, grate and surrounding recess legible.
                    float floor = x > 0 ? RaisedFloor : 0;
                    Block("Dressed wall stone", new Vector3(x, floor + .21f + course * .35f, 1.84f),
                        new Vector3(.657f, .316f, .14f), (col + course + 8) % 4 == 0 ? mortar : wallBrick);
                }
            Piece("gate-metal-bars", new Vector3(1.82f, RaisedFloor, 1.82f), new Vector3(.86f, 1.62f, .16f));
            foreach (float x in new[] { -3.10f, -.92f, .94f, 3.12f })
            {
                float floor = x > 0 ? RaisedFloor : 0;
                Block("Masonry pier", new Vector3(x, 1.22f + floor, 1.85f),
                    new Vector3(.27f, 2.44f, .50f), mortar);
                Block("Iron wall sconce", new Vector3(x, 1.12f + floor, 1.47f),
                    new Vector3(.12f, .26f, .16f), iron);
                var torch = Block("Torch ember core", new Vector3(x, 1.30f + floor, 1.44f),
                    new Vector3(.09f, .19f, .09f), flame);
                torch.transform.rotation = Quaternion.Euler(9, 45, 12);
                var glow = Make("Sconce pool").AddComponent<Light>();
                glow.transform.position = torch.transform.position + new Vector3(0, .08f, -.28f);
                glow.type = LightType.Point;
                glow.range = 2.8f;
                glow.intensity = 2.2f;
                glow.color = new Color(1f, .60f, .30f);
            }
            for (int i = 0; i < 9; i++)
            {
                float x = -3.78f + i * .93f;
                if (Mathf.Abs(x) < StairEnd)
                    continue;
                var rubble = Block("Loose stone at wall", new Vector3(x, AtFloor(x).y + .05f,
                    1.53f - (i % 3) * .06f), new Vector3(.19f + .055f * (i % 3), .13f, .21f), mortar);
                rubble.transform.rotation = Quaternion.Euler(9, i * 47, 6);
            }
        }

        static Material Surface(Color color)
        {
            var material = new Material(Shader.Find("Standard")) { color = color };
            material.SetFloat("_Glossiness", 0);
            return material;
        }

        GameObject Block(string name, Vector3 position, Vector3 scale, Material material)
        {
            var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = name;
            SceneManager.MoveGameObjectToScene(block, scene);
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            Object.DestroyImmediate(block.GetComponent<Collider>());
            return block;
        }

        void Piece(string name, Vector3 position, Vector3 size, int yaw = 0)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(StageArt + name + ".fbx");
            if (asset == null)
                throw new IOException("DUNGEON_STAGE_MODEL: " + name);
            var root = Make(name);
            var model = Object.Instantiate(asset, root.transform);
            model.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var renderers = model.GetComponentsInChildren<MeshRenderer>();
            if (renderers.Length == 0)
                throw new IOException("DUNGEON_STAGE_MESH: " + name);
            var bounds = renderers[0].bounds;
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
                var materials = renderer.sharedMaterials;
                Array.Fill(materials, stone);
                renderer.sharedMaterials = materials;
            }
            model.transform.localPosition -= new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            root.transform.localScale = new Vector3(size.x / Mathf.Max(.001f, bounds.size.x),
                size.y / Mathf.Max(.001f, bounds.size.y), size.z / Mathf.Max(.001f, bounds.size.z));
            root.transform.position = position;
        }

        GameObject Make(string name)
        {
            var obj = new GameObject(name);
            SceneManager.MoveGameObjectToScene(obj, scene);
            return obj;
        }

        SpriteRenderer Layer(string name, int order)
        {
            var renderer = Make(name).AddComponent<SpriteRenderer>();
            renderer.sortingOrder = order;
            return renderer;
        }

        static Texture2D Texture(string name)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + name + ".png");
            return texture != null ? texture : throw new IOException("DUNGEON_2D_TEXTURE: " + name);
        }

        static Sprite FullSprite(string name, Vector2? pivot = null)
        {
            var texture = Texture(name);
            return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                pivot ?? new Vector2(.5f, .5f), PixelsPerUnit);
        }

        public void Dispose()
        {
            effects?.Dispose();
            adventurer?.Dispose();
            if (scene.IsValid())
                EditorSceneManager.ClosePreviewScene(scene);
            heroArt?.Dispose();
            enemyArt?.Dispose();
            foreach (var item in new Object[] { pixelLab, shadow, shadowTexture, target, stone, bedrock,
                paving, mortar, iron, flame, wallBrick })
                if (item != null)
                    Object.DestroyImmediate(item);
        }

        [Serializable] sealed class Sheet { public int impact; public int baseline; public Clip[] clips; }
        [Serializable] sealed class Clip
        {
            public string name;
            public int width, height, count;
            public float seconds;
        }

        sealed class Character : IDisposable
        {
            readonly Sprite[] idle, attack, hit, death;
            readonly Clip idleClip, attackClip, hitClip, deathClip;
            readonly int impactFrame;

            internal Character(string name)
            {
                var metadata = AssetDatabase.LoadAssetAtPath<TextAsset>(Art + name + ".json");
                if (metadata == null)
                    throw new IOException("DUNGEON_2D_METADATA: " + name);
                var sheet = JsonUtility.FromJson<Sheet>(metadata.text);
                impactFrame = sheet.impact;
                try
                {
                    idle = Read("idle", out idleClip);
                    attack = Read("attack", out attackClip);
                    hit = Read("hit", out hitClip);
                    death = Read("death", out deathClip);
                    if (impactFrame < 1 || impactFrame >= attack.Length)
                        throw new IOException("DUNGEON_2D_IMPACT: " + name);
                }
                catch
                {
                    Dispose();
                    throw;
                }

                Sprite[] Read(string action, out Clip clip)
                {
                    clip = Array.Find(sheet.clips, value => value.name == action);
                    var texture = Texture(name + "-" + action);
                    if (clip == null || clip.count <= 0 || clip.width <= 0 || clip.height <= 0 ||
                        clip.seconds <= 0 || texture.width != clip.width * clip.count ||
                        texture.height != clip.height || sheet.baseline < 0 || sheet.baseline >= clip.height)
                        throw new IOException("DUNGEON_2D_STRIP: " + name + "/" + action);
                    var frames = new Sprite[clip.count];
                    for (int i = 0; i < frames.Length; i++)
                        frames[i] = Sprite.Create(texture, new Rect(i * clip.width, 0, clip.width, clip.height),
                            new Vector2(.5f, (float)sheet.baseline / clip.height), PixelsPerUnit);
                    return frames;
                }
            }

            internal Sprite Pose(double now, float elapsed, bool playing, bool attacking, bool defeated)
            {
                if (!playing || (!attacking && elapsed < Impact))
                    return idle[(int)(now / idleClip.seconds % idle.Length)];
                if (!attacking)
                    return defeated ? Sample(death, (elapsed - Impact) / deathClip.seconds) :
                        Sample(hit, (elapsed - Impact) / hitClip.seconds);
                float index = elapsed < Impact ? elapsed / Impact * impactFrame :
                    impactFrame + (elapsed - Impact) / attackClip.seconds;
                return Sample(attack, index);
            }

            static Sprite Sample(Sprite[] frames, float index) =>
                frames[Mathf.Clamp((int)index, 0, frames.Length - 1)];

            public void Dispose()
            {
                foreach (var strip in new[] { idle, attack, hit, death })
                    if (strip != null)
                        foreach (var frame in strip)
                            Object.DestroyImmediate(frame);
            }
        }
    }

    sealed class Dungeon2DTextureImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Dungeon2DPreview.Art, StringComparison.Ordinal))
                return;
            var importer = (TextureImporter)assetImporter;
            importer.textureShape = TextureImporterShape.Texture2D;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 8192;
            if (assetPath == Dungeon2DPreview.Art + "adventurer-idle-eight.png")
            {
                importer.spriteImportMode = SpriteImportMode.Multiple;
                importer.spritePixelsPerUnit = 48;
            }
        }
    }
}
