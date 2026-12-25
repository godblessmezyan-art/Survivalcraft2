using System;
using System.Collections.Generic;
using Engine;
using Engine.Graphics;
using Game;
using SCIEPort.Features.Inventory;

namespace SCIEPort.Features.Santa
{
    // One shared atlas, eight rigid pieces, four independently wearable icons.
    internal static class SantaSuitRenderer
    {
        private static readonly string[] Groups = { "Head", "Body", "Hand1", "Hand2", "Leg1", "Leg2", "Boot1", "Boot2" };
        private static readonly int[] Parts = { 0, 1, 1, 1, 2, 2, 3, 3 };
        private static readonly Dictionary<Model, Binding> Bindings = new Dictionary<Model, Binding>();
        private static readonly PrimitivesRenderer3D Renderer = new PrimitivesRenderer3D();
        private static readonly DrawBlockEnvironmentData Environment = new DrawBlockEnvironmentData();
        private static Texture2D atlas;
        private static BlockMesh[] pieces, icons;
        private static bool failed;

        private sealed class Binding
        {
            internal readonly int[] Indices = new int[6];
            internal readonly Matrix[] Corrections = new Matrix[6];

            internal Binding(Model model)
            {
                for (int i = 0; i < Indices.Length; i++)
                {
                    ModelBone bone = model.FindBone(Groups[i], false);
                    Matrix offset = Matrix.Identity;
                    if (bone == null && (i == 2 || i == 3))
                    {
                        // The outer clothing page mannequin has no arms. Attach the sleeves
                        // to its shoulders in the rest pose, following its body rotation.
                        bone = model.FindBone("Body", false);
                        offset = Matrix.CreateTranslation(i == 2 ? -.1805f : .1805f, 1.242f, -.003f);
                    }
                    Indices[i] = bone?.Index ?? -1;
                    if (bone == null) continue;
                    Matrix basis = BlockMesh.GetBoneAbsoluteTransform(bone);
                    basis.Translation = Vector3.Zero;
                    float scale = basis.Right.Length() / .02413f;
                    Matrix fit = Matrix.CreateScale(i >= 4 ? 1f : scale, scale, scale);
                    Corrections[i] = offset * fit * Matrix.Invert(basis);
                }
            }
        }

        private static bool EnsureMeshes()
        {
            if (pieces != null) return true;
            if (failed) return false;
            try
            {
                Model model = ContentManager.Get<Model>("Models/SantaSuit");
                atlas = ContentManager.Get<Texture2D>("Textures/SantaSuit");
                var meshes = new BlockMesh[Groups.Length];
                icons = new BlockMesh[SantaSuit.Slots.Length];
                float[] centerY = { 1.53f, 1.025f, .497f, .134f };
                float[] size = { 1.06f, 1.13f, 1.25f, 1.81f };
                foreach (ModelMesh mesh in model.Meshes)
                {
                    int group = Array.IndexOf(Groups, mesh.ParentBone.Name);
                    if (group < 0) throw new InvalidOperationException(mesh.ParentBone.Name);
                    int part = Parts[group];
                    if (meshes[group] == null) meshes[group] = new BlockMesh();
                    if (icons[part] == null) icons[part] = new BlockMesh();
                    Matrix icon = BlockMesh.GetBoneAbsoluteTransform(mesh.ParentBone)
                        * Matrix.CreateTranslation(0f, -centerY[part], .025f) * Matrix.CreateScale(size[part]);
                    foreach (ModelMeshPart section in mesh.MeshParts)
                    {
                        // Only the icon needs the authored pivots. In-world pivots come from the player.
                        meshes[group].AppendModelMeshPart(section, Matrix.Identity, false, false, false, false, Color.White);
                        icons[part].AppendModelMeshPart(section, icon, false, false, false, false, Color.White);
                    }
                }
                for (int g = 0; g < meshes.Length; g++)
                    if (meshes[g] == null || meshes[g].Indices.Count == 0) throw new InvalidOperationException(Groups[g]);
                pieces = meshes;
                return true;
            }
            catch (Exception e)
            {
                failed = true;
                Log.Error("[SCIEPort] Santa outfit using native textures only: " + e);
                return false;
            }
        }

        internal static bool DrawIcon(int index, PrimitivesRenderer3D renderer, Color color, float size,
            ref Matrix matrix, DrawBlockEnvironmentData environment)
        {
            if (!EnsureMeshes()) return false;
            BlocksManager.DrawMeshBlock(renderer, icons[index - PortInventoryRules.SantaHat], atlas, color,
                size, ref matrix, environment);
            return true;
        }

        internal static void Draw(ComponentModel component, Camera camera)
        {
            var human = component as ComponentHumanModel;
            if (human == null || !human.IsVisibleForCamera || (human.Opacity ?? 1f) < .99f) return;
            var player = human.Entity.FindComponent<ComponentPlayer>(false);
            if (player == null || !player.IsAddedToProject || player.ComponentHealth.Health <= 0f) return;
            Matrix[] transforms = human.AbsoluteBoneTransformsForCamera;
            if (human.m_headBone == null || transforms == null || human.m_headBone.Index >= transforms.Length) return;
            Vector3 head = (transforms[human.m_headBone.Index] * camera.InvertedViewMatrix).Translation;
            float distance = Vector3.DistanceSquared(head, camera.ViewPosition);
            if (distance < .45f * .45f || distance > 48f * 48f) return;
            int mask = SantaSuit.WornParts(player.ComponentClothing);
            if (mask == 0) return;
            SubsystemTerrain terrain = player.Project.FindSubsystem<SubsystemTerrain>(true);
            Environment.SubsystemTerrain = terrain;
            Environment.Light = terrain.Terrain.GetCellLight(Terrain.ToCell(head.X),
                MathUtils.Clamp(Terrain.ToCell(head.Y), 0, 255), Terrain.ToCell(head.Z));
            Queue(Renderer, mask, human.Model, transforms, camera.InvertedViewMatrix, Color.White, Environment);
            Renderer.Flush(camera.ViewProjectionMatrix);
        }

        internal static void Queue(PrimitivesRenderer3D renderer, int mask, Model model,
            Matrix[] transforms, Matrix placement, Color color, DrawBlockEnvironmentData environment)
        {
            if (mask == 0 || !EnsureMeshes()) return;
            if (!Bindings.TryGetValue(model, out Binding binding))
                Bindings.Add(model, binding = new Binding(model));
            for (int group = 0; group < pieces.Length; group++)
            {
                if ((mask & (1 << Parts[group])) == 0) continue;
                int bone = group >= 6 ? group - 2 : group;
                int index = binding.Indices[bone];
                if (index < 0 || index >= transforms.Length) continue;
                Matrix world = binding.Corrections[bone] * transforms[index] * placement;
                environment.InWorldMatrix = world;
                BlocksManager.DrawMeshBlock(renderer, pieces[group], atlas, color, 1f, ref world, environment);
            }
        }

        internal static void Reset()
        {
            Environment.SubsystemTerrain = null;
            Bindings.Clear();
            pieces = icons = null;
            atlas = null;
            failed = false;
        }
    }
}
