using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ReverieSaga
{
    internal sealed class VillageSpriteCast : IDisposable
    {
        internal const string Art = "Assets/Reverie/EnvironmentArt/VillageSprites/";
        internal const string ResidentArt = "Assets/Reverie/LocalVillageArt/NoobooResidents/";
        const int ResidentFrame = 64, ResidentFrames = 8, ResidentDirections = 8;
        static readonly string[] Directions = { "s", "n", "e", "w" };
        readonly Scene scene;
        readonly List<Sprite> frames = new();
        readonly Dictionary<string, Sprite> portraits = new();
        readonly Dictionary<string, Sprite[,]> residentSheets = new();
        readonly Dictionary<SpriteRenderer, Sprite[,]> directionalResidents = new();
        readonly Sprite[][] idle = new Sprite[4][], walk = new Sprite[4][], attack = new Sprite[4][];
        internal readonly SpriteRenderer Player, Bandit;

        internal VillageSpriteCast(Scene scene)
        {
            this.scene = scene;
            try
            {
                for (int i = 0; i < Directions.Length; i++)
                {
                    idle[i] = Read("hero-idle-" + Directions[i], 4, 32, 3, 28);
                    walk[i] = Read("hero-walk-" + Directions[i], 8, 32, 3, 28);
                    attack[i] = Read("hero-attack-" + Directions[i], 6, 32, 3, 28);
                }
                Player = Make("Village player sprite");
                Bandit = Make("Village opponent sprite");
                Bandit.color = new Color(.72f, .49f, .46f);
            }
            catch
            {
                Dispose();
                throw;
            }
        }

        internal SpriteRenderer Resident(string role, Vector3 position)
        {
            string sheet = role switch
            {
                "smith" or "courier" => "club",
                "merchant" or "neighbor-plum" or "neighbor-gold" => "whip",
                _ => "starter"
            };
            if (!residentSheets.TryGetValue(sheet, out var directions))
            {
                directions = ReadResidentSheet(sheet);
                residentSheets.Add(sheet, directions);
            }
            if (directions != null)
            {
                var directional = Make(role + " sprite");
                directional.sprite = directions[2, 0];
                directional.transform.position = position;
                directionalResidents.Add(directional, directions);
                return directional;
            }

            if (!portraits.TryGetValue(role, out var sprite))
            {
                sprite = Read(role, 1, 16, 1, 25)[0];
                portraits.Add(role, sprite);
            }
            var actor = Make(role + " sprite");
            actor.sprite = sprite;
            actor.transform.position = position;
            return actor;
        }

        Sprite[,] ReadResidentSheet(string name)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(ResidentArt + name + ".png");
            if (!texture) return null;
            if (texture.width != ResidentFrame * ResidentFrames ||
                texture.height != ResidentFrame * ResidentDirections)
                throw new IOException("VILLAGE_RESIDENT_SHEET: " + name);
            var result = new Sprite[ResidentDirections, ResidentFrames];
            for (int direction = 0; direction < ResidentDirections; direction++)
            for (int frame = 0; frame < ResidentFrames; frame++)
            {
                var rect = new Rect(frame * ResidentFrame,
                    (ResidentDirections - 1 - direction) * ResidentFrame, ResidentFrame, ResidentFrame);
                var sprite = Sprite.Create(texture, rect, new Vector2(.5f, 14f / ResidentFrame), 53);
                result[direction, frame] = sprite;
                frames.Add(sprite);
            }
            return result;
        }

        internal void PoseResident(SpriteRenderer actor, Vector3 towards, Quaternion billboard, double now)
        {
            actor.transform.rotation = billboard;
            if (!directionalResidents.TryGetValue(actor, out var sheet)) return;
            var view = Quaternion.Inverse(billboard) * towards;
            // Source rows start at screen-right and proceed clockwise.
            int direction = (Mathf.RoundToInt(Mathf.Atan2(-view.z, view.x) * (4f / Mathf.PI))
                + ResidentDirections) % ResidentDirections;
            actor.sprite = sheet[direction, (int)(now * 6) % ResidentFrames];
        }

        SpriteRenderer Make(string name)
        {
            var go = new GameObject(name);
            SceneManager.MoveGameObjectToScene(go, scene);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.spriteSortPoint = SpriteSortPoint.Pivot;
            return renderer;
        }

        Sprite[] Read(string name, int count, int size, int baseline, int pixelsPerUnit)
        {
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + name + ".png");
            if (texture == null && name.StartsWith("hero-", StringComparison.Ordinal))
            {
                var fallback = AssetDatabase.LoadAssetAtPath<Texture2D>(Art + "neighbor.png");
                if (!fallback) throw new IOException("VILLAGE_SPRITE_FALLBACK");
                var frame = Sprite.Create(fallback, new Rect(0, 0, 16, 16), new Vector2(.5f, 1f / 16), 18);
                frames.Add(frame);
                var repeated = new Sprite[count];
                Array.Fill(repeated, frame);
                return repeated;
            }
            if (texture == null || texture.width != size * count || texture.height != size)
                throw new IOException("VILLAGE_SPRITE_STRIP: " + name);
            var result = new Sprite[count];
            for (int i = 0; i < count; i++)
            {
                result[i] = Sprite.Create(texture, new Rect(i * size, 0, size, size),
                    new Vector2(.5f, (float)baseline / size), pixelsPerUnit);
                frames.Add(result[i]);
            }
            return result;
        }

        internal void Pose(SpriteRenderer actor, Vector3 heading, double now, bool moving, float attackProgress)
        {
            int direction = Mathf.Abs(heading.x) > Mathf.Abs(heading.z)
                ? (heading.x >= 0 ? 2 : 3) : (heading.z >= 0 ? 1 : 0);
            if (attackProgress >= 0)
            {
                var action = attack[direction];
                actor.sprite = action[Mathf.Min(action.Length - 1, (int)(attackProgress * action.Length))];
            }
            else
            {
                var action = moving ? walk[direction] : idle[direction];
                actor.sprite = action[(int)(now * (moving ? 12 : 4) % action.Length)];
            }
        }

        public void Dispose()
        {
            foreach (var frame in frames)
                Object.DestroyImmediate(frame);
            frames.Clear();
        }
    }

    sealed class VillageSpriteTextureImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(VillageSpriteCast.Art, StringComparison.Ordinal) &&
                !assetPath.StartsWith(VillageSpriteCast.ResidentArt, StringComparison.Ordinal))
                return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
        }
    }
}
