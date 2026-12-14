using System.Collections.Generic;
using Engine;
using Game;

namespace SCIEPort.Features.Home
{
    /// <summary>Upright piano and matching bench. The keyboard faces the placer (local -Z).</summary>
    public sealed class PianoBlock : ColoredHomeBlock
    {
        /// <summary>Stable terrain content index.</summary>
        public const int Index = HomeRules.Piano;

        internal const float CushionTop = .35f;
        internal const float BenchCenter = .154f;

        /// <inheritdoc/>
        public override Vector3 GetIconViewOffset(int value, DrawBlockEnvironmentData environment)
            => new Vector3(-1.42f, 1.12f, -3f);

        /// <inheritdoc/>
        public override IEnumerable<CraftingRecipe> GetProceduralCraftingRecipes()
        {
            string wood = BlocksManager.FindBlockByTypeName("PlanksBlock", false)?.GetCraftingId(0);
            string iron = BlocksManager.FindBlockByTypeName("IronIngotBlock", false)?.GetCraftingId(0);
            string copper = BlocksManager.FindBlockByTypeName("CopperIngotBlock", false)?.GetCraftingId(0);
            if (string.IsNullOrEmpty(wood) || string.IsNullOrEmpty(iron) || string.IsNullOrEmpty(copper)) yield break;
            yield return new CraftingRecipe
            {
                ResultValue = Terrain.MakeBlockValue(Index), ResultCount = 1, Description = "钢琴",
                Ingredients = new[] { wood, wood, wood, iron, copper, iron, wood, null, wood }
            };
        }

        /// <inheritdoc/>
        protected override BlockMesh CreateMesh(int data, int rotation)
        {
            // Existing worlds may have furniture immediately beside a compact piano.
            if (data >= HomeRules.PianoRoot) return PianoGeometry.Build(data, rotation);
            var mesh = new BlockMesh();
            Matrix t = Matrix.CreateRotationY(rotation * MathUtils.PI / 2) * Matrix.CreateTranslation(.5f, 0, .5f);
            void Part(float left, float bottom, float front, float right, float top, float back, Color color)
                => BookshelfGeometry.Box(mesh, t, rotation, left, bottom, .223f + .70f * front,
                    right, top, .223f + .70f * back, color);

            Color ebony = new Color(28, 24, 32), edge = new Color(65, 51, 53), walnut = new Color(98, 55, 42);
            Color brass = new Color(230, 175, 84), ivory = new Color(255, 243, 208);
            Part(-.45f, .02f, .018f, .45f, .90f, .356f, ebony);
            Part(-.473f, .90f, -.018f, .473f, .936f, .373f, edge);
            Part(-.461f, .883f, -.012f, .461f, .898f, .03f, brass);
            Part(-.41f, .085f, .009f, .41f, .433f, .021f, walnut);
            Part(-.388f, .105f, .003f, .388f, .413f, .01f, edge);
            Part(-.46f, 0, -.025f, .46f, .072f, .366f, ebony);
            Part(-.47f, .465f, -.296f, .47f, .522f, .04f, ebony);
            Part(-.452f, .478f, -.299f, .452f, .49f, -.295f, brass);
            Part(-.411f, .521f, -.096f, .411f, .579f, -.075f, new Color(156, 38, 50));
            Part(-.42f, .582f, -.072f, .42f, .65f, .026f, edge);
            Part(-.058f, .60f, -.076f, .058f, .626f, -.071f, brass);
            Part(-.393f, .66f, .008f, .393f, .86f, .025f, walnut);
            Part(-.38f, .673f, .002f, .38f, .848f, .012f, ebony);
            // Raised music desk, two pages and score lines.
            Part(-.215f, .654f, -.056f, .215f, .831f, .009f, edge);
            Part(-.227f, .646f, -.105f, .227f, .666f, .008f, brass);
            foreach (int side in new[] { -1, 1 })
            {
                float x = side * .427f, page = side * .092f;
                Part(x - .034f, .066f, -.004f, x + .034f, .894f, .332f, edge);
                Part(x - .047f, .515f, -.291f, x + .047f, .592f, .018f, walnut);
                Part(x - .025f, .046f, -.266f, x + .025f, .47f, -.202f, ebony);
                Part(x - .028f, .393f, -.274f, x + .028f, .416f, -.199f, brass);
                Part(x - .028f, 0, -.282f, x + .028f, .065f, .042f, edge);
                Part(page - .089f, .666f, -.069f, page + .089f, .821f, -.055f, ivory);
                for (int i = 0; i < 5; i++)
                    Part(page - .067f, .704f + i * .019f, -.071f, page + .067f, .707f + i * .019f, -.068f, edge);
                for (int i = 0; i < 3; i++)
                {
                    float nx = page + (i - 1) * .044f, ny = .717f + ((3 + i * side) % 3) * .019f;
                    Part(nx - .011f, ny, -.075f, nx + .01f, ny + .014f, -.071f, ebony);
                    Part(nx - .011f, ny, -.074f, nx - .006f, ny + .042f, -.071f, ebony);
                }
            }
            for (int i = -1; i <= 1; i++)
                Part(i * .079f - .024f, .034f, -.144f, i * .079f + .024f, .055f, -.018f, brass);
            const float w = .75f / 15;
            for (int i = 0; i < 15; i++)
            {
                // At the front (-Z) the player's right is local -X.
                float x = -.375f + w * i;
                Part(x + .0018f, .522f, -.283f, x + w - .0018f, .551f, -.095f, ivory);
                if (i < 14 && PianoKeys.HasBlackAfter(13 - i))
                    Part(x + .70f * w, .551f, -.207f, x + 1.30f * w, .576f, -.097f, ebony);
            }
            // The matching bench is part of this same mesh, including in the inventory.
            void Bench(float x1, float y1, float z1, float x2, float y2, float z2, Color color)
                => BookshelfGeometry.Box(mesh, t, rotation, x1, y1, BenchCenter - .5f + z1,
                    x2, y2, BenchCenter - .5f + z2, color);
            foreach (float x in new[] { -.233f, .233f })
            foreach (float z in new[] { -.10f, .10f })
            {
                Bench(x - .026f, 0, z - .026f, x + .026f, .246f, z + .026f, ebony);
                Bench(x - .028f, .023f, z - .028f, x + .028f, .045f, z + .028f, brass);
                Bench(x - .030f, .18f, z - .03f, x + .03f, .24f, z + .03f, edge);
            }
            Bench(-.27f, .223f, -.132f, .27f, .266f, .132f, walnut);
            Bench(-.275f, .266f, -.137f, .275f, .275f, .137f, brass);
            Bench(-.28f, .275f, -.142f, .28f, .304f, .142f, ebony);
            Bench(-.271f, .304f, -.134f, .271f, .337f, .134f, new Color(110, 31, 47));
            for (int i = -1; i <= 1; i++)
                Bench(i * .176f - .086f, .336f, -.126f, i * .176f + .086f, CushionTop, .126f, new Color(155, 49, 63));
            return mesh;
        }
    }
}
