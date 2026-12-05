using UnityEngine;

namespace ReverieSaga
{
    internal sealed partial class Village3DPreview
    {
        readonly System.Collections.Generic.List<Texture2D> forgeTextures = new();

        Texture2D RoofShingles()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false)
            {
                name = "Forge staggered shingles", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat
            };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int row = y / 8;
                int staggered = (x + (row % 2) * 4) % size;
                int shade = 207 + (staggered / 8 * 19 + row * 11) % 29;
                if (y % 8 == 0 || staggered % 8 == 0) shade = 119;
                else if (y % 8 == 1) shade = 247;
                pixels[y * size + x] = new Color32((byte)shade, (byte)shade, (byte)shade, 255);
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            forgeTextures.Add(texture);
            return texture;
        }

        void TintForgeActor(GameObject actor, Color tint, string label)
        {
            var palette = new System.Collections.Generic.Dictionary<Material, Material>();
            foreach (var renderer in actor.GetComponentsInChildren<Renderer>())
            {
                var surfaces = renderer.sharedMaterials;
                for (int i = 0; i < surfaces.Length; i++)
                {
                    var source = surfaces[i];
                    if (source == null || !source.HasProperty("_Color"))
                        continue;
                    if (!palette.TryGetValue(source, out var painted))
                    {
                        painted = new Material(source) { name = label, color = source.color * tint };
                        palette.Add(source, painted);
                        materials.Add(painted);
                    }
                    surfaces[i] = painted;
                }
                renderer.sharedMaterials = surfaces;
            }
        }

        void DressForgeSmith(GameObject actor)
        {
            TintForgeActor(actor, new Color(1f, .82f, .58f), "Forge smith");
            var animator = actor.GetComponentInChildren<Animator>();
            var hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            var chest = animator.GetBoneTransform(HumanBodyBones.Chest);
            if (hips == null || spine == null || chest == null)
                return;

            var leather = Material("Standard", new Color32(169, 85, 46, 255));
            var trim = Material("Standard", new Color32(247, 174, 88, 255));
            var forward = actor.transform.forward;
            var right = actor.transform.right;

            void ApronPart(string label, Transform bone, Vector3 at, Vector3 size, Material paint)
            {
                var part = Primitive(label, PrimitiveType.Cube, at, size, paint);
                part.transform.rotation = actor.transform.rotation;
                part.transform.SetParent(bone, true);
            }

            var bib = Vector3.Lerp(spine.position, chest.position, .67f) + forward * .067f;
            var skirt = hips.position + forward * .075f - Vector3.up * .089f;
            ApronPart("Leather apron bib", spine, bib, new Vector3(.161f, .192f, .034f), leather);
            ApronPart("Leather apron skirt", hips, skirt, new Vector3(.218f, .214f, .039f), leather);
            ApronPart("Apron waist tie", hips, hips.position + forward * .042f,
                new Vector3(.213f, .045f, .096f), leather);
            ApronPart("Apron tool pocket", hips, skirt + forward * .025f + right * .035f,
                new Vector3(.104f, .067f, .022f), trim);
        }

        void BuildForgeArt(Vector3 origin)
        {
            Material Paint(byte r, byte g, byte b) =>
                Material("Standard", (Color)new Color32(r, g, b, 255));

            var tile = Paint(33, 98, 113);
            tile.mainTexture = RoofShingles();
            var tileLight = Paint(45, 108, 107);
            var plaster = Paint(224, 165, 96);
            var beam = Paint(87, 40, 41);
            var cedar = Paint(158, 73, 50);
            var stone = Paint(91, 75, 102);
            var mortar = Paint(51, 43, 66);
            var brass = Paint(229, 141, 51);
            var coal = Paint(255, 69, 23);
            var core = Paint(255, 207, 80);
            var iron = Paint(51, 70, 96);
            var edgeLight = Paint(110, 151, 154);

            void Block(string label, Material paint, float x, float y, float z,
                float w, float h, float d, float pitch = 0)
            {
                var part = Primitive(label, PrimitiveType.Cube, origin + new Vector3(x, y, z),
                    new Vector3(w, h, d), paint);
                if (pitch != 0)
                    part.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
            }

            Block("Basalt foundation", mortar, 0, .10f, .06f, 2.06f, .20f, 1.22f);
            Block("Ochre rear wall", plaster, 0, .61f, .50f, 1.94f, .98f, .17f);
            Block("Ochre east wall", plaster, .90f, .59f, .04f, .18f, .93f, .91f);
            Block("East wall sill", beam, 1.004f, .30f, .04f, .049f, .11f, .94f);
            Block("East wall frame", cedar, 1.007f, .66f, .04f, .042f, .43f, .38f);
            Block("Recessed east window", mortar, 1.032f, .66f, .04f, .03f, .33f, .29f);
            Block("Warm window crossbar", brass, 1.053f, .66f, .04f, .026f, .044f, .27f);
            Block("Warm window mullion", cedar, 1.054f, .66f, .04f, .026f, .29f, .035f);
            Block("Plank west wall", cedar, -.92f, .59f, .08f, .16f, .94f, .99f);
            Block("Canopy header", beam, 0, 1.02f, -.48f, 2.13f, .15f, .14f);
            Block("Warm fascia", cedar, 0, 1.05f, -.566f, 2.14f, .075f, .04f);
            foreach (float x in new[] { -.91f, .91f })
            {
                Block("Oak canopy post", beam, x, .56f, -.49f, .145f, .93f, .15f);
                Block("Copper post cap", brass, x, .90f, -.57f, .115f, .065f, .045f);
                Block("Stone post foot", stone, x, .19f, -.49f, .23f, .18f, .23f);
            }

            foreach (int side in new[] { -1, 1 })
            {
                float pitch = side * 33;
                Block("Petrol roof slope", tile, 0, 1.24f, .06f + side * .37f, 2.27f, .105f, .85f, pitch);
                for (int row = 0; row < 3; row++)
                {
                    float run = .14f + row * .157f;
                    Block("Raised tile course", row % 2 == 0 ? tileLight : tile,
                        0, 1.55f - run * .65f, .06f + side * run, 2.30f, .034f, .052f, pitch);
                }
            }
            Block("Copper-capped ridge", tileLight, 0, 1.54f, .06f, 2.34f, .105f, .14f);
            Block("Forge chimney", mortar, .60f, 1.41f, .30f, .36f, .95f, .35f);
            for (int row = 0; row < 4; row++)
                Block("Chimney ashlar", row % 2 == 0 ? stone : mortar, .60f, 1.53f + row * .105f, .123f,
                    .35f, .082f, .04f);
            Block("Chimney cap", stone, .60f, 1.93f, .30f, .44f, .095f, .43f);

            Block("Hearth mass", stone, .32f, .43f, .24f, .77f, .64f, .38f);
            Block("Soot-dark firebox", mortar, .32f, .44f, .039f, .52f, .35f, .025f);
            Block("Firebox embers", coal, .32f, .37f, .021f, .38f, .13f, .028f);
            Block("Hot flame center", core, .29f, .43f, .006f, .16f, .15f, .027f);
            Block("Hearth sill", stone, .32f, .29f, .02f, .58f, .085f, .19f);
            Block("Anvil stump", cedar, -.44f, .19f, -.55f, .185f, .25f, .21f);
            Block("Anvil waist", iron, -.44f, .33f, -.55f, .14f, .10f, .16f);
            Block("Anvil striking face", iron, -.43f, .405f, -.55f, .31f, .068f, .16f);
            Block("Anvil polished edge", edgeLight, -.43f, .441f, -.55f, .31f, .022f, .155f);
            Block("Tool rack backing", cedar, -.50f, .66f, .393f, .52f, .32f, .055f);
            for (int tool = 0; tool < 3; tool++)
            {
                float x = -.66f + tool * .16f;
                Block("Hanging tool handle", beam, x, .68f, .355f, .044f, .24f, .035f);
                Block("Hanging tool head", edgeLight, x, .765f, .33f, .11f, .055f, .04f);
            }
            Block("Charcoal bin", beam, .62f, .195f, -.30f, .30f, .28f, .29f);
            Block("Charcoal bin rim", cedar, .62f, .34f, -.30f, .33f, .047f, .32f);
            Block("Charcoal in bin", mortar, .62f, .365f, -.30f, .25f, .022f, .24f);
            Block("Hanging forge marker", beam, .63f, .98f, -.655f, .30f, .22f, .07f);
            Block("Marker hammer head", brass, .63f, 1.017f, -.698f, .168f, .053f, .025f);
            Block("Marker hammer shaft", brass, .63f, .951f, -.699f, .043f, .108f, .025f);

            for (int row = 0; row < 3; row++)
            for (int column = 0; column < 7; column++)
            {
                int pattern = (column * 7 + row * 11) % 5;
                float x = (column - 3) * .282f + (row % 2) * .11f;
                Block("Cut stone apron", pattern < 2 ? stone : mortar, x, .018f,
                    -.66f - row * .172f, .268f, .035f + .003f * pattern, .155f);
            }
        }
    }
}
